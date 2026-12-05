<!-- PROTOTYPE - NOT FOR PRODUCTION -->

# Repetição de um dia de fazenda

**Pergunta.** Depois de uma lição inicial, quantos dias do mesmo trabalho são necessários para o golem desperdiçar menos água sem deixar de regar ou colher?

**Como rodar.** Na raiz do repositório, com SDK .NET e runtime .NET 6:

```powershell
dotnet run --project prototypes/golemancy-day-replay-2026-12-05/SimulacaoDia.csproj -c Release -- 30 16 --resultado
```

Os argumentos são dias e sementes. O programa imprime CSV. Sem `--resultado`, roda só o controle e a repetição de demonstrações. A simulação compila os arquivos reais `Brain.cs`, `StepPolicy.cs` e o Spike 4 diretamente do repositório. Usa um tipo local para as coordenadas e roda sem Stardew ou SMAPI.

## Método

- Todo dia começa com o mesmo terreno, 18 quadrados arados secos sem cultivo, 12 culturas maduras já molhadas, uma fonte, um baú, bolsa vazia e mãos vazias. Há oito regas por carga e dez itens na bolsa. Colher e guardar derrubam a água nas mãos. O fim do trabalho descarta a água restante, como no recolher. O percurso de volta não entra na medição.
- Todos recebem as mesmas 11 demonstrações iniciais. A rede escolhe regar, colher, reabastecer ou guardar entre candidatos legais, com os atributos, a temperatura, o corte de probabilidades e o treino imitativo do protótipo. O roteiro das demonstrações não roda durante o trabalho autônomo.
- **Congelado.** Sem ajustes após a lição. Com a mesma semente de decisão, o resultado de cada dia deve ser idêntico.
- **Repetição.** Trinta épocas por noite sobre as 11 demonstrações iniciais, como no Stardew. O protótipo atual grava exemplos observados no Modo Seguir e treina sobre eles em `OnDayEnding`. O resultado das próprias decisões não entra no treino do jogo.
- **Resultado.** Experimento opcional no simulador. Depois da lição inicial, faz uma rodada de trabalho autônomo por noite com sorteio independente da avaliação. Atualiza a mesma rede com REINFORCE, adaptado de `Learn.Practice` do Spike 3. A pontuação vem de regas e colheitas realizadas, com desconto pelo desperdício, pelo tempo usado e por trajetos que falham. Não prescreve qual ação vem primeiro.
- As avaliações usam os mesmos sorteios por semente em todos os dias e modos. Os sorteios do treino experimental são independentes. O dia 1 é o mesmo ponto de partida para os três modos. As médias dão o mesmo peso a cada semente. Regas por viagem divide o total de regas pelo total de visitas à fonte, incluindo visitas para completar uma carga parcial. Descarte conta unidades de água, e não animações.

## Limites

O cenário de bancada é fixo. O simulador usa a rede real, uma grade aberta simplificada e tempos discretos aproximados para deslocamento, ação e descarte. A observação inicial parte de estados sintéticos. Eventos de captura do SMAPI, chuva, aspersores, bônus de colheita, detritos, portas, trânsito de NPCs, reservas e saves ficam fora. Os ticks medem o tempo modelado até parar o trabalho. Os resultados medem desempenho neste canteiro e não estimam dias necessários numa fazenda diferente.

## Resultados de 30 dias e 16 sementes

Todos os modos completaram as 18 regas e 12 colheitas, sem percurso falho nas avaliações. As unidades de descarte e regas por viagem são médias neste cenário.

| Modo | Dia | Água descartada | Regas por viagem | Ticks até parar |
|---|---:|---:|---:|---:|
| Congelado | 1 a 30 | 58,94 | 1,48 | 8.444,5 |
| Repetição | 2 | 31,75 | 2,36 | 7.330,0 |
| Repetição | 30 | 26,81 | 2,50 | 6.793,5 |
| Resultado | 12 | 45,69 | 1,90 | 7.255,4 |
| Resultado | 30 | 22,38 | 3,24 | 5.504,6 |

Para descrever a curva, usei como melhora sustentada três dias seguidos com descarte pelo menos 20% abaixo do controle e sem perda de trabalho. A repetição atingiu o critério nos dias 2 a 4. O experimento por resultado atingiu nos dias 12 a 14. Esse recorte é descritivo.

A curva completa está em [resultados-30dias-16sementes.csv](resultados-30dias-16sementes.csv).

## Cenário de 20 vagens

```powershell
dotnet run --project prototypes/golemancy-day-replay-2026-12-05/SimulacaoDia.csproj -c Release -- 30 16 --resultado --vagens20
```

São 20 pés de vagem em treliças, em dois blocos de cinco por duas fileiras, separados por um corredor horizontal. Todos começam maduros e secos. Para garantir uma rega e uma colheita por planta, esta bancada só deixa colher cada pé depois de ele ser regado. Isso é uma regra do cenário, não uma condição de maturação ou colheita do Stardew. Cada pé produz uma unidade e continua bloqueando a passagem após a colheita. A rede decide como intercalar rega, colheita, idas à água e ao baú. Cada modo recebe as mesmas 11 observações iniciais deste cenário.

O tempo até completar é registrado no instante em que terminam **as duas contagens**, 20 regas e 20 colheitas. Entrega ao baú após esse instante e descarte final ficam fora desse tempo, mas entram em `ticks_medios`. O modelo usa 26 ticks por quadrado andado, 12 ticks por decisão de ficar parado e 54 ticks por ação de trabalho ou animação de descarte. Um alvo cujo percurso falha fica suspenso por 600 ticks. O teto diário é 32.760 ticks simulados. Essas unidades não são tempo de processamento nem uma estimativa calibrada do relógio do Stardew. Christian observou término às 10h20 em jogo, com horário inicial ainda desconhecido. O simulador não foi ajustado para produzir 10h20.

A média, mínimo e máximo de tempo até completar incluem apenas sementes que chegaram a 20/20. As colunas de completos e incompletos mostram o denominador para cada dia e modo, e as médias de regas e colheitas incluem todas as sementes. O [CSV das vagens](resultados-vagens20-30dias-16sementes.csv) tem a curva diária dos três modos. O cenário anterior continua disponível sem `--vagens20`.

## Replay de uma cópia do dia 6

O preparador lê apenas uma pasta privada contendo a cópia do XML do save, o JSON original do cérebro com o mesmo nome e o mapa padrão da instalação. Ele produz uma variante com as 20 vagens em ponto de colheita e um JSON da fazenda para o simulador. O contador de rebrota das vagens muda para zero; as outras plantas e a umidade são preservadas.

```powershell
$sim = 'prototypes/golemancy-day-replay-2026-12-05'
pwsh -File "$sim/Preparar-ReplayDia6.ps1" -PastaPrivada $copia -IdDaCopia $nomeDaPastaDoSave
dotnet run --project "$sim/SimulacaoDia.csproj" -c Release -- --replay-dia6 "$copia/cenario-maduro.json" "$copia/$nomeDaPastaDoSave.json" "$copia/resultados" 16
```

Este modo mantém os pesos e as ações desbloqueadas do cérebro copiado, usa o mapa Farm.xnb e sobrepõe obstáculos persistidos no save. A versão offline usa aproximações para colisão dinâmica, tempos, disponibilidade da água e estoque do baú. Ela não reproduz o estado aleatório de uma sessão ao vivo nem o motor completo do jogo.

Save, cérebro do jogador, variante XML, mapa derivado e logs com coordenadas ficam em pasta privada ignorada pelo Git. Só código e documentação genérica entram no repositório.
