# Cronograma — Golemancy

> **O que é:** a lista dos objetivos do projeto, em ordem, com o que já está pronto. Os autores principais são o **Claude** (lidera, trabalha na `main`) e o **GPT/Codex** (trabalha na branch dele). O **Christian** decide e joga.
> **Atualizado em:** 2026-12-12.
> **Como usar:**
> - Quem pega um item escreve o nome na coluna **Quem** e muda para 🟡 no mesmo commit ou PR.
> - Quem termina muda para ✅ e põe a prova em **Onde** (arquivo, PR ou pasta).
> - Item novo entra no marco certo, com a data. Nada sai da lista: o que for cortado fica riscado, com o motivo.
> - Para saber como cada coisa funciona hoje, leia [`ESTADO-DO-PROJETO.md`](ESTADO-DO-PROJETO.md). A ordem e as dependências entre sistemas estão em [`design/gdd/systems-index.md`](../design/gdd/systems-index.md).

**Legenda:** ✅ pronto · 🟡 em andamento ou parcial · ⬜ a fazer · ⛔ bloqueado (diz por quê)

## Marco 0: Provar que a ideia funciona ✅

| # | Objetivo | Situação | Quem | Onde |
|---|---|---|---|---|
| 0.1 | Conceito, pilares e MVP | ✅ | Claude | `design/gdd/game-concept.md` |
| 0.2 | Protótipo no navegador (o golem aprende do seu jeito?) | ✅ PROCEED | Claude | `prototypes/golemancy-golem-aprendiz/` |
| 0.3 | Art bible | ✅ | Claude | `design/art/art-bible.md` |
| 0.4 | Índice de sistemas (48) | ✅ | Claude | `design/gdd/systems-index.md` |
| 0.5 | Spike 1: captar regar, colher e guardar no baú | ✅ SIM | Claude | `prototypes/golemancy-capture-spike-2026-11-27/` |
| 0.6 | Spike 2: golem como entidade do mod | ✅ SIM | Claude | `prototypes/golemancy-entity-spike-2026-11-27/` |
| 0.7 | Spike 3: rede pequena aprende o estilo | ✅ SIM | Claude | `prototypes/golemancy-brain-spike-2026-11-28/` |
| 0.8 | Mini-spike: golem rega e colhe pelo código do jogo | ✅ SIM | Claude | `prototypes/golemancy-toolbody-spike-2026-11-28/` |
| 0.9 | Spike 4: andar aprendido (só no harness) | ✅ SIM | Claude | `prototypes/golemancy-walk-spike-2026-12-01/` |
| 0.10 | Tamanho do sprite no jogo | 🟡 | Claude | `prototypes/golemancy-sprite-scale-2026-12-02/` |

## Marco 1: MVP jogável dentro do Stardew ✅ (com itens do Vertical Slice em andamento)

O mod: [`prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/`](../prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/README.md).

> **Decisão do usuário (2026-12-12): o protótipo virou o jogo.** Ele não é mais descartável: o MVP (o golem de pedra inteiro, itens 1.1 a 1.21) está pronto e testado nele, e o Vertical Slice já começou nele mesmo (golem de cobre, obra da Robin, itens 1.24 a 1.27). A reescrita do zero em `src/` saiu do plano; o Marco 3 agora é organizar este código como o mod de verdade. A fase do projeto passou de Concept para **Pre-Production** (a fase do Vertical Slice).

| # | Objetivo | Situação | Quem | Onde |
|---|---|---|---|---|
| 1.1 | Golem de pedra com arte e animações (parado, andar, regar, colher, água, sentar, travado) | ✅ | Claude | `design/art/pixellab/golem-pedra/` |
| 1.2 | Seguir o jogador e aprender regar, colher, pegar água e guardar no baú | ✅ | Claude | PR #13 |
| 1.3 | Trabalhar sozinho do jeito do jogador, com "?" na dúvida | ✅ | Claude | PR #13 |
| 1.4 | Água nas mãos (8), bolsa (10 itens), travado com motivo | ✅ | Claude | PR #13 |
| 1.5 | Lazer: limpar ervas, galhos e pedrinhas | ✅ | Claude | PR #13 |
| 1.6 | Casa 3×3 ao lado da casa, rotina (sai de manhã, entra às 19h) | ✅ | Claude | PR #13, #14 |
| 1.7 | Conversar com o golem: nome, seguir ou trabalhar, área, o que sabe | ✅ | Claude | PR #13 |
| 1.8 | Marcar a área arrastando, com botão "Pronto" | ✅ | Claude | PR #14 |
| 1.9 | Sons do jogo nas ações | ✅ | Claude | PR #14 |
| 1.10 | Robin mover a casa | ✅ testado no jogo (Christian, 2026-12-08) | Claude | `ModEntry.cs` |
| 1.11 | Avaliar os 5 critérios do primeiro jogável (índice, "First Playable Criteria") e escrever os achados no README do protótipo | 🟡 avaliado pelo código; critério 1 não atendido, 2 a 5 falta jogar | GPT | README do protótipo, PR #15 |
| 1.12 | Andar com a rede de passo do Spike 4, no lugar do A* (opcional no protótipo) | ✅ em uso no protótipo; o golem anda com ela nos testes (2026-12-08) | GPT | `StepPolicy.cs`, PR #15 |
| 1.13 | Primeiro trecho jogável da lore no protótipo (2026-12-06) | 🟡 cena da Robin aprovada; anotações e data da missão corretas no jogo (Christian, 2026-12-08); falta a conclusão ("Depois" abre a conversa normal da Robin: Claude, 2026-12-06) | GPT | `prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/`, PR #16 |
| 1.14 | Pausar o golem ao perder o foco quando o jogo pausa (2026-12-06) | ✅ testado no jogo (2026-12-08) | GPT | `prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/ModEntry.cs` |
| 1.15 | Seleção da arte do golem de cobre (2026-12-06) | ✅ visual estático escolhido; animações futuras | GPT | `design/art/pixellab/golem-cobre/` |
| 1.16 | Gravar os dados do golem só quando o jogo salva (antes gravava na hora e recarregar o dia não desfazia nada) (2026-12-06) | ✅ testado no jogo: recarregar desfaz o dia (2026-12-08) | Claude | `ModEntry.cs` (`WriteData` no `Saving`) |
| 1.17 | Modo livre: o golem trabalha na fazenda toda; a área fica opcional (marcada arrastando, pelo diálogo) e não cresce mais com as demonstrações; o golem não tem mais teclas (2026-12-06) | ✅ testado no jogo: fazenda inteira, pôr e tirar a área (2026-12-08) | Claude | `ModEntry.cs` (`InWork`, `UseArea`) |
| 1.18 | Balões de expressão do golem (12), com teste de tamanho (2026-12-06) | 🟡 arte 32×32 entregue e ligada no protótipo; testado no jogo e aprovado; falta padronizar o conjunto (tamanho, contorno, símbolos) | GPT (arte), Claude (código) | `design/art/pixellab/baloes/conjunto-para-claude/`, `assets/baloes/` |
| 1.19 | "Não mexa" nos baús (botão na tela do baú, decisão do usuário) e trava de risco antes do cérebro (escopo MVP do quick spec) (2026-12-06) | ✅ testado no jogo; botão como a aba do baú do jogo (2026-12-08) | Claude | `ModEntry.cs` (`Locked`, `ApplyLock`, `TryNoTouchButton`) |
| 1.20 | O golem abre, passa e fecha os portões, com o som do jogo (2026-12-06) | ✅ testado no jogo (2026-12-08) | Claude | `ModEntry.cs` (`GateAt`, `CloseGateBehind`) |
| 1.21 | Obstáculo em L: o golem de pedra empaca e chama; você anda com ele no Seguir e ele guarda o caminho inteiro como trilha (balão "aprendeu" ao usar sozinho); regras validadas no simulador (2026-12-08) | ✅ no jogo (2026-12-08): tenta 2 vezes tateando a cerca só um pouco (12 passos), depois pede ajuda com diálogo e marca do destino; a lição termina quando você pisa no quadrado; testado, achou sozinho um portão a 1 casa | Claude | `ModEntry.cs` (`TryAgain`, `FeelAim`, `AskForHelp`, `TrackHelpWalk`), commits 85f3b45 e 45114db |
| 1.22 | Aba dos golens no menu do jogo, igual à aba dos animais: um cartão por golem (2026-12-08) | ⬜ bem para depois: quando todos os golens estiverem prontos (Christian); pode virar a porta de entrada do painel por golem (Marco 2, 2.10–2.11) | livre | — |
| 1.23 | Guardar como trilha também o caminho do "Me siga" comum (hoje só depois de um pedido de ajuda) (2026-12-08) | ⬜ próximo | Claude | `ModEntry.cs` (`TrackHelpWalk`) |
| 1.24 | Golem de cobre no protótipo: balde, arar, plantar, forragear e aprender sem ser chamado (caminhos e lugares de costume) (2026-12-08; 2026-12-10) | 🟡 programado, falta testar no jogo; organizar o serviço espera o simulador | Claude | `design/quick-specs/golem-activities-and-tiers.md` |
| 1.25 | Animações do golem de cobre no PixelLab: 4 estados (sem balde, com balde, balde vazio, carregando), 22 animações e o balde no chão; fazer todas sem perguntar no meio (Christian, 2026-12-08) | ✅ feito no Aseprite (2026-12-10), ligado no mod | GPT | [Pedido](../design/art/pedidos/golem-cobre-animacoes.md) → `design/art/pixellab/golem-cobre/entrega/` |
| 1.26 | Estudo da Robin em 3 dias (eram 14) e a melhoria pedra → cobre na Robin: obra de 2 dias no menu dela, a casa muda de arte e o golem vira de cobre guardando o que aprendeu (2026-12-12) | 🟡 programado, falta testar no jogo | Claude | `ModEntry.cs` (`StudyDays`, `HouseCopperId`, `UpdateTierFromHouse`) |
| 1.27 | Cobre com as funções novas (2026-12-12): derrubar árvores e tirar tocos, abastecer máquinas com o baú encostado, pote de água do bicho (todos os tiers); animação "batendo" do Cobre para as árvores | ⬜ especificado; a animação vem do Christian (Aseprite) | Christian (arte), Claude (código) | `design/quick-specs/golem-activities-and-tiers.md` |

## Marco 2: Design do MVP fechado 🟡

| # | Objetivo | Situação | Quem | Onde |
|---|---|---|---|---|
| 2.1 | Atividades e tiers | ✅ aprovado | Claude | `design/quick-specs/golem-activities-and-tiers.md` |
| 2.2 | Risco das ações, carimbo "Não mexa", modo livre | 🟡 rascunho aprovado; OQ-R1 a R6 abertas | Claude | `design/quick-specs/action-risk-and-stamp.md` |
| 2.3 | Contrato do cérebro (sistemas 3, 4, 13 a 16) | 🟡 escrito, **Needs Revision** | Claude | `design/gdd/brain-decision-contract.md` |
| 2.4 | Locomoção (7) | 🟡 escrito, **Needs Revision** | Claude | `design/gdd/locomotion.md` |
| 2.5 | Modo Seguir e captura (10 a 12) | 🟡 escrito, **Needs Revision** | Claude | `design/gdd/follow-and-capture.md` |
| 2.6 | Tarefas da fazenda (9, 17) | 🟡 rascunho, falta revisão | GPT | `design/gdd/farm-tasks.md` |
| 2.7 | Entidade e save do golem (5, 6) | ⬜ | livre | `design/gdd/golem-entity.md` |
| 2.8 | Aprendizado e harness (18, 19) | 🟡 proposta e ensaio offline prontos; falta revisar a proposta (e dar a ela as 8 seções de GDD) | Codex | [Proposta](../design/gdd/learning-pipeline.md) e [prova](../prototypes/golemancy-navegacao-exploracao-2026-12-06/comparacao-pareada/README.md) |
| 2.8a | Testar alcance e precisão de setas nos cinco tiers (2026-12-07) | ✅ ensaio offline encerrado | Codex | [Resultados](../prototypes/golemancy-navegacao-exploracao-2026-12-06/setas-por-tier/README.md) |
| 2.8b | Progressão por tier: atividades com a área das ferramentas do jogo; andar com memória e visão crescendo (2026-12-08) | 🟡 direção decidida; andar validado no simulador `prototypes/golemancy-progressao-tiers-2026-12-08/` (falta revisão); valores das ferramentas conferidos no código do jogo (2026-12-08) | Claude | `design/quick-specs/golem-activities-and-tiers.md` (Progressão) |
| 2.8c | Como cada golem faz cada coisa: água por tier (balde do Cobre em diante), corpo-ferramenta, dureza, pesca com mergulho e minijogo aprendido, e o Cobre organizando o serviço (2026-12-08) | 🟡 direção decidida e anotada; ensaio do "Cobre organiza o serviço" feito em 2026-12-11 (funciona: com o bagunceiro anda 18 a 33% menos; com professor bom fica com o jeito dele); falta, antes do Ouro, o da rede aprendendo a barrinha da pesca (com vara; o Ferro mergulha e não usa a barrinha). **Nova divisão dos tiers (2026-12-12):** árvores e máquinas com baú encostado descem para o Cobre, pesca no fundo para o Ferro, vara para Ouro e Irídio; pote de água do bicho em todos | Claude | `design/quick-specs/golem-activities-and-tiers.md` ("Como cada golem faz cada coisa") |
| 2.8d | Vários golens numa fazenda grande (usuário, 2026-12-12; Pilar 5, "Os Golens Estão Vivos"): eles se comunicam e **se organizam sozinhos** para dividir o serviço; o mais experiente ensina os mais novos e reparte as tarefas; com a fazenda crescendo, alguns se dedicam a uma coisa só ("este só mexe nas máquinas daqui", "este cuida desta lavoura, aquele da outra parte"). Primeiro um ensaio no simulador, numa fazenda grande, depois no mod | ⬜ depois do Cobre; pede vários golens no mod (Vertical Slice) | livre | — |
| 2.9 | Área de trabalho (8, 20, 21) | ⬜ | livre | `design/gdd/work-area.md` |
| 2.10 | Expressão, animação, travado e diálogo do golem (22 a 25) | ⬜ | livre | `design/gdd/golem-feedback.md` |
| 2.11 | Inspetor do cérebro (26) | ⬜ | livre | `design/quick-specs/brain-inspector.md` |
| 2.12 | Casa inicial e Robin, a parte do MVP (28) | ⬜ | livre | `design/gdd/golem-economy.md` |
| 2.13 | ADR-0001 (base do mod) e ADR-0002 (biblioteca do cérebro): passar de Proposed para Accepted | 🟡 Proposed | Claude | `docs/architecture/` |
| 2.14 | Revisão conjunta dos GDDs e `/gate-check` para sair de Concept | ⬜ | livre | — |

| 2.15 | Lore e economia: centelha de cristal de terra e receitas iniciais (2026-12-06) | ✅ proposta documentada; valores a calibrar | GPT | `design/quick-specs/golem-lore-e-economia.md` |

**Pedido em avaliação (2026-12-05) — painel por golem, MVP (2.10–2.11, sistemas 25–26).** O protótipo já oferece “o que ele já sabe” pelo diálogo. A proposta é abrir “Sobre este golem” pelo mesmo diálogo e mostrar nome, modo, estado ou motivo de bloqueio e atividades observadas, conforme os dados disponíveis. Christian quer visualizar o cérebro do golem durante o jogo. A proposta é mostrar no painel normal, em linguagem simples, o que ele aprendeu e, se esses dados estiverem disponíveis, uma decisão recente e se ele hesitou. O formato gráfico fica em aberto. Pesos, notas, candidatos, cortes e entradas da rede ficam no inspetor técnico do item 2.11, em modo de desenvolvedor. Para verificar no jogo, abrir pelo botão de ação, conferir o golem selecionado antes e depois de uma lição e confirmar que o inspetor técnico só aparece no modo de desenvolvedor.

## Marco 3: O protótipo vira o mod de verdade ⬜

Decisão de 2026-12-12: o código do protótipo é aproveitado e organizado aos poucos, sem parar o Vertical Slice. ~~Código novo, escrito do zero em `src/` a partir dos GDDs~~ (cortado: o protótipo virou o jogo).

| # | Objetivo | Situação | Quem | Onde |
|---|---|---|---|---|
| 3.1 | Mudar o mod para `src/` (manifest com nome e UniqueID definitivos, tirar o aviso "PROTOTYPE") sem perder os saves de teste | ⬜ | livre | — |
| 3.2 | Separar a biblioteca do cérebro (`Brain.cs`, `StepPolicy.cs`) e pôr testes unitários em `tests/` | ⬜ | livre | — |
| 3.3 | Dividir o `ModEntry.cs` (mais de 4.300 linhas) em partes: golem, save, Seguir, captura, trabalho, área, diálogo, Robin | ⬜ | livre | — |
| 3.4 | Atualizar os GDDs para o que o mod já faz e conferir os critérios de aceite jogando | ⬜ | livre | — |

## Depois do MVP (o Vertical Slice já começou no mod; o resto é só a direção)

| Marco | O que entra | Onde está o design |
|---|---|---|
| Vertical Slice | tiers (27), construir golens na Robin (28, 29), limite de golens ativos (30), **vários golens que se organizam entre si** (dividem o serviço, o mais experiente ensina os novos, especialização por lugar ou por máquina; item 2.8d), multiplayer (31), arar e plantar, transportar, limpar, coletar (32, 33, 42, 43), acessibilidade e boas-vindas (34, 35) | `systems-index.md` |
| Alpha | árvores e obstáculos, pesca, mina, animais, máquinas, sons (36 a 40, 44, 45); **propostas com ✔/✖, passeios pelo Vale, ânimo e gostos (46 a 48)**, começando pelo caminho de pedra do golem de Ferro | `design/quick-specs/golem-proposals-and-mood.md` |
| Full Vision | posse e cópia de cérebros (41) | `systems-index.md` |

**Pedido em avaliação (2026-12-05) — painel por golem, Alpha (46–48).** Proposta de ampliar o mesmo painel quando os sistemas produzirem os dados. O sistema 48 fornece ânimo do dia e gostos observados por atividade; a personalidade pode aparecer em palavras simples a partir dos hábitos e gostos demonstrados. Passeios e propostas só entram se os sistemas 47 e 46 fornecerem informações úteis ao jogador. Gostos, ânimo e traços elaborados ainda não estão disponíveis no MVP. Para verificar, abrir a ficha de dois golens com históricos diferentes, conferir a origem de cada informação e omitir dados ainda desconhecidos.

## Fora da lista, mas feito

- Revisão do Pilar 1, "começa em mim, cresce sozinho" (2026-12-05): `game-concept.md`.
- Decisão do risco 3 (2026-12-05): pedra grande e árvore fora da fazenda, sem pedir; árvore dentro da fazenda, só com ✔.
- Simulador offline de dias da fazenda, com os cérebros dos dias 1 e 30 (2026-12-05, GPT): `prototypes/golemancy-day-replay-2026-12-05/`, PR #15.
- Rega também em terra arada vazia, e o golem não atravessa treliças (2026-12-05, GPT): PR #15.
