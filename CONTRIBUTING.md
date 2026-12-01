# Como contribuir com o Golemancy

Este guia é para quem entra no projeto, e também para o **Claude** de quem entra: peça ao seu
Claude para ler este arquivo antes de começar.

## A regra principal: nada entra direto na `main`

1. Atualize a sua cópia: `git pull` na `main`.
2. Crie uma branch para o que você vai fazer, com um nome curto:
   - `vanilla/<assunto>` para fatos e números do jogo (ex.: `vanilla/regador-por-nivel`);
   - `ideias/<assunto>` para ideias de design;
   - `dados/<assunto>` para valores e tabelas;
   - `teste/<assunto>` para relatos de teste no jogo.
3. Faça os commits **na sua branch**.
4. Envie a branch (`git push -u origin <sua-branch>`) e abra um **pull request** no GitHub.
5. O dono do projeto revisa. Só ele aprova e junta na `main`. A `main` é protegida: o GitHub
   recusa envio direto para ela.

Um pull request por assunto. Pull requests pequenos são revisados mais rápido.

## Onde cada um ajuda mais

O projeto mistura duas coisas:
- **o cérebro dos golens** (rede neural, aprendizado): fica com o dono do projeto;
- **o Stardew em si**: é onde um especialista no jogo faz toda a diferença.

Contribuições de especialista em Stardew que valem ouro:
- **Fatos do vanilla:** o que cada ferramenta faz em cada nível, quanta água cada regador leva,
  o que quebra o quê, como funcionam animais, máquinas, baús, a Robin, o Mago, as estações.
  Sempre com a **fonte** (wiki, código, teste no jogo).
- **Equilíbrio:** em que momento um golem fica mais forte que um aspersor ou que as cabanas de
  Junimo, e quanto deve custar construir e melhorar um golem na Robin.
- **Ideias de atividades** e casos estranhos do jogo que o projeto ainda não considerou.
- **Testes no jogo:** jogar os protótipos e relatar o que aconteceu.

Ideias novas entram primeiro em `design/ideas-backlog.md`. Mudanças em GDDs, ADRs ou registros
passam por conversa com o dono do projeto antes, porque um número mudado ali afeta outros documentos.

## O que não mexer sem combinar antes

- `docs/architecture/` (ADRs) e `docs/registry/architecture.yaml`;
- `design/registry/entities.yaml`;
- `.claude/` (configuração do Claude, regras e hooks);
- `project.yaml` e `CLAUDE.md`.

## Commits

- Mensagens no formato *Conventional Commits*: `docs:`, `feat:`, `fix:`, `test:`, `chore:`
  (ex.: `docs: valores vanilla dos regadores por nível`).
- No corpo, diga **qual documento** a mudança afeta.
- Nunca commite arquivos pessoais: `.claude/settings.local.json`, saves, senhas, chaves.

## Para o Claude de quem contribui

- Siga o `CLAUDE.md` e as regras em `.claude/rules/`: pergunte antes de escrever arquivos e
  **nunca commite sem o usuário pedir**.
- Trabalhe sempre numa branch, nunca na `main`. Antes de commitar, confirme a branch com
  `git branch --show-current`.
- Fatos do Stardew precisam de fonte. Não invente valores do jogo; consulte a wiki ou o código.
- Ao abrir o pull request, preencha o modelo (o que mudou, por quê, quais documentos afeta, a fonte).
