# Endfield Steam Bridge

> **个人自用分支。** 本仓库是 [SoledadAki/endfield-steam-bridge](https://github.com/SoledadAki/endfield-steam-bridge) v0.2.8 的个人 fork，改动的唯一目的是让工具在自己这台机器上与 MaaEnd 共存，没有针对其他环境做过兼容性验证。使用前请先看文末的「本分支改动」。上游版本请以上游仓库和 Release 为准。

通过 Steam 启动已有的国服客户端，无需下载 Steam 国际服。支持 Steam 游玩时长、Shift+Tab 叠加层和 F12 截图。

## 下载 v0.2.8

标准版与双启动特别版在同一个 [Release](https://github.com/SoledadAki/endfield-steam-bridge/releases/tag/v0.2.8) 中发布，按需下载一个即可。

| 版本 | 支持的游戏 | 下载 |
| --- | --- | --- |
| 标准版 | 终末地官服 / Bilibili 服 | [标准版](https://github.com/SoledadAki/endfield-steam-bridge/releases/download/v0.2.8/EndfieldSteamBridge_v0.2.8_standard.zip) |
| 官服明日方舟+终末地特别版 | 终末地官服 + 明日方舟官服 | [双启动特别版](https://github.com/SoledadAki/endfield-steam-bridge/releases/download/v0.2.8/EndfieldSteamBridge_v0.2.8_dual.zip) |

标准版运行 `EndfieldSteamBridge.exe`，双启动特别版运行 `EndfieldArknightsBridge.exe`。两个版本均为 Windows x64 程序包。

## 使用方法

1. 登录 Steam，将《明日方舟：终末地》加入游戏库；安装并登录对应国服客户端。
2. 退出游戏和鹰角启动器，解压程序包，以管理员身份运行工具。
3. 确认游戏路径并载入国服，之后从 Steam 开始游戏。
4. 双启动特别版会显示游戏选择界面，可启动终末地官服或明日方舟官服。

双启动特别版中，两款游戏的游玩时长与截图均归入 Steam《明日方舟：终末地》。

国际服发布新版本后，Steam 会提示更新并尝试下载整个国际服。载入后会在登录 Windows 时运行一个后台辅助任务：发现 Steam 标记更新时，若没有运行游戏、启动器或本工具，它会自动重启一次 Steam 并同步版本号，Steam 便保持“开始游戏”，不会下载国际服。也可退出游戏和启动器后，在本工具中点击“同步游戏更新”手动同步。请不要在 Steam 中点击更新。国服本体请照常在鹰角启动器中更新：从 Steam 开始游戏后，若启动器显示需要下载或更新，本工具不会自动点击，请直接在启动器中更新，完成后手动点击开始游戏；关闭启动器即结束 Steam 本次运行。

升级、切换服务器或切换版本前，请退出游戏和启动器，在新版中点击“撤回载入国服”，再重新载入。新版支持恢复旧版载入记录及旧版曾修改的启动设置。

## 演示

### Steam 游戏内叠加层

![终末地国服内的 Steam 叠加层、游玩时长与好友状态](docs/images/steam-overlay.png)

### Steam 截图与游玩记录

![Steam 游戏库中的游戏截图、分享与游玩记录](docs/images/steam-screenshots.png)

### 双启动特别版游戏选择

![双启动特别版选择终末地官服或明日方舟官服](docs/images/dual-launcher.png)

## 环境与源码

Windows 10/11 x64，.NET Framework 4.8。MIT 开源协议。

- `EndfieldSteamBridge/`：标准版源码。
- `EndfieldArknightsBridge/`：双启动特别版源码。

源码可从仓库下载，或在 Release 中选择 GitHub 自动生成的 Source code。构建与测试分别运行对应项目目录中的 `build.ps1` 与 `test.ps1`。

## 本分支改动

只改动了标准版 `EndfieldSteamBridge/`，双启动特别版 `EndfieldArknightsBridge/` 未同步。以下按改动目的列出，便于回滚或对照上游。

**新增：与 MaaEnd 共存**

- MaaEnd 会遍历进程找游戏本体。桥接壳 `Endfield.exe`（与游戏同名）在启动器运行期间一直存在，容易被误判成"已有一个 Endfield.exe"，导致区服探测报 `multiple Endfield.exe directories found`、滑索坐标与 UID 识别失败。现在在启动器稳定运行 5 秒后，把壳改名为 `Endfield.bridge.exe`；游戏和桥接壳都退出时改回 `Endfield.exe`。
- 还原点有三处，避免残留改名的副本：一是 `Bridge()` 的 `finally`；二是 Steam 停止本次运行时，壳被强杀导致 `finally` 不执行，改由 `WatchBridge()` 在收尾时还原；三是登录后常驻的守护任务每 3 秒巡检一次，发现处于改名状态且没有任何壳进程存活就自动还原（`BridgeParking.Heal()`）。
- 改名与还原各带 20 次 × 250ms 重试，防止文件被占用而失败。

**新增：启动器闪退自动重拉**

- Steam 启动后偶尔拉不起启动器（库显示运行中随即消失）。现在分两种情况：启动器进程从未出现过（真闪退），3 秒内没等到就先还原壳名、等 2 秒立即重拉，最多 3 次；启动器露过面（存活超过 2 秒）之后被关掉，按正常结束处理，10 秒宽限后收尾，不再重拉。
- 重拉只发生在本次会话内；拉起来并稳定 5 秒后只做隐藏壳名，不再重复干预。

**新增：撤回载入国服时一并清理**

点「撤回载入国服」后，除原有的 Steam 清单与安装记录还原外，还会自动处理：

- 先停掉常驻守护任务（`ScheduledTasks.Stop`），再结束没有窗口的 `EndfieldSteamBridge.exe` 实例——只删任务定义不会终止已在跑的那份，它会继续每 3 秒巡检并把 Steam 启动壳重新铺回去。有窗口的管理端不会被误杀。
- 把崩溃或强制结束留下的 `Endfield.bridge.exe` 改名副本、`.tmp` 临时文件一起删掉，否则桥接目录非空，整个目录会残留下来。
- 删除 `<载入时选中的启动器目录>\Steam\Launcher.exe`，并且只在这个 `Steam` 文件夹**已经空了**的情况下连文件夹一起删；如果里面本来就有别的文件，文件夹保留。
- 注意：Steam 库里的条目指向的就是这个 `Launcher.exe`，撤回后条目会指向一个不存在的文件，此时从库里点「开始游戏」会提示找不到可执行文件。这是预期状态，重新「一键载入国服」后自动恢复；不想看到这个报错，可以先在 Steam 库里移除该条目，载入后再手动加回。
- 删除 `app\EndfieldBridge.exe` 解出来的前端壳，下次载入时重新解。
- 关闭管理窗口后，再用一个无窗口的 `cmd` 延迟约 3 秒删除整个 `%LOCALAPPDATA%\EndfieldSteamBridge`。正在运行的 exe 无法删除自己，所以这一步只能等进程退出后做（`SelfCleanup`）。你自己下载、双击启动的那份管理器在桌面或下载目录里，不在此文件夹内，不会被删。再次「一键载入国服」会取消待删除标记。

再次「一键载入国服」时这些内容全部按原流程重新生成，不需要手工收拾。

**产物形态**

只需要分发 `EndfieldSteamBridge.exe` 一个文件：`EndfieldBridge.exe`（前端）和 `Launcher.exe`（Steam 启动壳）都是嵌在它里面的资源，载入时自动解出。Actions 只上传这一个 exe。

**启动器与「开始游戏」：交给 MaaEnd**

本工具不自动点击启动器里的「开始游戏」，开始游戏交给 MaaEnd 自动完成。使用前需要：

- 在 MaaEnd 中把启动器设置为国服；
- 手动把启动器指定为程序添加的 Steam 启动壳：载入国服时会在启动器安装目录下新建 `Steam` 文件夹，并写入 `Launcher.exe` 这个文件，完整路径是 `<启动器安装目录>\Steam\Launcher.exe`。启动器装在 `C:\Program Files\Hypergryph Launcher` 时，实际路径就是 `C:\Program Files\Hypergryph Launcher\Steam\Launcher.exe`。

原来的自动点击实现（`AssistStart()`、注入 `QTWEBENGINE_REMOTE_DEBUGGING`、`FindGamePage()` / `Cdp`）已经删掉，启动器不会再带调试端口启动，行为和官方快捷方式一致。页面识别与按钮脚本只保留给 `tests/CoreTests.cs` 的 `--launcher-check` 断言使用，运行时不再调用。

**这个 Steam 启动壳是什么**

`Launcher.exe` 是个很薄的壳，只做一件事：执行 Steam 官方启动命令 `steam://rungameid/4732690`，由 Steam 接管这次启动，然后自己退出。载入国服时写入 `<启动器安装目录>\Steam\Launcher.exe`。

**调整：降低空转开销**

- `WatchBridge()` 的轮询间隔由 500ms 改为 2000ms。实测单次 `Win32_Process` 查询约 37.6ms，500ms 周期在 32 逻辑核机器上约占单核 7.5%，改成 2 秒后约 1.9%。
- 启动器等待循环仍为 500ms（只在本次 Steam 运行期间执行，退出即结束）。

**已知差异**

- 版本号未改，仍为 0.2.8，避免与本机已安装的旧版安装记录冲突。
- `request.json` 的 `DebugPort` 字段保留（只为兼容旧文件反序列化），运行时不再写值。
