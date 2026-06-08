using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade;

internal class SPUpgradeLogFileManager
{
	private static SPUpgradeLogFileManager s_Instance;

	private ConcurrentDictionary<string, SPUpgradeLogFile> m_logFiles;

	public static SPUpgradeLogFileManager Instance
	{
		get
		{
			if (s_Instance == null)
			{
				SPUpgradeLogFileManager value = new SPUpgradeLogFileManager();
				Interlocked.CompareExchange(ref s_Instance, value, null);
			}
			return s_Instance;
		}
	}

	private ConcurrentDictionary<string, SPUpgradeLogFile> LogFiles => m_logFiles;

	public SPUpgradeLogFileManager()
	{
		m_logFiles = new ConcurrentDictionary<string, SPUpgradeLogFile>();
	}

	private SPUpgradeLogFile FetchLogFile(Guid sessionId, string fileName)
	{
		SPUpgradeLogFile value = null;
		while (value == null)
		{
			if (!LogFiles.TryGetValue(fileName, out value))
			{
				SPUpgradeLogFile sPUpgradeLogFile = new SPUpgradeLogFile(sessionId, fileName);
				if (!LogFiles.TryAdd(fileName, sPUpgradeLogFile))
				{
					sPUpgradeLogFile.Dispose();
				}
			}
		}
		return value;
	}

	public bool HadData(Guid sessionId, string fileName)
	{
		bool result = false;
		if (LogFiles.ContainsKey(fileName))
		{
			SPUpgradeLogFile sPUpgradeLogFile = FetchLogFile(sessionId, fileName);
			result = sPUpgradeLogFile.HadData;
		}
		return result;
	}

	public void Log(Guid sessionId, string fileName, string line)
	{
		SPUpgradeLogFile sPUpgradeLogFile = FetchLogFile(sessionId, fileName);
		sPUpgradeLogFile.Log(line);
	}

	public void ClearSession(Guid sessionId)
	{
		try
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, SPUpgradeLogFile> logFile in LogFiles)
			{
				if (logFile.Value.SessionId == sessionId || sessionId == Guid.Empty)
				{
					list.Add(logFile.Key);
				}
			}
			foreach (string item in list)
			{
				if (LogFiles.TryRemove(item, out var value))
				{
					value.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2168153u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in clearing upgrade log manager for session {0}: {1}", sessionId, ex.ToString());
		}
	}

	public void Clear()
	{
		try
		{
			Flush(force: true);
			ClearSession(Guid.Empty);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2154778u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in clearing upgrade log manager: {0}", ex.ToString());
		}
	}

	public void Flush(bool force)
	{
		try
		{
			foreach (KeyValuePair<string, SPUpgradeLogFile> logFile in LogFiles)
			{
				logFile.Value.Flush(force);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2142741u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in flushing upgrade log manager: {0}", ex.ToString());
		}
	}
}
