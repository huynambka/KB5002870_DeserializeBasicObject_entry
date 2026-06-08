using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class FieldsTrackLog : SPSimpleUsageEvent
{
	internal string ActionType;

	internal string TypeName;

	internal string HostAgent;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ActionType", ActionType);
			dictionary.Add("TypeName", TypeName);
			dictionary.Add("HostAgent", HostAgent);
			return dictionary;
		}
	}

	public FieldsTrackLog(string pActionType, string pTypeName, string pHostAgent)
	{
		ActionType = pActionType;
		TypeName = pTypeName;
		HostAgent = pHostAgent;
	}

	internal FieldsTrackLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("FieldsTrackLog", PropertyDictionary);
	}

	public static void WriteLog(string pActionType, string pTypeName, string pHostAgent)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ActionType", pActionType);
		dictionary.Add("TypeName", pTypeName);
		dictionary.Add("HostAgent", pHostAgent);
		SPSimpleUsageEventLog.WriteLog("FieldsTrackLog", dictionary);
	}
}
