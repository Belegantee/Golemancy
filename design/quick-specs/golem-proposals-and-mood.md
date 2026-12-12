# Quick Spec: Propostas com permissão, passeios pelo Vale, ânimo e gostos

> **Status**: Draft (direção aprovada pelo usuário em 2026-12-05; valores e detalhes abertos)
> **Atualização 2026-12-11:** o Cobre não sai da fazenda e não propõe nada, só observa e guarda (a lavoura nova é do Ferro, seção 2a); os passeios e o caderninho das lojas passam para o Ferro (que não compra); comprar começa no Ouro.
> **Created**: 2026-12-05
> **Origem**: brainstorm do usuário (índice de felicidade; golens que propõem projetos e pedem permissão), análise do Claude e sugestões do GPT, conversa de 2026-12-05
> **Depende de**: Pilar 1 revisado em `design/gdd/game-concept.md` ("Ensinado por Mim", começa em mim, cresce sozinho), `action-risk-and-stamp.md` (escala de risco, carimbo, compra como exceção), `golem-activities-and-tiers.md` (atividades e tiers)
> **Sistemas no índice**: 46 (Propostas e aprovação), 47 (Passeios e conhecimento do Vale), 48 (Ânimo e gostos)
> **Escopo**: **nada disto é do MVP.** Primeiro recorte: depois do Vertical Slice (seção 8)

## Princípio (decisão do usuário, 2026-12-05)

**"Meus golens estão se desenvolvendo: aprenderam o básico, agora estão aprendendo sozinhos."** A partir do Cobre, o golem começa a ter iniciativa. A partir do Ferro, ele planeja e **pede permissão** para o que tem risco maior. Ele chega ao jogador com a ideia, o lugar e o custo de tudo; o jogador aprova com o ✔ verde ou recusa com o ✖ vermelho, e pode dizer o motivo.

Três regras seguram o pilar:

1. **A ideia nasce de você.** O golem só propõe projetos feitos de atividades que **ele mesmo já aprendeu** (CD, 2026-12-05), e o gatilho preferido é **um hábito seu que ele percebeu**: "Você faz esse caminho todo dia. Posso colocar pedras aqui?" Nenhum projeto cria uma atividade nova.
2. **Planejar é escolher, não inventar do nada.** Por baixo existem **receitas de projeto** (caminho, canteiro, plantação, pomar, covos...), cada uma com tamanho, etapas e custo. **As receitas são moldes declarados, como a ferramenta** (a mesma honestidade do fallback roteirizado do baú, regra 6a do contrato): o molde diz as etapas; **o cérebro** escolhe **qual** propor, **onde**, **em que tamanho** e **quando**, a partir do que aprendeu de você, do que gosta e dos seus vereditos.
3. **Mais autonomia para planejar, nunca mais liberdade para mexer sem perguntar.** O que a escala de risco reserva ao seu ✔ (árvores dentro da fazenda, obras, plantas não maduras) e tudo o que gasta dinheiro passa pelo ✔. Pedras grandes e árvores fora da fazenda (tirando o toco) ele pode fazer sozinho (decisão de 2026-12-05, `action-risk-and-stamp.md`).

## 1. O que cada tier acrescenta

| Tier | O seu papel | Fora da fazenda | O que ele propõe |
|---|---|---|---|
| **Pedra** (MVP) | Professor | não sai | nada; só mostra quando está travado |
| **Cobre** | Professor | não sai | **nada ainda: só observa e guarda** (decisão do usuário, 2026-12-11). Vê de longe onde e como você ara (perto da lavoura, da água, fora dos caminhos; o tamanho das suas lavouras) e o que vai em cada baú, mesmo sem usar isso. Tapar um buraco no meio da sua lavoura continua sem pergunta (regra B3). |
| **Ferro** | Mentor | **conhece o Vale**: passeios curtos, os primeiros **seguindo você**; aprende onde ficam as lojas, quem atende e o que viu à venda (um "caderninho" de preços). Pode comentar "Vi sementes na loja do Pierre". **Não compra.** | **a lavoura nova** com sementes do baú (seção 2a), começando pelo que o Cobre observou; e **resolve um problema local** com o que já está no estoque: um objetivo, uma área, poucas etapas. Mostra o que vai gastar do estoque. |
| **Ouro** | Parceiro | **decide comprar**: usa o caderninho do Ferro, compara preços entre as lojas e compra dentro de um plano aprovado | **combina tarefas num projeto** com etapas e manutenção. Mostra o custo **e o retorno estimado**. |
| **Irídio** | Parceiro | planeja pensando na estação e no ano | **planeja por fases**, com duas opções de orçamento; pode apresentar uma fase primeiro e deixar as outras para depois |

## 2a. A lavoura nova do Ferro (decisão do usuário, 2026-12-11)

A primeira proposta de todas, e a menor. Testa o ciclo "perceber → propor → mostrar → ✔ ou ✖ → aprender" sem dinheiro e sem obra.

**Primeiro foi testada no Cobre, como lavourinha 3×3** (2026-12-11). No teste ele escolheu lugares "nada a ver", e o usuário decidiu:
- **Fica com o Ferro.** Ele tem capacidade para arar mais, e você pode **trocar o lugar e o tamanho**: clica num canto e arrasta até o outro, como na marcação da área, e ele ara o retângulo inteiro.
- **O Cobre só observa e guarda.** Ao ver você arar, ele anota como era o lugar (perto da lavoura, perto da água, no caminho) comparado com o chão em volta que você podia ter arado, e à noite o tamanho mais comum das suas lavouras. Não usa nada disso.
- **O Ferro começa do que o Cobre viu**, e não de pesos fixos. Depois os seus ✔ e ✖ ajustam.

O passo a passo abaixo é o do teste; no Ferro, o tamanho deixa de ser fixo em 3×3 (vem do que o Cobre viu e do retângulo que você arrastar).

**Escolher outro lugar (usuário, 2026-12-11):** além de ✔, ✖ e "Agora não", a pergunta tem "Quero escolher outro lugar". Abre a seleção, já com a ideia dele marcada; você clica e arrasta para pôr ou tirar quadrados e confirma em "Pronto, é aqui". Só fica **vermelho** o quadrado onde não dá para plantar (grama, pedra, objeto, planta já crescendo); ele não ara esse. Os outros ficam brancos. Ele ara todos os brancos e planta as sementes que tem; **a ordem de plantar é dele**, quadrado a quadrado, e os que sobrarem sem semente ficam arados esperando. (A ideia anterior, de contar as sementes na ordem de leitura e pintar de vermelho os que passam da conta, foi deixada de lado pelo usuário no mesmo dia.) A lavoura que você aprova não conta no limite de arar por dia. O que você marcou ensina: o que seu lugar tinha de melhor que o dele passa a pesar mais, e o tamanho que você marcou vira o tamanho da próxima ideia.

1. **Quando ele propõe:** há no baú (sem "não mexa") pelo menos **9 sementes** de um cultivo que cresce nesta estação; a terra arada vazia não comporta essas sementes; ele já sabe arar e plantar; e ainda não propôs nada hoje (`PlotProposalsPerDay` = 1).
2. **Onde ele escolhe** um 3×3 em que os 9 quadrados podem ser arados, dentro da fazenda e fora do "não mexa". Prefere, pelo que aprendeu de você:
   - perto de onde você planta (a memória dos tiles de lavoura);
   - perto da água;
   - fora dos caminhos que você faz (as trilhas e rotas que ele guardou);
   - longe dos lugares que você recusou.
3. **Como mostra:** vai para o lado do 3×3 e chama você (balão "chamando"). Os 9 quadrados ficam destacados em verde enquanto a ideia está de pé. Você fala com ele e responde:
   - **✔ Pode plantar aí:** ele pega as sementes no baú, ara, planta, e a lavourinha passa a ser lavoura como as suas (rega e colhe);
   - **✖ Aí não:** aquele lugar vira "não" e ele não propõe perto dali de novo;
   - **Agora não:** guarda a ideia para outro dia, sem contar como recusa.
4. **O que ele aprende:** cada ✔ e cada ✖ muda o peso que ele dá a cada preferência do item 2. Por exemplo, se você só aprova lugares colados na sua lavoura, a distância dela passa a pesar mais. **Ele sempre pergunta antes de abrir lavoura nova**, por mais ✔ que tenha recebido.

## 2. Projetos por tier

| Projeto | O que é | Tier |
|---|---|---|
| **Trecho de caminho** | caminho de pedra ligando a casa à saída (ou outro trajeto que você faz todo dia). Inteiro se for simples; se cruzar áreas ocupadas ou exigir tirar coisas, propõe só um trecho | Ferro |
| **Canteiro** | plantação pequena (uns 9 a 20 tiles) de um cultivo que ele já conhece | Ferro |
| **Cerca** | cerca em volta de uma plantação existente | Ferro |
| **Mudas e caixas de abelha** | algumas mudas de árvore comum, poucas caixas de abelha | Ferro |
| **Plantação** | a plantação da estação: maior, sementes compradas, aspersores que o jogador já tem, colheita indo para um baú aprovado. Exemplo: mirtilo no verão, que produz de novo e pede regar e colher até o fim da estação | Ouro |
| **Covos** | alguns covos num ponto de pesca conhecido. Fica no Ouro porque não acaba na instalação: tem isca e coleta todo dia | Ouro |
| **Pomar compacto** | poucas árvores frutíferas. A prévia marca onde vai cada árvore **e** os 8 tiles em volta que precisam ficar livres para ela crescer | Ouro |
| **Fileira de máquinas** | barris ou potes de conserva com abastecimento | Ouro |
| **Pomar grande** | pomar em blocos, com acessos | Irídio |
| **Ampliação de lavoura** | plantação grande com mais de um cultivo, irrigação e entrega a um baú, em fases | Irídio |
| **Reorganizar um setor** | campo, caminhos e cerca juntos | Irídio |

**Os projetos do Ferro usam só o que está no estoque** (decisão do usuário, 2026-12-11): ele ainda não compra. Comprar começa no Ouro.

**Pilar 4 (Pertence ao Vale):** o golem só usa itens que o jogador já desbloqueou (aspersores, covos, máquinas). Ele nunca antecipa o que o jogo ainda não deu.

## 3. Como a proposta chega

1. O golem vem até você e avisa que tem uma ideia (balão próprio).
2. **A prévia só abre se você quiser ver.** Nesse momento, a câmera vai até o local e destaca no chão os tiles que vão mudar: verde para o que entra, vermelho para o que sai (como na marcação da área). No pomar, marca também os tiles que precisam ficar livres.
3. A caixa de diálogo mostra:
   - o que ele vai fazer;
   - o que sai do estoque (baús sem carimbo);
   - o que vai comprar, em qual loja, e o **teto em ouro**;
   - a **manutenção**, separada (isca dos covos, rega da plantação);
   - no Ouro e no Irídio, o **retorno estimado**.
4. Três respostas:
   - **✔ verde:** aprova **exatamente aquela versão**;
   - **✖ vermelho:** recusa, com motivo **opcional**;
   - **Ver depois:** guarda a ideia, sem contar como recusa.

## 4. O motivo do ✖

O motivo nunca é obrigatório. Cada motivo ensina uma coisa e faz o golem voltar, mais tarde, com uma versão melhor:

| Motivo | O que ele aprende | Com o que ele volta |
|---|---|---|
| **Muito caro** | baixa o teto de gasto para esse tipo de projeto | uma versão menor, ou que aproveita o estoque |
| **Não vale a pena** | baixa a prioridade **desse tipo de projeto** (não da atividade inteira) | outro tipo de projeto |
| **Não gostei do visual** | aquele formato ou material vira "não" | outro material ou outro desenho |
| **Não quero aqui** | aquele lugar vira "não" para projetos | o mesmo projeto em outro lugar |
| **Sem motivo** | nada (não inventa uma preferência para o jogador) | ideia arquivada |

**Um "não" nunca deixa o golem triste** (seção 6). Ele ensina sobre orçamento, gosto e lugar, e só.

## 5. Comprar dentro de um plano aprovado

A escala de risco passa a ter uma exceção para comprar (`action-risk-and-stamp.md`, risco 5):

- O golem **só compra** o que está num plano aprovado: **item, quantidade, loja e teto em ouro** definidos na prévia.
- **Comprar também é uma atividade aprendida** (CD, 2026-12-05): ele só compra numa loja onde já viu você comprar. Os primeiros passeios do Ferro, seguindo você, são onde isso acontece; quem compra é o Ouro (decisão do usuário, 2026-12-11).
- Se o preço passar do teto, faltar estoque na loja ou algum tile do plano ficar bloqueado, ele **pausa e avisa** em vez de improvisar.
- Aprovar um projeto **não libera** tiles nem baús com o carimbo "Não mexa".
- **Vender continua proibido, sempre** (anti-pilar).

## 6. Ânimo e gostos (o "índice de felicidade", lapidado)

Não é uma moeda que se ganha e se gasta. São duas coisas separadas:

**Ânimo** (muda ao longo do dia):
- **sobe:** concluir uma atividade de que gosta, ter tempo de lazer, conversar com o jogador, uma proposta aprovada;
- **desce:** ficar travado, acumular esforço sem descanso;
- **descanso na casa recupera.**
- **Não desce** por recusa, nem por repetir a mesma tarefa (uma fazenda de uma cultura só é um jeito legítimo de jogar). Variedade só conta como bônus no lazer.
- **Efeito:** muda o jeito, nunca a capacidade. Animado, anda um pouco mais rápido e propõe mais; desanimado, hesita mais e propõe menos. Ele nunca foge, nunca para de trabalhar e nunca estraga nada.

**Gostos** (formam-se devagar, por atividade):
- crescem quando ele faz bem uma atividade e quando você o elogia logo depois dela;
- funcionam como **desempate**: entre duas tarefas válidas e igualmente urgentes, ele começa pela que gosta;
- escolhem o que ele faz no **lazer** e que **tipo de projeto ele propõe** (um golem que gosta de pescar propõe covos);
- ele ainda faz o trabalho necessário, e **não ganha uma habilidade nova só por gostar** dela.

O gosto é o que liga as duas ideias: cada golem vira uma personalidade a partir do que você ensinou e elogiou (Pilar 2, *Mentes Visíveis*).

## 7. Hábitos do jogador

Para propor a partir de hábitos, o golem precisa notar o que você faz todo dia **mesmo quando não está te seguindo**: por onde você anda (um mapa de calor dos tiles), onde você para, o que você repete. É barato de registrar e fica no save do mod. Ele só usa esse registro para **propor**, nunca para agir sozinho. **Exceção declarada à regra S9 do Modo Seguir** ("ver alguém trabalhar de longe não ensina"): os hábitos servem só para propor, **nunca liberam uma atividade** e nunca viram exemplo de estilo.

## 8. Primeiro recorte (depois do Vertical Slice)

O **trecho de caminho de pedra do Ferro, só com materiais que já estão no estoque**, sem compra e sem passeio. Ele testa o ciclo inteiro que torna a ideia especial:

perceber um hábito → propor algo útil → mostrar no mapa → ouvir o ✔ ou o ✖ com motivo → voltar com uma versão melhor.

Depois entram, nesta ordem: a licença do Cobre para completar a sua lavoura, os passeios do Ferro pelo Vale, a compra do Ouro dentro do plano e os projetos maiores.

## Tuning knobs

| Knob | Valor inicial | Faixa segura | O que afeta |
|---|---|---|---|
| `ProposalsPerWeek` | 2 | 0 a 7 | quantas ideias cada golem traz por semana (o ânimo ajusta para mais ou menos) |
| `PlotProposalsPerDay` | 1 | 0 a 3 | quantas lavouras novas o Ferro propõe por dia (seção 2a) |
| `FarmProposalsPerWeek` | 4 | 1 a 14 | teto de ideias **da fazenda toda** por semana, para muitos golens não virarem uma caixa de entrada para administrar (CD, 2026-12-05) |
| `HabitDays` | 5 | 3 a 14 | em quantos dias um trajeto precisa se repetir para virar um hábito |
| `IronCostCap` | 1.000g | 0 a 5.000g | o maior valor de estoque que um golem de Ferro propõe gastar num projeto (ele não compra) |
| `GoldCostCap` | 10.000g | 1.000 a 50.000g | o maior custo de um golem de Ouro |
| `RetryDays` | 3 | 1 a 14 | quanto tempo depois de um ✖ ele volta com a versão nova |

## Em aberto

- **OQ-P1:** o passeio pelo Vale é visível (o golem andando na cidade) ou simulado (ele some por um tempo e volta com o caderninho)? Visível é mais mágico; simulado é bem mais barato.
- **OQ-P2:** onde fica o dinheiro da compra: sai do jogador na hora do ✔, ou o golem leva só o teto e devolve o troco?
- **OQ-P3:** como o elogio acontece (uma opção "Bom trabalho!" no diálogo, um presente, ou os dois)?
- **OQ-P4:** no co-op, quem aprova a proposta: o dono do golem, o host, ou qualquer jogador?
- **OQ-P5:** golens ensinando golens (um golem experiente demonstrando para um novo) entra junto com este sistema ou fica para depois?
- **OQ-P6:** o caderninho de preços aparece para o jogador (como um diário do golem) ou só serve por dentro?
- **OQ-P7 (CD, 2026-12-05):** ligar cada tier a um marco do jogo vanilla (Pilar 4). A plantação do Ouro, que rega e entrega a colheita num baú, faz quase o que as cabanas de Junimo fazem: não pode chegar antes delas. Quais marcos?
- **OQ-P8 (usuário, 2026-12-11), resolvida no mesmo dia:** a lavoura nova com sementes do baú é do Ferro (seção 2a); o Cobre só observa como você ara.
