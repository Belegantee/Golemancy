# Art Bible: Golemancy — Golem Aprendiz

> **Status**: Approved (com pendências)
> **Owned By**: art-director
> **Last Updated**: 2026-12-02 (tamanho por tier, Seção 3.3a)
> **Art Director Sign-Off (AD-ART-BIBLE)**: CONCERNS (accepted) 2026-11-27 — Seções 4 e 8
>
> **Pendências do gate** (resolver no `/asset-spec`, antes da produção):
> 1. *Seção 4:* o núcleo solto (ícone de inventário, núcleo no altar antes de virar golem) aparece sempre **apagado** (`#5A3A1A` com anel escuro); o âmbar só acende num golem vivo. Escrever na 4.2 e na 4.4.
> 2. *Seção 4.5:* núcleo apagado e tremulante sobre o corpo de cobre é caso **obrigatório** do teste de sprite (só o anel escuro e a placa de pátina os separam).
> 3. *Seção 8:* produzir a **folha de esqueleto de poses** (ações × direções × 3 posturas, pés alinhados, núcleo na posição fixa) e `palette_golemancy.png`. São as entradas do PixelLab e ainda não existem.

`/art-bible` writes these nine sections in this order and replaces each
section's `[To be designed]` line as that section is approved. A section still
holding its placeholder is incomplete; a later run fills only those.

## 1. Visual Identity Statement

Base: a âncora visual travada no conceito, **O Corpo Pensa + Matéria é Mente** (gate AD-CONCEPT-VISUAL), mais estreita aqui: o núcleo indica uma coisa só.

### 1.1 Regra visual

> **"A mente se vê no corpo, nunca na interface: a postura diz o quanto o golem sabe, o material diz o que ele pode saber, e o núcleo âmbar diz se ele está seguro."**

O núcleo significa **só a confiança na tarefa atual**, para não virar uma barra de progresso disfarçada. Postura e ritmo são o canal principal; o núcleo confirma.

### 1.2 Princípios de apoio

**Princípio 1: postura antes de número.** A competência se lê na silhueta e no ritmo, nunca em texto, barra ou ícone novo.
- Aprendiz: corcunda, assimétrico, cabeça inclinada, braço congelado no meio do gesto, pausas longas entre ações. Mestre: ereto, equilibrado, ritmo constante e fluido.
- A diferença aparece no quadro parado *e* no ritmo da animação. O sprite de repouso já conta o nível.
- **Teste:** quando houver dúvida entre mostrar o aprendizado com um número na UI ou com uma mudança de postura ou ritmo, escolha postura e ritmo.
- **Exclui:** barras de XP sobre a cabeça, contadores de acerto, painéis de "habilidade 73%", ícones de status novos. Os emotes vanilla ("?", "...", "!") vêm antes de qualquer quadro novo. O painel do cérebro do protótipo é ferramenta de depuração, desligado por padrão.
- **Pilar:** 2, Mentes Visíveis. Também protege o Pilar 1: a hesitação mostrada vem do que foi ensinado, não de animação roteirizada.

**Princípio 2: o material decide a silhueta.** O tier se reconhece de longe pela forma e pela textura, antes da cor e sem tooltip.
- Pedra: musgo e rachaduras. Cobre: rebites e pátina. Ferro: blocos segmentados. Ouro: liso e ornamentado. Irídio: facetado e cristalino. **O tamanho e o quanto ele parece humano também dizem o tier** (Seção 3.3a, decisão do usuário de 2026-12-02): o de pedra é pequeno e atarracado, e os seguintes crescem e ficam mais humanoides.
- A paleta vem das barras vanilla. Todos os tiers partilham o mesmo esqueleto de poses, com recolor e overlay por tier: muda o contorno e o detalhe, nunca a animação base.
- **Teste:** quando dois tiers ficarem parecidos na escala do jogo, mude a silhueta (volume, segmentação, contorno), não a saturação ou o brilho da cor.
- **Exclui:** diferenciar tiers só pelo matiz; acessórios flutuantes ou auras para sinalizar tier.
- **Pilar:** 3, Tiers que Importam (o tier lido de longe lembra o que cada golem pode aprender). Também o 4, Pertence ao Vale (as cores vêm de recursos que o jogador conhece).

**Princípio 3: amigável, nunca monstro; o núcleo é a única cor com significado.** O golem é um aprendiz, não um inimigo. O núcleo âmbar, igual em todos os tiers, é o único sinal de cor reservado.
- Cabeça mais redonda e núcleo sempre visível, para se distinguir dos golens hostis do vanilla (Stone Golem, Wilderness Golem).
- O núcleo vai de apagado a tremulante a firme e mostra o domínio da tarefa em andamento, não um valor numérico.
- O âmbar do núcleo não aparece em nenhum outro elemento de sprite, UI ou VFX. A melhora usa o brilho vanilla de amizade ou de subida de nível, sem shader.
- **Teste:** quando um detalhe puder deixar o golem mais imponente ou mais legível como amigo, escolha o amigo. Se um jogador novo puder confundi-lo com um inimigo, refaça.
- **Exclui:** olhos vermelhos ou brilhantes de ameaça, espinhos, postura de ataque, âmbar em ornamentos, bloom e pós-processamento.
- **Pilar:** 4, Pertence ao Vale (estética vanilla e o antipilar "nada de golens de combate"). Também o 2, porque dá ao núcleo uma leitura única.

### 1.3 Decisões e riscos registrados

- **Ouro x âmbar (decidido, modo autônomo):** o âmbar quente e saturado fica reservado ao núcleo; o golem de ouro puxa para amarelo-claro, liso. Validar num teste de sprite na tela de 64x64 a 2x.
- **Tamanho e escala do golem (decisões do usuário, 2026-12-02):** (1) depois do primeiro teste no jogo, o golem de pedra ficou menor que o fazendeiro e os tiers avançados ficam mais humanoides; (2) depois de comparar o golem do PixelLab reduzido com ele inteiro, o usuário escolheu desenhar os golens **a 2× em vez de 4×**: cada pixel de arte vira 2x2 pixels na escala do jogo, ou seja, pixels com metade do tamanho dos do mundo, para manter todo o detalhe gerado ("ficou perfeito"). É uma **exceção de estilo consciente** ao princípio de pixel do mesmo tamanho do jogo e vale só para os golens; o mundo, os ícones e os prédios do mod continuam no tamanho do jogo. Isso substitui as regras anteriores de quadro de 16x32 e de 32x32. Evidência: `prototypes/golemancy-sprite-scale-2026-12-02/` e `design/art/pixellab/golem-pedra/reducao/comparacao-2x.png`. Ver Seções 3.3a e 8.1.
- **A casa do golem a 2× (decisão do usuário, 2026-12-03):** a casa do golem também é desenhada **a 2×** (decisão do usuário, 2026-12-03: "ela fica boa e bem bonita"), na mesma densidade de pixel do golem que mora nela: base de **4×3 tiles** no grid, sprite de **128×160** pixels de arte (64×80 no mundo, 4 tiles de largura e 5 de altura com o telhado), porta em arco de ~56×60 pixels de arte (~28×30 no mundo) para o golem (26×26) passar. É a segunda exceção de estilo, junto com os golens; os outros prédios, os ícones e o mundo continuam a 4×. A casa é decorativa, sem interior (roteiro de artes). Evidência: `design/art/pixellab/casinha/previa-no-jogo.png` (a 4×, com a porta de 10 a 12 pixels, estreita demais para o golem).
- **Os ícones do menu do golem a 2× (decisão do usuário, 2026-12-04):** os ícones de tarefa (regar, colher, guardar e os que vierem) são **32×32 desenhados a 2×**, e não 16×16 a 4×: ocupam o mesmo espaço na tela (64 px), com quatro vezes mais desenho. Os de 16×16 ficaram ilegíveis no menu (a mão e o baú viravam manchas). É a terceira exceção de estilo, junto com os golens e a casa, e vale só para o que aparece no menu do golem; ícones de itens no inventário do jogo continuam a 16×16. Evidência: `design/art/pixellab/icones/previa-icones-32-no-menu.png`.
- **Balões de expressão (decisão do usuário, 2026-12-04):** o golem ganha **balões próprios com carinhas**, no estilo dos emotes do Stardew, além dos emotes do jogo. Eles **mostram o estado real da rede**, e não uma escolha aprendida (ninguém demonstra qual emote usar, então uma rede que escolhesse emotes escolheria ao acaso): dividido (a dúvida de D1) → carinha pensativa; travado → carinha murcha mais o símbolo da causa (gota riscada para sem água, baú para não achei baú, etc.); acabou de aprender uma atividade → carinha animada; perdido → carinha confusa; sem treino (dia 0) → carinha de aprendiz curioso. Regras: o balão **complementa** a postura (ele murcha **e** mostra o balão), nunca a substitui; a carinha fica **no balão**, e o rosto do golem continua sem boca; nenhum balão usa âmbar. Isso substitui, para os balões, a exclusão de "corações próprios" e a preferência por "emotes vanilla antes de qualquer quadro novo" (Seções 1.2 e 5.3). Qual balão aparece quando é do sistema 22/24 (`golem-feedback.md`). A bronca dos veteranos fica para depois do MVP (ideia 4 do backlog).
- **Ritmo custa animação:** com ~4 quadros por ação, a diferença novato/mestre tem de estar no tempo entre quadros e num conjunto pequeno de poses (ver Seções 5 e 8).
- **PixelLab tende a suavizar assimetria e normalizar poses:** as poses de novato provavelmente precisarão de correção manual. Usar uma folha de referência com 3 níveis de postura por tier. O pior caso é o ferro, o mais simétrico.
- **Rastro âmbar do Modo Seguir ("Ecos do Mestre"):** fora desta seção. Se voltar, conflita com a reserva do âmbar e precisa ser revisto.

## 2. Mood & Atmosphere

### 2.1 O que o mod controla e o que herda

O vanilla é dono da luz do mundo. O mod nunca muda a luz ambiente, o tom da hora do dia, a paleta da estação nem a paleta dos andares da mina. O estado do mod se lê **no golem e em sobreposições pontuais**, nunca na cor da cena.

| Herdado (o mod não toca) | Controlado pelo mod |
|---|---|
| Luz ambiente e escurecimento noturno | Postura, ritmo e direção do olhar do golem (canal principal) |
| Paleta de estação (grama, neve, folhas) | Estado do núcleo: apagado, tremulante ou firme |
| Paleta e escuridão dos andares da mina | **Uma** fonte de luz pequena e fixa no núcleo (ver Mina) |
| Emotes ("?", "...", "!"), brilhos de amizade e de subida de nível | Quando disparar esses emotes e brilhos |
| Molduras de menu, caixa de mensagem do HUD, tela de fim de dia | O conteúdo desses menus e mensagens (via i18n) |
| Tinta vermelha vanilla de posição inválida | Overlay da área proposta (cor giz, Seção 4) |

- **Exclui:** tinta de tela inteira, vinheta, escurecer o mundo para dar ênfase (exceto no despertar), bloom, shaders, partículas ambientes próprias, mudar luz ou música por estado (o áudio é do audio-director).
- **Teste:** se um estado só se distingue mudando a luz da cena, ele está mal desenhado. Redesenhe pelo corpo do golem.

### 2.2 Resumo dos estados

| Estado | Alvo emocional | Energia | Sinal principal (de relance) |
|---|---|---|---|
| Ensino (Modo Seguir) | Orgulho de professor, ternura | Média | Golem atrás do jogador, **olhando para ele**, repetindo o gesto com atraso |
| Trabalho sozinho | Calma, satisfação de ver | Baixa | Golem de costas para o jogador, olhando para a tarefa, ritmo regular |
| Proposta de área | Clareza, "ele entendeu?" | Baixa e parada | Tiles cor de giz com borda tracejada em volta da área inferida |
| Travado ou confuso | Empatia, "ah, não te ensinei isso" | Muito baixa | Corpo parado e caído, "?", núcleo apagando, olhar fixo no que falta |
| Revisão noturna | Intimidade, quietude | Mínima | Golem sentado no ponto de descanso, núcleo pulsando devagar, "..." |
| Mina com o jogador | Parceria, aconchego no escuro | Média-alta | Golem ao lado do jogador, carregando, ponto de luz pequeno no peito |
| Partida ou volta de expedição | Expectativa, reencontro | Média | Sai de bolsa vazia; volta empoeirado e carregado |
| Núcleo e despertar | Maravilha, primeira centelha | **Pico único** | Núcleo do escuro à primeira chama, golem se endireitando |

**Regra de distinção:** dois estados vizinhos diferem em **pelo menos dois** destes eixos: posição em relação ao jogador, direção do olhar, postura e núcleo. Ensino e trabalho sozinho diferem no olhar e na posição; trabalho e travado diferem no ritmo, na postura e no núcleo.

### 2.3 Estados em detalhe

**Ensino (Modo Seguir).** Alvo: o jogador se sente observado com admiração.
- Luz herdada sem mudança: é o estado mais "vanilla", para o jogador olhar o próprio gesto e não um efeito.
- Descritores: atento, desajeitado, ecoando, próximo.
- Leitura: a cabeça do golem fica virada para o jogador, ele segue a 1-2 tiles e repete a ação com atraso. O novato copia de forma incompleta (o braço para no meio). Um "!" vanilla aparece quando ele registra uma ação **nova**, nunca a cada passo.
- **Exclui:** rastro no chão (o âmbar é reservado), cor própria de "observando", ícone de olho, contorno brilhante no jogador, linhas ligando jogador e golem.
- Alternativa rejeitada: uma tinta fria leve no golem durante o Modo Seguir. Criaria uma segunda cor com significado e quebraria o Princípio 3.

**Trabalho sozinho.** Alvo: a satisfação de ver algo ensinado acontecer sem você.
- Luz herdada. À noite o golem fica no escuro vanilla; a luz do núcleo ajuda a achá-lo, mas não muda com a confiança.
- Descritores: rítmico, absorto, constante, pacato.
- Leitura: de costas ou de lado para o jogador, olhando para a tarefa. A competência aparece só no ritmo e no núcleo (firme quando seguro, tremulante quando hesita).
- **Exclui:** ícones de tarefa sobre a cabeça, números de progresso, brilho a cada ação certa. O brilho vanilla de subida de nível fica para melhoras de verdade, no máximo uma vez por dia por golem.

**Proposta de área.** Alvo: conferir se o golem entendeu e corrigir sem fricção. É o único momento em que o mod pinta sobre o mundo.
- Luz herdada; **o mundo não escurece** fora da área.
- Descritores: claro, provisório, desenhado a giz, editável.
- Leitura: preenchimento translúcido cor de giz, borda tracejada animada (formigas andando) com contorno escuro e cantoneiras. Tiles inválidos: tinta vermelha vanilla **mais** um X. O golem fica parado perto da área, olhando para o jogador, como quem pergunta "é isso?".
- **Exclui:** escurecer a tela, o verde vanilla de posicionamento (some na grama), âmbar, preenchimento opaco (esconderia o estado do solo, que é o que o jogador avalia), overlay fora deste modo.
- Alternativa rejeitada: escurecer fora da área, como no menu de construção da Robin. Lê melhor, mas tira o momento do mundo e transforma uma conversa com o golem numa planta baixa.

**Travado ou confuso.** Alvo: empatia, e a culpa ser do ensino, não do golem.
- Luz herdada. Descritores: murcho, hesitante, olhando para o que falta, silencioso.
- Leitura: o golem para, a postura cai (cabeça baixa, braços pendurados), aparece um "?" e o núcleo vai de tremulante a apagado em alguns segundos. **O olhar aponta a causa:** a bolsa cheia (sem baú onde guardar) ou a direção onde ele procurou água. Com o jogador longe, o aviso vai pela caixa de mensagem vanilla do HUD, com texto i18n.
- **Exclui:** vermelho, triângulo de alerta, ícone de exclamação próprio, golem tremendo ou piscando (lê como dano, e golem não leva dano), animação de raiva.

**Revisão noturna ("o golem revisa o que viu").** Alvo: intimidade; o aprendizado acontece em silêncio.
- Luz: noite herdada; o núcleo é o único ponto quente do golem e mantém a luz fixa.
- Descritores: quieto, introspectivo, lento, aconchegante.
- Leitura: (1) ao anoitecer, o golem senta no ponto de descanso, o núcleo pulsa devagar (respiração, não tremulação) e aparece "...". (2) Se o design de jogo quiser um resumo de fim de dia, ele vem num cartão de pergaminho vanilla com o retrato do golem na **postura nova** e frases i18n ("Agora rega sem voltar ao poço"), sem números.
- **Exclui:** gráficos, porcentagens, árvore de habilidades, tela própria com outra moldura, efeito de "sonho" ou ondulação.
- Nota: se o resumo existe é decisão do GDD. Aqui só fica como ele se parece. O protótipo usa um painel com porcentagens, que é instrumento de teste e não alvo de arte.

**Mina com o jogador.** Alvo: parceria; o golem é companhia no escuro, não arma.
- Luz: paleta e escuridão de cada andar herdadas. O mod acrescenta **uma** luz pequena, de raio fixo, no núcleo, usando o tipo de luz vanilla.
- Descritores: próximo, laborioso, carregado, abrigado.
- Leitura: ao lado do jogador (não atrás, como no ensino). Perto de inimigos, encolhe e se esconde atrás do jogador; nunca avança. Quebra pedra com o mesmo esqueleto de poses da fazenda.
- **Regra da luz:** raio e intensidade **nunca** mudam com a confiança (senão a escuridão viraria medidor), o raio é menor que o da tocha vanilla (não vale como tocha), e a luz é vanilla, não "âmbar do mod". Viabilidade: technical-artist.
- **Exclui:** pose de combate, faíscas de impacto próprias, golem iluminando o andar, aura.
- Alternativa rejeitada: nenhuma luz. Nos andares escuros o golem e o núcleo sumiriam.

**Partida ou volta de expedição (fora da tela).** Alvo: expectativa na ida, reencontro na volta.
- Luz herdada. Descritores: decidido, empoeirado, pesado, de volta.
- Leitura: na ida, bolsa vazia e postura firme; na volta, overlay de poeira sobre o recolor do tier, bolsa cheia e passo mais lento por algumas horas do jogo. O que ele trouxe aparece num menu vanilla (baú ou mensagem).
- **Exclui:** barra de tempo de expedição, mapa ou ícones da mina abstrata, ferimentos.

**Núcleo e despertar.** Alvo: maravilha, o primeiro "está vivo". O único pico de energia do mod.
- Luz herdada. Único estado em que se usa enquadramento de evento vanilla (câmera parada, controle suspenso por um instante); escurecer o ambiente é opcional, e só dentro do sistema de eventos vanilla.
- Descritores: expectante, frágil, mágico, primeiro.
- Leitura: o corpo inerte, sem cor saturada, recebe o núcleo; o núcleo vai do escuro a uma tremulação fraca, o golem ergue a cabeça e se endireita **até a postura de novato** (nunca de mestre), com brilhos vanilla. O único momento em que o âmbar ocupa sozinho o centro da tela.
- **Exclui:** raio, explosão, flash branco, círculo mágico no chão (lê como invocação sombria), golem nascendo confiante.

## 3. Shape Language

### 3.1 Princípio geral: bloco com cúpula e um coração redondo

Todo golem é um tronco retangular sólido com uma cabeça arredondada e o núcleo circular no peito. O retângulo diz "matéria, trabalho"; a cúpula diz "amigo, aprendiz"; o círculo diz "mente". Cada tier varia o **contorno** desse esqueleto e, desde 2026-12-02, também o **tamanho e a proporção**: do pequeno e atarracado (pedra) ao mais humanoide (irídio), Seção 3.3a.

**Teste de silhueta:** preencha o sprite de preto e veja a 1x (a tela de 64x64 em pixels reais) e na escala em que o jogo desenha o golem (2x). Três leituras precisam sobreviver: (1) o tier, (2) novato ou mestre, (3) "não é inimigo". Se uma cair, mude o contorno, não a cor.

### 3.2 O golem e as outras figuras

| Figura | Silhueta | Como o golem se distingue |
|---|---|---|
| **Fazendeiro** (16x32) | Esguio, cabelo ou chapéu, membros finos | Golem **mais baixo**, sem cabelo, cabeça em cúpula lisa, membros grossos; a altura cresce com o tier (Seção 3.3a), do de pedra com metade da altura do fazendeiro ao de irídio, que chega perto dela. Nunca mais alto que o fazendeiro: o aprendiz olha para cima. |
| **Stone Golem / Wilderness Golem vanilla** (hostis) | Monte de pedra largo, sem cabeça, encurvado para atacar | **Cabeça separada do tronco**, postura vertical, núcleo visível, ombros abaixo da linha da cabeça. Nenhum golem do mod tem perfil de "monte". |
| **Junimo** | Gota redonda pequena, uma cor, pula | Retangular, alto, cor por material, anda (nunca pula). Nenhum golem é redondo de corpo inteiro. |

- **Regra de altura:** nenhum golem passa da altura do fazendeiro; só o irídio chega a ela. Os golens usam telas de 64x64 desenhadas a 2× (Seção 8.1), e o tamanho dentro da tela é o da Seção 3.3a.
- **Exclui:** chifres, espinhos para fora, garras, olhos fendidos ou brilhantes, mandíbula, perfil de lado com a cabeça abaixo dos ombros (pose de investida dos hostis).
- **Nota sobre o protótipo:** o protótipo desenha o golem maior que o fazendeiro (escala 1,4) para a postura ler nos desenhos provisórios. A arte do mod segue esta seção.

### 3.3 Silhueta por tier (um traço distintivo cada)

| Tier | Traço de silhueta | Detalhe interno (secundário) | Proibido |
|---|---|---|---|
| **Pedra** | **Contorno irregular**: bordas grumosas e tufos de musgo quebrando a linha da cabeça e dos ombros | Rachaduras de 1 px | Bordas retas (vira ferro); perfil de monte (vira hostil) |
| **Cobre** | **Corpo de barril**: tronco arredondado nas laterais, faixas horizontais | Rebites de 1 px nas faixas, pátina nas juntas | Rebites de 2 px ou mais (competem com o núcleo) |
| **Ferro** | **Segmentado**: blocos empilhados com **degraus no contorno** nas juntas | Linhas de junta escuras | Simetria perfeita no novato (o pior caso do PixelLab) |
| **Ouro** | **Liso e afinado**: cintura estreita, curvas contínuas, **um** ornamento de crista na cabeça | Frisos curvos | Mais de um ornamento; ornamento redondo no peito |
| **Irídio** | **Facetado**: chanfros angulares nos ombros e na cabeça, contorno de pedra lapidada | Faces internas em 2-3 tons | Pontas para fora (vira espinho, monstro); cristais flutuando |

Ordem de leitura de longe: pedra (orgânica) → cobre (redonda) → ferro (reta, em degraus) → ouro (curva fina) → irídio (angular). Dois tiers vizinhos nunca dividem a mesma família de contorno.

### 3.3a Tamanho e forma por tier (decisão do usuário, 2026-12-02)

O golem de pedra foi testado no jogo ao lado do fazendeiro (`prototypes/golemancy-sprite-scale-2026-12-02/`). Primeiro o usuário escolheu um golem menor que o fazendeiro e pediu tiers avançados mais humanoides; depois escolheu desenhar os golens **a 2×** (Seção 1.3), com o golem do PixelLab inteiro, sem reduzir. O tamanho também diz o tier, junto com o contorno da Seção 3.3 (*Tiers que Importam*).

Os tamanhos abaixo estão em **pixels de arte do golem**, que é desenhado a 2×. Na escala do jogo, cada um vale a metade: um golem de 52 pixels de altura fica com a altura de 26 pixels do mundo, e o fazendeiro tem cerca de 30.

| Tier | Tamanho visível na tela de 64x64 | Altura na escala do jogo | Forma | Estado |
|---|---|---|---|---|
| **Pedra** | **~52x52** (o personagem `078bd59b…` do PixelLab, estado Idle) | ~26 (um pouco abaixo do fazendeiro) | Atarracado e largo: cabeça em cúpula baixa entre os ombros, braços grossos, pernas curtas | **Decidido** |
| Cobre | ~50x54 | ~27 | Ainda forte; pernas e braços um pouco mais longos | Proposta |
| Ferro | ~48x56 | ~28 | Pescoço e juntas visíveis | Proposta |
| Ouro | ~42x58 | ~29 | Humanoide esguio, cintura estreita | Proposta |
| Irídio | ~46x60 | ~30 | O mais humanoide, na altura do fazendeiro, nunca acima | Proposta |

- **Tela única de 64x64, desenhada a 2×,** para todos os tiers (Seção 8.1), para que o código troque o tier trocando só a textura. O golem fica centrado na largura e com os pés na última linha de pixels.
- **Pouco espaço para crescer em altura:** da pedra (~26) ao irídio (~30) a altura muda pouco, então os tiers se distinguem mais pela **forma** (mais humanoide) e pelo contorno da Seção 3.3 do que pelo tamanho.
- **Mais humanoide não quer dizer mais humano:** os tiers altos continuam sem boca, sem cabelo, com a cabeça em cúpula e o núcleo no peito. O que muda é a proporção (pernas, pescoço, cintura).
- **Nenhum tier pode ler como monstro:** sem pose de investida, sem garras, sem cara brava.
- **O núcleo** fica com 6x6 a 8x8 pixels de arte (3x3 a 4x4 na escala do jogo), no mesmo lugar do peito em todos os quadros (Seção 3.5).
- **A diferença de tamanho de pixel** entre o golem e o mundo aparece de perto. É a exceção de estilo aceita pelo usuário (Seção 1.3).

### 3.4 Postura: novato, intermediário, mestre

Uma camada sobre o esqueleto de poses comum:
- **Novato:** eixo inclinado 1-2 px para a frente, cabeça baixa e de lado, ombros desnivelados em 1 px, um braço parado no meio do gesto, pés mais abertos. Silhueta: **triângulo inclinado**.
- **Intermediário:** eixo quase vertical, ombros nivelados, gesto completo com pausa.
- **Mestre:** eixo vertical, cabeça erguida, gesto completo e contínuo. Silhueta: **retângulo de pé**.

**Só três níveis.** Exclui mais níveis (o orçamento de ~4 quadros por ação não comporta, e a diferença fica sutil demais) e postura que mude com o tier (o tier diz o que ele pode saber, não o quanto já sabe).

### 3.5 O núcleo como forma reservada

- Um **círculo** (ou octógono de pixel) de 3x3 a 4x4 px, sempre na **mesma posição** no peito, em todos os tiers, de frente e de lado. De costas fica oculto, e a leitura passa a ser só a postura.
- Sempre com um **anel de encaixe escuro** de 1 px.
- **Reserva de forma:** nada no sprite, no ambiente do mod ou na UI pode ser redondo, do tamanho do núcleo ou maior, com centro claro. Rebites, olhos e ornamentos ficam em 1-2 px ou em outra forma.

### 3.6 Geometria de ambiente

Todas as peças do mod seguem a gramática vanilla: topo de cantos arredondados, contorno escuro colorido (não preto puro), luz do alto à esquerda, materiais conhecidos (pedra, madeira, metal das barras).
- **Altar ou estação do núcleo:** big craftable de 16x32, da família da fornalha e do barril. Base de pedra larga, bacia rasa onde o núcleo descansa; ociosa, sem cor saturada. **Exclui:** círculo rúnico, pontas e obeliscos, engrenagens, canos e mostradores (Pilar 4: magia, não tecnologia).
- **Ponto de descanso:** 16x16, tapete de palha ou laje baixa de pedra, achatado para não competir com o golem sentado. **Exclui:** cápsula, cama de recarga, qualquer coisa que leia como carregador.
- **Marcadores de área (decidido, modo autônomo):** nenhum marcador permanente no mundo. A área só aparece no overlay da proposta. Se o design de jogo pedir marcação permanente, use estacas de madeira de 1 tile no estilo das cercas vanilla, só nos cantos.

### 3.7 Gramática de forma da UI

**Decisão: seguir as molduras vanilla** (madeira e pergaminho de `LooseSprites/Cursors`, botões vanilla de OK e cancelar, caixa de mensagem do HUD).
- Por quê: Pilar 4 (o jogador não sai do jogo), custo (nenhuma moldura nova para desenhar e manter) e Princípio 1 (a UI é secundária e não chama atenção para si).
- Rejeitado: moldura própria de pedra entalhada para "a mente do golem". Faria da UI o lugar onde o golem "mora" e puxaria a leitura da mente para fora do corpo.
- Rejeitado: UI flutuante sem moldura. Fora do idioma vanilla, lê como mod de depuração.
- Formas próprias só onde não há equivalente vanilla: as cantoneiras e a borda tracejada do overlay de área, e o X de tile inválido. Retângulos e cantos retos de 1 tile, nunca círculos (o círculo é do núcleo).

### 3.8 Hierarquia: o que chama o olhar e o que recua

1. **Principal:** o núcleo (círculo, posição fixa) e a postura (eixo inclinado ou vertical).
2. **Secundária:** o contorno do tier.
3. **Terciária:** o detalhe interno (rebites, rachaduras, frisos, faces).
4. **Fundo:** peças de ambiente do mod, baixas e dessaturadas.

**Regra:** um elemento de um nível nunca supera o de cima em contraste ou tamanho. Por exemplo, um rebite nunca é mais claro que o núcleo apagado.

## 4. Color System

> Todos os hex são **pontos de partida provisórios**. Cada um deve ser **amostrado do sprite vanilla indicado** (`Maps/springobjects` para barras e minérios, `TileSheets/Craftables`, `LooseSprites/Cursors`) e ajustado num teste a 16x32 e 4x. Não são valores travados.

### 4.1 Paleta principal (7 cores com papel)

| # | Cor | Papel no mundo | Rampa sugerida (escuro / base / claro) | Fonte de amostra |
|---|---|---|---|---|
| 1 | **Pedra e musgo** | Tier pedra: humilde, orgânico, o começo | `#4A4740 / #8A867A / #B8B3A4`, musgo `#5E7A3A` | Pedra e musgo vanilla |
| 2 | **Cobre e pátina** | Tier cobre: primeiro metal, calor de forja | `#7A3E1E / #C0703A / #E89A5C`, pátina `#4F8C7A` | Barra de cobre |
| 3 | **Ferro** | Tier ferro: frio, confiável, segmentado | `#4A5260 / #8F98A6 / #C8CED8` | Barra de ferro |
| 4 | **Ouro pálido** | Tier ouro: refinado, liso. **Desvio proposital** da barra vanilla: mais claro e menos saturado, longe do âmbar | `#9C8A4A / #E6D48C / #F7EDC0` | Barra de ouro, dessaturada e clareada |
| 5 | **Irídio** | Tier irídio: raro, cristalino, o topo | `#4A2468 / #9B4FC0 / #D6A2EE` | Barra de irídio |
| 6 | **Âmbar do núcleo** | **A única cor com significado**: confiança na tarefa atual | Apagado `#5A3A1A`; tremulante entre `#A8641E` e `#FFA51F`; firme `#FFA51F` com miolo `#FFE08A` | Cor própria do mod, reservada |
| 7 | **Giz** | Overlay da área proposta: provisório, desenhado à mão | Preenchimento `#EDEBDD` a ~30-40%, traço `#EDEBDD` opaco, contorno do traço `#2E2C3A` | Texto claro e brilho de seleção vanilla |

**Fora da paleta do mod** (herdados e intocados): madeira e pergaminho da UI, cores de estação e dos andares da mina, a tinta vermelha de posição inválida, as cores dos emotes.
**Exclui:** uma 8ª cor de "ensinando/observando", cor de alerta própria, ciano ou azul mágico de "mente", qualquer cor de UI própria.

### 4.2 Vocabulário semântico

- **Âmbar = confiança, e só confiança.** Saturado e quente porque é o oposto do frio dos metais e do cinza da pedra, e lê como lareira e coração (amigável, mágico, não tecnológico). Reserva total: nunca em ornamento, ícone, texto, VFX, borda de UI ou overlay. **Intensidade e animação** carregam o estado; o matiz não muda.
- **Material = o que ele pode saber.** As cores 1-5 dizem só o tier e não mudam com aprendizado, estado ou hora.
- **Giz = provisório, "a proposta do golem".** Branco frio quase neutro porque fica longe do âmbar em matiz e em valor, lembra esboço ainda não decidido e é a única cor que contrasta por valor com os dois estados do solo (seco claro, molhado escuro). Só existe no modo de proposta.
- **Sem cor de ensino (decidido, modo autônomo).** O Modo Seguir se marca por olhar, posição e emote "!". Rejeitados: azul de "observando" (segunda cor de mente, quebra o Princípio 3), reusar o giz (confunde ensino com área), âmbar (reservado; reabriria o rastro "Ecos do Mestre").
- **Sem vermelho ou verde próprios.** O mod não cria nenhum par semântico vermelho/verde; só usa os vanilla (tinta inválida, OK e cancelar), que já têm forma de reforço.

### 4.3 Temperatura por área

| Área | Herdado | Regra do mod |
|---|---|---|
| Fazenda, dia | Estações vanilla | Sprites com luz neutra do alto à esquerda, sem matiz de estação. O contorno escuro colorido vanilla garante a leitura na grama, nas folhas de outono e na neve. |
| Fazenda, noite | Escurecimento vanilla | Nada acrescentado ao ambiente. O núcleo é o único ponto quente do golem; sua luz fixa ajuda a achá-lo, nunca a ler o estado. |
| Mina | Paleta e escuridão por andar (terra, gelo, lava, Skull Cavern) | O golem não se adapta ao andar. A leitura vem do contorno escuro e da luz fixa do núcleo. Pares de risco em 4.5. |
| Interiores | Luz vanilla | Igual à fazenda. |

**Regra de temperatura do sprite:** ferro e irídio puxam para o frio, pedra e ouro pálido são neutros, e o cobre é o único material quente. Assim o âmbar fica sozinho no extremo quente e saturado. O cobre é a exceção perigosa e tem regra própria em 4.5.

### 4.4 Paleta de UI e onde ela diverge

- **Base:** madeira e pergaminho vanilla, texto marrom-escuro vanilla, brilhos e ícones vanilla. Nenhuma cor nova de UI.
- **Divergência 1:** o overlay de giz (preenchimento, borda tracejada, cantoneiras) é o único elemento cromático novo fora do sprite.
- **Divergência 2:** o retrato do golem em menus mostra o núcleo **no estado real**. É o núcleo em si, não âmbar decorativo, então respeita a reserva.
- **Exclui:** âmbar em texto, botões, destaques ou molduras; cor de tier em moldura de menu (o tier se lê no retrato); barras coloridas de qualquer tipo.
- **Atenção:** os laranjas e amarelos vanilla da UI (madeira clara, estrela de qualidade de ouro) são herdados e aceitos, mas nunca **encostados** no retrato do núcleo.

### 4.5 Segurança para daltonismo

Princípio: **o estado do núcleo nunca depende do matiz.** Ele se lê por valor (escuro, médio, claro) e por animação (parado apagado, tremulando, firme ou pulso lento). Os pares abaixo tratam de confusão de identidade.

| Par que pode falhar | Quem é afetado | Reforço obrigatório |
|---|---|---|
| Âmbar do núcleo x golem de ouro | Protanopia, deuteranopia, tons de cinza | **Valor:** ouro pálido bem mais claro que o âmbar firme. **Forma:** o núcleo é o único círculo com anel escuro. **Animação:** só o núcleo tremula e pulsa. Validar no teste de sprite (1.3). |
| Âmbar do núcleo x corpo de cobre | Todos (matizes vizinhos), pior em protanopia | Anel escuro de 1 px e uma placa de pátina ou metal escurecido em volta do peito no tier cobre. O núcleo firme é mais claro que o cobre mais claro (`#E89A5C`). **O par mais apertado do sistema.** |
| Núcleo apagado x tremulante x firme | Todos | Animação (parado, cintilação irregular, firme ou pulso lento) mais o emote "?" no travado. Som de reforço: decisão do audio-director. |
| Cobre x pedra | Protanopia | Silhueta: barril com rebites contra contorno irregular com musgo. |
| Ferro x pedra | Tons de cinza, baixa visão | Degraus nas juntas contra contorno grumoso. |
| Ferro x ouro pálido | Tritanopia | Segmentado contra liso e afinado com crista. |
| Irídio x ferro | Tritanopia | Facetas angulares contra blocos retos; o irídio é o mais humanoide e o mais alto (Seção 3.3a). |
| Overlay de giz x solo seco e solo molhado | Todos, baixa visão | **Valor:** o giz é mais claro que os dois. **Padrão:** borda tracejada animada e cantoneiras. O preenchimento translúcido deixa o solo visível. |
| Overlay de giz x neve e andares de gelo | Todos | Contorno escuro `#2E2C3A` em volta do traço, mais o movimento da borda. Teste obrigatório nas 4 estações. |
| Tile válido x inválido | Protanopia, deuteranopia | Um X desenhado em cada tile inválido; a cor nunca basta sozinha. |
| OK x cancelar (botões vanilla) | Vermelho e verde | Herdado: o vanilla já usa forma (visto contra X). Não recolorir. |
| Golem amigo x Stone Golem hostil na mina | Todos, pior em andares de terra | Cabeça em cúpula, postura vertical, núcleo visível, comportamento (encolhe perto de inimigos). O hostil não tem núcleo. |
| Golem x Junimo | Todos | Retangular e alto contra gota pequena; anda contra pula. |
| Cobre x andar de lava, ferro x andar de gelo, pedra x andar de terra | Todos | Contorno escuro colorido vanilla e luz fixa do núcleo. Validar com capturas em cada faixa de andar. |

**Regra de fechamento:** toda informação de estado do mod tem reforço por **forma, animação ou emote vanilla**; nenhum par semântico do mod depende só do matiz. Se um simulador de daltonismo (protan, deutan, tritan, tons de cinza) mostrar dois elementos de significado diferente lidos como iguais, corrija primeiro a forma, depois o valor, e nunca só o matiz.

### 4.6 Decisões registradas (modo autônomo)

- **Luz no núcleo:** uma luz vanilla pequena e de raio fixo, que nunca muda com a confiança. Estende a Seção 1, que só tratava de cor no sprite.
- **Overlay de área:** cor de giz com borda tracejada de contorno escuro, mais um X nos tiles inválidos. Rejeitados: o verde vanilla de posicionamento (some na grama) e roxo ou magenta (confunde com irídio).
- **Riscos a validar com sprites de teste:** âmbar contra o tier cobre, o giz na neve do inverno, e o golem de pedra contra Stone Golems hostis num andar de terra.

## 5. Character Design Direction

### 5.1 Arquétipos

- **Jogador:** o fazendeiro vanilla, sem alteração. O mod nunca redesenha o jogador; o golem é que se define em relação a ele (Seção 3.2).
- **O golem:** arquétipo do **aprendiz de ofício**. Não é servo nem máquina: é alguém que está aprendendo com você. Tudo no desenho deve permitir ler "ainda aprendendo" ou "já domina" (Princípio 1) e nunca "pronto para lutar" (Princípio 3). *Pilares 1 e 2.*
- **Teste:** quando um traço for ambíguo entre "ferramenta" e "aprendiz" (um braço em forma de regador, por exemplo), escolha o aprendiz. O golem *é* todas as ferramentas, mas por gesto, não por anatomia: ele despeja água das mãos em concha, bate com o punho, cava com as mãos. Sem membros em forma de ferramenta e sem ferramenta na mão. *Pilar 4: magia, não tecnologia.*
  - **Exceção, o balde (usuário, 2026-12-04 e 2026-12-08):** do Cobre em diante o golem carrega a água num **balde**. Balde é recipiente, não ferramenta: ele continua despejando com o gesto, e não existe regador. O Pedra segue com as mãos em concha. Detalhes em `design/quick-specs/golem-activities-and-tiers.md` ("Água por tier").

### 5.2 Distinguir figuras de relance

| Figura | Leitura principal | Reforço |
|---|---|---|
| Golem do jogador | Cúpula, núcleo, postura (Seção 3) | Comportamento: segue, trabalha, nunca ataca |
| Golem de outro jogador (co-op) | Igual ao seu | **Nenhum marcador no mundo.** Ao passar o mouse ou chegar perto, o nome do golem e do dono aparecem como o nome de um NPC vanilla, em texto i18n. Sem cor de dono, porque uma cor por jogador criaria cores com significado e quebraria o Princípio 3. |
| Monstros hostis (Stone/Wilderness Golem) | Monte sem cabeça, encurvado | Sem núcleo, comportamento de ataque |
| NPCs e animais vanilla | Arte vanilla | O golem nunca imita traços de NPC (rosto, roupa) |
| Junimos | Gota que pula | Seção 3.2 |

**Nomes:** cada golem pode receber um nome do jogador (texto, sem placa no mundo). Personalidade **não** vem de cosméticos: vem das manias aprendidas (Pilar 2), mostradas por ritmo, ordem de trabalho e pequenas variações de idle.

### 5.3 Expressão e pose

- **Rosto mínimo:** dois pixels de olho e nenhuma boca. A expressão vem de (1) **direção do olhar**: para o jogador no ensino, para a tarefa no trabalho, para a causa quando travado; (2) **olhos semicerrados** (1 px mais baixos) quando o núcleo está apagado; (3) emotes vanilla. *Pilar 2.*
- **Estilo de pose:** exagerado na postura, contido no gesto. A diferença novato/mestre é grande e legível (Seção 3.4); o gesto de cada ação é pequeno e econômico, como os do fazendeiro vanilla.
- **Manias:** variações de *timing* e de *ordem*, nunca poses novas exclusivas. Exemplos: o golem que pausa antes de cada rega, o que varre a fileira da direita para a esquerda, o que dá uma batida a mais na pedra. Saem do comportamento aprendido e não exigem quadros novos.
- **Exclui:** expressões faciais animadas (sorriso, raiva), lágrimas, corações próprios (use os emotes vanilla), poses de vitória.

### 5.4 Conjunto de animações (por tier, no esqueleto comum)

| Ação | Quadros (alvo) | Direções | Postura |
|---|---|---|---|
| Idle | 2 | 3 (lado espelhado) | 3 níveis |
| Andar | 4 | 3 | 3 níveis |
| Despejar água (regar) | 4 | 3 | 3 níveis |
| Golpear (quebrar pedra, arar, cortar) | 4 | 3 | 3 níveis |
| Colher e pegar | 3 | 3 | 3 níveis |
| Carregar (andar com bolsa) | overlay de bolsa sobre "andar" | 3 | igual a andar |
| Encher água na fonte | 3 | 3 | 1 nível (é sempre igual) |
| Sentar ou descansar | 2 | 1 (frente) | 1 nível |
| Travado (murchar) | 2 | 3 | 1 nível |
| Despertar | 4-6 | 1 (frente) | só novato |

**Como caber no orçamento:** os 3 níveis de postura são **o mesmo ciclo de quadros com deslocamentos de tronco e cabeça** (1-3 px) e timing diferente (pausas longas no novato), não três ciclos redesenhados (ver Seção 8). Os tiers são recolor e overlay de contorno sobre o mesmo esqueleto. Ordem de produção: pedra completa primeiro (o MVP), depois cobre.

### 5.5 Detalhe na distância da câmera (LOD)

Stardew não tem LOD: tudo é visto na mesma escala (o fazendeiro em 16x32 a 4x; o golem na tela de 64x64 a 2x, Seção 1.3). A regra é de **detalhe mínimo**:
- Nenhum detalhe menor que 1 pixel de arte; o detalhe interno (rachadura, rebite, friso) fica em 1 px e **nunca** passa o contraste do contorno nem do núcleo (Seção 3.8).
- Rampa por material: **3-4 tons** mais o contorno escuro colorido; o núcleo à parte.
- O que tem de sobreviver na escala do jogo (a tela de 64x64 a 2x): o tier (contorno), a postura (eixo) e o núcleo. Todo o resto é bônus para quem olha de perto.
- **PixelLab:** gerar a base na resolução nativa e corrigir à mão. Ver Seção 8 para o fluxo.

## 6. Environment Design Language

### 6.1 Estilo e a cultura por trás dele

O mod não constrói cenários; acrescenta poucas peças ao mundo vanilla. A tradição de onde os golens vêm é a **magia do Vale**: a pedra entalhada da torre do Mago e o ofício dos Anões com metais. Por isso:
- Peças do mod são **pedra trabalhada à mão e metal de forja**, com cantos arredondados e marcas de uso. Nunca liga moderna, vidro ou peças de máquina. *Pilar 4.*
- O ornamento é mínimo e sempre **gravado** na pedra ou no metal, nunca brilhando. O único brilho é o núcleo.
- **Teste:** quando houver dúvida entre "parece oficina de mago/anão" e "parece laboratório", escolha a oficina.

### 6.2 Filosofia de textura

Pixel art no idioma vanilla: rampas com **deslocamento de matiz** (sombras mais frias e saturadas, luzes mais quentes), contorno escuro colorido e luz fixa do alto à esquerda. Sem dithering pesado, sem gradiente suave, sem textura fotográfica, sem tons fora da rampa. Por quê: qualquer outro tratamento faria as peças do mod saltarem para fora do mundo vanilla (Pilar 4) e competirem com o golem, que tem de ser a figura mais legível em volta dele (Seção 3.8).

### 6.3 Densidade de peças

| Peça | Quantidade típica | Regra |
|---|---|---|
| Altar ou estação do núcleo | 1 por fazenda (mais em casos raros) | Big craftable 16x32, ocioso e dessaturado (Seção 3.6) |
| Ponto de descanso | 1 por golem | 16x16, achatado; vários pontos lado a lado não podem formar um "quartel" visual: estilos de palha e de laje alternam |
| Itens do mod (núcleo, materiais) | Ícones 16x16 de inventário | Família visual dos minerais e barras vanilla |
| Marcadores de área | Nenhum por padrão | Seção 3.6 |

Densidade **esparsa** de propósito: a fazenda continua sendo do jogador. O que enche a fazenda são os golens trabalhando, não peças do mod.

### 6.4 Contar sem texto

- **O trabalho deixa os rastros vanilla:** solo arado, solo molhado, culturas colhidas e caixa cheia. O jogador lê o que o golem fez pela fazenda, sem relatório. O mod não inventa rastros novos (pegadas, marcas).
- **As manias aparecem no padrão do trabalho:** o golem que rega sempre em espiral deixa a fazenda molhada em espiral no meio do dia. Isso é história contada pelo comportamento (Pilar 2) e não exige arte.
- **Desgaste por tier e por idade:** um golem de pedra antigo pode ganhar mais musgo com o tempo (overlay), sinal de que está com você há muitas estações. **Opcional; decisão de jogo.**
- **Volta de expedição:** a poeira sobre o golem conta onde ele esteve (Seção 2.3).
- **Exclui:** placas, balões de texto próprios, ícones de "concluído" sobre culturas.

## 7. UI/HUD Visual Direction

### 7.1 Visão de arte

- **Diegético primeiro, tela depois.** O canal principal é o próprio golem (postura, núcleo, olhar, emotes vanilla). A interface em tela é secundária e entra só onde o corpo não basta: a proposta de área, os avisos com o jogador longe e o menu do golem. *Princípio 1.*
- **Sem HUD fixo do mod.** Nada fica permanente na tela: nenhum contador de golens, nenhuma barra de núcleo, nenhum ícone de status nos cantos.
- **Molduras e fontes vanilla** (Seção 3.7): madeira e pergaminho de `LooseSprites/Cursors`, as fontes do jogo, todo texto via `Helper.Translation`. Hierarquia de tamanho igual à do vanilla (título do menu, corpo, dica). Nenhuma fonte nova.
- **Menu do golem** (aberto ao interagir com ele): retrato com o núcleo no estado real; nome dado pelo jogador; tier; **o que ele sabe fazer** (ícones 16x16 por tarefa); **onde guarda** (o baú dos golens marcado, ou "qualquer baú"); a área (botão para revê-la no overlay); renomear. Competência: só a postura do retrato e o núcleo (ver 7.3 para a opção de acessibilidade).
- **Iconografia:** ícones de tarefa em 16x16 no estilo dos itens vanilla (contorno escuro colorido, 3-4 tons). Para representar tarefas, os ícones podem usar as ferramentas vanilla (regador, picareta, enxada, foice) **só dentro do menu**: são símbolos da tarefa, não ferramentas que o golem segura.
- **Overlay de área:** cor de giz, borda tracejada animada, cantoneiras, X nos tiles inválidos (Seções 2.3 e 4).
- **Avisos:** a caixa de mensagem vanilla do HUD, texto curto que nomeia a causa ("O Pedrinho está de bolsa cheia e não sabe o que fazer com as beterrabas"). Nunca um pop-up que pause o jogo.
- **Animação de UI:** a do vanilla (abrir e fechar instantâneos, o "pulinho" vanilla ao selecionar). Sem transições próprias.
- **Painel do cérebro (do protótipo):** ferramenta de depuração no config, desligada por padrão; não é alvo de arte.

### 7.2 Visão de UX

- **Encaixe nas interações:** sem combate e sem pressão de tempo; as leituras principais (o que ele sabe, por que travou, qual é a área) acontecem paradas, em menu ou overlay. O estilo vanilla atende.
- **Legibilidade:** a informação mais importante, *por que o golem parou*, aparece na caixa de mensagem do HUD e no olhar do golem. O motivo vem escrito (a causa), não só como um "?".
- **Acessibilidade:**
  - Texto no tamanho vanilla mínimo, escalando com a escala de interface do jogo.
  - Nada depende só de cor: o núcleo tem valor e animação; os tiles inválidos têm X; os tiers têm silhueta (Seção 4.5).
  - Nada pisca rápido: a tremulação do núcleo fica abaixo de 3 ciclos por segundo e não ocupa área grande.
  - Tudo funciona por teclado e por controle (gamepad), como os menus vanilla; a edição da área tem um cursor de tile navegável pelo controle, não só pelo mouse.
- **Feedback:** cada ensino registrado tem resposta (o emote "!" e a menção na tarefa recém-aprendida do menu); cada primeiro uso de um baú tem um aviso; cada parada tem a causa escrita.
- **Risco apontado:** para baixa visão, distinguir novato de mestre por deslocamentos de 1 a 3 px é frágil, e o núcleo exige perceber brilho e animação. Sem um equivalente em texto, a regra "o jogador sabe o que aconteceu e por quê" falha para esses jogadores.

### 7.3 Conflito e decisão

- **Arte:** competência só na postura e no núcleo, nunca em texto (Princípio 1).
- **UX:** competência também em texto, sem números, para quem não lê a postura.
- **Decisão do usuário (2026-11-27): opção de acessibilidade.** Por padrão, competência só pela postura e pelo núcleo. Uma opção no config (`ModConfig`, desligada por padrão) liga rótulos de três níveis, *aprendendo*, *pegando o jeito* e *domina*, em texto i18n e sem números. Eles aparecem no menu do golem, por tarefa, e num rótulo curto sobre o golem selecionado (no estilo do nome de NPC vanilla). Os rótulos seguem os mesmos três níveis de postura da Seção 3.4, para que texto e corpo nunca se contradigam.

## 8. Asset Standards

### 8.1 Visão de arte

- **Formato:** PNG RGBA de 8 bits por canal, transparência real (canal alfa, nunca cor-chave), sem perfil de cor embutido, sem compressão com perda em nenhum passo.
- **Resolução nativa, sempre:** a arte é feita e entregue em pixels de arte (1 pixel = 1 pixel do jogo antes da escala 4x). Nunca entregar arte ampliada, nunca reduzir arte grande. **Única exceção (2026-12-02):** uma folha gerada numa grade **exata**, em que cada pixel de arte é um bloco quadrado de N×N pixels da imagem, pode ser reduzida pelo fator inteiro N com o vizinho mais próximo, porque isso não perde nada. Antes de reduzir, conferir a grade (abaixo, "Fluxo com o ChatGPT"). *Tiles e ícones:* 16x16. *Golens:* telas de **64x64 desenhadas a 2×** (cada pixel de arte ocupa 2x2 pixels do jogo; decisão de 2026-12-02, Seção 1.3), com o golem do tamanho da Seção 3.3a dentro. Golens, a casa do golem e os ícones do menu do golem (32×32, Seção 1.3) são as únicas artes do mod que não ficam a 4×: a casa usa uma tela de **128×160** desenhada a 2× (Seção 1.3). *Altar:* 16x32.
- **Nomes:** `[categoria]_[nome]_[variante]_[tamanho].png`, em minúsculas, inglês, sem acento: `golem_stone_sheet_64x64.png`, `golem_copper_sheet_64x64.png`, `golem_iridium_sheet_64x64.png`, `item_core_16x16.png`, `craftable_core-altar_16x32.png`, `overlay_area-chalk_16x16.png`.
- **Folha de sprites por tier:** uma folha por tier, com o mesmo layout de linhas em todas (ação × direção × postura), para que o código troque o tier trocando só a textura. O irídio, por ter quadro maior, tem folha própria com o mesmo layout de linhas.
- **Posturas por deslocamento:** o ciclo de cada ação é desenhado uma vez (postura de mestre). Novato e intermediário são **o mesmo ciclo com o tronco e a cabeça deslocados em 1-3 px**, mais um quadro de "braço parado" para o novato, em vez de três ciclos redesenhados (Seção 5.4). O timing (pausas) vem do código.
- **Paleta:** cada folha usa só as rampas da Seção 4 (3-4 tons por material, contorno colorido, núcleo). Um arquivo de paleta de referência (`palette_golemancy.png`, amostras 1x1) fica junto dos assets.
- **Fluxo com o ChatGPT (testado em 2026-12-02 e deixado como alternativa: o teste não saiu numa grade exata; serve para conceitos):** toda a arte é gerada pelo ChatGPT em **folhas** (várias poses ou quadros por imagem), recortadas depois em quadros. As animações saem de várias folhas.
  1. Cada pedido diz o tamanho do quadro em pixels de arte (por exemplo, 64x64 para o golem), quantos quadros, a ordem deles na folha e o fator de ampliação (por exemplo, 16x: cada pixel de arte vira um bloco de 16x16), com fundo transparente ou de uma cor lisa só.
  2. **Conferir a grade antes de recortar:** cada bloco N×N tem de ser de uma cor só, e os blocos têm de cair alinhados. Se a grade for exata, reduzir pelo fator N com o vizinho mais próximo. Se não for (blocos de tamanhos diferentes, bordas suavizadas), a folha serve só de referência, e o quadro é redesenhado à mão no tamanho certo.
  3. Recortar cada quadro no tamanho fixo, com os pés na mesma linha de pixels em todos os quadros e o núcleo na mesma posição.
  4. Trocar as cores pelas da paleta da Seção 4 (o ChatGPT nunca acerta o hex exato), corrigir contorno e núcleo, e conferir no teste de silhueta (3.1) e de daltonismo (4.5).
  5. Registrar a origem de cada asset (gerado no ChatGPT e corrigido à mão) para o crédito na página do mod.
- **Fluxo PixelLab (decisão do usuário, 2026-12-02; o fluxo atual):**
  1. Gerar no criador de personagem do PixelLab numa tela de **64x64**, com a vista "high top-down" do golem escolhido, e manter a mesma tela, vista e personagem em todas as direções e animações. O jogo desenha a tela a 2× (Seção 1.3), sem reduzir.
  2. Corrigir à mão: contorno, rampa, assimetria do novato (o PixelLab tende a normalizar), posição e tamanho fixos do núcleo, reserva de forma (Seção 3.5).
  3. Conferir no teste de silhueta (Seção 3.1) e no simulador de daltonismo (Seção 4.5) antes de aceitar.
  4. Registrar a origem de cada asset (gerado no PixelLab e corrigido à mão) para o crédito na página do mod.
  *Verificado em 2026-12-02:* o PixelLab gera em tamanhos escolhidos (o teste usou uma tela de 64x64 com 8 direções e vista "high top-down"). *Não verificado:* se exporta paleta indexada. Se um tamanho não sair bom, a alternativa é gerar maior e **redesenhar** no tamanho certo usando o resultado como referência; nunca reduzir automaticamente.
- **Exportação:** sem suavização, sem "trim" automático de transparência (o quadro tem tamanho fixo), origem de cada quadro no canto superior esquerdo da célula, e os pés do golem sempre na mesma linha de pixel em todos os quadros.

### 8.2 Visão técnica

Plataforma: Stardew Valley 1.6 com SMAPI 4.x, PC. O projeto **não define orçamento de desempenho** (`performance.*` ausente em `project.yaml`, e não há `technical-preferences.md` com números). Nenhum número abaixo é um orçamento inventado: onde faltaria um, isso fica dito.

| Categoria | Limite ou regra | Serve a quê | Status |
|---|---|---|---|
| Polígonos, materiais, shaders | Não se aplicam: o jogo desenha sprites 2D com SpriteBatch | — | Fora de escopo |
| Tamanho de textura | Folhas pequenas (dezenas de quadros de 16x32 cabem numa textura de poucas centenas de pixels de lado). Nenhum limite de memória de textura definido pelo projeto. | Memória e carregamento | Sem orçamento definido; risco baixo |
| Carregamento de assets | Pelo content pipeline do SMAPI (`Helper.ModContent` / `AssetRequested`) ou por um pacote do Content Patcher, conforme as regras do projeto | Compatibilidade com outros mods, recarregar sem reiniciar | Detalhes de API a conferir na wiki de modding antes de implementar |
| Desenho do golem | Entidade do próprio mod desenhada em evento de render (decisão do TD-FEASIBILITY), não uma subclasse de NPC no save | Estabilidade de save e multiplayer | Decidido no conceito; ADR pendente |
| Golens na tela | Limitados pelos núcleos raros (decisão de design). Sem orçamento de draw calls ou de tempo de frame definido. O TD sugeriu menos de 1 ms por frame para todo o sistema com 8 golens ativos (CPU, não arte). | Tempo de frame | Orçamento a fixar em ADR |
| Luz do núcleo | Uma luz vanilla por golem, raio fixo (Seção 2). Quantas luzes simultâneas o jogo suporta bem não está documentado aqui. | Tempo de frame | **Não verificado**: conferir no código ou na wiki |
| Tela de 64x64 a 2x para todos os tiers | O desenho do golem usa escala 2 (e não 4) e é mais largo que 1 tile; ele é centrado no tile em que está, e a colisão continua de 1 tile (`locomotion.md`, L2) | Flexibilidade de layout | Requisito para a implementação |
| Escalas de interface e zoom | O jogo tem zoom e escala de interface; a arte é feita em 1x e o jogo escala | Legibilidade | Testar a arte nos níveis de zoom extremos |

### 8.3 Conflitos entre arte e técnica

Nenhum conflito duro encontrado: o volume de arte é pequeno, e as decisões de arte (resolução nativa, folhas por tier, posturas por deslocamento) também barateiam a técnica. O que fica **em aberto** para quando houver orçamento:
- Um orçamento de tempo de frame e de luzes simultâneas, a fixar no ADR de entidade e renderização do golem. Se a luz do núcleo pesar, a alternativa já registrada é ligá-la só na mina e à noite.
- Os limites do PixelLab, a conferir antes da produção.

## 9. Reference Direction

**O alvo de arte é o próprio Stardew Valley 1.6.** Ele não está na lista porque não é referência: é o padrão contra o qual tudo é medido (rampas com deslocamento de matiz, contorno escuro colorido, luz do alto à esquerda, gestos econômicos do fazendeiro; Seções 3.6, 5.3 e 6.2). As referências abaixo são **técnicas**, não estéticas, e cada uma cobre uma direção diferente: tempo de animação, superfície do material, encenação do comportamento e leitura do sistema à distância.

**Regra geral:** nenhuma imagem de **terceiros** entra como referência de imagem no gerador (ChatGPT, ou o PixelLab como alternativa). As imagens que o próprio projeto gerou para o Golemancy (uma folha anterior, a folha de esqueleto de poses, a paleta da Seção 4) podem entrar, para manter o mesmo golem entre folhas (atualizado em 2026-12-02, com o fluxo do ChatGPT). Referências se estudam e viram regra escrita; não se decalcam.

### 9.1 *The Illusion of Life* (Frank Thomas e Ollie Johnston): antecipação e pausa

- **Tomar:** antecipação e timing como a diferença entre novato e mestre. Com ~4 quadros por ação, o novato **segura o quadro de antecipação** (braço erguido antes de despejar ou golpear) bem mais tempo e às vezes o repete antes de seguir; o mestre passa por ele quase sem parar. O mesmo ciclo desenhado muda de leitura só pelo tempo que o código dá a cada quadro.
- **Evitar:** *squash and stretch*, *overshoot* elástico e *smear frames* (pedra e metal não esticam, e esticar lê como borracha, fora do idioma vanilla); rosto expressivo à Disney (o rosto continua com dois pixels, Seção 5.3).
- **Apoia:** 3.4, 5.4, 8.1 e o risco "ritmo custa animação" de 1.3.

### 9.2 Cantaria e ferraria artesanais (ofício real): onde o desgaste se acumula

- **Tomar:** a **lógica do desgaste**, não a textura. As quinas mais tocadas ficam arredondadas e mais claras; sujeira e pátina se juntam nos **recessos**; o musgo cresce nas superfícies **de cima**. Em pixel: 1 px de luz nas quinas gastas do alto à esquerda; o musgo da pedra só no topo da cabeça e dos ombros; a pátina do cobre em volta dos rebites e nas juntas, nunca espalhada em superfície plana; no ferro, marcas de martelo como linhas de junta escuras, não manchas. O desgaste é sempre detalhe terciário (Seção 3.8).
- **Evitar:** **ferrugem laranja** (cai no matiz do âmbar e piora o par cobre/núcleo da Seção 4.5); cordões de solda, porcas e parafusos (leem como indústria, contra o Pilar 4); textura fotográfica ou dithering para simular grão (Seção 6.2).
- **Apoia:** 3.3, 6.1, 6.2, 6.4.

### 9.3 *O Gigante de Ferro* (Brad Bird, 1999): aprender por imitação

- **Tomar:** a **gramática da imitação**. A criatura olha o professor, copia o gesto com atraso e de forma incompleta, e inclina a cabeça quando não entende. É a leitura do Modo Seguir: cabeça virada para o jogador, gesto repetido depois e pela metade no novato, a inclinação da cabeça como "?" do corpo antes do emote vanilla. Só a **encenação do aprendizado** (quem olha para quem, em que ordem), não o desenho do personagem.
- **Evitar:** olhos brilhantes (Princípio 3), escala gigante (o golem nunca é mais alto que o fazendeiro, Seção 3.2), cabeça com mandíbula, paleta de aço azulado, qualquer sugestão de arma (antipilar "nada de golens de combate").
- **Apoia:** 2.3 (Ensino e Travado), 5.1, 5.3.

### 9.4 Satisfactory (referência de gosto do criador): ler a automação de longe

- **Tomar:** **parar é o sinal.** Numa fábrica bem desenhada, uma linha travada se nota de relance porque o movimento para, não porque alguém lê um número. No mod: o jogador lê o estado de cada golem varrendo a fazenda com o olho. Ritmo regular é tudo bem; corpo parado e caído é travado; os rastros vanilla (solo molhado, fileira colhida pela metade) mostram onde o trabalho parou.
- **Evitar:** as **luzes de status coloridas** das máquinas (exatamente o que o Princípio 1 exclui); qualquer leitura industrial (esteiras, canos, mostradores; Seção 3.6); overlays ou indicadores de produção.
- **Apoia:** 2.2, 6.4, 7.1.

### 9.5 Fora da lista (registrado de propósito)

- **Diablo IV:** referência de gosto de *sistema* (builds), não de arte. Nada visual a tomar, e o tom sombrio é o contrário do Pilar 4.
- **Autômatos Dwemer (Skyrim): adiados, não aprovados (decisão do modo autônomo).** Só podem informar a silhueta de ferro ou ouro **depois** de a versão Stardew estar pronta e testada, e só como checagem de contraste ("segmentado" e "liso e afinado" estão claros o bastante?). Riscos: o bronze dourado deles cai no matiz do âmbar e do ouro, e a silhueta é reconhecível demais para servir de ponto de partida. Usar exige aprovação do usuário e uma comparação lado a lado para confirmar que não é cópia.

## Revisão de direção visual — 2026-12-06

Decisão do usuário: preservar o rostinho amigável do golem de pedra aprovado, incluindo a pequena boca, nos tiers seguintes. O núcleo acompanha visualmente o material do tier (pedra, cobre, ferro, ouro e irídio). Isso substitui as orientações anteriores que exigiam rosto sem boca e núcleo de cor âmbar igual em todos os tiers. A centelha e a mente continuam as mesmas quando o golem evolui; a mudança é visual e não implica troca do núcleo. Manter o núcleo legível contra o corpo, usando contorno e contraste; a indicação de aprendizado por brilho ou animação precisa ser revista para cada material. Candidatos e legibilidade em jogo ainda dependem de aprovação e teste.
