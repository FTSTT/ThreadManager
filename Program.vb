
Imports System.Threading

Module Program
    Sub Main(args As String())
        Console.WriteLine("=== ThreadManager Full Demo (VB .NET 6) ===")
        Console.WriteLine("键位：")
        Console.WriteLine("  E - Enqueue 10 个任务")
        Console.WriteLine("  A - Enqueue 100 个任务（随机参数）")
        Console.WriteLine("  P - Pause 调度")
        Console.WriteLine("  R - Resume 调度")
        Console.WriteLine("  C - CancelAll （优雅取消）")
        Console.WriteLine("  F - ForceStopAll （紧急强停：停调度+清队列+中断运行）")
        Console.WriteLine("  M - 修改并发上限")
        Console.WriteLine("  T - 切换单线程默认超时（0 ↔ 2000ms）")
        Console.WriteLine("  D - 演示单任务超时（1s）")
        Console.WriteLine("  Q - 退出")
        Console.WriteLine()

        ThreadHub.Init(4, Sub(s As String) Console.WriteLine(s))

        EnqueueTasks(20)

        Do
            Console.Write("> ")
            Dim key As ConsoleKey = Console.ReadKey(intercept:=True).Key
            Console.WriteLine(key.ToString())

            Select Case key
                Case ConsoleKey.E
                    EnqueueTasks(10)
                Case ConsoleKey.A
                    EnqueueTasks(100)
                Case ConsoleKey.P
                    ThreadHub.Pause()
                Case ConsoleKey.R
                    ThreadHub.Resume()
                Case ConsoleKey.C
                    ThreadHub.CancelAll("User pressed C")
                Case ConsoleKey.F
                    ThreadHub.ForceStopAll()
                Case ConsoleKey.M
                    Console.Write("新的并发上限：")
                    Dim line As String = Console.ReadLine()
                    Dim n As Integer
                    If Integer.TryParse(line, n) AndAlso n > 0 Then
                        ThreadHub.SetMaxConcurrent(n)
                    Else
                        Console.WriteLine("无效数字")
                    End If
                Case ConsoleKey.T
                    ToggleDefaultTimeout()
                Case ConsoleKey.D
                    DemoPerTaskTimeout()
                Case ConsoleKey.Q
                    Exit Do
            End Select
        Loop

        If Not Object.ReferenceEquals(ThreadHub.CurrentManager, Nothing) Then
            ThreadHub.CurrentManager.Stop()
        End If
        Console.WriteLine("Bye.")
    End Sub

    Private Sub WorkTask(name As String, ms As Integer, token As CancellationToken)
        Console.WriteLine("[" & Date.Now.ToString("HH:mm:ss.fff") & "] START " & name & ", work=" & ms.ToString() & "ms, tid=" & Thread.CurrentThread.ManagedThreadId.ToString())
        Dim endAt As Date = DateTime.UtcNow.AddMilliseconds(ms)
        Try
            Do
                If token.IsCancellationRequested Then
                    Console.WriteLine("[" & Date.Now.ToString("HH:mm:ss.fff") & "] CANCEL " & name)
                    Exit Do
                End If
                Thread.Sleep(50)
            Loop While DateTime.UtcNow < endAt
        Catch ex As ThreadInterruptedException
            Console.WriteLine("[" & Date.Now.ToString("HH:mm:ss.fff") & "] INTERRUPTED " & name)
            Throw
        End Try
        Console.WriteLine("[" & Date.Now.ToString("HH:mm:ss.fff") & "] DONE " & name)
    End Sub

    Private Sub EnqueueTasks(count As Integer)
        Dim rnd As New Random()
        For i As Integer = 1 To count
            Dim idx As Integer = i
            Dim workMs As Integer = rnd.Next(400, 3000)
            Dim label As String = "Job-" & Guid.NewGuid().ToString().Substring(0, 8) & "-" & idx.ToString()
            ThreadHub.Enqueue(DirectCast(AddressOf WorkTask, Action(Of String, Integer, CancellationToken)), label, workMs)
        Next
        Console.WriteLine("已入队 " & count.ToString() & " 个任务。")
    End Sub

    Private Sub ToggleDefaultTimeout()
        If Object.ReferenceEquals(ThreadHub.CurrentManager, Nothing) Then Return
        Dim cur As Integer = ThreadHub.CurrentManager.DefaultSingleThreadTimeoutMs
        Dim nextVal As Integer = If(cur = 0, 2000, 0)
        ThreadHub.CurrentManager.DefaultSingleThreadTimeoutMs = nextVal
        Console.WriteLine("DefaultSingleThreadTimeoutMs => " & nextVal.ToString() & " ms（仅在并发=1 且任务未指定单独超时时生效）")
    End Sub

    Private Sub DemoPerTaskTimeout()
        If Object.ReferenceEquals(ThreadHub.CurrentManager, Nothing) Then Return
        Console.WriteLine("入队一个会超时的单任务：1s 超时，工作量 4s")
        Dim label As String = "Timeout-Job-" & Guid.NewGuid().ToString().Substring(0, 8)
        ThreadHub.CurrentManager.EnqueueWithTimeout(1000, DirectCast(AddressOf WorkTask, Action(Of String, Integer, CancellationToken)), label, 4000)
    End Sub
End Module
