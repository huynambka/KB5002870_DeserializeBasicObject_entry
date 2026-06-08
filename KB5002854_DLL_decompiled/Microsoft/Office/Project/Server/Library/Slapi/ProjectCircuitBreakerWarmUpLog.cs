using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ProjectCircuitBreakerWarmUpLog : SPSimpleUsageEvent
{
	internal string MachineName;

	internal string TenantHost;

	internal string IncomingUrl;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("MachineName", MachineName);
			dictionary.Add("TenantHost", TenantHost);
			dictionary.Add("IncomingUrl", IncomingUrl);
			return dictionary;
		}
	}

	public ProjectCircuitBreakerWarmUpLog(string pMachineName, string pTenantHost, string pIncomingUrl)
	{
		MachineName = pMachineName;
		TenantHost = pTenantHost;
		IncomingUrl = pIncomingUrl;
	}

	internal ProjectCircuitBreakerWarmUpLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectCircuitBreakerWarmUpLog", PropertyDictionary);
	}

	public static void WriteLog(string pMachineName, string pTenantHost, string pIncomingUrl)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("MachineName", pMachineName);
		dictionary.Add("TenantHost", pTenantHost);
		dictionary.Add("IncomingUrl", pIncomingUrl);
		SPSimpleUsageEventLog.WriteLog("ProjectCircuitBreakerWarmUpLog", dictionary);
	}
}
