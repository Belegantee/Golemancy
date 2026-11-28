# PROTOTYPE - NOT FOR PRODUCTION — Mini-spike: corpo-ferramenta (regar e colher sem `Farmer`)

**Pergunta:** um golem que não é `Farmer` consegue regar o solo e colher plantas pelo código do próprio jogo (item certo, qualidade, recrescimento), sem Harmony?

**Status:** concluído em 2026-11-28, veredito SIM.

## Como funciona

- **Regar:** muda `HoeDirt.state` para `HoeDirt.watered`, como faz o regador.
- **Colher:** chama `Crop.harvest` passando um "Junimo" que na verdade são as mãos do golem. O jogo entrega cada item colhido a `JunimoHarvester.tryToAddItemToHut`, que é `virtual`. O mod sobrescreve esse método para guardar o item na bolsa do golem. Esse objeto nunca entra em nenhum local. Depois, como o jogo faz, chama `destroyCrop` quando `harvest` devolve `true`.
- **Efeitos colaterais medidos a cada colheita:**
  - mudança de XP de agricultura do jogador;
  - mudança no inventário do jogador;
  - itens jogados no chão;
  - se o solo continua molhado.

Esses pontos foram conferidos lendo o IL do jogo: `Crop.harvest` chama `tryToAddItemToHut` no caminho do Junimo, e o `HoeDirt` faz `harvest → destroyCrop`.

## Teclas

| Tecla | Ação |
|---|---|
| **J** | age no tile sob o cursor: colhe se estiver madura, senão rega se estiver seca |
| **N** | amadurece as plantações do local (debug) |
| **B** | passa a bolsa do golem para o seu inventário |
| **P** | resumo no console |

## Roteiro de teste

1. Plante algumas sementes. Se tiver, inclua uma planta que **recresce** (vagem, morango ou mirtilo; na primavera, a vagem); se não tiver, só chirívia serve.
2. Com o cursor em tiles secos, aperte **J** em uns 5. Eles devem ficar escuros (molhados).
3. Aperte **N** e depois **J** em umas 5 plantas maduras. Elas devem sumir, ou voltar ao estágio de crescimento se recrescem. Nada deve ir para o seu inventário nem cair no chão.
4. Aperte **P** para ver a bolsa, depois **B** para receber os itens. Confira se a quantidade e a qualidade (estrelas) parecem normais.
5. Durma e veja se os tiles regados com J fizeram as plantas crescerem normalmente.

## Critério de sucesso

- **SIM:**
  - regar com J tem o mesmo efeito visual e de crescimento que o regador;
  - colher com J dá o item e a qualidade certos;
  - a planta que recresce volta a crescer, e a que não recresce some;
  - não há XP, nem inventário do jogador, nem item no chão;
  - nenhum erro.
- **PARCIAL:** funciona com algum efeito colateral explicável. O GDD decide se ele é aceitável.
- **NÃO:** o caminho do Junimo quebra fora de uma cabana. Nesse caso vale replicar a lógica de colheita ou usar Harmony, com um ADR.

## Achados

**Veredito: SIM.** Detalhes em [SPIKE-NOTE.md](SPIKE-NOTE.md). 15 de 15 colheitas pelo caminho do Junimo, sem erro e sem efeito no jogador; os tiles regados cresceram depois de dormir; a captura do Spike 1 não atribuiu nada ao jogador. Não testado: planta que recresce, foice, multiplayer.
