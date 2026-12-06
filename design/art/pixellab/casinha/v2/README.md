# Casa do golem — versão 2

## Decisão (usuário, 2026-12-03)

- **Pedra: a v2** (a 03 com a porta alargada). Copiada como `building_golem-house_stone_128x160.png`; a 03 original continua em `candidatas-pedra/pedra_03_128x160.png` e a v3 (arco) fica guardada sem uso.
- Os 5 níveis lado a lado, com o golem e o fazendeiro na escala do jogo: `previa-5-niveis-no-jogo.png` (conferido por Claude: mesma forma e mesma porta em todos, nenhum pixel laranja ou âmbar).
- **Cobre: a v2** (telhado com pátina verde; usuário, 2026-12-03). Copiada como `building_golem-house_copper_128x160.png`; a primeira versão local foi removida a pedido do usuário em 2026-12-06.
- **Conjunto final dos 5 níveis:** `building_golem-house_{stone,copper,iron,gold,iridium}_128x160.png`, telas de 128×160 desenhadas a 2× (base de 4×3 tiles).

## Quatro melhorias — 2026-12-03

Geradas como estados do objeto-base pedra v2 `fbacfc04-e586-43e2-a740-ea9be51cfe2f`, uma chamada por material, 10 gerações cada. Todos os arquivos têm tela 128×160. A imagem de cobre escolhida também está salva com sufixo `_v2`; a primeira versão local foi removida.

| Material | Arquivo | Objeto PixelLab | Caixa visível | Abertura escura* | Laranja/âmbar luminoso** |
|---|---|---|---|---|---|
| Cobre reforçado | `building_golem-house_copper_128x160_v2.png` | [4a00e169-59f1-477a-898f-7cf256e4cb28](https://www.pixellab.ai/create-object/4a00e169-59f1-477a-898f-7cf256e4cb28) | 104×134 | ~40×49 px | 0 px |
| Ferro | `building_golem-house_iron_128x160.png` | [a6e50042-491f-4ab2-8aa5-17e93e293476](https://www.pixellab.ai/create-object/a6e50042-491f-4ab2-8aa5-17e93e293476) | 104×136 | ~39×49 px | 0 px |
| Ouro | `building_golem-house_gold_128x160.png` | [a1fc6760-e97d-407d-9a93-cce96af61dbb](https://www.pixellab.ai/create-object/a1fc6760-e97d-407d-9a93-cce96af61dbb) | 108×137 | ~39×49 px | 0 px |
| Irídio | `building_golem-house_iridium_128x160.png` | [8de5e15c-9fc0-4cb9-a3a6-0ea2bf53e929](https://www.pixellab.ai/create-object/8de5e15c-9fc0-4cb9-a3a6-0ea2bf53e929) | 104×134 | ~39×49 px | 0 px |

*Largura: maior trecho escuro contínuo nas linhas 90, 100, 110, 120 e 130; altura: extensão vertical da maior área escura conectada medida no PixelLab. Trata-se de estimativa, pois sombras podem se conectar à porta. As aberturas seguem menores que os 52 px do golem.

**Triagem RGB de laranja/âmbar luminoso: R≥160, G≥70, G<0,85R, B<0,65G; não garante ausência perceptual de cores próximas. Ouro pálido permitido como material, sem brilho âmbar.

## Cobre — registro histórico da primeira versão

- Objeto/estado [Cobre no PixelLab](https://www.pixellab.ai/create-object/319ebcfe-d778-4ea1-9c04-4e40dc5f8e98), ID `319ebcfe-d778-4ea1-9c04-4e40dc5f8e98`, derivado do objeto-base `fbacfc04-e586-43e2-a740-ea9be51cfe2f`. A imagem local desta primeira versão foi removida; o arquivo `building_golem-house_copper_128x160.png` agora corresponde à v2 escolhida. Custo original: 10 gerações.
- Tela transparente 128×160; caixa visível 104×134 px. A inspeção das faixas escuras dentro da porta aponta aproximadamente 37–39 px de largura; o agrupamento mais amplo de uma única cor inclui sombras conectadas e mede 59×49 px, portanto não deve ser tomado como passagem livre. Confirmar abertura e adequação ao golem de 52×52 no jogo.
- Triagem RGB de laranja/âmbar luminoso (R≥160, G≥70, G<0,85R, B<0,65G): zero pixels. Verificação de cores por critério aproximado, não prova de ausência de todo tom percebido como âmbar.

## Pedra escolhida e tentativa de alargar a porta — 2026-12-03

O usuário escolheu a tentativa v2 como base para as melhorias, apesar da abertura medida em 45 px. Ela foi importada sem nova geração como [objeto-base no PixelLab](https://www.pixellab.ai/create-object/fbacfc04-e586-43e2-a740-ea9be51cfe2f), ID `fbacfc04-e586-43e2-a740-ea9be51cfe2f`, na pasta Golemancy. A versão local permanece `building_golem-house_stone_128x160_v2.png`.

Segunda tentativa: `building_golem-house_stone_128x160_v3.png`; job `2e53b20c-ccde-4213-ba2d-f82be1467f80`, asset `fd8df532-64e8-5704-8496-24467d8301f3`; [download PixelLab](https://api.pixellab.ai/mcp/images/2e53b20c-ccde-4213-ba2d-f82be1467f80/download). Custo 6 gerações. No workbench, caixa visível 104×134 e agrupamento escuro principal da entrada 39×57 px; o arco está visível, mas a largura não chega aos ~53 px pedidos. Triagem RGB de laranja/âmbar luminoso: zero pixels. Pendente de avaliação, não aprovada.

O usuário escolheu a candidata 03, salva como `building_golem-house_stone_128x160.png`. A tentativa localizada está em `building_golem-house_stone_128x160_v2.png`, preservando a original. PixelLab PRO Flash inpaint: job `edb1cdd4-8eab-4b21-a413-8367db5d7e18`, asset `77655baa-5062-5d26-825f-1b95703e49d1`; [baixar](https://api.pixellab.ai/mcp/images/edb1cdd4-8eab-4b21-a413-8367db5d7e18/download). Custo: 6 gerações.

A tela permanece 128×160, e o rostinho e o degrau ficaram fora da máscara de edição. O agrupamento escuro principal da abertura mede 45×49 px, inferior aos cerca de 53 px de largura pedidos; o arco ficou menos evidente. Uma triagem RGB de laranja/âmbar luminoso não identificou pixels (R≥160, G≥70, G<0,85R, B<0,65G). A tentativa está pendente de avaliação do usuário e os níveis seguintes não foram gerados.

## Objeto de pedra — aguardando avaliação

- Criado diretamente como objeto PRO Flash: [Golemancy casa pedra 128x160 v2](https://www.pixellab.ai/create-object/c11644c7-d272-4155-b1a7-d7b2e1fa77fa), ID `c11644c7-d272-4155-b1a7-d7b2e1fa77fa`, job `b9b7d4a1-a83c-44f0-9893-ad78a89c5261`. Pasta PixelLab: Golemancy. Custo: 6 gerações.
- [Arquivo original](building_golem-house_stone_128x160.png): tela 128×160 transparente; caixa visível 44×53 px. O maior agrupamento da abertura escura mede 10×19 px, insuficiente para o alvo de 56×60 e para o golem de 52×52. Não aprovado para uso.
- Triagem RGB de laranja/âmbar luminoso (R≥160, G≥70, G<0,85R, B<0,65G): zero pixels. Resultado não prova ausência perceptual de todo tom possível.
- Pela limitação do criador de objetos, o usuário autorizou usar somente a imagem 48×64 como referência de estilo e descrever a forma no prompt. O conteúdo anterior abaixo foi gerado como imagem, não como objeto.

## Pedra: escolhida a candidata 03 (usuário, 2026-12-03)

- PixelLab Create Image Pro; job `503c7ec4-6f5c-4304-b1d0-b2a582d24b5a`, asset `866a5be5-2333-5b4c-9d6d-d67c4ae89ea0`; [galeria](https://www.pixellab.ai/create). Data: 2026-12-03.
- Uma chamada, quatro candidatas; custo confirmado: 15 gerações. Nenhuma foi aprovada ainda.
- Referências: recorte da primeira casa de `design/art/concepts/concept_golem-house_tiers_v2.png` para a forma; `design/art/pixellab/casinha/golem_house_stone_48x64.png` para estilo de pixel. Pedidos: fachada frontal, porta aberta larga, rosto sem boca, musgo e ardósia.
- Arquivos originais: `candidatas-pedra/pedra_01_128x160.png` a `pedra_04_128x160.png`. **Escolhida: a 03**, copiada como `building_golem-house_stone_128x160.png`. Conferido por Claude na escala do jogo (`previa-candidatas-no-jogo.png`): a abertura da 03 é a mais larga (45 px), mas o golem tem 52 nesta escala; falta **abrir a porta uns 4 px de cada lado** (retoque à mão ou variação no PixelLab) antes de integrar.
- Links oficiais: [01](https://api.pixellab.ai/mcp/images/503c7ec4-6f5c-4304-b1d0-b2a582d24b5a/download?index=0), [02](https://api.pixellab.ai/mcp/images/503c7ec4-6f5c-4304-b1d0-b2a582d24b5a/download?index=1), [03](https://api.pixellab.ai/mcp/images/503c7ec4-6f5c-4304-b1d0-b2a582d24b5a/download?index=2), [04](https://api.pixellab.ai/mcp/images/503c7ec4-6f5c-4304-b1d0-b2a582d24b5a/download?index=3).

| Candidata | Caixa visível | Região escura principal da abertura* |
|---|---|---|
| 01 | 102×135 px | 34×42 px |
| 02 | 95×122 px | 35×47 px |
| 03 | 104×134 px | 45×53 px |
| 04 | 95×121 px | 36×43 px |

*Medida pelo maior agrupamento contínuo de pixels escuros da abertura no `pixelart_workbench`; pode incluir sombra e não é garantia da largura livre para o golem. Todas ficaram abaixo dos 56×60 px solicitados; testar a passagem do golem de 52×52 antes de aprovação.

Verificação de cores: nenhuma candidata contém pixels laranja/âmbar luminosos pelo critério RGB R≥160, G≥70, G<0,85R e B<0,65G. Isso é uma triagem, não uma prova perceptual para todos os tons possíveis.

Após aprovação da pedra, gerar cobre, ferro, ouro e irídio com a pedra escolhida como referência, mediante autorização de custo. Não houve geração desses níveis nesta entrega.
