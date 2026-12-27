# 图图桌宠 · 快乐的一天

Vibe Coding 作品 · Windows x64 · .NET Framework 4.8

点一下图图，随机播放 12 种动作之一。按回车时他会探头，连续删除时会鼓腮，等得久了还会趴在桌上睡着。

![图图动作演示](B.gif)

[下载图图 B 版](https://github.com/chenyiping777/tutu-desktop-pet/raw/refs/heads/main/图图B版.exe) · [使用说明](使用说明.txt) · [编译说明](B版编译说明.txt)

## 桌面操作

| 操作 | 功能 |
| --- | --- |
| 双击 | 打开管理台，设置动作和表情 |
| 拖动 / 滚轮 | 移动 / 缩放 |
| 右键 | 播放演示、暂停联动或退出 |
| 单击托盘图标 | 关闭鼠标穿透，恢复交互 |

程序未签名。键鼠联动会响应全局输入，输入密码或共享屏幕前建议右键暂停联动。设置保存在 %LOCALAPPDATA%\YuntuKeyboardPet。

## 从源码构建

在仓库根目录打开 PowerShell，确保 build 目录尚未使用。

```powershell
.\B\make.cmd .\project .\build --ui
```

基于 [Yuntu 的 yt-keyboard-pet](https://github.com/yuntu2026/yt-keyboard-pet) 修改。保留[原项目 MIT 许可](LICENSE.txt)，该许可不涵盖第三方角色素材。

