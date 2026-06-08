using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A93 RID: 2707
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("41A7E1CB-03ED-41F4-BDB7-6FAC3A5D66DD")]
	internal class SPActivitiesAutoCleanJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007355 RID: 29525 RVA: 0x00352937 File Offset: 0x00350B37
		public SPActivitiesAutoCleanJobDefinition()
		{
		}

		// Token: 0x06007356 RID: 29526 RVA: 0x0035293F File Offset: 0x00350B3F
		public SPActivitiesAutoCleanJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
			base.Schedule = SPSchedule.FromString("weekly at sat 05:00:00");
			base.IsDisabled = false;
		}

		// Token: 0x1700215C RID: 8540
		// (get) Token: 0x06007357 RID: 29527 RVA: 0x00352960 File Offset: 0x00350B60
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleActivitiesAutoClean", new object[0]);
			}
		}

		// Token: 0x1700215D RID: 8541
		// (get) Token: 0x06007358 RID: 29528 RVA: 0x00352972 File Offset: 0x00350B72
		public override string Description
		{
			get
			{
				return SPResource.GetString("ActivitiesAutoCleanJobDescription", new object[0]);
			}
		}

		// Token: 0x06007359 RID: 29529 RVA: 0x00352984 File Offset: 0x00350B84
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!db.SupportsOutputNewActivity || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
			{
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ActivitiesAutoCleanJob", TaggingUtilities.ReserveTag(21537356U), TaggingUtilities.ReserveTag(21537357U), TaggingUtilities.ReserveTag(21537358U), SPLogType.Engagement, null))
			{
				string databaseInformation = db.GetDatabaseInformation("DBInfoActivitiesAutoCleanJobField");
				int num = (int.TryParse(databaseInformation, out num) ? num : 60);
				try
				{
					using (new SPMonitoredScope("ActivitiesAutoCleanJob"))
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteAllSitesActivities(new int?(num)))
						{
							db.SqlSession.ExecuteNonQuery(spsqlCommand);
						}
					}
				}
				catch (Exception ex)
				{
					string text = string.Format("Activities auto clean exception: {0} for database: {1} with Id: {2}", ex, db.Name, db.Id);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21537359U), text, null);
					ULS.SendTraceTag(20525208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
					return;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x1700215E RID: 8542
		// (get) Token: 0x0600735A RID: 29530 RVA: 0x00352AC8 File Offset: 0x00350CC8
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040042D2 RID: 17106
		internal const string DefaultName = "job-activities-autoclean";

		// Token: 0x040042D3 RID: 17107
		private const string c_DBInfoActivitiesAutoCleanJobField = "DBInfoActivitiesAutoCleanJobField";

		// Token: 0x040042D4 RID: 17108
		private const int c_NoDaysKeepActivities = 60;
	}
}
