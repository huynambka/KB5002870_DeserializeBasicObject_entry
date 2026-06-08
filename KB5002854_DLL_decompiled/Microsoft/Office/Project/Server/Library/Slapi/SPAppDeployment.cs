using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SPAppDeployment : SPSimpleUsageEvent
{
	internal string Operation;

	internal string ErrorMessage;

	internal string SPAppInstanceAppTitle;

	internal string SPAppInstanceInstallationLocaleSettings;

	internal Guid SPAppInstanceSiteId;

	internal Guid SPAppInstanceWebId;

	internal string SPAppAssetId;

	internal Guid SPAppProductId;

	internal string SPAppSource;

	internal string SPAppVersionString;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Operation", Operation);
			dictionary.Add("ErrorMessage", ErrorMessage);
			dictionary.Add("SPAppInstanceAppTitle", SPAppInstanceAppTitle);
			dictionary.Add("SPAppInstanceInstallationLocaleSettings", SPAppInstanceInstallationLocaleSettings);
			dictionary.Add("SPAppInstanceSiteId", SPAppInstanceSiteId);
			dictionary.Add("SPAppInstanceWebId", SPAppInstanceWebId);
			dictionary.Add("SPAppAssetId", SPAppAssetId);
			dictionary.Add("SPAppProductId", SPAppProductId);
			dictionary.Add("SPAppSource", SPAppSource);
			dictionary.Add("SPAppVersionString", SPAppVersionString);
			return dictionary;
		}
	}

	public SPAppDeployment(string pOperation, string pErrorMessage, string pSPAppInstanceAppTitle, string pSPAppInstanceInstallationLocaleSettings, Guid pSPAppInstanceSiteId, Guid pSPAppInstanceWebId, string pSPAppAssetId, Guid pSPAppProductId, string pSPAppSource, string pSPAppVersionString)
	{
		Operation = pOperation;
		ErrorMessage = pErrorMessage;
		SPAppInstanceAppTitle = pSPAppInstanceAppTitle;
		SPAppInstanceInstallationLocaleSettings = pSPAppInstanceInstallationLocaleSettings;
		SPAppInstanceSiteId = pSPAppInstanceSiteId;
		SPAppInstanceWebId = pSPAppInstanceWebId;
		SPAppAssetId = pSPAppAssetId;
		SPAppProductId = pSPAppProductId;
		SPAppSource = pSPAppSource;
		SPAppVersionString = pSPAppVersionString;
	}

	internal SPAppDeployment()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPAppDeployment", PropertyDictionary);
	}

	public static void WriteLog(string pOperation, string pErrorMessage, string pSPAppInstanceAppTitle, string pSPAppInstanceInstallationLocaleSettings, Guid pSPAppInstanceSiteId, Guid pSPAppInstanceWebId, string pSPAppAssetId, Guid pSPAppProductId, string pSPAppSource, string pSPAppVersionString)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Operation", pOperation);
		dictionary.Add("ErrorMessage", pErrorMessage);
		dictionary.Add("SPAppInstanceAppTitle", pSPAppInstanceAppTitle);
		dictionary.Add("SPAppInstanceInstallationLocaleSettings", pSPAppInstanceInstallationLocaleSettings);
		dictionary.Add("SPAppInstanceSiteId", pSPAppInstanceSiteId);
		dictionary.Add("SPAppInstanceWebId", pSPAppInstanceWebId);
		dictionary.Add("SPAppAssetId", pSPAppAssetId);
		dictionary.Add("SPAppProductId", pSPAppProductId);
		dictionary.Add("SPAppSource", pSPAppSource);
		dictionary.Add("SPAppVersionString", pSPAppVersionString);
		SPSimpleUsageEventLog.WriteLog("SPAppDeployment", dictionary);
	}
}
