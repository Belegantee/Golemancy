# Brain Decision Contract

> **Status**: In Review (`/design-review` de 2026-11-28: NEEDS REVISION; as 15 revisões obrigatórias foram aplicadas na mesma data. Em 2026-12-01 entraram as decisões do usuário de cérebro em branco, andar aprendido e mente que cresce com o tier (regras 5, 12 e 13). Tudo aguarda re-review numa sessão nova. Log: `design/gdd/reviews/brain-decision-contract-review-log.md`)
> **Author**: Christian + Claude
> **Last Updated**: 2026-12-01
> **Last Verified**: 2026-11-28
> **Implements Pillar**: Ensinado por Mim (principal); Mentes Visíveis; Tiers que Importam
> **Creative Director Review (CD-GDD-ALIGN)**: APPROVED 2026-11-28, **condicional**: re-carimbar na re-review, porque a fantasia foi estreitada para o estilo espacial (decisão do usuário, Q3). Observações originais: Discovery tem entrega fina aqui e depende da prática do sistema 18; sentidos e memória por tier ficam para o GDD de Tiers (27); a vida ociosa precisa continuar como pano de fundo no sistema 22.

## Summary

O contrato de decisão é a camada entre o mundo do Stardew e o cérebro do golem: a cada decisão, gera as ações legais, aplica as travas duras (inclusive "vender só o que foi ensinado"), transforma cada ação em números que carregam o estilo de quem ensinou, deixa a rede dar nota e grava por quê. Para o jogador, é o que faz o golem decidir do jeito que ele mostrou, hesitar quando não tem certeza e parar mostrando o motivo quando não pode agir. Existe porque tudo o que um golem pode aprender passa por aqui, e porque um layout de features que muda sem cuidado apagaria os cérebros salvos.

> **Quick reference** — Layer: `Foundation/Feature` · Priority: `MVP` · Key deps: `Mod Foundation (1), Neural Brain Library (2), Golem Entity (5); provisórias: Area Model (8), Tool Body (9); leves: Demonstration Session (12), Locomotion (7)`

## Overview

O contrato de decisão é a camada que fica entre o mundo do Stardew e o cérebro do golem. Toda vez que um golem precisa decidir o que fazer a seguir, o contrato (1) consulta o mundo por uma interface que não conhece o jogo (`IWorldView`); (2) gera a lista de **ações candidatas legais** naquele instante, aplicando as travas duras (tile fora da área, sem água para regar, item que o jogador nunca ensinou a vender, atividade de um tier que o golem não tem); (3) transforma cada candidato num vetor de números (as *features*), que inclui o que codifica o estilo de quem o ensinou; (4) entrega os vetores à rede, que dá uma nota a cada um; e (5) escolhe e grava um **DecisionRecord** com os candidatos, as notas, a escolha, o que foi cortado e por quê.

O jogador nunca vê o contrato; vê o golem decidir. Mas tudo o que um golem pode aprender passa por aqui: uma ação que não é candidato nunca é escolhida, um estilo que não é feature a rede não consegue pegar, e um layout de features que muda sem cuidado apaga os cérebros salvos. Por isso o contrato é um **gargalo de propósito**: pequeno, estável, coberto por testes e escrito para rodar sem o jogo, de modo que o harness de teste e o treino de fábrica do andar (sistema 19) rodem o mesmo código que roda dentro do Stardew. Não existe cérebro inicial de atividades: o golem nasce em branco e só faz uma atividade depois de ver o mestre fazê-la (Pilar 1). As decisões técnicas por trás dele estão no ADR-0001 (ordem do ciclo e da noite) e no ADR-0002 (a rede e os assemblies `Golemancy.Brain` e `Golemancy.Contract`).

## Player Fantasy

Você ensina um aprendiz e, um dia, ele faz do seu jeito sem você olhar. É isso que o contrato entrega: a sensação de ter mostrado uma coisa a alguém e de reconhecer, de longe, o seu próprio jeito de fazer no que ele faz sozinho.

O momento que importa é pequeno. Depois de dois dias de Modo Seguir, você vê o golem regar o canteiro na mesma ordem em que você sempre rega, da esquerda para a direita, linha por linha, e quando você arruma um canteiro novo ele segue a mesma ordem ali também. Você não escolheu uma regra numa lista nem configurou nada: você mostrou, e ele pegou. *"Toda habilidade de um golem nasce de algo que você mostrou a ele."* (Pilar 1, *Ensinado por Mim*)

**O que "o seu jeito" quer dizer no MVP (decisão do usuário, 2026-11-28):** é a **ordem espacial** do trabalho: por linha, por coluna, o mais perto primeiro, a partir de onde parou, em zigue-zague. Preferências por **cultura** (colher as abóboras primeiro, deixar a carambola para depois) **não** entram no MVP; elas cabem depois nas posições de extensão do layout, sem quebrar cérebros salvos (regra 9). O documento não promete mais do que as features carregam.

Em volta desse momento, duas certezas menores. Ele hesita de verdade: quando está dividido entre duas escolhas quase iguais, para um instante, escolhe, e às vezes escolhe diferente de você (Pilar 2, *Mentes Visíveis*). E ele respeita o que você combinou: nunca vende o que você não ensinou, e quando não pode agir, para e mostra o **motivo** (que é um bloqueio, e não uma dúvida), em vez de agir errado em silêncio (antipilar "NOT vender o que não foi ensinado").

**O que o resto do documento precisa entregar para que isso seja verdade:**
- o estilo espacial tem de caber nas features e sobreviver à poda (Detailed Design e Formulas D3–D5);
- a dúvida tem de sair da mesma distribuição que decide a escolha e ficar no `DecisionRecord` (Formulas D1 e D2);
- cada corte da máscara tem de ter um motivo legível, apresentado como bloqueio e nunca como dúvida (Detailed Design, máscara e permissões ensinadas).

## Detailed Design

### Core Rules

**1. Quando o golem decide.** Um golem decide quando está ocioso: ao começar o dia, ao terminar ou cancelar uma ação, ao sair do estado travado e depois de esperar. Nunca decide a cada tick e nunca enquanto executa. Quem pede a decisão é o loop de trabalho (17), que também executa a ação escolhida. O contrato só devolve a decisão.

**2. O pipeline de uma decisão**, sempre nesta ordem:
1. **Fotografia.** O `IWorldView` entrega o estado deste golem: posição, tier, reserva de água, bolsa, as permissões de venda do seu mestre, as atividades que ele já viu o mestre fazer, área de trabalho, os dois últimos tiles em que agiu hoje e a grade de passabilidade da área. Tudo o que o resto do pipeline lê vem desta fotografia; nada consulta o jogo depois dela.
2. **Geração.** Cada fonte de candidatos ativa (uma por tipo de ação que o tier permite) gera os candidatos brutos.
3. **Máscara.** As travas duras (regra 5) cortam os candidatos ilegais e anotam o motivo.
4. **Poda.** Se sobrarem mais que `max_candidates` (padrão 50), uma poda genérica (regra 7) reduz o conjunto.
5. **Pontuação.** O extrator monta o vetor de features de cada candidato, a rede dá uma nota, e a política transforma as notas em probabilidades (softmax com `temperature` e corte `min_p`, Formulas D2).
6. **Escolha.** O golem sorteia pela probabilidade com o gerador de decisão (D2), grava o `DecisionRecord` e entrega o candidato escolhido ao executor.

O pipeline roda inteiro **numa única chamada**, sem esperar ticks entre os passos.

**3. `wait` é sempre legal.** O candidato `wait` existe em toda decisão e nunca é cortado, então a rede nunca fica sem opção. Escolher `wait` significa ficar parado por `wait_ticks` e decidir de novo. Se `wait` é o único candidato, há dois casos, com esta precedência:
- **Travado (bloqueio):** pelo menos um corte tem um motivo que o jogador pode resolver (`NoWater`, `BagFull`, `NotTaughtToSell`, `Unreachable`). A lista de motivos vai para o registro e para o sistema 24.
- **Sem trabalho (`NoWork`):** todos os cortes são `KindNotInTier`, `NotDemonstrated` ou `NoTargetInArea`. Não há nada a fazer (ou nada que ele já saiba fazer), e a apresentação mostra a vida ociosa (caso 25), e nunca a animação de travado.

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
| 2 | `NotDemonstrated` | este golem ainda não viu o mestre fazer a atividade (regra 5a) | o tipo todo |
| 3 | `NoTargetInArea` | a fonte não achou alvo dentro da área (sem culturas, nada maduro, bolsa vazia) | o tipo todo |
| 4 | `NoWater` | `water` com a reserva em 0 | o tipo todo |
| 5 | `ReserveFull` | `refill` com a reserva cheia | o tipo todo |
| 6 | `BagFull` | `harvest` cujo item (`HarvestItemId(tile)`) a bolsa não aceita: nenhuma pilha desse item com espaço e nenhum espaço livre | um candidato |
| 7 | `NotTaughtToSell` | `deliver` de um tipo de item sem permissão de venda do mestre | um candidato |
| 8 | `Unreachable` | não há caminho até o ponto onde o golem fica | um candidato |

- **O motivo de um tipo** (o que o sistema 24 mostra) é o motivo do tipo todo, se houver; senão, o motivo mais frequente entre os candidatos cortados, com desempate pela ordem da tabela.
- **Regar um tile molhado não é corte** (decisão do usuário, Q4). Continua candidato e a rede aprende a evitar (`is_wasteful` é uma feature). O preço dessa escolha é coberto por uma exigência sobre o golem recém-ensinado: depois de um dia de demonstração, ele escolhe tiles molhados em menos de 2% das decisões nos canteiros de teste (AC-23), para que os primeiros gestos de um aprendiz não pareçam bug. (Antes de 2026-12-01 a exigência era sobre um cérebro inicial pré-treinado, que deixou de existir.) Vale também para os outros erros "possíveis mas ruins".
- Um candidato fora da área nunca é gerado; a área é um filtro de geração, e não um corte.
- `TargetGone` (o alvo não existe mais, saiu da área ou deixou de ter cultura) é um 9º motivo, usado **só em invalidação** (regra 8) e fora da ordem da máscara.
- `BrainUnavailable(motivo)` (`BrainError` ou `LayoutMismatch`) não é corte de candidato: marca o golem inteiro quando a rede não pode ser usada (casos 3 e 4), para que o sistema 24 tenha uma causa a mostrar.

**5a. Só faz o que já viu (decisão do usuário, 2026-12-01).** O golem nasce em branco: nenhuma atividade tem fonte de candidatos liberada até ele ver o mestre fazê-la.
- A liberação é **por golem e por atividade**, e não por tipo de ação: A1 (regar) libera `water` e `refill`; A2 (colher) libera `harvest`; A3 (entregar) libera `deliver`. `wait` nunca precisa de liberação.
- Ela nasce quando o golem **está seguindo** o mestre e o casador da captura (sistemas 11 e 12) reconhece uma ação do mestre daquela atividade (por exemplo, o mestre rega um tile com este golem seguindo). Basta uma observação. O evento é `Demonstrated(golemId, activity)`, só no anfitrião.
- Diferente da permissão de venda (regra 6), a liberação é **do golem**, e não do mestre: cada golem tem a sua mente e precisa ver com os próprios olhos. Um golem que viu o mestre entregar nabo ganha ao mesmo tempo a atividade A3 e a permissão de nabo (que vale para todos os golens do mestre); outro golem do mesmo mestre tem a permissão, mas continua cortado por `NotDemonstrated` até ver uma entrega.
- `NotDemonstrated` **não é travamento**: um golem que só tem cortes `KindNotInTier`, `NotDemonstrated` ou `NoTargetInArea` está **SemTrabalho** (regra 3) e mostra a vida ociosa. O menu do golem (25) lista as atividades do tier que ele ainda não viu, para o jogador saber o que mostrar.
- A liberação é gravada com o golem (sistema 6). **Apagar o cérebro** volta o golem ao em branco: apaga as liberações e o que ele aprendeu, mas mantém as permissões de venda do mestre e o andar de fábrica (regra 12).
- A liberação não muda o layout nem o hash: é máscara, e não feature.

**6. Permissões ensinadas (vender só o ensinado).**
- A permissão é **por tipo de item, qualquer qualidade, e por jogador (o mestre)**, compartilhada por todos os golens desse jogador (decisão do usuário, Q2). A permissão é consentimento, e não habilidade: o **estilo** continua por golem, e uma única demonstração libera a venda para todos os golens do mestre.
- Ela nasce quando o Modo Seguir observa o jogador colocando aquele tipo de item na caixa de envio (observação do sistema 11, sessão do 12) com **qualquer** golem dele seguindo.
- Só o `deliver` de itens com permissão vira candidato. Os itens sem permissão ficam cortados com `NotTaughtToSell` e o golem **guarda** o que colhe. Quando nada mais cabe na bolsa, `harvest` é cortado (`BagFull`) e o golem fica **travado com a causa "não sei vender X"** (bloqueio legível, e não dúvida): o sistema 24 mostra quais tipos de item estão sem permissão. O travamento termina quando o jogador ensina um desses tipos com qualquer golem dele, ou esvazia a bolsa.
- A permissão é dado do jogador mestre, gravado pela persistência (sistema 6) junto dos golens dele. O menu do golem (25) a mostra e permite **revogar por item**, o que vale para todos os golens do mestre. Apagar o cérebro do golem (voltar ao em branco) não apaga permissões.
- Uma permissão de um jogador **nunca** autoriza golens de outro jogador (multiplayer, ver abaixo).
- No MVP, a única entrega é a caixa de envio. Guardar em baú (a saída sem venda para a bolsa cheia) entra com o transporte (A8).

**7. Candidatos por tipo e poda.**
- Um tile reservado por outro golem não é gerado para este (a reserva é do loop de trabalho).
- `water`: um por tile de cultura na área, **inclusive os molhados**. `refill`: um por fonte de água alcançável, até as `max_refill_sources` (4) de menor custo, cada uma no seu ponto de acesso de menor custo. `harvest`: um por tile com cultura madura. `deliver`: um por tipo de item com permissão presente na bolsa (entrega todas as pilhas daquele tipo), até os 4 tipos de **maior quantidade total na bolsa** (empate: o menor id de item); os demais não são gerados nessa decisão, sem motivo de corte, e entram quando um dos 4 sai da bolsa.
- Todo candidato guarda o alvo, o ponto onde o golem fica para agir e o **custo em passos**.
- **Invariante com a locomoção (sistema 7):** o custo vem de uma única busca a partir do golem que usa **a mesma passabilidade, a mesma vizinhança e a mesma regra de ponto de ação** das decisões de passo (regra 12). Com o andar aprendido, essa busca é um **sentido calculado** (como a visão do Spike 4), e não o caminho que o golem vai seguir: ela diz se o alvo é alcançável e quão longe está; quem escolhe cada passo é a rede de passo. Se a locomoção usar diagonais ou custos por tile, a busca vira um Dijkstra com o mesmo custo. Os detalhes são do `locomotion.md`; aqui vale só o invariante. Empate entre pontos de ação de mesmo custo: a ordem de leitura (linha, depois coluna).
- A busca roda sobre a **grade de passabilidade da fotografia**, nunca sobre o jogo, e para assim que todos os pontos de ação possíveis foram alcançados.
- **Poda genérica** (só se passar de `max_candidates`): os tipos que não são tile (`refill`, `deliver`, `wait`) sempre ficam. Para os tipos de tile, cada um de **quatro rankings independentes de estilo** garante a sua cota: mais perto do golem, mais perto do último tile em que agiu, primeiros em ordem de leitura por linha, primeiros por coluna. O resto do orçamento é completado pelos mais perto do golem. Os membros das cotas nunca são removidos. O orçamento exato, o domínio dos rankings e os desempates ficam em Formulas D3.

**8. Revalidação na hora de agir.** Quando o golem chega ao ponto da ação (e a cada `revalidate_ticks` enquanto anda), o contrato roda a máscara de novo sobre o candidato escolhido, com uma fotografia nova. Se ele deixou de ser legal (o jogador colheu a cultura, a área foi editada, a cultura morreu, a bolsa encheu), a ação é cancelada sem penalidade, o registro anota `Invalidated(motivo)` e uma nova decisão começa. Um tile que outro golem regou **não** invalida: regar um tile molhado continua legal (regra 5), só deixou de ser necessário.
- **Sequência de invalidações:** um contador por golem conta as invalidações seguidas. Ao chegar a `max_consecutive_invalidations` (padrão 3), o golem entra em **Esperando** por `wait_ticks` antes de decidir de novo. O contador zera em qualquer resultado `Done` ou `Interrupted`, ao entrar em Esperando e no começo do dia.

**9. As features e o layout.**
- Cada candidato vira um vetor de `float` de comprimento fixo, com posições nomeadas. O layout v1 tem **cinco blocos**: tipo de ação (18 posições, uma por tipo), candidato (distância, ranks, direção, relação com o último tile), estado do golem (água, bolsa, quanto trabalho falta), **famílias reservadas** dos tiers Cobre, Ferro, Ouro e Irídio (8 posições cada) e extensão (2 em uso para a direção do trabalho, 6 livres).
- **Hash e manifesto (regra do diretor criativo; emenda 1 do ADR-0002 escrita em 2026-11-28, ADR ainda Proposed).** Cada posição tem um **identificador estável** (`action.till`, `cand.row_rank`, `copper.3`, `ext.2`). O **hash do layout** vem só de `posição:identificador`, por um hash estável e especificado (ADR-0002). O nome semântico e o estado (`used` ou `reserved`) de cada posição ficam num **manifesto** à parte. Liberar uma posição reservada muda o manifesto, **nunca** o hash; mudar a ordem ou o identificador de qualquer posição muda o hash e cai na política do sistema 6.
- **Posições reservadas começam zeradas e com peso zero na rede.** O harness (19) zera os pesos das entradas reservadas depois de `Brain.Create`, sem operação nova no `Golemancy.Brain`. Como a entrada é sempre 0, o gradiente desses pesos é 0 e eles continuam 0, **desde que o treino nunca aplique decaimento nem regularização** a pesos de entradas reservadas (exigência para o ADR-0002). Assim, liberar uma posição de um tier novo não muda nenhuma decisão até o golem aprender a usar a feature.

**10. As features de estilo (nota C3 do diretor criativo).** Para que o estilo espacial caiba nas features, cada candidato de tile leva: direção relativa ao golem (linha e coluna), distância ao último tile em que agiu, "na mesma linha" e "na mesma coluna" do último, posição na ordem de leitura por linha e por coluna, posição dentro da linha e da coluna, distância à fonte de água mais próxima e a **direção do trabalho** (o sentido do passo entre os dois últimos tiles em que agiu, que distingue a ida da volta no zigue-zague).
- Os **ranks** são calculados sobre os tiles do tipo **com `is_needed`, dentro da área**, **antes** da reserva por outros golens, da máscara e da poda. Assim, a posição de um tile só muda quando o mundo muda (o tile foi regado ou colhido), nunca porque a poda, uma reserva ou um corte mudou o conjunto.
- Isso cobre os estilos testados no Spike 3 (mais perto, ordem de leitura e zigue-zague). Estilos fora dos quatro rankings da poda (espiral, diagonais) podem não sobreviver à poda em canteiros grandes; a taxa disso é medida (Open Questions).

**11. O `DecisionRecord`.** Cada decisão grava: golem, dia, hora (do anfitrião), o **índice da decisão no dia**, hash e versão do manifesto do layout, a lista de candidatos (tipo, alvo, ponto de ação, custo), as notas e probabilidades, a lista de cortes (tipo, candidato se houver, motivo), a escolha, a temperatura, a **dúvida** (Formulas D1) com `p_top` e a entropia normalizada (para calibração), a origem (`Autonomous`, `ImitationBeside`, `Demonstration`) e, mais tarde, o **resultado** (`Done`, `Invalidated(motivo)`, `Interrupted`, `Failed(motivo)`). Ele existe em dois níveis: o **leve** (sem features) para tudo, e o **completo** (com as features **em uso** de todos os candidatos, 32 floats cada, cerca de 6,4 KB com 50 candidatos; as reservadas são sempre 0 e não são gravadas) só para o que o aprendizado vai usar. Um golem travado ou sem trabalho grava um registro só quando o estado ou os motivos mudam, e não a cada `wait`. O tamanho e a duração do log são do `learning-pipeline.md`.

**12. Decisões de passo (andar e seguir aprendidos; decisão do usuário, 2026-12-01; Spike 4: SIM).** O golem tem **duas redes**: a **rede de ação** (regras 1 a 11, layout v1) escolhe o que fazer; a **rede de passo** escolhe cada passo do caminho até o ponto de ação e cada passo ao seguir o mestre. As duas passam pelo mesmo contrato, com estas diferenças:
- **Candidatos:** os movimentos para os tiles vizinhos (norte, leste, sul, oeste) e ficar parado. A máscara corta só os vizinhos intransitáveis (motivo `Blocked`, um candidato); ficar parado é sempre legal, como o `wait`.
- **Sem poda e sem registro completo por padrão:** são no máximo 5 candidatos. O registro leve de passo é agregado por trajeto (quantos passos, quantos a mais que a busca, se chegou), e o completo só é gravado quando o aprendizado vai usar (passos do mestre durante o Modo Seguir).
- **Layout próprio**, com hash e manifesto próprios (regra 9 vale igual), definido no `locomotion.md` (sistema 7). O ponto de partida é o do Spike 4: direção ao alvo, a **visão** de raio R (o menor caminho dentro da janela, um sentido calculado), o tipo do próximo tile (trilha, canteiro, grama), quantas vezes passou ali há pouco, o passo anterior e a direção em que o mestre anda.
- **Treino de fábrica:** a rede de passo é a **única** coisa pré-treinada do golem, com um treino mínimo (ordem de 40 a 60 passos com DAgger no Spike 4: chega em 93% a 94% dos trajetos, ainda desajeitado). Ele é produzido pelo harness (19) com o mesmo código do jogo. A rede de ação nasce em branco (regra 5a).
- **Seguir:** reconhecer **se** o mestre quer ser seguido e **para onde** ir enquanto segue são decisões do sistema 10 (Modo Seguir) e do 7, que usam a rede de passo; o Spike 4 não testou o reconhecimento, e o `locomotion.md` resolve isso.
- **Custo:** 7,5 µs por passo no Spike 4, muito abaixo da meta de 0,2 ms por decisão de ação.
- **Quando decide:** a cada tile, enquanto o golem anda; a rede de ação continua decidindo só quando ele está ocioso (regra 1). A revalidação da regra 8 continua sobre o candidato de ação.

**13. A mente cresce com o tier (decisão do usuário, 2026-12-01).** Cada melhoria da casinha na Robin deixa as duas redes mais capazes, **sem apagar** o que o golem aprendeu:
- **Mais sensores:** o manifesto libera as posições reservadas do tier (regra 9; o hash não muda), e a visão da rede de passo cresce (proposta do Spike 4: raio 2, 3, 4, 6 e 8 de Pedra a Irídio).
- **Mais neurônios:** a camada escondida cresce. Os neurônios novos entram com **peso de saída zero**, então as notas não mudam no momento da melhoria (tolerância 1e−6) e o golem passa a usar a capacidade nova aprendendo.
- Tamanhos provisórios da camada escondida da rede de ação: **Pedra 16, Cobre 24, Ferro 32, Ouro 48, Irídio 64** (16 é o valor validado nos Spikes 3 e 4; os outros são proposta para calibrar). Os da rede de passo ficam no `locomotion.md`. Os dois são dados de `assets/data/brain.json`, e a tabela por tier é do sistema 27.
- **Exigência para o ADR-0002 (emenda 2, escrita em 2026-12-01; dono: technical-director):** antes, o ADR tratava mudar o tamanho da camada escondida como troca de cérebro. A emenda traz uma operação de **crescer** a camada que preserve as notas e o estado do otimizador dos pesos antigos, e de que o tamanho da camada **não** entre no hash do layout (o hash é das entradas).

### States and Transitions

**Ciclo de uma decisão** (o contrato é dono). O pipeline da regra 2 (geração, máscara, poda, pontuação, escolha) roda numa única chamada a partir de **Pedida**; os passos dele não são estados de espera.

| Estado | Entra por | Sai para | Quando |
|---|---|---|---|
| Pedida | o loop de trabalho pede `Decide(golem)` | Escolhida, **Travada**, **SemTrabalho** ou **Falha** | na mesma chamada: Travada ou SemTrabalho se só `wait` é legal (precedência da regra 3); Falha se a rede não pode ser usada |
| Escolhida | sorteio feito, registro gravado | Em execução | o executor assume |
| Em execução | o executor recebeu o candidato | Pedida (`Done`; zera a sequência), Pedida ou **Esperando** (`Invalidated`; Esperando se a sequência chegou ao máximo), Pedida (`Interrupted`, quando o loop retoma; zera a sequência) | pelo resultado da ação |
| Travada | só `wait` legal, com motivo resolvível | Pedida | depois de `wait_ticks`, ou num evento de despertar (abaixo), respeitando `wake_min_ticks` |
| SemTrabalho | `wait` escolhido com `any_work = 0` e nada a entregar (`NoWork`) | Pedida | depois de `wait_ticks`, ou num evento de despertar |
| Esperando | a sequência de invalidações chegou a `max_consecutive_invalidations` | Pedida | depois de `wait_ticks`; a sequência zera ao entrar |
| Falha | exceção, nota não finita ou hash diferente (casos 3 e 4) | Pedida | depois do recuo (`fault_backoff_ticks`), ou quando o `BrainState` do golem é trocado |

- **Eventos de despertar** (Travada e SemTrabalho voltam a Pedida na hora): mudança na reserva de água ou na bolsa (dono: 9), nova permissão ou revogação do mestre (12, 25), nova versão da área (8), uma reserva de tile liberada (17), começo do dia (inclui a chuva). As demais mudanças (uma cultura amadureceu durante o dia) são vistas pela nova decisão a cada `wait_ticks`, que é o limite consciente de atraso. Para evitar uma tempestade de despertares, um golem não volta a Pedida por evento mais de uma vez a cada `wake_min_ticks` (padrão 10).
- **Pausada e Interrompida são estados do loop de trabalho (17)**, listados aqui só como interface: enquanto o golem está pausado, o contrato não decide; um pedido pendente é descartado e refeito quando a pausa acaba, **sempre com uma fotografia nova**.

**O golem, do ponto de vista do contrato** (a entidade e o loop de trabalho são donos do estado completo):

| Estado do golem | O contrato faz |
|---|---|
| Ocioso | pode ser chamado para decidir |
| Decidindo | executa o pipeline; nenhuma outra decisão do mesmo golem corre em paralelo |
| Agindo | só revalida o candidato escolhido (regra 8) |
| Travado | entrega a lista de motivos (sistema 24 escolhe qual mostrar) |
| Sem trabalho | entrega a marca `NoWork` (sistema 22 mostra a vida ociosa) |
| Em falha | entrega `BrainUnavailable(motivo)` (sistema 24) |
| Pausado (menu, conversa, noite; dono: 17) | não decide; ao voltar, a decisão é pedida de novo |

### Interactions with Other Systems

| Sistema | Fluxo | Dono da interface |
|---|---|---|
| 1 Mod Foundation | O Kernel chama o contrato como sistema `HostOnly`; `ModConfig` e `assets/data` fornecem os valores (tabela de tiers, `max_candidates`, `temperature`) | ADR-0001 |
| 2 Neural Brain Library | `Score` e `Policy` recebem os vetores e devolvem notas e probabilidades; o `BrainState` carrega o hash do layout | ADR-0002 |
| 4 World Query | O contrato **define** o `IWorldView` (no `Golemancy.Contract`); o mod implementa o adaptador do Stardew; o harness implementa um mundo simulado | este GDD |
| 5 Entidade | Entrega identidade, mestre (`teacherId`), tier, estado, os dois últimos tiles em que agiu e o índice da decisão no dia; guarda o `BrainState` | `golem-entity.md` |
| 6 Persistência | Guarda as permissões de venda **por jogador mestre** e o índice da decisão no dia | `golem-entity.md` |
| 7 Locomoção | O invariante de passabilidade, vizinhança e ponto de ação (regra 7); o layout, as features e os tamanhos da **rede de passo**, que usa este contrato (regra 12) | `locomotion.md` |
| 8 Área de trabalho | **Provisório:** `InArea(tile)` e a lista de tiles da área | `work-area.md` |
| 9 Corpo-ferramenta | **Provisório:** reserva de água e capacidade, espaço na bolsa, tier | `farm-tasks.md` |
| 12 Sessão de demonstração | **Provisório:** avisa quando o jogador entregou um tipo de item no Modo Seguir com um golem dele seguindo (cria a permissão do mestre) | `follow-and-capture.md` |
| 17 Loop de trabalho | Pede `Decide(golem)`, executa o escolhido, devolve o resultado para o registro; dono de Pausada e Interrompida, das reservas de tile e da **fila de decisões** (no máximo `max_decisions_per_tick` por tick) | `farm-tasks.md` |
| 18 Aprendizado | Lê os registros; usa o **casador** para achar, entre os candidatos do golem, o que corresponde à ação observada do jogador (ação sem correspondência é descartada e contada) | `learning-pipeline.md` |
| 22, 24, 26 | Leem a dúvida, os cortes, `BrainUnavailable` e todo o registro | `golem-feedback.md`, `brain-inspector.md` |

**O que o `IWorldView` precisa responder (as perguntas, sem código):** posição, mestre e tier do golem; reserva de água e capacidade; conteúdo e espaço livre da bolsa (pilhas por item e espaço por pilha); as permissões de venda do mestre; as atividades que o golem já viu o mestre fazer (regra 5a); os tiles da área e a versão da área; o estado de cada tile de cultura (existe cultura, molhada, madura) e o item que a colheita daria (`HarvestItemId(tile)`); a grade de passabilidade da área (a mesma regra da locomoção); as fontes de água e seus pontos de acesso; a caixa de envio; os dois últimos tiles em que o golem agiu hoje; se um tile está reservado por outro golem; a hora do dia; o dia e o índice da decisão no dia.

### Multiplayer (MVP)

- **Só o anfitrião decide.** Geração, máscara, poda, pontuação, sorteio e `DecisionRecord` rodam só no anfitrião (sistema `HostOnly`, ADR-0001). Os registros completos ficam no anfitrião.
- **Golens de farmhands ficam fora do MVP.** No MVP, todo golem tem como mestre o anfitrião, e só o anfitrião ensina (Modo Seguir e permissões). Quando os farmhands entrarem, uma permissão de um jogador continua **nunca** autorizando golens de outro.
- **Apresentação nos clientes.** A cada mudança, o anfitrião envia aos clientes, por `Helper.Multiplayer.SendMessage`, um resumo por golem: id, estado (decidindo, agindo, travado, sem trabalho, em falha), motivo principal, `doubt` e alvo. O formato da mensagem é do sistema 22/24; o contrato só garante que esses campos existem.
- **Pausa e tela dividida.** O golem pausa quando o **seu mestre** está num menu ou conversa, na tela dele; menus de outras telas ou de outros jogadores não o pausam (dono: 17).
- **Tempo.** Todos os temporizadores deste documento são ticks de jogo contados no anfitrião (`UpdateTicked`), e as horas gravadas são as do anfitrião.

## Formulas

### D1. Dúvida

A dúvida sai **da mesma distribuição que decide a escolha** (D2), e não de uma medida à parte (decisão do usuário, Q1; regra do diretor criativo). A versão anterior (maior nota menos a mediana inferior) foi trocada na revisão de 2026-11-28 porque mostrava "seguro" com um empate exato entre as duas melhores (`[5; 5; 0; 0; 0]` dava 0), mudava com a paridade de `n` e dependia do tamanho do conjunto podado.

`doubt = n < 2 ? 0 : 1 − (p₍₁₎ − p₍₂₎)`

com `p₍₁₎ ≥ p₍₂₎` as duas maiores probabilidades de D2 (já com o corte `min_p`), sobre os candidatos depois da poda, incluindo `wait`. Com `T = 0` (ou `T < 1e−4`, tratado como 0): `doubt = 1` se as duas maiores notas empatam exatamente, senão 0.

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `p₍₁₎`, `p₍₂₎` | float | 0 – 1 | calculated (D2) | as duas maiores probabilidades da escolha |
| `n` | int | 1 – `max_candidates` | calculated | quantidade de candidatos com probabilidade (depois da poda) |
| `T` | float | 0 – 2 | data file (D2) | a mesma temperatura da escolha |

**Output Range:** de 0 (seguro: quase toda a probabilidade num candidato) a 1 (dividido: as duas melhores com a mesma chance). Com `n = 1` não há escolha e `doubt = 0` (o registro marca `NoChoice`).
**Example (com `T = 0,35`):** notas `[5; 5; 0; 0; 0]` → `p ≈ [0,5; 0,5; 0; 0; 0]`, `doubt = 1,00`. Notas `[4,2; 1,1; 0,9; 0,4; −0,3]` → `p₍₁₎ ≈ 0,9998`, `doubt ≈ 0,00`. Notas `[1,2; 1,1; 1,0; 0,9; 0,8]` → `p ≈ [0,327; 0,246; 0,185; 0,139; 0,104]`, `doubt ≈ 0,92`. Notas `[3,0; 2,5; 0,5]` → `p ≈ [0,807; 0,193; 0]`, `doubt ≈ 0,39`. Com 2 candidatos, `[2,5; −0,5]` → `doubt ≈ 0,00`.
**Limites testados:** `n = 0` não existe (`wait` sempre está); `n = 1` dá 0 por regra; não há divisão (a saída fica em [0, 1] porque `p₍₁₎ − p₍₂₎` está em [0, 1]); a dúvida não depende do tamanho do canteiro nem de `max_candidates`, porque candidatos fracos quase não têm probabilidade e o corte `min_p` os zera; uma nota não finita faz a decisão cair em `Falha` (caso 3).
**Consequências conhecidas:** a dúvida acompanha a temperatura (mexer em `T` muda o que o golem faz **e** a dúvida que ele mostra, de forma coerente); a escala das notas entra pelo mesmo `T`, então a calibração de `T` (Open Questions) calibra as duas coisas. O registro guarda também `p₍₁₎` e a entropia normalizada, só para calibração. O limiar do emote e a pausa máxima (`hesitate_max`) são do sistema 22.

### D2. Probabilidade e escolha

`w_i = exp((s_i − s_max)/T)`, `p_i = w_i / Σ_j w_j`
**Corte da cauda:** zera todo `p_i < min_p · p_max` e renormaliza o que sobrou.
Com `T = 0` (ou `T < 1e−4`), `p` é 1 para a maior nota (empate: o que não é `wait`; depois o de menor custo; depois a ordem de geração).

**Sorteio (para que o AC-21 seja testável):**
- Um **gerador de decisão por golem**, separado do gerador do treino (ADR-0002), com algoritmo especificado e implementado no `Golemancy.Contract` (por exemplo, xorshift64\*), nunca `System.Random`.
- A semente é recriada **a cada decisão**: `FNV-1a(golemId, dia, índiceDaDecisãoNoDia)`. O índice é guardado no estado do golem (sistema 6) e no `DecisionRecord`, e avança a cada decisão, mesmo as de `T = 0`. Assim, salvar e carregar reproduz as decisões sem gravar o estado do gerador.
- Um único sorteio `u` em [0, 1); o escolhido é o primeiro candidato, **em ordem de geração**, cuja soma acumulada de `p` passa de `u`; se o arredondamento deixar a soma abaixo de `u`, vale o último candidato com `p > 0`. Com `T = 0` não há sorteio.

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `T` (`temperature`) | float | 0 – 2 | data file | temperatura da escolha; 0 = sempre a melhor (padrão provisório 0,35, o valor testado no protótipo; a rede real muda a escala das notas, então confirmar no primeiro jogável) |
| `min_p` | float | 0 – 0,5 | data file | corte da cauda relativo à melhor probabilidade (padrão 0,05; 0 desliga) |

**Output Range:** `p_i` em [0, 1], somando 1. Subtrair `s_max` evita estouro de `exp`; com `T` muito pequeno, os termos fracos dão 0 e o termo máximo dá exatamente 1, sem `NaN`.
**Example:** notas `[3,0; 2,5; 0,5]` com `T = 0,5` → antes do corte `p ≈ [0,727; 0,268; 0,005]`; o terceiro fica abaixo de `0,05 × 0,727` e é zerado, então `p ≈ [0,731; 0,269; 0]`. **Por que o corte existe:** com 50 candidatos, `T = 0,35` e 49 notas 2 pontos abaixo da melhor, a cauda soma ≈ 14% e o golem sai do estilo uma vez a cada sete decisões; com `min_p = 0,05` a melhor fica com 100%.
**Limites:** `T` muito alto (2) deixa as probabilidades próximas, e o golem vira quase aleatório; `T = 0` é determinístico; `min_p` alto (0,5) só deixa candidatos muito próximos da melhor, e o "às vezes escolhe diferente" fica raro. **Esta temperatura é só a da escolha em jogo**; a do treino é de `TrainerSettings` (aprendizado, sistema 18), e o significado de `T` depende da escala de notas que o treino produz.

### D3. Orçamento da poda

`nontile = refills + delivers` (no máximo 8)
`T_tile = max_candidates − 1 − nontile`
`T_k = floor(T_tile · N_k / N)` para cada tipo de tile `k` (`water`, `harvest`), e a sobra do arredondamento vai para o tipo com mais candidatos
`q_k = floor(T_k / 4)`

Os tipos que não são tile (`refill`, `deliver`) e o `wait` sempre ficam. Para cada tipo de tile `k`, nesta ordem:
1. **Cotas de estilo.** Ficam os `q_k` primeiros de cada um dos quatro rankings, calculados só sobre os candidatos de `k` com `is_needed` (os mesmos ranks de D5): mais perto do golem (passos da busca), mais perto do último tile em que agiu (distância de Manhattan), primeiros em ordem de leitura por linha (linha, depois coluna) e primeiros por coluna (coluna, depois linha). Sem último tile (`has_last = 0`), esse ranking é pulado e a cota dele vai para o preenchimento. Como `4 · q_k ≤ T_k`, a união das cotas nunca passa do orçamento, e **nenhum membro de cota é removido**.
2. **Preenchimento.** As vagas que sobram até `T_tile` (somando os tipos) são completadas pelos candidatos de tile restantes mais perto do golem: primeiro os com `is_needed`, depois os demais (tiles molhados entram só aqui).
- **Desempate em todos os rankings:** a ordem de leitura do tile (linha, depois coluna).

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `max_candidates` | int | 16 – 200 | data file | máximo de candidatos por decisão (padrão 50) |
| `max_refill_sources` | int | 1 – 4 | data file | fontes de água consideradas (padrão 4) |
| `refills` | int | 0 – 4 | calculated | fontes alcançáveis, até `max_refill_sources` |
| `delivers` | int | 0 – 4 | calculated | tipos de item com permissão na bolsa; os 4 de maior quantidade total se houver mais (empate: menor id) |
| `N_k`, `N` | int | 0 – área | calculated | candidatos de tile do tipo `k` gerados (antes da máscara) e o total dos dois tipos |
| `T_k`, `q_k` | int | 0 – 199 | calculated | orçamento do tipo `k` e cota de cada ranking |

**Output Range:** `T_tile` de 7 (com `max_candidates = 16` e 8 não-tile) a 199; `q_k` de 0 a 49.
**Example:** `max_candidates = 50`, 2 fontes, 1 tipo a entregar e 60 tiles secos (só `water`): `nontile = 3`, `T_tile = 46`, `T_water = 46`, `q = 11`. A união das quatro cotas tem no máximo 44 tiles (num canteiro retangular, cerca de 30, porque os rankings se sobrepõem), e os mais próximos do golem completam 46.
**Limites:** `max_candidates` mínimo 16 garante `T_tile ≥ 7` mesmo com 8 candidatos que não são tile; com orçamento pequeno, `q_k` pode ser 0 e o tipo fica só com o preenchimento (os mais próximos), o que esconde estilos, e por isso o padrão é 50; sem culturas, `T_tile` não é usado; o teto de `refills` e `delivers` (4 cada) mantém `nontile ≤ 8` enquanto só existirem esses tipos que não são tile (os tipos de Cobre em diante revisam este teto quando ganharem fonte).

### D4. Normalizações das features

`rank_norm(i, n) = n > 1 ? i / (n − 1) : 0` para um candidato com rank (0 = primeiro); **sem rank, o valor é 1** (o mesmo do último, nunca o do primeiro)
`dist_norm = min(steps, d_max) / d_max`
`dy = clamp((tile.y − golem.y) / dir_scale, −1, 1)`, `dx` igual em x
`last_dist = min(manhattan(tile, último), 2·dir_scale) / (2·dir_scale)`
`water_src_dist = min(manhattan(tile, fonte de água mais próxima), d_max) / d_max`
`time_frac = clamp((minutos_do_dia − 360) / 1200, 0, 1)` (6:00 a 26:00, minutos desde a meia-noite)
**Divisão por zero:** toda fração com denominador 0 vale 0.

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `d_max` | int | 10 – 100 | data file | passos ou tiles que contam como "longe" (padrão 40) |
| `dir_scale` | int | 5 – 30 | data file | tiles que saturam a direção e a distância ao último tile (padrão 10) |
| `steps` | int | 0 – mapa | calculated | passos da busca da regra 7 até o ponto de ação |
| `tile.y − golem.y` (e em x) | int | com sinal | calculated | diferença de tile, negativa para cima e para a esquerda |
| `manhattan` | int | 0 – mapa | calculated | distância de Manhattan entre tiles |

**Output Range:** todas em [0, 1], ou [−1, 1] nas direções. Com 1 candidato com rank, `rank_norm = 0` (ele é o primeiro, de verdade).
**Limites:** `d_max` e `dir_scale` nos mínimos saturam rápido (tudo vira 1) e escondem diferenças; nos máximos, achatam as diferenças perto do golem. Ambos são calibrados contra o tamanho típico de uma área.
**Valores fora da faixa segura** em `decision.json` são presos à faixa na carga, com um aviso único no log (AC-24).

### D5. Definição das features do layout v1

83 posições; o hash do layout é um hash estável de `posição:identificador` (regra 9), e o estado de cada posição fica no manifesto.

| Posições | Bloco | Conteúdo | Estado |
|---|---|---|---|
| 0–17 | Tipo de ação | uma posição por tipo, na ordem da regra 4 (1 no tipo do candidato, 0 nos outros) | 5 em uso, 13 reservadas |
| 18–34 | Candidato | `is_needed`, `is_wasteful`, `dist_norm`, `dist_rank`, `is_nearest`, `dy`, `dx`, `last_dist`, `same_row_last`, `same_col_last`, `row_rank`, `col_in_row_rank`, `col_rank`, `row_in_col_rank`, `water_src_dist`, `has_last`, `item_fraction` | em uso |
| 35–42 | Estado do golem | `water_frac`, `water_empty`, `water_full`, `bag_frac`, `bag_full`, `work_left_frac`, `any_work`, `time_frac` | em uso |
| 43–74 | Famílias dos tiers | 8 posições cada para Cobre, Ferro, Ouro e Irídio | reservadas |
| 75–76 | Extensão: direção do trabalho | `last_dir_y`, `last_dir_x` | em uso |
| 77–82 | Extensão | livres (prioridade por cultura entra aqui depois do MVP) | reservadas |

**Definições:**
- `is_needed`: o alvo precisa da ação (água: tile seco; colheita: sempre 1; encher: 1, porque `ReserveFull` já cortou o caso cheio; entregar: 1; esperar: 0). `is_wasteful`: regar um tile molhado.
- **Ranks** (`dist_rank`, `row_rank`, `col_rank`, `col_in_row_rank`, `row_in_col_rank`): calculados sobre os tiles do tipo com `is_needed` na área, **antes** da reserva por outros golens, da máscara e da poda (regra 10), e normalizados por `rank_norm`. Sem rank (tile sem `is_needed`, e todos os candidatos que não são tile): **1**.
  - `dist_rank`: ordem por passos da busca (inalcançáveis por último).
  - `row_rank`: ordem de leitura por linha (linha, depois coluna). `col_rank`: por coluna (coluna, depois linha).
  - `col_in_row_rank`: posição do tile entre os tiles com rank **da mesma linha**, ordenados por coluna (`n` = quantos há na linha). `row_in_col_rank`: o mesmo na coluna.
- `is_nearest`: 1 para um único candidato por tipo, o de menor `steps` entre os com `is_needed` (empate: a ordem de leitura).
- `same_row_last`, `same_col_last`: 1 se o tile está na mesma linha (coluna) do último tile em que agiu. `has_last`: 1 se o golem já agiu hoje.
- `last_dir_y`, `last_dir_x`: o sinal (−1, 0 ou 1) do passo entre o penúltimo e o último tile em que agiu hoje; 0 se agiu menos de duas vezes. É o que distingue a ida da volta no zigue-zague. Iguais para todos os candidatos da decisão.
- `item_fraction`: espaços da bolsa ocupados por aquele tipo de item divididos pela capacidade em espaços (só em `deliver`; sempre em [0, 1]).
- `water_frac` = reserva / capacidade; `bag_frac` = espaços ocupados / capacidade; ambos 0 se a capacidade é 0. `water_empty`, `water_full`, `bag_full`: 1 nos extremos.
- `work_left_frac`: tiles com `is_needed` na área divididos pelo total de tiles de cultura na área (os dois contados antes da reserva, da máscara e da poda); 0 se não há tiles. `any_work` é 1 se for maior que 0.

**Valores por tipo de candidato:**

| Feature | `water`, `harvest` | `refill` | `deliver` | `wait` |
|---|---|---|---|---|
| `is_needed`, `is_wasteful` | pela definição | 1, 0 | 1, 0 | 0, 0 |
| `dist_norm`, `dy`, `dx`, `last_dist` | do tile do alvo | do ponto de acesso | da caixa de envio | 0 |
| `same_row_last`, `same_col_last` | do tile do alvo | 0 | 0 | 0 |
| ranks (5) | pela definição | 1 | 1 | 1 |
| `is_nearest` | pela definição | 1 na fonte de menor custo | 0 | 0 |
| `water_src_dist` | do tile do alvo | 0 | 0 | 0 |
| `item_fraction` | 0 | 0 | pela definição | 0 |
| `has_last`, estado do golem, direção do trabalho | iguais para todos os candidatos da decisão ||||

**Parâmetros do layout:** 32 posições em uso e 51 reservadas, então a rede de ação de Pedra, com 16 neurônios escondidos, tem cerca de 1.360 parâmetros (contra 497 no Spike 3); o custo cresce proporcionalmente e continua dentro da meta de 0,2 ms por decisão. Com 64 neurônios (Irídio, regra 13) são cerca de 5.440 parâmetros, ainda dentro da meta (a medir no AC-20b).

**Exigência para o ADR-0002 (emenda, dono: technical-director):** o hash de `posição:identificador` com o estado num manifesto (regra 9) e a proibição de decaimento ou regularização em pesos de entradas reservadas. Nenhuma operação nova de criação é necessária: o harness zera essas linhas depois de `Brain.Create`.

## Edge Cases

**Decisão e travamento**
1. **Se só `wait` sobrou**: vale a precedência da regra 3. Com algum motivo resolvível, o golem fica **Travado**, o registro leva todos os cortes, e ele espera `wait_ticks` (ou um evento de despertar) e decide de novo. Se todos os cortes são `KindNotInTier`, `NotDemonstrated` ou `NoTargetInArea`, é **SemTrabalho** (caso 25), e não travamento.
2. **Se algo muda enquanto ele está travado ou sem trabalho** (reserva, bolsa, permissão do mestre, versão da área, reserva liberada, começo do dia): ele decide de novo na hora, sem esperar o `wait_ticks`, mas no máximo uma vez a cada `wake_min_ticks`. Mudanças sem evento (uma cultura amadureceu) são vistas na decisão seguinte, em até `wait_ticks`.
3. **Se a rede lança exceção ou devolve nota não finita**: a exceção **não escapa** do contrato. A decisão vira `wait`, o registro marca `Failed(BrainError)` e um contador de falhas seguidas do golem sobe. Ao chegar a `max_consecutive_failures` (padrão 3), o golem entra em **Falha** com `BrainUnavailable(BrainError)` (o sistema 24 tem uma causa a mostrar), para de decidir e tenta de novo depois de `fault_backoff_ticks`, que dobra a cada nova falha até o teto. O log recebe uma entrada de erro ao entrar em Falha e uma ao sair, e não uma por tentativa. O isolamento do Kernel (ADR-0001) só vale para exceções que escapam de um sistema, e por isso **não** é a rede de segurança deste caso.
4. **Se o hash do layout do cérebro difere do atual na hora de decidir**: é um bug (a guarda principal é a checagem na carga, sistema 6). O contrato recusa pontuar (nenhuma chamada a `Score`), marca `Failed(LayoutMismatch)` e põe o golem em **Falha** com `BrainUnavailable(LayoutMismatch)`, sem tentar de novo até o `BrainState` do golem ser trocado. Um manifesto diferente com o mesmo hash **não** é diferença (regra 9).
5. **Se as duas melhores notas empatam**: a dúvida sai 1 (consequência direta de D1, sem regra própria). É o esperado para uma rede que ainda não separa os tiles, e raro numa rede treinada.
6. **Se há empate exato de nota com `T = 0`**: vale o que não é `wait`, depois o de menor custo, depois a ordem de geração.

**Candidatos e máscara**
7. **Se todos os candidatos de um tipo foram cortados por `Unreachable`**: o motivo do tipo é `Unreachable`, e não `NoTargetInArea`.
8. **Se o golem já está num ponto de ação válido do alvo**: o custo é 0.
9. **Se não há trabalho e a reserva não está cheia**: `refill` continua legal. Preferir `wait` é aprendizado (`any_work = 0`), e ir encher assim mesmo é erro de aprendizado, e não caso de máscara.
10. **Se um tile já foi reservado por outro golem**: ele não é gerado para este (sem motivo de corte). A reserva é do loop de trabalho e é liberada se o dono for interrompido.
11. **Se o local não tem caixa de envio ou ela é inalcançável**: `deliver` é cortado por `NoTargetInArea` ou `Unreachable`.
12. **Se há itens com e sem permissão na bolsa**: só os com permissão viram candidatos. A permissão vale só para o que o golem carrega, nunca para baús ou para o inventário do jogador.
13. **Se a bolsa está cheia de itens sem permissão**: todo `harvest` é cortado por `BagFull` e `deliver` não oferece nada. O golem fica **Travado com a causa "não sei vender X"** (um bloqueio, mostrado pelo sistema 24 com os tipos de item sem permissão, e **nunca** como dúvida). Termina quando o jogador ensina um desses tipos com qualquer golem dele (a permissão é do mestre) ou esvazia a bolsa. Num dia sem o jogador por perto, o golem continua travado e visível; guardar em baú, a saída sem venda, chega com o transporte (A8).
13a. **Se a bolsa tem espaço só para alguns itens**: cada `harvest` é julgado pelo seu item (`HarvestItemId`): uma colheita que empilha num item já carregado com espaço continua legal, mesmo sem espaço livre; uma de item novo é cortada por `BagFull`.

**Execução e revalidação**
14. **Se o alvo deixou de existir ou a área foi editada durante o caminho**: a revalidação cancela com `Invalidated(TargetGone)` e uma nova decisão começa.
15. **Se o golem invalida várias vezes seguidas**: depois de `max_consecutive_invalidations` (padrão 3), ele entra em Esperando por `wait_ticks` antes de decidir de novo, para não girar a cada tick. A sequência zera ao entrar em Esperando, em `Done`, em `Interrupted` e no começo do dia (regra 8). Dois golens que se invalidam um ao outro em ciclo dependem das reservas de tile do sistema 17 (Open Questions).
16. **Se o golem é interrompido (menu, conversa, fim do dia)**: a decisão atual vira `Interrupted`, sem penalidade, e ao voltar começa uma decisão nova, com fotografia nova, sem retomar a antiga.
17. **Se o mundo muda no meio de uma decisão**: a decisão usa **uma única fotografia**, tirada no passo 1, então é consistente por dentro; a revalidação pega o resto.

**Aprendizado e layout**
18. **Se a ação do jogador não casa com nenhum candidato legal**: o casador devolve "sem correspondência", e o aprendizado a descarta e conta.
19. **Se a ação do jogador era legal mas a poda a cortou**: ela volta ao conjunto de treino de uma decisão `Demonstration`, para a rede ver a escolha que o jogador fez.
20. **Se um registro foi gravado com outro hash de layout**: não se mistura com os atuais; descarta-se e conta. Um registro com o mesmo hash e outro manifesto (só posições liberadas) continua válido: as features gravadas são as em uso na época, e as recém-liberadas valem 0 nele.
21. **Se o golem sobe de tier**: o manifesto libera as posições do tier (o hash não muda) e a camada escondida cresce com neurônios de peso de saída zero (regra 13); o que ele aprendeu fica, as notas não mudam, a decisão em curso não muda, e as atividades novas do tier só viram candidatos depois que ele vir o mestre fazê-las (`NotDemonstrated`, regra 5a), começando sem treino.
21a. **Se o golem nunca viu nenhuma atividade (recém-construído ou com o cérebro apagado)**: toda decisão de ação dá SemTrabalho (`NotDemonstrated` em tudo), e ele só segue, observa e descansa. A rede de passo já tem o treino de fábrica, então ele consegue seguir o mestre, desajeitado (regra 12).
21b. **Se o mestre faz uma atividade com dois golens seguindo**: os dois ganham a liberação; cada um aprende o estilo pelo que viu.
22. **Se o golem ainda não agiu hoje (golem novo, dia novo)**: `has_last = 0`, as features do último tile e a direção do trabalho valem 0, e o ranking "mais perto do último tile" da poda é pulado (D3).

**Degenerações e vida ociosa**
23. **Laços sem ganho**: nenhum laço dá ganho ilimitado. O pior caso é ir e voltar entre `refill` e `water` sem trabalho, que é desperdício e não vantagem, e a rede aprende a evitar.
24. **Se uma permissão é ensinada uma vez**: ela vale para todas as qualidades daquele tipo de item e para todos os golens do mestre. Permissão por qualidade fica para depois do MVP (Open Questions).
25. **Se o golem escolhe `wait` e não há trabalho (`any_work = 0` e nada a entregar)**: o registro marca `NoWork` **mesmo que `refill` seja legal** (encher sem trabalho é escolha aprendida, caso 9, e não trabalho). A apresentação (sistema 22) assume a **vida ociosa** (enfeite, sem efeito no mundo). O contrato não executa nada no mundo nesse tempo, e a próxima decisão vem em `wait_ticks` ou num evento de despertar.

## Dependencies

Todas as dependências abaixo são **duras**, exceto onde marcadas "leve". Os GDDs de 5, 8, 9, 12, 17, 18, 22, 24 e 26 ainda não existem, então a consistência nos dois sentidos está **pendente** nesses documentos.

### Depende de (upstream)

| Sistema | Tipo | O que este documento usa | Dono da interface |
|---|---|---|---|
| 1 Mod Foundation | dura | o Kernel chama o contrato como sistema `HostOnly` (ADR-0001); `ModConfig` e `assets/data` entregam a tabela de tiers e os valores de Tuning Knobs | ADR-0001 |
| 2 Neural Brain Library | dura | `Score`, `Policy` e `BrainState` (ADR-0002); o `Golemancy.Contract` referencia o `Golemancy.Brain`, nunca o contrário. **Exige** a criação com entradas reservadas em peso zero (Open Questions) | ADR-0002 |
| 5 Entidade do golem | dura (pelo adaptador) | identidade, mestre, tier, estado, os dois últimos tiles, **onde o `BrainState` fica guardado** | `golem-entity.md` |
| 6 Persistência | dura | as **permissões de venda por jogador mestre**, o índice da decisão no dia, e a regra "mesmo hash, manifesto diferente = compatível" | `golem-entity.md` |
| 8 Área de trabalho | dura, provisória | os tiles da área e `InArea(tile)`, mais uma **versão da área** que muda quando ela é editada (invalida decisões, caso 14) | `work-area.md` |
| 9 Corpo-ferramenta | dura, provisória | reserva e capacidade de água, itens e capacidade da bolsa, tier | `farm-tasks.md` |
| 12 Sessão de demonstração | leve, provisória | o aviso "o jogador entregou o item X com um golem dele seguindo", que cria a permissão do mestre. Sem ele o golem simplesmente nunca vende (o padrão seguro). A proteção contra ensino acidental (uma entrega sem querer) é do 12 | `follow-and-capture.md` |
| 7 Locomoção | dura (invariante) | a **mesma passabilidade, vizinhança e regra de ponto de ação** das decisões de passo (regras 7 e 12). Se divergirem, `Unreachable` e o custo em passos mentem sobre o que o golem consegue andar, e o AC-20a falha. O 7 também é dono do layout da rede de passo, que roda neste contrato | `locomotion.md` |
| 11/12 Captura e sessão de demonstração | dura, provisória | o evento `Demonstrated(golemId, activity)`, que libera uma atividade para um golem (regra 5a). Sem ele, o golem nunca sai do em branco | `follow-and-capture.md` |

### Dependem deste documento (downstream)

| Sistema | Tipo | O que consome |
|---|---|---|
| 17 Loop de trabalho | dura | `Decide(golem)`; devolve o resultado de cada ação para o registro; dono das reservas de tile, de Pausada e Interrompida, e da **fila de decisões** (requisito deste documento: no máximo `max_decisions_per_tick` decisões no mesmo tick; o golem na fila mostra "pensando", nota C10) |
| 18 Aprendizado | dura | os registros completos, o **casador** de ações do jogador, o hash do layout |
| 19 Harness de teste e andar inicial | dura | o contrato e as redes num mundo simulado (o mesmo código do jogo); produz o treino de fábrica da rede de passo (regra 12), e só ele |
| 24 Motivos de travamento | dura (para a função dele) | a lista de cortes, o motivo principal de cada tipo, os tipos de item sem permissão e `BrainUnavailable(motivo)` |
| 22 Expressão do aprendizado | leve | `doubt`, o resultado, a marca `NoWork` e o resumo multiplayer por golem; dono do limiar do emote e de `hesitate_max` |
| 25 Menu do golem | leve | a lista de permissões do mestre e a revogação por item |
| 26 Inspetor do cérebro | leve | o registro inteiro (candidatos, notas, cortes, features) |
| 27 Tiers (Vertical Slice) | dura quando chegar | a tabela de tiers, a **liberação** das posições reservadas do layout e o **tamanho da camada escondida** por tier (regra 13) |
| 28/29 Construção e melhoria pela Robin | leve | a melhoria da casinha dispara a subida de tier (caso 21) |
| 30 Agendador global (Vertical Slice) | leve | o orçamento de tempo das decisões (hoje cada decisão custa o necessário, limitada por `max_candidates`) |
| Tarefas futuras (A4 a A15, quick-specs) | dura | cada tarefa nova acrescenta **uma fonte de candidatos** e libera posições reservadas; nenhuma cria um caminho paralelo ao contrato |

### Interfaces provisórias

O que este documento espera dos GDDs que ainda não existem:
- **8:** `AreaTiles()`, `InArea(tile)`, `AreaVersion`.
- **9:** `WaterLeft`, `WaterCap`, `BagItems` (pilhas por item, quantidade e espaço por pilha), `BagCapacity` (em espaços), `Tier`; eventos de mudança da reserva e da bolsa.
- **12:** eventos `TaughtSell(teacherId, itemId)` e `Demonstrated(golemId, activity)`, só do lado do anfitrião.
- **5:** `GolemId`, `TeacherId`, `Tier`, `LastActedTiles` (os dois últimos de hoje), `DecisionIndexOfDay`, `DemonstratedActivities`, armazenamento dos dois `BrainState` (ação e passo).
- **6:** leitura, escrita e revogação das permissões de venda por `teacherId`; a regra de compatibilidade do manifesto.
- **7:** a função de passabilidade, a vizinhança e a regra de ponto de ação por tipo de alvo; o layout da rede de passo e o treino de fábrica.
- **17:** evento de reserva de tile liberada; a fila de decisões.
- **Crop:** `HarvestItemId(tile)` (o adaptador do Stardew lê do jogo; o harness simula).

Quando esses GDDs forem escritos, devem listar este documento como dependente e confirmar ou corrigir estas interfaces.

### Inconsistência a corrigir no índice

O índice diz que o sistema 4 (consulta ao mundo) depende só do 1. Mas o **adaptador do Stardew** do `IWorldView` lê o estado da entidade (5) e do corpo-ferramenta (9). A interface em si depende só do 1; o adaptador depende dos três. A linha do sistema 4 do índice recebe essa nota, sem ciclo (o 5 não depende do 4).

## Tuning Knobs

Os botões ficam em `assets/data/decision.json` (dados de balanceamento, ADR-0001), nunca no `config.json` do jogador. Toda variável `data file` das fórmulas é um botão; as `constant` não são.

| Botão | Padrão | Faixa segura | Aspecto do jogo | Se alto demais | Se baixo demais |
|---|---|---|---|---|---|
| `temperature` | 0,35 *(provisório; valor do protótipo)* | 0 – 2 | quão fielmente ele repete o que aprendeu **e** quanto ele mostra dúvida (D1) | acima de ~1 ele vira quase aleatório, os "erros" parecem bug e todo golem parece inseguro | em 0 é sempre a melhor nota: previsível, sem o "às vezes escolhe diferente", e só hesita em empate exato |
| `min_p` | 0,05 | 0 – 0,5 | quantas alternativas fracas ainda podem ser sorteadas | só sobram as quase iguais à melhor; o "às vezes escolhe diferente" fica raro | em 0, com 50 candidatos, a cauda leva até ~14% das escolhas para fora do estilo |
| `max_candidates` | 50 | 16 – 200 | custo de cada decisão e o que a poda corta | o custo cresce quase linear e pode estourar a meta com 8 golens | a poda corta demais e a escolha de alguns estilos some do conjunto |
| `max_refill_sources` | 4 | 1 – 4 | quantas fontes de água ele considera | (no teto: ocupa até 4 dos 8 lugares dos candidatos que não são tile) | com 1, o jogador não consegue ensinar a preferir uma fonte |
| `d_max` | 40 | 10 – 100 | até onde a distância "importa" | achata as diferenças perto do golem | tudo satura em "longe" |
| `dir_scale` | 10 | 5 – 30 | até onde a direção e a distância ao último tile diferenciam | achata as diferenças perto do golem | direção e proximidade saturam logo, e o estilo fica mais difícil de pegar |
| `wait_ticks` | 60 (1 s) | 10 – 600 | o ritmo do golem ocioso ou travado | demora a notar trabalho novo (mitigado: uma mudança no mundo o acorda, caso 2) | decide demais por segundo e treme |
| `revalidate_ticks` | 30 | 10 – 120 | o quão cedo ele percebe que o alvo mudou | anda até o fim por um alvo que já era | o custo extra de rodar a máscara toda hora |
| `max_consecutive_invalidations` | 3 | 1 – 10 | quando ele desiste e espera | gira muitas vezes antes de esperar | espera ao menor imprevisto |
| `wake_min_ticks` | 10 | 1 – 60 | o intervalo mínimo entre despertares por evento | demora a reagir a uma permissão nova | um evento que dispara todo tick faz o golem decidir todo tick |
| `max_consecutive_failures` | 3 | 1 – 10 | quando uma rede quebrada põe o golem em Falha | o log e o registro enchem antes de parar | um erro passageiro já põe o golem em Falha |
| `fault_backoff_ticks` | 600, dobrando até 36.000 | 60 – 36.000 | o intervalo entre tentativas de um golem em Falha | demora a voltar depois de um conserto | tenta e falha o tempo todo |

`max_decisions_per_tick` (padrão 2) é requisito deste documento, mas o botão mora no sistema 17 (a fila de decisões).

**Botões que interagem:**
- `temperature` e `min_p`: os dois decidem o que o golem faz **e** a dúvida que ele mostra (D1). Calibrar os dois **juntos**, no primeiro jogável, com o limiar do emote e `hesitate_max` do sistema 22.
- `d_max` e `dir_scale`: dependem do tamanho típico de uma área; se as áreas crescem (tiers altos), os dois precisam subir, ou as features saturam.
- `wait_ticks` e `max_consecutive_invalidations`: um valor alto do segundo com um baixo do primeiro faz o golem girar quase a cada tick.
- `max_candidates` e o tamanho dos canteiros: abaixo de ~20 candidatos de tile, as cotas de estilo da poda (D3) somem e só os mais próximos ficam.

Valores fora da faixa segura são presos à faixa na carga, com um aviso no log (AC-24).

**Botões que são de outros documentos (apontados, não duplicados):**
- tabela de atividades por tier: sistema 27 (Tiers) e o quick-spec `golem-activities-and-tiers.md`;
- temperatura e taxa de aprendizado do **treino**, e o tamanho do log de experiência: `learning-pipeline.md` (`TrainerSettings`);
- tamanho da camada escondida **por tier** (regra 13) e demais hiperparâmetros das redes: `assets/data/brain.json` (ADR-0002), com a tabela por tier do sistema 27;
- raio de visão por tier e número de passos do treino de fábrica: `locomotion.md` (sistema 7);
- orçamento de treino da noite: ADR-0001 (`NightTrainingBudgetMs`, em `ModConfig`).

**Não são botões (constantes de design):** o número de posições do layout (83, muda só por emenda com novo hash), o teto de 4 tipos de item por entrega, a lista de motivos de corte e a regra "uma observação libera a atividade" (regra 5a). `doubt_spread` foi **retirado** na revisão de 2026-11-28 (a dúvida nova não tem escala própria).

## Visual/Audio Requirements

O contrato não desenha nada, mas decide os **eventos** que a apresentação (sistemas 22 e 24) mostra.

| Evento do contrato | O que o jogador vê | Regra do art bible |
|---|---|---|
| Decisão tomada | O golem olha para o alvo antes de andar | 5.3: o olhar vai para a tarefa no trabalho |
| **Dividido** (dúvida alta, `doubt` acima de ~0,55; limiar do sistema 22) | Emote vanilla "?" e uma pausa antes de agir, proporcional à dúvida | 1.2, Princípio 1: postura e ritmo antes de número; emotes vanilla antes de qualquer quadro novo |
| **Bloqueado** (Travado, com causa) | Animação "Travado (murchar)" e o olhar na **causa**: na água se `NoWater`, na bolsa se `BagFull` ou `NotTaughtToSell`, no caminho se `Unreachable`. **Nunca** o emote "?" da dúvida | 5.3 e 5.4 |
| Invalidado | Uma pausa curta e o emote "..." antes de reorientar | emotes vanilla |
| **Sem trabalho** (`NoWork`) | A vida ociosa (enfeite) do sistema 22; nunca o murchar | 5.4: Idle e Sentar |
| Em falha (`BrainUnavailable`) | Fica parado em Idle, sem emotes repetidos; o texto é do sistema 24 | 5.4 |

Os três estados que o jogador precisa distinguir (**dividido**, **bloqueado** e **sem trabalho**) têm sinais diferentes, para que a dúvida do pilar *Mentes Visíveis* não se confunda com um bloqueio de regra.

- **Sem quadros novos:** tudo reutiliza Idle, Andar e Travado. A hesitação é *timing* e emote, e nunca uma pose nova.
- **O âmbar fica só no núcleo** (Princípio 3): nenhum evento do contrato usa âmbar em VFX ou UI. Quem mapeia a confiança no núcleo é o sistema 22, a partir de `doubt`.
- **Nunca número, barra ou ícone novo** (Princípio 1): o inspetor, que mostra as notas, fica atrás de flag de desenvolvedor e nunca no menu do jogador (nota C8).
- **Áudio:** nenhum no MVP; os cues são do Alpha (sistema 22/áudio).
- **Ativos novos:** nenhum, então não há `/asset-spec` a rodar para este sistema.

## Game Feel

| Alvo | Valor | Medido por |
|---|---|---|
| Custo da decisão (compute) | média ≤ 0,2 ms só no contrato (geração, máscara, poda, features, rede) e **p99 ≤ 1 ms** com a fotografia do adaptador, com 50 candidatos; no máximo `max_decisions_per_tick` (2) decisões no mesmo tick, e o golem na fila nunca congela (nota C10) | AC-20b |
| Intervalo entre terminar uma ação e começar a próxima (golem seguro, `doubt ≤ 0,15`) | no máximo 0,25 s, sem pausa artificial | playtest |
| Pausa visível de dúvida | de 0 s quando seguro até `hesitate_max` com dúvida total (1,3 s no protótipo; dono: sistema 22) | playtest |
| Reação a uma permissão recém-ensinada | o golem decide de novo no mesmo tick (caso 2) e reage visivelmente em até 0,5 s | playtest |
| Reorientar depois de invalidar | em até 0,5 s, sem tremor | playtest |

A **diferença de ritmo entre novato e mestre** (pausas longas contra ritmo constante) vem da dúvida e é do sistema 22.

## UI Requirements

O contrato não tem tela própria. Ele alimenta três lugares:
- **Menu do golem (25):** mostra as **permissões de venda do mestre** por tipo de item (ícone vanilla e nome, "o que [mestre] me ensinou a vender") e um "esquecer" por item ou todas, que vale para todos os golens do mestre. Sem números, em texto i18n.
- **Motivos de travamento (24):** lê a lista de cortes do registro e escolhe o que mostrar, em texto diegético; no `BagFull` com itens sem permissão, nomeia os tipos ("não sei vender X"); em Falha, mostra `BrainUnavailable`.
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
| a dúvida e a temperatura | protótipo `golemancy-golem-aprendiz` | `temperature = 0,35`, `hesitate_max = 1,3` (o `doubt_spread = 3` do protótipo foi retirado com a nova D1) | valores de partida testados |
| a revisão de 2026-11-28 | `design/gdd/reviews/brain-decision-contract-review-log.md` | 15 itens obrigatórios e as decisões Q1–Q4 | histórico |
| a regra visual | `design/art/art-bible.md` | 1.2, 3.4, 5.3, 5.4 | restrição |
| ordem do ciclo, `HostOnly`, `ModConfig` | `docs/architecture/adr-0001-mod-foundation.md` | Kernel, pipeline da noite | restrição técnica |
| rede, `BrainState`, `Policy`, hash do layout | `docs/architecture/adr-0002-neural-brain-library.md` | `Golemancy.Brain` | restrição técnica |

## Acceptance Criteria

Cada critério traz o preparo no GIVEN, um THEN mensurável e o tipo de evidência: **[Unitário]** (lógica e fórmulas, teste automático em `tests/unit/brain-decision-contract/`), **[Harness]** (mundo simulado, o mesmo código do jogo, sementes fixas), **[Integração]** (adaptador real do Stardew, log retido), **[Benchmark]** (relatório em `production/qa/evidence/perf-brain-decision-[data].md`, não bloqueia o CI) ou **[Playtest]** (protocolo e evidência retidos em `production/qa/evidence/`). Os mundos de teste são fixtures em arquivo, e não números soltos no teste.

### Regras da Seção C

- **AC-1 (regra 1) [Unitário].** GIVEN um golem executando uma ação, WHEN passam 600 ticks, THEN nenhuma decisão é produzida para ele. GIVEN um golem ocioso, WHEN um pedido chega, THEN sai exatamente uma decisão por pedido, e um segundo pedido durante a primeira é recusado.
- **AC-2 (regra 2) [Unitário].** GIVEN um mundo simulado com 20 tiles secos, 1 lago, bolsa vazia, nada maduro e um golem com água 4/8, WHEN uma decisão roda, THEN um espião confirma os seis passos na ordem (fotografia, geração, máscara, poda, pontuação, escolha), com a poda chamada uma vez e sem remover nada; o registro traz 22 candidatos (20 `water`, 1 `refill`, 1 `wait`), cortes `{harvest: NoTargetInArea, deliver: NoTargetInArea}` e a escolha.
- **AC-3 (regra 3) [Unitário].** GIVEN um mundo com reserva 0 e lago inalcançável, bolsa cheia de itens sem permissão e uma cultura madura, WHEN uma decisão roda, THEN o conjunto é `{wait}`, o estado é **Travada** e os motivos são `water: NoWater`, `refill: Unreachable`, `harvest: BagFull`, `deliver: NotTaughtToSell`. GIVEN uma área sem culturas e bolsa vazia, THEN o estado é **SemTrabalho**, e não Travada. Propriedade: em 1.000 mundos gerados com sementes fixas, `wait` está sempre no conjunto.
- **AC-4 (regra 4) [Unitário].** GIVEN o layout v1 e o tier Pedra, THEN há exatamente 18 posições de tipo (5 em uso, 13 reservadas), só existem fontes para `water`, `refill`, `harvest`, `deliver` e `wait`, e `till` nunca aparece como candidato.
- **AC-5 (regra 5) [Unitário].** Um caso por motivo: reserva 0 corta `water` com `NoWater`; reserva cheia corta `refill` com `ReserveFull`; um tile cercado de pedras gera um candidato `Unreachable`; `till` no tier Pedra dá `KindNotInTier`; sem nada maduro, `harvest` dá `NoTargetInArea`. Pares vizinhos: `KindNotInTier` + `NoTargetInArea` → `KindNotInTier`; `NoTargetInArea` + `NoWater` → `NoTargetInArea`. Um tile de cultura molhado **continua candidato**, com `is_wasteful = 1`. Todos os candidatos de um tipo `Unreachable` → o motivo do tipo é `Unreachable` (caso 7). Par novo: `NotDemonstrated` + `NoTargetInArea` → `NotDemonstrated`.
- **AC-5a (regra 5a, casos 21a e 21b) [Unitário].** GIVEN um golem recém-criado no tier Pedra, com culturas secas, maduras e água à mão, WHEN uma decisão roda, THEN o conjunto é `{wait}`, `water`, `refill`, `harvest` e `deliver` estão cortados com `NotDemonstrated`, e o estado é **SemTrabalho** (não Travada). WHEN chega `Demonstrated(golem, A1)`, THEN a decisão seguinte tem candidatos `water` e `refill`, e `harvest` continua `NotDemonstrated`. GIVEN dois golens A e B do mesmo mestre e uma entrega de nabo vista só por A, THEN A tem `deliver` de nabo e B tem a permissão de nabo mas `deliver` cortado por `NotDemonstrated`. GIVEN o cérebro de A apagado, THEN as liberações de A somem, as permissões do mestre continuam e a rede de passo de A é a de fábrica. O hash do layout é o mesmo antes e depois de qualquer liberação.
- **AC-6a (regra 6) [Unitário].** GIVEN 3 tipos de item na bolsa e permissão do mestre só para nabo, WHEN uma decisão roda, THEN só há `deliver` de nabo e os outros dois estão cortados com `NotTaughtToSell`. GIVEN nabo no baú e no inventário do jogador, e não na bolsa, THEN há 0 candidatos `deliver`.
- **AC-6b (regra 6) [Unitário].** GIVEN dois golens A e B do mesmo mestre, travados por `NotTaughtToSell`, WHEN chega `TaughtSell(mestre, couve-flor)`, THEN **os dois** decidem de novo no mesmo tick (respeitando `wake_min_ticks`) e `deliver` de couve-flor aparece nos dois. GIVEN um golem C de outro mestre, THEN C continua cortado. GIVEN a revogação de couve-flor no menu, THEN a próxima decisão de A e de B corta couve-flor com `NotTaughtToSell`. GIVEN o cérebro de A apagado (de volta ao em branco), THEN as permissões do mestre continuam.
- **AC-6c (regra 6, caso 13) [Unitário].** GIVEN a bolsa cheia de 2 tipos sem permissão e culturas maduras, THEN o estado é Travada, o motivo do tipo `harvest` é `BagFull`, o registro lista os 2 tipos sem permissão, e o `doubt` gravado não é usado como causa (o estado não é "dividido"). GIVEN a bolsa sem espaço livre mas com uma pilha de nabo com espaço, THEN a colheita de nabo é legal e a de abóbora é cortada por `BagFull` (caso 13a).
- **AC-7a (regra 7, D3) [Unitário].** GIVEN a fixture "canteiro retangular" com 60 tiles secos (as quatro cotas se sobrepõem), 2 fontes, 1 tipo a entregar e `max_candidates = 50`, THEN o total é exatamente 50, contém `wait`, as 2 fontes e a entrega, contém as 4 cotas de 11 tiles, e o restante são os tiles mais próximos do golem por passos, com desempate pela ordem de leitura.
- **AC-7b (D3) [Unitário].** GIVEN a fixture "cotas disjuntas" (as quatro cotas de 11 não se sobrepõem, união 44), THEN os 44 membros de cota estão todos no conjunto e as 2 vagas restantes são as mais próximas do golem. Nenhum membro de cota é removido em nenhuma das 1.000 fixtures geradas.
- **AC-7c (regra 7) [Unitário].** GIVEN exatamente 50 candidatos, THEN não há poda; GIVEN 51, THEN há poda. GIVEN 5 fontes de água, THEN só as 4 de menor custo são candidatas. GIVEN 6 tipos de item com permissão na bolsa, THEN só os 4 de maior quantidade (empate: menor id) viram candidatos. GIVEN metade dos tiles molhados, THEN nenhum tile molhado ocupa uma vaga de cota. GIVEN `has_last = 0`, THEN o ranking do último tile é pulado e sua cota vai para o preenchimento. Um tile reservado por outro golem não é gerado e não gera motivo de corte.
- **AC-8 (regra 8) [Unitário].** GIVEN um candidato escolhido cujo alvo o jogador colhe durante o caminho, WHEN passam `revalidate_ticks`, THEN a ação é cancelada, o resultado é `Invalidated(TargetGone)` e uma nova decisão começa. GIVEN o mesmo alvo colhido no tick da chegada, THEN o mesmo resultado na chegada. GIVEN outro golem rega o tile alvo, THEN a ação **não** é invalidada. GIVEN 3 invalidações seguidas, THEN o golem fica em Esperando por `wait_ticks`. GIVEN 2 invalidações, um `Done` e 1 invalidação, THEN não há espera forçada.
- **AC-9 (regra 9) [Unitário].** GIVEN o layout v1, THEN o vetor tem 83 posições (32 em uso, 51 reservadas) e o hash é o mesmo em processos diferentes (valor fixo no teste). Liberar uma posição reservada muda o manifesto e **não** muda o hash; trocar a ordem ou o identificador de uma posição muda o hash. GIVEN um cérebro criado pelo harness, THEN todo peso de entrada reservada é 0, e continua 0 depois de 1.000 passos de treino. GIVEN esse cérebro e uma posição recém-liberada com feature diferente de zero, THEN as notas são as mesmas de antes (tolerância 1e−6).
- **AC-10a (regra 10) [Unitário].** GIVEN a fixture de 80 tiles com tiles molhados e secos, WHEN `max_candidates` ∈ {16, 50, 200}, THEN as features de rank de todo tile mantido são idênticas bit a bit nas três execuções. GIVEN um tile reservado por outro golem ou cortado por `Unreachable`, THEN os ranks dos outros tiles não mudam.
- **AC-10b (regra 10) [Harness, provisório].** Métrica: fração das decisões em que a escolha com `T = 0` é igual à ação do professor. GIVEN os professores do Spike 3 (mais perto, ordem de leitura, zigue-zague), 2 dias de demonstração a partir do cérebro em branco, 10 sementes fixas e `TrainerSettings` fixos, WHEN o golem decide em 30 dias simulados, THEN a concordância por professor é pelo menos a concordância medida no Spike 3 menos 5 pontos (os números do Spike 3 são gravados neste documento antes de o critério bloquear); e um cérebro treinado no professor X concorda com o professor Y pelo menos 20 pontos a menos que com X. Fica ADVISORY até o `learning-pipeline.md` existir.
- **AC-10c (Player Fantasy, canteiro novo) [Harness].** GIVEN um cérebro treinado em ordem de leitura no canteiro A (6×10), WHEN ele trabalha no canteiro B (formato em L, 40 tiles, nunca visto), THEN pelo menos 18 das primeiras 20 regas, em cada uma de 10 sementes, regam o tile seco de menor índice na ordem de leitura.
- **AC-11 (regra 11) [Unitário].** GIVEN uma decisão com 34 candidatos, THEN o registro leve não tem features, o completo tem 34×32 valores, e o registro faz ida e volta em JSON exata (formato de float de ida e volta), para as 3 origens e os 4 resultados. GIVEN um golem travado por 600 ticks sem mudança, THEN só um registro de travamento é gravado.

### Fórmulas da Seção D

- **AC-12 (D1) [Unitário].** Com `T = 0,35`: `n = 1` → `doubt = 0`; `[5; 5; 0; 0; 0]` → `doubt ≥ 0,99`; `[4,2; 1,1; 0,9; 0,4; −0,3]` → `doubt ≤ 0,01`; `[1,2; 1,1; 1,0; 0,9; 0,8]` → `doubt = 0,92 (±0,01)`; `[3,0; 2,5; 0,5]` → `doubt = 0,39 (±0,01)`; `[2,5; −0,5]` → `doubt ≤ 0,01`. Paridade: `[5; 5; 0]` e `[5; 5; 0; 0]` dão o mesmo `doubt` (±0,01). Com `T = 0`: empate exato entre as duas melhores → 1, senão 0. A saída está sempre em [0, 1].
- **AC-13 (D2) [Unitário].** `[3,0; 2,5; 0,5]` com `T = 0,5` e `min_p = 0` → `p ≈ [0,727; 0,268; 0,005]` (±0,001); com `min_p = 0,05` → `p ≈ [0,731; 0,269; 0]`. 50 candidatos com 49 notas 2 abaixo da melhor e `T = 0,35`: sem corte, `p_max ≈ 0,86`; com `min_p = 0,05`, `p_max = 1`. `T = 0` escolhe a maior nota e não consome sorteio; empate exato entre `wait` e um tile com `T = 0` escolhe o tile, e entre dois tiles escolhe o de menor custo, depois o primeiro gerado. Diferenças de 1.000 e de 10.000 entre notas, e `T = 1e−6`, não geram estouro nem `NaN`. Com sorteios `u` injetados, a escolha segue a soma acumulada em ordem de geração; com `u` acima da soma arredondada, vale o último com `p > 0`. Em 10.000 sorteios com semente fixa, a frequência de cada candidato fica a ±0,02 de `p`.
- **AC-14 (D3) [Unitário].** `max_candidates = 50`, 2 fontes e 1 entrega, só `water` → `T_tile = 46` e `q = 11`; com 30 `water` e 10 `harvest` gerados → `T_water = 35`, `T_harvest = 11`, `q = 8` e `2`; `max_candidates = 16` com 8 que não são tile → `T_tile = 7` e `q = 1`. Propriedade: em 1.000 entradas com semente fixa, o total mantido nunca passa de `max_candidates` e `4 · q_k ≤ T_k`.
- **AC-15 (D4) [Unitário].** `rank_norm` com `n = 1` dá 0, com `n = 5` e índice 2 dá 0,5, e sem rank dá 1; `steps = 80` com `d_max = 40` dá `dist_norm = 1`; `dy` de um tile 15 acima com `dir_scale = 10` dá −1; `last_dist` com Manhattan 25 e `dir_scale = 10` dá 1; `time_frac` vale 0 às 6:00, 0,5 às 16:00 e 1 às 26:00; frações com denominador 0 dão 0.
- **AC-15b (D5) [Unitário].** GIVEN a fixture "vetor dourado" (um mundo fixo com um candidato de cada tipo), THEN as 83 posições de cada candidato são iguais às do arquivo de referência, inclusive: `is_needed` de `wait` = 0, ranks de `refill`/`deliver`/`wait` = 1, `item_fraction` só em `deliver` e em [0, 1], `last_dir_*` = 0 com menos de duas ações no dia, e todas as reservadas = 0.

### Casos de borda que poderiam ir quebrados

- **AC-16 (caso 3) [Unitário].** GIVEN uma rede que lança exceção em `Score`, ou devolve `NaN`, `+Inf` ou `−Inf`, WHEN o golem decide, THEN a escolha é `wait`, o resultado é `Failed(BrainError)` e nenhuma exceção escapa do contrato. GIVEN 3 falhas seguidas, THEN o golem entra em Falha com `BrainUnavailable(BrainError)`, nenhuma decisão é pedida antes de `fault_backoff_ticks`, o intervalo dobra a cada nova falha até o teto, e o log recebe exatamente 1 entrada de erro ao entrar em Falha.
- **AC-17 (caso 4) [Unitário].** GIVEN um cérebro com `LayoutHash` diferente do atual, THEN o espião de `Score` tem 0 chamadas, o registro marca `Failed(LayoutMismatch)` e a escolha `wait`, o golem fica em Falha com `BrainUnavailable(LayoutMismatch)`, o executor recebe 0 comandos de ação nos 600 ticks seguintes, e o log recebe no máximo 1 entrada. GIVEN o `BrainState` trocado por um de hash certo, THEN a decisão seguinte pontua normalmente. GIVEN o mesmo hash e outro manifesto, THEN a decisão pontua normalmente.
- **AC-18 (casos 18 e 19) [Unitário, provisório até o `learning-pipeline.md`].** GIVEN 60 tiles, 50 mantidos e uma ação do jogador num tile podado, WHEN o registro `Demonstration` é montado, THEN o conjunto de treino tem 51 candidatos e o rótulo é o tile do jogador. GIVEN uma ação ilegal, THEN o casador devolve "sem correspondência" e o contador de descartadas sobe 1.
- **AC-19 (caso 25) [Unitário].** GIVEN nenhum trabalho, nada a entregar e a reserva **não** cheia (então `refill` é legal), WHEN o golem escolhe `wait`, THEN o registro traz `NoWork` e o estado é SemTrabalho. GIVEN o mesmo mundo com a reserva cheia, THEN o mesmo resultado.
- **AC-19b (casos 2, 20, 21, 22) [Unitário].** GIVEN um golem travado por `NoWater`, WHEN a reserva muda, THEN ele decide de novo no mesmo tick; GIVEN 5 eventos em 5 ticks seguidos, THEN ele decide no máximo uma vez a cada `wake_min_ticks`. GIVEN um registro com outro hash, THEN é descartado e o contador sobe; com o mesmo hash e outro manifesto, é aceito. GIVEN uma subida de tier, THEN a camada escondida passa ao tamanho do tier novo, as notas dos candidatos antigos ficam iguais (1e−6), a decisão em curso não muda e os tipos novos só aparecem depois da liberação por demonstração (`NotDemonstrated` até lá). GIVEN um golem no começo do dia, THEN `has_last = 0` e as features do último tile valem 0.
- **AC-19c (pausa) [Unitário].** GIVEN um golem pausado, THEN nenhuma decisão é produzida; GIVEN o fim da pausa, THEN a decisão pedida usa uma fotografia tirada depois da pausa (o mundo mudado durante a pausa aparece nela).
- **AC-19d (entrega) [Unitário].** GIVEN 3 pilhas de nabo na bolsa e permissão para nabo, THEN há 1 candidato `deliver` de nabo, e o resultado `Done` deixa 0 nabos na bolsa.

### Entre sistemas e de jogo

- **AC-20a (com 4, 5, 9 e 17) [Integração, provisório].** GIVEN o adaptador real num teste de fazenda com 10 culturas secas, um lago e uma caixa de envio, WHEN um golem decide e executa 20 vezes seguidas, THEN 0 das 20 ações escolhidas falha a revalidação, toda ação passa na máscara na hora de agir, e o log do SMAPI tem 0 erros.
- **AC-20b (custo) [Benchmark].** GIVEN um mundo simulado que produz exatamente 50 candidatos (46 de tile, 3 que não são tile e `wait`), semente fixa, 100 decisões de aquecimento e 1.000 medidas na máquina de referência registrada no relatório, THEN a média só do contrato é ≤ 0,2 ms e o p99 com a fotografia do adaptador real é ≤ 1 ms. Um cenário de estresse (400 culturas, 4 fontes) também é medido e relatado. GIVEN 8 golens acordando no mesmo tick, THEN no máximo `max_decisions_per_tick` decidem nesse tick.
- **AC-21 (com 2 e 6) [Harness].** GIVEN uma fotografia de mundo fixa, um `BrainState` treinado e um golem no índice de decisão 0, WHEN 100 decisões seguidas são feitas, o `BrainState` e o índice passam pelo caminho real de salvar e carregar, e as mesmas 100 decisões são refeitas do índice 0, THEN as duas sequências de (tipo, alvo) são idênticas e todas as notas batem com tolerância 1e−6.
- **AC-22a (Pilar 1) [Harness].** GIVEN um canteiro de 60 tiles secos e um cérebro treinado com 2 dias de demonstração em ordem de leitura, WHEN 10 sementes rodam 1 dia cada, THEN em cada execução pelo menos 18 das primeiras 20 regas escolhem o tile seco de menor índice na ordem de leitura, e a média entre as sementes é ≥ 18,5.
- **AC-22b (Pilar 1) [Playtest].** Pelo menos 5 jogadores ensinam um estilo por 2 dias e assistem a 1 dia de trabalho autônomo. Afirmação: "O golem trabalha do jeito que eu ensinei", escala de 1 a 5. Passa se pelo menos 4 dos 5 dão nota ≥ 4 e se um golem de controle, ensinado num estilo diferente, recebe em média pelo menos 1 ponto a menos. O protocolo e as respostas ficam em `production/qa/evidence/`, com a assinatura do diretor criativo.
- **AC-23 (regra 5, decisão Q4; revisto em 2026-12-01) [Harness].** GIVEN um golem que começou em branco e viu **1 dia** de demonstração de um professor que nunca rega tile molhado (protocolo do Spike 3), a temperatura padrão e os 3 canteiros de teste padrão com 50% de tiles molhados, WHEN cada um roda 1 dia com 10 sementes, THEN menos de 2% das decisões `water` escolhem um tile molhado. (A versão anterior pedia isso de um cérebro inicial pré-treinado, que deixou de existir.)
- **AC-23b (regra 12) [Harness].** GIVEN a rede de passo só com o treino de fábrica padrão, a visão de Pedra e os mapas de teste do Spike 4 (5 sementes × 40 trajetos), THEN ela chega ao destino em pelo menos 90% dos trajetos e segue o mestre a até 3 tiles em pelo menos 90% do tempo. GIVEN a rede de passo sem treino, THEN ela chega em menos de 10% (o treino de fábrica é o que faz ela andar). Os números finais ficam no `locomotion.md`.
- **AC-23c (regra 13) [Unitário].** GIVEN uma rede de ação treinada de 16 neurônios e 100 decisões fixas, WHEN ela cresce para 24 neurônios, THEN as 100 notas ficam iguais (1e−6), os pesos e o estado do otimizador antigos são os mesmos, o hash do layout não muda, e depois de 100 passos de treino os pesos de saída dos neurônios novos deixam de ser todos zero.
- **AC-24 (Tuning Knobs) [Unitário].** GIVEN um `decision.json` com `temperature = 5`, `min_p = −1` e `max_candidates = 4`, WHEN ele é carregado, THEN os valores ficam presos a 2, 0 e 16, e o log recebe um aviso por botão, uma vez.

### Lacunas e linhas difíceis de testar

- **AC-10b** depende do `learning-pipeline.md` e dos números do Spike 3; fica ADVISORY até os dois existirem. A prova de jogo é o AC-22b.
- **AC-18, AC-20a e AC-21** dependem de sistemas sem GDD (5, 6, 9, 17, 18) e ficam **provisórios** até esses documentos existirem.
- **AC-20b** é benchmark, e não teste de CI (asserções de tempo violam a regra de determinismo). Se ele deve bloquear em p99 é decisão do produtor e do technical-director.
- **Os casos 9 e 23** (preferir `wait` a encher sem trabalho; laços sem ganho) são comportamento aprendido e ficam como pergunta de playtest. A parte de máscara do caso 9 (`refill` continua legal) está no AC-19.
- **As telas** (lista de permissões no menu, texto dos motivos) são dos sistemas 24 e 25 e precisam de captura de tela retida nas histórias deles; este documento só testa os dados que elas recebem (AC-3, AC-6c, AC-16, AC-17).

## Open Questions

Como o projeto é um hobby sem prazo, a data de cada pergunta é um **marco**, e não uma data de calendário.

| # | Pergunta | Dono | Resolver antes de |
|---|---|---|---|
| 1 | ~~Criação da rede com máscara de entradas reservadas.~~ **Resolvida na revisão de 2026-11-28:** não é preciso operação nova; o harness zera os pesos. Fica a **emenda do ADR-0002**: hash de `posição:identificador` com o estado num manifesto, e nenhum decaimento ou regularização em pesos de entradas reservadas. | technical-director | aceitar o ADR-0002 |
| 2 | Calibrar `temperature`, `min_p`, o limiar do emote e `hesitate_max` (sistema 22) **juntos**, com uma meta de comportamento: um golem treinado sai da sua escolha mais provável em 5% a 10% das decisões. | game-designer, ai-programmer | o primeiro jogável |
| 3 | ~~Permissão por qualidade ou compartilhada?~~ **Resolvida (Q2):** por jogador mestre, qualquer qualidade, compartilhada entre os golens dele. Permissão por qualidade fica para depois do MVP. | Christian (game-designer) | — |
| 4 | Vida ociosa: o enfeite (vagar, sentar, conversar) entra no sistema 22; os hobbies com efeito (limpar, pegar itens, pescar) viram atividades ensinadas, com "tempo livre" ligável, no Vertical Slice. Incluir uma histerese para o golem sem trabalho não fazer viagens aleatórias para encher. | game-designer, art-director | `golem-feedback.md` |
| 5 | Forma exata do `ISaveParticipant`, do armazenamento das permissões por mestre e do índice da decisão no dia. | lead-programmer | `golem-entity.md` |
| 6 | Assinatura exata do **casador** de ações do jogador (resultado "casou", "ilegal" ou "podado"). | ai-programmer | `learning-pipeline.md` |
| 7 | O registro de **tiles reservados** (qual sistema guarda, como o `IWorldView` o consulta, e como evitar dois golens se invalidando em ciclo). | gameplay-programmer | `farm-tasks.md` |
| 8 | ~~Corrigir a linha do sistema 4 no índice (o adaptador depende de 5 e 9).~~ **Resolvida em 2026-11-28.** | Claude | — |
| 9 | Medir a **taxa de ações do jogador podadas** (resultado "podado" do casador). Uma taxa alta indica estilos (espiral, diagonais) que a poda apaga, e pede novos rankings ou mais `max_candidates`. | ai-programmer | o primeiro jogável |
| 10 | Coordenadas absolutas normalizadas (relativas à área) nas posições de extensão, para suavizar os ranks que mudam quando tiles são regados. | ai-programmer, systems-designer | o primeiro jogável |
| 11 | Proteção contra **ensino acidental** de venda (uma entrega sem querer com um golem seguindo): confirmação visível, duas observações ou gesto deliberado. | game-designer | `follow-and-capture.md` |
| 12 | **Prioridade por cultura** (valor, maturação, tipo) nas posições de extensão 77–82, depois do MVP, sem quebrar saves. | game-designer | Vertical Slice |
| 13 | A assinatura de `Policy` no ADR-0002 (`IReadOnlyList<float[]>`) força uma alocação por candidato; avaliar um buffer plano reutilizado. | technical-director | aceitar o ADR-0002 |
| 14 | ~~Emenda 2 do ADR-0002.~~ **Escrita em 2026-12-01** (ADR ainda Proposed): `GrowHidden` com saída zero, neurônios novos no fim e relógio do Adam por parâmetro (`ParamClockStart`, que também cobre posições liberadas); tamanho fora do hash; dois `BrainState` por golem; rede de ação criada em branco no jogo (`BrainFactory.CreateBlank`), só a de passo vem de arquivo de fábrica. TD-ADR: CONCERNS, as 4 correções aplicadas. | technical-director | aceitar o ADR-0002 |
| 15 | Calibrar os tamanhos da camada escondida por tier (16/24/32/48/64 são proposta) e ver se crescer muda o ritmo de aprendizado de um jeito que o jogador perceba. | ai-programmer, systems-designer | GDD de Tiers (27) |
| 16 | Uma observação basta para liberar uma atividade (regra 5a), ou um gesto acidental (regar um tile sem querer com o golem seguindo) libera cedo demais? Mesma família da pergunta 11. | game-designer | `follow-and-capture.md` |
| 17 | Como o jogador sinaliza **se** quer ser seguido, e qual rede decide isso (regra 12). | game-designer, ai-programmer | `locomotion.md` |
