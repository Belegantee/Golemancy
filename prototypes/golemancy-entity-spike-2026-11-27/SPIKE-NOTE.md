# PROTOTYPE - NOT FOR PRODUCTION — Spike 2: nota

**Pergunta:** um golem que pertence ao mod (não é NPC e nunca entra no save) consegue ser desenhado no mundo, desviar de obstáculos, seguir o jogador quando ele troca de local e não deixar rastro no save, com custo desprezível?

**Resultado: SIM**, com dois pontos para o GDD de locomoção (abaixo).

## Medido (2026-11-27, Stardew 1.6.15, SMAPI 4.5.2, fazenda nova cheia de entulho)

| Ponto | Resultado |
|---|---|
| Seguir entre locais | 7 de 7 trocas (Farm, FarmHouse, BusStop, Town e volta), sempre ao lado do jogador |
| Dormir e salvar | Salvou sem erro. Na manhã seguinte o golem foi colocado ao lado do jogador. Nada foi adicionado a nenhum local |
| Desviar com o A* próprio | Desvia de pedras, galhos e cercas; não atravessou parede. Um caminho típico custa de 0,07 a 1,4 ms |
| Pathfinder do jogo (`findPathForNPCSchedules`, sem NPC) | **Ruim.** Trata como passáveis tiles que bloqueiam o jogador e traça rotas por cima de obstáculos. Gerou 1.477 recálculos seguidos e um pico de 80 ms por tick |
| Profundidade | Nos dois modos `World_Sorted` (`RenderedStep` e `RenderingStep`) o golem fica atrás das árvores e recebe a luz do ambiente ([evidência](evidence/golem-behind-tree.png)). No `RenderedWorld` ele fica sempre na frente. Os 3 modos rodaram sem erro |
| Custo | Atualização 0,014 ms por tick e desenho 0,002 ms por quadro, em média, com o A* |

## Decisões e aprendizados para o GDD e o ADR

1. **Entidade própria, sem NPC e sem Harmony, confirmada.** O golem é um estado do mod desenhado no `RenderedStep` ou `RenderingStep` do `World_Sorted`, com `layerDepth = (y + 63) / 10000`. A persistência fica com o orquestrador de save (via `modData` / `WriteSaveData`), nunca com objetos no local.
2. **Locomoção: A\* próprio.** A passabilidade usada:
   - `isTileOnMap`;
   - não pode ser água;
   - `isTilePassable`;
   - `IsTileBlockedBy(All menos Farmers e Characters, ignorePassables: All)`.

   O pathfinder do jogo foi descartado.
3. **Destino inalcançável é caro.** A busca esgota a região alcançável (cerca de 2.000 nós) em 7 a 12 ms, e repetir o comando repete o custo. Para o GDD:
   - um orçamento de nós por tick, com a busca dividida em vários ticks;
   - cache de "inalcançável" por destino até o mapa mudar;
   - um limite de tentativas.
4. **Recálculo precisa de freio.** Se o próximo tile do caminho fica bloqueado e o novo caminho volta a passar por ele, o recálculo entra em laço. Para o GDD: um número máximo de recálculos por destino e um tempo de espera entre eles.
5. **Picos sem origem conhecida.** Houve um pico de 31 ms na atualização. A métrica só guardava o valor máximo, sem dizer quando nem onde aconteceu. O golem de verdade precisa registrar o momento e a etapa de cada pico (o mesmo vale para o pico de 6 ms do Spike 1).

## Não testado

- Recarregar o save depois de voltar ao título: por construção o golem não entra no save, mas o jogador não fez esse passo.
- Multiplayer e split-screen (sincronia e autoridade do host): pedem uma sessão com dois jogadores.

## Próximo passo

- Adotar a entidade própria com o A* próprio, mais os freios de busca e de recálculo, no `golem-entity.md` e no `locomotion.md`.
- Próximo spike da lista: Spike 3 (a rede aprendendo a regar no harness com `IWorldView`, offline) e o mini-spike do corpo-ferramenta (regar e colher sem `Farmer`).
