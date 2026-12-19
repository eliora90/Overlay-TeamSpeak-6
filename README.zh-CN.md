# Windows 版 TeamSpeak 6 游戏悬浮窗

[English](README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Polski](README.pl.md) · **简体中文** · [Español](README.es.md) · [Italiano](README.it.md) · [Português (Brasil)](README.pt-BR.md) · [Türkçe](README.tr.md)

**无需切出游戏，就能看到 TeamSpeak 6 频道里谁在说话。** TS6 Overlay 会显示当前语音频道的成员，用粗体昵称和彩色边框突出显示正在说话的人。多人同时发言时，每个人都会高亮显示。两个红色图标分别表示麦克风已静音和声音已关闭。

**[下载 Windows x64 最新版](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [MIT 许可证](LICENSE)

支持 Windows 10 和 11 的 64 位系统，可配合 **TeamSpeak 6.0.0-beta5.3** 测试版客户端使用。本项目由第三方独立开发，界面支持 10 种语言。以下说明适用于悬浮窗 v1.1.1。

![TeamSpeak 6 悬浮窗在三种背景透明度下的发言高亮和静音图标](assets/screenshots/teamspeak-6-overlay.png)

## 如何连接 TS6

1. 在运行游戏的电脑上打开 TeamSpeak 6，连接服务器并加入语音频道。只有需要查看悬浮窗的人才需要安装本程序，无需机器人或服务器管理员权限。
2. 打开 TeamSpeak 的**设置 → 远程应用（Remote Apps）**，允许访问并记下端口。悬浮窗的默认端口为 **5899**。如果 Stream Deck 等应用已经在使用其他端口，请在悬浮窗的「**应用**」选项卡中填入 TeamSpeak 当前使用的端口。
3. 从发布页的 **Assets** 中下载 EXE 文件，保存到固定文件夹后运行。程序已包含 .NET。首次连接时，请在 TeamSpeak 中允许 **TS6 Overlay** 访问。
4. 右键单击系统托盘中的 TS6 Overlay 图标，选择 **Settings**。每个新版本首次启动时都会使用英语。请在窗口顶部选择「**简体中文**」，然后单击「**保存**」。

**移动悬浮窗。** 打开设置窗口后，在桌面上拖动任意昵称即可移动整个列表。松开鼠标时会自动保存位置。关闭设置后，悬浮窗会恢复之前的锁定状态。

按 `Alt+T` 或双击托盘图标即可显示或隐藏悬浮窗。要更改位置，请在托盘菜单中选择「**移动悬浮窗**」，拖动任意昵称标签，再选择「**锁定悬浮窗**」。

## 发言提示和外观

- 选择「**仅显示正在说话的成员**」，并在「**应用**」中关闭「**在游戏中显示状态消息**」。这样，没人说话时屏幕上就不会显示提示。
- 在「**悬浮窗**」中调整字号、对齐方式、面板宽度和头像位置。「**外观**」区域可以设置文字、发言高亮和背景的颜色。「**标签背景透明度**」滑块只改变背景。即使设为 100%，昵称、边框、头像和静音图标仍然可见。
- 外观变化会立即显示在预览区和游戏悬浮窗中。单击「**保存**」后窗口会保持打开。单击「**取消**」或按 Esc 可以撤销上次保存之后的修改。

![简体中文悬浮窗设置，包含发言预览、颜色选择和透明度滑块](assets/screenshots/zh-CN-overlay.png)

## 在昵称旁显示姓名

每位成员都可以在 TeamSpeak 中单击自己的昵称，再单击铅笔图标，在客户端的「描述」（Description）字段中填写希望显示的姓名并保存。例如，填写“小明”后，在悬浮窗中选择「**昵称和描述中的姓名**」，即可看到 `昵称 (小明)`。描述为空时只显示昵称。

## 连接和检查更新

在「**应用**」选项卡中可以修改端口、快捷键、开机启动和鼠标点击穿透设置。窗口底部会显示连接状态。

单击「**检查更新**」即可与 GitHub 上的最新稳定版进行比较。「**启动时检查更新**」默认关闭。发现新版本后，单击「**打开 GitHub**」并下载新的 EXE 文件。先从托盘菜单中选择「**退出**」，再替换旧文件。程序不会自动下载或安装更新。

![简体中文应用设置中的 TeamSpeak 端口、快捷键和检查更新按钮](assets/screenshots/zh-CN-application.png)

## 常见问题与本地数据

如果列表为空，请检查端口、授权状态和语音频道。同时连接多个服务器时，程序使用第一个连接。如果全屏游戏中看不到悬浮窗，请尝试无边框窗口模式。

程序通过 `127.0.0.1` 连接本机的 TeamSpeak 客户端，按需下载头像，并在检查更新时访问 GitHub。程序不发送遥测数据。设置和授权密钥保存在 `%LocalAppData%\TS6Overlay\` 中，请勿分享 `apikey-<port>.bin` 文件。Windows 使用当前用户账户保护密钥。升级到 v1.1.1 后，TeamSpeak 可能会要求你重新授权 TS6 Overlay。

**升级到 v1.1.1。** 请先关闭旧版的开机自启功能，再通过托盘菜单退出旧版。若要保留设置，请在首次启动新版之前，仅将旧配置文件夹中的 `config.json` 复制到新文件夹。

[从源代码构建（英文）](README.md#building-from-source)

初版通过 Hermes Agent（OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713）采用氛围编程（vibe coding）开发完成。v1.1.1 更新使用 Codex 和 ChatGPT 6.3-Astra 开发。

## 支持项目

如果这个悬浮窗对你有帮助，欢迎打赏，支持项目开发。转账前请核对币种和网络。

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
