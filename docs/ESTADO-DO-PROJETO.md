# Estado do projeto — Golemancy

> **Para quem chega agora (pessoa ou IA, como o GPT/Codex):** este é o resumo do que já está pronto, do que funciona e do que falta.
> **Atualizado em:** 2026-12-06, por GPT (lore e seleção visual do cobre).
> **Regra:** quando algo importante mudar, este arquivo muda junto. Se ele contradisser um documento de design, vale o documento de design, e este arquivo precisa ser corrigido.

## Em uma frase

Mod de **Stardew Valley 1.6** (SMAPI 4.x, C#/.NET 6) em que golens aprendem o trabalho da fazenda **seguindo o jogador**, cada um com um cérebro próprio (uma rede neural pequena, em C# puro). Estágio: **Concept**, com um **protótipo jogável dentro do jogo** que já respondeu à pergunta principal do MVP.

## O que já funciona (jogado no Stardew 1.6.15 com SMAPI 4.5.2)

Protótipo: [`prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/`](../prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/README.md). É **descartável** (as regras de protótipo valem): prova as ideias, mas o código de verdade será reescrito em `src/`.

| O que | Como está |
|---|---|
| **Golem de pedra** | arte do PixelLab desenhada a 2×, com as animações de parado, andar, regar, colher, encher água, sentar, travado, e andar e parar com água nas mãos |
| **Seguir e aprender** | o golem te segue; cada rega, colheita, enchida de água e guardada no baú que você faz vira um exemplo de treino, do seu ponto de vista |
| **Cérebro** | rede pequena (16 neurônios, 30 entradas) que dá nota a cada tile candidato; treina um pouco a cada exemplo e mais à noite |
| **Trabalhar sozinho** | rega, colhe, pega água e guarda no baú **do seu jeito**; mostra "?" quando está em dúvida |
| **Água nas mãos** | o golem de pedra carrega 8 regas nas mãos em concha e derruba a água antes de colher, guardar, limpar ou sentar |
| **Bolsa** | 10 itens; com a bolsa cheia, guarda no baú mais perto |
| **Lazer** | sem afazeres, limpa ervas, galhos e pedrinhas a até 12 tiles (não é aprendido); galho dá madeira, pedrinha dá pedra |
| **Travado** | mostra o motivo: "sem água", "sem baú" |
| **Casa** | construção de verdade do jogo, base de 3×3 tiles, posta sozinha ao lado da casa principal no primeiro dia; a Robin muda de lugar; arte a 2× com a sombra de construção do jogo |
| **Rotina** | sai da casa de manhã; às 19h entra (toque de recolher) |
| **Conversar** | clique com o botão direito no golem: dar nome, me seguir ou trabalhar sozinho, marcar a área, o que ele já sabe |
| **Área** | marcada clicando e arrastando, como na área de trabalho (verde entra, vermelho sai), com o botão "Pronto" na tela |
| **Sons** | os do próprio jogo: regador enchendo, regando, baú abrindo, quebrar erva, galho e pedra |

Spikes que deram **SIM** (cada pasta tem `README.md`): captura das ações do jogador (`golemancy-capture-spike-2026-11-27`), golem como entidade do mod (`golemancy-entity-spike-2026-11-27`), rede pequena aprendendo o estilo (`golemancy-brain-spike-2026-11-28`), golem regando e colhendo pelo código do jogo (`golemancy-toolbody-spike-2026-11-28`), andar aprendido (`golemancy-walk-spike-2026-12-01`, só no harness).

## Atualização de 2026-12-06

- **Lore no protótipo:** despertar com animações, tutorial na casa, lembranças, missão e cena da Robin. O usuário aprovou a cena da Robin em jogo; a conclusão após 3 dias (eram 14), a melhoria pedra → cobre na Robin e a compatibilidade com mapas modificados ainda precisam de teste.
- **Pausa:** o golem respeita a pausa de janela inativa em jogador único; falta confirmar no jogo.
- **Cobre:** opção 3 da votação, `Cobre Neutro 04` no PixelLab; vistas estáticas em `design/art/pixellab/golem-cobre/`. O tier e as animações ainda não estão implementados.
- **Economia e história propostas:** `design/quick-specs/golem-lore-e-economia.md`; receitas e quantidades precisam de calibração.
## Decisões de design que valem hoje

- **MVP (pronto no mod; decisão de 2026-12-12: o protótipo virou o jogo, e o Vertical Slice já começou nele):** só o golem de pedra; o jogador **começa com um golem** e a casa; tudo pelo diálogo com o golem; o golem tem nome. Sem os tiers de cobre para cima. Detalhe em [`design/gdd/game-concept.md`](../design/gdd/game-concept.md) (MVP Definition).
- **Pilar 1, "Ensinado por Mim" (começa em mim, cresce sozinho)**, revisado em 2026-12-05: o golem nasce em branco e aprende o básico com você; a partir do Cobre cresce sozinho só por prática, observação do Vale, combinação do que já aprendeu e os seus vereditos. Nenhum caminho cria uma atividade nova.
- **O golem nunca vende.** **Comprar** só dentro de um plano que o jogador aprovou.
- **Escala de risco 0 a 5, carimbo "Não mexa" e modo livre** (a área é opcional): [`design/quick-specs/action-risk-and-stamp.md`](../design/quick-specs/action-risk-and-stamp.md). Pedra grande e árvore fora da fazenda (tirando o toco): sem pedir. Árvore dentro da fazenda: só com o ✔ do jogador.
- **Propostas com permissão, passeios pelo Vale, ânimo e gostos** (depois do MVP): [`design/quick-specs/golem-proposals-and-mood.md`](../design/quick-specs/golem-proposals-and-mood.md).
- **Atividades e tiers:** [`design/quick-specs/golem-activities-and-tiers.md`](../design/quick-specs/golem-activities-and-tiers.md).

## Documentos e situação

| Documento | Situação |
|---|---|
| `design/gdd/game-concept.md` | conceito, pilares e MVP; em uso |
| `design/gdd/systems-index.md` | 48 sistemas, prioridades e dependências |
| `design/gdd/brain-decision-contract.md` | **Needs Revision** (revisão conjunta de 2026-12-04) |
| `design/gdd/locomotion.md` | **Needs Revision** |
| `design/gdd/follow-and-capture.md` | **Needs Revision** |
| `docs/architecture/adr-0001-mod-foundation.md`, `adr-0002-neural-brain-library.md` | **Proposed** |
| `design/art/art-bible.md` e `design/art/roteiro-artes.md` | direção de arte e lista de artes |
| `design/ideas-backlog.md` | ideias anotadas que ainda não viraram design |

Os sistemas 3, 4, 7 e 10 a 16 estão marcados **Needs Revision** no índice: a revisão conjunta achou itens bloqueantes, que ainda não foram aplicados.

## Ensaio de caminhada em 6 de dezembro de 2026

A comparação offline conferiu 57.082 passos contra a DLL experimental instalada. No L com portão a quatro casas, guardar os obstáculos observados elevou as idas e voltas completas no segundo dia de 13 para 27 em 80 tentativas. Nos desvios a dez e dezesseis casas, nenhum dos modos completou o ciclo. Uma pista aprendida de portão piorou o resultado após a troca de passagem. Os pesos e os cinco tiers continuam em avaliação. [Ensaio e reprodução](../prototypes/golemancy-navegacao-exploracao-2026-12-06/comparacao-pareada/README.md) · [Proposta de aprendizado](../design/gdd/learning-pipeline.md).

Em 07/12, o [ensaio de setas por tier](../prototypes/golemancy-navegacao-exploracao-2026-12-06/setas-por-tier/README.md) preservou os pesos de passos e testou alcance e precisão. No L longo, o Irídio com direção e comprimento atravessou em 0/48 tentativas sem aula. No L curto, o Pedra passou de 0/48 para 21/48 travessias após seis demonstrações corretivas. O teste foi encerrado sem instalar mudanças.

## O que falta

A lista completa, com quem faz cada item e o que já está marcado como pronto, fica no **[cronograma](CRONOGRAMA.md)**. Quem pega ou termina um item atualiza lá.

## Como trabalhar junto

- **O Claude trabalha direto na `main`.** O GPT/Codex trabalha **na própria branch** (hoje `proto/continuacao-codex`) e abre um pull request; nada do GPT entra na `main` sem revisão.
- Antes de começar, atualize a branch a partir da `main` e leia este arquivo.
- Tudo o que o jogador lê é em **português do Brasil**, em palavras simples. Documentos de design também.
- Regras do mod (SMAPI, i18n, multiplayer, save): `.claude/rules/stardew-modding.md`. Regras de protótipo: `.claude/rules/prototype-code.md`.
- **Não inventar APIs do jogo:** confira no wiki de modding (https://stardewvalleywiki.com/Modding:Index) ou no código do jogo.
- Para compilar o protótipo: `dotnet build` na pasta dele (instala sozinho na pasta `Mods` do jogo; o jogo precisa estar fechado).
