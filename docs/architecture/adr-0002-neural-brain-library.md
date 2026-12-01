# ADR-0002: Neural Brain Library — rede própria em C# puro, isolada do jogo

## Status
Proposed

## Date
2026-11-28

## Last Verified
2026-11-28 (números de custo do Spike 3, rodado em net6.0 nesta máquina; emenda 1 na mesma data); 2026-12-01 (emenda 2, com os números do Spike 4)

## Decision Makers
Usuário (autor do projeto); revisão técnica pelo gate TD-ADR (technical-director; primeira rodada CONCERNS, 4 correções e 6 recomendações incorporadas nesta revisão). Sem especialista de engine (nenhum `engine.name` se aplica a um mod SMAPI).

**Emenda 1 (2026-11-28)**, pedida pelo `/design-review` do `design/gdd/brain-decision-contract.md` (Open Questions 1 e 13): o hash do layout passa a ser calculado só sobre `posição:identificador`, com o estado de cada posição num manifesto à parte; o treino nunca aplica decaimento nem regularização a pesos de entradas reservadas; e `Policy` passa a receber os candidatos num buffer plano, sem alocação por candidato. O ADR continua `Proposed`.

**Emenda 2 (2026-12-01)**, pedida pelas decisões do usuário de 2026-12-01 (`design/gdd/game-concept.md`, Pilar 1 e "A mente cresce com o tier") e pelo `brain-decision-contract.md` (regras 5a, 12 e 13; Open Question 14):
- **não existe mais cérebro inicial de atividades**: a rede de ação nasce em branco, criada no jogo quando a Robin termina o golem;
- cada golem tem **duas redes**, a de ação e a de passo, e só a de passo vem de um treino de fábrica (Spike 4);
- a camada escondida **cresce** a cada tier com `GrowHidden`, preservando as notas e o estado do otimizador, e o tamanho dela não entra no hash.

TD-ADR da emenda 2 (2026-12-01): **CONCERNS**. Os seis pontos técnicos foram conferidos e estão certos. As quatro lacunas apontadas foram corrigidas na mesma data:
1. o relógio do Adam passou a ser por parâmetro (`ParamClockStart`), cobrindo também as posições liberadas e as colunas novas;
2. o custo das redes maiores e da rede de passo entrou em Performance Implications;
3. o `SchemaVersion` passou para 2, com validação em `FromState`;
4. `Clone`, `ResizeInputs` e as atualizações recusadas preservam o relógio.

O ADR continua `Proposed`.

## Summary
O cérebro de cada golem precisa de uma rede pequena que dê nota às ações candidatas, aprenda por imitação (e, quando uma atividade pedir, por prática), rode e seja testada sem o jogo, dê resultado reproduzível e cumpra os requisitos do ADR-0001 (cópia profunda, troca de pesos, treino em unidades limitadas). Decisão: uma biblioteca **própria e mínima em C# puro** (`Golemancy.Brain`, net6.0, só a BCL), com um MLP que pontua cada candidato e softmax entre os candidatos, treino por imitação com Adam em atualizações atômicas ("confere e depois confirma" pesos e otimizador juntos), passo de REINFORCE disponível mas desligado para a rega, e estado salvo (pesos e otimizador) como um objeto simples que a orquestradora de persistência grava; os tipos puros do contrato ficam num segundo assembly sem jogo, `Golemancy.Contract`.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Stardew Valley 1.6.15 + SMAPI 4.5.2 como hospedeiro; a biblioteca em si é net6.0 pura e não referencia nenhum dos dois |
| **Domain** | Core |
| **Layer** | Foundation |
| **Knowledge Risk** | LOW para a biblioteca (só a BCL do .NET 6: `Math`, `MathF`, `Random`, `Span<T>`); MEDIUM para a forma como o mod a carrega (ver Verification Required) |
| **References Consulted** | `prototypes/golemancy-brain-spike-2026-11-28/` (código, `SPIKE-NOTE.md`, `results.txt`), `design/gdd/systems-index.md`, `docs/architecture/adr-0001-mod-foundation.md`, `docs/registry/architecture.yaml`. `docs/engine-reference/` não cobre SMAPI: **NOT SOURCEABLE** — o carregamento de DLLs referenciadas pelo mod (ver Verification Required) |
| **Post-Cutoff APIs Used** | None na biblioteca. No mod: carregamento das DLLs `Golemancy.Brain` e `Golemancy.Contract` pelo SMAPI e pelo `Pathoschild.Stardew.ModBuildConfig` 4.4.0 |
| **Verification Required** | (1) o `ModBuildConfig` copia as DLLs referenciadas para a pasta do mod e o SMAPI as carrega sem configuração extra; (2) o JSON do SMAPI (`WriteSaveData`) grava e lê `float[]` sem perda (teste de ida e volta bit a bit dentro do jogo); (3) a meta de custo só da biblioteca (0,2 ms por decisão com 50 candidatos) ainda não foi medida isoladamente: os 108 µs do Spike 3 incluem o extrator e a máscara |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-0001 (Mod Foundation): os requisitos de cópia profunda, troca de pesos e treino em unidades limitadas, a regra de que o estado vai ao save só pela orquestradora, e a divisão em assemblies sem jogo (Estrutura, item 1, ajustada nesta revisão para nomear `Golemancy.Brain` e `Golemancy.Contract`). A biblioteca não referencia código do ADR-0001 |
| **Enables** | `brain-decision-contract.md` (sistemas 3, 4, 13, 14, 15 e 16, donos do `Golemancy.Contract`); `learning-pipeline.md` (18); `golem-entity.md` (6: o `ISaveParticipant` que grava o `BrainState` e a política de migração); o harness de teste e do andar de fábrica (19); `locomotion.md` (7: a rede de passo); `design/quick-specs/brain-inspector.md` (26) |
| **Blocks** | Qualquer história que implemente o cérebro, o treino, o crescimento por tier ou o andar de fábrica |
| **Ordering Note** | Pode ser implementada e testada antes do mod existir, porque não depende do jogo |

## Context

### Problem Statement
O conceito do jogo é um golem que aprende com o jogador e parece pensar. O índice de sistemas separa a matemática da rede (sistema 2) de tudo que sabe do jogo: o contrato de decisão gera candidatos legais e features (sistemas 3, 4, 13, 14, 15) e o tempo de execução (16) pede notas à rede. O Spike 3 mostrou que um MLP minúsculo (29 entradas, 16 escondidos, 497 parâmetros) aprende o estilo de rega com 2 a 3 dias de demonstração, custa cerca de 0,1 ms por decisão (com extrator e máscara) e 250 ms por noite com 1 golem. Falta decidir **como** essa rede existe no projeto: biblioteca própria ou pronta, onde ela fica em relação aos tipos do contrato, forma da API, como treina sem corromper pesos nem o otimizador, como é salva e como sobrevive a uma mudança no layout de features.

### Constraints
- Requisitos do ADR-0001: cópia profunda, troca de pesos por golem, treino em unidades limitadas conferidas contra um orçamento; pesos vivos nunca mudam durante a pipeline da noite; estado salvo só pela orquestradora, como classe simples com propriedades públicas.
- Padrões proibidos do registro: sem singletons estáticos e sem estado estático mutável.
- O mod é distribuído de graça para outros jogadores: nada de dependências nativas grandes ou frágeis.
- O índice exige que o layout de features reserve posições para todos os tiers e que um layout diferente possa ser migrado com preenchimento zero (risco Feature Extractor + Tiers).
- Valores de ajuste (taxa de aprendizado, tamanho da camada escondida, temperatura) são dados de balanceamento, fora do código (`coding-standards.md`, ADR-0001).

### Requirements
- Pontuar N candidatos (até cerca de 50) por decisão em bem menos de 1 ms.
- Treinar por imitação com alvo que divide empates entre candidatos igualmente bons (como o professor do Spike 3).
- O sinal imediato da sessão (repassar o buffer da sessão a cada nova demonstração, Spike 3 decisão 2) agindo nos pesos vivos de dia, sem nunca deixar pesos ou otimizador inválidos.
- Resultado reproduzível, inclusive entre save e load.
- Testável sem o Stardew, num projeto de testes comum; o harness do cérebro inicial usa o mesmo código que o jogo.
- Expor ao inspetor (sistema 26) as notas, as probabilidades e as ativações escondidas.

## Decision

### Os assemblies
- **`src/Golemancy.Brain/`**: a rede. Alvo **net6.0** (o mesmo runtime do Stardew 1.6 e do SMAPI), referencia **só a BCL**. Nenhuma referência ao Stardew, ao SMAPI, ao MonoGame nem a pacotes NuGet.
- **`src/Golemancy.Contract/`**: os tipos puros do contrato de decisão (ação, candidato, motivos de corte, layout de features e seu hash, `IWorldView`, o extrator de features, os tipos do `DecisionRecord`). Também net6.0 sem jogo; referencia `Golemancy.Brain`, numa direção só: `Golemancy.Brain` **nunca** referencia `Golemancy.Contract`. Dono: `brain-decision-contract.md`.
- **`src/Golemancy/`** (o mod) referencia os dois e implementa o adaptador do Stardew para `IWorldView`. O harness do cérebro inicial (sistema 19) e os testes também referenciam os dois, com um mundo simulado implementando `IWorldView`.
- A fronteira biblioteca × contrato é de compilação: a rede não sabe o que é um candidato de rega, só vetores de `float`.
- Nenhum estado estático mutável; nenhuma thread própria; nenhuma E/S de arquivo; nenhuma medição de tempo. Cada instância de `Brain` pertence a um só dono e não é segura para threads; como as cópias são independentes, o treino pode ir para outra thread no futuro (ADR-0001, Alternativa 3) sem mudar a biblioteca.

### O modelo
- **MLP por candidato:** entradas = features do candidato (o layout é do `brain-decision-contract.md`); uma camada escondida (`tanh`; 16 neurônios no tier Pedra, crescendo com o tier, emenda 2); saída = **uma nota** por candidato.
- **Duas redes por golem (emenda 2):** a **rede de ação** (layout do `brain-decision-contract.md`) e a **rede de passo** (layout do `locomotion.md`). São dois `Brain` independentes, cada um com o seu hash, o seu `Trainer` e o seu `Random`; a biblioteca não sabe que são duas. A semente de cada `Random` inclui o nome da rede (`action` ou `step`), além do ID do golem e do dia, pelo mesmo hash estável.
- **Política:** softmax das notas entre os candidatos legais de uma decisão, com a temperatura vinda dos dados (sem valor padrão no código). A máscara de travas duras é aplicada **antes**, pelo contrato: a rede só vê candidatos legais.
- `float` (32 bits) em tudo.

### Forma da rede e dados
- **A forma de um cérebro existente sempre vem do seu `BrainState`.** A tabela de tamanhos por tier em `assets/data/brain.json` só vale para `Create` (um golem recém-construído, ou com o cérebro apagado) e como **alvo** de `GrowHidden` na melhoria de tier.
- **Crescer a camada escondida não é migração (emenda 2).** `GrowHidden(novoHidden, rng)` devolve uma rede nova com os neurônios antigos intactos (pesos, vieses e momentos do Adam) e os novos com:
  - **peso de saída zero**, então a nota de todo candidato fica idêntica no momento do crescimento (somar `0 × h` não muda um `float`). Os neurônios novos entram **no fim** e a soma da saída é feita em ordem de índice, para que a igualdade valha bit a bit;
  - pesos de entrada sorteados com a mesma escala de `Create` (`±√(1/entradas)`), para que o neurônio novo não nasça morto: com entradas zero, a ativação seria 0 e o gradiente do peso de saída também, para sempre;
  - **zero** nas colunas das entradas que estão em zero em todos os neurônios antigos (as reservadas, emenda 1), para manter a garantia de que liberar uma posição não muda nota nenhuma;
  - viés escondido zero e momentos do Adam zero.
- **Cada parâmetro tem o seu relógio do Adam (revisto após o TD-ADR).** O `BrainState` guarda, por parâmetro, o valor do contador de passos **antes** da primeira atualização confirmada em que o gradiente dele foi diferente de zero (`ParamClockStart`, `int[]`; −1 = ainda não começou). A correção de viés de cada parâmetro usa `k = (contador depois do incremento) − início`, então `k = 1` na primeira atualização em que ele aprende. Antes de começar, o gradiente dele é zero e os momentos continuam zero; depois, o Adam é o padrão (os momentos decaem a cada passo).
  - **Por quê:** um parâmetro que começa a aprender tarde, com o contador global já grande, ficaria sem correção de viés e daria passos de 3,2 vezes a taxa de aprendizado no primeiro passo, com pico de 6,6 vezes perto do 12º e ainda 1,3 vez no milésimo (β1 = 0,9, β2 = 0,999). Isso vale para três casos, e uma regra só cobre os três: um neurônio novo de `GrowHidden` (o peso de saída começa já no primeiro passo; a linha de entrada, só quando o peso de saída deixa de ser zero), uma posição reservada liberada por um tier, e uma coluna nova de `ResizeInputs`.
  - Para um cérebro sem nada disso, todos os parâmetros com gradiente desde o primeiro passo começam em 0, e o Adam é exatamente o de antes. Uma feature esparsa que só recebe gradiente depois de alguns passos ganha a correção de viés certa, uma diferença pequena em relação ao Spike 3, coberta pelo critério de regressão contra o Spike 3 em Validation Criteria.
- **Encolher não existe.** Se `brain.json` pedir um tamanho menor que o do `BrainState`, vale o do `BrainState`. Mudar o tamanho para baixo num cérebro salvo exige migração explícita, que este ADR não oferece.
- **O tamanho da camada não entra no hash** (o hash é das entradas, emenda 1). Um cérebro carregado com `Hidden` diferente do da tabela do seu tier não é erro: menor cresce na próxima oportunidade (a melhoria de tier, ou a carga se o sistema 6 decidir), maior fica como está.
- **Quem lê os dados é o mod:** ele carrega `brain.json` (ADR-0001) e passa `BrainShape` e `TrainerSettings` (taxa de aprendizado, limite do gradiente, temperatura, tamanho do lote) para a biblioteca. A biblioteca não lê arquivos.

### O treino
- **Imitação (motor do MVP):** entropia cruzada entre a softmax e o alvo do professor; o alvo divide a probabilidade entre empates. Otimizador **Adam**.
- **Prática (REINFORCE com linha de base de média):** disponível na biblioteca, com a matemática do Spike 3, mas **desligada para a rega**. Quem decide quando usar, e com que âncora de estilo, é o `learning-pipeline.md`.
- **Unidades limitadas:** `ImitationUnit` faz **uma passada** sobre um lote dado pelo chamador, uma atualização por amostra, e devolve. O chamador repete unidades enquanto houver orçamento. A biblioteca não mede tempo nem conhece o orçamento.
- **Sinal imediato (de dia):** é o próprio `ImitationUnit` sobre o **buffer da sessão** inteiro, chamado nos pesos vivos a cada nova demonstração, como no Spike 3 (93 a 99% de concordância; uma passada simples dava só 41%). Não há uma operação separada de "um passo".
- **Atualização atômica (confere e depois confirma):** cada atualização calcula os gradientes, limita a norma (clip) e calcula **em buffers temporários** os novos pesos, os novos momentos do Adam e o novo contador de passos. Só se **todos** forem finitos, os quatro são confirmados juntos. Se algum não for, nada muda: nem pesos, nem `m`, nem `v`, nem o contador. Assim nenhum caminho deixa um valor não finito, inclusive de dia nos pesos vivos.
- **Falha no meio de uma unidade:** uma amostra recusada é **pulada** e contada; a unidade continua até o fim do lote. `UnitResult` informa `Completed` (a passada chegou ao fim do lote), `Updates` (atualizações confirmadas), `Rejected` (amostras recusadas) e a perda média. Para a troca da noite (ADR-0001, fase 3), "unidade completa" significa `Completed` verdadeiro e `Updates` maior que zero. Uma exceção (entrada de tamanho errado, por exemplo) interrompe a unidade e ela não conta como completa.
- **Reprodutível:** um `Trainer` e um `Random` por golem. O chamador cria o `Random` com uma semente derivada do ID do golem e do número do dia por um **hash estável e especificado** (por exemplo, FNV-1a), nunca por `string.GetHashCode`, que no .NET 6 muda a cada processo. Então o mesmo golem, no mesmo dia, com os mesmos dados, chega aos mesmos pesos, inclusive depois de salvar e carregar, e a ordem do rodízio entre golens não muda o resultado de nenhum deles. Nenhuma operação paralela. Igualdade bit a bit entre processadores diferentes não é garantida.

### Cópia, troca e layout
- `Clone()` faz cópia profunda de pesos **e** estado do otimizador. A "troca" do ADR-0001 é o dono substituir a referência pela cópia treinada; a biblioteca garante que original e cópia não compartilham nada.
- Cada `Brain` guarda o **hash do layout de features** e o número de entradas. **A guarda principal é a checagem do hash na carga**, feita pela orquestradora (sistema 6), antes de qualquer decisão. `Score` com tamanho de entrada errado lança `ArgumentException`, que não deve acontecer nunca; se acontecer, é um bug a corrigir, não um caminho normal.
- **Migração de layout:** `ResizeInputs(novoTamanho, mapaAntigoParaNovo, novoHash)` devolve uma rede nova. O mapa não pode repetir destinos. Entradas antigas mapeadas mantêm seus pesos e seus momentos do Adam; **entradas novas começam com peso zero e momentos zero**. Quando o layout novo só **acrescenta ou reordena** features, a rede migrada decide exatamente como antes. Quando uma feature antiga é **removida** (sem destino no mapa), o comportamento muda, e o resultado informa `BehaviourPreserved = false`. A **política** (migrar, avisar, ou recomeçar: a rede de ação volta ao em branco e a de passo volta à de fábrica) é da orquestradora (sistema 6).

### Hash do layout e manifesto (emenda 1)
- **Quem calcula o hash é o contrato** (`Golemancy.Contract`, dono do layout): FNV-1a de 64 bits sobre a lista ordenada `posição:identificador` (por exemplo `0:action.water`, `43:copper.0`). A biblioteca só **guarda e compara** a string; ela não conhece identificadores nem manifestos.
- **Formato exato dos bytes:** as entradas são unidas com `\n` (sem `\n` no fim), codificadas em UTF-8; FNV-1a de 64 bits com a base `0xcbf29ce484222325` e o primo `0x100000001b3`; a saída são 16 dígitos hexadecimais minúsculos.
- **O manifesto** (também do contrato) traz, por posição, o nome semântico e o estado (`used` ou `reserved`), mais um `ManifestVersion` inteiro. **Liberar uma posição reservada muda o manifesto, nunca o hash**: o cérebro continua compatível e não há `ResizeInputs`. Mudar a ordem, o identificador ou o número de posições muda o hash e cai na política do sistema 6.
- Por isso, "mesmo hash com manifesto diferente" é compatível, e "hash diferente" é migração ou recomeço (política do sistema 6).

### Pesos de entradas reservadas (emenda 1)
- Um cérebro novo nasce com os pesos das entradas **reservadas** em zero. Não há operação nova na biblioteca: quem cria (o mod, para a rede de ação de um golem novo; o harness, para a rede de passo de fábrica) faz `Create`, converte para `BrainState`, zera as colunas dessas entradas e volta com `FromState`. Esse passo fica num só lugar do `Golemancy.Contract` (por exemplo, `BrainFactory.CreateBlank(shape, layout, rng)`), usado pelo mod e pelo harness.
- O treino **nunca** aplica decaimento de pesos nem regularização (L1, L2 ou outra) a pesos de entradas reservadas. No MVP a biblioteca não aplica regularização a peso nenhum, o que cumpre a regra sem precisar de máscara. Se um dia houver regularização, ela recebe a máscara das entradas reservadas, por emenda.
- Com isso os pesos ficam **exatamente** zero: a entrada é sempre 0, então o gradiente desses pesos é 0, os momentos do Adam continuam 0 e o passo do Adam (`m̂ / (√v̂ + ε)`) é 0; o clip pela norma não cria valor onde não havia. Quando a posição for liberada, a feature nova começa sem efeito nenhum nas notas, e o golem decide exatamente como antes até aprender a usá-la.

### Estado salvo
- `BrainState` é uma classe simples com propriedades públicas: `SchemaVersion`, `LayoutHash`, `ManifestVersion` (informativo: o manifesto do último treino), `Inputs`, `Hidden`, os pesos e vieses como `float[]`, os momentos do Adam (`float[]`), o contador de passos e, desde a emenda 2, `ParamClockStart` (`int[]`, um por parâmetro, na mesma ordem dos pesos e vieses). A emenda 2 sobe o `SchemaVersion` para **2**. `FromState` recusa um estado v2 em que `ParamClockStart` não tenha um valor por parâmetro, ou em que algum valor seja menor que −1 ou maior que o contador de passos. Um estado v1 (sem o campo) é lido com início 0 para todo parâmetro que tenha momento do Adam diferente de zero e −1 para os demais (as entradas reservadas, por exemplo).
- Cada golem tem dois `BrainState` (ação e passo), gravados pelo mesmo `ISaveParticipant`.
- O save guarda **pesos e estado do otimizador** (decisão do usuário): o treino continua suave entre noites e entre sessões. No tamanho do Spike 3, cerca de 1.500 números por golem (alguns KB em JSON).
- A biblioteca só converte `Brain` ↔ `BrainState`. Quem grava é a orquestradora, pelo `ISaveParticipant` do sistema dono do golem (ADR-0001).

### Cérebro em branco e andar de fábrica (emenda 2; substitui "O cérebro inicial")
- **Rede de ação:** não há arquivo pré-treinado. O mod cria a rede quando a Robin termina o golem (e quando o jogador apaga o cérebro), com `BrainFactory.CreateBlank`, o tamanho do tier Pedra e um `Random` com semente derivada do ID do golem pelo hash estável. Cada golem nasce com uma mente única (pesos iniciais diferentes) e em branco: o contrato só deixa a rede pontuar atividades que o golem já viu (regra 5a do contrato).
- **Rede de passo:** é a única pré-treinada. O harness (sistema 19), que referencia `Golemancy.Brain` e `Golemancy.Contract`, faz o treino de fábrica com semente e roteiro fixos (DAgger num mundo simulado, como no Spike 4) e entrega o resultado com o mod como `BrainState` em JSON (`assets/brains/step-factory-<hash>.json`). O mod o carrega por `Helper.ModContent` e dá a cada golem novo uma **cópia**; a biblioteca não lê arquivos.

### Diagrama
```
Golemancy.Contract (net6.0, sem jogo)               Golemancy.Brain (net6.0, só BCL)
  IWorldView, candidatos legais, features  ─ buffer plano ─►  Brain.Score / Brain.Policy ──► notas, probabilidades
  tipos do DecisionRecord ◄────────────────────────────────  (e Forward: ativações escondidas, para o inspetor)
        ▲                     ▲
  Golemancy (mod):        harness (19) e testes:
  adaptador Stardew       mundo simulado

learning-pipeline (no mod)
  dia:   ImitationUnit(brain vivo, buffer da sessão)            ─► sinal imediato
  noite: copy = brain.Clone() ─► ImitationUnit em rodízio ─► troca da referência (ADR-0001)

persistência (sistema 6, no mod)
  checa LayoutHash na carga ─► ISaveParticipant ◄── brain.ToState() / Brain.FromState(state)
```

### Key Interfaces
```csharp
namespace Golemancy.Brain;

public sealed record BrainShape(int Inputs, int Hidden);
public sealed record TrainerSettings(float LearningRate, float GradientClip, float Temperature, int BatchSize);

public sealed class Brain
{
    public static Brain Create(BrainShape shape, string layoutHash, Random rng);   // só para cérebro novo
    public static Brain FromState(BrainState state);                                // forma vem do state
    public BrainState ToState();

    public BrainShape Shape { get; }
    public string LayoutHash { get; }

    public float Score(ReadOnlySpan<float> features);
    // candidates: count × Inputs floats, um candidato por linha, num buffer reutilizado pelo chamador (emenda 1)
    public void Policy(ReadOnlySpan<float> candidates, int count, Span<float> probabilities, float temperature);
    public void Forward(ReadOnlySpan<float> features, Span<float> hidden);         // para o inspetor

    public Brain Clone();                                                           // cópia profunda, com o Adam
    public ResizeResult ResizeInputs(int newInputs, int[] oldToNew, string newLayoutHash);
    public Brain GrowHidden(int newHidden, Random rng);   // emenda 2: newHidden > Hidden; notas preservadas
}

public sealed record ResizeResult(Brain Brain, bool BehaviourPreserved);
public sealed record DecisionSample(float[][] Candidates, float[] Target);         // Target soma 1; empates divididos
public sealed record PracticeStep(float[][] Candidates, int Chosen, float Return);
public readonly record struct UnitResult(bool Completed, int Updates, int Rejected, float MeanLoss);

public sealed class Trainer   // um por golem
{
    public Trainer(TrainerSettings settings, Random rng);
    public UnitResult ImitationUnit(Brain brain, IReadOnlyList<DecisionSample> batch);        // uma passada
    public UnitResult PolicyGradientUnit(Brain brain, IReadOnlyList<PracticeStep> episode);   // desligado na rega
}
```
Os nomes exatos podem mudar na implementação; as garantias (uma passada por unidade, atualização atômica de pesos e otimizador, cópia profunda, entradas novas com peso e momentos zero, neurônios novos com peso de saída zero, relógio do Adam por parâmetro, forma vinda do `BrainState`) não.

### Implementation Guidelines
- `Golemancy.Brain` **must** referenciar só a BCL do net6.0; **must never** referenciar Stardew, SMAPI, MonoGame ou pacotes NuGet.
- `Golemancy.Contract` **must never** referenciar Stardew, SMAPI ou MonoGame; os tipos puros do contrato **must** ficar nele, e não no mod nem no `Golemancy.Brain`.
- As bibliotecas **must never** ter estado estático mutável, criar threads, ler ou gravar arquivos, ou medir tempo.
- Toda atualização **must** calcular pesos, momentos do Adam e contador novos em buffers temporários e confirmá-los juntos só se todos forem finitos; uma atualização recusada **must** deixar pesos e estado do otimizador idênticos aos de antes.
- `ImitationUnit` **must** pular e contar amostras recusadas e informar `Completed`, `Updates` e `Rejected`.
- A forma de um cérebro existente **must** vir do seu `BrainState`; a forma de `brain.json` **must** ser usada só em `Create`.
- `Clone()` **must** copiar pesos e estado do otimizador sem compartilhar arrays.
- `ResizeInputs` **must** recusar mapas com destino repetido, iniciar com zero o peso e os momentos de toda entrada nova, preservar os demais, e informar `BehaviourPreserved = false` quando uma entrada antiga é removida.
- Toda aleatoriedade da biblioteca **must** vir do `Random` fornecido pelo chamador. O `Random` do **`Trainer`** **must** ser um por golem, com semente derivada do ID do golem e do dia por um hash estável e especificado; **must never** usar `string.GetHashCode` ou `HashCode.Combine` para isso. O sorteio da escolha em jogo não é da biblioteca (`Policy` não sorteia): sua semente é definida no `brain-decision-contract.md` (D2).
- `ManifestVersion` **must** ser tratado pela biblioteca como valor opaco, só carregado entre save e load; quem o define é o chamador (sistemas 18 e 6).
- `Policy` **must** lançar `ArgumentException` quando `candidates.Length != count × Inputs` ou `probabilities.Length < count`.
- Os buffers internos de rascunho do `Brain` (que permitem a decisão sem alocação) **must never** ser compartilhados por `Clone()`.
- Os hiperparâmetros e a temperatura **must** chegar por `TrainerSettings` e argumentos, carregados pelo mod a partir de `assets/data/brain.json`; **must never** ser constantes no código.
- Quem chama **must never** chamar um método do `Trainer` num cérebro vivo durante a pipeline da noite; o sinal imediato **must** usar `ImitationUnit` sobre o buffer da sessão.
- `BrainState` **must** ter só tipos simples (números, strings, `float[]`) em propriedades públicas, para o JSON do SMAPI.
- O hash do layout **must** ser calculado pelo `Golemancy.Contract` com FNV-1a de 64 bits sobre `posição:identificador`; o estado das posições **must** ficar no manifesto, e liberar uma posição reservada **must never** mudar o hash. A biblioteca **must** só guardar e comparar a string.
- Um cérebro novo **must** nascer com os pesos das entradas reservadas em zero, e o treino **must never** aplicar decaimento ou regularização a esses pesos.
- `Policy` **must** receber os candidatos num buffer plano e **must never** alocar memória por candidato numa decisão.
- `GrowHidden` **must** recusar (`ArgumentException`) um tamanho menor ou igual ao atual; **must** preservar sem mudança os pesos, vieses e momentos do Adam dos neurônios antigos; **must** criar os neurônios novos com peso de saída zero, viés zero, momentos zero, pesos de entrada sorteados do `Random` dado (mesma escala de `Create`) e **zero** nas colunas de entrada que estão em zero em todos os neurônios antigos; e **must** marcar todos os parâmetros novos com `ParamClockStart = −1`.
- A correção de viés do Adam **must** usar, para cada parâmetro, `k = (contador depois do incremento) − ParamClockStart`. O início de um parâmetro **must** ser gravado na primeira atualização confirmada em que o gradiente dele é diferente de zero, junto com os pesos, os momentos e o contador (a mesma confirmação atômica). Uma atualização recusada **must** deixar `ParamClockStart` igual ao de antes.
- `Clone` **must** copiar `ParamClockStart` sem compartilhar o array. `ResizeInputs` **must** levar o início de cada parâmetro mapeado e marcar −1 nas colunas novas.
- A biblioteca **must never** encolher a camada escondida nem decidir quando crescer: quem chama `GrowHidden` é o mod, na melhoria de tier, com o tamanho da tabela de `brain.json`.
- A rede de ação de um golem **must** ser criada no jogo, em branco, por `BrainFactory.CreateBlank`; **must never** existir um arquivo de cérebro pré-treinado de atividades no mod. Só a rede de passo **may** vir de um arquivo de fábrica.
- A biblioteca **must** ter testes unitários: checagem do gradiente por diferenças finitas, reprodutibilidade, independência da cópia, `ResizeInputs` preservando as notas, `GrowHidden` preservando as notas, recusa de atualização não finita com pesos e Adam inalterados, ida e volta do `BrainState` sem perda (v2, e leitura de v1), pesos de entradas reservadas continuando exatamente 0 depois do treino e do crescimento, e `Policy` sem alocação.

## Alternatives Considered

### Alternative 1: Biblioteca pronta (ML.NET ou TorchSharp)
- **Description**: Usar um framework de ML do ecossistema .NET para definir e treinar a rede.
- **Pros**: Otimizadores, camadas e ferramentas prontos; caminho natural para redes maiores.
- **Cons**: O TorchSharp depende de bibliotecas nativas (libtorch) de centenas de MB, por plataforma; o ML.NET é grande e não oferece de forma simples o treino com softmax entre um número variável de candidatos e alvo com empates; ambos aumentam muito o download e o risco de o SMAPI não carregar dependências nativas; a reprodutibilidade e a atualização atômica ficariam fora do nosso controle.
- **Rejection Reason**: A rede tem centenas de parâmetros; o Spike 3 já tem a matemática completa em poucas centenas de linhas. Uma dependência grande não compra nada nesse tamanho.

### Alternative 2: Compilar os fontes da biblioteca dentro do projeto do mod (um assembly só)
- **Description**: Os arquivos da rede e do contrato fazem parte do projeto `src/Golemancy/`, sem DLLs separadas.
- **Pros**: Nenhum risco de carregamento de DLL separada pelo SMAPI (Verification Required 1); build mais simples.
- **Cons**: Nada impede, na compilação, que a rede ou o contrato passem a usar tipos do jogo; os testes e o harness teriam de referenciar o mod inteiro, com o Stardew junto.
- **Rejection Reason**: A fronteira sem jogo só é garantida se for uma fronteira de compilação. Fica como **plano B** se a Verification Required 1 falhar: os mesmos fontes entram no projeto do mod, com os projetos separados mantidos para testes e harness.

### Alternative 3: Modelo linear (sem camada escondida)
- **Description**: A nota de um candidato é uma soma ponderada das features.
- **Pros**: Ainda mais simples, mais rápido e fácil de explicar no inspetor.
- **Cons**: Não combina features (por exemplo, "mesma linha que o último tile" vezes "distância"), que é como os estilos aparecem; o estilo Serpentine do Spike 3 depende disso. As combinações teriam de ser escritas à mão no extrator.
- **Rejection Reason**: A camada escondida custa quase nada e é o que dá à rede a capacidade de aprender estilos que o extrator não codificou diretamente. O linear fica útil como linha de base no harness.

### Alternative 4: Salvar só os pesos, sem o estado do otimizador
- **Description**: O `BrainState` guarda pesos e vieses; o Adam recomeça a cada carga.
- **Pros**: Save cerca de 3 vezes menor.
- **Cons**: O primeiro treino depois de carregar recomeça os momentos do Adam, o que pode dar um tranco no comportamento do golem.
- **Rejection Reason**: Decisão do usuário: o treino deve continuar suave entre noites e sessões; o custo é de alguns KB por golem.

### Alternative 5: Pontuação por regras ou árvore de decisão
- **Description**: Notas calculadas por regras ajustáveis ou por uma árvore aprendida.
- **Pros**: Fácil de depurar.
- **Cons**: Regras escritas à mão contrariam o pilar *Ensinado por Mim*; árvores não aprendem de forma incremental com o sinal imediato da sessão.
- **Rejection Reason**: O golem precisa aprender aos poucos, com o jogador, de dia e de noite.

### Alternative 6 (emenda 2): Na melhoria de tier, criar uma rede maior e retreinar do log
- **Description**: Em vez de crescer a camada, cria-se uma rede nova do tamanho do tier e ela é treinada de novo com os registros de demonstração guardados.
- **Pros**: Nenhuma operação nova na biblioteca.
- **Cons**: Exige guardar o log de demonstrações para sempre; o golem melhorado decide diferente na manhã seguinte (o jogador perde o que conhecia dele); o treino custa várias noites.
- **Rejection Reason**: Decisão do usuário: a mente cresce **sem ser substituída**. `GrowHidden` com saída zero dá isso exatamente e por quase nada.

### Alternative 7 (emenda 2): Uma rede só para ação e passo
- **Description**: Os passos viram tipos de ação no layout do contrato.
- **Pros**: Uma rede e um `BrainState` por golem.
- **Cons**: Os passos são dezenas de vezes mais frequentes que as decisões de ação e dominariam o treino; as features de passo (visão, tipo do tile) não fazem sentido para os candidatos de ação, e vice-versa; o treino de fábrica do andar mexeria na rede que deve nascer em branco.
- **Rejection Reason**: Duas redes pequenas e independentes são mais simples e mantêm a de ação realmente em branco.

## Consequences

### Positive
- O cérebro e o contrato são testados e evoluídos sem abrir o jogo; o harness e o mod usam o mesmo código.
- Nenhuma dependência externa no download do mod.
- Pesos e otimizador nunca ficam inválidos, nem nas atualizações de dia, o que torna seguras a regra do ADR-0001 e o sinal imediato.
- Acrescentar features não invalida os cérebros salvos: a migração com zero preserva o comportamento.
- O treino é reproduzível por golem e por dia, inclusive depois de salvar e carregar.

### Negative
- Mantemos nosso próprio código numérico (forward, backprop, Adam), com o risco de erro de gradiente; mitigado pela checagem por diferenças finitas.
- Dois assemblies a mais para montar e distribuir.
- Redes maiores (mais camadas, outros tipos) exigiriam escrever mais código ou rever esta decisão. A camada escondida só cresce (emenda 2); encolher exigiria migração própria.
- Dois `BrainState` por golem (ação e passo) e um campo novo (`ParamClockStart`, um inteiro por parâmetro): o save cresce cerca de um terço, e a rede de ação de Irídio (64 neurônios) tem cerca de 4 vezes os parâmetros da de Pedra.
- Salvar o otimizador triplica o tamanho do estado de cada golem no save.
- A atualização atômica gasta buffers temporários do tamanho da rede (desprezível nesse tamanho).

## Risks
- **Erro sutil no backprop** faria a rede aprender mal sem falhar. Mitigação: checagem do gradiente por diferenças finitas em testes e regressão contra os resultados do Spike 3 no harness.
- **O SMAPI não carregar as DLLs separadas** (Verification Required 1). Mitigação: plano B da Alternativa 2.
- **Perda de precisão no JSON** (Verification Required 2). Mitigação: teste de ida e volta no jogo; se houver perda, gravar os arrays em base64 dentro do `BrainState`.
- **Remover uma feature muda o comportamento** dos cérebros salvos. Mitigação: `BehaviourPreserved = false` e a política do sistema 6; preferir acrescentar a remover, usando as posições reservadas.
- **Save crescendo com muitos golens.** Mitigação: alguns KB por golem no MVP; reavaliar o formato junto com o orçamento global de golens (sistema 30, Vertical Slice).
- **Reprodutibilidade entre máquinas** não é garantida bit a bit. Mitigação: a rede de passo de fábrica é gerada uma vez e entregue como arquivo; a rede de ação nasce no jogo, no anfitrião, e só ele a treina e salva; testes conferem reprodutibilidade na mesma máquina.
- **Crescer a camada mudar o ritmo de aprendizado** (emenda 2): mais parâmetros podem aprender mais rápido ou mais devagar depois da melhoria, e o jogador pode estranhar. Mitigação: relógio do Adam por parâmetro; calibração dos tamanhos por tier no GDD de Tiers (27), Open Question 15 do contrato.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `design/gdd/systems-index.md`, sistema 2 | Biblioteca da rede em assembly isolado, matemática pura, testada sozinha | `Golemancy.Brain` net6.0 só com a BCL, com testes unitários |
| `design/gdd/systems-index.md`, sistemas 3, 4, 15 e 16 | Tipos do contrato, `IWorldView` testável sem o jogo, layout de features com hash, tempo de execução que pontua candidatos e emite o `DecisionRecord` | `Golemancy.Contract` sem jogo; `Brain` guarda o hash; `Score`/`Policy` dão notas e probabilidades ao tempo de execução |
| `design/gdd/systems-index.md`, sistema 6 | A persistência é dona da política para hash de layout diferente | Checagem do hash na carga é a guarda principal; `ResizeInputs` com `BehaviourPreserved` é a operação; a política fica no sistema 6 |
| `design/gdd/systems-index.md`, risco Feature Extractor + Tiers | Mudança de layout não pode invalidar cérebros salvos; migração com zero | Entradas novas com peso e momentos zero, preservando as notas quando o layout só acrescenta ou reordena |
| `design/gdd/systems-index.md`, sistema 18 | Imitação, ajuste leve na sessão, prática ancorada no estilo, treino noturno | `ImitationUnit` (sinal imediato sobre o buffer da sessão, de dia; unidades na cópia, à noite) e `PolicyGradientUnit`; quando usar cada um é do `learning-pipeline.md` |
| `design/gdd/systems-index.md`, sistema 19 | Harness de teste e andar de fábrica, com o mesmo DLL do jogo e um mundo simulado (as atividades nascem em branco) | O harness referencia `Golemancy.Brain` e `Golemancy.Contract`; treina só a rede de passo e a entrega como `BrainState` em JSON (emenda 2) |
| `design/gdd/brain-decision-contract.md`, regras 5a, 12 e 13, Open Question 14 (emenda 2) | Golem em branco; duas redes (ação e passo); a mente cresce com o tier sem apagar o aprendido | Rede de ação criada no jogo por `CreateBlank`; dois `Brain` independentes por golem; `GrowHidden` com saída zero e relógio do Adam por parâmetro; tamanho fora do hash |
| `design/gdd/systems-index.md`, sistema 26 | Inspetor mínimo que mostra features, notas e máscara | `Score`, `Policy` e `Forward` expõem notas, probabilidades e ativações |
| `docs/architecture/adr-0001-mod-foundation.md` | Cópia profunda, troca atômica, treino em unidades limitadas; estado salvo só pela orquestradora | `Clone()`, troca de referência pelo dono, `ImitationUnit` de uma passada com `UnitResult`, `BrainState` como POCO |
| `design/gdd/brain-decision-contract.md`, regra 9, D5 e Open Questions 1 e 13 (emenda 1) | Hash de `posição:identificador` com o estado num manifesto; posições reservadas com peso zero que nunca saem do zero; `Policy` sem alocação por candidato | Seções "Hash do layout e manifesto" e "Pesos de entradas reservadas"; assinatura de `Policy` em buffer plano |

## Performance Implications
- **CPU**: medido no Spike 3 (net6.0), **incluindo** o extrator de features e a máscara: cerca de 108 µs por decisão com 34 candidatos, cerca de 91 µs por atualização, 250 ms por noite com 3 dias de demonstração e 30 épocas, por golem. Meta só da biblioteca: no máximo 0,2 ms por decisão com 50 candidatos e 0,2 ms por atualização, **ainda não verificada** isoladamente (micro-benchmark nos Validation Criteria).
- **CPU, emenda 2:**
  - **Rede de ação:** o custo cresce com a camada escondida. A de Pedra tem 16 neurônios (cerca de 1.360 parâmetros com o layout v1 de 83 entradas); a de Irídio, com 64, tem cerca de 5.440, uns 4 vezes mais. A meta de 0,2 ms por decisão com 50 candidatos vale **no tamanho de Irídio**.
  - **Rede de passo:** é um orçamento à parte, por golem. Ela decide a cada tile andado, dezenas de vezes mais que a rede de ação, mas com no máximo 5 candidatos. O Spike 4 mediu 7,5 µs por passo (sentidos e 5 candidatos, 16 neurônios). Com um passo por tile e o golem andando cerca de 5 tiles por segundo, isso dá algo como 40 µs por segundo por golem andando, ou cerca de 0,7 µs por tick a 60 ticks por segundo. Meta: no máximo 20 µs por passo no maior tamanho da rede de passo.
  - **Treino da noite:** cresce com os parâmetros da rede de ação. Com 64 neurônios, a ordem de grandeza é 4 vezes os 250 ms do Spike 3 por golem, dentro do orçamento em unidades do ADR-0001.
- **Memory**: alguns KB por golem (pesos, momentos do Adam, `ParamClockStart`), para as duas redes; o dobro durante o treino da noite, por causa da cópia; buffers temporários do tamanho da rede para a atualização atômica. Em JSON de texto (cerca de 11 caracteres por `float`), a rede de ação de Pedra fica perto de 50 KB (pesos, `m` e `v`, mais o relógio) e a de Irídio perto de 200 KB. Com muitos golens de tier alto, isso pesa no save; o risco "Save crescendo com muitos golens" já prevê gravar os arrays em base64, o que corta para cerca de um terço.
- **Load Time**: converter `BrainState` em `Brain` é linear no número de parâmetros, desprezível.
- **Network**: nenhum por este ADR.

## Migration Plan
Não há código de produção anterior. A matemática do `prototypes/golemancy-brain-spike-2026-11-28/Program.cs` serve de referência, mas é **reescrita** em `src/Golemancy.Brain/` sob estas regras (o código de protótipo nunca é migrado diretamente). O ADR-0001 teve a frase da Estrutura, item 1, ajustada para nomear os dois assemblies.

## Validation Criteria
- Checagem do gradiente por diferenças finitas dentro de uma tolerância, para pesos de entrada, escondidos e de saída.
- Mesmo golem, mesmo dia (mesma semente) e mesmos dados dão pesos idênticos em duas execuções, inclusive com save e load no meio.
- Alterar a cópia não altera o original, e vice-versa.
- `ResizeInputs` mantém as notas de todos os candidatos iguais (dentro da tolerância de float) quando só acrescenta ou reordena; informa `BehaviourPreserved = false` quando remove; recusa mapa com destino repetido.
- Uma amostra que produziria valor não finito é recusada, e pesos, momentos do Adam e contador ficam iguais aos de antes; a unidade continua e informa `Rejected`.
- `BrainState` faz ida e volta sem perda (teste offline; e no jogo, Verification Required 2).
- No harness, a biblioteca reproduz os resultados do Spike 3 (ordem de leitura: cerca de 99% de concordância com 2 dias a partir de uma rede nova; sinal imediato com repasse da sessão: cerca de 93% com 2 dias).
- Micro-benchmark só da biblioteca: 50 candidatos em no máximo 0,2 ms por decisão, com a rede de ação de 16 **e** de 64 neurônios (emenda 2); a rede de passo com 5 candidatos em no máximo 20 µs por passo.
- (Emenda 1) Com as entradas reservadas sempre em 0, depois de 100 unidades de treino os pesos e os momentos do Adam dessas entradas continuam **exatamente** 0 (comparando valores, `== 0f`, e não bits, porque `-0.0f` é válido).
- (Emenda 1) Liberar uma posição reservada no manifesto não muda o hash, e as notas de todos os candidatos ficam idênticas com a feature nova diferente de zero.
- (Emenda 1) Mudar a ordem ou o identificador de uma posição muda o hash; a mesma lista dá o mesmo hash em processos diferentes (valor fixo no teste).
- (Emenda 1) `Policy` com 50 candidatos não aloca memória (medido por contador de alocação no teste).
- (Emenda 2) `GrowHidden` de 16 para 24 numa rede treinada: as notas de 100 candidatos fixos ficam idênticas (`==`), os pesos e momentos antigos são os mesmos, as colunas reservadas dos neurônios novos são 0, e um tamanho menor ou igual é recusado.
- (Emenda 2) Depois de crescer, 100 passos de treino tornam diferentes de zero os pesos de saída dos neurônios novos; a checagem do gradiente por diferenças finitas passa na rede crescida.
- (Emenda 2) Relógio por parâmetro: numa rede com contador em 1.000, o primeiro passo do peso de saída de um neurônio recém-crescido, e o primeiro passo de um peso de entrada reservada recém-liberada, têm o mesmo tamanho que o primeiro passo de uma rede nova com o mesmo gradiente (`k = 1`, tolerância de float). Uma atualização recusada não muda `ParamClockStart`; `Clone` e `ResizeInputs` o preservam.
- (Emenda 2) Ida e volta do `BrainState` v2 sem perda; `FromState` recusa `ParamClockStart` com tamanho diferente do número de parâmetros ou com valor menor que −1 ou maior que o contador; um estado v1 carrega com início 0 onde há momento diferente de zero e −1 nos demais.
- (Emenda 2) No harness, a rede de passo de fábrica reproduz o Spike 4 (40 a 60 passos com DAgger: chegada de 90% ou mais nos mapas de teste).

## Related
- `docs/architecture/adr-0001-mod-foundation.md` (depende dos requisitos de cópia, troca e unidades; Estrutura item 1 ajustada)
- `design/gdd/systems-index.md` (sistemas 2, 3, 4, 6, 15, 16, 18, 19, 26; risco do layout)
- `prototypes/golemancy-brain-spike-2026-11-28/SPIKE-NOTE.md`
- `design/gdd/brain-decision-contract.md` (layout, hash e manifesto; origem da emenda 1)
- A escrever: `learning-pipeline.md`, `golem-entity.md`, `design/quick-specs/brain-inspector.md`
