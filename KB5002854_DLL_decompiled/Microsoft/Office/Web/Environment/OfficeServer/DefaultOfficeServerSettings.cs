using System;
using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public static class DefaultOfficeServerSettings
{
	public static Dictionary<string, SharepointSetting> SettingsDictionary = new Dictionary<string, SharepointSetting>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"BSqmDispatcherUrl",
			new SharepointSetting(OfficeServiceType.Common, "WsaUpload.ashx", typeof(string), "The relative URL or the HTTP Handler accepting BSQM uploads", "False")
		},
		{
			"BSqmIsOptedIn",
			new SharepointSetting(OfficeServiceType.Common, "@@BrowserCEIPEnabled@@", typeof(string), "The switch to turn on/off Browser SQM data collection", "False")
		},
		{
			"OfficeOnlineConfigURL",
			new SharepointSetting(OfficeServiceType.Box4, "http://r.office.microsoft.com/r/rlidClientConfig", typeof(string), "Office Online Config web service URL", "False")
		},
		{
			"Proxy",
			new SharepointSetting(OfficeServiceType.Box4, "", typeof(string), "Proxy server URL for requests outside of the current network (Office Online web site)", "True")
		}
	};
}
