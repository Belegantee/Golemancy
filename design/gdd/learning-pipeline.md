# Como o golem aprende a andar e a trabalhar

**Proposta para revisão · 6 de dezembro de 2026 · sistemas 18 e 19.** No primeiro jogável, o Pedra sai de fábrica sabendo dar passos. O jogador mostra quais trabalhos fazer e em que ordem. Cobre a Irídio são hipóteses para testar depois do MVP. A temperatura usada neste ensaio é 0,35, como na DLL. Os rascunhos do contrato e da locomoção ainda indicam temperatura padrão zero. A escolha probabilística pedida pelo jogador precisa entrar na revisão desses documentos.

## O caso do riacho

O canteiro fica ao sul, mas o primeiro passo útil pode ser para leste. A busca de acesso do mod pode dizer qual ponto de ação é alcançável e quanto esforço a viagem merece. Durante a caminhada, a rede recebe os movimentos legais e a opção de esperar, dá uma nota a cada um e sorteia o passo. A ajuda instalada vai além de lembrar a cerca. Quando detecta repetição, procura uma rota no mapa observado e oferece o primeiro vizinho dessa rota como alvo temporário.

No ensaio, lembrar obstáculos ajudou no L curto. O sensor que aprendeu a se aproximar de portões conhecidos falhou no L longo e piorou parte dos retornos depois da mudança. A hipótese seguinte é **aprender quando vale a pena seguir a cerca para descobrir uma saída e em que direção atravessar uma passagem já conhecida**. Um portão pode ser relevante na ida e inútil após a travessia. O caso medido e o programa estão no [ensaio pareado](../../prototypes/golemancy-navegacao-exploracao-2026-12-06/comparacao-pareada/README.md).

## Duas decisões e duas lições

| Decisão | Exemplo durante o dia | Como verificar à noite |
|---|---|---|
| Andar um passo | Enquanto o jogador conduz o golem, registrar o chão que ele podia ver, o trecho da tarefa se conhecido, os candidatos legais e o deslocamento observado. Descartar saltos de mapa e movimentos que o golem não conseguiria fazer. Registrar uma pausa apenas quando houver sinal de que foi intencional. | Comparar preferências em bifurcações equivalentes, inversões, tempo e conclusão. Uma demonstração atravessando um portão vale também no sentido de volta quando houver exemplo desse sentido. |
| Escolher o que fazer | Quando a pessoa rega, registrar os canteiros disponíveis naquele momento, a água nas mãos, a atividade e o alvo escolhido. Registrar novas atividades ao serem demonstradas, conforme o contrato do cérebro. | Em dois canteiros equivalentes, trocar a posição dos canteiros e medir se o golem conserva a ordem ensinada. Medir escolhas de alvo com a caminhada fixada, depois executar a tarefa completa. |

Se o golem escolheu o canteiro certo e ficou preso, a experiência de caminhada registra a falha. A rede de tarefas pode adiar aquele alvo por um tempo. A falha de acesso não deve ensinar que o jogador perdeu o interesse naquele canteiro. Se o Pedra volta várias vezes ao mesmo lugar sem fazer progresso, deve parar, mostrar “Me perdi” e liberar outra tarefa. Reavaliar o alvo depois da espera ou de uma mudança observada. O protótipo já tem desistência e espera por alvo em parte dos fluxos. Conferir o balão e o tempo efetivo até uma nova tentativa no jogo.

Cada golem guarda dois conjuntos de pesos, duas coleções limitadas de exemplos e a versão dos sensores. Entre os exemplos, reservar espaço para os dias anteriores, para as correções recentes do jogador e para episódios raros, como a volta pelo portão. Na prática autônoma, registrar conclusão, demora, bloqueio e o que o golem viu. Atualizar em uma cópia dos pesos pessoais. Misturar demonstrações com prática em lotes pequenos e conferir o estilo anterior antes de adotar a cópia. Premiar completar o trecho e sair de repetições; premiar só a redução da distância ao canteiro penalizaria justamente o desvio do riacho. O professor que conhece o mapa inteiro serve para produzir exemplos sintéticos identificados. Separar esses dados das lições reais.

## Evolução de um mesmo golem

| Tier | Capacidade candidata | O que o jogador deveria conseguir observar |
|---|---|---|
| Pedra | Visão curta, últimos passos e limite de tentativas | Trabalha em caminho preparado e avisa quando se perde. |
| Cobre | Reconhece uma passagem que viu ou que o jogador atravessou | Reaproveita parte do trajeto demonstrado e precisa de menos demonstrações. |
| Ferro | Lembra em que sentido atravessou e de qual lado vinha | Consegue ir e voltar, inclusive quando precisa se afastar do destino. |
| Ouro | Compara duas passagens vistas, o esforço recente e a idade da lembrança | Muda de alternativa depois de encontrar o portão fechado. |
| Irídio | Combina uma visão mais ampla, exploração de bordas e experiências em vários formatos | Completa desvios longos e aprende um atalho novo sem insistir no acesso antigo. |

Manter o identificador, os pesos dos dois cérebros, o histórico de treino, as lembranças por local e o estado do otimizador quando aplicável. Acrescentar entradas com contribuição inicial zero. Guardar uma cópia versionada antes de migrar. Ao desbloquear sentidos, repetir as mesmas observações e o mesmo sorteio e exigir as mesmas probabilidades dentro da tolerância numérica e os mesmos passos nas trajetórias de referência. No ensaio, a nova entrada com peso zero conservou a trajetória da política local em todos os pares. O save e a migração dos cinco tiers ainda dependem de implementação.

Depois da evolução, aumentar os exemplos aproveitados por noite ou o alcance da observação em experiências separadas. Medir quantas demonstrações o mesmo golem precisa até atingir um critério fixo. Uma taxa de ajuste maior também pode apagar uma preferência antiga. Testar a evolução no dia zero, após uma noite, após vários dias de prática e após salvar e carregar. Guardar a versão anterior até validar a nova.

A lembrança de uma passagem inclui local, posição, lado de entrada, última confirmação e resultado da travessia. Uma observação atual substitui a antiga. O tempo torna uma lembrança incerta, dando motivo para olhar de novo. Um trecho fora de vista continua desconhecido. Comparar busca instalada, experiência sem busca e sensores aprendidos separadamente. Registrar em quantos passos cada ajuda esteve ativa. Uma passagem indicada por um professor só entra na memória se estava visível ao golem.

## Quando uma evolução merece entrar no jogo

1. **Congelar a prova antes de ajustar.** Separar mapas de treino, ajuste e teste por família e geometria. Reservar cercas em U, L espelhados, dois portões, becos, treliças, alterações longe da rota direta e um desenho do jogador que o treinador nunca viu. Repetir a tarefa de encher, regar e voltar com o mesmo inventário inicial, limites de tempo e regras de alvo. Registrar versão, pesos, semente da fábrica, mapa e sorteio dos passos.
2. **Comparar os parentes certos.** Bifurcar o save antes da evolução. Um ramo continua no tier anterior e outro evolui. Dar os mesmos dias e demonstrações aos dois. Incluir controles com sensor zerado, memória apagada, exemplos pessoais omitidos e mapa alterado. Manter orçamento, desistência, ponto de ação e temperatura idênticos. Repetir com várias fábricas e fazendas independentes.
3. **Contar o trabalho inteiro.** Por cenário, registrar ciclos concluídos sobre todos os iniciados, motivo de falha, tempo ou decisões até terminar, tempo perdido antes de desistir, revisitas, esperas e inversões. Mostrar também tempo dos pares em que ambos terminam. Para um resumo que inclua falhas, usar tempo até a conclusão com prazo comum e cobrar o prazo inteiro de uma falha. No jogo, usar ticks ativos e relógio da fazenda. Medir decisões até a primeira passagem nova e até completar a volta após a alteração.
4. **Exigir retenção por desafio.** Pré-definir a perda máxima aceitável com o jogador. Como ponto de partida para discussão, 5 pontos percentuais de conclusão nos desafios dominados e 10% de tempo nos pares concluídos. Calcular a diferença pareada e seu intervalo de 95%, reamostrando primeiro fazendas e cérebros, depois os sorteios dentro deles. Verificar todas as famílias com limites simultâneos quando houver promoção conjunta. O limite inferior de conclusão deve ficar acima de −5 pontos e o superior do custo abaixo de +10%. Um resultado inconclusivo pede mais mapas. Um ganho médio no L não compensa perder o caminho simples. Guardar o checkpoint anterior quando uma família falhar.
5. **Exigir ganho visível.** Definir antes da prova uma mudança que importe para o jogador, como terminar uma rodada adicional de canteiros antes do recolher ou fazer sozinho o desvio que exigia ajuda. No jogo, repetir a partir de cópias do mesmo save, alternar a ordem dos candidatos e esconder a versão nos vídeos. Pedir ao jogador que indique onde reconheceu seu jeito de andar, onde houve hesitação e qual golem lidou melhor com o portão. Uma taxa offline maior só libera essa avaliação.

## Treinador no Ryzen e na Radeon

Os atores na CPU executam o ambiente e colhem exemplos com uma versão congelada da política. Uma fila limitada reúne lotes identificados por versão. Um treinador separado na CPU ou GPU estuda os lotes e publica um checkpoint entre rodadas. A avaliação carrega uma cópia só para leitura. Registrar exemplos por segundo, espera da fila, transferência, tempo até o critério e qualidade no conjunto reservado.

Antes de usar pesos do PyTorch, exportar casos fixos com as 19 entradas por candidato, a máscara, a ordem das ações e a temperatura. Comparar notas e probabilidades com o C#, depois alimentar ambos com os mesmos números uniformes para conferir os passos. O microteste da Radeon mede o custo de estudar e copiar um lote. A implementação do treinador de ponta a ponta, a equivalência de pesos entre linguagens e a avaliação por Christian dentro do jogo são os próximos marcos de validação.
