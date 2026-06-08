using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015E4 RID: 5604
	internal class SPRealtimeLog
	{
		// Token: 0x0600E4B0 RID: 58544 RVA: 0x0059E6D4 File Offset: 0x0059C8D4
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
			this._key = key;
			this._encryptionMethod = encryptionMethod;
			this.AddQueue(uri, true);
			this.AddDebugQueue(debugUri);
		}

		// Token: 0x0600E4B1 RID: 58545 RVA: 0x0059E727 File Offset: 0x0059C927
		internal void AddQueue(string uri, bool retryOnFailure = true)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4B2 RID: 58546 RVA: 0x0059E72E File Offset: 0x0059C92E
		internal void AddDebugQueue(string debugQueue)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4B3 RID: 58547 RVA: 0x0059E735 File Offset: 0x0059C935
		internal void AddReportToQueueCore(Dictionary<string, string> kvp, bool addToStandardQueue, bool addToDebugQueue)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4B4 RID: 58548 RVA: 0x0059E73C File Offset: 0x0059C93C
		internal void AddReportToQueue(Dictionary<string, string> kvp)
		{
			this.AddReportToQueueCore(kvp, true, true);
		}

		// Token: 0x0600E4B5 RID: 58549 RVA: 0x0059E747 File Offset: 0x0059C947
		internal void AddReportToDebugQueue(Dictionary<string, string> kvp)
		{
			this.AddReportToQueueCore(kvp, false, true);
		}

		// Token: 0x0600E4B6 RID: 58550 RVA: 0x0059E752 File Offset: 0x0059C952
		internal void AddReportToQueueNoDebug(Dictionary<string, string> kvp)
		{
			this.AddReportToQueueCore(kvp, true, false);
		}

		// Token: 0x0600E4B7 RID: 58551 RVA: 0x0059E75D File Offset: 0x0059C95D
		internal static List<string> GetResultFromQueue(Uri queueUri, byte[] key, bool keepMostRecentStatusPerJob = false)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4B8 RID: 58552 RVA: 0x0059E764 File Offset: 0x0059C964
		private T2 RetryFunc<T1, T2>(T1 arg, Func<T1, T2> action, int maxAttempts = 5, int baseMillisecondsInterval = 5000)
		{
			int num = baseMillisecondsInterval;
			T2 t = default(T2);
			Exception ex = null;
			int i;
			for (i = 1; i <= maxAttempts; i++)
			{
				try
				{
					t = action(arg);
					break;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17314389U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "SPRealtimeLog: Failure executing operation (Attempt={0}) : {1}", new object[] { i, ex2.Message });
					ex = ex2;
				}
				Thread.Sleep(num);
				num *= 2;
			}
			if (t == null)
			{
				throw new Exception(string.Format("SPRealtimeLog: Exhausted retries (Attempts={0})", maxAttempts), ex);
			}
			if (i > 1)
			{
				ULS.SendTraceTag(17314390U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "SPRealtimeLog: Successfully executed operation after retry attempts {0}. Last exception is: {1}.", new object[]
				{
					i,
					(ex != null) ? ex.Message : string.Empty
				});
			}
			return t;
		}

		// Token: 0x0600E4B9 RID: 58553 RVA: 0x0059E84C File Offset: 0x0059CA4C
		private string GetScrubbedString(string textToScrub)
		{
			string text = string.Empty;
			try
			{
				text = textToScrub.Replace("https://", "");
				string text2 = "\\w*/[^(.*/)]?(?:$|(.+?)(?:(\\\\.[^.]*$)|$))|'(.*?)'|\"(.*?)\"";
				MatchCollection matchCollection = Regex.Matches(text, text2, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
				foreach (object obj in matchCollection)
				{
					Match match = (Match)obj;
					int num = -1;
					if (!match.Value.Trim().EndsWith("'") && !match.Value.Trim().EndsWith("\""))
					{
						num = match.Value.Trim().IndexOf('.');
						if (num == -1 || num == match.Value.Trim().Length - 1)
						{
							num = match.Value.Trim().LastIndexOf('/');
						}
					}
					if (num != -1)
					{
						text = text.Replace(match.Value.Substring(0, num), "<PIIScrubbed>");
					}
					else
					{
						text = text.Replace(match.Value, "<PIIScrubbed>");
					}
				}
				string text3 = "i:0#\\.f\\|membership\\|(?(\")(\".+?\"@)|(([0-9a-zA-Z]((\\.(?!\\.))|[-!#\\$%&'\\*\\+/=\\?\\^`\\{\\}\\|~\\w])*)(?<=[0-9a-zA-Z])@))(?(\\[)(\\[(\\d{1,3}\\.){3}\\d{1,3}\\])|(([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,6}))";
				matchCollection = Regex.Matches(text, text3, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
				foreach (object obj2 in matchCollection)
				{
					Match match2 = (Match)obj2;
					text = text.Replace(match2.Value, "i:0#.f|membership|<PIIScrubbed>");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24160153U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Exception on matching PII information for error message [{0}]. Error: {1}", new object[] { textToScrub, ex.Message });
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0600E4BA RID: 58554 RVA: 0x0059EA50 File Offset: 0x0059CC50
		private void WriteQueueMessageLogFile(string jsonMessage, string fileName)
		{
			string text = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "logdir");
			text = Environment.ExpandEnvironmentVariables(text);
			lock (SPRealtimeLog.LockObject)
			{
				using (StreamWriter streamWriter = new StreamWriter(Path.Combine(text, fileName), true, Encoding.UTF8))
				{
					streamWriter.WriteLine(jsonMessage);
				}
			}
		}

		// Token: 0x04008FE7 RID: 36839
		private static DateTime m_lastLogTime = DateTime.Now;

		// Token: 0x04008FE8 RID: 36840
		private static readonly object LockObject = new object();

		// Token: 0x04008FE9 RID: 36841
		private byte[] _key;

		// Token: 0x04008FEA RID: 36842
		private SPMigrationJobEncryptionMethod _encryptionMethod;
	}
}
