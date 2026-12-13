# Quina

Arraste um arquivo até a borda da tela e ele vai para o outro computador (ou celular).

> Estado atual: **Marco 0, validação técnica.** Ainda não transfere nada. Este protótipo só testa o gesto na borda, o uso de memória e se o app roda sem administrador.

## Como testar o Marco 0

1. Na aba **Actions** do repositório, abra a execução mais recente de **Compilar** e baixe o artefato **Quina-marco0** (precisa estar logado no GitHub).
2. Extraia o `Quina.exe` em qualquer pasta sua, por exemplo `Downloads`. Não precisa instalar nem ser administrador.
3. Rode o `Quina.exe`. Se aparecer "O Windows protegeu o computador", clique em **Mais informações** e depois **Executar assim mesmo** (o app ainda não é assinado).
4. O Quina aparece como um ícone na bandeja, perto do relógio.

Faça os testes abaixo **no PC de casa e no notebook do trabalho**:

| # | Teste | O que deve acontecer |
| --- | --- | --- |
| 1 | Arraste um arquivo do Explorer até a borda direita da tela | A borda acende em azul, mais forte quanto mais perto; encostando, abre a zona "Soltar para enviar ao PC de casa" |
| 2 | Solte o arquivo na zona | O arquivo "voa" para fora da tela. Nada é enviado ainda; só fica anotado no log |
| 3 | Clique, role e use a barra de rolagem perto da borda direita, sem arrastar nada | Tudo funciona normal, como se o app não existisse |
| 4 | Abra um vídeo em tela cheia ou um jogo e arraste algo até a borda | Nada aparece |
| 5 | Desligue "Efeitos de animação" em Configurações > Acessibilidade e repita o teste 2 | A zona aparece sem animação e o arquivo não voa |
| 6 | Deixe o app parado 5 minutos e clique em **Medir memória** no menu da bandeja | Anote os números |
| 7 | Clique em **Testar recebimento de conexões** e siga as instruções na tela | Anote se o Windows pediu permissão e se o outro PC conseguiu conectar |

No menu da bandeja, **Abrir o log** mostra tudo o que foi registrado (`%LOCALAPPDATA%\Quina\marco0.log`). Mande esse arquivo dos dois PCs para fechar o relatório.

## Compilar

Requer o [.NET 10 SDK](https://dotnet.microsoft.com/download) no Windows.

```
dotnet publish src/Quina.App/Quina.App.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```
