# Ideias do usuário (backlog de design)

Ideias anotadas para entrar nos GDDs certos quando forem escritos. Não são decisões fechadas.

## 1. Vida ociosa (2026-11-28)

Quando acabam o trabalho principal, os golens brincam pela fazenda, "conversam" entre si, limpam entulho, pegam itens do chão e pescam (opcional), só com ações que não causem dano.
- Decidido: o **enfeite** sem efeito no mundo (vagar, sentar, conversar por emote) fica no sistema 22 (`golem-feedback.md`, nota C6). As **tarefas com efeito** viram hobbies opcionais ensinados, no Vertical Slice. O contrato só marca `wait` com `NoWork`.

## 2. Painel de atividades de lazer permitidas (2026-11-30)

- Um painel com a **lista de atividades de lazer**, e para cada uma **duas checkboxes**: "dentro da fazenda" e "fora da fazenda".
- O jogador decide. Se ele marcar, por exemplo, "cortar árvore dentro da fazenda", é vontade dele, e o golem pode.
- Destino provável: menu do golem (25) ou uma tela própria; afeta a máscara do contrato (atividade de lazer não marcada = trava dura).

## 3. Entulho: o que é e o que não é (2026-11-30)

- **Entulho** = folhas, galhos e similares dentro da fazenda, que atrapalham andar.
- **Grama NÃO é entulho:** o jogador colhe com a foice para virar feno no silo. Golens nunca mexem na grama.
- Destino: quick-spec de Debris Clearing (A4) e a lista de alvos da limpeza.

## 4. Organizar baús como atividade de lazer (2026-11-30)

- Os golens organizam os baús agrupando itens parecidos, pelo critério que **eles** decidirem.
- Isso deve gerar **discussão entre golens**, como jogadores discutiriam ("por que você deixou a madeira junto da pedra?").
- **Cuidado com o mod Automate** (baús ligados a máquinas): o golem precisa **perceber se um baú está conectado** a alguma coisa e não mexer nele, e **aprender onde o jogador guarda itens com intenção** (lugar certo) versus onde joga de qualquer jeito só para os golens organizarem.
- Destino: quick-spec de Transport & Hauling (A8) ou uma atividade nova; precisa de pesquisa sobre como detectar baús do Automate.
- **Novatos guardam errado, veteranos organizam e dão bronca (usuário, 2026-12-01):** no MVP, com a bolsa cheia, o golem guarda num baú qualquer por conta própria (decisão Q4 da revisão de 2026-12-01). Depois, quando os mais inteligentes aprendem qual baú é o certo, convivem com novatos que ainda guardam em qualquer lugar: o veterano **tira o item do baú errado, põe no certo e dá bronca** no novato (emote, cara feia). "Isso seria muito top de ver."
- **Proposta para manter o Pilar 1:** a bronca é uma **demonstração entre golens**. O novato que vê o veterano corrigir aprende com isso, como aprende vendo o jogador. Assim não é um comportamento roteirizado: o veterano só corrige o que ele mesmo aprendeu, e o novato só aprende o que viu. A pergunta aberta é se um golem pode ser professor de outro golem (Observação e Sessão de Demonstração, sistemas 11 e 12) e se isso pesa menos que o ensino do jogador.
- Destino: o mesmo quick-spec de A8 e o feedback dos golens (sistema 22, o emote da bronca); a parte "golem ensina golem" toca o `follow-and-capture.md`.

## 5. Personalidade por golem (2026-11-30)

- Cada golem tem uma **personalidade**, nascida com o núcleo embutido, (ex.: pescador, lenhador, explorador) que influencia as escolhas de lazer e talvez as de trabalho.
- Ele **gosta mais** de certas atividades no lazer, e pode chegar ao ponto de **deixar de fazer outras** porque gostou.
- Destino: sistema 28 (construção) e o sistema 41 (manias e "posse do cérebro"); no contrato, viraria um viés nas notas ou features de preferência.
- **Como a personalidade nasce (usuário, 2026-12-01):** pelos **incentivos do lazer**. Quando uma atividade nova é liberada (ex.: pesca), o golem **experimenta** no tempo de lazer e "vê se gosta" pelo incentivo que recebe; depois de alguns dias, faz mais o que gostou. A personalidade emerge disso, e não de um rótulo dado na construção.
- Leitura técnica (proposta): uma escolha de lazer do tipo "bandit" por golem, com um gosto inato pequeno e diferente em cada um (o que faz dois golens divergirem), exploração garantida de cada atividade recém-liberada e um teto para o lazer nunca tomar o lugar do trabalho ensinado.

## 6. Construção pela Robin e casinha do golem (2026-12-01) — incorporada

- A Robin constrói cada golem com a sua casinha; melhorar a casinha melhora o golem (nível da casinha = tier). O núcleo deixa de ser peça e vira **ingrediente raro** da receita, obtível desde o começo; Irídio pede barras de irídio + Fragmento Prismático.
- **Incorporado** em `design/gdd/game-concept.md` (seção "Construção pela Robin"), no índice (sistemas 28 e 29) e no quick-spec de tiers.

## 7. A mente cresce com o tier (2026-12-01) — incorporada no conceito

- O golem de Pedra nasce com uma mente pequena e única; cada melhoria acrescenta **sensores** (features) e **neurônios** (camada escondida), sem apagar o aprendido.
- Pendências: **emenda 2 do ADR-0002** (crescer a camada escondida preservando as notas: neurônios novos com peso de saída zero); o `brain-decision-contract.md` (D5) cita 16 neurônios fixos, que passam a ser por tier (ajustar depois da re-revisão).

## Pontos de atenção para quando virar design

- **Pilar 1 (Ensinado por Mim):** gosto de nascença não pode passar por cima do que o jogador ensinou; precisa ser viés, não comportamento pronto.
- **Pilar 3 (Tiers):** atividades de lazer com efeito no mundo devem respeitar o tier (pescar é Ouro, cortar árvore é Ferro), mesmo marcadas no painel.
- **"Deixar de fazer outras":** precisa de limite, para o golem não parar de cumprir o trabalho que o jogador ensinou e liberou.
- **Discussão entre golens:** sem texto de "rede neural"; usar emotes vanilla e falas curtas em i18n (Pilar 4).

## 7. Golens nas minas: exploração em segundo plano (2026-12-01)

- **O problema (usuário):** com mais de um jogador na mina, ela só reseta quando todos saem; golens explorando dentro dela atrapalhariam o reset. E como os golens não lutam, ficariam presos nos andares em que é preciso matar todos os inimigos para descer. (A regra exata de quando um andar é descarregado ou resetado precisa ser conferida no código do jogo antes do design, regra "não chutar API".)
- **A ideia (usuário):** o golem "explora" uma **mina gerada em segundo plano, adaptada a ele**, e só o **andar atual** fica anotado. Se um jogador entra no mesmo andar, aí o andar é gerado de fato, com as regras normais do jogo, e o jogador vê o golem lá. Enquanto ninguém está no andar dele, ele explora essa mina simulada, e o jogador faz outras coisas. Para golens de **Ferro para cima**.
- **Leitura técnica (proposta):**
  - Encaixa na arquitetura que já existe: o contrato de decisão roda sobre o `IWorldView`, que já tem uma implementação de **mundo simulado** (o harness, sistema 19). A mina em segundo plano pode ser mais um `IWorldView` simulado, então o golem decide com a mesma rede, e o que ele aprende lá vale na mina real (Pilar 1).
  - O golem em segundo plano não ocupa um local real do jogo, então não segura o reset e não fica preso num andar infestado (a mina simulada simplesmente não tem esses andares, ou ele pula).
  - **Materializar:** quando um jogador entra no andar do golem, o andar real é gerado normalmente e o golem aparece na entrada (a escada), e o que ele quebrou no simulado é descartado. Regra simples e sem dessincronia.
- **Perguntas abertas:**
  - **Tier:** o quick-spec põe A14 "minerar seguindo você" no Ferro e A15 "expedições à mina" (sozinho) no Irídio. Uma opção que respeita o Pilar 3: no Ferro, ele desce em segundo plano só até uma profundidade pequena; cada tier acima vai mais fundo (profundidade como capacidade nova).
  - ~~**Até onde:** ele pode passar do andar mais fundo que o jogador já alcançou?~~ **Decidido abaixo: pode.**
  - **Como ele percebe a necessidade (proposta):** pelo que entra e sai dos baús e pelas receitas que o mestre usa (ex.: o estoque de barras de ouro cai, ou o mestre crafta/melhora algo que pede ouro). Para ficar no Pilar 1, isso pode ser **ensinado**: o mestre levar o golem e minerar ouro mostra "ouro importa". Precisa decidir se é sentido calculado ou aprendido.
  - **Spoiler e equilíbrio:** um golem que passa do jogador pode trazer coisas de andares que o jogador ainda não viu (minérios, gemas, itens raros). Decidir se ele traz tudo ou só o que o jogador já conhece.
  - **Economia:** o que ele traz de volta (tabela de minérios derivada das chances do jogo) e quanto, para não virar "dinheiro parado" que compete com o jogador.
  - **No andar real com monstros:** o golem é invulnerável, foge ou só segue o jogador? Ele não luta.
  - **Fim do dia:** ele volta para a casinha à noite, como os outros.
  - **Toque de recolher (usuário, 2026-12-04, visto no protótipo jogável):** definir, junto com a casinha (sistema 28) e o laço de trabalho (sistema 17), um horário em que **todos** os golens voltam para casa e um horário em que saem de manhã sozinhos, sem depender do jogador. No protótipo, sem casinha, o golem começa o dia na frente da porta da casa do jogador.
- **Decisões do usuário (2026-12-01):**
  - **Progressão própria por golem:** cada golem tem a sua profundidade na mina, independente do jogador e dos outros golens.
  - **Pode ir mais fundo que o jogador.**
  - **Só andares que ele já alcançou, com as regras do elevador, igual ao jogador:** ele **nunca** começa num andar que ainda não alcançou. Como o jogador, ele começa a exploração num **andar de elevador** (de 5 em 5) que ele mesmo já alcançou e desce andar por andar a partir dali. Cada golem tem o seu próprio "elevador": os andares de 5 em 5 que **ele** já alcançou, independentes dos do jogador. (Conferir no jogo o intervalo exato do elevador e se a Caverna da Caveira tem algum atalho. Pelo que se sabe, ela não tem elevador e sempre começa do andar 1, então o golem também começaria do 1 lá.)
  - **Na leitura para o contrato:** os candidatos de "onde começar" são os andares de elevador até o recorde do golem. Um andar acima do recorde não é candidato (trava dura da máscara, como o tier).
  - **Escolhe o andar:** entre os andares de elevador que já alcançou, ele decide de onde começar, pela necessidade. Ex.: percebe que estamos precisando de ouro e vai para os andares que dão ouro (as faixas de andar de cada minério precisam ser conferidas na wiki ou no código do jogo).
  - **Caverna da Caveira:** o golem de **Irídio** entra também na Caverna da Caveira, quando ela estiver liberada para o jogador.
  - **Leitura para o contrato:** "qual andar" vira um candidato por andar (ou faixa de andares) até a profundidade dele, e a rede escolhe com features como "quanto falta de cada minério" e a distância. É a mesma forma das outras ações, sem regra roteirizada.
- Destino: quick-spec de A14 e A15 (`golem-activities-and-tiers.md`) e um GDD de expedições quando chegar a vez delas (Vertical Slice ou depois).
