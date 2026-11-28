# Brain Decision Contract

> **Status**: Designed (pendente de `/design-review` numa sessão nova)
> **Author**: Christian + Claude
> **Last Updated**: 2026-11-28
> **Last Verified**: 2026-11-28
> **Implements Pillar**: Ensinado por Mim (principal); Mentes Visíveis; Tiers que Importam
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-11-28 (checklist aplicado na própria sessão; observações: Discovery tem entrega fina aqui e depende da prática do sistema 18; sentidos e memória por tier ficam para o GDD de Tiers (27); a vida ociosa precisa continuar como pano de fundo no sistema 22)

## Summary

O contrato de decisão é a camada entre o mundo do Stardew e o cérebro do golem: a cada decisão, gera as ações legais, aplica as travas duras (inclusive "vender só o que foi ensinado"), transforma cada ação em números que carregam o estilo de quem ensinou, deixa a rede dar nota e grava por quê. Para o jogador, é o que faz o golem decidir do jeito que ele mostrou, hesitar quando não tem certeza e parar mostrando o motivo quando não pode agir. Existe porque tudo o que um golem pode aprender passa por aqui, e porque um layout de features que muda sem cuidado apagaria os cérebros salvos.

> **Quick reference** — Layer: `Foundation/Feature` · Priority: `MVP` · Key deps: `Mod Foundation (1), Neural Brain Library (2), Golem Entity (5); provisórias: Area Model (8), Tool Body (9); leves: Demonstration Session (12), Locomotion (7)`

## Overview

O contrato de decisão é a camada que fica entre o mundo do Stardew e o cérebro do golem. Toda vez que um golem precisa decidir o que fazer a seguir, o contrato (1) consulta o mundo por uma interface que não conhece o jogo (`IWorldView`); (2) gera a lista de **ações candidatas legais** naquele instante, aplicando as travas duras (tile fora da área, sem água para regar, item que o jogador nunca ensinou a vender, atividade de um tier que o golem não tem); (3) transforma cada candidato num vetor de números (as *features*), que inclui o que codifica o estilo de quem o ensinou; (4) entrega os vetores à rede, que dá uma nota a cada um; e (5) escolhe e grava um **DecisionRecord** com os candidatos, as notas, a escolha, o que foi cortado e por quê.

O jogador nunca vê o contrato; vê o golem decidir. Mas tudo o que um golem pode aprender passa por aqui: uma ação que não é candidato nunca é escolhida, um estilo que não é feature a rede não consegue pegar, e um layout de features que muda sem cuidado apaga os cérebros salvos. Por isso o contrato é um **gargalo de propósito**: pequeno, estável, coberto por testes e escrito para rodar sem o jogo, de modo que o cérebro inicial seja produzido pelo mesmo código que roda dentro do Stardew. As decisões técnicas por trás dele estão no ADR-0001 (ordem do ciclo e da noite) e no ADR-0002 (a rede e os assemblies `Golemancy.Brain` e `Golemancy.Contract`).

## Player Fantasy

Você ensina um aprendiz e, um dia, ele faz do seu jeito sem você olhar. É isso que o contrato entrega: a sensação de ter mostrado uma coisa a alguém e de reconhecer, de longe, o seu próprio jeito de fazer no que ele faz sozinho.

O momento que importa é pequeno. Depois de dois dias de Modo Seguir, você vê o golem regar o canteiro na mesma ordem em que você sempre rega, da esquerda para a direita, linha por linha, e quando você arruma um canteiro novo ele faz igual ali também. Você não escolheu uma regra numa lista nem configurou nada: você mostrou, e ele pegou. *"Toda habilidade de um golem nasce de algo que você mostrou a ele."* (Pilar 1, *Ensinado por Mim*)

Em volta desse momento, duas certezas menores. Ele hesita de verdade: para um instante diante de dois tiles quase iguais, escolhe, e às vezes escolhe diferente de você (Pilar 2, *Mentes Visíveis*). E ele respeita o que você combinou: nunca vende o que você não ensinou, e quando não pode agir, para e mostra por quê, em vez de agir errado em silêncio (antipilar "NOT vender o que não foi ensinado").

**O que o resto do documento precisa entregar para que isso seja verdade:**
- o estilo tem de caber nas features (Detailed Design, extrator de features);
- a dúvida tem de sair da separação das notas e ficar no `DecisionRecord` (Detailed Design e Formulas);
- cada corte da máscara tem de ter um motivo legível (Detailed Design, máscara e permissões ensinadas).

## Detailed Design

### Core Rules

**1. Quando o golem decide.** Um golem decide quando está ocioso: ao começar o dia, ao terminar ou cancelar uma ação, ao sair do estado travado e depois de esperar. Nunca decide a cada tick e nunca enquanto executa. Quem pede a decisão é o loop de trabalho (17), que também executa a ação escolhida. O contrato só devolve a decisão.

**2. O pipeline de uma decisão**, sempre nesta ordem:
1. **Fotografia.** O `IWorldView` entrega o estado deste golem: posição, tier, reserva de água, bolsa, permissões de venda, área de trabalho e último tile em que agiu.
2. **Geração.** Cada fonte de candidatos ativa (uma por tipo de ação que o tier permite) gera os candidatos brutos.
3. **Máscara.** As travas duras (regra 5) cortam os candidatos ilegais e anotam o motivo.
4. **Poda.** Se sobrarem mais que `max_candidates` (padrão 50), uma poda genérica (regra 7) reduz o conjunto.
5. **Pontuação.** O extrator monta o vetor de features de cada candidato, a rede dá uma nota, e a política transforma as notas em probabilidades (softmax com `temperature`).
6. **Escolha.** O golem sorteia pela probabilidade, grava o `DecisionRecord` e entrega o candidato escolhido ao executor.

**3. `wait` é sempre legal.** O candidato `wait` existe em toda decisão e nunca é cortado, então a rede nunca fica sem opção. Escolher `wait` significa ficar parado por `wait_ticks` e decidir de novo. Se `wait` é o único candidato, o golem está **travado**, e a lista de motivos dos cortes vai para o registro.

**4. Os tipos de ação.** São 18, todos reservados no layout desde o MVP. Só os do MVP têm fonte de candidatos; os demais ficam zerados e nunca aparecem como candidatos.

| Tipo | Atividade | Família (tier) | Alvo | MVP |
|---|---|---|---|---|
| `water` | A1 regar | Pedra | tile de cultura | sim |
| `refill` | A1 encher | Pedra | fonte de água | sim |
| `harvest` | A2 colher | Pedra | tile com cultura madura | sim |
| `deliver` | A3 entregar | Pedra | caixa de envio, um tipo de item | sim |
| `wait` | esperar | todos | o próprio golem | sim |
| `clear_debris` | A4 limpar | Pedra | detrito | reservado |
| `till`, `plant`, `forage`, `haul` | A5 a A8 | Cobre | tile, item | reservado |
| `strike_obstacle`, `plant_tree`, `chop_tree`, `mine` | A9, A10, A14 | Ferro | obstáculo, árvore | reservado |
| `animal_care`, `machine`, `fish` | A11 a A13 | Ouro | animal, máquina, água | reservado |
| `expedition` | A15 | Irídio | destino | reservado |

**5. As travas duras (a máscara).** Cada corte tem **um motivo principal**, de uma lista fechada; vale o primeiro da ordem abaixo. Os motivos são códigos estáveis (nunca texto), e o texto sai na apresentação (ADR-0001).

| # | Motivo | Quando corta | Nível |
|---|---|---|---|
| 1 | `KindNotInTier` | a atividade não está no tier do golem (tabela de dados) | o tipo todo |
| 2 | `NoTargetInArea` | a fonte não achou alvo dentro da área (sem culturas, nada maduro, bolsa vazia) | o tipo todo |
| 3 | `NoWater` | `water` com a reserva em 0 | o tipo todo |
| 4 | `ReserveFull` | `refill` com a reserva cheia | o tipo todo |
| 5 | `BagFull` | `harvest` sem espaço na bolsa | o tipo todo |
| 6 | `NotTaughtToSell` | `deliver` de um tipo de item sem permissão de venda | um candidato |
| 7 | `Unreachable` | não há caminho até o ponto onde o golem fica | um candidato |

- **Regar um tile molhado não é corte.** Continua candidato e a rede aprende a evitar (`is_wasteful` é uma feature). É uma escolha de design, e vale também para os outros erros "possíveis mas ruins".
- Um candidato fora da área nunca é gerado; a área é um filtro de geração, e não um corte.
- `TargetGone` (o alvo não existe mais ou saiu da área) é um 8º motivo, usado **só em invalidação** (regra 8) e fora da ordem da máscara.

**6. Permissões ensinadas (vender só o ensinado).**
- A permissão é **por tipo de item, qualquer qualidade, e por golem**: cada golem aprende a sua.
- Ela nasce quando o Modo Seguir observa o jogador colocando aquele tipo de item na caixa de envio (observação do sistema 11, sessão do 12) com este golem seguindo.
- Só o `deliver` de itens com permissão vira candidato. Os itens sem permissão ficam cortados com `NotTaughtToSell` e o golem **guarda** o que colhe. De bolsa cheia, `harvest` é cortado (`BagFull`), o que leva ao travamento e à dúvida visível.
- A permissão é dado do golem, gravado pela entidade (`golem-entity.md`), e se perde no esquecimento (menu, sistema 25).
- No MVP, a única entrega é a caixa de envio. Destinos em baú entram com o transporte (A8).

**7. Candidatos por tipo e poda.**
- Um tile reservado por outro golem não é gerado para este (a reserva é do loop de trabalho).
- `water`: um por tile de cultura na área, **inclusive os molhados**. `refill`: um por fonte de água alcançável, até as 4 mais próximas, no ponto de acesso mais curto. `harvest`: um por tile com cultura madura. `deliver`: um por tipo de item com permissão presente na bolsa (entrega todas as pilhas daquele tipo).
- Todo candidato guarda o alvo, o ponto onde o golem fica para agir e o **custo em passos**, que vem de uma única busca em largura a partir do golem (a mesma passabilidade da locomoção, sistema 7).
- **Poda genérica** (só se passar de `max_candidates`): os tipos que não são tile (`refill`, `deliver`, `wait`) sempre ficam. Para os tipos de tile, ficam os candidatos que aparecem em **qualquer um de quatro rankings independentes de estilo**: mais perto do golem, mais perto do último tile em que agiu, primeiros em ordem de leitura por linha, primeiros por coluna. O orçamento exato fica em Formulas.

**8. Revalidação na hora de agir.** Quando o golem chega ao ponto da ação (e a cada `revalidate_ticks` enquanto anda), o contrato roda a máscara de novo sobre o candidato escolhido. Se ele deixou de ser legal (outro golem regou, o jogador colheu), a ação é cancelada sem penalidade, o registro anota `Invalidated(motivo)` e uma nova decisão começa. Depois de `max_consecutive_invalidations` (padrão 3) invalidações seguidas, o golem espera `wait_ticks` antes de decidir de novo.

**9. As features e o layout.**
- Cada candidato vira um vetor de `float` de comprimento fixo, com posições nomeadas. O layout v1 tem **cinco blocos**: tipo de ação (18 posições, uma por tipo), candidato (distância, ranks, direção, relação com o último tile), estado do golem (água, bolsa, quanto trabalho falta), **famílias reservadas** dos tiers Cobre, Ferro, Ouro e Irídio (8 posições cada) e posições livres de extensão.
- O **hash do layout** vem do nome e do estado (`used` ou `reserved`) de cada posição, por um hash estável e especificado (ADR-0002). Quem tem hash diferente do salvo cai na política do sistema 6.
- **Posições reservadas começam zeradas e com peso zero na rede.** Assim, liberar uma posição de um tier novo não muda nenhuma decisão até o golem aprender a usar a feature. Isso exige uma operação de criação com máscara de entradas reservadas no `Golemancy.Brain` (ver Open Questions).

**10. As features de estilo (nota C3 do diretor criativo).** Para que o estilo caiba nas features, cada candidato de tile leva: direção relativa ao golem (linha e coluna), distância ao último tile em que agiu, "na mesma linha" e "na mesma coluna" do último, posição na ordem de leitura por linha e por coluna, posição dentro da linha, e distância à fonte de água mais próxima. Os **ranks são calculados sobre todo o conjunto do tipo antes da poda**, para que um tile não mude de posição só porque a poda mudou. Isso cobre os estilos testados no Spike 3 (mais perto, ordem de leitura e zigue-zague).

**11. O `DecisionRecord`.** Cada decisão grava: golem, dia, hora, hash do layout, a lista de candidatos (tipo, alvo, ponto de ação, custo), as notas e probabilidades, a lista de cortes (tipo, candidato se houver, motivo), a escolha, a temperatura, a **separação** (a medida de dúvida, Formulas D1), a origem (`Autonomous`, `ImitationBeside`, `Demonstration`) e, mais tarde, o **resultado** (`Done`, `Invalidated(motivo)`, `Interrupted`, `Failed`). Ele existe em dois níveis: o **leve** (sem features) para tudo, e o **completo** (com as features de todos os candidatos, cerca de 6 KB com 50 candidatos) só para o que o aprendizado vai usar. O tamanho e a duração do log são do `learning-pipeline.md`.

### States and Transitions

**Ciclo de uma decisão** (o contrato é dono):

| Estado | Entra por | Sai para | Quando |
|---|---|---|---|
| Pedida | o loop de trabalho pede | Gerada | sempre |
| Gerada | candidatos brutos prontos | Mascarada | sempre |
| Mascarada | cortes anotados | Escolhida ou **Travada** | se só `wait` sobrou, vai para Travada |
| Escolhida | sorteio feito, registro gravado | Em execução | o executor assume |
| Em execução | o executor recebeu o candidato | Concluída, **Invalidada** ou Interrompida | pelo resultado da ação |
| Travada | só `wait` é legal | Pedida | depois de `wait_ticks`, ou quando o mundo muda (água, bolsa, nova permissão) |

**O golem, do ponto de vista do contrato** (a entidade e o loop de trabalho são donos do estado completo):

| Estado do golem | O contrato faz |
|---|---|
| Ocioso | pode ser chamado para decidir |
| Decidindo | executa o pipeline; nenhuma outra decisão do mesmo golem corre em paralelo |
| Agindo | só revalida o candidato escolhido (regra 8) |
| Travado | entrega a lista de motivos (sistema 24 escolhe qual mostrar) |
| Pausado (menu, conversa, noite) | não decide; a decisão pedida volta quando a pausa acaba |

### Interactions with Other Systems

| Sistema | Fluxo | Dono da interface |
|---|---|---|
| 1 Mod Foundation | O Kernel chama o contrato como sistema `HostOnly`; `ModConfig` e `assets/data` fornecem os valores (tabela de tiers, `max_candidates`, `temperature`) | ADR-0001 |
| 2 Neural Brain Library | `Score` e `Policy` recebem os vetores e devolvem notas e probabilidades; o `BrainState` carrega o hash do layout | ADR-0002 |
| 4 World Query | O contrato **define** o `IWorldView` (no `Golemancy.Contract`); o mod implementa o adaptador do Stardew; o harness implementa um mundo simulado | este GDD |
| 5 Entidade | Entrega identidade, tier, estado e permissões do golem; guarda as permissões e o `BrainState` | `golem-entity.md` |
| 8 Área de trabalho | **Provisório:** `InArea(tile)` e a lista de tiles da área | `work-area.md` |
| 9 Corpo-ferramenta | **Provisório:** reserva de água e capacidade, espaço na bolsa, tier | `farm-tasks.md` |
| 12 Sessão de demonstração | **Provisório:** avisa quando o jogador entregou um tipo de item no Modo Seguir (cria a permissão) | `follow-and-capture.md` |
| 17 Loop de trabalho | Pede `Decide(golem)`, executa o escolhido, devolve o resultado para o registro | `farm-tasks.md` |
| 18 Aprendizado | Lê os registros; usa o **casador** para achar, entre os candidatos do golem, o que corresponde à ação observada do jogador (ação sem correspondência é descartada e contada) | `learning-pipeline.md` |
| 22, 24, 26 | Leem a separação, os cortes e todo o registro | `golem-feedback.md`, `brain-inspector.md` |

**O que o `IWorldView` precisa responder (as perguntas, sem código):** posição e tier do golem; reserva de água e capacidade; conteúdo e espaço livre da bolsa; permissões de venda; os tiles da área; o estado de cada tile de cultura (existe cultura, molhada, madura); se um tile é passável; as fontes de água; a caixa de envio; o último tile em que o golem agiu; se um tile está reservado por outro golem; a hora do dia; a distância de caminhada do golem a qualquer tile.

## Formulas

### D1. Separação das notas e dúvida

A fórmula da separação é definida como:

`separation = s_max − s_med`, com `s_med` a mediana inferior das notas (a nota na posição ⌊(n−1)/2⌋ da lista em ordem crescente, contando de 0)
`doubt = n < 2 ? 0 : clamp(1 − separation / doubt_spread, 0, 1)`

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `s_i` | float | finito | calculated (rede) | nota de cada candidato legal, depois da poda, incluindo `wait` |
| `n` | int | 1 – 50 | calculated | quantidade de candidatos |
| `s_max`, `s_med` | float | finito | calculated | maior nota e mediana inferior |
| `doubt_spread` | float | 0,5 – 10 | data file | diferença de nota que já conta como "segurança total" (padrão 3) |

**Output Range:** `separation` de 0 até sem limite superior; `doubt` de 0 (seguro) a 1 (dúvida total). Com `n = 1` não há escolha e `doubt = 0` (o registro marca `NoChoice`).
**Example:** notas `[4,2; 1,1; 0,9; 0,4; −0,3]` → ordenadas `[−0,3; 0,4; 0,9; 1,1; 4,2]`, mediana 0,9, separação 3,3, `doubt = clamp(1 − 3,3/3) = 0`. Notas `[1,2; 1,1; 1,0; 0,9; 0,8]` → mediana 1,0, separação 0,2, `doubt = 0,93`. Com 2 candidatos, `[2,5; −0,5]` → mediana inferior −0,5, separação 3,0, `doubt = 0`.
**Limites testados:** `n = 0` não existe (`wait` sempre está); `n = 1` dá `doubt = 0` por regra; com `n = 2` a mediana inferior é a pior nota, então a separação é a diferença entre as duas (a mediana superior do protótipo dava sempre separação 0 e dúvida 1, corrigido na revisão da Seção E); `doubt_spread` no mínimo 0,5 evita divisão por zero; as notas são finitas por contrato do ADR-0002, e uma nota não finita faz a decisão cair em `wait` e ser registrada como erro.
**Vieses conhecidos (não corrigidos):** a mediana é calculada sobre o conjunto **podado**, que inclui candidatos distantes de propósito, o que tende a **aumentar** a separação. A medida segue o protótipo; a calibração fica para o primeiro jogável (Open Questions).

### D2. Probabilidade e escolha

`p_i = exp((s_i − s_max)/T) / Σ_j exp((s_j − s_max)/T)`; com `T = 0`, `p` é 1 para a maior nota (empate: o que não é `wait`; depois o de menor custo; depois a ordem de geração)

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `T` (`temperature`) | float | 0 – 2 | data file | temperatura da escolha; 0 = sempre a melhor (padrão provisório 0,35, o valor testado no protótipo; a rede real muda a escala das notas, então confirmar no primeiro jogável) |

**Output Range:** `p_i` em [0, 1], somando 1. Subtrair `s_max` evita estouro de `exp`.
**Example:** notas `[3,0; 2,5; 0,5]` com `T = 0,5` dá `p ≈ [0,727; 0,267; 0,005]`; com `T = 0,1`, `p ≈ [0,993; 0,007; 0]`.
**Limites:** `T` muito alto (2) deixa as probabilidades próximas, e o golem vira quase aleatório; `T = 0` é determinístico. **Esta temperatura é só a da escolha em jogo**; a do treino é de `TrainerSettings` (aprendizado, sistema 18).

### D3. Orçamento da poda

`nontile = refills + delivers` (no máximo 8)
`T_tile = max_candidates − 1 − nontile`
`q = ceil(T_tile / 4)`

Os tipos que não são tile (`refill`, `deliver`) e o `wait` sempre ficam. Dos tipos de tile ficam: os `q` mais perto do golem, os `q` mais perto do último tile, os `q` primeiros em ordem de leitura por linha e os `q` primeiros por coluna. A união é limpa de repetidos; se passar de `T_tile`, saem os mais distantes do golem; se sobrar espaço, entram os próximos mais perto do golem até `T_tile` ou até acabarem os candidatos.

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `max_candidates` | int | 16 – 200 | data file | máximo de candidatos por decisão (padrão 50) |
| `max_refill_sources` | int | 1 – 4 | data file | fontes de água consideradas (padrão 4) |
| `refills` | int | 0 – 4 | calculated | fontes alcançáveis, até `max_refill_sources` |
| `delivers` | int | 0 – 4 | calculated | tipos de item com permissão na bolsa, os 4 maiores se houver mais |

**Output Range:** `T_tile` de 7 (com `max_candidates = 16` e 8 não-tile) a 199.
**Example:** `max_candidates = 50`, 2 fontes e 1 tipo a entregar: `nontile = 3`, `T_tile = 46`, `q = 12`. Num canteiro de 60 tiles, a união dos quatro rankings tem cerca de 30 tiles, e os 16 mais próximos do golem completam 46.
**Limites:** `max_candidates` mínimo 16 garante `T_tile ≥ 7` mesmo com 8 candidatos que não são tile; sem culturas, `T_tile` não é usado; o teto de `refills` e `delivers` (4 cada) mantém `nontile ≤ 8`.

### D4. Normalizações das features

`rank_norm(i, n) = n > 1 ? i / (n − 1) : 0`
`dist_norm = min(steps, d_max) / d_max`
`dir = clamp(delta / dir_scale, −1, 1)`
`far = min(manhattan, 2·dir_scale) / (2·dir_scale)`
`time_frac = clamp((minutos_do_dia − 360) / 1200, 0, 1)` (6:00 a 26:00)

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `d_max` | int | 10 – 100 | data file | passos que contam como "longe" (padrão 40) |
| `dir_scale` | int | 5 – 30 | data file | tiles que saturam a direção e a distância ao último tile (padrão 10) |
| `steps`, `delta`, `manhattan` | int | 0 – mapa | calculated | passos de caminhada, diferença de tile, distância de Manhattan |

**Output Range:** todas em [0, 1], ou [−1, 1] nas direções. Com 1 candidato, `rank_norm = 0`.
**Limites:** `d_max` e `dir_scale` nos mínimos saturam rápido (tudo vira 1) e escondem diferenças; nos máximos, achatam as diferenças perto do golem. Ambos são calibrados contra o tamanho típico de uma área.

### D5. Definição das features do layout v1

83 posições; o hash do layout é um hash estável de `posição:nome:estado`.

| Posições | Bloco | Conteúdo | Estado |
|---|---|---|---|
| 0–17 | Tipo de ação | uma posição por tipo, na ordem da regra 4 | 5 em uso, 13 reservadas |
| 18–34 | Candidato | `is_needed`, `is_wasteful`, `dist_norm`, `dist_rank`, `is_nearest`, `dy`, `dx`, `last_dist`, `same_row_last`, `same_col_last`, `row_rank`, `col_in_row_rank`, `col_rank`, `row_in_col_rank`, `water_src_dist`, `has_last`, `item_fraction` | em uso |
| 35–42 | Estado do golem | `water_frac`, `water_empty`, `water_full`, `bag_frac`, `bag_full`, `work_left_frac`, `any_work`, `time_frac` | em uso |
| 43–74 | Famílias dos tiers | 8 posições cada para Cobre, Ferro, Ouro e Irídio | reservadas |
| 75–82 | Extensão | livres | reservadas |

- `is_needed`: o alvo precisa da ação (água: tile seco; colheita: sempre 1; encher: reserva abaixo do máximo; entregar: 1). `is_wasteful`: regar um tile molhado.
- Os ranks (`dist_rank`, `row_rank`, `col_in_row_rank`, `col_rank`, `row_in_col_rank`) são calculados só sobre os candidatos do mesmo tipo com `is_needed`, **antes da poda**; os demais valem 0.
- `is_nearest`: o menor `steps` entre os candidatos com `is_needed` do tipo. `item_fraction`: o total do tipo de item na bolsa dividido pela capacidade (só em `deliver`).
- `work_left_frac`: candidatos de tile com `is_needed` dividido pelo total de candidatos de tile (`water` e `harvest`); `any_work` é 1 se for maior que 0.

**Parâmetros do layout:** 30 posições em uso e 53 reservadas, então a rede de 16 neurônios escondidos tem cerca de 1.360 parâmetros (contra 497 no Spike 3); o custo cresce proporcionalmente e continua dentro da meta de 0,2 ms por decisão.

**Exigência para o ADR-0002:** para que as posições reservadas **não mudem nenhuma nota** quando forem liberadas, a criação da rede precisa iniciar essas posições com peso zero (a migração do ADR-0002 só zera entradas **novas**). Ver Open Questions.

## Edge Cases

**Decisão e travamento**
1. **Se só `wait` sobrou**: o golem fica travado, o registro leva todos os cortes, e ele espera `wait_ticks` e decide de novo.
2. **Se algo muda enquanto ele está travado (reserva, bolsa, nova permissão de venda)**: ele decide de novo na hora, sem esperar o `wait_ticks`.
3. **Se a rede lança exceção ou devolve nota não finita**: a decisão vira `wait`, o registro marca `Failed` e o erro vai ao log; o isolamento do Kernel (3 falhas seguidas, ADR-0001) cuida do resto.
4. **Se o hash do layout do cérebro difere do atual na hora de decidir**: o contrato recusa pontuar (a migração é do sistema 6, na carga), o golem fica parado e o registro marca `Failed`.
5. **Se mais da metade dos candidatos empata na melhor nota**: a dúvida sai 1 (total). É o esperado para uma rede que ainda não separa os tiles, e raro numa rede treinada.
6. **Se há empate exato de nota**: vale o que não é `wait`, depois o de menor custo, depois a ordem de geração.

**Candidatos e máscara**
7. **Se todos os candidatos de um tipo foram cortados por `Unreachable`**: o motivo do tipo é `Unreachable`, e não `NoTargetInArea`.
8. **Se o golem já está num ponto de ação válido do alvo**: o custo é 0.
9. **Se não há trabalho e a reserva não está cheia**: `refill` continua legal. Preferir `wait` é aprendizado (`any_work = 0`), e ir encher assim mesmo é erro de aprendizado, e não caso de máscara.
10. **Se um tile já foi reservado por outro golem**: ele não é gerado para este (sem motivo de corte). A reserva é do loop de trabalho e é liberada se o dono for interrompido.
11. **Se o local não tem caixa de envio ou ela é inalcançável**: `deliver` é cortado por `NoTargetInArea` ou `Unreachable`.
12. **Se há itens com e sem permissão na bolsa**: só os com permissão viram candidatos. A permissão vale só para o que o golem carrega, nunca para baús ou para o inventário do jogador.
13. **Se a bolsa está cheia de itens sem permissão**: `harvest` é cortado por `BagFull` e `deliver` não oferece nada. O golem trava e mostra dúvida até o jogador ensinar a vender ou esvaziar a bolsa.

**Execução e revalidação**
14. **Se o alvo deixou de existir ou a área foi editada durante o caminho**: a revalidação cancela com `Invalidated(TargetGone)` e uma nova decisão começa.
15. **Se o golem invalida várias vezes seguidas**: depois de `max_consecutive_invalidations` (padrão 3), ele espera `wait_ticks` antes de decidir de novo, para não girar a cada tick.
16. **Se o golem é interrompido (menu, conversa, fim do dia)**: a decisão atual vira `Interrupted`, sem penalidade, e ao voltar começa uma decisão nova, sem retomar a antiga.
17. **Se o mundo muda no meio de uma decisão**: a decisão usa **uma única fotografia**, tirada no passo 1, então é consistente por dentro; a revalidação pega o resto.

**Aprendizado e layout**
18. **Se a ação do jogador não casa com nenhum candidato legal**: o casador devolve "sem correspondência", e o aprendizado a descarta e conta.
19. **Se a ação do jogador era legal mas a poda a cortou**: ela volta ao conjunto de treino de uma decisão `Demonstration`, para a rede ver a escolha que o jogador fez.
20. **Se um registro foi gravado com outro hash de layout**: não se mistura com os atuais. Descarta-se e conta, a menos que a mudança só tenha liberado posições reservadas (zeros), caso em que o registro continua válido.
21. **Se o golem sobe de tier**: o que ele aprendeu fica, as atividades novas começam sem treino (peso zero nas posições liberadas), e os tipos novos só aparecem como candidatos na decisão seguinte.
22. **Se o golem nunca agiu (golem novo, dia novo)**: `has_last = 0` e as features do último tile valem 0.

**Degenerações e vida ociosa**
23. **Laços sem ganho**: nenhum laço dá ganho ilimitado. O pior caso é ir e voltar entre `refill` e `water` sem trabalho, que é desperdício e não vantagem, e a rede aprende a evitar.
24. **Se uma permissão é ensinada uma vez**: ela vale para todas as qualidades daquele tipo de item. Fica como pergunta aberta (permissão por qualidade).
25. **Se o golem escolhe `wait` e não há trabalho (`any_work = 0`, nada a entregar nem a encher)**: o registro marca `NoWork`, e a apresentação (sistema 22) assume a **vida ociosa** (enfeite, sem efeito no mundo). O contrato não decide nem executa nada no mundo nesse tempo, e a próxima decisão vem em `wait_ticks`.

## Dependencies

Todas as dependências abaixo são **duras**, exceto onde marcadas "leve". Os GDDs de 5, 8, 9, 12, 17, 18, 22, 24 e 26 ainda não existem, então a consistência nos dois sentidos está **pendente** nesses documentos.

### Depende de (upstream)

| Sistema | Tipo | O que este documento usa | Dono da interface |
|---|---|---|---|
| 1 Mod Foundation | dura | o Kernel chama o contrato como sistema `HostOnly` (ADR-0001); `ModConfig` e `assets/data` entregam a tabela de tiers e os valores de Tuning Knobs | ADR-0001 |
| 2 Neural Brain Library | dura | `Score`, `Policy` e `BrainState` (ADR-0002); o `Golemancy.Contract` referencia o `Golemancy.Brain`, nunca o contrário. **Exige** a criação com entradas reservadas em peso zero (Open Questions) | ADR-0002 |
| 5 Entidade do golem | dura (pelo adaptador) | identidade, tier, estado, último tile, **onde as permissões de venda e o `BrainState` ficam guardados** | `golem-entity.md` |
| 8 Área de trabalho | dura, provisória | os tiles da área e `InArea(tile)`, mais uma **versão da área** que muda quando ela é editada (invalida decisões, caso 14) | `work-area.md` |
| 9 Corpo-ferramenta | dura, provisória | reserva e capacidade de água, itens e capacidade da bolsa, tier | `farm-tasks.md` |
| 12 Sessão de demonstração | leve, provisória | o aviso "o jogador entregou o item X com este golem seguindo", que cria a permissão. Sem ele o golem simplesmente nunca vende (o padrão seguro) | `follow-and-capture.md` |
| 7 Locomoção | leve | a **mesma função de passabilidade** que o A\* usa. Se divergirem, `Unreachable` e o custo em passos mentem sobre o que o golem consegue andar | `locomotion.md` |

### Dependem deste documento (downstream)

| Sistema | Tipo | O que consome |
|---|---|---|
| 17 Loop de trabalho | dura | `Decide(golem)`; devolve o resultado de cada ação para o registro; dono das reservas de tile |
| 18 Aprendizado | dura | os registros completos, o **casador** de ações do jogador, o hash do layout |
| 19 Pipeline do cérebro inicial | dura | o contrato e a rede num mundo simulado (o mesmo código do jogo) |
| 24 Motivos de travamento | dura (para a função dele) | a lista de cortes e o motivo principal de cada um |
| 22 Expressão do aprendizado | leve | `doubt`, o resultado e a marca `NoWork` |
| 26 Inspetor do cérebro | leve | o registro inteiro (candidatos, notas, cortes, features) |
| 27 Tiers (Vertical Slice) | dura quando chegar | a tabela de tiers e a **liberação** das posições reservadas do layout |
| 30 Agendador global (Vertical Slice) | leve | o orçamento de tempo das decisões (hoje cada decisão custa o necessário, limitada por `max_candidates`) |
| Tarefas futuras (A4 a A15, quick-specs) | dura | cada tarefa nova acrescenta **uma fonte de candidatos** e libera posições reservadas; nenhuma cria um caminho paralelo ao contrato |

### Interfaces provisórias

O que este documento espera dos GDDs que ainda não existem:
- **8:** `AreaTiles()`, `InArea(tile)`, `AreaVersion`.
- **9:** `WaterLeft`, `WaterCap`, `BagItems` (tipo e quantidade), `BagCapacity`, `Tier`.
- **12:** evento `TaughtSell(golemId, itemId)`, só do lado do anfitrião.
- **5:** `GolemId`, `Tier`, leitura e escrita das permissões, `LastActedTile`, armazenamento do `BrainState`.

Quando esses GDDs forem escritos, devem listar este documento como dependente e confirmar ou corrigir estas interfaces.

### Inconsistência a corrigir no índice

O índice diz que o sistema 4 (consulta ao mundo) depende só do 1. Mas o **adaptador do Stardew** do `IWorldView` lê o estado da entidade (5) e do corpo-ferramenta (9). A interface em si depende só do 1; o adaptador depende dos três. A linha do sistema 4 do índice recebe essa nota, sem ciclo (o 5 não depende do 4).

## Tuning Knobs

Os botões ficam em `assets/data/decision.json` (dados de balanceamento, ADR-0001), nunca no `config.json` do jogador. Toda variável `data file` das fórmulas é um botão; as `constant` não são.

| Botão | Padrão | Faixa segura | Aspecto do jogo | Se alto demais | Se baixo demais |
|---|---|---|---|---|---|
| `temperature` | 0,35 *(provisório; valor do protótipo)* | 0 – 2 | quão fielmente ele repete o que aprendeu | acima de ~1 ele vira quase aleatório e os "erros" parecem bug | em 0 é sempre a melhor nota: previsível, sem o "às vezes escolhe diferente" |
| `doubt_spread` | 3 | 0,5 – 10 | com que frequência ele mostra dúvida | quase todo golem parece inseguro, até o treinado | nenhum golem hesita, e a hesitação do pilar *Mentes Visíveis* some |
| `max_candidates` | 50 | 16 – 200 | custo de cada decisão e o que a poda corta | o custo cresce quase linear e pode estourar a meta com 8 golens | a poda corta demais e a escolha de alguns estilos some do conjunto |
| `max_refill_sources` | 4 | 1 – 4 | quantas fontes de água ele considera | (no teto: ocupa até 4 dos 8 lugares dos candidatos que não são tile) | com 1, o jogador não consegue ensinar a preferir uma fonte |
| `d_max` | 40 | 10 – 100 | até onde a distância "importa" | achata as diferenças perto do golem | tudo satura em "longe" |
| `dir_scale` | 10 | 5 – 30 | até onde a direção e a distância ao último tile diferenciam | achata as diferenças perto do golem | direção e proximidade saturam logo, e o estilo fica mais difícil de pegar |
| `wait_ticks` | 60 (1 s) | 10 – 600 | o ritmo do golem ocioso ou travado | demora a notar trabalho novo (mitigado: uma mudança no mundo o acorda, caso 2) | decide demais por segundo e treme |
| `revalidate_ticks` | 30 | 10 – 120 | o quão cedo ele percebe que o alvo mudou | anda até o fim por um alvo que já era | o custo extra de rodar a máscara toda hora |
| `max_consecutive_invalidations` | 3 | 1 – 10 | quando ele desiste e espera | gira muitas vezes antes de esperar | espera ao menor imprevisto |

**Botões que interagem:**
- `max_candidates` e `doubt_spread`: a mediana da dúvida é calculada sobre o conjunto podado (viés conhecido na D1), então mexer num muda o efeito do outro. Calibrar os dois **juntos**, no primeiro jogável.
- `d_max` e `dir_scale`: dependem do tamanho típico de uma área; se as áreas crescem (tiers altos), os dois precisam subir, ou as features saturam.
- `wait_ticks` e `max_consecutive_invalidations`: um valor alto do segundo com um baixo do primeiro faz o golem girar quase a cada tick.
- `temperature` e `doubt_spread`: a dúvida é calculada sobre as notas, **independente** da temperatura. Mas os dois decidem juntos se o golem "parece seguro": mexer só na temperatura muda o que ele faz, sem mudar a dúvida que ele mostra.

**Botões que são de outros documentos (apontados, não duplicados):**
- tabela de atividades por tier: sistema 27 (Tiers) e o quick-spec `golem-activities-and-tiers.md`;
- temperatura e taxa de aprendizado do **treino**, e o tamanho do log de experiência: `learning-pipeline.md` (`TrainerSettings`);
- tamanho da camada escondida e demais hiperparâmetros da rede: `assets/data/brain.json` (ADR-0002);
- orçamento de treino da noite: ADR-0001 (`NightTrainingBudgetMs`, em `ModConfig`).

**Não são botões (constantes de design):** o número de posições do layout (83, muda só por emenda com novo hash), o teto de 4 tipos de item por entrega e a lista de motivos de corte.

## Visual/Audio Requirements

O contrato não desenha nada, mas decide os **eventos** que a apresentação (sistemas 22 e 24) mostra.

| Evento do contrato | O que o jogador vê | Regra do art bible |
|---|---|---|
| Decisão tomada | O golem olha para o alvo antes de andar | 5.3: o olhar vai para a tarefa no trabalho |
| Dúvida alta (`doubt` acima de ~0,55) | Emote vanilla "?" e uma pausa antes de agir, proporcional à dúvida | 1.2, Princípio 1: postura e ritmo antes de número; emotes vanilla antes de qualquer quadro novo |
| Travado | Animação "Travado (murchar)" e o olhar na **causa**: na água se `NoWater`, na bolsa se `BagFull` ou `NotTaughtToSell`, na área se `NoTargetInArea` | 5.3 e 5.4 |
| Invalidado | Uma pausa curta e o emote "..." antes de reorientar | emotes vanilla |
| `NoWork` | A vida ociosa (enfeite) do sistema 22 | 5.4: Idle e Sentar |

- **Sem quadros novos:** tudo reutiliza Idle, Andar e Travado. A hesitação é *timing* e emote, e nunca uma pose nova.
- **O âmbar fica só no núcleo** (Princípio 3): nenhum evento do contrato usa âmbar em VFX ou UI. Quem mapeia a confiança no núcleo é o sistema 22, a partir de `doubt`.
- **Nunca número, barra ou ícone novo** (Princípio 1): o inspetor, que mostra as notas, fica atrás de flag de desenvolvedor e nunca no menu do jogador (nota C8).
- **Áudio:** nenhum no MVP; os cues são do Alpha (sistema 22/áudio).
- **Ativos novos:** nenhum, então não há `/asset-spec` a rodar para este sistema.

## Game Feel

| Alvo | Valor | Medido por |
|---|---|---|
| Custo da decisão (compute) | imperceptível: no máximo 1 ms por decisão, e o golem nunca congela esperando o cérebro (nota C10) | AC-20 |
| Intervalo entre terminar uma ação e começar a próxima (golem seguro, `doubt ≤ 0,15`) | no máximo 0,25 s, sem pausa artificial | playtest |
| Pausa visível de dúvida | de 0 s quando seguro até `hesitate_max` com dúvida total (1,3 s no protótipo; dono: sistema 22) | playtest |
| Reação a uma permissão recém-ensinada | o golem decide de novo no mesmo tick (caso 2) e reage visivelmente em até 0,5 s | playtest |
| Reorientar depois de invalidar | em até 0,5 s, sem tremor | playtest |

A **diferença de ritmo entre novato e mestre** (pausas longas contra ritmo constante) vem da dúvida e é do sistema 22.

## UI Requirements

O contrato não tem tela própria. Ele alimenta três lugares:
- **Menu do golem (25):** mostra as **permissões de venda** por tipo de item (ícone vanilla e nome) e um "esquecer" por item ou todas. Sem números, em texto i18n.
- **Motivos de travamento (24):** lê a lista de cortes do registro e escolhe o que mostrar, em texto diegético.
- **Inspetor (26):** só em modo de desenvolvedor; mostra candidatos, notas, cortes e features.

> **📌 UX Flag — Brain Decision Contract:** este sistema tem requisitos de UI (a lista de permissões no menu do golem e os motivos de travamento). Na fase de Pré-Produção, rode `/ux-design` para cada tela antes de escrever épicos. As histórias de UI devem citar `design/ux/[tela].md`.

## Cross-References

| Este documento referencia | Documento | Elemento | Natureza |
|---|---|---|---|
| os 18 tipos de ação reservados e as famílias por tier | `design/quick-specs/golem-activities-and-tiers.md` | lista de ações e tiers | dado que este documento obedece |
| vender só o ensinado | `design/gdd/game-concept.md` | antipilar "NOT vender o que não foi ensinado" | regra de design |
| as features de estilo | `design/gdd/systems-index.md` | nota C3 do diretor criativo | requisito |
| o ocioso e a vida ociosa | `design/gdd/systems-index.md` | nota C6; sistema 22 | entrega ao sistema 22 |
| o risco de layout salvo | `design/gdd/systems-index.md` | risco "Feature Extractor + Tiers" | mitigação (reservas em peso zero) |
| motivos de travamento | `design/gdd/systems-index.md` | sistema 24 | consumidor |
| a dúvida por separação das notas | protótipo `golemancy-golem-aprendiz` | `doubt_spread = 3`, `temperature = 0,35`, `hesitate_max = 1,3` | valores de partida testados |
| a regra visual | `design/art/art-bible.md` | 1.2, 3.4, 5.3, 5.4 | restrição |
| ordem do ciclo, `HostOnly`, `ModConfig` | `docs/architecture/adr-0001-mod-foundation.md` | Kernel, pipeline da noite | restrição técnica |
| rede, `BrainState`, `Policy`, hash do layout | `docs/architecture/adr-0002-neural-brain-library.md` | `Golemancy.Brain` | restrição técnica |

## Acceptance Criteria

Cada critério traz o preparo no GIVEN, um THEN mensurável e o tipo de evidência: **[Unitário]** (lógica e fórmulas, teste automático), **[Harness]** (mundo simulado, o mesmo código do jogo), **[Integração]** (adaptador real do Stardew) ou **[Playtest]**.

### Regras da Seção C

- **AC-1 (regra 1) [Unitário].** GIVEN um golem executando uma ação, WHEN passam 600 ticks, THEN nenhuma decisão é produzida para ele. GIVEN um golem ocioso, WHEN um pedido chega, THEN sai exatamente uma decisão por pedido.
- **AC-2 (regra 2) [Unitário].** GIVEN um mundo simulado com 20 tiles secos, 1 lago e um golem com água 4/8, WHEN uma decisão roda, THEN um espião confirma os seis passos na ordem (fotografia, geração, máscara, poda, pontuação, escolha) e o `DecisionRecord` traz candidatos, notas, cortes e escolha.
- **AC-3 (regra 3) [Unitário].** GIVEN um mundo em que todo tipo, menos `wait`, é cortado, WHEN uma decisão roda, THEN o conjunto é `{wait}`, a escolha é `wait`, o estado é Travada e o registro lista os motivos principais. Em qualquer mundo, `wait` nunca é cortado.
- **AC-4 (regra 4) [Unitário].** GIVEN o layout v1 e o tier Pedra, THEN há exatamente 18 posições de tipo (5 em uso, 13 reservadas), só existem fontes para `water`, `refill`, `harvest`, `deliver` e `wait`, e `till` nunca aparece como candidato.
- **AC-5 (regra 5) [Unitário].** Um caso por motivo: reserva 0 corta `water` com `NoWater`; reserva cheia corta `refill` com `ReserveFull`; bolsa cheia corta `harvest` com `BagFull`; um tile cercado de pedras gera um candidato `Unreachable`; `till` no tier Pedra dá `KindNotInTier`; sem nada maduro, `harvest` dá `NoTargetInArea`. Com dois motivos aplicáveis, vale o primeiro da ordem da tabela. Um tile de cultura molhado **continua candidato**, com `is_wasteful = 1`.
- **AC-6 (regra 6) [Unitário].** GIVEN 3 tipos de item na bolsa e permissão só para nabo, WHEN uma decisão roda, THEN só há `deliver` de nabo e os outros dois estão cortados com `NotTaughtToSell`. GIVEN nenhuma permissão e a bolsa cheia, THEN o golem trava com `BagFull`. GIVEN o evento `TaughtSell(golem, couve-flor)`, THEN um golem travado decide de novo no mesmo tick e `deliver` de couve-flor aparece. A permissão nunca vale para itens fora da bolsa do golem.
- **AC-7 (regra 7) [Unitário].** GIVEN 60 tiles secos, 2 fontes, 1 tipo a entregar e `max_candidates = 50`, THEN o conjunto tem no máximo 50, contém `wait`, as 2 fontes e a entrega, e inclui os 12 tiles mais próximos do golem, os 12 mais próximos do último tile, os 12 primeiros por linha e os 12 primeiros por coluna. Com 50 candidatos ou menos, não há poda. Um tile reservado por outro golem não é gerado.
- **AC-8 (regra 8) [Unitário].** GIVEN um candidato escolhido cujo alvo o jogador colhe durante o caminho, WHEN passam `revalidate_ticks`, THEN a ação é cancelada, o resultado é `Invalidated(TargetGone)` e uma nova decisão começa. GIVEN 3 invalidações seguidas, THEN o golem espera `wait_ticks` antes de decidir de novo.
- **AC-9 (regra 9) [Unitário].** GIVEN o layout v1, THEN o vetor tem 83 posições (30 em uso, 53 reservadas), o hash é o mesmo em processos diferentes (valor fixo no teste) e liberar uma posição reservada muda o hash. Uma rede criada com as reservadas em peso zero dá as mesmas notas (tolerância 1e-6) antes e depois de a posição ser liberada, com a feature nova diferente de zero.
- **AC-10 (regra 10) [Harness].** GIVEN os professores do Spike 3 (mais perto, ordem de leitura, zigue-zague) e 2 dias de demonstração a partir do cérebro inicial, WHEN o golem decide em 30 dias novos, THEN a concordância é de pelo menos 95% (ordem de leitura) e 85% (zigue-zague). Os ranks calculados antes da poda **não mudam** quando `max_candidates` muda.
- **AC-11 (regra 11) [Unitário].** GIVEN uma decisão com 34 candidatos, THEN o registro leve não tem features, o completo tem 34×83 valores, e o registro faz ida e volta em JSON sem perda, com a origem correta.

### Fórmulas da Seção D

- **AC-12 (D1) [Unitário].** `n = 1` → `doubt = 0`; `n = 2` com `[2,5; −0,5]` → separação 3,0 e `doubt = 0`; `[4,2; 1,1; 0,9; 0,4; −0,3]` → separação 3,3 e `doubt = 0`; `[1,2; 1,1; 1,0; 0,9; 0,8]` → `doubt = 0,93` (±0,01); notas todas iguais → `doubt = 1`; `doubt_spread = 0,5` não divide por zero.
- **AC-13 (D2) [Unitário].** `[3,0; 2,5; 0,5]` com `T = 0,5` → `p ≈ [0,727; 0,267; 0,005]` (±0,001); `T = 0` escolhe a maior nota; empate exato entre `wait` e um tile com `T = 0` escolhe o tile; uma diferença de 1.000 entre notas não gera estouro nem `NaN`.
- **AC-14 (D3) [Unitário].** `max_candidates = 50`, 2 fontes e 1 entrega → `T_tile = 46` e `q = 12`; `max_candidates = 16` com 8 que não são tile → `T_tile = 7`; o total mantido nunca passa de `max_candidates`.
- **AC-15 (D4 e D5) [Unitário].** `rank_norm` com `n = 1` dá 0, e com `n = 5` e índice 2 dá 0,5; `steps = 80` com `d_max = 40` dá `dist_norm = 1`; `time_frac` vale 0 às 6:00, 0,5 às 16:00 e 1 às 26:00.

### Casos de borda que poderiam ir quebrados

- **AC-16 (caso 3) [Unitário].** GIVEN uma rede que lança exceção em `Score`, WHEN o golem decide, THEN a escolha é `wait`, o resultado é `Failed`, o log recebe uma entrada e nenhuma exceção escapa do contrato.
- **AC-17 (caso 4) [Unitário].** GIVEN um cérebro com `LayoutHash` diferente do atual, THEN nenhuma pontuação acontece, o golem fica parado e o registro marca `Failed`.
- **AC-18 (casos 18 e 19) [Unitário].** GIVEN uma ação do jogador legal mas podada, WHEN o registro `Demonstration` é montado, THEN o candidato correspondente entra no conjunto de treino. GIVEN uma ação ilegal, THEN o casador devolve "sem correspondência" e o contador de descartadas sobe 1.
- **AC-19 (caso 25) [Unitário].** GIVEN nenhum trabalho e a reserva não cheia, WHEN o golem escolhe `wait`, THEN o registro traz `NoWork`.

### Entre sistemas e de jogo

- **AC-20 (com 4, 5, 9 e 17) [Integração].** GIVEN o adaptador real num teste de fazenda com 10 culturas secas, um lago e uma caixa de envio, WHEN um golem decide e executa 20 vezes seguidas, THEN nenhuma ação escolhida é ilegal (toda ação passa na máscara na hora de agir) e o tempo médio da decisão fica em no máximo 0,2 ms só no contrato e 1 ms com a fotografia do adaptador, com 50 candidatos.
- **AC-21 (com 2 e 6) [Integração].** GIVEN um golem treinado, salvo e carregado, WHEN o mesmo dia é decidido com a mesma semente, THEN a decisão é idêntica à de antes do salvamento.
- **AC-22 (Pilar 1) [Playtest + log].** GIVEN um golem novo e uma demonstração de 2 dias em ordem de leitura, WHEN ele trabalha sozinho por um dia, THEN pelo menos 18 das suas primeiras 20 regas seguem a ordem de leitura no `DecisionRecord`, e o jogador responde se o golem "parece o meu jeito" (sim ou não, registrado).

### Lacunas e linhas difíceis de testar

- **AC-10 depende de jogadores simulados** consistentes demais, e as features foram escritas conhecendo os estilos (Spike 3). Os limites de 95% e 85% são otimistas; a prova real é o AC-22.
- **AC-20 e AC-21 dependem de sistemas sem GDD** (5, 6, 9, 17), então ficam **provisórios** até esses documentos existirem.
- **A meta de custo do AC-20** continua não verificada até o micro-benchmark só da biblioteca (ADR-0002).
- **Os casos 5, 9 e 23** (comportamento aprendido: empates, ir encher sem trabalho, laços) não viram teste unitário; ficam como pergunta de playtest.

## Open Questions

Como o projeto é um hobby sem prazo, a data de cada pergunta é um **marco**, e não uma data de calendário.

| # | Pergunta | Dono | Resolver antes de |
|---|---|---|---|
| 1 | O ADR-0002 precisa de uma criação de rede com **máscara de entradas reservadas em peso zero** (hoje só a migração zera as novas). Sem isso, liberar uma posição reservada muda as notas. | technical-director, ai-programmer | aceitar o ADR-0002 |
| 2 | Calibrar `temperature` (0,35 do protótipo), `doubt_spread` e `max_candidates` **juntos**, e medir o viés da mediana sobre o conjunto podado. | game-designer, ai-programmer | o primeiro jogável |
| 3 | A permissão de venda deve ser **por qualidade** ou **compartilhada** entre golens do mesmo mestre? Hoje: por tipo de item, qualquer qualidade, por golem. | Christian (game-designer) | `follow-and-capture.md` |
| 4 | Vida ociosa: o enfeite (vagar, sentar, conversar) entra no sistema 22; os hobbies com efeito (limpar, pegar itens, pescar) viram atividades ensinadas, com "tempo livre" ligável, no Vertical Slice. | game-designer, art-director | `golem-feedback.md` |
| 5 | Forma exata do `ISaveParticipant` e do armazenamento das permissões. | lead-programmer | `golem-entity.md` |
| 6 | Assinatura exata do **casador** de ações do jogador (resultado "casou", "ilegal" ou "podado"). | ai-programmer | `learning-pipeline.md` |
| 7 | O registro de **tiles reservados** (qual sistema guarda e como o `IWorldView` o consulta). | gameplay-programmer | `farm-tasks.md` |
| 8 | ~~Corrigir a linha do sistema 4 no índice (o adaptador depende de 5 e 9).~~ **Resolvida em 2026-11-28.** | Claude | — |
