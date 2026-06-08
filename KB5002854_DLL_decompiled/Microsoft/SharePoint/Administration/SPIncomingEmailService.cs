using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DirectorySoap;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("1F503A44-EA73-498E-B002-F6037E004D84")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPIncomingEmailService : SPService
{
	private static readonly Guid s_notSupportAutomaticModeKillSwitch = new Guid("022bd3d4-2de8-4f6c-819e-2bfc5dfe4537");

	private bool? m_DesiredTimerState;

	[Persisted]
	private string m_DropFolder;

	[Persisted]
	private int m_MaxServerRelativeFileUrlLength = 255;

	[Persisted]
	private int m_RetryDeliveryInterval = 24;

	[Persisted]
	private int m_SmtpInstanceId;

	[Persisted]
	private bool m_UseAutomaticSettings = true;

	[Persisted]
	private string m_ServerDisplayAddress;

	[Persisted]
	private string m_AliasPrefix;

	[Persisted]
	private string m_ServerAddress;

	[Persisted]
	private bool m_UseDirectoryManagementService;

	[Persisted]
	private bool m_RemoteDirectoryManagementService;

	[Persisted]
	private string m_DirectoryManagementServiceUrl;

	[Persisted]
	private int m_DirectoryManagementServiceVersion = 1;

	[Persisted]
	private bool m_DistributionGroupsEnabled = true;

	[Persisted]
	private bool m_DLsRequireAuthenticatedSenders = true;

	[Persisted]
	private string[] m_IPRestrictionList;

	private long m_PendingDLCacheVersion;

	private SPVolatileCache<PendingDLRecord, bool> m_PendingDLCache = new SPVolatileCache<PendingDLRecord, bool>();

	public override string TypeName => SPResource.GetString("IncomingEmailServiceInstanceTypeName");

	public override string Description => SPResource.GetString("IncomingEmailServiceDescription");

	public override bool Required => false;

	public string DropFolder
	{
		get
		{
			return m_DropFolder;
		}
		set
		{
			if (!SPServer.IsValidAbsolutePath(value))
			{
				throw new ArgumentException(SPResource.GetString("IncomingEmailDropFolderInvalid"));
			}
			m_DropFolder = value;
		}
	}

	public int MaxServerRelativeFileUrlLength
	{
		get
		{
			return m_MaxServerRelativeFileUrlLength;
		}
		set
		{
			int mAX_FULL_URL_LENGTH = SPGlobal.MAX_FULL_URL_LENGTH;
			if (value < 1 || value > mAX_FULL_URL_LENGTH)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				throw new ArgumentOutOfRangeException(SPResource.GetString("NumberFieldRangeError", 1.ToString(invariantCulture), mAX_FULL_URL_LENGTH.ToString(invariantCulture)));
			}
			m_MaxServerRelativeFileUrlLength = value;
		}
	}

	public int RetryDeliveryInterval
	{
		get
		{
			return m_RetryDeliveryInterval;
		}
		set
		{
			m_RetryDeliveryInterval = value;
		}
	}

	public int SmtpInstanceId
	{
		get
		{
			return m_SmtpInstanceId;
		}
		set
		{
			if (UseAutomaticSettings)
			{
				throw new InvalidOperationException(SPResource.GetString("TurnOffAutomaticSmtp"));
			}
			m_SmtpInstanceId = value;
		}
	}

	public bool UseAutomaticSettings
	{
		get
		{
			if (!SPKillSwitch.IsActivated(s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
			{
				m_UseAutomaticSettings = false;
			}
			return m_UseAutomaticSettings;
		}
		set
		{
			m_UseAutomaticSettings = value;
		}
	}

	public string ServerDisplayAddress
	{
		get
		{
			return m_ServerDisplayAddress;
		}
		set
		{
			m_ServerDisplayAddress = value;
		}
	}

	public string AliasPrefix
	{
		get
		{
			return m_AliasPrefix;
		}
		set
		{
			SPEmailMap.ValidateEmailAliasCore(value);
			m_AliasPrefix = value;
		}
	}

	public string ServerAddress
	{
		get
		{
			return m_ServerAddress;
		}
		set
		{
			m_ServerAddress = value;
		}
	}

	public bool UseDirectoryManagementService
	{
		get
		{
			return m_UseDirectoryManagementService;
		}
		set
		{
			m_UseDirectoryManagementService = value;
		}
	}

	public bool RemoteDirectoryManagementService
	{
		get
		{
			return m_RemoteDirectoryManagementService;
		}
		set
		{
			m_RemoteDirectoryManagementService = value;
		}
	}

	public string DirectoryManagementServiceUrl
	{
		get
		{
			if (UseDirectoryManagementService && !RemoteDirectoryManagementService && SPAdministrationWebApplication.Local != null)
			{
				SPUrlZone zone = SPUrlZone.Default;
				if (SPContext.Current != null && SPContext.Current.Site != null)
				{
					zone = SPContext.Current.Site.Zone;
				}
				string text = SPAdministrationWebApplication.Local.GetResponseUri(zone).ToString();
				return text + "_vti_bin/SharePointEmailWS.asmx";
			}
			return m_DirectoryManagementServiceUrl;
		}
		set
		{
			m_DirectoryManagementServiceUrl = value;
		}
	}

	public int DirectoryManagementServiceVersion
	{
		get
		{
			if (m_DirectoryManagementServiceVersion < 1)
			{
				m_DirectoryManagementServiceVersion = 1;
			}
			return m_DirectoryManagementServiceVersion;
		}
		set
		{
			if (value != 1 && value != 2)
			{
				throw new ArgumentException(SPResource.GetString("DirectoryManagementServiceVersionInvalid"));
			}
			m_DirectoryManagementServiceVersion = value;
			if (!DmsVersionSupportsGroups(value))
			{
				DistributionGroupsEnabled = false;
			}
		}
	}

	internal SPDirectoryManagementProxy DirectoryManagementService => new SPDirectoryManagementProxy(DirectoryManagementServiceUrl, DirectoryManagementServiceVersion);

	public bool DistributionGroupsEnabled
	{
		get
		{
			return m_DistributionGroupsEnabled;
		}
		set
		{
			m_DistributionGroupsEnabled = value;
		}
	}

	public bool Enabled
	{
		get
		{
			if (m_DesiredTimerState.HasValue)
			{
				return m_DesiredTimerState.Value;
			}
			return CurrentTimerState;
		}
		set
		{
			m_DesiredTimerState = value;
		}
	}

	private bool CurrentTimerState
	{
		get
		{
			SPIncomingEmailJobDefinition value = base.JobDefinitions.GetValue<SPIncomingEmailJobDefinition>("job-email-delivery");
			return value != null;
		}
	}

	public bool DLsRequireAuthenticatedSenders
	{
		get
		{
			return m_DLsRequireAuthenticatedSenders;
		}
		set
		{
			m_DLsRequireAuthenticatedSenders = value;
		}
	}

	internal long PendingDLCacheVersion
	{
		get
		{
			return m_PendingDLCacheVersion;
		}
		set
		{
			m_PendingDLCacheVersion = value;
		}
	}

	internal SPVolatileCache<PendingDLRecord, bool> PendingDLCache => m_PendingDLCache;

	internal void FlushPendingDLCache()
	{
		m_PendingDLCache.Clear();
		m_PendingDLCacheVersion = 0L;
	}

	public SPIncomingEmailService()
	{
	}

	public SPIncomingEmailService(string name, SPFarm farm)
		: base(name, farm)
	{
		AutoProvision = true;
	}

	public string[] GetIPRestrictionList()
	{
		return m_IPRestrictionList;
	}

	public void ChangeIPRestrictionList(string[] value)
	{
		m_IPRestrictionList = value;
	}

	public override void Update()
	{
		if (!DmsVersionSupportsGroups(m_DirectoryManagementServiceVersion))
		{
			m_DistributionGroupsEnabled = false;
		}
		base.Update();
		SQM.SetDpBool(SQMDP.DATAID_EMAILDMS, m_UseDirectoryManagementService);
		SQM.SetDpBool(SQMDP.DATAID_EMAILANONYMOUS, m_DLsRequireAuthenticatedSenders);
		if (m_DesiredTimerState.HasValue)
		{
			UpdateTimerState();
		}
	}

	public void ScheduleAutomaticSettingsUpdate()
	{
		string name = "Pull SMTP drop folder settings";
		SPSmtpSettingsPullJobDefinition value = base.JobDefinitions.GetValue<SPSmtpSettingsPullJobDefinition>(name);
		if (value == null)
		{
			value = new SPSmtpSettingsPullJobDefinition(name, this);
			value.Schedule = new SPOneTimeSchedule(DateTime.Now);
			value.Update();
		}
	}

	private static bool DmsVersionSupportsGroups(int version)
	{
		return version < 2;
	}

	private void UpdateTimerState()
	{
		if (m_DesiredTimerState.HasValue && m_DesiredTimerState != CurrentTimerState)
		{
			if (m_DesiredTimerState == true)
			{
				SPIncomingEmailJobDefinition sPIncomingEmailJobDefinition = new SPIncomingEmailJobDefinition("job-email-delivery", this);
				SPSchedule schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
				sPIncomingEmailJobDefinition.Schedule = schedule;
				sPIncomingEmailJobDefinition.Update(ensure: true);
				SPPendingDistributionGroupJobDefinition sPPendingDistributionGroupJobDefinition = new SPPendingDistributionGroupJobDefinition("job-pending-distribution-lists", this);
				sPPendingDistributionGroupJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
				sPPendingDistributionGroupJobDefinition.Update(ensure: true);
			}
			else if (m_DesiredTimerState == false)
			{
				SPIncomingEmailJobDefinition value = base.JobDefinitions.GetValue<SPIncomingEmailJobDefinition>("job-email-delivery");
				if (value != null)
				{
					value.Delete();
				}
				SPPendingDistributionGroupJobDefinition value2 = base.JobDefinitions.GetValue<SPPendingDistributionGroupJobDefinition>("job-pending-distribution-lists");
				if (value2 != null)
				{
					value2.Delete();
				}
			}
			SQM.SetDpBool(SQMDP.DATAID_EMAILINCOMINGENABLED, m_DesiredTimerState.Value);
		}
		m_DesiredTimerState = null;
	}
}
