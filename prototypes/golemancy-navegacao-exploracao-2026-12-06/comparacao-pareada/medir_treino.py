# PROTOTYPE - NOT FOR PRODUCTION
"""Mede treino sintético e cópia para um ator em CPU. Tempos em ms/atualização."""
import statistics
import time

import torch
from torch import nn

SEMENTE = 20261206


def rede():
    return nn.Sequential(nn.Linear(19, 16), nn.Tanh(), nn.Linear(16, 1))


def medir(atualizar, dispositivo):
    def sincronizar():
        if dispositivo == "cuda":
            torch.cuda.synchronize()

    for _ in range(8):
        atualizar()
    sincronizar()
    tempos = []
    for _ in range(5):
        inicio = time.perf_counter()
        for _ in range(24):
            atualizar()
        sincronizar()
        tempos.append((time.perf_counter() - inicio) * 1000 / 24)
    return statistics.median(tempos), min(tempos), max(tempos)


def treino(tamanho, dispositivo, transferir):
    torch.manual_seed(SEMENTE)
    modelo = rede().to(dispositivo)
    otimizador = torch.optim.Adam(modelo.parameters(), lr=0.001, foreach=False)
    gerador = torch.Generator().manual_seed(SEMENTE + tamanho)
    x = torch.randn(tamanho, 5, 19, generator=gerador)
    legais = torch.rand(tamanho, 5, generator=gerador) > 0.25
    legais[:, 4] = True
    professor = x[:, :, 4].masked_fill(~legais, -torch.inf).argmax(1)
    cpu = (x, legais, professor)
    residentes = tuple(t.to(dispositivo) for t in cpu)

    def perda(lote):
        dados, mascara, rotulo = lote
        notas = modelo(dados).squeeze(-1).masked_fill(~mascara, -torch.inf)
        return nn.functional.cross_entropy(notas, rotulo)

    def atualizar():
        lote = tuple(t.to(dispositivo) for t in cpu) if transferir else residentes
        otimizador.zero_grad(set_to_none=True)
        perda(lote).backward()
        otimizador.step()

    tempos = medir(atualizar, dispositivo)
    with torch.no_grad():
        return tempos, perda(residentes).item()


def copia(dispositivo):
    origem, destino = rede().to(dispositivo), rede()
    pares = list(zip(destino.parameters(), origem.parameters()))

    @torch.no_grad()
    def atualizar():
        for alvo, fonte in pares:
            alvo.copy_(fonte)

    return medir(atualizar, dispositivo)


if __name__ == "__main__":
    torch.set_num_threads(4)
    torch.set_num_interop_threads(1)
    print(torch.__version__, torch.version.hip)
    for tamanho in (1, 32, 512, 4096):
        for local, enviar in (("cpu", False), ("cuda", False), ("cuda", True)):
            if local == "cpu" or torch.cuda.is_available():
                print(tamanho, local, enviar, treino(tamanho, local, enviar))
    for local in ("cpu", "cuda"):
        if local == "cpu" or torch.cuda.is_available():
            print("cópia", local, copia(local))
