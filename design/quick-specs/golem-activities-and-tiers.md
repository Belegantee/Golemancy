# Quick Spec: Atividades do golem e capacidades por tier

> **Status**: In Review (aprovada em 2026-11-27; os tiers foram redivididos pelo usuário de 2026-12-08 a 2026-12-12 e a revisão de 2026-12-12 deu NEEDS REVISION, com os bloqueios corrigidos no mesmo dia; aguarda nova revisão, `design/gdd/reviews/golem-activities-and-tiers-review-log.md`. Itens "Em aberto" seguem abertos)
> **Created**: 2026-11-27
> **Origem**: passo 2b da ordem de design (`design/gdd/systems-index.md`), nota CD C7
> **Alimenta**: `brain-decision-contract.md` (tipos de ação e layout de features reservado), `golem-tiers.md` (VS), `golem-economy.md` (VS)
> **Risco por atividade**: ver `action-risk-and-stamp.md` (escala de 0 a 5, carimbo e modo livre, 2026-12-04)

## Princípio (decisão do usuário, 2026-11-27)

**O golem faz praticamente tudo o que o jogador faz, exceto combate.** Ele é todas as ferramentas no nível do seu tier (corpo-ferramenta) e aprende cada atividade seguindo o jogador. O ritmo vem de dois freios: **o tier libera a capacidade de aprender uma atividade** (nunca a habilidade pronta) e **a receita da Robin limita quantos golens existem**: cada golem e cada melhoria da casa pedem um ingrediente raro (regra de 2026-12-01 no `game-concept.md`, que substituiu os núcleos raros de 2026-11-27).

## Atividades

| # | Atividade | Como o golem faz (primitiva honesta) | Decisões aprendidas | Equivalente vanilla a não tornar obsoleto cedo | Marco de construção |
|---|---|---|---|---|---|
| A1 | Regar | Despeja a água da reserva; enche numa fonte. Também enche o **pote de água do cachorro ou do gato** (todos os tiers; 2026-12-12) | Qual tile, ordem, quando ir encher; o pote só depois de ver você encher | Aspersores | MVP |
| A2 | Colher | Colhe culturas maduras para o inventário | Qual cultura, ordem, quando parar (bolsa) | Cabanas de Junimo | MVP |
| A3 | Guardar no baú | Põe o que colheu num baú (**nunca** na caixa de envio: o golem nunca vende, decisão do usuário de 2026-12-01) | Qual baú, quando ir | — | MVP |
| A4 | Limpar ervas, galhos e pedrinhas (lazer) | Arranca ou quebra detritos pequenos; galho dá madeira, pedrinha dá pedra | **Nenhuma: é lazer, não aprendido** (decisão de 2026-12-04; ver a nota de lazer acima); ignora a área | — | MVP |
| A5 | Arar | Cava até a terra ficar arada | Quais tiles, padrão do canteiro | — | Vertical Slice |
| A6 | Plantar | Planta sementes do inventário | O que plantar, onde, espaçamento | — | Vertical Slice |
| A7 | Forragear | Coleta itens silvestres que surgem | Quais pegar, rota | — | Vertical Slice |
| A8 | Transportar | Leva itens entre baús e locais | Origem, destino, o que levar | Mods como Automate (referência de público, não vanilla) | Alpha (Ferro); a parte do Cobre (observar os baús e guardar as coisas dele no baú certo) no Vertical Slice |
| A9 | Quebrar pedras e obstáculos | Bate até quebrar; dureza máxima pelo tier | Quais, ordem, quando desistir | — | Alpha |
| A10 | Árvores | Planta mudas e derruba árvores numa área de pomar (Cobre em diante; 2026-12-12) | Onde plantar, quais derrubar e quando | — | Vertical Slice (o Cobre chega completo; decisão do usuário de 2026-12-12) |
| A11 | Cuidar de animais | Alimenta, coleta produtos, cuida (detalhes a conferir no vanilla) | Ordem, prioridade, horário | Auto-alimentador, coletor automático | Alpha |
| A12 | Máquinas | Coleta produtos e reabastece máquinas; o alcance cresce por tier: baú encostado (Cobre), baú perto (Ferro), fazenda toda (Ouro) | Qual máquina, com que insumo, quando | — (o mod Automate é a comparação do público) | Vertical Slice com o baú encostado (Cobre); Alpha com o baú perto e a fazenda toda (Ferro, Ouro) |
| A13 | Pescar | Ferro: mergulha e pega com a mão; Ouro e Irídio: vara, com a barrinha aprendida | Onde, quanto tempo, o que guardar | Covos (crab pot) | Alpha |
| A14 | Minerar seguindo você | Na mina, quebra pedras e carrega; sem combate, se esconde atrás de você | O que quebrar, o que guardar | — | Alpha |
| A15 | Expedições à mina | Vai sozinho; resultado simulado fora da tela, função do que aprendeu em A14 | Quando ir, quando voltar | — | Alpha |
| — | Combate | **Excluído** (antipilar) | — | — | Nunca |

> **A conferir antes dos GDDs:** os detalhes do vanilla para cada atividade (o que cada ferramenta consegue quebrar em cada nível, o que um animal precisa por dia, como funciona o abastecimento de máquinas). Consultar a wiki ou o código descompilado, nunca de memória.

## Tiers (aprovados): cada tier libera uma família nova

| Tier | Família liberada | Atividades | Por que aqui |
|---|---|---|---|
| **Pedra** (início; construído pela Robin com ingrediente raro obtível cedo) | **Lavoura básica** | A1 regar, A2 colher, A3 guardar no baú, A4 limpar ervas e galhos | Dá para brincar cedo. Lento e de reserva pequena. Pode fazer o papel do aspersor, só que mais devagar (Pilar 4 reescrito pelo usuário em 2026-12-12). |
| **Cobre** | **Cultivo, coleta e o primeiro "Automate"** | A5 arar, A6 plantar, A7 forragear; **A10 derrubar árvores** e tirar tocos (o machado de cobre do jogo é o que tira os tocos grandes); **A12 máquinas com o baú encostado**: pega o insumo do baú colado na máquina (minério e carvão para a fornalha, por exemplo), abastece e guarda o produto pronto no mesmo baú; **observa** o que vai em cada baú e guarda as coisas dele no baú certo (A8 só a parte de observar); **observa como você ara** (onde e de que tamanho) sem usar ainda | Fecha o ciclo da lavoura (arar → plantar → regar → colher) e traz cedo uma versão pequena das máquinas (2026-12-12). **É o golem que começa a aprender observando de longe** (decisão do usuário, 2026-12-11): o Pedra faz o básico e só aprende quando você o chama; o Cobre guarda conhecimento mesmo do que ainda não usa, e o Ferro passa a usar. |
| **Ferro** | **Força** | A9 quebrar pedras e obstáculos médios (pedregulhos e troncos grandes; o toco grande já é do Cobre), A14 minerar seguindo você; **A13 pescar no fundo** (mergulho, pega com a mão; ver "Pesca"); A5 passa a **estender** a lavoura (regra B3) e **propõe lavoura nova** com sementes do baú, num lugar e tamanho que você pode trocar arrastando (`golem-proposals-and-mood.md`, seção 2a); **A8 transportar** entre baús longe uns dos outros e organizar, usando o que o Cobre aprendeu sobre cada baú; **A12 com o baú perto** da máquina, não só encostado | O primeiro tier "de força": bate em coisas duras e mergulha. Combina com a silhueta segmentada. Já acumulou conhecimento para aumentar a lavoura sozinho; o Cobre só refaz e completa a que você fez. |
| **Ouro** | **Cuidado e paciência** | A11 cuidar de animais; **A13 pescar com vara**, com a barrinha aprendida vendo você; **A12 máquinas em grande escala**: qualquer baú da fazenda, várias máquinas, decide o que pôr em cada uma | Atividades delicadas e de rotina, que pedem calma (a vara, os animais). Combina com o golem liso e refinado. |
| **Irídio** | **Autonomia** | A15 expedições à mina, obstáculos mais duros; **pesca com vara também fora da fazenda** | O único que vai sozinho para longe. Fecha a progressão. |

> **Mais cedo e mais esperto (usuário, 2026-12-12):** a ideia é o mod tomar o lugar do Automate, mas mexer nos baús para operar as máquinas só chegava no Ouro, o quarto tier, e o jogador passava quase o jogo inteiro sem isso. Funções do Ferro e do Ouro descem para o Cobre **em escala menor**. As máquinas seguem a própria regra do Automate (baú encostado na máquina) no Cobre, se estendem a um baú perto no Ferro e à fazenda toda no Ouro: a diferença entre os tiers é o **alcance e a escala**, não a família. O Pedra fica como está. Cada atividade continua aprendida vendo você: o Cobre só abastece a fornalha depois de ver você abastecer. A animação de bater (para as árvores) do Cobre vem do usuário, no Aseprite.

> **A3 no MVP (2026-12-01):** guardar no baú usa o tipo `haul`, com uma fonte restrita ao guardar o que está na bolsa. Depois de ver o mestre guardar algo num baú, o golem aprende **qual baú e quando**. Antes disso, só guarda **com a bolsa cheia**, num baú qualquer, para não ficar parado (decisão Q4, `brain-decision-contract.md` regra 6a). O A8 completo (transportar entre baús e organizar por categoria) passa para o **Ferro** (decisão do usuário de 2026-12-10). O **Cobre observa**: quando abre um baú, vê o que tem dentro; quando você guarda algo, conta que aquele tipo (a categoria do jogo: verdura, fruta, recurso...) vai naquele baú; quando você tira de um baú e põe em outro, conta que saiu de um e foi para o outro. Com 2 de certeza, ele "percebeu" (balão curioso, `[BAÚ]` no registro) e passa a guardar **as coisas dele** no baú certo: num baú que não é o daquele tipo, ele deixa o resto e fica com o que vai em outro baú (`[GUARDAR] ... ficou com N que vão em outro baú`), e só oferece à rede os baús em que tem algo para deixar. Ele não mexe no que já está nos baús; isso é o Ferro. A memória vai junto quando ele vira Ferro.
>
> **O golem nunca vende (usuário, 2026-12-01):** o tipo `deliver` fica reservado no layout e **nunca é liberado**; não existe atividade de venda em nenhum tier.
>
> **Água nas mãos (decisão do usuário, 2026-12-04, vista no protótipo jogável):** o golem de pedra carrega água **nas mãos em concha**. Tudo o que precisa das mãos (colher, sentar para descansar, pegar algo) faz ele **derrubar a água** antes, com a animação de esvaziar as mãos; o dia também começa com as mãos vazias. Golens de tiers mais altos vão **carregar um baldinho** ou algo parecido para regar, e aí a água não se perde ao usar as mãos. O tier em que o balde chega e a capacidade dele ficam para o GDD de tiers (sistema 27); o balde precisa de arte própria nas animações desses tiers.
>
> **Pote de água do bicho (usuário, 2026-12-12):** o pote do cachorro ou do gato é uma construção do jogo (`PetBowl`) que só guarda se está cheio (`watered`); o regador do jogador enche, e ele esvazia no dia seguinte. Todo golem, do Pedra em diante, trata o pote como mais uma coisa regável: gasta uma rega da água que carrega (mãos ou balde) e não mexe num pote já cheio. É aprendido como o resto do A1: só depois de ver você encher o pote pelo menos uma vez.
>
> **Lazer (decisão do usuário, 2026-12-04, vista no protótipo jogável):** atividades de lazer **não são aprendidas** e **não respeitam a área**. **Quando começa (quarta revisão do conceito, 2026-12-14):** só a partir do dia seguinte ao primeiro dia em que o mestre demonstrou uma atividade de trabalho a esse golem; antes disso ele só segue, observa e descansa. Depois de terminar todos os afazeres dentro da área definida, o golem "vê" algo por perto (dentro ou fora da área) e resolve fazer, por conta própria. A primeira é **limpar ervas e galhos (A4)**, que deixa de ser uma atividade ensinada e vira lazer. Ao limpar, o golem pega o recurso dos **galhos** (madeira), que vai para a bolsa e depois para o baú; o **mato** não dá nada. O lazer do golem de pedra também quebra as **pedrinhas comuns** (as que a picareta mais básica do jogo quebra), que dão **pedra**; pedras grandes e veios de minério ficam de fora, e o A9 (Ferro) continua sendo o de obstáculos médios e duros. Ao quebrar, ele toca o **som do próprio jogo** (mato, galho, pedra). **Carga do golem de pedra (decisão do usuário, 2026-12-04):** no máximo **10 itens** no total (e não pilhas): ele carrega tudo nas mãos e nos braços. A carga cresce nos tiers seguintes (tabela "O que escala por tier"). **O que ele junta no lazer, ele mesmo guarda:** quando o lazer acaba, ele leva a madeira e a pedra para o baú mais perto, sem precisar ter aprendido a guardar (guardar a **colheita** continua sendo aprendido). Vale para **tudo que for lazer** daqui para frente, dentro dos limites do Pilar 1 no `game-concept.md` (2026-12-13: vontade de fábrica, a rede escolhe os passos, só coisa pequena, sem risco e sem valor; lazer novo só por decisão registrada no pilar). É uma exceção consciente ao Pilar 1 ("toda habilidade nasce de algo que você mostrou"): o trabalho é ensinado; o lazer é do golem. Substitui, para o A4, o "Decisões aprendidas: quais, em que ordem, dentro da área" da tabela, e a ideia do `game-concept.md` de hobbies com efeito virarem atividades ensinadas.

**Teste do Pilar 3 ("capacidade nova, não só velocidade"):** cada tier abre uma família de atividades que o anterior **não pode aprender**. Nenhum tier é só um bônus numérico. Desde 2026-12-12, uma família pode **começar pequena** num tier e crescer nos seguintes (máquinas, transportar, pesca), desde que cada tier ainda abra pelo menos uma coisa que o anterior não faz. Se algum ficar fraco na prática, fundir tiers (quatro fortes valem mais que cinco fracos).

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

> **O alcance é descoberto, não dado (decisão do usuário de 2026-12-10, "e se eu regar daqui, dá certo?"):** ao subir de tier, o golem não sabe que o regador novo alcança mais. Ele nota até onde a água chegou (a fileira do próprio regador, ou o jogador regando longe de onde está, em linha reta), tem a ideia depois de ver uma distância 3 vezes, testa de lá às vezes, e depois de 2 acertos sabe e passa a regar de até essa distância, andando menos. Errar custa a água (cai no chão) e pede o dobro de observações antes de tentar de novo. Uma distância por vez. Vale para os tiers acima (fileira de 5 etc.).

> **Onde ficar para regar também é descoberto (decisão do usuário de 2026-12-11):** antes, ele parava no lugar mais perto do quadrado escolhido, sem pensar na fileira. Agora cada lugar possível (em linha com o quadrado, de qualquer lado, até a distância que ele sabe) vale "quadrados secos que a fileira pega × quanto um quadrado a mais vale para ele − passos até lá". No começo esse valor é 0, então ele vai ao mais perto. Quando uma rega molha 2 ou mais quadrados por acaso, ele nota; depois de 3, tem a ideia (balão curioso) e passa a testar às vezes o lugar que pega mais secos (balão pensativo, `[MIRA]`). Ele compara as regas testadas com as do jeito de antes: depois de 4 testes e 3 regas normais, se testando molhou meio quadrado ou mais por rega, aprende (balão "aprendeu"), e um quadrado a mais passa a valer o tanto que ele anda por rega (2 a 8 passos), que é o que custaria voltar depois para aquele quadrado. Se depois de 8 testes não viu diferença, deixa a ideia de lado até notar de novo. Isso é um número aprendido na mira, não a rede de ações: a rede escolhe qual quadrado regar e a rede de passos, cada passo.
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

## Como cada golem faz cada coisa (decisões do usuário, 2026-12-08)

### Água por tier: mãos no Pedra, balde do Cobre em diante

| Tier | Carrega em | Regas por carga | Tiles por rega | Tiles por carga |
|---|---|---|---|---|
| Pedra | mãos em concha | 8 | 1 | 8 |
| Cobre | balde | 11 | 3 | 33 |
| Ferro | balde | 14 | 5 | 70 |
| Ouro | balde | 17 | 9 | 153 |
| Irídio | balde | 20 | 18 | 360 |

- **Por que o balde chega no Cobre:** regar uma fileira de 3 com as mãos em concha não se lê; o balde é o que deixa a fileira acontecer, e o Pedra continua o único "desajeitado".
- **Regas por carga:** a mesma proporção do regador vanilla (40, 55, 70, 85, 100 → 8, 11, 14, 17, 20), contada em regas e não em tiles. **A calibrar com a economia:** do Ouro em diante uma carga molha uma lavoura grande, e aí ele começa a competir com os aspersores.
- **O balde mora na casinha** (usuário, 2026-12-08):
  1. Quando vai regar, o golem busca o balde em casa, com a água que sobrou da última vez.
  2. Carregar o balde é um **estado** (como o "com água" do Pedra), com o seu andar, o seu parado e o seu regar.
  3. A água acabou: vai encher numa fonte.
  4. **No meio do serviço, quando precisa das mãos** (colher, guardar no baú), deixa o balde no chão, na beira da lavoura, e pega de volta depois. Sem isso, o serviço "por lavoura" (abaixo) sempre perderia.
  5. Terminou o serviço do dia: leva o balde de volta para casa; a água que sobrou fica nele.
  6. Dia de chuva, ou nada para regar: o balde não sai de casa.
- **O balde não derrama:** colher, sentar e pegar coisas não fazem perder a água. A regra de derramar (nota "Água nas mãos" acima) vale só para o Pedra.
- **Arte:** o balde entra nas animações de cada tier, como um pedido de arte por tier: o estado **carregando o balde** (andar, parado, regar, encher), **largar e pegar o balde do chão** e o balde parado no chão. É uma exceção escrita no art bible (seção 5.1): balde é recipiente, não ferramenta.

### Organizar o serviço: o Cobre percebe que dá para fazer melhor (usuário, 2026-12-08)

O Pedra copia você até no picotado (pega água, rega 3, joga a água fora, colhe 2, pega água de novo). Do Cobre em diante, o golem **mede** o próprio serviço e descobre sozinho um jeito melhor. É o Pilar 1, "começa em mim, cresce sozinho". A rede continua escolhendo cada planta e cada passo; o que muda é só a **agenda** do dia (qual atividade e qual lavoura vêm antes).

**Os três jeitos:**

| Jeito | Como é | Quando costuma ganhar |
|---|---|---|
| O seu | Do jeito que você ensinou, até o picotado | Quando você ensinou bem |
| Por atividade | Colhe tudo da fazenda, depois rega tudo (ou o contrário) | Lavouras perto umas das outras |
| Por lavoura | Termina uma lavoura inteira, depois vai para a próxima | Lavouras longe umas das outras |

- **A ordem dentro do bloco vem de você:** se você costuma começar colhendo, ele colhe primeiro.
- **Lavoura:** um grupo de terra arada colada, aceitando uma casa de folga. O jogo diz qual tile é terra arada, então ele separa as lavouras sozinho, de qualquer formato.
- **Encher o balde e guardar no baú fazem parte do bloco;** não contam como troca.

**Como ele percebe:**
1. **Copia** o seu jeito e mede cada dia: passos andados, idas para encher, idas em casa e a hora em que terminou.
2. **Estranha** quando nota trocas de atividade custando caminhada em dias suficientes (Cobre 4, Ferro 3, Ouro 2, Irídio 1, como o "portão estranho"; a calibrar). No fim do dia, um balão de "pensando".
3. **Experimenta** um jeito por dia.
4. **Fica com o mais barato.** Se o vencedor não é o seu: balão "aprendeu" e a mensagem "<nome> descobriu um jeito melhor: …" (i18n). Se o seu era o melhor, volta para ele e esquece a ideia.
- **Uma lição nova sua reabre a comparação:** ele dá um dia ao seu jeito novo e compara de novo. Não fica teimoso.
- **Uma medição que não serve** (chuva, dia de festival, lavoura mudou no meio) não conta.
- **Teste antes do mod (feito em 2026-12-11, ensaio 5 do simulador de tiers):** com o professor bagunceiro, o Cobre estranha no 4º dia e corta a caminhada em 33% (lavouras longe) e 18% (perto). Com professor bom, fica com o jeito dele. O mais barato bate com a tabela acima. Regras que o ensaio pediu: (a) estranhar só com **desperdício de troca** (buscar o balde largado no chão ou voltar para uma lavoura que já tinha deixado), não com qualquer caminhada; (b) só trocar se o novo jeito for **pelo menos 5% mais barato**; (c) testar **cada jeito 2 dias** e comparar **passos por tarefa feita**, não passos do dia (o número de plantas maduras muda muito de um dia para outro). Com diferença pequena (uns 6%), o Cobre às vezes fica com o seu jeito: perde no máximo isso, e é o preço da margem. Detalhes no README do simulador.

### Corpo-ferramenta: tudo com as mãos e o punho

O golem nunca segura ferramenta (concept, "Corpo-ferramenta"; art bible: "ele despeja água das mãos em concha, bate com o punho, cava com as mãos"). **Exceção consciente (usuário, 2026-12-12):** o Ouro e o Irídio pescam com **vara**, porque são "inteligentes o bastante para ter a calma de usar uma vara". É a única ferramenta segurada; o resto continua com o corpo. Conferir com o conceito e a art bible quando chegar a arte do Ouro.

| Atividade | Como faz | Tier |
|---|---|---|
| A1 Regar | mãos em concha (Pedra), balde (Cobre em diante) | todos |
| A2 Colher | arranca com as mãos; no Ouro e no Irídio passa o braço e pega algumas plantas a mais em volta (como as foices de ouro e de irídio, seção "Eficiência") | todos |
| A4 Galhos, ervas e pedrinhas (lazer) | soco e puxão | todos |
| A5 Arar | cava com as mãos (área da enxada do nível) | Cobre em diante |
| A6 Plantar | enfia a semente com os dedos | Cobre em diante |
| A9 Pedras e obstáculos | soco até quebrar | Ferro em diante |
| A10 Árvores | soco no tronco até cair | Cobre em diante (2026-12-12) |
| A14, A15 Minerar | soco nas pedras da mina | Ferro em diante seguindo você; Irídio sozinho |
| A12 Máquinas | mãos | Cobre em diante, com o alcance crescendo por tier (2026-12-12) |
| A11 Animais | mãos | Ouro em diante |
| A13 Pescar | Ferro: mergulha e pega com as mãos; Ouro e Irídio: **vara de pescar**, a única ferramenta que um golem segura (seção "Pesca" abaixo) | Ferro em diante |

**Dureza: segue as ferramentas do jogo** (conferido em `ResourceClump.performToolAction`, Stardew 1.6.15, 2026-12-08):

| Obstáculo | O jogo exige | Golem |
|---|---|---|
| Galhos, ervas, pedrinhas | qualquer ferramenta | Pedra (lazer) |
| Toco grande (600) | machado de cobre (nível 1) | Cobre (2026-12-12: árvores descem para o Cobre) |
| Tronco grande (602) | machado de aço (nível 2) | Ferro |
| Pedregulho (672) | picareta de aço (nível 2) | Ferro |
| Meteorito (622) | picareta de ouro (nível 3) | Ouro |
| Pedras mais duras da mina | — | Irídio |

- **Golpes:** cada golpe do jogo tira `nível + 1` da vida do obstáculo (básico 1 a irídio 5). O golem usa a mesma conta com o nível do tier (Pedra 1, Cobre 2, Ferro 3, Ouro 4, Irídio 5): socos = vida do obstáculo ÷ (nível + 1). A vida de cada obstáculo: conferir no código antes do GDD.
- Continua valendo: cada tier faz melhor tudo o que o anterior fazia.

### Pesca (A13): o Ferro mergulha, o Ouro e o Irídio usam vara

**Divisão (usuário, 2026-12-12):** a pesca desce para o **Ferro**, que pesca **no fundo**: o mergulho descrito abaixo, pegando o peixe com a mão, **sem vara e sem barrinha**. A chance de pegar depende da dificuldade do peixe (peixe difícil escapa mais) e da experiência do golem. O **Ouro** e o **Irídio** são "inteligentes o bastante para ter a calma de usar uma vara": ficam na beira, lançam a linha e jogam a **barrinha aprendida** (abaixo, "Minijogo aprendido"); com ela pegam peixes que no fundo escapariam. Os dois jeitos aprendem os pontos de bolhas vendo você pescar.

**Mergulho do Ferro, nunca nadar.** O golem afunda. Ele vai até a beira, pula (respingo), "anda no fundo" alguns tiles e volta com o peixe na mão, ou de mãos vazias e com o balão triste. **Para o jogo ele continua parado na beira:** só o desenho passeia pela água, então não há como ele se perder no mar.

- **Como aparece no fundo:** o próprio golem, com o ciclo de andar mais lento, tingido de azul e meio apagado, desenhado **entre o chão do lago e a "pele" da água** (a camada animada da superfície), para tremer junto com a água. Conferir no código em que etapa do desenho a água entra (SMAPI `RenderingStep`/`RenderedStep`). **Plano B,** se ficar ruim: a sombra escura do golem andando no fundo e anéis fracos e lentos na superfície.
- **Sem bolhas próprias:** bolhas, no jogo, são o ponto de pesca (`GameLocation.fishSplashPoint`); usá-las confundiria o jogador.
- **O caminho no fundo** só passa por tiles de água pescáveis (`isTileFishable`, que respeita `NoFishing`), a poucos tiles da beira. Quanto mais longe da terra (`FishingRod.distanceToLand`), melhor o peixe, como no jogo; um golem mais experiente vai mais fundo.
- **Aprende os pontos de bolhas:** se o golem viu você pescar nas bolhas do jogo, aprende que ali é bom e mergulha ali; quem nunca viu mergulha em qualquer lugar (pilar "ensinado por mim").
- **O peixe segue o lugar e a estação,** pelos dados de peixe do próprio mapa (mapas de outros mods trazem os seus).

**Onde ele pode pular (detecção pelo mapa, conferida nos mapas `Beach` e `Mountain` em 2026-12-08):**
- **É água:** a camada `Back` tem a propriedade `Water` **e** o tile não dá para andar. As pontes sobre a água da montanha continuam com `Water`, mas são andáveis.
- **De onde ele pula:** de um tile de terra cujo `Type` é `Dirt` (terra e areia), `Grass` ou `Stone`, colado na água.
- **Píer e ponte:** o `Type` é `Wood`. Na praia, as 338 casas de madeira são todas píer ou ponte, inclusive a frente larga da peixaria. **Do píer ele também mergulha** (é o jeito de pescar no mar fundo), mas o ponto de saída e de volta é a beirada do píer.
- **A ilhazinha do lago da montanha** é `Grass`: terra firme, alcançável pela ponte.
- **Mapas editados:** quem usa os tilesets do jogo herda `Type` e `Water` sozinho. **Tile sem `Type`:** na dúvida ele não pula e pesca da beirada, com o braço.
- **Onde ele pesca de verdade:** Ferro e Ouro, só na fazenda (lago, rio da Fazenda Ribeirinha, mar da Fazenda da Praia). Praia da cidade e outros lugares só com o Irídio, que sai sozinho.

**Minijogo aprendido (Ouro e Irídio, com vara).** A rede do golem escolhe cada instante da barrinha, como escolhe cada passo.
1. **Aula:** quando você pesca com o golem perto, o mod lê o minijogo do jogo (`BobberBar` tem os campos públicos `bobberPosition`, `bobberInBar`, `buttonPressed`, `difficulty` e `motionType`) e guarda o que você fez a cada instante (segurar ou soltar).
2. **Jogo do golem:** na beira, com a vara, ele joga uma versão simulada da barrinha, com a nossa recriação da física, e a rede decide segurar ou soltar. Peixe difícil continua difícil.
3. **Animação:** falhou = o peixe escorrega, ele olha as mãos vazias; conseguiu = sobe com o peixe acima da cabeça. Novato segura a antecipação e erra; mestre agarra rápido. Opcional: uma barrinha pequena em cima dele quando você está perto.
- **Risco a testar no simulador antes do Ouro:** uma rede pequena aprende a barrinha com 5 a 10 pescarias suas?

## O que o contrato do cérebro precisa reservar desde o MVP

Para não invalidar cérebros salvos quando um tier novo chegar, o layout de features e os tipos de ação de **todas** as atividades acima entram reservados já no MVP (zerados até serem liberados):

`water`, `refill`, `harvest`, `deliver`, `clear_debris`, `till`, `plant`, `forage`, `haul`, `strike_obstacle`, `plant_tree`, `chop_tree`, `animal_care`, `machine`, `fish`, `mine`, `expedition`, `wait`.

As features de estilo (direção relativa, proximidade do último tile, ordem; CD C3) valem para todas.

## Em aberto

- **Papéis por golem:** um golem aprende uma família ou mistura várias? (Proposta acima: escala por tier.)
- **Calibração contra o vanilla:** em que ponto da progressão cada família passa a ser mais eficiente que o equivalente vanilla. Isso vai para o GDD de economia de núcleos.
- **Máquinas cedo (Cobre e Ferro) e animais no Ouro:** desde 2026-12-12 as máquinas começam no Cobre, com o baú encostado. O mod quer tomar o lugar do Automate (usuário, 2026-12-13; `game-concept.md`, Pilar 4), mas não no começo: confirmar se o Cobre e o Ferro, somados a quantos golens o jogador terá nessa altura, não chegam lá cedo demais (antipilar "automação total no começo"), e se o Ouro com máquinas em grande escala e animais respeita o Pilar 4 (nunca mais eficiente que o jogador com as ferramentas do tier).
