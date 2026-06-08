using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DirectorySoap;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000916 RID: 2326
	[Guid("1F503A44-EA73-498E-B002-F6037E004D84")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPIncomingEmailService : SPService
	{
		// Token: 0x17001B28 RID: 6952
		// (get) Token: 0x06006090 RID: 24720 RVA: 0x002DC86B File Offset: 0x002DAA6B
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("IncomingEmailServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x17001B29 RID: 6953
		// (get) Token: 0x06006091 RID: 24721 RVA: 0x002DC87D File Offset: 0x002DAA7D
		public override string Description
		{
			get
			{
				return SPResource.GetString("IncomingEmailServiceDescription", new object[0]);
			}
		}

		// Token: 0x17001B2A RID: 6954
		// (get) Token: 0x06006092 RID: 24722 RVA: 0x002DC88F File Offset: 0x002DAA8F
		public override bool Required
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001B2B RID: 6955
		// (get) Token: 0x06006093 RID: 24723 RVA: 0x002DC892 File Offset: 0x002DAA92
		// (set) Token: 0x06006094 RID: 24724 RVA: 0x002DC89A File Offset: 0x002DAA9A
		public string DropFolder
		{
			get
			{
				return this.m_DropFolder;
			}
			set
			{
				if (!SPServer.IsValidAbsolutePath(value))
				{
					throw new ArgumentException(SPResource.GetString("IncomingEmailDropFolderInvalid", new object[0]));
				}
				this.m_DropFolder = value;
			}
		}

		// Token: 0x17001B2C RID: 6956
		// (get) Token: 0x06006095 RID: 24725 RVA: 0x002DC8C1 File Offset: 0x002DAAC1
		// (set) Token: 0x06006096 RID: 24726 RVA: 0x002DC8CC File Offset: 0x002DAACC
		public int MaxServerRelativeFileUrlLength
		{
			get
			{
				return this.m_MaxServerRelativeFileUrlLength;
			}
			set
			{
				int max_FULL_URL_LENGTH = SPGlobal.MAX_FULL_URL_LENGTH;
				if (value < 1 || value > max_FULL_URL_LENGTH)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					throw new ArgumentOutOfRangeException(SPResource.GetString("NumberFieldRangeError", new object[]
					{
						1.ToString(invariantCulture),
						max_FULL_URL_LENGTH.ToString(invariantCulture)
					}));
				}
				this.m_MaxServerRelativeFileUrlLength = value;
			}
		}

		// Token: 0x17001B2D RID: 6957
		// (get) Token: 0x06006097 RID: 24727 RVA: 0x002DC924 File Offset: 0x002DAB24
		// (set) Token: 0x06006098 RID: 24728 RVA: 0x002DC92C File Offset: 0x002DAB2C
		public int RetryDeliveryInterval
		{
			get
			{
				return this.m_RetryDeliveryInterval;
			}
			set
			{
				this.m_RetryDeliveryInterval = value;
			}
		}

		// Token: 0x17001B2E RID: 6958
		// (get) Token: 0x06006099 RID: 24729 RVA: 0x002DC935 File Offset: 0x002DAB35
		// (set) Token: 0x0600609A RID: 24730 RVA: 0x002DC93D File Offset: 0x002DAB3D
		public int SmtpInstanceId
		{
			get
			{
				return this.m_SmtpInstanceId;
			}
			set
			{
				if (this.UseAutomaticSettings)
				{
					throw new InvalidOperationException(SPResource.GetString("TurnOffAutomaticSmtp", new object[0]));
				}
				this.m_SmtpInstanceId = value;
			}
		}

		// Token: 0x17001B2F RID: 6959
		// (get) Token: 0x0600609B RID: 24731 RVA: 0x002DC964 File Offset: 0x002DAB64
		// (set) Token: 0x0600609C RID: 24732 RVA: 0x002DC989 File Offset: 0x002DAB89
		public bool UseAutomaticSettings
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPIncomingEmailService.s_notSupportAutomaticModeKillSwitch, "7/12/2018", "notSupportAutomaticMode"))
				{
					this.m_UseAutomaticSettings = false;
				}
				return this.m_UseAutomaticSettings;
			}
			set
			{
				this.m_UseAutomaticSettings = value;
			}
		}

		// Token: 0x17001B30 RID: 6960
		// (get) Token: 0x0600609D RID: 24733 RVA: 0x002DC992 File Offset: 0x002DAB92
		// (set) Token: 0x0600609E RID: 24734 RVA: 0x002DC99A File Offset: 0x002DAB9A
		public string ServerDisplayAddress
		{
			get
			{
				return this.m_ServerDisplayAddress;
			}
			set
			{
				this.m_ServerDisplayAddress = value;
			}
		}

		// Token: 0x17001B31 RID: 6961
		// (get) Token: 0x0600609F RID: 24735 RVA: 0x002DC9A3 File Offset: 0x002DABA3
		// (set) Token: 0x060060A0 RID: 24736 RVA: 0x002DC9AB File Offset: 0x002DABAB
		public string AliasPrefix
		{
			get
			{
				return this.m_AliasPrefix;
			}
			set
			{
				SPEmailMap.ValidateEmailAliasCore(value);
				this.m_AliasPrefix = value;
			}
		}

		// Token: 0x17001B32 RID: 6962
		// (get) Token: 0x060060A1 RID: 24737 RVA: 0x002DC9BA File Offset: 0x002DABBA
		// (set) Token: 0x060060A2 RID: 24738 RVA: 0x002DC9C2 File Offset: 0x002DABC2
		public string ServerAddress
		{
			get
			{
				return this.m_ServerAddress;
			}
			set
			{
				this.m_ServerAddress = value;
			}
		}

		// Token: 0x17001B33 RID: 6963
		// (get) Token: 0x060060A3 RID: 24739 RVA: 0x002DC9CB File Offset: 0x002DABCB
		// (set) Token: 0x060060A4 RID: 24740 RVA: 0x002DC9D3 File Offset: 0x002DABD3
		public bool UseDirectoryManagementService
		{
			get
			{
				return this.m_UseDirectoryManagementService;
			}
			set
			{
				this.m_UseDirectoryManagementService = value;
			}
		}

		// Token: 0x17001B34 RID: 6964
		// (get) Token: 0x060060A5 RID: 24741 RVA: 0x002DC9DC File Offset: 0x002DABDC
		// (set) Token: 0x060060A6 RID: 24742 RVA: 0x002DC9E4 File Offset: 0x002DABE4
		public bool RemoteDirectoryManagementService
		{
			get
			{
				return this.m_RemoteDirectoryManagementService;
			}
			set
			{
				this.m_RemoteDirectoryManagementService = value;
			}
		}

		// Token: 0x17001B35 RID: 6965
		// (get) Token: 0x060060A7 RID: 24743 RVA: 0x002DC9F0 File Offset: 0x002DABF0
		// (set) Token: 0x060060A8 RID: 24744 RVA: 0x002DCA62 File Offset: 0x002DAC62
		public string DirectoryManagementServiceUrl
		{
			get
			{
				if (this.UseDirectoryManagementService && !this.RemoteDirectoryManagementService && SPAdministrationWebApplication.Local != null)
				{
					SPUrlZone spurlZone = SPUrlZone.Default;
					if (SPContext.Current != null && SPContext.Current.Site != null)
					{
						spurlZone = SPContext.Current.Site.Zone;
					}
					string text = SPAdministrationWebApplication.Local.GetResponseUri(spurlZone).ToString();
					return text + "_vti_bin/SharePointEmailWS.asmx";
				}
				return this.m_DirectoryManagementServiceUrl;
			}
			set
			{
				this.m_DirectoryManagementServiceUrl = value;
			}
		}

		// Token: 0x17001B36 RID: 6966
		// (get) Token: 0x060060A9 RID: 24745 RVA: 0x002DCA6B File Offset: 0x002DAC6B
		// (set) Token: 0x060060AA RID: 24746 RVA: 0x002DCA83 File Offset: 0x002DAC83
		public int DirectoryManagementServiceVersion
		{
			get
			{
				if (this.m_DirectoryManagementServiceVersion < 1)
				{
					this.m_DirectoryManagementServiceVersion = 1;
				}
				return this.m_DirectoryManagementServiceVersion;
			}
			set
			{
				if (value != 1 && value != 2)
				{
					throw new ArgumentException(SPResource.GetString("DirectoryManagementServiceVersionInvalid", new object[0]));
				}
				this.m_DirectoryManagementServiceVersion = value;
				if (!SPIncomingEmailService.DmsVersionSupportsGroups(value))
				{
					this.DistributionGroupsEnabled = false;
				}
			}
		}

		// Token: 0x17001B37 RID: 6967
		// (get) Token: 0x060060AB RID: 24747 RVA: 0x002DCAB9 File Offset: 0x002DACB9
		internal SPDirectoryManagementProxy DirectoryManagementService
		{
			get
			{
				return new SPDirectoryManagementProxy(this.DirectoryManagementServiceUrl, this.DirectoryManagementServiceVersion);
			}
		}

		// Token: 0x17001B38 RID: 6968
		// (get) Token: 0x060060AC RID: 24748 RVA: 0x002DCACC File Offset: 0x002DACCC
		// (set) Token: 0x060060AD RID: 24749 RVA: 0x002DCAD4 File Offset: 0x002DACD4
		public bool DistributionGroupsEnabled
		{
			get
			{
				return this.m_DistributionGroupsEnabled;
			}
			set
			{
				this.m_DistributionGroupsEnabled = value;
			}
		}

		// Token: 0x17001B39 RID: 6969
		// (get) Token: 0x060060AE RID: 24750 RVA: 0x002DCADD File Offset: 0x002DACDD
		// (set) Token: 0x060060AF RID: 24751 RVA: 0x002DCAFE File Offset: 0x002DACFE
		public bool Enabled
		{
			get
			{
				if (this.m_DesiredTimerState != null)
				{
					return this.m_DesiredTimerState.Value;
				}
				return this.CurrentTimerState;
			}
			set
			{
				this.m_DesiredTimerState = new bool?(value);
			}
		}

		// Token: 0x17001B3A RID: 6970
		// (get) Token: 0x060060B0 RID: 24752 RVA: 0x002DCB0C File Offset: 0x002DAD0C
		private bool CurrentTimerState
		{
			get
			{
				SPIncomingEmailJobDefinition value = base.JobDefinitions.GetValue<SPIncomingEmailJobDefinition>("job-email-delivery");
				return value != null;
			}
		}

		// Token: 0x17001B3B RID: 6971
		// (get) Token: 0x060060B1 RID: 24753 RVA: 0x002DCB31 File Offset: 0x002DAD31
		// (set) Token: 0x060060B2 RID: 24754 RVA: 0x002DCB39 File Offset: 0x002DAD39
		public bool DLsRequireAuthenticatedSenders
		{
			get
			{
				return this.m_DLsRequireAuthenticatedSenders;
			}
			set
			{
				this.m_DLsRequireAuthenticatedSenders = value;
			}
		}

		// Token: 0x17001B3C RID: 6972
		// (get) Token: 0x060060B3 RID: 24755 RVA: 0x002DCB42 File Offset: 0x002DAD42
		// (set) Token: 0x060060B4 RID: 24756 RVA: 0x002DCB4A File Offset: 0x002DAD4A
		internal long PendingDLCacheVersion
		{
			get
			{
				return this.m_PendingDLCacheVersion;
			}
			set
			{
				this.m_PendingDLCacheVersion = value;
			}
		}

		// Token: 0x17001B3D RID: 6973
		// (get) Token: 0x060060B5 RID: 24757 RVA: 0x002DCB53 File Offset: 0x002DAD53
		internal SPVolatileCache<PendingDLRecord, bool> PendingDLCache
		{
			get
			{
				return this.m_PendingDLCache;
			}
		}

		// Token: 0x060060B6 RID: 24758 RVA: 0x002DCB5B File Offset: 0x002DAD5B
		internal void FlushPendingDLCache()
		{
			this.m_PendingDLCache.Clear();
			this.m_PendingDLCacheVersion = 0L;
		}

		// Token: 0x060060B7 RID: 24759 RVA: 0x002DCB70 File Offset: 0x002DAD70
		public SPIncomingEmailService()
		{
		}

		// Token: 0x060060B8 RID: 24760 RVA: 0x002DCBC0 File Offset: 0x002DADC0
		public SPIncomingEmailService(string name, SPFarm farm)
			: base(name, farm)
		{
			this.AutoProvision = true;
		}

		// Token: 0x060060B9 RID: 24761 RVA: 0x002DCC16 File Offset: 0x002DAE16
		public string[] GetIPRestrictionList()
		{
			return this.m_IPRestrictionList;
		}

		// Token: 0x060060BA RID: 24762 RVA: 0x002DCC1E File Offset: 0x002DAE1E
		public void ChangeIPRestrictionList(string[] value)
		{
			this.m_IPRestrictionList = value;
		}

		// Token: 0x060060BB RID: 24763 RVA: 0x002DCC28 File Offset: 0x002DAE28
		public override void Update()
		{
			if (!SPIncomingEmailService.DmsVersionSupportsGroups(this.m_DirectoryManagementServiceVersion))
			{
				this.m_DistributionGroupsEnabled = false;
			}
			base.Update();
			SQM.SetDpBool(SQMDP.DATAID_EMAILDMS, this.m_UseDirectoryManagementService);
			SQM.SetDpBool(SQMDP.DATAID_EMAILANONYMOUS, this.m_DLsRequireAuthenticatedSenders);
			if (this.m_DesiredTimerState != null)
			{
				this.UpdateTimerState();
			}
		}

		// Token: 0x060060BC RID: 24764 RVA: 0x002DCC84 File Offset: 0x002DAE84
		public void ScheduleAutomaticSettingsUpdate()
		{
			string text = "Pull SMTP drop folder settings";
			SPSmtpSettingsPullJobDefinition value = base.JobDefinitions.GetValue<SPSmtpSettingsPullJobDefinition>(text);
			if (value == null)
			{
				new SPSmtpSettingsPullJobDefinition(text, this)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
		}

		// Token: 0x060060BD RID: 24765 RVA: 0x002DCCCB File Offset: 0x002DAECB
		private static bool DmsVersionSupportsGroups(int version)
		{
			return version < 2;
		}

		// Token: 0x060060BE RID: 24766 RVA: 0x002DCCD4 File Offset: 0x002DAED4
		private void UpdateTimerState()
		{
			if (this.m_DesiredTimerState != null && this.m_DesiredTimerState != this.CurrentTimerState)
			{
				if (this.m_DesiredTimerState == true)
				{
					SPIncomingEmailJobDefinition spincomingEmailJobDefinition = new SPIncomingEmailJobDefinition("job-email-delivery", this);
					SPSchedule spschedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
					spincomingEmailJobDefinition.Schedule = spschedule;
					spincomingEmailJobDefinition.Update(true);
					new SPPendingDistributionGroupJobDefinition("job-pending-distribution-lists", this)
					{
						Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59")
					}.Update(true);
				}
				else if (this.m_DesiredTimerState == false)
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
				SQM.SetDpBool(SQMDP.DATAID_EMAILINCOMINGENABLED, this.m_DesiredTimerState.Value);
			}
			this.m_DesiredTimerState = null;
		}

		// Token: 0x040039CB RID: 14795
		private static readonly Guid s_notSupportAutomaticModeKillSwitch = new Guid("022bd3d4-2de8-4f6c-819e-2bfc5dfe4537");

		// Token: 0x040039CC RID: 14796
		private bool? m_DesiredTimerState;

		// Token: 0x040039CD RID: 14797
		[Persisted]
		private string m_DropFolder;

		// Token: 0x040039CE RID: 14798
		[Persisted]
		private int m_MaxServerRelativeFileUrlLength = 255;

		// Token: 0x040039CF RID: 14799
		[Persisted]
		private int m_RetryDeliveryInterval = 24;

		// Token: 0x040039D0 RID: 14800
		[Persisted]
		private int m_SmtpInstanceId;

		// Token: 0x040039D1 RID: 14801
		[Persisted]
		private bool m_UseAutomaticSettings = true;

		// Token: 0x040039D2 RID: 14802
		[Persisted]
		private string m_ServerDisplayAddress;

		// Token: 0x040039D3 RID: 14803
		[Persisted]
		private string m_AliasPrefix;

		// Token: 0x040039D4 RID: 14804
		[Persisted]
		private string m_ServerAddress;

		// Token: 0x040039D5 RID: 14805
		[Persisted]
		private bool m_UseDirectoryManagementService;

		// Token: 0x040039D6 RID: 14806
		[Persisted]
		private bool m_RemoteDirectoryManagementService;

		// Token: 0x040039D7 RID: 14807
		[Persisted]
		private string m_DirectoryManagementServiceUrl;

		// Token: 0x040039D8 RID: 14808
		[Persisted]
		private int m_DirectoryManagementServiceVersion = 1;

		// Token: 0x040039D9 RID: 14809
		[Persisted]
		private bool m_DistributionGroupsEnabled = true;

		// Token: 0x040039DA RID: 14810
		[Persisted]
		private bool m_DLsRequireAuthenticatedSenders = true;

		// Token: 0x040039DB RID: 14811
		[Persisted]
		private string[] m_IPRestrictionList;

		// Token: 0x040039DC RID: 14812
		private long m_PendingDLCacheVersion;

		// Token: 0x040039DD RID: 14813
		private SPVolatileCache<PendingDLRecord, bool> m_PendingDLCache = new SPVolatileCache<PendingDLRecord, bool>();
	}
}
