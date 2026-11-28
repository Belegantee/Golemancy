# PROTOTYPE - NOT FOR PRODUCTION — Mini-spike corpo-ferramenta: nota

**Pergunta:** um golem que não é `Farmer` consegue regar o solo e colher plantas pelo código do próprio jogo (item certo, qualidade, recrescimento), sem Harmony?

**Resultado: SIM.** Falta ver uma planta que recresce.

## Medido (2026-11-28, Stardew 1.6.15, SMAPI 4.5.2, save novo)

| Ponto | Resultado |
|---|---|
| Colher (`Crop.harvest` com as "mãos" do golem no lugar do Junimo) | 15 de 15, sem erro. Cada item `(O)24` entrou na bolsa do golem; `harvest` devolveu `remove=true` e o `destroyCrop` tirou a planta |
| Efeitos no jogador | Nenhum nas 15: XP de agricultura +0, inventário +0, itens no chão +0 |
| Regar (`HoeDirt.state = HoeDirt.watered`) | 15 tiles com `isWatered=true`; as sementes nesses tiles **cresceram depois de dormir** (o jogador confirmou) |
| Captura do Spike 1 rodando junto | Toda colheita e toda rega do golem foram para "sem dono"; nenhuma foi atribuída ao jogador |
| Passar a bolsa para o jogador (`addItemToInventoryBool`) | Funcionou. O contador do mod saiu errado porque as pilhas se fundem, um bug do spike |

## Decisões e aprendizados para o GDD e o ADR

1. **Colheita:** a subclasse `JunimoHarvester` sobrescreve `tryToAddItemToHut` (que é `virtual`) e nunca entra num local. Depois vem `harvest → destroyCrop`, como o jogo faz. Não precisa de Harmony nem de copiar a lógica de colheita: o jogo cuida do item, da qualidade, da quantidade extra e do recrescimento.
2. **Rega:** basta `HoeDirt.state = HoeDirt.watered`. O crescimento noturno do jogo trata o resto.
3. **A qualidade usa o nível de agricultura do jogador** (`Game1.player`), lido no IL de `Crop.harvest`. Nesta sessão, 15 de 15 saíram com qualidade normal, o que é plausível no nível 0. Decisão para o `farm-tasks.md`: aceitar o nível do jogador (mais simples e justo: o golem colhe como o dono) ou usar um nível do tier, o que exigiria trocar o `Game1.player` durante a chamada ou usar Harmony.
4. **Multiplayer:** como a qualidade sai do `Game1.player`, a colheita deve rodar no host, já que o golem é autoritativo no host. Isso vai para o ADR de autoridade.
5. **O trabalho do golem não polui as demonstrações.** A captura por evidência do Spike 1 já separa as duas coisas sem nenhuma regra extra.
6. **Ferramenta:** o `ilcalls` lista as chamadas no IL de um método do jogo. Vale guardar em `tools/` para a produção, já que a wiki bloqueia acesso automático.

## Não testado

- **Planta que recresce** (vagem, morango, mirtilo). O IL de `Crop.harvest` trata o recrescimento internamente (`RegrowsAfterHarvest`) e deve devolver `remove=false`, mas não vimos isso acontecer. Precisa de um caso de teste na implementação.
- Colheita com foice (plantas de foice, como trigo), plantas gigantes e plantas que dão mais de um item.
- Multiplayer.

## Próximo passo

Os spikes da lista estão fechados. Próximo: os ADRs da Fundação (captura, entidade e autoridade, locomoção, contrato do cérebro), depois o `/design-system brain-decision-contract`.
