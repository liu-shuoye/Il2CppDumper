# 项目长期备忘

- 调试/运行一律用 `bin/Debug/net8.0/Il2CppDumper.exe`：项目虽配置了 `net6.0;net8.0` 双目标，但本机没有 .NET 6 运行时。用户已决定保留 csproj 原样，不做目标框架调整。
- `Il2CppDumper/Program.cs` 有用户本地硬编码的游戏文件路径与输出目录（`D:\UserData\GameData\...`），改动时保持现状。
- DummyDll 生成依赖 Mono.Cecil 0.11.4；所有写入 `Overrides` / `CustomAttributes` 等元数据表的外部成员引用，必须先经 `module.ImportReference` 导入到当前模块。
