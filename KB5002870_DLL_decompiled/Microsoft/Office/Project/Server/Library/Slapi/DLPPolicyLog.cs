using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class DLPPolicyLog : SPSimpleUsageEvent
{
	internal Guid IncidentId;

	internal string CategoryIdentifiers;

	internal string CustomData;

	internal string InternalData;

	internal string Operation;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("IncidentId", IncidentId);
			dictionary.Add("CategoryIdentifiers", CategoryIdentifiers);
			dictionary.Add("CustomData", CustomData);
			dictionary.Add("InternalData", InternalData);
			dictionary.Add("Operation", Operation);
			return dictionary;
		}
	}

	public DLPPolicyLog(Guid pIncidentId, string pCategoryIdentifiers, string pCustomData, string pInternalData, string pOperation)
	{
		IncidentId = pIncidentId;
		CategoryIdentifiers = pCategoryIdentifiers;
		CustomData = pCustomData;
		InternalData = pInternalData;
		Operation = pOperation;
	}

	internal DLPPolicyLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("DLPPolicyLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pIncidentId, string pCategoryIdentifiers, string pCustomData, string pInternalData, string pOperation)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("IncidentId", pIncidentId);
		dictionary.Add("CategoryIdentifiers", pCategoryIdentifiers);
		dictionary.Add("CustomData", pCustomData);
		dictionary.Add("InternalData", pInternalData);
		dictionary.Add("Operation", pOperation);
		SPSimpleUsageEventLog.WriteLog("DLPPolicyLog", dictionary);
	}
}
