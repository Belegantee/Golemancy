# Pedido de arte: estados e animações do golem de cobre

> **Para:** GPT/Codex (gera no PixelLab). **De:** Claude, 2026-12-08, a pedido do Christian.
> **Autorização:** o Christian pediu para **fazer todas as animações de uma vez, sem perguntar a ele no meio** (tem créditos de sobra). Em dúvida de estilo, siga o golem de pedra aprovado e o art bible, e anote a escolha na entrega.
> **Personagem:** **Cobre Neutro 04**, ID `39922dbf-276a-4e1c-a43a-88057f93aa1d` ([PixelLab](https://www.pixellab.ai/create-character/39922dbf-276a-4e1c-a43a-88057f93aa1d)), aprovado em 2026-12-06 (`design/art/pixellab/golem-cobre/README.md`).
> **Origem do que o Cobre faz:** `design/quick-specs/golem-activities-and-tiers.md` (família "Cultivo e coleta", seção "Como cada golem faz cada coisa"). Se este pedido e o art bible discordarem, vale o art bible.
> **Entrega:** `design/art/pixellab/golem-cobre/entrega/`, na sua branch, com PR. Atualize o item 10 do `design/art/roteiro-artes.md` e o item 1.24 do cronograma quando entregar.

## 1. Regras que valem para tudo

- **Igual ao Pedra em formato:** high top-down; rotações 64×64; animações com **sul, leste, norte e oeste**, cada uma com a pose inicial mais 8 quadros (`frame_000` a `frame_008`), na tela que o PixelLab der (no Pedra foi 76×76). **Oeste espelhado do leste é aceito** quando ficar bom (foi o que o Christian aprovou no Pedra). As que dizem "só sul" não precisam das outras direções.
- **Escala:** o jogo desenha a arte inteira a 2×, sem reduzir (art bible 1.3, 3.3a e 8.1). Não reduza.
- **Pés:** a linha dos pés do golem parado tem de ser a mesma em todas as direções e entre as telas das rotações e das animações (no Pedra ela pulava 1 a 2 pixels ao virar; anote a linha de cada direção na entrega).
- **Núcleo:** como nas rotações aprovadas do Cobre, igual em todos os quadros. Nunca aceso de um quadro para o outro (no Pedra ficou apagado em todos).
- **Corpo-ferramenta (art bible 5.1):** **nenhuma ferramenta na mão**. Ele cava com as mãos, planta com os dedos e colhe arrancando. O **único objeto** é o **balde**, que é recipiente e não ferramenta.
- **O balde:** de **madeira com aros de cobre** (o material do tier; escolha do Claude, o Christian pode trocar). Tem de dar para ver a **água dentro** quando está cheio, e o fundo seco quando está vazio. Tamanho de um balde na mão de um golem: cabe numa mão, não é um barril.
- **Postura:** desenhe tudo em **postura de mestre** (ereto, equilibrado). O jeito de novato é feito pelo código, deslocando o corpo de 1 a 3 pixels (art bible 5.4). Não faça versões de novato.
- **Nada de âmbar** fora do núcleo (`#FFA51F`, `#FFE08A`, `#A8641E` são do núcleo).

## 2. Estados e animações

**Legenda:** 4 = sul, leste, norte e oeste; S = só sul. A coluna "no Pedra" diz qual animação do Pedra ela substitui no mod (pastas em `prototypes/golemancy-golem-aprendiz-stardew-2026-12-04/assets/`).

### Estado `Idle` (sem balde, mãos livres)

| # | Animação | Dir. | O que mostrar | No Pedra |
|---|---|---|---|---|
| 1 | `Parado` | 4 | respirando, leve balanço do peso | `idle` |
| 2 | `Andando` | 4 | um pouco mais leve e mais rápido que o Pedra (o Cobre é "ainda forte, pernas e braços um pouco mais longos", art bible 5) | `walk` |
| 3 | `Mexendo_no_chao` | 4 | agacha e mexe no chão com as mãos: serve para colher, forragear, limpar galhos e ervas e pôr itens no baú | `dig` |
| 4 | `Cavando` | 4 | **arar**: cava com as duas mãos, mais forte que mexer, com terra voando para trás | — (novo) |
| 5 | `Plantando` | 4 | agacha, enfia a semente com dois dedos e dá dois tapinhas na terra | — (novo) |
| 6 | `Pegando_o_balde_do_chao` | 4 | abaixa, segura a alça e levanta; o **último quadro** tem de casar com o `Parado` do estado `Com_balde` | — (novo) |
| 7 | `Travado` | 4 | murcha: ombros caem, cabeça baixa, braços pendurados | `stuck` |
| 8 | `Sentado` | S | senta no chão para descansar (como o Pedra) | `sit` |
| 9 | `Deitando_para_dormir` | S | deita e fica dormindo (quadros finais em loop) | `sleepintro` |
| 10 | `Levantando` | S | acorda e levanta até o `Parado` | `standintro` |
| 11 | `Pensando` | S | mão no queixo, cabeça de lado (no fim do dia em que ele "estranha" o jeito de trabalhar) | — (novo) |
| 12 | `Comemorando` | S | gesto curto e contido de alegria, os dois punhos para cima ou um pulinho (quando descobre um jeito melhor de trabalhar) | — (novo) |

### Estado `Com_balde` (balde cheio na mão)

| # | Animação | Dir. | O que mostrar | No Pedra |
|---|---|---|---|---|
| 13 | `Parado_com_balde` | 4 | segura o balde com água, que balança de leve | `idlewater` |
| 14 | `Andando_com_balde` | 4 | anda com o balde; a água balança sem derramar | `walkwater` |
| 15 | `Regando_com_balde` | 4 | inclina o balde e **despeja varrendo em arco**, para molhar uma **fileira de 3** casas na frente dele; gotas no chão à frente | `water` e `waterpartial` |
| 16 | `Enchendo_o_balde` | 4 | na beira da água: agacha, mergulha o balde e levanta cheio (respingo) | `refill` |
| 17 | `Largando_o_balde` | 4 | abaixa e solta o balde no chão, ao lado; o **último quadro** casa com o `Parado` do `Idle`, e o balde fica no chão (desenhado à parte, item 23) | — (novo) |
| 18 | `Travado_com_balde` | 4 | murcha segurando o balde (sem água por perto, sem caminho) | — (novo) |

### Estado `Com_balde_vazio` (indo encher)

| # | Animação | Dir. | O que mostrar |
|---|---|---|---|
| 19 | `Parado_com_balde_vazio` | 4 | mesmo jeito do 13, balde seco |
| 20 | `Andando_com_balde_vazio` | 4 | mesmo jeito do 14, balde seco, balançando mais solto |

### Estado `Carregando_itens` (transportar entre baús, A8)

| # | Animação | Dir. | O que mostrar |
|---|---|---|---|
| 21 | `Andando_carregando` | 4 | os dois braços abraçando uma pilha de itens genéricos (caixotes e sacos, sem itens específicos do jogo) |
| 22 | `Parado_carregando` | 4 | parado com a pilha |

### Objetos (não são o personagem)

| # | Objeto | Tamanho | O que mostrar |
|---|---|---|---|
| 23 | `balde_no_chao_cheio` e `balde_no_chao_vazio` | o mesmo pixel do balde nas animações (a 2× no jogo) | o balde parado no chão, visto de cima como o resto; sombra pequena |

## 3. Entrega

- Exportação do PixelLab extraída em `design/art/pixellab/golem-cobre/entrega/`, com a mesma estrutura da do Pedra (`<estado>/animations/<animação>/<direção>/frame_00N.png` e o `metadata.json`). Os ZIPs ficam fora do Git (o repositório ignora `*.zip`).
- Um `README.md` na pasta de entrega, como o do Pedra (`design/art/pixellab/golem-pedra/README.md`):
  - IDs do PixelLab de cada estado;
  - o que foi espelhado;
  - a linha dos pés por direção;
  - o que ficou diferente do pedido e por quê;
  - a lista do que precisa conferir no jogo.
- **Uma folha de contato** (`entrega/folha-de-contato.png`) com o primeiro quadro de cada animação, lado a lado com o Pedra no mesmo tamanho, para o Christian aprovar tudo de uma vez no fim.
- Não mexa no código do mod: o Claude liga as animações no protótipo depois (item 1.24).
