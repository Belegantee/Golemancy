# Quick Spec: Atividades do golem e capacidades por tier

> **Status**: Approved (tiers aprovados pelo usuário em 2026-11-27; itens "Em aberto" seguem abertos)
> **Created**: 2026-11-27
> **Origem**: passo 2b da ordem de design (`design/gdd/systems-index.md`), nota CD C7
> **Alimenta**: `brain-decision-contract.md` (tipos de ação e layout de features reservado), `golem-tiers.md` (VS), `golem-economy.md` (VS)
> **Risco por atividade**: ver `action-risk-and-stamp.md` (escala de 0 a 5, carimbo e modo livre, 2026-12-04)

## Princípio (decisão do usuário, 2026-11-27)

**O golem faz praticamente tudo o que o jogador faz, exceto combate.** Ele é todas as ferramentas no nível do seu tier (corpo-ferramenta) e aprende cada atividade seguindo o jogador. O ritmo vem de dois freios: **o tier libera a capacidade de aprender uma atividade** (nunca a habilidade pronta) e **os núcleos raros limitam quantos golens existem**.

## Atividades

| # | Atividade | Como o golem faz (primitiva honesta) | Decisões aprendidas | Equivalente vanilla a não tornar obsoleto cedo | Marco de construção |
|---|---|---|---|---|---|
| A1 | Regar | Despeja a água da reserva; enche numa fonte | Qual tile, ordem, quando ir encher | Aspersores | MVP |
| A2 | Colher | Colhe culturas maduras para o inventário | Qual cultura, ordem, quando parar (bolsa) | Cabanas de Junimo | MVP |
| A3 | Guardar no baú | Põe o que colheu num baú (**nunca** na caixa de envio: o golem nunca vende, decisão do usuário de 2026-12-01) | Qual baú, quando ir | — | MVP |
| A4 | Limpar ervas, galhos e pedrinhas (lazer) | Arranca ou quebra detritos pequenos; galho dá madeira, pedrinha dá pedra | **Nenhuma: é lazer, não aprendido** (decisão de 2026-12-04; ver a nota de lazer acima); ignora a área | — | MVP |
| A5 | Arar | Cava até a terra ficar arada | Quais tiles, padrão do canteiro | — | Vertical Slice |
| A6 | Plantar | Planta sementes do inventário | O que plantar, onde, espaçamento | — | Vertical Slice |
| A7 | Forragear | Coleta itens silvestres que surgem | Quais pegar, rota | — | Vertical Slice |
| A8 | Transportar | Leva itens entre baús e locais | Origem, destino, o que levar | Mods como Automate (referência de público, não vanilla) | Vertical Slice |
| A9 | Quebrar pedras e obstáculos | Bate até quebrar; dureza máxima pelo tier | Quais, ordem, quando desistir | — | Alpha |
| A10 | Árvores | Planta mudas e derruba árvores numa área de pomar | Onde plantar, quais derrubar e quando | — | Alpha |
| A11 | Cuidar de animais | Alimenta, coleta produtos, cuida (detalhes a conferir no vanilla) | Ordem, prioridade, horário | Auto-alimentador, coletor automático | Alpha |
| A12 | Máquinas | Coleta produtos e reabastece máquinas | Qual máquina, com que insumo, quando | — (o mod Automate é a comparação do público) | Alpha |
| A13 | Pescar | Pesca simulada num trecho de água | Onde, quanto tempo, o que guardar | Covos (crab pot) | Alpha |
| A14 | Minerar seguindo você | Na mina, quebra pedras e carrega; sem combate, se esconde atrás de você | O que quebrar, o que guardar | — | Alpha |
| A15 | Expedições à mina | Vai sozinho; resultado simulado fora da tela, função do que aprendeu em A14 | Quando ir, quando voltar | — | Alpha |
| — | Combate | **Excluído** (antipilar) | — | — | Nunca |

> **A conferir antes dos GDDs:** os detalhes do vanilla para cada atividade (o que cada ferramenta consegue quebrar em cada nível, o que um animal precisa por dia, como funciona o abastecimento de máquinas). Consultar a wiki ou o código descompilado, nunca de memória.

## Tiers (aprovados): cada tier libera uma família nova

| Tier | Família liberada | Atividades | Por que aqui |
|---|---|---|---|
| **Pedra** (início; construído pela Robin com ingrediente raro obtível cedo) | **Lavoura básica** | A1 regar, A2 colher, A3 guardar no baú, A4 limpar ervas e galhos | Dá para brincar cedo. Lento e de reserva pequena, não compete com os aspersores. |
| **Cobre** | **Cultivo e coleta** | A5 arar, A6 plantar, A7 forragear, A8 transportar | Fecha o ciclo da lavoura (arar → plantar → regar → colher) e abre a logística. |
| **Ferro** | **Força** | A9 quebrar pedras e obstáculos médios, A10 árvores, A14 minerar seguindo você | O primeiro tier "de força": bate em coisas duras. Combina com a silhueta segmentada. |
| **Ouro** | **Cuidado e paciência** | A11 cuidar de animais, A12 máquinas, A13 pescar | Atividades delicadas e de rotina. Combina com o golem liso e refinado. |
| **Irídio** | **Autonomia** | A15 expedições à mina, obstáculos mais duros | O único que vai sozinho para longe. Fecha a progressão. |

> **A3 no MVP (2026-12-01):** guardar no baú usa o tipo `haul`, com uma fonte restrita ao guardar o que está na bolsa. Depois de ver o mestre guardar algo num baú, o golem aprende **qual baú e quando**. Antes disso, só guarda **com a bolsa cheia**, num baú qualquer, para não ficar parado (decisão Q4, `brain-decision-contract.md` regra 6a). O A8 completo (transportar entre baús e organizar por categoria) continua no Cobre.
>
> **O golem nunca vende (usuário, 2026-12-01):** o tipo `deliver` fica reservado no layout e **nunca é liberado**; não existe atividade de venda em nenhum tier.
>
> **Água nas mãos (decisão do usuário, 2026-12-04, vista no protótipo jogável):** o golem de pedra carrega água **nas mãos em concha**. Tudo o que precisa das mãos (colher, sentar para descansar, pegar algo) faz ele **derrubar a água** antes, com a animação de esvaziar as mãos; o dia também começa com as mãos vazias. Golens de tiers mais altos vão **carregar um baldinho** ou algo parecido para regar, e aí a água não se perde ao usar as mãos. O tier em que o balde chega e a capacidade dele ficam para o GDD de tiers (sistema 27); o balde precisa de arte própria nas animações desses tiers.
>
> **Lazer (decisão do usuário, 2026-12-04, vista no protótipo jogável):** atividades de lazer **não são aprendidas** e **não respeitam a área**. Depois de terminar todos os afazeres dentro da área definida, o golem "vê" algo por perto (dentro ou fora da área) e resolve fazer, por conta própria. A primeira é **limpar ervas e galhos (A4)**, que deixa de ser uma atividade ensinada e vira lazer. Ao limpar, o golem pega o recurso dos **galhos** (madeira), que vai para a bolsa e depois para o baú; o **mato** não dá nada. O lazer do golem de pedra também quebra as **pedrinhas comuns** (as que a picareta mais básica do jogo quebra), que dão **pedra**; pedras grandes e veios de minério ficam de fora, e o A9 (Ferro) continua sendo o de obstáculos médios e duros. Ao quebrar, ele toca o **som do próprio jogo** (mato, galho, pedra). **Carga do golem de pedra (decisão do usuário, 2026-12-04):** no máximo **10 itens** no total (e não pilhas): ele carrega tudo nas mãos e nos braços. A carga cresce nos tiers seguintes (tabela "O que escala por tier"). **O que ele junta no lazer, ele mesmo guarda:** quando o lazer acaba, ele leva a madeira e a pedra para o baú mais perto, sem precisar ter aprendido a guardar (guardar a **colheita** continua sendo aprendido). Vale para **tudo que for lazer** daqui para frente. É uma exceção consciente ao Pilar 1 ("toda habilidade nasce de algo que você mostrou"): o trabalho é ensinado; o lazer é do golem. Substitui, para o A4, o "Decisões aprendidas: quais, em que ordem, dentro da área" da tabela, e a ideia do `game-concept.md` de hobbies com efeito virarem atividades ensinadas.

**Teste do Pilar 3 ("capacidade nova, não só velocidade"):** cada tier abre uma família de atividades que o anterior **não pode aprender**. Nenhum tier é só um bônus numérico. Se algum ficar fraco na prática, fundir tiers (quatro fortes valem mais que cinco fracos).

**Regra do upgrade:** subir de tier mantém o que o golem já aprendeu. As atividades novas começam sem treino: é preciso ensinar.

## O que escala por tier (além da família)

Valores numéricos ficam para o GDD de tiers, partindo dos números das ferramentas vanilla consultados na fonte.

| Dimensão | Pedra → Irídio | Observação |
|---|---|---|
| Velocidade de andar e de golpe | lento → rápido | A pedra é lenta de propósito |
| Reserva de água | pequena → grande | Espelha os níveis do regador vanilla |
| Carga (inventário) | pequena → grande | — |
| Força (dureza máxima do obstáculo) | detritos → obstáculos mais duros | Espelha as ferramentas vanilla por nível |
| Tamanho máximo da área | pequena → grande | Proposta |
| Papéis por golem | 1 → vários | **Proposta, a decidir:** um golem de pedra aprende um papel (ex.: lavoura); tiers altos combinam papéis |

## Progressão: cada tier faz melhor tudo o que o anterior fazia (decisões do usuário, 2026-12-08)

**Regra:** um tier novo nunca é pior que o anterior em nada que o anterior já fazia. Além da família nova (tabela acima), ele melhora as atividades antigas e o andar. O pilar "Tiers que importam" continua valendo: a melhoria vem como **capacidade** (área nova, memória nova), e não só como número maior.

### Eficiência nas atividades: igual às ferramentas do jogo

O golem é a ferramenta no nível do tier (corpo-ferramenta), então a área de cada golpe segue os níveis das ferramentas vanilla:

| Tier | Regar (por golpe) | Colher | Água e bolsa |
|---|---|---|---|
| Pedra | 1 tile | 1 planta | 8 regas, 10 itens (protótipo) |
| Cobre | fileira de 3 | 1 planta | maior |
| Ferro | fileira de 5 | 1 planta | maior |
| Ouro | quadrado 3×3 | um pouco mais (foice de ouro) | maior |
| Irídio | 3×6 (18 tiles) | um pouco mais ainda (foice de irídio) | a maior |

- **Conferido no código do jogo (Stardew 1.6.15, 2026-12-08):**
  - **Regar:** `Tool.tilesAffected` soma 1 à força da carga; força 1 = 1 tile, 2 = fileira de 3, 3 = fileira de 5, 4 = 3×3, 5 = 3×6 (18 tiles), 6 = 5×5 (só com o encantamento Alcance). A carga máxima é o nível do regador (básico 0 a irídio 4), então básico = 1 tile, cobre = 3, aço = 5, ouro = 3×3, irídio = 3×6. A mesma área vale para a enxada (arar, Vertical Slice).
  - **Capacidade do regador:** 40, 55, 70, 85 e 100 (`WateringCan.OnUpgradeLevelChanged`). A água do golem (8 no Pedra) é escolha nossa e não segue esses números.
  - **Colher (foice):** só há três foices, comum (`47`), de ouro (`53`) e de irídio (`66`). Em `Data/Weapons`, `AreaOfEffect` vale 0, 2 e 3; o jogo usa esse número para **alargar em pixels** o retângulo do golpe (`Rectangle.Inflate`) e pega os tiles que a borda toca. Então a foice de ouro e a de irídio pegam algumas plantas a mais em volta, não uma área grande. Cobre e Ferro ficam com a foice comum. Quantas plantas a mais exatamente: medir no jogo quando o tier chegar.
- **Aberto:** a área maior só vale depois de o golem te ver regar com o regador carregado, ou já vem com o tier? (Decisão do usuário de 2026-12-08: segue as ferramentas; a forma de liberar fica para o GDD de tiers.)

### Andar: memória e visão crescem juntas

A regra de ouro (pilar, decisão do usuário 2026-12-08): **a rede de passo escolhe todo passo**, em todo tier. O tier nunca dá passos no lugar dela; ele muda o que ela enxerga, o que o golem lembra e **para onde ela mira**. A rede é a mesma em todos os tiers (a de fábrica, visão 2). Regras abaixo validadas no simulador `prototypes/golemancy-progressao-tiers-2026-12-08/` (ver o README de lá para os números).

| Tier | Visão (tiles) | O que ele lembra | Estranha um portão novo depois de vê-lo em | O que o jogador vê |
|---|---|---|---|---|
| **Pedra** | 2 | Só as **trilhas que você mostrou**. Quando se perde, tenta de novo 2 vezes, **tateando a cerca só um pouquinho** (12 passos por vez; decisão do usuário 2026-12-08, testado no jogo: achou sozinho um portão a 1 casa); se não achar, **para e pede ajuda** (balão confuso, aviso na tela, diálogo "está perdido e precisa de ajuda"). Você escolhe "Me siga" e anda na frente; a lição termina quando **você pisa no quadrado** que ele queria, com ele a até 3 casas. Ele guarda o caminho inteiro (não só o portão) e, a partir daí, vai por ele. Diferente do Cobre, **não guarda** como trilha o que achou tateando. | 6 dias | Dia 1 empaca e pede; dia 2 faz o trabalho todo. Dá para ver que aprendeu. |
| **Cobre** | 3 | Também **tateia a cerca sozinho** depois de se perder uma vez (anda reto até a cerca e a segue com a mão direita até ficar mais perto e com o caminho livre) e guarda como trilha o caminho que achou. | 4 dias | Resolve cercas novas sem ajuda, devagar. |
| **Ferro** | 4 | Lembra o chão que viu e **guarda todo caminho longo que deu certo**; planeja pelo que lembra. Continua acreditando num portão que conhece mesmo vendo-o fechado (perde uma viagem e então tateia). | 3 dias | Ida e volta limpas. |
| **Ouro** | 6 | Como o Ferro, e **percebe portão fechado**: larga na hora as trilhas que passavam por ele. | 2 dias | Se adapta a mudanças sem perder viagem. |
| **Irídio** | 8 | Como o Ouro, e **arrisca atalhos**: troca a trilha por um caminho bem mais curto pelo que já viu, e planeja pelo que ainda não viu. | 1 dia (o primeiro dia em que vê) | Anda pela fazenda como você. |

**Ordem para escolher a mira** (a primeira que vale ganha; o tier só libera os itens que tem):
1. **Portão estranho:** está na trilha de sempre e vê uma passagem aberta fora dela, para o lado do destino. Cada **dia** em que a vê conta uma vez; com dias suficientes (coluna acima), ele experimenta. Se der certo, o caminho novo vira a trilha principal; se se perder, zera a conta.
2. **Trilha lembrada:** a mais nova que começa e termina a até 12 casas **andando** de onde ele está e do destino. Mira 2 casas adiante nela; se saiu dela, primeiro volta.
3. **Tatear a cerca:** depois de se perder uma vez, ou quando o plano não acha nada. Do Cobre em diante, sem limite e guardando o caminho achado; no Pedra, só um pouquinho (12 passos por tentativa, 2 tentativas) e sem guardar, antes de pedir ajuda.
4. **Plano pelo que lembra** (Ferro em diante).
5. **Alvo direto:** se não vê o alvo, mira a borda da visão mais perto dele.

**Regras que o ensaio mostrou serem necessárias (valem para o mod):**
- **O orçamento do trajeto conta o caminho que ele pretende fazer.** Se o jogador abre um atalho, o menor caminho encolhe; quem ainda segue a trilha de sempre não pode ser dado como perdido por isso. (Sem isso, abrir um atalho fazia o Pedra se perder mais.) Afeta `locomotion.md`, L-F1.
- **Andar pela trilha é progresso** para o detector de preso, mesmo quando ela se afasta do destino (contornar um U).
- **Trilha falhou, desconfia das irmãs:** quando ele se perde seguindo uma trilha, todas as trilhas que passam pelos mesmos portões perdem confiança. Duas falhas e ele deixa de usar a trilha.
- "Perto da trilha" é **andando**, não em linha reta: a trilha que contorna o lado de fora de uma cerca está a 4 casas em linha reta e a 30 andando.

- Motivo da escolha: o ensaio do PR 17 mostrou que só enxergar mais longe não resolve o L longo (`prototypes/golemancy-navegacao-exploracao-2026-12-06/`).
- Os raios de visão repetem a tabela de `locomotion.md` (2, 3, 4, 6, 8).
- **Aberto:** o portão novo é notado pelo Cobre em só ~55% das fazendas em 15 dias (visão 3 quase não o alcança); decidir se isso é o desejado ou se o Cobre deve estranhar também o que lembra do caminho. No duplo U sem ajuda, o Ouro e o Irídio ainda ficam um pouco abaixo do Ferro **no primeiro dia** (exploração).

## O que o contrato do cérebro precisa reservar desde o MVP

Para não invalidar cérebros salvos quando um tier novo chegar, o layout de features e os tipos de ação de **todas** as atividades acima entram reservados já no MVP (zerados até serem liberados):

`water`, `refill`, `harvest`, `deliver`, `clear_debris`, `till`, `plant`, `forage`, `haul`, `strike_obstacle`, `plant_tree`, `chop_tree`, `animal_care`, `machine`, `fish`, `mine`, `expedition`, `wait`.

As features de estilo (direção relativa, proximidade do último tile, ordem; CD C3) valem para todas.

## Em aberto

- **Papéis por golem:** um golem aprende uma família ou mistura várias? (Proposta acima: escala por tier.)
- **Calibração contra o vanilla:** em que ponto da progressão cada família passa a ser mais eficiente que o equivalente vanilla. Isso vai para o GDD de economia de núcleos.
- **Animais e máquinas no ouro:** confirmar se não liberam automação total cedo demais (antipilar), considerando quantos golens o jogador terá nessa altura.
