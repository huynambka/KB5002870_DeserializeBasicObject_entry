using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class YammerPanelCollapseExpand : SPSimpleUsageEvent
{
	internal bool Collapsed;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Collapsed", Collapsed);
			return dictionary;
		}
	}

	public YammerPanelCollapseExpand(bool pCollapsed)
	{
		Collapsed = pCollapsed;
	}

	internal YammerPanelCollapseExpand()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("YammerPanelCollapseExpand", PropertyDictionary);
	}

	public static void WriteLog(bool pCollapsed)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Collapsed", pCollapsed);
		SPSimpleUsageEventLog.WriteLog("YammerPanelCollapseExpand", dictionary);
	}
}
