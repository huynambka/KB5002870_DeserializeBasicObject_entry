using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("a1ce4e22-2ac0-4299-947d-e94097924fb7")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPHighVolumeWriteAntivirusIncJob : SPDocumentChangeProcessingJob
{
	internal const string DefaultName = "job-antivirus-hvscanchange";

	public override string DisplayName => SPResource.GetString("SPHighVolumeWriteAntivirusIncJobTitle");

	public SPHighVolumeWriteAntivirusIncJob()
	{
	}

	internal SPHighVolumeWriteAntivirusIncJob(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	protected override bool CanExecute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated && base.CanExecute(db, jobState))
		{
			return db.SupportsHighVolumeWriteSites;
		}
		return false;
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		GetSettings(out var isDisabled, out var schedule, out var jobRuntime);
		base.IsDisabled = isDisabled;
		base.Schedule = schedule;
		base.JobRunTime = jobRuntime;
	}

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

	protected override SPSqlCommand CreateEnumerationQuery(SPContentDatabase database, Guid siteId, Guid parentId, Guid lastDocId, DateTime? maxTimeLastWritten)
	{
		SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
		return SPAntivirusScanningChangeJob.CreateEnumerationQueryStatic(database, siteId, parentId, lastDocId, antivirusSettings.VendorId, maxTimeLastWritten, highWriteVolumeSites: true, base.FetchLimit, antivirusSettings.LargeScanFileSize, antivirusSettings.MaxScanFileSize);
	}

	protected override SPSqlCommand CreateCurrentFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, DateTime maxTimeLastWritten)
	{
		SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
		return SPAntivirusScanningChangeJob.CreateCurrentFileStreamQueryStatic(database, siteId, docId, antivirusSettings.VendorId, maxTimeLastWritten, highVolumeSites: true, antivirusSettings.LargeScanFileSize, antivirusSettings.MaxScanFileSize);
	}

	protected override SPSqlCommand CreateHistoricalFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, int lastHistVersion)
	{
		SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
		SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumVersionsForVirusScan(siteId, docId, lastHistVersion, base.FetchLimit, true, antivirusSettings.MaxScanFileSize);
		SqlParameterCollection parameters = sPSqlCommand.Parameters;
		if (!database.SupportsAVMaxFileSize)
		{
			parameters.RemoveAt("@MaxFileSize");
		}
		return sPSqlCommand;
	}

	protected override SPChangeQuery CreateChangeQuery()
	{
		return SPAntivirusScanningChangeJob.CreateChangeQuery(base.FetchLimit);
	}

	protected override void Process(SPFileSlim doc)
	{
		SPAntivirusScanningChangeJob.Process(doc, "SPHighVolumeWriteAntivirusIncJob");
	}

	internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
	{
		SPAntivirusScanningChangeJob.OnError(database, siteId, docId, histVersion, ex, GetType().FullName);
	}

	internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
	{
		SPAntivirusScanningChangeJob.OnError(database, siteId, docId, level, ex, GetType().FullName);
	}
}
