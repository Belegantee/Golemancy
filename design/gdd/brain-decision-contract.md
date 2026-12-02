# Brain Decision Contract

> **Status**: In Review (terceira revisão de 2026-12-01: NEEDS REVISION, 9 bloqueantes; os 9 foram aplicados na mesma data, e a rede de passo, o orçamento do trajeto e as regras de `Lost` foram movidos para `design/gdd/locomotion.md` (Open Question 24). Antes, a re-review deu 11 bloqueantes e o primeiro `/design-review` deu 13, todos aplicados. Aguarda nova re-review numa sessão nova, junto com o `locomotion.md`. Log: `design/gdd/reviews/brain-decision-contract-review-log.md`)
> **Author**: Christian + Claude
> **Last Updated**: 2026-12-01
> **Last Verified**: 2026-11-28
> **Implements Pillar**: Ensinado por Mim (principal); Mentes Visíveis; Tiers que Importam
> **Creative Director Review (CD-GDD-ALIGN)**: **CONCERNS 2026-12-01** (substitui o APPROVED condicional de 2026-11-28). Vira APPROVED quando os itens 1, 2, 4, 5 e 13 estiverem resolvidos, as condições C1 (a rede de passo não é cópia da visão: AC-23d) e C2 (a busca global nunca move o golem: regras 7 e 12a) estiverem escritas, e existir o AC de aprender a andar vendo (AC-23e); C3 (visão local que cresce por tier) está na regra 12. Tudo isso foi escrito na revisão de 2026-12-01. **Re-carimbado CONCERNS na re-review de 2026-12-01**, com as condições C1′ (AC-23d só em trajetos mais longos que R, com ablação), C2′ (a visão é um sentido local permitido), C3, C4 (regra 6a honesta e com consentimento) e C5 (o dia 0 lê como aprendiz); as cinco foram escritas na mesma data (regras 5a, 6a e 12, AC-23d) e aguardam a próxima re-review. **Terceira revisão (2026-12-01): CONCERNS mantido.** C2′, C3, C4 e C5 atendidas; C1′ não atendida (oráculo fora da janela e piso de chegada), agora escrita no AC-L5 do `locomotion.md`; C5 com a exigência de visibilidade para o sistema 22. Aguarda a próxima re-review. Observações originais: Discovery tem entrega fina aqui e depende da prática do sistema 18; sentidos e memória por tier ficam para o GDD de Tiers (27); a vida ociosa precisa continuar como pano de fundo no sistema 22.

## Summary

O contrato de decisão é a camada entre o mundo do Stardew e o cérebro do golem: a cada decisão, gera as ações legais, aplica as travas duras (inclusive "o golem nunca vende"), transforma cada ação em números que carregam o estilo de quem ensinou, deixa a rede dar nota e grava por quê. Para o jogador, é o que faz o golem decidir do jeito que ele mostrou, hesitar quando não tem certeza e parar mostrando o motivo quando não pode agir. Existe porque tudo o que um golem pode aprender passa por aqui, e porque um layout de features que muda sem cuidado apagaria os cérebros salvos.

> **Quick reference** — Layer: `Foundation/Feature` · Priority: `MVP` · Key deps: `Mod Foundation (1), Neural Brain Library (2), Golem Entity (5); provisórias: Area Model (8), Tool Body (9); leves: Demonstration Session (12), Locomotion (7)`

## Overview

O contrato de decisão é a camada que fica entre o mundo do Stardew e o cérebro do golem. Toda vez que um golem precisa decidir o que fazer a seguir, o contrato (1) consulta o mundo por uma interface que não conhece o jogo (`IWorldView`); (2) gera a lista de **ações candidatas legais** naquele instante, aplicando as travas duras (tile fora da área, sem água para regar, item que o jogador nunca ensinou a vender, atividade de um tier que o golem não tem); (3) transforma cada candidato num vetor de números (as *features*), que inclui o que codifica o estilo de quem o ensinou; (4) entrega os vetores à rede, que dá uma nota a cada um; e (5) escolhe e grava um **DecisionRecord** com os candidatos, as notas, a escolha, o que foi cortado e por quê.

O jogador nunca vê o contrato; vê o golem decidir. Mas tudo o que um golem pode aprender passa por aqui: uma ação que não é candidato nunca é escolhida, um estilo que não é feature a rede não consegue pegar, e um layout de features que muda sem cuidado apaga os cérebros salvos. Por isso o contrato é um **gargalo de propósito**: pequeno, estável, coberto por testes e escrito para rodar sem o jogo, de modo que o harness de teste e o treino de fábrica do andar (sistema 19) rodem o mesmo código que roda dentro do Stardew. Não existe cérebro inicial de atividades: o golem nasce em branco e só faz uma atividade depois de ver o mestre fazê-la (Pilar 1). As decisões técnicas por trás dele estão no ADR-0001 (ordem do ciclo e da noite) e no ADR-0002 (a rede e os assemblies `Golemancy.Brain` e `Golemancy.Contract`).

## Player Fantasy

Você ensina um aprendiz e, um dia, ele faz do seu jeito sem você olhar. É isso que o contrato entrega: a sensação de ter mostrado uma coisa a alguém e de reconhecer, de longe, o seu próprio jeito de fazer no que ele faz sozinho.

O momento que importa é pequeno. Depois de dois dias de Modo Seguir, você vê o golem regar o canteiro na mesma ordem em que você sempre rega, da esquerda para a direita, linha por linha, e quando você arruma um canteiro novo ele segue a mesma ordem ali também. Você não escolheu uma regra numa lista nem configurou nada: você mostrou, e ele pegou. *"Toda habilidade de um golem nasce de algo que você mostrou a ele."* (Pilar 1, *Ensinado por Mim*)

**O que "o seu jeito" quer dizer no MVP (decisão do usuário, 2026-11-28):** é a **ordem espacial** do trabalho: por linha, por coluna, o mais perto primeiro, a partir de onde parou, em zigue-zague. Preferências por **cultura** (colher as abóboras primeiro, deixar a carambola para depois) **não** entram no MVP; elas cabem depois nas posições de extensão do layout, sem quebrar cérebros salvos (regra 9). O documento não promete mais do que as features carregam.

Em volta desse momento, duas certezas menores. Ele hesita de verdade: quando está dividido entre duas escolhas quase iguais, para um instante, escolhe, e às vezes escolhe diferente de você (Pilar 2, *Mentes Visíveis*). E ele respeita o que é seu: nunca vende nada (guarda num baú e deixa a venda com você), e quando não pode agir, para e mostra o **motivo** (que é um bloqueio, e não uma dúvida), em vez de agir errado em silêncio (antipilar "NOT vender, nunca").

**O que o resto do documento precisa entregar para que isso seja verdade:**
- o estilo espacial tem de caber nas features e sobreviver à poda (Detailed Design e Formulas D3–D5);
- a dúvida tem de sair da mesma distribuição que decide a escolha e ficar no `DecisionRecord` (Formulas D1 e D2);
- cada corte da máscara tem de ter um motivo legível, apresentado como bloqueio e nunca como dúvida (Detailed Design, máscara e baús).

## Detailed Design

### Core Rules

**1. Quando o golem decide: dois tipos de decisão.** O contrato faz dois tipos de decisão, com regras diferentes (revisão de 2026-12-01, item 1):
- **Decisão de ação** (rede de ação, regras 2 a 11): o golem decide **o que fazer** quando está ocioso: ao começar o dia, ao terminar ou cancelar uma ação, ao sair de Travada, SemTrabalho, Esperando ou Perdido, e depois de esperar. Nunca a cada tick e **nunca enquanto executa uma ação** (do momento em que a escolha é entregue até o resultado). Quem pede é o loop de trabalho (17), que também executa a ação escolhida. É ela que avança o **índice da decisão no dia** (D2) e que entra na fila de `max_decisions_per_tick` (sistema 17).
- **Decisão de passo** (rede de passo, regra 12): o golem decide **cada passo** enquanto anda até o ponto de ação da ação em curso, e enquanto segue o mestre (estado Seguindo). Andar faz parte de executar a ação, então decidir um passo **não** é decidir uma ação: a decisão de passo **não** avança o índice da decisão no dia, **não** entra na fila de `max_decisions_per_tick` (custa ~7,5 µs) e usa o **seu próprio gerador** (D2). Por padrão ela escolhe a maior nota (`step_temperature = 0`, sem sorteio).
- O contrato só devolve a decisão; quem executa a ação é o 17, e quem executa o passo é a locomoção (7).

**2. O pipeline de uma decisão**, sempre nesta ordem:
1. **Fotografia.** O `IWorldView` entrega o estado deste golem: posição, tier, reserva de água, bolsa, as atividades que ele já viu alguém fazer, área de trabalho, os dois últimos tiles em que agiu hoje, os baús que ele pode usar, as reservas de tile de outros golens e a grade de passabilidade **do mapa inteiro** em que ele está, com o número de versão dela (`locomotion.md`, L2). A grade não se limita à área, porque fontes de água e baús ficam muitas vezes fora dela (terceira revisão, item 1). Tudo o que o resto do pipeline lê vem desta fotografia; nada consulta o jogo depois dela.
2. **Geração.** Cada fonte de candidatos ativa (uma por tipo de ação que o tier permite) gera os candidatos brutos.
3. **Máscara.** As travas duras (regra 5) cortam os candidatos ilegais e anotam o motivo.
4. **Poda.** Se sobrarem mais que `max_candidates` (padrão 50), uma poda genérica (regra 7) reduz o conjunto.
5. **Pontuação.** O extrator monta o vetor de features de cada candidato, a rede dá uma nota, e a política transforma as notas em probabilidades (softmax com `temperature` e corte `min_p`, Formulas D2).
6. **Escolha e reserva.** O golem sorteia pela probabilidade com o gerador de decisão (D2), **reserva o alvo** (regra 7, na mesma chamada), grava o `DecisionRecord` e entrega o candidato escolhido ao executor.

O pipeline roda inteiro **numa única chamada**, sem esperar ticks entre os passos, e **dentro de uma única fronteira de exceção** que começa antes da fotografia (item 12 da revisão): nenhuma exceção do `IWorldView`, da geração, da máscara, das features ou da rede escapa do contrato para o Kernel (casos 3 e 3a). A poda é sempre chamada; com `max_candidates` ou menos candidatos, ela não remove nada.

**3. `wait` é sempre legal.** O candidato `wait` existe em toda decisão e nunca é cortado, então a rede nunca fica sem opção. Escolher `wait` significa ficar parado por `wait_ticks` e decidir de novo. Os motivos de corte se dividem em dois grupos:
- **Resolvíveis** (o jogador pode resolver): `NoWater`, `BagFull`, `ChestFull`, `Unreachable`.
- **De falta de trabalho:** `KindNotInTier`, `NotDemonstrated`, `NoTargetInArea`, `ReserveFull` (encher com a reserva cheia não é bloqueio) e `UntrainedWasteful` (regra 5a).

**Trabalho** é um candidato que faz a fazenda andar: `water` ou `harvest` com `is_needed = 1`, e `haul`. `refill` é **apoio** (prepara o trabalho, mas não é trabalho), `wait` não é nada, e regar um tile molhado não é trabalho. Um corte **esconde trabalho** quando o que ele cortou seria trabalho: no nível do tipo, se o tipo tinha alvo com `is_needed` na área (por exemplo, `NoWater` com tiles secos); no nível do candidato, se aquele candidato teria `is_needed = 1` (`BagFull` numa colheita, `ChestFull`, `Unreachable` num tile seco).

O estado depois de uma decisão que termina em `wait` (por ser o único legal ou por escolha da rede) segue esta precedência (re-review de 2026-12-01, item 2):
- **Travado (bloqueio):** **nenhum candidato de trabalho é legal** e pelo menos um corte resolvível esconde trabalho. É o golem que quer trabalhar e não pode. Inclui o golem com reserva 0, tiles secos e `refill` legal que escolhe `wait`: nenhum `water` é legal, o `NoWater` esconde trabalho, então ele aparece **Travado com `NoWater`** (olhando para a água), como decidiu o diretor criativo. A lista de motivos vai para o registro e para o sistema 24.
- **Sem trabalho (`NoWork`):** nenhum candidato de trabalho é legal e nenhum corte resolvível esconde trabalho. `refill` legal **não** impede este estado (encher sem trabalho é escolha aprendida, caso 9). Não há nada a fazer, ou nada que ele já saiba fazer. A apresentação mostra a vida ociosa (caso 25), e nunca a animação de travado. Quando há pelo menos um `NotDemonstrated` **e** o tipo cortado teria alvo na área, a marca é **`NoWork(Untaught)`**: "esperando ser ensinado", e não "a fazenda está pronta" (sistemas 22 e 25).
- **Espera curta (hesitação):** havia trabalho legal e a rede preferiu `wait`. Não há estado novo nem animação de travado; é só uma pausa, e a decisão seguinte vem em `wait_ticks`. Antes da re-review, este caso podia virar Travado e mostrava bloqueio onde só havia hesitação.

**4. Os tipos de ação.** São 18, todos reservados no layout desde o MVP. Só os 5 do MVP têm fonte de candidatos (`water`, `refill`, `harvest`, `haul` com uma fonte restrita, e `wait`); os outros 13 (inclusive `deliver`, que nunca é liberado) ficam zerados e nunca aparecem como candidatos nem como cortes.

| Tipo | Atividade | Família (tier) | Alvo | MVP |
|---|---|---|---|---|
| `water` | A1 regar | Pedra | tile de cultura | sim |
| `refill` | A1 encher | Pedra | fonte de água | sim |
| `harvest` | A2 colher | Pedra | tile com cultura madura | sim |
| `deliver` | — (nunca: o golem nunca vende, regra 6) | — | — | reservado, **nunca liberado** |
| `wait` | esperar | todos | o próprio golem | sim |
| `haul` | **A3 guardar no baú** (fonte restrita do MVP, regra 6a); o A8 completo (transportar e organizar) é Cobre | Pedra (só guardar) | baú | sim, restrito |
| `clear_debris` | A4 limpar | Pedra | detrito | reservado |
| `till`, `plant`, `forage` | A5 a A7 | Cobre | tile, item | reservado |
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
| 7 | `ChestFull` | `haul` (guardar) num baú que não aceita nenhum dos itens a guardar | um candidato |
| 8 | `Unreachable` | não há caminho até o ponto onde o golem fica | um candidato |
| 9 | `UntrainedWasteful` | um candidato com `is_wasteful = 1` (regar um tile molhado) de uma atividade **ainda sem treino** (regra 5a) | um candidato |

- **O motivo de um tipo** (o que o sistema 24 mostra) é o motivo do tipo todo, se houver; senão, o motivo mais frequente entre os candidatos cortados, com desempate pela ordem da tabela.
- **Regar um tile molhado não é corte depois do primeiro treino** (decisão do usuário, Q4). Continua candidato e a rede aprende a evitar (`is_wasteful` é uma feature). Enquanto a atividade está sem treino (dia 0), ele é cortado com `UntrainedWasteful` (regra 5a), para que o aprendiz desajeitado não pareça bug. O preço dessa escolha é coberto por uma exigência sobre o golem recém-ensinado: depois de um dia de demonstração, ele escolhe tiles molhados em menos de 2% das decisões nos canteiros de teste (AC-23), para que os primeiros gestos de um aprendiz não pareçam bug. (Antes de 2026-12-01 a exigência era sobre um cérebro inicial pré-treinado, que deixou de existir.) Vale também para os outros erros "possíveis mas ruins".
- Um candidato fora da área nunca é gerado; a área é um filtro de geração, e não um corte.
- `TargetGone` (o alvo não existe mais, saiu da área ou deixou de ter cultura) é um 10º motivo, usado **só em invalidação** (regra 8) e fora da ordem da máscara.
- **`KindNotInTier` só vale para tipos que têm fonte de candidatos.** Os tipos reservados sem fonte (os 13 que não existem no MVP) não geram candidatos nem cortes e não aparecem no registro.
- `BrainUnavailable(motivo)` (`BrainError`, `WorldError` ou `LayoutMismatch`) não é corte de candidato: marca o golem inteiro quando a decisão não pode ser feita (casos 3, 3a e 4), para que o sistema 24 tenha uma causa a mostrar.
- `Blocked` é o motivo da máscara de **passo** (regra 12) e não entra nesta tabela.

**5a. Só faz o que já viu (decisão do usuário, 2026-12-01).** O golem nasce em branco: nenhuma atividade tem fonte de candidatos liberada até ele ver o mestre fazê-la.
- A liberação é **por golem e por atividade**, e não por tipo de ação: A1 (regar) libera `water` e `refill`; A2 (colher) libera `harvest`; A3 (guardar no baú) libera a fonte completa de `haul` (regra 6a). `wait` nunca precisa de liberação, e o guardar com a bolsa cheia (o recurso da regra 6a) também não: é a exceção consciente ao Pilar 1.
- Ela nasce quando o golem **está seguindo** um jogador e o casador da captura (sistemas 11 e 12) reconhece uma ação daquele jogador da atividade (por exemplo, ele rega um tile com este golem seguindo). Basta uma observação. O evento é `Demonstrated(golemId, activity, demonstratorId)`, só no anfitrião.
- **O casador não depende da liberação** (terceira revisão, item 4). Antes, havia um ciclo: o casador procura a ação do jogador entre os candidatos do golem, mas uma atividade não liberada não tem candidatos. A regra: para o casador, as fontes geram os candidatos de **todas** as atividades do tier, liberadas ou não, e a liberação (`NotDemonstrated`) só é aplicada depois, na máscara da decisão do golem. E o casador compara a ação com o estado do mundo **antes** dela (a fotografia do tick anterior à ação: o tile estava seco antes de ser regado, a cultura estava madura antes de ser colhida, a bolsa do jogador tinha o item antes de ele ir para o baú). Assim, a primeira rega casa com um candidato `water` de um tile seco, mesmo com A1 ainda não liberada.
- **Esquecer uma atividade (`Revoked`)** (terceira revisão, item 4). O mestre pode fazer um golem esquecer uma atividade, pelo menu do golem (sistema 25), uma de cada vez. O evento é `Revoked(golemId, activity)`, só no anfitrião, e faz:
  - **máscara:** a atividade volta a `NotDemonstrated` na hora; uma ação dela em curso termina com `Interrupted` (reserva solta). Esquecer A3 volta o golem ao recurso da bolsa cheia (regra 6a);
  - **número de treinos:** o da atividade volta a 0, então, se ela for ensinada de novo, começa **sem treino** (com o corte `UntrainedWasteful`);
  - **exemplos:** os registros `Demonstration` e `ImitationBeside` daquela atividade, deste golem, saem do log de aprendizado (quem apaga é o sistema 18), para não voltarem num treino futuro;
  - **pesos:** os pesos da rede de ação **não** voltam atrás (não existe "desaprender" numa rede). O que ele aprendeu fica escondido enquanto a atividade estiver esquecida, porque a máscara corta tudo dela, e pode reaparecer em parte se ela for ensinada de novo. O documento diz isso com honestidade; o menu diz "esquecer", e não "apagar o que aprendeu". Para apagar tudo, existe "apagar o cérebro" (abaixo).
  - Esquecer não muda o layout nem o hash, e não mexe no estado dos baús do mestre.
- **Qualquer jogador pode ensinar; o crédito é do mestre do golem** (decisão do usuário, Q3; item 3 da revisão). Um farmhand que rega com o golem do anfitrião seguindo libera A1 para esse golem. O `demonstratorId` vai para o registro e para o aviso visível (abaixo), mas não muda de quem é a liberação.
- **Dia 0: o aprendiz desajeitado** (decisão do usuário, Q1; item 4 da revisão). A atividade vira candidata **na hora** da liberação, com a rede de ação ainda sem treino (criada em branco, `BrainFactory.CreateBlank`, ADR-0002). Até o primeiro treino que use exemplos daquela atividade, o golem escolhe **quase ao acaso entre as ações legais**, de propósito: a máscara continua valendo inteira, então ele nunca faz nada ilegal, só faz sem estilo.
  - **`untrained` é por atividade**, e não pela rede (re-review, item 4): o golem guarda, por atividade, quantos treinos já usaram exemplos dela (sistema 6). A atividade está **sem treino** enquanto esse número é 0. Um golem que já rega bem e acabou de ver uma colheita tem A1 treinada e A2 sem treino. O número sobe no treino da noite e no ajuste leve na sessão, se o sistema 18 o fizer.
  - O registro marca `untrained = 1` quando a atividade do candidato **escolhido** está sem treino, e guarda a lista das atividades sem treino. O sistema 22 lê a marca para mostrar o jeito desajeitado.
  - **Uma atividade sem treino não faz o que é inútil:** os candidatos com `is_wasteful = 1` dela (regar tile molhado) são cortados com `UntrainedWasteful` (regra 5, motivo 9, falta de trabalho). Assim o "quase ao acaso" do dia 0 escolhe entre coisas que fazem sentido, e o aprendiz lê como aprendiz (condição C5 do diretor criativo). O corte some no primeiro treino e daí em diante a rede é quem aprende a evitar o desperdício (AC-23). O estilo é medido depois de 1 dia de demonstração e 1 noite de treino (AC-23), nunca no dia 0 (AC-5b).
- A liberação é **do golem**, e não do mestre: cada golem tem a sua mente e precisa ver com os próprios olhos. Um golem que viu o mestre guardar nabo num baú ganha A3; outro golem do mesmo mestre continua só com o recurso da bolsa cheia (regra 6a) até ver alguém guardar.
- `NotDemonstrated` **não é travamento**: um golem que só tem cortes `KindNotInTier`, `NotDemonstrated` ou `NoTargetInArea` está **SemTrabalho** (regra 3) e mostra a vida ociosa. O menu do golem (25) lista as atividades do tier que ele ainda não viu, para o jogador saber o que mostrar.
- A liberação é gravada com o golem (sistema 6). **Apagar o cérebro** volta o golem ao em branco: apaga as liberações e o que ele aprendeu, mas mantém o estado dos baús do mestre (regra 6a) e o andar de fábrica (regra 12).
- A liberação não muda o layout nem o hash: é máscara, e não feature.

**6. O golem nunca vende (antipilar; decisão do usuário, 2026-12-01).** Nenhum golem, em nenhum tier, põe itens na caixa de envio ou em qualquer destino que gere dinheiro. Não existe permissão de venda, ensinada ou configurada.
- **Por quê (usuário):** "ele pode acabar vendendo algo que ele aprendeu que era vendível, mas naquela ocasião, o jogador precisava e queria." O que o jogador quer guardar muda de um dia para o outro, então só o jogador decide o que vender.
- **O que substitui a venda:** o golem **guarda** o que colhe num baú (regra 6a), e o jogador vende quando quiser.
- **No layout:** o tipo `deliver` continua reservado (posição 3) e **nunca é liberado**, sem fonte de candidatos em nenhum tier. Tirá-lo do layout mudaria o hash sem ganho; a posição fica como reserva morta, sempre 0. Uma entrega futura que não seja venda (por exemplo, abastecer uma máquina) usa o seu próprio tipo (`machine`), e não `deliver`.
- **Substitui** a regra "vender só o ensinado" (permissões por item do mestre, `TaughtSell`, o motivo `NotTaughtToSell`), que valia até a re-review de 2026-12-01.

**6a. Guardar no baú (A3) e o recurso da bolsa cheia.** O golem guarda o que colhe num baú. Com A3 liberada, ele aprende **qual baú e quando** vendo o mestre; sem A3, um recurso roteirizado guarda só com a bolsa cheia, para ele nunca ficar parado o dia todo (decisão do usuário, Q4).
- **Tipo:** `haul`, com uma **fonte restrita** no tier Pedra: só guardar o que está na bolsa. A posição de `haul` no layout está em uso (manifesto; o hash não muda, regra 9). O A8 completo (transportar entre baús e **organizar por categoria**) continua no Cobre e amplia esta fonte.
- **Com A3 liberada** (o golem viu alguém pôr itens num baú, regra 5a): a fonte gera candidatos sempre que a bolsa tem pelo menos uma pilha. **Quando** ir (com a bolsa pela metade, cheia, no fim do dia) e **qual** baú são escolhas da rede, aprendidas como as outras.
- **Sem A3 (o recurso da bolsa cheia):** a fonte só gera candidatos quando a bolsa não tem espaço livre (`bag_full = 1`). Fora disso, a fonte não acha alvo (`NoTargetInArea`), um motivo de falta de trabalho.
- **O recurso é uma exceção ao Pilar 1 ("toda habilidade nasce de algo que você mostrou") e é roteirizado, escrito como tal** (re-review, item 9; condição C4 do diretor criativo). Antes de A3, a rede escolhe **qual** dos baús candidatos, mas **não aprende nada** que alguém mostrou: ele guarda sem estilo e sem ter visto. O documento não finge o contrário. O que limita a exceção é o consentimento do jogador, abaixo, e o fato de que ela some na prática assim que o jogador mostra onde guardar.
- **Candidatos:** a fonte gera um candidato bruto por baú permitido (os marcados, se houver um utilizável; senão, todos os `Allowed` e `Designated`); a máscara corta os que não aceitam nenhuma das pilhas da bolsa (`ChestFull`) e os sem caminho (`Unreachable`); depois da máscara, ficam os `max_store_chests` (4) legais de menor custo (empate: ordem de leitura do ponto de acesso). Guardar deposita **todas as pilhas da bolsa** que o baú aceita.
- **Consentimento (condição C4):**
  - **Baú dos golens (preferido):** o mestre pode marcar um ou mais baús como "baú dos golens". Se existe pelo menos um baú marcado, permitido e alcançável, **só os marcados** são candidatos. Sem nenhum marcado utilizável, vale qualquer baú permitido (decisão Q4 do usuário; o diretor criativo recomendou o baú marcado e ele entra como preferência, e não como exigência).
  - **"Golens não usam este baú":** o mestre pode excluir um baú. Um baú excluído nunca é candidato nem corte (como a geladeira). Excluir um baú no meio de um `haul` para ele revalida na hora (regra 8) e termina com `Invalidated(TargetGone)`, sem guardar nada.
  - **Aviso no primeiro uso:** a primeira vez que um golem do mestre guarda num baú que nunca recebeu itens de golem, sai um aviso na tela do mestre ("[golem] guardou [itens] em [baú]"), com o caminho para marcar ou excluir o baú. Um aviso por baú, não por viagem.
  - O estado de cada baú (`Designated`, `Allowed` ou `Excluded`, padrão `Allowed`) é dado do mestre, gravado pela persistência (6) e lido pelo adaptador; como o jogador marca e exclui (interação no baú ou menu) é do sistema 25 e do `/ux-design`.
- **Bolsa cheia sem baú:** o golem só fica **Travado** com a bolsa cheia quando nenhum baú serve. A causa mostrada pelo sistema 24 é um código fechado (re-review, item 7):
  - `ChestsFull`, se existe pelo menos um baú permitido e todos os alcançáveis estão cortados por `ChestFull` ("os baús estão cheios");
  - `NoChest`, se não existe baú permitido ou nenhum é alcançável ("não achei baú").
  
  A causa nunca sai vazia (item 5 da revisão). O travamento termina com qualquer evento que abra espaço: espaço num baú, um baú novo ou marcado, ou a bolsa esvaziada (o jogador pegou os itens).
- **Quais baús:** só baús comuns que o jogador colocou na fazenda, e nunca os excluídos. Nunca a geladeira, o baú Junimo, o coletor automático ou baús especiais de outros mods. Baús ligados a máquinas (mod Automate) são um risco conhecido: até a pesquisa da Open Questions 19, o adaptador os exclui quando conseguir detectá-los.
- O diretor criativo revisou a exceção na re-review de 2026-12-01 (Open Questions 18, resolvida): ela fica, com o consentimento acima.
- **Depois do MVP:** com o A8, o golem aprende a organizar por categoria e quais baús são de "jogar qualquer coisa", e veteranos corrigem novatos (ideia 4 de `design/ideas-backlog.md`).

**6b. Decisões que divergem da recomendação do diretor criativo** (registradas com as consequências, como pede a revisão de 2026-12-01):
- **Q1, dia 0 (o diretor criativo recomendava esperar uma noite):** o golem age já com a rede sem treino. Consequência: as primeiras ações depois de uma demonstração não têm o estilo de quem ensinou e podem parecer bug. Isso é aceito como a fantasia do "aprendiz desajeitado", e o sistema 22 precisa ler `untrained` para mostrar que ele ainda não aprendeu.
- **Q3, ensino em co-op (o diretor criativo recomendava só o mestre):** qualquer jogador ensina, e o crédito é do mestre. Consequência: um farmhand pode liberar atividades num golem do anfitrião. Como o golem nunca vende (regra 6), o pior caso é o golem aprender um estilo diferente; o aviso de primeiro uso dos baús (regra 6a) cobre onde ele guarda.

**7. Candidatos por tipo e poda.**
- Um tile reservado por outro golem não é gerado para este (o registro das reservas é do loop de trabalho, 17).
- **Reserva atômica** (terceira revisão, item 2). Antes, dois golens podiam escolher o mesmo tile no mesmo tick. A regra:
  - **Quem reserva e quando:** o contrato, no passo 6 da regra 2, na **mesma chamada** que escolhe. Só alvos de tile (`water`, `harvest`) são reservados; fontes de água e baús são compartilhados.
  - **A chave** da reserva é `(tile, golemId, actionId)`, com `actionId` = o índice da decisão no dia (D2) que a criou. Soltar uma reserva só tem efeito se a reserva atual do tile tem **a mesma chave**; por isso soltar é idempotente e nunca solta a reserva que outro golem pegou depois (States and Transitions).
  - **No mesmo tick:** as decisões de ação rodam **uma de cada vez** no anfitrião, na ordem da fila do sistema 17 (ordem de chegada do pedido; empate pelo `golemId` em ordem crescente). A segunda decisão tira a fotografia **depois** da reserva da primeira, e por isso não gera o tile.
  - **Se a reserva falha mesmo assim** (defensivo: o registro do 17 mudou entre a fotografia e a escolha), a decisão termina com `Invalidated(Reserved)`, nada é executado, e a próxima decisão vem na hora, com fotografia nova. Conta para a sequência de invalidações (regra 8), como qualquer invalidação que vem de outro golem.
- `water`: um por tile de cultura na área, **inclusive os molhados**. `refill`: um por fonte de água alcançável, até as `max_refill_sources` (4) de menor custo, cada uma no seu ponto de acesso de menor custo. `harvest`: um por tile com cultura madura. `haul` (guardar): um por baú permitido, no seu ponto de acesso de menor custo, até os `max_store_chests` (4) legais de menor custo (regra 6a).
- **Os tetos (`max_refill_sources`, `max_store_chests`) valem sempre depois da máscara**, sobre os candidatos legais (re-review, item 7). Os cortes aparecem todos no registro; os legais além do teto saem sem motivo.
- **Ordem de geração canônica** (usada pelo sorteio de D2 e por todo desempate "pela ordem de geração"): os tipos na ordem do layout (D5, posições 0–17: `water`, `refill`, `harvest`, `deliver`, …, `haul`, …, `wait` por último); dentro de um tipo de tile, a ordem de leitura do alvo (linha, depois coluna); `refill` e `haul` por custo, empate pela ordem de leitura do ponto de acesso.
- Todo candidato guarda o alvo, o ponto onde o golem fica para agir e o **custo em passos**.
- **Invariante com a locomoção (sistema 7):** o custo vem de uma única busca a partir do golem que usa **a mesma passabilidade, a mesma vizinhança e a mesma regra de ponto de ação** das decisões de passo (regra 12). Com o andar aprendido, essa busca é um **sentido calculado** (como a visão do Spike 4), e não o caminho que o golem vai seguir: ela diz se o alvo é alcançável e quão longe está; quem escolhe cada passo é a rede de passo. **A busca global é só um sentido: ela decide a legalidade (`Unreachable`) e a feature de custo, e nunca move o golem, nem como recurso quando o andar falha** (condição C2 do diretor criativo; `locomotion.md`, L7). A máscara de passo (`Blocked`, regra 12) usa **a mesma** função de passabilidade, então tudo o que a busca diz ser alcançável tem uma sequência de passos legais até lá (AC-25c). Se a locomoção usar diagonais ou custos por tile, a busca vira um Dijkstra com o mesmo custo. Os detalhes são do `locomotion.md`; aqui vale só o invariante. Empate entre pontos de ação de mesmo custo: a ordem de leitura (linha, depois coluna).
- A busca roda sobre a **grade de passabilidade da fotografia**, nunca sobre o jogo, e para assim que todos os pontos de ação possíveis foram alcançados.
- **Poda genérica** (só se passar de `max_candidates`): os tipos que não são tile (`refill`, `haul`, `wait`) sempre ficam. Para os tipos de tile, cada um de **quatro rankings independentes de estilo** garante a sua cota: mais perto do golem, mais perto do último tile em que agiu, primeiros em ordem de leitura por linha, primeiros por coluna. O resto do orçamento **de cada tipo** é completado pelos candidatos daquele tipo mais perto do golem, e cada tipo de tile com candidato legal tem um piso de vagas. Os membros das cotas nunca são removidos. O orçamento exato, o domínio dos rankings e os desempates ficam em Formulas D3.

**8. Revalidação na hora de agir.** Quando o golem chega ao ponto da ação (e a cada `revalidate_ticks` enquanto anda), o contrato roda a máscara de novo sobre o candidato escolhido, com uma fotografia nova. Se ele deixou de ser legal (o jogador colheu a cultura, a área foi editada, a cultura morreu, a bolsa encheu), a ação é cancelada sem penalidade, o registro anota `Invalidated(motivo)` e uma nova decisão começa. Um tile que outro golem regou **não** invalida: regar um tile molhado continua legal (regra 5), só deixou de ser necessário.
- **Sequência de invalidações:** um contador por golem conta as invalidações seguidas. Ao chegar a `max_consecutive_invalidations` (padrão 3), o golem entra em **Esperando** por `wait_ticks` antes de decidir de novo. O contador zera em qualquer resultado `Done` ou `Interrupted`, ao entrar em Esperando e no começo do dia. Uma invalidação `TargetGone` causada pela ação de um jogador não conta (Multiplayer).

**9. As features e o layout.**
- Cada candidato vira um vetor de `float` de comprimento fixo, com posições nomeadas. O layout v1 tem **cinco blocos**: tipo de ação (18 posições, uma por tipo), candidato (distância, ranks, direção, relação com o último tile), estado do golem (água, bolsa, quanto trabalho falta), **famílias reservadas** dos tiers Cobre, Ferro, Ouro e Irídio (8 posições cada) e extensão (2 em uso para a direção do trabalho, 6 livres).
- **Hash e manifesto (regra do diretor criativo; emenda 1 do ADR-0002 escrita em 2026-11-28, ADR ainda Proposed).** Cada posição tem um **identificador estável** (`action.till`, `cand.row_rank`, `copper.3`, `ext.2`). O **hash do layout** vem só de `posição:identificador`, por um hash estável e especificado (ADR-0002). O nome semântico e o estado (`used` ou `reserved`) de cada posição ficam num **manifesto** à parte. Liberar uma posição reservada muda o manifesto, **nunca** o hash; mudar a ordem ou o identificador de qualquer posição muda o hash e cai na política do sistema 6.
- **Posições reservadas começam zeradas e com peso zero na rede.** A criação em branco (`BrainFactory.CreateBlank`, emenda 2 do ADR-0002, usada pelo mod e pelo harness) zera os pesos das entradas reservadas. Como a entrada é sempre 0, o gradiente desses pesos é 0 e eles continuam 0, **desde que o treino nunca aplique decaimento nem regularização** a pesos de entradas reservadas (exigência para o ADR-0002). Assim, liberar uma posição de um tier novo não muda nenhuma decisão até o golem aprender a usar a feature.

**10. As features de estilo (nota C3 do diretor criativo).** Para que o estilo espacial caiba nas features, cada candidato de tile leva: direção relativa ao golem (linha e coluna), distância ao último tile em que agiu, "na mesma linha" e "na mesma coluna" do último, posição na ordem de leitura por linha e por coluna, posição dentro da linha e da coluna, distância à fonte de água mais próxima e a **direção do trabalho** (o sentido do passo entre os dois últimos tiles em que agiu, que distingue a ida da volta no zigue-zague).
- Os **ranks** são calculados sobre os tiles do tipo **com `is_needed`, dentro da área**, **antes** da reserva por outros golens, da máscara e da poda. Assim, a posição de um tile só muda quando o mundo muda (o tile foi regado ou colhido), nunca porque a poda, uma reserva ou um corte mudou o conjunto.
- Isso cobre os estilos testados no Spike 3 (mais perto, ordem de leitura e zigue-zague). Estilos fora dos quatro rankings da poda (espiral, diagonais) podem não sobreviver à poda em canteiros grandes; a taxa disso é medida (Open Questions).

**11. O `DecisionRecord`.** Cada decisão grava: golem, dia, hora (do anfitrião), o **índice da decisão no dia**, hash e versão do manifesto do layout, a lista de candidatos (tipo, alvo, ponto de ação, custo), as notas e probabilidades, a lista de cortes (tipo, candidato se houver, motivo), a escolha, a temperatura, a **dúvida** (Formulas D1) com `p_top` e a entropia normalizada (para calibração), a marca `untrained` (regra 5a), a origem e, mais tarde, o **resultado**. Ele existe em dois níveis: o **leve** (sem features) para tudo, e o **completo** (com as features **em uso** de todos os candidatos; as reservadas são sempre 0 e não são gravadas) só para o que o aprendizado vai usar. No tier Pedra são 32 floats por candidato, cerca de 6,4 KB com 50 candidatos; cada tier libera até 8 posições, então em Irídio são até 64 floats, cerca de 12,8 KB.
- **Origens:** `Autonomous` (o golem decide sozinho); `ImitationBeside` (uma decisão de ação tomada **durante o Modo Seguir**, quando o golem tenta, ao lado de quem ensina, a mesma atividade que essa pessoa acabou de fazer; regra 11a); `Demonstration` (montado a partir da ação observada do jogador, com o rótulo do que ele fez; não é escolha do golem).
- **Resultados e as cargas fechadas de cada um:** `Done`; `Interrupted`; `Invalidated(motivo)`, com o motivo entre `TargetGone`, `NoWater`, `ReserveFull`, `BagFull`, `ChestFull`, `Unreachable` e `Reserved` (regra 7); `Failed(motivo)`, com o motivo entre `BrainError`, `WorldError`, `LayoutMismatch` e `Lost`. - Um golem travado ou sem trabalho grava um registro só quando o estado ou os motivos mudam, e não a cada `wait`. O tamanho e a duração do log são do `learning-pipeline.md`.
- **Decisões de passo** têm o seu próprio registro (regra 12): o leve é agregado por trajeto, e o completo existe só para os passos de quem ensina no Modo Seguir.
- **`Refused(Busy)`:** um pedido de decisão para um golem que já está decidindo ou executando é recusado sem registro, sem fotografia e sem avançar o índice (AC-1).

**11a. Imitação ao lado (`ImitationBeside`; re-review, item 3).** Enquanto segue alguém, o golem **tenta de verdade**, ao lado dessa pessoa, o que ela acabou de fazer.
- **Gatilho:** o casador da captura (sistemas 11 e 12) reconhece uma ação da pessoa seguida de uma atividade **já liberada** para este golem. Se a mesma ação também libera a atividade (`Demonstrated`), o anfitrião processa primeiro a liberação e depois o gatilho, no mesmo tick; então a primeira demonstração já pode gerar a primeira imitação.
- **O pedido:** o loop de trabalho (17) chama `Decide(golem, dica: ImitationBeside(tipo de ação observado))`. A dica **só filtra a geração** para candidatos daquele tipo (mais `wait`); a máscara, a poda, a pontuação e o sorteio são os de sempre, então qual alvo e como é a rede que escolhe.
- **Índice próprio** (terceira revisão, item 5): a decisão de imitação **não** avança o índice da decisão no dia. Ela tem o seu próprio contador, o **índice da imitação no dia**, e a sua semente usa o rótulo `"imitation"` (D2). Assim, quantas vezes a pessoa agiu durante o Seguir não muda o sorteio das decisões autônomas que vêm depois (AC-21).
- **O conjunto filtrado nunca vira estado** (terceira revisão, item 5): uma decisão de imitação que termina em `wait` (por escolha ou por ser o único legal) **não** produz Travado nem SemTrabalho e não grava causa para o sistema 24; o golem só continua seguindo. E os resultados de uma imitação (`Invalidated`, `Failed(Lost)`) **não** contam para a sequência de invalidações nem para a de `Lost`: o filtro da dica tirou do conjunto as alternativas que o golem teria sozinho, então esses resultados não dizem nada sobre ele trabalhar sozinho. Erros da rede (`Failed(BrainError)`, `Failed(WorldError)`) contam para a Falha como sempre.
- **Execução de verdade:** a escolha é executada (não é sombra): o golem sai de Seguindo para Em execução, com orçamento do trajeto (`locomotion.md`, L6), e ao terminar, por qualquer resultado, **volta a Seguindo** se o Modo Seguir ainda está ativo (senão, vai para Pedida).
- **Uma por vez:** enquanto uma imitação executa, novos gatilhos são ignorados para imitação (as ações da pessoa continuam virando registros `Demonstration`). Se a rede escolhe `wait`, não há imitação e o golem continua seguindo.
- **O registro** leva a origem `ImitationBeside` e o id da ação observada, para o aprendizado (18) comparar a escolha do golem com a da pessoa. **O peso** desse exemplo no treino é do `learning-pipeline.md`; o contrato só marca.

**12. Decisões de passo (o contrato roda; a locomoção define).** O golem tem **duas redes**: a **rede de ação** (regras 1 a 11, layout v1) escolhe o que fazer; a **rede de passo** escolhe cada passo até o ponto de ação e cada passo ao seguir alguém. A rede de passo, o que ela vê, o treino de fábrica, o orçamento do trajeto, o detector de preso, `Failed(Lost)` e o estado Perdido estão em **`design/gdd/locomotion.md`** (movidos daqui em 2026-12-01, Open Question 24). Este documento garante só o que é do contrato:
- **O pipeline:** uma decisão de passo passa pelo contrato como uma decisão de ação, com estas diferenças: os candidatos são norte, leste, sul, oeste e ficar parado; a máscara corta só os vizinhos intransitáveis (motivo `Blocked`, um candidato) e ficar parado é sempre legal; não há poda (no máximo 5 candidatos); o layout é o de passo, com hash e manifesto próprios (regra 9 vale igual).
- **Não é decisão de ação:** não avança o índice da decisão no dia, não entra na fila de `max_decisions_per_tick` (custa ~7,5 µs no Spike 4) e, com `step_temperature > 0`, usa o gerador de passo (D2). Por padrão escolhe a maior nota (empate: ficar parado perde, depois N, L, S, O).
- **O registro de passo:** o leve é agregado por trajeto (quantos passos, quantos a mais que a busca, se chegou); o completo só existe para os passos de quem o golem segue no Modo Seguir.
- **A busca global é só um sentido** (condição C2 do diretor criativo): ela decide `Unreachable` e a feature de custo da rede de ação (regra 7) e mede o progresso de um trajeto (busca reversa, `locomotion.md` L6). Ela **nunca** move o golem e nenhuma feature da rede de passo a lê.
- **O resultado `Failed(Lost)`** e o estado **Perdido** entram neste documento só como resultado e estado (regra 11 e States and Transitions); quando acontecem e como saem é do `locomotion.md` (L6, L7).

**13. A mente cresce com o tier (decisão do usuário, 2026-12-01).** Cada melhoria da casinha na Robin deixa as duas redes mais capazes, **sem apagar** o que o golem aprendeu:
- **Mais sensores:** o manifesto libera as posições reservadas do tier (regra 9; o hash não muda), e a visão da rede de passo cresce (proposta do Spike 4: raio 2, 3, 4, 6 e 8 de Pedra a Irídio). A visão continua **local** e com as mesmas features, normalizadas por `R_max` (regra 12, condição C3): crescer o raio é uma capacidade nova de verdade (ele passa a ver obstáculos mais longe), mas não muda o hash nem a escala do que ele já aprendeu.
- **Mais neurônios:** a camada escondida cresce pelo `GrowHidden` do ADR-0002 (emenda 2). Os neurônios novos entram **no fim**, com **peso de saída zero**, então as notas ficam **idênticas bit a bit** no momento da melhoria (a mesma garantia do ADR; antes este documento pedia só tolerância 1e−6, terceira revisão, item 7), e o golem passa a usar a capacidade nova aprendendo.
- **Os pesos de entrada dos neurônios novos seguem o ADR-0002 sem mudança** (terceira revisão, item 7):
  - **zero** nas colunas de entrada que estão em zero em **todos** os neurônios antigos. Pela regra 9, essas são as reservadas (os pesos delas nascem 0 e nunca recebem gradiente), então liberar uma posição depois continua sem mudar nenhuma decisão;
  - **sorteados** na escala de `Create` (`±√(1/entradas)`) nas outras colunas, com o `Random` que o mod passa ao `GrowHidden`. O mod cria esse `Random` com uma semente fixa: os 32 bits baixos do FNV-1a 64 (D2) dos bytes do rótulo `"grow"`, do `golemId`, do nome da rede (`"action"` ou `"step"`) e do número do tier novo (int32 little-endian). Assim, a mesma melhoria dá os mesmos pesos em qualquer máquina. Pesos de entrada zero nas colunas em uso deixariam os neurônios novos simétricos e inúteis;
  - viés zero, momentos do Adam zero e o relógio do Adam por parâmetro (`ParamClockStart = −1`), como o ADR manda.
- Tamanhos provisórios da camada escondida da rede de ação: **Pedra 16, Cobre 24, Ferro 32, Ouro 48, Irídio 64** (16 é o valor validado nos Spikes 3 e 4; os outros são proposta para calibrar). Os da rede de passo ficam no `locomotion.md` (L10). Os dois são dados de `assets/data/brain.json`, e a tabela por tier é do sistema 27.
- **Exigência para o ADR-0002 (emenda 2, escrita em 2026-12-01; dono: technical-director):** antes, o ADR tratava mudar o tamanho da camada escondida como troca de cérebro. A emenda traz uma operação de **crescer** a camada que preserve as notas e o estado do otimizador dos pesos antigos, e de que o tamanho da camada **não** entre no hash do layout (o hash é das entradas).

### States and Transitions

**Ciclo de uma decisão** (o contrato é dono). O pipeline da regra 2 (geração, máscara, poda, pontuação, escolha) roda numa única chamada a partir de **Pedida**; os passos dele não são estados de espera.

| Estado | Entra por | Sai para | Quando |
|---|---|---|---|
| Pedida | o loop de trabalho pede `Decide(golem)` | Escolhida, **Travada**, **SemTrabalho**, **Recuo** ou **Falha** | na mesma chamada: Travada ou SemTrabalho pela precedência da regra 3; Recuo se a decisão falhou (casos 3 e 3a) e o contador de falhas daquela rede ainda está abaixo de `max_consecutive_failures`; Falha se chegou ao limite, ou na hora com `LayoutMismatch` (caso 4) |
| **Recuo** | uma falha abaixo do limite (terceira revisão, item 5): 1 ou 2 erros seguidos com `max_consecutive_failures = 3`, numa decisão de ação ou num passo (a ação em curso termina com `Failed(BrainError)` ou `Failed(WorldError)`) | Pedida | depois de `wait_ticks`, sem evento de despertar; a apresentação é Idle, sem causa para o sistema 24 (um erro solto não é bloqueio). O contador de falhas não zera aqui |
| Escolhida | sorteio feito, registro gravado | Em execução | o executor assume |
| Em execução | o executor recebeu o candidato | Pedida (`Done`; zera a sequência de invalidações e a de `Lost`), Pedida ou **Esperando** (`Invalidated`; Esperando se a sequência chegou ao máximo), Pedida (`Interrupted`, quando o loop retoma; zera a sequência), Pedida ou **Perdido** (`Failed(Lost)`; Perdido se a sequência de `Lost` chegou a `max_consecutive_lost`) | pelo resultado da ação; enquanto anda, cada passo é uma decisão de passo (regra 12) |
| Travada | a decisão termina em `wait`, nenhum candidato de trabalho é legal e um corte resolvível esconde trabalho (regra 3) | Pedida | depois de `wait_ticks`, ou num evento de despertar (abaixo), respeitando `wake_min_ticks` |
| SemTrabalho | a decisão termina em `wait`, nenhum candidato de trabalho é legal e nenhum corte resolvível esconde trabalho (`NoWork` ou `NoWork(Untaught)`; `refill` legal não impede) | Pedida | depois de `wait_ticks`, ou num evento de despertar |
| Esperando | a sequência de invalidações chegou a `max_consecutive_invalidations` | Pedida | depois de `wait_ticks`; a sequência zera ao entrar |
| **Perdido** | a sequência de `Failed(Lost)` chegou a `max_consecutive_lost` (`locomotion.md`, L7) | Pedida ou Seguindo | quando o mestre o leva no Modo Seguir (vai para Seguindo), depois de `lost_wait_ticks` ou no começo do dia; a sequência de `Lost` zera ao sair, por qualquer caminho |
| **Seguindo** | o Modo Seguir (sistema 10) começa para este golem, vindo de **qualquer** estado: Ociosa, Travada, SemTrabalho, Esperando, Perdido ou Falha da rede de ação; de Em execução, a ação em curso termina com `Interrupted` e a reserva é solta antes | Pedida, ou Em execução (imitação) | Pedida quando o Modo Seguir termina, sempre com fotografia nova. Em execução quando uma imitação é escolhida (regra 11a), e de volta a Seguindo quando ela termina. Enquanto segue, cada passo é uma decisão de passo. Não entra em Seguindo um golem com a **rede de passo** em Falha (ele não consegue andar); o Modo Seguir recebe a recusa |
| Falha (por rede) | `max_consecutive_failures` erros seguidos daquela rede (exceção, nota não finita, erro do `IWorldView`; casos 3 e 3a), ou um hash diferente (caso 4) | Pedida | `BrainError` e `WorldError`: depois do recuo (`fault_backoff_ticks`), ou quando o `BrainState` daquela rede é trocado. **`LayoutMismatch`: só quando o `BrainState` é trocado**, sem tentativas (caso 4; antes a tabela dizia "depois do recuo" também para ele, terceira revisão, item 5). Na rede de passo, a tentativa depois do recuo é o primeiro passo da próxima ação (`locomotion.md`, L9) |

- **Falha é por rede** (re-review, item 3). O golem tem dois contadores de falhas seguidas e dois estados de falha, um da rede de ação e um da rede de passo:
  - **Falha da rede de ação:** o golem não decide ações (fica parado, `BrainUnavailable(motivo)` com `rede = ação`), mas ainda pode andar: o Modo Seguir funciona.
  - **Falha da rede de passo:** um erro numa decisão de passo encerra a ação com `Failed(BrainError)` ou `Failed(WorldError)` e conta para a rede de passo. Em Falha da rede de passo o golem não anda: as decisões de ação ficam suspensas também (toda ação precisa andar, salvo custo 0), e o Modo Seguir é recusado. `BrainUnavailable` leva `rede = passo`. Como ela sai de Falha está no `locomotion.md` (L9).
  - Um `WorldError` na fotografia de uma decisão de ação conta para a rede de ação; numa decisão de passo, para a de passo.
- **A reserva do tile é solta em toda saída de Em execução** (re-review, item 3): `Done`, `Invalidated`, `Interrupted`, qualquer `Failed`, entrada em Seguindo, fim do dia, salvar, `Revoked` e remoção do golem. **A pausa não solta**: com o relógio parado, a ação congela com a reserva e continua quando ele volta (abaixo; antes esta lista incluía a pausa e contradizia o congelamento, terceira revisão, item 1). Soltar é **idempotente** e usa a chave `(tile, golemId, actionId)` (regra 7): soltar uma reserva que já foi solta, ou que outro golem pegou depois, não faz nada.
- **Os contadores e quando zeram** (item 7 da revisão):
  - invalidações seguidas: regra 8;
  - `Lost` seguidos: `locomotion.md`, L7;
  - **falhas seguidas** (`max_consecutive_failures`, um contador por rede): zera em toda decisão daquela rede que pontua sem erro e quando o `BrainState` daquela rede é trocado. O recuo de Falha volta ao valor base na primeira decisão bem-sucedida depois de sair de Falha. O começo do dia **não** zera falhas, para que uma rede quebrada não volte a errar todo dia.
- **Eventos de despertar** (Travada e SemTrabalho voltam a Pedida na hora): mudança na reserva de água ou na bolsa (dono: 9), um baú marcado, desmarcado ou excluído pelo mestre (25), **uma atividade liberada para este golem** (`Demonstrated`, 11 e 12), mudança de espaço nos baús que ele pode usar (adaptador), nova versão da área (8), uma reserva de tile liberada (17), começo do dia (inclui a chuva). As demais mudanças (uma cultura amadureceu durante o dia) são vistas pela nova decisão a cada `wait_ticks`, que é o limite consciente de atraso. Para evitar uma tempestade de despertares, um golem não volta a Pedida por evento mais de uma vez a cada `wake_min_ticks` (padrão 10).
- **Pausada e Interrompida são estados do loop de trabalho (17)**, listados aqui só como interface: enquanto o golem está pausado, o contrato não decide; um pedido pendente é descartado e refeito quando a pausa acaba, **sempre com uma fotografia nova**.
- **O que é pausa** (re-review, item 10): o golem pausa quando o **relógio do jogo para no anfitrião**. No jogo solo, menus e conversas param o relógio; no multiplayer e na tela dividida, um menu não para o relógio, então os golens continuam trabalhando enquanto alguém (inclusive o anfitrião) mexe no inventário. Uma ação em curso **não** é interrompida pela pausa: ela congela e continua quando o relógio volta. *(Conferir no código do jogo quando o relógio para, antes de implementar; regra "não chutar API".)*
- **Temporizadores congelam na pausa:** `wait_ticks`, `revalidate_ticks`, `wake_min_ticks`, `fault_backoff_ticks` e `lost_wait_ticks` contam só ticks em que o golem não está pausado.
- **Fim do dia, dormir e salvar:** a ação em curso termina com `Interrupted` (reserva solta) e o golem vai para casa (sistema 17). Como o jogo só salva ao dormir, **nenhum save guarda uma ação em curso**; se um save carregado tiver uma (por exemplo, de uma versão antiga do mod), ela vira `Interrupted` na carga e o golem começa em Pedida, com fotografia nova.

**O golem, do ponto de vista do contrato** (a entidade e o loop de trabalho são donos do estado completo):

| Estado do golem | O contrato faz |
|---|---|
| Ocioso | pode ser chamado para decidir |
| Decidindo | executa o pipeline; nenhuma outra decisão do mesmo golem corre em paralelo |
| Agindo | revalida o candidato escolhido (regra 8) e decide cada passo do caminho (regra 12), contando o orçamento do trajeto (`locomotion.md`, L6) |
| Seguindo | decide cada passo atrás de quem ele segue; só decide ações de `ImitationBeside` (regra 11a) |
| Perdido | não decide ações; entrega o motivo `Lost` (sistema 24) e espera ajuda |
| Travado | entrega a lista de motivos (sistema 24 escolhe qual mostrar) |
| Sem trabalho | entrega a marca `NoWork` ou `NoWork(Untaught)` (sistema 22 mostra a vida ociosa) |
| Em falha | entrega `BrainUnavailable(motivo)` (sistema 24) |
| Pausado (relógio do jogo parado no anfitrião; dono: 17) | não decide e congela a ação e os temporizadores; ao voltar, continua a ação em curso, ou pede a decisão de novo se estava ocioso |

### Interactions with Other Systems

| Sistema | Fluxo | Dono da interface |
|---|---|---|
| 1 Mod Foundation | O Kernel chama o contrato como sistema `HostOnly`; `ModConfig` e `assets/data` fornecem os valores (tabela de tiers, `max_candidates`, `temperature`) | ADR-0001 |
| 2 Neural Brain Library | `Score` e `Policy` recebem os vetores e devolvem notas e probabilidades; o `BrainState` carrega o hash do layout | ADR-0002 |
| 4 World Query | O contrato **define** o `IWorldView` (no `Golemancy.Contract`); o mod implementa o adaptador do Stardew; o harness implementa um mundo simulado | este GDD |
| 5 Entidade | Entrega identidade, mestre (`teacherId`), tier, estado, os dois últimos tiles em que agiu e o índice da decisão no dia; guarda o `BrainState` | `golem-entity.md` |
| 6 Persistência | Guarda o estado dos baús **por jogador mestre** (regra 6a), o número de treinos por atividade e o índice da decisão no dia | `golem-entity.md` |
| 7 Locomoção | O invariante de passabilidade, vizinhança e ponto de ação (regra 7); o layout, as features e os tamanhos da **rede de passo**, que usa este contrato (regra 12) | `locomotion.md` |
| 8 Área de trabalho | **Provisório:** `InArea(tile)` e a lista de tiles da área | `work-area.md` |
| 9 Corpo-ferramenta | **Provisório:** reserva de água e capacidade, espaço na bolsa, tier | `farm-tasks.md` |
| 10 Modo Seguir | Põe o golem em **Seguindo** e o tira de lá; levar um golem Perdido é treino da rede de passo (`locomotion.md`, L7) | `follow-and-capture.md` |
| 11/12 Captura e sessão de demonstração | **Provisório:** `Demonstrated(golemId, activity, demonstratorId)` libera uma atividade (regra 5a), inclusive A3 ao ver alguém guardar itens num baú | `follow-and-capture.md` |
| 17 Loop de trabalho | Pede `Decide(golem)`, executa o escolhido, devolve o resultado para o registro; dono de Pausada e Interrompida, das reservas de tile e da **fila de decisões** (no máximo `max_decisions_per_tick` por tick) | `farm-tasks.md` |
| 18 Aprendizado | Lê os registros; usa o **casador** para achar, entre os candidatos do golem, o que corresponde à ação observada do jogador (ação sem correspondência é descartada e contada) | `learning-pipeline.md` |
| 22, 24, 26 | Leem a dúvida, os cortes, `BrainUnavailable` e todo o registro | `golem-feedback.md`, `brain-inspector.md` |

**O que o `IWorldView` precisa responder (as perguntas, sem código):** posição, mestre e tier do golem; reserva de água e capacidade; conteúdo e espaço livre da bolsa (pilhas por item e espaço por pilha); as atividades que o golem já viu o mestre fazer (regra 5a); os tiles da área e a versão da área; o estado de cada tile de cultura (existe cultura, molhada, madura) e o item que a colheita daria (`HarvestItemId(tile)`); a grade de passabilidade do **mapa inteiro** em que o golem está, com o número de versão (a mesma regra da locomoção, `locomotion.md` L2); as reservas de tile de outros golens, com a chave de cada uma (regra 7); as fontes de água e seus pontos de acesso; os **baús que o golem pode usar** (regra 6a), com o estado de cada um para o mestre, o ponto de acesso e o espaço de cada um para cada item da bolsa; os dois últimos tiles em que o golem agiu hoje; se um tile está reservado por outro golem; a hora do dia; o dia e o índice da decisão no dia.

### Multiplayer (MVP)

- **Só o anfitrião decide.** Geração, máscara, poda, pontuação, sorteio e `DecisionRecord` rodam só no anfitrião (sistema `HostOnly`, ADR-0001). Os registros completos ficam no anfitrião.
- **O mestre é sempre o anfitrião no MVP**, inclusive para um golem que um farmhand mandou construir: `teacherId` = o anfitrião. Golens com farmhands como mestre ficam para depois do MVP, e aí o estado dos baús de um jogador continua valendo só para os golens dele.
- **Qualquer jogador ensina, com crédito ao mestre** (Q3, regra 5a): uma demonstração de um farmhand com o golem do anfitrião seguindo libera a atividade para aquele golem, com o `demonstratorId` no registro.
- **Apresentação nos clientes.** A cada mudança, o anfitrião envia aos clientes, por `Helper.Multiplayer.SendMessage`, um resumo por golem: id, estado (decidindo, agindo, seguindo, perdido, travado, sem trabalho, em falha), motivo principal, `doubt`, **o tipo da ação e o alvo**, e a marca `untrained`. Quando um jogador se conecta, o anfitrião manda a ele o resumo de todos os golens de uma vez. O formato da mensagem é do sistema 22/24; o contrato só garante que esses campos existem.
- **O contrato nunca envia posições nem passos.** Sincronizar o golem andando nos clientes é do sistema 5 (`golem-entity.md`), por decisão do diretor criativo na revisão de 2026-12-01.
- **O anfitrião confere as demonstrações dos farmhands** (re-review, item 10). Uma ação observada no cliente de um farmhand chega ao anfitrião como evento do sistema 11, e só vira `Demonstrated` ou exemplo de treino se passar por três checagens no anfitrião:
  - **Sem duplicata:** cada evento tem um id (jogador + número de sequência); um id já visto é descartado.
  - **Sem atraso, medido no relógio do anfitrião** (terceira revisão, item 8): o anfitrião **não confia** no relógio do farmhand. Ele guarda, por golem, um **histórico de Seguindo** dos últimos `observation_max_age_ticks` (padrão 120): cada entrada e saída de Seguindo, com o tick do anfitrião e quem era seguido. Um evento é aceito só se o **tick de recebimento no anfitrião** cai num intervalo em que o golem seguia aquele jogador, ou até `observation_max_age_ticks` depois da saída desse intervalo (a tolerância para a latência). Fora disso, é descartado. O tick que o farmhand manda serve só para ordenar os eventos dele.
  - **Confere com o mundo, e com uma mudança que o anfitrião viu** (terceira revisão, item 8): não basta o estado atual conferir (um tile já molhado antes "conferiria" com "reguei"). O anfitrião guarda um **diário curto de mudanças** dos últimos `observation_max_age_ticks`: tile que passou de seco a molhado, cultura que foi colhida, itens que entraram num baú. O evento só é aceito se existe, nesse diário, a mudança correspondente (o mesmo tile, a mesma cultura, o mesmo baú e item) dentro da janela, ainda não usada por outro evento. Se não existe, é descartado.
  
  Os descartes são contados no log de aprendizado. Eventos de jogadores que não estão sendo seguidos pelo golem nunca liberam nada.
- **Um farmhand não consegue travar golens à toa:** uma invalidação `TargetGone` causada por um jogador (ele colheu ou mexeu no alvo do golem) **não conta** para a sequência de invalidações (regra 8); só contam as que vêm do próprio golem (bolsa, água) ou de outro golem. Assim, mexer nos alvos não põe o golem em Esperando; ele só decide de novo, no máximo uma vez por ação do jogador.
- **Pausa e tela dividida.** O golem pausa quando o relógio do jogo para no anfitrião (States and Transitions); no multiplayer, o menu de ninguém (nem do anfitrião) pausa os golens (dono: 17).
- **Dormir, salvar e fim do dia:** a ação em curso termina com `Interrupted` em todo golem (States and Transitions).
- **O aviso de primeiro uso de um baú** (regra 6a) aparece **na tela do anfitrião**, que é o mestre no MVP, mesmo quando quem mostrou foi um farmhand.
- **Tempo.** Todos os temporizadores deste documento são ticks de jogo contados no anfitrião (`UpdateTicked`), e as horas gravadas são as do anfitrião.
- **O que "determinístico" promete** (terceira revisão, item 8): **a mesma fotografia, o mesmo `BrainState` e a mesma semente dão a mesma escolha** (AC-21). Só isso. No multiplayer, a ordem em que os eventos dos clientes chegam muda a fotografia, então duas partidas iguais não repetem as mesmas decisões, e uma partida não pode ser "reproduzida" a partir dos saves. Isso é aceito; o registro guarda a semente de cada decisão para depuração.

## Formulas

### D1. Dúvida

A dúvida sai **da mesma distribuição que decide a escolha** (D2), e não de uma medida à parte (decisão do usuário, Q1; regra do diretor criativo). A versão anterior (maior nota menos a mediana inferior) foi trocada na revisão de 2026-11-28 porque mostrava "seguro" com um empate exato entre as duas melhores (`[5; 5; 0; 0; 0]` dava 0), mudava com a paridade de `n` e dependia do tamanho do conjunto podado.

`doubt = n < 2 ? 0 : 1 − (p₍₁₎ − p₍₂₎)`

com `p₍₁₎ ≥ p₍₂₎` as duas maiores probabilidades de D2 (já com o corte `min_p`), sobre os candidatos depois da poda, incluindo `wait`. Com `T = 0` (ou `T < 1e−4`, tratado como 0): `doubt = 1` se as duas maiores notas empatam exatamente, senão 0.

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `p₍₁₎`, `p₍₂₎` | float | 0 – 1 | calculated (D2) | as duas maiores probabilidades da escolha |
| `n` | int | 1 – `max_candidates` | calculated | quantidade de candidatos depois da poda e **antes** do corte `min_p` (o corte pode zerar `p₍₂₎`, e então `doubt = 1 − p₍₁₎ = 0`) |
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
- Um **gerador de decisão por golem**, separado do gerador do treino (ADR-0002): **xorshift64\***, implementado no `Golemancy.Contract`, nunca `System.Random`.
- A semente é recriada **a cada decisão de ação**: `semente = FNV-1a 64 bits` sobre estes bytes, nesta ordem: o rótulo ASCII `"action"`; o `golemId` em UTF-8 (o GUID em minúsculas, formato com hifens); o **dia absoluto** do save (dias desde o início do save, nunca o dia do mês) como int32 little-endian; o `índiceDaDecisãoNoDia` como int32 little-endian. Se a semente der 0 (o xorshift não sai do 0), usa-se a constante `0x9E3779B97F4A7C15`.
- **As constantes exatas** (re-review, item 5): FNV-1a 64 com base `0xCBF29CE484222325` e primo `0x00000100000001B3` (por byte: `h = (h XOR byte) · primo`, módulo 2⁶⁴). xorshift64\* com estado `x`: `x ^= x >> 12; x ^= x << 25; x ^= x >> 27; saída = x · 0x2545F4914F6CDD1D` (módulo 2⁶⁴). O sorteio usa **a primeira saída** depois de semear: `u = (saída >> 11) · 2⁻⁵³`, em [0, 1).
- **Precisão:** a rede devolve notas em `float`; o softmax, o corte `min_p`, as probabilidades e a soma acumulada são calculados em `double`, nesta ordem, e só o registro grava `p` como `float`.
- **Valor do índice** (terceira revisão, item 6): o índice da decisão no dia **começa em 0** no começo de cada dia. Um pedido aceito usa o **valor atual** na semente e no registro e, logo depois de semear (antes de pontuar), o índice soma 1. Então a primeira decisão do dia tem índice 0, a segunda 1, e assim por diante.
- O índice é guardado no estado do golem (sistema 6) e no `DecisionRecord`, e avança **uma vez por pedido de decisão de ação aceito**, qualquer que seja o resultado: escolha, `wait`, Travada, SemTrabalho e também `Failed(BrainError)`, `Failed(WorldError)` e `Failed(LayoutMismatch)`. Só não avança um pedido recusado (`Refused(Busy)`, AC-1) ou feito com o golem pausado. Assim, a sequência de sementes depende só de quantos pedidos foram aceitos, e uma falha não faz duas decisões repetirem a mesma semente. Decisões de passo **não** o avançam (regra 1). Assim, salvar e carregar reproduz as decisões sem gravar o estado do gerador, e o comprimento de um caminho nunca muda o sorteio da ação seguinte.
- **Gerador da imitação ao lado** (regra 11a): o mesmo algoritmo com o rótulo `"imitation"`, o mesmo `golemId` e dia e o **índice da imitação no dia** (começa em 0 no dia, mesmas regras do índice da decisão). Ele nunca toca no índice da decisão no dia.
- **Gerador de passo** (só quando `step_temperature > 0`; terceira revisão, item 6): o mesmo algoritmo, semeado de novo a cada passo, sobre estes bytes:
  - **num trajeto:** o rótulo `"step"`, o `golemId`, o dia, o índice da decisão de ação **que criou o trajeto** (o valor gravado no registro dela; uma imitação usa o rótulo `"step-imitation"` e o seu índice de imitação) e o **índice do passo** no trajeto (o primeiro passo é 0);
  - **no Seguir:** o rótulo `"follow"`, o `golemId`, o dia, o **número de entradas em Seguindo no dia** (a primeira é 0) e o índice do passo desde essa entrada (o primeiro é 0). Assim o Seguir não depende de já ter havido uma decisão de ação no dia, e reentrar em Seguindo nunca repete a sequência anterior;
  - todos os números em int32 little-endian, com a mesma troca da semente 0.
- Um único sorteio `u` em [0, 1); o escolhido é o primeiro candidato, **na ordem de geração canônica** (regra 7), cuja soma acumulada de `p` passa de `u`; se o arredondamento deixar a soma abaixo de `u`, vale o último candidato com `p > 0`. Com `T = 0` não há sorteio.

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `T` (`temperature`) | float | 0 – 2 | data file | temperatura da escolha; 0 = sempre a melhor (padrão provisório 0,35, o valor testado no protótipo; a rede real muda a escala das notas, então confirmar no primeiro jogável) |
| `min_p` | float | 0 – 0,5 | data file | corte da cauda relativo à melhor probabilidade (padrão 0,05; 0 desliga) |

**Output Range:** `p_i` em [0, 1], somando 1. Subtrair `s_max` evita estouro de `exp`; com `T` muito pequeno, os termos fracos dão 0 e o termo máximo dá exatamente 1, sem `NaN`.
**Example:** notas `[3,0; 2,5; 0,5]` com `T = 0,5` → antes do corte `p ≈ [0,727; 0,268; 0,005]`; o terceiro fica abaixo de `0,05 × 0,727` e é zerado, então `p ≈ [0,731; 0,269; 0]`. **Por que o corte existe:** com 50 candidatos, `T = 0,35` e 49 notas 2 pontos abaixo da melhor, a cauda soma ≈ 14% e o golem sai do estilo uma vez a cada sete decisões; com `min_p = 0,05` a melhor fica com 100%.
**Limites:** `T` muito alto (2) deixa as probabilidades próximas, e o golem vira quase aleatório; `T = 0` é determinístico; `min_p` alto (0,5) só deixa candidatos muito próximos da melhor, e o "às vezes escolhe diferente" fica raro. **Esta temperatura é só a da escolha em jogo**; a do treino é de `TrainerSettings` (aprendizado, sistema 18), e o significado de `T` depende da escala de notas que o treino produz.

### D3. Orçamento da poda

`nontile = refills + hauls` (no máximo 8)
`T_tile = max_candidates − 1 − nontile`
`K` = quantos tipos de tile têm pelo menos um candidato **legal**; com `K = 0` não há candidato de tile, a poda não tem o que cortar e os passos abaixo não rodam (nenhuma divisão por `K`)
`a_k = T_tile · N_k / N` (a parte proporcional, em fração) e `b_k = floor(a_k)`
**Maior resto:** as `T_tile − Σ b_k` vagas que sobram vão, uma para cada, aos tipos com a maior parte fracionária `a_k − b_k`; empate pela ordem fixa dos tipos (`water` antes de `harvest`, a ordem do layout). O resultado `p_k` soma exatamente `T_tile`.
`f_k = min(N_k, k_floor, floor(T_tile / K))` (o piso de cada tipo, só com `K ≥ 1`)
`T_k = max(f_k, p_k)`; se a soma passar de `T_tile`, o excesso sai, uma vaga por vez, do tipo com o maior `T_k` que ainda está acima do seu piso (empate pela mesma ordem fixa). Isso sempre termina, porque `Σ f_k ≤ K · floor(T_tile / K) ≤ T_tile`.
`q_k = floor(T_k / 4)`

**Tudo é contado depois da máscara** (item 11 da revisão): `N_k` são os candidatos **legais** do tipo `k`, porque a poda roda sobre o que a máscara deixou. A poda só corta quando há mais candidatos que `max_candidates`, o que quer dizer `N > T_tile`; nesse caso `p_k < N_k` e `T_k ≤ N_k`, então todo tipo tem candidatos para encher o seu orçamento. O piso existe para o caso "uma cultura madura longe e 100 tiles secos": sem ele, `T_harvest = 0`, a colheita nunca entra no conjunto e o golem nunca pode escolhê-la.

Os tipos que não são tile (`refill`, `haul`) e o `wait` sempre ficam. Para cada tipo de tile `k`, **separadamente** (re-review, item 1: o orçamento de cada tipo é cumprido dentro do tipo, e um tipo nunca toma as vagas do outro):
1. **Cotas de estilo.** Ficam os `q_k` primeiros **sobreviventes** de cada um dos quatro rankings: os rankings são calculados como os ranks de D5 (sobre os tiles do tipo com `is_needed` na área, antes da reserva, da máscara e da poda), e a cota anda pela ordem do ranking pulando os tiles que não são candidatos legais (reservados por outro golem ou cortados), até pegar `q_k` candidatos legais do tipo `k` com `is_needed`, ou acabar a lista (terceira revisão, item 6). Os quatro rankings: mais perto do golem (passos da busca), mais perto do último tile em que agiu (distância de Manhattan), primeiros em ordem de leitura por linha (linha, depois coluna) e primeiros por coluna (coluna, depois linha). Sem último tile (`has_last = 0`), esse ranking é pulado e a cota dele vai para o preenchimento. Como `4 · q_k ≤ T_k`, a união das cotas nunca passa do orçamento do tipo, e **nenhum membro de cota é removido**. Com `T_k < 4`, `q_k = 0` e o tipo fica só com o preenchimento.
2. **Preenchimento do tipo.** As vagas do tipo `k` que sobram até `T_k` são completadas pelos candidatos **do próprio tipo `k`** ainda fora do conjunto, mais perto do golem (passos da busca): primeiro os com `is_needed`, depois os demais (tiles molhados entram só aqui).
- Ao fim, cada tipo tem **exatamente** `T_k` candidatos e o total de tile é `T_tile`. Assim o piso vale de verdade: a colheita isolada do exemplo abaixo entra pelo preenchimento do seu tipo, mesmo com `q_harvest = 0`.
- **Desempate em todos os rankings e no preenchimento:** a ordem de leitura do tile (linha, depois coluna).

**Variables:**
| Variable | Type | Range | Source | Description |
|---|---|---|---|---|
| `max_candidates` | int | 16 – 200 | data file | máximo de candidatos por decisão (padrão 50) |
| `max_refill_sources` | int | 1 – 4 | data file | fontes de água consideradas (padrão 4) |
| `refills` | int | 0 – 4 | calculated | fontes alcançáveis, até `max_refill_sources` |
| `hauls` | int | 0 – 4 | calculated | baús candidatos a guardar, até `max_store_chests` (regra 6a) |
| `N_k`, `N` | int | 0 – área | calculated | candidatos de tile **legais** do tipo `k` (depois da máscara) e o total dos dois tipos |
| `K` | int | 0 – 2 | calculated | tipos de tile com pelo menos um candidato legal |
| `k_floor` | int | 1 – 8 | data file | piso de vagas por tipo de tile com candidatos (padrão 4) |
| `a_k`, `b_k`, `p_k` | float, int, int | 0 – 199 | calculated | parte proporcional, seu piso inteiro e o resultado do maior resto |
| `f_k`, `T_k`, `q_k` | int | 0 – 199 | calculated | piso, orçamento do tipo `k` e cota de cada ranking |

**Output Range:** `T_tile` de 7 (com `max_candidates = 16` e 8 que não são tile) a 199; `q_k` de 0 a 49.
**Example:** `max_candidates = 50`, 2 fontes, 1 baú a guardar e 60 tiles secos (só `water`): `nontile = 3`, `T_tile = 46`, `K = 1`, `T_water = 46`, `q = 11`. A união das quatro cotas tem no máximo 44 tiles (num canteiro retangular, cerca de 30, porque os rankings se sobrepõem), e os `water` mais próximos do golem completam 46. **Dois tipos:** 60 `water` e 20 `harvest` legais, `T_tile = 46`: `a = 34,5` e `11,5`, `b = 34` e `11`; sobra 1 vaga, as partes fracionárias empatam (0,5) e ela vai para `water` (ordem fixa): `T_water = 35`, `T_harvest = 11`, `q = 8` e `2`. **Com o piso:** 100 `water` e 1 `harvest` legais, `T_tile = 46`: `a = 45,54` e `0,46`, `b = 45` e `0`; a vaga que sobra vai para `water` (0,54 > 0,46), `p = 46` e `0`; `f_harvest = min(1, 4, 23) = 1`, então `T_harvest = 1`, a soma dá 47 e o excesso sai de `water`: `T_water = 45`. Com `q_harvest = 0`, a colheita entra pelo preenchimento do seu tipo.
**Limites:** `max_candidates` mínimo 16 garante `T_tile ≥ 7` mesmo com 8 candidatos que não são tile; com orçamento pequeno, `q_k` pode ser 0 e o tipo fica só com o preenchimento (os mais próximos), o que esconde estilos, e por isso o padrão é 50; sem culturas, `T_tile` não é usado; o teto de `refills` e `hauls` (4 cada) mantém `nontile ≤ 8` enquanto só existirem esses tipos que não são tile (os tipos de Cobre em diante revisam este teto quando ganharem fonte).

### D4. Normalizações das features

`rank_norm(i, n) = n > 1 ? i / (n − 1) : 0` para um candidato com rank (0 = primeiro); **sem rank, o valor é 1** (o mesmo do último, nunca o do primeiro)
`dist_norm = min(steps, d_max) / d_max`
`dy = clamp((tile.y − golem.y) / dir_scale, −1, 1)`, `dx` igual em x
`last_dist = min(manhattan(tile, último), 2·dir_scale) / (2·dir_scale)`; **sem último tile** (`has_last = 0`), vale 1 (D5)
`water_src_dist = min(manhattan(tile, fonte de água mais próxima), d_max) / d_max`; **sem nenhuma fonte, vale 1** (longe)
`time_frac = clamp((minutos_do_dia − 360) / 1200, 0, 1)` (6:00 a 26:00), com `minutos_do_dia = floor(HHMM / 100) · 60 + HHMM mod 100` a partir da hora do jogo no formato HHMM (por exemplo, 1630 → 990 minutos)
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
| 0–17 | Tipo de ação | uma posição por tipo, na ordem fixa da lista de `golem-activities-and-tiers.md` (1 no tipo do candidato, 0 nos outros) | 5 em uso (`water`, `refill`, `harvest`, `haul`, `wait`), 13 reservadas (`deliver` nunca é liberado, regra 6) |
| 18–34 | Candidato | `is_needed`, `is_wasteful`, `dist_norm`, `dist_rank`, `is_nearest`, `dy`, `dx`, `last_dist`, `same_row_last`, `same_col_last`, `row_rank`, `col_in_row_rank`, `col_rank`, `row_in_col_rank`, `water_src_dist`, `has_last`, `item_fraction` | em uso |
| 35–42 | Estado do golem | `water_frac`, `water_empty`, `water_full`, `bag_frac`, `bag_full`, `work_left_frac`, `any_work`, `time_frac` | em uso |
| 43–74 | Famílias dos tiers | 8 posições cada para Cobre, Ferro, Ouro e Irídio | reservadas |
| 75–76 | Extensão: direção do trabalho | `last_dir_y`, `last_dir_x` | em uso |
| 77–82 | Extensão | livres (prioridade por cultura entra aqui depois do MVP) | reservadas |

**Definições:**
- `is_needed`: o alvo precisa da ação (água: tile seco; colheita: sempre 1; encher: 1, porque `ReserveFull` já cortou o caso cheio; guardar: 1, porque a fonte só gera com itens na bolsa; esperar: 0). `is_wasteful`: regar um tile molhado.
- **Ranks** (`dist_rank`, `row_rank`, `col_rank`, `col_in_row_rank`, `row_in_col_rank`): calculados sobre os tiles do tipo com `is_needed` na área, **antes** da reserva por outros golens, da máscara e da poda (regra 10), e normalizados por `rank_norm`. Sem rank (tile sem `is_needed`, e todos os candidatos que não são tile): **1**.
  - `dist_rank`: ordem por passos da busca da regra 7 (inalcançáveis por último, entre si pela ordem de leitura); **empate de passos: a ordem de leitura** (linha, depois coluna). O domínio é o dos outros ranks: os tiles do tipo com `is_needed` na área, antes da reserva, da máscara e da poda (terceira revisão, item 6).
  - `row_rank`: ordem de leitura por linha (linha, depois coluna). `col_rank`: por coluna (coluna, depois linha).
  - `col_in_row_rank`: posição do tile entre os tiles com rank **da mesma linha**, ordenados por coluna (`n` = quantos há na linha). `row_in_col_rank`: o mesmo na coluna.
- `is_nearest` (terceira revisão, item 6): nos tipos de tile, 1 só no tile com `dist_rank` = 0 (o primeiro do ranking acima, mesmo domínio e mesmo desempate) e só se ele for alcançável; se esse tile não é candidato (reservado ou cortado), **nenhum** candidato do tipo tem `is_nearest = 1` nesta decisão, para que o valor dependa só do mundo e nunca da reserva ou da máscara. Em `refill` e `haul`, 1 no candidato legal de menor custo, depois da máscara (empate: a ordem de leitura do ponto de acesso).
- `same_row_last`, `same_col_last`: 1 se o tile está na mesma linha (coluna) do último tile em que agiu. `has_last`: 1 se o golem já agiu hoje.
- **Sem último tile** (`has_last = 0`; terceira revisão, item 6): `last_dist = 1` (longe, como "sem rank = 1"; nunca 0, que diria "em cima do último tile"), `same_row_last = 0`, `same_col_last = 0`, `last_dir_y = last_dir_x = 0`.
- `last_dir_y`, `last_dir_x`: o sinal (−1, 0 ou 1) do passo entre o penúltimo e o último tile em que agiu hoje; 0 se agiu menos de duas vezes. É o que distingue a ida da volta no zigue-zague. Iguais para todos os candidatos da decisão.
- `item_fraction`: em `haul`, os espaços da bolsa que seriam guardados (as pilhas que o baú aceita), divididos pela capacidade em espaços, sempre em [0, 1].
- `water_frac` = reserva / capacidade; `bag_frac` = espaços ocupados / capacidade; ambos 0 se a capacidade é 0. `water_empty`, `water_full`, `bag_full`: 1 nos extremos.
- `work_left_frac`: tiles com `is_needed` na área divididos pelo total de tiles de cultura na área (os dois contados antes da reserva, da máscara e da poda); 0 se não há tiles. `any_work` é 1 se for maior que 0.

**Valores por tipo de candidato:**

| Feature | `water`, `harvest` | `refill` | `haul` (guardar) | `wait` |
|---|---|---|---|---|
| `is_needed`, `is_wasteful` | pela definição | 1, 0 | 1, 0 | 0, 0 |
| `dist_norm`, `dy`, `dx`, `last_dist` | do tile do alvo | do ponto de acesso | do ponto de acesso do baú | 0 |
| `same_row_last`, `same_col_last` | do tile do alvo | 0 | 0 | 0 |
| ranks (5) | pela definição | 1 | 1 | 1 |
| `is_nearest` | pela definição | 1 na fonte de menor custo | 1 no baú de menor custo | 0 |
| `water_src_dist` | do tile do alvo | 0 | 0 | 0 |
| `item_fraction` | 0 | 0 | pela definição | 0 |
| `has_last`, estado do golem, direção do trabalho | iguais para todos os candidatos da decisão ||||

`deliver` nunca é candidato (regra 6): a sua posição de tipo é sempre 0.

**Parâmetros do layout:** 32 posições em uso e 51 reservadas no tier Pedra (o comprimento continua 83, então o número de parâmetros não muda com a liberação de `haul` nem com `deliver` voltar a reservado). A rede de ação de Pedra, com 16 neurônios escondidos, tem cerca de 1.360 parâmetros (contra 497 no Spike 3); o custo cresce proporcionalmente e continua dentro da meta de 0,2 ms por decisão. Com 64 neurônios (Irídio, regra 13) são cerca de 5.440 parâmetros, ainda dentro da meta (a medir no AC-20b).

**Exigência para o ADR-0002 (emendas 1 e 2, dono: technical-director):** o hash de `posição:identificador` com o estado num manifesto (regra 9), a proibição de decaimento ou regularização em pesos de entradas reservadas, e a criação em branco (`BrainFactory.CreateBlank`) com esses pesos em zero.

### D6. Orçamento do trajeto (movida)

Movida para o `locomotion.md` (Formula L-F1) em 2026-12-01, com a correção da terceira revisão: a revalidação não zera o detector de preso, e `trip_slack` passou a ser guardado em centésimos inteiros (`trip_slack_pct`).

## Edge Cases

**Decisão e travamento**
1. **Se só `wait` sobrou**: vale a precedência da regra 3. Se algum corte resolvível esconde trabalho, o golem fica **Travado**, o registro leva todos os cortes, e ele espera `wait_ticks` (ou um evento de despertar) e decide de novo. Se não (todos os cortes são de falta de trabalho, ou os resolvíveis só cortaram apoio, como um `refill` `Unreachable` sem trabalho), é **SemTrabalho** (caso 25), e não travamento.
1a. **Se a reserva está em 0, há tiles secos e o golem ainda não aprendeu a encher**: `water` é cortado por `NoWater`, `refill` é legal, e a rede sem treino pode escolher `wait`. Nenhum candidato de trabalho é legal e o `NoWater` esconde trabalho, então é **Travado com `NoWater`** (regra 3): ele olha para a água em vez de ficar parado em silêncio. Quando ele escolhe `refill`, sai do travamento sozinho.
1b. **Se há trabalho legal e a rede escolhe `wait`** (por exemplo, tiles secos, água na reserva e uma colheita cortada por `BagFull`): é só uma **espera curta** (hesitação), sem estado de travado (regra 3). O corte `BagFull` vai para o registro, mas não vira causa mostrada.
2. **Se algo muda enquanto ele está travado ou sem trabalho** (reserva, bolsa, baú marcado ou excluído, atividade liberada para ele, espaço nos baús, versão da área, reserva liberada, começo do dia): ele decide de novo na hora, sem esperar o `wait_ticks`, mas no máximo uma vez a cada `wake_min_ticks`. Mudanças sem evento (uma cultura amadureceu) são vistas na decisão seguinte, em até `wait_ticks`.
3. **Se a rede lança exceção ou devolve nota não finita**: a exceção **não escapa** do contrato. A decisão vira `wait`, o registro marca `Failed(BrainError)` e o contador de falhas seguidas daquela rede sobe. Abaixo do limite, o golem fica em **Recuo** por `wait_ticks`, parado em Idle e sem causa para o sistema 24, e depois pede de novo (States and Transitions; terceira revisão, item 5). Ao chegar a `max_consecutive_failures` (padrão 3), o golem entra em **Falha** com `BrainUnavailable(BrainError)` (o sistema 24 tem uma causa a mostrar), para de decidir e tenta de novo depois de `fault_backoff_ticks`, que dobra a cada nova falha até o teto. O log recebe uma entrada de erro ao entrar em Falha e uma ao sair, e não uma por tentativa. O isolamento do Kernel (ADR-0001) só vale para exceções que escapam de um sistema, e por isso **não** é a rede de segurança deste caso.
3a. **Se o `IWorldView` (ou a geração, a máscara, as features) lança exceção**: a fronteira de exceção da regra 2 começa **antes** da fotografia, então ela também não escapa. O tratamento é o do caso 3, com o motivo `WorldError`: a decisão vira `wait`, o registro marca `Failed(WorldError)`, o mesmo contador de falhas sobe e, no limite, o golem fica em Falha com `BrainUnavailable(WorldError)`. Uma decisão de passo e uma revalidação (regra 8) ficam dentro da mesma fronteira; um erro nelas encerra a ação com `Failed(WorldError)`. Sem isso, uma exceção do adaptador subiria até o Kernel, que desligaria o sistema inteiro e pararia **todos** os golens.
4. **Se o hash do layout do cérebro difere do atual na hora de decidir**: é um bug (a guarda principal é a checagem na carga, sistema 6). O contrato recusa pontuar (nenhuma chamada a `Score`), marca `Failed(LayoutMismatch)` e põe o golem em **Falha** com `BrainUnavailable(LayoutMismatch)`, sem tentar de novo até o `BrainState` do golem ser trocado. Um manifesto diferente com o mesmo hash **não** é diferença (regra 9).
5. **Se as duas melhores notas empatam**: a dúvida sai 1 (consequência direta de D1, sem regra própria). É o esperado para uma rede que ainda não separa os tiles, e raro numa rede treinada.
6. **Se há empate exato de nota com `T = 0`**: vale o que não é `wait`, depois o de menor custo, depois a ordem de geração.

**Candidatos e máscara**
7. **Se todos os candidatos de um tipo foram cortados por `Unreachable`**: o motivo do tipo é `Unreachable`, e não `NoTargetInArea`.
8. **Se o golem já está num ponto de ação válido do alvo**: o custo é 0.
9. **Se não há trabalho e a reserva não está cheia**: `refill` continua legal. Preferir `wait` é aprendizado (`any_work = 0`), e ir encher assim mesmo é erro de aprendizado, e não caso de máscara.
10. **Se um tile já foi reservado por outro golem**: ele não é gerado para este (sem motivo de corte). A reserva é do loop de trabalho e é liberada se o dono for interrompido.
11. **Se o golem passa perto da caixa de envio**: nada acontece. Ela nunca é alvo de nenhum candidato, nem com A3 liberada (regra 6).
12. **Se o jogador põe itens na caixa de envio com o golem seguindo**: não é demonstração de nada. A captura (11) ignora a caixa de envio; vender continua sendo só do jogador.
13. **Se a bolsa está cheia**: todo `harvest` de item novo é cortado por `BagFull`, e a fonte de guardar (regra 6a) gera um `haul` por baú que ele pode usar, com ou sem A3. Ele guarda e volta a colher, mesmo num dia sem o jogador por perto.
13b. **Se a bolsa está cheia e nenhum baú serve** (todos cortados por `ChestFull` ou `Unreachable`, ou nenhum baú existe): o golem fica **Travado**. A causa do sistema 24 é `ChestsFull` ("os baús estão cheios") ou `NoChest` ("não achei baú"), nunca vazia e nunca mostrada como dúvida. Termina com qualquer evento que abra espaço: espaço num baú, um baú novo ou marcado, ou a bolsa esvaziada.
13a. **Se a bolsa tem espaço só para alguns itens**: cada `harvest` é julgado pelo seu item (`HarvestItemId`): uma colheita que empilha num item já carregado com espaço continua legal, mesmo sem espaço livre; uma de item novo é cortada por `BagFull`.

**Execução e revalidação**
14. **Se o alvo deixou de existir ou a área foi editada durante o caminho**: a revalidação cancela com `Invalidated(TargetGone)` e uma nova decisão começa.
15. **Se o golem invalida várias vezes seguidas**: depois de `max_consecutive_invalidations` (padrão 3), ele entra em Esperando por `wait_ticks` antes de decidir de novo, para não girar a cada tick. A sequência zera ao entrar em Esperando, em `Done`, em `Interrupted` e no começo do dia (regra 8). Dois golens que se invalidam um ao outro em ciclo dependem das reservas de tile do sistema 17 (Open Questions).
16. **Se o golem é interrompido (fim do dia, dormir, salvar, entrada em Seguindo)**: a ação atual vira `Interrupted`, sem penalidade, a reserva é solta, e depois começa uma decisão nova, com fotografia nova, sem retomar a antiga. **A pausa não interrompe**: com o relógio parado, a ação congela e continua quando ele volta, e a revalidação seguinte pega o que mudou (States and Transitions).
17. **Se o mundo muda no meio de uma decisão**: a decisão usa **uma única fotografia**, tirada no passo 1, então é consistente por dentro; a revalidação pega o resto.
17a. **Se o golem não chega ao ponto de ação**: a ação termina com `Failed(Lost)`, e depois de alguns seguidos ele fica Perdido. As regras, o orçamento e o detector estão no `locomotion.md` (L6, L7, casos 1 a 6). Ele **nunca** é teleportado nem guiado pela busca global.
17b. **Se o alvo é alcançável pela busca, mas a rede de passo não acha o caminho**: é o caso 17a, e não um corte (`locomotion.md`, caso 2).
17c. **Se dois golens escolheriam o mesmo tile no mesmo tick** (terceira revisão, item 2): as decisões rodam uma de cada vez, na ordem da fila do sistema 17; o primeiro reserva o tile na mesma chamada, e o segundo não o gera (regra 7). Se a reserva falhar mesmo assim, `Invalidated(Reserved)`.
17d. **Se o mestre manda o golem esquecer uma atividade** (`Revoked`, regra 5a): a ação dela em curso termina com `Interrupted`, a atividade volta a `NotDemonstrated`, o número de treinos dela volta a 0 e os exemplos dela saem do log. Os pesos da rede não voltam atrás.

**Aprendizado e layout**
18. **Se a ação do jogador não casa com nenhum candidato legal**: o casador devolve "sem correspondência", e o aprendizado a descarta e conta.
19. **Se a ação do jogador era legal mas a poda a cortou**: ela volta ao conjunto de treino de uma decisão `Demonstration`, para a rede ver a escolha que o jogador fez.
20. **Se um registro foi gravado com outro hash de layout**: não se mistura com os atuais; descarta-se e conta. Um registro com o mesmo hash e outro manifesto (só posições liberadas) continua válido: as features gravadas são as em uso na época, e as recém-liberadas valem 0 nele.
21. **Se o golem sobe de tier**: o manifesto libera as posições do tier (o hash não muda) e a camada escondida cresce com neurônios de peso de saída zero (regra 13); o que ele aprendeu fica, as notas não mudam, a decisão em curso não muda, e as atividades novas do tier só viram candidatos depois que ele vir o mestre fazê-las (`NotDemonstrated`, regra 5a), começando sem treino.
21a. **Se o golem nunca viu nenhuma atividade (recém-construído ou com o cérebro apagado)**: toda decisão de ação dá SemTrabalho com a marca `NoWork(Untaught)` (`NotDemonstrated` em tudo que tem alvo), e ele só segue, observa e descansa. A exceção é a bolsa cheia, que ele não terá sem colher. A rede de passo já tem o treino de fábrica, então ele consegue seguir o mestre, desajeitado (regra 12).
21b. **Se o mestre faz uma atividade com dois golens seguindo**: os dois ganham a liberação; cada um aprende o estilo pelo que viu.
21c. **Se a atividade acabou de ser liberada e ainda não houve treino (dia 0)**: ela vira candidata na hora, e a rede sem treino escolhe quase ao acaso entre as ações legais (regra 5a, Q1). Tudo o que ele faz passa pela máscara; só falta o estilo. O registro marca `untrained = 1`.
21d. **Se um farmhand faz a atividade com o golem do anfitrião seguindo**: a liberação vale para aquele golem, com o `demonstratorId` no registro (Q3).
21e. **Se o golem sobe de tier no meio de um trajeto**: `locomotion.md`, caso 7.
22. **Se o golem ainda não agiu hoje (golem novo, dia novo)**: `has_last = 0`, `last_dist = 1`, `same_row_last`, `same_col_last` e a direção do trabalho valem 0 (D5), e o ranking "mais perto do último tile" da poda é pulado (D3).

**Degenerações e vida ociosa**
23. **Laços sem ganho**: nenhum laço dá ganho ilimitado. O pior caso é ir e voltar entre `refill` e `water` sem trabalho, que é desperdício e não vantagem, e a rede aprende a evitar.
24. **Se o jogador quer vender o que o golem guardou**: ele pega no baú e vende. O golem nunca tira itens de um baú no MVP (o A8, no Cobre, transporta entre baús, mas também nunca para a caixa de envio).
25. **Se o golem escolhe `wait` e não há trabalho (`any_work = 0` e nada a guardar)**: o registro marca `NoWork` **mesmo que `refill` seja legal** (encher sem trabalho é escolha aprendida, caso 9, e não trabalho). A apresentação (sistema 22) assume a **vida ociosa** (enfeite, sem efeito no mundo). O contrato não executa nada no mundo nesse tempo, e a próxima decisão vem em `wait_ticks` ou num evento de despertar.

## Dependencies

Todas as dependências abaixo são **duras**, exceto onde marcadas "leve". Os GDDs de 5, 8, 9, 12, 17, 18, 22, 24 e 26 ainda não existem, então a consistência nos dois sentidos está **pendente** nesses documentos.

### Depende de (upstream)

| Sistema | Tipo | O que este documento usa | Dono da interface |
|---|---|---|---|
| 1 Mod Foundation | dura | o Kernel chama o contrato como sistema `HostOnly` (ADR-0001); `ModConfig` e `assets/data` entregam a tabela de tiers e os valores de Tuning Knobs | ADR-0001 |
| 2 Neural Brain Library | dura | `Score`, `Policy` e `BrainState` (ADR-0002); o `Golemancy.Contract` referencia o `Golemancy.Brain`, nunca o contrário. **Exige** a criação com entradas reservadas em peso zero (Open Questions) | ADR-0002 |
| 5 Entidade do golem | dura (pelo adaptador) | identidade, mestre, tier, estado, os dois últimos tiles, **onde o `BrainState` fica guardado** | `golem-entity.md` |
| 6 Persistência | dura | o **estado dos baús por jogador mestre** (`Designated`, `Allowed`, `Excluded`), quais baús já receberam itens de golem (aviso de primeiro uso), o índice da decisão no dia, e a regra "mesmo hash, manifesto diferente = compatível" | `golem-entity.md` |
| 8 Área de trabalho | dura, provisória | os tiles da área e `InArea(tile)`, mais uma **versão da área** que muda quando ela é editada (invalida decisões, caso 14) | `work-area.md` |
| 9 Corpo-ferramenta | dura, provisória | reserva e capacidade de água, itens e capacidade da bolsa, tier | `farm-tasks.md` |
| 12 Sessão de demonstração | leve, provisória | reconhecer "um jogador pôs itens num baú com o golem seguindo", que libera A3 (regra 5a, `Demonstrated`). A caixa de envio **nunca** é observada como demonstração (regra 6) | `follow-and-capture.md` |
| 10 Modo Seguir | dura, provisória | entrar e sair de **Seguindo**; levar um golem Perdido (`locomotion.md`, L7) | `follow-and-capture.md` |
| 7 Locomoção | dura (invariante) | a **mesma passabilidade, vizinhança, grade do mapa inteiro e regra de ponto de ação** das decisões de passo (regras 7 e 12; `locomotion.md` L2). Se divergirem, `Unreachable` e o custo em passos mentem sobre o que o golem consegue andar, e o AC-20a falha. O 7 também é dono do layout da rede de passo (que roda neste contrato), do orçamento do trajeto, de `Failed(Lost)` e do estado Perdido | `locomotion.md` (escrito em 2026-12-01; lista este documento como dependência) |
| 11/12 Captura e sessão de demonstração | dura, provisória | o evento `Demonstrated(golemId, activity, demonstratorId)`, que libera uma atividade para um golem (regra 5a), vindo de **qualquer** jogador que o golem esteja seguindo. Sem ele, o golem nunca sai do em branco | `follow-and-capture.md` |

### Dependem deste documento (downstream)

| Sistema | Tipo | O que consome |
|---|---|---|
| 17 Loop de trabalho | dura | `Decide(golem)`; devolve o resultado de cada ação para o registro; dono das reservas de tile, de Pausada e Interrompida, e da **fila de decisões** (requisito deste documento: no máximo `max_decisions_per_tick` decisões no mesmo tick; o golem na fila mostra "pensando", nota C10) |
| 18 Aprendizado | dura | os registros completos, o **casador** de ações do jogador, o hash do layout |
| 19 Harness de teste e andar inicial | dura | o contrato e as redes num mundo simulado (o mesmo código do jogo); produz o treino de fábrica da rede de passo (regra 12), e só ele |
| 24 Motivos de travamento | dura (para a função dele) | a lista de cortes, o motivo principal de cada tipo, a causa da bolsa cheia sem baú (`ChestsFull` ou `NoChest`), o motivo `Lost` (Perdido) e `BrainUnavailable(motivo)` |
| 22 Expressão do aprendizado | leve | `doubt`, o resultado (inclusive o "me perdi" de `Failed(Lost)`), as marcas `NoWork`, `NoWork(Untaught)` e `untrained`, e o resumo multiplayer por golem; dono do limiar do emote e de `hesitate_max` |
| 25 Menu do golem | leve | a lista de atividades do tier que o golem ainda não viu, e marcar, excluir e o aviso de primeiro uso dos baús (regra 6a) |
| 5 Entidade (sincronia) | leve | o resumo por golem; o contrato **nunca** manda posições ou passos, e a sincronia do golem andando nos clientes é do 5 |
| 26 Inspetor do cérebro | leve | o registro inteiro (candidatos, notas, cortes, features) |
| 27 Tiers (Vertical Slice) | dura quando chegar | a tabela de tiers, a **liberação** das posições reservadas do layout e o **tamanho da camada escondida** por tier (regra 13) |
| 28/29 Construção e melhoria pela Robin | leve | a melhoria da casinha dispara a subida de tier (caso 21) |
| 30 Agendador global (Vertical Slice) | leve | o orçamento de tempo das decisões (hoje cada decisão custa o necessário, limitada por `max_candidates`) |
| Tarefas futuras (A4 a A15, quick-specs) | dura | cada tarefa nova acrescenta **uma fonte de candidatos** e libera posições reservadas; nenhuma cria um caminho paralelo ao contrato |

### Interfaces provisórias

O que este documento espera dos GDDs que ainda não existem:
- **8:** `AreaTiles()`, `InArea(tile)`, `AreaVersion`.
- **9:** `WaterLeft`, `WaterCap`, `BagItems` (pilhas por item, quantidade e espaço por pilha), `BagCapacity` (em espaços), `Tier`; eventos de mudança da reserva e da bolsa.
- **12:** o evento `Demonstrated(golemId, activity, demonstratorId)`, só do lado do anfitrião (inclusive A3, ao ver itens postos num baú).
- **10:** eventos de entrar e sair do Modo Seguir por golem.
- **Adaptador (baús):** os baús que o golem pode usar (regra 6a), o estado de cada um para o mestre (`Designated`, `Allowed`, `Excluded`), o ponto de acesso e o espaço de cada um por item; evento de mudança de espaço e de estado.
- **11:** cada ação observada com um id único (jogador + número de sequência) e o tick em que aconteceu, para o anfitrião descartar duplicatas e eventos velhos (Multiplayer).
- **5:** `GolemId`, `TeacherId`, `Tier`, `LastActedTiles` (os dois últimos de hoje), `DecisionIndexOfDay`, `DemonstratedActivities`, o **número de treinos por atividade** (regra 5a, para `untrained`), armazenamento dos dois `BrainState` (ação e passo).
- **6:** leitura e escrita do estado dos baús por `teacherId`; o número de treinos por atividade; a regra de compatibilidade do manifesto.
- **7 (escrito, `locomotion.md`):** a função de passabilidade sobre o mapa inteiro com versão, a vizinhança e a regra de ponto de ação por tipo de alvo (L2); o layout da rede de passo e o treino de fábrica (L3, L4); o orçamento do trajeto e `Lost` (L6, L7).
- **17 (reservas):** o registro de reservas com a chave `(tile, golemId, actionId)`, que só solta com a mesma chave; a ordem da fila de decisões (regra 7).
- **25 (esquecer):** a ação "esquecer esta atividade" por golem, que gera `Revoked(golemId, activity)` (regra 5a).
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
| `wake_min_ticks` | 10 | 1 – 60 | o intervalo mínimo entre despertares por evento | demora a reagir a um baú com espaço ou a uma atividade liberada | um evento que dispara todo tick faz o golem decidir todo tick |
| `max_consecutive_failures` | 3 | 1 – 10 | quando uma rede quebrada põe o golem em Falha | o log e o registro enchem antes de parar | um erro passageiro já põe o golem em Falha |
| `fault_backoff_ticks` | 600, dobrando até 36.000 | 60 – 36.000 | o intervalo entre tentativas de um golem em Falha | demora a voltar depois de um conserto | tenta e falha o tempo todo |
| `k_floor` | 4 | 1 – 8 | quantas vagas da poda um tipo de tile com candidatos sempre tem (D3) | rouba vagas das cotas de estilo do tipo maior | uma colheita isolada pode ficar com uma vaga só |
| `max_store_chests` | 4 | 1 – 4 | quantos baús ele considera para guardar (regra 6a) | ocupa até 4 dos 8 lugares dos candidatos que não são tile | com 1, o jogador não consegue ensinar a preferir um baú |
| `observation_max_age_ticks` | 120 (2 s) | 30 – 600 | quanto tempo uma ação observada no cliente de um farmhand pode demorar para chegar ao anfitrião e ainda ensinar (Multiplayer) | aceita demonstrações velhas, que talvez já não confiram com o mundo | descarta demonstrações legítimas em conexões lentas |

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
- tudo do andar: `step_temperature`, `trip_slack_pct`, `trip_slack_min`, `stuck_steps`, `max_consecutive_lost`, `lost_wait_ticks`, `follow_distance`, raio de visão por tier e passos do treino de fábrica: `locomotion.md` (Tuning Knobs), em `assets/data/locomotion.json` (movidos daqui em 2026-12-01);
- orçamento de treino da noite: ADR-0001 (`NightTrainingBudgetMs`, em `ModConfig`).

**Não são botões (constantes de design):** o número de posições do layout (83, muda só por emenda com novo hash), a regra "o golem nunca vende" (`deliver` nunca é liberado, regra 6), a lista de motivos de corte, a regra "uma observação libera a atividade" (regra 5a), `R_max` (8, a normalização da visão; `locomotion.md` L3) e a semente xorshift de reserva `0x9E3779B97F4A7C15` (D2). `doubt_spread` foi **retirado** na revisão de 2026-11-28 (a dúvida nova não tem escala própria).

## Visual/Audio Requirements

O contrato não desenha nada, mas decide os **eventos** que a apresentação (sistemas 22 e 24) mostra.

| Evento do contrato | O que o jogador vê | Regra do art bible |
|---|---|---|
| Decisão tomada | O golem olha para o alvo antes de andar | 5.3: o olhar vai para a tarefa no trabalho |
| **Dividido** (dúvida alta, `doubt` acima de ~0,55; limiar do sistema 22) | Emote vanilla "?" e uma pausa antes de agir, proporcional à dúvida | 1.2, Princípio 1: postura e ritmo antes de número; emotes vanilla antes de qualquer quadro novo |
| **Bloqueado** (Travado, com causa) | Animação "Travado (murchar)" e o olhar na **causa**: na água se `NoWater`, na bolsa se `BagFull` ou a bolsa está cheia sem baú, no caminho se `Unreachable`. **Nunca** o emote "?" da dúvida | 5.3 e 5.4 |
| Invalidado | Uma pausa curta e o emote "..." antes de reorientar | emotes vanilla |
| **Sem trabalho** (`NoWork`) | A vida ociosa (enfeite) do sistema 22; nunca o murchar | 5.4: Idle e Sentar |
| **Esperando ser ensinado** (`NoWork(Untaught)`) | Vida ociosa, mas olhando para o mestre quando ele passa (e não "a fazenda está pronta"); o menu (25) lista o que falta mostrar | 5.3 e 5.4 |
| **Me perdi** (`Failed(Lost)`) | Para, olha em volta e mostra o emote vanilla "..." antes de decidir de novo | emotes vanilla |
| **Perdido, pedindo ajuda** | Fica no lugar e repete um emote vanilla de chamada a intervalos longos, olhando para o mestre se ele estiver à vista; o texto é do sistema 24 | 5.4 e emotes vanilla |
| **Aprendiz sem treino** (`untrained`) | O ritmo desajeitado do novato (sistema 22), para que o "quase ao acaso" do dia 0 leia como aprendiz, e não como bug | 1.2, Princípio 1 |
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
| Reação a uma atividade recém-liberada ou a um baú que abriu espaço | o golem decide de novo no mesmo tick (caso 2) e reage visivelmente em até 0,5 s | playtest |
| Reorientar depois de invalidar | em até 0,5 s, sem tremor | playtest |

A **diferença de ritmo entre novato e mestre** (pausas longas contra ritmo constante) vem da dúvida e é do sistema 22.

## UI Requirements

O contrato não tem tela própria. Ele alimenta quatro lugares:
- **Menu do golem (25):** mostra o que o golem sabe fazer, as atividades do tier que ele ainda não viu, e onde ele guarda (o baú dos golens, se houver um marcado). **Não há lista de vendas**: o golem nunca vende (regra 6). Sem números, em texto i18n.
- **Motivos de travamento (24):** lê a lista de cortes do registro e escolhe o que mostrar, em texto diegético; com a bolsa cheia sem baú, "os baús estão cheios" ou "não achei baú"; em Perdido, "me perdi, me leva?"; em Falha, mostra `BrainUnavailable`.
- **Baús (regra 6a):** um jeito de o mestre marcar um baú como "baú dos golens" e de excluir um baú ("golens não usam este baú"), e o aviso de primeiro uso de um baú ("[golem] guardou [itens] em [baú]"), com o caminho para marcar ou excluir. Sai na tela do mestre (no MVP, a do anfitrião). Onde isso fica (interação no próprio baú ou no menu do golem) é do sistema 25 e do `/ux-design`.
- **Inspetor (26):** só em modo de desenvolvedor; mostra candidatos, notas, cortes e features.

> **📌 UX Flag — Brain Decision Contract:** este sistema tem requisitos de UI (marcar e excluir baús, o aviso de primeiro uso e os motivos de travamento). Na fase de Pré-Produção, rode `/ux-design` para cada tela antes de escrever épicos. As histórias de UI devem citar `design/ux/[tela].md`.

## Cross-References

| Este documento referencia | Documento | Elemento | Natureza |
|---|---|---|---|
| os 18 tipos de ação reservados e as famílias por tier | `design/quick-specs/golem-activities-and-tiers.md` | lista de ações e tiers | dado que este documento obedece |
| o golem nunca vende | `design/gdd/game-concept.md` | antipilar "NOT vender, nunca" (2026-12-01) | regra de design |
| as features de estilo | `design/gdd/systems-index.md` | nota C3 do diretor criativo | requisito |
| o ocioso e a vida ociosa | `design/gdd/systems-index.md` | nota C6; sistema 22 | entrega ao sistema 22 |
| o risco de layout salvo | `design/gdd/systems-index.md` | risco "Feature Extractor + Tiers" | mitigação (reservas em peso zero) |
| motivos de travamento | `design/gdd/systems-index.md` | sistema 24 | consumidor |
| a dúvida e a temperatura | protótipo `golemancy-golem-aprendiz` | `temperature = 0,35`, `hesitate_max = 1,3` (o `doubt_spread = 3` do protótipo foi retirado com a nova D1) | valores de partida testados |
| a revisão de 2026-11-28 | `design/gdd/reviews/brain-decision-contract-review-log.md` | 15 itens obrigatórios e as decisões Q1–Q4 | histórico |
| a revisão de 2026-12-01 | `design/gdd/reviews/brain-decision-contract-review-log.md` | 13 itens bloqueantes, as condições C1–C3 do diretor criativo e as decisões Q1–Q5 | histórico |
| a re-review de 2026-12-01 | `design/gdd/reviews/brain-decision-contract-review-log.md` | 11 itens bloqueantes e as condições C1′, C2′, C3, C4 e C5 do diretor criativo | histórico |
| a terceira revisão de 2026-12-01 | `design/gdd/reviews/brain-decision-contract-review-log.md` | 9 itens bloqueantes; a separação do `locomotion.md` | histórico |
| a rede de passo, o trajeto, `Lost` e Perdido | `design/gdd/locomotion.md` | L1 a L10, L-F1, AC-L1 a AC-L9 | o dono; este documento só roda o pipeline de passo |
| guardar no baú pelo `haul` no tier Pedra | `design/quick-specs/golem-activities-and-tiers.md` | A8 Transportar (Cobre) | o quick-spec recebe a nota da fonte restrita do MVP (regra 6a) |
| baús organizados, novatos e a bronca | `design/ideas-backlog.md` | ideia 4 | o futuro da regra 6a (A8) |
| a regra visual | `design/art/art-bible.md` | 1.2, 3.4, 5.3, 5.4 | restrição |
| ordem do ciclo, `HostOnly`, `ModConfig` | `docs/architecture/adr-0001-mod-foundation.md` | Kernel, pipeline da noite | restrição técnica |
| rede, `BrainState`, `Policy`, hash do layout | `docs/architecture/adr-0002-neural-brain-library.md` | `Golemancy.Brain` | restrição técnica |

## Acceptance Criteria

Cada critério traz o preparo no GIVEN, um THEN mensurável e o tipo de evidência: **[Unitário]** (lógica e fórmulas, teste automático em `tests/unit/brain-decision-contract/`), **[Harness]** (mundo simulado, o mesmo código do jogo, sementes fixas), **[Integração]** (adaptador real do Stardew, log retido), **[Benchmark]** (relatório em `production/qa/evidence/perf-brain-decision-[data].md`, não bloqueia o CI) ou **[Playtest]** (protocolo e evidência retidos em `production/qa/evidence/`). Os mundos de teste são fixtures em arquivo, e não números soltos no teste. **Provisório** marca um critério que depende de um treinador ou de um GDD que ainda não existe: ele roda e é relatado, mas só bloqueia quando o documento dono existir.

**Provisórios e a regra "Logic = BLOCKING"** (re-review, item 11): a regra do projeto diz que uma história de lógica só fecha com teste automático passando. Um critério **[Unitário] provisório** (hoje só o AC-18) **não entra nas histórias deste sistema**: ele passa para as histórias do documento dono (o `learning-pipeline.md`), onde é bloqueante como qualquer teste de lógica. Os critérios [Harness] e [Integração] provisórios seguem a mesma regra. Assim, nenhuma história deste sistema fecha com um teste de lógica que não bloqueia.

### Fixtures

Ficam em `tests/unit/brain-decision-contract/fixtures/` (as de harness, em `tests/harness/fixtures/`). Cada arquivo traz o mundo inteiro (tiles, golem, fontes, baús, bolsa, tier, liberações) e, quando o critério depende de uma propriedade da fixture, a prova dessa propriedade.
- **`golem-demonstrado`:** golem de Pedra, mestre = anfitrião, com A1, A2 e A3 liberados e com pelo menos um treino em cada. **Salvo indicação, todo critério da Seção C usa esta fixture** (sob a regra 5a, um golem sem liberações só tem `wait`, e o `haul` da bolsa cheia).
- **`golem-em-branco`:** o mesmo golem sem nenhuma liberação.
- **`tiers-teste`:** uma tabela de tiers em que `harvest` não está no tier Pedra, para testar `KindNotInTier` num tipo que tem fonte.
- **`canteiro-retangular-60`:** 6×10 tiles secos, o golem no canto de cima à esquerda, **duas fontes de água** (dois lagos pequenos, cada um com 1 ponto de acesso alcançável, então 2 candidatos `refill`; antes a fixture tinha 1 lago com 2 pontos de acesso, o que dá 1 candidato só e contradizia o AC-7a, terceira revisão, item 1), 1 baú alcançável com espaço e 1 item na bolsa (com A3, isso dá 1 candidato `haul`). As quatro cotas se sobrepõem.
- **`golem-a1-sem-treino`:** o `golem-demonstrado` com A1 liberada e **0 treinos** de A1 (A2 e A3 treinadas), para os casos de `UntrainedWasteful` (AC-5, AC-5b).
- **`cotas-disjuntas`:** um canteiro em que os 11 primeiros de cada um dos quatro rankings formam conjuntos disjuntos (união de 44), com mais de 46 tiles secos para a poda cortar. Ele é possível porque os rankings olham para lugares diferentes: uma faixa de 11 tiles na linha 0, à direita (primeiros por linha); uma faixa de 11 na coluna 0, embaixo (primeiros por coluna); um grupo compacto de 11 junto ao golem (mais perto do golem); um grupo de 11 junto ao último tile em que agiu; e tiles de enchimento longe de todos. O arquivo traz as quatro listas, calculadas por um **oráculo** (uma implementação dos rankings feita à parte, só no teste, por força bruta), e o teste começa por uma **autoverificação**: se as quatro listas do oráculo não forem disjuntas, o teste falha como "fixture inválida", e não como falha da poda.
- **`canteiro-80-misto`:** 80 tiles, metade molhada por um padrão fixo.
- **`canteiros-padrao`** (3): o retângulo 6×10, um L de 40 tiles e dois canteiros 5×5 separados, cada um com 50% de tiles molhados por um padrão fixo.
- **`vetor-dourado`:** um mundo fixo com um candidato de cada tipo do MVP (`water`, `refill`, `harvest`, `haul`, `wait`), mais o arquivo de referência com as 83 posições de cada um. A referência é **derivada à mão a partir das definições de D4 e D5** (nunca copiada da saída do código), com a conta de cada posição em uso anotada ao lado, e conferida por uma **segunda pessoa** (ou agente) antes de entrar no repositório.
- **`mundos-gerados(semente)`** (terceira revisão, item 9): gerador com sementes 1 a 1.000.
  - **Gerador fixo:** o xorshift64\* de D2, semeado com o FNV-1a 64 do rótulo `"world"` e da semente (int32 little-endian); nunca `System.Random`, para que o mesmo número dê o mesmo mundo em qualquer máquina e versão do .NET.
  - **Conteúdo:** um mapa de até 40×40 com a área de 1 a 400 tiles dentro dele; culturas secas, molhadas e maduras ao acaso; 0 a 5 fontes e 0 a 5 baús, **dentro e fora da área**; obstáculos ao acaso; bolsa ao acaso; liberações e treinos por atividade ao acaso; reservas de outros golens ao acaso; e, em parte dos mundos, **uma caixa de envio e uma geladeira** (que nunca podem ser candidatas), baús excluídos e baús marcados.
  - **Autoverificação de cobertura:** antes das propriedades, o teste confere que, nas 1.000 sementes, cada motivo da máscara aparece em pelo menos 20 mundos, cada estado (Travada, SemTrabalho, espera curta) em pelo menos 20, e a poda corta alguma coisa em pelo menos 100. Se não, o teste falha como "fixture inválida".
  - **Oráculo das cotas:** a propriedade "nenhum membro de cota é removido" (AC-7b) usa uma implementação dos rankings e das cotas feita à parte, só no teste, por força bruta, e nunca o código da poda.
- **`spike3-professores`:** os professores do Spike 3, copiados de `prototypes/golemancy-brain-spike-2026-11-28/` para as fixtures do harness. Os mapas do Spike 4 (`spike4-mapas`) são fixture do `locomotion.md`.

### Regras da Seção C

- **AC-1 (regra 1) [Unitário].** GIVEN um golem executando uma ação, WHEN passam 600 ticks, THEN nenhuma **decisão de ação** é produzida para ele, e o índice da decisão no dia não muda, mesmo que ele decida passos nesse tempo. GIVEN um golem ocioso, WHEN um pedido chega, THEN sai exatamente uma decisão de ação por pedido, e um segundo pedido durante a primeira é recusado com `Refused(Busy)`, sem registro e sem avançar o índice. GIVEN um pedido que termina em `Failed(BrainError)`, THEN o índice avançou 1 (D2).
- **AC-2 (regra 2) [Unitário].** GIVEN um mundo simulado com 20 tiles secos, 1 lago, bolsa vazia, nada maduro e um golem com água 4/8, WHEN uma decisão roda, THEN um espião confirma os seis passos na ordem (fotografia, geração, máscara, poda, pontuação, escolha), com a poda chamada uma vez e sem remover nada; o registro traz 22 candidatos (20 `water`, 1 `refill`, 1 `wait`), cortes `{harvest: NoTargetInArea, haul: NoTargetInArea}` e a escolha.
- **AC-3 (regra 3) [Unitário].** GIVEN **tiles secos na área**, reserva 0 e lago inalcançável, bolsa cheia, uma cultura madura e nenhum baú, WHEN uma decisão roda, THEN o conjunto é `{wait}`, o estado é **Travada** e os motivos são `water: NoWater`, `refill: Unreachable`, `harvest: BagFull`, `haul: NoTargetInArea`, com a causa da bolsa `NoChest`. GIVEN uma área sem culturas e bolsa vazia, THEN o estado é **SemTrabalho**, e não Travada. GIVEN reserva 0, tiles secos, o lago alcançável e uma rede de teste que sempre escolhe `wait`, THEN o estado é **Travada** com `NoWater` (regra 3, caso 1a), e não SemTrabalho nem espera muda. GIVEN reserva cheia e nada a fazer, THEN `refill: ReserveFull` conta como falta de trabalho e o estado é SemTrabalho. Propriedade: em `mundos-gerados(1..1000)`, `wait` está sempre no conjunto.
- **AC-3b (regra 3, Travado e hesitação; casos 1 e 1b) [Unitário].** Com uma rede de teste que sempre escolhe `wait`: GIVEN tiles secos, água 4/8 e uma colheita cortada por `BagFull`, THEN o estado **não** é Travada nem SemTrabalho (espera curta) e nenhuma causa é entregue ao sistema 24. GIVEN nenhum tile seco, reserva 0 e o lago alcançável, THEN o estado é **SemTrabalho** (o `NoWater` não esconde trabalho, e o `refill` legal não impede). GIVEN reserva cheia, nenhum tile seco e o lago `Unreachable`, THEN SemTrabalho (o corte resolvível só cortou apoio). GIVEN a bolsa cheia, uma cultura madura e nenhum baú, THEN **Travada**, com `harvest: BagFull` entre os motivos. Propriedade: em `mundos-gerados(1..1000)`, todo estado Travada tem pelo menos um corte resolvível que esconde trabalho e nenhum candidato de trabalho legal.
- **AC-4 (regras 4 e 6) [Unitário].** GIVEN o layout v1 e o tier Pedra, THEN há exatamente 18 posições de tipo (5 em uso, 13 reservadas), só existem fontes para `water`, `refill`, `harvest`, `haul` e `wait`, e `till` e `deliver` nunca aparecem como candidato **nem como corte** (tipos reservados sem fonte, regra 5). Propriedade (o golem nunca vende): em `mundos-gerados(1..1000)`, com qualquer tier e quaisquer liberações, nenhum candidato tem a caixa de envio como alvo e a posição de `deliver` é 0 em todo vetor.
- **AC-5 (regra 5) [Unitário].** Um caso por motivo: reserva 0 corta `water` com `NoWater`; reserva cheia corta `refill` com `ReserveFull`; um tile cercado de pedras gera um candidato `Unreachable`; com `tiers-teste`, `harvest` no tier Pedra dá `KindNotInTier`; sem nada maduro, `harvest` dá `NoTargetInArea`; um baú sem espaço para os itens a guardar dá `ChestFull`. Pares vizinhos: `KindNotInTier` + `NoTargetInArea` → `KindNotInTier` (com `tiers-teste`); `NoTargetInArea` + `NoWater` → `NoTargetInArea`; `NotDemonstrated` + `NoTargetInArea` → `NotDemonstrated`. Um tile de cultura molhado **continua candidato**, com `is_wasteful = 1`, com `golem-demonstrado` (A1 já treinada); com `golem-a1-sem-treino`, ele é cortado com `UntrainedWasteful`, e esse corte não conta como resolvível. Todos os candidatos de um tipo `Unreachable` → o motivo do tipo é `Unreachable` (caso 7).
- **AC-5a (regra 5a, casos 21a, 21b e 21d) [Unitário].** GIVEN `golem-em-branco` no tier Pedra, com culturas secas, maduras, água à mão e bolsa vazia, WHEN uma decisão roda, THEN o conjunto é `{wait}`, `water`, `refill` e `harvest` estão cortados com `NotDemonstrated`, e o estado é **SemTrabalho** com a marca `NoWork(Untaught)`. WHEN chega `Demonstrated(golem, A1, mestre)`, THEN a decisão seguinte acontece no mesmo tick (evento de despertar) e tem candidatos `water` e `refill`, e `harvest` continua `NotDemonstrated`. GIVEN o mesmo evento com `demonstratorId` de um farmhand, THEN o mesmo resultado, e o registro guarda o farmhand. GIVEN `golem-em-branco` com a bolsa cheia e um baú, THEN há candidato `haul` (o recurso da bolsa cheia não precisa de liberação). GIVEN dois golens A e B do mesmo mestre, 1 item na bolsa (sem estar cheia) de cada um e um baú, e A viu o mestre guardar itens num baú, THEN A tem candidato `haul` e B não (`haul: NoTargetInArea`, só o recurso da bolsa cheia). GIVEN o cérebro de A apagado, THEN as liberações de A somem, o estado dos baús do mestre continua e a rede de passo de A é a de fábrica. O hash do layout é o mesmo antes e depois de qualquer liberação.
- **AC-5b (regra 5a, dia 0, caso 21c) [Harness].** GIVEN `golem-em-branco` que acabou de receber `Demonstrated(A1)`, com a rede de ação de `CreateBlank` (0 passos de treino) e o `canteiro-retangular-60`, WHEN 100 decisões rodam com sementes fixas, THEN 100% das escolhas são legais na hora de agir, todo registro tem `untrained = 1`, **nenhuma** escolha rega um tile molhado (`UntrainedWasteful`), e pelo menos 10 alvos diferentes são escolhidos (ele age, sem ficar preso num tile). GIVEN um golem com A1 já treinada que acaba de receber `Demonstrated(A2)`, THEN uma escolha `water` tem `untrained = 0`, uma escolha `harvest` tem `untrained = 1`, e tiles molhados voltam a ser candidatos de `water`. GIVEN a primeira noite de treino com exemplos de A2, THEN A2 deixa de estar sem treino. Nenhum critério de estilo vale no dia 0.
- **AC-5c (regra 5a, o casador e o esquecer; terceira revisão, item 4) [Unitário].** GIVEN `golem-em-branco` seguindo o mestre e o mestre regando um tile seco, THEN o casador acha um candidato `water` para aquele tile (gerado sem a máscara de liberação e comparado com o tile **antes** da rega, ainda seco), sai `Demonstrated(A1)` e a decisão seguinte do golem tem candidatos `water`. GIVEN o mesmo com um tile já molhado antes da rega, THEN o candidato casado tem `is_needed = 0`. GIVEN `golem-demonstrado` e `Revoked(golem, A1)`, THEN: `water` e `refill` voltam a `NotDemonstrated` na decisão seguinte; o número de treinos de A1 é 0; o log de aprendizado não tem mais registros `Demonstration` nem `ImitationBeside` de A1 deste golem (espião do sistema 18); os pesos da rede de ação são os mesmos de antes; o hash não muda. GIVEN uma rega em curso quando chega `Revoked(A1)`, THEN ela termina com `Interrupted` e a reserva é solta. GIVEN A1 ensinada de novo depois, THEN ela está sem treino (tiles molhados cortados com `UntrainedWasteful`). GIVEN `Revoked(A3)` com 1 item na bolsa, THEN não há candidato `haul` até a bolsa encher.
- **AC-6a (regra 6, o golem nunca vende) [Unitário].** GIVEN qualquer bolsa e uma caixa de envio alcançável, THEN nenhum candidato tem a caixa de envio como alvo. GIVEN o mestre pondo itens na caixa de envio com o golem seguindo, THEN nenhum evento `Demonstrated` é gerado e nenhuma liberação muda. GIVEN um save antigo com permissões de venda gravadas, THEN elas são ignoradas na carga, com 1 aviso no log.
- **AC-6b (regra 6a, A3) [Unitário].** GIVEN um golem com A3 liberada, 2 itens na bolsa (com espaço livre) e 2 baús, THEN há 2 candidatos `haul`. GIVEN o mesmo golem sem A3, THEN 0 candidatos `haul` (`NoTargetInArea`). GIVEN o mestre pondo itens num baú com um golem sem A3 seguindo, THEN sai `Demonstrated(golem, A3, mestre)` e a decisão seguinte tem os candidatos `haul`.
- **AC-6c (regra 6a, caso 13) [Unitário].** GIVEN a bolsa sem espaço livre com 3 tipos de item, culturas maduras e 5 baús alcançáveis com espaço, WHEN uma decisão roda, THEN há exatamente 4 candidatos `haul` (os 4 baús de menor custo), `harvest` de item novo está cortado por `BagFull`, e o estado não é Travada. GIVEN o `haul` executado com `Done` num baú com espaço para tudo, THEN a bolsa fica vazia. GIVEN a bolsa sem espaço livre mas com uma pilha de nabo com espaço, THEN a colheita de nabo é legal e a de abóbora é cortada por `BagFull` (caso 13a).
- **AC-6d (regra 6a, caso 13b) [Unitário].** GIVEN a bolsa cheia e todos os baús cortados por `ChestFull`, THEN o estado é Travada, o `doubt` gravado não é usado como causa, e a causa é exatamente `ChestsFull`. GIVEN nenhum baú, ou só baús inalcançáveis ou excluídos, THEN a causa é `NoChest`. Propriedade: em `mundos-gerados(1..1000)`, todo Travado com a bolsa cheia tem a causa `ChestsFull` ou `NoChest`.
- **AC-6e (regra 6a, consentimento) [Unitário].** GIVEN 5 baús alcançáveis com espaço, nenhum marcado, THEN há 4 candidatos `haul`. GIVEN um deles marcado como baú dos golens, THEN há exatamente 1 candidato `haul`, o marcado. GIVEN o marcado cheio (`ChestFull`) ou inalcançável, THEN voltam os candidatos dos outros baús permitidos. GIVEN um baú excluído, THEN ele nunca é candidato nem corte. GIVEN a geladeira, um baú Junimo e um coletor automático na fazenda, THEN nenhum deles é candidato nem corte. GIVEN um golem executando `haul` para um baú e o mestre exclui esse baú, THEN a ação termina com `Invalidated(TargetGone)` e nada é guardado. GIVEN o primeiro `haul` com `Done` num baú, THEN sai exatamente 1 aviso de primeiro uso na tela do mestre; o segundo `haul` no mesmo baú não gera aviso. GIVEN espaço que se abre num baú, THEN ele decide de novo no mesmo tick (evento de despertar).
- **AC-7a (regra 7, D3) [Unitário].** GIVEN `canteiro-retangular-60` e `max_candidates = 50`, THEN o total é exatamente 50, contém `wait`, as 2 fontes e o baú, contém as 4 cotas de 11 tiles, e o restante são os tiles mais próximos do golem por passos, com desempate pela ordem de leitura.
- **AC-7b (D3) [Unitário].** GIVEN `cotas-disjuntas` (depois da autoverificação do oráculo), THEN os 44 membros de cota estão todos no conjunto e as 2 vagas restantes são os `water` fora das cotas mais próximos do golem. Nenhum membro de cota é removido em nenhum de `mundos-gerados(1..1000)`.
- **AC-7c (regra 7) [Unitário].** GIVEN exatamente 50 candidatos, THEN a poda é chamada e não remove nada; GIVEN 51, THEN ela remove exatamente 1. GIVEN 5 fontes de água, THEN só as 4 de menor custo são candidatas. GIVEN metade dos tiles molhados, THEN nenhum tile molhado ocupa uma vaga de cota. GIVEN `has_last = 0`, THEN o ranking do último tile é pulado e sua cota vai para o preenchimento. Um tile reservado por outro golem não é gerado e não gera motivo de corte.
- **AC-7d (regra 7, reserva atômica; terceira revisão, item 2) [Unitário].** GIVEN dois golens A e B ociosos no mesmo tick, um único tile seco na área e os dois na fila do sistema 17 (A primeiro), THEN A escolhe e reserva o tile na mesma chamada, e a fotografia de B (tirada depois) não gera esse tile: B termina em SemTrabalho ou escolhe outra coisa, nunca o mesmo tile. GIVEN a mesma ordem de chegada e `golemId` de B menor que o de A, com os pedidos no mesmo instante, THEN B decide primeiro (empate pelo `golemId`). GIVEN o registro do 17 recusando a reserva (espião), THEN o resultado é `Invalidated(Reserved)`, nada é executado e uma nova decisão é pedida no mesmo tick. GIVEN a reserva de A solta e o tile reservado por B depois, THEN um segundo "soltar" de A (com a chave de A) não solta a reserva de B. Propriedade: em `mundos-gerados(1..1000)` com 2 a 8 golens decidindo no mesmo tick, nenhum tile é alvo de duas ações em curso ao mesmo tempo.
- **AC-8 (regra 8) [Unitário].** GIVEN um candidato escolhido cujo alvo o jogador colhe durante o caminho, WHEN passam `revalidate_ticks`, THEN a ação é cancelada, o resultado é `Invalidated(TargetGone)` e uma nova decisão começa. GIVEN o mesmo alvo colhido no tick da chegada, THEN o mesmo resultado na chegada. GIVEN outro golem rega o tile alvo, THEN a ação **não** é invalidada. GIVEN 3 invalidações seguidas, THEN o golem fica em Esperando por `wait_ticks`. GIVEN 2 invalidações, um `Done` e 1 invalidação, THEN não há espera forçada.
- **AC-9 (regra 9) [Unitário].** GIVEN o layout v1, THEN o vetor tem 83 posições (32 em uso e 51 reservadas no tier Pedra) e o hash é o mesmo em processos diferentes (valor fixo no teste). Liberar uma posição reservada muda o manifesto e **não** muda o hash; trocar a ordem ou o identificador de uma posição muda o hash. GIVEN um cérebro de `CreateBlank`, THEN todo peso de entrada reservada é 0, e continua 0 depois de 1.000 passos de treino. GIVEN esse cérebro e uma posição recém-liberada com feature diferente de zero, THEN as notas são as mesmas de antes (tolerância 1e−6).
- **AC-10a (regra 10) [Unitário].** GIVEN `canteiro-80-misto`, WHEN `max_candidates` ∈ {16, 50, 200}, THEN as features de rank de todo tile mantido são idênticas bit a bit nas três execuções. GIVEN um tile reservado por outro golem ou cortado por `Unreachable`, THEN os ranks dos outros tiles não mudam.
- **AC-10b (regra 10) [Harness, provisório].** Métrica: fração das decisões em que a escolha com `T = 0` é igual à ação do professor. GIVEN `spike3-professores` (mais perto, ordem de leitura, zigue-zague), 2 dias de demonstração a partir do cérebro em branco, 10 sementes fixas e `TrainerSettings` fixos, WHEN o golem decide em 30 dias simulados, THEN a concordância por professor é pelo menos a referência abaixo menos 5 pontos; e um cérebro treinado no professor X concorda com o professor Y pelo menos 20 pontos a menos que com X. Provisório até o `learning-pipeline.md` existir.
  - **Números do Spike 3** (gravados aqui na terceira revisão, item 9; fonte: `prototypes/golemancy-brain-spike-2026-11-28/SPIKE-NOTE.md` e `results.txt`): **ordem de leitura, do zero, 2 dias: 99%**; ordem de leitura a partir do cérebro inicial: 80% com 1 dia e 99% com 2 (98% em fazendas novas); **zigue-zague, a partir do cérebro inicial: 88% com 2 dias** (77% / 92% / 95% com 0 / 3 / 5 dias); jogador imperfeito (30% fora do estilo), ordem de leitura, 5 dias: 91%. **Mais perto** não tem número do zero, porque o cérebro inicial do Spike 3 já era "mais perto".
  - **A referência:** ordem de leitura = 99%; zigue-zague = 88% (medido a partir do cérebro inicial, que o jogo não tem mais; o primeiro harness mede o zigue-zague do zero e grava aqui; se der menos, vale o medido); mais perto = o primeiro harness mede e grava, antes de o critério bloquear.
- **AC-10c (Player Fantasy, canteiro novo) [Harness, provisório].** GIVEN um cérebro treinado em ordem de leitura no canteiro A (6×10), WHEN ele trabalha no canteiro B (o L de 40 tiles de `canteiros-padrao`, nunca visto), THEN pelo menos 18 das primeiras 20 regas, em cada uma de 10 sementes, regam o tile seco de menor índice na ordem de leitura. Provisório até o `learning-pipeline.md` existir.
- **AC-11 (regra 11) [Unitário].** GIVEN uma decisão com 34 candidatos no tier Pedra, THEN o registro leve não tem features, o completo tem 34×32 valores, e o registro faz ida e volta em JSON exata (formato de float de ida e volta), para as 3 origens, os 4 resultados e cada motivo fechado de `Invalidated` (inclusive `Reserved`) e `Failed`. GIVEN um golem travado por 600 ticks sem mudança, THEN só um registro de travamento é gravado.

### Fórmulas da Seção D

- **AC-12 (D1) [Unitário].** Com `T = 0,35`: `n = 1` → `doubt = 0`; `[5; 5; 0; 0; 0]` → `doubt ≥ 0,99`; `[4,2; 1,1; 0,9; 0,4; −0,3]` → `doubt ≤ 0,01`; `[1,2; 1,1; 1,0; 0,9; 0,8]` → `doubt = 0,92 (±0,01)`; `[3,0; 2,5; 0,5]` → `doubt = 0,39 (±0,01)`; `[2,5; −0,5]` → `doubt ≤ 0,01`. Paridade: `[5; 5; 0]` e `[5; 5; 0; 0]` dão o mesmo `doubt` (±0,01). Com `T = 0`: empate exato entre as duas melhores → 1, senão 0. A saída está sempre em [0, 1].
- **AC-13 (D2) [Unitário].** `[3,0; 2,5; 0,5]` com `T = 0,5` e `min_p = 0` → `p ≈ [0,727; 0,268; 0,005]` (±0,001); com `min_p = 0,05` → `p ≈ [0,731; 0,269; 0]`. 50 candidatos com 49 notas 2 abaixo da melhor e `T = 0,35`: sem corte, `p_max ≈ 0,86`; com `min_p = 0,05`, `p_max = 1`. `T = 0` escolhe a maior nota e não consome sorteio; `T = 5e−5` é tratado como 0 (mesmo resultado, sem sorteio); empate exato entre `wait` e um tile com `T = 0` escolhe o tile, e entre dois tiles escolhe o de menor custo, depois o primeiro gerado. Diferenças de 1.000 e de 10.000 entre notas com `T = 1e−3` (o ramo do softmax, e não o de `T = 0`) não geram estouro nem `NaN`. Com sorteios `u` injetados, a escolha segue a soma acumulada em ordem de geração; com `u` acima da soma arredondada, vale o último com `p > 0`. Em 10.000 sorteios com semente fixa, a frequência de cada candidato fica a ±0,02 de `p`.
- **AC-13b (D2, sementes) [Unitário].** O FNV-1a 64 da cadeia vazia é `0xCBF29CE484222325` e o de `"a"` é `0xAF63DC4C8601EC8C` (vetores públicos do algoritmo). A semente de um (`golemId`, dia, índice) fixo, a primeira saída do xorshift64\* com essa semente e o `u` resultante são iguais aos valores de referência gravados no teste, calculados por uma implementação de referência separada (o que fixa a ordem e a codificação dos bytes, as constantes e o `>> 11`). Uma semente que dá 0 vira `0x9E3779B97F4A7C15`, e o gerador nunca devolve uma sequência só de zeros. Dia 1 da primavera do ano 2 e dia 1 da primavera do ano 1 dão sementes diferentes (o dia é absoluto). **Índice** (terceira revisão, item 6): a primeira decisão do dia grava índice 0 e semeia com 0; depois dela o índice guardado é 1. Uma decisão de imitação ao lado não muda o índice da decisão no dia, e a semente dela usa o rótulo `"imitation"`. **Gerador de passo:** o primeiro passo do Seguir num dia sem nenhuma decisão de ação tem uma semente definida (rótulo `"follow"`, entrada 0, passo 0); sair e reentrar em Seguindo dá uma sequência diferente (entrada 1).
- **AC-14 (D3) [Unitário].** `max_candidates = 50`, 2 fontes e 1 baú, só `water` (60 legais) → `T_tile = 46` e `q = 11`; com 60 `water` e 20 `harvest` legais → `T_water = 35`, `T_harvest = 11` (maior resto, empate para `water`), `q = 8` e `2`, e o conjunto tem exatamente 35 `water` e 11 `harvest`; `max_candidates = 16` com 8 que não são tile → `T_tile = 7` e `q = 1` (8 é o máximo de candidatos que não são tile: 4 fontes e 4 baús). **Piso:** 100 `water` e 1 `harvest` legais (o `harvest` é o tile mais longe do golem), `T_tile = 46` → `T_harvest = 1`, `T_water = 45`, `q_harvest = 0`, e a colheita **está** no conjunto. **Dois pisos:** 100 `water`, 2 `harvest`, `max_candidates = 16` e 8 que não são tile → `T_tile = 7`, `f_harvest = 2`, `T_harvest = 2`, `T_water = 5`, e o total de tile é 7. **Sem tile:** `K = 0` não divide por zero e o conjunto é só o que não é tile mais `wait`. **Depois da máscara:** 40 `water` gerados com 30 cortados por `Unreachable` contam como `N_water = 10`. **Cotas sobreviventes:** com 60 `water` legais, `q = 11`, e os 3 primeiros do ranking por linha reservados por outro golem, THEN a cota por linha leva o 4º ao 14º do ranking (11 candidatos legais), e os ranks gravados dos outros tiles não mudam. Propriedade: em `mundos-gerados(1..1000)`, o total mantido nunca passa de `max_candidates`, cada tipo tem exatamente `T_k` candidatos quando há poda, `4 · q_k ≤ T_k`, `T_k ≥ f_k` e todo tipo de tile com candidato legal tem pelo menos 1 no conjunto.
- **AC-15 (D4) [Unitário].** `rank_norm` com `n = 1` dá 0, com `n = 5` e índice 2 dá 0,5, com `n = 3` e índice 1 dá 0,5, e sem rank dá 1; `steps = 80` com `d_max = 40` dá `dist_norm = 1`, e `steps = 10` dá 0,25; `dy` de um tile 15 acima com `dir_scale = 10` dá −1, e de um tile 4 abaixo dá 0,4; `last_dist` com Manhattan 25 e `dir_scale = 10` dá 1; `water_src_dist` sem nenhuma fonte dá 1; `time_frac` vale 0 às 6:00 (600), 0,5 às 16:00 (1600), 0,525 às 16:30 (1630 → 990 minutos) e 1 às 26:00 (2600); frações com denominador 0 dão 0.
- **AC-15b (D5) [Unitário].** GIVEN `vetor-dourado`, THEN as 83 posições de cada candidato são iguais às do arquivo de referência, inclusive: `is_needed` de `wait` = 0 e de `haul` = 1, ranks de `refill`/`haul`/`wait` = 1, `item_fraction` só em `haul` e em [0, 1], a posição de `deliver` = 0 em todos, `last_dir_*` = 0 com menos de duas ações no dia, e todas as reservadas = 0. GIVEN o mesmo mundo com `has_last = 0`, THEN `last_dist = 1` e `same_row_last = same_col_last = 0` em todo candidato de tile. GIVEN dois tiles secos à mesma distância em passos, THEN o de menor ordem de leitura tem `dist_rank` menor e `is_nearest = 1`. GIVEN o tile de `dist_rank` 0 reservado por outro golem, THEN nenhum candidato do tipo tem `is_nearest = 1`.
- **AC-15c (movido em 2026-12-01).** Agora são os AC-L1 e AC-L2 do `locomotion.md`.

### Casos de borda que poderiam ir quebrados

- **AC-16 (caso 3) [Unitário].** GIVEN uma rede que lança exceção em `Score`, ou devolve `NaN`, `+Inf` ou `−Inf`, WHEN o golem decide, THEN a escolha é `wait`, o resultado é `Failed(BrainError)` e nenhuma exceção escapa do contrato. GIVEN 3 falhas seguidas, THEN o golem entra em Falha com `BrainUnavailable(BrainError)`, nenhuma decisão é pedida antes de `fault_backoff_ticks`, o intervalo dobra a cada nova falha até o teto, e o log recebe exatamente 1 entrada de erro ao entrar em Falha. GIVEN 1 falha (abaixo do limite), THEN o golem fica em **Recuo**: a decisão seguinte é pedida exatamente `wait_ticks` depois, nenhum evento de despertar a adianta, e nenhuma causa vai ao sistema 24 (terceira revisão, item 5). GIVEN 2 falhas e uma decisão bem-sucedida, THEN o contador volta a 0 e uma nova falha não põe o golem em Falha. GIVEN o começo do dia com 2 falhas acumuladas, THEN o contador **não** zera.
- **AC-16b (caso 3a) [Unitário].** GIVEN um `IWorldView` que lança exceção na fotografia, e depois um que lança na consulta de baús, WHEN o golem decide, THEN nenhuma exceção chega ao Kernel (espião do Kernel com 0 exceções), o resultado é `Failed(WorldError)`, e 3 seguidas levam a Falha com `BrainUnavailable(WorldError)`. GIVEN 8 golens e o erro em só um, THEN os outros 7 continuam decidindo. GIVEN o erro durante uma decisão de passo, THEN a ação termina com `Failed(WorldError)` e nada escapa.
- **AC-17 (caso 4) [Unitário].** GIVEN um cérebro com `LayoutHash` diferente do atual, THEN o espião de `Score` tem 0 chamadas, o registro marca `Failed(LayoutMismatch)` e a escolha `wait`, o golem fica em Falha com `BrainUnavailable(LayoutMismatch)`, o executor recebe 0 comandos de ação nos 600 ticks seguintes, e o log recebe no máximo 1 entrada. GIVEN o `BrainState` trocado por um de hash certo, THEN a decisão seguinte pontua normalmente. GIVEN o mesmo hash e outro manifesto, THEN a decisão pontua normalmente. GIVEN o golem em Falha por `LayoutMismatch` e `fault_backoff_ticks` passados várias vezes, THEN nenhuma decisão é pedida até a troca do `BrainState` (terceira revisão, item 5).
- **AC-18 (casos 18 e 19) [Unitário, provisório até o `learning-pipeline.md`].** GIVEN 60 tiles, 50 mantidos e uma ação do jogador num tile podado, WHEN o registro `Demonstration` é montado, THEN o conjunto de treino tem 51 candidatos e o rótulo é o tile do jogador. GIVEN uma ação ilegal, THEN o casador devolve "sem correspondência" e o contador de descartadas sobe 1.
- **AC-19 (caso 25) [Unitário].** GIVEN nenhum trabalho, bolsa vazia e a reserva **não** cheia (então `refill` é legal), WHEN o golem escolhe `wait`, THEN o registro traz `NoWork` e o estado é SemTrabalho. GIVEN o mesmo mundo com a reserva cheia, THEN o mesmo resultado.
- **AC-19b (casos 2, 20, 21, 22) [Unitário].** GIVEN um golem travado por `NoWater`, WHEN a reserva muda, THEN ele decide de novo no mesmo tick; GIVEN 5 eventos em 5 ticks seguidos, THEN ele decide no máximo uma vez a cada `wake_min_ticks`. GIVEN um golem SemTrabalho por `NotDemonstrated`, WHEN chega `Demonstrated`, THEN ele decide no mesmo tick. GIVEN um registro com outro hash, THEN é descartado e o contador sobe; com o mesmo hash e outro manifesto, é aceito. GIVEN uma subida de tier, THEN a camada escondida passa ao tamanho do tier novo, as notas dos candidatos antigos ficam idênticas bit a bit (`==`), a decisão em curso não muda e os tipos novos só aparecem depois da liberação por demonstração (`NotDemonstrated` até lá). GIVEN um golem no começo do dia, THEN `has_last = 0`, `last_dist = 1`, `same_row_last = same_col_last = 0` e `last_dir_* = 0`.
- **AC-19c (pausa) [Unitário].** GIVEN um golem ocioso pausado, THEN nenhuma decisão é produzida; GIVEN o fim da pausa, THEN a decisão pedida usa uma fotografia tirada depois da pausa (o mundo mudado durante a pausa aparece nela). GIVEN um golem andando para um alvo quando a pausa começa, THEN ele não dá passos nem gasta orçamento durante a pausa, a ação **não** vira `Interrupted`, a **reserva do tile continua** com a mesma chave, e ao voltar ele continua o trajeto. GIVEN `wait_ticks = 60` e uma pausa de 100 ticks no meio da espera, THEN a decisão seguinte vem 60 ticks não pausados depois do início da espera. GIVEN dormir, salvar ou o fim do dia com uma ação em curso, THEN ela termina com `Interrupted` e a reserva é solta. GIVEN um save carregado com uma ação em curso gravada, THEN ela vira `Interrupted` na carga e a primeira decisão usa fotografia nova.
- **AC-19e (estados, re-review item 3) [Unitário].** GIVEN um golem em cada um dos estados Ociosa, Travada, SemTrabalho, Esperando, Perdido e Falha da rede de ação, WHEN o Modo Seguir começa, THEN ele vai para Seguindo. GIVEN um golem Em execução, WHEN o Modo Seguir começa, THEN a ação termina com `Interrupted`, a reserva é solta e ele vai para Seguindo. GIVEN um golem com a rede de passo em Falha, THEN o Modo Seguir é recusado e ele não anda. GIVEN 3 falhas seguidas só na rede de passo, THEN `BrainUnavailable` tem `rede = passo` e o contador da rede de ação continua 0. GIVEN uma ação que termina por cada um de `Done`, `Invalidated`, `Interrupted`, `Failed(Lost)`, `Failed(BrainError)` e `Failed(WorldError)`, THEN a reserva do tile foi solta exatamente uma vez, e soltar de novo não muda nada (nem a reserva que outro golem pegou depois). GIVEN um golem Perdido que sai por `lost_wait_ticks`, THEN a sequência de `Lost` está em 0.
- **AC-19d (guardar) [Unitário].** GIVEN 3 pilhas de nabo e 1 de abóbora na bolsa e um baú com espaço, THEN há 1 candidato `haul` para esse baú, e o resultado `Done` deixa a bolsa vazia e as 4 pilhas no baú.

### Decisões de passo (regra 12)

- **AC-25 (regra 12) [Unitário].** GIVEN um golem num tile com o vizinho norte intransitável, THEN os candidatos de passo são leste, sul, oeste e ficar parado, e o norte está cortado com `Blocked`; ficar parado nunca é cortado. GIVEN `step_temperature = 0`, THEN a escolha é a maior nota, sem consumir sorteio, e o empate segue "ficar parado perde, depois N, L, S, O". GIVEN um trajeto de 30 passos entre duas decisões de ação, THEN o índice da decisão no dia avança 1 (só pela ação) e não 31. GIVEN 8 golens andando no mesmo tick com `max_decisions_per_tick = 2`, THEN os 8 decidem o passo nesse tick. GIVEN a feature "direção ao alvo", THEN ela é igual ao vetor geométrico até o ponto de ação normalizado (D4), e um espião confirma que as features de passo nunca leem o resultado da busca global.
- **AC-25b (movido em 2026-12-01).** Agora é o AC-L3 do `locomotion.md`.
- **AC-25c (invariante da regra 7) [Unitário].** GIVEN `mundos-gerados(1..1000)`, THEN para todo candidato que a busca marca como alcançável existe uma sequência de passos permitidos pela máscara de passo (`Blocked`) do golem até o ponto de ação, e para todo candidato `Unreachable` não existe nenhuma. A existência da sequência é decidida por um **oráculo independente**: uma inundação feita só no teste, que pergunta à máscara de passo, vizinho por vizinho, quais movimentos são legais, e nunca chama a busca da regra 7 nem reaproveita o código dela. (Testa que a busca e a máscara de passo concordam; não testa a habilidade da rede.)
- **AC-25d (multiplayer) [Unitário].** GIVEN uma mudança de estado de um golem, THEN a mensagem aos clientes tem id, estado, motivo principal, `doubt`, tipo da ação, alvo e `untrained`, e nenhum campo de posição ou passo. GIVEN um jogador que se conecta com 3 golens na fazenda, THEN ele recebe os 3 resumos de uma vez.
- **AC-25e (regra 11a, imitação ao lado) [Unitário].** GIVEN um golem Seguindo com A1 liberada e a pessoa seguida regando um tile, THEN o 17 pede uma decisão com a dica `ImitationBeside(water)`, os candidatos são só `water` e `wait`, o registro tem a origem `ImitationBeside` e o id da ação observada, o **índice da imitação no dia** avança 1 e o índice da decisão no dia **não** muda. GIVEN a escolha executada com `Done` e o Modo Seguir ainda ativo, THEN o golem volta a Seguindo. GIVEN um golem em branco e a primeira rega da pessoa, THEN no mesmo tick sai `Demonstrated(A1)` e **depois** o pedido de imitação, com candidatos `water`. GIVEN uma segunda rega enquanto a imitação executa, THEN não há segundo pedido de imitação, e a rega vira um registro `Demonstration`. GIVEN a rede escolhendo `wait` na imitação, THEN o golem continua seguindo, sem estado novo. GIVEN uma imitação com só `wait` legal (todos os `water` cortados por `NoWater`), THEN o estado continua Seguindo, sem Travada e sem causa para o sistema 24 (terceira revisão, item 5). GIVEN 3 imitações seguidas que terminam em `Invalidated` e 3 em `Failed(Lost)`, THEN a sequência de invalidações e a de `Lost` continuam em 0. GIVEN 20 regas da pessoa durante o Seguir, THEN o índice da decisão no dia ao sair do Seguir é o mesmo que com 0 regas.
- **AC-25f (multiplayer, re-review item 10) [Unitário].** GIVEN o mesmo evento de um farmhand chegando duas vezes (mesmo id), THEN só o primeiro conta. GIVEN um evento que chega 121 ticks depois de acontecer (com `observation_max_age_ticks = 120`), ou depois de o golem sair de Seguindo, THEN é descartado e contado. GIVEN um evento "reguei o tile X" com o tile X seco no anfitrião, THEN é descartado. GIVEN um farmhand que colhe o alvo do golem 5 vezes seguidas, THEN o golem invalida 5 vezes e **não** entra em Esperando. GIVEN o anfitrião num menu durante uma sessão multiplayer, THEN os golens continuam decidindo e andando. GIVEN o primeiro `haul` num baú de um golem que um farmhand ensinou, THEN o aviso de primeiro uso sai na tela do anfitrião. **Terceira revisão, item 8:** GIVEN um evento com o tick do farmhand adiantado em 10.000 ticks, mas recebido enquanto o golem segue esse farmhand, THEN ele é aceito (a idade é medida pelo recebimento no anfitrião). GIVEN um evento recebido 100 ticks depois de o golem sair de Seguindo, THEN é aceito; 121 ticks depois, descartado. GIVEN um evento recebido enquanto o golem segue **outro** jogador, THEN descartado. GIVEN "reguei o tile X" com o tile X já molhado antes da janela (nenhuma mudança de seco a molhado no diário do anfitrião), THEN descartado. GIVEN dois eventos "reguei o tile X" e uma só mudança no diário, THEN só o primeiro é aceito.

### Entre sistemas e de jogo

- **AC-20a (com 4, 5, 9 e 17) [Integração, provisório].** GIVEN o adaptador real num teste de fazenda com 10 culturas secas, um lago, uma caixa de envio e um baú, e o `golem-demonstrado`, WHEN um golem decide e executa 20 vezes seguidas, THEN 0 das 20 ações escolhidas falha a revalidação, toda ação passa na máscara na hora de agir, nenhuma ação tem a caixa de envio como alvo, e o log do SMAPI tem 0 erros.
- **AC-20b (custo) [Benchmark].** Build Release, JIT aquecido com 100 decisões, 1.000 medidas na máquina de referência registrada no relatório. GIVEN um mundo simulado que produz exatamente 50 candidatos (46 de tile, 3 que não são tile e `wait`) e semente fixa, THEN: (1) a média **só do contrato sobre a fotografia simulada** é ≤ 0,2 ms com a rede de Pedra (16 neurônios); (2) a mesma medida com a rede de Irídio (64 neurônios) é relatada; (3) o p99 **com a fotografia do adaptador real** é ≤ 1 ms, medido separado; (4) as alocações por decisão são relatadas (meta: 0 alocações no caminho quente depois do aquecimento). A decisão de passo é medida à parte (meta ≤ 20 µs). Um cenário de estresse (400 culturas, 4 fontes, 4 baús) também é medido e relatado. GIVEN 8 golens acordando no mesmo tick, THEN no máximo `max_decisions_per_tick` decidem ações nesse tick.
- **AC-21 (com 2 e 6) [Harness].** GIVEN uma fotografia de mundo fixa, um `BrainState` treinado e um golem no índice de decisão 0, WHEN 100 decisões de ação seguidas são feitas, o `BrainState` e o índice passam pelo caminho real de salvar e carregar, e as mesmas 100 decisões são refeitas do índice 0, THEN as duas sequências de (tipo, alvo) são idênticas e todas as notas batem com tolerância 1e−6. GIVEN as mesmas 100 decisões com trajetos de comprimentos diferentes entre elas, THEN a sequência de (tipo, alvo) é a mesma (os passos não mexem no sorteio da ação).
- **AC-22a (Pilar 1) [Harness, provisório].** GIVEN um canteiro de 60 tiles secos e um cérebro treinado com 2 dias de demonstração em ordem de leitura, WHEN 10 sementes rodam 1 dia cada, THEN em cada execução pelo menos 18 das primeiras 20 regas escolhem o tile seco de menor índice na ordem de leitura, e a média entre as sementes é ≥ 18,5. Provisório até o `learning-pipeline.md` existir.
- **AC-22b (Pilar 1) [Playtest].** Pelo menos 5 jogadores ensinam um estilo por 2 dias e assistem a 1 dia de trabalho autônomo. Afirmação: "O golem trabalha do jeito que eu ensinei", escala de 1 a 5. Passa se pelo menos 4 dos 5 dão nota ≥ 4 e se um golem de controle, ensinado num estilo diferente, recebe em média pelo menos 1 ponto a menos. O protocolo e as respostas ficam em `production/qa/evidence/`, com a assinatura do diretor criativo.
- **AC-23 (regra 5, decisão Q4 de 2026-11-28; revisto em 2026-12-01) [Harness, provisório].** GIVEN um golem que começou em branco, viu **1 dia** de demonstração de um professor que nunca rega tile molhado (protocolo do Spike 3) e passou **1 noite de treino**, a temperatura padrão e `canteiros-padrao`, WHEN cada canteiro roda 1 dia com 10 sementes, THEN menos de 2% das decisões contadas escolhem um tile molhado. **Denominador:** as decisões em que o escolhido é `water` **e** o conjunto tinha pelo menos um `water` seco e pelo menos um molhado (havia escolha); **numerador:** as dessas em que o escolhido é um tile molhado. Decisões sem tile molhado no conjunto, ou sem tile seco, não entram na conta. Provisório até o `learning-pipeline.md` existir.
- **AC-23b (movido em 2026-12-01).** Agora é o AC-L4 do `locomotion.md`.
- **AC-23c (regra 13) [Unitário].** GIVEN uma rede de ação treinada de 16 neurônios e 100 decisões fixas, WHEN ela cresce para 24 neurônios, THEN as 100 notas ficam idênticas bit a bit (`==`, a garantia do ADR-0002), os pesos e o estado do otimizador antigos são os mesmos, o hash do layout não muda, os pesos de saída dos neurônios novos são 0, os pesos de entrada deles são **0 em toda coluna reservada** e **diferentes de zero** nas colunas em uso, e a mesma melhoria no mesmo golem dá os mesmos pesos (gerador semeado). Depois de 100 passos de treino, os pesos de saída dos neurônios novos deixam de ser todos zero, e os de entrada das colunas reservadas continuam 0. GIVEN uma posição reservada liberada depois do crescimento, THEN as notas não mudam (1e−6).
- **AC-23d (movido em 2026-12-01).** Agora é o AC-L5 (com o oráculo do mapa inteiro e o piso de chegada pedidos pela condição C1′) do `locomotion.md`.
- **AC-23e (movido em 2026-12-01).** Agora é o AC-L6 do `locomotion.md`.
- **AC-23f (movido em 2026-12-01).** Agora é o AC-L7 do `locomotion.md`.
- **AC-24 (Tuning Knobs) [Unitário].** GIVEN um `decision.json` com `temperature = 5`, `min_p = −1` e `max_candidates = 4`, WHEN ele é carregado, THEN os valores ficam presos a 2, 0 e 16, e o log recebe um aviso por botão, uma vez.

### Lacunas e linhas difíceis de testar

- **Provisórios por falta do treinador** (`learning-pipeline.md`): AC-10b, AC-10c, AC-18, AC-22a e AC-23. Os critérios do andar (antigos AC-15c, AC-23b, AC-23d, AC-23e, AC-23f e AC-25b) estão agora no `locomotion.md`. **Por falta de sistemas sem GDD** (5, 6, 9, 17): AC-20a e AC-21. A prova de jogo do Pilar 1 é o AC-22b.
- **AC-20b** é benchmark, e não teste de CI (asserções de tempo violam a regra de determinismo). Se ele deve bloquear em p99 é decisão do produtor e do technical-director.
- **Os casos 9 e 23** (preferir `wait` a encher sem trabalho; laços sem ganho) são comportamento aprendido e ficam como pergunta de playtest. A parte de máscara do caso 9 (`refill` continua legal) está no AC-19.
- **As telas** (marcar e excluir baús, o aviso de primeiro uso, texto dos motivos, o "me perdi") são dos sistemas 22, 24 e 25 e precisam de captura de tela retida nas histórias deles; este documento só testa os dados que elas recebem (AC-3, AC-6d, AC-6e, AC-16, AC-17, AC-25b, AC-25f).

## Open Questions

Como o projeto é um hobby sem prazo, a data de cada pergunta é um **marco**, e não uma data de calendário.

| # | Pergunta | Dono | Resolver antes de |
|---|---|---|---|
| 1 | ~~Criação da rede com máscara de entradas reservadas.~~ **Resolvida na revisão de 2026-11-28:** não é preciso operação nova; o harness zera os pesos. Fica a **emenda do ADR-0002**: hash de `posição:identificador` com o estado num manifesto, e nenhum decaimento ou regularização em pesos de entradas reservadas. | technical-director | aceitar o ADR-0002 |
| 2 | Calibrar `temperature`, `min_p`, o limiar do emote e `hesitate_max` (sistema 22) **juntos**, com uma meta de comportamento: um golem treinado sai da sua escolha mais provável em 5% a 10% das decisões. | game-designer, ai-programmer | o primeiro jogável |
| 3 | ~~Permissão por qualidade ou compartilhada?~~ **Obsoleta (2026-12-01): o golem nunca vende, não há permissões.** Antes, resolvida (Q2): por jogador mestre, qualquer qualidade, compartilhada entre os golens dele. Permissão por qualidade fica para depois do MVP. | Christian (game-designer) | — |
| 4 | Vida ociosa: o enfeite (vagar, sentar, conversar) entra no sistema 22; os hobbies com efeito (limpar, pegar itens, pescar) viram atividades ensinadas, com "tempo livre" ligável, no Vertical Slice. Incluir uma histerese para o golem sem trabalho não fazer viagens aleatórias para encher. | game-designer, art-director | `golem-feedback.md` |
| 5 | Forma exata do `ISaveParticipant`, do armazenamento do estado dos baús por mestre, do número de treinos por atividade e do índice da decisão no dia. | lead-programmer | `golem-entity.md` |
| 6 | Assinatura exata do **casador** de ações do jogador (resultado "casou", "ilegal" ou "podado"). | ai-programmer | `learning-pipeline.md` |
| 7 | O registro de **tiles reservados** (qual sistema guarda, como o `IWorldView` o consulta, e como evitar dois golens se invalidando em ciclo). | gameplay-programmer | `farm-tasks.md` |
| 8 | ~~Corrigir a linha do sistema 4 no índice (o adaptador depende de 5 e 9).~~ **Resolvida em 2026-11-28.** | Claude | — |
| 9 | Medir a **taxa de ações do jogador podadas** (resultado "podado" do casador). Uma taxa alta indica estilos (espiral, diagonais) que a poda apaga, e pede novos rankings ou mais `max_candidates`. | ai-programmer | o primeiro jogável |
| 10 | Coordenadas absolutas normalizadas (relativas à área) nas posições de extensão, para suavizar os ranks que mudam quando tiles são regados. | ai-programmer, systems-designer | o primeiro jogável |
| 11 | ~~Proteção contra **ensino acidental** de venda.~~ **Obsoleta (2026-12-01): o golem nunca vende.** Antes, resolvida na revisão de 2026-12-01: aviso visível ao mestre (com quem mostrou) e revogação no menu; uma observação continua bastando (regra 6). Fica para o 12 o formato do aviso. | game-designer | `follow-and-capture.md` |
| 12 | **Prioridade por cultura** (valor, maturação, tipo) nas posições de extensão 77–82, depois do MVP, sem quebrar saves. | game-designer | Vertical Slice |
| 13 | A assinatura de `Policy` no ADR-0002 (`IReadOnlyList<float[]>`) força uma alocação por candidato; avaliar um buffer plano reutilizado. | technical-director | aceitar o ADR-0002 |
| 14 | ~~Emenda 2 do ADR-0002.~~ **Escrita em 2026-12-01** (ADR ainda Proposed): `GrowHidden` com saída zero, neurônios novos no fim e relógio do Adam por parâmetro (`ParamClockStart`, que também cobre posições liberadas); tamanho fora do hash; dois `BrainState` por golem; rede de ação criada em branco no jogo (`BrainFactory.CreateBlank`), só a de passo vem de arquivo de fábrica. TD-ADR: CONCERNS, as 4 correções aplicadas. | technical-director | aceitar o ADR-0002 |
| 15 | Calibrar os tamanhos da camada escondida por tier (16/24/32/48/64 são proposta) e ver se crescer muda o ritmo de aprendizado de um jeito que o jogador perceba. | ai-programmer, systems-designer | GDD de Tiers (27) |
| 16 | Uma observação basta para liberar uma atividade (regra 5a), ou um gesto acidental (regar um tile sem querer com o golem seguindo) libera cedo demais? Mesma família da pergunta 11. | game-designer | `follow-and-capture.md` |
| 17 | ~~Como o jogador sinaliza se quer ser seguido.~~ **Movida para o `locomotion.md` (Open Question L1)** em 2026-12-01. | — | — |
| 18 | ~~O diretor criativo revisa a **exceção ao Pilar 1** do guardar no baú.~~ **Resolvida na re-review de 2026-12-01:** a exceção fica, escrita como recurso roteirizado, com o consentimento da condição C4 (baú dos golens preferido, excluir baú, aviso de primeiro uso; regra 6a). | creative-director | — |
| 19 | Como o adaptador detecta baús ligados a máquinas (mod Automate) e outros baús que o golem não deve usar; até lá, a regra 6a os exclui quando conseguir detectá-los. | lead-programmer | o adaptador do `IWorldView` |
| 20 | ~~Calibrar o orçamento do trajeto e `Lost`.~~ **Movida para o `locomotion.md` (Open Question L2)** em 2026-12-01. | — | — |
| 21 | Acrescentar ao registro de entidades os tamanhos da camada escondida por tier, os raios de visão, `min_p` e `step_temperature` (a revisão não os acrescentou; pedir ao usuário antes). | Claude | a próxima vez que o registro for editado |
| 22 | **Configuração do anfitrião "outros jogadores podem ensinar meus golens"** (recomendação da re-review). Decisão do usuário; hoje vale a Q3 (qualquer jogador ensina, com crédito ao mestre). Como o golem nunca vende, o risco ficou menor. | Christian (game-designer) | `follow-and-capture.md` |
| 23 | Conferir no código do jogo quando o relógio para (jogo solo com menu, conversa, evento; multiplayer; tela dividida), porque a pausa dos golens segue o relógio do anfitrião (States and Transitions). | lead-programmer | implementar o sistema 17 |
| 24 | ~~Mover a rede de passo, D6 e as regras de `Lost` para o `locomotion.md`.~~ **Resolvida em 2026-12-01** (terceira revisão, recomendação do diretor criativo): `design/gdd/locomotion.md` foi escrito com L1 a L10, L-F1 e AC-L1 a AC-L9; aqui ficou só o pipeline de passo (regra 12). | Claude | — |
| 25 | **Perguntar antes do primeiro depósito num baú não marcado** (recomendação da terceira revisão; meio-termo do diretor criativo para a decisão Q4): hoje o golem guarda em qualquer baú permitido e avisa depois. Decisão do usuário. | Christian (game-designer) | `follow-and-capture.md` |
