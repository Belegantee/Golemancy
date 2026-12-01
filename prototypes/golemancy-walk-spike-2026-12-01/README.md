# PROTOTYPE - NOT FOR PRODUCTION — Spike 4: andar e seguir aprendidos (harness offline)

**Pergunta:** uma rede pequena consegue escolher cada passo do golem (andar e seguir aprendidos), com um treino mínimo de fábrica que dê "primeiros passos" desajeitados, e melhorar imitando os passos do jogador, com pouco travamento e custo baixo?

**Status:** concluído em 2026-12-01, veredito **SIM** (no harness). Detalhes em [SPIKE-NOTE.md](SPIKE-NOTE.md); saída completa em [results.txt](results.txt).

**Critério:**
- **SIM:** com um treino de fábrica pequeno, o golem chega ao destino em pelo menos 90% dos trajetos e segue o jogador a até 3 tiles na maior parte do tempo; o estilo do jogador aparece depois de poucas centenas de passos; o custo por passo fica muito abaixo de 0,1 ms.
- **NÃO:** o golem se perde ou trava demais mesmo com treino. **Plano B (decisão do usuário):** voltar ao A\* do Spike 2, que já está pronto.

## Como rodar

```
dotnet run -c Release
```

Leva cerca de 50 s.

## Achados

- Sem treino: chega em 2% dos trajetos. Com 40 a 60 passos de fábrica (DAgger): 93% a 94%. Com 100 ou mais: 97% a 99,5%.
- A visão funciona como sentido de tier: raio 0 a 8 vai de 77% a 99% de chegada em mapas cheios de cercas.
- Com 200 a 600 passos do jogador, o golem passa a andar nas trilhas e a evitar os canteiros como ele.
- 7,5 µs por passo.
- Não testado: reconhecer se o jogador quer ser seguido, obstáculos em movimento, troca de mapa e a sensação na tela.
