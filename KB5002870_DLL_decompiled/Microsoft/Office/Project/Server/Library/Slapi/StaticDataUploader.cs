using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class StaticDataUploader : SPSimpleUsageEvent
{
	internal string DataType;

	internal Guid ContentDBId;

	internal bool TimerJobRunningResult;

	internal int RunningTimeInSec;

	internal int RecordNumber;

	internal string ErrorMessage;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DataType", DataType);
			dictionary.Add("ContentDBId", ContentDBId);
			dictionary.Add("TimerJobRunningResult", TimerJobRunningResult);
			dictionary.Add("RunningTimeInSec", RunningTimeInSec);
			dictionary.Add("RecordNumber", RecordNumber);
			dictionary.Add("ErrorMessage", ErrorMessage);
			return dictionary;
		}
	}

	public StaticDataUploader(string pDataType, Guid pContentDBId, bool pTimerJobRunningResult, int pRunningTimeInSec, int pRecordNumber, string pErrorMessage)
	{
		DataType = pDataType;
		ContentDBId = pContentDBId;
		TimerJobRunningResult = pTimerJobRunningResult;
		RunningTimeInSec = pRunningTimeInSec;
		RecordNumber = pRecordNumber;
		ErrorMessage = pErrorMessage;
	}

	internal StaticDataUploader()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("StaticDataUploader", PropertyDictionary);
	}

	public static void WriteLog(string pDataType, Guid pContentDBId, bool pTimerJobRunningResult, int pRunningTimeInSec, int pRecordNumber, string pErrorMessage)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DataType", pDataType);
		dictionary.Add("ContentDBId", pContentDBId);
		dictionary.Add("TimerJobRunningResult", pTimerJobRunningResult);
		dictionary.Add("RunningTimeInSec", pRunningTimeInSec);
		dictionary.Add("RecordNumber", pRecordNumber);
		dictionary.Add("ErrorMessage", pErrorMessage);
		SPSimpleUsageEventLog.WriteLog("StaticDataUploader", dictionary);
	}
}
