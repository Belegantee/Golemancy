# Game Concept: Golemancy — Golem Aprendiz

*Created: 2026-11-27*
*Status: Draft (gates de conceito: CD-PILLARS CONCERNS → resolvido com revisões; AD-CONCEPT-VISUAL CONCEPTS → direção escolhida; TD-FEASIBILITY CONCERNS; PR-SCOPE OPTIMISTIC → prazos rebaseados, sem prazo fixo)*

---

## Elevator Pitch

> É um mod de automação para Stardew Valley em que você constrói golens e os
> ensina deixando que eles te sigam: o golem observa onde e como você trabalha,
> começa a imitar, e quando você o libera ele continua sozinho — aprendendo com
> uma rede neural de verdade, hesitando, errando e melhorando diante dos seus olhos.

Gancho para a página do mod: *"Como as cabanas de Junimo, E TAMBÉM eles aprenderam com você — e você os vê ficarem melhores."*

---

## Core Identity

| Aspect | Detail |
| ---- | ---- |
| **Genre** | Mod de automação / simulação de fazenda; "criatura aprendiz" |
| **Platform** | PC — Stardew Valley 1.6 via SMAPI 4.x (C#, .NET 6) |
| **Target Audience** | Criadores/otimizadores de automação que jogam Stardew (ver Target Player Profile) |
| **Player Count** | Single-player, co-op e split-screen (host autoritativo) |
| **Session Length** | Um dia de jogo a várias horas; o mod acompanha o ritmo normal de Stardew |
| **Monetization** | Nenhuma — lançamento gratuito, não comercial (Nexus Mods) |
| **Estimated Scope** | Large (12–18 meses, solo, sem prazo fixo — hobby). MVP ~3–4 meses; 1.0 ~8–12 meses acumulados |
| **Comparable Titles** | Cabanas de Junimo (vanilla), mod Automate, mods de automação de fazenda; Satisfactory como referência de sensação. Dados de mercado: não pesquisado |

---

## Core Fantasy

Ser o **mestre de aprendizes que realmente aprendem com você**. Você não programa
máquinas nem coloca aspersores: você trabalha, e seres de pedra e metal observam,
imitam e um dia fazem o trabalho sozinhos — do jeito que você ensinou, com as
manias que pegaram de você. A fazenda fica cheia de golens se movendo com
propósito, e cada um parece um ser inteligente, não um script.

---

## Unique Hook

**Golens que aprendem a fazer o seu trabalho seguindo você, com uma rede neural real cujo aprendizado é visível no comportamento.**

- *Teste "e também"*: "Como a automação de Satisfactory, E TAMBÉM os trabalhadores aprenderam com as suas próprias mãos." Dentro de Stardew: "Como as cabanas de Junimo, E TAMBÉM eles aprenderam com você."
- Nenhuma automação de Stardew (aspersores, Junimos, Automate) mostra uma mente trabalhando — esse é o diferencial (parecer CD-PILLARS).
- Afeta o gameplay, não só a estética: o que o golem faz depende do que e de como você demonstrou.

**Alternativas consideradas no brainstorm:** *Forja de Mentes* (builds de cérebro com núcleos e runas — risco de ficar abstrato) e *Pedras que Pensam* (aprendizado ao vivo por tentativa e erro com recompensa do jogador — risco da fase desajeitada frustrar). Elementos de ambas sobrevivem: tiers como capacidade do cérebro (Forja) e prática autônoma visível (Pedras).

---

## Player Experience Analysis (MDA Framework)

### Target Aesthetics (What the player FEELS)

| Aesthetic | Priority | How We Deliver It |
| ---- | ---- | ---- |
| **Discovery** | 1 | Descobrir como cada golem pensa: o atalho inesperado, a mania que pegou de você, o momento em que ele faz melhor que você |
| **Expression** | 2 | O seu jeito de trabalhar vira o jeito do golem; escolher o que ensinar e a quem |
| **Fantasy** | 3 | Mestre de golens no Vale — magia de golem, no tom de Rasmodius e dos Junimos |
| **Submission** | 4 | O prazer de ver a fazenda rodando sozinha (a recompensa estilo Satisfactory) |
| **Challenge** | 5 | Ensinar bem: demonstrações claras, corrigir erros, levar golens à maestria |
| **Fellowship** | 6 | Co-op: golens ensinados por jogadores diferentes trabalhando juntos |
| **Sensation** | 7 | Animação de postura (novato → mestre), núcleo que brilha, emotes |
| **Narrative** | N/A | Sem arco narrativo próprio no escopo atual |

### Key Dynamics (Emergent player behaviors)
- Jogadores vão **re-demonstrar** de propósito para corrigir manias ou ensinar um estilo específico.
- Jogadores vão **comparar golens** do mesmo tier ensinados de jeitos diferentes.
- Jogadores vão **compartilhar** comportamentos curiosos e cérebros bem treinados com a comunidade.
- Jogadores vão **planejar a fazenda** em torno das áreas e papéis dos golens.

### Core Mechanics (Systems we build)
1. **Modo Seguir** — o golem segue o jogador, captura as demonstrações (o que, onde, em que ordem), começa a imitar ao lado e, quando liberado, assume o papel deduzido.
2. **Cérebro neural de decisão** — rede pequena em C# puro que dá nota a ações candidatas legais; aprende por clonagem de comportamento e melhora com prática (RL simples, recompensa densa).
3. **Área e papel** — papel classificado pelo histograma de ações observadas; área proposta a partir dos tiles demonstrados e confirmada/editada pelo jogador; demarcação manual mínima como rede de segurança.
4. **Tiers de golem** — pedra, cobre, ferro, ouro, irídio, construídos com recursos vanilla; cada tier libera sensores, memória e tipos de tarefa (capacidade de aprender, nunca a habilidade pronta).
5. **Aprendizado visível** — a dúvida da rede (quanto ela separa a melhor opção da típica — lição do protótipo: entropia faz um golem competente parecer perdido quando há várias tarefas igualmente boas) vira postura, ritmo e emotes; o núcleo do golem mostra o domínio da tarefa.
6. **Corpo-ferramenta** — o golem *é* todas as ferramentas no nível do seu tier; nunca pega ou troca ferramenta. Ver seção abaixo.
7. **Construção pela Robin** — cada golem é construído pela Robin, junto com a sua casinha, com uma receita de material do corpo mais um ingrediente raro (o "núcleo"); melhorar a casinha melhora o golem. Ver seção abaixo.

### Corpo-ferramenta (decisão do usuário, 2026-11-27)
- **Todas as ferramentas, no nível do tier.** Pedra ≈ ferramentas básicas, cobre, ferro (≈ aço vanilla), ouro, irídio — espelhando os cinco níveis de ferramenta vanilla. Valores exatos a consultar na wiki/código descompilado antes do GDD, nunca de memória.
- **Água é física.** O golem carrega uma quantidade limitada de água e precisa ir até uma fonte (lago, rio, poço) reabastecer. "Buscar água" e "quando reabastecer" são **decisões aprendidas** (pode ser ensinado seguindo o jogador até a água).
- **Trabalho por golpes.** Quebrar pedra: bate até quebrar. Arar: cava até arar. Golpes por obstáculo, velocidade de golpe, caminhada e rega, e capacidade de água e de carga escalam com o tier.
- **Obstáculos mais duros exigem tier maior** (como as ferramentas vanilla) — isso é *capacidade nova*, o que mantém o Pilar 3 de pé, além dos ganhos de velocidade/capacidade.
- **Pedra é o tier inicial:** dá para brincar cedo, mas é lento — a ida até a água pesa.

### Construção pela Robin — limite de golens (decisão do usuário, 2026-12-01; substitui os "núcleos raros" de 2026-11-27)
- **Objetivo (o mesmo):** impedir que o jogador tenha centenas de golens em uma semana. Um golem é mais forte que um aspersor, então a progressão precisa de freio (*Pertence ao Vale*).
- **Quem constrói:** a **Robin**, no menu de construção dela, como os prédios vanilla. Cada golem vem com a sua **casinha** (um prédio por golem na fazenda). O **nível da casinha é o tier do golem**: melhorar a casinha na Robin melhora o golem junto, e ele mantém tudo o que aprendeu. Viável sem Harmony: `Data/Buildings` tem `Builder`, `BuildCost`, `BuildMaterials`, `BuildDays`, `BuildCondition` e a cadeia de melhoria `BuildingToUpgrade` (conferido no jogo 1.6.15).
- **O núcleo é embutido:** não existe núcleo como peça que se coloca ou se troca. Cada golem nasce com o seu e aprende a partir dali; não há troca de núcleo entre golens. O núcleo âmbar continua visível no corpo (art bible).
- **A receita da Robin** = material do corpo do tier + um **ingrediente de núcleo** raro. Ele pode ser um item novo do mod ou um item vanilla, mas precisa ser **possível de conseguir desde o começo do jogo, e raro**. Os ingredientes sobem de raridade com os tiers; âncora do usuário: o **golem de Irídio** pede barras de irídio **e um Fragmento Prismático**.
- **Os freios:** dinheiro e material, os dias de obra da Robin (uma obra por vez, como no vanilla) e a raridade do ingrediente. Continua sem teto de golens, sem manutenção diária e sem custo crescente.
- **A mente cresce com o tier, sem ser substituída (usuário, 2026-12-01):** ao ser construído de Pedra, o golem ganha a sua mente única, pequena (menos neurônios, menos sensores), que vai aprendendo. Cada melhoria da casinha deixa a mente **mais capaz**: mais **sensores** (features novas, liberadas nas posições reservadas do tier) e mais **neurônios** (camada escondida maior), sem apagar o que ele já aprendeu. É o Pilar 3 no corpo: o tier muda o que a mente consegue aprender. Tecnicamente viável: neurônios novos entram com peso de saída zero, então as decisões não mudam no momento da melhoria e o golem passa a usar a capacidade nova aprendendo (exige a emenda 2 do ADR-0002, que hoje trata mudar a camada escondida como troca de cérebro).
- **O primeiro golem** também é construído pela Robin, com uma receita de Pedra que dá para juntar cedo (interpretação da decisão de 2026-12-01; confirmar).
- **Régua:** os custos e a curva de golens por estação são calibrados contra aspersores e cabanas de Junimo (Pilar 4), no GDD de economia de construção.
- **Em aberto:** os valores (preço, material, dias de obra e ingrediente de cada tier). **Resolvido (2026-12-01):** o golem recém-construído começa **em branco** e só faz uma atividade depois de ver o mestre fazê-la.

---

## Player Motivation Profile

### Primary Psychological Needs Served

| Need | How This Game Satisfies It | Strength |
| ---- | ---- | ---- |
| **Autonomy** | Você escolhe o que ensinar, a quem, onde e como; seu estilo vira o comportamento do golem | Core |
| **Competence** | Ver o aprendiz melhorar é a prova de que você ensinou bem; levar um golem à maestria | Core |
| **Relatedness** | Cada golem tem as manias que pegou de você — vínculo de mestre e aprendiz | Supporting |

### Player Type Appeal (Bartle Taxonomy)

- [x] **Achievers** — How: tiers de pedra a irídio, fazenda inteira automatizada por golens que você formou
- [x] **Explorers** — How: descobrir como a mente do golem funciona e que comportamentos emergem
- [ ] **Socializers** — How: secundário via co-op e compartilhamento de cérebros
- [ ] **Killers/Competitors** — How: não atendido (sem combate, sem competição)

Perfil Quantic Foundry: primário **Creators/Otimizadores** (automação e builds); secundário **Explorers**. **Não é para** quem quer automação instantânea sem esforço (o mod Automate já atende).

### Flow State Design

- **Onboarding curve**: o primeiro golem de pedra nasce em branco: só segue, observa e descansa; nos primeiros 10 minutos você o chama para seguir, rega uma fileira, e ele passa a tentar ao lado (o Spike 3 mostrou 94% a 99% do seu estilo com 1 dia de demonstração, do zero), até você liberá-lo numa área pequena — um ciclo completo que funciona.
- **Difficulty scaling**: tarefas novas exigem tiers novos e demonstrações mais ricas (transportar exige entender origem e destino; pescar exige paciência e local).
- **Feedback clarity**: postura (curvado → ereto), hesitação ("?"), núcleo (apagado → piscando → firme), e taxa de acerto observável.
- **Recovery from failure**: um golem que aprendeu errado é corrigido re-demonstrando ou editando a área; o cérebro pode ser apagado e retreinado. Errar é educativo, nunca destrutivo (travas duras).

---

## Core Loop

### Moment-to-Moment (30 seconds)
Você trabalha (rega, colhe) com o golem te seguindo. Ele observa e começa a tentar ao seu lado: hesita, erra um tile, acerta o próximo. A satisfação é ver *o seu gesto* devolvido por outro ser.

### Short-Term (5-15 minutes)
Você libera o golem; ele mostra a área que entendeu e você confirma ou ajusta. Ele pratica e melhora a cada tentativa. Quando trava num caso novo (obstáculo, canto do canteiro), você o chama de volta ao Modo Seguir e demonstra ali. É aqui que mora o "só mais uma correção".

### Session-Level (30-120 minutes)
Um dia de Stardew: de manhã você ensina e distribui papéis; enquanto vai às minas (com um golem minerando e carregando ao seu lado) ou à cidade, os outros trabalham. No fim do dia os golens treinam com o que viveram (treino em `DayEnding`) e você vê o que melhoraram. Ponto de parada natural: dormir. Motivo para voltar: ver o que eles aprenderam durante a noite.

### Long-Term Progression
De pedra a irídio, cada tier abre novos sentidos, memória e tarefas: regar → colher → plantar → transportar → árvores → pesca; mais golens ativos; expedições simuladas às minas. O objetivo de longo prazo é uma fazenda inteira tocada por golens que você formou, e na visão completa copiar cérebros bem treinados para golens novos.

### Retention Hooks
- **Curiosity**: o que o golem vai fazer com o que aprendeu ontem? Que tarefa o próximo tier libera?
- **Investment**: cérebros treinados por horas, com manias próprias, que você não quer perder.
- **Social**: co-op com golens de cada jogador; compartilhar cérebros e comportamentos curiosos.
- **Mastery**: levar cada golem à maestria visível; ensinar tarefas cada vez mais complexas.

---

## Game Pillars

Pilares travados após o gate CD-PILLARS (CONCERNS → revisões aplicadas) e a decisão do Modo Seguir.

### Pillar 1: Ensinado por Mim (começa em mim, cresce sozinho)
Toda habilidade de um golem nasce de algo que você mostrou a ele. **O golem nasce em branco e só faz uma atividade depois de ver você fazê-la.** **Você mostra onde e como deixando-o te seguir; ele deduz o próprio papel.** Ele pode aperfeiçoar o que aprendeu, mas nunca recebe um comportamento pronto. **Andar e seguir também são aprendidos** (revisão do usuário, 2026-12-01): ele reconhece se você quer que ele siga, lê a sua direção e escolhe cada passo do caminho. Só o andar vem com um **treino mínimo de fábrica**, o suficiente para os "primeiros passos": o golem recém-construído anda desajeitado na sua direção, como uma criança, e melhora vendo você andar. As atividades continuam em branco. Só **usar a ferramenta** continua sendo uma ferramenta honesta; as **decisões** (por onde andar, qual tile, ordem, prioridade, quando parar, onde guardar) são aprendidas.

**Revisão de 2026-12-05 (usuário: "meus golens estão se desenvolvendo, aprenderam o básico, agora estão aprendendo sozinhos"; CD-PILLAR-REVISION: CONCERNS, correções aplicadas em 2026-12-05):** o pilar descreve uma **jornada**. No começo, o golem só sabe o que você mostrou. Conforme sobe de tier, ele cresce sozinho a partir dessa base, e o seu papel muda de **professor** (Pedra, Cobre) para **mentor** (Ferro) e **parceiro** (Ouro, Irídio). "Crescer sozinho" só vale por quatro caminhos honestos:
1. **Prática:** melhora pelo resultado do que faz (o "aperfeiçoar" acima).
2. **Observação do Vale:** a partir do Cobre, aprende sobre o **mundo** (lojas, preços, onde fica cada coisa), nunca tarefas prontas.
3. **Combinação:** propõe projetos feitos só de atividades que **ele mesmo já aprendeu** (um canteiro é arar, plantar e regar), de preferência a partir de um **hábito seu** que ele percebeu. As receitas de projeto são moldes declarados, como a ferramenta: o molde diz as etapas; qual, onde, de que tamanho e quando vêm do que ele aprendeu de você.
4. **Os seus vereditos:** cada ✔ e ✖ com motivo é ensino; ele aprende o seu gosto pelo que você aprova e recusa, sem precisar de nova demonstração.

O que não muda: o golem nasce em branco, o básico vem de você, o que tem risco maior passa pelo seu ✔, e vender continua proibido. **Nenhum caminho cria uma atividade nova: crescer sozinho é ficar melhor e mais esperto com o que veio de você.** Detalhes: `design/quick-specs/golem-proposals-and-mood.md`.

*Design test*: comportamento roteirizado vs. aprendido → aprendido vence, desde que alcance competência útil após treino razoável. *Segundo teste (2026-12-05)*: iniciativa do golem vs. controle do jogador → o golem pode **planejar** tanto quanto o tier permitir, mas só **age** no que a escala de risco reserva ao seu ✔ (árvores dentro da fazenda, obras, plantas não maduras) ou no que gasta dinheiro, depois do seu ✔.

*Por quê / alternativa rejeitada*: a leitura estrita (aprender até a andar) tinha sido rejeitada como armadilha de escopo (CD-PILLARS, TD-FEASIBILITY). **Em 2026-12-01 o usuário escolheu o andar 100% aprendido**, para a sensação de um ser andando de verdade, e não de um algoritmo escolhendo caminho. O risco de escopo continua real: um Spike de locomoção aprendida (Spike 4) precisa provar a viabilidade antes do GDD de locomoção, e o pilar deve passar de novo pelo diretor criativo.

### Pillar 2: Mentes Visíveis
Você vê o golem pensar: hesitar, errar, corrigir e, um dia, trabalhar com confiança. **Golens podem te surpreender** — as manias que pegam de você dão personalidade a cada um. O aprendizado aparece no comportamento, não em números.

*Design test*: otimização invisível vs. mudança perceptível → perceptível vence.

### Pillar 3: Tiers que Importam
Cada material muda o que a mente do golem *consegue aprender* (sentidos, memória, tipos de tarefa), nunca apenas a velocidade. O tier abre a porta; você ainda precisa ensinar.

*Design test*: bônus numérico vs. nova capacidade → nova capacidade vence. Se não houver cinco capacidades realmente distintas, fundir tiers (quatro fortes > cinco fracos).

### Pillar 4: Pertence ao Vale
Golens usam recursos, arte, ritmo e economia do Stardew. Na ficção é **magia de golem, não tecnologia** (nada de "rede neural" no texto do jogador). Um golem nunca torna uma tarefa obsoleta antes do equivalente vanilla (aspersores, cabanas de Junimo) estar disponível.

*Design test*: recurso poderoso vs. sensação vanilla → sensação vanilla vence.

### Anti-Pillars (What This Game Is NOT)

- **NOT comportamento roteirizado disfarçado de aprendizado**: quebraria *Ensinado por Mim* e *Mentes Visíveis*. Primitivas motoras honestas são permitidas.
- **NOT automação total da fazenda no começo**: quebraria *Tiers que Importam* e *Pertence ao Vale*.
- **NOT exigir Python, GPU ou bibliotecas externas de ML**: o mod deve instalar como qualquer mod SMAPI (*Pertence ao Vale*); também limita o tamanho do cérebro, o que é útil.
- **NOT golens de combate**: desviaria o foco para outro jogo. Nas minas, o golem minera e carrega.
- **NOT vender, nunca** (decisão do usuário, 2026-12-01; substitui "NOT vender o que não foi ensinado"): o golem **nunca** vende nada, nem por permissão. Ele nunca põe itens na caixa de envio nem em qualquer destino que gere dinheiro. O que ele colhe vai para um **baú**, e quem decide o que vender é sempre o jogador. *Por quê (usuário):* "ele pode acabar vendendo algo que ele aprendeu que era vendível, mas naquela ocasião o jogador precisava e queria." Uma permissão ensinada não resolve isso, porque o que o jogador quer guardar muda de um dia para o outro. *Origem: playtest do protótipo, 2026-11-27 (o cérebro vendia antes de ser ensinado), e a decisão de 2026-12-01 de tirar a venda de vez.*
- **NOT um jogo de programação**: sem editor de nós, behavior trees ou scripts visuais. Você ensina com as mãos — é a tentação mais provável no meio da produção, porque é mais fácil de construir, e apagaria o Pilar 1.

---

## Visual Identity Anchor

**Direção: O Corpo Pensa + Matéria é Mente** (gate AD-CONCEPT-VISUAL, escolhida pelo usuário; recomendação do art-director).

**Regra visual em uma linha:** *"O aprendizado se vê na postura, nunca na interface — e o material decide a silhueta, enquanto o núcleo revela a mente."*

**Princípios de apoio:**
1. **Postura conta a competência.** Novato: curvado, assimétrico, braço parado no meio do gesto, cabeça inclinada; mestre: ereto, equilibrado, poses limpas. *Teste: mostrar aprendizado com um número na UI ou com uma mudança de postura/ritmo? Postura/ritmo vence.*
2. **Material legível de longe.** Pedra (musgo, rachaduras), cobre (rebites, pátina), ferro (blocado, segmentado), ouro (liso, ornamentado), irídio (cristalino, facetado). *Teste: o tier é reconhecível do outro lado da fazenda sem tooltip? Se não, a silhueta falhou.*
3. **Amigável, nunca monstro.** Golens do jogador se distinguem dos Stone/Wilderness Golems hostis vanilla (cabeça mais redonda, núcleo visível). *Teste: um jogador novo confundiria com um inimigo? Se sim, refazer.*

**Filosofia de cor:** cores dos materiais tiradas dos sprites de barras vanilla (laranja cobre, cinza-azulado ferro, amarelo ouro, roxo irídio); a única cor com significado próprio é o **núcleo**, igual em todos os tiers, indicando domínio da tarefa (apagado → piscando → firme). Brilhos via fontes de luz e frames extras vanilla, sem shaders. Um único brilho de melhora usa o sparkle de amizade / level-up vanilla.

**Restrições fixas:** sprites 16x32 (irídio até 32x32 se legível); ~4 frames por ação; 3 direções (lado espelhado); emotes vanilla ("?", "...", "!") antes de frames novos; esqueleto de pose compartilhado + recolor/overlay por tier. O rastro âmbar de *Ecos do Mestre* pode voltar depois como detalhe do Modo Seguir, nunca como identidade.

---

## Inspiration and References

| Reference | What We Take From It | What We Do Differently | Why It Matters |
| ---- | ---- | ---- | ---- |
| Satisfactory | O prazer de ver automação funcionando, legível de relance | Os trabalhadores aprendem com você em vez de serem montados como máquinas | Valida o "ver as coisas funcionando" do criador |
| Diablo IV | Paixão por builds e escolhas de progressão | Builds vivem nos tiers e no que você ensina, não em itens; nada do tom sombrio | Motiva *Tiers que Importam* |
| Skyrim | Liberdade; autômatos Dwemer como inspiração de silhueta (ferro/ouro) | Filtrados pelo estilo arredondado e quente de Stardew | Referência de forma, não de arte |
| Cabanas de Junimo (Stardew) | Automação sancionada dentro do Vale, com raio e balanceamento conhecidos | Junimos não aprendem nem mostram uma mente | Régua de balanceamento do Pilar 4 |
| Mod Automate | Automação de máquinas por conexão | Automate é instantâneo e invisível; Golemancy é ensinado e visível | Define quem *não* é o público |

**Non-game inspirations**: a relação mestre-aprendiz de ofícios; ver uma criança aprender a andar (o tom "comédia gentil que vira orgulho silencioso" da direção visual).

---

## Target Player Profile

| Attribute | Detail |
| ---- | ---- |
| **Age range** | Não pesquisado (público geral de mods de Stardew) |
| **Gaming experience** | Mid-core; já conhece Stardew e mods SMAPI |
| **Time availability** | Sessões normais de Stardew (um a vários dias de jogo) |
| **Platform preference** | PC |
| **Current games they play** | Stardew Valley, Satisfactory, jogos de automação e builds |
| **What they're looking for** | Automação que parece viva e pessoal, não só eficiente |
| **What would turn them away** | Golens erráticos que parecem quebrados; quebrar a economia/clima vanilla; instalação complicada |

---

## Technical Considerations

| Consideration | Assessment |
| ---- | ---- |
| **Recommended Engine** | Não se aplica — Stardew Valley 1.6 + SMAPI 4.x, C# .NET 6, fixado pelo projeto (`/setup-engine` não se aplica) |
| **Key Technical Challenges** | Captura das demonstrações (não há evento "tile regado"; diff de estado ou Harmony justificado); entidade golem em multiplayer; inferência de área/papel; qualidade do aprendizado com poucas demonstrações |
| **Art Style** | Pixel art vanilla (16x16 tiles, 4x), sprites 16x32 |
| **Art Pipeline Complexity** | Medium — 2D custom; ~70–90 frames só para o golem de pedra; esqueleto compartilhado + recolor por tier. **Ferramenta: PixelLab** para gerar os sprites e animações dos golens (decisão do usuário, 2026-11-27); `/art-bible` e `/asset-spec` devem produzir prompts e referências para ele, e a revisão de legibilidade a 16x32 vanilla continua obrigatória |
| **Audio Needs** | Minimal — sons-assinatura de confusão/confiança, reuso de SFX vanilla |
| **Networking** | Host autoritativo; sincronização por `Helper.Multiplayer.SendMessage` (snapshots leves + interpolação) |
| **Content Volume** | 5 tiers, ~7 tipos de tarefa, expedições simuladas às minas |
| **Procedural Systems** | Nenhum gerado; comportamento emergente vem do aprendizado |

**Arquitetura recomendada pelo TD-FEASIBILITY (condições do CONCERNS):**
1. Rede de decisão que dá nota a ações candidatas discretas com features feitas à mão (MLP 1 camada oculta 16–32 ou linear + softmax). Nada de grade bruta nem controle motor aprendido.
2. Travas duras como máscara no gerador de candidatos, com teste unitário.
3. Clonagem de comportamento + REINFORCE/bandit com recompensa densa; treino em `DayEnding` com orçamento de tempo; decisão por evento, não por tick (alvo < 1 ms/frame com 8 golens).
4. Biblioteca de rede em C# puro em assembly isolado e testável; harness offline em C# para testar a rede (não há cérebro inicial no jogo: o golem nasce em branco).
5. Golem como entidade do mod, autoritativa no host, desenhada via `RenderedWorld`, sincronizada por mensagens — sem subclasse de NPC no save.
6. Pesos via `WriteSaveData`/`modData` como primitivos/base64 com `schemaVersion` e hash do layout de features; arquitetura da rede fixa entre tiers (tiers liberam grupos de features).
7. Demarcação manual mínima construída primeiro; área aprendida como proposta editável.
8. Mina como expedição abstrata.

---

## Risks and Open Questions

### Design Risks
- A fase de novato frustrar em vez de encantar — mitigação: o golem só faz o que já viu você fazer (nunca faz nada aleatório no mundo) e aprende o estilo com 1 dia de demonstração (Spike 3).
- Área/papel deduzidos de forma errada parecer bug — mitigação: proposta editável com confirmação visual.
- Tiers sem cinco capacidades realmente distintas — mitigação: fundir tiers se preciso.
- Golens parecerem "aspersores espertos" sem personalidade — mitigação: manias aprendidas visíveis (Pilar 2).

### Technical Risks
- **ALTO** — Captura confiável das demonstrações (sem evento nativo; Harmony precisa de ADR).
- **ALTO** — Entidade golem em multiplayer/split-screen.
- **ALTO** — Inferência de área e papel seguindo o jogador.
- **MÉDIO** — Aprender política útil com poucas demonstrações (ALTO sem a arquitetura de candidatos).
- **BAIXO** — Desempenho e persistência de pesos, seguindo a arquitetura acima.
- Feasibility: **CONCERNS** (TD-FEASIBILITY) — viável com as condições de arquitetura; vira HIGH RISK se exigir rede sobre grade bruta, controle motor aprendido, RL de recompensa esparsa ou subclasse de NPC sincronizada pelo netcode vanilla.

### Market Risks
- Mod gratuito; risco comercial não se aplica. Tamanho e interesse do público: não pesquisado.

### Scope Risks
- Primeiro mod de um desenvolvedor solo com rigor `full` (overhead estimado em 20–30% pelo produtor).
- Volume de animação (~600 frames na visão completa) — esqueleto compartilhado e recolor são obrigatórios.
- O corte mais provável cai *dentro* do MVP (golem segue, mas a imitação não convence) — rede de segurança: aprendizado rápido do zero (Spike 3) + demarcação de zona.
- Scope: **OPTIMISTIC** (PR-SCOPE). Decisão do usuário: sem prazo fixo (hobby); estimativas rebaseadas registradas como referência, não compromisso.

### Open Questions
- Diff de estado ou Harmony para capturar demonstrações? → **Spike 1** (captura de rega) + ADR.
- O golem como entidade do mod sincroniza bem em co-op e split-screen? → **Spike 2**.
- A rede de candidatos aprende a regar com ~20 demonstrações? → **Spike 3** (harness fora do jogo; critério: rega os tiles certos acima de um limiar definido no GDD do cérebro).
- Quais são as cinco capacidades distintas por tier? → `/design-system` do sistema de tiers.
- Como balancear golens contra aspersores e Junimos em cada fase? → GDD de economia/progressão.
- Quanto custa construir e melhorar cada golem na Robin (dinheiro, material, dias, ingrediente raro por tier)? → GDD de economia de construção.
- Valores de corpo-ferramenta por tier (água, golpes, velocidades) → GDD de tiers, a partir dos números das ferramentas vanilla consultados na wiki ou no código.
- Lições do protótipo (2026-11-27): o cérebro pré-treinado aprende "extremamente rápido" (resolvido em 2026-12-01: o golem nasce em branco); ele precisa conhecer o caso "nada a fazer → esperar"; vender era permissão ensinada por item (substituído em 2026-12-01: o golem nunca vende); às vezes ainda rega tile já regado.

---

## MVP Definition

**Core hypothesis**: Ver um golem aprender seguindo o jogador dá a sensação de "mágica", e ele chega a uma competência útil (regar e colher) em tempo razoável.

**Required for MVP**:
1. Golem de pedra (entidade do mod, host autoritativo) com Modo Seguir. **O jogador começa com um golem** (decisão de 2026-12-04): ele mora numa casinha de pedra posta, por padrão, colada à casa principal da fazenda (ao lado da casa do jogador), o que funciona também em mods que mudam o mapa da fazenda; a Robin muda a casinha de lugar depois. Construir mais golens pela Robin continua no Vertical Slice.
1a. Interação pelo diálogo com o golem: falar com ele abre as opções (Seguir, Trabalhar, editar a área, dar um nome). O golem tem um nome escolhido pelo jogador, que dá identidade e carinho.
1b. Corpo-ferramenta mínimo: reserva de água limitada e reabastecimento numa fonte de água como decisão aprendida.
2. Captura de demonstrações de regar e colher na fazenda.
3. Cérebro de decisão em C# puro; o golem nasce em branco e aprende por imitação (+ prática onde fizer sentido).
4. Área proposta pela demonstração, confirmada/editável. **Atualização 2026-12-04:** a área passa a ser opcional por golem: no modo Livre (padrão), o limite é o carimbo "Não mexa" (no MVP, em baús) e a trava de risco antes da rede; no modo Na área, a demarcação continua como rede de segurança (`design/quick-specs/action-risk-and-stamp.md`).
5. Aprendizado visível: postura (pelo menos novato/hábil ou hesitação via ritmo/emote), núcleo, emotes.
6. Pesos salvos no save com versão de schema; i18n desde o início (`Helper.Translation`).

**Explicitly NOT in MVP** (defer to later):
- Tiers de cobre a irídio (o MVP só tem o golem de pedra); plantar, transportar, árvores, pesca.
- Construir golens extras pela Robin.
- Golem nas minas e expedições simuladas.
- Copiar cérebros, manias/personalidade elaboradas.
- Teste profundo de co-op (a arquitetura já nasce pronta para ele).
- Propostas com permissão, passeios pelo Vale, ânimo e gostos (sistemas 46 a 48, `design/quick-specs/golem-proposals-and-mood.md`).

**Questão aberta (MVP):** como posicionar a casinha em mods que mudam a fazenda. Padrão atual do protótipo: ao lado da casa principal, com meio tile de folga, procurando um espaço livre de 3×3 tiles (mais a fileira da frente) em volta dela; se não houver, o golem passa o dia sem casinha e o mod tenta de novo na manhã seguinte.

### Scope Tiers (if budget/time shrinks)

| Tier | Content | Features | Timeline |
| ---- | ---- | ---- | ---- |
| **Spikes** | Nenhum conteúdo jogável | Captura de demonstração, golem sincronizado, rede aprendendo a regar fora do jogo | ~2–3 semanas |
| **MVP (0.x no Nexus)** | Golem de pedra, fazenda | Modo Seguir e andar aprendidos, regar + colher, cérebro em branco, imitação + prática, área editável, save | ~3–4 meses (estimativa, sem prazo fixo) |
| **Vertical Slice** | Pedra + cobre | + transportar, primeira capacidade nova de tier, co-op testado | ~5–6 meses acumulados |
| **1.0 (Alpha → lançamento)** | 5 tiers | + plantar, árvores, pesca, golem nas minas, expedições simuladas, limite de golens ativos, multiplayer completo | ~8–12 meses acumulados |
| **Full Vision** | Conteúdo completo e polido | + copiar cérebros, manias/personalidade, rastro âmbar no Modo Seguir | ~12–18 meses acumulados |

**Se o tempo acabar:** lançar o MVP + tiers de cobre/ferro + transporte.

---

## Decision Log (modo autônomo)

- **Escopo de atividades (usuário, 2026-11-27):** o golem faz praticamente tudo o que o jogador faz, exceto combate e venda (2026-12-01) — regar, colher, guardar no baú, limpar ervas e galhos, arar, plantar, forragear, transportar, quebrar pedras e obstáculos, árvores, cuidar de animais, máquinas, pescar, minerar seguindo o jogador e expedições. Lista e proposta de tiers em `design/quick-specs/golem-activities-and-tiers.md`.
- **Creative Brief** registrado sem confirmação explícita (modo `autonomous`).
- **Pilares** travados pelo usuário com as revisões do CD-PILLARS; regra do Modo Seguir incluída no Pilar 1 por decisão do usuário.
- **Pergunta de engine (Fase 6)** pulada: o projeto é um mod de Stardew com stack fixa no CLAUDE.md.
- **Ajustes do PR-SCOPE**: o usuário disse que estourar prazo não é problema (hobby, não comercial). Aplicados os ajustes estruturais que não dependem de prazo — spikes antes do GDD do cérebro, host autoritativo e i18n no MVP, demarcação mínima cedo, publicação 0.x — e os prazos rebaseados registrados como estimativa, não compromisso. Rigor mantido em `full` (o produtor sugeriu avaliar `standard`; mudar com `/project-settings`).
- **Área de trabalho**: proposta editável (usuário), revertendo a ideia inicial de "demonstração primeiro, demarcação só se falhar".
- **Minas**: golem minera e carrega, sem combate (usuário).
- **Cérebro em branco e andar aprendido (usuário, 2026-12-01):** o golem nasce em branco e só faz uma atividade depois de ver o mestre fazê-la (sem cérebro inicial no jogo); andar e seguir passam a ser aprendidos (revisão do Pilar 1, pendente de Spike 4 e de nova passada do diretor criativo); a personalidade nasce dos incentivos do lazer (`design/ideas-backlog.md`).
- **Construção pela Robin (usuário, 2026-12-01):** os golens são construídos e melhorados pela Robin, cada um com a sua casinha (nível da casinha = tier); o núcleo deixa de ser peça e vira ingrediente raro da receita (Irídio pede Fragmento Prismático). Substitui a regra dos núcleos raros de 2026-11-27. Ideias de lazer e personalidade em `design/ideas-backlog.md`.

---

## Next Steps

- [ ] `/art-bible` — identidade visual a partir da âncora acima (obrigatório antes do gate de Technical Setup no rigor `full`)
- [ ] `/design-review design/gdd/game-concept.md` — checar a completude do conceito
- [ ] Spikes técnicos 1–3 (via `/prototype` ou stories de spike) antes do GDD do cérebro
- [ ] `/map-systems` — sistemas, dependências e prioridades no systems index
- [ ] `/design-system` — um GDD por sistema (Modo Seguir, cérebro, área/papel, tiers, cada tarefa, persistência, multiplayer)
- [ ] `/create-architecture` → `/architecture-decision` (entidade golem, arquitetura do cérebro e contrato de features, captura de demonstrações com justificativa de Harmony, formato de persistência) → `/architecture-review`
- [ ] `/vertical-slice` e `/playtest-report` no Pre-Production
- [ ] `/gate-check` em cada transição de estágio
