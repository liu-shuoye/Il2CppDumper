# 保存解密后的 Metadata Spec

## Why
在分析加密的 global-metadata.dat 文件（例如版本 29 自带的 XOR 加密）时，元数据在内存中被解密（如 `Metadata` 构造函数对 v29 数据执行的 `Xor` 操作），但底层数据流仍保留原始加密内容。用户需要一个途径将解密后的元数据导出为标准的 `global-metadata.dat` 文件，以便用其他工具（如原版 Il2CppDumper、il2cpp 运行时）二次加载或归档分析。

## What Changes
- 在 `Config` 中新增配置项 `SaveDecryptedMetadata`（bool，默认 `false`），并在 `config.json` 中暴露该开关。
- 在 `Metadata` 类中新增方法 `SaveDecryptedMetadata(string outputPath)`，用于将当前内存中已解密的元数据写回标准 `global-metadata.dat` 文件。
  - 对于 v29 元数据，需要将已 `Xor` 解密的对象数据写回底层流对应偏移位置，使流内容成为标准未加密格式。
  - 对于非加密版本（无 XOR 操作），底层流即为标准格式，直接保存即可。
- 在 `Program.cs` 的 `Init` 阶段（`Metadata` 加载完成后）根据配置调用上述方法，将文件输出到 `outputDir` 目录下，文件名固定为 `global-metadata.dat`。
- 在控制台输出保存进度与结果提示。

## Impact
- Affected specs: 无（新增功能）
- Affected code:
  - [Config.cs](file:///e:/Project/Rider/Il2CppDumper/Il2CppDumper/Config.cs) — 新增 `SaveDecryptedMetadata` 属性
  - [config.json](file:///e:/Project/Rider/Il2CppDumper/Il2CppDumper/config.json) — 新增对应配置项
  - [Metadata.cs](file:///e:/Project/Rider/Il2CppDumper/Il2CppDumper/Il2Cpp/Metadata.cs) — 新增保存方法；v29 解密后写回流
  - [Program.cs](file:///e:/Project/Rider/Il2CppDumper/Il2CppDumper/Program.cs) — 在 `Init` 中调用保存逻辑

## ADDED Requirements
### Requirement: 保存解密后的元数据文件
系统 SHALL 提供一个配置开关 `SaveDecryptedMetadata`，当启用时，在元数据加载并完成解密后，将内存中已解密的元数据序列化为标准 `global-metadata.dat` 文件输出到指定目录。

#### Scenario: 启用保存且元数据为 v29 加密版本
- **WHEN** 配置 `SaveDecryptedMetadata` 为 `true`
- **AND** 输入元数据版本为 29（触发 XOR 解密）
- **AND** 元数据加载成功
- **THEN** 系统将已解密的各节数据写回底层流对应偏移
- **AND** 将流内容保存为 `<outputDir>/global-metadata.dat`
- **AND** 输出文件可被原版工具按 v29 标准格式加载（无 XOR）
- **AND** 控制台打印保存路径

#### Scenario: 启用保存且元数据为非加密版本
- **WHEN** 配置 `SaveDecryptedMetadata` 为 `true`
- **AND** 输入元数据版本非 29（无 XOR 操作）
- **AND** 元数据加载成功
- **THEN** 系统直接将底层流保存为 `<outputDir>/global-metadata.dat`
- **AND** 输出文件与输入文件字节一致
- **AND** 控制台打印保存路径

#### Scenario: 禁用保存
- **WHEN** 配置 `SaveDecryptedMetadata` 为 `false`
- **THEN** 系统不执行任何元数据保存操作
- **AND** 不影响原有 Dump 流程

#### Scenario: 保存失败
- **WHEN** 保存过程中发生异常（如磁盘空间不足、路径无写权限）
- **THEN** 系统捕获异常并打印错误信息
- **AND** 不影响后续 Dump 流程继续执行
