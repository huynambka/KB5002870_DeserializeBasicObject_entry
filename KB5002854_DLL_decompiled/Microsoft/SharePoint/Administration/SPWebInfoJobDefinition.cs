using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("6ad41208-c1ee-4003-898f-2ef02c313b42")]
internal class SPWebInfoJobDefinition : SPContentDatabaseJobDefinition
{
	private const string LastSiteId = "LastSiteId";

	private const string LastWebId = "LastWebId";

	internal const string DefaultName = "job-webinfo";

	public override string DisplayName => SPResource.GetString("TimerJobWebInfo");

	public SPWebInfoJobDefinition()
	{
	}

	public SPWebInfoJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		int num = 0;
		bool flag = true;
		string value = string.Empty;
		DateTime utcNow = DateTime.UtcNow;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WebInfoJob", TaggingUtilities.ReserveTag(7222934u), TaggingUtilities.ReserveTag(7222935u), TaggingUtilities.ReserveTag(7222936u), SPLogType.Diagnostic);
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222937u), "SPUsageManager for SiteInfoJob was null");
				return;
			}
			if (!local.LoggingEnabled)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222938u), "SPUsageManager for SiteInfoJob did not have logging enabled");
				return;
			}
			SPWebQuery sPWebQuery = new SPWebQuery(contentDatabase);
			if (jobState["LastSiteId"] != null)
			{
				sPWebQuery.SiteIdStart = (Guid)jobState["LastSiteId"];
			}
			if (jobState["LastWebId"] != null)
			{
				sPWebQuery.WebIdStart = (Guid)jobState["LastWebId"];
			}
			SPWebInfoCollection sPWebInfoCollection = sPWebQuery.Execute();
			foreach (SPWebInfo item in sPWebInfoCollection)
			{
				SPWebInfoUsageEntry sPWebInfoUsageEntry = new SPWebInfoUsageEntry();
				sPWebInfoUsageEntry.WebId = item.Id;
				sPWebInfoUsageEntry.ContentDBId = contentDatabase.Id;
				sPWebInfoUsageEntry.SiteId = item.SiteId;
				sPWebInfoUsageEntry.ParentWebId = item.ParentWebId;
				sPWebInfoUsageEntry.TimeCreated = item.TimeCreated;
				sPWebInfoUsageEntry.DayLastAccessed = Convert2Date(item.DayLastAccessed);
				sPWebInfoUsageEntry.WebTemplate = item.WebTemplateId;
				sPWebInfoUsageEntry.MasterUrl = item.MasterUrl;
				sPWebInfoUsageEntry.CustomMasterUrl = item.CustomMasterUrl;
				sPWebInfoUsageEntry.Language = item.Language;
				sPWebInfoUsageEntry.AllowMUI = item.AllowMUI;
				sPWebInfoUsageEntry.AlternateMUICultures = item.AlternateMUICultures;
				sPWebInfoUsageEntry.OverwriteMUICultures = item.OverwriteMUICultures;
				sPWebInfoUsageEntry.ThemeDefinition = item.ThemeDefinition;
				sPWebInfoUsageEntry.AlternateCssUrl = item.AlternateCssUrl;
				sPWebInfoUsageEntry.CustomizedCss = item.CustomizedCss;
				sPWebInfoUsageEntry.CustomJavaScriptFileUrl = item.CustomJavaScriptFileUrl;
				sPWebInfoUsageEntry.AlternateHeaderUrl = item.AlternateHeaderUrl;
				sPWebInfoUsageEntry.SiteLogoUrl = item.SiteLogoUrl;
				local.LogUsage(sPWebInfoUsageEntry);
				num++;
				jobState["LastSiteId"] = item.SiteId;
				jobState["LastWebId"] = item.Id;
			}
		}
		catch (Exception ex)
		{
			value = ex.ToString();
			flag = false;
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222939u), ex);
		}
		finally
		{
			jobState["LastSiteId"] = null;
			jobState["LastWebId"] = null;
		}
		int num2 = (int)(DateTime.UtcNow - utcNow).TotalSeconds;
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DataType", "AllWebs");
			dictionary.Add("ContentDBId", contentDatabase.Id);
			dictionary.Add("TimerJobRunningResult", flag);
			dictionary.Add("RunningTimeInSec", num2);
			dictionary.Add("RecordNumber", num);
			dictionary.Add("ErrorMessage", value);
			SPSimpleUsageEventLog.WriteLog("StaticDataUploader", dictionary);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3732120u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "logging telemetry stream for the WebInfo failed with an exception: {0}", ex2.ToString());
		}
		sPReliabilityMonitor.Success();
	}

	private DateTime? Convert2Date(short dayLastAccess)
	{
		if (dayLastAccess == 0)
		{
			return null;
		}
		return new DateTime(1899, 1, 1).AddDays((int)(ushort)dayLastAccess);
	}
}
