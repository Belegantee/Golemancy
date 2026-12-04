# Golem de pedra — entrega MVP

## Estado sentado

- [Sentado descansando no PixelLab](https://www.pixellab.ai/create-character/01f1c6f2-5b1e-42c8-8ba2-f09dd2881ea1), ID `01f1c6f2-5b1e-42c8-8ba2-f09dd2881ea1`, derivado do personagem `078bd59b-90d2-4f1f-a863-86cf7b38ecd0`; oito direções estáticas, 64×64, high top-down.
- `estado-sentado/` contém a folha de rotações e o JSON originais do PixelLab. O ZIP original ao lado é ignorado pelo Git; os arquivos extraídos podem ser compartilhados.
- Inspeção visual das vistas sul, leste, norte e oeste: o núcleo visível está marrom escuro, sem brilho âmbar; a vista norte o oculta. O traço horizontal abaixo dos olhos na frente pode ser percebido como uma boca e merece avaliação.
- Custo: 10 gerações. As animações de transição e repouso ainda não foram geradas nesta etapa.

## Transição para sentado — atualizada pelo usuário

- [Animação Sentando no personagem Idle](https://www.pixellab.ai/create-character/078bd59b-90d2-4f1f-a863-86cf7b38ecd0), grupo `26d4301b-6378-4936-a456-4af2bacea7e6`. O usuário refez as vistas laterais e norte para terminar sentado de frente e informou que ficaram boas. A cópia mais recente está em `export-sentado-atual/Idle/animations/Sentando/`, com pastas por direção. `sentando/south/` e o ZIP de estados anterior são instantâneos antigos. O ZIP é ignorado pelo Git.

## Ocioso sentado de frente

- [Estado e animação no PixelLab](https://www.pixellab.ai/create-character/01f1c6f2-5b1e-42c8-8ba2-f09dd2881ea1), grupo da animação `30b38675-3869-4e8e-93c6-b73ceaf61442`, sul, nove quadros de 80×80; `export-sentado-atual/Sentado_descansando/animations/Sentado_descansando/south/`.
- O gerador acendeu o núcleo nos quadros 3–7. A área do núcleo e entorno foi substituída pela região apagada do quadro inicial usando o PixelLab workbench; o resultado foi salvo na animação. Na inspeção da paleta corrigida não há laranjas luminosos; verificar continuidade do recorte em jogo. Custo da geração: 1; edição manual gratuita.

## Pendente

As versões refeitas dos três ícones em 32×32 estão em `design/art/pixellab/icones/`, junto de um README com IDs e verificações. A seta no baú da versão 32×32 está visível; avaliar a abertura da tampa no jogo. As ressalvas sobre legibilidade das versões 16×16 permanecem no README dos ícones. Conferir o núcleo e o encaixe de todos os quadros de transição corrigidos pelo usuário antes de integrar.

## Travado murchando

- [Personagem no PixelLab](https://www.pixellab.ai/create-character/078bd59b-90d2-4f1f-a863-86cf7b38ecd0), grupo `569d0797-2e16-4454-b1b1-9f5a113a0940`. Quadros em `export-travado-atual/Idle/animations/Travado_murchando/{south,east,north}/`, nove quadros 76×76 por direção.
- Geração: 3 gerações. Correção gratuita no workbench: o núcleo acendeu indevidamente nas vistas sul e leste e a área de musgo das costas ficou laranja; os tons luminosos foram substituídos por marrom escuro e verde. A paleta corrigida das duas vistas de frente e lado não apresenta laranja/âmbar luminoso; no norte a área verde corrigida perdeu textura e merece avaliação em jogo. A animação gerada na vista sul é sutil; conferir se o movimento comunica a intenção sem parecer triste.
