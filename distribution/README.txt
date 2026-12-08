CS 1.6 for AutoCAD — v1.2.1 — 2026-12-04
https://github.com/mihonder/AutoCAD-CS/releases/latest

1.2.1 — ОБНОВЛЕНИЕ / PATCH UPDATE / 补丁更新
- RU: После Alt+Tab управление возвращается только для ранее активной игры.
  Для старта игры нажмите F6 или введите команду CS16START после CS16.
- EN: Alt+Tab restores controls only if the game was previously active.
  After CS16, press F6 or enter CS16START to start playing.
- 简体中文：Alt+Tab 返回后，仅在切换前游戏运行时恢复控制。
  输入 CS16 后，按 F6 或输入 CS16START 开始游戏。

НОВОЕ / WHAT'S NEW / 更新
- RU: Китайский язык; H — сложность, 1–19 ботов, цветные контуры, размер
  интерфейса 1–4 (по умолчанию 4), язык и чувствительность мыши 1–100.
  Фигурки без штриховки, оптимизация кадров, исправления текста и выхода.
- EN: Chinese UI; H sets difficulty, 1–19 bots, team outlines, interface
  size 1–4 (default 4), language and mouse sensitivity 1–100.
  Removed actor hatching; optimized frame preparation; fixed text and exit.
- 简体中文：新增中文界面；H 设置难度、1–19 个机器人、队伍轮廓、
  界面大小 1–4（默认 4）、语言及鼠标灵敏度 1–100。
  移除人物排线，优化帧准备，修复文字和退出问题。

ЗАПУСК
1. Полностью закройте AutoCAD, если уже загружали другую версию плагина.
2. Распакуйте архив целиком в удобную папку, сохранив CS16.bundle и лицензии.
3. Откройте AutoCAD и отдельный пустой чертёж.
4. Введите _APPLOAD, выберите CS16.lsp, нажмите «Загрузить» и «Закрыть».
5. Введите CS16. Для старта игры нажмите F6 или введите команду CS16START.

Строгая политика безопасности: при SECURELOAD=2 AutoCAD загружает код только
из доверенных расположений. DLL переносного способа извлекаются в
%LOCALAPPDATA%\CS16\portable\; доверие к папке с LSP не доверяет этому каталогу.
Если политика запрещает загрузку, используйте комплектную CS16.bundle:
закройте AutoCAD, скопируйте папку целиком в
%PROGRAMDATA%\Autodesk\ApplicationPlugins (может потребоваться администратор),
перезапустите AutoCAD, откройте пустой чертёж и введите CS16, без APPLOAD.
Программа не меняет SECURELOAD и TRUSTEDPATHS. Корпоративная политика может
требовать установки администратором. Для удаления закройте AutoCAD и удалите
только установленную папку CS16.bundle. Сначала уберите старую установленную
версию: нельзя одновременно загружать разные сборки.

ЯЗЫК И НАСТРОЙКИ
По умолчанию английский. L → 1 — русский, 2 — English, 3 — 简体中文.
H — настройки игры:
  1 — сложность ботов;
  2 — количество ботов: 1 уменьшить, 2 увеличить, 3 применить;
  3 — цветные контуры (по умолчанию выключены);
  4 — размер интерфейса 1–4 (4 — максимальный и по умолчанию);
  5 — язык: 1 русский, 2 English, 3 简体中文 (клавиша L тоже работает);
  6 — чувствительность мыши: введите целое число 1–100, нажмите Enter.
Чувствительность 10 соответствует прежней. Например, 5 — вдвое медленнее,
20 — вдвое быстрее. Backspace — стереть цифру, Esc — отменить ввод.
Количество: 1–19 ботов. По умолчанию 9 ботов + вы = 5 на 5.
Автобаланс учитывает игрока. При нечётном общем составе лишнее место
получает случайная команда. Применение количества начинает новый раунд.
Союзники — синий контур, противники — красный, включая смену T/CT.
Штриховка фигурок убрана в обоих режимах; штриховка карты сохранена.
Esc — назад, H — закрыть настройки. В обычных меню 0 также возвращает назад;
при вводе чувствительности 0 — часть числа.

УПРАВЛЕНИЕ
WASD — движение; Shift — шаг; Ctrl — присесть; Space — прыгнуть.
ЛКМ — огонь; ПКМ — оптика; 1/2/3 или колесо — оружие.
B — покупка; R — перезарядка; G/E — бросить/подобрать.
M — команда; Tab — счёт; F5 — новый раунд.
После смерти: короткий Space — наблюдение, удержание 1,2 с — новый раунд.
F6 или удержание Esc — освободить управление. Затем CS16STOP завершает сеанс
и восстанавливает вид и настройки CAD. CS16PAUSE / CS16START — пауза / включить управление.
Настройки игры сохраняются между раундами текущего сеанса.

Для полного AutoCAD 2020–2027 на Windows x64.
Используйте ОС, поддерживаемую вашей версией AutoCAD. LT, macOS и x86 исключены.
2020: .NET Framework 4.7; 2021–2024: 4.8; 2025–2026: модуль .NET 8;
2027: .NET 10. AutoCAD 2025.1.4 и 2026.1.2 используют .NET 10;
модуль 2025–2026 также проверяется автономно на .NET 10. Это не гарантия всех
сочетаний AutoCAD, Windows и GPU. На AutoCAD 2020 / LISPSYS=0 пути вне системной
кодировки могут не работать в переносном способе — используйте bundle.
Для китайского нужен установленный Arial Unicode MS, Microsoft YaHei или SimSun.
Шрифты не входят в пакет. Для переносного способа нужны доступная для записи
AppData, MSXML 6 и ADODB.Stream. При ошибке загрузки смотрите историю команд F2.
CS16.lsp содержит все модули и игровые ресурсы; загрузок из сети нет.
Журналы, если каталог доступен: %LOCALAPPDATA%\CS16\logs\v1.2.1\.

Сторонний экспериментальный плагин запускается на риск пользователя
и предоставляется «как есть», без гарантий в пределах применимого закона.
Сохраните важные чертежи; соблюдайте правила организации по установке ПО.
Это неофициальный фан-проект, не связанный с Valve или Autodesk.
Лицензия оригинального кода и исключения: LICENSE.txt и THIRD-PARTY.txt.
В версии 1.2.0 спасибо XT512 за перевод на упрощённый китайский!
GitHub: https://github.com/XT512. Источник перевода: PR #5.
Согласие автора на PolyForm не зафиксировано; этот вклад исключён из её области.
Сохраните CS16.bundle\ThirdPartyNotices. Сторонние игровые материалы требуют
отдельного основания для распространения.

ENGLISH

Installation and launch
1. Save drawings. Fully close AutoCAD if another plugin version was loaded.
2. Extract the complete archive to a convenient folder, keeping CS16.bundle
   and the license files.
3. Open a separate blank drawing: _APPLOAD → CS16.lsp → Load → Close.
4. Type CS16, then press F6 or enter CS16START to start playing. English is selected at startup.
   L → 1 Russian, 2 English, 3 Simplified Chinese.
With SECURELOAD=2, AutoCAD only loads code from trusted locations. The portable
loader extracts DLLs to %LOCALAPPDATA%\CS16\portable; trusting the LSP's folder
does not automatically trust that directory. If loading is blocked, close
AutoCAD and copy the complete included CS16.bundle folder into
%PROGRAMDATA%\Autodesk\ApplicationPlugins (administrator access may be required).
Restart AutoCAD, open a blank drawing and type CS16; APPLOAD is unnecessary.
The plugin does not change SECURELOAD or TRUSTEDPATHS. Managed environments
may require administrator installation. Remove an older installed version
first: different builds cannot be loaded together. To uninstall, close AutoCAD
and remove only the installed CS16.bundle folder.

H settings (identical numbers in every language)
1 bot difficulty: 1–4; 2 bot count; 3 team outlines (off by default);
4 interface size: 1–4, with 4 the maximum and default;
5 language: 1 Russian, 2 English, 3 Simplified Chinese;
6 mouse sensitivity: integer 1–100, Enter apply, Backspace delete a digit,
  Esc cancel. 10 preserves the original sensitivity; 5 is half, 20 double.
Bot count menu: 1 decrease, 2 increase, 3 apply and start a new round.
Range 1–19 bots; default 9 plus you = 5 versus 5. Balancing includes you;
an odd extra slot is assigned randomly. Blue outlines are allies, red enemies,
including after switching teams. Actors have no body hatching; map hatching remains.
Esc goes back; H closes settings. In ordinary menus 0 goes back; in sensitivity
input it is a digit. Preferences persist between rounds in the current session.

Controls and exit
WASD move; Shift walk; Ctrl crouch; Space jump.
Left mouse fire; right mouse scope; 1/2/3 or wheel select weapons.
B buy; R reload; G/E drop/pick up; M team; Tab scoreboard; F5 new round.
After death: Space switches spectator mode, mouse buttons switch bots;
hold Space for 1.2 seconds to restart. F6 releases controls; holding Esc also
releases them. To exit, release controls and type CS16STOP to restore CAD's
view and settings. CS16PAUSE / CS16START pause / enable game controls.
Logs, if writable: %LOCALAPPDATA%\CS16\logs\v1.2.1\.
For loading errors read F2 command history. Portable loading requires writable
AppData, MSXML 6 and ADODB.Stream. Nothing is downloaded during launch.

Compatibility and terms
Full AutoCAD 2020–2027, Windows x64, an OS supported by that AutoCAD release.
2020: .NET Framework 4.7; 2021–2024: 4.8; 2025–2026: .NET 8 module;
2027: .NET 10. AutoCAD 2025.1.4 and 2026.1.2 use .NET 10; the 2025–2026
module is also tested independently on .NET 10. LT, macOS and x86 are unsupported.
This does not certify every Windows/AutoCAD/GPU combination. AutoCAD 2020 /
LISPSYS=0 may reject portable paths outside the system code page; use the bundle.
Chinese requires an installed Arial Unicode MS, Microsoft YaHei or SimSun font.
Fonts are not bundled. Save important drawings and follow your organisation's rules.
Experimental plugin, provided as is without warranties to the extent allowed
by law. Unofficial fan project, not affiliated with Valve or Autodesk.
LICENSE.txt covers original code; see exclusions in THIRD-PARTY.txt.
Keep CS16.bundle\ThirdPartyNotices. For version 1.2.0, thanks to XT512
(https://github.com/XT512) for the Simplified Chinese translation from PR #5.
The contributor's agreement to PolyForm is not recorded; this contribution
is excluded from its scope. Third-party game assets need a separate basis
for redistribution.

简体中文

安装与启动
1. 保存图形。如果加载过其他版本，请完全关闭 AutoCAD。
2. 将压缩包完整解压到方便的文件夹，保留 CS16.bundle 和许可证文件。
3. 打开单独的空白图形：_APPLOAD → CS16.lsp → 加载 → 关闭。
4. 输入 CS16，然后按 F6 或输入 CS16START 开始游戏。
   启动时为英语；L → 1 俄语，2 英语，3 简体中文。
SECURELOAD=2 时 AutoCAD 仅从受信任位置加载代码。便携版将 DLL 提取到
%LOCALAPPDATA%\CS16\portable；信任 LSP 所在目录不会自动信任这个目录。
若加载被阻止，请关闭 AutoCAD，将整个 CS16.bundle 文件夹复制到
%PROGRAMDATA%\Autodesk\ApplicationPlugins（可能需要管理员权限）。
重启 AutoCAD，打开空白图形并输入 CS16，无需 APPLOAD。
程序不会修改 SECURELOAD 或 TRUSTEDPATHS，企业策略可能要求管理员安装。
先移除旧的已安装版本，不可同时加载不同版本。卸载时先关闭 AutoCAD，
再仅删除已安装的 CS16.bundle 文件夹。

H 设置（所有语言的编号一致）
1 机器人难度：1–4；2 机器人数量；3 队伍轮廓（默认关闭）；
4 界面大小：1–4，4 是最大值，也是默认值；
5 语言：1 俄语，2 英语，3 简体中文；
6 鼠标灵敏度：输入 1–100 的整数，Enter 应用，Backspace 删除一位，
  Esc 取消。10 保持原始灵敏度，5 为一半，20 为两倍。
数量菜单：1 减少，2 增加，3 应用并开始新回合。范围 1–19 个机器人，
默认 9 个加玩家，共 5 对 5。平衡时包含玩家；多出的位置随机分配。
蓝色为队友，红色为敌人，换队后仍按相对关系着色。
人物身体无填充线，地图填充线保留。Esc 返回，H 关闭设置；
普通菜单中 0 返回，灵敏度输入中 0 是数字。设置在当前游戏会话内保留。

操作与退出
WASD 移动；Shift 步行；Ctrl 蹲下；Space 跳跃。
鼠标左键开火，右键瞄准镜；1/2/3 或滚轮选择武器。
B 购买；R 换弹；G/E 丢弃/拾取；M 队伍；Tab 计分板；F5 新回合。
死亡后：Space 切换观战模式，鼠标左右键切换机器人，按住 Space 1.2 秒重开。
F6 释放控制，按住 Esc 也可释放。退出时先释放控制，再输入 CS16STOP，
恢复 AutoCAD 的视图和设置。CS16PAUSE / CS16START 暂停 / 开启游戏控制。
日志（目录可写时）：%LOCALAPPDATA%\CS16\logs\v1.2.1\。
加载失败请按 F2 查看命令历史。便携方式需要可写的 AppData、MSXML 6 和 ADODB.Stream。
启动时不从网络下载内容。

兼容性与条款
需要完整版 AutoCAD 2020–2027、Windows x64，以及该 AutoCAD 版本支持的系统。
2020 使用 .NET Framework 4.7；2021–2024 使用 4.8；2025–2026 模块使用 .NET 8；
2027 使用 .NET 10。AutoCAD 2025.1.4 和 2026.1.2 改用 .NET 10，2025–2026
模块也接受独立的 .NET 10 测试。不支持 LT、macOS 或 x86。
这不代表已验证所有 Windows、AutoCAD 和显卡组合。AutoCAD 2020 / LISPSYS=0
可能无法从系统代码页以外的字符路径加载便携版，请使用 bundle 安装。
中文需要已安装 Arial Unicode MS、Microsoft YaHei 或 SimSun 字体，压缩包不附带字体。
请保存重要图形并遵守所在组织的软件安装规定。实验性插件，按现状提供，
在法律允许范围内不作担保。非官方同人项目，与 Valve、Autodesk 无关联。
原创代码条款见 LICENSE.txt，排除项见 THIRD-PARTY.txt。
请保留 CS16.bundle\ThirdPartyNotices。1.2.0 版本感谢 XT512 提供简体中文翻译！
GitHub：https://github.com/XT512。翻译来源：PR #5。
尚未记录翻译作者对 PolyForm 的同意，该贡献不在其许可范围内；
第三方游戏素材需要单独的再分发依据。
