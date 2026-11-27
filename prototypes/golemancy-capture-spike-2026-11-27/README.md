# PROTOTYPE - NOT FOR PRODUCTION — Spike 1: captura de demonstrações

**Pergunta:** dá para capturar com confiança as ações de **regar, colher, vender e encher o regador** do jogador no Stardew 1.6 usando só eventos do SMAPI e comparação de estado a cada tick, **sem Harmony**?

**Status:** concluído em 2026-11-27, veredito SIM.

**Versões:** Stardew Valley 1.6.15 · SMAPI 4.5.2 · ModBuildConfig 4.4.0 · net6.0.

## Como funciona

Não existe evento SMAPI para "tile regado", "cultura colhida" ou "item na caixa de envio". `TerrainFeatureListChanged` só avisa quando um tile é adicionado ou removido, e `ChestInventoryChanged` é só para baús. Então, a cada tick, o mod compara o estado e atribui cada mudança ao jogador local com uma evidência que a confirme:

| Ação | Mudança observada | Evidência de que foi o jogador local |
|---|---|---|
| Regar | `HoeDirt.isWatered()` passa de falso para verdadeiro | `WateringCan.WaterLeft` do jogador caiu nos últimos 6 ticks e o tile está a até 6 tiles dele (ou regador sem fundo em uso) |
| Colher | `HoeDirt.readyForHarvest()` passa de verdadeiro para falso | O item da colheita (`Crop.indexOfHarvest`) entrou no inventário do jogador até 6 ticks antes ou depois |
| Vender | O conteúdo de `Farm.getShippingBin(jogador)` cresce | O mesmo item saiu do inventário do jogador nos últimos 6 ticks |
| Encher | `WaterLeft` sobe | Evidência extra: `CanRefillWateringCanOnTile` no tile da frente |

O que muda sem evidência vai para **"unattributed"** (outro jogador, aspersor, chuva, colheita com foice que derruba itens no chão...). As APIs foram conferidas nos metadados da DLL do jogo e do SMAPI instalados, sem nada de memória.

## Como rodar

1. `dotnet build` nesta pasta: o mod é copiado para `Mods/GolemancyCaptureSpike`.
2. Abra o jogo pelo SMAPI e carregue um save **com culturas maduras** (ou plante nabos e durma alguns dias, regando).
3. Aperte **F9** para zerar os contadores e anote o que você vai fazer (a "verdade").
4. Roteiro sugerido, contando cada ação:
   - regar 10 tiles secos, um a um;
   - uma rega carregada (segure o botão) sobre 3 ou mais tiles;
   - regar um tile **já molhado** (não deve contar);
   - colher 5 culturas maduras com a mão;
   - colocar 3 pilhas diferentes na caixa de envio;
   - encher o regador 2 vezes no lago ou no poço.
5. Aperte **F8**: o resumo aparece no console do SMAPI e o arquivo `capture-log.csv` é gravado na pasta do mod.
6. Testes de ruído (opcional): um dia de chuva, um aspersor, colher com a foice.

## Critério de sucesso

- **SIM:** regar, colher, vender e encher capturados com pelo menos 95% de acerto contra a sua contagem, sem falsos positivos atribuídos a você. O custo da comparação de estado (tempo médio e máximo no resumo) fica bem abaixo de 1 ms por tick numa fazenda com plantação.
- **PARCIAL:** uma ou mais ações falham de forma explicável (ex.: colheita com foice). O GDD documenta o limite ou um patch Harmony pontual, com ADR justificando.
- **NÃO:** a comparação não distingue o jogador de outras fontes, ou o custo por tick é alto. Nesse caso vai Harmony no uso de ferramenta.

## Achados

**Veredito: SIM.** Detalhes em [SPIKE-NOTE.md](SPIKE-NOTE.md).

- Regar 45/45, colher 30/30, encher 3/3 e vender 15/15 depois da correção, com 0 falsos positivos.
- Custo médio abaixo de 0,1 ms por tick, com um pico isolado de até 6 ms por sessão.
- O `InventoryChanged` do SMAPI chega um tick atrasado, então toda atribuição usa uma fila de pendentes casada nos dois sentidos.
- Não testados: foice, aspersor, chuva, rega carregada, multiplayer.
- A tecla F7 (debug) amadurece as plantações do local com `Crop.growCompletely()`.
