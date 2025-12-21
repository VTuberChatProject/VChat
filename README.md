<p align="center">
  <img src="/Docs/Images/VChatTinyFullLogo.png" />
</p>


轻量、快捷的用于无声系虚拟主播直播的桌面端文字发送工具，适配 EchoLive 与VTypeWriter。

![](https://img.shields.io/github/license/VTuberChatProject/VChatTiny?style=for-the-badge&logo=gplv3&logoSize=auto&logoColor=%23BD0000)
![](https://img.shields.io/badge/WPF-10.0-%2350b1ca?style=for-the-badge)
![](https://img.shields.io/badge/dotnet-10.0-%23512BD4?style=for-the-badge&logo=dotnet&logoSize=auto&logoColor=%23512BD4)
![](https://img.shields.io/github/v/release/VTuberChatProject/VChatTiny?style=for-the-badge&color=%23ffb18f&logo=github&logoColor=%23181717&logoSize=auto)
![](https://img.shields.io/github/downloads/VTuberChatProject/VChatTiny/total?style=for-the-badge&logo=github&logoColor=%23181717&logoSize=auto)
![](https://img.shields.io/github/stars/VTuberChatProject/VChatTiny?style=for-the-badge&logo=github&logoColor=%23181717&logoSize=auto)
![](https://img.shields.io/github/v/release/sheep-realms/Echo-Live?style=for-the-badge&color=%234cae4f&label=Echo-Live)
![](https://img.shields.io/badge/vtypewriter-%3E%3D1.0.0-%23a2a2a2?style=for-the-badge&logo=unity&logoSize=auto)



---

## 特性
- 快捷文本列表：常用语一键添加、发送与删除
- 全局快捷键触发「快速发送」窗口（默认 `Ctrl+Space`）
- 便捷配置面板：端口、快捷键、昵称、头像本地选择
- 头像自动复制与重命名：始终使用 `/avatar.扩展名` 的统一地址
- 配置与数据本地持久化，轻量无侵入

## 截图
- 主界面：快捷文本列表 + 输入区 + 配置入口
- 快速发送：由全局快捷键弹出的小窗
- 配置面板：端口、快捷键、昵称、头像选择
（请根据实际效果补充图片）

## 开发运行
- 环境要求：Windows + .NET 10 Desktop（WPF）
- 克隆项目并构建
  - `dotnet build`
- 运行
  - `dotnet run`

## 使用说明
- 快捷文本
  - 在主界面输入文本后点击「添加快捷文本」
  - 列表项支持「发送」「删除」
- 全局快捷键
  - 默认 `Ctrl+Space`，可在配置面板中修改
  - 注册失败会提示一次并停止自动重试，避免频繁弹窗与卡顿
  - 变更快捷键后会重新尝试注册
- 配置面板
  - 点击主界面操作栏「配置」打开
  - 支持端口、快捷键、昵称、头像选择
  - 头像选择会将文件复制到 `.\\assets\\avatar.<扩展名>` 并在配置文件中写入地址 `/avatar.<扩展名>`
- 与VTypeWriter打字姬联动
  - 将当前消息写入 `%AppData%\\VTypewriter\\VTypewriterText.txt`
- 与EchoLive联动
  - 通过VChatWebServer发送EchoLive标准的消息
- 历史记录支持
  - 接入VChatDanmakuFrontend
## 配置与数据
- 路径：`%AppData%\\VChatTiny\\`
- 快捷文本：`quick_messages.txt`（每行一条）
- 配置文件：`config.txt`（逐行）
  1. 端口（默认 `5000`）
  2. 快捷键（默认 `Ctrl+Space`）
  3. 昵称（默认 `未命名`）
  4. 头像地址（固定为 `/avatar.<扩展名>`）

## 技术栈
- WPF（.NET 10 Windows）
- MVVM：CommunityToolkit.Mvvm
- 现代样式：iNKORE.UI.WPF.Modern

## 常见问题
- 全局快捷键注册失败
  - 原因：被其他程序占用或权限不足
  - 行为：提示一次并停止自动重试
  - 解决：在配置面板调整为不冲突的组合，如 `Ctrl+Shift+Enter`
