using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200074C RID: 1868
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAntivirusSettings : SPAutoSerializingObject
	{
		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x060048AD RID: 18605 RVA: 0x0023A660 File Offset: 0x00238860
		// (set) Token: 0x060048AE RID: 18606 RVA: 0x0023A668 File Offset: 0x00238868
		public bool AllowDownload
		{
			get
			{
				return this.m_AllowDownload;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AllowDownload = value;
			}
		}

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x060048AF RID: 18607 RVA: 0x0023A699 File Offset: 0x00238899
		// (set) Token: 0x060048B0 RID: 18608 RVA: 0x0023A6A1 File Offset: 0x002388A1
		public bool AllowQuarantinedFileDownload
		{
			get
			{
				return this.m_AllowQuarantinedFileDownload;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_AllowQuarantinedFileDownload = value;
			}
		}

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x060048B1 RID: 18609 RVA: 0x0023A6D2 File Offset: 0x002388D2
		// (set) Token: 0x060048B2 RID: 18610 RVA: 0x0023A6DA File Offset: 0x002388DA
		public bool CleaningEnabled
		{
			get
			{
				return this.m_CleaningEnabled;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_CleaningEnabled = value;
			}
		}

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x060048B3 RID: 18611 RVA: 0x0023A70B File Offset: 0x0023890B
		// (set) Token: 0x060048B4 RID: 18612 RVA: 0x0023A713 File Offset: 0x00238913
		public bool DownloadScanEnabled
		{
			get
			{
				return this.m_DownloadScanEnabled;
			}
			set
			{
				this.m_DownloadScanEnabled = value;
				this.ScanningChanged(this.m_ContainingObject.Farm);
			}
		}

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x060048B5 RID: 18613 RVA: 0x0023A72D File Offset: 0x0023892D
		// (set) Token: 0x060048B6 RID: 18614 RVA: 0x0023A735 File Offset: 0x00238935
		public bool GuestUserDownloadScanEnabled
		{
			get
			{
				return this.m_GuestUserDownloadScanEnabled;
			}
			set
			{
				this.m_GuestUserDownloadScanEnabled = value;
				this.ScanningChanged(this.m_ContainingObject.Farm);
			}
		}

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x060048B7 RID: 18615 RVA: 0x0023A74F File Offset: 0x0023894F
		// (set) Token: 0x060048B8 RID: 18616 RVA: 0x0023A758 File Offset: 0x00238958
		public long MaxScanFileSize
		{
			get
			{
				return this.m_MaxScanFileSize;
			}
			set
			{
				if (value < 1L)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_MaxScanFileSize = value;
			}
		}

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x060048B9 RID: 18617 RVA: 0x0023A7A4 File Offset: 0x002389A4
		// (set) Token: 0x060048BA RID: 18618 RVA: 0x0023A7AC File Offset: 0x002389AC
		public long MaxGuestUserDownloadScanFileSize
		{
			get
			{
				return this.m_MaxGuestUserDownloadScanFileSize;
			}
			set
			{
				if (value < 1L)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_MaxGuestUserDownloadScanFileSize = value;
			}
		}

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x060048BB RID: 18619 RVA: 0x0023A7F8 File Offset: 0x002389F8
		// (set) Token: 0x060048BC RID: 18620 RVA: 0x0023A800 File Offset: 0x00238A00
		public int NumberOfThreads
		{
			get
			{
				return this.m_NumberOfThreads;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_NumberOfThreads = value;
			}
		}

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x060048BD RID: 18621 RVA: 0x0023A840 File Offset: 0x00238A40
		// (set) Token: 0x060048BE RID: 18622 RVA: 0x0023A850 File Offset: 0x00238A50
		public TimeSpan Timeout
		{
			get
			{
				return new TimeSpan(0, 0, this.m_Timeout);
			}
			set
			{
				if (value.TotalSeconds < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_Timeout = (int)value.TotalSeconds;
			}
		}

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x060048BF RID: 18623 RVA: 0x0023A8B0 File Offset: 0x00238AB0
		// (set) Token: 0x060048C0 RID: 18624 RVA: 0x0023A8B8 File Offset: 0x00238AB8
		public bool UploadScanEnabled
		{
			get
			{
				return this.m_UploadScanEnabled;
			}
			set
			{
				this.m_UploadScanEnabled = value;
				this.ScanningChanged(this.m_ContainingObject.Farm);
			}
		}

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x060048C1 RID: 18625 RVA: 0x0023A8D2 File Offset: 0x00238AD2
		// (set) Token: 0x060048C2 RID: 18626 RVA: 0x0023A8DA File Offset: 0x00238ADA
		public int VendorUpdateCount
		{
			get
			{
				return this.m_VendorUpdateCount;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_VendorUpdateCount = value;
			}
		}

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x060048C3 RID: 18627 RVA: 0x0023A90B File Offset: 0x00238B0B
		// (set) Token: 0x060048C4 RID: 18628 RVA: 0x0023A913 File Offset: 0x00238B13
		public bool SkipSearchCrawl
		{
			get
			{
				return this.m_SkipSearchCrawl;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_SkipSearchCrawl = value;
			}
		}

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x060048C5 RID: 18629 RVA: 0x0023A944 File Offset: 0x00238B44
		// (set) Token: 0x060048C6 RID: 18630 RVA: 0x0023A94C File Offset: 0x00238B4C
		public int VendorId
		{
			get
			{
				return this.m_MaxVendor;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_MaxVendor = value;
			}
		}

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x060048C7 RID: 18631 RVA: 0x0023A97D File Offset: 0x00238B7D
		// (set) Token: 0x060048C8 RID: 18632 RVA: 0x0023A988 File Offset: 0x00238B88
		public string AutomaticUpdateSchedule
		{
			get
			{
				return this.m_strAutomaticUpdateSchedule;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (string.IsNullOrEmpty(value))
				{
					value = null;
				}
				if (this.m_strAutomaticUpdateSchedule != value)
				{
					SPAntivirusJobDefinition spantivirusJobDefinition = null;
					try
					{
						spantivirusJobDefinition = SPFarm.Local.TimerService.JobDefinitions.GetValue<SPAntivirusJobDefinition>("job-antivirus");
					}
					catch
					{
					}
					if (spantivirusJobDefinition != null)
					{
						SPSchedule spschedule;
						if (string.IsNullOrEmpty(value))
						{
							spschedule = SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[] { 5 }));
						}
						else
						{
							spschedule = SPSchedule.FromString(value);
						}
						spantivirusJobDefinition.Schedule = spschedule;
						spantivirusJobDefinition.Update();
					}
				}
				this.m_strAutomaticUpdateSchedule = value;
			}
		}

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x060048C9 RID: 18633 RVA: 0x0023AA5C File Offset: 0x00238C5C
		// (set) Token: 0x060048CA RID: 18634 RVA: 0x0023AA64 File Offset: 0x00238C64
		internal long LargeScanFileSize
		{
			get
			{
				return this.m_LargeFileSize;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_LargeFileSize = value;
			}
		}

		// Token: 0x060048CB RID: 18635 RVA: 0x0023AA98 File Offset: 0x00238C98
		[SuppressPoundPercentUnsafeRef(new string[] { "a1ff5589-a86b-4def-a230-952b687944bd" })]
		internal static void Scan(SPFile f, ILockBytes ilb, bool forUpload, out SPVirusCheckStatus status, out string message)
		{
			SPAntivirusSettings.Scan(f.Web, ilb, (f.Web.CurrentUser == null) ? 0 : f.Web.CurrentUser.ID, f.Web.Site.ID, (f.Web.Site.SiteSubscription != null) ? f.Web.Site.SiteSubscription.Id : Guid.Empty, f.UniqueId, forUpload, f.IsIRMed, f.ServerRelativeUrl, out status, out message);
		}

		// Token: 0x060048CC RID: 18636 RVA: 0x0023AB2C File Offset: 0x00238D2C
		private static void Scan(SPWeb web, ILockBytes ilb, int userId, Guid siteId, Guid siteSubscriptionId, Guid docId, bool forUpload, bool isIRMed, string fileUrl, out SPVirusCheckStatus status, out string message)
		{
			uint num = 0U;
			message = null;
			web.Request.ScanFile(web.Url, ilb, userId, siteId, siteSubscriptionId, docId, forUpload, isIRMed, fileUrl, out num, out message);
			status = (SPVirusCheckStatus)num;
		}

		// Token: 0x060048CD RID: 18637 RVA: 0x0023AB68 File Offset: 0x00238D68
		internal static int HResultFromStatusForNative(SPVirusCheckStatus status)
		{
			int num;
			switch (status)
			{
			case SPVirusCheckStatus.Clean:
			case SPVirusCheckStatus.Cleaned:
				num = 0;
				break;
			case SPVirusCheckStatus.Infected:
				num = -2147217328;
				break;
			case SPVirusCheckStatus.InfectedCleanable:
				num = -2147217327;
				break;
			case SPVirusCheckStatus.CleanFailed:
				num = -2147217326;
				break;
			case SPVirusCheckStatus.Deleted:
				num = -2147217323;
				break;
			case SPVirusCheckStatus.Timeout:
				num = -2147217324;
				break;
			default:
				num = 0;
				break;
			}
			return num;
		}

		// Token: 0x060048CE RID: 18638 RVA: 0x0023ABCC File Offset: 0x00238DCC
		internal static int HResultFromStatus(SPVirusCheckStatus status)
		{
			int num;
			switch (status)
			{
			case SPVirusCheckStatus.Clean:
			case SPVirusCheckStatus.Cleaned:
				num = 0;
				break;
			case SPVirusCheckStatus.Infected:
			case SPVirusCheckStatus.InfectedCleanable:
			case SPVirusCheckStatus.CleanFailed:
			case SPVirusCheckStatus.Deleted:
				num = -2130209270;
				break;
			case SPVirusCheckStatus.Timeout:
				num = -2130209268;
				break;
			default:
				num = 0;
				break;
			}
			return num;
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x0023AC18 File Offset: 0x00238E18
		internal void InitializeSettingsFromFarm(SPFarm farm)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.ContainsKey("AntivirusSettings_DownloadScanEnabled"))
			{
				if (!farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_MaxVendor = initializationSettings.GetValue<int>("AntivirusSettings_VendorId");
				this.m_SkipSearchCrawl = initializationSettings.GetValue<bool>("AntivirusSettings_SkipSearchCrawl");
				this.m_DownloadScanEnabled = initializationSettings.GetValue<bool>("AntivirusSettings_DownloadScanEnabled");
				this.m_UploadScanEnabled = initializationSettings.GetValue<bool>("AntivirusSettings_UploadScanEnabled");
				this.m_Timeout = initializationSettings.GetValue<int>("AntivirusSettings_Timeout_Seconds");
				this.m_AllowDownload = initializationSettings.GetValue<bool>("AntivirusSettings_AllowDownload");
				this.m_AllowQuarantinedFileDownload = initializationSettings.GetValue<bool>("AntivirusSettings_AllowQuarantinedFileDownload");
				this.m_forceEngineUpdate = initializationSettings.GetValue<bool>("AntivirusSettings_ForceEngineUpdate");
				this.m_GuestUserDownloadScanEnabled = initializationSettings.GetValue<bool>("AntivirusSettings_GuestUserDownloadScanEnabled");
				this.m_strAutomaticUpdateSchedule = initializationSettings.GetValue<string>("AntivirusSettings_AutomaticUpdateSchedule");
				if (!SPAntivirusSettings.Kill100MBMaxScanFileSize)
				{
					this.m_MaxScanFileSize = initializationSettings.GetValue<long>("AntivirusSettings_MaxScanFileSize");
				}
				this.ScanningChanged(farm);
			}
		}

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x060048D1 RID: 18641 RVA: 0x0023AD86 File Offset: 0x00238F86
		internal static bool TurnOnAutomaticUpdateScheduleFixEnabled
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPAntivirusSettings.VirusScanLogUpdatesFixKillSwitchId, "4/13/2017", "SNAP_VirusScanLogUpdatesFixKillSwitch");
			}
		}

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x060048D2 RID: 18642 RVA: 0x0023AD9F File Offset: 0x00238F9F
		internal static bool Kill100MBMaxScanFileSize
		{
			get
			{
				return SPKillSwitch.IsActivated(SPAntivirusSettings.Kill100MBMaxScanFileSizeId, "3/28/2017", "SNAP_Kill100MBMaxScanFileSize");
			}
		}

		// Token: 0x060048D3 RID: 18643 RVA: 0x0023ADB8 File Offset: 0x00238FB8
		private void ScanningChanged(SPFarm farm)
		{
			if (!farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPAntivirusJobDefinition spantivirusJobDefinition = null;
			lock (typeof(SPAntivirusSettings))
			{
				try
				{
					spantivirusJobDefinition = farm.TimerService.JobDefinitions.GetValue<SPAntivirusJobDefinition>("job-antivirus");
				}
				catch
				{
				}
				if (this.UploadScanEnabled || this.DownloadScanEnabled || this.GuestUserDownloadScanEnabled || this.m_forceEngineUpdate)
				{
					if (!SPAntivirusSettings.TurnOnAutomaticUpdateScheduleFixEnabled)
					{
						if (spantivirusJobDefinition == null)
						{
							spantivirusJobDefinition = new SPAntivirusJobDefinition("job-antivirus", farm.TimerService);
							SPSchedule spschedule;
							if (string.IsNullOrEmpty(this.m_strAutomaticUpdateSchedule))
							{
								spschedule = SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[] { 5 }));
							}
							else
							{
								spschedule = SPSchedule.FromString(this.m_strAutomaticUpdateSchedule);
							}
							spantivirusJobDefinition.Schedule = spschedule;
							spantivirusJobDefinition.Update();
						}
					}
					else
					{
						SPSchedule spschedule2;
						if (string.IsNullOrEmpty(this.m_strAutomaticUpdateSchedule))
						{
							spschedule2 = SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[] { 5 }));
						}
						else
						{
							spschedule2 = SPSchedule.FromString(this.m_strAutomaticUpdateSchedule);
						}
						if (spantivirusJobDefinition == null)
						{
							spantivirusJobDefinition = new SPAntivirusJobDefinition("job-antivirus", farm.TimerService);
							spantivirusJobDefinition.Schedule = spschedule2;
							spantivirusJobDefinition.Update();
						}
						else if (spantivirusJobDefinition != null && !spschedule2.Equals(spantivirusJobDefinition.Schedule))
						{
							spantivirusJobDefinition.Schedule = spschedule2;
							spantivirusJobDefinition.Update();
						}
					}
				}
				else if (spantivirusJobDefinition != null && !this.UploadScanEnabled && !this.DownloadScanEnabled && !this.GuestUserDownloadScanEnabled && !this.m_forceEngineUpdate)
				{
					spantivirusJobDefinition.Delete();
				}
			}
		}

		// Token: 0x060048D4 RID: 18644 RVA: 0x0023AFB8 File Offset: 0x002391B8
		internal int GetVendorId()
		{
			return this.m_MaxVendor;
		}

		// Token: 0x060048D5 RID: 18645 RVA: 0x0023AFC0 File Offset: 0x002391C0
		internal int SetVendorId()
		{
			if (this.m_lastVendorUpdate.AddMinutes(5.0) <= DateTime.Now)
			{
				this.m_MaxVendor++;
				this.m_lastVendorUpdate = DateTime.Now;
			}
			return this.m_MaxVendor;
		}

		// Token: 0x060048D6 RID: 18646 RVA: 0x0023B00C File Offset: 0x0023920C
		internal int SetVendorId(int value)
		{
			this.m_MaxVendor = value;
			return this.m_MaxVendor;
		}

		// Token: 0x060048D7 RID: 18647 RVA: 0x0023B01B File Offset: 0x0023921B
		public void IncrementVendorUpdateCount()
		{
			this.m_VendorUpdateCount++;
		}

		// Token: 0x04002D84 RID: 11652
		private const int nMinutesBetweenJobs = 5;

		// Token: 0x04002D85 RID: 11653
		[Persisted]
		private bool m_AllowDownload = true;

		// Token: 0x04002D86 RID: 11654
		[Persisted]
		private bool m_AllowQuarantinedFileDownload = true;

		// Token: 0x04002D87 RID: 11655
		[Persisted]
		private bool m_CleaningEnabled;

		// Token: 0x04002D88 RID: 11656
		[Persisted]
		private bool m_DownloadScanEnabled;

		// Token: 0x04002D89 RID: 11657
		[Persisted]
		private int m_NumberOfThreads = 5;

		// Token: 0x04002D8A RID: 11658
		[Persisted]
		private int m_Timeout = 300;

		// Token: 0x04002D8B RID: 11659
		[Persisted]
		private bool m_UploadScanEnabled;

		// Token: 0x04002D8C RID: 11660
		[Persisted]
		private string m_strAutomaticUpdateSchedule;

		// Token: 0x04002D8D RID: 11661
		[Persisted]
		private bool m_GuestUserDownloadScanEnabled;

		// Token: 0x04002D8E RID: 11662
		[Persisted]
		private long m_MaxScanFileSize = 26214400L;

		// Token: 0x04002D8F RID: 11663
		[Persisted]
		private long m_MaxGuestUserDownloadScanFileSize = 26214400L;

		// Token: 0x04002D90 RID: 11664
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private int m_VendorUpdateCount;

		// Token: 0x04002D91 RID: 11665
		[Persisted]
		private bool m_SkipSearchCrawl;

		// Token: 0x04002D92 RID: 11666
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private int m_MaxVendor;

		// Token: 0x04002D93 RID: 11667
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private DateTime m_lastVendorUpdate = DateTime.MinValue;

		// Token: 0x04002D94 RID: 11668
		[Persisted]
		private bool m_forceEngineUpdate;

		// Token: 0x04002D95 RID: 11669
		[Persisted]
		private long m_LargeFileSize = 10485760L;

		// Token: 0x04002D96 RID: 11670
		private static Guid VirusScanLogUpdatesFixKillSwitchId = new Guid("9D651DDB-0A79-4478-A09D-2A932D4ECF59");

		// Token: 0x04002D97 RID: 11671
		private static Guid Kill100MBMaxScanFileSizeId = new Guid("826e49f4-9514-4950-a719-3d2a0b4b6590");
	}
}
