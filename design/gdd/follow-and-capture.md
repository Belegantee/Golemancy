# Follow & Capture

> **Status**: In Design
> **Author**: Christian + Claude
> **Last Updated**: 2026-12-03
> **Last Verified**: 2026-12-03
> **Implements Pillar**: Ensinado por Mim (principal); Mentes Visíveis; Pertence ao Vale
> **Sistemas**: 10 Modo Seguir · 11 Observação de ações · 12 Sessão de demonstração
> **Creative Director Review (CD-GDD-ALIGN)**: **CONCERNS (accepted) 2026-12-03** — (1) o sinal de Seguir é um comando, e não reconhecimento aprendido: exceção ao Pilar 1 decidida pelo usuário, escrita em F1 e na Player Fantasy, com FC-OQ-7 para depois do MVP; (2) o uso do regador com carga não gera exemplo de estilo (S2d), o que pode afinar o Pilar 1 no meio do jogo: FC-OQ-10. Pilar 2 (o "!", quem ensinou), Pilar 4 (botão de ação, emotes e HUD vanilla) e o antipilar "NOT vender, nunca" (a caixa de envio nunca é observada) estão atendidos por regras, e não só pelo texto da fantasia. Feita na própria sessão de autoria (o skill não chama agentes); a `/design-review` numa sessão nova deve re-carimbar.

## Summary

Follow & Capture é por onde todo ensino entra no golem: o jogador fala com o golem para ele segui-lo (Modo Seguir), a máquina percebe quando esse jogador rega, colhe, enche o regador ou guarda itens num baú (observação), e o anfitrião confere cada ação e a transforma em liberação da atividade, exemplo de estilo, imitação ao lado e treino do andar (sessão de demonstração). Para o jogador, é o momento "ele me viu": uma vez basta, o golem mostra que aprendeu e só aprende o que alguém que ele seguia fez de verdade. Existe porque o golem nasce em branco, e sem esta porta nada do que ele faz teria vindo de alguém.

> **Quick reference** — Layer: `Feature` · Priority: `MVP` · Key deps: `Brain Decision Contract (3, 14–16), Locomotion (7), Golem Entity (5), Mod Foundation (1); provisórias: Work Loop (17), Learning Pipeline (18), Area (8)`

## Overview

Este documento é a porta por onde todo ensino entra no golem. São três sistemas que trabalham juntos:

- **Modo Seguir (sistema 10):** o jogador fala com um golem (o botão de ação do Stardew) e o golem passa a segui-lo; falar de novo desliga. Enquanto segue, o golem anda atrás da pessoa com a sua rede de passo (`locomotion.md`, L8) e **olha** o que ela faz. Só o que acontece com o golem seguindo ensina.
- **Observação de ações (sistema 11):** cada máquina percebe quando o seu jogador local **regou**, **colheu**, **encheu o regador** ou **guardou itens num baú**. Não há evento do SMAPI para essas ações, então a observação compara o mundo a cada tick e exige uma prova no próprio jogador (o regador perdeu água, o item entrou na mochila), como validado no Spike 1. O anfitrião confere cada ação contra um **diário curto de mudanças** do mundo e decide quem fez o quê.
- **Sessão de demonstração (sistema 12):** junta, para cada golem que seguia a pessoa, a ação validada com o resto: chama o **casador** do contrato para achar o candidato correspondente, emite `Demonstrated(golemId, activity, demonstratorId)` na primeira vez (o golem passa a poder fazer a atividade), entrega o exemplo ao aprendizado (18), pede a imitação ao lado (17) e grava os passos de quem é seguido, fechando os **trechos** que treinam a rede de passo (`locomotion.md`, L7a).

O jogador sente esses sistemas diretamente: é aqui que ele chama o golem, mostra o trabalho e vê o golem perceber. Sem eles, o golem nasce em branco e nunca sai do em branco (contrato, regra 5a): nenhuma atividade é liberada, nenhum exemplo de estilo existe e o andar nunca melhora. Por isso a regra mais importante deste documento é de confiança: **na dúvida, ninguém ensina**. Uma ação que o anfitrião não consegue confirmar (quem fez, quando, com qual golem seguindo) é descartada e contada, e nunca vira liberação ou exemplo.

## Player Fantasy

**"Vem comigo, olha como eu faço."** Você fala com o golem novo, ele levanta a cabeça e vem atrás de você, desajeitado. Você para no canteiro e rega o primeiro tile. O golem para também, olha para a sua mão, e um "!" aparece em cima dele: ele viu. No passo seguinte, ele mesmo tenta regar o tile do lado, meio sem jeito. Você não abriu menu nem escolheu regra; você só fez, com ele olhando. *"Toda habilidade de um golem nasce de algo que você mostrou a ele."* (Pilar 1, *Ensinado por Mim*)

O sentimento-alvo é o **orgulho de professor** do art bible (2.2, "Ensino (Modo Seguir)": o jogador se sente observado com admiração). Três coisas sustentam esse momento, e o resto do documento existe para que sejam verdade:

- **Ele percebe na hora, e só o que ele viu.** O "!" vem logo depois do seu gesto, e só para o golem que estava te seguindo. Um golem do outro lado da fazenda não aprende nada (regras S2 e O6).
- **Ensinar é de propósito, mas não é cerimônia.** Seguir já é o sinal de que você quer ensinar; dentro dele, uma única vez basta (decisão do usuário, Open Question 16 do contrato). Um gesto sem querer ainda ensina, mas você vê que ensinou (aviso na tela) e pode mandar esquecer no menu (contrato, `Revoked`).
- **O golem nunca aprende o que ninguém mostrou a ele.** Uma ação que o jogo não consegue atribuir com certeza a quem o golem segue não ensina (regra O6). O golem nunca aprende uma atividade que ninguém mostrou: nem com a chuva, nem com um aspersor. (Revisão de 2026-12-05, Pilar 1: a partir do Cobre ele cresce sozinho **a partir do que aprendeu**, por prática, observação do Vale, combinação e os vereditos do jogador; nenhum desses caminhos cria uma atividade nova. Golens ensinando golens por demonstração é OQ-P5 de `golem-proposals-and-mood.md`.)

Em co-op, a mesma fantasia se estende: o seu amigo pode ensinar o seu golem, e você vê quem ensinou ("Pedrinho aprendeu a regar vendo Ana"). Se você não quiser, uma opção do anfitrião desliga isso (decisão do usuário, Open Question 22 do contrato). *(Pilar 2, Mentes Visíveis: o aprendizado aparece no comportamento, e o crédito é visível.)*

**O que esta fantasia não promete:** que o golem **reconheça sozinho** que você quer ser seguido. O Pilar 1 diz que "ele reconhece se você quer que ele siga"; no MVP, o sinal é falar com ele (decisão do usuário, Open Question L1 da locomoção). Isso é uma **exceção consciente ao Pilar 1**, registrada como tal (regra F1), e o reconhecimento aprendido fica para depois do MVP (Open Questions).

## Detailed Design

### Core Rules

As regras usam três prefixos: **F** para o Modo Seguir (10), **O** para a observação (11) e **S** para a sessão de demonstração (12). "Anfitrião" é a máquina do jogador principal; tudo o que muda o estado dos golens roda nele (contrato, Multiplayer). Todos os tempos são ticks contados no anfitrião. Há dois relógios: os **temporizadores do golem** (`longe_ticks`, `fora_ticks`) congelam quando o relógio do jogo para no anfitrião (contrato, States and Transitions); o **diário, o histórico de Seguindo e as idades dos eventos** usam o contador de ticks de atualização do anfitrião (um por `UpdateTicked`), que continua correndo na pausa, porque no jogo solo o menu do baú para o relógio e guardar no baú tem de continuar ensinando (Edge Cases, caso 1).

#### Parte A: Modo Seguir (sistema 10)

**F1. Ligar: falar com o golem** (decisão do usuário, Open Question L1 da locomoção).
- O jogador aperta o **botão de ação** (o mesmo de falar com um NPC; no controle, o botão A) apontando para um golem a até `follow_interact_range` (1) tile de distância (Chebyshev, como falar com um NPC). Como o golem é uma entidade própria do mod (Spike 2), quem detecta o clique é o mod, pelo tile do cursor ou pelo tile em frente ao jogador; a forma exata (evento de botão do SMAPI, tile de pegar do cursor) é a conferir no código, regra "não chutar API".
- Se o golem pode seguir (F2), ele entra em **Seguindo** atrás desse jogador na hora; a resposta visível está em Visual/Audio. Se não pode, ele recusa (F2) e nada muda.
- Apertar de novo no mesmo golem desliga (F4).
- **O botão de ação fica reservado ao Seguir.** O menu do golem (sistema 25) precisa de outro gesto; qual é fica para o 25 e para o `/ux-design` (Open Questions).
- **Exceção consciente ao Pilar 1:** o Pilar 1 diz que o golem "reconhece se você quer que ele siga". No MVP, ele não reconhece: obedece a um sinal. O que é aprendido continua sendo **como** ele segue (a rede de passo, `locomotion.md` L8) e o que ele aprende vendo. O reconhecimento aprendido fica para depois do MVP (Open Questions, FC-OQ-7).

**F2. Quem pode ligar e quando o golem recusa.**
- **Qualquer jogador** pode fazer um golem segui-lo (decisão Q3: qualquer jogador ensina, com crédito ao mestre), **a menos que** o anfitrião tenha desligado a opção `others_can_teach` (S7). Com ela desligada, só o mestre do golem (o anfitrião, no MVP) liga o Seguir.
- O golem **recusa** (motivo para o sistema 22; nenhuma mudança de estado):
  - `NotAllowed`: `others_can_teach` desligada e quem pediu não é o mestre;
  - `FollowingOther`: ele já segue outra pessoa e quem pediu não é essa pessoa nem o mestre (o mestre pode **tomar** o golem: ele passa a seguir o mestre, F4 e F8);
  - `StepNetFault`: a rede de passo dele está em Falha (contrato, States and Transitions; `locomotion.md` L9).
- Vindo de **qualquer** outro estado, ele aceita (contrato, tabela de estados, linha Seguindo): ocioso, Recuo, Travado, SemTrabalho, Esperando, **Perdido** (ser levado é treino, `locomotion.md` L7) ou Falha da rede de ação. Se estava executando uma ação, ela termina com `Interrupted` e a reserva do tile é solta antes de entrar em Seguindo.

**F3. Um golem segue uma pessoa por vez; uma pessoa pode ser seguida por vários golens.** Não há teto de golens seguindo a mesma pessoa no MVP. Cada golem decide os próprios passos (`locomotion.md`, L8) e cada um aprende com o que viu (contrato, caso 21b).

**F4. Desligar.** O Seguir de um golem termina no primeiro destes:
1. a pessoa seguida aperta o botão de ação nele;
2. o **mestre** aperta o botão de ação nele (mesmo que ele siga outra pessoa: então ele passa a seguir o mestre; é uma saída seguida de uma entrada no histórico, F8);
3. fim do dia, dormir ou salvar (contrato, States and Transitions);
4. a pessoa seguida se desconecta;
5. a rede de passo entra em Falha (`locomotion.md`, L9);
6. ele ficou para trás tempo demais (F5, `FellBehind`);
7. a pessoa ficou fora do mapa tempo demais (F5, `PersonAway`);
8. `others_can_teach` foi desligada enquanto ele seguia alguém que não é o mestre (S7);
9. o golem é removido.

Ao sair, o golem vai para **Pedida** com uma fotografia nova (contrato). Se estava imitando (contrato, regra 11a), a imitação termina com `Interrupted`. A saída gera um motivo (`Toggled`, `TakenByTeacher`, `DayEnd`, `Disconnected`, `StepNetFault`, `FellBehind`, `PersonAway`, `TeachingDisabled`, `Removed`) para o histórico (F8) e para o sistema 22.

**F5. Ficar para trás e a pessoa sumir.** O golem não sai da fazenda no MVP (`locomotion.md`, L2) e **nunca** é teleportado nem levado pela busca global (condição C2 do diretor criativo).
- **Longe:** se a distância de Manhattan entre o golem e a pessoa seguida passa de `follow_leash_tiles` (12), o golem continua tentando segui-la (a rede de passo continua decidindo) e um contador `longe_ticks` sobe a cada tick (Formula FC4). Ele zera quando a distância volta a no máximo `follow_leash_tiles`. Ao chegar a `follow_giveup_ticks` (1.800, 30 s), o Seguir termina com `FellBehind`. O contador não sobe durante uma imitação (o golem está trabalhando ao lado, de propósito) nem quando a pessoa está em outro mapa (abaixo).
- **A pessoa em outro mapa** (entrou em casa, saiu da fazenda, foi para a estufa): o golem fica parado no lugar, olhando para a saída que ela usou, sem decisões de passo (não há alvo no mapa dele; `locomotion.md` L8). Um contador `fora_ticks` sobe a cada tick (FC5). Se ela volta à fazenda antes de `follow_away_ticks` (3.600, 1 min, cerca de 1 h 26 min de jogo), ele volta a segui-la, **sem** sair de Seguindo (o histórico não muda). Se não volta, o Seguir termina com `PersonAway`. A troca de mapa também interrompe o trecho de passos em gravação (S5; `locomotion.md` L7a).

**F6. O golem segue mesmo com a pessoa parada.** Seguir não depende de a pessoa andar; perto dela, a rede de passo aprendeu a ficar parada (`lead_close`, `locomotion.md` L3 e L8).

**F7. Imitar sem sair de Seguindo.** Durante o Seguir, o golem pode tentar ao lado o que a pessoa acabou de fazer (contrato, regra 11a). Quem pede é a sessão (S2e); quem executa é o loop de trabalho (17). A imitação é um sub-estado de Seguindo e não muda o histórico (F8).

**F8. O histórico de Seguindo** (anfitrião; exigido pela seção Multiplayer do contrato).
- Para cada golem, o anfitrião guarda os **intervalos** em que ele seguiu alguém: `(seguido, t_entrada, t_saída, motivo)`, com `t_saída` vazio enquanto o intervalo está aberto. Uma tomada pelo mestre fecha um intervalo e abre outro no mesmo tick. Imitar e ficar parado esperando a pessoa voltar de outro mapa **não** abrem nem fecham intervalos.
- **A pergunta** que o histórico responde é `SeguiaEm(golemId, playerId, t)`: verdadeira se existe um intervalo daquele golem com aquele jogador e `t_entrada ≤ t < t_saída` (um intervalo aberto vale até agora). A entrada conta, a saída não: uma rega no próprio tick em que o golem começou a seguir ensina; uma rega no tick em que ele parou, não.
- Um intervalo fechado é guardado por `observation_max_age_ticks` (contrato, 120) depois de `t_saída`, para julgar os eventos que chegam atrasados dos farmhands (contrato, AC-25f), e depois é apagado. Tudo é apagado no começo do dia. O histórico não vai para o save.

**F9. O que os clientes sabem.** O resumo por golem que o anfitrião manda aos clientes (contrato, Multiplayer) ganha o campo **`followedPlayerId`** (vazio quando ele não segue ninguém). Cada cliente usa esse campo para saber se o seu jogador local está sendo seguido (O1) e para a apresentação (22). O pedido de Seguir de um farmhand vai ao anfitrião por mensagem; o anfitrião decide (F2) e responde pelo resumo.

#### Parte B: Observação de ações (sistema 11)

**O1. Onde e quando observa.**
- A observação roda **em toda máquina**, para cada jogador **local**: no anfitrião e em cada farmhand, e uma vez por tela na tela dividida. O estado dela é **`PerScreen`** (regra O9).
- Ela só observa ações feitas **no mapa da fazenda** (o golem não sai da fazenda no MVP; a estufa e outros mapas ficam para o sistema 38).
- Ela só **envia** eventos enquanto o jogador local está sendo seguido: desde o momento em que ele próprio pede o Seguir (F1, antes mesmo da resposta do anfitrião), enquanto o resumo diz que algum golem o segue (F9) e por mais `observation_max_age_ticks` depois que o último golem deixou de segui-lo. Fora disso, ela não gasta rede nem processamento.

**O2. Os quatro tipos observados e a prova de cada um** (Spike 1: cada ação precisa de uma prova própria no jogador; sem ela, a mudança é "sem dono").

| Tipo | Atividade (contrato, 5a) | Mudança no mundo | Prova no jogador local |
|---|---|---|---|
| `Water` | A1 | um tile de cultura passou de **seco a molhado** | o regador do jogador **perdeu água** |
| `Harvest` | A2 | uma cultura **madura** foi colhida (o tile tinha cultura madura e deixou de ter, ou voltou ao estágio de rebrota) | o **item da colheita entrou** no inventário (o SMAPI avisa um tick depois) |
| `Refill` | A1 | **nenhuma** (a água não muda) | o regador **ganhou água**, com o jogador virado para um tile de água a até 1 tile |
| `Store` | A3 | itens **entraram num baú** comum que um jogador colocou | os **mesmos itens** (id, qualidade, quantidade) **saíram** do inventário, com **esse baú aberto** pelo jogador local |

- **Nunca observados** (nenhum evento é criado): a caixa de envio e a minicaixa de envio (o golem nunca vende, contrato regra 6), a geladeira, o baú Junimo, o coletor automático e os baús especiais de outros mods (contrato, regra 6a, "Quais baús"). Pôr itens neles com o golem seguindo não ensina nada.
- **Regar um tile já molhado não é observado:** não há mudança de seco a molhado, então nada prova a ação para o anfitrião (O6). Consequência aceita: num dia de chuva, A1 não pode ser ensinada (não há tile seco). Isso é coerente com "na dúvida, ninguém ensina".
- **Riscos de API** (a conferir antes da história): `Store` **não foi testado no Spike 1** (o spike testou vender); o evento de baú do SMAPI, a leitura do regador e a forma da colheita com foice entram nas Open Questions.

**O3. Casar a mudança com a prova** (Spike 1, aprendizado 1: o SMAPI avisa a mudança de inventário um tick depois da mudança no mundo).
- Cada mudança no mundo e cada prova no jogador entram numa **fila de pendentes** com o tick local em que foram vistas. Elas casam **nos dois sentidos** (a prova pode vir antes ou depois da mudança) se são do mesmo tipo, são compatíveis (o mesmo tile ao alcance do jogador, o mesmo item, o mesmo baú) e estão a até `evidence_window_ticks` (6) ticks uma da outra (Formula FC2).
- Uma pendente sem par depois de `evidence_expiry_ticks` (12) ticks vai para **sem dono**: é contada e nunca ensina.
- **Regador melhorado com carga** (um uso molha vários tiles): uma prova casa com **todas** as mudanças de seco a molhado do mesmo tick dentro do alcance da ferramenta (FC1), e o evento sai marcado `charged = true`, com a lista de tiles.

**O4. O evento de ação observada** (exigido pelo contrato: "cada ação observada com um id único e o tick em que aconteceu").
- **Id:** `eventId = (playerId, sessionNonce, seq)`. `sessionNonce` é um número sorteado por cada máquina quando o jogador local entra no mundo; `seq` começa em 1 e soma 1 a cada evento daquele jogador, e nunca se repete na mesma conexão. Assim, um farmhand que sai e volta não reaproveita ids.
- **Campos:** `eventId`, `localTick` (o tick da máquina que viu; **só serve para ordenar** os eventos daquele jogador, nunca para julgar idade), tipo, alvo (o tile; para `Refill`, o tile de água tocado; para `Store`, o id e o tile do baú), itens (`Harvest`: o item colhido; `Store`: a lista de pilhas), o tile e a direção do jogador no momento, o regador antes da ação (água e capacidade, para o bloco de estado do demonstrador, contrato 5a) e `charged` com a lista de tiles.
- **Para onde vai:** os eventos dos jogadores locais do anfitrião entram direto na validação (O6). Os de um farmhand vão **só ao anfitrião** por `Helper.Multiplayer.SendMessage`.

**O5. O diário de mudanças do anfitrião** (exigido pela seção Multiplayer do contrato, "A mudança que o anfitrião viu").
- Enquanto pelo menos um golem está em Seguindo (e por mais `observation_max_age_ticks` depois), o anfitrião compara a fazenda a cada tick e anota no diário toda mudança dos tipos de O2: tile de seco a molhado, cultura madura colhida, itens que entraram num baú. Não há evento do SMAPI para regar e colher, então o diário é feito por **comparação de estado** (como no Spike 1); para os baús, o evento de inventário de baú do SMAPI, se ele valer para baús mexidos por farmhands (a conferir, Open Questions).
- **Cada entrada:** `changeId`, `t_mudança` (o tick do anfitrião em que ele viu a mudança), tipo, alvo, o **estado antes** (o tile estava seco; a cultura estava madura e o item que daria; o conteúdo do baú antes), o **autor** e o **uso** (o `eventId` que a usou, ou nenhum).
- **O autor** é um de: `Golem(golemId)`, `Player(playerId)`, `Game` ou ainda vazio. O loop de trabalho (17) **declara** cada mudança que um golem vai fazer antes de fazê-la, então o diário a marca `Golem` no mesmo tick; mudanças de golem **nunca** casam com evento de jogador. Uma mudança vira `Player(p)` quando um evento de `p` a usa (O6). As que ninguém usa até sair do diário são do jogo ou sem dono, e não importam.
- **O começo do dia não entra:** a rega dos aspersores e a chuva acontecem antes do diário começar (ele começa vazio a cada dia).
- Uma entrada sai do diário `observation_max_age_ticks` depois de `t_mudança`.

**O6. Validar uma ação no anfitrião.** Toda ação observada, do anfitrião ou de um farmhand, passa por estas checagens, nesta ordem. A primeira que falha descarta o evento com o motivo entre parênteses, e o descarte é **contado** no log de aprendizado (contrato, Multiplayer):
1. **Duplicata** (`Duplicate`): o `eventId` já foi visto.
2. **A mudança correspondente** (`NoChange`): o diário precisa ter uma mudança do mesmo tipo e alvo (o mesmo tile; a mesma cultura e item; o mesmo baú e itens), **ainda não usada** e **não feita por golem**. Se ainda não há, o evento **espera** (FC3); se ela não aparece a tempo, é descartado. `Refill` não tem mudança no mundo e segue a regra O7.
3. **A idade** (`TooOld`): a mensagem tem de chegar até `observation_max_age_ticks` depois de `t_mudança` (FC3). O relógio do farmhand nunca é usado para isso.
4. **A autoria** (`AuthorUnclear`): para um evento do **próprio anfitrião** (um jogador local, inclusive na tela dividida), a prova local já mostra quem fez, e esta checagem passa. Para um evento de **outra máquina**, o anfitrião aplica a regra de alcance (FC1): em `t_mudança`, a cópia que ele tem da posição do remetente estava ao alcance da ferramenta (ou ao lado do baú), e **nenhum outro jogador** estava. Golens perto não contam.
5. **Marca a mudança como usada** pelo `eventId` e o autor vira `Player(remetente)`. Dois eventos para uma única mudança: só o primeiro passa.
6. **Quais golens** (`NotFollowed`): o conjunto `G` dos golens com `SeguiaEm(g, remetente, t_mudança)` verdadeiro (F8). Para cada golem cujo mestre não é o remetente, com `others_can_teach` desligada, ele sai do conjunto (`TeachingDisabled`). Se `G` fica vazio, o evento é descartado. Senão, ele é entregue **uma vez** à sessão de **cada** golem de `G` (S2), em ordem crescente de `golemId`.

A ação é **validada uma vez**, por mais golens que a vejam (contrato, caso 21b).

**O7. Encher o regador (`Refill`), que não muda o mundo.**
- **Jogador local do anfitrião:** a prova local basta; `t_mudança` é o tick em que o regador encheu.
- **Farmhand:** o diário do anfitrião (O5) ganha um quinto tipo de entrada, **"o regador de `p` encheu"**, anotado quando a água do regador na cópia que o anfitrião tem do inventário de `p` sobe; o alvo da entrada é o tile de água em frente a `p` naquele tick. Com isso, o `Refill` de um farmhand passa pelas mesmas checagens de O6: a mudança correspondente (passo 2), a idade (passo 3) e a autoria, que aqui é imediata, porque o regador é de `p`. **Se o anfitrião não consegue ler** o regador de um farmhand (a conferir, Open Questions), essa entrada nunca existe e os `Refill` de farmhands são descartados (`Unverifiable`). O efeito é pequeno: um farmhand ainda libera A1 regando; só os exemplos de encher deixam de vir dele.

**O8. Os últimos tiles do demonstrador** (contrato, regra 5a: "o anfitrião guarda isso por jogador").
- O anfitrião guarda, **por jogador**, a lista do dia das ações de tile validadas (`Water` e `Harvest`), com `t_mudança` e o tile. "Os dois últimos tiles em que o demonstrador agiu antes de uma ação" são as duas entradas mais recentes com `t_mudança` **menor** que o da ação. Assim, um evento de farmhand que chega fora de ordem ainda usa a ordem certa.
- Um uso com carga (`charged`) entra como **um** tile: o mais perto do jogador (empate: ordem de leitura).
- `Refill`, `Store` e as ações descartadas não entram (mesma regra do golem, contrato regra 10). A lista começa vazia a cada dia (`has_last = 0`).
- Ela vive no anfitrião, e não no `PerScreen`: é ele quem monta a fotografia do demonstrador.

**O9. O estado `PerScreen` da observação** (exigido pela seção Multiplayer do contrato). Por tela, cada máquina guarda: as duas filas de pendentes (O3), o `sessionNonce` e o `seq` do jogador local (O4), a última água do regador e a última foto do inventário (para achar as provas), o conjunto de golens que seguem o jogador local (vindo do resumo, F9) e até quando enviar eventos (O1). Nada disso é estado do mundo, nem vai para o save.

#### Parte C: Sessão de demonstração (sistema 12)

**S1. O que é uma sessão.** Uma sessão começa quando um golem entra em Seguindo e termina quando ele sai (F4). Ela guarda `sessionId`, `golemId`, o **mestre** do golem (`teacherId`), quem ele segue (`demonstratorId`), `t_início` e `t_fim`. Uma tomada pelo mestre fecha uma sessão e abre outra. Uma pessoa com três golens seguindo tem **três sessões**, que compartilham a mesma gravação de passos (S5).

**S2. O que a sessão faz com uma ação validada.** Para cada golem que recebeu a ação (O6, passo 6), em ordem crescente de `golemId`, no mesmo tick:
- **a. A fotografia do demonstrador** (contrato, regra 5a; condição C6 do diretor criativo). O anfitrião parte da fotografia atual do mundo e **desfaz** todas as mudanças do diário com `t ≥ t_mudança`, devolvendo cada alvo ao seu estado antes. Assim ele obtém o mundo de logo antes da ação, mesmo para um evento que chegou atrasado. Junta a posição do demonstrador em `t_mudança` (para um farmhand, a cópia do anfitrião; para um jogador local, a exata), os dois últimos tiles do demonstrador (O8), o regador do evento (O4) e a área do golem (S3).
- **b. O casador** (assinatura do sistema 18; contrato, Open Question 6). Ele gera, com essa fotografia e **sem** a máscara de liberação nem as travas de recurso do golem, os candidatos de todas as atividades do tier e procura o que corresponde à ação pela **chave por tipo** do contrato (`water` e `harvest` pelo tile; `refill` pela fonte de água; `haul` pelo baú). O resultado é um de: `Matched(candidato)`, `Pruned(candidato)` (legal, mas cortado pela poda), `NoMatch` ou `KindNotInTier`.
- **c. A liberação.** Se o resultado é `Matched` ou `Pruned` e a atividade (`Water` e `Refill` → A1; `Harvest` → A2; `Store` → A3) ainda não está liberada para este golem, a sessão emite **`Demonstrated(golemId, activity, demonstratorId)`** (contrato, regra 5a). Uma observação basta (S6). `NoMatch` não libera (contrato, caso 18). `KindNotInTier` não libera e gera o aviso "ainda não consegue aprender isso" (sistema 22); no MVP, os quatro tipos são do tier Pedra, então esse caso só aparece depois do MVP.
- **d. O exemplo de estilo.** Se o resultado é `Matched` ou `Pruned`, **o alvo está dentro da área do golem** e o uso **não** tem carga, a sessão entrega ao aprendizado (18) um registro `Demonstration`: os candidatos e o rótulo que o casador montou (contrato, regra 11, origem `Demonstration`), mais `sessionId`, `eventId`, `demonstratorId` e `t_mudança`. Se o alvo está fora da área, ou o golem ainda não tem área, ou o uso tem carga, **não há exemplo de estilo**: a ação vai para a inferência de área (20) como pista ("aqui alguém regou com este golem vendo"). Um uso com carga molha vários tiles de uma vez, então não mostra a **ordem** em que a pessoa rega, que é o estilo do MVP (contrato, Player Fantasy).
- **e. A imitação ao lado.** Se a atividade está liberada (inclusive se acabou de ser, no passo c), a sessão pede ao loop de trabalho (17) a decisão `ImitationBeside(tipo de ação)`, com o id da ação observada (contrato, regra 11a). O 17 decide se aceita (uma imitação por vez).
- **f. A marca de trecho.** A ação vira uma marca na gravação de passos de quem fez (S5), com o tile em que essa pessoa estava em `t_mudança`.

**S3. A área não impede a liberação; ela só filtra o exemplo** (decisão do usuário, 2026-12-03; muda uma frase da regra 5a do contrato).
- **Para liberar** (S2c), o casador **não** usa a área do golem: ele gera os candidatos no **mapa da fazenda inteiro**, com as travas de mundo de sempre (o alvo existe e é alcançável a partir do demonstrador). Assim, um golem recém-construído, que ainda não tem área, aprende com a primeira rega, e o ciclo "captura → candidatos → área → captura" do índice continua desfeito.
- **Para o exemplo de estilo** (S2d), o casador usa a área do golem, como na decisão do golem, porque as features de rank (contrato, regra 10) são calculadas sobre os tiles da área. Sem área, não há exemplo.
- A inferência e a proposta de área (20, 21) recebem as ações de S2d como pistas. O que um golem sem área faz depois de liberado (ele não tem candidatos fora da área) é do sistema 8 e do 20.

**S4. A ordem das ações.** As ações de um mesmo demonstrador são processadas na ordem em que são validadas. Uma ação de farmhand que chega atrasada é processada quando chega, com a fotografia e os últimos tiles do seu próprio `t_mudança` (S2a, O8). Uma liberação já feita nunca é desfeita por causa de uma ação que chegou depois.

**S5. A gravação dos passos de quem é seguido e o fechamento dos trechos** (exigido pelo `locomotion.md`, L7a).
- **Por pessoa, e não por golem:** enquanto pelo menos um golem segue o jogador `p`, o anfitrião grava os passos de `p` numa linha do tempo única, usada por todos os golens que o seguem. Cada passo segue as regras de L7a (o tile dos pés, `tile_settle_ticks`, as diagonais, `stay_label_ticks`) e guarda o que L7a manda guardar: tick, posição, rótulo, a memória dos últimos 20 passos, o passo anterior e a janela local da grade de (2·R_max + 1)² tiles com a versão da grade.
- **As marcas** na mesma linha do tempo, cada uma com o seu tick: `FollowStart(golemId)` e `FollowEnd(golemId)` (F8), `Action(t_mudança, tile do demonstrador)` (S2f), `LongStop(tile)` (o primeiro tick em que `p` completou `segment_stop_ticks` parado no mesmo tile) e `MapChange`.
- **Quem fecha os trechos é a sessão (12)**, e o aprendizado (18) só monta os exemplos (muda a frase "o aprendizado fecha os trechos" de L7a). A sessão de um golem recorta a linha do tempo no intervalo `[t_início, t_fim]` e aplica as regras de L7a: um trecho começa em `FollowStart`, na marca `Action` anterior ou no fim da `LongStop` anterior, e termina na **primeira** destas: `Action` (destino: o tile em que o demonstrador estava ao agir), `LongStop` (destino: o tile da parada) ou o fim da sessão (destino: o último tile de `p`). `MapChange` corta o trecho em curso, que é descartado. Os descartes por tamanho (`min_segment_steps`, `max_segment_steps`) são os de L7a e são contados.
- **Quando fecha:** a sessão espera `observation_max_age_ticks` depois de `t_fim` (FC6), porque uma ação de farmhand ainda pode chegar e virar marca `Action` dentro do intervalo. No `DayEnding`, tudo o que está aberto fecha na hora, e os eventos que chegarem depois são descartados (`TooOld`). Os trechos fechados vão para o aprendizado (18), com `sessionId` e `golemId`.
- **O destino de um trecho que termina numa ação** é o tile em que o demonstrador estava em `t_mudança`, porque é ali que ele ficou para agir; isso é o "ponto de ação" de L7a para quem ensina.
- **Teto:** no máximo `max_recorded_steps_per_player_day` (5.000) passos por jogador por dia (FC7). Passado o teto, os passos param de ser gravados (e são contados), e as marcas continuam, para as liberações e os exemplos de ação não dependerem dos passos.
- A gravação de um jogador é apagada depois que o aprendizado (18) consome os trechos, no treino da noite, e nunca vai para o save.

**S6. O aviso de ensino** (decisão do usuário, Open Question 16 do contrato: uma observação basta, com aviso).
- No tick do `Demonstrated`, o golem mostra que viu (emote "!" e olhar para quem ensinou; Visual/Audio). Uma mensagem curta do HUD vanilla aparece **na tela de quem ensinou** ("[golem] viu você regar.") e, se quem ensinou não é o mestre, **também na tela do mestre** ("[golem] aprendeu a regar vendo [jogador]."). Os textos vêm do `i18n`.
- O menu do golem (25) mostra a atividade como aprendida, com **quem ensinou** e a opção **esquecer** (`Revoked`, contrato regra 5a).
- Uma ação de uma atividade **já liberada** não gera mensagem nem "!": o golem só olha e, se puder, imita (S2e). Assim, o aviso significa sempre "aprendeu algo novo".

**S7. A opção do anfitrião "outros jogadores podem ensinar"** (decisão do usuário, Open Question 22 do contrato).
- `others_can_teach`, no `config.json` do jogador (`ModConfig`), padrão **ligada**. Só vale o valor do **anfitrião**.
- **Desligada:** só o mestre faz o golem seguir (F2, `NotAllowed`); um golem que segue alguém que não é o mestre para de seguir na hora (F4, `TeachingDisabled`); e o anfitrião descarta as ações de quem não é o mestre para aquele golem (O6, passo 6), por defesa.
- No MVP o mestre é sempre o anfitrião (contrato, Multiplayer), então "desligada" quer dizer "só o anfitrião ensina os golens".

**S8. Baú não marcado: o golem não pergunta** (decisão do usuário, Open Question 25 do contrato). A regra 6a do contrato fica como está: com A3, o golem guarda em qualquer baú permitido quando não há baú dos golens utilizável, e o aviso de primeiro uso sai depois, na tela do mestre. Este documento só observa o guardar do jogador (`Store`); ele não muda o consentimento dos baús.

**S9. Só quem é seguido ensina.** Uma ação de um jogador que nenhum golem seguia em `t_mudança` nunca libera nada e nunca vira exemplo (O6, `NotFollowed`). Ver alguém trabalhar de longe não ensina: o golem precisa estar seguindo a pessoa. **Exceção declarada (2026-12-05):** os hábitos do jogador (por onde anda, o que repete) são registrados sem seguir, mas servem **só para propor** projetos (`design/quick-specs/golem-proposals-and-mood.md` seção 7); nunca liberam uma atividade e nunca viram exemplo.

### States and Transitions

**O estado Seguindo é do contrato** (tabela de estados do `brain-decision-contract.md`): este documento é dono do que acontece **dentro** dele e de quando se entra e sai.

| Sub-estado de Seguindo | Entra por | Sai para | O golem faz |
|---|---|---|---|
| **Seguindo/perto** | entrada em Seguindo (F1, F2); volta de "longe" ou de "esperando a pessoa"; fim de uma imitação | Seguindo/longe, Seguindo/esperando a pessoa, Seguindo/imitando, ou fora de Seguindo (F4) | uma decisão de passo por tile atrás da pessoa (`locomotion.md` L8); olha para ela |
| **Seguindo/longe** | distância de Manhattan > `follow_leash_tiles` | Seguindo/perto (distância ≤ `follow_leash_tiles`; `longe_ticks` zera) ou fora de Seguindo com `FellBehind` (`longe_ticks` = `follow_giveup_ticks`) | continua decidindo passos na direção dela; emote de chamada (Visual/Audio) |
| **Seguindo/esperando a pessoa** | a pessoa seguida trocou de mapa | Seguindo/perto (ela voltou à fazenda; `fora_ticks` zera) ou fora de Seguindo com `PersonAway` (`fora_ticks` = `follow_away_ticks`) | parado, sem decisões de passo, olhando para a saída que ela usou |
| **Seguindo/imitando** | a sessão pediu `ImitationBeside` e o 17 aceitou (S2e; contrato 11a) | Seguindo/perto quando a imitação termina, por qualquer resultado; fora de Seguindo se o Seguir acabou (a imitação termina com `Interrupted`) | executa a ação com orçamento de trajeto (`locomotion.md` L6); `longe_ticks` não sobe |

- Nenhum sub-estado muda o histórico de Seguindo (F8); só a entrada e a saída de Seguindo mudam.
- A pausa (relógio parado no anfitrião) congela todos: nenhum passo, `longe_ticks` e `fora_ticks` não sobem.
- Um erro da rede de passo abaixo do limite deixa o golem parado por `wait_ticks`, ainda no mesmo sub-estado (`locomotion.md` L9); no limite, sai de Seguindo com `StepNetFault`.

**Uma ação observada, do ponto de vista do anfitrião** (O6):

| Estado | Entra por | Sai para |
|---|---|---|
| Recebida | evento local ou mensagem de farmhand | Esperando a mudança, Validada ou Descartada (`Duplicate`) |
| Esperando a mudança | nenhuma mudança correspondente no diário ainda | Validada (a mudança apareceu a tempo) ou Descartada (`NoChange`, FC3) |
| Validada | passou por O6, passos 1 a 5 | Entregue (há golens em `G`) ou Descartada (`NotFollowed`, `TeachingDisabled`) |
| Entregue | O6, passo 6 | fim: cada sessão de `G` faz S2 |
| Descartada | qualquer checagem falhou | fim: o motivo é contado no log de aprendizado |

**Uma sessão** (S1, S5):

| Estado | Entra por | Sai para |
|---|---|---|
| Aberta | o golem entrou em Seguindo | Encerrando (o golem saiu de Seguindo) |
| Encerrando | `t_fim` foi marcado; ainda pode receber ações de farmhands com `t_mudança` < `t_fim` | Fechada, depois de `observation_max_age_ticks` (FC6) ou no `DayEnding` |
| Fechada | os trechos foram fechados e entregues ao 18 | fim |

### Interactions with Other Systems

| Sistema | O que entra aqui | O que sai daqui | Dono da interface |
|---|---|---|---|
| 1 Mod Foundation | o Kernel (sistemas `HostOnly` e por tela), `ModConfig` (`others_can_teach`), `i18n`, `assets/data/follow.json`, o transporte de mensagens | — | ADR-0001 |
| 3, 14–16 Contrato | o **casador** (gerado pelas fontes do contrato, chamado aqui em S2b), a fotografia do mundo, o estado Seguindo e a tabela de estados | `Demonstrated(golemId, activity, demonstratorId)` (S2c); entrar e sair de Seguindo com motivo (F1, F4); o histórico de Seguindo (F8) para validar as demonstrações; a fotografia do demonstrador (S2a); o campo `followedPlayerId` no resumo (F9) | `brain-decision-contract.md` (eventos); este documento (histórico e diário) |
| 5 Entidade | a posição do golem, o alvo de clique dele, o mestre (`teacherId`), a remoção | o pedido de Seguir e quem é seguido | `golem-entity.md` |
| 7 Locomoção | as decisões de passo no Seguir (L8), `follow_distance`, as regras de rótulo e de trecho (L7a) | quem o golem segue e em que mapa (F5); os **trechos fechados** com os passos de quem foi seguido (S5) | `locomotion.md` |
| 8 Área de trabalho | a área do golem e se ela existe (S3) | — | `work-area.md` |
| 17 Loop de trabalho | a **declaração** de cada mudança que um golem vai fazer (O5); aceitar ou recusar a imitação | o pedido `ImitationBeside(tipo)` com o id da ação (S2e); o `Interrupted` de uma ação ao entrar em Seguindo (F2) | `farm-tasks.md` |
| 18 Aprendizado | a **assinatura do casador** (contrato, Open Question 6) | os registros `Demonstration` (S2d), os trechos fechados (S5), os contadores de descarte (O3, O6, S5) | `learning-pipeline.md` |
| 20 Inferência de área | — | as ações fora da área, sem área ou com carga, como pistas (S2d, S3) | `work-area.md` |
| 22 Expressão do aprendizado | — | entrar e sair de Seguindo, o sub-estado (perto, longe, esperando, imitando), a recusa com motivo (F2), o "!" do `Demonstrated` (S6), o fim por `FellBehind` ou `PersonAway` | `golem-feedback.md` |
| 25 Menu do golem | `Revoked` (esquecer, contrato) | quem ensinou cada atividade (S6); o botão de ação fica com o Seguir (F1) | `golem-feedback.md` |
| 13 Consentimento dos baús | os tipos de baú que nunca são observados (contrato, 6a) | a ação `Store` que libera A3 | `brain-decision-contract.md` |
| 6 Persistência | — | nada: o histórico, o diário, as sessões e a gravação de passos não vão para o save; as liberações são gravadas pela entidade (contrato, 5a) | `golem-entity.md` |

## Formulas

Os valores marcados `data file` ficam em `assets/data/follow.json` (dados de balanceamento, ADR-0001) e são botões (Tuning Knobs); `observation_max_age_ticks` é botão do contrato e só é usado aqui. `others_can_teach` é uma opção do jogador (`ModConfig`), e não um número.

### FC1. Autoria por alcance (O6, passo 4)

The `atribuivel` formula is defined as:

`atribuivel(p, c) = [ d(p, c) ≤ alcance(c) + tol(p) ] ∧ [ para todo jogador q ≠ p: d(q, c) > alcance(c) + tol(q) ]`

com `d(x, c) = max(|x.col − c.col|, |x.lin − c.lin|)` (distância de Chebyshev entre o tile dos pés de `x` em `t_mudança` e o tile da mudança).

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| `d(x, c)` | int | 0 – tamanho do mapa | calculated | distância do jogador `x` ao tile mudado, na cópia de posições do anfitrião em `t_mudança` |
| `alcance(c)` | int | 1 – 7 | data file (`tool_reach`) | até onde a ferramenta da mudança alcança: `Water` pela tabela de níveis do regador (base 1, cobre 3, aço 5, ouro 3, irídio 6, provisória: a conferir em `Tool.tilesAffected` e no encantamento de alcance); `Harvest` 1; `Store` 1 (ao lado do baú) |
| `tol(x)` | int | 0 – 3 | data file (`farmhand_position_tolerance`, 1) para jogadores de outra máquina; constant 0 para os locais do anfitrião | folga pela cópia atrasada da posição de um farmhand |
| `atribuivel` | bool | — | calculated | se a mudança pode ser atribuída a `p` |

**Output Range:** verdadeiro ou falso. Golens nunca entram no "para todo jogador `q`". Um uso com carga gera uma mudança por tile, e cada tile é testado; o evento só passa se **todos** os tiles dele forem atribuíveis a `p`.
**Extremos:** `tol = 0` torna o farmhand sensível ao atraso da posição (mais `AuthorUnclear` falsos); `tol = 3` faz dois jogadores a 5 tiles um do outro se "sobreporem" com mais frequência (mais descartes por ambiguidade, nunca uma autoria errada: a regra só aceita quando **só um** jogador está ao alcance). `alcance` nunca é 0: o jogador não rega o tile em que está.
**Example:** o farmhand F em (10,10), a mudança em (11,10), o anfitrião em (14,10), regador base. `d(F) = 1 ≤ 1 + 1` (verdadeiro); `d(anfitrião) = 3 > 1 + 0` (verdadeiro): atribuível a F. Se o anfitrião estivesse em (12,10), `d = 1 ≤ 1`: ninguém ensina (`AuthorUnclear`).

### FC2. Casar a mudança com a prova (O3)

The `casa` formula is defined as:

`casa(m, e) = tipo(m) = tipo(e) ∧ compativel(m, e) ∧ |t_m − t_e| ≤ W`

e uma pendente `x` sem par vira "sem dono" quando `t_agora − t_x ≥ X`.

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| `t_m`, `t_e` | int | ticks | calculated | tick local em que a mudança e a prova foram vistas |
| `W` | int | 2 – 30 | data file (`evidence_window_ticks`, 6) | a distância máxima entre mudança e prova |
| `X` | int | `W + 1` – 60 | data file (`evidence_expiry_ticks`, 12) | quando uma pendente sem par expira |
| `compativel` | bool | — | calculated | `Water`: o tile está ao alcance (FC1, com `tol` 0); `Harvest`: o item que entrou é o da colheita daquele tile; `Store`: o mesmo baú e as mesmas pilhas; `Refill`: há água a até 1 tile em frente |

**Output Range:** verdadeiro ou falso; cada mudança e cada prova casam com no máximo um par (a mais antiga compatível primeiro).
**Extremos:** `X ≤ W` faria uma pendente expirar antes de poder casar com uma prova que chega no fim da janela; por isso `X ≥ W + 1`. `W < 2` perde as colheitas, porque o SMAPI avisa a mudança de inventário um tick depois (Spike 1). `W` grande demais (30) deixa uma rega casar com a água perdida de outra rega, quando o jogador rega muito rápido; na prática, cada mudança casa com a prova mais antiga compatível, o que preserva a contagem.
**Example:** o tile (8,4) fica molhado no tick 500; a água do regador cai no tick 500: casam (`|0| ≤ 6`). Uma cultura some no tick 700 e o item chega ao inventário no 701: casam. Um tile molhado pela chuva às 9h, sem prova: expira no tick `t + 12` como sem dono.

### FC3. A idade de uma ação de farmhand (O6, passos 2 e 3)

The `aceita_por_tempo` formula is defined as:

`aceita_por_tempo = (t_mud ≤ t_rec ∧ t_rec − t_mud ≤ A) ∨ (t_mud > t_rec ∧ t_mud − t_rec ≤ A)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| `t_rec` | int | ticks | calculated | tick do anfitrião em que o evento chegou |
| `t_mud` | int | ticks | calculated | `t_mudança` da mudança correspondente no diário |
| `A` | int | 30 – 600 | data file do contrato (`observation_max_age_ticks`, 120) | a janela de chegada (contrato, Tuning Knobs) |

**Output Range:** verdadeiro ou falso. O primeiro caso é o normal (a mudança já estava no diário); o segundo é o evento que chegou antes de o anfitrião ver a mudança: ele **espera** até `t_rec + A` e é descartado com `NoChange` se nada aparecer. Uma entrada do diário dura `A` ticks, então qualquer evento que satisfaz o primeiro caso ainda acha a sua mudança.
**Extremos:** `A` pequeno (30) descarta demonstrações legítimas de farmhands com conexão lenta; `A` grande (600) mantém o diário e as sessões abertos por mais tempo (memória) e atrasa o fechamento dos trechos (FC6). O relógio do farmhand nunca entra na conta.
**Example:** mudança em 200, mensagem em 300: `100 ≤ 120`, aceita; mensagem em 321: `121 > 120`, `TooOld`. Mensagem em 190, mudança em 200: espera e é aceita em 200 (contrato, AC-25f).

### FC4. Ficar para trás (F5)

The `longe_ticks` formula is defined as:

`longe_ticks(t+1) = 0` se `dist(t) ≤ L`; `longe_ticks(t) + 1` se `dist(t) > L` e o golem está no mesmo mapa da pessoa, não está imitando e o relógio corre; senão `longe_ticks(t)`. O Seguir termina com `FellBehind` quando `longe_ticks ≥ G`.

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| `dist(t)` | int | 0 – tamanho do mapa | calculated | distância de Manhattan entre o tile do golem e o tile dos pés da pessoa seguida |
| `L` | int | `follow_distance` + 4 – 30 | data file (`follow_leash_tiles`, 12) | a partir de quando o golem está "longe" |
| `G` | int | 300 – 7.200 | data file (`follow_giveup_ticks`, 1.800) | quanto tempo longe até desistir |

**Output Range:** 0 a `G`. O contador zera ao entrar em Seguindo.
**Extremos:** `L` perto de `follow_distance` (2) conta como "longe" um golem que só está seguindo normalmente atrás; por isso `L ≥ follow_distance + 4`. `G` pequeno faz o golem desistir numa corrida curta do jogador; `G` grande deixa um golem preso atrás de uma cerca "seguindo" por minutos, sem que o jogador perceba que precisa voltar para buscá-lo (o emote de chamada aparece a partir do primeiro tick longe, Visual/Audio). `G = 0` encerraria o Seguir na hora e não é permitido.
**Example:** o jogador corre e fica a 15 tiles por 20 s (1.200 ticks): o golem chama, continua andando e, se alcança a 12 tiles ou menos, o contador zera. Se o jogador fica longe 30 s seguidos, o Seguir termina com `FellBehind`.

### FC5. A pessoa em outro mapa (F5)

The `fora_ticks` formula is defined as:

`fora_ticks(t+1) = fora_ticks(t) + 1` enquanto a pessoa seguida está em outro mapa e o relógio corre; `0` quando ela volta à fazenda. O Seguir termina com `PersonAway` quando `fora_ticks ≥ Y`.

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| `Y` | int | 600 – 36.000 | data file (`follow_away_ticks`, 3.600) | quanto tempo o golem espera a pessoa voltar |

**Output Range:** 0 a `Y`. Com o relógio parado (todos em menu, ou o jogo solo dentro de casa num menu), não sobe.
**Extremos:** `Y` pequeno faz o Seguir acabar quando o jogador só entra em casa para guardar algo; `Y` grande deixa o golem parado na porta por boa parte da manhã. 3.600 ticks são 1 minuto real, cerca de 1 h 26 min de jogo (10 minutos de jogo duram 7 s reais).
**Example:** o jogador entra em casa no tick 1.000 e volta no 2.500: o golem volta a segui-lo sem sair de Seguindo. Se volta só no 4.700, o Seguir acabou em 4.600 com `PersonAway`.

### FC6. Quando uma sessão fecha os trechos (S5)

The `t_fecha` formula is defined as:

`t_fecha = min(t_fim + A, t_DayEnding)`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| `t_fim` | int | ticks | calculated | o tick em que o golem saiu de Seguindo |
| `A` | int | 30 – 600 | data file do contrato (`observation_max_age_ticks`, 120) | a janela de chegada das ações de farmhands |
| `t_DayEnding` | int | ticks | calculated | o tick do fim do dia |

**Output Range:** entre `t_fim` e `t_fim + A`.
**Extremos:** com `A` = 600, uma sessão fica "Encerrando" por 10 s, com a gravação de passos daquele intervalo ainda em memória. No fim do dia, as ações de farmhands que chegarem depois de `t_DayEnding` são perdidas (`TooOld`); é aceito, porque o dia acabou.
**Example:** o golem sai de Seguindo no tick 9.000: os trechos fecham no 9.120, a menos que o dia acabe antes.

### FC7. A memória da gravação de passos (S5)

The `mem_dia` formula is defined as:

`mem_dia(p) = n × (J + B)`, com `J = (2·R_max + 1)²` e `n ≤ N`

**Variables:**
| Variable | Type | Range | Source | Description |
|----------|------|-------|--------|-------------|
| `n` | int | 0 – `N` | calculated | passos gravados de `p` no dia |
| `N` | int | 1.000 – 20.000 | data file (`max_recorded_steps_per_player_day`, 5.000) | teto de passos gravados por jogador por dia |
| `R_max` | int | 8 | constant (`locomotion.md`, L3) | o raio de visão de Irídio |
| `J` | int | 289 | calculated | bytes da janela local da grade (1 byte por tile: transitável e tipo do tile) |
| `B` | int | ~128 | constant (estimativa) | tick, posição, rótulo, passo anterior e a memória dos últimos 20 passos |

**Output Range:** 0 a cerca de 2,1 MB por jogador por dia (com `N` = 5.000), no anfitrião, apagados depois do treino da noite.
**Extremos:** `N` pequeno (1.000, cerca de 4 minutos andando) perde o fim de um dia longo de ensino; `N` grande (20.000) chega a ~8,3 MB por jogador, ainda pequeno para o PC, mas o treino da noite (18) fica mais longo. Os passos param no teto; as marcas de ação continuam (S5).
**Example:** o jogador anda ~4,6 tiles por segundo (cerca de 13 ticks por tile); 10 minutos seguidos sendo seguido e andando sem parar são ~2.760 passos, ~1,15 MB. O teto de 5.000 cobre ~18 minutos de caminhada contínua por dia.

## Edge Cases

**Tempo e pausa**
1. **Se o jogador guarda itens num baú no jogo solo** (o menu do baú para o relógio): a ação acontece com o relógio parado. O diário, o histórico de Seguindo e as idades usam o **contador de ticks de atualização** do anfitrião (um por `UpdateTicked`), que continua correndo na pausa; só os temporizadores dos golens congelam (contrato, States and Transitions). Assim, `t_mudança` do baú cai dentro do intervalo de Seguindo e a demonstração vale. Sem esta regra, guardar no baú nunca ensinaria no jogo solo.
2. **Se o relógio para com o golem longe ou esperando a pessoa:** `longe_ticks` e `fora_ticks` não sobem (FC4, FC5), mas o diário e as idades continuam no contador de atualização (caso 1).
3. **Se a ação acontece no exato tick em que o golem começa a seguir:** conta (`t_entrada ≤ t`, F8). **No exato tick em que ele para:** não conta (`t < t_saída`).

**Quem fez**
4. **Se o anfitrião e um farmhand regam tiles vizinhos ao mesmo tempo:** a ação do anfitrião passa (a prova local mostra quem fez); a do farmhand é descartada com `AuthorUnclear` se o anfitrião estava ao alcance do tile dela (FC1). A regra é assimétrica de propósito: ela nunca atribui uma ação ao jogador errado.
5. **Se dois jogadores na tela dividida regam lado a lado:** cada tela tem a sua prova (o regador de cada um), então as duas ações passam, cada uma com o seu autor.
6. **Se o golem que segue rega um tile e a pessoa seguida rega o vizinho:** a mudança do golem foi declarada pelo 17 e está marcada `Golem` no diário; ela nunca casa com o evento da pessoa (O5). A da pessoa ensina normalmente.
7. **Se um farmhand manda um evento falso** (um mod de trapaça, por exemplo): ele só passa se o anfitrião viu a mudança, no tempo certo, com o farmhand sozinho ao alcance, e com o golem seguindo esse farmhand. No pior caso, ele ensina um golem que já o seguia, o que a decisão Q3 permite; o anfitrião que não quer isso desliga `others_can_teach` (S7).

**O que conta como demonstração**
8. **Se o jogador colhe com a foice** (o item cai no chão em vez de entrar no inventário): não há prova, a mudança vira "sem dono" e A2 não é ensinada por essa colheita. Para ensinar A2, o jogador colhe com a mão. (Como a foice entrega o item no 1.6 está nas Open Questions.)
9. **Se o jogador colhe com o inventário cheio** (o item cai no chão): mesma coisa, sem prova, sem ensino.
10. **Se o jogador colhe uma cultura que rebrota:** a mudança "voltou ao estágio de rebrota" conta como colheita (O2).
11. **Se o jogador rega com o regador vazio, ou rega um tile já molhado:** não há mudança de seco a molhado; nada é observado (O2).
12. **Se o jogador usa o regador melhorado com carga:** a atividade é liberada, mas não há exemplo de estilo (S2d), e só o tile mais perto entra nos últimos tiles (O8).
13. **Se o jogador guarda num baú excluído pelo mestre:** o casador não acha candidato (um baú excluído nunca é candidato, contrato 6a), então `NoMatch`: nada é liberado. O mesmo para baús fora da fazenda (não observados, O1) e para a caixa de envio, a geladeira e os outros baús de O2 (nunca observados).
14. **Se o jogador faz uma atividade com o golem seguindo, mas "longe":** ainda ensina. Seguir é o sinal; a distância só conta para desistir (F5).
15. **Se o jogador faz uma ação na estufa ou fora da fazenda com o golem esperando na porta:** não é observada (O1); nada é ensinado.
16. **Se o jogador regou dez tiles antes de chamar o golem:** essas regas não foram enviadas (O1), então a primeira ação depois de chamar começa com os últimos tiles vazios (`has_last = 0`) ou com os de um Seguir anterior do mesmo dia. É aceito: só a primeira ação de cada sessão perde a relação com o tile anterior.
17. **Se a mesma pessoa ensina a mesma atividade a um golem que já a tem:** sem aviso nem "!" (S6); vira exemplo (se dentro da área) e, se possível, imitação.

**A área**
18. **Se o golem não tem área ainda:** a primeira ação libera a atividade (S3), mas não vira exemplo de estilo; vira pista para a inferência de área (20).
19. **Se a ação acontece fora da área do golem:** libera (se for a primeira), não vira exemplo, vira pista (S3). Um golem que ainda não sabe regar aprende regar com uma rega fora da área.

**Seguir**
20. **Se o jogador monta no cavalo com golens seguindo:** o cavalo é mais rápido que o golem; os golens ficam longe e, depois de `follow_giveup_ticks`, desistem com `FellBehind`. Não há caso especial para o cavalo no MVP.
21. **Se o jogador usa um totem ou dorme com golens seguindo:** totem = troca de mapa (`PersonAway` depois de `follow_away_ticks`, se não voltar); dormir = fim do dia (F4).
22. **Se o farmhand seguido se desconecta:** o Seguir termina com `Disconnected`; as ações dele já recebidas continuam valendo; as que estavam no caminho se perdem.
23. **Se o mestre toma um golem que seguia um farmhand:** o intervalo do farmhand fecha e o do mestre abre no mesmo tick. Uma ação do farmhand com `t_mudança` antes da tomada, chegando depois, ainda ensina (o intervalo antigo vale para `t` < `t_saída`).
24. **Se `others_can_teach` é desligada no meio do jogo** (por um menu de configuração): os golens que seguem quem não é o mestre param na hora (`TeachingDisabled`); ações desses jogadores ainda em trânsito são descartadas.
25. **Se o golem Perdido é chamado pelo mestre:** ele aceita (F2), o contador de `Lost` zera e os passos do mestre viram treino (`locomotion.md`, L7).
26. **Se a rede de passo entra em Falha enquanto o golem segue:** o Seguir termina com `StepNetFault`, e novos pedidos são recusados até a Falha acabar (`locomotion.md`, L9).
27. **Se o golem é removido enquanto segue ou enquanto a sua sessão está Encerrando:** a sessão é descartada sem entregar trechos; ações em trânsito para ele são descartadas (`NotFollowed`).

**Gravação e memória**
28. **Se o teto de passos do dia é atingido:** os passos param de ser gravados e são contados; as liberações, os exemplos de ação e as imitações continuam (S5).
29. **Se a pessoa seguida troca de mapa no meio de um trecho:** o trecho em curso é descartado (`MapChange`, L7a); um trecho novo começa quando ela volta e o golem retoma o Seguir.
30. **Se duas ações do mesmo jogador acontecem no mesmo tick** (por exemplo, colher e o regador com carga): são dois eventos, com `seq` diferentes; a ordem entre elas é a do `seq`.

## Dependencies

Os GDDs de 5, 8, 17, 18, 20, 22 e 25 ainda não existem, então a consistência nos dois sentidos está **pendente** neles; quando forem escritos, devem listar este documento e confirmar ou corrigir as interfaces abaixo.

### Depende de (upstream)

| Sistema | Tipo | O que este documento usa | Dono da interface |
|---|---|---|---|
| 1 Mod Foundation | dura | Kernel (sistemas `HostOnly` e por tela), `ModConfig`, `i18n`, `assets/data/follow.json`, `Helper.Multiplayer.SendMessage` | ADR-0001 |
| 3, 14–16 Contrato | dura | o **casador** com a fotografia do demonstrador (regra 5a); as fontes de candidatos de todas as atividades do tier; o estado Seguindo; o resumo por golem aos clientes | `brain-decision-contract.md` |
| 5 Entidade | dura, provisória | posição do golem, o alvo de clique (F1), o mestre (`teacherId`), a remoção, a sincronia do golem andando nos clientes | `golem-entity.md` |
| 7 Locomoção | dura | as decisões de passo no Seguir (L8) e `follow_distance`; as regras de rótulo de passo e de trecho (L7a); `R_max` (L3); a Falha da rede de passo (L9) | `locomotion.md` |
| 8 Área de trabalho | dura, provisória | a área do golem e se ela existe (S3) | `work-area.md` |
| 17 Loop de trabalho | dura, provisória | a **declaração** de cada mudança que um golem vai fazer, antes de fazê-la (O5); aceitar ou recusar uma imitação | `farm-tasks.md` |
| 18 Aprendizado | dura, provisória | a assinatura do casador (contrato, Open Question 6) e o log onde os registros entram | `learning-pipeline.md` |

### Dependem deste documento (downstream)

| Sistema | Tipo | O que consome |
|---|---|---|
| 3, 14–16 Contrato | dura | `Demonstrated(golemId, activity, demonstratorId)` (S2c); entrar e sair de Seguindo (F1–F4); o histórico de Seguindo (F8) e o diário (O5) para validar as demonstrações dos farmhands; os últimos tiles do demonstrador (O8) |
| 7 Locomoção | dura | quem o golem segue e em que mapa; a gravação dos passos e os **trechos fechados** (S5) |
| 17 Loop de trabalho | dura | o pedido `ImitationBeside(tipo)` (S2e); entrar em Seguindo interrompe a ação em curso (F2) |
| 18 Aprendizado | dura | os registros `Demonstration` (S2d), os trechos fechados (S5) e os contadores de descarte |
| 20 Inferência de área | dura | as pistas de área: ações fora da área, sem área ou com carga (S2d, S3) |
| 22 Expressão do aprendizado | leve | entrar e sair de Seguindo, o sub-estado, as recusas (F2), o "!" do `Demonstrated` (S6), `FellBehind` e `PersonAway` |
| 24 Motivos e avisos | leve | as mensagens de ensino (S6) e de fim do Seguir |
| 25 Menu do golem | leve | quem ensinou cada atividade (S6); a restrição de que o botão de ação é do Seguir (F1) |
| 13 Consentimento dos baús | leve | a ação `Store`, que libera A3; os baús nunca observados (O2) |
| 31 Transporte multiplayer (Vertical Slice) | dura quando chegar | o formato das mensagens de evento (O4) e do pedido de Seguir (F9) |
| 35 Onboarding (Vertical Slice) | leve | ensinar ao jogador o gesto de falar com o golem para ele seguir |
| 38 Seguir nas minas (Alpha) | dura quando chegar | o Modo Seguir fora da fazenda (hoje, só na fazenda: O1, F5) |

### Mudanças que este documento pede a outros

- **Contrato, regra 5a:** a frase "Continuam valendo `KindNotInTier`, a área e as travas de mundo" passa a dizer que a área **não** vale para liberar, só para o exemplo de estilo (S3). Aplicada nesta sessão, com nota.
- **Contrato, Open Questions 16, 22 e 25:** resolvidas aqui (S6, S7, S8).
- **Locomoção, L7a:** "o aprendizado (18) fecha os trechos" passa a "a sessão (12) fecha os trechos; o aprendizado monta os exemplos" (S5). **L8 e Open Question L1:** o sinal de Seguir é falar com o golem (F1). Aplicadas nesta sessão.
- **Resumo por golem aos clientes** (contrato, Multiplayer): ganha `followedPlayerId` (F9).

## Tuning Knobs

Os botões de balanceamento ficam em `assets/data/follow.json` (ADR-0001), nunca no `config.json` do jogador. A exceção é `others_can_teach`, que é uma escolha do jogador e fica no `ModConfig`.

| Botão | Padrão | Faixa segura | O que afeta | Alto demais | Baixo demais |
|---|---|---|---|---|---|
| `follow_interact_range` | 1 tile | 1 – 2 | de quão longe o botão de ação pega o golem (F1) | pega o golem errado num grupo de golens | é preciso encostar no golem |
| `follow_leash_tiles` | 12 | `follow_distance` + 4 – 30 | a partir de quando o golem está "longe" (FC4) | o golem fica para trás muito antes de chamar | um golem normal atrás de você conta como longe; **depende de `follow_distance`** (`locomotion.md`) |
| `follow_giveup_ticks` | 1.800 (30 s) | 300 – 7.200 | quanto tempo longe até desistir (FC4) | golem preso atrás de cerca "seguindo" por minutos | uma corrida curta encerra o Seguir |
| `follow_away_ticks` | 3.600 (1 min) | 600 – 36.000 | quanto tempo o golem espera a pessoa voltar de outro mapa (FC5) | golem parado na porta metade da manhã | entrar em casa encerra o Seguir |
| `evidence_window_ticks` | 6 | 2 – 30 | a distância máxima entre a mudança e a prova (FC2) | uma rega rápida casa com a água de outra | perde colheitas (o inventário chega 1 tick depois) |
| `evidence_expiry_ticks` | 12 | `evidence_window_ticks` + 1 – 60 | quando uma pendente sem par vira "sem dono" (FC2) | filas mais longas (memória) | abaixo da janela, nada casa; **depende de `evidence_window_ticks`** |
| `farmhand_position_tolerance` | 1 tile | 0 – 3 | folga pela posição atrasada dos farmhands na autoria (FC1) | mais descartes por dois jogadores ao alcance | mais `AuthorUnclear` falsos em conexões lentas |
| `tool_reach` | base 1, cobre 3, aço 5, ouro 3, irídio 6; colher 1; baú 1 | provisório | até onde cada ferramenta alcança na autoria (FC1) | mais ambiguidade entre jogadores | rejeita ações legítimas; **é dado do jogo, a conferir, e não preferência** |
| `max_recorded_steps_per_player_day` | 5.000 | 1.000 – 20.000 | teto da gravação de passos por jogador por dia (FC7) | mais memória e treino da noite mais longo | perde o fim de um dia longo de ensino do andar |
| `others_can_teach` (`ModConfig`) | ligada | ligada / desligada | se outros jogadores, além do mestre, podem fazer o golem seguir e ensinar (S7) | — | — |

**Botões de outros documentos que este usa** (apontados, não duplicados): `observation_max_age_ticks` (contrato: FC3, FC6, F8, O5); `follow_distance`, `tile_settle_ticks`, `stay_label_ticks`, `segment_stop_ticks`, `min_segment_steps`, `max_segment_steps` (`locomotion.md`: S5); `imitation_radius` (contrato, regra 11a).

**Interações entre botões:** `follow_leash_tiles` precisa ficar pelo menos 4 acima de `follow_distance`; `evidence_expiry_ticks` precisa ficar acima de `evidence_window_ticks`; `observation_max_age_ticks` maior deixa as sessões Encerrando por mais tempo (FC6) e o diário maior.

## Visual/Audio Requirements

O art bible já decidiu como o ensino aparece (2.2 e 2.3, "Ensino (Modo Seguir)"; 4.6, "Sem cor de ensino"): **olhar, posição e o emote vanilla "!"**. Nada de rastro no chão (o âmbar é reservado), cor de "observando", ícone de olho, contorno no jogador ou linha ligando jogador e golem. Este documento só diz **quando** cada coisa aparece.

| Evento | O que o jogador vê | Regra do art bible |
|---|---|---|
| **Começar a seguir** (F1) | o golem vira a cabeça para o jogador, emote "!" e começa a andar atrás dele | 2.3 Ensino; 5.3 (olhar para o jogador no ensino) |
| **Seguindo** | atrás do jogador (não ao lado, como no trabalho), **olhando para ele**; com rede de passo de pouco treino, o ritmo desajeitado do novato (`locomotion.md`) | 2.3; regra de distinção de 2.2 (ensino e trabalho diferem no olhar e na posição) |
| **Viu uma ação** (qualquer ação validada) | olha para o tile da ação logo depois do gesto do jogador | 9.3 (*O Gigante de Ferro*: olhar o professor, copiar com atraso) |
| **Aprendeu** (`Demonstrated`, S6) | emote "!" e uma inclinação de cabeça para quem ensinou; depois, se puder, tenta ao lado (imitação, contrato 11a) com o gesto do novato (antecipação segurada) | 7.2 (cada ensino registrado tem resposta: o "!" e a menção no menu); 9.1 e 9.3 |
| **Recusa** (F2) | vira o rosto para o lado e volta; sem emote de travado ("?" é do travado, 2.3) | 2.2 (não confundir com travado) |
| **Longe** (F5) | continua andando na direção do jogador e mostra **uma vez** o emote vanilla de chamada (o mesmo do Perdido, `locomotion.md`); difere do Perdido porque anda e não repete | regra de distinção de 2.2 (movimento e repetição) |
| **Esperando a pessoa** (F5) | parado, virado para a saída que ela usou; com a animação "sentar" pronta (pendente no PixelLab), senta | 5.4 (conjunto de animações); 2.3 |
| **Fim do Seguir** | volta à postura de trabalho ou de vida ociosa; sem emote, exceto em `FellBehind` e `PersonAway` (emote vanilla "..." uma vez) | 2.2 |

- **Sem quadros novos** no MVP: reusa Parado, Andar, os gestos de regar, colher e encher, e os emotes vanilla. "Sentar" é a única animação pendente usada aqui, com Parado como substituto.
- **Sem áudio próprio** no MVP (igual ao contrato e à locomoção). Uma pista sonora vanilla para "aprendeu" fica para o sistema 40 (Audio Cues, Alpha).
- **Daltonismo** (4.5): nenhum estado deste documento depende de cor; todos são forma, olhar, movimento ou emote.

## Game Feel

O momento que este documento entrega é "ele me viu". O tempo é o que separa "ele percebeu" de "um sistema registrou".

| Momento | Alvo | Por quê |
|---|---|---|
| Apertar o botão de ação no golem até o "!" de começar a seguir | no mesmo tick, para o anfitrião; no tick em que a resposta chega, para um farmhand | o golem responde a você como um NPC responde quando você fala com ele |
| Do "!" ao primeiro passo atrás de você | até 10 ticks | ele "levanta e vem"; mais que isso parece que não ouviu |
| Do seu gesto (a mudança no mundo) ao olhar e ao "!" de aprendeu | **15 ticks** (0,25 s) depois da mudança, no anfitrião; para um farmhand, a latência mais 15 | instantâneo parece máquina; 0,25 s parece que ele **notou**. O atraso é de apresentação (22): a liberação acontece na hora (S2c) |
| Da liberação à tentativa ao lado (imitação) | dono: 17 e 22; este documento só pede que a imitação não comece antes do "!" | a ordem lida é: ele viu, ele entendeu, ele tenta |
| Golem atrás de você | a até `follow_distance` (2) tiles, em Manhattan, na maior parte do tempo (`locomotion.md`, AC-L4) | perto o bastante para "estar olhando", longe o bastante para não atrapalhar |

- **O que o jogador nunca deve sentir:** que o golem aprendeu algo que ele não fez (regras O5 e O6), ou que o golem "esqueceu de olhar" uma rega clara feita com ele ao lado (o AC-FC-10 cobre a taxa de capturas certas).

## UI Requirements

Este documento não tem tela própria. O que ele pede à interface:

- **Mensagens do HUD vanilla** (caixa de mensagem do HUD, art bible 3.7), com textos do `i18n`:
  - aprendeu: na tela de quem ensinou, "[golem] viu você [regar/colher/guardar no baú]."; e, se quem ensinou não é o mestre, na tela do mestre, "[golem] aprendeu a [atividade] vendo [jogador]." (S6);
  - recusa: na tela de quem pediu, uma frase por motivo (`NotAllowed`: "[golem] só segue [mestre]."; `FollowingOther`: "[golem] está seguindo [jogador]."; `StepNetFault`: "[golem] não consegue andar agora.");
  - fim do Seguir por `FellBehind` ou `PersonAway`: na tela de quem era seguido, "[golem] ficou para trás." / "[golem] cansou de esperar.".
- **Opção `others_can_teach`** no `config.json` (e no menu de configuração genérico, se o projeto usar um), com o texto "Outros jogadores podem ensinar meus golens".
- **Menu do golem (25):** cada atividade aprendida mostra quem ensinou e a opção "esquecer" (contrato, `Revoked`). O menu **não** pode abrir com o botão de ação simples, que é do Seguir (F1).
- **Onboarding (35, Vertical Slice):** mostrar ao jogador o gesto de falar com o golem.

> **📌 UX Flag — Follow & Capture**: este sistema tem requisitos de interface (mensagens do HUD, a opção do anfitrião e a lista "quem ensinou" no menu do golem). Na Pre-Production, rode `/ux-design` para o menu do golem e para as mensagens antes de escrever as epics; as histórias que tocam a interface devem citar `design/ux/[tela].md`, e não este GDD.

## Cross-References

| Este documento referencia | Documento | O quê | Tipo |
|---|---|---|---|
| Estado Seguindo, tabela de estados, `Interrupted` ao entrar | `brain-decision-contract.md` | States and Transitions | estado |
| `Demonstrated`, `Revoked`, liberação por golem e atividade, fotografia do demonstrador, chave do casamento | `brain-decision-contract.md` | regra 5a | regra e evento |
| Imitação ao lado (`ImitationBeside`), uma por vez, sub-estado de Seguindo | `brain-decision-contract.md` | regra 11a | regra |
| O golem nunca vende; a caixa de envio nunca é observada | `brain-decision-contract.md` | regra 6, caso 12 | regra |
| Tipos de baú, baús excluídos, aviso de primeiro uso | `brain-decision-contract.md` | regra 6a | regra |
| "Último tile em que agiu" (só `water` e `harvest`, `Done`, começa vazio) | `brain-decision-contract.md` | regra 10 | regra |
| Diário de mudanças, autoria, histórico de Seguindo, ids e idade, tela dividida | `brain-decision-contract.md` | Multiplayer; AC-25f | regra e critério |
| `observation_max_age_ticks` | `brain-decision-contract.md` | Tuning Knobs | valor |
| O casador (assinatura) | `brain-decision-contract.md`, Open Question 6 → `learning-pipeline.md` | regra 5a | interface |
| Seguir pela rede de passo, `follow_distance`, `lead_close` | `locomotion.md` | L3, L8 | regra e valor |
| Exemplo de passo do mestre, rótulos, trechos e descartes | `locomotion.md` | L7a | regra e valores |
| Perdido é levado pelo Seguir | `locomotion.md` | L7 | regra |
| Falha da rede de passo recusa o Seguir | `locomotion.md` | L9 | regra |
| Captura por diff de estado mais prova, fila nos dois sentidos, janela 6, expiração 12 | `prototypes/golemancy-capture-spike-2026-11-27/SPIKE-NOTE.md` | aprendizados 1 e 2 | evidência |
| Ensino por olhar, posição e "!"; sem cor de ensino | `design/art/art-bible.md` | 2.2, 2.3, 4.6, 5.3, 7.2, 9.3 | direção de arte |
| Pilares 1, 2 e 4; antipilar "NOT vender, nunca" | `design/gdd/game-concept.md` | Game Pillars | pilar |

## Acceptance Criteria

Cada critério diz o tipo de teste: **[Unitário]** (lógica pura, sem o jogo: histórico, diário, validação, fórmulas e sessão rodam sobre um mundo simulado, como o contrato); **[Integração]** (no jogo, pelo SMAPI, com o log e um contador por tipo); **[Screenshot]** (evidência visual guardada em `production/qa/evidence/`).

### Fixtures

- **`fazenda-teste`**: mundo simulado com um canteiro de 4×4 culturas secas em (8–11, 4–7), 4 culturas maduras em (14–17, 4), um lago com borda em (20, 10), dois baús comuns em (5, 12) e (6, 12), uma caixa de envio em (3, 12) e a casa com a porta em (2, 2).
- **`dois-jogadores`**: `fazenda-teste` com o anfitrião H e um farmhand F; a posição de F na cópia do anfitrião chega com 3 ticks de atraso.
- **`golem-novo`**: um golem do tier Pedra, mestre H, nenhuma atividade liberada, sem área, rede de passo de fábrica.
- **`golem-com-area`**: `golem-novo` com a área (8–11, 4–7).

### Modo Seguir (F1–F9)

- **AC-FC-1 (F1, F2) [Unitário].** GIVEN `golem-novo` ocioso a 1 tile de H, WHEN H aperta o botão de ação nele, THEN ele entra em Seguindo com `seguido = H` no mesmo tick e o histórico ganha um intervalo aberto `(H, t, —)`. GIVEN o golem a 2 tiles (Chebyshev), THEN nada acontece. GIVEN o golem executando uma rega, THEN a rega termina com `Interrupted`, a reserva do tile é solta, e só depois ele entra em Seguindo.
- **AC-FC-2 (F2, recusas) [Unitário].** GIVEN o golem seguindo F e o farmhand G pedindo, THEN recusa `FollowingOther` e nada muda. GIVEN o mesmo golem e H (mestre) pedindo, THEN o intervalo de F fecha e o de H abre no mesmo tick (`TakenByTeacher`). GIVEN `others_can_teach` desligada e F pedindo, THEN recusa `NotAllowed`. GIVEN a rede de passo em Falha, THEN recusa `StepNetFault`. GIVEN o golem Perdido e H pedindo, THEN ele entra em Seguindo e o contador de `Lost` zera.
- **AC-FC-3 (F3, F6; vários golens) [Unitário].** GIVEN dois golens seguindo H, WHEN H rega (8,4), THEN a ação é validada **uma** vez e cada golem recebe **um** `Demonstrated(A1)`, em ordem crescente de `golemId`.
- **AC-FC-4 (F4, desligar) [Unitário].** Um caso por motivo: H aperta no golem que o segue (`Toggled`); `DayEnding` (`DayEnd`, sessões fechadas na hora); F se desconecta (`Disconnected`); rede de passo em Falha (`StepNetFault`); golem removido (`Removed`). Em todos, o golem vai para Pedida, o intervalo fecha com o motivo, e uma imitação em curso termina com `Interrupted`.
- **AC-FC-5 (F5, FC4) [Unitário].** GIVEN `follow_leash_tiles` = 12 e `follow_giveup_ticks` = 1.800, WHEN H fica a 13 tiles por 1.799 ticks e volta a 12, THEN `longe_ticks` zera e o Seguir continua. WHEN fica a 13 por 1.800 ticks seguidos, THEN o Seguir termina com `FellBehind` exatamente no tick 1.800. GIVEN o golem imitando a 13 tiles, THEN `longe_ticks` não sobe. GIVEN o relógio parado, THEN não sobe. **Limite:** a 12 tiles exatos, não sobe.
- **AC-FC-6 (F5, FC5) [Unitário].** GIVEN H entra em casa no tick 1.000 com `follow_away_ticks` = 3.600, WHEN volta no 4.599, THEN o golem volta a segui-lo e o histórico **não** tem saída. WHEN volta no 4.600 ou depois, THEN o Seguir terminou no 4.600 com `PersonAway`. Durante a espera, o golem não pede decisões de passo.
- **AC-FC-7 (F7) [Unitário].** GIVEN o golem com A1 seguindo H, WHEN H rega e o 17 aceita a imitação, THEN o golem fica em Seguindo/imitando, o histórico não muda e a contagem de entradas em Seguindo do dia não muda.
- **AC-FC-8 (F8, a fronteira do intervalo) [Unitário].** GIVEN um intervalo `(F, 200, 300)`, THEN `SeguiaEm(g, F, 199)` = falso, `SeguiaEm(g, F, 200)` = verdadeiro, `SeguiaEm(g, F, 299)` = verdadeiro, `SeguiaEm(g, F, 300)` = falso. GIVEN o intervalo fechado em 300 e `observation_max_age_ticks` = 120, THEN ele ainda existe no tick 420 e foi apagado no 421. GIVEN o começo do dia, THEN o histórico está vazio.
- **AC-FC-9 (F9) [Integração].** GIVEN F seguido por um golem, THEN o resumo que F recebe traz `followedPlayerId = F` para aquele golem, e a observação de F envia eventos. GIVEN o golem saindo de Seguindo, THEN F para de enviar eventos `observation_max_age_ticks` depois.

### Observação (O1–O9)

- **AC-FC-10 (O2, O3; a captura no jogo, o Spike 1 de novo) [Integração].** Num save novo, com um golem seguindo o jogador, o jogador faz 15 regas, 15 colheitas à mão, 3 enchidas e 5 depósitos num baú comum. THEN são capturados 15 `Water`, 15 `Harvest`, 3 `Refill` e 5 `Store`, com o tile ou o baú certos, e 0 "sem dono" entre eles. **`Store` é novo** (não estava no Spike 1) e é o caso que este critério existe para provar.
- **AC-FC-11 (O2, nunca observados) [Integração].** WHEN o jogador põe itens na caixa de envio, na minicaixa de envio e na geladeira com o golem seguindo, THEN nenhum evento é criado e nenhuma liberação muda (contrato, AC-6a). WHEN rega um tile já molhado, THEN nenhum evento.
- **AC-FC-12 (O3, FC2) [Unitário].** GIVEN uma mudança de colheita no tick 700 e o item no inventário no 701, THEN casam. GIVEN a prova 6 ticks antes da mudança, THEN casam; 7 ticks, THEN não. GIVEN uma mudança sem prova, THEN ela é "sem dono" no tick `t + 12` e é contada. GIVEN o regador com carga molhando 3 tiles no mesmo tick com uma prova, THEN sai **um** evento `charged = true` com os 3 tiles.
- **AC-FC-13 (O4) [Unitário].** GIVEN um jogador com `seq` em 41, WHEN faz duas ações, THEN os ids são `(p, nonce, 42)` e `(p, nonce, 43)`. GIVEN o mesmo jogador reconectando, THEN o `nonce` é outro.
- **AC-FC-14 (O5) [Unitário].** GIVEN o golem regando (9,5) com a mudança declarada pelo 17, THEN a entrada do diário é `Golem`, e um evento de H "reguei (9,5)" no mesmo tick é descartado com `NoChange`. GIVEN a chuva do começo do dia, THEN o diário começa vazio. GIVEN uma entrada com `t_mudança` = 100 e `observation_max_age_ticks` = 120, THEN ela existe no 220 e não no 221.
- **AC-FC-15 (O6, a ordem das checagens) [Unitário].** Com `dois-jogadores` e um golem seguindo F: o mesmo evento duas vezes, THEN só o primeiro conta (`Duplicate`); "reguei (8,4)" com o tile seco no anfitrião, THEN `NoChange`; mensagem em `t_mudança` + 121, THEN `TooOld`; H a 1 tile de (8,4) junto com F, THEN `AuthorUnclear`; F sozinho ao alcance, THEN aceito e a mudança vira `Player(F)`; dois eventos para uma mudança, THEN só o primeiro. Estes casos repetem, do lado deste documento, o AC-25f do contrato, que deve continuar passando.
- **AC-FC-16 (O6, a ação do anfitrião não passa pela posição) [Unitário].** GIVEN H e F ao alcance de (8,4) e H rega com o golem seguindo H, THEN o evento de H é aceito (prova local). GIVEN tela dividida com H e H2 regando tiles vizinhos, THEN os dois são aceitos, cada um com o seu autor.
- **AC-FC-17 (O7) [Unitário].** GIVEN H enchendo o regador no lago com o golem seguindo, THEN `Refill` aceito e A1 liberada. GIVEN F enchendo e o anfitrião vendo a água do regador de F subir, THEN aceito. GIVEN um adaptador sem leitura do regador de farmhands, THEN o `Refill` de F é descartado com `Unverifiable` e as regas de F continuam liberando A1.
- **AC-FC-18 (O8) [Unitário].** GIVEN F rega (8,4) em 100 e (9,4) em 110, e um evento de F com `t_mudança` 105 chega depois, THEN a fotografia desse evento tem como últimos tiles só (8,4). GIVEN um `Refill` e um `Store` entre duas regas, THEN os últimos tiles são as duas regas. GIVEN o começo do dia, THEN a lista de cada jogador está vazia.
- **AC-FC-19 (O9, tela dividida) [Integração].** GIVEN tela dividida com dois jogadores locais, cada um seguido por um golem, THEN cada tela tem o seu `seq`, as suas filas e a sua lista de golens, e uma rega da tela 2 nunca vira prova da tela 1.
- **AC-FC-20 (O1, custo) [Integração, provisório].** GIVEN a fazenda com 300 tiles de cultura e 2 golens seguindo, THEN a observação mais o diário custam em média até 0,2 ms por tick no anfitrião (Spike 1: 0,08–0,095 ms só com a varredura do solo); os picos são relatados separados. GIVEN nenhum golem em Seguindo, THEN o diário não roda.

### Sessão (S1–S9)

- **AC-FC-21 (S2, S6; a primeira rega) [Unitário].** GIVEN `golem-com-area` seguindo H, WHEN H rega (8,4) seca, THEN o casador devolve `Matched(water, (8,4))` com a fotografia **antes** da rega (o tile seco), sai `Demonstrated(golem, A1, H)`, um registro `Demonstration` com o rótulo (8,4) vai para o 18, o pedido `ImitationBeside(water)` vai para o 17 **depois** do `Demonstrated`, e uma mensagem "viu você regar" sai na tela de H. WHEN H rega (9,4), THEN **não** há mensagem nem novo `Demonstrated`, mas há registro e pedido de imitação.
- **AC-FC-22 (S2a, a fotografia do demonstrador) [Unitário].** GIVEN F rega (8,4) em `t` = 200 e o golem rega (9,4) em 205, com o evento de F chegando em 260, THEN a fotografia usada para F tem (8,4) **e** (9,4) secos (as duas mudanças com `t ≥ 200` desfeitas), a posição de F é a de 200, e o regador é o informado por F.
- **AC-FC-23 (S3, a área) [Unitário].** GIVEN `golem-novo` (sem área) seguindo H, WHEN H rega (8,4), THEN sai `Demonstrated(A1)`, **nenhum** registro `Demonstration`, e uma pista de área vai para o 20. GIVEN `golem-com-area` e H regando (14,8), fora da área, THEN o mesmo. GIVEN H regando (8,4), dentro, THEN há registro.
- **AC-FC-24 (S2b, S2c, sem correspondência) [Unitário].** GIVEN H guardando itens num baú que o mestre excluiu, THEN `NoMatch`, nenhuma liberação, contador de descartadas do casador +1. GIVEN H usando o regador com carga sobre 3 tiles, THEN `Demonstrated(A1)` e **nenhum** registro de estilo (S2d).
- **AC-FC-25 (S2c, A3 e A2) [Unitário].** GIVEN um golem sem A3 seguindo H, WHEN H põe 5 nabos no baú (5,12), THEN `Demonstrated(golem, A3, H)` e a próxima decisão do golem tem candidatos `haul` (contrato, AC-6b). GIVEN H colhendo (14,4) madura, THEN `Demonstrated(A2)`.
- **AC-FC-26 (S5, trechos) [Unitário].** GIVEN um golem que segue H de 1.000 a 2.000, e H anda 10 tiles, rega em 1.300, anda 8 tiles, fica parado 60 ticks em 1.600 e anda mais 5 até o fim, THEN a sessão fecha **3** trechos: o primeiro termina na rega (destino: o tile de H em 1.300), o segundo na parada (destino: o tile da parada), o terceiro no fim (destino: o último tile de H). GIVEN H trocando de mapa no meio de um trecho, THEN esse trecho é descartado e contado. GIVEN um trecho de 2 passos, THEN descartado (`min_segment_steps` = 3).
- **AC-FC-27 (S5, FC6; a ação atrasada vira marca) [Unitário].** GIVEN o golem seguindo F até o tick 2.000 e a rega de F com `t_mudança` 1.950 chegando em 2.050, THEN o trecho que ela fecha termina em 1.950 (a sessão estava Encerrando e fechou em 2.120). GIVEN a mesma rega chegando em 2.121, THEN `TooOld` e nenhum trecho muda.
- **AC-FC-28 (S5, FC7; o teto) [Unitário].** GIVEN `max_recorded_steps_per_player_day` = 5.000 e o passo 5.001, THEN ele não é gravado, o contador de passos perdidos sobe 1, e uma rega depois disso ainda libera e vira marca.
- **AC-FC-29 (S5, um registro por pessoa) [Unitário].** GIVEN três golens seguindo H, THEN existe **uma** gravação de passos de H, e as três sessões fecham os seus trechos a partir dela (o mesmo passo pode estar em trechos de golens diferentes).
- **AC-FC-30 (S6, quem ensinou) [Unitário + Screenshot].** GIVEN o golem do anfitrião seguindo F, WHEN F rega pela primeira vez, THEN a mensagem "viu você regar" sai na tela de F, "aprendeu a regar vendo F" sai na tela de H, e o menu do golem lista A1 com F. [Screenshot] o "!" sobre o golem e as duas mensagens.
- **AC-FC-31 (S7) [Unitário].** GIVEN `others_can_teach` ligada e F ensinando, THEN libera. WHEN a opção é desligada com o golem seguindo F, THEN o Seguir termina com `TeachingDisabled` na hora, e um evento de F em trânsito para aquele golem é descartado com `TeachingDisabled`.
- **AC-FC-32 (S9) [Unitário].** GIVEN nenhum golem seguindo F, WHEN F rega, THEN `NotFollowed` e nada muda. GIVEN o golem seguindo H, WHEN F rega ao lado, THEN o golem **não** aprende.

### Casos de borda que poderiam ir quebrados

- **AC-FC-33 (caso 1, baú no jogo solo) [Integração].** GIVEN o jogo solo com o golem seguindo o jogador, WHEN o jogador abre um baú (o relógio para) e guarda 3 itens, THEN sai `Demonstrated(A3)`. Este critério existe porque, com os ticks de jogo congelados, a ação cairia fora do intervalo de Seguindo.
- **AC-FC-34 (caso 8, foice) [Integração].** GIVEN o jogador colhendo com a foice uma cultura cujo item cai no chão, THEN a mudança é "sem dono" e A2 não é liberada; colhendo com a mão, THEN liberada. (Se a conferência das Open Questions mostrar que a foice põe o item no inventário, este critério muda para "liberada nos dois".)
- **AC-FC-35 (caso 20, cavalo) [Integração].** GIVEN o jogador montado no cavalo correndo pela fazenda, THEN o golem fica longe, mostra o emote de chamada uma vez e desiste em `follow_giveup_ticks`; nunca é teleportado.

### Visual (Screenshot)

- **AC-FC-36 [Screenshot].** Quatro capturas guardadas: começar a seguir (golem virado para o jogador com "!"), seguindo (atrás e olhando), aprendeu ("!" com o tile regado ao lado) e esperando a pessoa (virado para a porta). Nenhuma mostra cor, rastro, ícone ou linha de ensino (art bible 2.3).

### Lacunas conhecidas

- **"Ele me viu" (Game Feel, 15 ticks)** é medido no AC-FC-21 só como ordem (o `Demonstrated` vem antes da imitação); o atraso de apresentação de 15 ticks é do sistema 22 e precisa de um critério lá.
- **A taxa de capturas certas com muitos jogadores e latência real** só é medida num teste de co-op de verdade (Open Questions, FC-OQ-5); os critérios acima simulam a latência.

## Open Questions

Como o projeto é um hobby sem prazo, "resolver antes de" é um **marco**, e não uma data.

| # | Pergunta | Dono | Resolver antes de |
|---|---|---|---|
| FC-OQ-1 | **Guardar no baú não foi testado no Spike 1.** Conferir no jogo: (a) o evento de inventário de baú do SMAPI (nome, campos, se dispara no anfitrião quando um **farmhand** mexe no baú); (b) como saber que o menu aberto é daquele baú e de qual jogador (o dono do `mutex` do baú, se existir); (c) a prova de `Store` no jogador local. Um mini-spike de baú, como o do Spike 1. | gameplay-programmer | a história do sistema 11 |
| FC-OQ-2 | O anfitrião consegue ler o **regador de um farmhand** (a água) na cópia que tem do inventário dele? Se não, os `Refill` de farmhands ficam `Unverifiable` (O7). | network-programmer | a história do sistema 11 |
| FC-OQ-3 | Como a **foice** entrega a colheita no 1.6 (item no chão ou no inventário) e se o uso com carga do regador gasta uma unidade de água por tile. Fecha os casos 8 e 12 e o AC-FC-34. | gameplay-programmer | a história do sistema 11 |
| FC-OQ-4 | Conferir os alcances do regador por nível (`tool_reach`, FC1), inclusive o encantamento de alcance, e o alcance da colheita à mão, no código do jogo. | gameplay-programmer | a história do sistema 11 |
| FC-OQ-5 | Medir num co-op de verdade (duas máquinas, latência real) a taxa de `AuthorUnclear` falsos e de `TooOld`; meta inicial: menos de 5% das ações de um farmhand ensinando sozinho são descartadas. Calibra `farmhand_position_tolerance` e `observation_max_age_ticks`. | network-programmer, qa-lead | o primeiro jogável em co-op |
| FC-OQ-6 | Como o mod detecta o botão de ação sobre um golem, que é uma entidade própria (tile do cursor, tile em frente, prioridade sobre objetos no mesmo tile), e qual gesto abre o menu do golem (25), já que o botão de ação é do Seguir. | ui-programmer, ux-designer | `/ux-design` do menu do golem |
| FC-OQ-7 | **Reconhecer sozinho que o jogador quer ser seguido** (o que o Pilar 1 promete; hoje é uma exceção, F1). Depois do MVP: que sinais o golem leria (olhar, chamar, andar até ele) e que rede decide. | game-designer, ai-programmer | Vertical Slice |
| FC-OQ-8 | Ensinar fora da fazenda (estufa, minas) com o golem seguindo; hoje só a fazenda é observada (O1). | game-designer | o sistema 38 (Alpha) |
| FC-OQ-9 | A animação "sentar" (Esperando a pessoa) ainda falta no PixelLab; até lá, Parado. | art-director | a história do sistema 22 |
| FC-OQ-10 | **O regador com carga não ensina estilo** (S2d). Quem tem o regador de ouro ou irídio rega muito com carga, e então mostra menos a ordem em que rega. Medir num playtest de meio de jogo quantos exemplos de A1 por dia sobram; se forem poucos, estudar um exemplo por tile do uso com carga, na ordem da área que a ferramenta cobre (CD-GDD-ALIGN, 2026-12-03). | game-designer, creative-director | o playtest de meio de jogo (Vertical Slice) |

**Resolvidas aqui** (decisões do usuário em 2026-12-03):
- Open Question **L1** da locomoção: o sinal de Seguir é falar com o golem (F1); o reconhecimento aprendido virou FC-OQ-7.
- Open Question **16** do contrato: uma observação basta, com aviso e "esquecer" no menu (S6).
- Open Question **22** do contrato: opção do anfitrião `others_can_teach`, ligada por padrão (S7).
- Open Question **25** do contrato: o golem não pergunta antes do primeiro depósito; avisa depois (S8).
- A área no casador: não impede a liberação, só filtra o exemplo de estilo (S3).
