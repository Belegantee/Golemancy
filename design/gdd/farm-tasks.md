# Tarefas da fazenda

> **Status:** Rascunho para revisão · **Sistemas:** 9 (corpo-ferramenta, água e bolsa) e 17 (trabalho autônomo e imitação).

## Visão geral

O golem de Pedra aprende a regar, colher e guardar no baú observando o jogador no Modo Seguir. Quando trabalha sozinho, escolhe entre alvos permitidos, anda até um ponto de ação e usa o próprio corpo como ferramenta. Quando termina os afazeres, pode limpar detritos pequenos por lazer. Arar, plantar, transportar entre baús, propostas de projeto, compras, ânimo e gostos ficam para marcos posteriores. Vender é proibido em qualquer tier.

## Experiência do jogador

O jogador mostra o serviço e reconhece o próprio jeito na ordem em que o golem trabalha. Antes de semear, pode mostrar como regar um quadrado de terra arada vazia e contar com ajuda nos outros quadrados equivalentes que forem elegíveis. Quando falta um recurso, o golem deixa transparecer o motivo para o jogador poder ajudar.

## Regras detalhadas

### Corpo do golem (9)

| Ação | Alvo e condição | Resultado |
|---|---|---|
| Regar (A1, `water`) | Terra arada seca com ou sem cultivo. Requer água e ponto de ação alcançável. | Molha o quadrado existente e gasta uma rega. A ação atua apenas sobre a umidade. |
| Encher (A1, `refill`) | Fonte válida e alcançável, mesmo fora da área. | Enche as mãos em concha. A fonte e o momento podem refletir o que aprendeu. Reabastecer por necessidade faz parte do apoio a A1 e não depende de uma segunda lição obrigatória de encher. |
| Colher (A2, `harvest`) | Cultura madura, alvo permitido e espaço suficiente na bolsa. | Colhe pelo comportamento do jogo e guarda o resultado na bolsa. Preserva culturas imaturas e o comportamento de culturas que voltam a produzir. |
| Guardar (A3, `haul`) | Baú permitido, alcançável e com espaço para receber itens da bolsa, mesmo fora da área. | Transfere os itens que couberem. O que não entrar fica na bolsa. Vale o consentimento dos baús, inclusive preferência pelo baú dos golens quando utilizável, exclusões e carimbo “Não mexa”. Caixa de envio, minicaixa de envio e geladeira ficam excluídas. |

O Pedra carrega água para até **8 regas** nas mãos e começa o dia de mãos vazias. Ao usar as mãos para outro fim, como colher, guardar, limpar ou sentar, derrama a água restante antes do gesto e mostra essa perda na animação. A bolsa comporta **10 itens no total**, contando quantidades, inclusive os recursos do lazer.

A1 e A2 começam bloqueadas até o golem ver uma demonstração válida. A3 ensinada permite escolher **qual baú e quando** guardar a colheita. Antes da lição de A3, a bolsa cheia permite guardar em baú permitido como recurso para destravar a colheita. Os recursos de lazer vão para o baú permitido mais próximo quando o lazer termina, mesmo sem A3. Essas rotinas respeitam as mesmas exclusões e a capacidade do baú.

### Rega antes da semeadura

1. **Observação.** O sistema de captura deve reconhecer a passagem de seco a molhado causada pelo jogador seguido também em terra já arada sem semente ou cultura. Usa as provas de autoria e a fotografia anterior à rega do sistema 11. Chuva, aspersor, ações do golem e rega sem mudança continuam fora do treino do jogador.
2. **Escolha autônoma.** O contrato deve poder oferecer como `water` outro quadrado já arado, seco e sem cultivo, quando estiver elegível. A máscara continua aplicando disponibilidade de água, acesso, reserva do alvo, proteções e o modo de trabalho. No modo Na área, o alvo da rega deve estar na área marcada. No modo Livre, vale o escopo da fazenda e suas proteções. A regra se aplica ao alvo da rega, com acesso a fontes e baús fora da área conforme o contrato.
3. **Execução.** Reconfere a condição de terra arada seca e a elegibilidade ao chegar. Se o quadrado já estiver molhado, a rega é cancelada sem gastar água, com ou sem cultivo. Esta regra substitui a permissão de regar solo molhado prevista no rascunho do contrato.

**Decisão.** É a mesma ação A1 com ou sem cultivo. Uma demonstração válida em qualquer tipo de terra arada seca ensina a regar os dois tipos. O escopo vem da área de trabalho e das proteções do modo ativo, sem regra especial por canteiro ou validade diária.

### Trabalho e imitação (17)

1. Ao entrar em Trabalhar, tirar uma fotografia atual do mundo. O contrato gera os candidatos, aplica a máscara e deixa o cérebro escolher entre os legais. A rede de passos escolhe como chegar ao ponto de ação.
2. Reservar o tile de rega ou de colheita junto com a escolha. O sistema 17 mantém o registro de reservas. Fontes de água e baús são compartilhados e revalidados antes do uso. O anfitrião serializa decisões e aplica mudanças no mundo.
3. Revalidar em trânsito nos intervalos do contrato e antes de agir. Declarar ao diário da captura cada mudança que o golem vai fazer. Registrar o resultado, liberar a reserva pela chave da própria ação e decidir de novo com o estado atual. Trocar de modo, encerrar o dia ou salvar interrompe a ação em curso conforme o contrato. Uma pausa normal mantém o trajeto e a reserva.
4. Se faltar água ou baú e o bloqueio esconder trabalho, usar os motivos do contrato. Com outra tarefa legal, o golem ainda pode trabalhar. Hesitação, espera e falta de trabalho seguem a classificação do contrato.
5. No Modo Seguir, uma demonstração válida pode disparar uma imitação após liberar a atividade. Há uma imitação por vez, com candidatos do tipo demonstrado próximos da ação observada, além de esperar. Valem as proteções da ação. Se esperar ou não houver alvo legal, continua seguindo sem virar Travado por esse pedido. Ao terminar, volta a seguir se o modo continuar ativo. Registra a origem e o id da demonstração para o aprendizado.
6. Quando acaba o trabalho, o golem pode limpar ervas, galhos e pedrinhas comuns por lazer, inclusive fora da área. Erva não dá item, galho dá madeira, pedrinha dá pedra. Usa os sons do jogo e obedece às proteções aplicáveis. Pedras grandes, minério e árvores ficam fora desse lazer. Lazer não é aprendido nem substitui trabalho bloqueado.

## Fórmulas

- Rega concluída em alvo seco: água restante = água anterior − 1. Encher repõe a reserva para 8. Derramar ou iniciar o dia deixa a reserva em 0.
- Carga = soma das quantidades de itens da bolsa. Espaço livre = 10 − carga. A transferência para baú reduz a carga apenas pela quantidade efetivamente aceita.

## Casos de borda

| Situação | Resultado esperado |
|---|---|
| Chove ou o jogador molha o alvo de preparação durante o trajeto | Cancela a rega de preparação, preserva a água e libera a reserva. Uma mudança sem autoria do jogador seguido não vira demonstração. |
| Alvo deixou de ser arado, área mudou, cultura já foi colhida ou acesso foi bloqueado | Revalida e encerra o alvo que perdeu a elegibilidade sem cobrar o recurso da ação cancelada. |
| Bolsa cheia, baú permitido lotado ou excluído | Preserva os itens. Com alternativa utilizável, volta a decidir. Sem alternativa e sem outro trabalho legal, informa o bloqueio conforme o contrato. |
| Dois pedidos para o mesmo quadrado | Só o primeiro adquire o tile. A liberação de uma ação antiga nunca remove uma reserva nova. |
| A pessoa demonstra enquanto o golem está imitando | A captura continua registrando as ações válidas para o treino, sem sobrepor uma segunda imitação. |

## Dependências

| Sistemas | Responsabilidade |
|---|---|
| 4, 13–16 | Fotografia do mundo, consentimento, candidatos, máscara, pontuação e resultados. [Contrato do cérebro](brain-decision-contract.md) |
| 5–6 | Entidade, água e bolsa no estado do golem, ciclo do dia, persistência e retorno após carregar. [Índice de sistemas](systems-index.md) |
| 7 | Ponto de ação, percurso, passos e perda do caminho. [Locomoção](locomotion.md) |
| 8, 20–21 | Modo Livre, modo Na área, demarcação e preferência de área. A filtragem de exemplos de estilo no modo Livre segue em aberto. [Risco, carimbo e modo livre](../quick-specs/action-risk-and-stamp.md) |
| 10–12, 18 | Captura, liberação, pedido de imitação e treino. A observação de rega sem cultivo precisa ser alinhada com a tabela `Water` da captura e a fonte `water` do contrato, hoje descritas como tiles de cultura. [Seguir e captura](follow-and-capture.md) |
| 22–25 | Gestos do corpo, sinais de dúvida, motivos de bloqueio e diálogo do golem. [Índice de sistemas](systems-index.md) |

## Valores para ajuste

- Pedra: 8 regas e 10 itens são as referências do protótipo e do design de atividades. [Atividades e tiers](../quick-specs/golem-activities-and-tiers.md)
- O protótipo busca lazer a até 12 quadrados. O valor serve como referência de teste. [Estado do projeto](../../docs/ESTADO-DO-PROJETO.md)
- Intervalos de espera e revalidação e raio de imitação vêm do contrato. Alcance e duração da rega de preparação aguardam decisão.

## Critérios de aceite

1. **Observação, no jogo.** Com o golem em branco seguindo o jogador, regar terra arada seca sem cultivo gera um exemplo válido de A1 mesmo sem água nas mãos do golem. Repetir sobre terra já molhada e testar chuva ou aspersor sem ação do jogador gera zero exemplos.
2. **Trabalho, no jogo.** Depois da lição e com água, em Trabalhar, o golem de Pedra rega outro quadrado arado seco e vazio elegível antes da semeadura. Num canteiro misto, também continua apto a regar culturas em terra seca. Em Na área, a rega fica dentro da marcação. Terra intacta, terra vazia já molhada e alvos excluídos pela máscara ficam como estavam. A rega não ara nem planta.
3. **Mudança de estado, em teste de integração.** Se alguém molhar o alvo de preparação antes de o golem despejar água, não há novo efeito nem gasto. Se o alvo perder acesso ou elegibilidade, a ação termina e a reserva é liberada.
4. **Recursos, no jogo.** O golem começa o dia sem água, enche as mãos em fonte acessível, consegue oito regas em alvos secos e precisa reabastecer para a nona. Com água restante, colher ou sentar mostra o esvaziamento. Só colhe culturas maduras quando seus produtos couberem na bolsa, sem passar de dez itens.
5. **Depósito, em teste de integração.** Antes de aprender A3, com a bolsa cheia, guarda em baú permitido. Após aprender, pode guardar com a bolsa ainda com espaço. Com baú cheio ou carimbado e nenhuma alternativa, preserva os itens e mostra o bloqueio se não houver outro trabalho. Caixa de envio, minicaixa e geladeira não recebem itens. Se o baú aceitar só parte, o restante continua na bolsa.
6. **Imitação e reserva, em teste de integração.** A primeira demonstração válida pode gerar a primeira imitação, sem sair de Seguir. Falta de água durante a imitação não causa Travado. Dois candidatos simultâneos não executam a mesma rega ou colheita no mesmo alvo. A reserva é liberada ao invalidar ou interromper a ação.
7. **Lazer, no jogo.** Sem afazeres, o golem escolhe detritos pequenos próximos, inclusive fora da área, sem demonstração. Madeira e pedra entram na bolsa e vão ao baú permitido ao fim; erva não gera item. Pedra grande e veio de minério permanecem no lugar.

Os critérios descrevem a entrega do MVP. A limitação da rega observada por Christian no protótipo é evidência de playtest, e a rega de preparação descrita aqui ainda precisa ser implementada e testada.
