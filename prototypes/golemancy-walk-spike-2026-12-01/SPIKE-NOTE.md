# PROTOTYPE - NOT FOR PRODUCTION — Spike 4: nota

**Pergunta:** uma rede pequena consegue escolher **cada passo** do golem (andar e seguir aprendidos), num mapa parecido com uma fazenda, com um treino mínimo de fábrica que dê "primeiros passos" desajeitados, e melhorar imitando os passos do jogador, com pouco travamento e custo baixo?

**Resultado: SIM** no harness. O plano B (o A\* do Spike 2) não é necessário por enquanto; os limites estão abaixo.

## Como foi testado

- Mapa de 24×18 com trilhas, canteiro, lago, cercas com vãos e grupos de pedras e árvores, gerado com semente fixa.
- A cada passo o golem dá nota aos movimentos legais (norte, leste, sul, oeste, ficar) com a mesma rede do contrato de decisão (MLP com 16 neurônios escondidos e softmax; sorteio com temperatura 0,35).
- Ele só tem **sentidos locais**: direção ao alvo, uma **visão** de raio R (o menor caminho só dentro dessa janela), o tipo do próximo tile (trilha, canteiro, grama), quantas vezes passou ali há pouco, o passo anterior e a direção em que o jogador está andando. Não há planejador global.
- **Fábrica:** imitação de um andador genérico (menor caminho) por K passos rotulados, com ou sem DAgger (o próprio golem anda e o professor corrige onde ele está).
- **Jogador:** prefere trilhas e evita canteiros; o golem vê N passos dele e imita.
- 5 sementes × 40 trajetos e 3 sessões de seguir por célula. Saída completa em [results.txt](results.txt).

## Medido

| Treino de fábrica | Chega ao destino | Passos a mais | Segue o jogador (≤ 3 tiles) | Perdido |
|---|---|---|---|---|
| nenhum | **2%** | ×3,2 | 6% | 72% |
| 20 passos (DAgger) | 72% | ×1,08 | 69% | 19% |
| 40 a 60 passos (DAgger) | 93% a 94% | ×1,05 a ×1,07 | 93% a 95% | ~1% |
| 100 passos (DAgger) | 97% | ×1,03 | 100% | 0% |
| 3.000 a 10.000 passos | 97% a 99,5% | ×1,02 a ×1,04 | 100% | 0% |

- **Sem treino ele "nem anda"** (2% de chegada, perdido 72% do tempo), como você previu. **Com dezenas de passos de fábrica já anda.** A faixa de 40 a 60 passos com DAgger dá um andar que chega quase sempre, mas ainda erra a escolha entre caminhos iguais em ~20% dos passos: é o ponto mais próximo dos "primeiros passos".
- **Visão como sentido de tier (mapas com 3 cercas):** raio 0 chega em 77% e volta atrás em 36% dos passos (anda em zigue-zague e se perde atrás de cercas); raio 2: 89% e 15%; raio 4: 94% e 8%; raio 8: 99% e 2%. Ou seja, **um golem de Pedra com pouca visão anda visivelmente mais desajeitado perto de obstáculos**, e o tier melhora isso. É o "mais sensores" que você descreveu.
- **Estilo do jogador:** sem demonstração, o golem anda 9% a 11% nas trilhas e 6% nos canteiros; com 200 a 600 passos do jogador, passa a 18% a 23% nas trilhas e 1% a 2% nos canteiros (o jogador: 25% a 28% e 0,7%). Ele **pega o jeito de andar** em poucos minutos de caminhada.
- **Custo:** 7,5 µs por passo (sentidos + 5 candidatos). O treino de fábrica com 3.000 passos leva 0,5 s, uma vez, fora do jogo.

## Decisões e aprendizados para o GDD de locomoção

1. **Andar aprendido é viável e barato.** A rede escolhe cada passo; o treino de fábrica de andar é pequeno (dezenas a centenas de passos) e é a única coisa pré-treinada do golem.
2. **A visão é um sentido por tier.** Proposta provisória para o GDD de Tiers: Pedra 2, Cobre 3, Ferro 4, Ouro 6, Irídio 8. A falta de jeito do golem de Pedra vem daí, e não de um defeito.
3. **DAgger na fábrica** (o golem anda e o professor corrige onde ele está) rende mais com poucos passos do que só imitar o professor.
4. **O jeito de andar vem dos passos do jogador**, como as outras decisões. As features de tipo de tile (trilha, canteiro, grama) são as que carregam esse estilo.
5. **"Primeiros passos" = pouco treino + pouca visão + animação.** Nas métricas, o andar já é quase reto com 40 a 60 passos; o que o jogador vai ver como "desajeitado" sai também do sorteio, da visão curta da Pedra e da animação (art bible: novato curvado, pausas).

## Limites (por que é SIM só no harness)

- **Grade de tiles, um passo por tick.** O Stardew move em pixels e o golem já anda entre tiles (Spike 2); falta ver o mesmo comportamento no jogo.
- **A "visão" usa o menor caminho dentro da janela** como sentido. As decisões são aprendidas, mas o sentido em si é calculado. Sem ele (raio 0), o golem anda bem em campo aberto e mal perto de cercas.
- **Não testado:** reconhecer **se** o jogador quer ser seguido (aqui o Modo Seguir é um comando), obstáculos que se movem (o jogador, outros golens, NPCs), trocar de mapa, e a sensação de "criança dando os primeiros passos" na tela.
- O jogador é programado e consistente; um jogador real anda menos certinho.

## Próximo passo

- Registrar no índice que o Spike 4 deu SIM e levar estes números ao `locomotion.md`.
- Depois, a sensação na tela: um teste dentro do jogo com o golem do Spike 2 escolhendo os passos com esta rede (o andar que o jogador **vê**).
