# Sudoku

No meu terceiro semestre de jogos, tivemos programação para desenvolvimento de jogos de tabuleiro. Este projeto nasceu ali e foi atualizado para uma versão completa, que roda no navegador, no celular e no desktop.

O jogo é escrito em C# com [KNI](https://github.com/kniEngine/kni), compatível com a API do MonoGame/XNA e com suporte a **web (WebAssembly + WebGL)** e **desktop**.

## Jogar na web

**https://andrey-sales.github.io/Sudoku/**

A publicação é feita pelo GitHub Actions (`.github/workflows/pages.yml`) a cada mudança que entra no `master`: roda os testes, gera a versão web e envia para o GitHub Pages.

## Recursos

- Quatro dificuldades: Fácil, Médio, Difícil e Especialista
- Todo tabuleiro é gerado na hora e tem uma única solução
- Notas, dicas, desfazer e contagem de quantos números faltam
- Destaque da linha, coluna, bloco e números iguais, com erros em vermelho
- Tema claro e escuro
- Layout próprio para o celular na vertical
- Pausa, cronômetro e melhor tempo por dificuldade na sessão (partidas sem dica)

## Controles

| Ação | Teclado | Mouse ou toque |
|---|---|---|
| Escolher a casa | Setas ou WASD | Tocar na casa |
| Preencher | 1 a 9 | Tocar no número |
| Apagar | Delete, Backspace ou 0 | Apagar, ou o mesmo número de novo |
| Notas | N | Notas |
| Dica | H | Dica |
| Desfazer | Z | Desfazer |
| Pausar | P ou Esc | Pausar |
| Trocar o tema | T | Menu ou tela de pausa |

## Estrutura

| Pasta | O que é |
|---|---|
| `Sudoku.Game/` | Código do jogo, compartilhado por todas as plataformas |
| `Sudoku.Blazor.GL/` | Versão web (Blazor WebAssembly) |
| `Sudoku.SDL2.GL/` | Versão desktop |
| `Sudoku.Tests/` | Testes automatizados (xUnit) |
| `SudokuContent/` | Fontes e o arquivo `.mgcb` do pipeline de conteúdo |

## Como rodar

Requer o [.NET SDK 8](https://dotnet.microsoft.com/download) ou mais novo.

Web (abre em `http://localhost:5269`):

```bash
dotnet run --project Sudoku.Blazor.GL
```

Desktop:

```bash
dotnet run --project Sudoku.SDL2.GL
```

Testes:

```bash
dotnet test Sudoku.Tests
```

## Contribuindo

O `master` é protegido: toda mudança entra por pull request, a partir de outra branch.

## Licenças

A fonte Roboto é distribuída sob a licença Apache 2.0 (`SudokuContent/Fonts/LICENSE.txt`).
