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

## O que o contrato do cérebro precisa reservar desde o MVP

Para não invalidar cérebros salvos quando um tier novo chegar, o layout de features e os tipos de ação de **todas** as atividades acima entram reservados já no MVP (zerados até serem liberados):

`water`, `refill`, `harvest`, `deliver`, `clear_debris`, `till`, `plant`, `forage`, `haul`, `strike_obstacle`, `plant_tree`, `chop_tree`, `animal_care`, `machine`, `fish`, `mine`, `expedition`, `wait`.

As features de estilo (direção relativa, proximidade do último tile, ordem; CD C3) valem para todas.

## Em aberto

- **Papéis por golem:** um golem aprende uma família ou mistura várias? (Proposta acima: escala por tier.)
- **Calibração contra o vanilla:** em que ponto da progressão cada família passa a ser mais eficiente que o equivalente vanilla. Isso vai para o GDD de economia de núcleos.
- **Animais e máquinas no ouro:** confirmar se não liberam automação total cedo demais (antipilar), considerando quantos golens o jogador terá nessa altura.
