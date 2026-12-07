<!-- PROTOTYPE - NOT FOR PRODUCTION -->
# Setas visíveis por tier

Ensaio offline encerrado em 07/12/2026. Testamos se duas direções locais ajudam o golem a descobrir uma saída e a repetir o trajeto depois de uma demonstração. A saída conta ao pisar do lado de fora após atravessar o portão. O ciclo completo exige chegar ao destino e voltar ao início.

| Tier experimental | Alcance em casas | Direções distinguíveis | Atravessou o L de 4 casas sem aula | Atravessou o L de 16 casas sem aula |
|---|---:|---:|---:|---:|
| Pedra | 2 | 4 | 0/48 | 0/48 |
| Cobre | 4 | 6 | 0/48 | 0/48 |
| Ferro | 7 | 8 | 3/48 | 0/48 |
| Ouro | 11 | 12 | 8/48 | 0/48 |
| Irídio | 18 | 16 | 4/48 | 0/48 |

A tabela usa direção e comprimento. No L curto, as medianas entre quem atravessou foram 9 decisões para Ferro, 5 para Ouro e 5 para Irídio. Nenhum desses cinco modos terminou a ida e volta no L curto sem aula. A referência da política instalada concluiu 10/48 no mesmo desenho. No L longo, o Irídio com apenas a direção atravessou 1/48 e não concluiu a volta. O comprimento e a maior precisão não produziram uma progressão consistente.

O Pedra conseguiu aprender parte do caminho curto. Após seis demonstrações corretivas no mesmo mapa, atravessou em 21/48 e completou a ida e volta em 9/48. No L de 16 casas, continuou em 0/48 travessias. Na versão que só aprende ao concluir um trecho por conta própria, seis dias de prática também não deram ao Pedra uma primeira travessia no L curto.

## O que a rede recebeu

A rede original de 19 entradas mantém os pesos de fábrica e avalia os passos legais e esperar, usando a direção do destino. Até duas setas descrevem trechos em linha de visão. O sensor prioriza o destino visível, passagens estreitas reconhecíveis pelo chão e, em seguida, trechos livres. Ele distingue direções e mede distâncias dentro do raio de cada tier. A primeira e a segunda seta ocupam entradas separadas. A direção não aponta através do canto de um bloqueio. O sensor informa também se reconheceu uma passagem estreita, informação adicional à direção e ao comprimento.

Uma camada treinada com 25.033 exemplos sintéticos ajusta a nota dos candidatos. O sorteio final reserva 12% da distribuição à rede original. Os outros 88% também partem das notas originais, acrescidas das informações das setas e das preferências pessoais. Os 12% são uma escolha experimental comum a todos os tiers. As 64 notas usadas para conferir a rede de fábrica foram idênticas antes e depois do ensaio. A busca global foi usada pelo professor simulado e para o orçamento e as medidas. O aluno recebe apenas informações locais e o rumo do destino.

Em um rastro do Irídio no L longo, a primeira seta apontou corretamente para o portão a 16 casas. A probabilidade de dar o primeiro passo nessa direção chegou a 81%. Depois de se desviar, ele perdeu a seta da passagem e voltou a favorecer o destino direto. Esse rastro ajuda a explicar uma falha concreta; os 48 episódios medem a frequência de travessia.

## Resultados e reprodução

O [CSV dos episódios](episodios.csv) contém 16.128 avaliações. Cada comparação usa quatro rotações e 12 sementes por desenho. O CSV separa direção apenas, direção com comprimento, ausência de setas e a referência anterior. Inclui combinações de raio curto com precisão alta e raio longo com precisão baixa. As avaliações de aprendizado usam o mesmo sorteio da tentativa inicial. Prática reforça trechos concluídos. As aulas repetem trajetos de um professor simulado, com reforço fixo ou uma correção que considera a probabilidade do passo demonstrado. O L de 14 casas foi acrescentado para a última comparação.

Na pasta do ensaio, ajuste o caminho da instalação que contém MonoGame e execute:

```powershell
dotnet build Setas.csproj -c Release "-p:GamePath=D:/SteamLibrary/steamapps/common/Stardew Valley"
dotnet bin/Release/net6.0/Setas.dll episodios.csv
```

O argumento `--rastro` imprime as setas e probabilidades de um exemplo. No CSV, `cruzou_na_decisao` vale −1 quando a saída não foi atravessada, inclusive no controle de caminho livre, que não tem portão. `trechos=2` indica ciclo completo. Os tempos são decisões de caminhada. Foi usada uma única rede de fábrica, com desenhos sintéticos da mesma família e um beco. Falta validar na fazenda real. Os valores dos tiers continuam experimentais.
