using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class ProjectDiagnosticTimephasedError : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal string SiteUrl;

	internal Guid SiteSubscriptionId2;

	internal string Store;

	internal Guid ProjectUid;

	internal string ObjectType;

	internal Guid ObjectUid;

	internal string SubObjectType;

	internal Guid SubObjectUid;

	internal DateTime SegmentStart;

	internal string ErrorTagAsString;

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
			dictionary.Add("Store", Store);
			dictionary.Add("ProjectUid", ProjectUid);
			dictionary.Add("ObjectType", ObjectType);
			dictionary.Add("ObjectUid", ObjectUid);
			dictionary.Add("SubObjectType", SubObjectType);
			dictionary.Add("SubObjectUid", SubObjectUid);
			dictionary.Add("SegmentStart", SegmentStart);
			dictionary.Add("ErrorTagAsString", ErrorTagAsString);
			dictionary.Add("ErrorTag", ErrorTag);
			dictionary.Add("ErrorText", ErrorText);
			return dictionary;
		}
	}

	public ProjectDiagnosticTimephasedError(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pStore, Guid pProjectUid, string pObjectType, Guid pObjectUid, string pSubObjectType, Guid pSubObjectUid, DateTime pSegmentStart, string pErrorTagAsString, long pErrorTag, string pErrorText)
	{
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		SiteSubscriptionId2 = pSiteSubscriptionId2;
		Store = pStore;
		ProjectUid = pProjectUid;
		ObjectType = pObjectType;
		ObjectUid = pObjectUid;
		SubObjectType = pSubObjectType;
		SubObjectUid = pSubObjectUid;
		SegmentStart = pSegmentStart;
		ErrorTagAsString = pErrorTagAsString;
		ErrorTag = pErrorTag;
		ErrorText = pErrorText;
	}

	internal ProjectDiagnosticTimephasedError()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticTimephasedError", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pStore, Guid pProjectUid, string pObjectType, Guid pObjectUid, string pSubObjectType, Guid pSubObjectUid, DateTime pSegmentStart, string pErrorTagAsString, long pErrorTag, string pErrorText)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("SiteSubscriptionId2", pSiteSubscriptionId2);
		dictionary.Add("Store", pStore);
		dictionary.Add("ProjectUid", pProjectUid);
		dictionary.Add("ObjectType", pObjectType);
		dictionary.Add("ObjectUid", pObjectUid);
		dictionary.Add("SubObjectType", pSubObjectType);
		dictionary.Add("SubObjectUid", pSubObjectUid);
		dictionary.Add("SegmentStart", pSegmentStart);
		dictionary.Add("ErrorTagAsString", pErrorTagAsString);
		dictionary.Add("ErrorTag", pErrorTag);
		dictionary.Add("ErrorText", pErrorText);
		SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticTimephasedError", dictionary);
	}
}
