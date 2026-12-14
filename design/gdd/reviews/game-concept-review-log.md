# Review Log — game-concept.md

## Review — 2026-12-12 — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: economy-designer, ai-programmer, qa-lead, game-designer (via general-purpose; o agente game-designer falhou na partida por permissão de comando), creative-director
Blocking items: 6 | Recommended: 9
Summary: O conceito está de pé e as decisões do usuário (andar aprendido, golem em branco, nunca vende, construção pela Robin) se reforçam; os defeitos são de registro e de coerência interna, não de visão. O Pilar 5 foi aprovado com restrições pelo diretor criativo (Vertical Slice, não travado até o ensaio 2.8d; o grupo decide "quem", o jogador o "o quê" e a ordem; ensinar entre golens = aprender vendo, nunca copiar cérebro).
Prior verdict resolved: First review
Findings:
- [BLOCKING] Pillar 1 / Technical Considerations / Risks: Spike 4 (SIM) e a rede de passo no protótipo não registrados; l.173, 274 e 299 ainda tratam o andar aprendido como pendente ou proibido
- [BLOCKING] Construção pela Robin / Scope Tiers: "sem teto de golens" (l.98) contra "limite de golens ativos" no 1.0 (l.353); falta o freio depois do ano 1 (dinheiro para de frear, ingrediente raro farmável)
- [BLOCKING] Construção pela Robin / MVP: primeiro golem "construído pela Robin (confirmar)" (l.100) contra "o jogador começa com um golem" (l.327, decisão de 2026-12-04)
- [BLOCKING] Pillar 5: reescrever com as restrições do CD (fora do MVP, não travado, sem coordenador em código, ensinar = aprender vendo, jogador dono do o quê/ordem, metas de especialização medidas no 2.8d); corrigir "pilares travados" (l.158)
- [BLOCKING] MVP Definition: hipótese e lista de saída não mensuráveis ("competência útil", "tempo razoável", "94–99% do seu estilo" sem métrica; faltam save, split-screen, i18n, um dia observado, desempenho)
- [BLOCKING] Pillar 4: violado ao pé da letra pelo golem de pedra regando no dia 1; reescrever como "nunca mais eficiente que o equivalente vanilla do mesmo estágio"
- [RECOMMENDED] Estrutura: o documento é conceito, sem as 8 seções de GDD (pendência de forma)
- [RECOMMENDED] Cabeçalho / Next Steps: desatualizados (art bible e spikes já feitos)
- [RECOMMENDED] Construção pela Robin: sem sumidouro contínuo; demolir/vender a casa e o destino do cérebro indefinidos
- [RECOMMENDED] Open Questions: lembretes do protótipo (rega tile já regado; nada a fazer → esperar) viram testes de regressão
- [RECOMMENDED] Design Risks l.288: separar "errar um tile" de "fazer algo fora do que aprendeu"
- [RECOMMENDED] Long-Term Progression: "copiar cérebros" conflita com o Pilar 1 e o núcleo embutido
- [RECOMMENDED] Construção pela Robin l.99: medir o treino para o tier novo aparecer (neurônios novos com peso de saída zero)
- [RECOMMENDED] Technical Risks: subir desempenho (pico com comunicação entre golens) e os riscos do Pilar 5
- [RECOMMENDED] Flow State: definir a janela e os limiares do núcleo (apagado/piscando/firme)
Reviewed-Content-Hash: design/gdd/game-concept.md ea7dfc203b2dcb6e9d9f8efa13a33f451ca13c2f
Reviewed-Content-Hash: design/registry/entities.yaml fbf2cf8fac11425e0a7cde00fd1c9013b5320602
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: docs/CRONOGRAMA.md e4059b6389d88a704fed0649e8269ad0c861023e

### Revisão aplicada — 2026-12-12 (mesma sessão)
Decisões do usuário: freio de longo prazo = ritmo do ingrediente de núcleo (sem teto, sem custo crescente); Pilar 5 com as 7 restrições do CD; Pilar 4 reescrito pelo usuário ("nunca mais eficiente que o jogador com as ferramentas do mesmo tier"; o golem de Pedra pode substituir o aspersor); critérios do MVP com os números dos Spikes 3 e 4 (andar alinhado à meta de 90% do `locomotion.md`, AC-L4, e não aos 93% medidos com visão maior).
Bloqueantes → correção:
- Spike 4 não registrado → Pilar 1, TD item 1, riscos técnicos e Open Questions atualizados (Spikes 1–4 SIM)
- Teto de golens → "limite de golens ativos" do 1.0 renomeado para orçamento de desempenho (sistema 30); freio do ingrediente com ritmo
- Primeiro golem → vem com a fazenda (2026-12-04); Robin a partir do segundo
- Pilar 5 → restrições, status Vertical Slice, prova do ensaio 2.8d com métricas; "pilares travados" corrigido
- MVP sem números → critérios de pronto e lista de saída
- Pilar 4 → reescrito pelo usuário; régua e tabela de inspirações ajustadas
Recomendados aplicados: cabeçalho e Next Steps; "copiar cérebros" retirado; errar dentro vs. fora do aprendido; lembretes do protótipo viram testes; riscos de desempenho e do Pilar 5; crescimento da camada escondida registrado. Corrigido também o "94% a 99% com 1 dia" (o Spike 3 mediu 99% com 2 dias) aqui e no systems-index.
Pendentes (não bloqueiam): 8 seções de GDD (forma); sumidouro contínuo e demolição da casa (viraram Open Questions); janela e limiares do núcleo (ficam no `golem-feedback.md`).
Status: In Review — aguarda re-revisão numa sessão nova. O documento passou de 40 KB (46 KB): a re-revisão lê por seções.

## Review — 2026-12-13 — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: systems-designer, economy-designer, ai-programmer, qa-lead, game-designer (via general-purpose; o agente game-designer falhou de novo na partida por permissão de comando), creative-director
Blocking items: 5 | Recommended: 5
Summary: Os 6 bloqueantes de 2026-12-12 continuam resolvidos. O documento ficou para trás do quick-spec de atividades e tiers, que tomou decisões de pilar (lazer não aprendido, substituir o Automate, nova divisão de tiers) que o conceito não registra. Para corrigir basta sincronizar o texto e o usuário tomar duas decisões; economia, IA e QA vão para os GDDs de sistema.
Prior verdict resolved: Yes (os 6 bloqueantes de 2026-12-12)
Findings:
- [BLOCKING] Pillar 1: exceção do lazer (quick-spec l.56) não registrada; contradiz "nenhum caminho cria atividade nova" (l.171); falta o limite (vontade de fábrica, percebido pelo golem, a rede escolhe os passos, sem risco, sem dinheiro)
- [BLOCKING] Pillar 4 / Inspirations / Anti-Pillars: identidade frente ao Automate (l.251, l.218 contra quick-spec l.46) e aspersor (l.188 contra quick-spec l.40) — decisão do usuário
- [BLOCKING] Pillar 4: régua sem métrica (em quê, por golem; vários golens somando mais que um jogador é permitido e limitado pelo custo de construção?)
- [BLOCKING] Long-Term Progression / MVP / Scope Tiers / Open Questions: tiers desatualizados (l.148, 365, 381, 382, 330); teste do Pilar 3 afrouxado e vara de pesca (exceção ao corpo-ferramenta) não registrados
- [BLOCKING] MVP Definition l.341: "pronto" sem provas (tests/ vazio, production/qa/ inexistente); trocar por "declarado jogável, provas pendentes"
- [RECOMMENDED] Technical Considerations l.290: a emenda 2 do ADR-0002 já existe; l.281 "~7 tipos de tarefa" velho (15 atividades)
- [RECOMMENDED] Technical Considerations: decisão e treino só no host, pesos nunca na rede; "8 golens" é ponto de medida, não teto
- [RECOMMENDED] Core Loop: incluir o "organizar o serviço" do Cobre
- [RECOMMENDED] Design Risks: jogador vira espectador depois do Ouro
- [RECOMMENDED] Pillar 2 / MVP: uma frase dizendo que os 99% medem o fim da jornada, não o caminho
- Para os GDDs de sistema: economia de construção (acúmulo do ingrediente, co-op, item farmável, sumidouro, demolição), Pilar 5/2.8d (canal entre golens, desempate, limiares antes), golem-feedback.md, critérios de QA (máscara do tile molhado, tela dividida, save corrompido, mods de fazenda, orçamento de DayEnding)
Reviewed-Content-Hash: design/gdd/game-concept.md f98292059be72727dfa4d3fc155d499f3de63c8c
Reviewed-Content-Hash: design/registry/entities.yaml fbf2cf8fac11425e0a7cde00fd1c9013b5320602
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: docs/CRONOGRAMA.md 06cb39007b137a4697a3d597073f8bbd856f1258
Reviewed-Content-Hash: design/quick-specs/golem-activities-and-tiers.md 26723ca93c9cce8577a6fe756f9fc6093beb6816

### Revisão aplicada — 2026-12-13 (mesma sessão)
Decisão do usuário: o mod quer **tomar o lugar do Automate**. As outras correções seguem a síntese do diretor criativo.
Bloqueantes → correção:
- Lazer → exceção consciente no Pilar 1, com limites (vontade de fábrica, percebido pelo golem, a rede escolhe os passos, só coisa pequena sem risco nem valor, lazer novo só por decisão no pilar); "nenhum caminho cria atividade de trabalho nova"; o quick-spec aponta para esses limites
- Automate e aspersor → Pilar 4, anti-pilares, Inspirations e perfil do jogador dizem que o mod quer substituir o Automate andando até a máquina; o quick-spec deixa de dizer que o Pedra "não compete com os aspersores"
- Régua do Pilar 4 → por golem: área por golpe, alcance e trabalho por hora de jogo; vários golens somando mais é permitido, com o custo de construir como freio
- Tiers → Core Mechanics, Long-Term, Pilar 3 (família pode começar pequena), corpo-ferramenta (balde e vara), MVP (A3 e lazer A4), Not in MVP, Scope Tiers e Open Questions sincronizados com o quick-spec
- MVP → "declarado jogável, provas pendentes", citando tests/, production/qa/evidence/ e golem-feedback.md
Recomendados aplicados: emenda 2 do ADR-0002 citada como existente; 15 atividades; decisão, treino e pesos só no host; 8 golens como ponto de medida; "organizar o serviço" do Cobre no Core Loop; riscos de espectador e de Automate cedo demais; os 99% medem o fim do aprendizado.
Pendentes para os GDDs de sistema: economia de construção, Pilar 5/2.8d, golem-feedback.md, critérios de QA (lista na entrada acima).
Status: In Review — aguarda nova revisão numa sessão nova.

## Review — 2026-12-13 (terceira) — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: economy-designer, systems-designer, ai-programmer, qa-lead, game-designer (via general-purpose; o agente game-designer falhou de novo na partida por permissão de comando), creative-director
Blocking items: 6 | Recommended: 8
Summary: O conceito se sustenta; os bloqueantes da revisão anterior seguem resolvidos. Ficaram quatro pontos em que o texto se contradizia ou prometia algo que nada segurava (freio de golens, régua do Pilar 4, lazer contra "nasce em branco", anti-pilar de programação sem teste), todos decisão do usuário, e dois erros de fato (andar já medido em 89%, tests/ inexistente).
Prior verdict resolved: Yes (os 5 bloqueantes da revisão anterior de 2026-12-13)
Findings:
- [BLOCKING] Construção pela Robin l.99–101: Fragmento Prismático contra a troca por geodos (golem-lore-e-economia.md l.23); geodos e prismático se farmam, contra a regra do ritmo de 2026-12-12; co-op multiplica; dias de obra eram o único freio real e não estavam declarados
- [BLOCKING] Pillar 4: régua sem jogador de referência; o golem não cansa e passa o jogador num dia inteiro
- [BLOCKING] Pillar 1 / Pillar 5 l.225: lazer contradiz "nasce em branco", guarda sem ensino, junta itens com valor; invariante do Pilar 5 falha com ele
- [BLOCKING] Anti-Pillars l.235: "não é jogo de programação" sem teste de corte
- [BLOCKING] Pillar 1 l.183 / MVP l.365: andar "ainda a medir", mas locomotion.md já mediu 89% (80,5% com sujeira)
- [BLOCKING] MVP l.356: "tests/ está vazio", a pasta não existe (nem production/qa/)
- [RECOMMENDED] MVP: definir "jogável" e "pronto"
- [RECOMMENDED] Unique Hook: frase do que o golem faz que o Automate não faz
- [RECOMMENDED] Pillar 5: "organizar o serviço" (Cobre) contra "jogador é dono da ordem"; teste de desfazer o que o veterano ensinou
- [RECOMMENDED] Long-Term Progression l.149: Pilar 5 não travado usado como objetivo
- [RECOMMENDED] MVP: registrar que as manias não são testadas
- [RECOMMENDED] Market Risks: público do Automate pode recusar golens com custo
- [RECOMMENDED] Construção pela Robin l.96: "golem mais forte que aspersor" (custa ~50 aspersores)
- [RECOMMENDED] Pillar 1: esta revisão vale como a nova passada do diretor criativo
- Para os GDDs de sistema: economia de construção (golens por ano, saturação da fazenda, demolição, mods que encurtam obras), tiers (números da régua, 99% de rega com Pedra lento), contrato (lazer na máscara como a regra 6a, treino em cópia de fundo, demonstrações do farmhand ao host, pico N²), golem-feedback.md (limiares), locomotion.md (decisão sobre os 89%), /qa-plan (tabela AC-MVP com método, amostra, semente, quem confere), ensaio 2.8d (canal entre golens, especialização)
Specialist disagreements: freio (economy: dias de obra seguram; game/systems: nada segura; CD: os dois em partes); tabela AC-MVP no conceito (qa-lead) vs no /qa-plan (CD, adotado)
Reviewed-Content-Hash: design/registry/entities.yaml fbf2cf8fac11425e0a7cde00fd1c9013b5320602
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: docs/CRONOGRAMA.md 06cb39007b137a4697a3d597073f8bbd856f1258
Reviewed-Content-Hash: design/quick-specs/golem-activities-and-tiers.md cf8ae182ecb1e1a7c8b42efcf06a8a8d98a0d56a
Reviewed-Content-Hash: design/quick-specs/golem-lore-e-economia.md 43f5be2ad6c81ee2f1f73f84d9a6ea6458bc6d75
Reviewed-Content-Hash: design/gdd/locomotion.md 0f7c68add74cbe0013b4035ddf7fb8ed3c8e4501
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md c8dd564b3fb55fa33d6c2b650bd960116d2c32ce
(O conceito não foi carimbado: ele foi corrigido na mesma sessão, então a próxima revisão o lê inteiro.)

### Revisão aplicada — 2026-12-13 (mesma sessão)
Decisões do usuário: ingrediente = geodos (e cristais de terra para criar), como em 2026-12-06; sai o Fragmento Prismático e sai a regra do "ritmo do ingrediente" de 2026-12-12; freios = custo e fila de obras da Robin, muitos golens no fim de jogo aceito (contra a recomendação do CD, item próprio do mod). Régua do Pilar 4 continua por hora; o golem pode fazer mais num dia inteiro, aceito (contra a recomendação do CD, fôlego diário). Lazer fixo e declarado (recomendado). Anti-pilar: "nunca escreve uma regra" (recomendado).
Bloqueantes → correção:
- Freio → l.85, 96, 100–101 reescritas (geodos, dois freios declarados, fim de jogo aceito, co-op com uma fila só); Open Questions e novo risco de design ("fazenda inteira de golens no fim de jogo")
- Régua → Pilar 4 diz o jogador de referência (velocidade base, ferramenta do tier, sem parar) e que por dia o golem pode passar o jogador
- Lazer → "nasce em branco para o trabalho" (l.105, 164, 172); lazer assumido como fixo; "itens comuns de pouco valor"; baú nunca é a caixa de envio; implementação no contrato (molde da regra 6a); invariante do Pilar 5 lista o lazer como exceção
- Anti-pilar → teste "mostra, marca no mundo ou dá ✔/✖; nunca escreve uma regra"
- Andar → Pilar 1 e MVP com os 89% / 80,5% medidos, critério ainda não cumprido
- tests/ → "tests/ e production/qa/ ainda não existem"
Recomendados aplicados: jogável vs pronto (e quem decide); frase contra o Automate no Unique Hook; organizar o serviço vira "em aberto" na restrição 4; teste de desfazer na restrição 5; l.149 condicional ao 2.8d; MVP não prova as manias; risco de mercado do Automate; aspersor revisto; Pilar 1 passa pelo CD (Next Steps marcado).
Status: In Review — aguarda nova revisão numa sessão nova. O quick-spec de economia já estava de acordo (não falava em ritmo).

## Review — 2026-12-14 — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer (via general-purpose), economy-designer, systems-designer, ai-programmer, qa-lead, creative-director
Blocking items: 6 | Recommended: 9
Summary: O conceito se sustenta, e as decisões do usuário de 2026-12-13 continuam valendo. Os seis bloqueantes eram frases erradas ou contraditórias, e quase tudo o que os especialistas acharam pertence ao contrato, aos GDDs de tiers e de economia, ao locomotion e ao /qa-plan, não ao conceito.
Prior verdict resolved: Yes (os 6 bloqueantes da terceira revisão de 2026-12-13)
Findings:
- [BLOCKING] Pillar 1 l.184: "o pilar ainda deve passar pelo diretor criativo", mas l.161 e Next Steps dizem que já passou
- [BLOCKING] Pillar 1 l.184 / MVP l.368: os 89% foram com 3.000 passos de treino, não com os 50 de fábrica do AC-L4 (20 passos: 72%); a configuração de Pedra não foi medida
- [BLOCKING] Pillar 1 l.180 / MVP l.378: o lazer "no molde da regra 6a" do contrato não existe (zero menções); o A4 entra no MVP sem contrato
- [BLOCKING] Flow State l.130 contra Pillar 1 l.174: um golem sem afazeres cairia no lazer desde o primeiro minuto, contra "nasce em branco"
- [BLOCKING] Core Loop l.143 / Long-Term l.149: "descobre sozinho uma ordem melhor que a sua" como fato, mas a restrição 4 do Pilar 5 diz que está em aberto
- [BLOCKING] Construção pela Robin l.97: "um golem de Pedra vale uns 50 aspersores" sem base (aspersor custa 2 barras)
- [RECOMMENDED] Next Steps l.433: dois itens na mesma linha
- [RECOMMENDED] MVP l.364: concordância só nas decisões com alvo, com mínimo de alvos por fazenda
- [RECOMMENDED] MVP l.371: pergunta fixa ligada à fantasia ("ele trabalha do seu jeito?")
- [RECOMMENDED] Construção pela Robin l.102: os neurônios novos ainda precisam provar uso (teste A/B); o Pilar 3 se apoia em atividades e sensores
- [RECOMMENDED] Pillar 4 l.199/203: dizer "por golem, por hora"; a régua de verdade é o trabalho por hora
- [RECOMMENDED] l.126/149/201: "tomar o lugar do Automate" → "alternativa viva ao Automate"
- [RECOMMENDED] Construção pela Robin l.101: o espaço da fazenda também freia (um prédio por golem)
- [RECOMMENDED] Design Risks l.318: medir a fração do trabalho do dia feita pelo jogador por ano e "você se sentiu necessário?"
- [RECOMMENDED] MVP: a "mágica" não testa as manias (o game-designer pedia bloqueante; o CD deixou como recomendado)
- Para outros documentos: contrato (seção do lazer com lista fechada, motivo de máscara, só sem candidato de trabalho, nunca conta como demonstração; teste de que nada distribui tarefas; reservas de alvo; treino em cópia noutra thread; diff de estado ignora Automate e outros jogadores; teto de decisões por quadro); desempenho (8/16/30/60 golens com a rede de Irídio; tier dos 8,3 µs); tiers (W = trabalho por hora com água e deslocamento; golpe nunca mais rápido que o jogador; limites da ordem ajustada); economia (4 materiais contra 3 no menu da Robin no quick-spec; ~37 casas ou ~10 golens completos por ano; espaço da fazenda; clonar Pedra contra aprofundar; co-op quem paga e de quem é o golem; BuildDays 0; Irídio no ano 1); locomotion (treino, visão ou meta); golem-feedback.md (limiares); /qa-plan (oráculo, denominador da rega, chuva, sementes separadas, tela dividida, dia completo, custo por quadro); ensaio 2.8d (métricas que não degeneram); registro de entidades (criar entradas)
Specialist disagreements: qa-lead queria a tabela de critérios do MVP no conceito (8 bloqueantes) vs CD manteve no /qa-plan (adotado); game-designer pedia a "mágica" como bloqueante vs CD recomendado; CD continua achando a fila da Robin um freio fraco no fim de jogo (decisão do usuário mantida, medir no GDD de economia)
Reviewed-Content-Hash: design/registry/entities.yaml fbf2cf8fac11425e0a7cde00fd1c9013b5320602
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: docs/CRONOGRAMA.md 06cb39007b137a4697a3d597073f8bbd856f1258
Reviewed-Content-Hash: design/quick-specs/golem-activities-and-tiers.md cf8ae182ecb1e1a7c8b42efcf06a8a8d98a0d56a
Reviewed-Content-Hash: design/quick-specs/golem-lore-e-economia.md 43f5be2ad6c81ee2f1f73f84d9a6ea6458bc6d75
Reviewed-Content-Hash: design/gdd/locomotion.md 0f7c68add74cbe0013b4035ddf7fb8ed3c8e4501
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md c8dd564b3fb55fa33d6c2b650bd960116d2c32ce
Reviewed-Content-Hash: docs/architecture/adr-0002-neural-brain-library.md 025f4ec2d16a60d21b56d2fc2e67f294d457c0b2
(O conceito não foi carimbado: ele foi corrigido na mesma sessão, então a próxima revisão o lê inteiro.)

### Revisão aplicada — 2026-12-14 (mesma sessão)
Decisão do usuário: corrigir os seis bloqueantes; para o início do lazer, adotada a recomendação do CD (só a partir do dia seguinte ao primeiro dia de demonstração de trabalho). Opinião pedida pelo usuário sobre trocar a rede de passo por A*: mantida a rede (conta aproximada ~70 µs por quadro com 100 golens; medir no mod antes de mudar).
Bloqueantes → correção:
- Diretor criativo → frase apagada no Pilar 1
- Andar → Pilar 1 e MVP dizem 3.000 passos, 72% com 20 passos, configuração do AC-L4 não medida e não cumprida até ser
- Lazer no contrato → "ainda não está no contrato", com o que a seção precisa ter; o A4 do MVP depende dela
- Início do lazer → Pilar 1 e Flow State: a partir do dia seguinte à primeira demonstração de trabalho
- Ordem do serviço → Core Loop e Long-Term: ajusta dentro da ordem demonstrada, o ✖ desfaz, em aberto no GDD de tiers
- Aspersores → número apagado; a comparação vai para o GDD de economia
Recomendado aplicado: Next Steps l.433 separado. Os outros recomendados ficam para a próxima passada.
Pendente fora do conceito: a regra do primeiro dia já está na nota "Lazer" do quick-spec de atividades (mesma sessão); falta no mod.
Status: In Review — aguarda nova revisão numa sessão nova.
