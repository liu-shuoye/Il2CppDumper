# Tasks

- [x] Task 1: 在 `Config` 中新增配置项
  - [x] SubTask 1.1: 在 [Config.cs](file:///e:/Project/Rider/Il2CppDumper/Il2CppDumper/Config.cs) 中新增 `SaveDecryptedMetadata` 布尔属性，默认 `false`
  - [x] SubTask 1.2: 在 [config.json](file:///e:/Project/Rider/Il2CppDumper/Il2CppDumper/config.json) 中新增 `"SaveDecryptedMetadata": false` 配置项
- [x] Task 2: 在 `Metadata` 类中实现保存逻辑
  - [x] SubTask 2.1: 在 [Metadata.cs](file:///e:/Project/Rider/Il2CppDumper/Il2CppDumper/Il2Cpp/Metadata.cs) 中新增 `SaveDecryptedMetadata(string outputPath)` 公共方法
  - [x] SubTask 2.2: 在该方法中针对 v29 元数据，将已 `Xor` 解密的 `eventDefs`、`propertyDefs`、`methodDefs`、`parameterDefaultValues`、`stringLiterals` 各节数据按其对应偏移（参考 `header.eventsOffset` / `header.propertiesOffset` / `header.methodsOffset` / `header.parameterDefaultValuesOffset` / `header.stringLiteralOffset`）写回底层流，使流内容成为未加密的标准格式
  - [x] SubTask 2.3: 对于非 v29 版本，跳过写回步骤，直接保存流
  - [x] SubTask 2.4: 将底层 `Stream` 内容写入 `outputPath` 指定文件（使用 `FileStream` 输出全部字节）
- [x] Task 3: 在 `Program.cs` 中接入调用
  - [x] SubTask 3.1: 在 [Program.cs](file:///e:/Project/Rider/Il2CppDumper/Il2CppDumper/Program.cs) 的 `Main` 方法中，`Init`（含 `Metadata` 加载）完成后，检查 `config.SaveDecryptedMetadata`
  - [x] SubTask 3.2: 若启用，调用 `metadata.SaveDecryptedMetadata(Path.Combine(outputDir, "global-metadata.dat"))`，并用 `try/catch` 包裹，捕获异常时打印错误但不中断后续 Dump 流程
  - [x] SubTask 3.3: 在控制台打印 "Saving decrypted metadata..." 与 "Done!" 进度提示
- [x] Task 4: 验证功能
  - [x] SubTask 4.1: 使用一份 v29 加密的 metadata 测试：启用开关后生成的 `global-metadata.dat` 可被原版 Il2CppDumper 再次成功加载（不再触发 XOR）
  - [x] SubTask 4.2: 使用一份非 v29 的 metadata 测试：启用开关后生成的文件与原文件字节一致
  - [x] SubTask 4.3: 关闭开关时验证不影响原有 Dump 流程

# Task Dependencies
- Task 2 依赖 Task 1（需要配置项决定行为，虽然方法本身独立，但默认行为需对齐）
- Task 3 依赖 Task 1 与 Task 2
- Task 4 依赖 Task 3
