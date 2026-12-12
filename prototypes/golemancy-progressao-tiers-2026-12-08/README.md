<!-- PROTOTYPE - NOT FOR PRODUCTION -->
# Simulador de progressão de tiers no andar (2026-12-08)

> **PROTOTYPE - NOT FOR PRODUCTION.** Código descartável para responder perguntas de design. Não entra no mod.

## Hipótese

Com a **rede de passo escolhendo todo passo** (pilar, decisão do usuário 2026-12-08), dá para fazer:

1. o golem de **Pedra** ter dificuldade numa cerca em L, mas **aprender de forma visível** quando o jogador mostra o caminho;
2. **cada tier ser melhor que o anterior em tudo** que o anterior fazia (andar e regar);
3. um golem **evoluído** (que aprendeu como Pedra e subiu de tier) se virar pelo menos tão bem quanto um novo do mesmo tier;
4. quando o jogador **abre um caminho melhor**, o golem não ir direto para ele, mas **perceber em algum momento**, e o Irídio perceber bem mais rápido.

Tudo isso só mudando **para onde a rede mira** (memória, trilhas, tatear, plano), nunca dando passos no lugar dela.

## Como rodar

```powershell
cd prototypes/golemancy-progressao-tiers-2026-12-08
dotnet build -c Release "-p:GamePath=D:/SteamLibrary/steamapps/common/Stardew Valley"
dotnet bin/Release/net6.0/Simulacao.dll dias.csv resultados.md
```

- O terceiro argumento opcional escolhe os ensaios: `1`, `2`, `3`, `4` (pedir ajuda) ou combinações (`13`); padrão `123`. `dbg` roda um Pedra no duplo U com portões novos e imprime onde ele hesita e se perde.
- O `GamePath` só serve para achar o MonoGame (o `Point` do jogo). A rede vem do Spike 4 (`../golemancy-walk-spike-2026-12-01/Program.cs`, ligado no `.csproj`): `Program.Factory(50, true, 2, 4)`, a mesma de fábrica do mod instalado, sorteio com temperatura 0,35.
- Leva uns 10 minutos. Saídas: `resultados.md` (tabelas) e `dias.csv` (uma linha por golem por dia).

## Arquivos

| Arquivo | O que tem |
|---|---|
| `Fazenda.cs` | As fazendas: `livre`; cerca em L com portão a 4, 10 ou 16 casas (`L4`, `L10`, `L16`); portão que muda de lugar (`troca10`, `troca16`); buraco novo na cerca (`atalho16`); o **duplo U** do desenho do usuário (`duploU`, `duploU+` com pedras, `duploUportao` com portões novos frente a frente no dia 6). Todas em 4 rotações. |
| `Golem.cs` | Os tiers (tabela `Tier`), a memória (passagens, chão lembrado, trilhas) e o andar (`Andar`), onde fica a ordem da mira; `Socorro` (o que faz quando se perde) e `Seguir` (seguir o jogador que atendeu o pedido). `Passo` é o `StepPolicy` do mod com a visão do tier. |
| `Agenda.cs` | Ensaio 5: as agendas (o seu, por atividade, por lavoura), um dia de colher e regar com o balde, e o golem que estranha, experimenta e fica com a mais barata. |
| `Simulacao.cs` | Um dia de rega (`Regar`, com o atendimento do pedido de ajuda) e os quatro ensaios. |

## As regras do golem (o que o ensaio validou)

Todo tier usa a **mesma rede**, que vê só 2 casas em volta (foi treinada assim). Antes de cada passo, o golem decide **para onde a rede mira**, nesta ordem (a primeira que vale ganha):

1. **Portão estranho:** seguindo a trilha de sempre, vê uma passagem aberta fora dela, para o lado do destino. Conta uma vez por **dia**; com dias suficientes (Pedra 6, Cobre 4, Ferro 3, Ouro 2, Irídio 1), experimenta. Deu certo: vira a trilha principal. Se perdeu: zera a conta.
2. **Trilha lembrada:** a mais nova cujo começo e fim estão a até 12 casas **andando** dele e do destino. Mira 2 casas adiante; se saiu dela, primeiro volta.
3. **Tatear a cerca** (Cobre+): depois de se perder uma vez, ou sem plano. Anda reto até a cerca, segue com a mão direita, larga quando está mais perto do que quando começou **e** a casa na direção do destino está livre.
4. **Plano pelo que lembra** (Ferro+). O Irídio também arrisca casas que nunca viu.
5. **Alvo direto**; se não o vê, a borda da visão mais perto dele (como no mod).

Um alvo a mais de 2 casas vira o ponto a até 2 casas no caminho que ele enxerga (a rede só sabe olhar 2 casas).

| Tier | Visão | Velocidade | Água | Golpe de rega | Memória |
|---|---|---|---|---|---|
| Pedra | 2 | 1,0 | 8 | 1 casa | só trilhas mostradas pelo jogador (aula) |
| Cobre | 3 | 1,15 | 11 | fileira de 3 | + acha portões e guarda o caminho que tateou |
| Ferro | 4 | 1,3 | 14 | fileira de 5 | + chão visto, guarda todo caminho longo que deu certo, planeja |
| Ouro | 6 | 1,45 | 17 | 3×3 | + percebe portão fechado e larga as trilhas que passavam por ele |
| Irídio | 8 | 1,6 | 20 | 3×6 | + atalhos |

Velocidade, água e área de rega são **hipóteses** (a conferir com as ferramentas do jogo, quick spec 2.8b).

**A aula** (quando o golem chama): o jogador liga o Seguir e anda com ele pelo menor caminho da casa até o canteiro; o caminho inteiro vira uma trilha.

**Um dia**: 1100 unidades de tempo; passo = 1/velocidade; encher ou regar = 4/velocidade. Perdeu-se: espera 30. Três perdas seguidas: senta, chama e o dia acaba.

## Resultados (40 fazendas por linha: 4 rotações × 10 sementes)

### Ensaio 1: cada tier, novo, na mesma fazenda (8 dias)

Tiles regados (de 40) no dia 1 → dia 2 → dia 8, e tempo médio dos dias completos (menos é melhor):

| Fazenda | Pedra | Cobre | Ferro | Ouro | Irídio |
|---|---|---|---|---|---|
| L10, sem ajuda | 0 → 0 → 0 (chama todo dia) | 40 → 40 → 40 · 355 | 40 → 40 → 40 · 194 | 40 → 40 → 40 · 163 | 40 → 40 → 40 · 87 |
| L10, com aula | **0 → 40 → 40** · 475 | igual | igual | igual | igual |
| L16, com aula | **0 → 40 → 40** · 583 | 40 · 429 | 40 · 248 | 40 · 219 | 40 · 110 |
| troca10 (portão muda no dia 5), sem ajuda | 0 | 40, dia 5: 39 · 347 | 40, dia 5: 40 · 199 | 40 · 166 | 40 · 88 |
| duplo U, sem ajuda | 0 | 28 → 34 → 40 · 706 | 36 → 40 → 40 · 427 | 32 → 40 → 40 · 359 | 36 → 40 → 40 · 206 |
| duplo U, com aula | **0 → 40 → 40** · 870 | 28 → 40 · 657 | 36 → 40 · 424 | 32 → 40 · 355 | 36 → 40 · 206 |
| duplo U com pedras, com aula | **0 → 40 → 40** · 888 | 28 → 40 · 664 | 37 → 40 · 466 | 35 → 40 · 387 | 31 → 40 · 212 |

- **Pedra** sozinho nunca passa da cerca (fica chamando); com **uma aula** faz tudo a partir do dia seguinte. É a dificuldade com aprendizado visível que o usuário pediu.
- Do **Cobre** em diante resolvem sozinhos. Do dia 2 em diante todos regam 40/40 em todas as fazendas, e cada tier gasta menos tempo que o anterior.

### Ensaio 2: o mesmo golem, de Pedra a Irídio (com aula quando chama)

| Fase | Evoluído | Novo do mesmo tier | Ficou no tier antigo |
|---|---|---|---|
| 1. Pedra, L10, 30 dias | 38,7/dia, 29 de 30 dias completos | – | – |
| 2. Cobre, troca10 (portão muda no dia 6) | 39,7 · tempo 306 | 39,9 · 324 | 38,0 · 480 (Pedra) |
| 3. Ferro, L16 (cerca aumentada) | 39,1 · 231 | 40,0 · 243 | 38,4 (Cobre) |
| 4. Ouro, troca16 | 40,0 · 198 | 40,0 · 209 | 40,0 · 231 (Ferro) |
| 5. Irídio, atalho16 (buraco novo no dia 6) | 39,7 · ~68 | 40,0 · 68 | 39,5 (Ouro) |

- O evoluído é **mais rápido** que o novo do mesmo tier e sempre melhor que o golem que ficou no tier antigo.
- Na fase 3 o evoluído rega um pouco menos nos primeiros dias (36 contra 40 nos dias 1-5): ele chega com trilhas da cerca antiga, e o Ferro só desconfia delas depois de falhar. É um "costume velho" que se corrige sozinho em poucos dias.

### Ensaio 3: o jogador abre um caminho melhor (duplo U, portões novos no dia 6)

Ninguém avisa o golem; a aula, quando ele chama, mostra o caminho de sempre.

| Golem | Usando o caminho novo até o dia 7 | Até o dia 10 | Até o dia 20 | Dia mediano | Tempo/dia antes → depois |
|---|---|---|---|---|---|
| Pedra | 0% | 0% | 25% | não achou | 870 → 765 (quem achou) |
| Cobre | 0% | 55% | 55% | dia 9 | 645 → 445 |
| Ferro | 0% | 90% | 95% | dia 8 | 409 → 173 |
| Ouro | 100% | 100% | 100% | dia 7 | 343 → 137 |
| Irídio | 100% (no dia 6) | 100% | 100% | dia 6 | 191 → 71 |
| Pedra, e o jogador mostrou no dia 8 | – | 100% | 100% | dia 8 | 870 → 427 |

- Ninguém vai **direto** (Irídio só no dia em que vê); quanto maior o tier, mais rápido percebe. Quase todas as descobertas são "estranhou e experimentou", não acaso.
- O Pedra praticamente só muda quando o jogador mostra. Ensinar o caminho novo corta o tempo dele pela metade.

### Ensaio 4: pedir ajuda (pedido do usuário, 2026-12-08)

Pergunta: em vez de "se virar" (tatear a cerca), o Pedra pode **parar e pedir ajuda**; o jogador vem, escolhe "me siga" e anda na frente até o lugar, e esse caminho vira uma aula. Isso funciona, e ele aprende a ponto de pedir cada vez menos?

Como foi simulado (`Socorro` em `Golem.cs`, `Seguir` e o ensaio `PedirAjuda` em `Simulacao.cs`; rode com o terceiro argumento `4`):
- **atual:** como antes (Pedra perde três vezes, senta e chama; aula da casa ao canteiro no dia seguinte. Cobre tateia).
- **tatear:** o Pedra também tateia a cerca ("se vira"), sem guardar o que achou (isso continua sendo do Cobre).
- **pedir:** quando hesita sem trilha ou se perde, ele para e pede. O jogador demora de 0 a 2 h de jogo (sorteio fixo por semente) e anda na frente pelo menor caminho **de onde o golem está** até o lugar. A mira do golem é o jogador (duas casas à frente dele no caminho); **a rede escolhe cada passo**. Ao chegar, o caminho vira uma trilha (`Aula`).
- **tatear+pedir:** tateia primeiro; se continuar perdido depois de tatear, pede.
- Mesmas fazendas e sementes para os quatro, 20 dias, 40 fazendas por linha. Toda aula e toda ajuda mostram o caminho da fazenda daquele dia. "Jogador" soma o tempo de ir até o golem (15) e de andar com ele, em 20 dias (55 = 1 h de jogo).

Pedra (regados de 40; pedidos por dia; tempo do jogador em 20 dias):

| Fazenda | Jeito | Dia 1 | Dia 2 | Dias 11-20 | Dias completos (de 20) | Pedidos dia 1 | Pedidos dias 2-20 | Jogador |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| L10 | atual | 0 | 40 | 40 | 19,0 | - (chamou 1×) | 0 | 47 |
| L10 | tatear | 34,2 | 34,3 | 34,4 | 4,1 | - | - | 0 |
| L10 | **pedir** | **40** | 40 | 40 | **20,0** | 1,00 | **0** | 48 |
| L10 | tatear+pedir | 40 | 40 | 40 | 20,0 | 1,00 | 0 | 47 |
| L16 | atual | 0 | 40 | 40 | 19,0 | - (chamou 1×) | 0 | 59 |
| L16 | tatear | 33,1 | 32,7 | 33,0 | 1,2 | - | - | 0 |
| L16 | **pedir** | **40** | 40 | 40 | **20,0** | 1,00 | **0** | 60 |
| duploU | atual | 0 | 40 | 40 | 19,0 | - (chamou 1×) | 0 | 90 |
| duploU | tatear | 12,2 | 27,1 | 39,5 | 17,3 | - (chamou 1×) | 0 | 90 |
| duploU | **pedir** | **40** | 40 | 40 | **20,0** | 1,00 | **0** | 88 |
| duploU | tatear+pedir | 37,0 | 39,8 | 40 | 19,6 | 1,77 | 0,01 | 126 |
| duploU+ (pedras) | **pedir** | **40** | 40 | 40 | **20,0** | 1,00 | **0** | 90 |
| duploU+ (pedras) | tatear+pedir | 37,0 | 40 | 40 | 19,5 | 1,73 | 0 | 126 |

O que deu:
- **Pedir ajuda deu certo para o Pedra.** Ele rega tudo **já no primeiro dia** (o atual perde o dia 1 inteiro), pede **uma vez** e depois **nunca mais** naquele caminho: em todas as fazendas, os pedidos vão de 1,0 no dia 1 para 0 do dia 2 em diante. Uma demonstração basta, como no pilar "ensinado por mim".
- **Custa ao jogador o mesmo que a aula de hoje** (L10: 48 contra 47; duplo U: 88 contra 90): a diferença é **quando**. Hoje o golem perde o dia e a aula fica para amanhã; pedindo, a aula acontece na hora e o dia é salvo.
- **Tatear sozinho não serve ao Pedra:** ele chega, mas sem guardar o caminho; no L fica preso em ~33-35 por dia para sempre (1 a 4 dias completos de 20), sem nunca chamar. É exatamente o que separa o Pedra do Cobre.
- **Tatear e depois pedir é pior que pedir direto:** ele tateia, se afasta e pede de um lugar pior; no duplo U são 1,8 pedido no dia 1 e 40% mais tempo do jogador (126 contra 88).
- **Cobre (comparação):** pedir em vez de tatear dá 40 no dia 1 do duplo U (o atual faz 28), mas custa ao jogador 78 contra 34. Tatear+pedir no L pede metade das vezes (0,35 a 0,53). Para o Cobre, o atual (tateia, guarda o que achou) já basta; pedir só vale como último recurso.
- **Portão novo (dia 6):** pedir ajuda **não** ajuda o Pedra a achar o portão novo ("não achou" nos 20 dias em todos os jeitos): depois da primeira aula ele não se perde mais, então não pede, e a ajuda nunca mostra o caminho novo. Como no ensaio 3, o caminho novo do Pedra só chega quando **o jogador decide mostrar** (Seguir por conta própria). O Cobre acha no dia 9 em todos os jeitos.

### Ensaio 5: o Cobre organiza o serviço (2026-12-11; 12 fazendas por linha: 4 rotações × 3 sementes, 12 dias)

Rodar: `dotnet bin/Release/net6.0/Simulacao.dll agenda.csv agenda.md 5` (uns 5 minutos). Código em `Agenda.cs`; a fazenda é `Fazenda.DuasLavouras`.

Campo aberto; casa (onde mora o balde), água e baú num canto; duas lavouras de 6x4, a 16 casas uma da outra (longe) ou a 2 (perto). Todo dia metade está madura e tudo está seco. A rede escolhe cada passo; só a agenda muda. Três professores: **bagunceiro** (rega 3, colhe 2 na outra lavoura, rega 3...), **por atividade** (colhe tudo, depois rega tudo) e **por lavoura** (termina uma, vai para a outra). Valores = passos andados por dia.

Regras do golem no ensaio:
- Copia o professor e mede o dia. **Estranha** um dia quando andou 10 passos ou mais em desperdício de troca: buscar o balde que largou no chão, ou voltar para uma lavoura que já tinha deixado. Com dias estranhos suficientes (Cobre 4, Irídio 1), balão "pensando" e experimenta cada outro jeito **2 dias**.
- Compara **passos por tarefa feita** (colher uma planta ou regar uma casa), não passos do dia: o número de plantas maduras muda muito de um dia para outro, e um dia cheio parecia um jeito pior.
- Fica com o mais barato **só se for pelo menos 5% melhor** que a média dos dias do jeito do professor; senão volta ao do professor e esquece.
- Carrega o balde até onde vai colher e larga ali (a beira da lavoura).

| Fazenda | Professor | Golem | O seu | Por atividade | Por lavoura | Mais barato | Estranhou no dia | Acertou | Ficou com | Melhora |
|---|---|---|---|---|---|---|---|---|---|---|
| lavouras longe | bagunceiro | Cobre | 673 | 454 | 472 | por atividade | 4.0 (12/12) | 8/12 | por atividade 8, por lavoura 4 | 33% |
| lavouras longe | bagunceiro | Irídio | 522 | 353 | 367 | por atividade | 1.0 (12/12) | 8/12 | por atividade 8, por lavoura 4 | 33% |
| lavouras longe | atividade | Cobre | 474 | 474 | 444 | por lavoura | 4.0 (12/12) | 5/12 | o seu 7, por lavoura 5 | 4% |
| lavouras longe | atividade | Irídio | 374 | 374 | 334 | por lavoura | 1.0 (12/12) | 9/12 | o seu 3, por lavoura 9 | 11% |
| lavouras longe | lavoura | Cobre | 444 | 474 | 444 | o seu | não estranhou | 12/12 | o seu 12 | 1% |
| lavouras longe | lavoura | Irídio | 334 | 374 | 334 | o seu | 5.6 (9/12) | 12/12 | o seu 12 | 2% |
| lavouras perto | bagunceiro | Cobre | 400 | 328 | 336 | por atividade | 4.0 (12/12) | 8/12 | por atividade 7, por lavoura 5 | 18% |
| lavouras perto | bagunceiro | Irídio | 304 | 251 | 258 | por atividade | 1.0 (12/12) | 6/12 | o seu 2, por atividade 5, por lavoura 5 | 14% |
| lavouras perto | atividade | Cobre | 352 | 352 | 343 | por lavoura | 4.0 (12/12) | 6/12 | o seu 9, por lavoura 3 | -1% |
| lavouras perto | atividade | Irídio | 263 | 263 | 254 | por lavoura | 1.0 (12/12) | 8/12 | o seu 6, por lavoura 6 | 4% |
| lavouras perto | lavoura | Cobre | 343 | 352 | 343 | o seu | não estranhou | 9/12 | o seu 12 | -4% |
| lavouras perto | lavoura | Irídio | 254 | 263 | 254 | o seu | 5.6 (9/12) | 12/12 | o seu 10, por atividade 2 | 2% |

**O que deu:**
1. **Professor bagunceiro: funciona.** O Cobre estranha no 4º dia em todas as fazendas e corta a caminhada em 33% (longe) e 18% (perto). O Irídio, no 1º dia.
2. **Professor bom: não estraga.** Com o professor por lavoura nas lavouras longe, o Cobre fica com o jeito dele 12 de 12 vezes.
3. **O mais barato bate com a tabela da quick spec:** por atividade ganha com lavouras perto (por pouco) e por lavoura ganha com lavouras longe (uns 7 a 10%).
4. **Diferença pequena, decisão no limite.** Com o professor por atividade nas lavouras longe, por lavoura é uns 6% melhor no Cobre e 11% no Irídio. O Irídio troca em 9 de 12 fazendas; o Cobre, em 5 de 12, porque em parte das fazendas a vantagem real fica abaixo da margem de 5%. Ele perde no máximo uns 6% de caminhada nesses casos. Testar 2 dias por jeito e comparar por tarefa tiraram a troca "no cara ou coroa" (antes, um dia de teste chegou a dar 359 passos e o seguinte 505 com o mesmo jeito), mas não mudam isso: é o preço da margem que impede trocas à toa.
5. Quando os dois jeitos ficam a menos de 5% um do outro (lavouras perto), a margem faz ele ficar com o do professor e não trocar à toa; a diferença ali é de 1 a 3%.
6. **Rodadas anteriores (descartadas):** contando como troca qualquer caminhada depois de trocar de atividade, ele estranhava todo dia, até com professor bom, e trocava no cara ou coroa. Contando só o balde largado, não percebia o "voltar para a outra lavoura" do professor por atividade.

## Achados que valem para o mod

1. **O orçamento do trajeto deve contar o caminho que o golem pretende fazer.** Com o orçamento pelo menor caminho real (como no mod hoje, `locomotion.md` L-F1), abrir um atalho encolhe o orçamento e quem segue a trilha antiga é dado como perdido no meio dela.
2. **Andar pela trilha conta como progresso** para o detector de preso, mesmo se afastando do destino.
3. **"Perto" é andando, não em linha reta**, para entrar e sair de uma trilha: a trilha do lado de fora da cerca está a 4 casas em linha reta e a 30 andando.
4. **Uma falha numa trilha derruba a confiança das trilhas que passam pelos mesmos portões**; senão um golem com muitas trilhas guardadas leva o dia inteiro para largar um portão fechado.
5. **Tatear só larga a cerca quando o caminho à frente está livre**, não apenas quando está mais perto.
6. **Lembrar o portão não basta:** depois de passar por ele, a mira volta para o destino e puxa o golem de volta. A aula precisa guardar o **caminho**.
7. **Pedir ajuda é o "se perder" certo para o Pedra** (ensaio 4): parar e pedir na hora, com o jogador andando na frente de onde o golem está, salva o dia 1 e ensina numa vez só; tatear fica para o Cobre em diante. Feito no mod (`AskForHelp`), a testar no jogo.

## Status

**Em andamento.** As regras acima batem com o planejado em todos os casos medidos, exceto os pontos em aberto.

## Em aberto

- **Cobre e portão novo:** só ~55% percebem em 15 dias (visão 3 quase não alcança o portão). Decidir se é o desejado.
- **Duplo U, primeiro dia sem ajuda:** Ouro (32) e Irídio (31 com pedras) ficam abaixo do Ferro (36) no dia 1 (exploração de labirinto); do dia 2 em diante todos fazem 40.
- **Valores de velocidade, água e área de rega** são hipóteses (conferir nas ferramentas do jogo).
- A rede é a de fábrica, sem aprender durante o ensaio (no jogo ela também melhora vendo o mestre).
- A **física do golem** (ocupar espaço e ser empurrado devagar, como os NPCs) não está aqui: é do mod.
- **Pedir ajuda e caminho novo:** quem não se perde não pede, então a ajuda nunca mostra um portão novo ao Pedra. Decidir se o Pedra deve "estranhar" e pedir para ser mostrado (ex.: balão curioso perto do portão novo).
- **Pedir ajuda: o jogador que não vem.** O ensaio supõe que o jogador sempre atende em até 2 h; falta medir o golem parado o dia inteiro quando ninguém atende.
- Levar estas regras para o mod: item 1.21 do cronograma (o L do Pedra).
