using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class ProjectDiagnosticAssert : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal string SiteUrl;

	internal Guid SiteSubscriptionId2;

	internal Guid ProjectUid;

	internal Guid AssignmentUid;

	internal long ErrorTag;

	internal string ErrorText;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("SiteSubscriptionId2", SiteSubscriptionId2);
			dictionary.Add("ProjectUid", ProjectUid);
			dictionary.Add("AssignmentUid", AssignmentUid);
			dictionary.Add("ErrorTag", ErrorTag);
			dictionary.Add("ErrorText", ErrorText);
			return dictionary;
		}
	}

	public ProjectDiagnosticAssert(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, Guid pProjectUid, Guid pAssignmentUid, long pErrorTag, string pErrorText)
	{
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		SiteSubscriptionId2 = pSiteSubscriptionId2;
		ProjectUid = pProjectUid;
		AssignmentUid = pAssignmentUid;
		ErrorTag = pErrorTag;
		ErrorText = pErrorText;
	}

	internal ProjectDiagnosticAssert()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticAssert", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, Guid pProjectUid, Guid pAssignmentUid, long pErrorTag, string pErrorText)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("SiteSubscriptionId2", pSiteSubscriptionId2);
		dictionary.Add("ProjectUid", pProjectUid);
		dictionary.Add("AssignmentUid", pAssignmentUid);
		dictionary.Add("ErrorTag", pErrorTag);
		dictionary.Add("ErrorText", pErrorText);
		SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticAssert", dictionary);
	}
}
