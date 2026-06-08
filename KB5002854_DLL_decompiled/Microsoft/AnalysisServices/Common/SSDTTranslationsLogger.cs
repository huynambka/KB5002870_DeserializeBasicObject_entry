using System;
using System.Diagnostics;
using System.IO;

namespace Microsoft.AnalysisServices.Common;

public class SSDTTranslationsLogger : IErrorLogger, IDisposable
{
	private string defaultLogPath = string.Empty;

	private readonly string DEFAULT_SSDT_LOG_NAME = string.Format("SSDT_Translations_Log_{0}.log", DateTime.Now.ToString("yyyy-dd-M--HH-mm-ss"));

	private TextWriterTraceListener tlTranslations;

	private string logFileFullName = string.Empty;

	private bool disposed;

	private bool shouldLog = true;

	public string TemporaryLogFileFullName => logFileFullName;

	public SSDTTranslationsLogger(string defaultLogPath)
		: this(defaultLogPath, loggingEnabled: true)
	{
	}

	public SSDTTranslationsLogger(string defaultLogPath, bool loggingEnabled)
	{
		shouldLog = loggingEnabled;
		if (string.IsNullOrEmpty(logFileFullName))
		{
			this.defaultLogPath = defaultLogPath;
			logFileFullName = Path.Combine(this.defaultLogPath, DEFAULT_SSDT_LOG_NAME);
		}
		Open();
	}

	public void Open()
	{
		if (tlTranslations != null || string.IsNullOrEmpty(TemporaryLogFileFullName) || !shouldLog)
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
