# ADR-0001: Mod Foundation — Kernel, config, i18n, registro de conteúdo e a pipeline da noite

## Status
Proposed

## Date
2026-11-28

## Last Verified
2026-11-28 (APIs conferidas contra a instalação local: Stardew Valley 1.6.15, SMAPI 4.5.2)

## Decision Makers
Usuário (autor do projeto); revisão técnica pelo gate TD-ADR (technical-director; primeira rodada CONCERNS, 9 pontos incorporados nesta revisão). Sem especialista de engine (nenhum `engine.name` se aplica a um mod SMAPI).

## Summary
O mod precisa de um esqueleto único que dê ordem aos sistemas, centralize config, textos e conteúdo, e garanta que o treino do cérebro termine antes do save com atraso limitado e sem risco de perder o que já foi aprendido. Decisão: um **Kernel** dono dos eventos de ciclo de vida e da **pipeline da noite** (treino em unidades limitadas numa cópia, troca no fim, escrita no save só pela orquestradora de persistência), assinaturas diretas a outros eventos só numa lista nomeada e sempre com isolamento de falhas, `ModConfig` para opções do jogador, dados de balanceamento em arquivos próprios, i18n com inglês como base e um **registro de conteúdo** em C# via `AssetRequested`.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Stardew Valley 1.6.15 + SMAPI 4.5.2 (mod em C#, net6.0). `engine.name` não está definido em `project.yaml`, por ser um mod |
| **Domain** | Core |
| **Layer** | Foundation |
| **Knowledge Risk** | MEDIUM — APIs do SMAPI 4.5.x e do jogo 1.6.x; nenhuma foi usada de memória, todas foram lidas da instalação |
| **References Consulted** | `StardewModdingAPI.xml` (documentação dos eventos, de `Context` e dos helpers), metadados das DLLs via ferramenta `apidump`, `design/gdd/systems-index.md`, `design/art/art-bible.md` (Seção 7), os SPIKE-NOTE dos Spikes 1 a 3 e do corpo-ferramenta. `docs/engine-reference/` não cobre SMAPI: **NOT SOURCEABLE — o que as fontes acima não dizem** (ver Verification Required) |
| **Post-Cutoff APIs Used** | `Events.GameLoop` (`GameLaunched`, `SaveLoaded`, `DayStarted`, `UpdateTicked`, `DayEnding`, `Saving`, `Saved`, `ReturnedToTitle`); `Events.Content` (`AssetRequested`, `LocaleChanged`); `Events.Display` (`RenderingStep`, `RenderedStep`); `Events.Player` (`InventoryChanged`, `Warped`); `Events.Input` (`ButtonPressed`, `ButtonsChanged`); `Events.Multiplayer` (`ModMessageReceived`, `PeerConnected`); `ReadConfig/WriteConfig`; `Translation.Get`; `AssetRequestedEventArgs.Name.IsEquivalentTo`, `Edit`, `LoadFromModFile`; `IAssetData.AsDictionary`; `Data.ReadSaveData/WriteSaveData`; `Context.IsMainPlayer`, `Context.IsSplitScreen`; `PerScreen<T>`; `StardewValley.GameData.Objects.ObjectData` (assembly `StardewValley.GameData.dll`) |
| **Verification Required** | (1) o que o jogador vê enquanto um handler de `DayEnding` roda e quanto atraso é aceitável; (2) o comportamento de `DayEnding`, `Saving`, `WriteSaveData` e `ReadSaveData` num cliente que não é o anfitrião (a documentação do SMAPI não diz; a fonte pública do SMAPI provavelmente responde a parte dos dados, ainda não conferida); (3) se `modData` de `Farmer` persiste de forma confiável na criação inicial do save; (4) a ordem entre handlers de mods diferentes no mesmo evento; (5) quantas vezes os eventos de ciclo disparam por noite em split-screen e qual tela tem `Context.IsMainPlayer` verdadeiro |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | None (primeiro ADR; nenhum ADR anterior existe em `docs/architecture/`) |
| **Enables** | ADR da Neural Brain Library (#2), que precisa oferecer: cópia profunda da rede, troca atômica de pesos e treino em **unidades limitadas** (uma época ou um lote por chamada); `brain-decision-contract.md` (sistemas 3 e 4); `golem-entity.md` (sistemas 5, 6 e 28, incluindo o `ISaveParticipant` e o formato do objeto raiz); `learning-pipeline.md` (18: tamanho da unidade, limite do log de experiência, divisão do orçamento entre golens); `golem-feedback.md` (24) |
| **Blocks** | Qualquer história que crie o projeto `src/` do mod, o `ModEntry`, o `ModConfig`, o i18n ou o item núcleo |
| **Ordering Note** | Os sistemas dependem só do contrato `IGolemancySystem`, do `Kernel.Guard` e da pipeline da noite definidos aqui. A biblioteca da rede (ADR #2) não referencia o jogo e não depende deste ADR, mas precisa cumprir os três requisitos acima |

## Context

### Problem Statement
Quase todos os sistemas do mod precisam das mesmas coisas: um momento certo para rodar (carregar save, novo dia, a cada tick, fim do dia, salvar), configuração, textos traduzíveis e conteúdo no jogo (o item núcleo e os sprites). Se cada sistema ligar seus próprios eventos, três problemas aparecem: a ordem entre eles vira acaso (o treino pode rodar depois do save, e então o golem perde o que aprendeu); uma falha num sistema derruba os outros ou apaga dados salvos; e fica sem lugar certo decidir o que é opção do jogador e o que é dado de balanceamento. O índice de sistemas já pede (sistema 1) que a Fundação seja dona do bootstrap, do `ModConfig`, do i18n, do registro de conteúdo e da ordem do `DayEnding`, com o treino terminando antes do save.

Os spikes mostraram que os sistemas também precisam de eventos fora do ciclo de vida: desenho em `World_Sorted` (Spike 2), `Player.InventoryChanged` como evidência da captura, com um tick de atraso (Spike 1), entrada para o editor de área e mensagens de multiplayer. A Fundação precisa permitir isso sem perder a ordem e o isolamento.

### Constraints
- Mod para Stardew 1.6 sobre SMAPI 4.x em C# (net6.0), distribuído de graça para outros jogadores: precisa ser robusto a falhas e a outros mods.
- Regras do projeto (`.claude/rules/stardew-modding.md` e `.claude/docs/coding-standards.md`): `Monitor.Log` e nunca `Console.WriteLine`; texto do jogador só por `Helper.Translation`; valores de balanceamento em dados externos e `ModConfig` por `ReadConfig`; injeção de dependência no lugar de singletons; estado salvo só por `WriteSaveData` e `modData`, nunca tipos próprios no arquivo de save; prefira eventos e pipeline de conteúdo a Harmony.
- Multiplayer e split-screen devem funcionar desde o início (autoridade do anfitrião; `PerScreen<T>` para estado por jogador local).
- Hobby com 5 a 10 horas por semana: o esqueleto precisa ser pequeno e fácil de entender.

### Requirements
- Cada evento de ciclo de vida tem **um** ponto de entrada, e a ordem entre os sistemas é fixa e testável.
- O treino da noite termina antes do save, atrasa o save no máximo pelo orçamento mais uma unidade de treino, guarda o progresso das unidades completas e nunca corrompe os pesos.
- Uma exceção num sistema não derruba o jogo, os outros sistemas nem os dados salvos daquele sistema.
- O conteúdo do mod (IDs, textos, texturas) tem um dono só, e os IDs são conhecidos em tempo de compilação.
- Opções do jogador e dados de balanceamento ficam separados.

## Decision

### Estrutura
1. **Projetos.** `src/Golemancy/` é o mod (referencia SMAPI e o jogo). A biblioteca da rede (`Golemancy.Brain`, ADR-0002) e os tipos puros do contrato (`IWorldView` etc., em `Golemancy.Contract`, dono `brain-decision-contract.md`) ficam em assemblies sem referência ao Stardew, para rodar em testes e no harness. `tests/` tem os testes unitários.
2. **`ModEntry` só monta.** `Entry(IModHelper)` cria a raiz de composição (um grafo de objetos explícito, sem contêiner de DI e sem singletons estáticos), registra os sistemas no Kernel na ordem certa e liga os eventos de ciclo de vida ao Kernel.
3. **Kernel e `IGolemancySystem`.** O Kernel é o **único assinante** dos eventos de ciclo de vida: `GameLaunched`, `SaveLoaded`, `DayStarted`, `UpdateTicked`, `DayEnding`, `Saving`, `Saved` e `ReturnedToTitle`. Para cada um, chama o método correspondente de cada sistema, na ordem de registro.
4. **Autoridade.** Cada sistema declara `Authority`:
   - `HostOnly`: o Kernel só o chama quando `Context.IsMainPlayer` é verdadeiro (autoridade e mudanças no mundo);
   - `Everywhere`: roda em todo cliente e em toda tela; antes de mudar o mundo, o próprio sistema confere `Context.IsMainPlayer` (sistemas que espelham o estado do anfitrião, como a entidade no cliente e o retorno visual).
   Estado por jogador local usa `PerScreen<T>`.
5. **Assinaturas diretas, só nesta lista.** Eventos fora do ciclo de vida podem ser assinados diretamente pelo sistema dono, **sempre** através de `Kernel.Guard(sistema, handler)`, que aplica o mesmo isolamento de falhas e respeita o `Authority` e o estado "desligado" do sistema:

   | Categoria | Eventos do SMAPI | Dono típico |
   |---|---|---|
   | Conteúdo | `Content.AssetRequested`, `Content.LocaleChanged` | `ContentRegistry` |
   | Desenho | `Display.RenderingStep`, `Display.RenderedStep` (`World_Sorted`, Spike 2) | entidade (5), retorno visual (22) |
   | Observação do jogador | `Player.InventoryChanged`, `Player.Warped` | captura (11), entidade (5) |
   | Entrada | `Input.ButtonPressed`, `Input.ButtonsChanged` | editor de área (21), menu do golem (25) |
   | Multiplayer | `Multiplayer.ModMessageReceived`, `Multiplayer.PeerConnected` | transporte do multiplayer (31) |

   Uma categoria nova exige emendar este ADR.
6. **Isolamento de falhas.** Toda chamada do Kernel e todo handler embrulhado por `Guard` roda dentro de `try/catch`:
   - a exceção é registrada por `Monitor.Log` (nível Error, com o nome do sistema e do evento);
   - depois de **3 falhas consecutivas**, só aquele sistema é desligado (um aviso no log, uma vez) e os demais continuam;
   - contadores e estado "desligado" são **globais** (não por tela), valem para a sessão (de `SaveLoaded` até `ReturnedToTitle`) e são zerados no `ReturnedToTitle`;
   - a lista de sistemas desligados aparece no relatório de debug.

### A pipeline da noite (ordem do `DayEnding`)
A pipeline roda **uma vez por noite, só no anfitrião** (`Context.IsMainPlayer`, com uma marca por dia para não repetir em split-screen; ver Verification Required 5).

| Fase | Evento do SMAPI | O que acontece |
|---|---|---|
| 1. Assentar | `DayEnding` | Cada golem termina ou cancela a ação em curso e devolve a reserva e a bolsa a um estado salvável. Custo proporcional ao número de golens, sem orçamento próprio |
| 2. Treinar | `DayEnding` | O aprendizado faz uma **cópia** da rede de cada golem e treina em **unidades limitadas** (uma época ou um lote por unidade), conferidas contra um `Stopwatch`. Cada unidade completa fica na cópia; o treino para entre unidades quando o orçamento acaba |
| 3. Trocar | `DayEnding` | Para cada golem com pelo menos uma unidade completa, a cópia substitui os pesos vivos. O que não foi treinado continua no log para a noite seguinte. Se uma unidade lançar exceção, a cópia daquele golem é descartada e os pesos dele ficam como estavam |
| 4. Serializar | `Saving` | **Só a orquestradora de persistência** (sistema 6) grava, num único objeto raiz versionado, via `Helper.Data.WriteSaveData`; os demais sistemas contribuem só pelo `ISaveParticipant` |
| 5. Confirmar | `Saved` | Os sistemas limpam suas marcas de "sujo" |
| 6. Carregar e reconstruir | `SaveLoaded`, `DayStarted` | A orquestradora lê o objeto raiz com `Helper.Data.ReadSaveData` no `SaveLoaded` e restaura cada participante; no `DayStarted`, os golens são recolocados ao lado do jogador a partir desse estado |

**Orçamento.** `NightTrainingBudgetMs`, em `ModConfig`, padrão **provisório de 1500 ms**. O Spike 3 mediu 250 ms para 3 dias de demonstração com 30 épocas, com 1 golem; o padrão será recalibrado no primeiro jogável. O Kernel entrega o orçamento inteiro ao aprendizado (hoje o único consumidor da fase 2) por um `NightContext` com valor **alocado**, não "o que sobrou". O aprendizado divide o orçamento entre os golens em rodízio, uma unidade por golem por vez, para que nenhum golem fique sem treino por estar no fim da lista.

**Unidades e log.** O `learning-pipeline.md` fixa o tamanho da unidade (meta: cada unidade custa no máximo 10% do orçamento) e **limita ou amostra o log de experiência**, para que o custo de uma noite não cresça sem fim com o histórico (Spike 3, decisão 4). Com isso o treino nunca entra num ciclo de falhar toda noite: cada noite avança pelo menos uma unidade por golem, ou o log é reduzido.

**Atraso do save.** O treino roda na thread principal, então atrasa o início do save em até o orçamento mais uma unidade. Esse atraso é limitado e configurável; ele nunca impede o save.

**Escrita no save versus estado do mundo.**
- **Save-data do mod** (`WriteSaveData`) só é escrita no `Saving`, e só pela orquestradora de persistência.
- **`modData`** de objetos do jogo é **estado do mundo**: pode ser alterado a qualquer momento, só pelo anfitrião e só pelo sistema dono daquela chave. Exemplo: a marca de "primeiro núcleo entregue" em `Game1.player.modData`, gravada no momento da entrega; ela persiste pelo save do próprio jogo, sem depender da ordem do `Saving`.

**Nada se perde quando um sistema falha.** A orquestradora guarda o último bloco carregado ou salvo de cada participante. Se um participante está desligado, ou se o `ISaveParticipant` dele lança exceção no `Saving`, a orquestradora grava de novo esse último bloco bom (e registra um aviso), em vez de gravar nada. Um bug num sistema nunca apaga o cérebro treinado de um golem.

**Pesos vivos de dia.** A regra "não alterar os pesos vivos antes de terminar" vale para o treino da noite. As atualizações durante a sessão de demonstração (o "sinal imediato" do Spike 3, decisão 2) alteram os pesos vivos de dia, sob regras do `learning-pipeline.md`; elas não acontecem durante a pipeline da noite.

### Config e dados
- **`ModConfig`** (`config.json`, lido por `Helper.ReadConfig<ModConfig>()`) tem só opções que o **jogador** escolhe: por exemplo, rótulos de competência (acessibilidade, desligado por padrão, art bible Seção 7), `NightTrainingBudgetMs`, teclas. Um único `ConfigValidator` limita cada valor ao intervalo permitido na carga e regrava o arquivo com as chaves novas.
- **Dados de balanceamento** (tabela de tiers, recompensas, capacidades) ficam em `assets/data/*.json`, um arquivo por assunto, carregados em `GameLaunched` por `Helper.ModContent`, validados e expostos como registros imutáveis. Nunca ficam em `config.json`.

### i18n
- Todo texto para o jogador vem de `Helper.Translation.Get(chave, tokens)`. Chaves com prefixo por área (`golem.*`, `ui.*`, `stuck.*`, `a11y.*`).
- `i18n/default.json` é em **inglês**; `pt.json` é a tradução mantida.
- Motivos e estados internos (por exemplo, o motivo de um corte no `DecisionRecord`) são **códigos estáveis** (enums), nunca texto; o texto só é montado na apresentação.

### Registro de conteúdo
- Uma classe `ContentRegistry` é a única que assina `AssetRequested` para o mod (pela lista de assinaturas diretas). Ela edita `Data/Objects` (item núcleo, com `ObjectData`, via `IAssetData.AsDictionary`) e carrega texturas do mod por `LoadFromModFile`, comparando o nome com `Name.IsEquivalentTo`.
- Os IDs são constantes derivadas do `UniqueID` do manifesto (`$"{UniqueID}_StoneCore"` e semelhantes), definidas num único arquivo `ContentIds`; nenhum outro código monta um ID na mão.
- Conteúdo puramente de arte ou de dados pode, no futuro, ir para um pacote Content Patcher; qualquer coisa que o código precise referenciar por ID fica no registro em C#.

### Diagrama
```
Eventos de ciclo de vida ──► Kernel ──► [IGolemancySystem, na ordem de registro; Authority filtrada]
                                │
                                ├─ DayEnding (só anfitrião, 1x/noite)
                                │     1 Assentar ─► 2 Treinar (cópia, unidades, rodízio) ─► 3 Trocar
                                ├─ Saving ─► 4 Orquestradora: ISaveParticipant[] ─► objeto raiz (WriteSaveData)
                                │                 (participante com falha ─► último bloco bom)
                                ├─ Saved ─► 5 Confirmar
                                └─ SaveLoaded ─► 6 ReadSaveData ─► restaurar ─► DayStarted: recolocar golens

Outros eventos (lista nomeada) ──► Kernel.Guard(sistema, handler) ──► sistema dono
ContentRegistry ◄── AssetRequested / LocaleChanged        ModConfig ◄── ReadConfig
```

### Key Interfaces
```csharp
public enum Authority { HostOnly, Everywhere }

public interface IGolemancySystem
{
    string Name { get; }
    Authority Authority => Authority.HostOnly;
    void OnGameLaunched() { }
    void OnSaveLoaded() { }
    void OnDayStarted() { }
    void OnTick(uint ticks) { }
    void OnNightBegin(NightContext night) { }   // fases 1 a 3; o Kernel chama só no anfitrião, uma vez por noite,
                                                // seja qual for o Authority; night.AllocatedMs é o orçamento deste sistema
    void OnSaved() { }
    void OnReturnedToTitle() { }
}

public interface IKernel
{
    // embrulha um handler de evento fora do ciclo de vida com isolamento de falhas e Authority
    EventHandler<TArgs> Guard<TArgs>(IGolemancySystem owner, EventHandler<TArgs> handler);
}
```
- `NightContext` expõe `AllocatedMs`, um `Stopwatch` da fase e o canal de log.
- Só a orquestradora de persistência (sistema 6) recebe `SaveWriter` (no `Saving`, sobre `WriteSaveData`) e `SaveReader` (no `SaveLoaded`, sobre `ReadSaveData`). Ela percorre os `ISaveParticipant` dos demais sistemas e cuida do objeto raiz, da versão, da migração, da política para hash de layout diferente e da regra do último bloco bom. A forma exata do `ISaveParticipant` é definida no `golem-entity.md`.

### Implementation Guidelines
- O `ModEntry` **must** só montar a composição e ligar os eventos de ciclo de vida ao Kernel; **must never** conter regra de jogo.
- Eventos de ciclo de vida (`GameLaunched`, `SaveLoaded`, `DayStarted`, `UpdateTicked`, `DayEnding`, `Saving`, `Saved`, `ReturnedToTitle`) **must** ser assinados só pelo Kernel.
- Outros eventos do SMAPI **must** ser assinados só pelo sistema dono, só nas categorias da lista de assinaturas diretas e sempre através de `Kernel.Guard`; **must never** ser assinados sem `Guard`.
- Todo log **must** usar `Monitor.Log` (via o canal injetado); **must never** usar `Console.WriteLine`.
- Todo texto para o jogador **must** vir de `Translation`; **must never** estar fixo no código. Motivos internos **must** ser enums.
- `WriteSaveData` e `ReadSaveData` **must** ser chamados só pela orquestradora de persistência, a escrita só no `Saving`; os demais sistemas **must** contribuir só pelo `ISaveParticipant`. Tipos gravados **must** ser classes simples com propriedades públicas, sem tipos do jogo.
- A orquestradora **must** regravar o último bloco bom de um participante desligado ou com falha; **must never** gravar um bloco vazio no lugar dele.
- `modData` **must** ser alterado só pelo anfitrião e só pelo sistema dono da chave.
- O treino da noite **must** rodar numa cópia, em unidades limitadas conferidas contra o orçamento alocado, e trocar no fim; **must never** alterar os pesos vivos durante a pipeline da noite.
- A pipeline da noite **must** rodar uma vez por noite, só no anfitrião.
- Sistemas `Everywhere` **must** conferir `Context.IsMainPlayer` antes de mudar o mundo; estado por jogador local **must** usar `PerScreen<T>`.
- IDs de conteúdo **must** vir de `ContentIds`; **must never** ser montados em outro lugar.
- Dados de balanceamento **must** ficar em `assets/data/`; **must never** em `config.json`.
- Singletons estáticos e localizadores de serviço **must never** ser usados.

## Alternatives Considered

### Alternative 1: Cada sistema liga seus próprios eventos do SMAPI
- **Description**: Cada sistema se inscreve em `DayEnding`, `Saving` etc. por conta própria, sem camada de coordenação.
- **Pros**: Menos código de base; nenhum conceito novo.
- **Cons**: A ordem entre sistemas vira a ordem de inscrição, implícita e frágil; o treino pode rodar depois da serialização; uma exceção num handler não é tratada de forma uniforme; o filtro de anfitrião se repete em cada sistema.
- **Rejection Reason**: O requisito central (treino antes do save, com atraso limitado) depende de ordem explícita, e o índice de sistemas atribui essa ordem à Fundação.

### Alternative 2: Todos os eventos passam pelo Kernel (contrato largo)
- **Description**: O `IGolemancySystem` ganha ganchos para desenho, entrada, inventário e multiplayer, e nenhum sistema assina evento algum.
- **Pros**: Um único ponto de entrada para tudo; isolamento e ordem uniformes.
- **Cons**: O contrato cresce a cada categoria nova e repete a API do SMAPI; todos os sistemas recebem ganchos que não usam.
- **Rejection Reason**: Para 5 a 10 horas por semana, o `Kernel.Guard` sobre uma lista nomeada dá o mesmo isolamento com menos código. A ordem só importa no ciclo de vida e na noite, que continuam exclusivos do Kernel.

### Alternative 3: Treinar numa thread em segundo plano
- **Description**: Começar o treino no `DayEnding` numa thread separada e trocar os pesos no `DayStarted`, ou treinar aos poucos durante o dia. A biblioteca da rede é pura e trabalha numa cópia, então isso seria possível.
- **Pros**: A tela de fim de dia não sofre atraso nenhum (resposta direta à Verification Required 1).
- **Cons**: A troca acontece depois do `Saving`, então o save gravaria os pesos antigos e o treino de uma noite só valeria se o jogador jogasse o dia seguinte sem sair; o resultado depende do tempo da thread, o que atrapalha testes e reprodução; mais complexidade de sincronização num projeto de hobby.
- **Rejection Reason**: Para o MVP, o treino em unidades na thread principal é determinístico, testável e grava o resultado na mesma noite. Fica como **saída planejada** se o primeiro jogável mostrar atraso inaceitável: o treino em unidades sobre uma cópia já é a forma que permite movê-lo para outra thread depois.

### Alternative 4: Content Patcher para todo o conteúdo, C# só para a lógica
- **Description**: Item núcleo, sprites e dados num pacote `[CP] Golemancy`.
- **Pros**: Dados e arte editáveis sem recompilar; padrão comum entre mods.
- **Cons**: Uma dependência obrigatória a mais para quem baixar o mod; o código não conhece os IDs em tempo de compilação nem consegue testar que cada ID tem textura e nome traduzido.
- **Rejection Reason**: O código precisa referenciar o item e os sprites por ID e testar a consistência. Um pacote CP continua permitido, mas só para arte e dados puros que o código não referencia.

### Alternative 5: Contêiner de injeção de dependência e singletons de serviço
- **Description**: Biblioteca de DI com serviços registrados e resolvidos em qualquer lugar.
- **Pros**: Menos fiação manual em projetos grandes.
- **Cons**: Dependência extra; esconde a ordem de inicialização; convida a singletons, que o padrão de código do projeto proíbe.
- **Rejection Reason**: O grafo de objetos é pequeno e cabe numa raiz de composição escrita à mão, mais fácil de entender e de testar.

## Consequences

### Positive
- A ordem do ciclo e da noite é um fato do código, num lugar só, e pode ser coberta por teste (um Kernel com sistemas falsos).
- Falha de um sistema não derruba o jogo, os outros sistemas nem os dados salvos dele.
- O treino é seguro por construção: guarda o progresso das unidades completas, nunca corrompe os pesos e atrasa o save só de forma limitada.
- Textos, config, dados, conteúdo e escrita no save têm cada um um dono só.

### Negative
- Um Kernel, um contrato de ciclo de vida e o `Guard` são código a mais, que um mod pequeno poderia dispensar.
- Uma categoria nova de evento exige emendar este ADR.
- O orçamento da noite é um número provisório, e o treino na thread principal atrasa a tela de fim de dia em até esse orçamento.
- O isolamento por "3 falhas e desliga" pode esconder um bug se o jogador não olhar o log (mitigado pelo relatório de debug).

## Risks
- **A tela de fim de dia pode parecer travada** com muitos golens. Mitigação: orçamento alocado, unidades limitadas, rodízio entre golens, medição obrigatória no primeiro jogável (Verification Required 1) e a saída planejada da Alternativa 3.
- **`DayEnding`, `Saving` e os dados do save em clientes que não são o anfitrião** não estão documentados pelo SMAPI. Mitigação: a pipeline e a orquestradora são `HostOnly`; conferir a fonte pública do SMAPI e testar com dois jogadores antes de anunciar suporte a multiplayer (Verification Required 2).
- **Split-screen pode disparar os eventos de ciclo uma vez por tela.** Mitigação: a pipeline roda só com `Context.IsMainPlayer` e com uma marca por dia; testar em split-screen (Verification Required 5).
- **Ordem entre mods:** o SMAPI não garante a ordem entre handlers de mods diferentes. Mitigação: o mod depende só da ordem interna do Kernel.
- **`modData` na criação inicial do save:** a marca do primeiro núcleo pode não persistir se o save for criado e fechado no mesmo dia. Mitigação: entrega idempotente (conferir se o jogador já tem um núcleo ou um golem antes de dar outro) e teste da criação inicial (Verification Required 3).
- **Log de experiência sem limite** faria cada noite ficar mais cara. Mitigação: o `learning-pipeline.md` limita ou amostra o log; cada noite avança pelo menos uma unidade por golem.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| `design/gdd/systems-index.md`, sistema 1 | A Fundação é dona de bootstrap, `ModConfig`, i18n, registro de conteúdo e da ordem do `DayEnding` (o treino termina antes do save) | Kernel, `ModConfig`, i18n, `ContentRegistry` e a pipeline da noite |
| `design/gdd/systems-index.md`, sistema 18 (Learning Pipeline) | Treino no `DayEnding` com orçamento | Fases 2 e 3: cópia, unidades limitadas, rodízio entre golens, troca por golem; tamanho da unidade e limite do log ficam com o `learning-pipeline.md` |
| `design/gdd/systems-index.md`, sistema 6 (Persistence) | A persistência orquestra os participantes do save (`ISaveParticipant`), com versão e migração | Só a orquestradora recebe `SaveWriter`/`SaveReader`; regra do último bloco bom; formato do objeto raiz fica no `golem-entity.md` |
| `design/gdd/systems-index.md`, sistemas 5 e 8 | Autoridade do anfitrião desde o MVP | `Authority` no contrato; pipeline e persistência só no anfitrião; sistemas `Everywhere` conferem `IsMainPlayer` |
| `design/gdd/systems-index.md`, sistemas 11, 21, 22, 25 e 31 | Captura por evidência, editor de área, expressão, menu e transporte do multiplayer precisam de eventos fora do ciclo | Lista de assinaturas diretas com `Kernel.Guard` |
| `design/gdd/systems-index.md`, sistema 28 (Cores) | O item núcleo existe no jogo e o primeiro é dado | `ContentRegistry` declara o item; a marca em `modData` torna a entrega única (quem entrega é o GDD dos núcleos) |
| `design/art/art-bible.md`, Seção 7 (decisão de 2026-11-27) | Rótulos de competência como opção de acessibilidade no `ModConfig`, desligada por padrão, em texto i18n | Opção do jogador em `ModConfig` e texto por `Translation` |

## Performance Implications
- **CPU**: o despacho do Kernel e o `Guard` são desprezíveis; a pipeline da noite roda uma vez por dia, limitada pelo orçamento (provisório, 1500 ms) mais uma unidade. `OnTick` chama só sistemas que implementam o método.
- **Memory**: a cópia da rede durante o treino dobra temporariamente o uso de memória da rede (centenas de parâmetros no Spike 3, desprezível). A orquestradora guarda o último bloco bom de cada participante (o mesmo tamanho do save do mod).
- **Load Time**: leitura dos JSON de dados e da config em `GameLaunched`, e do objeto raiz em `SaveLoaded`, uma vez.
- **Network**: nenhum por este ADR; o transporte do multiplayer é decisão posterior.

## Migration Plan
Não há código anterior. O projeto `src/Golemancy/` nasce já com esta estrutura. Os mods dos spikes em `prototypes/` não são migrados (descartáveis).

## Validation Criteria
- Um teste unitário do Kernel com sistemas falsos confirma: a ordem de chamada por evento; que um sistema que lança exceção 3 vezes é desligado e os outros continuam; que o `Guard` aplica o mesmo isolamento; que sistemas `HostOnly` não rodam quando não é o anfitrião; que os contadores zeram no `ReturnedToTitle`.
- Um teste da pipeline confirma: unidades completas ficam e a troca acontece por golem; exceção numa unidade mantém os pesos daquele golem; o rodízio dá pelo menos uma unidade a cada golem; o save acontece em todos os casos.
- Um teste da orquestradora confirma: um participante desligado ou que lança exceção tem o último bloco bom regravado, nunca um bloco vazio.
- No jogo: dormir com golens treinando não atrasa a tela de fim de dia além do aceitável (medir; Verification Required 1) e os pesos treinados sobrevivem ao recarregar o save.
- Uma varredura de código confirma a ausência de `Console.WriteLine`, de texto fixo para o jogador, de `WriteSaveData`/`ReadSaveData` fora da orquestradora e de assinatura de evento do SMAPI fora do Kernel ou sem `Kernel.Guard`.

## Related
- `design/gdd/systems-index.md` (sistema 1; gargalos de propósito; ordem do `DayEnding`)
- `design/gdd/game-concept.md`, `design/art/art-bible.md` (Seção 7)
- `.claude/rules/stardew-modding.md`, `.claude/docs/coding-standards.md`
- `prototypes/golemancy-capture-spike-2026-11-27/SPIKE-NOTE.md`, `prototypes/golemancy-entity-spike-2026-11-27/SPIKE-NOTE.md`, `prototypes/golemancy-brain-spike-2026-11-28/SPIKE-NOTE.md`, `prototypes/golemancy-toolbody-spike-2026-11-28/SPIKE-NOTE.md`
- ADR a escrever: Neural Brain Library (#2), com os requisitos de cópia, troca e unidades listados em ADR Dependencies
