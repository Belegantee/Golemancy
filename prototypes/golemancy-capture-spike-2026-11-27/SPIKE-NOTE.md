# PROTOTYPE - NOT FOR PRODUCTION — Spike 1: nota

**Pergunta:** dá para capturar com confiança as ações de regar, colher, vender e encher o regador do jogador no Stardew 1.6 usando só eventos do SMAPI e comparação de estado a cada tick, sem Harmony?

**Resultado: SIM**, com limites conhecidos (abaixo). As quatro ações foram capturadas sem perdas e sem falsos positivos. O custo médio ficou abaixo de 0,1 ms por tick.

## Medido (3 sessões, 2026-11-27, Stardew 1.6.15, SMAPI 4.5.2, save novo, primavera dia 1)

| Ação | Feito pelo jogador | Capturado | Sem dono | Observação |
|---|---|---|---|---|
| Regar | 15 + 15 + 15 | 15 + 15 + 15 | 0 | Tile exato em todas |
| Colher | 15 + 15 | 15 + 15 | 0 | Tile e item certos; a chirívia de qualidade prata casou normalmente |
| Vender | 15 (sessão 2) | 0 | 15 | Bug no mod (abaixo), corrigido |
| Vender | 15 (sessão 3) | 15 (1 + 14) | 0 | Depois da correção: 1 prateada segurada na mão e uma pilha de 14, cada pilha casou certo |
| Encher | 2 + 1 | 2 + 1 | 0 | Sempre no tile de água |

**Desempenho:** a varredura do solo na fazenda custou em média 0,078 a 0,095 ms por tick. Os picos foram de 3,8 a 6 ms, um por sessão. Provavelmente são JIT ou GC, mas isso não foi verificado.

## Aprendizados para o GDD e o ADR

1. **O SMAPI dispara `Player.InventoryChanged` um tick depois da mudança.** Assim, uma mudança de mundo vista no `UpdateTicked` chega antes da evidência no inventário. Toda atribuição precisa de uma fila de pendentes casada nos dois sentidos, com janela de cerca de 6 ticks e expiração em 12. A primeira versão da venda casava só olhando para trás e perdeu tudo.
2. **Cada ação precisa de uma evidência própria:**
   - regar: o regador perde água;
   - colher: o item entra no inventário;
   - vender: o mesmo item sai do inventário;
   - encher: a água sobe no tile de água.

   Sem essa evidência, a mudança vai para "sem dono", e não para a demonstração.
3. **`Crop.growCompletely()` serve para testes** (tecla F7 no spike).

## Não testado (riscos restantes, pequenos)

Nenhum destes casos entrou nas sessões:
- colheita com foice (o item cai no chão, então deve ir para "sem dono");
- aspersor e chuva;
- rega carregada sobre vários tiles;
- regar um tile já molhado;
- multiplayer e split-screen.

Cada um deve ser coberto por um caso de teste quando a captura for implementada para valer.

## Próximo passo

- **Adotar a abordagem:** diff de estado mais evidência no inventário ou no regador, sem Harmony. Registrar no ADR de captura e no `follow-and-capture.md` (Action Observation).
- O pico de 6 ms entra como item de perf a medir de novo com muitos golens e com plantações grandes.
- Seguir para o Spike 2 (entidade golem: warp, colisão, sync, locomoção).
