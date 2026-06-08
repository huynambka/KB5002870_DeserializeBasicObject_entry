using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.EnterpriseServices.Internal;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.UserLicensing;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.SharePoint.Workflow;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200089E RID: 2206
	[Upgradable]
	[Guid("674DA553-EA77-44a3-B9F8-3F70D786DE6A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFarm : SPPersistedUpgradableObject, IBackupRestoreConfiguration, IBackupRestore, IMigratable
	{
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06005A25 RID: 23077 RVA: 0x002B38EC File Offset: 0x002B1AEC
		// (remove) Token: 0x06005A26 RID: 23078 RVA: 0x002B3920 File Offset: 0x002B1B20
		public static event SPConfigurationChangeEventHandler ObjectChanged;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06005A27 RID: 23079 RVA: 0x002B3954 File Offset: 0x002B1B54
		// (remove) Token: 0x06005A28 RID: 23080 RVA: 0x002B3988 File Offset: 0x002B1B88
		public static event SPConfigurationChangeEventHandler ObjectDeleted;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06005A29 RID: 23081 RVA: 0x002B39BC File Offset: 0x002B1BBC
		// (remove) Token: 0x06005A2A RID: 23082 RVA: 0x002B39F0 File Offset: 0x002B1BF0
		public static event SPConfigurationChangeEventHandler ObjectCreated;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06005A2B RID: 23083 RVA: 0x002B3A24 File Offset: 0x002B1C24
		// (remove) Token: 0x06005A2C RID: 23084 RVA: 0x002B3A58 File Offset: 0x002B1C58
		public static event SPRestoreCompleteEventHandler ObjectsRestored;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06005A2D RID: 23085 RVA: 0x002B3A8C File Offset: 0x002B1C8C
		// (remove) Token: 0x06005A2E RID: 23086 RVA: 0x002B3AC0 File Offset: 0x002B1CC0
		internal static event EventHandler<SPFarmCreationEventArgs> FarmCreating;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06005A2F RID: 23087 RVA: 0x002B3AF4 File Offset: 0x002B1CF4
		// (remove) Token: 0x06005A30 RID: 23088 RVA: 0x002B3B28 File Offset: 0x002B1D28
		internal static event EventHandler<SPFarmCreationEventArgs> FarmCreated;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06005A31 RID: 23089 RVA: 0x002B3B5C File Offset: 0x002B1D5C
		// (remove) Token: 0x06005A32 RID: 23090 RVA: 0x002B3B94 File Offset: 0x002B1D94
		internal event EventHandler<SPFarmJoinEventArgs> FarmJoining;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06005A33 RID: 23091 RVA: 0x002B3BCC File Offset: 0x002B1DCC
		// (remove) Token: 0x06005A34 RID: 23092 RVA: 0x002B3C04 File Offset: 0x002B1E04
		internal event EventHandler<SPFarmJoinEventArgs> FarmJoined;

		// Token: 0x06005A35 RID: 23093 RVA: 0x002B3C39 File Offset: 0x002B1E39
		private void validateAllowedListName(string allowedListName)
		{
			if (!SPFarm.supportedGenericAllowedListNames.Contains(allowedListName))
			{
				throw new ArgumentException("Unsupported allowedListName, please run SPFarm.SupportedGenericAllowedListNames to get all supported Allowed List names.", "allowedListName");
			}
		}

		// Token: 0x17001927 RID: 6439
		// (get) Token: 0x06005A36 RID: 23094 RVA: 0x002B3C58 File Offset: 0x002B1E58
		public ReadOnlyCollection<string> SupportedGenericAllowedListNames
		{
			get
			{
				return SPFarm.supportedGenericAllowedListNames;
			}
		}

		// Token: 0x06005A37 RID: 23095 RVA: 0x002B3C60 File Offset: 0x002B1E60
		public void AddGenericAllowedListValue(string allowedListName, string value)
		{
			if (!SPFarm.Local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			this.validateAllowedListName(allowedListName);
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException("Empty value", "value");
			}
			string empty = string.Empty;
			string empty2 = string.Empty;
			this.PreHandleAddGenericAllowedListValue(allowedListName, value, out empty, out empty2);
			if (!string.IsNullOrEmpty(empty2))
			{
				throw new ArgumentException(empty2, "value");
			}
			lock (this)
			{
				if (!this.m_AllowedListDict.ContainsKey(allowedListName))
				{
					this.m_AllowedListDict.Add(allowedListName, new AllowedList(allowedListName, new List<string>(), this));
					this.Update();
				}
				AllowedList allowedList = null;
				this.m_AllowedListDict.TryGetValue(allowedListName, out allowedList);
				if (allowedList != null && !allowedList.Contains(empty))
				{
					allowedList.Add(empty);
				}
			}
		}

		// Token: 0x06005A38 RID: 23096 RVA: 0x002B3D60 File Offset: 0x002B1F60
		public void RemoveGenericAllowedListValue(string allowedListName, string value)
		{
			if (!SPFarm.Local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			this.validateAllowedListName(allowedListName);
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException("Empty value", "value");
			}
			AllowedList allowedList = null;
			lock (this)
			{
				this.m_AllowedListDict.TryGetValue(allowedListName, out allowedList);
				if (allowedList != null && allowedList.Contains(value))
				{
					allowedList.Remove(value);
				}
			}
		}

		// Token: 0x06005A39 RID: 23097 RVA: 0x002B3E04 File Offset: 0x002B2004
		public bool ContainsGenericAllowedListValue(string allowedListName, string value)
		{
			this.validateAllowedListName(allowedListName);
			AllowedList allowedList = null;
			this.m_AllowedListDict.TryGetValue(allowedListName, out allowedList);
			return allowedList != null && allowedList.Contains(value);
		}

		// Token: 0x06005A3A RID: 23098 RVA: 0x002B3E3C File Offset: 0x002B203C
		public ReadOnlyCollection<string> GetGenericAllowedListValues(string allowedListName)
		{
			this.validateAllowedListName(allowedListName);
			AllowedList allowedList = null;
			this.m_AllowedListDict.TryGetValue(allowedListName, out allowedList);
			if (allowedList != null)
			{
				return new ReadOnlyCollection<string>(allowedList.ToList<string>());
			}
			return null;
		}

		// Token: 0x17001928 RID: 6440
		// (get) Token: 0x06005A3B RID: 23099 RVA: 0x002B3E77 File Offset: 0x002B2077
		// (set) Token: 0x06005A3C RID: 23100 RVA: 0x002B3E98 File Offset: 0x002B2098
		public List<string> AllowedContentDeploymentTempFolderDirectories
		{
			get
			{
				if (this.allowedContentDeploymentTempFolderDirectories != null)
				{
					return new List<string>(this.allowedContentDeploymentTempFolderDirectories);
				}
				return new List<string>(SPFarm.defaultAllowedContentDeploymentTempFolderDirectories);
			}
			set
			{
				if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				List<string> list = new List<string>();
				foreach (string text in value)
				{
					if (!string.IsNullOrWhiteSpace(Path.GetPathRoot(text)))
					{
						list.Add(Path.GetFullPath(text));
					}
				}
				this.allowedContentDeploymentTempFolderDirectories = list;
			}
		}

		// Token: 0x17001929 RID: 6441
		// (get) Token: 0x06005A3D RID: 23101 RVA: 0x002B3F24 File Offset: 0x002B2124
		// (set) Token: 0x06005A3E RID: 23102 RVA: 0x002B3F2C File Offset: 0x002B212C
		public bool DeprecateGetFreeBusyStatusForOneUserAndGetOofStatusForMultipleUsers
		{
			get
			{
				return this.m_DeprecateGetFreeBusyStatusForOneUserAndGetOofStatusForMultipleUsers;
			}
			set
			{
				if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_DeprecateGetFreeBusyStatusForOneUserAndGetOofStatusForMultipleUsers = value;
			}
		}

		// Token: 0x06005A3F RID: 23103 RVA: 0x002B3F52 File Offset: 0x002B2152
		private void PreHandleAddGenericAllowedListValue(string allowedListName, string value, out string handledValue, out string errorMessage)
		{
			handledValue = value;
			errorMessage = string.Empty;
		}

		// Token: 0x1700192A RID: 6442
		// (get) Token: 0x06005A40 RID: 23104 RVA: 0x002B3F5F File Offset: 0x002B215F
		private Dictionary<string, string> AccountPasswordSettingDetails
		{
			get
			{
				return this.accountPasswordSettingDetails.Value;
			}
		}

		// Token: 0x1700192B RID: 6443
		// (get) Token: 0x06005A41 RID: 23105 RVA: 0x002B3F6C File Offset: 0x002B216C
		internal SPFarmLevelAzureCredentials AzureDBCredSettings
		{
			get
			{
				return base.GetChild<SPFarmLevelAzureCredentials>();
			}
		}

		// Token: 0x1700192C RID: 6444
		// (get) Token: 0x06005A42 RID: 23106 RVA: 0x002B3F74 File Offset: 0x002B2174
		internal bool HasFarmLevelAzureCredentials
		{
			get
			{
				return this.AzureDBCredSettings != null && this.AzureDBCredSettings.HasFarmLevelAzureCredentials;
			}
		}

		// Token: 0x1700192D RID: 6445
		// (get) Token: 0x06005A43 RID: 23107 RVA: 0x002B3F91 File Offset: 0x002B2191
		public SPFarmInitializationSettings InitializationSettings
		{
			get
			{
				return this.m_InitializationSettings;
			}
		}

		// Token: 0x1700192E RID: 6446
		// (get) Token: 0x06005A44 RID: 23108 RVA: 0x002B3F99 File Offset: 0x002B2199
		public ISet<int> ServerDebugFlags
		{
			get
			{
				return this.m_serverDebugFlags;
			}
		}

		// Token: 0x06005A45 RID: 23109 RVA: 0x002B3FA4 File Offset: 0x002B21A4
		public void UpdateServerDebugFlags()
		{
			SPDatabaseService local = SPDatabaseService.Local;
			local.UsePooling = !local.Farm.ServerDebugFlags.Contains(4);
			local.Update();
		}

		// Token: 0x06005A46 RID: 23110 RVA: 0x002B3FD8 File Offset: 0x002B21D8
		internal static bool CheckFlag(ServerDebugFlags flag)
		{
			SPFarm local = SPFarm.Local;
			return local != null && local.ServerDebugFlags.Contains((int)flag);
		}

		// Token: 0x1700192F RID: 6447
		// (get) Token: 0x06005A47 RID: 23111 RVA: 0x002B4004 File Offset: 0x002B2204
		internal string LogStringForServerDebugFlags
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (int num in this.ServerDebugFlags)
				{
					if (stringBuilder.Length != 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17001930 RID: 6448
		// (get) Token: 0x06005A48 RID: 23112 RVA: 0x002B4080 File Offset: 0x002B2280
		public static SPFarm Local
		{
			get
			{
				if (SPFarm.ReturnNullOnLocal)
				{
					return null;
				}
				SPFarm.IsSafeToGetLocal = false;
				SPFarm spfarm;
				bool flag;
				SPFarm.FindLocal(out spfarm, out flag);
				SPFarm.IsSafeToGetLocal = true;
				return spfarm;
			}
		}

		// Token: 0x17001931 RID: 6449
		// (get) Token: 0x06005A49 RID: 23113 RVA: 0x002B40AC File Offset: 0x002B22AC
		internal static SPFarm LocalOrThrow
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				return local;
			}
		}

		// Token: 0x17001932 RID: 6450
		// (get) Token: 0x06005A4A RID: 23114 RVA: 0x002B40DF File Offset: 0x002B22DF
		// (set) Token: 0x06005A4B RID: 23115 RVA: 0x002B40E7 File Offset: 0x002B22E7
		internal bool WasJustCreated
		{
			get
			{
				return this.m_WasJustCreated;
			}
			set
			{
				this.m_WasJustCreated = value;
			}
		}

		// Token: 0x17001933 RID: 6451
		// (get) Token: 0x06005A4C RID: 23116 RVA: 0x002B40F0 File Offset: 0x002B22F0
		internal bool? IsCNHosted
		{
			get
			{
				return base.Properties["IsCNHosted"] as bool?;
			}
		}

		// Token: 0x17001934 RID: 6452
		// (get) Token: 0x06005A4D RID: 23117 RVA: 0x002B410C File Offset: 0x002B230C
		public SPAlternateUrlCollectionManager AlternateUrlCollections
		{
			get
			{
				if (this.m_AlternateUrlCollections == null)
				{
					this.m_AlternateUrlCollections = new SPAlternateUrlCollectionManager(this);
				}
				return this.m_AlternateUrlCollections;
			}
		}

		// Token: 0x17001935 RID: 6453
		// (get) Token: 0x06005A4E RID: 23118 RVA: 0x002B4128 File Offset: 0x002B2328
		internal SPAppDomainCollectionManager AppDomainCollections
		{
			get
			{
				if (this.m_AppDomainCollections == null)
				{
					this.m_AppDomainCollections = new SPAppDomainCollectionManager();
				}
				return this.m_AppDomainCollections;
			}
		}

		// Token: 0x17001936 RID: 6454
		// (get) Token: 0x06005A4F RID: 23119 RVA: 0x002B4144 File Offset: 0x002B2344
		public SPServerCollection Servers
		{
			get
			{
				SPServerCollection spserverCollection = this.m_Servers;
				if (spserverCollection == null)
				{
					spserverCollection = new SPServerCollection(this);
					this.m_Servers = spserverCollection;
				}
				return spserverCollection;
			}
		}

		// Token: 0x17001937 RID: 6455
		// (get) Token: 0x06005A50 RID: 23120 RVA: 0x002B416C File Offset: 0x002B236C
		public SPServiceCollection Services
		{
			get
			{
				SPServiceCollection spserviceCollection = this.m_Services;
				if (spserviceCollection == null)
				{
					spserviceCollection = new SPServiceCollection(this);
					this.m_Services = spserviceCollection;
				}
				return spserviceCollection;
			}
		}

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x06005A51 RID: 23121 RVA: 0x002B4192 File Offset: 0x002B2392
		public SPServiceProxyCollection ServiceProxies
		{
			get
			{
				return new SPServiceProxyCollection(this);
			}
		}

		// Token: 0x17001939 RID: 6457
		// (get) Token: 0x06005A52 RID: 23122 RVA: 0x002B419A File Offset: 0x002B239A
		public SPServiceApplicationProxyGroupCollection ServiceApplicationProxyGroups
		{
			get
			{
				return new SPServiceApplicationProxyGroupCollection(this);
			}
		}

		// Token: 0x1700193A RID: 6458
		// (get) Token: 0x06005A53 RID: 23123 RVA: 0x002B41A2 File Offset: 0x002B23A2
		public SPSiteSubscriptionCollection SiteSubscriptions
		{
			get
			{
				return new SPSiteSubscriptionCollection(this);
			}
		}

		// Token: 0x1700193B RID: 6459
		// (get) Token: 0x06005A54 RID: 23124 RVA: 0x002B41AA File Offset: 0x002B23AA
		internal SPAdministrationService AdministrationService
		{
			get
			{
				return this.Services.GetValue<SPAdministrationService>(SPConstants.AdminServiceName);
			}
		}

		// Token: 0x1700193C RID: 6460
		// (get) Token: 0x06005A55 RID: 23125 RVA: 0x002B41BC File Offset: 0x002B23BC
		public SPTimerService TimerService
		{
			get
			{
				return this.Services.GetValue<SPTimerService>(SPConstants.TimerServiceName);
			}
		}

		// Token: 0x1700193D RID: 6461
		// (get) Token: 0x06005A56 RID: 23126 RVA: 0x002B41D0 File Offset: 0x002B23D0
		public SPSolutionCollection Solutions
		{
			get
			{
				SPSolutionCollection spsolutionCollection = this.m_Solutions;
				if (spsolutionCollection == null)
				{
					spsolutionCollection = new SPSolutionCollection(this);
					this.m_Solutions = spsolutionCollection;
				}
				return spsolutionCollection;
			}
		}

		// Token: 0x1700193E RID: 6462
		// (get) Token: 0x06005A57 RID: 23127 RVA: 0x002B41F6 File Offset: 0x002B23F6
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("FarmTypeName", new object[0]);
			}
		}

		// Token: 0x1700193F RID: 6463
		// (get) Token: 0x06005A58 RID: 23128 RVA: 0x002B4208 File Offset: 0x002B2408
		internal SPEncryptedStringCollection EncryptedStrings
		{
			get
			{
				SPEncryptedStringCollection spencryptedStringCollection = this.m_EncryptedStrings;
				if (spencryptedStringCollection == null)
				{
					spencryptedStringCollection = new SPEncryptedStringCollection(this);
					this.m_EncryptedStrings = spencryptedStringCollection;
				}
				return spencryptedStringCollection;
			}
		}

		// Token: 0x17001940 RID: 6464
		// (get) Token: 0x06005A59 RID: 23129 RVA: 0x002B4230 File Offset: 0x002B2430
		public SPDiagnosticsProviderCollection DiagnosticsProviders
		{
			get
			{
				SPDiagnosticsProviderCollection spdiagnosticsProviderCollection = this.m_DiagnosticsProviders;
				if (spdiagnosticsProviderCollection == null)
				{
					spdiagnosticsProviderCollection = new SPDiagnosticsProviderCollection(this.TimerService);
					this.m_DiagnosticsProviders = spdiagnosticsProviderCollection;
				}
				return spdiagnosticsProviderCollection;
			}
		}

		// Token: 0x17001941 RID: 6465
		// (get) Token: 0x06005A5A RID: 23130 RVA: 0x002B425C File Offset: 0x002B245C
		public static bool Joined
		{
			get
			{
				SPFarm spfarm;
				bool flag;
				SPFarm.FindLocal(out spfarm, out flag);
				return flag;
			}
		}

		// Token: 0x17001942 RID: 6466
		// (get) Token: 0x06005A5B RID: 23131 RVA: 0x002B4273 File Offset: 0x002B2473
		public static bool IsSPO
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001943 RID: 6467
		// (get) Token: 0x06005A5C RID: 23132 RVA: 0x002B4276 File Offset: 0x002B2476
		internal static bool IsSPOSingleTenant
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001944 RID: 6468
		// (get) Token: 0x06005A5D RID: 23133 RVA: 0x002B4279 File Offset: 0x002B2479
		// (set) Token: 0x06005A5E RID: 23134 RVA: 0x002B4281 File Offset: 0x002B2481
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public string PairConnectionString { get; set; }

		// Token: 0x17001945 RID: 6469
		// (get) Token: 0x06005A5F RID: 23135 RVA: 0x002B428A File Offset: 0x002B248A
		// (set) Token: 0x06005A60 RID: 23136 RVA: 0x002B4292 File Offset: 0x002B2492
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual bool IsPaired { get; set; }

		// Token: 0x17001946 RID: 6470
		// (get) Token: 0x06005A61 RID: 23137 RVA: 0x002B429B File Offset: 0x002B249B
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual bool CanMigrate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001947 RID: 6471
		// (get) Token: 0x06005A62 RID: 23138 RVA: 0x002B429E File Offset: 0x002B249E
		// (set) Token: 0x06005A63 RID: 23139 RVA: 0x002B42A6 File Offset: 0x002B24A6
		public int PersistedFileChunkSize
		{
			get
			{
				return this.m_PersistedFileChunkSize;
			}
			set
			{
				this.m_PersistedFileChunkSize = value;
			}
		}

		// Token: 0x17001948 RID: 6472
		// (get) Token: 0x06005A64 RID: 23140 RVA: 0x002B42AF File Offset: 0x002B24AF
		// (set) Token: 0x06005A65 RID: 23141 RVA: 0x002B42B7 File Offset: 0x002B24B7
		public int XsltTransformTimeOut
		{
			get
			{
				return this.m_XsltTransformTimeOut;
			}
			set
			{
				this.m_XsltTransformTimeOut = value;
			}
		}

		// Token: 0x17001949 RID: 6473
		// (get) Token: 0x06005A66 RID: 23142 RVA: 0x002B42C0 File Offset: 0x002B24C0
		// (set) Token: 0x06005A67 RID: 23143 RVA: 0x002B42FC File Offset: 0x002B24FC
		[Obsolete("Use SPDiagnosticsService.ErrorReportingAutomaticUpload")]
		public bool ErrorReportingAutomaticUpload
		{
			get
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				if (spdiagnosticsService == null)
				{
					throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject", new object[0]));
				}
				return spdiagnosticsService.ErrorReportingAutomaticUpload;
			}
			set
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				if (spdiagnosticsService == null)
				{
					throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject", new object[0]));
				}
				spdiagnosticsService.ErrorReportingAutomaticUpload = value;
				this.m_DiagnosticsSettingsUpdated = true;
			}
		}

		// Token: 0x1700194A RID: 6474
		// (get) Token: 0x06005A68 RID: 23144 RVA: 0x002B433D File Offset: 0x002B253D
		internal static SPRequest Request
		{
			get
			{
				return SPRequestManager.GetContextRequest(SPRequestManager.SPRequestAuthenticationMode.Administrator);
			}
		}

		// Token: 0x1700194B RID: 6475
		// (get) Token: 0x06005A69 RID: 23145 RVA: 0x002B4345 File Offset: 0x002B2545
		internal static SPRequest RequestNoAuth
		{
			get
			{
				return SPRequestManager.GetContextRequest(SPRequestManager.SPRequestAuthenticationMode.NoAuthentication);
			}
		}

		// Token: 0x1700194C RID: 6476
		// (get) Token: 0x06005A6A RID: 23146 RVA: 0x002B4350 File Offset: 0x002B2550
		internal static SPRequestAny RequestAny
		{
			get
			{
				if (HttpContext.Current != null)
				{
					SPWeb spweb = (SPWeb)HttpContext.Current.Items["HttpHandlerSPWeb"];
					if (spweb != null)
					{
						return new SPRequestAny(spweb.Request, false);
					}
				}
				else
				{
					SPWeb spweb2 = (SPWeb)SPThreadContext.Items["ContextSPRequestAnyWeb"];
					if (spweb2 != null)
					{
						return new SPRequestAny(spweb2.Request, false);
					}
				}
				return new SPRequestAny(SPFarm.RequestNoAuth, true);
			}
		}

		// Token: 0x1700194D RID: 6477
		// (get) Token: 0x06005A6B RID: 23147 RVA: 0x002B43C0 File Offset: 0x002B25C0
		internal static SPRequestAny RequestAuthAny
		{
			get
			{
				if (HttpContext.Current != null)
				{
					SPWeb spweb = (SPWeb)HttpContext.Current.Items["HttpHandlerSPWeb"];
					if (spweb != null)
					{
						return new SPRequestAny(spweb.Request, false);
					}
				}
				return new SPRequestAny(SPFarm.RequestAuth, true);
			}
		}

		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x06005A6C RID: 23148 RVA: 0x002B440C File Offset: 0x002B260C
		private static SPRequest RequestAuth
		{
			get
			{
				if (!SPUtilityInternal.CurrentUserIdentity.IsAuthenticated)
				{
					UnauthorizedAccessException ex = new UnauthorizedAccessException();
					SPGlobal.HandleUnauthorizedAccessException(ex, false);
					throw ex;
				}
				return SPRequestManager.GetContextRequest(SPRequestManager.SPRequestAuthenticationMode.CurrentUser);
			}
		}

		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x06005A6D RID: 23149 RVA: 0x002B443C File Offset: 0x002B263C
		public SPFeatureDefinitionCollection FeatureDefinitions
		{
			get
			{
				SPFeatureDefinitionCollection spfeatureDefinitionCollection = this.m_FeatureDefinitions;
				if (spfeatureDefinitionCollection == null)
				{
					spfeatureDefinitionCollection = new SPFeatureDefinitionCollection(this);
					Interlocked.Increment(ref SPFarm.s_FarmFeatureDefinitionsRevisionCount);
					this.m_FeatureDefinitions = spfeatureDefinitionCollection;
				}
				return spfeatureDefinitionCollection;
			}
		}

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x06005A6E RID: 23150 RVA: 0x002B446D File Offset: 0x002B266D
		internal int FeatureDefinitionsRevisionCount
		{
			get
			{
				return SPFarm.s_FarmFeatureDefinitionsRevisionCount;
			}
		}

		// Token: 0x17001951 RID: 6481
		// (get) Token: 0x06005A6F RID: 23151 RVA: 0x002B4474 File Offset: 0x002B2674
		public Version BuildVersion
		{
			get
			{
				if (this.m_BuildVersion == null)
				{
					SPFarmSequence spfarmSequence = new SPFarmSequence();
					spfarmSequence.Initialize(this);
					this.m_BuildVersion = spfarmSequence.BuildVersion;
				}
				return this.m_BuildVersion;
			}
		}

		// Token: 0x06005A70 RID: 23152 RVA: 0x002B44AE File Offset: 0x002B26AE
		internal static void ClearAdministratorsCache()
		{
			SPFarm.CentralAdminAdministratorsCache.Clear();
			SPFarm.FarmAdministratorsCache.Clear();
		}

		// Token: 0x17001952 RID: 6482
		// (get) Token: 0x06005A71 RID: 23153 RVA: 0x002B44C4 File Offset: 0x002B26C4
		private static SPVolatileCache<SecurityIdentifier, bool> CentralAdminAdministratorsCache
		{
			get
			{
				SPVolatileCache<SecurityIdentifier, bool> spvolatileCache = SPFarm.s_CentralAdminAdministratorsCache;
				if (spvolatileCache == null)
				{
					spvolatileCache = (SPFarm.s_CentralAdminAdministratorsCache = new SPVolatileCache<SecurityIdentifier, bool>());
				}
				return spvolatileCache;
			}
		}

		// Token: 0x17001953 RID: 6483
		// (get) Token: 0x06005A72 RID: 23154 RVA: 0x002B44E8 File Offset: 0x002B26E8
		private static SPVolatileCache<SecurityIdentifier, bool> FarmAdministratorsCache
		{
			get
			{
				SPVolatileCache<SecurityIdentifier, bool> spvolatileCache = SPFarm.s_FarmAdministratorsCache;
				if (spvolatileCache == null)
				{
					spvolatileCache = (SPFarm.s_FarmAdministratorsCache = new SPVolatileCache<SecurityIdentifier, bool>());
				}
				return spvolatileCache;
			}
		}

		// Token: 0x17001954 RID: 6484
		// (get) Token: 0x06005A73 RID: 23155 RVA: 0x002B450C File Offset: 0x002B270C
		// (set) Token: 0x06005A74 RID: 23156 RVA: 0x002B4548 File Offset: 0x002B2748
		[Obsolete("Use SPDiagnosticsService.ErrorReportingEnabled")]
		public bool ErrorReportingEnabled
		{
			get
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				if (spdiagnosticsService == null)
				{
					throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject", new object[0]));
				}
				return spdiagnosticsService.ErrorReportingEnabled;
			}
			set
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				if (spdiagnosticsService == null)
				{
					throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject", new object[0]));
				}
				spdiagnosticsService.ErrorReportingEnabled = value;
				this.m_DiagnosticsSettingsUpdated = true;
			}
		}

		// Token: 0x17001955 RID: 6485
		// (get) Token: 0x06005A75 RID: 23157 RVA: 0x002B458C File Offset: 0x002B278C
		// (set) Token: 0x06005A76 RID: 23158 RVA: 0x002B45C8 File Offset: 0x002B27C8
		[Obsolete("Use SPDiagnosticsService.DownloadErrorReportingUpdates")]
		public bool DownloadErrorReportingUpdates
		{
			get
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				if (spdiagnosticsService == null)
				{
					throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject", new object[0]));
				}
				return spdiagnosticsService.DownloadErrorReportingUpdates;
			}
			set
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				if (spdiagnosticsService == null)
				{
					throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject", new object[0]));
				}
				spdiagnosticsService.DownloadErrorReportingUpdates = value;
				this.m_DiagnosticsSettingsUpdated = true;
			}
		}

		// Token: 0x17001956 RID: 6486
		// (get) Token: 0x06005A77 RID: 23159 RVA: 0x002B460C File Offset: 0x002B280C
		// (set) Token: 0x06005A78 RID: 23160 RVA: 0x002B4648 File Offset: 0x002B2848
		[Obsolete("Use SPDiagnosticsService.CEIPEnabled")]
		public bool CEIPEnabled
		{
			get
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				if (spdiagnosticsService == null)
				{
					throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject", new object[0]));
				}
				return spdiagnosticsService.CEIPEnabled;
			}
			set
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				if (spdiagnosticsService == null)
				{
					throw new SPException(SPResource.GetString("NoDiagnosticsServiceObject", new object[0]));
				}
				spdiagnosticsService.CEIPEnabled = value;
				this.m_DiagnosticsSettingsUpdated = true;
			}
		}

		// Token: 0x06005A79 RID: 23161 RVA: 0x002B468C File Offset: 0x002B288C
		private void DiagnosticsSettingsUpdated()
		{
			if (!base.Farm.WasJustCreated)
			{
				SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
				spdiagnosticsService.Update();
			}
			this.m_DiagnosticsSettingsUpdated = false;
		}

		// Token: 0x17001957 RID: 6487
		// (get) Token: 0x06005A7A RID: 23162 RVA: 0x002B46BC File Offset: 0x002B28BC
		public Guid TraceSessionGuid
		{
			get
			{
				return new Guid(97770901, 11080, 18321, 188, 229, 201, 182, 75, 160, 68, 113);
			}
		}

		// Token: 0x17001958 RID: 6488
		// (get) Token: 0x06005A7B RID: 23163 RVA: 0x002B46FC File Offset: 0x002B28FC
		// (set) Token: 0x06005A7C RID: 23164 RVA: 0x002B4704 File Offset: 0x002B2904
		[Obsolete("This internal property is no longer used. We are keeping this the older version of psconfig might call it.")]
		internal bool CommandLineUpgradeRunning { get; set; }

		// Token: 0x17001959 RID: 6489
		// (get) Token: 0x06005A7D RID: 23165 RVA: 0x002B470D File Offset: 0x002B290D
		// (set) Token: 0x06005A7E RID: 23166 RVA: 0x002B4715 File Offset: 0x002B2915
		public int PasswordChangeGuardTime
		{
			get
			{
				return this.m_cPasswordChangeGuardTime;
			}
			set
			{
				if (this.m_cPasswordChangeGuardTime != value)
				{
					this.m_cPasswordChangeGuardTime = value;
					this.AccountPasswordSettingDetails["PasswordChangeGuardTime"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x1700195A RID: 6490
		// (get) Token: 0x06005A7F RID: 23167 RVA: 0x002B473D File Offset: 0x002B293D
		// (set) Token: 0x06005A80 RID: 23168 RVA: 0x002B4745 File Offset: 0x002B2945
		public int PasswordChangeMaximumTries
		{
			get
			{
				return this.m_cPasswordChangeMaxTries;
			}
			set
			{
				if (this.m_cPasswordChangeMaxTries != value)
				{
					this.m_cPasswordChangeMaxTries = value;
					this.AccountPasswordSettingDetails["PasswordChangeMaximumTries"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x1700195B RID: 6491
		// (get) Token: 0x06005A81 RID: 23169 RVA: 0x002B476D File Offset: 0x002B296D
		// (set) Token: 0x06005A82 RID: 23170 RVA: 0x002B4775 File Offset: 0x002B2975
		public string PasswordChangeEmailAddress
		{
			get
			{
				return this.m_PasswordChangeEmailAddress;
			}
			set
			{
				if (this.m_PasswordChangeEmailAddress != value)
				{
					this.m_PasswordChangeEmailAddress = value;
					this.AccountPasswordSettingDetails["PasswordChangeEmailAddress"] = value;
				}
			}
		}

		// Token: 0x1700195C RID: 6492
		// (get) Token: 0x06005A83 RID: 23171 RVA: 0x002B479D File Offset: 0x002B299D
		// (set) Token: 0x06005A84 RID: 23172 RVA: 0x002B47A5 File Offset: 0x002B29A5
		public bool UseMinWidthForHtmlPicker
		{
			get
			{
				return this.m_bUseMinWidthForHtmlPicker;
			}
			set
			{
				this.m_bUseMinWidthForHtmlPicker = value;
			}
		}

		// Token: 0x1700195D RID: 6493
		// (get) Token: 0x06005A85 RID: 23173 RVA: 0x002B47AE File Offset: 0x002B29AE
		// (set) Token: 0x06005A86 RID: 23174 RVA: 0x002B47B6 File Offset: 0x002B29B6
		public int DaysBeforePasswordExpirationToSendEmail
		{
			get
			{
				return this.m_cDaysBeforePasswordExpirationToSendEmail;
			}
			set
			{
				if (this.m_cDaysBeforePasswordExpirationToSendEmail != value)
				{
					this.m_cDaysBeforePasswordExpirationToSendEmail = value;
					this.AccountPasswordSettingDetails["DaysBeforePasswordExpirationToSendEmail"] = Convert.ToString(value);
				}
			}
		}

		// Token: 0x1700195E RID: 6494
		// (get) Token: 0x06005A87 RID: 23175 RVA: 0x002B47E0 File Offset: 0x002B29E0
		public SPProcessAccount DefaultServiceAccount
		{
			get
			{
				SPTimerService timerService = this.TimerService;
				if (null == timerService)
				{
					return null;
				}
				SPProcessIdentity processIdentity = timerService.ProcessIdentity;
				if (null == processIdentity)
				{
					return null;
				}
				return new SPProcessAccount(processIdentity);
			}
		}

		// Token: 0x1700195F RID: 6495
		// (get) Token: 0x06005A88 RID: 23176 RVA: 0x002B4817 File Offset: 0x002B2A17
		// (set) Token: 0x06005A89 RID: 23177 RVA: 0x002B481F File Offset: 0x002B2A1F
		public bool SkipUpdateWebConfigPermission
		{
			get
			{
				return this.m_skipUpdateWebConfigPermission;
			}
			set
			{
				this.m_skipUpdateWebConfigPermission = value;
			}
		}

		// Token: 0x17001960 RID: 6496
		// (get) Token: 0x06005A8A RID: 23178 RVA: 0x002B4828 File Offset: 0x002B2A28
		// (set) Token: 0x06005A8B RID: 23179 RVA: 0x002B4835 File Offset: 0x002B2A35
		internal byte[] StoredFarmEncryptionKey
		{
			get
			{
				return this.FarmEncryptionData.StoredFarmEncryptionKey;
			}
			set
			{
				this.FarmEncryptionData.StoredFarmEncryptionKey = value;
			}
		}

		// Token: 0x17001961 RID: 6497
		// (get) Token: 0x06005A8C RID: 23180 RVA: 0x002B4843 File Offset: 0x002B2A43
		internal SPFarmEncryptionData FarmEncryptionData
		{
			get
			{
				return SPFarmEncryptionData.GetFromFarm(this);
			}
		}

		// Token: 0x17001962 RID: 6498
		// (get) Token: 0x06005A8D RID: 23181 RVA: 0x002B484C File Offset: 0x002B2A4C
		internal SPLicenseEntityMappingManager UserLicensableEntityMappingManager
		{
			get
			{
				SPLicenseEntityMappingManager splicenseEntityMappingManager = base.GetChild<SPLicenseEntityMappingManager>();
				if (splicenseEntityMappingManager == null)
				{
					ULS.SendTraceTag(1353860U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating default mapping for SharePoint licensable entities to licenses");
					splicenseEntityMappingManager = SPLicenseEntityMappingManager.EnsureDefaultSettings(this);
				}
				return splicenseEntityMappingManager;
			}
		}

		// Token: 0x17001963 RID: 6499
		// (get) Token: 0x06005A8E RID: 23182 RVA: 0x002B4888 File Offset: 0x002B2A88
		// (set) Token: 0x06005A8F RID: 23183 RVA: 0x002B48B4 File Offset: 0x002B2AB4
		public IEnumerable<Guid> Products
		{
			get
			{
				SPInstallState child = base.GetChild<SPInstallState>();
				if (null == child)
				{
					return new List<Guid>();
				}
				return child.Products;
			}
			set
			{
				SPInstallState spinstallState = base.GetChild<SPInstallState>();
				if (null == spinstallState)
				{
					spinstallState = new SPInstallState(string.Empty, this);
				}
				spinstallState.Products = value;
				spinstallState.Update();
			}
		}

		// Token: 0x17001964 RID: 6500
		// (get) Token: 0x06005A90 RID: 23184 RVA: 0x002B48EC File Offset: 0x002B2AEC
		// (set) Token: 0x06005A91 RID: 23185 RVA: 0x002B4973 File Offset: 0x002B2B73
		public ushort EncodedFarmId
		{
			get
			{
				if (this.m_EncodedFarmId == null)
				{
					int num = -1;
					if (this.InitializationSettings.IsEnabled)
					{
						num = this.InitializationSettings.GetValueOrDefault<int>("GridVMachineId", -1);
					}
					if (num == -1)
					{
						byte[] array = base.Id.ToByteArray();
						this.m_EncodedFarmId = new ushort?((ushort)((Convert.ToInt32(array[14]) << 8) + (int)array[15]));
					}
					else
					{
						this.m_EncodedFarmId = new ushort?((ushort)(num >> 20));
					}
				}
				return this.m_EncodedFarmId.Value;
			}
			set
			{
				this.m_EncodedFarmId = new ushort?(value);
			}
		}

		// Token: 0x17001965 RID: 6501
		// (get) Token: 0x06005A92 RID: 23186 RVA: 0x002B4984 File Offset: 0x002B2B84
		// (set) Token: 0x06005A93 RID: 23187 RVA: 0x002B4A38 File Offset: 0x002B2C38
		internal static ushort RegistryEncodedFarmId
		{
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
			get
			{
				ushort num;
				try
				{
					if (SPFarm.s_RegistryEncodedFarmId == null)
					{
						using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
						{
							using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.SharePointConfigurationKeyName + "\\WSS"))
							{
								SPFarm.s_RegistryEncodedFarmId = new ushort?(Convert.ToUInt16(registryKey.GetValue("EncodedFarmId", 0), CultureInfo.InvariantCulture));
							}
						}
					}
					num = SPFarm.s_RegistryEncodedFarmId.Value;
				}
				catch
				{
					num = 0;
				}
				return num;
			}
			set
			{
				SPUtilityInternal.SetLocalMachineRegistryValue(SPConstants.SharePointConfigurationKeyName + "\\WSS", "EncodedFarmId", (int)value);
				SPFarm.s_RegistryEncodedFarmId = new ushort?(value);
			}
		}

		// Token: 0x17001966 RID: 6502
		// (get) Token: 0x06005A94 RID: 23188 RVA: 0x002B4A64 File Offset: 0x002B2C64
		// (set) Token: 0x06005A95 RID: 23189 RVA: 0x002B4A6B File Offset: 0x002B2C6B
		internal static bool IsSafeToGetLocal { get; set; }

		// Token: 0x17001967 RID: 6503
		// (get) Token: 0x06005A96 RID: 23190 RVA: 0x002B4A73 File Offset: 0x002B2C73
		// (set) Token: 0x06005A97 RID: 23191 RVA: 0x002B4A7A File Offset: 0x002B2C7A
		internal static bool ReturnNullOnLocal { get; set; }

		// Token: 0x17001968 RID: 6504
		// (get) Token: 0x06005A98 RID: 23192 RVA: 0x002B4A84 File Offset: 0x002B2C84
		// (set) Token: 0x06005A99 RID: 23193 RVA: 0x002B4AB6 File Offset: 0x002B2CB6
		internal string AuthenticationRealm
		{
			get
			{
				string text = this.m_AuthenticationRealm;
				if (string.IsNullOrEmpty(text))
				{
					text = base.Id.ToString();
				}
				return text;
			}
			set
			{
				this.m_AuthenticationRealm = Microsoft.SharePoint.Utilities.SPUtility.ConvertToLowercasePrintableASCII(CultureInfo.CurrentUICulture, value);
			}
		}

		// Token: 0x17001969 RID: 6505
		// (get) Token: 0x06005A9A RID: 23194 RVA: 0x002B4ACC File Offset: 0x002B2CCC
		// (set) Token: 0x06005A9B RID: 23195 RVA: 0x002B4B18 File Offset: 0x002B2D18
		internal string SystemTenantRealm
		{
			get
			{
				ULS.SendTraceTag(7628557U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Getting system tenant realm. Value: '{0}'.", new object[] { (this.m_SystemTenantRealm == null) ? "(null)" : this.m_SystemTenantRealm });
				return this.m_SystemTenantRealm;
			}
			set
			{
				ULS.SendTraceTag(7628558U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Setting system tenant realm by value: '{0}'.", new object[] { (value == null) ? "(null)" : value });
				this.m_SystemTenantRealm = Microsoft.SharePoint.Utilities.SPUtility.ConvertToLowercasePrintableASCII(CultureInfo.CurrentUICulture, value);
			}
		}

		// Token: 0x1700196A RID: 6506
		// (get) Token: 0x06005A9C RID: 23196 RVA: 0x002B4B62 File Offset: 0x002B2D62
		// (set) Token: 0x06005A9D RID: 23197 RVA: 0x002B4B6A File Offset: 0x002B2D6A
		public bool UserLicensingEnabled
		{
			get
			{
				return this.m_userLicensingEnabled;
			}
			set
			{
				this.m_userLicensingEnabled = value;
			}
		}

		// Token: 0x1700196B RID: 6507
		// (get) Token: 0x06005A9E RID: 23198 RVA: 0x002B4B74 File Offset: 0x002B2D74
		internal SPLicenseClaimsManager UserLicenseClaimsManager
		{
			get
			{
				SPLicenseClaimsManager splicenseClaimsManager = base.GetChild<SPLicenseClaimsManager>();
				if (splicenseClaimsManager == null)
				{
					ULS.SendTraceTag(1353861U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating the farm's default claim to user license manager for SharePoint licenses.");
					splicenseClaimsManager = SPLicenseClaimsManager.EnsureDefaultSettings(this);
				}
				return splicenseClaimsManager;
			}
		}

		// Token: 0x1700196C RID: 6508
		// (get) Token: 0x06005A9F RID: 23199 RVA: 0x002B4BAF File Offset: 0x002B2DAF
		// (set) Token: 0x06005AA0 RID: 23200 RVA: 0x002B4BB7 File Offset: 0x002B2DB7
		internal bool ServerRoleOptional
		{
			get
			{
				return this.m_ServerRoleOptional;
			}
			set
			{
				this.m_ServerRoleOptional = value;
			}
		}

		// Token: 0x1700196D RID: 6509
		// (get) Token: 0x06005AA1 RID: 23201 RVA: 0x002B4BC0 File Offset: 0x002B2DC0
		// (set) Token: 0x06005AA2 RID: 23202 RVA: 0x002B4BC8 File Offset: 0x002B2DC8
		public bool EnablePreParseSecurityCheckForWorkflow
		{
			get
			{
				return this.m_EnablePreParseSecurityCheckForWorkflow;
			}
			set
			{
				if (!SPFarm.Local.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_EnablePreParseSecurityCheckForWorkflow = value;
			}
		}

		// Token: 0x1700196E RID: 6510
		// (get) Token: 0x06005AA3 RID: 23203 RVA: 0x002B4C00 File Offset: 0x002B2E00
		// (set) Token: 0x06005AA4 RID: 23204 RVA: 0x002B4C08 File Offset: 0x002B2E08
		public bool EnableCSPHeaderForPage
		{
			get
			{
				return this.m_EnableCSPHeaderForPage;
			}
			set
			{
				if (!SPFarm.Local.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_EnableCSPHeaderForPage = value;
			}
		}

		// Token: 0x1700196F RID: 6511
		// (get) Token: 0x06005AA5 RID: 23205 RVA: 0x002B4C40 File Offset: 0x002B2E40
		internal static string GeoLocation
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17001970 RID: 6512
		// (get) Token: 0x06005AA6 RID: 23206 RVA: 0x002B4C54 File Offset: 0x002B2E54
		// (set) Token: 0x06005AA7 RID: 23207 RVA: 0x002B4C5C File Offset: 0x002B2E5C
		public OneDriveUserExperienceVersion OneDriveUserExperienceVersion
		{
			get
			{
				return this.m_OneDriveUserExperienceVersion;
			}
			set
			{
				this.m_OneDriveUserExperienceVersion = value;
			}
		}

		// Token: 0x17001971 RID: 6513
		// (get) Token: 0x06005AA8 RID: 23208 RVA: 0x002B4C65 File Offset: 0x002B2E65
		// (set) Token: 0x06005AA9 RID: 23209 RVA: 0x002B4C6D File Offset: 0x002B2E6D
		public SiteCreationUserExperienceVersion SiteCreationUserExperienceVersion
		{
			get
			{
				return this.m_SiteCreationUserExperienceVersion;
			}
			set
			{
				this.m_SiteCreationUserExperienceVersion = value;
			}
		}

		// Token: 0x17001972 RID: 6514
		// (get) Token: 0x06005AAA RID: 23210 RVA: 0x002B4C76 File Offset: 0x002B2E76
		// (set) Token: 0x06005AAB RID: 23211 RVA: 0x002B4C7E File Offset: 0x002B2E7E
		public SPListUserExperienceVersion SPListUserExperienceVersion
		{
			get
			{
				return this.m_SPListUserExperienceVersion;
			}
			set
			{
				this.m_SPListUserExperienceVersion = value;
			}
		}

		// Token: 0x17001973 RID: 6515
		// (get) Token: 0x06005AAC RID: 23212 RVA: 0x002B4C88 File Offset: 0x002B2E88
		public AllowedList AllowedOdbcDrivers
		{
			get
			{
				if (null == this.allowedOdbcDrivers)
				{
					string text = "AllowedOdbcDrivers";
					AllowedList allowedList = this.GetObject(text, base.Id, typeof(AllowedList)) as AllowedList;
					if (null == allowedList)
					{
						this.allowedOdbcDrivers = new AllowedList(text, new List<string> { "SQL Server" }, this);
					}
					else
					{
						this.allowedOdbcDrivers = allowedList;
					}
					this.Update();
				}
				return this.allowedOdbcDrivers;
			}
		}

		// Token: 0x17001974 RID: 6516
		// (get) Token: 0x06005AAD RID: 23213 RVA: 0x002B4D04 File Offset: 0x002B2F04
		public AllowedList AllowedOleDbProviders
		{
			get
			{
				if (null == this.allowedOleDbProviders)
				{
					string text = "AllowedOleDbProviders";
					AllowedList allowedList = this.GetObject(text, base.Id, typeof(AllowedList)) as AllowedList;
					if (null == allowedList)
					{
						this.allowedOleDbProviders = new AllowedList(text, new List<string> { "MSOLEDBSQL" }, this);
					}
					else
					{
						this.allowedOleDbProviders = allowedList;
					}
					this.Update();
				}
				return this.allowedOleDbProviders;
			}
		}

		// Token: 0x17001975 RID: 6517
		// (get) Token: 0x06005AAE RID: 23214 RVA: 0x002B4D80 File Offset: 0x002B2F80
		public AllowedList AllowedSafeDomain
		{
			get
			{
				if (null == this.allowedSafeDomain)
				{
					AllowedList allowedList = this.GetObject("AllowedSafeDomain", base.Id, typeof(AllowedList)) as AllowedList;
					if (null == allowedList)
					{
						this.allowedSafeDomain = new AllowedList("AllowedSafeDomain", new List<string>(), this);
					}
					else
					{
						this.allowedSafeDomain = allowedList;
					}
					this.Update();
				}
				return this.allowedSafeDomain;
			}
		}

		// Token: 0x06005AAF RID: 23215 RVA: 0x002B4DF8 File Offset: 0x002B2FF8
		internal SPFarm(SPConfigurationDatabase configDb)
			: base(configDb)
		{
			configDb.Farm = this;
		}

		// Token: 0x06005AB0 RID: 23216 RVA: 0x002B4EC0 File Offset: 0x002B30C0
		public SPFarm()
		{
		}

		// Token: 0x06005AB1 RID: 23217 RVA: 0x002B4F76 File Offset: 0x002B3176
		public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase)
		{
			return SPFarm.Create(configurationDatabase, null, IdentityType.NetworkService, string.Empty, SPSecureString.FromString(string.Empty), SPSecureString.FromString(string.Empty));
		}

		// Token: 0x06005AB2 RID: 23218 RVA: 0x002B4F99 File Offset: 0x002B3199
		public static SPFarm Create(string configurationDatabase)
		{
			return SPFarm.Create(new SqlConnectionStringBuilder(configurationDatabase));
		}

		// Token: 0x06005AB3 RID: 23219 RVA: 0x002B4FA6 File Offset: 0x002B31A6
		[Obsolete("Use the SPFarm.Create method that takes a passphrase.", false)]
		public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, string farmUser, SecureString farmPassword)
		{
			return SPFarm.Create(configurationDatabase, null, IdentityType.SpecificUser, farmUser, farmPassword);
		}

		// Token: 0x06005AB4 RID: 23220 RVA: 0x002B4FB2 File Offset: 0x002B31B2
		public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, string farmUser, SecureString farmPassword, SecureString masterPassphrase)
		{
			return SPFarm.Create(configurationDatabase, null, IdentityType.SpecificUser, farmUser, farmPassword, masterPassphrase);
		}

		// Token: 0x06005AB5 RID: 23221 RVA: 0x002B4FBF File Offset: 0x002B31BF
		[Obsolete("Use the SPFarm.Create method that takes a passphrase.", false)]
		public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, string farmUser, SecureString farmPassword)
		{
			return SPFarm.Create(configurationDatabase, administrationContentDatabase, IdentityType.SpecificUser, farmUser, farmPassword);
		}

		// Token: 0x06005AB6 RID: 23222 RVA: 0x002B4FCB File Offset: 0x002B31CB
		public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, string farmUser, SecureString farmPassword, SecureString masterPassphrase)
		{
			return SPFarm.Create(configurationDatabase, administrationContentDatabase, IdentityType.SpecificUser, farmUser, farmPassword, masterPassphrase);
		}

		// Token: 0x06005AB7 RID: 23223 RVA: 0x002B4FD9 File Offset: 0x002B31D9
		[Obsolete("Use the SPFarm.Create method that takes a passphrase.", false)]
		public static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, string farmUser, string farmPassword)
		{
			return SPFarm.Create(configurationDatabase, null, IdentityType.SpecificUser, farmUser, SPSecureString.FromString(farmPassword));
		}

		// Token: 0x06005AB8 RID: 23224 RVA: 0x002B4FEC File Offset: 0x002B31EC
		private static bool SetupTypeIsCleanInstall()
		{
			if (-1 == SPFarm.s_SetupTypeIsCleanInstall)
			{
				SPFarm.s_SetupTypeIsCleanInstall = 0;
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS"))
				{
					string text = registryKey.GetValue("SetupTypeBackup") as string;
					if (text != null && Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, "CLEAN_INSTALL"))
					{
						SPFarm.s_SetupTypeIsCleanInstall = 1;
					}
				}
			}
			return 1 == SPFarm.s_SetupTypeIsCleanInstall;
		}

		// Token: 0x06005AB9 RID: 23225 RVA: 0x002B506C File Offset: 0x002B326C
		[Obsolete("Use the SPFarm.Create method that takes a passphrase.", false)]
		internal static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, IdentityType identityType, string farmUser, SecureString farmPassword)
		{
			return SPFarm.Create(configurationDatabase, administrationContentDatabase, identityType, farmUser, farmPassword, farmPassword);
		}

		// Token: 0x06005ABA RID: 23226 RVA: 0x002B507B File Offset: 0x002B327B
		internal static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, IdentityType identityType, string farmUser, SecureString farmPassword, SecureString masterPassphrase)
		{
			return SPFarm.Create(configurationDatabase, administrationContentDatabase, null, null, identityType, farmUser, farmPassword, masterPassphrase);
		}

		// Token: 0x06005ABB RID: 23227 RVA: 0x002B508C File Offset: 0x002B328C
		internal static SPFarm Create(SqlConnectionStringBuilder configurationDatabase, SqlConnectionStringBuilder administrationContentDatabase, SqlConnectionStringBuilder siteMapDatabase, SqlConnectionStringBuilder timerServiceDatabase, IdentityType identityType, string farmUser, SecureString farmPassword, SecureString masterPassphrase)
		{
			SPFarm spfarm2;
			using (new SPMonitoredScope("SPFarm.Create", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				SPFarmFactory spfarmFactory = new SPFarmFactory
				{
					ConfigurationDatabase = configurationDatabase,
					AdministrationContentDatabase = administrationContentDatabase,
					SiteMapDatabase = siteMapDatabase,
					TimerServiceDatabase = timerServiceDatabase,
					IdentityType = identityType,
					FarmUser = farmUser,
					FarmPassword = farmPassword,
					MasterPassphrase = masterPassphrase
				};
				SPFarm spfarm = spfarmFactory.Create();
				SPFarm.isNewFarm = true;
				spfarm2 = spfarm;
			}
			return spfarm2;
		}

		// Token: 0x06005ABC RID: 23228 RVA: 0x002B512C File Offset: 0x002B332C
		private static void ProcessAssemblyRedirectPolicyFiles(bool add)
		{
			string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("policy");
			Publish publish = new Publish();
			foreach (string text in Directory.GetFiles(currentGenericSetupPath))
			{
				if (Path.GetExtension(text).ToUpperInvariant() == ".DLL" && Path.GetFileName(text).ToUpperInvariant().StartsWith("POLICY.", StringComparison.Ordinal))
				{
					ULS.SendTraceTag(1701997881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PolicyFilePath: {0}", new object[] { text });
					if (add)
					{
						publish.GacInstall(text);
					}
					else
					{
						try
						{
							publish.GacRemove(text);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1731475066U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error encountered while uninstalling assembly {0}, Exception {1}", new object[]
							{
								text,
								ex.ToString()
							});
						}
					}
				}
			}
		}

		// Token: 0x06005ABD RID: 23229 RVA: 0x002B5220 File Offset: 0x002B3420
		public void Join()
		{
			this.Join(false, new SPServerRole?(SPServerRole.Custom));
		}

		// Token: 0x06005ABE RID: 23230 RVA: 0x002B5230 File Offset: 0x002B3430
		public void Join(bool skipRegisterAsDistributedCacheHost, SPServerRole? serverRole)
		{
			ULS.SendTraceTag(8226460U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Joining the farm.");
			if (SPFarm.s_FarmJoinMutex == null)
			{
				SPFarm.s_FarmJoinMutex = new Mutex(false, "Global\\SPFarmJoinLock");
			}
			if (!SPFarm.s_FarmJoinMutex.WaitOne(0))
			{
				throw new InvalidOperationException("There is another SPFarm.Join in process. Only one SPFarm.Join can run on the system at the same time");
			}
			SPUnattendFarmJoinHandler.Initialize(this);
			this.OnPreFarmJoin();
			try
			{
				if (!SPKillSwitch.IsActivated(SPFarm.s_SPEED_SPFarm_nullChildScopeReferencesDuringJoinKillSwitch, "2016/06/23", "nullChildScopeReferencesDuringJoinKillSwitch"))
				{
					SPMonitoredScope.SetNullChildrenReferencesOnDispose(true);
				}
				using (new SPMonitoredScope("SPFarm.Join"))
				{
					if (this.Status != SPObjectStatus.Online)
					{
						throw new InvalidOperationException(SPResource.GetString("FarmNotCreatedYet", new object[0]));
					}
					SPTracingServiceInstance.StaticStart();
					try
					{
						if (SPFarm.Joined)
						{
							SPFarm.Local.Unjoin();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943219045U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An exception occurred while unjoining an old farm before joining to a new one.  SharePoint will attempt to continue joining the new farm.  Exception message: " + ex.ToString());
					}
					SPServer.EnsureLocalSecurityGroups();
					SPServer.StaticProvision(base.ConfigurationDatabase);
					try
					{
						this.EnsureCurrentServerProductsMatchFarmProducts();
					}
					catch (SPException ex2)
					{
						StringBuilder stringBuilder = new StringBuilder(SPResource.GetString("MismatchedProductsOnFarmJoin", new object[0]));
						stringBuilder.Append("\n\n");
						stringBuilder.Append(ex2.Message);
						throw new InvalidOperationException(stringBuilder.ToString());
					}
					try
					{
						AntimalwareScanFeatureReceiver.EnsureGlobalConfiguration();
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(507094494U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "An exception occurred while ensuring sprequestfilteringmodule is added to ApplicationHost.config. SharePoint will attempt to continue joining the new farm.  Exception message: " + ex3.ToString());
					}
					serverRole = this.ValidateAndEnforceServerRole(serverRole);
					try
					{
						SPConfigurationDatabase.RegistryConnectionString = base.ConfigurationDatabase.DatabaseConnectionString;
						SPConfigurationDatabase.RegistryId = base.ConfigurationDatabase.Id;
						if (base.ConfigurationDatabase != null)
						{
							ULS.SendTraceTag(8226461U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFarm.Join : ConfigurationDatabase Id is {0}", new object[] { base.ConfigurationDatabase.Id });
						}
						SPFarm.RegistryEncodedFarmId = this.EncodedFarmId;
						SPServer spserver = null;
						if (SPServer.RegistryServerId == Guid.Empty || (spserver = this.Servers[SPServer.RegistryServerId]) == null)
						{
							foreach (SPServer spserver2 in this.Servers)
							{
								if (SPServer.IsLocalAddress(spserver2.Address, true))
								{
									spserver = spserver2;
									break;
								}
							}
							if (spserver == null)
							{
								Guid guid = Guid.NewGuid();
								spserver = new SPServer(Environment.MachineName, this, guid);
							}
							SPServerRoleManager spserverRoleManager = new SPServerRoleManager(spserver);
							spserverRoleManager.EnsureServerRole(serverRole.Value, true);
							SPServer.RegistryServerId = spserver.Id;
							SPServer.RegistryEncodedServerId = spserver.EncodedServerId;
						}
						else
						{
							SPServerRoleManager spserverRoleManager2 = new SPServerRoleManager(spserver);
							spserverRoleManager2.EnsureServerRole(serverRole.Value, false);
						}
						SPProcessIdentity processIdentity = this.TimerService.ProcessIdentity;
						if (!this.ExistingPassphraseKeyIsValid)
						{
							if (this.m_rgbMasterKey != null)
							{
								SPCredentialManager.CleanupMasterKey();
								SPCredentialManager.SetMasterKey(this.m_rgbMasterKey);
							}
							else
							{
								if (this.m_SecureStringPassphrase != null || SPCredentialManager.MasterKey == null)
								{
									SPCredentialManager.CleanupMasterKey();
									SPCredentialManager.CreateMasterKey(true, this.m_SecureStringPassphrase);
								}
								this.OnMasterPassphraseUpdate();
							}
						}
						if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && SPConfigurationDatabase.Local != null && base.PersistedStoreProvider.ConfigurationDatabase != SPConfigurationDatabase.Local)
						{
							base.PersistedStoreProvider = SPConfigurationDatabase.Local;
						}
						using (new SPMonitoredScope("Clearing SharePoint certificate store"))
						{
							SPCertificateAuthority.ClearSharePointCertificateStore();
						}
						using (new SPMonitoredScope("Ensuring certificate authority"))
						{
							SPCertificateAuthority spcertificateAuthority = SPCertificateAuthority.EnsureLocal(this);
							if (SPObjectStatus.Disabled == spcertificateAuthority.Status)
							{
								spcertificateAuthority.Provision();
							}
						}
						using (new SPMonitoredScope("Ensuring trusted root authority manager"))
						{
							SPTrustedRootAuthorityManager sptrustedRootAuthorityManager = SPTrustedRootAuthorityManager.EnsureLocal(this);
							if (SPObjectStatus.Disabled == sptrustedRootAuthorityManager.Status)
							{
								sptrustedRootAuthorityManager.Provision();
							}
						}
						SPServiceApplicationProxyGroup.EnsureDefault(this);
						SPWebServiceInstance spwebServiceInstance = new SPWebServiceInstance(string.Empty, spserver, SPWebService.ContentService);
						spwebServiceInstance.Status = SPObjectStatus.Provisioning;
						spserver.ServiceInstances.Ensure(spwebServiceInstance);
						this.AddAdministrationGroupMembersToWorkerProcessGroup();
						SPServer.SetMemberInLocalFarmAdministrationGroup(processIdentity.Username);
						SPWebServiceInstance spwebServiceInstance2 = new SPWebServiceInstance(SPConstants.AdminObjectName, spserver, SPWebService.AdministrationService);
						spwebServiceInstance2.Status = SPObjectStatus.Disabled;
						spserver.ServiceInstances.Ensure(spwebServiceInstance2);
						SPAdministrationServiceInstance spadministrationServiceInstance = new SPAdministrationServiceInstance(string.Empty, spserver, this.AdministrationService);
						spadministrationServiceInstance.Status = ((spserver.Role == SPServerRole.SingleServer) ? SPObjectStatus.Disabled : SPObjectStatus.Online);
						spserver.ServiceInstances.Ensure(spadministrationServiceInstance);
						if (!SPManager.PeekIsUpgradeRunning())
						{
							spwebServiceInstance.Provision();
						}
						if (spserver.Role != SPServerRole.SingleServer)
						{
							spadministrationServiceInstance.AutoStart();
							spadministrationServiceInstance.Start();
							try
							{
								ULS.SendTraceTag(946824760U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting the IIS static file Etag seed.");
								SPFarm.Request.SeedEtag();
								ULS.SendTraceTag(946824761U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The IIS static file Etag seed was set successfully.");
							}
							catch (Exception ex4)
							{
								ULS.SendTraceTag(946824801U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An error occured while setting the IIS static file Etag seed.  Static files may be not be cached by the browser correctly if there is more than one web front end in the farm. The error contained the following message: {0}", new object[] { ex4.Message });
							}
						}
						SPSolution.DeployApplicationServerSolutions(SPFarm.Local, spserver.Role);
						SPProductVersionJobDefinition.NeedToCreateJob = false;
						SPTimerServiceInstance sptimerServiceInstance = new SPTimerServiceInstance(string.Empty, spserver, this.TimerService);
						sptimerServiceInstance.Status = SPObjectStatus.Provisioning;
						spserver.ServiceInstances.Ensure(sptimerServiceInstance);
						sptimerServiceInstance.Provision();
						SPWindowsServiceInstance.Enable(SPConstants.TimerServiceName, true);
						if (this.StartTimerOnJoin)
						{
							sptimerServiceInstance.Start();
						}
						SPWorkflowTimerServiceInstance.Ensure();
						ULS.SendTraceTag(1635282999U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensuring UserCodeServiceInstance.");
						SPUserCodeServiceInstance.EnsureServiceInstance(this, spserver, spserver.Role);
						ULS.SendTraceTag(1635283000U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensured UserCodeServiceInstance.");
						SPIncomingEmailServiceInstance spincomingEmailServiceInstance = new SPIncomingEmailServiceInstance(string.Empty, spserver, this.Services.GetValue<SPIncomingEmailService>(string.Empty));
						spincomingEmailServiceInstance.Status = SPObjectStatus.Online;
						spserver.ServiceInstances.Ensure(spincomingEmailServiceInstance);
						SPUsageServiceInstance spusageServiceInstance = new SPUsageServiceInstance(spserver, this.Services.GetValue<SPUsageService>(SPConstants.DefaultLocalObjectName));
						spserver.ServiceInstances.Ensure(spusageServiceInstance);
						spusageServiceInstance.Provision();
						SPSecurityTokenServiceInstance spsecurityTokenServiceInstance = new SPSecurityTokenServiceInstance(spserver, this.Services.GetValue<SPSecurityTokenService>("SecurityTokenService"));
						spserver.ServiceInstances.Ensure(spsecurityTokenServiceInstance);
						spsecurityTokenServiceInstance.Provision();
						SPTopologyWebServiceInstance sptopologyWebServiceInstance = new SPTopologyWebServiceInstance(SPConstants.DefaultLocalObjectName, spserver, this.Services.GetValue<SPTopologyWebService>(SPConstants.DefaultLocalObjectName));
						spserver.ServiceInstances.Ensure(sptopologyWebServiceInstance);
						sptopologyWebServiceInstance.Provision();
						SPTracingServiceInstance sptracingServiceInstance = new SPTracingServiceInstance(SPConstants.DefaultLocalObjectName, spserver, this.Services.GetValue<SPTracingService>(SPConstants.TraceServiceName));
						spserver.ServiceInstances.Ensure(sptracingServiceInstance);
						sptracingServiceInstance.Provision();
						if (HelpCollectionManager.CreateHelpCollectionJobDuringSetup)
						{
							SPHelpMerge sphelpMerge = new SPHelpMerge(37, 3001);
							sphelpMerge.InstallAllHelpCollections(null, null, false, (uint)SPGlobal.ServerCulture.LCID, true, true, true);
						}
						else
						{
							ULS.SendTraceTag(1718904115U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "Skipping Help Collection Installation timer job creation. We found a registry key that disables Help Collection Install timer job creation during setup ({0} has value '0')", new object[] { SPUtilityInternal.VKEY_FPSEVer + "\\WSS\\CreateHelpCollectionJobDuringSetup" });
						}
						SPDiagnosticsService spdiagnosticsService = SPDiagnosticsService.LocalToFarm(this);
						if (spdiagnosticsService != null)
						{
							if (SPFarm.SetupTypeIsCleanInstall())
							{
								spdiagnosticsService.Provision();
							}
							spdiagnosticsService.CreateWatsonOptInJob(spserver);
						}
						try
						{
							ULS.SendTraceTag(8754977U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Farm.Join: Checking ConfigDb Server id.");
							if (base.ConfigurationDatabase.Server.Id == spserver.Id)
							{
								SPDatabaseServiceInstance serviceInstance = base.ConfigurationDatabase.ServiceInstance;
								if (serviceInstance != null)
								{
									serviceInstance.Provision();
								}
							}
						}
						catch
						{
							string text = string.Empty;
							if (base.ConfigurationDatabase == null)
							{
								text = "ConfigurationDatabase is null";
							}
							else if (base.ConfigurationDatabase.Server == null)
							{
								text = "ConfigurationDatabase.Server is null";
							}
							ULS.SendTraceTag(8246466U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFarm.Join: Exception when try to fetch information of ConfigurationDatabase. {0}", new object[] { text });
							throw;
						}
						if (this.InitializationSettings != null && this.InitializationSettings.ContainsKey("DoNotGacPolicyFiles"))
						{
							bool value = this.InitializationSettings.GetValue<bool>("DoNotGacPolicyFiles");
							if (value)
							{
								ULS.SendTraceTag(5282016U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping GACing policy files for spo case");
							}
						}
						else
						{
							SPFarm.ProcessAssemblyRedirectPolicyFiles(true);
							ULS.SendTraceTag(5282017U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "GACing policy files for non spo case");
						}
						SPServerProductInfo.UpdateProductInfoInDatabase(spserver.Id);
						base.ConfigurationDatabase.AddShellAccessRoleAdminDB(processIdentity.Username);
						using (new SPMonitoredScope("Provision web service application pools"))
						{
							SPIisWebServiceSettings @default = SPIisWebServiceSettings.Default;
							if (null != @default)
							{
								try
								{
									@default.ProvisionLocalApplicationPools(SPIisWebServiceApplicationPoolProvisioningOptions.UpdateOnly);
								}
								catch (Exception ex5)
								{
									ULS.SendTraceTag(1731685683U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "A failure occurred while provisioning a SharePoint web service application pool: {0}", new object[] { ex5.ToString() });
								}
							}
						}
						SPDistributedCacheClusterConfigHelper.EnsureCustomProviderSettingsToRegistry();
						if (SPDistributedCacheServiceInstance.ShouldRegisterAsDistributedCacheHost(skipRegisterAsDistributedCacheHost, serverRole))
						{
							if (SPDistributedCacheClusterConfigHelper.IsVelocityInstalled)
							{
								using (new SPMonitoredScope("Creating SPDistributedCacheServiceInstance."))
								{
									try
									{
										this.EnsureSPDistributedCacheService();
										string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.System);
										string text2 = folderPath + "\\WindowsPowerShell\\v1.0\\powershell.exe.config";
										SPDistributedCacheClusterConfigHelper.FixIRIParsingSettings(text2);
										text2 = folderPath + "\\wsmprovhost.exe.config";
										SPDistributedCacheClusterConfigHelper.FixIRIParsingSettings(text2);
										SPDistributedCacheServiceInstance spdistributedCacheServiceInstance = spserver.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>(string.Empty);
										if (spdistributedCacheServiceInstance == null)
										{
											spdistributedCacheServiceInstance = new SPDistributedCacheServiceInstance(SPServer.Local.Name.ToUpperInvariant(), string.Empty, spserver, this.Services.GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName));
										}
										spserver.ServiceInstances.Ensure(spdistributedCacheServiceInstance);
										spdistributedCacheServiceInstance.SetCredentials();
										spdistributedCacheServiceInstance.EnsureCacheHost(0);
										spdistributedCacheServiceInstance.Provision();
										SPDistributedCacheClusterConfigHelper.GrantAccessToClientAccount(SPConstants.AdminWorkerProcessGroupName);
										SPDistributedCacheClusterConfigHelper.GrantAccessToClientAccount(SPConstants.WorkerProcessGroupName);
										ULS.SendTraceTag(131230U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Successfully created and configured SPDistributedCacheServiceInstance.");
									}
									catch (Exception ex6)
									{
										ULS.SendTraceTag(131231U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred while creating and configuring SPDistributedCacheServiceInstance. Exception {0}.", new object[] { ex6.ToString() });
									}
									goto IL_09FD;
								}
							}
							ULS.SendTraceTag(909856U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "WARNING AppFabric 1.1 for Windows Server is not installed. Please install the AppFabric 1.1 for Windows Server and rerun the psconfig.");
						}
						IL_09FD:
						using (new SPMonitoredScope("Creating SPRequestManagementServiceInstance."))
						{
							ULS.SendTraceTag(1120152U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Creating SPRequestManagementServiceInstance.");
							SPRequestManagementServiceInstance sprequestManagementServiceInstance = new SPRequestManagementServiceInstance(SPConstants.DefaultLocalObjectName, spserver, this.Services.GetValue<SPRequestManagementService>());
							spserver.ServiceInstances.Ensure(sprequestManagementServiceInstance);
						}
						this.OnPostFarmJoin(spserver);
						if (this.InitializationSettings.IsEnabled)
						{
							SPServiceFactory spserviceFactory = new SPServiceFactory();
							spserviceFactory.InstallServiceInstances(false);
							SPMonitoredScope spmonitoredScope9;
							SPMonitoredScope spmonitoredScope8 = (spmonitoredScope9 = new SPMonitoredScope("Installing Service Application Proxies", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
							{
								new SPSqlQueryCounter(),
								new SPCPUCycleCounter()
							}));
							try
							{
								spserviceFactory.InstallServiceProxies(false);
							}
							finally
							{
								if (spmonitoredScope9 != null)
								{
									((IDisposable)spmonitoredScope9).Dispose();
								}
							}
							SPExecutionTimeCounter monitor = spmonitoredScope8.GetMonitor<SPExecutionTimeCounter>();
							SPCPUCycleCounter monitor2 = spmonitoredScope8.GetMonitor<SPCPUCycleCounter>();
							SPSqlQueryCounter monitor3 = spmonitoredScope8.GetMonitor<SPSqlQueryCounter>();
							ULS.SendTraceTag(5002440U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating service application proxies took: {0} sec, {1} CPU ticks, {2} SQL queries, {3} SQL duration.", new object[]
							{
								monitor.ElapsedTime.TotalSeconds,
								monitor2.Value,
								monitor3.TotalQueryCount,
								monitor3.TotalDuration
							});
						}
						if (SPFarm.isNewFarm)
						{
							SPFarm.isNewFarm = false;
							SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.ConfigurationDatabase.New", this.DisplayName, null);
						}
						Dictionary<string, string> dictionary = new Dictionary<string, string>
						{
							{ "FarmName", this.DisplayName },
							{
								"ServerRole",
								Convert.ToString(serverRole)
							}
						};
						SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.Server.Add", Environment.MachineName, dictionary);
					}
					catch (Exception ex7)
					{
						ULS.SendTraceTag(2482782U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Joining Farm failed. The exception type is {0} The exception is {1} StackTrace is {2}", new object[]
						{
							ex7.GetType().ToString(),
							ex7.Message,
							ex7.StackTrace
						});
						for (Exception ex8 = ex7.InnerException; ex8 != null; ex8 = ex8.InnerException)
						{
							string text3 = string.Format("Inner exception information for the above exception during farm.join: Exception type: {0}, Exception message {1}, Call stack: {2}", ex8.GetType().ToString(), ex8.Message, ex8.StackTrace);
							ULS.SendTraceTag(8246467U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text3);
						}
						if (!SPManager.PeekIsUpgradeRunning())
						{
							this.Unjoin();
						}
						throw;
					}
				}
			}
			finally
			{
				SPFarm.s_FarmJoinMutex.ReleaseMutex();
				if (!SPKillSwitch.IsActivated(SPFarm.s_SPEED_SPFarm_nullChildScopeReferencesDuringJoinKillSwitch, "2016/06/23", "nullChildScopeReferencesDuringJoin"))
				{
					SPMonitoredScope.SetNullChildrenReferencesOnDispose(false);
				}
			}
		}

		// Token: 0x06005ABF RID: 23231 RVA: 0x002B6078 File Offset: 0x002B4278
		public void Unjoin()
		{
			using (new SPMonitoredScope("SPFarm.Unjoin"))
			{
				try
				{
					ULS.SendTraceTag(943219048U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unjoining the farm.");
					SPSolution.RetractSolutions(this);
					Guid registryServerId = SPServer.RegistryServerId;
					SPServer spserver = null;
					if (registryServerId != Guid.Empty)
					{
						spserver = (SPServer)base.ConfigurationDatabase.GetObject(registryServerId);
						if (spserver != null)
						{
							spserver.Unprovision();
							spserver.Delete();
						}
					}
					if (this.FarmJoining != null)
					{
						foreach (EventHandler<SPFarmJoinEventArgs> eventHandler in this.FarmJoining.GetInvocationList())
						{
							this.FarmJoining -= eventHandler;
						}
					}
					if (this.FarmJoined != null)
					{
						foreach (EventHandler<SPFarmJoinEventArgs> eventHandler2 in this.FarmJoined.GetInvocationList())
						{
							this.FarmJoined -= eventHandler2;
						}
					}
					if (this.InitializationSettings != null && this.InitializationSettings.ContainsKey("DoNotGacPolicyFiles"))
					{
						bool value = this.InitializationSettings.GetValue<bool>("DoNotGacPolicyFiles");
						if (value)
						{
							ULS.SendTraceTag(5282018U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping unGACing policy files for spo case");
						}
					}
					else
					{
						SPFarm.ProcessAssemblyRedirectPolicyFiles(false);
						ULS.SendTraceTag(5282019U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "UnGACing policy files for non spo case");
					}
					ULS.SendTraceTag(943219049U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The farm was unjoined successfully.");
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.Server.Remove", (spserver != null) ? spserver.DisplayName : Environment.MachineName, null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943219050U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error was encountered while unjoining the farm: {0}", new object[] { ex.ToString() });
				}
				try
				{
					ULS.SendTraceTag(17945950U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Flushing the config cache on farm unjoin.");
					base.ConfigurationDatabase.InvalidateConfigCache(false);
					ULS.SendTraceTag(17945951U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Successfully flushed the config cache on farm unjoin.");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(17945952U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The following error was encountered while flushing the config cache while unjoining the farm: {0}", new object[] { ex2.ToString() });
				}
				SPServer.StaticUnprovision();
				ULS.FlushTrace();
			}
		}

		// Token: 0x06005AC0 RID: 23232 RVA: 0x002B62F8 File Offset: 0x002B44F8
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual void Migrate()
		{
		}

		// Token: 0x06005AC1 RID: 23233 RVA: 0x002B62FA File Offset: 0x002B44FA
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual void Migrate(bool includeChildren)
		{
		}

		// Token: 0x06005AC2 RID: 23234 RVA: 0x002B62FC File Offset: 0x002B44FC
		public void MigrateUserAccount(string oldLogin, string newLogin, bool enforceSidHistory)
		{
			this.MigrateUserAccount(Guid.Empty, oldLogin, newLogin, enforceSidHistory);
		}

		// Token: 0x06005AC3 RID: 23235 RVA: 0x002B630C File Offset: 0x002B450C
		public void MigrateUserAccount(Guid subscriptionId, string oldLogin, string newLogin, bool enforceSidHistory)
		{
			using (new SPADOperationsScope(true))
			{
				this.MigrateUserOrGroup(subscriptionId, oldLogin, newLogin, true, enforceSidHistory, null);
			}
		}

		// Token: 0x06005AC4 RID: 23236 RVA: 0x002B6354 File Offset: 0x002B4554
		public void MigrateUserAccount(Guid subscriptionId, string oldLogin, string newLogin, bool enforceSidHistory, Guid contentDatabaseId)
		{
			using (new SPADOperationsScope(true))
			{
				this.MigrateUserOrGroup(subscriptionId, oldLogin, newLogin, true, enforceSidHistory, new Guid?(contentDatabaseId));
			}
		}

		// Token: 0x06005AC5 RID: 23237 RVA: 0x002B6398 File Offset: 0x002B4598
		public void MigrateGroup(string oldLogin, string newLogin)
		{
			this.MigrateUserOrGroup(Guid.Empty, oldLogin, newLogin, false, false, null);
		}

		// Token: 0x06005AC6 RID: 23238 RVA: 0x002B63C0 File Offset: 0x002B45C0
		private void MigrateUserOrGroup(Guid subscriptionId, string oldLogin, string newLogin, bool usersOnly, bool enforceSidHistory, Guid? contentDatabaseId)
		{
			if (subscriptionId == SPServiceApplicationUtilities.DefaultPartitionId)
			{
				subscriptionId = Guid.Empty;
			}
			bool flag = !string.IsNullOrEmpty(Microsoft.SharePoint.Utilities.SPUtility.GetProviderName(newLogin)) || !string.IsNullOrEmpty(Microsoft.SharePoint.Utilities.SPUtility.GetProviderName(oldLogin));
			bool flag2 = false;
			if (subscriptionId != Guid.Empty && flag && SPClaimProviderManager.IsEncodedClaim(newLogin))
			{
				SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(newLogin);
				SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
				flag2 = issuerType != SPOriginalIssuerType.Windows;
			}
			if (flag && enforceSidHistory && !flag2)
			{
				ULS.SendTraceTag(16798592U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The claims auth mode does not support sid history so throwing.");
				throw new SPException(SPResource.GetString("MigrateUserNoFormsSIDHistory", new object[0]));
			}
			bool flag3 = false;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, Guid> dictionary2 = new Dictionary<string, Guid>();
			this.GetDatabaseInformationForUserOrGroupMigrate(subscriptionId, dictionary, dictionary2, contentDatabaseId);
			string userKeyForUserOrGroupMigrate = this.GetUserKeyForUserOrGroupMigrate(subscriptionId, newLogin);
			byte[] array;
			string text;
			byte[] array2;
			Guid[] array3;
			List<byte[]> list;
			this.SelectSitesAndUserInfoForUserOrGroupMigrate(subscriptionId, usersOnly, enforceSidHistory, flag, flag2, dictionary, dictionary2, oldLogin, out array, newLogin, out text, userKeyForUserOrGroupMigrate, out array2, out array3, out list);
			this.MigrateUserOrGroupInSites(array3, oldLogin, array, text, array2, ref flag3);
			this.MigrateUserOrGroupInWebApplications(oldLogin, list, newLogin, array2, ref flag3);
			this.MigrateUserOrGroupInServices(subscriptionId, usersOnly, oldLogin, list, newLogin, array2, ref flag3);
			this.MigrateUserOrGroupForThirdParties(usersOnly, enforceSidHistory, oldLogin, newLogin, ref flag3);
			if (!flag3)
			{
				ULS.SendTraceTag(16798593U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "There were no users to migrate matching the oldLogin so throwing. OldLogin: '{0}'.", new object[] { oldLogin });
				throw new SPException(SPResource.GetString("MigrateUserNoMatches", new object[0]));
			}
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>
			{
				{ "OldLogin", oldLogin },
				{ "NewLogin", newLogin },
				{
					"EnforceSidHistory",
					Convert.ToString(enforceSidHistory)
				}
			};
			if (usersOnly)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Move", oldLogin, dictionary3);
				return;
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.Group.Move", oldLogin, dictionary3);
		}

		// Token: 0x06005AC7 RID: 23239 RVA: 0x002B658C File Offset: 0x002B478C
		private void GetDatabaseInformationForUserOrGroupMigrate(Guid subscriptionId, Dictionary<string, string> contentDsns, Dictionary<string, Guid> contentIds, Guid? contentDatabaseId)
		{
			ISet<Guid> set = null;
			if (subscriptionId != Guid.Empty)
			{
				set = new HashSet<Guid>();
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
					if (internalSiteMapProviderDatabase is SPSiteMapDatabase)
					{
						spsqlCommand.SetQuery("SELECT DISTINCT DatabaseId FROM dbo.SiteMapVisible WITH (NOLOCK) WHERE SubscriptionId = @SubscriptionId AND FarmId = @FarmId");
						spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = subscriptionId;
						spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = SPFarm.Local.Id;
					}
					else
					{
						spsqlCommand.SetQuery("SELECT DISTINCT DatabaseId FROM dbo.SiteMapVisible WITH (NOLOCK) WHERE SubscriptionId = @SubscriptionId");
						spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = subscriptionId;
					}
					using (SqlDataReader sqlDataReader = internalSiteMapProviderDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							set.Add(sqlDataReader.GetGuid(0));
						}
					}
				}
			}
			if (set != null && contentDatabaseId != null)
			{
				if (set.Contains(contentDatabaseId.Value))
				{
					ULS.SendTraceTag(16848469U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigrateUserAccount filtered to ContentDB [{0}] for SubscriptionId [{1}]", new object[]
					{
						contentDatabaseId.ToString(),
						subscriptionId.ToString()
					});
					set.Clear();
					set.Add(contentDatabaseId.Value);
				}
				else
				{
					ULS.SendTraceTag(16848470U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "MigrateUserAccount filtering to ContentDB [{0}] for SubscriptionId [{1}] resulted in empty list", new object[]
					{
						contentDatabaseId.ToString(),
						subscriptionId.ToString()
					});
					set.Clear();
				}
			}
			SPWebService.ContentService.GetContentDatabaseInfo(contentDsns, contentIds, set);
			SPWebService.AdministrationService.GetContentDatabaseInfo(contentDsns, contentIds, set);
		}

		// Token: 0x06005AC8 RID: 23240 RVA: 0x002B6780 File Offset: 0x002B4980
		private string GetUserKeyForUserOrGroupMigrate(Guid subscriptionId, string newLogin)
		{
			string text = null;
			if (Microsoft.SharePoint.Utilities.SPUtility.IsWindowsNT4StyleAccountName(newLogin))
			{
				ULS.SendTraceTag(16798594U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "The newLogin is a windows legacy account. NewLogin: '{0}'.", new object[] { newLogin });
				text = newLogin;
			}
			else
			{
				using (SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(subscriptionId), null))
				{
					try
					{
						text = Microsoft.SharePoint.Utilities.SPUtility.GetFullUserKeyFromFullName(newLogin);
					}
					catch (Exception ex)
					{
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseEnhancedUserKeyPipelineForMigration))
						{
							throw new SPException(ex.ToString());
						}
						throw;
					}
				}
			}
			return text;
		}

		// Token: 0x06005AC9 RID: 23241 RVA: 0x002B6820 File Offset: 0x002B4A20
		private void SelectSitesAndUserInfoForUserOrGroupMigrate(Guid subscriptionId, bool usersOnly, bool enforceSidHistory, bool nonWindowsAuth, bool isSPO, Dictionary<string, string> contentDsns, Dictionary<string, Guid> contentIds, string oldLogin, out byte[] oldSid, string newLogin, out string normalizedNewLogin, string fullUserKey, out byte[] newSid, out Guid[] siteIds, out List<byte[]> allowedOldSids)
		{
			object obj = new string[contentDsns.Count];
			object obj2 = new Guid[contentIds.Count];
			contentDsns.Values.CopyTo((string[])obj, 0);
			contentIds.Values.CopyTo((Guid[])obj2, 0);
			siteIds = null;
			allowedOldSids = null;
			object obj3;
			object obj4;
			using (SPRequest request = SPFarm.Request)
			{
				request.SelectSitesAndUserInfoForMigration(ref obj, ref obj2, oldLogin, newLogin, fullUserKey, enforceSidHistory, subscriptionId, out normalizedNewLogin, out oldSid, out newSid, out obj3, out obj4);
			}
			if (!nonWindowsAuth)
			{
				bool flag = !SPUserUtility.SidIsUser(newSid);
				if ((usersOnly && flag) || (!usersOnly && !flag))
				{
					ULS.SendTraceTag(16798595U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The migration does not match the migration type so throwing. UsersOnly: '{0}', MigratingToGroup: '{1}'.", new object[] { usersOnly, flag });
					throw new InvalidOperationException();
				}
			}
			siteIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(obj4);
			string[] array = (string[])obj3;
			if (enforceSidHistory)
			{
				allowedOldSids = new List<byte[]>();
				if (!isSPO && array != null)
				{
					foreach (string text in array)
					{
						byte[] array3 = Microsoft.SharePoint.Utilities.SPUtility.HexStringToByteArray(text);
						allowedOldSids.Add(array3);
					}
					return;
				}
				oldSid = newSid;
				allowedOldSids.Add(oldSid);
			}
		}

		// Token: 0x06005ACA RID: 23242 RVA: 0x002B6978 File Offset: 0x002B4B78
		private void MigrateUserOrGroupInSites(Guid[] siteIds, string oldLogin, byte[] oldSid, string normalizedNewLogin, byte[] newSid, ref bool hadMigratedUsers)
		{
			int i = 0;
			while (i < siteIds.Length)
			{
				Guid guid = siteIds[i];
				SPSite spsite = null;
				try
				{
					spsite = new SPSite(guid);
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(2410496U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "MigrateUser failed to load site with id={0}:\n{1}", new object[]
					{
						guid,
						ex.ToString()
					});
					goto IL_00B0;
				}
				goto Block_2;
				IL_00B0:
				i++;
				continue;
				Block_2:
				try
				{
					if (spsite.MigrateUser(oldLogin, oldSid, normalizedNewLogin, newSid))
					{
						hadMigratedUsers = true;
					}
				}
				catch (SPException ex2)
				{
					ULS.SendTraceTag(1650537271U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "MigrateUser failed on site {0}:\n{1}", new object[]
					{
						spsite.Url,
						ex2.ToString()
					});
				}
				finally
				{
					spsite.Dispose();
				}
				goto IL_00B0;
			}
		}

		// Token: 0x06005ACB RID: 23243 RVA: 0x002B6A70 File Offset: 0x002B4C70
		private void MigrateUserOrGroupInWebApplications(string oldLogin, List<byte[]> allowedOldSids, string newLogin, byte[] newSid, ref bool hadMigratedUsers)
		{
			foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
			{
				SPWebApplication spwebApplication2 = spwebApplication;
				if (null != spwebApplication2 && spwebApplication2.MigratePolicyUser(oldLogin, newLogin, allowedOldSids, newSid))
				{
					hadMigratedUsers = true;
					spwebApplication2.Update();
				}
			}
		}

		// Token: 0x06005ACC RID: 23244 RVA: 0x002B6ADC File Offset: 0x002B4CDC
		private void MigrateUserOrGroupInServices(Guid subscriptionId, bool usersOnly, string oldLogin, List<byte[]> allowedOldSids, string newLogin, byte[] newSid, ref bool hadMigratedUsers)
		{
			foreach (SPService spservice in this.Services)
			{
				if (usersOnly)
				{
					if (spservice.Applications.MigrateUserAccount(subscriptionId, oldLogin, newLogin, allowedOldSids, newSid))
					{
						hadMigratedUsers = true;
					}
				}
				else if (spservice.Applications.MigrateGroupAccount(subscriptionId, oldLogin, newLogin, allowedOldSids, newSid))
				{
					hadMigratedUsers = true;
				}
			}
		}

		// Token: 0x06005ACD RID: 23245 RVA: 0x002B6B5C File Offset: 0x002B4D5C
		private void MigrateUserOrGroupForThirdParties(bool usersOnly, bool enforceSidHistory, string oldLogin, string newLogin, ref bool hadMigratedUsers)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary[oldLogin] = newLogin;
			if (SPFarm.ThirdPartyMigrate(dictionary, enforceSidHistory, usersOnly))
			{
				hadMigratedUsers = true;
			}
		}

		// Token: 0x06005ACE RID: 23246 RVA: 0x002B6B88 File Offset: 0x002B4D88
		private static bool MigrateThirdPartyUsers(SPElementProvider provider, IEnumerable<SPMigrationRecord> migrationRecords, bool enforceSidHistory)
		{
			bool flag = true;
			ISPUserMigrator ispuserMigrator = null;
			foreach (SPUserMigratorElement spuserMigratorElement in provider.QueryForUserMigrators())
			{
				try
				{
					Assembly assembly = Assembly.Load(spuserMigratorElement.Assembly);
					Type type = assembly.GetType(spuserMigratorElement.Class, true);
					ispuserMigrator = Activator.CreateInstance(type) as ISPUserMigrator;
				}
				catch (Exception ex)
				{
					ispuserMigrator = null;
					ULS.SendTraceTag(5325720U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Could not create instace of user migrator. Assembly '{0}' Class '{1}', Feature '{2}' Exception '{3}'", new object[]
					{
						spuserMigratorElement.Assembly,
						spuserMigratorElement.Class,
						spuserMigratorElement.FeatureDefinition.Id,
						ex
					});
				}
				if (ispuserMigrator == null)
				{
					ULS.SendTraceTag(5325721U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Feature is not a user migrator. Assembly '{0}' Class '{1}' Feature '{2}'", new object[]
					{
						spuserMigratorElement.Assembly,
						spuserMigratorElement.Class,
						spuserMigratorElement.FeatureDefinition.Id
					});
				}
				else
				{
					foreach (SPMigrationRecord spmigrationRecord in migrationRecords)
					{
						if (!spmigrationRecord.IsGroup && !ispuserMigrator.MigrateUserAccount(spmigrationRecord.Name, spmigrationRecord.MigratedName, enforceSidHistory))
						{
							flag = false;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06005ACF RID: 23247 RVA: 0x002B6D40 File Offset: 0x002B4F40
		private static bool MigrateThirdPartyGroups(SPElementProvider provider, IEnumerable<SPMigrationRecord> migrationRecords)
		{
			bool flag = false;
			ISPGroupMigrator ispgroupMigrator = null;
			foreach (SPGroupMigratorElement spgroupMigratorElement in provider.QueryForGroupMigrators())
			{
				try
				{
					Assembly assembly = Assembly.Load(spgroupMigratorElement.Assembly);
					Type type = assembly.GetType(spgroupMigratorElement.Class, true);
					ispgroupMigrator = Activator.CreateInstance(type) as ISPGroupMigrator;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5325722U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Could not create instace of user migrator. Assembly '{0}' Class '{1}', Feature '{2}' Exception '{3}'", new object[]
					{
						spgroupMigratorElement.Assembly,
						spgroupMigratorElement.Class,
						spgroupMigratorElement.FeatureDefinition.Id,
						ex
					});
				}
				if (ispgroupMigrator == null)
				{
					ULS.SendTraceTag(5325723U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Feature is not a group migrator. Assembly '{0}' Class '{1}' Feature '{2}'", new object[]
					{
						spgroupMigratorElement.Assembly,
						spgroupMigratorElement.Class,
						spgroupMigratorElement.FeatureDefinition.Id
					});
				}
				else
				{
					flag = true;
					foreach (SPMigrationRecord spmigrationRecord in migrationRecords)
					{
						if (spmigrationRecord.IsGroup && !ispgroupMigrator.MigrateGroup(spmigrationRecord.Name, spmigrationRecord.MigratedName))
						{
							flag = false;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06005AD0 RID: 23248 RVA: 0x002B6EF8 File Offset: 0x002B50F8
		internal static bool ThirdPartyMigrate(IEnumerable<SPMigrationRecord> migrationRecords, bool enforceSidHistoryIfPossible)
		{
			bool flag = true;
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			if (!SPFarm.MigrateThirdPartyUsers(availableProvider, migrationRecords, enforceSidHistoryIfPossible))
			{
				flag = false;
			}
			if (!SPFarm.MigrateThirdPartyGroups(availableProvider, migrationRecords))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06005AD1 RID: 23249 RVA: 0x002B6F28 File Offset: 0x002B5128
		internal static bool ThirdPartyMigrate(Dictionary<string, string> oldLoginToNewLoginMapping, bool enforceSidHistory, bool usersOnly)
		{
			bool flag = false;
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			if (usersOnly)
			{
				if (SPFarm.MigrateThirdPartyUsers(availableProvider, oldLoginToNewLoginMapping, enforceSidHistory))
				{
					flag = true;
				}
			}
			else if (SPFarm.MigrateThirdPartyGroups(availableProvider, oldLoginToNewLoginMapping))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06005AD2 RID: 23250 RVA: 0x002B6F5C File Offset: 0x002B515C
		private static bool MigrateThirdPartyUsers(SPElementProvider provider, Dictionary<string, string> oldLoginToNewLoginMapping, bool enforceSidHistory)
		{
			List<SPUserMigratorElement> list = provider.QueryForUserMigrators();
			bool flag = false;
			foreach (SPUserMigratorElement spuserMigratorElement in list)
			{
				ISPUserMigrator ispuserMigrator = null;
				Exception ex = null;
				try
				{
					Assembly assembly = Assembly.Load(spuserMigratorElement.Assembly);
					Type type = assembly.GetType(spuserMigratorElement.Class, true);
					ispuserMigrator = Activator.CreateInstance(type) as ISPUserMigrator;
				}
				catch (Exception ex2)
				{
					ex = ex2;
				}
				if (ex != null || ispuserMigrator == null)
				{
					throw new InvalidOperationException(SPResource.GetString("FeatureLoadMigratorAssemblyFailed", new object[]
					{
						spuserMigratorElement.Assembly,
						spuserMigratorElement.Class,
						spuserMigratorElement.FeatureDefinition.Id
					}), ex);
				}
				foreach (string text in oldLoginToNewLoginMapping.Keys)
				{
					string text2 = oldLoginToNewLoginMapping[text];
					if (ispuserMigrator.MigrateUserAccount(text, text2, enforceSidHistory))
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06005AD3 RID: 23251 RVA: 0x002B70A4 File Offset: 0x002B52A4
		private static bool MigrateThirdPartyGroups(SPElementProvider provider, Dictionary<string, string> oldLoginToNewLoginMapping)
		{
			List<SPGroupMigratorElement> list = provider.QueryForGroupMigrators();
			bool flag = false;
			foreach (SPGroupMigratorElement spgroupMigratorElement in list)
			{
				ISPGroupMigrator ispgroupMigrator = null;
				Exception ex = null;
				try
				{
					Assembly assembly = Assembly.Load(spgroupMigratorElement.Assembly);
					Type type = assembly.GetType(spgroupMigratorElement.Class, true);
					ispgroupMigrator = Activator.CreateInstance(type) as ISPGroupMigrator;
				}
				catch (Exception ex2)
				{
					ex = ex2;
				}
				if (ex != null || ispgroupMigrator == null)
				{
					throw new InvalidOperationException(SPResource.GetString("FeatureLoadMigratorAssemblyFailed", new object[]
					{
						spgroupMigratorElement.Assembly,
						spgroupMigratorElement.Class,
						spgroupMigratorElement.FeatureDefinition.Id
					}), ex);
				}
				foreach (string text in oldLoginToNewLoginMapping.Keys)
				{
					string text2 = oldLoginToNewLoginMapping[text];
					if (ispgroupMigrator.MigrateGroup(text, text2))
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06005AD4 RID: 23252 RVA: 0x002B71E8 File Offset: 0x002B53E8
		public static SPFarm Open(SqlConnectionStringBuilder connectionString, SecureString passphrase)
		{
			return SPFarm.Open(connectionString, passphrase, false);
		}

		// Token: 0x06005AD5 RID: 23253 RVA: 0x002B71F4 File Offset: 0x002B53F4
		internal static SPFarm Open(SqlConnectionStringBuilder connectionString, SecureString passphrase, bool autoResolveMissingTypes)
		{
			if (connectionString == null)
			{
				throw new ArgumentNullException("connectionString");
			}
			ULS.SendTraceTag(959734625U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opening the SPFarm, {0}.", new object[] { SqlSession.GetConnectionStringForLogging(connectionString.ToString()) });
			SPConfigurationDatabase spconfigurationDatabase = new SPConfigurationDatabase();
			spconfigurationDatabase.AutoResolveMissingTypes = autoResolveMissingTypes;
			spconfigurationDatabase.Initialize(connectionString, false, true);
			SPFarm farm = spconfigurationDatabase.Farm;
			SPRemoteFarmCacheRefreshJobDefinition spremoteFarmCacheRefreshJobDefinition = SPRemoteFarmCacheRefreshJobDefinition.FindExistingJob(farm);
			if (spremoteFarmCacheRefreshJobDefinition != null)
			{
				ULS.SendTraceTag(959734626U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Loading the cache for the remote SPFarm, {0}.", new object[] { SqlSession.GetConnectionStringForLogging(connectionString.ToString()) });
				spconfigurationDatabase.SetCacheState(true);
			}
			farm.m_SecureStringPassphrase = passphrase;
			if (SPCredentialManager.StoredFarmEncryptionKey == null)
			{
				SPCredentialManager.StoredFarmEncryptionKey = farm.StoredFarmEncryptionKey;
			}
			return farm;
		}

		// Token: 0x06005AD6 RID: 23254 RVA: 0x002B72BD File Offset: 0x002B54BD
		[Obsolete("Use the SPFarm.Open method that takes a passphrase.", false)]
		public static SPFarm Open(SqlConnectionStringBuilder connectionString, string username, SecureString password)
		{
			throw new InvalidOperationException(SPResource.GetString("ObsoleteSPFarmOpen", new object[0]));
		}

		// Token: 0x06005AD7 RID: 23255 RVA: 0x002B72D4 File Offset: 0x002B54D4
		[Obsolete("Use the SPFarm.Open method that takes a passphrase.", false)]
		public static SPFarm Open(SqlConnectionStringBuilder connectionString, string user, string password)
		{
			return SPFarm.Open(connectionString, user, SPSecureString.FromString(password));
		}

		// Token: 0x06005AD8 RID: 23256 RVA: 0x002B72E3 File Offset: 0x002B54E3
		public static SPFarm Open(string connectionString)
		{
			return SPFarm.Open(new SqlConnectionStringBuilder(connectionString), null);
		}

		// Token: 0x06005AD9 RID: 23257 RVA: 0x002B72F4 File Offset: 0x002B54F4
		public SPPersistedObject GetObject(Guid id)
		{
			SPPersistedObject sppersistedObject = base.ConfigurationDatabase.GetObject(id);
			if (null == sppersistedObject)
			{
				for (int i = 15; i >= 14; i--)
				{
					string text = SPFeatureDefinition.BuildFeatureDefintionName(id, i);
					sppersistedObject = base.ConfigurationDatabase.GetObject(text, base.Id, typeof(SPFeatureDefinition));
					if (null != sppersistedObject)
					{
						return sppersistedObject;
					}
				}
			}
			return sppersistedObject;
		}

		// Token: 0x06005ADA RID: 23258 RVA: 0x002B7358 File Offset: 0x002B5558
		internal void ImportObjects(DirectoryInfo dir, SPPersistedObject parent)
		{
			if (!dir.Exists)
			{
				ULS.SendTraceTag(5297309U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Bypassing configuration object import. Import directory not found: {0}", new object[] { dir.FullName });
				return;
			}
			using (new SPMonitoredScope("Importing configuration objects"))
			{
				foreach (FileInfo fileInfo in dir.GetFiles("*.xml"))
				{
					try
					{
						ULS.SendTraceTag(5297310U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Importing Configuration Object from {0}", new object[] { fileInfo.FullName });
						SPPersistedObject sppersistedObject = SPPersistedObject.CreateFromFile(fileInfo, parent);
						sppersistedObject.Update(true);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5297311U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Configuration Object in {0} failed to import successfully {1}", new object[]
						{
							fileInfo.FullName,
							ex.ToString()
						});
					}
				}
			}
		}

		// Token: 0x06005ADB RID: 23259 RVA: 0x002B7468 File Offset: 0x002B5668
		public SPFeatureDefinition GetPersistedFeatureDefinition(Guid featureId, int compatibilityLevel)
		{
			return this.GetPersistedFeatureDefinition(featureId, compatibilityLevel, false);
		}

		// Token: 0x06005ADC RID: 23260 RVA: 0x002B7474 File Offset: 0x002B5674
		public SPFeatureDefinition GetPersistedFeatureDefinition(Guid featureId, int compatibilityLevel, bool fallback)
		{
			if (compatibilityLevel > 15 || compatibilityLevel < 14)
			{
				throw new ArgumentOutOfRangeException("compatibilityLevel");
			}
			string text = SPFeatureDefinition.BuildFeatureDefintionName(featureId, compatibilityLevel);
			SPPersistedObject sppersistedObject = base.ConfigurationDatabase.GetObject(text, base.Id, typeof(SPFeatureDefinition));
			if (null == sppersistedObject && fallback)
			{
				for (int i = compatibilityLevel - 1; i >= 14; i--)
				{
					text = SPFeatureDefinition.BuildFeatureDefintionName(featureId, i);
					sppersistedObject = base.ConfigurationDatabase.GetObject(text, base.Id, typeof(SPFeatureDefinition));
					if (null != sppersistedObject)
					{
						break;
					}
				}
			}
			return sppersistedObject as SPFeatureDefinition;
		}

		// Token: 0x06005ADD RID: 23261 RVA: 0x002B750A File Offset: 0x002B570A
		public void RemoveObsoleteClass(Guid classid)
		{
			base.ConfigurationDatabase.DeleteClass(classid);
		}

		// Token: 0x06005ADE RID: 23262 RVA: 0x002B7518 File Offset: 0x002B5718
		public SPPersistedObject GetObject(string name, Guid parentId, Type type)
		{
			return base.ConfigurationDatabase.GetObject(name, parentId, type);
		}

		// Token: 0x06005ADF RID: 23263 RVA: 0x002B7528 File Offset: 0x002B5728
		public override void Update()
		{
			if (this.Status == SPObjectStatus.Online)
			{
				string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
				ULS.SendTraceTag(6345035U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Update to online SPFarm object will cause brief perf degradation. Callstack: {0}", new object[] { text });
				ULSEvent.eventSPFarmUpdate.Send(SPSecurity.ProcessName, Process.GetCurrentProcess().Id, text);
			}
			if (this.m_DiagnosticsSettingsUpdated)
			{
				this.DiagnosticsSettingsUpdated();
			}
			base.Update();
			if (base.GetChild<SPLicenseEntityMappingManager>() == null)
			{
				this.UserLicensableEntityMappingManager.Update();
			}
			if (this.AccountPasswordSettingDetails.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.AccountPasswordSetting.Update", "Password Management Settings", this.AccountPasswordSettingDetails);
			}
			SPWebService.s_InvalidateNativeCacheOnNextRequest = true;
		}

		// Token: 0x06005AE0 RID: 23264 RVA: 0x002B75DC File Offset: 0x002B57DC
		public List<SPFeatureDefinition> GetFeatureDefinitionsByVersion(int compatibilityLevel)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			foreach (SPFeatureDefinition spfeatureDefinition in this.FeatureDefinitions)
			{
				if (spfeatureDefinition.CompatibilityLevel == compatibilityLevel)
				{
					list.Add(spfeatureDefinition);
				}
			}
			return list;
		}

		// Token: 0x06005AE1 RID: 23265 RVA: 0x002B763C File Offset: 0x002B583C
		public void EnableCaching()
		{
			if (SPFarm.Local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm", new object[0]));
			}
			if (this == SPFarm.Local)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInLocalFarm", new object[0]));
			}
			SPRemoteFarmCacheRefreshJobDefinition spremoteFarmCacheRefreshJobDefinition = new SPRemoteFarmCacheRefreshJobDefinition(this);
			spremoteFarmCacheRefreshJobDefinition.Update(true);
		}

		// Token: 0x06005AE2 RID: 23266 RVA: 0x002B76A0 File Offset: 0x002B58A0
		public void DisableCaching()
		{
			if (this == SPFarm.Local)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInLocalFarm", new object[0]));
			}
			if (SPFarm.Local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm", new object[0]));
			}
			SPRemoteFarmCacheRefreshJobDefinition spremoteFarmCacheRefreshJobDefinition = SPRemoteFarmCacheRefreshJobDefinition.FindExistingJob(this);
			if (spremoteFarmCacheRefreshJobDefinition != null)
			{
				spremoteFarmCacheRefreshJobDefinition.Delete();
			}
		}

		// Token: 0x06005AE3 RID: 23267 RVA: 0x002B770C File Offset: 0x002B590C
		internal static void OnPostFarmCreated(SPFarm farm)
		{
			EventHandler<SPFarmCreationEventArgs> farmCreated = SPFarm.FarmCreated;
			if (farmCreated != null)
			{
				SPFarmCreationEventArgs e = new SPFarmCreationEventArgs(farm);
				farmCreated(farm, e);
			}
		}

		// Token: 0x06005AE4 RID: 23268 RVA: 0x002B7734 File Offset: 0x002B5934
		protected internal void OnPreFarmJoin()
		{
			EventHandler<SPFarmJoinEventArgs> farmJoining = this.FarmJoining;
			if (farmJoining != null)
			{
				SPFarmJoinEventArgs e = new SPFarmJoinEventArgs(this, null);
				farmJoining(this, e);
			}
		}

		// Token: 0x06005AE5 RID: 23269 RVA: 0x002B775C File Offset: 0x002B595C
		protected internal void OnPostFarmJoin(SPServer server)
		{
			EventHandler<SPFarmJoinEventArgs> farmJoined = this.FarmJoined;
			if (farmJoined != null)
			{
				SPFarmJoinEventArgs e = new SPFarmJoinEventArgs(this, server);
				farmJoined(this, e);
			}
		}

		// Token: 0x06005AE6 RID: 23270 RVA: 0x002B7784 File Offset: 0x002B5984
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			if (this.InitializationSettings.IsEnabled)
			{
				base.Properties["DisableIntranetCalls"] = true;
				base.Properties["DisableIntranetCallsFromApps"] = true;
				base.Properties["GuestSharingEnabled"] = true;
				base.Properties["MetadataSize"] = this.InitializationSettings.GetValue<string>("MetadataSize");
				base.Properties["BCSAllowedDataTypes"] = this.InitializationSettings.GetValue<string>("BCSAllowedDataTypes");
				base.Properties["OverrideProfileAdminPersonalSitesAspx"] = this.InitializationSettings.GetValue<string>("OverrideProfileAdminPersonalSitesAspx");
				base.Properties["DisableIntranetCallsInBCS"] = this.InitializationSettings.GetValue<bool>("DisableIntranetCallsInBCS");
				base.Properties["DisableOffliningInBCS"] = this.InitializationSettings.GetValue<bool>("DisableOffliningInBCS");
				base.Properties["UseNewsFeedEnabledSetting"] = this.InitializationSettings.GetValue<bool>("UseNewsFeedEnabledSetting");
				base.Properties["DontAttributeSharedServiceResourcesToCaller"] = this.InitializationSettings.GetValue<bool>("DontAttributeSharedServiceResourcesToCaller");
				base.Properties["RouteToSameRoleIfPossible"] = this.InitializationSettings.GetValue<bool>("RouteToSameRoleIfPossible");
				if (this.InitializationSettings.ContainsKey("DoNotStorePerfCountersInUsageDB"))
				{
					base.Properties["DoNotStorePerfCountersInUsageDB"] = this.InitializationSettings.GetValue<bool>("DoNotStorePerfCountersInUsageDB");
				}
				base.Properties["DisableCustomPageForCredInputInSSS"] = this.InitializationSettings.GetValue<bool>("DisableCustomPageForCredInputInSSS");
				base.Properties["DisableMultiTargetAppTypeInSSS"] = this.InitializationSettings.GetValue<bool>("DisableMultiTargetAppTypeInSSS");
				base.Properties["ShowExternalSharingWarning"] = this.InitializationSettings.GetValue<bool>("TenantXP_ShowExternalSharingWarning");
				base.Properties["IsCNHosted"] = this.InitializationSettings.GetValue<bool>("TenantXP_IsCNHosted");
				base.Properties["SPO-SignInContextCertificateThumbprint"] = this.InitializationSettings.GetValue<string>("Certificate_SignInContext_PrimaryCertThumbprint");
				base.Properties["SPO-SignInContextSecondaryCertificateThumbprint"] = this.InitializationSettings.GetValue<string>("Certificate_SignInContext_SecondaryCertThumbprint");
				base.Properties["SPO-SignInGateKeeperCertificateThumbprint"] = this.InitializationSettings.GetValue<string>("Certificate_SignInGateKeeper_PrimaryCertThumbprint");
				base.Properties["SPO-SignInGateKeeperSecondaryCertificateThumbprint"] = this.InitializationSettings.GetValue<string>("Certificate_SignInGateKeeper_SecondaryCertThumbprint");
				base.Properties["SPO-SignInGateKeeperHashSeed"] = this.InitializationSettings.GetValue<string>("Security_SignInGateKeeperHashSeed");
				base.Properties["SPO-GuestSharingUIEnabled"] = this.InitializationSettings.GetValue<bool>("GuestSharingUIEnabled");
				base.Properties["SystemAccountName"] = this.InitializationSettings.GetValue<string>("SystemAccountName");
				base.Properties["FarmLabel"] = this.InitializationSettings.GetValue<string>("GridFarmLabel");
				this.InitializeDefaultServerDebugFlags();
			}
			SPProcessContext.Current["WSS_PROVISIONING_FARM"] = this;
			EventHandler<SPFarmCreationEventArgs> farmCreating = SPFarm.FarmCreating;
			if (farmCreating != null)
			{
				SPFarmCreationEventArgs e = new SPFarmCreationEventArgs(this);
				farmCreating(this, e);
			}
		}

		// Token: 0x06005AE7 RID: 23271 RVA: 0x002B7B00 File Offset: 0x002B5D00
		internal void InitializeDefaultServerDebugFlags()
		{
			if (this.InitializationSettings.GetValue<bool>("EnableInvalidLiveSIDCheck"))
			{
				this.ServerDebugFlags.Add(25017);
			}
			if (this.InitializationSettings.GetValue<bool>("EnableFailOnInvalidLiveSID"))
			{
				this.ServerDebugFlags.Add(25018);
			}
			if (this.InitializationSettings.GetValue<bool>("EnableOfficeMain1555469SiteLookupFix"))
			{
				this.ServerDebugFlags.Add(25023);
			}
			if (this.InitializationSettings.GetValue<bool>("EnableMultipleAntivirusJobInstances"))
			{
				this.ServerDebugFlags.Add(25035);
			}
		}

		// Token: 0x06005AE8 RID: 23272 RVA: 0x002B7B9C File Offset: 0x002B5D9C
		internal void EnsureSPDistributedCacheService()
		{
			if (!SPDistributedCacheClusterConfigHelper.IsVelocityInstalled)
			{
				ULS.SendTraceTag(909857U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "WARNING AppFabric 1.1 for Windows Server is not installed. Please install the AppFabric 1.1 for Windows Server and rerun the psconfig.");
				return;
			}
			using (new SPMonitoredScope("Creating SPDistributedCacheService"))
			{
				try
				{
					SPDistributedCacheService spdistributedCacheService = this.Services.GetValue<SPDistributedCacheService>(SPConstants.CacheServiceName);
					if (spdistributedCacheService == null)
					{
						ULS.SendTraceTag(131232U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "Creating SPDistributedCacheService.");
						spdistributedCacheService = new SPDistributedCacheService(SPConstants.CacheServiceName, this);
						spdistributedCacheService.Update(true);
						spdistributedCacheService.EnsureSPDistributedCacheClusterInfoInConfigDB();
						ULS.SendTraceTag(1852999U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully created SPDistributedCacheService.");
					}
					else
					{
						ULS.SendTraceTag(1853000U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "SPDistributedCacheService already exists.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(131234U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred while creating SPDistributedCacheService. Exception '{0}'.", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x06005AE9 RID: 23273 RVA: 0x002B7CA0 File Offset: 0x002B5EA0
		internal void ReprovisionAllCredentialsLocally()
		{
			SPFarmProcessIdentityCollection spfarmProcessIdentityCollection = new SPFarmProcessIdentityCollection(this);
			SPProcessIdentity spprocessIdentity = null;
			Exception ex = null;
			foreach (SPProcessIdentity spprocessIdentity2 in spfarmProcessIdentityCollection)
			{
				try
				{
					SPTimerService sptimerService = spprocessIdentity2.Parent as SPTimerService;
					if (null != sptimerService)
					{
						spprocessIdentity = spprocessIdentity2;
					}
					else
					{
						SPWebService spwebService = spprocessIdentity2.Parent as SPWebService;
						if (!(null != spwebService) || !(spwebService.Name == SPConstants.AdminObjectName))
						{
							if (!spprocessIdentity2.IsCredentialDeploymentEnabled)
							{
								ULS.SendTraceTag(1718826343U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Skipping provision in ReprovisionAllCredentialsLocally because credential deployment disabled for {0}", new object[] { spprocessIdentity2.Name });
							}
							else
							{
								spprocessIdentity2.Provision();
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULSEvent.eventULS5767.Send(ex2.Message);
					if (ex == null)
					{
						ex = ex2;
					}
				}
			}
			SPPersistedTypeCollection<SPIisWebServiceApplicationPool> sppersistedTypeCollection = new SPPersistedTypeCollection<SPIisWebServiceApplicationPool>(this);
			foreach (SPIisWebServiceApplicationPool spiisWebServiceApplicationPool in sppersistedTypeCollection)
			{
				try
				{
					spiisWebServiceApplicationPool.ProvisionLocal(SPIisWebServiceApplicationPoolProvisioningOptions.UpdateOnly);
				}
				catch (Exception ex3)
				{
					ULSEvent.eventULS5767.Send(ex3.Message);
					if (ex == null)
					{
						ex = ex3;
					}
				}
			}
			try
			{
				SPCredentialDeployment.UpdateFarmUser(spprocessIdentity.CurrentIdentityType, spprocessIdentity.Username, true);
			}
			catch (Exception ex4)
			{
				ULSEvent.eventULS5767.Send(ex4.Message);
				if (ex == null)
				{
					ex = ex4;
				}
			}
			if (ex != null)
			{
				throw ex;
			}
		}

		// Token: 0x06005AEA RID: 23274 RVA: 0x002B7E54 File Offset: 0x002B6054
		internal void FireRestoreCompleteEvent(object sender, SPRestoreEventArgs restoreInfo)
		{
			if (SPFarm.ObjectsRestored != null)
			{
				SPFarm.ObjectsRestored(sender, restoreInfo);
			}
		}

		// Token: 0x06005AEB RID: 23275 RVA: 0x002B7E6C File Offset: 0x002B606C
		internal void FireChangeEvent(Guid objectId, SPPersistedObjectChangeEvent evt)
		{
			SPConfigurationChangeEventHandler spconfigurationChangeEventHandler = null;
			SPPersistedObjectChangeEvent sppersistedObjectChangeEvent;
			switch (evt)
			{
			case SPPersistedObjectChangeEvent.Create:
				spconfigurationChangeEventHandler = SPFarm.ObjectCreated;
				sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Create;
				break;
			case SPPersistedObjectChangeEvent.Change:
				spconfigurationChangeEventHandler = SPFarm.ObjectChanged;
				sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Change;
				break;
			case SPPersistedObjectChangeEvent.Delete:
				spconfigurationChangeEventHandler = SPFarm.ObjectDeleted;
				sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Delete;
				break;
			default:
				sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Delete;
				ULS.ShipAssertTag(943219066U, ULSCat.msoulscat_WSS_Topology, false, "Unknown persisted object change event type.", new object[0]);
				break;
			}
			if (spconfigurationChangeEventHandler != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "FireChangeEvent {0} - {1}", new object[] { objectId, sppersistedObjectChangeEvent });
				using (new SPTaskUsageMonitoredScope(null, text, TraceSeverity.Verbose))
				{
					SPConfigurationChangeEventArgs e = new SPConfigurationChangeEventArgs(this, objectId, sppersistedObjectChangeEvent);
					spconfigurationChangeEventHandler(this, e);
				}
			}
			if (objectId == SPXmlDocCacheRefreshSentinel.WellKnownId)
			{
				SPXmlDocCache.Flush();
			}
		}

		// Token: 0x06005AEC RID: 23276 RVA: 0x002B7F4C File Offset: 0x002B614C
		internal static void ValidateLogonAccount(ref string username, SecureString password)
		{
			if (username == null || username.Length == 0)
			{
				throw new ArgumentNullException("username");
			}
			if (password == null || password.Length == 0)
			{
				throw new ArgumentNullException("password");
			}
			ULS.SendTraceTag(943219250U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Validating Farm Account: {0}", new object[] { username });
			string text;
			SPAdvApi32.SID_NAME_USE sid_NAME_USE;
			SPAdvApi32.LookupAccountName(username, out text, out sid_NAME_USE);
			string[] array = username.Split(new char[] { '\\' });
			string text2;
			if (array.Length != 2)
			{
				if (array.Length != 1 || string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(943219251U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The Farm Account, {0}, is not a correctly formatted domain account.", new object[] { username });
					throw new ArgumentException(SPResource.GetString("LoginNotInValidDomainAccountFormat", new object[] { username }));
				}
				text2 = username;
				username = text + "\\" + username;
			}
			else
			{
				text2 = array[1];
			}
			if (SPAdvApi32.SID_NAME_USE.SidTypeUser != sid_NAME_USE)
			{
				ULS.SendTraceTag(943219252U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The Farm Account, {0}, is not of type SID_NAME_USE.SidTypeUser.", new object[] { username });
				throw new ArgumentException(SPResource.GetString("LoginNotInValidDomainAccountFormat", new object[] { username }));
			}
			ULS.SendTraceTag(943219253U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to LogonUser using the Farm Account to verify the password, {0}.", new object[] { username });
			SPAdvApi32.SPLogonUserSafeHandle splogonUserSafeHandle;
			if (SPAdvApi32.UnsafeNativeMethods.LogonUser(text2, text, SPSecureString.ToString(password), SPAdvApi32.LogonType.LOGON32_LOGON_NETWORK, SPAdvApi32.LogonProvider.LOGON32_PROVIDER_DEFAULT, out splogonUserSafeHandle))
			{
				ULS.SendTraceTag(943219254U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "LogonUser succeeded for {0}.", new object[] { username });
				splogonUserSafeHandle.Dispose();
				ULS.SendTraceTag(943219256U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0} is a valid Farm Account.", new object[] { username });
				return;
			}
			ULS.SendTraceTag(943219255U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "LogonUser failed for {0}.", new object[] { username });
			throw new Win32Exception(5, SPResource.GetString("PasswordIncorrect", new object[] { username }));
		}

		// Token: 0x06005AED RID: 23277 RVA: 0x002B8164 File Offset: 0x002B6364
		internal static bool CurrentUserIsBoxAdministrator()
		{
			IClaimsIdentity claimsIdentity;
			if ((claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity) != null && !SPSecurity.ImpersonatingSelf)
			{
				return SPFarm.CurrentClaimsUserIsBoxAdministrator(claimsIdentity);
			}
			bool flag;
			using (WindowsIdentity current = WindowsIdentity.GetCurrent())
			{
				WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
				flag = windowsPrincipal.IsInRole(SPFarm.s_BoxAdminSid);
			}
			return flag;
		}

		// Token: 0x06005AEE RID: 23278 RVA: 0x002B81CC File Offset: 0x002B63CC
		private static bool CurrentClaimsUserIsBoxAdministrator(IClaimsIdentity identity)
		{
			if (identity == null || !identity.IsAuthenticated)
			{
				return false;
			}
			SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(identity.Name);
			if (!SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, spclaim.OriginalIssuer))
			{
				return false;
			}
			string text = SPFarm.s_BoxAdminSid.Translate(typeof(NTAccount)).Value;
			int num = text.IndexOf('\\');
			if (0 < num && num + 1 < text.Length)
			{
				text = text.Substring(num + 1);
			}
			string[] array = SPNetApi32.NetLocalGroupGetMembers(text);
			NTAccount ntaccountFromClaim = SPActiveDirectoryClaimProvider.GetNTAccountFromClaim(spclaim);
			foreach (string text2 in array)
			{
				if (string.Equals(text2, ntaccountFromClaim.Value, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			try
			{
				if (SPSecurityContext.IsWindowsIdentityAvailable)
				{
					using (WindowsIdentity windowsIdentity = SPSecurityContext.GetWindowsIdentity())
					{
						if (windowsIdentity != null)
						{
							WindowsPrincipal windowsPrincipal = new WindowsPrincipal(windowsIdentity);
							return windowsPrincipal.IsInRole(SPFarm.s_BoxAdminSid);
						}
					}
				}
			}
			catch
			{
				ULS.SendTraceTag(1731342896U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "No windows identity for {0}.", new object[] { ntaccountFromClaim.Value });
			}
			return false;
		}

		// Token: 0x06005AEF RID: 23279 RVA: 0x002B830C File Offset: 0x002B650C
		private static SecurityIdentifier CurrentClaimsUserSid(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				return null;
			}
			foreach (Claim claim in identity.Claims)
			{
				if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType))
				{
					if (!SPClaim.EqualClaimValues(claim.Value, SPIdentityProviderTypes.Windows))
					{
						return null;
					}
				}
				else if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType))
				{
					try
					{
						return (SecurityIdentifier)new NTAccount(claim.Value).Translate(typeof(SecurityIdentifier));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1698195254U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFarm.CurrentClaimsUserSid() failed for user '{0}', Exception: {1}.", new object[] { claim.Value, ex });
						return null;
					}
				}
			}
			return null;
		}

		// Token: 0x06005AF0 RID: 23280 RVA: 0x002B8400 File Offset: 0x002B6600
		internal void OnMasterPassphraseUpdate()
		{
			SPFarmEncryptionData fromFarm = SPFarmEncryptionData.GetFromFarm(this);
			fromFarm.OnMasterPassphraseUpdate();
		}

		// Token: 0x06005AF1 RID: 23281 RVA: 0x002B841C File Offset: 0x002B661C
		internal bool MasterPassphraseIsValid(SecureString masterPassphrase)
		{
			SPFarmEncryptionData fromFarm = SPFarmEncryptionData.GetFromFarm(this);
			return fromFarm.MasterPassphraseIsValid(masterPassphrase);
		}

		// Token: 0x17001976 RID: 6518
		// (get) Token: 0x06005AF2 RID: 23282 RVA: 0x002B8438 File Offset: 0x002B6638
		internal bool ExistingPassphraseKeyIsValid
		{
			get
			{
				byte[] masterKey = SPCredentialManager.MasterKey;
				if (masterKey == null)
				{
					return false;
				}
				SPFarmEncryptionData fromFarm = SPFarmEncryptionData.GetFromFarm(this);
				return fromFarm.PassphraseKeyIsValid(masterKey);
			}
		}

		// Token: 0x06005AF3 RID: 23283 RVA: 0x002B8460 File Offset: 0x002B6660
		internal static void ValidateProposedPassphraseComplexity(SecureString masterPassphrase)
		{
			char[] array = SPSecureString.ToString(masterPassphrase).ToCharArray();
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if ('a' <= array[i] && array[i] <= 'z')
				{
					num++;
					break;
				}
			}
			for (int i = 0; i < array.Length; i++)
			{
				if ('A' <= array[i] && array[i] <= 'Z')
				{
					num++;
					break;
				}
			}
			for (int i = 0; i < array.Length; i++)
			{
				if ('0' <= array[i] && array[i] <= '9')
				{
					num++;
					break;
				}
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (('a' > array[i] || array[i] > 'z') && ('A' > array[i] || array[i] > 'Z') && ('0' > array[i] || array[i] > '9'))
				{
					num++;
					break;
				}
			}
			if (num < 3 || array.Length < 8)
			{
				string @string = SPResource.GetString("PassphraseNotComplexEnough", new object[] { 8 });
				throw new SPException(@string);
			}
		}

		// Token: 0x17001977 RID: 6519
		// (get) Token: 0x06005AF4 RID: 23284 RVA: 0x002B8550 File Offset: 0x002B6750
		internal SecurityIdentifier AdminAppPoolSid
		{
			get
			{
				if (this.m_AdminAppPoolSid != null)
				{
					return this.m_AdminAppPoolSid;
				}
				SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(this);
				ULS.SendTraceTag(1700947256U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "init for Farm account Sid");
				if (instanceLocalToFarm != null)
				{
					NTAccount ntaccount = new NTAccount(instanceLocalToFarm.ApplicationPool.Username);
					this.m_AdminAppPoolSid = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
				}
				return this.m_AdminAppPoolSid;
			}
		}

		// Token: 0x06005AF5 RID: 23285 RVA: 0x002B85CC File Offset: 0x002B67CC
		internal bool CurrentUserIsMemberOfCentralAdministratorsGroup()
		{
			ULS.SendTraceTag(2913816U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Is the user a member of the sharepoint CentralAdmin administrators site group?");
			IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
			SecurityIdentifier securityIdentifier;
			if (claimsIdentity != null && !SPSecurity.ImpersonatingSelf)
			{
				securityIdentifier = SPFarm.CurrentClaimsUserSid(claimsIdentity);
				if (securityIdentifier == null)
				{
					return false;
				}
			}
			else
			{
				using (WindowsIdentity current = WindowsIdentity.GetCurrent())
				{
					securityIdentifier = current.User;
				}
			}
			bool flag;
			if (SPFarm.CentralAdminAdministratorsCache.ContainsKey(securityIdentifier))
			{
				flag = SPFarm.CentralAdminAdministratorsCache[securityIdentifier];
			}
			else if (this.AdminAppPoolSid != null && securityIdentifier == this.AdminAppPoolSid)
			{
				ULS.SendTraceTag(2913817U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user is the admimAppPool account.");
				flag = true;
			}
			else
			{
				bool flag2;
				flag = this.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.CheckMembership, null, null, out flag2);
				if (!flag2 && !SPFarm.Joined)
				{
					flag = true;
					ULS.SendTraceTag(2913818U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "CentralAdmin Administrator check bypassed for provisioning.");
				}
				SPFarm.CentralAdminAdministratorsCache[securityIdentifier] = flag;
			}
			return flag;
		}

		// Token: 0x06005AF6 RID: 23286 RVA: 0x002B86D4 File Offset: 0x002B68D4
		public bool CurrentUserIsAdministrator()
		{
			return this.CurrentUserIsAdministrator(false);
		}

		// Token: 0x06005AF7 RID: 23287 RVA: 0x002B86E0 File Offset: 0x002B68E0
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		public bool CurrentUserIsAdministrator(bool allowContentApplicationAccess)
		{
			ULS.SendTraceTag(943219257U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Determining if the current user is a SharePoint Farm Administrator");
			if (SPSecurity.SuppressFarmAdminCheck)
			{
				ULS.SendTraceTag(4253570U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check is suppressed.");
				return true;
			}
			bool flag = false;
			if ((!allowContentApplicationAccess || !SPSecurity.CurrentProcessIsWebServer()) && !SPSecurity.AdministrationAllowedInCurrentProcess)
			{
				ULS.SendTraceTag(1718104682U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check disabled for this process.");
				return false;
			}
			IClaimsIdentity claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity;
			bool flag2 = SPSecurity.AuthenticationMode == AuthenticationMode.Windows;
			if (claimsIdentity != null && claimsIdentity.IsAuthenticated)
			{
				Guid guid = new Guid("26D083AB-9CCB-4201-A454-4B0549FFC123");
				Claim singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.IdentityProvider);
				if (SPKillSwitch.IsActivated(guid, "11/11/2017", "CheckNullIdentityProviderClaimKillSwitch"))
				{
					flag2 = SPClaim.EqualClaimValues(singleClaim.Value, SPIdentityProviderTypes.Windows);
				}
				else if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
				{
					flag2 = SPClaim.EqualClaimValues(singleClaim.Value, SPIdentityProviderTypes.Windows);
				}
				else
				{
					flag2 = false;
					ULS.SendTraceTag(25481559U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "No identity provider claim or value found for the identity. Therefore setting isWindowsAuth to false");
				}
			}
			if (!flag2)
			{
				ULS.SendTraceTag(943219297U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check cannot succeed in non-Windows Authentication.");
			}
			else
			{
				if (SPFarm.CurrentUserIsBoxAdministrator())
				{
					return true;
				}
				SecurityIdentifier securityIdentifier;
				if (claimsIdentity != null && !SPSecurity.ImpersonatingSelf)
				{
					securityIdentifier = SPFarm.CurrentClaimsUserSid(claimsIdentity);
					if (securityIdentifier == null)
					{
						return false;
					}
				}
				else
				{
					using (WindowsIdentity current = WindowsIdentity.GetCurrent())
					{
						securityIdentifier = current.User;
					}
				}
				if (SPFarm.FarmAdministratorsCache.ContainsKey(securityIdentifier))
				{
					flag = SPFarm.FarmAdministratorsCache[securityIdentifier];
				}
				else
				{
					ULS.SendTraceTag(943219298U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Is the user the farm account?");
					if (this.AdminAppPoolSid != null && securityIdentifier == this.AdminAppPoolSid)
					{
						ULS.SendTraceTag(943219299U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user is the farm account.");
						flag = true;
					}
					else if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
					{
						ULS.SendTraceTag(943219300U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user is LocalSystem.");
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(943219301U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The user is NOT the farm account.");
						if (SPManager.PeekIsUpgradeRunning() && SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
						{
							bool flag3 = true;
							try
							{
								new PermissionSet(PermissionState.Unrestricted).Demand();
							}
							catch (SecurityException)
							{
								flag3 = false;
							}
							if (flag3)
							{
								ULS.SendTraceTag(947284280U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The user is a BUILTIN\\Admin and running upgrade; allow farm admin access.");
								return true;
							}
							ULS.SendTraceTag(947284281U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The user is a BUILTIN\\Admin and running upgrade, but does not have full trust.");
						}
						ULS.SendTraceTag(943219302U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Is the user a member of the sharepoint administrators central admin site group?");
						bool flag4;
						flag = this.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.CheckMembership, null, null, out flag4);
						if (!flag4 && !SPFarm.Joined)
						{
							flag = true;
							ULS.SendTraceTag(946108783U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check bypassed for provisioning.");
						}
					}
					SPFarm.FarmAdministratorsCache[securityIdentifier] = flag;
				}
			}
			return flag;
		}

		// Token: 0x06005AF8 RID: 23288 RVA: 0x002B89D8 File Offset: 0x002B6BD8
		internal bool PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation operation, string[] usersToAdd, string[] usersToRemove, out bool groupExists)
		{
			bool flag = false;
			groupExists = true;
			try
			{
				SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(this);
				if (instanceLocalToFarm == null)
				{
					ULS.SendTraceTag(943219304U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Administration web application doesn't exist.");
					groupExists = false;
				}
				else
				{
					Uri responseUri = instanceLocalToFarm.GetResponseUri(SPUrlZone.Default, "/");
					IIdentity identity;
					using (SPSite spsite = new SPSite(instanceLocalToFarm.Farm, instanceLocalToFarm.GetResponseUri(SPUrlZone.Default, "/"), false, SPSecurity.GetCurrentUserTokenNoApplicationPrincipalDelegated(instanceLocalToFarm, responseUri, out identity)))
					{
						if (spsite == null)
						{
							ULS.SendTraceTag(943219305U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The central admin site does not exist.");
							groupExists = false;
						}
						else
						{
							SPWeb rootWeb = spsite.RootWeb;
							if (rootWeb == null)
							{
								ULS.SendTraceTag(943219306U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The central admin web does not exist.");
								groupExists = false;
							}
							else
							{
								using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
								{
									SPGroup spgroup = rootWeb.SiteGroups[SPConstants.FarmAdministratorsGroupId];
									switch (operation)
									{
									case SPFarm.AdminGroupOperation.CheckMembership:
										flag = spgroup.ContainsCurrentUser;
										break;
									case SPFarm.AdminGroupOperation.UpdateUsers:
										spgroup.Users.RemoveCollection(usersToRemove);
										foreach (string text in usersToAdd)
										{
											spgroup.Users.Add(text, null, null, null);
										}
										spgroup.Update();
										flag = true;
										break;
									case SPFarm.AdminGroupOperation.CopyMembersToWorkerProcessGroup:
										foreach (object obj in spgroup.Users)
										{
											SPUser spuser = (SPUser)obj;
											SPProvisioningAssistant.AddGroupMember(spuser.LoginName, SPProvisioningAssistant.SPGroupsEnum.WSS_ADMIN_WPG);
										}
										break;
									}
								}
							}
						}
					}
				}
			}
			catch
			{
				ULS.SendTraceTag(943219307U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The current thread cannot access the central admin site.");
			}
			return flag;
		}

		// Token: 0x06005AF9 RID: 23289 RVA: 0x002B8C08 File Offset: 0x002B6E08
		private void AddAdministrationGroupMembersToWorkerProcessGroup()
		{
			bool flag;
			this.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.CopyMembersToWorkerProcessGroup, null, null, out flag);
		}

		// Token: 0x06005AFA RID: 23290 RVA: 0x002B8C24 File Offset: 0x002B6E24
		private static void FindLocal(out SPFarm farm, out bool isJoined)
		{
			isJoined = false;
			farm = null;
			try
			{
				SPConfigurationDatabase local = SPConfigurationDatabase.Local;
				if (local != null)
				{
					farm = local.Farm;
					isJoined = true;
				}
			}
			catch (PlatformNotSupportedException ex)
			{
				ULS.SendTraceTag(1714583658U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "A PlatformNotSupportedException occured while trying to acquire the local farm: {0}", new object[] { ex.ToString() });
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(943219308U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "An exception occured while trying to acquire the local farm: {0}", new object[] { ex2.ToString() });
			}
			if (farm == null)
			{
				farm = (SPFarm)SPProcessContext.Current["WSS_PROVISIONING_FARM"];
			}
		}

		// Token: 0x06005AFB RID: 23291 RVA: 0x002B8CE8 File Offset: 0x002B6EE8
		internal static SPServerRole? ValidateAndEnforceServerRole(bool serverRoleOptional, SPServerRole? serverRole)
		{
			ULS.SendTraceTag(8233245U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validate and enforce server role, its input value = {0}", new object[] { serverRole });
			if (serverRole == null)
			{
				if (!serverRoleOptional)
				{
					ULS.SendTraceTag(8233246U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "An exception is thrown because server role is not specified but MinRole is opt-in");
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_NotSpecifiedOnJoinFarm", new object[0]));
				}
				serverRole = new SPServerRole?(SPServerRole.Custom);
			}
			ULS.SendTraceTag(8233247U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "After server role is enforced, its value is {0}", new object[] { serverRole.Value });
			return serverRole;
		}

		// Token: 0x06005AFC RID: 23292 RVA: 0x002B8DAC File Offset: 0x002B6FAC
		private SPServerRole? ValidateAndEnforceServerRole(SPServerRole? serverRole)
		{
			serverRole = SPFarm.ValidateAndEnforceServerRole(this.ServerRoleOptional, serverRole);
			IEnumerable<SPServer> enumerable = this.Servers.Where<SPServer>((SPServer s) => s.Role != SPServerRole.Invalid);
			int num = enumerable.Count<SPServer>();
			SPServer spserver = enumerable.FirstOrDefault<SPServer>((SPServer s) => s.Role == SPServerRole.SingleServerFarm);
			if (num > 0)
			{
				if (serverRole == SPServerRole.SingleServerFarm)
				{
					ULS.SendTraceTag(8233248U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Server with SingleServerFarm role is blocked from joining the farm because there are already {0} servers in the farm", new object[] { num });
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SingleServerFarm_NotAllowToJoinFarm", new object[] { num.ToString() }));
				}
				if (spserver != null)
				{
					ULS.SendTraceTag(8233249U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Server with {0} role is blocked from joining the farm because there is a server with SingleServerFarm role in the farm", new object[] { serverRole.Value });
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SingleServerFarm_NotAllowOtherRolesToJoin", new object[] { spserver.DisplayName }));
				}
			}
			return serverRole;
		}

		// Token: 0x06005AFD RID: 23293 RVA: 0x002B8EF1 File Offset: 0x002B70F1
		internal void InvalidateLocal(bool invalidateConfigCache)
		{
			SPConfigurationDatabase.InvalidateLocal();
		}

		// Token: 0x06005AFE RID: 23294 RVA: 0x002B8EF8 File Offset: 0x002B70F8
		internal static List<Guid> GetInstalledProductIds()
		{
			List<Guid> list = new List<Guid>();
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS\\InstalledProducts"))
			{
				string[] valueNames = registryKey.GetValueNames();
				foreach (string text in valueNames)
				{
					string text2 = registryKey.GetValue(text, string.Empty).ToString();
					if (!string.IsNullOrEmpty(text2))
					{
						try
						{
							Guid guid = new Guid(text2);
							list.Add(guid);
						}
						catch (FormatException)
						{
							ULS.SendTraceTag(1681158760U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Id '{0}' found under registry key '{1}' value '{2}'.", new object[] { text2, registryKey, text });
							throw;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06005AFF RID: 23295 RVA: 0x002B8FD4 File Offset: 0x002B71D4
		internal void EnsureCurrentServerProductsMatchFarmProducts()
		{
			List<Guid> list = new List<Guid>(this.Products);
			List<Guid> installedProductIds = SPFarm.GetInstalledProductIds();
			bool flag = false;
			if (list.Count == installedProductIds.Count)
			{
				using (List<Guid>.Enumerator enumerator = installedProductIds.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Guid guid = enumerator.Current;
						if (!list.Contains(guid))
						{
							flag = true;
							break;
						}
					}
					goto IL_005C;
				}
			}
			flag = true;
			IL_005C:
			if (flag)
			{
				foreach (SPServer spserver in this.Servers)
				{
					if (spserver.Role != SPServerRole.Invalid)
					{
						ULS.SendTraceTag(1702261298U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The license state {0} for the current server doesn't match the farm's license state {1}.", new object[]
						{
							this.GetProductsString(installedProductIds),
							this.GetProductsString(list)
						});
						throw new SPException(SPResource.GetString("MismatchedLicensesOnFarmJoin", new object[0]));
					}
				}
				ULS.SendTraceTag(1702261299U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The current server's license {0} doesn't match the farm's license state {1}. However, there are no existing servers in the farm, so refreshing the farm's license state to match the current server", new object[]
				{
					this.GetProductsString(installedProductIds),
					this.GetProductsString(list)
				});
				this.Products = installedProductIds;
			}
		}

		// Token: 0x06005B00 RID: 23296 RVA: 0x002B9120 File Offset: 0x002B7320
		private string GetProductsString(List<Guid> products)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (Guid guid in products)
			{
				stringBuilder.Append(guid.ToString());
				stringBuilder.Append(";");
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17001978 RID: 6520
		// (get) Token: 0x06005B01 RID: 23297 RVA: 0x002B91AC File Offset: 0x002B73AC
		public bool CanBackupRestoreAsConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001979 RID: 6521
		// (get) Token: 0x06005B02 RID: 23298 RVA: 0x002B91AF File Offset: 0x002B73AF
		public ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x06005B03 RID: 23299 RVA: 0x002B91B3 File Offset: 0x002B73B3
		public bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06005B04 RID: 23300 RVA: 0x002B91B6 File Offset: 0x002B73B6
		public bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.SetParameter("SPName", this.Name);
			info.SetParameter("Id", base.Id);
			return true;
		}

		// Token: 0x06005B05 RID: 23301 RVA: 0x002B91F0 File Offset: 0x002B73F0
		public bool OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 50;
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local != null && local.ApplicationPool != null && info.BackupRestore != null && local.ApplicationPool.CurrentIdentityType != IdentityType.SpecificUser)
			{
				string text = info.GenerateFileMapping("NetworkService");
				try
				{
					using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
					{
						text = Path.Combine(info.Location, text);
						FileInfo fileInfo = new FileInfo(text);
						using (FileStream fileStream = fileInfo.OpenWrite())
						{
							byte[] masterKey = SPCredentialManager.MasterKey;
							fileStream.Write(masterKey, 0, masterKey.Length);
							info.BackupRestore.UsingNetworkServices = true;
						}
					}
				}
				catch
				{
					throw;
				}
			}
			return true;
		}

		// Token: 0x06005B06 RID: 23302 RVA: 0x002B92E4 File Offset: 0x002B74E4
		internal void HandleMasterKeyOnRestore(SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (string.IsNullOrEmpty(info.GetParameter("NetworkService")))
			{
				return;
			}
			string text = info.ReverseFileMapping("NetworkService");
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					string text2 = Path.Combine(info.BackupDevice.Location, text);
					FileInfo fileInfo = new FileInfo(text2);
					if (fileInfo.Exists)
					{
						int num = (int)fileInfo.Length;
						if (num > 0)
						{
							byte[] array = new byte[num];
							using (FileStream fileStream = fileInfo.OpenRead())
							{
								fileStream.Read(array, 0, num);
								this.m_rgbMasterKey = array;
							}
						}
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06005B07 RID: 23303 RVA: 0x002B93C4 File Offset: 0x002B75C4
		public bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06005B08 RID: 23304 RVA: 0x002B93E0 File Offset: 0x002B75E0
		public bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (!info.Initializing)
			{
				SPRestore sprestore = (SPRestore)info.BackupRestore;
				if (!sprestore.RestoreSettings.RestoreConfigurationDatabaseOnly)
				{
					this.ClearRestoreListOfConfigDb(sprestore.CombinedRestoreList);
					this.ClearRestoreListOfConfigDb(sprestore.BackupList);
				}
			}
			return true;
		}

		// Token: 0x06005B09 RID: 23305 RVA: 0x002B9438 File Offset: 0x002B7638
		public bool OnRestore(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPRestore sprestore = (SPRestore)info.BackupRestore;
			if (!sprestore.RestoreSettings.RestoreEntireFarm)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("NotRestoringConfigurationDatabase", new object[0]));
			}
			try
			{
				Guid guid = new Guid(info.GetParameter("Id"));
				info.MergeSPPersistedObjectState(guid, SPFarm.Local);
				SPFarm.Local.Update();
			}
			catch (Exception ex)
			{
				info.Log(SPBackupRestoreLogSeverity.Error, ex.Message);
				info.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
				flag = false;
			}
			info.CurrentProgress = 50;
			return flag;
		}

		// Token: 0x06005B0A RID: 23306 RVA: 0x002B94E8 File Offset: 0x002B76E8
		private void ClearRestoreListOfConfigDb(IDictionary list)
		{
			IDictionaryEnumerator enumerator = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
				if (spbackupRestoreObject.IBackupRestore is SPConfigurationDatabase || spbackupRestoreObject.IBackupRestore is SPAdministrationWebApplication || spbackupRestoreObject.Information.GetParameterAsBool("IsAdministrationContentDatabase", false))
				{
					spbackupRestoreObject.CanRestore = false;
				}
			}
		}

		// Token: 0x06005B0B RID: 23307 RVA: 0x002B9546 File Offset: 0x002B7746
		public bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x1700197A RID: 6522
		// (get) Token: 0x06005B0C RID: 23308 RVA: 0x002B955F File Offset: 0x002B775F
		// (set) Token: 0x06005B0D RID: 23309 RVA: 0x002B9562 File Offset: 0x002B7762
		public bool CanSelectForBackup
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x1700197B RID: 6523
		// (get) Token: 0x06005B0E RID: 23310 RVA: 0x002B9564 File Offset: 0x002B7764
		public bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700197C RID: 6524
		// (get) Token: 0x06005B0F RID: 23311 RVA: 0x002B9567 File Offset: 0x002B7767
		// (set) Token: 0x06005B10 RID: 23312 RVA: 0x002B956A File Offset: 0x002B776A
		public bool CanSelectForRestore
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x06005B11 RID: 23313 RVA: 0x002B956C File Offset: 0x002B776C
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("FarmDescription", new object[0]));
			base.ConfigurationDatabase.AddBackupObjects(spbackupRestoreObject);
			((IBackupRestore)this.Solutions).AddBackupObjects(spbackupRestoreObject);
			this.AddSPPersistedChildren(spbackupRestoreObject);
			IBackupRestore backupRestore = new SPBackupRestoreSharedServices(this);
			backupRestore.AddBackupObjects(spbackupRestoreObject);
		}

		// Token: 0x06005B12 RID: 23314 RVA: 0x002B95DC File Offset: 0x002B77DC
		protected void AddSPPersistedChildren(SPBackupRestoreObject self)
		{
			SPPersistedObject sppersistedObject = self.IBackupRestore as SPPersistedObject;
			if (sppersistedObject == null)
			{
				return;
			}
			SPBackupRestoreObject.SPPersistedObjectCollection sppersistedObjectCollection = new SPBackupRestoreObject.SPPersistedObjectCollection(sppersistedObject);
			foreach (SPPersistedObject sppersistedObject2 in sppersistedObjectCollection)
			{
				IBackupRestore backupRestore = sppersistedObject2 as IBackupRestore;
				if (sppersistedObject2.Id != sppersistedObject2.ParentId && backupRestore != null)
				{
					try
					{
						if (!SPFarm.ShouldIgnoreBackupRestoreNode(backupRestore))
						{
							backupRestore.AddBackupObjects(self);
						}
					}
					catch (Exception ex)
					{
						string text = ex.Message + Environment.NewLine + ex.StackTrace;
						ULS.SendTraceTag(1701918818U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, text);
					}
				}
			}
		}

		// Token: 0x06005B13 RID: 23315 RVA: 0x002B96AC File Offset: 0x002B78AC
		private static bool ShouldIgnoreBackupRestoreNode(IBackupRestore persistedObject)
		{
			return persistedObject is SPIisWebService || persistedObject is SPIisWebServiceProxy;
		}

		// Token: 0x0400369E RID: 13982
		private static int s_SetupTypeIsCleanInstall = -1;

		// Token: 0x0400369F RID: 13983
		internal static bool IsBeingCreated = false;

		// Token: 0x040036A0 RID: 13984
		[Persisted]
		private int m_PersistedFileChunkSize = 4194304;

		// Token: 0x040036A1 RID: 13985
		[Persisted]
		private SPFarmInitializationSettings m_InitializationSettings = new SPFarmInitializationSettings();

		// Token: 0x040036A2 RID: 13986
		[Persisted]
		private int m_XsltTransformTimeOut = 1;

		// Token: 0x040036A3 RID: 13987
		private bool m_DiagnosticsSettingsUpdated;

		// Token: 0x040036A4 RID: 13988
		private SPAlternateUrlCollectionManager m_AlternateUrlCollections;

		// Token: 0x040036A5 RID: 13989
		private SPAppDomainCollectionManager m_AppDomainCollections;

		// Token: 0x040036A6 RID: 13990
		private SPServerCollection m_Servers;

		// Token: 0x040036A7 RID: 13991
		private SPServiceCollection m_Services;

		// Token: 0x040036A8 RID: 13992
		private SPFeatureDefinitionCollection m_FeatureDefinitions;

		// Token: 0x040036A9 RID: 13993
		private static int s_FarmFeatureDefinitionsRevisionCount = 0;

		// Token: 0x040036AA RID: 13994
		private SPSolutionCollection m_Solutions;

		// Token: 0x040036AB RID: 13995
		private SPEncryptedStringCollection m_EncryptedStrings;

		// Token: 0x040036AC RID: 13996
		private SPDiagnosticsProviderCollection m_DiagnosticsProviders;

		// Token: 0x040036AD RID: 13997
		private SecureString m_SecureStringPassphrase;

		// Token: 0x040036AE RID: 13998
		internal byte[] m_rgbMasterKey;

		// Token: 0x040036AF RID: 13999
		internal bool m_WasJustCreated;

		// Token: 0x040036B0 RID: 14000
		private SecurityIdentifier m_AdminAppPoolSid;

		// Token: 0x040036B1 RID: 14001
		[Persisted]
		private bool m_DeprecateGetFreeBusyStatusForOneUserAndGetOofStatusForMultipleUsers = true;

		// Token: 0x040036B2 RID: 14002
		internal Version m_BuildVersion;

		// Token: 0x040036B3 RID: 14003
		private static SPVolatileCache<SecurityIdentifier, bool> s_CentralAdminAdministratorsCache;

		// Token: 0x040036B4 RID: 14004
		private static SPVolatileCache<SecurityIdentifier, bool> s_FarmAdministratorsCache;

		// Token: 0x040036B5 RID: 14005
		internal bool StartTimerOnJoin = true;

		// Token: 0x040036B6 RID: 14006
		[Persisted]
		private int m_cPasswordChangeGuardTime = 45;

		// Token: 0x040036B7 RID: 14007
		[Persisted]
		private int m_cPasswordChangeMaxTries = 5;

		// Token: 0x040036B8 RID: 14008
		[Persisted]
		private string m_PasswordChangeEmailAddress;

		// Token: 0x040036B9 RID: 14009
		[Persisted]
		private int m_cDaysBeforePasswordExpirationToSendEmail = 10;

		// Token: 0x040036BA RID: 14010
		[Persisted]
		private bool m_bUseMinWidthForHtmlPicker;

		// Token: 0x040036BB RID: 14011
		[Persisted]
		private ushort? m_EncodedFarmId;

		// Token: 0x040036BC RID: 14012
		private static ushort? s_RegistryEncodedFarmId;

		// Token: 0x040036BD RID: 14013
		[Persisted]
		private HashSet<int> m_serverDebugFlags = new HashSet<int>();

		// Token: 0x040036BE RID: 14014
		[Persisted]
		private string m_AuthenticationRealm;

		// Token: 0x040036BF RID: 14015
		[Persisted]
		private string m_SystemTenantRealm;

		// Token: 0x040036C0 RID: 14016
		[Persisted]
		private bool m_userLicensingEnabled;

		// Token: 0x040036C1 RID: 14017
		[Persisted]
		private bool m_skipUpdateWebConfigPermission;

		// Token: 0x040036C2 RID: 14018
		private static Mutex s_FarmJoinMutex = null;

		// Token: 0x040036C3 RID: 14019
		[Persisted]
		private bool m_ServerRoleOptional;

		// Token: 0x040036C4 RID: 14020
		[Persisted]
		private bool m_EnableCSPHeaderForPage = true;

		// Token: 0x040036C5 RID: 14021
		[Persisted]
		private OneDriveUserExperienceVersion m_OneDriveUserExperienceVersion = OneDriveUserExperienceVersion.Version2;

		// Token: 0x040036C6 RID: 14022
		[Persisted]
		private SPListUserExperienceVersion m_SPListUserExperienceVersion = SPListUserExperienceVersion.Version2;

		// Token: 0x040036C7 RID: 14023
		[Persisted]
		private SiteCreationUserExperienceVersion m_SiteCreationUserExperienceVersion = SiteCreationUserExperienceVersion.Version2;

		// Token: 0x040036C8 RID: 14024
		private static bool isNewFarm = false;

		// Token: 0x040036C9 RID: 14025
		private Lazy<Dictionary<string, string>> accountPasswordSettingDetails = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x040036CA RID: 14026
		[Persisted]
		private AllowedList allowedOdbcDrivers;

		// Token: 0x040036CB RID: 14027
		[Persisted]
		private AllowedList allowedOleDbProviders;

		// Token: 0x040036CC RID: 14028
		[Persisted]
		private AllowedList allowedSafeDomain;

		// Token: 0x040036CD RID: 14029
		[Persisted]
		private List<string> allowedContentDeploymentTempFolderDirectories;

		// Token: 0x040036CE RID: 14030
		private static readonly List<string> defaultAllowedContentDeploymentTempFolderDirectories = new List<string> { "C:\\" };

		// Token: 0x040036CF RID: 14031
		[Persisted]
		private bool m_EnablePreParseSecurityCheckForWorkflow = true;

		// Token: 0x040036D0 RID: 14032
		[Persisted]
		private Dictionary<string, AllowedList> m_AllowedListDict = new Dictionary<string, AllowedList>();

		// Token: 0x040036D1 RID: 14033
		public static readonly string AllowIframeAppAuthorizePageDomainsListName = "AllowIframeAppAuthorizePageDomains";

		// Token: 0x040036D2 RID: 14034
		public static readonly string ExcludedMachineTranslationTagsListName = "ExcludedMachineTranslationTags";

		// Token: 0x040036D3 RID: 14035
		public static readonly string WebPartSupportedSimplePropertyNamesListName = "WebPartSupportedSimplePropertyNames";

		// Token: 0x040036D4 RID: 14036
		public static readonly string WebPartSupportedBoundPropertyNamesListName = "WebPartSupportedBoundPropertyNames";

		// Token: 0x040036D5 RID: 14037
		public static readonly string SPSerializationCustomizedAllowListListName = "SPSerializationCustomizedAllowList";

		// Token: 0x040036D6 RID: 14038
		public static readonly string SignOutRefererAllowListName = "SignOutRefererAllowList";

		// Token: 0x040036D7 RID: 14039
		public static readonly string AdditionalValidSPFarmHosts = "AdditionalValidSPFarmHosts";

		// Token: 0x040036D8 RID: 14040
		public static readonly string ExecuteRemoteLOBAllowlistHosts = "ExecuteRemoteLOBAllowlistHosts";

		// Token: 0x040036D9 RID: 14041
		public static readonly string AdditionalValidBCSEndpointUriSchemes = "AdditionalValidBCSEndpointUriSchemes";

		// Token: 0x040036DA RID: 14042
		public static readonly string AdditionalExplicitTypesForSerialization = "AdditionalExplicitTypesForSerialization";

		// Token: 0x040036DB RID: 14043
		public static readonly string AllowedTagPrefixesWhichAreNotWebControlsListName = "AllowedTagPrefixesWhichAreNotWebControlsList";

		// Token: 0x040036DC RID: 14044
		private static ReadOnlyCollection<string> supportedGenericAllowedListNames = new ReadOnlyCollection<string>(new List<string>
		{
			SPFarm.AllowIframeAppAuthorizePageDomainsListName,
			SPFarm.ExcludedMachineTranslationTagsListName,
			"AllowIframeAppAuthorizePageDomains2",
			SPFarm.WebPartSupportedSimplePropertyNamesListName,
			SPFarm.WebPartSupportedBoundPropertyNamesListName,
			SPFarm.SPSerializationCustomizedAllowListListName,
			SPFarm.SignOutRefererAllowListName,
			SPFarm.AdditionalValidSPFarmHosts,
			SPFarm.ExecuteRemoteLOBAllowlistHosts,
			SPFarm.AdditionalValidBCSEndpointUriSchemes,
			SPFarm.AdditionalExplicitTypesForSerialization,
			SPFarm.AllowedTagPrefixesWhichAreNotWebControlsListName
		});

		// Token: 0x040036DD RID: 14045
		private static readonly Guid EnableGeoLocationUpperKillSwitch = new Guid("92108FA4-E464-43ED-973A-F02369F32F30");

		// Token: 0x040036DE RID: 14046
		private static Dictionary<string, string> s_SPO2AADGeoMap = new Dictionary<string, string>
		{
			{ "APAC", "APC" },
			{ "AUS", "AUS" },
			{ "CAN", "CAN" },
			{ "EMEA", "EUR" },
			{ "GBR", "GBR" },
			{ "IND", "IND" },
			{ "JPN", "JPN" },
			{ "KOR", "KOR" },
			{ "LATAM", "LAM" },
			{ "US", "NAM" }
		};

		// Token: 0x040036DF RID: 14047
		private static readonly Guid s_SPEED_SPFarm_nullChildScopeReferencesDuringJoinKillSwitch = new Guid("3D3E1AE0-CC5E-43FD-8421-478A2233059D");

		// Token: 0x040036E0 RID: 14048
		private static SecurityIdentifier s_BoxAdminSid = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);

		// Token: 0x0200089F RID: 2207
		internal enum AdminGroupOperation
		{
			// Token: 0x040036EB RID: 14059
			CheckMembership,
			// Token: 0x040036EC RID: 14060
			UpdateUsers,
			// Token: 0x040036ED RID: 14061
			CopyMembersToWorkerProcessGroup
		}
	}
}
