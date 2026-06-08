using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class ProjectLicenseCheckLog : SPSimpleUsageEvent
{
	internal string Method;

	internal string LicenseName;

	internal Guid SiteId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Method", Method);
			dictionary.Add("LicenseName", LicenseName);
			dictionary.Add("SiteId", SiteId);
			return dictionary;
		}
	}

	public ProjectLicenseCheckLog(string pMethod, string pLicenseName, Guid pSiteId)
	{
		Method = pMethod;
		LicenseName = pLicenseName;
		SiteId = pSiteId;
	}

	internal ProjectLicenseCheckLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectLicenseCheckLog", PropertyDictionary);
	}

	public static void WriteLog(string pMethod, string pLicenseName, Guid pSiteId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Method", pMethod);
		dictionary.Add("LicenseName", pLicenseName);
		dictionary.Add("SiteId", pSiteId);
		SPSimpleUsageEventLog.WriteLog("ProjectLicenseCheckLog", dictionary);
	}
}
