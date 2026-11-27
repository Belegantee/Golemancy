# PROTOTYPE - NOT FOR PRODUCTION — Spike 2: entidade golem e locomoção

**Pergunta:** um golem que pertence ao mod (não é NPC e nunca entra no save) consegue ser desenhado no mundo, desviar de obstáculos, seguir o jogador quando ele troca de local e não deixar rastro no save, com custo desprezível?

**Status:** concluído em 2026-11-27, veredito SIM.

**Versões:** Stardew Valley 1.6.15 · SMAPI 4.5.2 · net6.0 · sem Harmony.

## Escopo

- **Entidade:** um objeto C# comum (local, posição e fila de caminho), desenhado pelo mod. Três modos de desenho são comparados para ver qual faz o golem passar atrás de árvores e construções.
- **Locomoção:** A* próprio sobre a passabilidade do local, comparado com o `PathFindController.findPathForNPCSchedules` do jogo, chamado sem NPC.
- **Seguir:** o golem acompanha o jogador. Quando o jogador troca de local (`Player.Warped`), o golem aparece ao lado dele no local novo. Ele dorme e salva junto sem erro.

Fora do escopo: sincronização em multiplayer e split-screen (ficam para outra sessão, com dois jogadores), arte e animação (o golem é um bloco cinza com um núcleo).

## Teclas

| Tecla | Ação |
|---|---|
| **G** | cria ou remove o golem ao seu lado |
| **H** | o golem anda até o tile sob o cursor; os pontos brancos mostram o caminho |
| **K** | liga ou desliga o Modo Seguir (o núcleo fica laranja quando ligado) |
| **L** | troca o pathfinder: A* próprio ou o do jogo |
| **O** | troca o modo de desenho (3 modos) |
| **P** | resumo no console do SMAPI |

## Roteiro de teste

1. Abra o jogo pelo SMAPI e carregue o save. Na fazenda, aperte **G**.
2. **Desvio de obstáculos:** coloque o cursor do outro lado de pedras, galhos ou de uma cerca e aperte **H**. Faça uns 5 caminhos. Depois aperte **L** e repita com o pathfinder do jogo.
3. **Profundidade:** mande o golem passar atrás de uma árvore ou da casa. Aperte **O** para ver os 3 modos e anote em qual ele fica atrás da árvore (e se algum some ou dá erro).
4. **Seguir:** aperte **K** e ande pela fazenda. Depois entre em casa, saia, vá até a cidade pela saída da fazenda e volte.
5. **Save:** com o golem seguindo, durma. Na manhã seguinte veja se ele aparece ao seu lado. Depois saia para o título e recarregue o save: ele não deve existir (G cria de novo), e o jogo não pode dar erro.
6. Aperte **P** e me conte o que viu: travou, atravessou parede, sumiu, ficou na frente da árvore...

## Critério de sucesso

- **SIM:**
  - o golem desvia de obstáculos e nunca atravessa parede, cerca ou pedra;
  - ele segue o jogador entre a fazenda, a casa e a cidade;
  - o save e o carregamento acontecem sem erro e sem rastro do golem;
  - pelo menos um modo de desenho põe o golem atrás das árvores;
  - a atualização e o desenho custam bem menos de 1 ms por tick, e um caminho típico menos de 2 ms.
- **PARCIAL:** funciona, mas um dos pontos exige outra abordagem (por exemplo, nenhum modo de desenho ordena a profundidade). O GDD documenta o limite.
- **NÃO:** sem NPC não dá para desenhar ou mover o golem de forma aceitável. Seria preciso reavaliar a decisão de não usar NPC.

## Achados

**Veredito: SIM.** Detalhes em [SPIKE-NOTE.md](SPIKE-NOTE.md).

- 7 de 7 trocas de local seguindo o jogador; save sem erro; o golem passa atrás das árvores nos dois modos `World_Sorted`; no `RenderedWorld` fica na frente.
- O A* próprio desvia bem e custa menos de 1,5 ms por caminho típico. O pathfinder do jogo passa por cima de obstáculos e foi descartado.
- Pendente para o GDD: destino inalcançável custa de 7 a 12 ms, o recálculo precisa de freio, e os picos de custo precisam ser registrados com a etapa em que acontecem.
