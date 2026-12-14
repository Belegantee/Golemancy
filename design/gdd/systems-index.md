# Systems Index: Golemancy — Golem Aprendiz

> **Status**: Draft
> **Created**: 2026-11-27
> **Last Updated**: 2026-11-27
> **Source Concept**: design/gdd/game-concept.md
> **Gates**: TD-SYSTEM-BOUNDARY CONCERNS → condições incorporadas neste índice (2026-11-27) · PR-SCOPE OPTIMISTIC → ajustes aplicados por decisão do usuário (2026-11-27) · CD-SYSTEMS CONCERNS → aplicadas por decisão do usuário (2026-11-27); ver nota sob Priority Tiers

> **Decisão do usuário (2026-12-12): o protótipo virou o jogo.** O MVP está implementado e testado em `prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/` (não há reescrita em `src/`), e o Vertical Slice já começou ali (tier Cobre, melhoria da casa na Robin). A coluna Status desta tabela é o estado do **documento** de design, não do código: "Not Started" quer dizer que o GDD não foi escrito, mesmo quando o sistema já funciona no mod. A fase do projeto é **Pre-Production**. O que cada sistema já faz no jogo está em `docs/ESTADO-DO-PROJETO.md` e no README do mod.

---

## Overview

Golemancy é um mod de Stardew Valley 1.6 (SMAPI, C#) em que o jogador ensina golens deixando que eles o sigam (Modo Seguir). Um cérebro neural pequeno escolhe entre ações legais e aprende por imitação e prática, e o aprendizado aparece no corpo do golem. O mecanismo central é uma cadeia: **observar o jogador → rotular exemplos → decidir entre candidatos legais → agir com o corpo-ferramenta → aprender com o resultado → mostrar o aprendizado**. Quase todos os sistemas existem para alimentar, restringir ou exibir essa cadeia. Os pilares que governam as prioridades: *Ensinado por Mim* (toda decisão vem de demonstração; primitivas motoras são honestas), *Mentes Visíveis* (o aprendizado aparece no comportamento), *Tiers que Importam* (o material muda o que o golem *pode* aprender) e *Pertence ao Vale* (economia, arte e ritmo vanilla; magia, não tecnologia).

**Sistema não é documento.** Este índice lista **45 sistemas** com as fronteiras pedidas pelo gate TD-SYSTEM-BOUNDARY (contratos pequenos, sem ciclos, testáveis fora do jogo). A coluna *Design Doc* agrupa vários sistemas num mesmo documento, como pediu o gate PR-SCOPE: **13 GDDs, 10 quick-specs (mais o esboço de atividades e tiers), 2 specs de UX e ADRs para a infraestrutura**. Decisão do usuário (2026-11-27): manter o rigor `full`, agrupar os documentos, tratar a infraestrutura só com ADR, especificar as tarefas futuras como quick-specs sobre o contrato comum de tarefa, e **escrever cada documento na hora em que for usado**.

**Ritmo e estimativa (referência, não compromisso):** o usuário dedica de 5 a 10 horas por semana e não tem prazo (hobby). Pela estimativa do produtor, o MVP custa de 13 a 20 semanas de trabalho em tempo integral, e as fusões de documentos cortam parte disso. Nesse ritmo, o MVP leva **algo entre 1 e 2 anos de calendário**. A primeira medida real de velocidade vai substituir este número.

### Os grupos e por que existem

- **Fundação (ADRs: Mod Foundation, Neural Brain Library).** Infraestrutura sem regra de jogo. A *Mod Foundation* é dona do bootstrap, do `ModConfig`, do i18n, do registro de conteúdo (a casinha do golem em `Data/Buildings`, ingredientes e sprites via `AssetRequested`) e da **ordem do `DayEnding`**: o treino termina antes do save. A biblioteca da rede é um assembly isolado, testável sem o jogo.
- **Contrato de decisão (`brain-decision-contract.md`).** É o coração do sistema e o principal gargalo de propósito. Reúne:
  - os tipos (ação, candidato, motivos de corte, layout de features e seu hash);
  - a interface de consulta ao mundo (`IWorldView`), para que a máscara e o extrator rodem sem o Stardew e o harness de teste use o mesmo DLL;
  - o gerador de candidatos com a máscara de travas duras, onde as permissões ensinadas entram como uma das regras;
  - o extrator de features;
  - o tempo de execução do cérebro, que emite o **DecisionRecord** (candidatos, notas, escolhido, cortados com motivo, resultado).
  É de propósito que tudo isso fique num documento só: candidatos e features são projetados juntos, mas não dependem um do outro, porque ambos dependem do contrato de tipos.
- **Seguir e capturar (`follow-and-capture.md`).** O Modo Seguir, a observação de ações em eventos brutos e tipados (regar, colher, guardar num baú, encher água; diff de estado mais prova no jogador, sem Harmony, como validou o Spike 1) e a sessão de demonstração (ordem, `teacherId`, gravação de passos e trechos). **A captura não rotula exemplos**: quem rotula é o casador do contrato, chamado pela sessão; e a área não impede a liberação (S3), o que desfaz o ciclo captura → candidatos → área → captura. Escrito em 2026-12-03 (Designed, aguarda `/design-review`); 📌 UX: mensagens do HUD, a opção `others_can_teach` e "quem ensinou" no menu do golem pedem `/ux-design`.
- **Tarefas de fazenda (`farm-tasks.md`).** O corpo-ferramenta (primitivas honestas por tier, a partir de uma **tabela de tiers desde o MVP**, mesmo só com pedra), a reserva de água, o inventário do golem com a entrega, e o loop de trabalho autônomo. O loop **não depende do aprendizado**: pontua com os pesos atuais e grava DecisionRecords num log. Isso desfaz o ciclo trabalho ↔ aprendizado.
- **Entidade (`golem-entity.md`).** O golem como entidade do mod, desenhada em evento de render e nunca como subclasse de NPC no save. É dona do **modelo de autoridade desde o MVP**: estado, comandos tipados, só o host muda o mundo, registro com ID e ciclo de vida. O MVP já passa pelo mesmo caminho de comando que o multiplayer usará. A persistência é uma **orquestradora** (`ISaveParticipant`): cada sistema serializa o próprio estado, e ela cuida de versão, migração e da política para hash de layout diferente. O primeiro golem do jogador nasce com a fazenda no MVP, morando na casinha inicial do sistema 28; construir mais golens pela Robin é do Vertical Slice.
- **Locomoção (`locomotion.md`).** **Aprendida** (revisão do Pilar 1, 2026-12-01): o golem reconhece se o mestre quer que ele siga, lê a direção e escolhe cada passo. O A* do Spike 2 fica como ferramenta de teste e de comparação. Depende do Spike 4 (locomoção aprendida por imitação dos passos do jogador).
- **Aprendizado (`learning-pipeline.md`).** Rotulagem das demonstrações (com a área provisória; uma ação fora dos candidatos legais é descartada e contada), imitação, prática (REINFORCE ou bandit), a **função de recompensa**, o treino no `DayEnding` com orçamento, e o pipeline offline do cérebro inicial. Aberto para o GDD: se precisa haver um sinal imediato de "entendi" para a mágica não esperar a noite.
- **Área (`work-area.md`).** O **modelo de área com demarcação manual vem primeiro** (o MVP continua jogável se a inferência falhar). A inferência de área e papel só *propõe* dentro desse modelo, e o editor (overlay de giz) edita o modelo. **Atualização 2026-12-04:** a área passa a ser opcional por golem (modo Livre, padrão, ou Na área); no modo livre, o limite é o carimbo "Não mexa" e as regras de bom senso (`design/quick-specs/action-risk-and-stamp.md`).
- **Retorno e apresentação (`golem-feedback.md`).** A expressão do aprendizado (postura, núcleo, emotes, hesitação pela separação das notas), o pipeline de sprites e animação (Seções 5 e 8 do art bible), os motivos de travamento (lidos do DecisionRecord: sem água, bolsa cheia sem baú, fora da área) e o menu do golem. A **expressão não pode ser afinada demais no MVP**: ela é metade da hipótese.
- **Depois do MVP.**
  - **Vertical Slice:** tiers e capacidade; construção pela Robin com a curva de limite (receitas com ingrediente raro, dias de obra); orçamento global de golens ativos; transporte do multiplayer; as tarefas de plantar, arar e transportar como quick-specs; acessibilidade e onboarding como specs de UX.
  - **Alpha:** mina (seguir e expedições, num GDD só), árvores, obstáculos, pesca e áudio como quick-specs.
  - **Full Vision:** "posse do cérebro" (copiar, manias, resetar).

### Análise das relações

- **Gargalos de propósito:** o contrato de ação (3), a consulta ao mundo (4) e o tempo de execução do cérebro com o DecisionRecord (16). São pequenos e estáveis; devem ser fechados primeiro e mudar pouco.
- **Gargalos de risco:** a entidade (5), da qual dependem quase todos os sistemas de mundo, e a observação de ações (11), da qual dependem toda a captura e todo o aprendizado.
- **Risco ao save entre versões:** o layout de features (15) precisa **reservar desde o MVP as posições de todos os tiers**, senão o primeiro tier novo (27) muda o hash e invalida os cérebros salvos. Mitigação alternativa: migração com preenchimento zero na persistência (6).
- **O 30 (orçamento global) é dono do tempo de frame:** a locomoção (7) pede fatias de busca a ele. Meta de referência do TD: menos de 1 ms por frame para todo o sistema com 8 golens.
- **Farmhand ensinando:** no MVP, só o host ensina; `teacherId` existe desde já no 10 e no 12, e o 31 leva as demonstrações do farmhand ao host no Vertical Slice.

---

## Systems Enumeration

| # | System Name | Category | Priority | Status | Design Doc | Depends On |
|---|-------------|----------|----------|--------|------------|------------|
| 1 | Mod Foundation (bootstrap, config, i18n, content registry, ordem do DayEnding) (inferred) | Core | MVP | Not Started | docs/architecture (ADR) | — |
| 2 | Neural Brain Library (assembly isolado) | Core | MVP | Not Started | docs/architecture (ADR) + testes unitários | — |
| 3 | Action & Candidate Contract (inferred) | Core | MVP | Needs Revision | design/gdd/brain-decision-contract.md | — |
| 4 | World Query — IWorldView + adaptador Stardew (inferred) | Core | MVP | Needs Revision | design/gdd/brain-decision-contract.md | 1 (a interface; o adaptador do Stardew também depende de 5 e 9) |
| 5 | Golem Entity, Authority & Registry | Core | MVP | Not Started | design/gdd/golem-entity.md | 1 |
| 6 | Golem Persistence — orquestrador de save (inferred) | Persistence | MVP | Not Started | design/gdd/golem-entity.md | 1, 5 |
| 7 | Learned Locomotion & Following (a rede escolhe cada passo; Spike 4) | Core | MVP | Needs Revision | design/gdd/locomotion.md | 2, 3, 4, 5, 10 |
| 8 | Area Model & Manual Demarcation | Gameplay | MVP | Not Started | design/gdd/work-area.md | 1, 5 |
| 9 | Tool Body, Water Reserve & Golem Inventory | Gameplay | MVP | Not Started | design/gdd/farm-tasks.md | 4, 5, 7 |
| 10 | Follow Mode (Modo Seguir; sinal = falar com o golem) | Gameplay | MVP | Needs Revision | design/gdd/follow-and-capture.md | 5, 7 |
| 11 | Action Observation — eventos brutos do jogador (diff de estado + prova, sem Harmony; diário do anfitrião) | Gameplay | MVP | Needs Revision | design/gdd/follow-and-capture.md | 1, 4 |
| 12 | Demonstration Session | Gameplay | MVP | Needs Revision | design/gdd/follow-and-capture.md | 10, 11 |
| 13 | Chest Consent (o golem nunca vende; baú dos golens e baús excluídos) | Gameplay | MVP | Needs Revision | design/gdd/brain-decision-contract.md | 3, 12 |
| 14 | Candidate Generator & Hard-Rule Mask | Gameplay | MVP | Needs Revision | design/gdd/brain-decision-contract.md | 3, 4, 8, 9, 13 |
| 15 | Feature Extractor | Gameplay | MVP | Needs Revision | design/gdd/brain-decision-contract.md | 3, 4 |
| 16 | Brain Runtime & Decision Record (inferred) | Gameplay | MVP | Needs Revision | design/gdd/brain-decision-contract.md | 2, 14, 15 |
| 17 | Autonomous Work Loop (inclui a imitação ao lado durante o Modo Seguir) | Gameplay | MVP | Not Started | design/gdd/farm-tasks.md | 7, 9, 10, 16 |
| 18 | Learning Pipeline (rotulagem, imitação, ajuste leve na sessão, prática ancorada no estilo, recompensa, treino noturno) | Gameplay | MVP | Not Started | design/gdd/learning-pipeline.md | 1, 2, 12, 14, 15, 16 |
| 19 | Test Harness & Walking Starter (mundo simulado; gera só o treino mínimo de andar; as atividades nascem em branco) | Core | MVP | Not Started | design/gdd/learning-pipeline.md | 2, 4, 14, 15 |
| 20 | Area & Role Inference | Gameplay | MVP | Not Started | design/gdd/work-area.md | 8, 12 |
| 21 | Area Proposal & Editor UI | UI | MVP | Not Started | design/gdd/work-area.md | 8, 20 |
| 22 | Learning Expression (postura, núcleo, emotes, hesitação, ocioso com cara de mente em repouso) | Gameplay | MVP | Not Started | design/gdd/golem-feedback.md | 16, 17 |
| 23 | Golem Animation & Sprite Pipeline | Gameplay | MVP | Not Started | design/gdd/golem-feedback.md | 5, 22 |
| 24 | Stuck Reasons & Notifications | UI | MVP | Not Started | design/gdd/golem-feedback.md | 1, 16 |
| 25 | Golem Menu & Interaction (mínimo no MVP, pelo diálogo com o golem: Seguir, Trabalhar, editar a área, dar nome; mestre, esquecer e voltar ao cérebro em branco) | UI | MVP | Not Started | design/gdd/golem-feedback.md | 5, 8, 13 |
| 26 | Brain Inspector — ferramenta de dev (mínimo no MVP) | Meta | MVP | Not Started | design/quick-specs/brain-inspector.md | 16, 18 |
| 27 | Golem Tiers & Capability Scaling | Progression | Vertical Slice | Not Started | design/gdd/golem-tiers.md | 3, 9, 15 |
| 28 | Golem Construction at Robin & Golem House (receitas, casinha por golem, melhoria da casinha = tier; casinha decorativa, sem interior, base de 4×3 tiles, desenhada a 2×; **no MVP: um golem inicial com a casinha de pedra colada à casa principal, e a Robin muda a casinha de lugar**; construir golens extras fica no Vertical Slice) | Economy | Vertical Slice | Not Started | design/gdd/golem-economy.md | 1, 5 |
| 29 | Construction Economy & Golem Limit Curve (ingredientes raros por tier) | Economy | Vertical Slice | Not Started | design/gdd/golem-economy.md | 27, 28 |
| 30 | Active Golem Budget & Global Scheduler (inferred) | Core | Vertical Slice | Not Started | docs/architecture (ADR) | 7, 17 |
| 31 | Multiplayer & Split-Screen Transport | Core | Vertical Slice | Not Started | design/gdd/multiplayer-sync.md | 5, 12, 17 |
| 32 | Task: Planting & Tilling | Gameplay | Vertical Slice | Not Started | design/quick-specs/task-planting-tilling.md | 9, 14, 17 |
| 33 | Task: Transport & Hauling | Gameplay | Vertical Slice | Not Started | design/quick-specs/task-transport.md | 9, 13, 17 |
| 34 | Accessibility Options (rótulos de competência em texto, etc.) | Meta | Vertical Slice | Not Started | design/accessibility-requirements.md | 22, 25 |
| 35 | Onboarding & Wizard Introduction (inferred) | Narrative | Vertical Slice | Not Started | design/ux/onboarding.md | 10, 28 |
| 36 | Task: Trees & Obstacle Clearing | Gameplay | Alpha | Not Started | design/quick-specs/task-trees-obstacles.md | 9, 17, 27 |
| 37 | Task: Fishing (simulada) | Gameplay | Alpha | Not Started | design/quick-specs/task-fishing.md | 17, 27 |
| 38 | Mine Follow (minerar e carregar, sem combate) | Gameplay | Alpha | Not Started | design/gdd/mines.md | 5, 9, 10 |
| 39 | Mine Expeditions (abstratas) | Gameplay | Alpha | Not Started | design/gdd/mines.md | 6, 17, 38 |
| 40 | Audio Cues (SFX vanilla) | Audio | Alpha | Not Started | design/quick-specs/audio-cues.md | 22 |
| 41 | Brain Ownership: manias elaboradas, copiar cérebros e posse do cérebro | Progression | Full Vision | Not Started | design/gdd/brain-ownership.md | 6, 18, 19, 29 |
| 42 | Task: Debris Clearing (ervas e galhos) | Gameplay | Vertical Slice | Not Started | design/quick-specs/task-debris.md | 9, 14, 17 |
| 43 | Task: Foraging | Gameplay | Vertical Slice | Not Started | design/quick-specs/task-foraging.md | 9, 14, 17 |
| 44 | Task: Animal Care | Gameplay | Alpha | Not Started | design/quick-specs/task-animal-care.md | 9, 17, 27 |
| 45 | Task: Machines (coletar e reabastecer) | Gameplay | Alpha | Not Started | design/quick-specs/task-machines.md | 9, 13, 17, 27 |
| 46 | Golem Proposals & Approval (projetos por tier a partir de hábitos do jogador; prévia no mapa com ✔/✖ e motivo; compra só dentro de plano aprovado) | Gameplay | Alpha | Not Started | design/quick-specs/golem-proposals-and-mood.md | 14, 25, 27, 47, 48 |
| 47 | Valley Outings & Price Knowledge (Cobre+: passeios, lojas, caderninho de preços) | Gameplay | Alpha | Not Started | design/quick-specs/golem-proposals-and-mood.md | 7, 27 |
| 48 | Golem Mood & Likes (ânimo do dia e gostos por atividade; desempate, lazer e tipo de proposta) | Gameplay | Alpha | Not Started | design/quick-specs/golem-proposals-and-mood.md | 17, 22 |

---

## Categories

| Category | Description | Typical Systems |
|----------|-------------|-----------------|
| **Core** | Foundation systems everything depends on | Foundation, rede, contrato de ação, consulta ao mundo, entidade, locomoção, agendador, multiplayer |
| **Gameplay** | The systems that make the game fun | Modo Seguir, captura, máscara, cérebro, aprendizado, área, tarefas, expressão |
| **Progression** | How the player grows over time | Tiers e capacidade, posse do cérebro |
| **Economy** | Resource creation and consumption | Receitas da Robin, curva de limite de golens |
| **Persistence** | Save state and continuity | Orquestrador de save |
| **UI** | Player-facing information displays | Editor de área, avisos de travamento, menu do golem |
| **Audio** | Sound and music systems | Pistas sonoras com SFX vanilla |
| **Narrative** | Story and dialogue delivery | Onboarding e apresentação pelo Mago |
| **Meta** | Systems outside the core game loop | Inspetor do cérebro, acessibilidade |

---

## Priority Tiers

| Tier | Definition | Target Milestone | Design Urgency |
|------|------------|------------------|----------------|
| **MVP** | Required for the core loop to function. Without these, you can't test "is this fun?" | First playable prototype | Design FIRST |
| **Vertical Slice** | Required for one complete, polished area. Demonstrates the full experience. | Vertical slice / demo | Design SECOND |
| **Alpha** | All features present in rough form. Complete mechanical scope, placeholder content OK. | Alpha milestone | Design THIRD |
| **Full Vision** | Polish, edge cases, nice-to-haves, and content-complete features. | Beta / Release | Design as needed |

Contagem por tier: **MVP 26** (em 8 GDDs, 2 ADRs, 1 quick-spec) · **Vertical Slice 11** · **Alpha 7** · **Full Vision 1**. Em 2026-12-05 entraram mais 3 sistemas no Alpha (46 a 48: propostas, passeios, ânimo e gostos).

**Princípio de escopo (decisão do usuário, 2026-11-27):** o golem faz praticamente tudo o que o jogador faz, exceto combate. A lista de atividades e a proposta de qual tier libera cada família estão em `design/quick-specs/golem-activities-and-tiers.md`. **Tier não é marco de construção:** limpar ervas é do golem de pedra, mas só é construído no Vertical Slice.

**Por que cada coisa está onde está:**
- **MVP:** é a cadeia inteira de "seguir → aprender → trabalhar sozinho → mostrar", para regar e colher com o golem de pedra. Sem o contrato de decisão (3, 14, 15, 16) o golem não tem escolha a aprender (*Ensinado por Mim*); sem a expressão (22) a hipótese da mágica não pode ser testada (*Mentes Visíveis*); sem a demarcação manual (8) uma inferência ruim deixaria o MVP injogável.
- **Consentimento dos baús (13)** fica no MVP como uma regra da máscara. Ele substitui as permissões de venda (2026-12-01): o golem **nunca vende** (antipilar), guarda o que colhe num baú, e o jogador escolhe o baú dos golens e exclui os que não quer que eles usem.
- **Inspetor do cérebro (26)** sobe para o MVP em versão mínima de dev: depurar uma rede sem ver features, notas e máscara é trabalhar às cegas.
- **Construção pela Robin (28)** entra no MVP só com a **casinha inicial** (decisão de 2026-12-04): o jogador começa com um golem, que mora numa casinha de pedra colada à casa principal, e a Robin pode mudá-la de lugar. Construir golens extras, melhorar a casinha e a economia de construção são Vertical Slice, junto com a curva de limite (*Pertence ao Vale*: calibrar contra aspersores e Junimos).
- **Multiplayer (31)** no Vertical Slice cuida só do transporte. O **modelo de autoridade já está no MVP** (5).
- **Tarefas além de regar e colher** são quick-specs sobre o contrato de tarefa do `farm-tasks.md`.

> **Creative Director Note** (CD-SYSTEMS CONCERNS, aplicadas 2026-11-27): o MVP precisa testar "um aprendiz que aprende **comigo, do meu jeito**, e eu **vi**", não só "um golem que rega".
>
> **Creative Director Note** (MVP):
> - **C1. Imitação ao lado:** dono = Work Loop (17), em escopo de seguir, mais o Brain Runtime (16). O sinal imediato deixa de ser questão aberta e vira **requisito do primeiro jogável**: numa mesma sessão de Seguir, o comportamento muda pelo que o jogador acabou de mostrar. Ajuste leve na sessão = 18; a técnica é decisão do TD e do ai-programmer.
> - **C2. Critérios do primeiro jogável:** escritos antes de construir (ver "First Playable Criteria"). A fatia mínima do 18 e do 22 que entra no jogável é especificada antes, numa quick-spec.
> - **C3. Fidelidade de estilo é MVP:** o extrator de features (15) precisa de features capazes de codificar estilo (direção relativa, proximidade do último tile, ordem). A prática do 18 é regularizada pela imitação, e o estilo demonstrado precisa sobreviver a N dias de prática. Manias *elaboradas* continuam no 41.
> - **C4. Correção que vence:** o 18 dá peso de recência ou prioridade à demonstração corretiva (uma correção no mesmo tile muda a decisão em até N tentativas). Esquecer e apagar o cérebro (voltar ao em branco) desce para o menu (25).
> - **C5. Vínculo:** o menu (25) mostra o nome do golem e o mestre (de `teacherId`), em texto diegético.
> - **C6. Ocioso:** o 22 é dono de um ocioso que pareça mente em repouso (olhar o canteiro, sentar, olhar o mestre), distinto da hesitação.
> - **C7. Esboço de capacidades por tier** (uma página) antes de fechar o `brain-decision-contract.md`, para reservar o layout de features certo, com o teste "quatro tiers fortes valem mais que cinco fracos". O GDD completo do 27 continua no Vertical Slice.
>
> **Creative Director Note** (Vertical Slice):
> - **C8.** O inspetor (26) fica atrás de flag de dev, nunca no menu do jogador, nunca com o termo "rede neural". Os rótulos de acessibilidade (34) são diegéticos ("Aprendiz / Hábil / Mestre"), nunca percentuais.
> - **C10.** O ADR do agendador (30): um golem esperando a vez de decidir mostra "pensando" ou continua a ação atual, nunca congela.
>
> **Creative Director Note** (Alpha):
> - **C9.** Nas expedições (39) e na pesca (37), o resultado precisa ser função do que e de como aquele golem aprendeu, com um relato visível na volta. Se não der, as expedições são as primeiras candidatas a corte pelo teste de proximidade com os pilares.

---

## Dependency Map

### Foundation Layer (no dependencies)

1. **Mod Foundation** — tudo pluga nele: config, i18n, conteúdo e a ordem do fim do dia.
2. **Neural Brain Library** — matemática pura, sem jogo; testada sozinha.
3. **Action & Candidate Contract** — só tipos e esquema; o vocabulário que a máscara, o extrator, o loop e o aprendizado compartilham.

### Core Layer (depends on foundation)

1. **World Query** — depends on: 1. Torna a lógica testável sem o Stardew.
2. **Golem Entity, Authority & Registry** — depends on: 1. Modelo de autoridade desde o MVP.
3. **Golem Persistence** — depends on: 1, 5. Orquestra os participantes do save; política de hash.
4. **Learned Locomotion & Following** — depends on: 2, 4, 5 (Spike 4).
5. **Area Model & Manual Demarcation** — depends on: 1, 5. Construído antes da inferência.

### Feature Layer (depends on core)

1. **Tool Body, Water Reserve & Golem Inventory** — depends on: 4, 5, 7
2. **Follow Mode** — depends on: 5, 7
3. **Action Observation** — depends on: 1, 4 (alto risco; Spike 1)
4. **Demonstration Session** — depends on: 10, 11
5. **Taught Permissions** — depends on: 3, 12
6. **Candidate Generator & Hard-Rule Mask** — depends on: 3, 4, 8, 9, 13
7. **Feature Extractor** — depends on: 3, 4
8. **Brain Runtime & Decision Record** — depends on: 2, 14, 15
9. **Autonomous Work Loop** — depends on: 7, 9, 10, 16 (não depende do aprendizado; também roda a imitação ao lado no Modo Seguir)
10. **Learning Pipeline** — depends on: 1, 2, 12, 14, 15, 16 (consome o log de experiência)
11. **Test Harness & Walking Starter** — depends on: 2, 4, 14, 15 (mesmo DLL do jogo, mundo simulado; gera só o treino mínimo de andar)
12. **Area & Role Inference** — depends on: 8, 12
13. **Golem Tiers & Capability Scaling** (VS) — depends on: 3, 9, 15
14. **Golem Construction at Robin & Golem House** (VS) — depends on: 1, 5
15. **Construction Economy & Golem Limit Curve** (VS) — depends on: 27, 28
16. **Active Golem Budget & Global Scheduler** (VS) — depends on: 7, 17
17. **Multiplayer & Split-Screen Transport** (VS) — depends on: 5, 12, 17
18. **Task: Planting & Tilling** (VS) — depends on: 9, 14, 17
19. **Task: Transport & Hauling** (VS) — depends on: 9, 13, 17
20. **Task: Trees & Obstacle Clearing** (Alpha) — depends on: 9, 17, 27
    - **Task: Debris Clearing** (VS) — depends on: 9, 14, 17
    - **Task: Foraging** (VS) — depends on: 9, 14, 17
    - **Task: Animal Care** (Alpha) — depends on: 9, 17, 27
    - **Task: Machines** (Alpha) — depends on: 9, 13, 17, 27
21. **Task: Fishing** (Alpha) — depends on: 17, 27
22. **Mine Follow** (Alpha) — depends on: 5, 9, 10 (locais temporários e warp ficam com a entidade)
23. **Mine Expeditions** (Alpha) — depends on: 6, 17, 38

### Presentation Layer (depends on features)

1. **Area Proposal & Editor UI** — depends on: 8, 20
2. **Learning Expression** — depends on: 16, 17
3. **Golem Animation & Sprite Pipeline** — depends on: 5, 22
4. **Stuck Reasons & Notifications** — depends on: 1, 16 (o motivo vem da máscara via DecisionRecord)
5. **Golem Menu & Interaction** — depends on: 5, 8, 13
6. **Accessibility Options** (VS) — depends on: 22, 25
7. **Audio Cues** (Alpha) — depends on: 22

### Polish Layer (depends on everything)

1. **Brain Inspector** — depends on: 16, 18 (mínimo no MVP)
2. **Onboarding & Wizard Introduction** (VS) — depends on: 10, 28
3. **Brain Ownership** (Full Vision) — depends on: 6, 18, 19, 29

---

## Recommended Design Order

Escrever cada documento **na hora em que for usado**. O ponto de decisão real é o **primeiro jogável no jogo real**, depois do passo 7.

| Order | System | Priority | Layer | Agent(s) | Est. Effort |
|-------|--------|----------|-------|----------|-------------|
| 0 | Spikes 1-3 + mini-spike do corpo-ferramenta (captura de regar, colher e guardar no baú; entidade, warp e sync; rede aprendendo a regar no harness com IWorldView; colher e regar sem `Farmer`) | MVP | — | technical-director, gameplay-programmer, ai-programmer | M |
| 1 | ADR: Mod Foundation (1), incl. ordem do DayEnding e registro de conteúdo | MVP | Foundation | technical-director, lead-programmer | S |
| 2 | ADR: Neural Brain Library (2) | MVP | Foundation | technical-director, ai-programmer | S |
| 2b | Esboço de atividades e capacidades por tier (CD C7): `design/quick-specs/golem-activities-and-tiers.md` (aprovado em 2026-11-27) | MVP | — | systems-designer, game-designer | S |
| 3 | Brain Decision Contract (3, 4, 13, 14, 15, 16), com as features de estilo (CD C3) | MVP | Foundation/Feature | game-designer, ai-programmer, lead-programmer | L |
| 4 | Follow & Capture (10, 11, 12) | MVP | Feature | game-designer, gameplay-programmer | M |
| 5 | Farm Tasks — rega primeiro (9, 17) | MVP | Feature | game-designer, gameplay-programmer | M |
| 6 | Golem Entity & Persistence (5, 6, stub do primeiro golem) | MVP | Core | lead-programmer, network-programmer | M |
| 7 | Learned Locomotion (7), depois do Spike 4 | MVP | Core | ai-programmer, gameplay-programmer | L |
| 7b | Quick-spec: fatia do primeiro jogável — o mínimo do 18 (imitação + ajuste leve na sessão) e do 22 (emotes, hesitação, ocioso), mais os critérios abaixo (CD C1, C2) | MVP | — | game-designer, ai-programmer | S |
| — | **Primeiro jogável no jogo:** golem de pedra por comando, Modo Seguir com imitação ao lado, só rega, cérebro em branco + imitação com ajuste leve na sessão, andar aprendido, reabastecimento como regra dura, emotes e ocioso, inspetor mínimo. Jogar e decidir "mágico ou não" pelos critérios abaixo. | MVP | — | — | — |
| 8 | Learning Pipeline (18, 19) | MVP | Feature | ai-programmer, game-designer | M |
| 9 | Work Area (8, 20, 21) | MVP | Core/Feature/Presentation | game-designer, ux-designer | M |
| 10 | Golem Feedback & Presentation (22, 23, 24, 25) | MVP | Presentation | game-designer, art-director, ux-designer | M |
| 11 | Quick-spec: Brain Inspector (26) | MVP | Polish | tools-programmer | S |
| 12 | Golem Tiers (27) | Vertical Slice | Feature | systems-designer, game-designer | M |
| 13 | Golem Economy (28, 29) | Vertical Slice | Feature | economy-designer | M |
| 14 | ADR: Active Golem Budget & Global Scheduler (30) | Vertical Slice | Feature | technical-director, performance-analyst | S |
| 15 | Multiplayer Sync (31) | Vertical Slice | Feature | network-programmer | M |
| 16 | Quick-specs: Planting & Tilling (32), Transport (33), Debris (42), Foraging (43) | Vertical Slice | Feature | game-designer | S |
| 17 | UX: Accessibility (34), Onboarding (35) | Vertical Slice | Presentation/Polish | ux-designer, accessibility-specialist, writer | S |
| 18 | Mines (38, 39) | Alpha | Feature | game-designer, level-designer | M |
| 19 | Quick-specs: Trees & Obstacles (36), Fishing (37), Animal Care (44), Machines (45), Audio Cues (40) | Alpha | Feature/Presentation | game-designer, sound-designer | S |
| 20 | Brain Ownership (41) | Full Vision | Polish | game-designer, systems-designer | M |

### First Playable Criteria

Escritos antes de construir o primeiro jogável (CD C2). O jogável passa se todos forem verdade numa sessão de teste:

1. **Mudança na sessão:** depois de 3 a 5 demonstrações, o golem, ainda no Modo Seguir, passa a regar tiles secos ao lado do jogador que antes ele ignorava.
2. **Estilo reconhecível:** depois de N demonstrações num padrão incomum (por exemplo, regar a fileira da direita para a esquerda, ou pular uma fileira), o golem reproduz o padrão de forma que o jogador reconhece.
3. **Hesitação que se resolve:** o jogador aponta pelo menos um momento de hesitação ("?", pausa) que termina num acerto.
4. **Correção que vence:** re-demonstrar num tile onde o golem errou muda a decisão dele na mesma sessão, ou no máximo no dia seguinte.
5. **Contraste controlado:** o mesmo canteiro, ensinado de dois jeitos a dois golens (ou ao mesmo, com reset), produz comportamentos visivelmente diferentes.

**Sinal de acerto:** um testador, sem explicação, diz algo como "ele está fazendo do jeito que eu fiz". **Sinal de falso positivo:** o golem rega bem desde o primeiro minuto, sem que nenhum critério de 1 a 5 dependa do que foi mostrado. Nesse caso, o cérebro inicial está forte demais para o teste.

---

## Circular Dependencies

Dois ciclos encontrados pelo gate TD-SYSTEM-BOUNDARY, **ambos desfeitos** neste índice:

- **Work Loop (17) ↔ Learning Pipeline (18):** o loop só pontua com os pesos atuais (2 e 16) e grava DecisionRecords num log de experiência; o 18 consome o log no `DayEnding`. O 17 não depende do 18, e a função de recompensa é do 18.
- **Captura (11/12) → Candidatos (14) → Área (20) → Captura:** a captura grava só eventos brutos e tipados; a rotulagem em exemplos acontece no 18, com a área provisória (caixa dos tiles demonstrados). A máscara (14) depende do *modelo* de área (8), não da inferência (20).
- **Acoplamento de projeto, não de dependência:** o gerador de candidatos (14) e o extrator de features (15) dependem ambos do contrato (3) e são projetados juntos, no mesmo documento.

---

## High-Risk Systems

| System | Risk Type | Risk Description | Mitigation |
|--------|-----------|-----------------|------------|
| Action Observation (11) | Technical | Não existe evento "o jogador regou o tile X"; sem captura confiável, a imitação aprende lixo. Guardar no baú usa outro mecanismo (o conteúdo do baú). | Spike 1 (regar, colher, guardar no baú); ADR se for Harmony |
| Golem Entity, Authority & Registry (5) | Technical | Entidade fora do NPC vanilla: warp, troca de local, colisão, sync, split-screen. Quase tudo depende dela. | Spike 2; modelo de comando desde o MVP |
| Area & Role Inference (20) | Design / Technical | Área ou papel deduzidos errado parecem bug. | Demarcação manual primeiro (8); proposta editável; testar offline sobre demonstrações gravadas |
| Learning Pipeline (18) | Design | A imitação pode não convencer; treinar só à noite pode matar a mágica. | Spike 3 (do zero, 2 dias de demonstração dão 99% de concordância com o estilo); o golem só faz o que já viu; sinal imediato pelo repasse da sessão |
| Learned Locomotion & Following (7) | Technical / Design | Andar 100% aprendido (decisão do usuário, 2026-12-01): o golem pode andar torto e travar em cercas por muito tempo, e o custo de decidir cada passo multiplica pelo número de golens. | **Spike 4: SIM no harness (2026-12-01)** — com 40 a 60 passos de fábrica chega em 93% a 94%; a visão por tier (raio 2 a 8) controla o quão desajeitado ele anda; estilo do jogador com 200 a 600 passos; 8,3 µs por passo. Plano B: A* do Spike 2 |
| Feature Extractor (15) + Tiers (27) | Technical | Mudar o layout de features invalida os cérebros salvos dos jogadores. | Reservar as posições de todos os tiers desde o MVP; migração com zero na persistência (6) |
| Tool Body (9) | Technical | Colher e regar por uma entidade que não é um `Farmer`; detectar água para encher. | Mini-spike; conferir na wiki ou no código descompilado, nunca adivinhar assinatura |
| Multiplayer Transport (31) | Technical | Sincronia de muitos golens e demonstrações de farmhands. | Autoridade no 5 desde o MVP; o 31 só transporta |
| Mine Expeditions (39) | Design | Abstrair uma expedição sem parecer trapaça ou loteria. | GDD da mina só no Alpha; validar com a mina instanciada |
| Golem Animation & Sprite Pipeline (23) | Scope | ~600 quadros na visão completa para uma pessoa; o PixelLab normaliza poses. | Esqueleto comum + recolor; posturas por deslocamento; pedra primeiro |

---

## Progress Tracker

| Metric | Count |
|--------|-------|
| Total systems identified | 45 |
| Design docs started | 3 (contrato do cérebro; locomoção, parcial; follow-and-capture, escrito em 2026-12-03, aguarda revisão) |
| Design docs reviewed | 2 (contrato do cérebro: 4 revisões, todas NEEDS REVISION, a última em 2026-12-02; locomoção: 1 revisão, NEEDS REVISION em 2026-12-02) |
| Design docs approved | 0 |
| MVP systems designed | 9/26 |
| Vertical Slice systems designed | 0/11 |

---

## Next Steps

> O acompanhamento do que está pronto fica em [`docs/CRONOGRAMA.md`](../../docs/CRONOGRAMA.md) (2026-12-05). Esta lista guarda só os passos originais.

- [x] Rodar os Spikes 1-3 e o mini-spike do corpo-ferramenta (`/prototype --spike` ou stories de spike)
- [ ] ADRs da Fundação (`/architecture-decision`) — escritos, ainda Proposed
- [x] `/design-system brain-decision-contract` — o primeiro GDD (Needs Revision)
- [ ] `/design-review` em cada GDD concluído
- [ ] Construir e jogar o primeiro jogável no jogo antes dos GDDs do passo 8 em diante
- [ ] `/gate-check systems-design` para sair do estágio Concept
