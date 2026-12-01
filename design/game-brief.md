# Game Brief: Golemancy — Golem Aprendiz

<!-- Prototype build brief. The design source of truth is design/gdd/game-concept.md; this page is only the one-shot's summary for the browser sandbox. -->

## In your words
quero criar um mod, baseado em rede neural, que o jogador cria golens para trabalharem, a ideia é que cada golem utiliza o aprendizado baseado em rede neural para executar suas atividades, vamos entregar um "cerebro" já levemente treinado, só para agilizar as coisas, pq imagino que treinar um golem do zero demoraria demais, mas podemos testar um do zero tambem
teriamos tiers de golens, golem de pedra, golem de cobre, de ferro, ouro e iridio, usando recursos do jogo
ele iria fazer atividades que o jogador faz, como pesca, plantar, regar, colher, transportar

criar esse tipo de automação, onde eu veja vários robos dentro do jogo se movendo e fazendo as atividades que eu mesmo ensinei a fazer, não uma coisa robotica com uma IA simples, mas com uma rede neural que eu sinta como se fossem seres inteligentes ali realizando as tarefas de forma automatica, no caso do mod, seriam golens

estava pensando, em ter um modo de seguir, onde o golem vai seguir o jogador e aprender com o que o jogador está fazendo, qual area ele está trabalhando e as atividades que está executando, e atraves disso entender o papel que ele vai fazer [...] até o momento que o jogador pode fazer o golem parar de seguir e deixar o golem continuar sozinho de acordo com que ele entendeu que é a atividade para ele realizar

Brainstorm picks: Conceito 1 — Golem Aprendiz · Sensação: mestre e aprendiz · Aprendizado: observa e pratica · Área: proposta editável · Visual: O Corpo Pensa + Matéria é Mente

After play: joguei, aprendeu extremamente rapido, mas já chegou jogando para vender os itens antes de eu ensinar ele a vender, temos que cuidar com a parte da venda, para ele vender somente o que eu ensinar ele a vender, então precisa ter isso anotado
After play: eu acho que ta muito bom, ele ainda de vez em quando acaba tentando regar onde já está regado, mas ja ta muito bom
After play: Sim, adicione [reserva de água e ida até a fonte] / tem um erro no prototipo, a planta regada, quando é colhida, precisa regar de novo, isso nao ocorre no jogo, só um detalhe

**Pitch:** Deixe um golem de pedra te seguir pela lavoura, veja-o aprender a regar e colher do seu jeito com uma rede neural de verdade, e solte-o para tocar a fazenda sozinho.

**Genre:** farming sim + automação por aprendizado (criatura aprendiz)

**Controls:** WASD/setas andam · Espaço usa a ação no tile marcado (plantar, regar, colher, entregar na caixa, encher o regador no lago) · F chama o golem para seguir / libera · na proposta de área: clique alterna tiles, Enter confirma · B mostra o painel do cérebro · N dorme (termina o dia) · P pausa *(guessed)*

**Question:** Ver o golem aprender me seguindo dá a sensação de mágica, e ele chega a uma competência útil (regar e colher) em tempo razoável — com cérebro pré-treinado e do zero?

**Hooks:** o golem aprende área, papel e decisões observando você no Modo Seguir; o aprendizado é visível na postura, no núcleo e na hesitação ("?"), não em números.

**Intent:** payoff builds *(provisional)*

## Look and references
- Look: pixel art quente de fazenda vista de cima, tiles de 16 px desenhados em escala 3x, grama verde em dois tons, terra arada marrom que escurece quando regada, culturas com 4 estágios legíveis; o golem de pedra é cinza-musgo, cabeça redonda e amigável, com um núcleo no peito que vai de apagado a âmbar firme; novato curvado e torto, mestre ereto; emotes em balão ("?", "...", "!"); every figure drawn, no emoji, no plain circles. *(inferred (strong) — concept doc Visual Identity Anchor)*
- References: Stardew Valley (a escala, o ritmo do dia e a terra que escurece ao regar — sem copiar arte, nomes ou UI); Satisfactory (automação legível de relance).
- View: 2D · Camera: top-down fixa mostrando a fazenda inteira *(guessed)*

## First minute
Você acorda na frente de casa com um canteiro já plantado e um golem de pedra parado ao lado, núcleo apagado. Uma dica no chão diz "F: chame o golem". Ele vem atrás de você, cambaleando. Você rega três culturas secas (a terra escurece) — o golem para, olha, e um "..." aparece. Na quarta, ele mesmo vai até um tile seco, hesita com "?", e rega. Você colhe uma cultura madura e a coloca na caixa; ele observa. Aperta F de novo: ele mostra em amarelo "a área que entendi"; Enter confirma, e ele sai sozinho regando e colhendo, ainda curvado, errando um tile vez ou outra — o primeiro momento em que o gancho paga.

## Challenge
Sua energia acaba antes de cuidar de tudo a partir do dia 2, e um segundo canteiro abre no dia 3 com pedras no meio — o golem precisa aprender a nova área e contornar obstáculos. A meta é entregar 90 culturas na caixa até o fim do dia 7; não alcançar mostra o resultado e permite recomeçar (com cérebro pré-treinado ou do zero). Uma cultura sem água espera um dia, nunca morre *(provisional)*.

## Core loop
- Trabalhe com o golem te seguindo: cada ação sua vira um exemplo para a rede dele.
- Solte-o: confirme ou ajuste a área proposta; ele decide sozinho o que fazer ali e melhora praticando (recompensa por cultura regada, colhida, entregue).
- Durma: à noite o cérebro treina com o dia, as culturas crescem e o resumo mostra o que ele aprendeu.
- Corrija: quando ele erra ou trava num caso novo, chame-o de volta e demonstre ali.

## Goal & fail state
- Entregar 90 culturas na caixa até o fim do dia 7 (contando as suas e as do golem).
- Falha suave: no fim do dia 7 sem a meta, tela de resultado com o desempenho do golem e reinício.

## Features
- [x] Fazenda top-down com dia, energia do jogador, plantar/regar/colher/entregar no tile marcado
- [x] Golem de pedra com Modo Seguir (F) que captura cada ação como exemplo de treino
- [x] Cérebro neural de decisão (rede pequena dando nota a ações candidatas) com imitação + prática por recompensa; escolha entre cérebro levemente pré-treinado e do zero
- [x] Área proposta a partir das demonstrações, editável e confirmada; ações fora dela nunca acontecem
- [x] Aprendizado visível: postura novato→mestre, núcleo, hesitação e emotes
- [x] Noite: treino do cérebro, crescimento, resumo do dia
- [x] Meta de 90 culturas em 7 dias, segundo canteiro com pedras no dia 3
- [x] Vender é permissão ensinada: o golem só entrega na caixa os itens que viu você entregar; antes disso guarda o que colhe e, de bolsa cheia, para e mostra dúvida
- [x] Água física: regador e reserva do golem limitados; encher no lago a oeste; "buscar água" é decisão aprendida (dá para ensinar enchendo o regador com ele seguindo); sem água ele não rega
- [x] Colher não seca o tile: a terra continua regada naquele dia

## Your systems
- Modo Seguir · in the slice
- Cérebro neural (imitação + prática) · in the slice
- Cérebro pré-treinado vs do zero · in the slice
- Área e papel aprendidos · in the slice
- Tiers de golem (cobre, ferro, ouro, irídio) · later
- Pesca, plantar pelo golem, árvores, transporte entre locais · later
- Golem nas minas · later

## Keep
- o golem aprendendo e trabalhando sozinho: "eu acho que ta muito bom" *(you said)* · pins: lr_bc 0.06, lr_rl 0.06, temperature 0.35, pretrain_examples 260, pretrain_epochs 2

## Avoid
- comportamento roteirizado disfarçado de aprendizado
- golens de combate
- o golem vender itens que eu não ensinei ele a vender
- o golem vender qualquer coisa: "ele pode acabar vendendo algo que ele aprendeu que era vendível, mas naquela ocasião, o jogador precisava e queria" *(you said, 2026-12-01)*
- editor de nós, scripts ou programação visual para ensinar
- arte, nomes ou UI do Stardew Valley copiados
- texto de jogador falando em "rede neural" fora do painel do cérebro *(guessed)*

## Out of scope
- Seasons and a calendar of festivals: grow it
- Fishing, mining and cooking on the side: add it as a feature
- Tool and house upgrades: change it after play
- Tiers de cobre a irídio: add it as a feature
- Vários golens ao mesmo tempo: add it as a feature
- Multiplayer: o mod real tem co-op; este protótipo é single-player

## Build order
1. A fatia: um canteiro, o golem de pedra com Modo Seguir, cérebro aprendendo regar/colher/entregar, área proposta e editável, dia e noite, meta de 90 culturas em 7 dias com reinício.
2. Segundo canteiro com pedras no dia 3 e escolha de cérebro do zero no reinício.
3. Polimento do aprendizado visível (postura, núcleo, emotes).

---
**Kill condition:** se depois de dois rounds de ajuste o golem ainda parecer roteirizado ou aleatório em vez de um aprendiz que melhora.

**Who it's for / what they feel:** jogadores de Stardew que amam automação; orgulho de mestre ao ver o aprendiz ficar bom.

**Games you love / don't:** Love Satisfactory (ver a automação funcionando), Skyrim, Diablo IV (mexer com builds).
