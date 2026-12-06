<!-- PROTOTYPE - NOT FOR PRODUCTION -->
# PROTOTYPE - NOT FOR PRODUCTION — Golem aprendiz no Stardew

**Pergunta:** dentro do Stardew de verdade, ver o golem aprender te seguindo dá a sensação de "mágica", e ele chega a regar e colher do seu jeito num tempo razoável? (a hipótese central do MVP, `design/gdd/game-concept.md`)

**Status:** em andamento (2026-12-04). Golem de pedra completo: regar, pegar água (aprendido), colher, guardar no baú (aprendido; antes disso, só com a bolsa cheia) e limpar ervas e galhos como **lazer** (não aprendido; depois de terminar os afazeres da área, ele vê uma erva, um galho ou uma pedrinha a até 12 tiles, dentro ou fora da área, e resolve tirar; galho dá madeira, pedrinha dá pedra, mato não dá nada; toca o som do jogo ao quebrar). Sons do jogo também ao pegar água ("slosh"), regar e derrubar a água ("wateringCan") e abrir o baú para guardar ("openChest"). Bolsa de 10 itens (não pilhas); tudo que usa as mãos derruba a água; travado com o motivo ("sem água", "sem baú"). Ver o código para os detalhes.

## O que entra

- **O golem de pedra** do PixelLab (`078bd59b`), desenhado a 2×, com as animações de parado, andar, regar, mexer no chão (colher) e sentado.
- **Seguir:** tecla **K** liga e desliga. Seguindo, ele vai atrás de você.
- **Captura** (Spike 1): enquanto ele segue, cada rega (o regador perde água e o tile fica molhado) e cada colheita (a planta madura some e o item entra no seu inventário) vira uma demonstração.
- **Do seu ponto de vista** (condição C6): o exemplo de treino usa a sua posição e os seus últimos tiles regados ou colhidos.
- **Liberação:** a primeira rega libera regar; a primeira colheita libera colher (uma observação basta).
- **Área:** cada demonstração põe o tile e os 8 vizinhos na área. Com a tecla **L** (ou pelo diálogo), você abre o modo de edição: a área aparece no chão em giz. Clique e arraste para selecionar um retângulo, como na área de trabalho: começando fora da área, o retângulo (verde) entra; começando dentro, ele (vermelho) sai. Um clique sem arrastar põe ou tira um tile. **L** de novo fecha e salva. (Como a área vai funcionar no jogo de verdade ainda será decidido.)
- **Água:** o golem tem uma reserva de 8 regas nas mãos. Quando vai regar com as mãos vazias, ele primeiro anda até a água mais perto, pega água (animação de pegar água) e depois rega. Com água nas mãos, ele anda e fica parado com as animações de água; a rega usa a animação parcial enquanto sobra água e a de esvaziar na última. **Derrubar a água:** antes de colher ou de sentar, ele esvazia as mãos (a água se perde), porque o golem de pedra carrega água nas mãos; o dia começa com as mãos vazias. (Roteirizado neste protótipo: no design, encher é uma decisão aprendida.)
- **Cérebro** (Spike 3): uma rede pequena (16 neurônios) dá nota a cada tile candidato; escolhe com softmax (temperatura 0,35, corte `min_p` 0,05). Treina um pouco a cada demonstração (o "repasse da sessão" do Spike 3) e mais à noite.
- **Sozinho:** com o Seguir desligado, ele decide o próximo tile, anda até o lado dele e rega ou colhe. Sem trabalho, ele senta.
- **Dúvida visível:** um "?" quando a dúvida passa de 0,55, com uma pausa antes de agir.
- **Guardar:** à noite, o que ele colheu vai para um baú comum da fazenda (roteirizado neste protótipo).
- **Memória:** o cérebro, as demonstrações e a história ficam salvos por save em `data/` do mod (não entram no save do jogo). Desde 2026-12-06 o arquivo só é gravado **quando o jogo salva** (ao dormir): recarregar o dia sem dormir também desfaz o que o golem aprendeu e o andamento da missão da Robin.

- **Casa inicial** (decisão de 2026-12-04): no primeiro dia com o mod, a casa de pedra aparece colada à casa principal: primeiro à direita, depois à esquerda, subindo ou se afastando um pouco se não houver 3×3 tiles livres (mais a fileira da frente). A base ocupa 3×3 tiles; a arte a 2× tem 4 tiles de largura, centralizada (meio tile sobra de cada lado) e meio tile mais para a frente, sentada na sombra de construção do jogo. Se não houver espaço nenhum, o golem passa o dia sem casa e o mod tenta de novo na manhã seguinte. Ervas, galhos e pedrinhas no lugar são limpos; árvores, plantações e objetos do jogador não. Ela é uma construção de verdade do jogo (`Data/Buildings`), então a **Robin muda de lugar** pelo menu "mover construções" e a colisão vem do jogo; não aparece na lista de construir. A arte a 2× é desenhada por cima; no menu da Robin aparece uma versão reduzida.
- **Morar na casa:** o golem sai pela porta de manhã. Às **19h**, ele termina o que está fazendo, derruba a água e entra. Se estiver te seguindo, continua seguindo; quando você o solta depois das 19h, ele vai para casa.
- **Falar com o golem:** clique com o botão direito nele (de até 3 tiles). Na primeira vez, você dá um nome a ele. Depois, o diálogo oferece: Me siga / Pode trabalhar sozinho, Marcar a área (enquanto marca, um botão "Pronto, terminar a área" fica no alto da tela), O que você já sabe fazer?, Dar outro nome, e Tchau. Passar o mouse sobre ele mostra o nome.


## Lore inicial em teste (2026-12-06)

No primeiro encontro, ao aproximar-se da casa, o golem dorme sentado, desperta e se levanta antes da conversa. O jogador escolhe como cumprimentá-lo e, caso ainda não tenha nome, pode nomeá-lo. Saves existentes podem assistir uma vez sem renomear ou apagar o aprendizado. Após nomear o golem, o tutorial apresenta em sequência a placa, o interior da casa, o bilhete do avô, as anotações de Mara e o aprendizado. Depois, o botão de ação na casa abre o menu opcional para reler essas lembranças. Após o tutorial, a missão aparece no diário a partir do segundo dia. Na carpintaria, fale com Robin e escolha mostrar as anotações para iniciar a cena e o estudo de 14 dias, contando o dia da entrega: entrega no dia 2, conclusão no dia 15. A entrega não expira e não exige item. Depois do prazo, converse novamente com Robin. Saves existentes mantêm nome e cérebro; as lembranças ficam no menu da casa. A introdução usa as animações Dormindo e despertando e Levantando do PixelLab; a transição visual ainda precisa ser testada no jogo. O estudo inicial da Robin tem missão no diário, cena e contagem de dias; a cena da Robin foi vista e aprovada pelo usuário; conclusão após o prazo, diário e mapas modificados precisam de teste. A construção e as melhorias dos tiers continuam por implementar. Testar primeira conversa, menu em save existente, placa, nome e aprendizado após salvar e carregar.
## O que fica de fora (de propósito)

- Andar do jeito do jogador: desde o PR #15 ele anda com a rede de passo do Spike 4 (pré-treinada de fábrica), mas ela ainda não aprende o seu jeito de andar.
- (Encher água, a bolsa de 10 itens e guardar no baú já entraram; veja o Status no topo.)
- Distância pelo caminho nas features: aqui é distância de Manhattan.
- Atenção: se você tirar o mod, a casa fica no save como uma construção sem dados; peça à Robin para demolir antes, num save de teste.
- Multiplayer, a área do jeito final, balões próprios, núcleo aceso.

## Teclas

O jeito normal agora é falar com o golem (botão direito). As teclas ficam como atalhos de teste.

| Tecla | O que faz |
|---|---|
| **G** | cria o golem ao seu lado (ou remove) |
| **K** | liga ou desliga o Seguir |
| **J** | resumo no console do SMAPI |
| **L** | abre ou fecha o modo de editar a área (clique nos tiles para pôr ou tirar) |
| **F7** | amadurece as plantas do mapa (para testar a colheita) |
| **F6** | apaga o cérebro e as demonstrações deste save (recomeçar do zero) |

## Roteiro de teste

1. Num save com um canteiro plantado, aperte **G** e depois **K**.
2. Regue uns 10 a 15 tiles do seu jeito (por linha, em zigue-zague, o mais perto primeiro...). O console mostra cada demonstração.
3. Aperte **K** de novo: ele sai sozinho. Molhe alguns tiles você mesmo antes, ou espere outro dia, para ele ter tiles secos.
4. Durma: à noite ele treina. No dia seguinte, solte-o de novo e veja se rega do seu jeito.
5. Para colher, aperte **F7**, colha alguns com ele seguindo, e solte-o.

### Rega em terra arada vazia

Em um save de teste com um golem que ainda não conhece a rega, ligue **Seguir** e regue um quadrado arado, seco e vazio. Confira com **J** se a demonstração contou e liberou regar. Na mesma área marcada, deixe um quadrado arado vazio seco, outro plantado seco e um já molhado. Deixe também um quadrado seco fora da área e um pedaço de chão sem arar. Escolha **Pode trabalhar sozinho agora** e observe quais quadrados ele molha. Uma lição de rega vale para solo arado seco com ou sem planta. O limite é a área de trabalho. A regra segue valendo nos dias seguintes.

## Achados

Christian relatou que a regra do extra da batata funcionou no playtest e contou 26 plantadas e 26 colhidas. Essa contagem por si só não confirma que houve batata extra.

### Avaliação do primeiro jogável (item 1.11)

O [índice de sistemas](../../design/gdd/systems-index.md#first-playable-criteria) pede que os cinco critérios apareçam numa sessão de teste. Esta avaliação usa o código do protótipo, a documentação do projeto e o relato de Christian. Na versão testada por Christian, o golem só aprendia a regar quando havia uma semente plantada. A correção posterior removeu a exigência de cultivo na captura, na escolha e na execução da rega. A avaliação abaixo não incluiu uma nova sessão no Stardew.

| Critério | Evidência e situação | Como verificar no jogo |
|---|---|---|
| **1. Mudança na sessão** | **Não atendido no código atual.** Em Seguir, o golem acompanha o jogador, registra exemplos e já treina a cada demonstração válida. A rotina de trabalho só roda fora de Seguir. A observação de Christian dizia respeito à captura na versão anterior. A rega espontânea em Seguir continua pendente. | Comece com um golem em branco e cultivos secos ao lado. Observe a reação antes da lição. Mostre 3 a 5 regas e mantenha Seguir ligado. Para passar, o golem precisa regar por conta própria um cultivo seco próximo que antes ignorava. Regar ao selecionar “Pode trabalhar sozinho agora” verifica outro comportamento. |
| **2. Estilo reconhecível** | **Pendente em jogo.** O treino usa a posição do jogador e os últimos alvos para representar a ordem. O [Spike 3](../golemancy-brain-spike-2026-11-28/README.md) mostrou diferenças de estilo fora do jogo, com professores simulados e um cérebro pré-treinado. | Ensine um padrão incomum, como regar cada fileira da direita para a esquerda. Anote quantas demonstrações foram feitas. Solte o golem num canteiro equivalente seco e registre a sequência. Peça a alguém que viu a lição para dizer espontaneamente se reconhece o padrão. |
| **3. Hesitação que se resolve** | **Pendente em jogo.** Quando a nota dos dois melhores alvos fica próxima o suficiente, o código mostra “?” e faz uma pausa antes de seguir com a escolha. Isso permite observar a hesitação. O acerto precisa ser visto no jogo. | Ofereça vários cultivos secos elegíveis e observe o golem trabalhando. Registre pelo menos um “?” seguido de pausa e da rega que o jogador considera correta para aquele ponto do padrão. Anote o alvo e confira que o solo foi molhado. |
| **4. Correção que vence** | **Pendente em jogo.** Uma nova demonstração entra no treino imediato com os exemplos recentes. O código não marca a repetição como correção nem dá prioridade específica a ela. | Anote o alvo escolhido e qual deveria ter sido a próxima escolha. Assim que o quadrado da correção estiver seco, peça que o golem siga e demonstre ali de novo. Repita a decisão com as mesmas opções e observe se ele muda a escolha na mesma sessão ou, no máximo, no dia seguinte. |
| **5. Contraste controlado** | **Pendente em jogo.** O protótipo permite limpar o aprendizado e registrar duas sequências comparáveis. Os resultados do Spike 3 são evidência de simulação. | No mesmo canteiro, compare duas lições com o mesmo número de exemplos, como esquerda para direita e direita para esquerda. Entre tentativas, use duas cópias equivalentes de um save de teste ou F6, que também limpa a área. Reponha as mesmas condições de área, posição inicial, água e cultivos secos. Registre a ordem dos alvos e confira se a diferença acompanha a lição. |

Use um save de teste e o diálogo do golem para alternar entre Seguir e trabalhar sozinho. O atalho **J** mostra o total de demonstrações, as ações aprendidas, as decisões com dúvida e se Seguir está ativo. Anote também a versão testada, o número de exemplos e o que o jogador viu. Se o golem já regar bem antes da primeira demonstração, registre isso como possível falso positivo. O primeiro jogável ainda não passa no conjunto dos cinco critérios.
