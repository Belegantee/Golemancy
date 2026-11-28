# PROTOTYPE - NOT FOR PRODUCTION — Spike 3: nota

**Pergunta:** uma rede pequena que dá nota a ações candidatas legais, a partir de features feitas à mão, aprende o estilo de rega do jogador com poucos dias de demonstração, offline através de `IWorldView`, dentro do orçamento da noite?

**Resultado: SIM**, num harness com jogadores programados. O risco que sobra é o jogador de verdade, e isso só o primeiro jogável responde.

## Medido (2026-11-28; 5 fazendas × 30 dias por célula; tudo com semente fixa)

| Situação | Concordância com o estilo | Rega concluída |
|---|---|---|
| Cérebro inicial (Nearest), sem demonstração, jogador Reading | 39% | 100% |
| + 1 dia de demonstração | 80% | 100% |
| + 2 dias | 99% (98% em fazendas novas) | 100% |
| Jogador Serpentine, do cérebro inicial: 0 / 2 / 3 / 5 dias | 77 / 88 / 92 / 95% | 100% |
| Do zero (sem cérebro inicial), Reading, 2 dias | 99% | 99% |
| Jogador imperfeito, 30% fora do estilo, Reading, 5 dias | 91% | 100% |

- **Regar tile molhado:** 0 por dia em todas as células só com imitação. A web demo tinha esse problema; aqui a feature "molhado" mais a imitação resolvem.
- **Ficar parado com trabalho:** cerca de 0 com imitação.
- **Custo:**

  | Operação | Tempo |
  |---|---|
  | Noite com 3 dias de demonstração (91 decisões × 30 épocas) | 250 ms |
  | Noite de prática (10 dias + 3 épocas de imitação) | 75 ms |
  | Uma decisão (máscara + features + nota, 34 candidatos) | 108 µs |
  | Uma atualização | 91 µs |

  São 497 parâmetros.

## Decisões e aprendizados para o GDD

1. **Imitação é o motor; a prática fica desligada para a rega no MVP.** O REINFORCE não melhorou nada que a imitação já fazia. Em 10 noites ele afastou o golem do estilo Serpentine (concluído 100% → 95%, mais tiles molhados regados). Isso confirma o risco do CD C3. Se a prática voltar mais tarde (atividades sem demonstração suficiente), ela precisa de uma âncora mais forte no estilo demonstrado e de um teste de "estilo sobrevive a N noites".
2. **O "sinal imediato" é viável.** Uma passada simples durante a sessão não serve (cerca de 41%). Repassar a sessão inteira a cada decisão nova chega a 93% com 2 dias e 99% com 3, custando 26 a 41 ms por dia, espalhados em atualizações de 91 µs. Isso responde à pergunta aberta do `learning-pipeline.md`: dá para o golem mudar o comportamento já na sessão, sem esperar a noite.
3. **O cérebro inicial ajuda pouco quando o estilo é diferente, mas não atrapalha.** Do zero, 2 dias dão o mesmo resultado. O valor dele é o golem já saber regar no dia 1 (100% concluído, sem tile molhado) antes de qualquer demonstração.
4. **O treino da noite precisa de orçamento.** Ele custa cerca de 85 ms por dia de demonstração com 30 épocas, e isso cresce com o histórico. O `learning-pipeline.md` deve limitar o número de dias guardados (ou fazer amostragem) e as épocas, com o orçamento medido no `DayEnding`.
5. **As features de estilo precisam de cuidado.** O estilo Reading fica quase direto com as features de ranking (y, x), e o Serpentine depende de "mesma linha que o último" e "distância do último". Um estilo que as features não codificam não seria aprendido. A lista de features é o lugar onde o estilo cabe ou não cabe, e por isso o contrato do cérebro deve testar cada feature contra estilos reais gravados.
6. **O layout com posições reservadas funciona.** As 8 posições zeradas não atrapalharam o treino.

## Limites (por que é SIM só no harness)

- Os professores são **perfeitamente consistentes**, e as features foram escritas conhecendo os estilos. Os resultados são otimistas. O ruído de 10 a 30% é uma aproximação do jogador real, e não o jogador real.
- O mundo é simplificado: tiles em grade, andar = distância BFS, regar 1 tile por ação, sem rega carregada, sem tempo do relógio, sem outras atividades disputando o golem.
- O ponto de decisão real continua sendo o **primeiro jogável no jogo**, com demonstrações capturadas como no Spike 1.

## Próximo passo

- Fechar os spikes com o mini-spike do corpo-ferramenta (o golem regar e colher sem ser um `Farmer`). Depois vêm os ADRs da Fundação e o `/design-system brain-decision-contract`.
- Levar para o contrato do cérebro: o layout de features de estilo (com as 8 posições reservadas), a máscara que mantém "regar molhado" legal, e o `DecisionRecord`. Levar para o `learning-pipeline.md`: o repasse da sessão como sinal imediato, a prática desligada para a rega, e o orçamento da noite.
