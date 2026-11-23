using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CommLib;

public static class DebugHelper
{



    /// <summary>
    /// 数据错误写入日志
    /// </summary>
    /// <param name="sql"></param>
    /// <param name="ex"></param>
    public static void WriteDBError(string sql, Exception ex)
    {
        string sPath = AppDomain.CurrentDomain.BaseDirectory;

        // 注意：原 VB.NET 的 Path.GetDirectoryName(sPath) 会去掉末尾的斜杠。
        // 如果你的 BaseDirectory 是 "C:\App\"，GetDirectoryName 后会变成 "C:"，
        // 建议使用 Path.Combine 或者确保路径拼接符合预期。这里保持原逻辑：
        string sFile = Path.Combine(Path.GetDirectoryName(sPath) ?? sPath, "EntityError.log");

        if (File.Exists(sFile))
        {
            FileInfo fi = new FileInfo(sFile);
            if (fi.Length > 1024 * 10000) // 大于 10MB，重命名归档
            {
                string archiveFile = Path.Combine(
                    Path.GetDirectoryName(sPath) ?? sPath,
                    $"EntityError{DateTime.Now:yyyyMMddHHmmss}.log"
                );
                File.Move(sFile, archiveFile);
            }
        }

        // 使用 using 语句可以确保 StreamWriter 自动释放和关闭，避免文件被持续占用
        using (StreamWriter st = File.AppendText(sFile))
        {
            string sC = JsonConvert.SerializeObject(ex);
            st.Write($"[{DateTime.Now}]:\r\n");
            st.Write($"[SQL语句：]:\r\n{sql}\r\n");
            st.Write($"[异常内容：]:\r\n{sC}\r\n");
            st.Write($"[堆栈：]:\r\n{Environment.StackTrace}\r\n");
        }
    }




    public static void WriteLog(string message, string sPath = "~/Log.log")
    {
        try
        {
            string physicalPath = sPath;

            // 如果包含虚拟路径符号 ~，将其转换为当前应用程序的根目录物理路径
            if (sPath.StartsWith("~"))
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                // 去除 ~ 和可能的斜杠，拼接到主程序根目录下
                string relativePath = sPath.TrimStart('~', '/', '\\');
                physicalPath = Path.Combine(baseDirectory, relativePath);
            }

            // 确保日志文件的目标文件夹存在
            string directoryName = Path.GetDirectoryName(physicalPath);
            if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
            {
                Directory.CreateDirectory(directoryName);
            }

            // 格式化日志内容并追加写入
            string logContent = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
            File.AppendAllText(physicalPath, logContent, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            // 防止日志本身出错导致主程序崩溃
            System.Diagnostics.Debug.WriteLine($"WriteLog Error: {ex.Message}");
        }
    }

}