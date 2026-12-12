# Quick Spec: Risco das ações, carimbo "Não mexa" e modo livre

> **Status**: Draft (direção aprovada pelo usuário em 2026-12-04; valores e detalhes abertos)
> **Created**: 2026-12-04
> **Origem**: conversa de design sobre o golem substituir o Automate por treinamento sem gastar todos os recursos nem estragar a fazenda
> **Alimenta**: `brain-decision-contract.md` (máscara de candidatos antes da rede), `work-area.md` (área opcional), `golem-activities-and-tiers.md` (risco por atividade), `golem-feedback.md` (opção de modo no diálogo), roteiro de artes (ícone do carimbo)
> **Atualização 2026-12-05:** comprar deixou de ser "nunca": vira exceção dentro de uma proposta aprovada (`golem-proposals-and-mood.md`). As ações de risco 3 ou mais também podem chegar ao jogador como **proposta** (licença do Cobre, projetos do Ferro em diante).

## Princípio (decisão do usuário, 2026-12-04)

**O máximo de liberdade para os golens, sem que eles destruam a fazenda, e com a base sempre apresentável.** A área deixa de ser obrigatória: por padrão o golem trabalha na fazenda toda, menos no que o jogador carimbou como proibido. Por trás do carimbo, regras de bom senso protegem o que o jogador esqueceu de carimbar.

A trava acontece **antes da rede**: o cérebro só escolhe entre candidatos que a trava de risco já liberou. A rede nunca "aprende" a passar por cima de uma trava.

## 1. Escala de risco

O risco de uma ação mede cinco coisas: se **consome** algo, se **muda a fazenda** de um jeito difícil de desfazer, se **destrói valor**, se **mexe em coisa de outros** e se **mexe com dinheiro**. A repetição agrava tudo (arar 1 tile é nada; arar 500 estraga a fazenda).

| Risco | Ações | Quando o golem pode fazer sozinho |
|---|---|---|
| **0** | regar, colher o que está maduro, limpar ervas, galhos e pedrinhas, guardar no baú, recolher o que a máquina produziu | depois de aprender; em qualquer lugar sem carimbo |
| **1** | arar, adubar o solo, pôr feno no cocho | em qualquer lugar sem carimbo, seguindo a regra de forma arrumada (B3) |
| **2** | plantar, pôr fertilizante, abastecer máquinas (barril, forno, pote de conserva) | só com itens que ele viu o jogador usar naquela tarefa (B5) |
| **3** | cortar árvores **dentro da fazenda**, tirar planta que não está madura, pôr cercas e caminhos | **só com o seu ✔** (licença do Cobre, propostas do Ferro em diante; o Pedra nunca faz risco 3). Decisão de 2026-12-05. |
| **3 sem pedir** | quebrar **pedras grandes** (nunca são úteis ao jogador); cortar árvores **fora da fazenda**, sempre tirando o toco (fora da fazenda, com o toco tirado, a árvore tem 20% de chance por noite de voltar como muda; com o toco, não volta: wiki Trees, 1.6) | sozinho, se viu o jogador fazer, e dentro do limite por dia (B4). Decisão do usuário de 2026-12-05. |
| **4** | abrir baús carimbados, mexer em plantações de outro jogador no co-op, lidar com animais além de alimentar | nunca sozinho (no co-op, só com permissão do dono) |
| **5** | comprar, vender, pagar qualquer coisa | **vender: nunca** (decisão de 2026-12-01). **Comprar: só dentro de um plano aprovado** pelo jogador, com item, quantidade, loja e teto em ouro definidos; se algo mudar, ele pausa em vez de improvisar (decisão de 2026-12-05, `golem-proposals-and-mood.md` seção 5). Pagar qualquer outra coisa: nunca. |

## 2. O carimbo "Não mexa"

- **Desenho:** o rostinho do golem dentro de um círculo com a barra de proibido.
- **Como se ganha:** vem junto com o primeiro golem (na carta ou na casa). É uma ferramenta do inventário do jogador.
- **No que se carimba:** baú, árvore, máquina, objeto, e um pedaço de chão (arrastando, como a marcação da área hoje). Carimbar de novo tira o carimbo.
- **O que o carimbo faz:** nenhum golem mexe no que está carimbado. Num baú carimbado, ele não guarda nem tira nada. Num chão carimbado, ele não age em nada daquele tile.
- **Fazenda apresentável:** as marcas do carimbo só aparecem enquanto o jogador segura o carimbo, ou por um instante logo depois de carimbar. No resto do tempo ficam invisíveis.
- **Co-op:** o carimbo vale para todos os golens da fazenda; qualquer jogador pode carimbar e tirar.
- **Save:** a marca fica em `modData` do objeto, da árvore ou do local (para tiles), sem tipos próprios no save.

## 3. Modo livre e área opcional

Cada golem tem um modo, escolhido no diálogo com ele:

- **Livre (padrão):** trabalha na fazenda toda, menos no que está carimbado.
- **Na área:** só trabalha dentro da área marcada (o modelo de área atual).

No modo livre, a área que o golem aprende ao seguir o jogador continua existindo, mas como **preferência**, não como muro: entra nas features da rede ("está onde o jogador costuma trabalhar"), então ele tende a trabalhar ali sem ficar preso.

## 4. Regras de bom senso (valem sem carimbo)

- **B1. O que o jogador construiu ou decorou é intocável:** cercas, caminhos, pisos, móveis, espantalhos, construções. Nunca ara sobre caminho ou piso.
- **B2. O que tem dono claro é preservado:** árvores frutíferas, árvores com extrator de seiva, plantações que ainda não estão maduras, e o que outro jogador plantou.
- **B3. Arar só em forma arrumada:** encostado em terra já arada, completando ou estendendo retângulos, como o jogador faria. Nunca um buraco solto no meio do gramado.
  - **Por tier (decisão de 2026-12-10):** o **Cobre** só refaz lavoura que você já fez (terra que voltou a ser grama) e fecha buracos entre fileiras aradas; nunca aumenta a lavoura. **Estender** a lavoura (uma fileira nova colada na beira, quando tem mais sementes do que terra arada) fica para o **Ferro**, que já acumulou conhecimento suficiente para decidir isso.
- **B4. Ações que não se desfazem têm limite por dia** (quebrar pedras grandes; cortar árvores fora da fazenda, tirando o toco), e só acontecem se o golem viu o jogador fazer. Árvores **dentro** da fazenda nunca são cortadas sem o seu ✔ (decisão de 2026-12-05).
- **B5. Baús:** guarda em qualquer baú sem carimbo, mas só **tira** um item se viu o jogador usar aquele item naquela tarefa. Um baú esquecido sem carimbo não é esvaziado à toa. Uma **reserva mínima** por item ("nunca deixe menos de 10 madeiras") fica como opção extra para quem quiser.

## 5. Escopo

- **MVP:** o golem de pedra só faz ações de risco 0. Entram no MVP: o "Não mexa" em baús, a escolha de modo (livre ou na área) e a trava antes da rede. **Decisão do usuário de 2026-12-06:** no baú, a marca é um **botão na tela do baú aberto** (ao lado de cores, empilhar e organizar), e não um carimbo no inventário. O carimbo como ferramenta fica para quando a marca chegar a árvores, objetos e chão.
- **Vertical Slice em diante:** o carimbo em árvores, objetos e chão; as regras B1 a B5, conforme chegam arar (A5), plantar (A6), transportar (A8), árvores (A10) e abastecer máquinas.

## Tuning knobs

| Knob | Valor inicial | Faixa segura | O que afeta |
|---|---|---|---|
| `IrreversiblePerDay` | 3 | 0 a 10 | quantas ações de risco 3 cada golem faz por dia (B4) |
| `StampShowSeconds` | 2 | 0 a 5 | quanto tempo as marcas aparecem depois de carimbar |
| `DefaultMode` | Livre | Livre ou Na área | o modo de um golem novo |

## Em aberto

- **OQ-R1:** o limite de B4 é por golem ou pela fazenda toda?
- **OQ-R6:** tocos grandes da fazenda (que dão madeira de lei) ficam junto com as pedras grandes (sem pedir) ou com as árvores (pedem o ✔)?
- **OQ-R2:** o carimbo de chão por arrasto pode ser grande (uma região inteira) ou só tile a tile?
- **OQ-R3:** como o golem mostra que quis fazer algo e o carimbo impediu (balão próprio, ou nada)?
- **OQ-R4:** a regra B3 precisa de uma definição exata de "forma arrumada" antes de arar entrar.
- **OQ-R5:** o modo livre muda a "liberação por uma observação"? (Hoje a área filtra o exemplo de estilo; no modo livre, o que filtra?)
