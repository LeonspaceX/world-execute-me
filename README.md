<div align="center">
  <img src="icon.ico" alt="world.execute(me); 图标" width="128" height="128">
  <h1>world.execute(me);</h1>
</div>


> [!CAUTION]
> 本项目包含**真实的破坏性功能**，例如修改 MBR/EFI。请务必在完全隔离、无重要数据、关闭Secure Boot的虚拟机中运行“里模式”，否则请使用“表模式”（在知情同意弹窗弹出时点击“否”）运行喵。



这是一个使用 C# WinForms 制作的 world.execute(me); 动效程序喵！使用逐字歌词让动效事件与音频对应，~~只要不是电脑卡顿~~都可以自动完成动画效果。希望你喜欢qwq

## 构建

### 环境要求

- Windows
- Visual Studio 2019 Build Tools
- .NET Framework 4.8 Developer Pack
- Visual Studio 2019 C++ x64 构建工具（MSVC）（用于构建EFI payload）
- FFmpeg，并确保 `ffmpeg` 已加入 `PATH`

当前构建脚本默认从以下路径调用 MSBuild，可以按需修改哦：

```text
C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe
```

### 执行构建

在仓库根目录运行：

```bat
build.bat
```

构建脚本会：

1. 以 Debug 配置构建 `world-execute-me.sln`。
2. 将 `lyrics.json` 和 `wallpaper.png` 复制到输出目录。
3. 使用 FFmpeg 将 `audio.mp3` 解码为程序运行所需的 `audio.wav`。

构建产物位于：

```text
bin\Debug\
```

程序运行时需要以下文件位于可执行文件同一目录，请在传输文件至虚拟机时一并打包喵：

```text
world-execute-me.exe
audio.wav
lyrics.json
wallpaper.png
```

## 安全问题

关于未经授权的、滥用相关的行为报告方式和处理范围请见 [SECURITY.md](SECURITY.md) 喵。

## 免责声明

本项目是一个包含危险系统操作的艺术作品，按现状提供，不保证其适用于任何特定用途，也不保证其行为能够被安全撤销。

你必须在运行前理解源码及其可能造成的影响，并自行负责建立可靠的隔离、快照和数据备份。因构建、运行、修改或分发本项目而导致的系统损坏、数据丢失、服务中断或其他后果，**由相关操作者自行承担，作者不负任何责任**。

不得在未经授权的设备、账户或网络中运行或投放本项目。免责声明不免除任何人遵守当地法律、平台规则以及获得设备所有者明确授权的义务。

## 鸣谢

音乐 By Mili，请支持[正版](https://www.youtube.com/watch?v=ESx_hy1n7HA)谢谢喵，仓库中附带的mp3文件仅供程序运行使用喵

lyrics.json From 网易云音乐，请支持正版谢谢喵

壁纸 By [@silvarie_qwq](https://github.com/silvaire-qwq) 非常感谢喵！

灵感来源 [@BSOD-MEMZ](https://xxtsoft.top/)，感谢大佬的启发喵

特别鸣谢 [@Sptanmok](https://github.com/Sptanmok)&[@RainView-ovo](https://github.com/RainView-ovo)，为本项目提供了极大的支持和宝贵的建议qwq！
