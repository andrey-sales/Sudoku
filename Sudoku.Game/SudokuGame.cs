using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Sudoku.Gameplay;
using Sudoku.Graphics;
using Sudoku.Input;
using Sudoku.UI;

namespace Sudoku
{
    public enum GameState
    {
        Menu,
        Instructions,
        Generating,
        Playing,
        Paused,
        Completed,
    }

    public class SudokuGame : Game
    {
        static readonly string[] Instructions =
        {
            "Preencha a grade com números de 1 a 9.",
            "Cada linha, coluna e bloco 3x3 usa",
            "cada número uma única vez.",
            "",
            "Toque em uma casa e depois no número.",
            "Tocar no mesmo número apaga a casa.",
            "Notas guarda os números possíveis.",
            "Dica revela a casa selecionada.",
        };

        static readonly string[] Shortcuts =
        {
            "Setas: mover    1 a 9: preencher",
            "Delete: apagar    N: notas    H: dica",
            "Z: desfazer    P: pausar    T: tema",
        };

        protected GraphicsDeviceManager graphics;

        readonly InputState _input = new InputState();
        readonly PuzzleGenerator _generator = new PuzzleGenerator();
        readonly Dictionary<Difficulty, double> _bestTimes = new Dictionary<Difficulty, double>();
        readonly List<Button> _buttons = new List<Button>();

        Painter _painter;
        GameLayout _layout = GameLayout.Landscape;
        Theme _theme = Theme.Light;
        GameState _state = GameState.Menu;
        GameSession _session;
        Difficulty _difficulty;
        bool _generatingShown;
        bool _newBestTime;

        public SudokuGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.KeyDown += (sender, e) => _input.QueueKeyPress(e.Key);
        }

        public bool CanExit { get; protected set; } = true;

        protected bool UsesExternalPointer
        {
            get => _input.UsesExternalPointer;
            set => _input.UsesExternalPointer = value;
        }

        public void QueuePointerPress(float screenX, float screenY)
        {
            var position = new Vector2(screenX, screenY);
            _input.MovePointer(position);
            _input.QueuePointerPress(position);
        }

        public void MovePointer(float screenX, float screenY) =>
            _input.MovePointer(new Vector2(screenX, screenY));

        public void ResizeBackBuffer(int width, int height)
        {
            if (width <= 0 || height <= 0 || GraphicsDevice == null)
                return;

            PresentationParameters current = GraphicsDevice.PresentationParameters;
            if (current.BackBufferWidth == width && current.BackBufferHeight == height)
                return;

            graphics.PreferredBackBufferWidth = width;
            graphics.PreferredBackBufferHeight = height;
            graphics.ApplyChanges();
        }

        protected override void LoadContent()
        {
            _painter = new Painter(GraphicsDevice, Content);
        }

        protected override void Update(GameTime gameTime)
        {
            UpdateLayout();
            _input.Update(_painter.ToVirtual);

            if (_input.WasPressed(Keys.T))
                ToggleTheme();

            switch (_state)
            {
                case GameState.Menu:
                    if (_input.WasPressed(Keys.Escape))
                        ExitGame();
                    else if (_input.WasPressed(Keys.Enter) && HasGameInProgress)
                        _state = GameState.Playing;
                    break;

                case GameState.Instructions:
                    if (_input.WasAnyPressed(Keys.Escape, Keys.Enter, Keys.Space))
                        _state = GameState.Menu;
                    break;

                case GameState.Generating:
                    if (_generatingShown)
                        FinishGenerating();
                    break;

                case GameState.Playing:
                    _session.Tick(Math.Min(gameTime.ElapsedGameTime.TotalSeconds, 1));
                    UpdatePlaying();
                    break;

                case GameState.Paused:
                    if (_input.WasAnyPressed(Keys.Escape, Keys.P, Keys.Enter, Keys.Space))
                        _state = GameState.Playing;
                    break;

                case GameState.Completed:
                    if (_input.WasPressed(Keys.Enter))
                        StartGame(_difficulty);
                    else if (_input.WasPressed(Keys.Escape))
                        _state = GameState.Menu;
                    break;
            }

            if (_input.PointerPressed)
                HandlePress();

            base.Update(gameTime);
        }

        bool HasGameInProgress => _session != null && !_session.IsCompleted;

        void UpdateLayout()
        {
            Rectangle screen = GraphicsDevice.Viewport.Bounds;
            _layout = GameLayout.For(screen.Width, screen.Height);
            float scale = Math.Min(screen.Width / (float)_layout.Width, screen.Height / (float)_layout.Height);
            scale = Math.Max(scale, 0.01f);
            var offset = new Vector2(screen.Width - _layout.Width * scale, screen.Height - _layout.Height * scale) / 2f;
            _painter.SetTransform(scale, offset);
        }

        void UpdatePlaying()
        {
            if (_input.WasAnyPressed(Keys.Escape, Keys.P))
            {
                _state = GameState.Paused;
                return;
            }

            if (_input.WasAnyPressed(Keys.Up, Keys.W)) _session.MoveSelection(-1, 0);
            if (_input.WasAnyPressed(Keys.Down, Keys.S)) _session.MoveSelection(1, 0);
            if (_input.WasAnyPressed(Keys.Left, Keys.A)) _session.MoveSelection(0, -1);
            if (_input.WasAnyPressed(Keys.Right, Keys.D)) _session.MoveSelection(0, 1);
            if (_input.WasPressed(Keys.N)) _session.ToggleNotesMode();
            if (_input.WasPressed(Keys.H)) _session.UseHint();
            if (_input.WasPressed(Keys.Z)) _session.Undo();
            if (_input.WasAnyPressed(Keys.Delete, Keys.Back, Keys.D0, Keys.NumPad0)) _session.Erase();

            int digit = _input.PressedDigit();
            if (digit != 0)
                _session.Enter(digit);

            CheckCompleted();
        }

        void HandlePress()
        {
            BuildButtons();
            foreach (Button button in _buttons)
            {
                if (!button.Contains(_input.Pointer))
                    continue;
                if (button.IsEnabled)
                    button.Action();
                CheckCompleted();
                return;
            }

            if (_state == GameState.Playing && _layout.TryGetSpace(_input.Pointer, out int row, out int column))
                _session.Select(row, column);
        }

        void CheckCompleted()
        {
            if (_state != GameState.Playing || !_session.IsCompleted)
                return;

            double time = _session.ElapsedSeconds;
            _newBestTime = _session.Hints == 0
                           && (!_bestTimes.TryGetValue(_session.Difficulty, out double best) || time < best);
            if (_newBestTime)
                _bestTimes[_session.Difficulty] = time;
            _state = GameState.Completed;
        }

        void StartGame(Difficulty difficulty)
        {
            _difficulty = difficulty;
            _generatingShown = false;
            _state = GameState.Generating;
        }

        void FinishGenerating()
        {
            _session = new GameSession(_generator.Generate(_difficulty), _difficulty);
            _state = GameState.Playing;
        }

        void ToggleTheme() => _theme = _theme == Theme.Light ? Theme.Dark : Theme.Light;

        void ExitGame()
        {
            if (CanExit)
                Exit();
        }

        void BuildButtons()
        {
            _buttons.Clear();
            switch (_state)
            {
                case GameState.Menu:
                    BuildMenuButtons();
                    break;
                case GameState.Instructions:
                    AddButton(CenteredRow(_layout.Height / 2 + 252, 260, 56), "Voltar", () => _state = GameState.Menu, true);
                    break;
                case GameState.Playing:
                    BuildPlayingButtons();
                    break;
                case GameState.Paused:
                    BuildPausedButtons();
                    break;
                case GameState.Completed:
                    BuildCompletedButtons();
                    break;
            }
        }

        void BuildMenuButtons()
        {
            int y = _layout.IsPortrait ? 330 : 222;
            if (HasGameInProgress)
            {
                Button resume = AddButton(CenteredRow(y - 74, 400, 60), "Continuar partida", () => _state = GameState.Playing, true);
                resume.Detail = _session.Difficulty.Label() + "  " + FormatTime(_session.ElapsedSeconds);
            }

            foreach (Difficulty difficulty in Enum.GetValues(typeof(Difficulty)))
            {
                Button button = AddButton(CenteredRow(y, 400, 68), difficulty.Label(), () => StartGame(difficulty));
                button.TextSize = 28f;
                button.Detail = _bestTimes.TryGetValue(difficulty, out double best)
                    ? "Melhor tempo " + FormatTime(best)
                    : null;
                y += 80;
            }

            y += 8;
            int x = _layout.Width / 2 - 200;
            AddButton(new Rectangle(x, y, 194, 52), "Como jogar", () => _state = GameState.Instructions);
            AddButton(new Rectangle(x + 206, y, 194, 52), ThemeLabel, ToggleTheme);
            if (CanExit)
                AddButton(CenteredRow(y + 64, 194, 48), "Sair", ExitGame);
        }

        string ThemeLabel => _theme == Theme.Light ? "Tema escuro" : "Tema claro";

        void BuildPlayingButtons()
        {
            AddButton(_layout.ActionButton(0), "Desfazer", _session.Undo).IsEnabled = _session.CanUndo;
            AddButton(_layout.ActionButton(1), "Apagar", _session.Erase).IsEnabled =
                !_session.Selected.IsLocked && (!_session.Selected.IsEmpty || _session.Selected.Notes != 0);
            AddButton(_layout.ActionButton(2), _session.NotesMode ? "Notas: sim" : "Notas: não",
                _session.ToggleNotesMode, _session.NotesMode);
            AddButton(_layout.ActionButton(3), "Dica", () => _session.UseHint());

            for (int digit = 1; digit <= Board.Size; digit++)
            {
                int value = digit;
                int remaining = _session.Board.Remaining(digit);
                Button button = AddButton(_layout.DigitButton(digit), digit.ToString(), () => _session.Enter(value));
                button.IsEnabled = remaining > 0;
                button.TextSize = 50f;
                button.Detail = remaining == 1 ? "falta 1" : remaining > 0 ? "faltam " + remaining : "completo";
            }

            AddButton(_layout.PauseButton, "Pausar", () => _state = GameState.Paused);
            AddButton(_layout.MenuButton, "Menu", () => _state = GameState.Menu);
        }

        void BuildPausedButtons()
        {
            int y = _layout.BoardArea.Center.Y;
            AddCenteredOnBoard(y - 20, "Continuar", () => _state = GameState.Playing, true);
            AddCenteredOnBoard(y + 50, ThemeLabel, ToggleTheme);
            AddCenteredOnBoard(y + 120, "Menu", () => _state = GameState.Menu);
        }

        void BuildCompletedButtons()
        {
            int y = _layout.BoardArea.Center.Y;
            AddCenteredOnBoard(y + 60, "Jogar de novo", () => StartGame(_difficulty), true);
            AddCenteredOnBoard(y + 130, "Menu", () => _state = GameState.Menu);
        }

        void AddCenteredOnBoard(int y, string label, Action action, bool primary = false) =>
            AddButton(new Rectangle(_layout.BoardArea.Center.X - 130, y, 260, 58), label, action, primary);

        Rectangle CenteredRow(int y, int width, int height) =>
            new Rectangle((_layout.Width - width) / 2, y, width, height);

        Button AddButton(Rectangle bounds, string label, Action action, bool primary = false)
        {
            var button = new Button(bounds, label, action) { IsPrimary = primary };
            _buttons.Add(button);
            return button;
        }

        protected override void Draw(GameTime gameTime)
        {
            UpdateLayout();
            BuildButtons();

            GraphicsDevice.Clear(_theme.Background);
            _painter.Begin();

            switch (_state)
            {
                case GameState.Menu:
                    DrawTitle();
                    break;
                case GameState.Instructions:
                    DrawInstructions();
                    break;
                case GameState.Generating:
                    _painter.Text("Preparando o tabuleiro...", new Vector2(_layout.Width, _layout.Height) / 2f, 34, _theme.Text, true);
                    _generatingShown = true;
                    break;
                case GameState.Playing:
                    DrawHeader();
                    DrawBoard(true);
                    break;
                case GameState.Paused:
                    DrawHeader();
                    DrawBoard(false);
                    DrawBoardMessage("Jogo pausado", -80, 40, _theme.Text);
                    break;
                case GameState.Completed:
                    DrawHeader();
                    DrawBoard(true);
                    DrawCompleted();
                    break;
            }

            foreach (Button button in _buttons)
                DrawButton(button);

            _painter.End();
            base.Draw(gameTime);
        }

        void DrawTitle()
        {
            float x = _layout.Width / 2f;
            float y = _layout.IsPortrait ? 130 : 62;
            _painter.Text("Sudoku", new Vector2(x, y), 84, _theme.Accent, true);
            _painter.Text("Escolha a dificuldade", new Vector2(x, y + 58), 24, _theme.MutedText);
        }

        void DrawInstructions()
        {
            int top = _layout.Height / 2 - 330;
            var panel = new Rectangle((_layout.Width - 500) / 2, top, 500, 660);
            _painter.FillRounded(panel, 18, _theme.Surface);

            float x = _layout.Width / 2f;
            _painter.Text("Como jogar", new Vector2(x, top + 48), 40, _theme.Accent, true);

            float y = top + 108;
            foreach (string line in Instructions)
            {
                if (line.Length > 0)
                    _painter.Text(line, new Vector2(x, y), 24, _theme.Text);
                y += line.Length > 0 ? 34 : 16;
            }

            y += 18;
            _painter.Text("Atalhos do teclado", new Vector2(x, y), 26, _theme.Accent, true);
            y += 40;
            foreach (string line in Shortcuts)
            {
                _painter.Text(line, new Vector2(x, y), 22, _theme.MutedText);
                y += 32;
            }
        }

        void DrawHeader()
        {
            Rectangle area = _layout.Header;
            _painter.FillRounded(area, 14, _theme.Surface);

            string mistakes = _session.Mistakes == 1 ? "1 erro" : _session.Mistakes + " erros";
            string details = _session.Difficulty.Label() + "  -  " + mistakes;
            float timeSize = _layout.IsPortrait ? 36 : 50;
            _painter.Text(FormatTime(_session.ElapsedSeconds),
                new Vector2(area.Center.X, area.Y + area.Height * 0.38f), timeSize, _theme.Text, true);
            _painter.Text(details,
                new Vector2(area.Center.X, area.Y + area.Height * 0.76f), 21, _session.Mistakes > 0 ? _theme.Error : _theme.MutedText);
        }

        void DrawBoard(bool showValues)
        {
            Rectangle area = _layout.BoardArea;
            _painter.Fill(area, _theme.Surface);

            if (showValues)
                foreach (Space space in _session.Board.Spaces)
                    DrawSpace(space);

            DrawGrid(area, 1, 1f, _theme.ThinLine);
            DrawGrid(area, 3, 3f, _theme.ThickLine);
        }

        void DrawGrid(Rectangle area, int step, float thickness, Color color)
        {
            for (int i = 0; i <= Board.Size; i += step)
            {
                int offset = i * _layout.SpaceSize;
                _painter.VerticalLine(area.X + offset, area.Top - thickness / 2, area.Bottom + thickness / 2, thickness, color);
                _painter.HorizontalLine(area.Y + offset, area.Left - thickness / 2, area.Right + thickness / 2, thickness, color);
            }
        }

        void DrawSpace(Space space)
        {
            Rectangle area = _layout.SpaceArea(space.Row, space.Column);
            Space selected = _session.Selected;

            Color? fill = null;
            if (space == selected)
                fill = _theme.Selected;
            else if (space.IsWrong)
                fill = _theme.ErrorFill;
            else if (!space.IsEmpty && space.Value == selected.Value)
                fill = _theme.SameDigit;
            else if (space.IsPeerOf(selected))
                fill = _theme.Peer;

            if (fill.HasValue)
                _painter.Fill(area, fill.Value);

            var center = new Vector2(area.X + area.Width / 2f, area.Y + area.Height / 2f);
            if (!space.IsEmpty)
            {
                Color color = space.IsWrong ? _theme.Error
                    : space.IsHint ? _theme.Hint
                    : space.IsGiven ? _theme.Text
                    : _theme.Entry;
                _painter.Text(space.Value.ToString(), center, _layout.SpaceSize * 0.72f, color, space.IsGiven);
                return;
            }

            float step = _layout.SpaceSize * 0.3f;
            for (int digit = 1; digit <= Board.Size; digit++)
            {
                if (!space.HasNote(digit))
                    continue;
                var position = center + new Vector2(((digit - 1) % 3 - 1) * step, ((digit - 1) / 3 - 1) * step);
                _painter.Text(digit.ToString(), position, _layout.SpaceSize * 0.29f, _theme.MutedText);
            }
        }

        void DrawCompleted()
        {
            Rectangle area = _layout.BoardArea;
            _painter.Fill(area, _theme.Shade * 0.45f);
            var panel = new Rectangle(area.Center.X - 200, area.Center.Y - 180, 400, 390);
            _painter.FillRounded(panel, 18, _theme.Surface);

            DrawBoardMessage("Parabéns!", -130, 48, _theme.Accent);
            DrawBoardMessage("Tempo: " + FormatTime(_session.ElapsedSeconds), -72, 30, _theme.Text);
            DrawBoardMessage("Erros: " + _session.Mistakes + "    Dicas: " + _session.Hints, -32, 24, _theme.MutedText);
            if (_newBestTime)
                DrawBoardMessage("Novo melhor tempo!", 14, 26, _theme.Hint);
        }

        void DrawBoardMessage(string text, int offsetY, float size, Color color) =>
            _painter.Text(text, new Vector2(_layout.BoardArea.Center.X, _layout.BoardArea.Center.Y + offsetY), size, color, true);

        void DrawButton(Button button)
        {
            bool hovered = button.IsEnabled && button.Contains(_input.Pointer);
            Color fill = button.IsPrimary
                ? (hovered ? _theme.AccentHover : _theme.Accent)
                : (hovered ? _theme.SurfaceHover : _theme.Surface);
            Color text = button.IsPrimary ? _theme.OnAccent : _theme.Text;
            Color detail = button.IsPrimary ? _theme.OnAccent : _theme.MutedText;
            float opacity = button.IsEnabled ? 1f : 0.45f;

            _painter.FillRounded(button.Bounds, 12, fill * opacity);

            var center = new Vector2(button.Bounds.X + button.Bounds.Width / 2f, button.Bounds.Y + button.Bounds.Height / 2f);
            if (button.Detail == null)
            {
                _painter.Text(button.Label, center, button.TextSize, text * opacity, true);
                return;
            }

            float height = button.Bounds.Height;
            _painter.Text(button.Label, center - new Vector2(0, height * 0.16f), button.TextSize, text * opacity, true);
            _painter.Text(button.Detail, center + new Vector2(0, height * 0.29f), 18, detail * opacity);
        }

        static string FormatTime(double seconds)
        {
            var time = TimeSpan.FromSeconds(seconds);
            return time.TotalHours >= 1 ? time.ToString(@"h\:mm\:ss") : time.ToString(@"mm\:ss");
        }
    }
}
