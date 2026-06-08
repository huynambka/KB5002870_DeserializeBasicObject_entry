using System.Diagnostics;
using System.IO;

namespace Microsoft.SharePoint.Publishing.Internal.Converters;

internal class LogEntry
{
	public string operation = string.Empty;

	private EventLogEntryType logEvent = EventLogEntryType.Information;

	private string message = string.Empty;

	private string logFilePath = string.Empty;

	private string source = typeof(LogEntry).Assembly.FullName;

	public string Operation
	{
		get
		{
			return operation;
		}
		set
		{
			operation = value;
		}
	}

	public EventLogEntryType LogEvent
	{
		get
		{
			return logEvent;
		}
		set
		{
			logEvent = value;
		}
	}

	public string Message
	{
		get
		{
			return message;
		}
		set
		{
			message = value;
		}
	}

	public string LogFilePath
	{
		set
		{
			logFilePath = value;
		}
	}

	public string Source
	{
		set
		{
			source = value;
		}
	}

	public void WriteEventToLogFile()
	{
		if (logFilePath == null || logFilePath.Length == 0)
		{
			return;
		}
		FileInfo fileInfo = new FileInfo(logFilePath);
		if (fileInfo == null)
		{
			return;
		}
		TextWriter textWriter = null;
		textWriter = ((!fileInfo.Exists) ? fileInfo.CreateText() : fileInfo.AppendText());
		if (textWriter != null)
		{
			if (message != null && message.Length != 0)
			{
				textWriter.WriteLine(message);
			}
			textWriter.Flush();
			textWriter.Close();
		}
	}
}
