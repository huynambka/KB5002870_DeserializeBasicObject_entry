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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AAE RID: 2734
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("1b3b9933-9aa0-465e-b27a-f63d92eb65f5")]
	internal sealed class SPAntivirusScanningChangeJob : SPDocumentChangeProcessingJob
	{
		// Token: 0x06007403 RID: 29699 RVA: 0x00356E29 File Offset: 0x00355029
		public SPAntivirusScanningChangeJob()
		{
			this.m_dbSelector = new SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob>(this, "job-antivirus-scanchange", "AntivirusScanChangeWorkerCountOverride", 1);
		}

		// Token: 0x06007404 RID: 29700 RVA: 0x00356E48 File Offset: 0x00355048
		internal SPAntivirusScanningChangeJob(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
			this.m_dbSelector = new SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob>(this, "job-antivirus-scanchange", "AntivirusScanChangeWorkerCountOverride", 1);
		}

		// Token: 0x06007405 RID: 29701 RVA: 0x00356E6C File Offset: 0x0035506C
		protected override bool CanExecute(SPContentDatabase db, SPJobState jobState)
		{
			bool flag = this.m_dbSelector.CanExecute(db);
			return flag && base.CanExecute(db, jobState);
		}

		// Token: 0x06007406 RID: 29702 RVA: 0x00356E94 File Offset: 0x00355094
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			if (!SPFarm.CheckFlag(ServerDebugFlags.EnableMultipleAntivirusJobInstances) && this.Name != "job-antivirus-scanchange")
			{
				return;
			}
			bool flag;
			SPSchedule spschedule;
			int num;
			this.GetSettings(out flag, out spschedule, out num);
			base.IsDisabled = flag;
			base.Schedule = spschedule;
			base.JobRunTime = num;
		}

		// Token: 0x06007407 RID: 29703 RVA: 0x00356EE8 File Offset: 0x003550E8
		internal void GetSettings(out bool isDisabled, out SPSchedule schedule, out int jobRuntime)
		{
			isDisabled = true;
			schedule = SPSchedule.FromString("hourly between 0 and 59");
			jobRuntime = 5;
			if (!SPFarm.CheckFlag(ServerDebugFlags.EnableMultipleAntivirusJobInstances) && this.Name != "job-antivirus-scanchange")
			{
				return;
			}
			SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
			if (initializationSettings.ContainsKey("AntivirusSettings_SPAntivirusScanningChangeJob_IsDisabled"))
			{
				isDisabled = initializationSettings.GetValue<bool>("AntivirusSettings_SPAntivirusScanningChangeJob_IsDisabled");
				if (!isDisabled && this.Name != "job-antivirus-scanchange")
				{
					isDisabled = !this.m_dbSelector.CanEnableJob;
				}
				schedule = SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes", new object[] { initializationSettings.GetValue<int>("AntivirusSettings_SPAntivirusScanningChangeJob_JobSchedule") }));
				jobRuntime = initializationSettings.GetValue<int>("AntivirusSettings_SPAntivirusScanningChangeJob_JobRunTime");
			}
		}

		// Token: 0x1700219A RID: 8602
		// (get) Token: 0x06007408 RID: 29704 RVA: 0x00356FB0 File Offset: 0x003551B0
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPAntivirusScanningChangeJobTitle", new object[0]);
			}
		}

		// Token: 0x1700219B RID: 8603
		// (get) Token: 0x06007409 RID: 29705 RVA: 0x00356FC2 File Offset: 0x003551C2
		internal static bool KillLargeFileSizeOptimization
		{
			get
			{
				return SPKillSwitch.IsActivated(SPAntivirusScanningChangeJob.KillLargeFileSizeOptimizationId, "2/16/2018", "SNAP_KillLargeFileSizeOptimization");
			}
		}

		// Token: 0x0600740A RID: 29706 RVA: 0x00356FD8 File Offset: 0x003551D8
		protected override SPSqlCommand CreateEnumerationQuery(SPContentDatabase database, Guid siteId, Guid parentId, Guid lastDocId, DateTime? maxTimeLastWritten)
		{
			SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
			return SPAntivirusScanningChangeJob.CreateEnumerationQueryStatic(database, siteId, parentId, lastDocId, antivirusSettings.VendorId, maxTimeLastWritten, false, base.FetchLimit, antivirusSettings.LargeScanFileSize, antivirusSettings.MaxScanFileSize);
		}

		// Token: 0x0600740B RID: 29707 RVA: 0x0035701C File Offset: 0x0035521C
		internal static SPSqlCommand CreateEnumerationQueryStatic(SPContentDatabase database, Guid siteId, Guid parentId, Guid lastDocId, int virusVendorId, DateTime? maxTimeLastWritten, bool highWriteVolumeSites, long fetchLimit, long largeFileSize, long maxFileSize)
		{
			long num = 0L;
			if (SPAntivirusScanningChangeJob.KillLargeFileSizeOptimization)
			{
				num |= 1L;
			}
			SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumChildrenForVirusScan(new Guid?(siteId), new Guid?(parentId), new Guid?(lastDocId), new long?(fetchLimit), new int?(virusVendorId), maxTimeLastWritten, new bool?(highWriteVolumeSites), new long?(maxFileSize), new long?(largeFileSize), new long?(num));
			SqlParameterCollection parameters = spsqlCommand.Parameters;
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
			return spsqlCommand;
		}

		// Token: 0x0600740C RID: 29708 RVA: 0x003570F4 File Offset: 0x003552F4
		protected override SPSqlCommand CreateCurrentFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, DateTime maxTimeLastWritten)
		{
			SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
			return SPAntivirusScanningChangeJob.CreateCurrentFileStreamQueryStatic(database, siteId, docId, antivirusSettings.VendorId, maxTimeLastWritten, false, antivirusSettings.LargeScanFileSize, antivirusSettings.MaxScanFileSize);
		}

		// Token: 0x0600740D RID: 29709 RVA: 0x00357130 File Offset: 0x00355330
		protected override SPSqlCommand CreateHistoricalFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, int lastHistVersion)
		{
			SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
			SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumVersionsForVirusScan(new Guid?(siteId), new Guid?(docId), new int?(lastHistVersion), new long?(base.FetchLimit), new bool?(false), new long?(antivirusSettings.MaxScanFileSize));
			SqlParameterCollection parameters = spsqlCommand.Parameters;
			if (!database.SupportsHighVolumeWriteSites && parameters.Contains("@HighWriteVolumeSites"))
			{
				parameters.RemoveAt("@HighWriteVolumeSites");
			}
			if (!database.SupportsAVMaxFileSize)
			{
				parameters.RemoveAt("@MaxFileSize");
			}
			return spsqlCommand;
		}

		// Token: 0x0600740E RID: 29710 RVA: 0x003571BE File Offset: 0x003553BE
		protected override SPChangeQuery CreateChangeQuery()
		{
			return SPAntivirusScanningChangeJob.CreateChangeQuery(base.FetchLimit);
		}

		// Token: 0x0600740F RID: 29711 RVA: 0x003571CB File Offset: 0x003553CB
		protected override void Process(SPFileSlim doc)
		{
			SPAntivirusScanningChangeJob.Process(doc, "SPAntivirusScanningChangeJob");
		}

		// Token: 0x06007410 RID: 29712 RVA: 0x003571D8 File Offset: 0x003553D8
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
		{
			SPAntivirusScanningChangeJob.OnError(database, siteId, docId, histVersion, ex, base.GetType().FullName);
		}

		// Token: 0x06007411 RID: 29713 RVA: 0x003571F1 File Offset: 0x003553F1
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
		{
			SPAntivirusScanningChangeJob.OnError(database, siteId, docId, level, ex, base.GetType().FullName);
		}

		// Token: 0x06007412 RID: 29714 RVA: 0x0035720C File Offset: 0x0035540C
		internal override void OnDocProcessingStarting(SPContentDatabase database, Guid siteId, Guid docId, DateTime enqueueTime)
		{
			long num = Convert.ToInt64((DateTime.UtcNow - enqueueTime).TotalMinutes);
			ULS.SendTraceTag(7464856U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "File processed after [Database={0}][delay={1}][enqueueTime={2}][dequeueTime={3}]", new object[]
			{
				database.Name,
				num,
				enqueueTime,
				DateTime.UtcNow
			});
			ULS.PerfmonSet(PCID.SPAntivirusScanningChangeJob_ScanStartDelay, num);
			if (num > 60L)
			{
				ULS.PerfmonEvent(PCID.SPDocumentChangeProcessingJob_NumScanOutOfSLA);
			}
		}

		// Token: 0x06007413 RID: 29715 RVA: 0x00357298 File Offset: 0x00355498
		internal static SPSqlCommand CreateCurrentFileStreamQueryStatic(SPContentDatabase database, Guid siteId, Guid docId, int virusVendorId, DateTime maxTimeLastWritten, bool highVolumeSites, long largeFileSize, long maxScanFileSize)
		{
			long num = 0L;
			if (SPAntivirusScanningChangeJob.KillLargeFileSizeOptimization)
			{
				num |= 2L;
			}
			SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumLevelsForVirusScan(new Guid?(siteId), new Guid?(docId), new int?(virusVendorId), new DateTime?(maxTimeLastWritten), new bool?(highVolumeSites), new long?(num), new long?(maxScanFileSize), new long?(largeFileSize));
			SqlParameterCollection parameters = spsqlCommand.Parameters;
			if ((!database.SupportsEnumLevelsMaxTimeLastWrittenCheck || !SPFarm.CheckFlag(ServerDebugFlags.DisableMaxChangeTimeCheckForFolderScans)) && parameters.Contains("@MaxTimeLastWritten"))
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
			return spsqlCommand;
		}

		// Token: 0x06007414 RID: 29716 RVA: 0x003573E0 File Offset: 0x003555E0
		internal static void Process(SPFileSlim doc, string jobname)
		{
			SPAntiVirusScanningJobAuditScope.ApplyAuditScopes(doc, delegate
			{
				using (Stream stream = doc.OpenBinaryStream((OpenBinaryFlags)1027))
				{
					if (stream != null)
					{
						SPAntivirusScanningChangeJob.CheckForZeroes(jobname, doc, stream);
					}
				}
			});
		}

		// Token: 0x06007415 RID: 29717 RVA: 0x00357418 File Offset: 0x00355618
		internal static void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex, string jobname)
		{
			if (SPAntivirusScanningChangeJob.IsFileNotFoundException(ex) || ex is DirectoryNotFoundException)
			{
				ULS.SendTraceTag(7971478U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "File has been deleted before processing - [Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", new object[] { database.Name, siteId, docId, histVersion });
				return;
			}
			ULSEvent.eventWSS_ScanFailureOnFile.Send(jobname, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", new object[] { database.Name, siteId, docId, histVersion }), ex.ToString());
		}

		// Token: 0x06007416 RID: 29718 RVA: 0x003574C8 File Offset: 0x003556C8
		internal static void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex, string jobname)
		{
			if (SPAntivirusScanningChangeJob.IsFileNotFoundException(ex))
			{
				return;
			}
			ULSEvent.eventWSS_ScanFailureOnFile.Send(jobname, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}]", new object[] { database.Name, siteId, docId, level }), ex.ToString());
		}

		// Token: 0x06007417 RID: 29719 RVA: 0x00357530 File Offset: 0x00355730
		internal static bool IsFileNotFoundException(Exception ex)
		{
			if (ex is FileNotFoundException)
			{
				return true;
			}
			COMException ex2 = ex as COMException;
			if (ex2 != null && (ex2.ErrorCode == -2130247151 || (long)ex2.ErrorCode == (long)((ulong)SPWin32ErrorHelper.HresultFromWin32(2U))))
			{
				return true;
			}
			SPException ex3 = ex as SPException;
			return ex3 != null && (ex3.ErrorCode == -2130247151 || (long)ex3.ErrorCode == (long)((ulong)SPWin32ErrorHelper.HresultFromWin32(2U)));
		}

		// Token: 0x06007418 RID: 29720 RVA: 0x0035759C File Offset: 0x0035579C
		[SuppressPoundPercentUnsafeRef(new string[] { "777b5f11-a87f-4d10-b575-ac01ded2de6e" })]
		internal static void CheckForZeroes(string jobName, SPFileSlim doc, Stream stm)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableAllZeroesCheck) || stm.Length == 0L)
			{
				return;
			}
			bool flag = true;
			int num;
			do
			{
				num = stm.ReadByte();
				if (num == -1)
				{
					goto IL_0029;
				}
			}
			while (num == 0);
			flag = false;
			IL_0029:
			if (flag)
			{
				if (doc.HistVersion != 0)
				{
					ULSEvent.eventWSS_ScanAllZeroFile.Send(jobName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}][Length={4}][Extension={5}]", new object[]
					{
						doc.DatabaseName,
						doc.SiteId,
						doc.DocId,
						doc.HistVersion,
						stm.Length,
						Path.GetExtension(doc.ServerRelativeUrl).TrimStart(new char[] { '.' })
					}));
					return;
				}
				ULSEvent.eventWSS_ScanAllZeroFile.Send(jobName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}][Length={4}][Extension={5}]", new object[]
				{
					doc.DatabaseName,
					doc.SiteId,
					doc.DocId,
					doc.Level,
					stm.Length,
					Path.GetExtension(doc.ServerRelativeUrl).TrimStart(new char[] { '.' })
				}));
			}
		}

		// Token: 0x06007419 RID: 29721 RVA: 0x003576F8 File Offset: 0x003558F8
		internal static SPChangeQuery CreateChangeQuery(long fetchLimit)
		{
			return new SPChangeQuery(false, false)
			{
				Item = true,
				List = true,
				Web = true,
				Site = true,
				File = true,
				Folder = true,
				Add = true,
				Update = true,
				Rename = true,
				MoveInto = true,
				Restore = true,
				IgnoreStartTokenNotFoundError = true,
				FetchLimit = fetchLimit
			};
		}

		// Token: 0x04004326 RID: 17190
		internal const string DefaultName = "job-antivirus-scanchange";

		// Token: 0x04004327 RID: 17191
		private const int DefaultPermissibleProcessingStartDelayMinutes = 60;

		// Token: 0x04004328 RID: 17192
		internal const string AntivirusScanChangeWorkerCountOverrideName = "AntivirusScanChangeWorkerCountOverride";

		// Token: 0x04004329 RID: 17193
		internal const int MaxJobCount = 1;

		// Token: 0x0400432A RID: 17194
		internal const long KswEnumChildrenSprocLargeFileSize = 1L;

		// Token: 0x0400432B RID: 17195
		internal const long EnumLevelsSprocDeadlockFixKillSwitchFlag = 1L;

		// Token: 0x0400432C RID: 17196
		private const long KswEnumLevelsSprocLargeFileSize = 2L;

		// Token: 0x0400432D RID: 17197
		private SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob> m_dbSelector;

		// Token: 0x0400432E RID: 17198
		private static Guid KillLargeFileSizeOptimizationId = new Guid("52e25339-caa1-4bc7-974d-8adb15a79754");

		// Token: 0x0400432F RID: 17199
		internal static Guid EnumLevelsSprocDeadlockFixKillSwitchId = new Guid("28ef2ebd-1f17-4f42-85ca-bb0217868623");
	}
}
