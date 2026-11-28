# PROTOTYPE - NOT FOR PRODUCTION — Spike 3: a rede aprende a regar (harness offline)

**Pergunta:** uma rede pequena (MLP) que dá nota a ações candidatas legais, a partir de features feitas à mão, aprende o **estilo de rega do jogador** com poucos dias de demonstração? O teste roda fora do jogo, através de `IWorldView`, e o treino precisa caber no orçamento da noite.

**Status:** concluído em 2026-11-28, veredito SIM. Detalhes em [SPIKE-NOTE.md](SPIKE-NOTE.md). A saída completa da última rodada está em [results.txt](results.txt).

## Como funciona

- **O mundo:** uma fazenda em grade de 16×12, com a área de trabalho, plantas, algumas já molhadas, um lago, pedras e uma reserva de água de 8 (golem de pedra). Tudo passa por `IWorldView`, a mesma interface que o adaptador do Stardew vai implementar.
- **Os professores:** três "jogadores" programados, cada um com seu estilo.
  - *Nearest:* rega o tile seco mais perto.
  - *Reading:* rega em ordem de leitura, linha por linha, da esquerda para a direita.
  - *Serpentine:* termina a linha em que está, a partir da ponta mais perto.
  - Os três só enchem o regador quando ele acaba.
- **A máscara de regras duras:** só tiles alcançáveis; regar exige água; encher exige não estar cheio. **Regar um tile molhado continua legal**: a rede tem que aprender a não fazer isso.
- **As features:** 21 usadas e 8 reservadas para os outros tiers. Incluem distância, ranking, posição relativa e relação com o último tile regado (CD C3: features capazes de codificar estilo).
- **O cérebro:** MLP 29 → 16 (tanh) → 1 nota por candidato, softmax entre os candidatos. Treino por imitação (entropia cruzada contra a escolha do professor, empates divididos) com Adam. A prática opcional usa REINFORCE com recompensa densa, regularizado pelas demonstrações.
- **O cérebro inicial:** pré-treinado no estilo Nearest em 300 fazendas aleatórias.
- **A avaliação:** 5 fazendas (sementes) × 30 dias novos na mesma fazenda, mais 30 fazendas novas. O golem decide sozinho (argmax), e a concordância compara cada escolha com a do professor no mesmo estado.

## Como rodar

```
dotnet run -c Release
```

Leva cerca de 85 s e escreve as tabelas no console.

## Achados

- **Aprende o estilo com 2 a 3 dias de demonstração**, partindo do cérebro inicial:
  - Reading: 39% de concordância sem demonstração, 80% com 1 dia, 99% com 2 dias;
  - Serpentine: 77% → 92% com 3 dias e 95% com 5.
- **Generaliza para fazendas novas:** 98 a 99% no Reading.
- **Nunca regou tile molhado e nunca ficou parado com trabalho**, exceto alguns casos raros depois da prática.
- **Uma única passada durante a sessão quase não move a rede (41%).** Repassar tudo o que foi visto na sessão a cada nova decisão dá 93% com 2 dias e 99% com 3, custando de 26 a 41 ms por dia, espalhados.
- **Com um jogador imperfeito** (30% das escolhas fora do próprio estilo), a concordância cai para 81 a 91% no Reading. Ele ainda conclui 100% da rega.
- **A prática (REINFORCE) não ajudou na rega e afastou o golem do estilo Serpentine:** 10 noites → 95% concluído, mais tiles molhados regados e mais paradas com trabalho.
- **Custo:** a noite com 3 dias e 30 épocas leva 250 ms; uma decisão com 34 candidatos leva 108 µs; uma atualização leva 91 µs; são 497 parâmetros.
