<!-- PROTOTYPE - NOT FOR PRODUCTION -->
# O golem consegue voltar pelo portão?

**Ensaio offline concluído em 6 de dezembro de 2026.** Hipótese: conservar os obstáculos vistos ou aprender a dar mais peso a um portão conhecido pode ajudar o mesmo cérebro a completar uma ida e volta. Usamos o mesmo chão, alvo de ação, orçamento, regra de desistência, pesos de fábrica e sorteios em cada comparação.

## O que aconteceu

Cada célula mostra **ciclos completos em 80 tentativas** no segundo dia. O golem começa ao lado da água, procura um ponto de ação no canteiro e volta a um ponto de ação na água. Nos cenários de mudança, a fazenda foi alterada entre a primeira e a segunda manhã.

| Fazenda | Instalada, com lembranças | Instalada, esquecendo o mapa de manhã | Só visão e objetivo local | Local + pista treinada |
|---|---:|---:|---:|---:|
| Caminho livre | 80 | 80 | 80 | 80 |
| Cerca em L, portão a 4 casas | 27 | 13 | 0 | 0 |
| Cerca em L, portão a 10 casas | 0 | 0 | 0 | 0 |
| Cerca em L, portão a 16 casas | 0 | 0 | 0 | 0 |
| Fechar portão antigo e instalar outro na rota direta | 80 | 80 | 74 | 58 |
| Manter portão e abrir um buraco na cerca | 80 | 80 | 74 | 69 |
| Fechar a única saída | 0 | 0 | 0 | 0 |

- **O L curto distingue as ajudas.** No primeiro dia a política instalada completou 13 ciclos. No segundo, com o mesmo sorteio e as lembranças, completou 27. Dos 80 pares com e sem lembranças, 15 passaram a completar e 1 deixou de completar. A busca chegou a oferecer o primeiro vizinho de uma rota em 615 das decisões da política com lembranças no segundo dia.
- **Um portão que nunca entrou na visão não orienta o golem.** Nos L de 10 e 16 casas, a pista treinada esteve ativa em zero decisões. No L curto chegou a atuar em 1.506 decisões no segundo dia, sem completar uma única volta.
- **Cruzar a abertura e terminar o serviço são resultados diferentes.** Depois da troca de portão, tanto a política local como a treinada passaram pelo acesso novo nos 80 casos. A mediana da primeira passagem foi a sexta decisão. Com a pista treinada, 17 pares que antes completavam passaram a falhar e apenas 1 fez o caminho inverso. As revisitas médias subiram de 1,4 para 4,8 por ciclo iniciado. O local abriu na direção do canteiro; a adaptação a uma passagem nova fora da rota direta continua em aberto.
- **No caminho livre todos gastaram 20 decisões em média.** Com a saída fechada, a busca de acesso recusou o alvo antes do primeiro passo em todas as tentativas. Perder-se em um trajeto possível e receber um alvo inalcançável produzem registros distintos.
- **Decisão de design:** manter os pesos instalados. A pista testada falharia no critério de retenção. O próximo ensaio deve ensinar exploração dos dois lados da cerca e a direção de travessia, com demonstrações de ida e volta e avaliação em mapas reservados. A [proposta dos sistemas 18 e 19](../../../design/gdd/learning-pipeline.md) define como comparar uma evolução com o mesmo golem antes dela.

## O que foi medido

A fábrica é a do Spike 4, `Factory(50, true, 2, 4)`. Para a referência, congelamos uma cópia da política experimental e a confrontamos com a DLL instalada. **57.082 escolhas** coincidiram, passo por passo, sob as mesmas leituras e o mesmo sorteio. SHA-256 da DLL instalada e da compilada da branch: `7C6438CE4DB893F94BD16B474A6493F2E5F995C36DA790D7E95C01B9080F7213`. O ensaio injeta sementes no gerador de passos para formar os pares. No jogo esse gerador segue sua própria sequência.

São 7 cenários × 4 rotações × 20 sorteios × 3 manhãs × 5 modos = **8.400 episódios**. A quinta condição liga o sensor com peso zero. O programa verifica que ela reproduz a política local nos resultados e na assinatura da sequência de posições de cada episódio. A cópia da rede para cada aprendiz tem exatamente os mesmos pesos de fábrica. As rotações usam a faixa de chão do mesmo desenho. A primeira manhã de troca, atalho e fechamento repete o L curto. Cada nova manhã limpa a memória recente como no aparecimento do golem. O mapa observado sobrevive, exceto no controle de memória apagada. Os sorteios são repetidos por trecho para isolar a mudança de mapa e a lembrança. As 8.400 linhas não são 8.400 fazendas ou cérebros independentes.

A pista é uma entrada experimental que indica, para cada candidato, se ele se aproxima ou se afasta de um portão observado. Um único peso aprendido soma essa informação à nota usada no sorteio. A passagem precisa ter entrado no raio de duas casas. Ao observar de novo, uma cerca substitui a lembrança do portão. Depois de atravessar um portão, a pista desliga até o próximo trecho. O alvo do serviço continua disponível à política. A rotina local de objetivos intermediários já existente continua igual entre os dois modos locais. A política instalada usa ainda a busca sobre o mapa observado quando há repetição.

A aula usa outro L, com o portão a duas casas. Um professor simulado demonstra o mesmo trajeto por três noites. O mesmo objeto de rede conserva os pesos originais e aprende só o peso da nova entrada, que passou por 0, 0,32, 0,64 e 0,96. Copiamos esse último valor para as réplicas de avaliação e congelamos o treino. Isso testa a contribuição desse sinal e de uma lição muito estreita. O ensaio com cinco tiers reais, estilos de jogadores diferentes e o cérebro de tarefas segue como experimento proposto.

A busca de acesso usa a ordem de vizinhos do mod, a célula de ação mais próxima a até uma casa da tarefa e o orçamento de três vezes o custo mais 16. A caminhada encerra por 16 repetições sem melhorar a melhor distância ou por esgotar o orçamento. A água conta como bloqueio no sensor, como em `ReadWalkTile`; um portão utilizável permite passagem. O binário é consultado apenas para escolher o passo. A montagem do cenário, a busca de acesso e a desistência são reproduções em C#. O teste inicia ao lado da água e contabiliza chegada aos pontos de ação. Não executa a coleta da água, a animação, a abertura física do portão, o gasto de ticks, a escolha autônoma da tarefa nem a retomada depois do balão. Os testes antigos contavam outras condições de chegada e usam outros denominadores.

[Resultados por cenário e dia](resultados.txt) · [Episódios pareados](episodios.csv). No CSV, `trechos` varia de 0 a 2, `decisoes` inclui esperar e `revisitas` conta cada destino já visitado no trecho. A inversão volta à origem do último deslocamento, mesmo com uma espera no meio. A primeira abertura é a decisão em que o golem pisa na passagem nova. O valor −1 indica que não passou por ela. As médias publicadas incluem as falhas, que podem encurtar a viagem. Para medir velocidade entre métodos, compare o tempo dos pares que terminam e informe as falhas separadamente.

## Como repetir

Na pasta deste README, use um SDK .NET com destino .NET 6, o runtime .NET 6 e a biblioteca MonoGame da sua instalação do Stardew. O projeto é um programa de console.

```powershell
$jogo = 'D:/SteamLibrary/steamapps/common/Stardew Valley'
dotnet build Ensaio.csproj -c Release "-p:GamePath=$jogo"
dotnet bin/Release/net6.0/Ensaio.dll "$jogo/Mods/GolemancyApprentice/GolemancyApprentice.dll" episodios.csv
```

Para repetir a simulação em um computador com MonoGame mas sem a versão experimental instalada, use `-` no lugar da DLL do mod. Nesse caso a contagem de passos conferidos contra o binário será zero. Uma divergência durante a conferência, um passo ilegal, uma saída fechada aceita ou uma alteração de trajetória ao ligar o sensor com peso zero interrompe o ensaio.

## Custo do treino na máquina do jogador

Mediana em milissegundos por atualização, com Ryzen 5900XT (4 threads de treino) e Radeon RX 6750 XT. PyTorch com ROCm, precisão FP32, rede de 19 entradas, 16 unidades com tanh e uma nota por movimento. O teste usa cinco candidatos, máscara dos movimentos legais, entropia cruzada e Adam. O mesmo lote sintético e os mesmos pesos iniciais alimentam cada comparação. Cada medição inclui 8 aquecimentos e 5 blocos de 24 atualizações, com sincronização da GPU por bloco.

| Exemplos por lote | CPU | GPU com lote residente | GPU recebendo o lote da CPU a cada atualização |
|---:|---:|---:|---:|
| 1 | 0,404 | 1,017 | 1,377 |
| 32 | 0,640 | 0,970 | 1,459 |
| 512 | 1,640 | 1,048 | 1,677 |
| 4.096 | 3,895 | 2,866 | 4,377 |

Copiar os 337 parâmetros para um ator na CPU custou 0,269 ms a partir da GPU. Os lotes pequenos favoreceram a CPU. Com 4.096 exemplos residentes, a GPU reduziu o custo do treino, mas o envio a cada atualização consumiu o ganho. O script usa o nome de dispositivo `cuda` que o PyTorch com ROCm expõe para a Radeon. Execute `python medir_treino.py` no ambiente PyTorch desejado. O [registro de tempos e perdas](tempos-treino.txt) inclui mediana, mínimo e máximo dos blocos. O próximo teste de desempenho precisa incluir coleta, fila dos atores, exportação e avaliação com o mesmo orçamento de dados.
