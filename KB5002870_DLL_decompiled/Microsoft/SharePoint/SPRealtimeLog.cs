using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPRealtimeLog
{
	private static DateTime m_lastLogTime = DateTime.Now;

	private static readonly object LockObject = new object();

	private byte[] _key;

	private SPMigrationJobEncryptionMethod _encryptionMethod;

	public SPRealtimeLog(string uri, string debugUri, byte[] key, SPMigrationJobEncryptionMethod encryptionMethod)
	{
		if (key == null)
		{
			if (encryptionMethod != SPMigrationJobEncryptionMethod.None)
			{
				throw new SPException("Missing encryption key");
			}
		}
		else if (encryptionMethod != SPMigrationJobEncryptionMethod.AES256CBC)
		{
			throw new SPException("Unsupported encruption method");
		}
		_key = key;
		_encryptionMethod = encryptionMethod;
		AddQueue(uri);
		AddDebugQueue(debugUri);
	}

	internal void AddQueue(string uri, bool retryOnFailure = true)
	{
		throw new InvalidOperationException();
	}

	internal void AddDebugQueue(string debugQueue)
	{
		throw new InvalidOperationException();
	}

	internal void AddReportToQueueCore(Dictionary<string, string> kvp, bool addToStandardQueue, bool addToDebugQueue)
	{
		throw new InvalidOperationException();
	}

	internal void AddReportToQueue(Dictionary<string, string> kvp)
	{
		AddReportToQueueCore(kvp, addToStandardQueue: true, addToDebugQueue: true);
	}

	internal void AddReportToDebugQueue(Dictionary<string, string> kvp)
	{
		AddReportToQueueCore(kvp, addToStandardQueue: false, addToDebugQueue: true);
	}

	internal void AddReportToQueueNoDebug(Dictionary<string, string> kvp)
	{
		AddReportToQueueCore(kvp, addToStandardQueue: true, addToDebugQueue: false);
	}

	internal static List<string> GetResultFromQueue(Uri queueUri, byte[] key, bool keepMostRecentStatusPerJob = false)
	{
		throw new InvalidOperationException();
	}

	private T2 RetryFunc<T1, T2>(T1 arg, Func<T1, T2> action, int maxAttempts = 5, int baseMillisecondsInterval = 5000)
	{
		int num = baseMillisecondsInterval;
		T2 val = default(T2);
		Exception ex = null;
		int i;
		for (i = 1; i <= maxAttempts; Thread.Sleep(num), num *= 2, i++)
		{
			try
			{
				val = action(arg);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17314389u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "SPRealtimeLog: Failure executing operation (Attempt={0}) : {1}", i, ex2.Message);
				ex = ex2;
				continue;
			}
			break;
		}
		if (val == null)
		{
			throw new Exception($"SPRealtimeLog: Exhausted retries (Attempts={maxAttempts})", ex);
		}
		if (i > 1)
		{
			ULS.SendTraceTag(17314390u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "SPRealtimeLog: Successfully executed operation after retry attempts {0}. Last exception is: {1}.", i, (ex != null) ? ex.Message : string.Empty);
		}
		return val;
	}

	private string GetScrubbedString(string textToScrub)
	{
		string empty = string.Empty;
		try
		{
			empty = textToScrub.Replace("https://", "");
			string pattern = "\\w*/[^(.*/)]?(?:$|(.+?)(?:(\\\\.[^.]*$)|$))|'(.*?)'|\"(.*?)\"";
			MatchCollection matchCollection = Regex.Matches(empty, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			foreach (Match item in matchCollection)
			{
				int num = -1;
				if (!item.Value.Trim().EndsWith("'") && !item.Value.Trim().EndsWith("\""))
				{
					num = item.Value.Trim().IndexOf('.');
					if (num == -1 || num == item.Value.Trim().Length - 1)
					{
						num = item.Value.Trim().LastIndexOf('/');
					}
				}
				empty = ((num == -1) ? empty.Replace(item.Value, "<PIIScrubbed>") : empty.Replace(item.Value.Substring(0, num), "<PIIScrubbed>"));
			}
			string pattern2 = "i:0#\\.f\\|membership\\|(?(\")(\".+?\"@)|(([0-9a-zA-Z]((\\.(?!\\.))|[-!#\\$%&'\\*\\+/=\\?\\^`\\{\\}\\|~\\w])*)(?<=[0-9a-zA-Z])@))(?(\\[)(\\[(\\d{1,3}\\.){3}\\d{1,3}\\])|(([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,6}))";
			matchCollection = Regex.Matches(empty, pattern2, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			foreach (Match item2 in matchCollection)
			{
				empty = empty.Replace(item2.Value, "i:0#.f|membership|<PIIScrubbed>");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24160153u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Exception on matching PII information for error message [{0}]. Error: {1}", textToScrub, ex.Message);
			empty = string.Empty;
		}
		return empty;
	}

	private void WriteQueueMessageLogFile(string jsonMessage, string fileName)
	{
		string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "logdir");
		localMachineRegistryValue = Environment.ExpandEnvironmentVariables(localMachineRegistryValue);
		lock (LockObject)
		{
			using StreamWriter streamWriter = new StreamWriter(Path.Combine(localMachineRegistryValue, fileName), append: true, Encoding.UTF8);
			streamWriter.WriteLine(jsonMessage);
		}
	}
}
