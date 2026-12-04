# Ícones de tarefas — Golemancy

**Aprovados (usuário, 2026-12-04):** os três ícones de 32×32 abaixo, desenhados a 2× no menu do golem (art bible 1.3 e 8.1). Os de 16×16 ficam guardados, sem uso.

## Versões 32×32 — 2026-12-04

Gerados em PixelLab PRO Flash: 32×32 nativos, transparência, 5 gerações por ícone. As mãos nos ícones de água e colheita usam como referência de material o recorte `referencias/mao_golem_recorte_32.png`, retirado do sprite do golem `078bd59b-90d2-4f1f-a863-86cf7b38ecd0`, sem redimensionamento. O baú usa a mesma paleta controlada, sem referência de imagem.

| Tarefa | Arquivo | Job | Asset | Link do PixelLab | Cores visíveis |
|---|---|---|---|---|---|
| Água | `icon_task-water_32x32.png` | `bbe29d56-e7d8-450c-9f90-7050f109377e` | `87996115-797c-5111-9213-7693bcd6b841` | [download](https://api.pixellab.ai/mcp/images/bbe29d56-e7d8-450c-9f90-7050f109377e/download) | 12 |
| Colheita | `icon_task-harvest_32x32.png` | `6ea525f4-ed4e-48d8-94af-150a55f24403` | `9416fd2e-b54d-5de2-8182-2cb59a7b14ad` | [download](https://api.pixellab.ai/mcp/images/6ea525f4-ed4e-48d8-94af-150a55f24403/download) | 10 |
| Armazenar | `icon_task-store_32x32.png` | `b229806d-5153-4177-85e2-56e0f0e19f6a` | `72226702-b55d-571c-86c5-4dffb9b6ac49` | [download](https://api.pixellab.ai/mcp/images/b229806d-5153-4177-85e2-56e0f0e19f6a/download) | 6 |

Os três têm fundo transparente nos cantos, zero pixels pretos puros e zero pixels laranja/âmbar luminosos pela triagem RGB (R≥160, G≥70, G<0,85R, B<0,65G). As contagens são totais por imagem, não por material. Avaliar a leitura e os 4–6 tons por material visualmente no jogo. O baú e a seta são visíveis; a abertura da tampa merece conferência na escala de uso.

## Água

- Arquivo: `icon_task-water_16x16.png`, 16×16, fundo transparente. PixelLab Pixen, job `3b305347-f25c-45da-95f1-848a82936a8d`, asset `34eefb8c-b416-52d5-ad56-c6fece5bf0c7`; [baixar original](https://api.pixellab.ai/mcp/images/3b305347-f25c-45da-95f1-848a82936a8d/download), [galeria](https://www.pixellab.ai/create).
- Custo: 1 geração. Triagem RGB de laranja/âmbar luminoso: zero pixels. A imagem usa 44 cores no total e inclui preto puro, apesar do pedido de 3–4 tons por material e contorno escuro colorido. A forma das mãos também pode ser lida como uma tigela; precisa de avaliação/correção antes de integração.

## Colheita

- Arquivo corrigido: `icon_task-harvest_16x16.png`; original: `icon_task-harvest_original_16x16.png`. PixelLab Pixen job `2fb7ee34-7765-48b1-becf-c9a2fc918474`, asset `41950162-aa17-5706-ad76-b332e9a679e5`; [baixar original](https://api.pixellab.ai/mcp/images/2fb7ee34-7765-48b1-becf-c9a2fc918474/download). Correção de cores gratuita no workbench `f30dd9e7-5e9e-405c-8bb2-6bc10e8ab718`.
- 16×16, fundo transparente, custo 1 geração. O original tinha laranja; oito pixels foram recoloridos. A triagem do arquivo corrigido não detectou laranja/âmbar luminoso. Há 28 cores no total e a mão/ação não é inequívoca nessa escala; requer avaliação.

## Armazenamento

- Arquivo corrigido: `icon_task-store_16x16.png`; original: `icon_task-store_original_16x16.png`. PixelLab Pixen job `d34042b4-06dc-4d2f-bba7-096c2bc32e58`, asset `a8cc57cb-8138-52ad-b323-d21b4a6fa0e1`; [baixar original](https://api.pixellab.ai/mcp/images/d34042b4-06dc-4d2f-bba7-096c2bc32e58/download). Correção de paleta no workbench `fa9de1b9-fa6b-466f-b9db-31cffd701d75`.
- 16×16, fundo transparente, 1 geração. O original tinha laranja/âmbar; a versão corrigida recolore a madeira e passou na triagem RGB de laranja/âmbar luminoso. A imagem não deixa clara a seta apontando para dentro do baú e precisa de revisão antes da integração.

## Pendentes nas versões 16×16

Avaliar e corrigir a legibilidade, o contorno e a paleta dos três ícones antes da integração.
