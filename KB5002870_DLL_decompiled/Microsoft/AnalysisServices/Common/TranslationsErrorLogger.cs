using System;
using System.Diagnostics;
using System.IO;

namespace Microsoft.AnalysisServices.Common;

public class TranslationsErrorLogger : IErrorLogger, IDisposable
{
	private readonly string DEFAULT_LOG_PATH = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

	private readonly string DEFAULT_LOG_NAME = string.Format("Tran_{0}.log", "{1ca29225-1d60-4199-b502-eed97d1eafb5}".Replace("{", "").Replace("}", "").Replace("-", ""));

	private TextWriterTraceListener tlTranslations;

	private string logFileFullName = string.Empty;

	private bool disposed;

	public string TemporaryLogFileFullName => logFileFullName;

	public TranslationsErrorLogger()
	{
		if (string.IsNullOrEmpty(logFileFullName))
		{
			logFileFullName = Path.Combine(DEFAULT_LOG_PATH, DEFAULT_LOG_NAME);
		}
		Open();
	}

	public static string GetCellLocation(int rowIndex, int columnIndex)
	{
		return $"(R:{rowIndex}, C:{columnIndex})";
	}

	public static string GetErrorMessage(string SheetName, string CellNumber, string ObjectName)
	{
		return SRCommon.TranslationsError_ErrorLogMessage(SheetName, CellNumber, ObjectName);
	}

	public void Open()
	{
		if (tlTranslations != null || string.IsNullOrEmpty(TemporaryLogFileFullName))
		{
			return;
		}
		try
		{
			if (File.Exists(TemporaryLogFileFullName))
			{
				File.Delete(TemporaryLogFileFullName);
			}
		}
		catch (ArgumentException)
		{
		}
		catch (DirectoryNotFoundException)
		{
		}
		catch (IOException)
		{
		}
		catch (NotSupportedException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		tlTranslations = new TextWriterTraceListener(TemporaryLogFileFullName);
	}

	public void Write(string text)
	{
		if (tlTranslations != null)
		{
			tlTranslations.Write(text);
		}
	}

	public void WriteLine(string text)
	{
		if (tlTranslations != null)
		{
			tlTranslations.WriteLine(text);
		}
	}

	public void Flush()
	{
		if (tlTranslations != null)
		{
			tlTranslations.Flush();
		}
	}

	public void Close()
	{
		if (tlTranslations != null)
		{
			tlTranslations.Close();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed && disposing && tlTranslations != null)
		{
			tlTranslations.Dispose();
		}
		disposed = true;
	}
}
