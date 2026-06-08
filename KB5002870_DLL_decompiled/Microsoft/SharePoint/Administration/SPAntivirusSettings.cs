using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAntivirusSettings : SPAutoSerializingObject
{
	private const int nMinutesBetweenJobs = 5;

	[Persisted]
	private bool m_AllowDownload = true;

	[Persisted]
	private bool m_AllowQuarantinedFileDownload = true;

	[Persisted]
	private bool m_CleaningEnabled;

	[Persisted]
	private bool m_DownloadScanEnabled;

	[Persisted]
	private int m_NumberOfThreads = 5;

	[Persisted]
	private int m_Timeout = 300;

	[Persisted]
	private bool m_UploadScanEnabled;

	[Persisted]
	private string m_strAutomaticUpdateSchedule;

	[Persisted]
	private bool m_GuestUserDownloadScanEnabled;

	[Persisted]
	private long m_MaxScanFileSize = 26214400L;

	[Persisted]
	private long m_MaxGuestUserDownloadScanFileSize = 26214400L;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private int m_VendorUpdateCount;

	[Persisted]
	private bool m_SkipSearchCrawl;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private int m_MaxVendor;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private DateTime m_lastVendorUpdate = DateTime.MinValue;

	[Persisted]
	private bool m_forceEngineUpdate;

	[Persisted]
	private long m_LargeFileSize = 10485760L;

	private static Guid VirusScanLogUpdatesFixKillSwitchId = new Guid("9D651DDB-0A79-4478-A09D-2A932D4ECF59");

	private static Guid Kill100MBMaxScanFileSizeId = new Guid("826e49f4-9514-4950-a719-3d2a0b4b6590");

	public bool AllowDownload
	{
		get
		{
			return m_AllowDownload;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AllowDownload = value;
		}
	}

	public bool AllowQuarantinedFileDownload
	{
		get
		{
			return m_AllowQuarantinedFileDownload;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_AllowQuarantinedFileDownload = value;
		}
	}

	public bool CleaningEnabled
	{
		get
		{
			return m_CleaningEnabled;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_CleaningEnabled = value;
		}
	}

	public bool DownloadScanEnabled
	{
		get
		{
			return m_DownloadScanEnabled;
		}
		set
		{
			m_DownloadScanEnabled = value;
			ScanningChanged(m_ContainingObject.Farm);
		}
	}

	public bool GuestUserDownloadScanEnabled
	{
		get
		{
			return m_GuestUserDownloadScanEnabled;
		}
		set
		{
			m_GuestUserDownloadScanEnabled = value;
			ScanningChanged(m_ContainingObject.Farm);
		}
	}

	public long MaxScanFileSize
	{
		get
		{
			return m_MaxScanFileSize;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_MaxScanFileSize = value;
		}
	}

	public long MaxGuestUserDownloadScanFileSize
	{
		get
		{
			return m_MaxGuestUserDownloadScanFileSize;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_MaxGuestUserDownloadScanFileSize = value;
		}
	}

	public int NumberOfThreads
	{
		get
		{
			return m_NumberOfThreads;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_NumberOfThreads = value;
		}
	}

	public TimeSpan Timeout
	{
		get
		{
			return new TimeSpan(0, 0, m_Timeout);
		}
		set
		{
			if (value.TotalSeconds < 0.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_Timeout = (int)value.TotalSeconds;
		}
	}

	public bool UploadScanEnabled
	{
		get
		{
			return m_UploadScanEnabled;
		}
		set
		{
			m_UploadScanEnabled = value;
			ScanningChanged(m_ContainingObject.Farm);
		}
	}

	public int VendorUpdateCount
	{
		get
		{
			return m_VendorUpdateCount;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_VendorUpdateCount = value;
		}
	}

	public bool SkipSearchCrawl
	{
		get
		{
			return m_SkipSearchCrawl;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_SkipSearchCrawl = value;
		}
	}

	public int VendorId
	{
		get
		{
			return m_MaxVendor;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_MaxVendor = value;
		}
	}

	public string AutomaticUpdateSchedule
	{
		get
		{
			return m_strAutomaticUpdateSchedule;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (string.IsNullOrEmpty(value))
			{
				value = null;
			}
			if (m_strAutomaticUpdateSchedule != value)
			{
				SPAntivirusJobDefinition sPAntivirusJobDefinition = null;
				try
				{
					sPAntivirusJobDefinition = SPFarm.Local.TimerService.JobDefinitions.GetValue<SPAntivirusJobDefinition>("job-antivirus");
				}
				catch
				{
				}
				if (sPAntivirusJobDefinition != null)
				{
					SPSchedule schedule = ((!string.IsNullOrEmpty(value)) ? SPSchedule.FromString(value) : SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[1] { 5 })));
					sPAntivirusJobDefinition.Schedule = schedule;
					sPAntivirusJobDefinition.Update();
				}
			}
			m_strAutomaticUpdateSchedule = value;
		}
	}

	internal long LargeScanFileSize
	{
		get
		{
			return m_LargeFileSize;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_LargeFileSize = value;
		}
	}

	internal static bool TurnOnAutomaticUpdateScheduleFixEnabled => !SPKillSwitch.IsActivated(VirusScanLogUpdatesFixKillSwitchId, "4/13/2017", "SNAP_VirusScanLogUpdatesFixKillSwitch");

	internal static bool Kill100MBMaxScanFileSize => SPKillSwitch.IsActivated(Kill100MBMaxScanFileSizeId, "3/28/2017", "SNAP_Kill100MBMaxScanFileSize");

	[SuppressPoundPercentUnsafeRef(new string[] { "a1ff5589-a86b-4def-a230-952b687944bd" })]
	internal static void Scan(SPFile f, ILockBytes ilb, bool forUpload, out SPVirusCheckStatus status, out string message)
	{
		Scan(f.Web, ilb, (f.Web.CurrentUser != null) ? f.Web.CurrentUser.ID : 0, f.Web.Site.ID, (f.Web.Site.SiteSubscription != null) ? ((Guid)f.Web.Site.SiteSubscription.Id) : Guid.Empty, f.UniqueId, forUpload, f.IsIRMed, f.ServerRelativeUrl, out status, out message);
	}

	private static void Scan(SPWeb web, ILockBytes ilb, int userId, Guid siteId, Guid siteSubscriptionId, Guid docId, bool forUpload, bool isIRMed, string fileUrl, out SPVirusCheckStatus status, out string message)
	{
		uint pdwVirusCheckStatus = 0u;
		message = null;
		web.Request.ScanFile(web.Url, ilb, userId, siteId, siteSubscriptionId, docId, forUpload, isIRMed, fileUrl, out pdwVirusCheckStatus, out message);
		status = (SPVirusCheckStatus)pdwVirusCheckStatus;
	}

	internal static int HResultFromStatusForNative(SPVirusCheckStatus status)
	{
		switch (status)
		{
		case SPVirusCheckStatus.Clean:
		case SPVirusCheckStatus.Cleaned:
			return 0;
		case SPVirusCheckStatus.Infected:
			return -2147217328;
		case SPVirusCheckStatus.InfectedCleanable:
			return -2147217327;
		case SPVirusCheckStatus.CleanFailed:
			return -2147217326;
		case SPVirusCheckStatus.Deleted:
			return -2147217323;
		case SPVirusCheckStatus.Timeout:
			return -2147217324;
		default:
			return 0;
		}
	}

	internal static int HResultFromStatus(SPVirusCheckStatus status)
	{
		int num = 0;
		switch (status)
		{
		case SPVirusCheckStatus.Clean:
		case SPVirusCheckStatus.Cleaned:
			return 0;
		case SPVirusCheckStatus.Infected:
		case SPVirusCheckStatus.InfectedCleanable:
		case SPVirusCheckStatus.CleanFailed:
		case SPVirusCheckStatus.Deleted:
			return -2130209270;
		case SPVirusCheckStatus.Timeout:
			return -2130209268;
		default:
			return 0;
		}
	}

	internal void InitializeSettingsFromFarm(SPFarm farm)
	{
		SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
		if (initializationSettings.ContainsKey("AntivirusSettings_DownloadScanEnabled"))
		{
			if (!farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_MaxVendor = initializationSettings.GetValue<int>("AntivirusSettings_VendorId");
			m_SkipSearchCrawl = initializationSettings.GetValue<bool>("AntivirusSettings_SkipSearchCrawl");
			m_DownloadScanEnabled = initializationSettings.GetValue<bool>("AntivirusSettings_DownloadScanEnabled");
			m_UploadScanEnabled = initializationSettings.GetValue<bool>("AntivirusSettings_UploadScanEnabled");
			m_Timeout = initializationSettings.GetValue<int>("AntivirusSettings_Timeout_Seconds");
			m_AllowDownload = initializationSettings.GetValue<bool>("AntivirusSettings_AllowDownload");
			m_AllowQuarantinedFileDownload = initializationSettings.GetValue<bool>("AntivirusSettings_AllowQuarantinedFileDownload");
			m_forceEngineUpdate = initializationSettings.GetValue<bool>("AntivirusSettings_ForceEngineUpdate");
			m_GuestUserDownloadScanEnabled = initializationSettings.GetValue<bool>("AntivirusSettings_GuestUserDownloadScanEnabled");
			m_strAutomaticUpdateSchedule = initializationSettings.GetValue<string>("AntivirusSettings_AutomaticUpdateSchedule");
			if (!Kill100MBMaxScanFileSize)
			{
				m_MaxScanFileSize = initializationSettings.GetValue<long>("AntivirusSettings_MaxScanFileSize");
			}
			ScanningChanged(farm);
		}
	}

	private void ScanningChanged(SPFarm farm)
	{
		if (!farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPAntivirusJobDefinition sPAntivirusJobDefinition = null;
		lock (typeof(SPAntivirusSettings))
		{
			try
			{
				sPAntivirusJobDefinition = farm.TimerService.JobDefinitions.GetValue<SPAntivirusJobDefinition>("job-antivirus");
			}
			catch
			{
			}
			if (UploadScanEnabled || DownloadScanEnabled || GuestUserDownloadScanEnabled || m_forceEngineUpdate)
			{
				if (!TurnOnAutomaticUpdateScheduleFixEnabled)
				{
					if (sPAntivirusJobDefinition == null)
					{
						sPAntivirusJobDefinition = new SPAntivirusJobDefinition("job-antivirus", farm.TimerService);
						SPSchedule schedule = ((!string.IsNullOrEmpty(m_strAutomaticUpdateSchedule)) ? SPSchedule.FromString(m_strAutomaticUpdateSchedule) : SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[1] { 5 })));
						sPAntivirusJobDefinition.Schedule = schedule;
						sPAntivirusJobDefinition.Update();
					}
					return;
				}
				SPSchedule sPSchedule = ((!string.IsNullOrEmpty(m_strAutomaticUpdateSchedule)) ? SPSchedule.FromString(m_strAutomaticUpdateSchedule) : SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[1] { 5 })));
				if (sPAntivirusJobDefinition == null)
				{
					sPAntivirusJobDefinition = new SPAntivirusJobDefinition("job-antivirus", farm.TimerService);
					sPAntivirusJobDefinition.Schedule = sPSchedule;
					sPAntivirusJobDefinition.Update();
				}
				else if (sPAntivirusJobDefinition != null && !sPSchedule.Equals(sPAntivirusJobDefinition.Schedule))
				{
					sPAntivirusJobDefinition.Schedule = sPSchedule;
					sPAntivirusJobDefinition.Update();
				}
			}
			else if (sPAntivirusJobDefinition != null && !UploadScanEnabled && !DownloadScanEnabled && !GuestUserDownloadScanEnabled && !m_forceEngineUpdate)
			{
				sPAntivirusJobDefinition.Delete();
			}
		}
	}

	internal int GetVendorId()
	{
		return m_MaxVendor;
	}

	internal int SetVendorId()
	{
		if (m_lastVendorUpdate.AddMinutes(5.0) <= DateTime.Now)
		{
			m_MaxVendor++;
			m_lastVendorUpdate = DateTime.Now;
		}
		return m_MaxVendor;
	}

	internal int SetVendorId(int value)
	{
		m_MaxVendor = value;
		return m_MaxVendor;
	}

	public void IncrementVendorUpdateCount()
	{
		m_VendorUpdateCount++;
	}
}
