# Instruções para agentes (GPT/Codex e outros)

Golemancy é um mod de Stardew Valley 1.6 (SMAPI 4.x, C#/.NET 6). Antes de qualquer trabalho:

1. Leia [`docs/ESTADO-DO-PROJETO.md`](docs/ESTADO-DO-PROJETO.md): o que já está pronto e funcionando.
2. Leia [`docs/CRONOGRAMA.md`](docs/CRONOGRAMA.md): os objetivos, em ordem. Escolha um item marcado como "livre", escreva seu nome nele e mude para 🟡 no seu PR. Ao terminar, marque ✅ e aponte onde está a prova.
3. Trabalhe **na sua própria branch** (hoje `proto/continuacao-codex`), atualizada a partir da `main`, e abra um pull request. O Claude trabalha direto na `main`; nada entra na `main` sem revisão.
4. Escreva em **português do Brasil**, em palavras simples (documentos e textos do jogo).
5. Siga `.claude/rules/stardew-modding.md` e `CLAUDE.md`. Não invente APIs do jogo: confira no wiki de modding ou no código do jogo.
