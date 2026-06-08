using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class ProjectDiagnosticTimephased : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal string SiteUrl;

	internal Guid SiteSubscriptionId2;

	internal Guid ProjectUid;

	internal Guid AssignmentUid;

	internal string SourceComparison;

	internal string WorkField;

	internal DateTime Date;

	internal string Result;

	internal double Value1;

	internal double Value2;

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
			dictionary.Add("SourceComparison", SourceComparison);
			dictionary.Add("WorkField", WorkField);
			dictionary.Add("Date", Date);
			dictionary.Add("Result", Result);
			dictionary.Add("Value1", Value1);
			dictionary.Add("Value2", Value2);
			return dictionary;
		}
	}

	public ProjectDiagnosticTimephased(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, Guid pProjectUid, Guid pAssignmentUid, string pSourceComparison, string pWorkField, DateTime pDate, string pResult, double pValue1, double pValue2)
	{
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		SiteSubscriptionId2 = pSiteSubscriptionId2;
		ProjectUid = pProjectUid;
		AssignmentUid = pAssignmentUid;
		SourceComparison = pSourceComparison;
		WorkField = pWorkField;
		Date = pDate;
		Result = pResult;
		Value1 = pValue1;
		Value2 = pValue2;
	}

	internal ProjectDiagnosticTimephased()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticTimephased", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, Guid pProjectUid, Guid pAssignmentUid, string pSourceComparison, string pWorkField, DateTime pDate, string pResult, double pValue1, double pValue2)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("SiteSubscriptionId2", pSiteSubscriptionId2);
		dictionary.Add("ProjectUid", pProjectUid);
		dictionary.Add("AssignmentUid", pAssignmentUid);
		dictionary.Add("SourceComparison", pSourceComparison);
		dictionary.Add("WorkField", pWorkField);
		dictionary.Add("Date", pDate);
		dictionary.Add("Result", pResult);
		dictionary.Add("Value1", pValue1);
		dictionary.Add("Value2", pValue2);
		SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticTimephased", dictionary);
	}
}
