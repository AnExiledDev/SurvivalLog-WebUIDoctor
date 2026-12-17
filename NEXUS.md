Name: WebUI Doctor
Summary: Gets the UI back when Survival Log shows its "interface display error". It restarts the game's browser and keeps retrying until the UI returns, then closes the error dialog, gives clicks back and releases a stuck pause. Ctrl+F12 repairs the UI by hand. Menus also redraw 60 times a second by default. Writes nothing to your save. Needs Exiled's Toolkit.

Description (BBCode):
Survival Log draws its menus and HUD with a built-in browser. When that browser crashes and the game's recovery gives up, you are left with an error dialog and a dead UI. WebUI Doctor restarts the browser, keeps trying until the UI is back, and cleans up after the crash.

[size=5]Main features[/size]
[list]
[*][b]Hard restart[/b]: when the game gives up, the mod restarts the game's browser and skips the "automatic recovery has failed" dialog.[/*]
[*][b]Never gives up[/b]: the first retry starts about 2 seconds after the game gives up. If the UI keeps failing, the mod waits longer between tries, about 5 seconds, then 15, then 30, and then 1 minute between every try until the UI is back.[/*]
[*][b]UI repair[/b]: after every recovery it closes the error dialog and gives mouse clicks back to the UI.[/*]
[*][b]Stuck pause release[/b]: a pause left over from the crash is resumed. A pause you set with the speed control is never touched.[/*]
[*][b]Recovery while paused[/b]: the game's recovery waits on game time, which barely moves while paused. The mod runs time at normal speed until the UI is back, then pauses the game again.[/*]
[*][b]Clicks on the world come back[/b]: if clicking an object while the UI was gone left every object unclickable (no menu to explore or sleep), the repair gives those clicks back.[/*]
[*][b]Other UI mods keep working[/b]: the recovered browser gets back the settings those mods need, and if they are still missing, the browser is restarted once more.[/*]
[*][b]UI clock check[/b]: every 15 seconds it makes sure the clock on screen matches the game's time.[/*]
[*][b]Smoother menus[/b]: menus and the HUD redraw 60 times a second instead of 30, so they react to the mouse sooner. You can set anything from 30 to 120 with MenuFrameRate, and a change takes effect the next time you start the game.[/*]
[*][b]Log file[/b]: everything it does goes to BepInEx\webui-doctor.log.[/*]
[/list]

[size=5]Hotkeys[/size]
[list]
[*][b]Ctrl+F12[/b]: repair the UI by hand (gives clicks back on the UI and the world, closes the error dialog, releases a stuck pause).[/*]
[*][b]Ctrl+F11[/b]: checks whether other UI mods can reach the game's page and writes the result to the log. Changes nothing.[/*]
[/list]
These keys are fixed and cannot be changed.

The mod writes nothing into your save. It only restarts the game's browser and resumes a pause it thinks is stuck. You can remove it at any time. The game then shows its error dialog again when its recovery gives up.

Works in English and Chinese.

[size=5]Known issues[/size]
[list]
[*]It cannot stop the browser from crashing. The UI is gone for a few seconds (longer after repeated crashes) while it comes back.[/*]
[*]Ctrl+F12 releases a pause even if the game thinks a window is open. Only a pause you set with the speed control is left alone.[/*]
[*]The leftover error panel is found by its English or Chinese text. In another language you may have to close it yourself.[/*]
[/list]

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.2.24311. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]. Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.20.0 or newer. WebUI Doctor does not load without it. It applies settings changed on the Mod Manager's Mods screen without restarting the game, and keeps Ctrl+F12 and Ctrl+F11 quiet while you type in a text box.[/*]
[*]Windows.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install Exiled's Toolkit the same way: download its zip and extract it into the game folder.[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\WebUIDoctor.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]WebUIDoctor.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder.

[size=5]Configuration[/size]
You can turn the hard restart or the browser log off, or change the menu frame rate, in game on the Mod Manager's Mods screen. You can also edit [font=Courier New]BepInEx\config\com.dev.survivallog.webuidoctor.cfg[/font] while the game is closed. The cfg file explains each setting in English and Chinese, and [url=https://github.com/AnExiledDev/SurvivalLog-WebUIDoctor/blob/main/CONFIG.md]CONFIG.md[/url] lists them all.

[size=5]Feedback[/size]
Found a bug or have an idea? Come say hi in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord for Survival Log[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font] and [font=Courier New]BepInEx\webui-doctor.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord. You can find me in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord[/url] and the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url]. My mods are on the [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam Workshop[/url] too.

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-WebUIDoctor]github.com/AnExiledDev/SurvivalLog-WebUIDoctor[/url]

[line]
[size=5]简体中文[/size]

Survival Log 用内置浏览器绘制菜单和 HUD。当这个浏览器崩溃、游戏的自动恢复也放弃时，你只会看到一个错误对话框和一个无法操作的界面。WebUI Doctor 会重启浏览器，一直重试直到界面恢复，并在崩溃后清理残留问题。

[size=5]主要功能[/size]
[list]
[*][b]强制重启[/b]：游戏放弃时，模组会重启游戏的浏览器，并跳过「自动恢复失败」的对话框。[/*]
[*][b]永不放弃[/b]：游戏放弃后大约 2 秒开始第一次重试。如果界面一直失败，每次重试之间会等得更久：大约 5 秒，然后 15 秒、30 秒，之后每次间隔 1 分钟，直到界面恢复。[/*]
[*][b]界面修复[/b]：每次恢复后关闭错误对话框，并把鼠标点击还给界面。[/*]
[*][b]解除卡住的暂停[/b]：崩溃遗留的暂停会被恢复。你用速度控制设置的暂停不会被改动。[/*]
[*][b]暂停时也能恢复[/b]：游戏的恢复要等游戏时间，而暂停时游戏时间几乎不动。模组会在界面恢复前让时间以正常速度运行，之后再次暂停游戏。[/*]
[*][b]恢复对场景物体的点击[/b]：如果界面消失时点击了物体，导致所有物体都无法点击（没有探索或睡觉菜单），修复会恢复这些点击。[/*]
[*][b]其他界面模组继续工作[/b]：恢复后的浏览器会重新获得这些模组需要的设置。如果仍然缺失，会再重启一次浏览器。[/*]
[*][b]界面时钟检查[/b]：每 15 秒确认一次屏幕上的时钟与游戏时间一致。[/*]
[*][b]更流畅的菜单[/b]：菜单和 HUD 每秒重绘 60 次，而不是 30 次，对鼠标的反应更快。可以用 MenuFrameRate 设为 30 到 120 之间的任意值，改动在下次启动游戏时生效。[/*]
[*][b]日志文件[/b]：它做的每件事都会写入 BepInEx\webui-doctor.log。[/*]
[/list]

[size=5]快捷键[/size]
[list]
[*][b]Ctrl+F12[/b]：手动修复界面（恢复界面和场景物体的点击，关闭错误对话框，解除卡住的暂停）。[/*]
[*][b]Ctrl+F11[/b]：检查其他界面模组能否访问游戏页面，并把结果写入日志。不做任何更改。[/*]
[/list]
这些按键是固定的，不能修改。

模组不会往存档里写入任何内容。它只会重启游戏的浏览器，并恢复它判断为卡住的暂停。你可以随时移除它。移除后，游戏在恢复放弃时会再次显示错误对话框。

支持英文和中文。

[size=5]已知问题[/size]
[list]
[*]它无法阻止浏览器崩溃。恢复期间界面会消失几秒钟（多次崩溃后会更久）。[/*]
[*]即使游戏认为有窗口打开，Ctrl+F12 也会解除暂停。只有你用速度控制设置的暂停不受影响。[/*]
[*]残留的错误面板是通过英文或中文文字识别的。使用其他语言时，你可能需要自己关闭它。[/*]
[/list]

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置要求[/size]
[list]
[*]Survival Log 1.2.24311。游戏更新后模组可能暂时失效，直到模组更新为止。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]，请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.20.0 或更新版本。没有它，WebUI Doctor 无法加载。它让在 Mod Manager 的「模组」界面改动的设置无需重启游戏即可生效，并且在文本框里打字时 Ctrl+F12 和 Ctrl+F11 不会起作用。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]用同样的方式安装 Exiled's Toolkit：下载它的压缩包并解压到游戏目录。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\WebUIDoctor.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]WebUIDoctor.dll[/font]。

[size=5]配置[/size]
如需关闭强制重启或浏览器日志，或修改菜单帧率，可以在游戏内 Mod Manager 的「模组」界面修改（改动立即生效），也可以在游戏关闭时编辑 [font=Courier New]BepInEx\config\com.dev.survivallog.webuidoctor.cfg[/font]。配置文件中每项设置都有中文说明，完整说明见 [url=https://github.com/AnExiledDev/SurvivalLog-WebUIDoctor/blob/main/CONFIG.md]CONFIG.md[/url]（英文）。

[size=5]反馈[/size]
发现 bug 或有好点子？欢迎来 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font] 和 [font=Courier New]BepInEx\webui-doctor.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 和 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。我的模组也发布在 [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam 创意工坊[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-WebUIDoctor]github.com/AnExiledDev/SurvivalLog-WebUIDoctor[/url]
