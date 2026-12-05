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
- **Memória:** o cérebro e as demonstrações ficam salvos por save em `data/` do mod (não entram no save do jogo).

- **Casinha inicial** (decisão de 2026-12-04): no primeiro dia com o mod, a casinha de pedra aparece colada à casa principal: primeiro à direita, depois à esquerda, subindo ou se afastando um pouco se não houver 3×3 tiles livres (mais a fileira da frente). A base ocupa 3×3 tiles; a arte a 2× tem 4 tiles de largura, centralizada (meio tile sobra de cada lado) e meio tile mais para a frente, sentada na sombra de construção do jogo. Se não houver espaço nenhum, o golem passa o dia sem casinha e o mod tenta de novo na manhã seguinte. Ervas, galhos e pedrinhas no lugar são limpos; árvores, plantações e objetos do jogador não. Ela é uma construção de verdade do jogo (`Data/Buildings`), então a **Robin muda de lugar** pelo menu "mover construções" e a colisão vem do jogo; não aparece na lista de construir. A arte a 2× é desenhada por cima; no menu da Robin aparece uma versão reduzida.
- **Morar na casinha:** o golem sai pela porta de manhã. Às **19h**, ele termina o que está fazendo, derruba a água e entra. Se estiver te seguindo, continua seguindo; quando você o solta depois das 19h, ele vai para casa.
- **Falar com o golem:** clique com o botão direito nele (de até 3 tiles). Na primeira vez, você dá um nome a ele. Depois, o diálogo oferece: Me siga / Pode trabalhar sozinho, Marcar a área (enquanto marca, um botão "Pronto, terminar a área" fica no alto da tela), O que você já sabe fazer?, Dar outro nome, e Tchau. Passar o mouse sobre ele mostra o nome.

## O que fica de fora (de propósito)

- Andar aprendido (a rede de passo do Spike 4): aqui ele anda com A\*, como no Spike 2. O foco é o aprendizado da ação.
- Encher água como decisão aprendida (aqui é roteirizado), bolsa limitada, A3 ensinado (guardar no baú por demonstração).
- Distância pelo caminho nas features: aqui é distância de Manhattan.
- Atenção: se você tirar o mod, a casinha fica no save como uma construção sem dados; peça à Robin para demolir antes, num save de teste.
- Multiplayer, a área do jeito final (aqui é edição por clique), balões próprios, núcleo aceso.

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

## Achados

(a preencher depois do teste)
