# Golemancy — Golem Aprendiz

Um mod para **Stardew Valley 1.6** (SMAPI, C#) em que você constrói golens na Robin e os ensina
deixando que eles te sigam. Cada golem tem uma mente própria, uma rede neural pequena que aprende
o **seu** jeito de trabalhar: regar, colher, entregar e, com os tiers, muito mais. Ele nasce em
branco, dá os primeiros passos desajeitado e vai ficando mais capaz a cada melhoria da casinha.

Gratuito e sem fins comerciais. Ainda em fase de design e protótipos: não há versão jogável.

## Onde está cada coisa

| Pasta | O que tem |
|---|---|
| `design/gdd/` | Conceito (`game-concept.md`), índice de sistemas e os GDDs |
| `design/art/` | Art bible |
| `design/quick-specs/` | Especificações curtas (atividades e tiers) |
| `design/ideas-backlog.md` | Ideias anotadas que ainda não viraram design |
| `docs/architecture/` | Decisões de arquitetura (ADRs) |
| `docs/registry/`, `design/registry/` | Registros de decisões e valores que vários documentos compartilham |
| `prototypes/` | Protótipos e spikes descartáveis (cada um com `README.md` e `SPIKE-NOTE.md`) |
| `src/` | Código do mod (ainda vazio) |
| `.claude/` | Configuração do Claude Code usada no projeto (skills, regras, hooks) |
| `docs/template/` | Documentação do template Claude Code Game Studios, que serviu de base |

## Como contribuir

Leia o [CONTRIBUTING.md](CONTRIBUTING.md). Em resumo: nada entra direto na `main`; todo trabalho
vai numa branch e chega por pull request, com revisão.

## Créditos

Estrutura de trabalho baseada no template **Claude Code Game Studios** (licença MIT, ver
`LICENSE`). A cópia de referência da documentação do mod Automate em `docs/references/automate/`
é de Pathoschild, sob licença MIT (ver `docs/references/automate/NOTICE.md`).
