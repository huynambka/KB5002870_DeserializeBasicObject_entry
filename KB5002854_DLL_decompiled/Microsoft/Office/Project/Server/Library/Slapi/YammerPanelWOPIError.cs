using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class YammerPanelWOPIError : SPSimpleUsageEvent
{
	internal int ErrorCode;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ErrorCode", ErrorCode);
			return dictionary;
		}
	}

	public YammerPanelWOPIError(int pErrorCode)
	{
		ErrorCode = pErrorCode;
	}

	internal YammerPanelWOPIError()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("YammerPanelWOPIError", PropertyDictionary);
	}

	public static void WriteLog(int pErrorCode)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ErrorCode", pErrorCode);
		SPSimpleUsageEventLog.WriteLog("YammerPanelWOPIError", dictionary);
	}
}
