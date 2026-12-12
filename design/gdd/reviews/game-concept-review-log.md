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
