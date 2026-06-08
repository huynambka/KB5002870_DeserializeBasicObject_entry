using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class ProjectDataDiagnostics : SPSimpleUsageEvent
{
	internal string DbName;

	internal string DbServerName;

	internal Guid SiteId;

	internal string SiteUrl;

	internal Guid SiteSubscriptionId2;

	internal string EntityType;

	internal string TestName;

	internal string TestResult;

	internal int TestValue;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DbName", DbName);
			dictionary.Add("DbServerName", DbServerName);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("SiteSubscriptionId2", SiteSubscriptionId2);
			dictionary.Add("EntityType", EntityType);
			dictionary.Add("TestName", TestName);
			dictionary.Add("TestResult", TestResult);
			dictionary.Add("TestValue", TestValue);
			return dictionary;
		}
	}

	public ProjectDataDiagnostics(string pDbName, string pDbServerName, Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pEntityType, string pTestName, string pTestResult, int pTestValue)
	{
		DbName = pDbName;
		DbServerName = pDbServerName;
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		SiteSubscriptionId2 = pSiteSubscriptionId2;
		EntityType = pEntityType;
		TestName = pTestName;
		TestResult = pTestResult;
		TestValue = pTestValue;
	}

	internal ProjectDataDiagnostics()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectDataDiagnostics", PropertyDictionary);
	}

	public static void WriteLog(string pDbName, string pDbServerName, Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pEntityType, string pTestName, string pTestResult, int pTestValue)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DbName", pDbName);
		dictionary.Add("DbServerName", pDbServerName);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("SiteSubscriptionId2", pSiteSubscriptionId2);
		dictionary.Add("EntityType", pEntityType);
		dictionary.Add("TestName", pTestName);
		dictionary.Add("TestResult", pTestResult);
		dictionary.Add("TestValue", pTestValue);
		SPSimpleUsageEventLog.WriteLog("ProjectDataDiagnostics", dictionary);
	}
}
