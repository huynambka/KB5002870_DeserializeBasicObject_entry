using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SiteSubscriptionPropertyUsageLog : SPSimpleUsageEvent
{
	internal long UserId;

	internal string PropertyName;

	internal string PropertyOldValue;

	internal string PropertyNewValue;

	internal string ProcessName;

	internal long ProcessId;

	internal int OperationType;

	internal int TargetStore;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("UserId", UserId);
			dictionary.Add("PropertyName", PropertyName);
			dictionary.Add("PropertyOldValue", PropertyOldValue);
			dictionary.Add("PropertyNewValue", PropertyNewValue);
			dictionary.Add("ProcessName", ProcessName);
			dictionary.Add("ProcessId", ProcessId);
			dictionary.Add("OperationType", OperationType);
			dictionary.Add("TargetStore", TargetStore);
			return dictionary;
		}
	}

	public SiteSubscriptionPropertyUsageLog(long pUserId, string pPropertyName, string pPropertyOldValue, string pPropertyNewValue, string pProcessName, long pProcessId, int pOperationType, int pTargetStore)
	{
		UserId = pUserId;
		PropertyName = pPropertyName;
		PropertyOldValue = pPropertyOldValue;
		PropertyNewValue = pPropertyNewValue;
		ProcessName = pProcessName;
		ProcessId = pProcessId;
		OperationType = pOperationType;
		TargetStore = pTargetStore;
	}

	internal SiteSubscriptionPropertyUsageLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SiteSubscriptionPropertyUsageLog", PropertyDictionary);
	}

	public static void WriteLog(long pUserId, string pPropertyName, string pPropertyOldValue, string pPropertyNewValue, string pProcessName, long pProcessId, int pOperationType, int pTargetStore)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("UserId", pUserId);
		dictionary.Add("PropertyName", pPropertyName);
		dictionary.Add("PropertyOldValue", pPropertyOldValue);
		dictionary.Add("PropertyNewValue", pPropertyNewValue);
		dictionary.Add("ProcessName", pProcessName);
		dictionary.Add("ProcessId", pProcessId);
		dictionary.Add("OperationType", pOperationType);
		dictionary.Add("TargetStore", pTargetStore);
		SPSimpleUsageEventLog.WriteLog("SiteSubscriptionPropertyUsageLog", dictionary);
	}
}
