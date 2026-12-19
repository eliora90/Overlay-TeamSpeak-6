# Overlay do TeamSpeak 6 para Windows

[English](README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Polski](README.pl.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Italiano](README.it.md) · **Português (Brasil)** · [Türkçe](README.tr.md)

**Veja quem está falando no TeamSpeak 6 sem sair do jogo.** O TS6 Overlay mostra os participantes do seu canal de voz. O nome de quem fala aparece em negrito com uma borda colorida. Se duas pessoas falarem ao mesmo tempo, as duas ficam em destaque. Ícones vermelhos diferentes indicam microfone e áudio desativados.

**[Baixar a versão mais recente para Windows x64](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [Licença MIT](LICENSE)

O overlay funciona no Windows 10 e 11 de 64 bits com o cliente beta **TeamSpeak 6.0.0-beta5.3**. Este projeto independente oferece uma interface em dez idiomas. Este guia é da versão 1.1.1 do overlay.

![Overlay do TeamSpeak 6 com destaque para quem fala e ícones de áudio em três níveis de transparência](assets/screenshots/teamspeak-6-overlay.png)

## Como conectar o overlay ao TS6

1. Abra o TeamSpeak 6 no mesmo PC e entre em um canal de voz. Só precisa instalar o programa quem quiser ver o overlay. Não é preciso ter um bot ou acesso de administrador ao servidor.
2. Nas configurações do TeamSpeak, habilite **Remote Apps** e confira a porta. O TS6 Overlay usa a porta **5899** por padrão. Se você já usa um aplicativo como o Stream Deck, informe na aba **Aplicativo** a mesma porta configurada no TeamSpeak.
3. Baixe o arquivo EXE em **Assets**, salve-o em uma pasta permanente e execute-o. A versão para Windows inclui o .NET. Autorize o **TS6 Overlay** quando o TeamSpeak solicitar.
4. Clique com o botão direito no ícone da área de notificação do Windows e abra **Settings**. Cada nova versão inicia em inglês na primeira execução. Selecione **Português (Brasil)** no topo da janela e clique em **Salvar**.

**Mover o overlay.** Com as configurações abertas, arraste qualquer nome na área de trabalho para mover a lista inteira. A posição é salva assim que você solta o botão do mouse. Ao fechar as configurações, o bloqueio volta ao estado anterior.

Use `Alt+T` ou clique duas vezes no ícone para mostrar ou ocultar o painel. Para mudar a posição, escolha **Mover sobreposição**, arraste um nome e selecione **Bloquear sobreposição**.

## Aparência e cores

- Selecione **Só quem está falando** e desative **Mostrar mensagens de status no jogo** em **Aplicativo** para deixar a tela livre quando ninguém estiver falando.
- Em **Sobreposição**, ajuste o tamanho da fonte, o alinhamento, a largura do painel e a posição dos avatares. Em **Cores**, escolha as cores do texto, do destaque e do fundo. A opção **Transparência das etiquetas** afeta apenas o fundo. Mesmo com 100%, os nomes, as bordas, os avatares e os ícones continuam visíveis.
- As alterações aparecem na hora na prévia e no jogo. **Salvar** mantém a janela aberta. **Cancelar** ou Esc desfaz apenas as mudanças feitas desde a última vez que você salvou.

![Configurações da sobreposição em português do Brasil com prévia e cores](assets/screenshots/pt-BR-overlay.png)

## Mostrar o nome ao lado do apelido

Cada jogador pode clicar no próprio apelido no TeamSpeak, selecionar o lápis e inserir um nome como `Bia` no campo **Descrição** do cliente. Depois de salvar, selecione **Apelido e nome da descrição** no TS6 Overlay para ver `Nick (Bia)`. Se a descrição estiver vazia, só aparece o apelido.

## Conexão e atualizações

Na aba **Aplicativo** você pode configurar a porta, o atalho, a inicialização com o Windows e o envio dos cliques para o jogo. O status da conexão aparece na parte inferior da janela.

Clique em **Buscar atualizações** para comparar sua versão com a versão estável mais recente no GitHub. A opção **Verificar atualizações ao iniciar** vem desativada. Se houver uma atualização, clique em **Abrir GitHub** e baixe o novo EXE. Feche a versão anterior com **Sair** antes de substituir o arquivo. A instalação é manual.

![Aba Aplicativo com a porta do TeamSpeak e a busca de atualizações em português do Brasil](assets/screenshots/pt-BR-application.png)

## Solução de problemas e dados locais

Se a lista estiver vazia, confira a porta, a autorização e o canal de voz. Quando há vários servidores conectados, o TS6 Overlay usa a primeira conexão. Se o overlay não aparecer em tela cheia, experimente o modo de janela sem bordas.

O TS6 Overlay se conecta ao TeamSpeak localmente por `127.0.0.1`, baixa avatares e consulta o GitHub ao buscar atualizações. Não envia telemetria. As configurações e a chave ficam em `%LocalAppData%\TS6Overlay\`. Não compartilhe o arquivo `apikey-<port>.bin`. O Windows protege a chave com a sua conta de usuário. Ao atualizar para a versão 1.1.1, talvez seja necessário autorizar o TS6 Overlay novamente no TeamSpeak.

**Ao atualizar para a versão 1.1.1**, desative a inicialização automática da versão anterior e feche-a pela bandeja do sistema. Para manter suas configurações, copie apenas o arquivo `config.json` do perfil antigo para a nova pasta antes de executar a nova versão pela primeira vez.

[Compilar a partir do código-fonte (em inglês)](README.md#building-from-source)

A primeira versão foi criada com vibe coding no Hermes Agent (OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713). A atualização v1.1.1 foi desenvolvida no Codex com ChatGPT 6.3-Astra.

## Apoie o projeto

Se o overlay te ajuda e você quiser agradecer, pode apoiar o projeto com uma doação. Confira a moeda e a rede antes de enviar.

**ETH · Ethereum**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```

**BTC · Bitcoin**

```
bc1q89lj338xc7m76s92mmem7am0pfa59mchcmu7ze
```

**TRX · TRON**

```
TDRiD5UBuSNdTcpq2YUsLY7ap5ePRgQNTd
```

**BNB · BNB Smart Chain (BSC)**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```
