using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A8D RID: 2701
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("666E3568-957C-4282-AC0C-8DF9FF47C617")]
	internal class SPSiteSessionCleanupJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007335 RID: 29493 RVA: 0x003520F0 File Offset: 0x003502F0
		public SPSiteSessionCleanupJobDefinition()
		{
		}

		// Token: 0x06007336 RID: 29494 RVA: 0x003520F8 File Offset: 0x003502F8
		public SPSiteSessionCleanupJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
			base.Schedule = SPSchedule.FromString("weekly between Sat 23:00:00 and Sun 22:00:00");
			base.IsDisabled = false;
		}

		// Token: 0x17002150 RID: 8528
		// (get) Token: 0x06007337 RID: 29495 RVA: 0x00352119 File Offset: 0x00350319
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSiteSessionCleanup", new object[0]);
			}
		}

		// Token: 0x17002151 RID: 8529
		// (get) Token: 0x06007338 RID: 29496 RVA: 0x0035212B File Offset: 0x0035032B
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionSiteSessionCleanup", new object[0]);
			}
		}

		// Token: 0x06007339 RID: 29497 RVA: 0x00352140 File Offset: 0x00350340
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (!SPKillSwitch.IsActivated(SPSiteSessionCleanupJobDefinition.SiteSessionCleanupJobEnableSwitchID, "09/08/2017", "EnableSiteSessionCleanupJob"))
			{
				return;
			}
			if (!contentDatabase.SupportsSiteSession || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase) || jobState.ShouldStop)
			{
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SiteSessionCleanupJob", TaggingUtilities.ReserveTag(23081291U), TaggingUtilities.ReserveTag(23081292U), TaggingUtilities.ReserveTag(23081293U), SPLogType.Engagement, null))
			{
				if (!contentDatabase.AcquireUnsafeHighActivityLock("SPSiteSessionCleanupJobDefinition", "HighActivityLock"))
				{
					string text = string.Format("Skipping SPSiteSessionCleanupJobDefinition job for database {0}, because it was unable to acquire HighActivityLock.", contentDatabase.Name);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23081294U), text, null);
					ULS.SendTraceTag(23081295U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
				}
				else
				{
					try
					{
						using (new SPMonitoredScope("SiteSessionCleanupJob"))
						{
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteExpiredSiteSessions())
							{
								contentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
							}
						}
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						string text2 = string.Format("SiteSessionCleanupJob failed with exception: {0} for database: {1} with Id: {2}", ex.ToString(), contentDatabase.Name, contentDatabase.Id);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23081296U), text2, null);
						ULS.SendTraceTag(23081297U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
					}
					finally
					{
						contentDatabase.ReleaseUnsafeHighActivityLock("SPSiteSessionCleanupJobDefinition", "HighActivityLock");
					}
				}
			}
		}

		// Token: 0x17002152 RID: 8530
		// (get) Token: 0x0600733A RID: 29498 RVA: 0x003522E8 File Offset: 0x003504E8
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040042CD RID: 17101
		internal const string DefaultName = "job-sitesession-cleanup";

		// Token: 0x040042CE RID: 17102
		private static readonly Guid SiteSessionCleanupJobEnableSwitchID = new Guid("35D8E6CC-77BF-432B-83F0-946F4C182070");
	}
}
