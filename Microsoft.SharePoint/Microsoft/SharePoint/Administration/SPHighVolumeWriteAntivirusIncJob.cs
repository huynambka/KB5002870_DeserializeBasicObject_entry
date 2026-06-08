using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AAF RID: 2735
	[Guid("a1ce4e22-2ac0-4299-947d-e94097924fb7")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class SPHighVolumeWriteAntivirusIncJob : SPDocumentChangeProcessingJob
	{
		// Token: 0x0600741B RID: 29723 RVA: 0x00357789 File Offset: 0x00355989
		public SPHighVolumeWriteAntivirusIncJob()
		{
		}

		// Token: 0x0600741C RID: 29724 RVA: 0x00357791 File Offset: 0x00355991
		internal SPHighVolumeWriteAntivirusIncJob(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x0600741D RID: 29725 RVA: 0x0035779B File Offset: 0x0035599B
		protected override bool CanExecute(SPContentDatabase db, SPJobState jobState)
		{
			return !SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated && base.CanExecute(db, jobState) && db.SupportsHighVolumeWriteSites;
		}

		// Token: 0x0600741E RID: 29726 RVA: 0x003577B8 File Offset: 0x003559B8
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			bool flag;
			SPSchedule spschedule;
			int num;
			this.GetSettings(out flag, out spschedule, out num);
			base.IsDisabled = flag;
			base.Schedule = spschedule;
			base.JobRunTime = num;
		}

		// Token: 0x0600741F RID: 29727 RVA: 0x003577EC File Offset: 0x003559EC
		internal void GetSettings(out bool isDisabled, out SPSchedule schedule, out int jobRuntime)
		{
			isDisabled = true;
			schedule = SPSchedule.FromString("hourly between 0 and 59");
			jobRuntime = 5;
			SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
			if (initializationSettings.ContainsKey("AntivirusSettings_SPHighVolumeWriteAntivirusIncJob_IsDisabled"))
			{
				isDisabled = initializationSettings.GetValue<bool>("AntivirusSettings_SPHighVolumeWriteAntivirusIncJob_IsDisabled");
				schedule = SPSchedule.FromString(initializationSettings.GetValue<string>("AntivirusSettings_SPHighVolumeWriteAntivirusIncJob_JobSchedule"));
				jobRuntime = initializationSettings.GetValue<int>("AntivirusSettings_SPHighVolumeWriteAntivirusIncJob_JobRunTime");
			}
		}

		// Token: 0x1700219C RID: 8604
		// (get) Token: 0x06007420 RID: 29728 RVA: 0x00357850 File Offset: 0x00355A50
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPHighVolumeWriteAntivirusIncJobTitle", new object[0]);
			}
		}

		// Token: 0x06007421 RID: 29729 RVA: 0x00357864 File Offset: 0x00355A64
		protected override SPSqlCommand CreateEnumerationQuery(SPContentDatabase database, Guid siteId, Guid parentId, Guid lastDocId, DateTime? maxTimeLastWritten)
		{
			SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
			return SPAntivirusScanningChangeJob.CreateEnumerationQueryStatic(database, siteId, parentId, lastDocId, antivirusSettings.VendorId, maxTimeLastWritten, true, base.FetchLimit, antivirusSettings.LargeScanFileSize, antivirusSettings.MaxScanFileSize);
		}

		// Token: 0x06007422 RID: 29730 RVA: 0x003578A8 File Offset: 0x00355AA8
		protected override SPSqlCommand CreateCurrentFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, DateTime maxTimeLastWritten)
		{
			SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
			return SPAntivirusScanningChangeJob.CreateCurrentFileStreamQueryStatic(database, siteId, docId, antivirusSettings.VendorId, maxTimeLastWritten, true, antivirusSettings.LargeScanFileSize, antivirusSettings.MaxScanFileSize);
		}

		// Token: 0x06007423 RID: 29731 RVA: 0x003578E4 File Offset: 0x00355AE4
		protected override SPSqlCommand CreateHistoricalFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, int lastHistVersion)
		{
			SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
			SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumVersionsForVirusScan(new Guid?(siteId), new Guid?(docId), new int?(lastHistVersion), new long?(base.FetchLimit), new bool?(true), new long?(antivirusSettings.MaxScanFileSize));
			SqlParameterCollection parameters = spsqlCommand.Parameters;
			if (!database.SupportsAVMaxFileSize)
			{
				parameters.RemoveAt("@MaxFileSize");
			}
			return spsqlCommand;
		}

		// Token: 0x06007424 RID: 29732 RVA: 0x00357952 File Offset: 0x00355B52
		protected override SPChangeQuery CreateChangeQuery()
		{
			return SPAntivirusScanningChangeJob.CreateChangeQuery(base.FetchLimit);
		}

		// Token: 0x06007425 RID: 29733 RVA: 0x0035795F File Offset: 0x00355B5F
		protected override void Process(SPFileSlim doc)
		{
			SPAntivirusScanningChangeJob.Process(doc, "SPHighVolumeWriteAntivirusIncJob");
		}

		// Token: 0x06007426 RID: 29734 RVA: 0x0035796C File Offset: 0x00355B6C
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
		{
			SPAntivirusScanningChangeJob.OnError(database, siteId, docId, histVersion, ex, base.GetType().FullName);
		}

		// Token: 0x06007427 RID: 29735 RVA: 0x00357985 File Offset: 0x00355B85
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
		{
			SPAntivirusScanningChangeJob.OnError(database, siteId, docId, level, ex, base.GetType().FullName);
		}

		// Token: 0x04004330 RID: 17200
		internal const string DefaultName = "job-antivirus-hvscanchange";
	}
}
