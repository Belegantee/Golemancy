# Learned Locomotion & Following

> **Status**: In Design → correções da primeira revisão aplicadas em 2026-12-02 (revisão do Codex e `/design-review`: NEEDS REVISION, 7 bloqueantes e 12 recomendados, todos tratados). Falta: a tabela de passabilidade por objeto (L3). Log: `design/gdd/reviews/locomotion-review-log.md`
> **Author**: Christian + Claude
> **Last Updated**: 2026-12-02 (revisão do Codex aplicada)
> **Implements Pillar**: Ensinado por Mim; Mentes Visíveis; Tiers que Importam
> **Origem**: separado do `brain-decision-contract.md` em 2026-12-01 (Open Question 24 do contrato, recomendação do diretor criativo na terceira revisão). O que foi movido: a rede de passo, o orçamento do trajeto (antiga D6), as regras de `Lost` e Perdido, e os critérios de aceite delas. O contrato continua dono do **pipeline** de uma decisão de passo (candidatos, máscara, sorteio e registro) e do invariante de passabilidade (regra 7 do contrato).

## Summary

A locomoção é como o golem anda: ele escolhe **cada passo** com uma rede pequena, a rede de passo, que nasce com um treino mínimo de fábrica e melhora vendo o mestre andar. Para o jogador, é o golem que dá os primeiros passos desajeitados, tropeça perto de cercas, às vezes se perde e pede ajuda, e com o tempo anda pela trilha como o mestre anda. Existe porque um andar roteirizado (um A\* escondido) quebraria a promessa de que tudo o que o golem faz nasce do que ele aprendeu.

> **Pilar (decisão do usuário, 2026-12-08):** a rede de passo escolhe **todo** passo, sempre. Memória de portões, tatear a cerca, planos e habilidades de tier só mudam **para onde a rede mira** (o alvo ou um ponto intermediário); nunca dão o passo no lugar dela, nem como plano B. Só muda se o usuário disser que desiste disso.

> **Quick reference** — Layer: `Core` · Priority: `MVP` · Key deps: `Brain Decision Contract (3, 14–16), Neural Brain Library (2), Golem Entity (5), Follow Mode (10)`

## Overview

Enquanto o golem executa uma ação, ele precisa chegar ao **ponto de ação** (o tile onde fica para agir). Enquanto segue o mestre, precisa ficar perto dele. Nos dois casos, a cada tile ele pede ao contrato uma **decisão de passo**: os candidatos são os quatro vizinhos e ficar parado, a máscara corta os vizinhos intransitáveis, e a rede de passo dá a nota. Este documento define essa rede (o layout das features, o treino de fábrica, o tamanho por tier), o **orçamento do trajeto** que impede o golem de andar para sempre, o detector de "estou preso", o resultado `Failed(Lost)` e o estado **Perdido**, em que o golem para e pede ajuda.

A busca global de caminho existe, mas é só um **sentido**: ela diz à rede de ação se um alvo é alcançável e quão longe está, e mede o progresso de um trajeto. Ela **nunca** move o golem, nem quando ele se perde (condição C2 do diretor criativo).

## Player Fantasy

Você vê o golem novo andar como uma criança que aprendeu a andar ontem: ele chega, mas hesita entre dois caminhos iguais, esbarra numa cerca e contorna, às vezes para e olha em volta. Quando você o leva pela mão (no Modo Seguir) por um trecho difícil, ele anda melhor ali no dia seguinte. E se você sempre anda pela trilha de pedra em vez de pisar na grama, um dia percebe que ele também anda pela trilha.

Quando ele se perde, você **vê**: ele para, olha em volta e mostra "...". Se acontece várias vezes, ele fica parado chamando você. Nunca é teleportado, nunca anda de repente em linha perfeita como um robô. *"Toda habilidade de um golem nasce de algo que você mostrou a ele"* (Pilar 1): andar é a única exceção parcial, porque ele nasce com o treino de fábrica, e ainda assim melhora com o que você mostra.

## Detailed Design

### Core Rules

**L1. Duas redes, e quando a de passo decide.** O golem tem a **rede de ação** (o que fazer; `brain-decision-contract.md`) e a **rede de passo** (cada passo). A rede de passo decide:
- a cada tile, enquanto o golem anda até o ponto de ação da ação em curso (estado Em execução do contrato);
- a cada tile, enquanto segue alguém (estado Seguindo).

Decidir um passo **não** é decidir uma ação: não avança o índice da decisão no dia, não entra na fila de `max_decisions_per_tick` e usa o gerador de passo (contrato, D2). O pipeline de uma decisão de passo é o do contrato (regra 12 do contrato); este documento define o que a rede vê, como ela é treinada e o que acontece quando o andar falha.

**L2. Candidatos, passabilidade e a grade do mapa.**
- **Candidatos:** norte, leste, sul, oeste e ficar parado. A máscara corta só os vizinhos intransitáveis (motivo `Blocked`); ficar parado é sempre legal.
- **A função de passabilidade é deste documento:** um tile é transitável se o jogador vanilla poderia pisar nele sem ferramenta (sem objeto, cerca, árvore, pedra, água ou construção que bloqueie). Os detalhes por tipo de objeto vêm do código do jogo, conferidos antes da implementação (regra "não chutar API"). **A passabilidade no jogo é por personagem** (`TerrainFeature.isPassable(Character)`; sementes de trepadeira, `Crop.raisedSeeds`; portões, `ResourceClump`, móveis, prédios e warps; símbolos conferidos no jogo instalado pela revisão de 2026-12-02): a tabela por tipo de objeto é a Open Question L3, a fechar antes da história do sistema 7. **A grade é refeita a cada decisão de ação** e na revalidação, porque vários desses objetos mudam sem evento do SMAPI (contrato, regra 2).
- **O golem não sai da fazenda no MVP:** tiles de warp (saídas do mapa, portas) são intransitáveis para ele.
- **Desenho e colisão:** a colisão é de 1 tile (o tile em que ele está); o sprite, desenhado a 2× (art bible 1.3), é centrado nesse tile, com a profundidade pela linha dos pés. Quantos ticks um passo leva é a velocidade do golem (sistema 5).
- **A grade cobre o mapa inteiro em que o golem está** (a fazenda), e não só a área de trabalho (correção da terceira revisão do contrato, item 1): fontes de água e baús ficam muitas vezes fora da área, e a busca e o andar precisam chegar até eles. A fotografia do contrato entrega essa grade; o adaptador pode guardá-la em cache com um **número de versão** que muda a cada mudança de passabilidade no mapa (cerca posta, pedra quebrada, objeto colocado).
- **Vizinhança:** só os quatro vizinhos ortogonais, com custo 1 por passo. Se um dia houver diagonais ou custos por tile, a busca do contrato vira um Dijkstra com o mesmo custo.
- **Ponto de ação:** para um alvo de tile (regar, colher), qualquer vizinho ortogonal transitável do alvo (o golem age olhando para o alvo); para uma fonte de água, um tile transitável vizinho da água; para um baú, um tile transitável vizinho do baú. Empate entre pontos de mesmo custo: a ordem de leitura (linha, depois coluna). **Chegar a qualquer ponto de ação válido do mesmo alvo conta como chegar**, e não só ao escolhido na busca (recomendado da revisão de 2026-12-02).
- **O invariante com o contrato** (regra 7 do contrato): a busca global, a máscara de passo e esta regra de ponto de ação usam a **mesma** função de passabilidade, a mesma vizinhança e a mesma grade. Tudo o que a busca diz ser alcançável tem uma sequência de passos legais até lá (AC-25c do contrato).
- **Outros golens, o jogador e NPCs não bloqueiam o golem no MVP:** é uma decisão de design (passar por eles), e não um fato do jogo; a frase anterior, que comparava com o jogador passando por animais, não foi verificada e saiu (revisão de 2026-12-02). Obstáculos que se movem ficam para depois (Open Questions L4).

**L3. O que a rede de passo vê (layout de passo v1).** O layout tem hash e manifesto próprios, com a regra 9 do contrato valendo igual (posições com identificador estável; liberar não muda o hash). O ponto de partida é o do Spike 4:

| Posições | Bloco | Conteúdo |
|---|---|---|
| 0–4 | Movimento | uma posição por candidato (N, L, S, O, parado) |
| 5–6 | Direção ao alvo | `goal_dy`, `goal_dx`: o vetor **em linha reta** do golem ao ponto de ação (ou à pessoa seguida), `clamp(Δ / GOAL_SCALE, −1, 1)` com `GOAL_SCALE` = 32 tiles, uma **constante do layout de passo** (revisão de 2026-12-02, item 5: antes usava o `dir_scale` da rede de ação, que satura em 10 tiles e, sendo botão, mudaria cérebros salvos) |
| 7–9 | Visão | `vis_first_step`, `vis_goal_in_window`, `vis_dist` (os valores em cada caso estão logo abaixo da tabela, "Os valores da visão") |
| 10–12 | Tile de destino | `tile_path`, `tile_bed`, `tile_grass` (o tipo do tile para onde o movimento leva) |
| 13 | Memória | `recent_visits`: quantas vezes o golem passou nesse tile nos últimos 20 passos, dividido por 20 |
| 14–15 | Passo anterior | `prev_same` (1 se repete o passo anterior), `prev_back` (1 se desfaz o passo anterior) |
| 16–17 | Mestre | `lead_dy`, `lead_dx`: a direção do último passo da pessoa seguida (0 fora do Seguir) |
| 18 | Distância do Seguir | `lead_close`: 1 se a distância de Manhattan até a pessoa seguida é no máximo `follow_distance` (L8); 0 fora do Seguir (revisão do Codex de 2026-12-02, recomendado 2) |
| 19–23 | Extensão | reservadas |

> **O golem entende o que tem em volta (decisão do usuário de 2026-12-10, "tirar o robô dele"; testado no protótipo do Stardew e no simulador de caminhada, falta revisão):** o "bloqueado" deixa de ser um tipo só. A leitura de cada tile distingue **sujeira que ele tira agora** (mato, galho, pedrinha; mais tipos por tier: árvores, tocos e pedras grandes só a partir do Ferro, com a regra B4), **cerca** e o que você construiu (nunca mexe, regra B1), **duro** (árvore, toco, pedra grande, minério), **água** e **bloqueio** (o resto). A sujeira que ele tira é **transitável com custo**: entrar nela é parar, tirar (o gesto de pegar no chão, o que sair vai para a bolsa) e seguir; o professor de fábrica conta esse custo como **3 passos** (`DebrisCost`), então atravessa quando o contorno custaria mais. Ele não tira o que tem "não mexa", nem com a bolsa cheia (exceto o mato, que não dá nada), nem o Pedra com água nas mãos. Duas posições da extensão passam a ser usadas: **19** `tile_debris` (1 se o movimento leva a uma sujeira que ele tira) e **20** `debris_around` (quantos dos 4 vizinhos desse tile são sujeira que ele tira, dividido por 4). As demais (21–23) continuam reservadas. A busca de alcance usa a mesma passabilidade (com a sujeira que ele tira), mantendo o invariante da regra 7 do contrato.
>
> **A rede de passo aprende com os seus trajetos no jogo (mesma data):** enquanto ele te segue ou te observa (Cobre, até `WatchRange`), cada passo seu é guardado com o que ele veria em volta naquele momento; um mato que você tirou há pouco ainda conta como sujeira ali. Quando você para (1 s parado, troca de mapa ou 60 passos), o trecho vira lições com o lugar em que você parou como alvo, e a rede treina na hora com o trecho e uma repetição de até 100 passos antigos. Até 600 passos ficam no save e são retreinados sobre a fábrica ao carregar. É assim que ele aprende se você contorna o mato ou limpa o caminho. **Ligar pontos (ideia do usuário, mesmo dia, depois do primeiro teste):** no primeiro dia ele andou em círculos depois de te ver limpar a fazenda indo e voltando; no segundo, com trechos curtos e diretos, melhorou muito. Por isso a lição é só a **ligação** entre onde você saiu e onde parou: as voltas do trecho saem (como nas trilhas), a memória e o passo anterior de cada lição são refeitos sobre o caminho limpo, e um trecho que ainda dá voltas (mais de 1,8 × a distância em linha reta + 4 casas) é um passeio e não vira lição.

> **Seus lugares e suas rotas mais rápidas (decisão do usuário de 2026-12-10, substitui "todo trecho ensina"):** "muitas vezes eu estou só andando em círculos; a ideia é ele aprender olhando os caminhos mais rápidos que eu faço de um ponto até outro". Um **lugar seu** é onde você para (1 s parado); paradas a até 3 casas de um lugar conhecido são esse lugar (até 60 por save, os menos usados saem primeiro). Um trecho só pode ensinar se **começa num lugar seu e termina em outro**: começar e terminar no mesmo lugar, ou ser interrompido (ele deixou de te ver, você trocou de mapa, passou de 200 passos), não ensina. Para cada par de lugares (com sentido, A→B), ele guarda o seu **recorde em tempo real**, porque é o que o jogador sente (um atalho com mato tem menos casas mas custa as limpezas). Um trajeto ensina a rede de passo só se leva **no máximo 10% a mais** que o recorde; um mais rápido vira o recorde novo e uma **trilha** (a rota sem voltas, a partir de 6 casas). Assim a trilha e a lição de passo são a mesma coisa: a sua melhor rota. Registro: `[ROTA]` (primeira rota, rota mais rápida, mais lenta que a melhor, passeio) e `[PASSO] aprendeu sua rota de A a B`. **Simulador (mesmo dia):** com a sujeira no mapa, os números ficaram parecidos com os de antes, exceto no cenário mais apertado (raio 2, mapas com 3 cercas), em que chegar caiu de 89% para 80,5% e "volta atrás" subiu de 15% para 31%; falta investigar antes de virar regra (ver Open Questions).

**Os valores da visão** (revisão do Codex de 2026-12-02, bloqueante 2: antes não estava definido o caso "vê o alvo, mas não vê caminho"):
- **A janela** é o quadrado de tiles com `|dx| ≤ R` e `|dy| ≤ R` em volta do golem. A busca da visão anda só por tiles transitáveis **dentro** da janela.
- **O destino da visão:** se o ponto de ação (ou a pessoa seguida) está dentro da janela, é ele. Se está fora, é o tile da **borda** da janela, alcançável dentro dela, mais perto do alvo em distância de Manhattan (empate: ordem de leitura). É a mesma ideia do `Senses.Vision` do Spike 4.
- **Com caminho até o destino da visão:** `vis_goal_in_window` = 1 se o alvo está na janela, senão 0; `vis_first_step` = 1 em **todo** movimento que é o primeiro passo de algum menor caminho dentro da janela (num empate, todos esses recebem 1), 0 nos outros e em "ficar parado"; `vis_dist` = `min(d, 2·R_max) / (2·R_max)`, com `d` = o comprimento desse menor caminho.
- **Sem caminho até o destino da visão** (o alvo está na janela mas cercado, ou nenhum tile da borda é alcançável): `vis_goal_in_window` como acima, `vis_first_step` = 0 em todos os movimentos e `vis_dist` = 1 ("longe", nunca um valor negativo).
- **Quando o raio cresce, os valores podem mudar de propósito:** uma janela maior pode enxergar um desvio que a menor não enxergava. É isso que "mais sensores" quer dizer. O que não muda é o comprimento do vetor e a escala (`R_max`).

Três exigências, vindas do diretor criativo:
- **A direção ao alvo é geométrica** e **nunca** vem da busca global (condição C2). A rede não recebe o caminho pronto.
- **A visão é local e cresce com o tier sem mudar o layout** (condição C3): o número de features da visão é fixo e não depende do raio `R`, e toda distância da visão é normalizada por `R_max` (8, o raio de Irídio), nunca pelo `R` do tier. Crescer o raio muda **até onde** o golem enxerga, e não o comprimento do vetor, o hash ou a escala do que ele já aprendeu.
- **A visão é um sentido local permitido, e o documento diz isso com honestidade** (condição C2′). Dentro do raio `R`, o golem **enxerga** o menor caminho, como uma pessoa enxerga o chão à sua frente. Isso é percepção, e não habilidade aprendida: perto do alvo, boa parte do andar vem desse sentido. O que a rede **aprende** é o resto: andar quando o alvo está fora da janela (direção geométrica, memória, tipo do tile) e o **estilo** de quem ensinou (preferir a trilha à grama). O AC-L5 mede só esses trajetos, os mais longos que `R`, e compara com uma rede sem a visão (ablação).

**L4. Treino de fábrica.** A rede de passo é a **única** coisa pré-treinada do golem. O harness (sistema 19) a produz com o mesmo código do jogo: imitação de um andador genérico (o menor caminho no mapa inteiro, só no harness), com DAgger (o próprio golem anda e o professor corrige onde ele está), por `factory_steps` passos rotulados (padrão 50). **Referência do Spike 4**, que não é prova de que o padrão passa (revisão do Codex, recomendado 1): com **visão de raio 4**, 40 e 60 passos chegaram em 93% e 94% dos trajetos (execuções E1/E2 do `results.txt`); com raio 2 e 3.000 passos, 89% (E3). O código do spike tinha 19 entradas e sorteio a 0,35; o layout de passo v1 tem 24 posições, raio 2 em Pedra, 50 passos e a maior nota. A configuração de Pedra ainda precisa ser medida (AC-L4). O arquivo de fábrica vai com o mod (ADR-0002, emenda 2). Apagar o cérebro do golem (contrato, regra 5a) volta a rede de passo ao arquivo de fábrica. **Reprodutível** (recomendado da revisão): os mapas, as sementes, a mistura de DAgger, a taxa de aprendizado, as épocas e os valores de `follow_distance` do treino de fábrica são dados versionados, e a especificação fica no `learning-pipeline.md`. **No treino da noite**, uma parte dos exemplos (proposta: 20%) é repetida do treino de fábrica, para que aprender o estilo do mestre (exemplos sem ninguém a seguir) não faça o golem esquecer como seguir.

**L5. Escolha do passo.** Pela maior nota por padrão (`step_temperature = 0`). Empate: ficar parado perde; depois a ordem N, L, S, O. Com `step_temperature > 0`, o sorteio usa o gerador de passo do contrato (D2).

**L6. O trajeto tem limite.** O Spike 4 falha em 6% a 7% dos trajetos, então andar aprendido precisa de um fim (decisão do usuário, Q2):
- **Um trajeto é uma ação:** começa quando a ação escolhida começa a andar e acaba quando o golem chega ao ponto de ação ou a ação termina por outro motivo. O alvo e o ponto de ação não mudam durante o trajeto. **Custo 0** (o golem já está num ponto de ação) **não é trajeto**: não há orçamento nem detector, e a ação executa na hora.
- **Orçamento:** no início do trajeto, `orçamento = max(ceil(trip_slack · custo), custo + trip_slack_min)` (Formula L-F1), com `custo` = os passos da busca do contrato. O orçamento nunca é reiniciado no mesmo trajeto.
- **Detector de preso** (revisto na revisão de 2026-12-02, item 3): mede o progresso pela **menor distância já alcançada** no trajeto (`melhor`, um mínimo corrido) **ou por tile novo**. Um passo conta como "sem progresso" só se ele **não** bate `melhor` **e** cai num tile em que o golem já esteve neste trajeto (ou é "ficar parado"). Se `stuck_steps` passos seguidos não têm progresso, o trajeto termina com `Lost`. Assim, um desvio ensinado (pela trilha, mais longo que o menor caminho) anda sempre por tiles novos e não vira `Lost`; um golem girando em círculo repete tiles e é pego. O orçamento continua limitando o trajeto inteiro.
- **Quem calcula a distância:** o contrato, com uma busca reversa a partir do ponto de ação sobre a grade da fotografia, feita no início do trajeto. Ela serve só para medir o progresso e **nunca** escolhe o passo.
- **A revalidação não zera o detector** (correção da terceira revisão, item 3). A cada revalidação (regra 8 do contrato, a cada `revalidate_ticks`):
  - se a **versão da grade** não mudou, a busca reversa não é refeita, e `melhor` e `sem_progresso` continuam como estão;
  - se a versão mudou (um caminho abriu ou fechou), a busca reversa é refeita e `melhor` passa a ser a distância atual na grade nova, porque a distância antiga já não vale; **`sem_progresso` continua** (não zera) e o orçamento também.
  - Antes desta correção, toda revalidação zerava o contador. Como a revalidação acontece a cada 2 ou 3 passos, um golem girando em círculo nunca chegava a `stuck_steps` e só parava no fim do orçamento.
- **Seguir não tem orçamento:** no estado Seguindo não há ponto de ação; ficar para trás é do Modo Seguir (sistema 10). Uma ação de imitação ao lado (`ImitationBeside`, regra 11a do contrato) tem orçamento como qualquer ação.

**L7. Perder-se é visível.**
- Quando o trajeto termina por orçamento ou por preso, o resultado da ação é **`Failed(Lost)`**: o golem mostra que se perdeu (emote, sistema 22), solta a reserva do tile, desiste do alvo e pede uma decisão de ação nova.
- **Não há volta silenciosa para um caminho roteirizado** (condição C2): a busca global nunca move o golem, nem como recurso de falha. Ele nunca é teleportado.
- **Pedir ajuda:** depois de `max_consecutive_lost` (padrão 3) `Failed(Lost)` seguidos, o golem entra em **Perdido**: fica parado no lugar, "pede ajuda" (emote e motivo `Lost` no sistema 24) e não decide ações até o mestre o levar no Modo Seguir, até `lost_wait_ticks` passar ou até o começo do dia.
- **Não repetir o mesmo erro** (revisão de 2026-12-02, item 6): depois de um `Failed(Lost)`, os candidatos de ação com o **mesmo alvo** são cortados por `lost_cooldown_ticks` (1.800) com o motivo `RecentlyLost` (contrato, regra 5, motivo 11), um corte de falta de trabalho. Sem isso, a rede escolheria o mesmo alvo e repetiria o mesmo caminho errado até ficar Perdida, o dia todo.
- **Ser levado é treino:** os passos de quem ele segue viram exemplos de treino da rede de passo, e é assim que o andar melhora (AC-L6). Como montar o exemplo está em L7a.

**L7a. O exemplo de um passo do mestre** (revisão do Codex de 2026-12-02, bloqueante 1: antes não estava definido de que ponto de vista nem com que destino).
- **Ponto de vista do mestre, e não do golem:** o vetor é montado com a fotografia **do mestre antes do passo**: a posição dele, os vizinhos e a passabilidade em volta dele, a memória dos passos dele (o anfitrião guarda os últimos 20 passos de cada jogador seguido) e o passo anterior dele. O rótulo é o movimento que ele fez (N, L, S, O ou ficar). A fotografia do golem, que está em outro tile, nunca serve: "norte" para o mestre é outro tile para o golem.
- **Do movimento do mestre aos 5 rótulos** (revisão de 2026-12-02, item 2): o mestre anda em pixels e em diagonal; o golem aprende N, L, S, O e ficar. A regra: o anfitrião olha o **tile em que o mestre está** (o tile dos pés); um rótulo nasce quando esse tile muda e **fica mudado** por `tile_settle_ticks` (6), para ignorar o vaivém na borda entre dois tiles. Se o tile mudou nos dois eixos de uma vez (diagonal ou canto cortado), nascem **dois** rótulos, primeiro o do eixo com o maior deslocamento em pixels (empate: o horizontal), como se ele tivesse passado pelo tile do canto; se esse tile do canto for intransitável, usa-se a outra ordem; se os dois forem, o rótulo é descartado. **Ficar:** um exemplo "ficar" nasce quando o mestre fica parado no mesmo tile por `stay_label_ticks` (30) dentro de um trecho, no máximo um por parada. Para o golem, um passo "ficar" dura o mesmo que um passo de um tile.
- **O que é guardado por passo:** a posição e os vizinhos do mestre, a memória dos passos dele, o rótulo e uma **janela local da grade** de (2·R_max + 1)² tiles em volta dele, com a versão da grade naquele tick. Assim, à noite, as features da visão são calculadas para o raio que o golem tiver, sem depender de como o mapa ficou depois.
- **O destino de cada trecho** (revisto na revisão de 2026-12-02, item 1): os passos do mestre são agrupados em **trechos**. Um trecho começa na entrada em Seguindo, na ação demonstrada anterior ou no fim da parada anterior, e termina no **primeiro** destes: (1) uma **ação demonstrada** do mestre (uma rega, uma colheita, guardar num baú, encher água): o destino é o ponto de ação dela; (2) uma **parada longa**, o mestre parado no mesmo tile por `segment_stop_ticks` (60): o destino é esse tile; (3) o **fim do Seguir**: o destino é o último tile do mestre. Com o destino, `goal_dy`/`goal_dx` e a visão são calculados como num trajeto do golem, e `lead_dy`, `lead_dx` e `lead_close` valem 0 (ele não segue ninguém). Antes, só o caso (1) valia, e o resgate de um golem Perdido, em que o mestre só anda, era todo descartado; o diretor criativo ficou do lado do game-designer: esses trechos ficam.
- **Trechos descartados (e contados):** os mais curtos que `min_segment_steps` (3) passos, os que passam de `max_segment_steps` (200) sem fechar, e os interrompidos por troca de mapa.
- **Quem monta:** a sessão de demonstração (sistema 12) grava os passos e as ações de quem é seguido e **fecha os trechos** (`follow-and-capture.md`, S5); o aprendizado (18) monta os exemplos. Este documento define só o que o exemplo contém.
- **O contador de `Lost` seguidos** zera quando o golem chega a um ponto de ação, ao entrar em Seguindo, ao sair de Perdido por qualquer caminho e no começo do dia. Uma ação de imitação ao lado que termina em `Lost` **não** conta para esse contador (regra 11a do contrato).

**L8. Seguir.**
- Enquanto segue, o alvo da rede de passo é **a pessoa seguida**: `goal_dy`/`goal_dx` apontam para ela, e `lead_dy`/`lead_dx` dizem para onde ela anda.
- O golem tenta ficar a até `follow_distance` tiles dela (padrão 2), medido em **distância de Manhattan**. A rede recebe isso pela feature `lead_close` (L3), e aprende a ficar parada perto e andar longe com o treino de fábrica, que segue a mesma regra. A meta de qualidade é o AC-L4, e o efeito do botão é o AC-L11.
- **Reconhecer se a pessoa quer ser seguida** e o que fazer quando ela some (troca de mapa, entra em casa) são do Modo Seguir (sistema 10) e da Open Question L1. No MVP, o sinal é **falar com o golem** (o botão de ação liga e desliga; decisão do usuário, 2026-12-03; `follow-and-capture.md`, F1), uma exceção consciente ao Pilar 1.

**L9. Falha da rede de passo** (contrato, States and Transitions; correção da terceira revisão, item 5):
- Um erro numa decisão de passo (exceção, nota não finita ou `WorldError`) conta para o contador de falhas **da rede de passo**. Abaixo do limite (revisão do Codex, bloqueante 3: antes o contrato e este documento diziam coisas diferentes):
  - **num trajeto:** a ação termina com `Failed(BrainError)` ou `Failed(WorldError)`, e o golem vai para o **Recuo** do contrato (`wait_ticks` parado) antes da próxima decisão de ação;
  - **no Seguir:** o golem continua em Seguindo, fica parado por `wait_ticks` e depois volta a decidir passos.
- Com `max_consecutive_failures` erros seguidos, a rede de passo entra em **Falha**: o golem não anda, as decisões de ação ficam suspensas (toda ação com custo maior que 0 precisa andar) e o Modo Seguir é recusado.
- **Como sai de Falha:**
  - depois de `fault_backoff_ticks` (o mesmo recuo que dobra até o teto, do contrato): o contrato faz uma **pontuação de teste** da rede de passo com os candidatos do tile onde o golem está, **sem mover o golem** e sem depender de haver trabalho (antes a tentativa era o primeiro passo da próxima ação, que podia nunca vir se só houvesse `wait`; revisão do Codex, bloqueante 3). Se pontua sem erro, a Falha acabou, o recuo volta ao valor base e o Modo Seguir volta a ser aceito. Se falha, o recuo dobra;
  - na hora, se o `BrainState` de passo é trocado (por exemplo, "restaurar o andar de fábrica" no menu do golem, sistema 25);
  - um `LayoutMismatch` na rede de passo **só** sai pela troca do `BrainState`, sem tentativas (como no contrato, caso 4).

**L10. A rede de passo cresce com o tier.**
- **A visão cresce:** raio 2, 3, 4, 6 e 8 de Pedra a Irídio (proposta do Spike 4; os mapas com 3 cercas deram 89% de chegada com raio 2 e 99% com raio 8). O layout não muda (L3).
- **A camada escondida:** 16 neurônios em todos os tiers no MVP (o valor do Spike 4). Crescer depois usa o `GrowHidden` do ADR-0002, com a mesma regra da rede de ação (regra 13 do contrato).
- Os dois valores são dados de `assets/data/brain.json`, e a tabela por tier é do sistema 27.

### States and Transitions

Os estados do golem são do contrato (`brain-decision-contract.md`, States and Transitions). A locomoção é dona do que acontece **dentro** de três deles:

| Estado do contrato | O que a locomoção faz |
|---|---|
| Em execução (andando) | uma decisão de passo por tile; conta o orçamento e o detector (L6); termina em chegada ou `Failed(Lost)` |
| Seguindo | uma decisão de passo por tile atrás da pessoa seguida; sem orçamento (L8)  Um erro da rede de passo abaixo do limite deixa o golem parado por `wait_ticks`, ainda em Seguindo (L9); no limite, a rede de passo entra em Falha e o Seguir termina com recusa: o golem vai para Pedida, onde as decisões de ação ficam suspensas até a Falha acabar (revisão de 2026-12-02, item 4) |
| Perdido | o golem fica parado e chama ajuda (L7); sai para Seguindo, para Pedida depois de `lost_wait_ticks` ou no começo do dia |

A pausa (relógio do jogo parado no anfitrião, contrato) congela o trajeto: nenhum passo, nenhum gasto de orçamento, e o detector não conta.

### Interactions with Other Systems

| Sistema | Fluxo | Dono da interface |
|---|---|---|
| 3, 14–16 Contrato | Roda o pipeline da decisão de passo; faz a busca global (sentido) e a busca reversa (progresso); grava os registros de passo; tem os estados | `brain-decision-contract.md` |
| 2 Neural Brain Library | A rede de passo é um `Brain` independente; `GrowHidden` no tier | ADR-0002 |
| 4 World Query | Entrega a grade de passabilidade do mapa inteiro, com versão (L2) | `brain-decision-contract.md` |
| 5 Entidade | Move o golem no mundo a cada passo escolhido; sincroniza a posição nos clientes; guarda os dois `BrainState` | `golem-entity.md` |
| 10 Modo Seguir | Põe o golem em Seguindo e diz quem ele segue; levar um golem Perdido | `follow-and-capture.md` |
| 18 Aprendizado | Treina a rede de passo com os passos de quem o golem seguiu | `learning-pipeline.md` |
| 19 Harness | Produz o treino de fábrica (L4) e roda os critérios de harness | `learning-pipeline.md` |
| 22, 24 | Mostram "me perdi" e "Perdido, pedindo ajuda"; o motivo `Lost` | `golem-feedback.md` |
| 25 Menu do golem | "Restaurar o andar de fábrica" | `golem-menu.md` |
| 27 Tiers | Raio da visão e tamanho da camada por tier | `golem-tiers.md` |

## Formulas

### L-F1. Orçamento do trajeto e detector de preso

`orçamento = max(ceil(trip_slack · custo), custo + trip_slack_min)`, só com `custo ≥ 1` (custo 0 não é trajeto, L6).

Para evitar diferença de arredondamento entre máquinas, `trip_slack` é guardado em **centésimos inteiros** (`trip_slack_pct`, padrão 200) e o teto é feito em inteiros: `ceil(trip_slack · custo) = (trip_slack_pct · custo + 99) / 100` (divisão inteira).

No início do trajeto: `melhor = custo`, `sem_progresso = 0`, `passos_dados = 0`.

Depois de cada passo (ficar parado também conta), nesta ordem:
1. `passos_dados += 1`;
2. se o golem está no ponto de ação, o trajeto acabou (chegou);
3. se `passos_dados ≥ orçamento`, `Lost` (o golem dá **no máximo** `orçamento` passos);
4. `d` = a distância da busca reversa do tile atual ao ponto de ação; se `d < melhor`, então `melhor = d` e `sem_progresso = 0`; senão, se o tile atual **ainda não foi visitado** neste trajeto, `sem_progresso = 0` (desvio por tile novo, L6); senão (tile repetido ou "ficar"), `sem_progresso += 1`;
5. se `sem_progresso ≥ stuck_steps`, `Lost`.

Na revalidação (L6): a grade é refeita; se a distância do **tile atual** ao ponto de ação mudou (uma mudança longe do caminho não a muda), a busca reversa passa a valer na grade nova, `melhor = d_atual`, e, se `d_atual` aumentou em `Δ` passos (um caminho fechou), o orçamento ganha `Δ` passos, para que uma cerca posta no meio do trajeto não torne o `Lost` certo; `sem_progresso` e `passos_dados` não mudam. Se a distância não mudou, nada muda (revisão de 2026-12-02, recomendado).

Se a grade nova não tem caminho do tile atual ao ponto de ação (`d = ∞`), o alvo ficou inalcançável: isso é uma invalidação (`Invalidated(Unreachable)`, regra 8 do contrato), e não `Lost`.

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `custo` | int | 1 – mapa | calculated | passos da busca do contrato até o ponto de ação, no início do trajeto |
| `trip_slack_pct` | int | 120 – 400 | data file | quantas vezes o caminho mínimo o golem pode andar, em centésimos (padrão 200) |
| `trip_slack_min` | int | 4 – 40 | data file | folga mínima em passos, para trajetos curtos (padrão 10) |
| `stuck_steps` | int | 4 – 30 | data file | passos seguidos sem bater `melhor` que contam como preso (padrão 8) |
| `d`, `melhor` | int | 0 – mapa | calculated | distância atual e menor distância já alcançada |

**Output Range:** `orçamento` de `1 + trip_slack_min` (custo 1) até `ceil(trip_slack · custo)` para trajetos longos; nunca menor que `custo + trip_slack_min`.
**Example:** custo 3 → `max(6, 13) = 13`; custo 30 → `max(60, 40) = 60`. Um golem que gira em volta de uma cerca sem bater `melhor` por 8 passos é `Lost` no 8º passo, mesmo com revalidações no meio (L6). Andar pelo menor caminho bate `melhor` a cada passo, então nunca é `Lost` por preso.
**Limites:** `trip_slack_pct` perto de 120 transforma um desvio normal em `Lost`; perto de 400 deixa o golem vagar muito. Um desvio aprendido mais longo que `stuck_steps` também vira `Lost`; por isso os mapas do AC-L6 usam desvios mais curtos que `stuck_steps`, e o padrão se calibra na Open Question L2.

### L-F2. Normalização da visão

`vis_dist = min(d, 2·R_max) / (2·R_max)`, com `d` = o comprimento do menor caminho dentro da janela até o destino da visão (L3), e **1** quando não há caminho. `R_max = 8`, e a saturação em `2·R_max` = 16 passos deixa um desvio de 8 passos diferente de "sem caminho" (antes, `min(d, R_max) / R_max` dava 1 para os dois; revisão de 2026-12-02). `vis_first_step` e `vis_goal_in_window` valem 0 ou 1. Todas ficam em [0, 1] em qualquer tier (AC-L7). O sinal `vis_goal_in_window` diz respeito ao **ponto de ação** (ou à pessoa seguida).

## Edge Cases

1. **Se o golem não chega ao ponto de ação** (orçamento ou preso): `Failed(Lost)`, emote, reserva solta, nova decisão (L7). Depois de `max_consecutive_lost` seguidos, Perdido.
2. **Se o alvo é alcançável pela busca, mas a rede não acha o caminho:** é o caso 1, e não um corte. A busca e a máscara de passo usam a mesma passabilidade (L2), então "alcançável" sempre tem um caminho; o que falta é habilidade, e a falta é visível.
3. **Se o golem gira em círculo com revalidações no meio:** a revalidação não zera o detector (L6), e ele é `Lost` em `stuck_steps` passos.
4. **Se um caminho se fecha no meio do trajeto** (o jogador põe uma cerca): na revalidação seguinte, a versão da grade mudou; se ainda há caminho, `melhor` passa à distância nova e o detector continua; se não há, `Invalidated(Unreachable)`.
4a. **Se uma cerca é posta no tile em que o golem está** (revisão de 2026-12-02, recomendado): a busca reversa trata o tile de partida como transitável, e o golem pode sair para qualquer vizinho transitável. Sem isso, a busca a partir de um tile bloqueado daria um `Unreachable` falso.
5. **Se um caminho se abre no meio do trajeto:** `melhor` passa à distância nova (menor), e o golem pode aproveitar o atalho se a rede o achar.
6. **Se o golem já está no ponto de ação** (custo 0): não há trajeto nem orçamento (L6).
7. **Se o golem sobe de tier no meio de um trajeto:** a visão passa ao raio novo no passo seguinte, com o mesmo número de features (L3); o orçamento do trajeto em curso não muda.
8. **Se a pessoa seguida troca de mapa ou entra em casa:** é do Modo Seguir (sistema 10); a locomoção só anda enquanto há alguém a seguir no mesmo mapa.
9. **Se o golem Perdido é levado pelo mestre:** vai para Seguindo, o contador de `Lost` zera e os passos do mestre viram treino (L7).
10. **Se a rede de passo falha durante o Seguir:** abaixo do limite, o golem fica parado por `wait_ticks` e continua em Seguindo (L9); no limite, a rede de passo entra em Falha e o Seguir termina para ele com recusa (revisão de 2026-12-02, item 4: antes este caso dizia "parado naquele tick", contra o L9).
11. **Se outro golem ou o jogador está no tile:** o golem passa (L2). Não há colisão no MVP.

## Dependencies

| Sistema | Direção | Tipo | O que |
|---|---|---|---|
| 3, 14–16 Contrato | depende de | dura | o pipeline de passo, as buscas, os estados, o gerador de passo (D2) e o invariante da regra 7 |
| 2 Neural Brain Library | depende de | dura | `Brain`, `BrainState`, `GrowHidden`, arquivo de fábrica |
| 4 World Query | depende de | dura | a grade do mapa inteiro, com versão |
| 5 Entidade | depende de | dura | mover o golem e sincronizar nos clientes |
| 10 Modo Seguir | depende de | dura | entrar e sair de Seguindo, quem é seguido |
| 19 Harness | é usado por | dura | produz o treino de fábrica |
| 18 Aprendizado | é usado por | dura | treina a rede de passo com os passos de quem foi seguido |
| 17 Loop de trabalho | é usado por | dura | executa a ação andando; recebe `Failed(Lost)` |
| 22, 24, 25, 27 | são usados por | leve | apresentação, motivo `Lost`, restaurar o andar, tabela por tier |

O contrato (`brain-decision-contract.md`) lista este documento nas suas dependências (sistema 7). Os GDDs de 5, 10, 17, 18, 19, 22, 24, 25 e 27 ainda não existem; a consistência nos dois sentidos fica pendente neles.

## Tuning Knobs

Ficam em `assets/data/locomotion.json` (dados de balanceamento, ADR-0001), exceto os por tier, que ficam em `assets/data/brain.json`.

| Botão | Padrão | Faixa segura | Aspecto | Se alto demais | Se baixo demais |
|---|---|---|---|---|---|
| `step_temperature` | 0 | 0 – 1 | quanto o passo varia | ziguezagueia e se perde mais | em 0 é sempre o melhor passo, sem sorteio |
| `trip_slack_pct` | 200 | 120 – 400 | quanto pode andar além do caminho mínimo (L-F1) | vaga muito antes de admitir que se perdeu | um desvio normal vira `Lost` |
| `trip_slack_min` | 10 | 4 – 40 | folga para trajetos curtos | demora a desistir de um alvo perto | perde-se a dois passos do alvo |
| `stuck_steps` | 8 | 4 – 30 | passos sem progresso que contam como preso | gira muito em volta de um obstáculo | um contorno legítimo vira `Lost` |
| `max_consecutive_lost` | 3 | 1 – 10 | quando para e pede ajuda | erra muitos trajetos antes de pedir | pede ajuda ao primeiro tropeço |
| `lost_wait_ticks` | 3.600 (1 min) | 600 – 36.000 | quanto espera ajuda | fica parado demais se ninguém vem | volta a errar logo |
| `follow_distance` | 2 | 1 – 5 | a que distância segue (Manhattan, L8) | fica longe e perde a pessoa de vista | atropela a pessoa |
| `max_segment_steps` | 200 | 50 – 1.000 | o trecho mais longo do mestre que ainda vira treino (L7a) | aprende com caminhadas sem rumo | descarta caminhadas legítimas longas |
| `min_segment_steps` | 3 | 1 – 20 | o trecho mais curto que vira treino (L7a) | descarta resgates curtos | treina com passos soltos |
| `segment_stop_ticks` | 60 (1 s) | 15 – 300 | quanto o mestre precisa ficar parado para fechar um trecho (L7a) | trechos longos demais | cada pausa curta vira um destino falso |
| `tile_settle_ticks` | 6 | 1 – 20 | quanto o tile do mestre precisa ficar mudado para virar rótulo (L7a) | perde passos rápidos | o vaivém na borda vira rótulos falsos |
| `stay_label_ticks` | 30 | 10 – 120 | quanto parado vira um exemplo "ficar" (L7a) | quase nunca ensina a parar | ensina a parar demais |
| `lost_cooldown_ticks` | 1.800 (30 s) | 600 – 7.200 | quanto tempo um alvo que deu `Lost` fica cortado (L7) | demora a tentar de novo um alvo bom | repete o mesmo erro |
| `factory_steps` | 50 | 20 – 3.000 | quão bem o golem novo anda | anda bem demais, sem "primeiros passos" | mal anda (20 passos: 72% de chegada) |
| raio da visão por tier | 2, 3, 4, 6, 8 | 1 – 8 | quanto vê de obstáculos à frente | (o teto é `R_max`) | anda em zigue-zague atrás de cercas |

`R_max` (8) **não** é botão: é a escala da visão (L3), e mudar quebraria o que os cérebros salvos aprenderam. `trip_slack` (fração) foi trocado por `trip_slack_pct` (centésimos) nesta revisão, pelo arredondamento (L-F1).

Valores fora da faixa são presos à faixa na carga, com um aviso no log (como o AC-24 do contrato).

## Visual/Audio Requirements

| Evento | O que o jogador vê | Regra do art bible |
|---|---|---|
| Andar desajeitado (rede com pouco treino) | o ritmo do novato; hesita entre caminhos iguais | 1.2, Princípio 1 |
| **Me perdi** (`Failed(Lost)`) | para, olha em volta, emote vanilla "..." antes de decidir de novo | emotes vanilla |
| **Perdido, pedindo ajuda** | fica no lugar e repete um emote vanilla de chamada a intervalos longos, olhando para o mestre se ele estiver à vista; o texto é do sistema 24 | 5.4 e emotes vanilla |
| Falha da rede de passo | parado em Idle, sem emotes repetidos | 5.4 |

Sem quadros novos (reutiliza Idle e Andar). Sem áudio no MVP.

## UI Requirements

- **Motivos (24):** em Perdido, "me perdi, me leva?".
- **Menu do golem (25):** "restaurar o andar de fábrica" (L9), com confirmação, porque apaga o que ele aprendeu ao andar.
- Sem tela própria.

## Acceptance Criteria

Os tipos de evidência são os do contrato: **[Unitário]** em `tests/unit/locomotion/`, **[Harness]** com sementes fixas.

**Fixture `spike4-mapas`:** o gerador de mapas do Spike 4 (`prototypes/golemancy-walk-spike-2026-12-01/Program.cs`, `Map.Gen`), rodado uma vez com as sementes do `results.txt` (o mapa da semente 1, os mapas de trajeto das sementes `4000 + t` e `700 + t`, e os de 3 cercas), **exportado para arquivos de texto versionados** em `tests/harness/fixtures/spike4-mapas/`: cada mapa, cada par origem-destino e o raio usado. O teste lê os arquivos e nunca chama o código do protótipo (correção da terceira revisão, item 9). **A pasta ainda não existe** (revisão do Codex): exportar os mapas é a primeira tarefa da história do harness, antes de qualquer critério de harness rodar.

- **AC-L1 (L-F1) [Unitário].** Custo 3 → orçamento 13; custo 30 → 60; custo 1 → 11; `trip_slack_pct = 150` e custo 7 → `max(11, 17) = 17` (o teto inteiro: `(150·7 + 99)/100 = 11`). Custo 0 → não há trajeto (nenhum orçamento é criado). GIVEN um golem que dá 8 passos sem bater `melhor`, THEN `Failed(Lost)` exatamente no 8º. GIVEN um golem que se afasta 3 passos, volta 3 (de novo em `melhor`, sem batê-lo) e fica parado 2, THEN `Lost` no 8º; se no 8º ele bate `melhor`, segue. GIVEN um golem sempre no menor caminho, THEN nunca `Lost` por preso. GIVEN uma rede que nunca chega e sempre progride (forçado com um espião na distância), THEN `Lost` exatamente depois de `orçamento` passos.
- **AC-L2 (L6, a revalidação não zera; terceira revisão, item 3) [Unitário].** GIVEN uma rede de passo de teste que anda em círculo de 4 tiles perto do alvo, `revalidate_ticks` equivalente a 2 passos e a grade sem mudança, THEN `Failed(Lost)` acontece no passo `stuck_steps` (8), e não no fim do orçamento. GIVEN uma cerca posta no meio do trajeto que deixa um caminho mais longo, THEN na revalidação seguinte `melhor` passa à distância nova, `sem_progresso` não volta a 0 e o orçamento não muda. GIVEN uma cerca que fecha o único caminho, THEN o resultado é `Invalidated(Unreachable)`, e não `Lost`. **Revisão de 2026-12-02, item 3:** GIVEN um desvio ensinado pela trilha que anda 12 passos sem bater `melhor`, sempre por tiles novos, THEN não há `Lost` por preso. GIVEN um círculo de 4 tiles repetidos, THEN `Lost` no passo em que `sem_progresso` chega a 8 (contando só os passos em tiles repetidos). GIVEN uma cerca que alonga o caminho em 6 passos, THEN o orçamento ganha 6 passos.
- **AC-L3 (L7) [Unitário].** GIVEN uma rede de passo que anda em círculo, WHEN o golem vai até um alvo de custo 5, THEN a ação termina com `Failed(Lost)` em no máximo `orçamento` passos, a reserva do tile é solta e uma decisão de ação nova é pedida. GIVEN 3 `Lost` seguidos, THEN o golem fica Perdido, não decide ações e o motivo `Lost` vai ao sistema 24. GIVEN Perdido e o Modo Seguir iniciado pelo mestre, THEN ele vai para Seguindo e o contador de `Lost` zera. GIVEN Perdido que sai por `lost_wait_ticks`, THEN o contador está em 0. GIVEN uma imitação ao lado que termina em `Lost`, THEN o contador não muda. GIVEN um golem Seguindo, THEN não há orçamento nem detector. Em nenhum desses casos o executor recebe um caminho da busca global (espião; condição C2).
- **AC-L4 (L4, L8) [Harness, provisório].** GIVEN a rede de passo só com o treino de fábrica padrão, a visão de Pedra (raio 2) e `spike4-mapas` (5 sementes × 40 trajetos), THEN ela chega ao destino em pelo menos 90% dos trajetos e segue o mestre a até 3 tiles em pelo menos 90% do tempo. GIVEN a rede sem treino, THEN chega em menos de 10%. **Os 90% são meta, e não resultado medido:** o Spike 4 chegou a 93%–94% com raio 4 e a 89% com raio 2 e 3.000 passos (L4). A primeira execução na configuração de Pedra é gravada aqui antes de o critério bloquear, e a meta é revista se necessário. Provisório até o `learning-pipeline.md` existir (o treinador é dele). **Oráculo do Seguir** (revisão de 2026-12-02, item 7): a fixture `spike4-mapas` inclui **rotas do mestre** gravadas (sequências de tiles com o tick de cada passo), e o mestre é roteirizado nelas; "segue" quer dizer distância de Manhattan até o mestre ≤ `follow_distance` + 1 (= 3 com o padrão 2), medida a cada tick em que o mestre anda, nas mesmas 5 sementes.
- **AC-L5 (condições C1′ e C2′ do diretor criativo) [Harness, provisório].** GIVEN a rede de passo de fábrica, a visão de Pedra e `spike4-mapas`, nos trajetos mais longos que `R`: THEN (1) a taxa de chegada é pelo menos **85%**; e (2) **ablação, bloqueante** (revisão de 2026-12-02, recomendado, diretor criativo): uma rede treinada do mesmo jeito com as features da visão sempre 0 chega em pelo menos **60%** desses trajetos, o que mostra que andar além da janela é aprendido, e não visto. A concordância com o oráculo do mapa inteiro (os primeiros passos de algum menor caminho, calculados só no teste) é **relatada**, sem limite: o teto antigo de 95% reprovaria uma rede de fábrica melhor. Os limiares são provisórios e se calibram na Open Question L2.
  - **Oráculo:** o teste calcula, por uma busca no **mapa inteiro** feita só no teste (nunca o código do contrato), o conjunto dos primeiros passos de algum menor caminho a partir de cada tile. Esta é a definição do "passo ótimo" fora da janela (correção da terceira revisão, item 9).
  - THEN no máximo **95%** desses passos estão no conjunto do oráculo (um empate conta como igual), **e** a taxa de chegada nos trajetos mais longos que `R` é pelo menos **85%** (o piso de chegada impede que uma rede que anda mal passe por "não copiar").
  - **Ablação:** uma rede treinada do mesmo jeito, com as features da visão sempre 0, roda os mesmos trajetos; a taxa de chegada das duas nos trajetos mais longos que `R` é relatada lado a lado (não bloqueia).
  - Os limiares são provisórios e se calibram na Open Question L2.
- **AC-L6 (o andar aprende vendo) [Harness, provisório].** GIVEN um mapa em que o mestre sempre anda pela trilha quando a grama daria o mesmo caminho, com desvios mais curtos que `stuck_steps`, e a rede de passo de fábrica, WHEN o golem é levado no Modo Seguir por 20 trajetos e passa 1 noite de treino, THEN a fração dos passos dele sobre a trilha, em trajetos sozinho nesse mapa, sobe pelo menos **10 pontos** em relação a antes (10 sementes). Referência (revisão do Codex): o Spike 4 (E4) mediu ganhos de 9,7 pontos (11,4% → 21,1%) e 13,5 pontos (9,2% → 22,7%) com 600 passos do jogador, num protocolo diferente; os 15 pontos de antes não tinham base. Meta provisória até o `learning-pipeline.md`. **Revisão de 2026-12-02:** os 20 trajetos terminam no **fim do Seguir** (sem ação), e os trechos são mantidos (L7a, caso 3); depois da noite, o golem também é conferido no Seguir e na chegada (AC-L4 no mesmo mapa), para provar que aprender a trilha não estragou o resto.
- **AC-L7 (L3, L10, condição C3) [Unitário].** GIVEN a rede de passo no raio 2 e no raio 8, THEN o vetor tem o mesmo comprimento e o mesmo hash, e toda feature da visão fica em [0, 1]. GIVEN um mapa em que o **único** menor caminho até o alvo cabe inteiro nas duas janelas, THEN as três features da visão têm o mesmo valor nos raios 2 e 8. **Revisão do Codex, bloqueante 2:** GIVEN o golem em (0,0), o alvo em (2,0) e uma cerca em x = 1 de y = −2 até y = 2, THEN no raio 2 `vis_goal_in_window` = 1, `vis_first_step` = 0 em todos os movimentos e `vis_dist` = 1; no raio 8 o desvio aparece (`vis_first_step` = 1 nos primeiros passos dele, `vis_dist` = 8 / 16 = 0,5, porque o desvio tem 8 passos). GIVEN o alvo fora da janela, THEN o destino da visão é o tile da borda mais perto do alvo, com o desempate pela ordem de leitura. GIVEN a feature de direção ao alvo, THEN ela é igual ao vetor geométrico normalizado, e um espião confirma que nenhuma feature de passo lê a busca global.
- **AC-L8 (L9, Falha da rede de passo; terceira revisão, item 5) [Unitário].** GIVEN 3 erros seguidos em decisões de passo, THEN a rede de passo está em Falha, o golem não anda, nenhuma decisão de ação é pedida e o Modo Seguir é recusado. GIVEN `fault_backoff_ticks` passados, THEN acontece uma pontuação de teste sem mover o golem; se ela não dá erro, a Falha acaba, o recuo volta ao base e o Modo Seguir volta a ser aceito; se dá erro, o recuo dobra e nenhuma decisão de ação é pedida antes dele. **Revisão do Codex, bloqueante 3:** GIVEN a Falha numa fazenda sem nenhum trabalho (só `wait`), THEN a pontuação de teste acontece mesmo assim e a Falha acaba. GIVEN a próxima ação com custo 0, THEN a recuperação não depende dela. GIVEN 1 erro de passo durante o Seguir (abaixo do limite), THEN o golem continua em Seguindo, fica parado por `wait_ticks` e volta a andar. GIVEN "restaurar o andar de fábrica", THEN a Falha acaba na hora. GIVEN `LayoutMismatch` na rede de passo, THEN nenhuma tentativa acontece até a troca do `BrainState`.
- **AC-L9 (L2, a grade do mapa) [Unitário].** GIVEN uma área de trabalho de 6×10 e a única fonte de água 15 tiles fora dela, THEN o `refill` é candidato com o custo certo e a rede de passo consegue andar até o ponto de acesso (nenhum passo é cortado por estar fora da área). GIVEN um baú fora da área, THEN o mesmo para o `haul`. GIVEN uma cerca posta em qualquer tile do mapa, THEN a versão da grade muda. O andar deste critério é uma **política de passo roteirizada** (o menor caminho do teste), e não a rede, para que ele teste a grade e não a habilidade (revisão de 2026-12-02, item 7).

- **AC-L10 (L7a, o exemplo do mestre) [Unitário].** GIVEN o mestre em (5,5), o golem atrás em (4,5), uma cerca ao norte do golem e o mestre virando para o norte numa esquina, THEN o exemplo usa a posição, os vizinhos e a memória **do mestre** antes do passo, e o rótulo é "norte" (e não um movimento calculado do golem). GIVEN um trecho que termina numa rega em (8,2), THEN todos os passos do trecho têm o destino no ponto de ação dessa rega, e `lead_dy`, `lead_dx` e `lead_close` valem 0. GIVEN um trecho que termina com o fim do Seguir sem ação, ou que passa de `max_segment_steps`, THEN ele é descartado e o contador de descartados sobe. **Revisão de 2026-12-02:** GIVEN o Seguir terminando com o mestre parado em (9,4) depois de 5 passos sem ação, THEN o trecho é mantido com o destino (9,4). GIVEN o mestre indo de (5,5) a (6,6) numa diagonal, com o deslocamento horizontal maior, THEN nascem os rótulos "leste" e depois "sul"; com o tile (6,5) intransitável, "sul" e depois "leste". GIVEN o mestre oscilando na borda entre dois tiles por menos de `tile_settle_ticks`, THEN nenhum rótulo nasce. GIVEN o mestre parado 40 ticks dentro de um trecho, THEN nasce exatamente um exemplo "ficar".
- **AC-L11 (L8, `follow_distance`) [Unitário + Harness].** GIVEN o mestre parado e o golem a 3 tiles (Manhattan), THEN `lead_close` = 0 com `follow_distance` = 1 e `lead_close` = 1 com `follow_distance` = 5 (o vetor muda). [Harness, provisório] GIVEN o mesmo mapa com o mestre parado, THEN com `follow_distance` = 1 o golem se aproxima até 1 tile e com 5 ele fica parado a até 5; a distância mantida é medida em tiles de Manhattan e relatada separada da reação.

## Open Questions

| # | Pergunta | Dono | Resolver antes de |
|---|---|---|---|
| L1 | ~~Como o jogador sinaliza **se** quer ser seguido.~~ **Resolvida em 2026-12-03 (usuário):** falar com o golem (`follow-and-capture.md`, F1); o reconhecimento aprendido ficou para depois do MVP (FC-OQ-7). | game-designer, ai-programmer | — |
| L2 | Calibrar `trip_slack_pct`, `trip_slack_min`, `stuck_steps`, `max_consecutive_lost` e `lost_wait_ticks` com a taxa de `Lost` real; meta inicial: menos de 1 `Lost` por golem por dia depois de uma semana de jogo (antiga Open Question 20 do contrato). Calibrar também os limiares do AC-L5. | ai-programmer, game-designer | o seguimento do Spike 4 |
| L3 | Conferir no código do jogo a passabilidade por tipo de objeto (L2) e como o golem se move entre tiles sem atravessar objetos no meio do caminho. | lead-programmer | implementar o sistema 7 |
| L4 | Obstáculos que se movem (jogador, golens, NPCs, animais): passar por eles (MVP) ou desviar. **Pedido do usuário (2026-12-08):** o golem ocupa espaço como os NPCs do jogo (até o gato): o jogador só passa por ele depois de empurrar um tempinho. É mecânica do jogo. | game-designer | Vertical Slice |
| L5 | Tamanho da camada escondida da rede de passo por tier (16 em todos no MVP). | ai-programmer | GDD de Tiers (27) |
| L6 | O orçamento do trajeto (L-F1) usa o menor caminho real. O simulador de tiers (`prototypes/golemancy-progressao-tiers-2026-12-08/`) mostrou que, quando o jogador abre um atalho, o orçamento encolhe e o golem que segue a trilha de sempre é dado como `Lost` no meio dela. Proposta: orçamento pelo caminho que ele pretende fazer (o maior entre o menor caminho e a trilha), e andar pela trilha conta como progresso no detector de preso. | ai-programmer | revisão deste GDD |
| L7 | Sujeira no caminho (2026-12-10): no simulador, com raio 2 e mapas com 3 cercas, chegar caiu de 89% para 80,5% e "volta atrás" subiu de 15% para 31%. Investigar se é o custo de 3 passos, a falta de exemplos com sujeira no treino de fábrica (50 passos no Pedra) ou a visão curta; medir também a fração de trajetos que atravessam sujeira contra a do professor. | ai-programmer | revisão deste GDD |
