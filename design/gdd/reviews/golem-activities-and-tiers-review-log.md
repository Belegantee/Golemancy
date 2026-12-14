# Review Log — golem-activities-and-tiers.md

## Review — 2026-12-12 — Verdict: NEEDS REVISION
Review mode: lean · Workflow: full
Scope signal: L
Specialists: none (lean)
Blocking items: 4 | Recommended: 6
Summary: O design é coerente e as contas fecham (tiles por carga, golpes por obstáculo, 18 tipos de ação batendo com o registro). O problema é de sincronia: o contrato do cérebro, a coluna de marcos, o cabeçalho e o "Em aberto" ficaram para trás das decisões de 2026-12-10 a 2026-12-12. É uma quick spec, então a falta das 8 seções de GDD não bloqueia; faltam critérios de aceitação.
Prior verdict resolved: First review
Findings:
- [BLOCKING] Tiers / brain-decision-contract.md: o contrato (linhas 76-81, 140) põe A8 no Cobre, árvores no Ferro, máquinas e pesca no Ouro; a spec põe A8 no Ferro, A10 e A12 no Cobre, A13 no Ferro (mergulho) e no Ouro (vara).
- [BLOCKING] Atividades: a coluna "Marco de construção" não bate com os tiers (A10 e A12 do Cobre estão em Alpha, mas o Cobre é do Vertical Slice; A8 e A13 do Ferro em VS e Alpha).
- [BLOCKING] Cabeçalho e Princípio: o status "Approved (2026-11-27)" está velho, e a frase "núcleos raros limitam quantos golens" foi substituída pela construção na Robin (2026-12-01).
- [BLOCKING] Em aberto: o item "Animais e máquinas no ouro" contradiz o corpo (as máquinas agora estão no Cobre).
- [RECOMMENDED] Eficiência: a tabela está cortada pelas notas das linhas 89 e 91; as linhas do Ouro e do Irídio ficam soltas.
- [RECOMMENDED] Atividades: A10 diz "planta mudas", mas a linha do Cobre só cita derrubar; dizer em que tier planta muda.
- [RECOMMENDED] Atividades: a linha 20 diz "nota de lazer acima", mas a nota está abaixo (linha 56).
- [RECOMMENDED] Tiers: o Ouro com "máquinas em grande escala" precisa de um teste explícito contra o Pilar 4 (nunca mais eficiente que o jogador com as ferramentas do tier).
- [RECOMMENDED] Geral: faltam critérios de aceitação testáveis.
- [RECOMMENDED] Regra do upgrade: apontar para a emenda 2 do ADR-0002 (neurônios novos com peso de saída zero).
Reviewed-Content-Hash: design/quick-specs/golem-activities-and-tiers.md 2f89a1e9363055b895dacb8522696ec75de974d6
Reviewed-Content-Hash: design/registry/entities.yaml fbf2cf8fac11425e0a7cde00fd1c9013b5320602
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md fdd0b1677437ed97c7715b880e16a4373c991ada
Reviewed-Content-Hash: design/gdd/game-concept.md 761c6e33023977bfe2838fa5e33fd5f176ce94f4
Reviewed-Content-Hash: design/gdd/systems-index.md 3ddea300281918e4fa4720ff0065b8571880624d
Reviewed-Content-Hash: design/quick-specs/action-risk-and-stamp.md a608accc4ebcbf9eefa914ae7e120832ddb85b86
