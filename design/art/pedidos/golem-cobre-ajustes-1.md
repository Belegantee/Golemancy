# Golem de cobre — ajustes depois do teste no jogo (2026-12-10)

Para o estúdio de arte (Aseprite + PixelLab). Base: `design/art/aseprite/golem-cobre/`.
Visto no jogo pelo usuário com `"Skin": "cobre"`.

## 1. Sentar, sentado e levantar — refazer do zero

O que está ruim: sentado de pernas abertas e mãos na cintura fica esquisito. Ele não deita mais:
**tirar Deitando_para_dormir, Dormindo_loop e o começo deitado do Levantando.** Ele só senta.

Referência: o golem de pedra (`prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/assets/sit/south/`
e `assets/sleepintro/south/`). Ele senta de pernas cruzadas, mãos no colo, ombros caídos, de boa,
tranquilo; respira devagar e fecha os olhos aos poucos.

Só a direção sul. Mesmo corpo, cores e tamanho do Parado. Quadro 76×76, **pés na linha 64**,
corpo centralizado. O sentado tem de parecer o mesmo golem do Parado, só sentado.

| Animação | Quadros | O que é |
|---|---|---|
| `Sentando_sul` | ~9 | de pé (igual ao Parado) até sentado de pernas cruzadas, mãos no colo. Movimento calmo, sem pulo. |
| `Sentado_sul` | 9 | laço: sentado tranquilo, respira devagar (peito/ombros sobem 1 px), olhos meio fechados, de vez em quando pisca. O último quadro emenda no primeiro. |
| `Cochilando_sul` | 13 | o mod usa assim: quadro 0 = sentado acordado; 1 a 9 = laço cochilando (olhos fechados, cabeça cai um pouco e volta); 10 a 12 = acordando (abre os olhos, endireita). |
| `Levantando_sul` | ~9 | o contrário do Sentando: de sentado de pernas cruzadas até de pé, terminando igual ao Parado. **Não começa deitado.** |

## 2. Mexendo no chão (e Cavando, Plantando) — no quadrado da frente

O que está ruim: ele mexe no chão em que está pisando. Ele tem de mexer **no quadrado da frente**,
para onde está virado (é lá que fica a planta que ele colhe, a terra que ele cava).

- Nas 4 direções: as mãos (e a terra que sai, no Cavando, e a semente, no Plantando) chegam
  **além da ponta dos pés, no quadrado da frente**. No sul, as mãos descem abaixo da linha 64;
  no norte, sobem por trás/acima da cabeça encurvada; no leste/oeste, esticam para o lado.
- Ele se inclina para a frente para alcançar; os pés continuam no lugar, na linha 64.
- Se faltar espaço no quadro 76×76, pode aumentar o quadro, mas mantenha os pés na linha 64 a partir
  do topo e o corpo centralizado na horizontal, e diga a nova medida no LEIAME.

## Entrega

Substituir os arquivos em `design/art/aseprite/golem-cobre/` (`.aseprite`, `png/`, `folhas/`,
`folha-de-contato.png`) e atualizar o `LEIAME.md`. Mostrar a filmstrip do Sentado ao usuário antes
de fazer o resto. Não mexer no código do mod; não commitar.
