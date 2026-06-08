using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("666E3568-957C-4282-AC0C-8DF9FF47C617")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSiteSessionCleanupJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-sitesession-cleanup";

	private static readonly Guid SiteSessionCleanupJobEnableSwitchID = new Guid("35D8E6CC-77BF-432B-83F0-946F4C182070");

	public override string DisplayName => SPResource.GetString("TimerJobTitleSiteSessionCleanup");

	public override string Description => SPResource.GetString("TimerJobDescriptionSiteSessionCleanup");

	public override bool EnableBackup => true;

	public SPSiteSessionCleanupJobDefinition()
	{
	}

	public SPSiteSessionCleanupJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
		base.Schedule = SPSchedule.FromString("weekly between Sat 23:00:00 and Sun 22:00:00");
		base.IsDisabled = false;
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (!SPKillSwitch.IsActivated(SiteSessionCleanupJobEnableSwitchID, "09/08/2017", "EnableSiteSessionCleanupJob") || !contentDatabase.SupportsSiteSession || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase) || jobState.ShouldStop)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SiteSessionCleanupJob", TaggingUtilities.ReserveTag(23081291u), TaggingUtilities.ReserveTag(23081292u), TaggingUtilities.ReserveTag(23081293u));
		if (!contentDatabase.AcquireUnsafeHighActivityLock("SPSiteSessionCleanupJobDefinition"))
		{
			string text = $"Skipping SPSiteSessionCleanupJobDefinition job for database {contentDatabase.Name}, because it was unable to acquire HighActivityLock.";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23081294u), text);
			ULS.SendTraceTag(23081295u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
			return;
		}
		try
		{
			using (new SPMonitoredScope("SiteSessionCleanupJob"))
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteExpiredSiteSessions();
				contentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			string text2 = $"SiteSessionCleanupJob failed with exception: {ex.ToString()} for database: {contentDatabase.Name} with Id: {contentDatabase.Id}";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23081296u), text2);
			ULS.SendTraceTag(23081297u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
		}
		finally
		{
			contentDatabase.ReleaseUnsafeHighActivityLock("SPSiteSessionCleanupJobDefinition");
		}
	}
}
