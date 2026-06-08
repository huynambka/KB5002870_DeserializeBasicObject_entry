using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Internal.Diagnostics;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class FileLogger
{
	private string _logFile;

	private string _mutexName;

	public FileLogger(string file)
	{
		_logFile = Environment.ExpandEnvironmentVariables(file);
		_mutexName = _logFile.Replace('\\', '_');
	}

	public void TraceTag(uint tag, LogCategory category, Log.Level level, string formatString, params object[] data)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		string text = formatString;
		if (data != null)
		{
			text = string.Format(CultureInfo.InvariantCulture, formatString, data);
		}
		MutexSecurity mutexSecurity = new MutexSecurity();
		MutexAccessRule rule = new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), MutexRights.FullControl, AccessControlType.Allow);
		mutexSecurity.AddAccessRule(rule);
		bool createdNew;
		Mutex mutex = new Mutex(initiallyOwned: false, _mutexName, out createdNew, mutexSecurity);
		try
		{
			mutex.WaitOne();
		}
		catch (AbandonedMutexException)
		{
		}
		try
		{
			FileSecurity fileSecurity = new FileSecurity();
			fileSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, AccessControlType.Allow));
			using FileStream stream = new FileStream(_logFile, FileMode.Append, FileSystemRights.Write, FileShare.ReadWrite, 8, FileOptions.None, fileSecurity);
			using StreamWriter streamWriter = new StreamWriter(stream);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}\t{1} ({2})\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}", DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture), Process.GetCurrentProcess().ProcessName, Process.GetCurrentProcess().Id, Thread.CurrentThread.ManagedThreadId, "Web Companions", category, Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag(tag), level, text));
			streamWriter.WriteLine(stringBuilder.ToString());
		}
		catch (IOException)
		{
		}
		finally
		{
			mutex.ReleaseMutex();
			((IDisposable)mutex).Dispose();
		}
	}

	public void DebugAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
	}

	public void ShipAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (!condition)
		{
			TraceTag(tag, category, Log.Level.Error, formatString, data);
		}
	}
}
