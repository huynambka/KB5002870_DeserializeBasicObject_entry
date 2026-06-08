using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class AnalysisRunStatistics : SPSimpleUsageEvent
{
	internal string AnalysisName;

	internal long WallclockSeconds;

	internal long AggregatedTargetRuntimeSeconds;

	internal long NetworkBytesRead;

	internal long NetworkBytesWritten;

	internal long DiskBytesRead;

	internal long DiskBytesWritten;

	internal long PeakDiskUsageBytes;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("AnalysisName", AnalysisName);
			dictionary.Add("WallclockSeconds", WallclockSeconds);
			dictionary.Add("AggregatedTargetRuntimeSeconds", AggregatedTargetRuntimeSeconds);
			dictionary.Add("NetworkBytesRead", NetworkBytesRead);
			dictionary.Add("NetworkBytesWritten", NetworkBytesWritten);
			dictionary.Add("DiskBytesRead", DiskBytesRead);
			dictionary.Add("DiskBytesWritten", DiskBytesWritten);
			dictionary.Add("PeakDiskUsageBytes", PeakDiskUsageBytes);
			return dictionary;
		}
	}

	public AnalysisRunStatistics(string pAnalysisName, long pWallclockSeconds, long pAggregatedTargetRuntimeSeconds, long pNetworkBytesRead, long pNetworkBytesWritten, long pDiskBytesRead, long pDiskBytesWritten, long pPeakDiskUsageBytes)
	{
		AnalysisName = pAnalysisName;
		WallclockSeconds = pWallclockSeconds;
		AggregatedTargetRuntimeSeconds = pAggregatedTargetRuntimeSeconds;
		NetworkBytesRead = pNetworkBytesRead;
		NetworkBytesWritten = pNetworkBytesWritten;
		DiskBytesRead = pDiskBytesRead;
		DiskBytesWritten = pDiskBytesWritten;
		PeakDiskUsageBytes = pPeakDiskUsageBytes;
	}

	internal AnalysisRunStatistics()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("AnalysisRunStatistics", PropertyDictionary);
	}

	public static void WriteLog(string pAnalysisName, long pWallclockSeconds, long pAggregatedTargetRuntimeSeconds, long pNetworkBytesRead, long pNetworkBytesWritten, long pDiskBytesRead, long pDiskBytesWritten, long pPeakDiskUsageBytes)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("AnalysisName", pAnalysisName);
		dictionary.Add("WallclockSeconds", pWallclockSeconds);
		dictionary.Add("AggregatedTargetRuntimeSeconds", pAggregatedTargetRuntimeSeconds);
		dictionary.Add("NetworkBytesRead", pNetworkBytesRead);
		dictionary.Add("NetworkBytesWritten", pNetworkBytesWritten);
		dictionary.Add("DiskBytesRead", pDiskBytesRead);
		dictionary.Add("DiskBytesWritten", pDiskBytesWritten);
		dictionary.Add("PeakDiskUsageBytes", pPeakDiskUsageBytes);
		SPSimpleUsageEventLog.WriteLog("AnalysisRunStatistics", dictionary);
	}
}
