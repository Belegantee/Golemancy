<!-- PROTOTYPE - NOT FOR PRODUCTION -->

# Comparação dos cérebros de vagens

- `dia-01.json` contém a rede de ações depois das 11 demonstrações iniciais.
- `dia-30.json` contém a rede que foi avaliada no dia 30, depois de 29 treinos por resultado. É a primeira semente da simulação, identificada como 1 e avaliada com o sorteio 1001. A tabela agregada usa 16 sementes, então as medidas deste exemplar estão em `avaliacao-semente-01.csv`.

## Comparar no Stardew

1. Abra o Stardew pelo SMAPI e carregue um save de teste como anfitrião. Use o golem e a área que já existem. Para repetir a tarefa completa, ele deve conhecer regar, colher, pegar água e guardar no baú.
2. No console do SMAPI, digite `golem_cerebro_teste dia1`. Deixe o golem trabalhar e observe as idas à água e a ordem das tarefas.
3. Para começar do mesmo estado da fazenda, volte ao título **sem salvar** e carregue o mesmo save. Digite `golem_cerebro_teste dia30` e repita. Os dois arquivos têm os mesmos tipos de entrada e saída. O jogo tem o próprio sorteio e um mapa diferente da bancada, então os tempos não precisam coincidir com o CSV.
4. Para voltar ao cérebro original imediatamente, digite `golem_cerebro_teste original`. Sair ao título também desativa o teste. A troca vale a partir da próxima decisão e não interrompe uma ação já escolhida.

Os arquivos são pesos, não saves. O comando usa a rede de teste somente em memória. Nome, área, ações ensinadas e navegação continuam os do save e do mod. O arquivo original do cérebro continua sendo o que o mod salva e treina normalmente. O aprendizado por resultado só ocorreu no simulador. Para preservar também o estado da fazenda entre as comparações, não durma nem salve no teste.

## Regenerar a partir da raiz do repositório

Use uma pasta de saída nova. A exportação se recusa a sobrescrever os arquivos.

```powershell
dotnet run --project prototypes/golemancy-day-replay-2026-12-05/SimulacaoDia.csproj -c Release -- 30 1 --resultado --vagens20 --exportar-cerebros .\cerebros-vagens-reproduzidos
```
