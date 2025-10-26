
# ThreadManagerFullDemo (VB.NET, .NET 6)

> **作者：aCr/UpK** · **许可证：Apache-2.0** · © 2025
> **说明**：本项目在开发过程中**使用了 AI 协助**。
单文件的线程管理器（`ThreadManager.vb`）+ 演示控制台工程：并发上限、任务排队、暂停/恢复、优雅取消、紧急强停（停调度+清队列+中断运行）、**可选任务超时**、**空闲即停日志**。
## 运行
- VS 2022+ 打开 `ThreadManagerFullDemo.vbproj` 直接运行；
- 或命令行：
  ```bash
  dotnet run --project ThreadManagerFullDemo.vbproj
  ```

## 操作键
- `E`：再入队 10 个任务
- `A`：再入队 100 个任务
- `P`：暂停调度（正在跑的不影响）
- `R`：继续调度
- `C`：优雅取消所有（发出 CancellationToken）
- `F`：紧急强停（**暂停调度 + 清空队列 + 中断运行中**），不自动恢复
- `M`：修改并发上限
- `T`：切换**单线程默认超时**（0 ↔ 2000ms，仅在并发=1 且任务未指定单独超时时生效）
- `D`：演示**单任务超时**（1 秒）
- `Q`：退出

## 集成要点
- 直接把 `ThreadManager.vb` 拷贝到你的项目；
- 通过 `ThreadHub.Init(...)` 初始化；
- 用 `ThreadHub.Enqueue(AddressOf YourWork, args...)` 就能最小改动接入；
- 你的工作方法可选接收 `CancellationToken` 以支持取消/超时优雅退出；
- 若任务需要自定义超时：`CurrentManager.EnqueueWithTimeout(timeoutMs, AddressOf Work, args...)`。

## 许可
Apache 2.0
