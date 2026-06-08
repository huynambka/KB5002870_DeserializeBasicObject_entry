using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("1b3b9933-9aa0-465e-b27a-f63d92eb65f5")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPAntivirusScanningChangeJob : SPDocumentChangeProcessingJob
{
	internal const string DefaultName = "job-antivirus-scanchange";

	private const int DefaultPermissibleProcessingStartDelayMinutes = 60;

	internal const string AntivirusScanChangeWorkerCountOverrideName = "AntivirusScanChangeWorkerCountOverride";

	internal const int MaxJobCount = 1;

	internal const long KswEnumChildrenSprocLargeFileSize = 1L;

	internal const long EnumLevelsSprocDeadlockFixKillSwitchFlag = 1L;

	private const long KswEnumLevelsSprocLargeFileSize = 2L;

	private SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob> m_dbSelector;

	private static Guid KillLargeFileSizeOptimizationId = new Guid("52e25339-caa1-4bc7-974d-8adb15a79754");

	internal static Guid EnumLevelsSprocDeadlockFixKillSwitchId = new Guid("28ef2ebd-1f17-4f42-85ca-bb0217868623");

	public override string DisplayName => SPResource.GetString("SPAntivirusScanningChangeJobTitle");

	internal static bool KillLargeFileSizeOptimization => SPKillSwitch.IsActivated(KillLargeFileSizeOptimizationId, "2/16/2018", "SNAP_KillLargeFileSizeOptimization");

	public SPAntivirusScanningChangeJob()
	{
		m_dbSelector = new SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob>(this, "job-antivirus-scanchange", "AntivirusScanChangeWorkerCountOverride", 1);
	}

	internal SPAntivirusScanningChangeJob(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
		m_dbSelector = new SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob>(this, "job-antivirus-scanchange", "AntivirusScanChangeWorkerCountOverride", 1);
	}

	protected override bool CanExecute(SPContentDatabase db, SPJobState jobState)
	{
		if (m_dbSelector.CanExecute(db))
		{
			return base.CanExecute(db, jobState);
		}
		return false;
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		if (SPFarm.CheckFlag((ServerDebugFlags)25035) || !(Name != "job-antivirus-scanchange"))
		{
			GetSettings(out var isDisabled, out var schedule, out var jobRuntime);
			base.IsDisabled = isDisabled;
			base.Schedule = schedule;
			base.JobRunTime = jobRuntime;
		}
	}

	internal void GetSettings(out bool isDisabled, out SPSchedule schedule, out int jobRuntime)
	{
		isDisabled = true;
		schedule = SPSchedule.FromString("hourly between 0 and 59");
		jobRuntime = 5;
		if (!SPFarm.CheckFlag((ServerDebugFlags)25035) && Name != "job-antivirus-scanchange")
		{
			return;
		}
		SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
		if (initializationSettings.ContainsKey("AntivirusSettings_SPAntivirusScanningChangeJob_IsDisabled"))
		{
			isDisabled = initializationSettings.GetValue<bool>("AntivirusSettings_SPAntivirusScanningChangeJob_IsDisabled");
			if (!isDisabled && Name != "job-antivirus-scanchange")
			{
				isDisabled = !m_dbSelector.CanEnableJob;
			}
			schedule = SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes", new object[1] { initializationSettings.GetValue<int>("AntivirusSettings_SPAntivirusScanningChangeJob_JobSchedule") }));
			jobRuntime = initializationSettings.GetValue<int>("AntivirusSettings_SPAntivirusScanningChangeJob_JobRunTime");
		}
	}

	protected override SPSqlCommand CreateEnumerationQuery(SPContentDatabase database, Guid siteId, Guid parentId, Guid lastDocId, DateTime? maxTimeLastWritten)
	{
		SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
		return CreateEnumerationQueryStatic(database, siteId, parentId, lastDocId, antivirusSettings.VendorId, maxTimeLastWritten, highWriteVolumeSites: false, base.FetchLimit, antivirusSettings.LargeScanFileSize, antivirusSettings.MaxScanFileSize);
	}

	internal static SPSqlCommand CreateEnumerationQueryStatic(SPContentDatabase database, Guid siteId, Guid parentId, Guid lastDocId, int virusVendorId, DateTime? maxTimeLastWritten, bool highWriteVolumeSites, long fetchLimit, long largeFileSize, long maxFileSize)
	{
		long num = 0L;
		if (KillLargeFileSizeOptimization)
		{
			num |= 1;
		}
		SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumChildrenForVirusScan(siteId, parentId, lastDocId, fetchLimit, virusVendorId, maxTimeLastWritten, highWriteVolumeSites, maxFileSize, largeFileSize, num);
		SqlParameterCollection parameters = sPSqlCommand.Parameters;
		if (!database.SupportsMaxTimeLastWrittenCheck && parameters.Contains("@MaxTimeLastWritten"))
		{
			parameters.RemoveAt("@MaxTimeLastWritten");
		}
		if (!database.SupportsHighVolumeWriteSites && parameters.Contains("@HighWriteVolumeSites"))
		{
			parameters.RemoveAt("@HighWriteVolumeSites");
		}
		if (!database.SupportsAVMaxFileSize)
		{
			parameters.RemoveAt("@MaxFileSize");
		}
		if (!database.SupportsAVLargeFileSize)
		{
			parameters.RemoveAt("@LargeFileSize");
			parameters.RemoveAt("@KillSwitchFlags");
		}
		return sPSqlCommand;
	}

	protected override SPSqlCommand CreateCurrentFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, DateTime maxTimeLastWritten)
	{
		SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
		return CreateCurrentFileStreamQueryStatic(database, siteId, docId, antivirusSettings.VendorId, maxTimeLastWritten, highVolumeSites: false, antivirusSettings.LargeScanFileSize, antivirusSettings.MaxScanFileSize);
	}

	protected override SPSqlCommand CreateHistoricalFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, int lastHistVersion)
	{
		SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
		SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumVersionsForVirusScan(siteId, docId, lastHistVersion, base.FetchLimit, false, antivirusSettings.MaxScanFileSize);
		SqlParameterCollection parameters = sPSqlCommand.Parameters;
		if (!database.SupportsHighVolumeWriteSites && parameters.Contains("@HighWriteVolumeSites"))
		{
			parameters.RemoveAt("@HighWriteVolumeSites");
		}
		if (!database.SupportsAVMaxFileSize)
		{
			parameters.RemoveAt("@MaxFileSize");
		}
		return sPSqlCommand;
	}

	protected override SPChangeQuery CreateChangeQuery()
	{
		return CreateChangeQuery(base.FetchLimit);
	}

	protected override void Process(SPFileSlim doc)
	{
		Process(doc, "SPAntivirusScanningChangeJob");
	}

	internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
	{
		OnError(database, siteId, docId, histVersion, ex, GetType().FullName);
	}

	internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
	{
		OnError(database, siteId, docId, level, ex, GetType().FullName);
	}

	internal override void OnDocProcessingStarting(SPContentDatabase database, Guid siteId, Guid docId, DateTime enqueueTime)
	{
		long num = Convert.ToInt64((DateTime.UtcNow - enqueueTime).TotalMinutes);
		ULS.SendTraceTag(7464856u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "File processed after [Database={0}][delay={1}][enqueueTime={2}][dequeueTime={3}]", database.Name, num, enqueueTime, DateTime.UtcNow);
		ULS.PerfmonSet(PCID.SPAntivirusScanningChangeJob_ScanStartDelay, num);
		if (num > 60)
		{
			ULS.PerfmonEvent(PCID.SPDocumentChangeProcessingJob_NumScanOutOfSLA);
		}
	}

	internal static SPSqlCommand CreateCurrentFileStreamQueryStatic(SPContentDatabase database, Guid siteId, Guid docId, int virusVendorId, DateTime maxTimeLastWritten, bool highVolumeSites, long largeFileSize, long maxScanFileSize)
	{
		long num = 0L;
		if (KillLargeFileSizeOptimization)
		{
			num |= 2;
		}
		SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumLevelsForVirusScan(siteId, docId, virusVendorId, maxTimeLastWritten, highVolumeSites, num, maxScanFileSize, largeFileSize);
		SqlParameterCollection parameters = sPSqlCommand.Parameters;
		if ((!database.SupportsEnumLevelsMaxTimeLastWrittenCheck || !SPFarm.CheckFlag((ServerDebugFlags)25059)) && parameters.Contains("@MaxTimeLastWritten"))
		{
			parameters.RemoveAt("@MaxTimeLastWritten");
		}
		if (!database.SupportsHighVolumeWriteSites && parameters.Contains("@HighWriteVolumeSites"))
		{
			parameters.RemoveAt("@HighWriteVolumeSites");
		}
		if (!database.SupportsEnumLevelVirusScanKillSwitch && parameters.Contains("@KillSwitchFlags"))
		{
			parameters.RemoveAt("@KillSwitchFlags");
		}
		if (!database.SupportsAVMaxFileSize)
		{
			parameters.RemoveAt("@MaxFileSize");
		}
		if (!database.SupportsAVLargeFileSize)
		{
			parameters.RemoveAt("@LargeFileSize");
		}
		return sPSqlCommand;
	}

	internal static void Process(SPFileSlim doc, string jobname)
	{
		SPAntiVirusScanningJobAuditScope.ApplyAuditScopes(doc, delegate
		{
			using Stream stream = doc.OpenBinaryStream((OpenBinaryFlags)1027);
			if (stream != null)
			{
				CheckForZeroes(jobname, doc, stream);
			}
		});
	}

	internal static void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex, string jobname)
	{
		if (IsFileNotFoundException(ex) || ex is DirectoryNotFoundException)
		{
			ULS.SendTraceTag(7971478u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "File has been deleted before processing - [Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", database.Name, siteId, docId, histVersion);
		}
		else
		{
			ULSEvent.eventWSS_ScanFailureOnFile.Send(jobname, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", database.Name, siteId, docId, histVersion), ex.ToString());
		}
	}

	internal static void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex, string jobname)
	{
		if (!IsFileNotFoundException(ex))
		{
			ULSEvent.eventWSS_ScanFailureOnFile.Send(jobname, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}]", database.Name, siteId, docId, level), ex.ToString());
		}
	}

	internal static bool IsFileNotFoundException(Exception ex)
	{
		if (ex is FileNotFoundException)
		{
			return true;
		}
		if (ex is COMException ex2 && (ex2.ErrorCode == -2130247151 || ex2.ErrorCode == SPWin32ErrorHelper.HresultFromWin32(2u)))
		{
			return true;
		}
		if (ex is SPException ex3 && (ex3.ErrorCode == -2130247151 || ex3.ErrorCode == SPWin32ErrorHelper.HresultFromWin32(2u)))
		{
			return true;
		}
		return false;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "777b5f11-a87f-4d10-b575-ac01ded2de6e" })]
	internal static void CheckForZeroes(string jobName, SPFileSlim doc, Stream stm)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)25014) || stm.Length == 0)
		{
			return;
		}
		bool flag = true;
		while (true)
		{
			int num = stm.ReadByte();
			if (num == -1)
			{
				break;
			}
			if (num != 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			if (doc.HistVersion != 0)
			{
				ULSEvent.eventWSS_ScanAllZeroFile.Send(jobName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}][Length={4}][Extension={5}]", doc.DatabaseName, doc.SiteId, doc.DocId, doc.HistVersion, stm.Length, Path.GetExtension(doc.ServerRelativeUrl).TrimStart('.')));
			}
			else
			{
				ULSEvent.eventWSS_ScanAllZeroFile.Send(jobName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}][Length={4}][Extension={5}]", doc.DatabaseName, doc.SiteId, doc.DocId, doc.Level, stm.Length, Path.GetExtension(doc.ServerRelativeUrl).TrimStart('.')));
			}
		}
	}

	internal static SPChangeQuery CreateChangeQuery(long fetchLimit)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: false, AllChangeTypes: false);
		sPChangeQuery.Item = true;
		sPChangeQuery.List = true;
		sPChangeQuery.Web = true;
		sPChangeQuery.Site = true;
		sPChangeQuery.File = true;
		sPChangeQuery.Folder = true;
		sPChangeQuery.Add = true;
		sPChangeQuery.Update = true;
		sPChangeQuery.Rename = true;
		sPChangeQuery.MoveInto = true;
		sPChangeQuery.Restore = true;
		sPChangeQuery.IgnoreStartTokenNotFoundError = true;
		sPChangeQuery.FetchLimit = fetchLimit;
		return sPChangeQuery;
	}
}
