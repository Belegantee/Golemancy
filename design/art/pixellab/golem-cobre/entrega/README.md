# Golem de cobre — trabalho em andamento

Arte gerada no PixelLab, ainda não aprovada para integração. As animações estão na resolução exportada, sem redução; a folha de contato mostra o primeiro quadro sul de cada tentativa ao lado do Pedra parado, na mesma escala.

## Estados no PixelLab

- Idle: `39922dbf-276a-4e1c-a43a-88057f93aa1d`.
- Balde cheio, revisão: `120da4ab-e414-4d80-b92c-fbf3d5bf7137`.
- Balde vazio, revisão: `404affcd-c012-468c-a2de-b754860daaf1`.
- Carregando itens: `359eda64-19bd-4c11-a879-fefe48ea1bdd`.
- Os estados `Com_balde` e `Com_balde_vazio` são tentativas anteriores que não mostraram claramente o balde. `Dormindo_referencia` também é experimental.
- Baldes no chão: cheio `d97cf959-c8b2-44ea-b8bb-8e83c966c171` e vazio `1d533ae1-9014-4936-9691-b09b741a3feb`.

Nenhuma direção foi espelhada. `Sentando_para_sul` começa nas quatro direções e usa a mesma imagem sentada voltada ao sul como destino. `Levantando_transicao`, `Pegando_balde_transicao` e `Largando_balde_transicao` foram geradas com imagens de início e fim definidas; precisam ser conferidas em todas as direções e com os baldes no chão.

## Verificações pendentes

- `Deitando_para_dormir` não deita: refazer. A pose experimental de dormir também não ficou deitada.
- A vista norte de `Sentando_para_sul` foi refeita no PixelLab: o golem gira pelo perfil antes de sentar. Conferir a transição em jogo e revisar as demais direções.
- Na prévia sul de `Regando_com_balde`, a água aparece como manchas brancas, sem arco legível; refazer e conferir as demais direções.
- Conferir se o núcleo permanece coerente em todos os quadros, e se há ferramentas ou cores indevidas. Conferir ações, baldes, continuidade das transições, escala e ritmo no jogo.
- Os estados de balde e carga são gerações independentes. Verificar semelhança do personagem e do balde entre todos os quadros, especialmente cheio e vazio.
- A folha de contato usa o Pedra parado para todos os itens, pois nem todas as ações existem nele; não é uma comparação de movimentos equivalentes.
- Medição inicial de Idle/Parado, primeiro quadro, último pixel opaco (linha começando em zero): rotação 64×64 sul 57, leste 58, norte 56, oeste 58; animação 76×76 sul 63, leste 64, norte 62, oeste 64. A detecção inclui eventual sombra e ainda precisa de conferência visual; os pés não foram alinhados. Outras animações têm telas de tamanhos diferentes, inclusive 84×84, 88×76 e 92×76.
- Não houve teste no jogo, nem conferência completa de todos os quadros ou aprovação do Christian. O trabalho continua pendente; não usar esta pasta como arte final.

## Estado sentado (2026-12-08)

O estado `Sentado_descansando` no PixelLab tem o ID `e4795358-a78a-4f8f-96a5-f6ce026a9d18`. Sua vista sul é a pose de referência para sentar e levantar. A animação `Levantando_do_estado` está nesse estado; as novas tentativas de sentar ficam nas pastas `Idle/animations/Sentando_estado_*`. O último quadro dessas tentativas usa a imagem sul do estado, sobre tela transparente sem redução; verificar o ajuste de origem, pois as telas têm tamanhos diferentes. As novas tentativas ainda precisam de revisão de movimento nas quatro direções e no jogo. O metadata.json é da exportação anterior e não inclui estas adições.

## Revisão do balde cheio (2026-12-09)

As rotações norte, nordeste e oeste de `Balde_cheio_revisao` foram substituídas no PixelLab: norte e nordeste mostram o balde do lado esquerdo da imagem vista de costas; oeste mostra um balde e uma mão livre. As animações geradas antes dessa correção preservam os quadros antigos e precisam ser refeitas ou corrigidas e revisadas antes do uso. A visibilidade da água e a coerência do balde nas demais vistas ainda precisam de conferência.

## Revisão das vistas de balde (2026-12-09)

Corrigidas as rotações norte e nordeste de `Com_balde_vazio` e a rotação nordeste de `Com_balde`: o balde está no lado correspondente à mão usada na vista de frente. As imagens foram conferidas no PixelLab; as demais vistas e transições ainda exigem revisão.

## Enchendo o balde (2026-12-09)

Tentativa `Com_balde_vazio/animations/Enchendo_balde_para_cheio_17_quadros` usa o estado vazio como início e `Balde_cheio_revisao` como referência final, com 17 quadros por direção. A vista oeste foi substituída por uma versão que se inclina à frente sem desenhar poça; sul e leste foram mantidos. A vista norte ainda precisa de correção: as tentativas não mostraram o alcance à frente de modo satisfatório. O último quadro gerado é aproximado, não uma cópia garantida do estado cheio; conferir alinhamento e corrigir antes de integrar. O metadata.json não inclui esta tentativa. A exportação antiga de enchimento em `Balde_cheio_revisao` não é a referência para a transição.
