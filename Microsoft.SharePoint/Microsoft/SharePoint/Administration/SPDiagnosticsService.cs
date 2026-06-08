using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000868 RID: 2152
	[Guid("CB4D9DFD-60CF-4d6a-8615-F8A8448452CB")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDiagnosticsService : SPDiagnosticsServiceBase, IDiagnosticsManager
	{
		// Token: 0x06005839 RID: 22585 RVA: 0x002A6BB0 File Offset: 0x002A4DB0
		internal static void InitSPDiagnosticsServiceFromRegistry(SPDiagnosticsService service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", false))
			{
				if (registryKey != null)
				{
					object obj = registryKey.GetValue("LogDir");
					string text = obj as string;
					if (text != null)
					{
						string text2 = Environment.ExpandEnvironmentVariables("%CommonProgramFiles%");
						if (text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) == 0)
						{
							text = "%CommonProgramFiles%" + text.Substring(text2.Length);
						}
						service.LogLocation = text;
					}
					obj = registryKey.GetValue("DaysToKeepLogs");
					if (obj is int)
					{
						service.DaysToKeepLogs = (int)obj;
					}
					obj = registryKey.GetValue("LogMaxDiskSpaceUsageEnabled");
					if (obj is int)
					{
						service.LogMaxDiskSpaceUsageEnabled = (int)obj != 0;
					}
					obj = registryKey.GetValue("LogDiskSpaceUsageGB");
					if (obj is int)
					{
						service.LogDiskSpaceUsageGB = (int)obj;
					}
					obj = registryKey.GetValue("LogCutInterval");
					if (obj is int)
					{
						service.LogCutInterval = (int)obj;
					}
					obj = registryKey.GetValue("FloodProtectionEnabled");
					if (obj is bool)
					{
						service.EventLogFloodProtectionEnabled = (bool)obj;
					}
					obj = registryKey.GetValue("FloodProtectionThreshold");
					if (obj is int)
					{
						service.EventLogFloodProtectionThreshold = (int)obj;
					}
					obj = registryKey.GetValue("FloodProtectionTriggerPeriod");
					if (obj is int)
					{
						service.EventLogFloodProtectionTriggerPeriod = (int)obj;
					}
					obj = registryKey.GetValue("FloodProtectionQuietPeriod");
					if (obj is int)
					{
						service.EventLogFloodProtectionQuietPeriod = (int)obj;
					}
					obj = registryKey.GetValue("FloodProtectionNotifyInterval");
					if (obj is int)
					{
						service.EventLogFloodProtectionNotifyInterval = (int)obj;
					}
					obj = registryKey.GetValue("WatsonEnabled");
					if (obj is int)
					{
						service.ErrorReportingEnabled = (int)obj != 0;
					}
					obj = registryKey.GetValue("DownloadErrorReportingUpdates");
					if (obj is int)
					{
						service.DownloadErrorReportingUpdates = (int)obj != 0;
					}
					using (RegistryKey registryKey2 = registryKey.OpenSubKey("Diagnostics", false))
					{
						if (registryKey2 != null)
						{
							obj = registryKey2.GetValue("QMEnable");
							if (obj is int)
							{
								service.CEIPEnabled = (int)obj != 0;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600583A RID: 22586 RVA: 0x002A6E2C File Offset: 0x002A502C
		internal void SetWSSThrottleDefaults()
		{
			base.SetAll(TraceSeverity.Verbose, EventSeverity.Verbose);
			foreach (SPDiagnosticsArea spdiagnosticsArea in base.Areas)
			{
				foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
				{
					if (spdiagnosticsCategory.Hidden)
					{
						spdiagnosticsCategory.EventSeverity = spdiagnosticsCategory.DefaultEventSeverity;
						spdiagnosticsCategory.TraceSeverity = spdiagnosticsCategory.DefaultTraceSeverity;
					}
				}
			}
		}

		// Token: 0x0600583B RID: 22587 RVA: 0x002A6ED4 File Offset: 0x002A50D4
		internal static SPDiagnosticsServiceBase GetDiagnosticsService(SPFarm farm, Guid managerId)
		{
			object @object = farm.GetObject(managerId);
			if (@object == null)
			{
				return null;
			}
			SPDiagnosticsServiceBase spdiagnosticsServiceBase = @object as SPDiagnosticsServiceBase;
			if (spdiagnosticsServiceBase != null)
			{
				return spdiagnosticsServiceBase;
			}
			IDiagnosticsManager diagnosticsManager = @object as IDiagnosticsManager;
			if (diagnosticsManager != null)
			{
				return new SPDiagnosticsService.LegacyDiagnosticsWrapper(diagnosticsManager);
			}
			return null;
		}

		// Token: 0x0600583C RID: 22588 RVA: 0x002A710C File Offset: 0x002A530C
		internal static IEnumerable<SPDiagnosticsServiceBase> GetAllDiagnosticsServices(SPFarm farm)
		{
			foreach (SPService service in farm.Services)
			{
				SPDiagnosticsServiceBase diagnosticsService = service as SPDiagnosticsServiceBase;
				if (diagnosticsService != null)
				{
					yield return diagnosticsService;
				}
				else
				{
					IDiagnosticsManager manager = service as IDiagnosticsManager;
					if (manager != null)
					{
						yield return new SPDiagnosticsService.LegacyDiagnosticsWrapper(manager);
					}
				}
			}
			yield break;
		}

		// Token: 0x1700189B RID: 6299
		// (get) Token: 0x0600583D RID: 22589 RVA: 0x002A7129 File Offset: 0x002A5329
		public static string UlsCapSid
		{
			get
			{
				return "S-1-15-3-3360988622-3069885210";
			}
		}

		// Token: 0x0600583E RID: 22590 RVA: 0x002A7130 File Offset: 0x002A5330
		public SPDiagnosticsService()
		{
		}

		// Token: 0x0600583F RID: 22591 RVA: 0x002A720C File Offset: 0x002A540C
		public SPDiagnosticsService(string name, SPFarm parent)
			: base(name, parent)
		{
			SPDiagnosticsService.InitSPDiagnosticsServiceFromRegistry(this);
			this.AutoProvision = true;
		}

		// Token: 0x06005840 RID: 22592 RVA: 0x002A72F4 File Offset: 0x002A54F4
		private static string GetResourceDllFromProviderGuid(Guid eventPublisher)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WINEVT\\Publishers\\{0:B}", new object[] { eventPublisher });
			return Registry.GetValue(text, "MessageFileName", null) as string;
		}

		// Token: 0x1700189C RID: 6300
		// (get) Token: 0x06005841 RID: 22593 RVA: 0x002A7333 File Offset: 0x002A5533
		protected override string ResourceDll
		{
			get
			{
				return SPDiagnosticsService.GetResourceDllFromProviderGuid(SPDiagnosticsService.s_EventPublisher);
			}
		}

		// Token: 0x1700189D RID: 6301
		// (get) Token: 0x06005842 RID: 22594 RVA: 0x002A733F File Offset: 0x002A553F
		// (set) Token: 0x06005843 RID: 22595 RVA: 0x002A7347 File Offset: 0x002A5547
		public string LogLocation
		{
			get
			{
				return this.m_LogLocation;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!Microsoft.SharePoint.Utilities.SPUtilityInternal.IsLogLocationValid(value, 224))
				{
					throw new ArgumentException(SPResource.GetString("InvalidDirectoryName", new object[0]));
				}
				this.m_LogLocation = value;
			}
		}

		// Token: 0x1700189E RID: 6302
		// (get) Token: 0x06005844 RID: 22596 RVA: 0x002A7381 File Offset: 0x002A5581
		// (set) Token: 0x06005845 RID: 22597 RVA: 0x002A73A4 File Offset: 0x002A55A4
		public int DaysToKeepLogs
		{
			get
			{
				if (this.m_DaysToKeepLogs < 1 || this.m_DaysToKeepLogs > 366)
				{
					return 14;
				}
				return this.m_DaysToKeepLogs;
			}
			set
			{
				if (value < 1 || value > 366)
				{
					throw new SPException(SPResource.GetString("ValueOutOfRange", new object[] { "DaysToKeepLogs", 1, 366 }));
				}
				if (this.m_IsLogsKeepChanged)
				{
					throw new SPException(SPResource.GetString("ExclusiveArgs", new object[] { "LogsToKeep, DaysToKeepLogs" }));
				}
				this.m_LogsToKeep = this.LogsToKeep;
				this.m_DaysToKeepLogs = value;
				this.m_IsDaysToKeepLogsChanged = true;
			}
		}

		// Token: 0x1700189F RID: 6303
		// (get) Token: 0x06005846 RID: 22598 RVA: 0x002A7435 File Offset: 0x002A5635
		// (set) Token: 0x06005847 RID: 22599 RVA: 0x002A7454 File Offset: 0x002A5654
		[Obsolete("Please use DaysToKeepLogs property instead.")]
		public int LogsToKeep
		{
			get
			{
				return (int)Math.Floor((double)(this.DaysToKeepLogs * 24 * 60) / (double)this.LogCutInterval);
			}
			set
			{
				if (this.m_IsDaysToKeepLogsChanged)
				{
					throw new SPException(SPResource.GetString("ExclusiveArgs", new object[] { "LogsToKeep, DaysToKeepLogs" }));
				}
				this.m_IsLogsKeepChanged = false;
				this.DaysToKeepLogs = (int)Math.Ceiling((double)(value * this.LogCutInterval) / 1440.0);
				this.m_IsLogsKeepChanged = true;
				this.m_IsDaysToKeepLogsChanged = false;
			}
		}

		// Token: 0x170018A0 RID: 6304
		// (get) Token: 0x06005848 RID: 22600 RVA: 0x002A74BD File Offset: 0x002A56BD
		internal int LogsToKeepInternal
		{
			get
			{
				return this.m_LogsToKeep;
			}
		}

		// Token: 0x170018A1 RID: 6305
		// (get) Token: 0x06005849 RID: 22601 RVA: 0x002A74C5 File Offset: 0x002A56C5
		// (set) Token: 0x0600584A RID: 22602 RVA: 0x002A74E8 File Offset: 0x002A56E8
		public int LogCutInterval
		{
			get
			{
				if (this.m_LogCutInterval < 1 || this.m_LogCutInterval > 1440)
				{
					return 30;
				}
				return this.m_LogCutInterval;
			}
			set
			{
				if (value < 1 || value > 1440)
				{
					throw new SPException(SPResource.GetString("ValueOutOfRange", new object[] { "LogCutInterval", 1, 1440 }));
				}
				this.m_LogCutInterval = value;
			}
		}

		// Token: 0x170018A2 RID: 6306
		// (get) Token: 0x0600584B RID: 22603 RVA: 0x002A753E File Offset: 0x002A573E
		// (set) Token: 0x0600584C RID: 22604 RVA: 0x002A7546 File Offset: 0x002A5746
		public bool LogMaxDiskSpaceUsageEnabled
		{
			get
			{
				return this.m_LogMaxDiskSpaceUsageEnabled;
			}
			set
			{
				this.m_LogMaxDiskSpaceUsageEnabled = value;
			}
		}

		// Token: 0x170018A3 RID: 6307
		// (get) Token: 0x0600584D RID: 22605 RVA: 0x002A754F File Offset: 0x002A574F
		// (set) Token: 0x0600584E RID: 22606 RVA: 0x002A7574 File Offset: 0x002A5774
		public int LogDiskSpaceUsageGB
		{
			get
			{
				if (this.m_LogDiskSpaceUsageGB < 1 || this.m_LogDiskSpaceUsageGB > 1000)
				{
					return 1000;
				}
				return this.m_LogDiskSpaceUsageGB;
			}
			set
			{
				if (value < 1 || value > 1000)
				{
					throw new SPException(SPResource.GetString("ValueOutOfRange", new object[] { "LogDiskSpaceUsageGB", 1, 1000 }));
				}
				this.m_LogDiskSpaceUsageGB = value;
			}
		}

		// Token: 0x170018A4 RID: 6308
		// (get) Token: 0x0600584F RID: 22607 RVA: 0x002A75CA File Offset: 0x002A57CA
		// (set) Token: 0x06005850 RID: 22608 RVA: 0x002A75D2 File Offset: 0x002A57D2
		public bool EventLogFloodProtectionEnabled
		{
			get
			{
				return this.m_EventLogFloodProtectionEnabled;
			}
			set
			{
				this.m_EventLogFloodProtectionEnabled = value;
			}
		}

		// Token: 0x170018A5 RID: 6309
		// (get) Token: 0x06005851 RID: 22609 RVA: 0x002A75DB File Offset: 0x002A57DB
		// (set) Token: 0x06005852 RID: 22610 RVA: 0x002A75E3 File Offset: 0x002A57E3
		public int EventLogFloodProtectionThreshold
		{
			get
			{
				return this.m_EventLogFloodProtectionThreshold;
			}
			set
			{
				if (value < 1 || value > 100)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_EventLogFloodProtectionThreshold = value;
			}
		}

		// Token: 0x170018A6 RID: 6310
		// (get) Token: 0x06005853 RID: 22611 RVA: 0x002A7600 File Offset: 0x002A5800
		// (set) Token: 0x06005854 RID: 22612 RVA: 0x002A7608 File Offset: 0x002A5808
		public int EventLogFloodProtectionTriggerPeriod
		{
			get
			{
				return this.m_EventLogFloodProtectionTriggerPeriod;
			}
			set
			{
				if (value < 1 || value > 1440)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_EventLogFloodProtectionTriggerPeriod = value;
			}
		}

		// Token: 0x170018A7 RID: 6311
		// (get) Token: 0x06005855 RID: 22613 RVA: 0x002A7628 File Offset: 0x002A5828
		// (set) Token: 0x06005856 RID: 22614 RVA: 0x002A7630 File Offset: 0x002A5830
		public int EventLogFloodProtectionQuietPeriod
		{
			get
			{
				return this.m_EventLogFloodProtectionQuietPeriod;
			}
			set
			{
				if (value < 1 || value > 1440)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_EventLogFloodProtectionQuietPeriod = value;
			}
		}

		// Token: 0x170018A8 RID: 6312
		// (get) Token: 0x06005857 RID: 22615 RVA: 0x002A7650 File Offset: 0x002A5850
		// (set) Token: 0x06005858 RID: 22616 RVA: 0x002A7658 File Offset: 0x002A5858
		public int EventLogFloodProtectionNotifyInterval
		{
			get
			{
				return this.m_EventLogFloodProtectionNotifyInterval;
			}
			set
			{
				if (value < 1 || value > 1440)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_EventLogFloodProtectionNotifyInterval = value;
			}
		}

		// Token: 0x170018A9 RID: 6313
		// (get) Token: 0x06005859 RID: 22617 RVA: 0x002A7678 File Offset: 0x002A5878
		// (set) Token: 0x0600585A RID: 22618 RVA: 0x002A7680 File Offset: 0x002A5880
		public int ScriptErrorReportingDelay
		{
			get
			{
				return this.m_ScriptErrorReportingDelay;
			}
			set
			{
				if (value < 0 || value > 1440)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_ScriptErrorReportingDelay = value;
			}
		}

		// Token: 0x170018AA RID: 6314
		// (get) Token: 0x0600585B RID: 22619 RVA: 0x002A76A0 File Offset: 0x002A58A0
		// (set) Token: 0x0600585C RID: 22620 RVA: 0x002A76A8 File Offset: 0x002A58A8
		public bool ScriptErrorReportingRequireAuth
		{
			get
			{
				return this.m_ScriptErrorReportingRequireAuth;
			}
			set
			{
				this.m_ScriptErrorReportingRequireAuth = value;
			}
		}

		// Token: 0x170018AB RID: 6315
		// (get) Token: 0x0600585D RID: 22621 RVA: 0x002A76B1 File Offset: 0x002A58B1
		// (set) Token: 0x0600585E RID: 22622 RVA: 0x002A76B9 File Offset: 0x002A58B9
		public bool ScriptErrorReportingEnabled
		{
			get
			{
				return this.m_ScriptErrorReportingEnabled;
			}
			set
			{
				this.m_ScriptErrorReportingEnabled = value;
			}
		}

		// Token: 0x170018AC RID: 6316
		// (get) Token: 0x0600585F RID: 22623 RVA: 0x002A76C2 File Offset: 0x002A58C2
		// (set) Token: 0x06005860 RID: 22624 RVA: 0x002A76CA File Offset: 0x002A58CA
		public bool AllowLegacyTraceProviders
		{
			get
			{
				return this.m_AllowLegacyTraceProviders;
			}
			set
			{
				this.m_AllowLegacyTraceProviders = value;
			}
		}

		// Token: 0x170018AD RID: 6317
		// (get) Token: 0x06005861 RID: 22625 RVA: 0x002A76D3 File Offset: 0x002A58D3
		// (set) Token: 0x06005862 RID: 22626 RVA: 0x002A76DB File Offset: 0x002A58DB
		internal bool CEIPandWatsonPopupSeen
		{
			get
			{
				return this.m_CEIPandWatsonPopupSeen;
			}
			set
			{
				this.m_CEIPandWatsonPopupSeen = value;
			}
		}

		// Token: 0x170018AE RID: 6318
		// (get) Token: 0x06005863 RID: 22627 RVA: 0x002A76E4 File Offset: 0x002A58E4
		// (set) Token: 0x06005864 RID: 22628 RVA: 0x002A76EC File Offset: 0x002A58EC
		public bool ErrorReportingEnabled
		{
			get
			{
				return this.m_WatsonEnabled;
			}
			set
			{
				this.m_WatsonEnabled = value;
			}
		}

		// Token: 0x170018AF RID: 6319
		// (get) Token: 0x06005865 RID: 22629 RVA: 0x002A76F5 File Offset: 0x002A58F5
		// (set) Token: 0x06005866 RID: 22630 RVA: 0x002A76FD File Offset: 0x002A58FD
		public bool DownloadErrorReportingUpdates
		{
			get
			{
				return this.m_DownloadErrorReportingUpdates;
			}
			set
			{
				this.m_DownloadErrorReportingUpdates = value;
			}
		}

		// Token: 0x170018B0 RID: 6320
		// (get) Token: 0x06005867 RID: 22631 RVA: 0x002A7706 File Offset: 0x002A5906
		// (set) Token: 0x06005868 RID: 22632 RVA: 0x002A770E File Offset: 0x002A590E
		public bool ErrorReportingAutomaticUpload
		{
			get
			{
				return this.m_ErrorReportingAutomaticUpload;
			}
			set
			{
				if (this.m_ErrorReportingAutomaticUpload != value)
				{
					this.m_IsErrorReportingAutomaticUploadChanged = true;
				}
				this.m_ErrorReportingAutomaticUpload = value;
			}
		}

		// Token: 0x170018B1 RID: 6321
		// (get) Token: 0x06005869 RID: 22633 RVA: 0x002A7727 File Offset: 0x002A5927
		// (set) Token: 0x0600586A RID: 22634 RVA: 0x002A772F File Offset: 0x002A592F
		public bool AppAnalyticsAutomaticUpload
		{
			get
			{
				return this.m_AppAnalyticsAutomaticUpload;
			}
			set
			{
				this.m_AppAnalyticsAutomaticUpload = value;
			}
		}

		// Token: 0x170018B2 RID: 6322
		// (get) Token: 0x0600586B RID: 22635 RVA: 0x002A7738 File Offset: 0x002A5938
		// (set) Token: 0x0600586C RID: 22636 RVA: 0x002A7740 File Offset: 0x002A5940
		public bool CEIPEnabled
		{
			get
			{
				return this.m_SqmEnabled;
			}
			set
			{
				this.m_SqmEnabled = value;
			}
		}

		// Token: 0x170018B3 RID: 6323
		// (get) Token: 0x0600586D RID: 22637 RVA: 0x002A7749 File Offset: 0x002A5949
		// (set) Token: 0x0600586E RID: 22638 RVA: 0x002A7751 File Offset: 0x002A5951
		public bool FarmTelemetryEnabled
		{
			get
			{
				return this.m_TelemetryEnabled;
			}
			private set
			{
				this.m_TelemetryEnabled = value;
			}
		}

		// Token: 0x170018B4 RID: 6324
		// (get) Token: 0x0600586F RID: 22639 RVA: 0x002A775A File Offset: 0x002A595A
		// (set) Token: 0x06005870 RID: 22640 RVA: 0x002A7762 File Offset: 0x002A5962
		public string FarmTelemetryEmailAddress
		{
			get
			{
				return this.m_TelemetryEmail;
			}
			private set
			{
				this.m_TelemetryEmail = value;
			}
		}

		// Token: 0x06005871 RID: 22641 RVA: 0x002A776C File Offset: 0x002A596C
		public void EnableFarmTelemetry(string emailAddress)
		{
			MailAddress mailAddress = new MailAddress(emailAddress);
			this.FarmTelemetryEmailAddress = mailAddress.Address;
			this.FarmTelemetryEnabled = true;
			this.CEIPEnabled = true;
		}

		// Token: 0x06005872 RID: 22642 RVA: 0x002A779A File Offset: 0x002A599A
		public void DisableFarmTelemetry()
		{
			this.FarmTelemetryEmailAddress = null;
			this.FarmTelemetryEnabled = false;
			this.CEIPEnabled = false;
		}

		// Token: 0x170018B5 RID: 6325
		// (get) Token: 0x06005873 RID: 22643 RVA: 0x002A77B1 File Offset: 0x002A59B1
		// (set) Token: 0x06005874 RID: 22644 RVA: 0x002A77B9 File Offset: 0x002A59B9
		public bool CEIPQoSEnabled
		{
			get
			{
				return this.m_SqmQoSEnabled;
			}
			set
			{
				this.m_SqmQoSEnabled = value;
			}
		}

		// Token: 0x170018B6 RID: 6326
		// (get) Token: 0x06005875 RID: 22645 RVA: 0x002A77C2 File Offset: 0x002A59C2
		// (set) Token: 0x06005876 RID: 22646 RVA: 0x002A77CA File Offset: 0x002A59CA
		public bool CEIPQoSExtractionEnabled
		{
			get
			{
				return this.m_SqmQoSExtractionEnabled;
			}
			set
			{
				this.m_SqmQoSExtractionEnabled = value;
			}
		}

		// Token: 0x170018B7 RID: 6327
		// (get) Token: 0x06005877 RID: 22647 RVA: 0x002A77D3 File Offset: 0x002A59D3
		public Dictionary<uint, string> CEIPQoSExtractCriterias
		{
			get
			{
				return this.m_SqmQoSExtractCriterias;
			}
		}

		// Token: 0x170018B8 RID: 6328
		// (get) Token: 0x06005878 RID: 22648 RVA: 0x002A77DB File Offset: 0x002A59DB
		// (set) Token: 0x06005879 RID: 22649 RVA: 0x002A77E3 File Offset: 0x002A59E3
		public bool ClientPerformanceMeasurementEnabled
		{
			get
			{
				return this.m_SqmRUMEnabled;
			}
			set
			{
				this.m_SqmRUMEnabled = value;
			}
		}

		// Token: 0x170018B9 RID: 6329
		// (get) Token: 0x0600587A RID: 22650 RVA: 0x002A77EC File Offset: 0x002A59EC
		public override bool Hidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170018BA RID: 6330
		// (get) Token: 0x0600587B RID: 22651 RVA: 0x002A77EF File Offset: 0x002A59EF
		public static SPDiagnosticsService Local
		{
			get
			{
				return SPDiagnosticsServiceBase.GetLocal<SPDiagnosticsService>();
			}
		}

		// Token: 0x0600587C RID: 22652 RVA: 0x002A77F6 File Offset: 0x002A59F6
		public static SPDiagnosticsService LocalToFarm(SPFarm farm)
		{
			return SPDiagnosticsServiceBase.GetLocalToFarm<SPDiagnosticsService>(farm);
		}

		// Token: 0x170018BB RID: 6331
		// (get) Token: 0x0600587D RID: 22653 RVA: 0x002A77FE File Offset: 0x002A59FE
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPDiagnosticsServiceTypeName", new object[0]);
			}
		}

		// Token: 0x170018BC RID: 6332
		// (get) Token: 0x0600587E RID: 22654 RVA: 0x002A7810 File Offset: 0x002A5A10
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDiagnosticsServiceDescription", new object[0]);
			}
		}

		// Token: 0x0600587F RID: 22655 RVA: 0x002A7824 File Offset: 0x002A5A24
		public override void Update()
		{
			ULS.SendTraceTag(1664185977U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "In {0}.Update", new object[] { base.GetType() });
			base.Update();
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPDiagnosticsService.EnsureLogDirectory(this.LogLocation);
				SPDiagnosticsService.PushToRegistry(this, false);
				if (base.Farm.TimerService.Instances.Count > 1)
				{
					this.CreateTimerJob();
				}
			}
			else
			{
				SPDiagnosticsService.PushToRegistry(this, true);
				this.CreateTimerJob();
			}
			if (this.m_IsErrorReportingAutomaticUploadChanged)
			{
				this.CreateWatsonOptInJob(null);
				this.m_IsErrorReportingAutomaticUploadChanged = false;
			}
			this.m_IsLogsKeepChanged = false;
			this.m_IsDaysToKeepLogsChanged = false;
			foreach (SPService spservice in base.Farm.Services)
			{
				if ((spservice is IDiagnosticsManager || spservice is SPDiagnosticsServiceBase) && spservice.Id != base.Id)
				{
					spservice.Update();
				}
			}
			SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381522U), ULSCat.msoulscat_ULS, GC.MaxGeneration, GCCollectionMode.Forced);
			ULS.SendTraceTag(1664185978U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Leaving {0}.Update", new object[] { base.GetType() });
		}

		// Token: 0x06005880 RID: 22656 RVA: 0x002A7970 File Offset: 0x002A5B70
		private void ConstructEventTraceConfig(byte[] traceConfig, byte[] eventConfig, IList<SPDiagnosticsServiceBase> diagnosticsServices)
		{
			Dictionary<ushort, IDictionary<ushort, SPDiagnosticsCategory>> dictionary = new Dictionary<ushort, IDictionary<ushort, SPDiagnosticsCategory>>();
			Dictionary<ushort, ushort> dictionary2 = new Dictionary<ushort, ushort>();
			bool flag = false;
			foreach (SPDiagnosticsServiceBase spdiagnosticsServiceBase in diagnosticsServices)
			{
				foreach (SPDiagnosticsArea spdiagnosticsArea in spdiagnosticsServiceBase.Areas)
				{
					foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
					{
						ULS.SendTraceTag(4577363U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Setting area '{0}', category '{1}' for service '{2}'({3}) trace level to '{4}'.", new object[]
						{
							spdiagnosticsArea.Name,
							spdiagnosticsCategory.Name,
							spdiagnosticsServiceBase.TypeName,
							spdiagnosticsServiceBase.GetType().ToString(),
							spdiagnosticsCategory.TraceSeverity.ToString()
						});
						if (spdiagnosticsCategory.Id == 4294967295U && string.Compare(spdiagnosticsCategory.Name, "Unknown", StringComparison.OrdinalIgnoreCase) == 0)
						{
							traceConfig[0] = (byte)SPDiagnosticsService.TraceSeverityToULSTraceSeverity(spdiagnosticsCategory.TraceSeverity);
							eventConfig[0] = (byte)SPDiagnosticsService.EventSeverityToULSEventSeverity(spdiagnosticsCategory.EventSeverity);
							flag = true;
						}
						else
						{
							uint id = spdiagnosticsCategory.Id;
							ushort num = (ushort)((id & 268431360U) >> 12);
							ushort num2 = (ushort)(id & 4095U);
							if (!dictionary.ContainsKey(num))
							{
								dictionary[num] = new Dictionary<ushort, SPDiagnosticsCategory>();
								dictionary2[num] = num2;
							}
							if (num2 > dictionary2[num])
							{
								dictionary2[num] = num2;
							}
							dictionary[num].Add(num2, spdiagnosticsCategory);
						}
					}
				}
			}
			if (!flag)
			{
				traceConfig[0] = (byte)SPDiagnosticsService.TraceSeverityToULSTraceSeverity(TraceSeverity.Verbose);
				eventConfig[0] = (byte)SPDiagnosticsService.EventSeverityToULSEventSeverity(EventSeverity.Verbose);
			}
			int num3 = 1;
			foreach (ushort num4 in dictionary.Keys)
			{
				if (num3 >= SPDiagnosticsService.MAX_THROTTLLING_CONFIG_SIZE - 4)
				{
					ULS.SendTraceTag(1664186160U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Throttling config max size exceeded.");
					break;
				}
				traceConfig[num3] = (byte)(num4 & 255);
				eventConfig[num3] = traceConfig[num3];
				num3++;
				traceConfig[num3] = (byte)((num4 & 65280) >> 8);
				eventConfig[num3] = traceConfig[num3];
				num3++;
				ushort num5 = dictionary2[num4] + 1;
				traceConfig[num3] = (byte)(num5 & 255);
				eventConfig[num3] = traceConfig[num3];
				num3++;
				traceConfig[num3] = (byte)((num5 & 65280) >> 8);
				eventConfig[num3] = traceConfig[num3];
				num3++;
				if (num3 >= SPDiagnosticsService.MAX_THROTTLLING_CONFIG_SIZE - (int)num5)
				{
					ULS.SendTraceTag(1664186161U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Throttling config max size exceeded.");
					break;
				}
				IDictionary<ushort, SPDiagnosticsCategory> dictionary3 = dictionary[num4];
				for (ushort num6 = 0; num6 < num5; num6 += 1)
				{
					if (dictionary3.ContainsKey(num6))
					{
						SPDiagnosticsCategory spdiagnosticsCategory2 = dictionary3[num6];
						traceConfig[num3] = (byte)SPDiagnosticsService.TraceSeverityToULSTraceSeverity(spdiagnosticsCategory2.TraceSeverity);
						eventConfig[num3] = (byte)SPDiagnosticsService.EventSeverityToULSEventSeverity(spdiagnosticsCategory2.EventSeverity);
					}
					else
					{
						traceConfig[num3] = 0;
						eventConfig[num3] = 0;
					}
					num3++;
				}
			}
		}

		// Token: 0x06005881 RID: 22657 RVA: 0x002A7D1C File Offset: 0x002A5F1C
		private static ULSEventSeverity EventSeverityToULSEventSeverity(EventSeverity sev)
		{
			if (sev <= EventSeverity.Error)
			{
				if (sev <= EventSeverity.ErrorServiceUnavailable)
				{
					if (sev == EventSeverity.None)
					{
						return (ULSEventSeverity)0;
					}
					if (sev != EventSeverity.ErrorServiceUnavailable)
					{
						return ULSEventSeverity.Verbose;
					}
				}
				else if (sev != EventSeverity.ErrorSecurityBreach && sev != EventSeverity.ErrorCritical)
				{
					if (sev != EventSeverity.Error)
					{
						return ULSEventSeverity.Verbose;
					}
					return ULSEventSeverity.Error;
				}
				return ULSEventSeverity.Critical;
			}
			if (sev <= EventSeverity.SuccessAudit)
			{
				if (sev == EventSeverity.Warning || sev == EventSeverity.FailureAudit)
				{
					return ULSEventSeverity.Warning;
				}
				if (sev != EventSeverity.SuccessAudit)
				{
					return ULSEventSeverity.Verbose;
				}
			}
			else if (sev != EventSeverity.Information)
			{
				if (sev != EventSeverity.Success && sev != EventSeverity.Verbose)
				{
					return ULSEventSeverity.Verbose;
				}
				return ULSEventSeverity.Verbose;
			}
			return ULSEventSeverity.Informational;
		}

		// Token: 0x06005882 RID: 22658 RVA: 0x002A7D88 File Offset: 0x002A5F88
		internal static ULSTraceLevel TraceSeverityToULSTraceSeverity(TraceSeverity traceSeverity)
		{
			if (traceSeverity <= TraceSeverity.Monitorable)
			{
				if (traceSeverity == TraceSeverity.None)
				{
					return (ULSTraceLevel)0;
				}
				if (traceSeverity == TraceSeverity.Unexpected)
				{
					return ULSTraceLevel.Unexpected;
				}
				if (traceSeverity == TraceSeverity.Monitorable)
				{
					return ULSTraceLevel.Monitorable;
				}
			}
			else if (traceSeverity <= TraceSeverity.Medium)
			{
				if (traceSeverity == TraceSeverity.High)
				{
					return ULSTraceLevel.High;
				}
				if (traceSeverity == TraceSeverity.Medium)
				{
					return ULSTraceLevel.Medium;
				}
			}
			else
			{
				if (traceSeverity == TraceSeverity.Verbose)
				{
					return ULSTraceLevel.Verbose;
				}
				if (traceSeverity == TraceSeverity.VerboseEx)
				{
					return ULSTraceLevel.VerboseEx;
				}
			}
			return ULSTraceLevel.Verbose;
		}

		// Token: 0x06005883 RID: 22659 RVA: 0x002A7DE8 File Offset: 0x002A5FE8
		public void CreateTimerJob()
		{
			lock (SPDiagnosticsService.s_lock)
			{
				if (!base.Farm.WasJustCreated)
				{
					bool flag2 = false;
					int num = 0;
					while (!flag2)
					{
						try
						{
							SPDiagnosticsService.DiagnosticsServiceTimerJobDefinition value = base.Farm.TimerService.JobDefinitions.GetValue<SPDiagnosticsService.DiagnosticsServiceTimerJobDefinition>("DiagnosticsServiceTimerJobDefinition");
							if (value != null)
							{
								value.Delete();
							}
						}
						catch (ArgumentException)
						{
						}
						try
						{
							new SPDiagnosticsService.DiagnosticsServiceTimerJobDefinition("DiagnosticsServiceTimerJobDefinition", base.Farm.TimerService)
							{
								Schedule = new SPOneTimeSchedule(DateTime.Now)
							}.Update();
							flag2 = true;
						}
						catch (SPDuplicateObjectException ex)
						{
							ULS.SendTraceTag(2174991U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Scheduling DiagnosticsService Timer Job failed. {0}", new object[] { ex.ToString() });
						}
						catch (SPDeletedConcurrencyException ex2)
						{
							ULS.SendTraceTag(2174992U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Scheduling DiagnosticsService Timer Job failed. {0}", new object[] { ex2.ToString() });
						}
						if (!flag2)
						{
							if (++num > 50)
							{
								ULS.SendTraceTag(2174993U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Retry count for scheduling DiagnosticsService Timer Job hit maximum count {0}. Retrying stopped and throwing an SPException.", new object[] { 50.ToString(CultureInfo.CurrentCulture) });
								throw new SPException(SPResource.GetString("FailedToScheduleDiagnosticsServiceTimerJob", new object[0]));
							}
							Thread.Sleep(500 * num);
							ULS.SendTraceTag(2174994U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Retrying (attempt {0}) scheduling DiagnosticsService Timer Job", new object[] { num.ToString(CultureInfo.CurrentCulture) });
						}
					}
					ULS.SendTraceTag(1664186162U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully scheduled DiagnosticsService Timer Job");
				}
			}
		}

		// Token: 0x06005884 RID: 22660 RVA: 0x002A8000 File Offset: 0x002A6200
		internal void CreateWatsonOptInJob(SPServer server)
		{
			if (base.Farm.TimerService.Instances.Count <= 1)
			{
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPAdministrationServiceUtilities.SetWatsonHeadless(this.ErrorReportingAutomaticUpload);
					return;
				}
				try
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					administrationOperation.DoSetWatsonHeadless(this.ErrorReportingAutomaticUpload);
					return;
				}
				catch (RemotingException)
				{
					throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
				}
			}
			try
			{
				string text = "job-watson-policy" + ((server == null) ? "" : server.Name);
				new SPWatsonHeadlessOptInJobDefinition(text, base.Farm.TimerService, server)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
				ULS.SendTraceTag(1667655730U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Successfully scheduled Watson Headless Opt In Timer Job");
			}
			catch (ArgumentException)
			{
			}
		}

		// Token: 0x06005885 RID: 22661 RVA: 0x002A80E8 File Offset: 0x002A62E8
		private static void PushToRegistry(SPDiagnosticsService diagnosticsConfig, bool skipLogLocation)
		{
			ULS.SendTraceTag(4577364U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Pushing config to registry");
			if (diagnosticsConfig == null)
			{
				return;
			}
			string text = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";
			try
			{
				byte[] array = new byte[SPDiagnosticsService.MAX_THROTTLLING_CONFIG_SIZE];
				byte[] array2 = new byte[SPDiagnosticsService.MAX_THROTTLLING_CONFIG_SIZE];
				diagnosticsConfig.ConstructEventTraceConfig(array2, array, new List<SPDiagnosticsServiceBase> { diagnosticsConfig });
				using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(text))
				{
					if (registryKey != null)
					{
						registryKey.SetValue("EventThreshold", array, RegistryValueKind.Binary);
						registryKey.SetValue("TraceThreshold", array2, RegistryValueKind.Binary);
						SPDiagnosticsService local = SPDiagnosticsService.Local;
						if (!skipLogLocation)
						{
							registryKey.SetValue("LogDir", diagnosticsConfig.LogLocation, RegistryValueKind.String);
						}
						registryKey.SetValue("DaysToKeepLogs", diagnosticsConfig.DaysToKeepLogs, RegistryValueKind.DWord);
						registryKey.SetValue("LogMaxDiskSpaceUsageEnabled", diagnosticsConfig.LogMaxDiskSpaceUsageEnabled, RegistryValueKind.DWord);
						registryKey.SetValue("LogDiskSpaceUsageGB", diagnosticsConfig.LogDiskSpaceUsageGB, RegistryValueKind.DWord);
						registryKey.SetValue("LogCutInterval", diagnosticsConfig.LogCutInterval, RegistryValueKind.DWord);
						registryKey.SetValue("AllowLegacyTraceProviders", diagnosticsConfig.AllowLegacyTraceProviders, RegistryValueKind.DWord);
						if (local != null)
						{
							registryKey.SetValue("FloodProtectionEnabled", local.EventLogFloodProtectionEnabled, RegistryValueKind.DWord);
							registryKey.SetValue("FloodProtectionThreshold", local.EventLogFloodProtectionThreshold, RegistryValueKind.DWord);
							registryKey.SetValue("FloodProtectionTriggerPeriod", local.EventLogFloodProtectionTriggerPeriod, RegistryValueKind.DWord);
							registryKey.SetValue("FloodProtectionQuietPeriod", local.EventLogFloodProtectionQuietPeriod, RegistryValueKind.DWord);
							registryKey.SetValue("FloodProtectionNotifyInterval", local.EventLogFloodProtectionNotifyInterval, RegistryValueKind.DWord);
							registryKey.SetValue("WatsonEnabled", local.ErrorReportingEnabled, RegistryValueKind.DWord);
							registryKey.SetValue("DownloadErrorReportingUpdates", local.DownloadErrorReportingUpdates, RegistryValueKind.DWord);
							using (RegistryKey registryKey2 = registryKey.CreateSubKey("Diagnostics"))
							{
								if (registryKey2 != null)
								{
									registryKey2.SetValue("QMEnable", local.CEIPEnabled, RegistryValueKind.DWord);
									SPFarm farm = diagnosticsConfig.Farm;
									if (farm != null)
									{
										registryKey2.SetValue("UID", farm.Id.ToByteArray(), RegistryValueKind.Binary);
									}
								}
							}
						}
						ULS.SendTraceTag(1664186163U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully saved {0} config.", new object[] { diagnosticsConfig.GetType() });
					}
				}
			}
			catch (SecurityException ex)
			{
				ULS.SendTraceTag(4577365U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "SecurityException trying to save {0} config: {1}", new object[]
				{
					diagnosticsConfig.GetType(),
					ex.ToString()
				});
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(1664186164U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Unable to access registry to save {0} config: {1}", new object[]
				{
					diagnosticsConfig.GetType(),
					ex2.ToString()
				});
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(4577366U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Unexpected exception saving {0} config: {1}", new object[]
				{
					diagnosticsConfig.GetType(),
					ex3.ToString()
				});
				throw;
			}
		}

		// Token: 0x06005886 RID: 22662 RVA: 0x002A8494 File Offset: 0x002A6694
		internal static EventSeverity ValidateSeverity(EventSeverity eventSeverity)
		{
			if (eventSeverity <= EventSeverity.Error)
			{
				if (eventSeverity <= EventSeverity.ErrorServiceUnavailable)
				{
					if (eventSeverity == EventSeverity.None)
					{
						return EventSeverity.None;
					}
					if (eventSeverity != EventSeverity.ErrorServiceUnavailable)
					{
						goto IL_0060;
					}
				}
				else if (eventSeverity != EventSeverity.ErrorSecurityBreach && eventSeverity != EventSeverity.ErrorCritical)
				{
					if (eventSeverity != EventSeverity.Error)
					{
						goto IL_0060;
					}
					return EventSeverity.Error;
				}
				return EventSeverity.ErrorCritical;
			}
			if (eventSeverity <= EventSeverity.SuccessAudit)
			{
				if (eventSeverity == EventSeverity.Warning || eventSeverity == EventSeverity.FailureAudit)
				{
					return EventSeverity.Warning;
				}
				if (eventSeverity != EventSeverity.SuccessAudit)
				{
					goto IL_0060;
				}
			}
			else if (eventSeverity != EventSeverity.Information)
			{
				if (eventSeverity != EventSeverity.Success && eventSeverity != EventSeverity.Verbose)
				{
					goto IL_0060;
				}
				return EventSeverity.Verbose;
			}
			return EventSeverity.Information;
			IL_0060:
			throw new ArgumentOutOfRangeException("eventSeverity");
		}

		// Token: 0x06005887 RID: 22663 RVA: 0x002A850C File Offset: 0x002A670C
		internal static TraceSeverity ValidateSeverity(TraceSeverity traceSeverity)
		{
			if (traceSeverity <= TraceSeverity.Monitorable)
			{
				if (traceSeverity != TraceSeverity.None && traceSeverity != TraceSeverity.Unexpected && traceSeverity != TraceSeverity.Monitorable)
				{
					goto IL_0037;
				}
			}
			else if (traceSeverity <= TraceSeverity.Medium)
			{
				if (traceSeverity != TraceSeverity.High && traceSeverity != TraceSeverity.Medium)
				{
					goto IL_0037;
				}
			}
			else if (traceSeverity != TraceSeverity.Verbose && traceSeverity != TraceSeverity.VerboseEx)
			{
				goto IL_0037;
			}
			return traceSeverity;
			IL_0037:
			throw new ArgumentOutOfRangeException("traceSeverity");
		}

		// Token: 0x06005888 RID: 22664 RVA: 0x002A8770 File Offset: 0x002A6970
		[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
		public IEnumerable<IDiagnosticsLevel> GetItems()
		{
			foreach (SPDiagnosticsArea area in base.Areas)
			{
				foreach (SPDiagnosticsCategory cat in area.Categories)
				{
					yield return cat;
				}
			}
			yield break;
		}

		// Token: 0x06005889 RID: 22665 RVA: 0x002A8790 File Offset: 0x002A6990
		[Obsolete("directly modify severities on SPDiagnosticsCategory")]
		public void SetItem(int key, TraceSeverity traceSeverity, EventSeverity eventSeverity)
		{
			SPDiagnosticsCategory spdiagnosticsCategory = null;
			foreach (SPDiagnosticsArea spdiagnosticsArea in base.Areas)
			{
				spdiagnosticsCategory = spdiagnosticsArea.Categories[(uint)key];
				if (spdiagnosticsCategory != null)
				{
					break;
				}
			}
			if (spdiagnosticsCategory == null)
			{
				return;
			}
			spdiagnosticsCategory.TraceSeverity = traceSeverity;
			spdiagnosticsCategory.EventSeverity = eventSeverity;
		}

		// Token: 0x0600588A RID: 22666 RVA: 0x002A87FC File Offset: 0x002A69FC
		[Obsolete("directly modify severities on SPDiagnosticsCategory")]
		public void SetItem(IDiagnosticsLevel item, TraceSeverity traceSeverity, EventSeverity eventSeverity)
		{
			if (item == null)
			{
				return;
			}
			IDiagnosticsLevel item2 = this.GetItem(item.Id);
			if (item2 != null)
			{
				item2.TraceSeverity = traceSeverity;
				item2.EventSeverity = eventSeverity;
			}
		}

		// Token: 0x0600588B RID: 22667 RVA: 0x002A882C File Offset: 0x002A6A2C
		[Obsolete("directly modify severities on SPDiagnosticsCategory")]
		public void ResetItem(IDiagnosticsLevel item)
		{
			if (item == null)
			{
				return;
			}
			SPDiagnosticsCategory spdiagnosticsCategory = this.GetItem(item.Id) as SPDiagnosticsCategory;
			if (spdiagnosticsCategory == null)
			{
				return;
			}
			spdiagnosticsCategory.ResetToDefaults();
		}

		// Token: 0x0600588C RID: 22668 RVA: 0x002A885C File Offset: 0x002A6A5C
		[Obsolete("directly modify severities on SPDiagnosticsCategory")]
		public void ResetItem(int key)
		{
			SPDiagnosticsCategory spdiagnosticsCategory = this.GetItem(key) as SPDiagnosticsCategory;
			if (spdiagnosticsCategory == null)
			{
				return;
			}
			spdiagnosticsCategory.ResetToDefaults();
		}

		// Token: 0x0600588D RID: 22669 RVA: 0x002A8884 File Offset: 0x002A6A84
		[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
		public IDiagnosticsLevel GetItem(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			foreach (SPDiagnosticsArea spdiagnosticsArea in base.Areas)
			{
				foreach (SPDiagnosticsCategory spdiagnosticsCategory in spdiagnosticsArea.Categories)
				{
					if (string.Compare(name, spdiagnosticsCategory.Name, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, spdiagnosticsCategory.LocalizedName, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return spdiagnosticsCategory;
					}
				}
			}
			return null;
		}

		// Token: 0x0600588E RID: 22670 RVA: 0x002A8938 File Offset: 0x002A6B38
		[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
		public IDiagnosticsLevel GetItem(int key)
		{
			foreach (SPDiagnosticsArea spdiagnosticsArea in base.Areas)
			{
				SPDiagnosticsCategory spdiagnosticsCategory = spdiagnosticsArea.Categories[(uint)key];
				if (spdiagnosticsCategory != null)
				{
					return spdiagnosticsCategory;
				}
			}
			return null;
		}

		// Token: 0x0600588F RID: 22671 RVA: 0x002A8998 File Offset: 0x002A6B98
		private void SecureSession(bool fAddAccess, string localAccountName, Guid sessionGuid, uint right)
		{
			SecurityIdentifier securityIdentifier = null;
			NTAccount ntaccount = new NTAccount(Environment.MachineName, localAccountName);
			try
			{
				securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
			}
			catch (IdentityNotMappedException)
			{
			}
			if (securityIdentifier != null)
			{
				this.SecureSession(fAddAccess, securityIdentifier, sessionGuid, right);
			}
		}

		// Token: 0x06005890 RID: 22672 RVA: 0x002A89F4 File Offset: 0x002A6BF4
		private void SecureSession(bool fAddAccess, SecurityIdentifier sid, Guid sessionGuid, uint right)
		{
			if (sid != null)
			{
				byte[] array = new byte[sid.BinaryLength];
				sid.GetBinaryForm(array, 0);
				SPDiagnosticsService.NativeMethods.EventAccessControl(ref sessionGuid, 2U, array, right, fAddAccess);
			}
		}

		// Token: 0x06005891 RID: 22673 RVA: 0x002A8A2C File Offset: 0x002A6C2C
		internal static void EnsureLogDirectory(string directoryName)
		{
			if (directoryName == null)
			{
				throw new ArgumentNullException("directoryName");
			}
			directoryName = Environment.ExpandEnvironmentVariables(directoryName);
			DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
			try
			{
				if (!directoryInfo.Exists)
				{
					ULS.SendTraceTag(1667643248U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "creating logfile directory at {0}", new object[] { directoryName });
					if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
					{
						directoryInfo = SPServer.CreateDirectory(directoryName, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
					}
					else
					{
						SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
						administrationOperation.DoDirectoryCreate(directoryName, false, 1);
						directoryInfo = new DirectoryInfo(directoryName);
					}
				}
				SPDiagnosticsService.GrantFolderPermissions(directoryInfo);
			}
			catch (RemotingException)
			{
				ULSEvent.eventULSFailedToCreateTraceLog.Send(directoryInfo.FullName, 0, SPResource.GetString("CannotContactAdminService", new object[] { string.Empty }));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667643249U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "The following error occurred while trying to create the log directory {0}: {1}", new object[]
				{
					directoryName,
					ex.ToString()
				});
				ULSEvent.eventULSFailedToCreateUsageLog.Send(directoryInfo.FullName, 0, ex.Message);
			}
		}

		// Token: 0x06005892 RID: 22674 RVA: 0x002A8B48 File Offset: 0x002A6D48
		private static void GrantFolderPermissions(DirectoryInfo rootDi)
		{
			ULS.SendTraceTag(1667643250U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "applying ACLs to logfile directory");
			rootDi.Refresh();
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPServer.ResetAcl(rootDi, SPAclGroupAccessLevel.WSSWPG_ReadExecute, true);
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoResetAcl(rootDi.FullName, 1, true, true);
			}
			DirectorySecurity directorySecurity = rootDi.GetAccessControl();
			if (!directorySecurity.AreAccessRulesCanonical)
			{
				directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl<DirectorySecurity>(directorySecurity);
			}
			FileSystemAccessRule fileSystemAccessRule = new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null), FileSystemRights.ReadData | FileSystemRights.WriteData | FileSystemRights.AppendData | FileSystemRights.ReadExtendedAttributes | FileSystemRights.WriteExtendedAttributes | FileSystemRights.DeleteSubdirectoriesAndFiles | FileSystemRights.ReadAttributes | FileSystemRights.WriteAttributes | FileSystemRights.ReadPermissions, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
			directorySecurity.RemoveAccessRuleAll(fileSystemAccessRule);
			directorySecurity.AddAccessRule(fileSystemAccessRule);
			fileSystemAccessRule = new FileSystemAccessRule(SPServer.AdminProcessGroup.Value, FileSystemRights.ReadData | FileSystemRights.WriteData | FileSystemRights.AppendData | FileSystemRights.ReadExtendedAttributes | FileSystemRights.WriteExtendedAttributes | FileSystemRights.DeleteSubdirectoriesAndFiles | FileSystemRights.ReadAttributes | FileSystemRights.WriteAttributes | FileSystemRights.ReadPermissions, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
			directorySecurity.RemoveAccessRuleAll(fileSystemAccessRule);
			directorySecurity.AddAccessRule(fileSystemAccessRule);
			fileSystemAccessRule = new FileSystemAccessRule(SPServer.UserProcessGroup.Value, FileSystemRights.ReadData | FileSystemRights.WriteData | FileSystemRights.AppendData | FileSystemRights.ReadExtendedAttributes | FileSystemRights.WriteExtendedAttributes | FileSystemRights.DeleteSubdirectoriesAndFiles | FileSystemRights.ReadAttributes | FileSystemRights.WriteAttributes | FileSystemRights.ReadPermissions, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
			directorySecurity.RemoveAccessRuleAll(fileSystemAccessRule);
			directorySecurity.AddAccessRule(fileSystemAccessRule);
			fileSystemAccessRule = new FileSystemAccessRule(SPServer.FarmAdminGroup.Value, FileSystemRights.ReadData | FileSystemRights.WriteData | FileSystemRights.AppendData | FileSystemRights.ReadExtendedAttributes | FileSystemRights.WriteExtendedAttributes | FileSystemRights.DeleteSubdirectoriesAndFiles | FileSystemRights.ReadAttributes | FileSystemRights.WriteAttributes | FileSystemRights.ReadPermissions, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
			directorySecurity.RemoveAccessRuleAll(fileSystemAccessRule);
			directorySecurity.AddAccessRule(fileSystemAccessRule);
			rootDi.SetAccessControl(directorySecurity);
		}

		// Token: 0x06005893 RID: 22675 RVA: 0x002A8C4C File Offset: 0x002A6E4C
		public override void Provision()
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.RestrictedCodeSid, null);
			SecurityIdentifier securityIdentifier2 = new SecurityIdentifier(SPDiagnosticsService.UlsCapSid);
			this.SecureSession(true, "WSS_WPG", base.Farm.TraceSessionGuid, 512U);
			this.SecureSession(true, "WSS_ADMIN_WPG", base.Farm.TraceSessionGuid, 1183743U);
			this.SecureSession(true, "WSS_RESTRICTED_WPG_V4", base.Farm.TraceSessionGuid, 512U);
			this.SecureSession(true, securityIdentifier, base.Farm.TraceSessionGuid, 512U);
			this.SecureSession(true, securityIdentifier2, base.Farm.TraceSessionGuid, 512U);
			this.SecureSession(true, "WSS_WPG", SPUsageManager.TraceProvider.ETWSessionGuid, 512U);
			this.SecureSession(true, "WSS_ADMIN_WPG", SPUsageManager.TraceProvider.ETWSessionGuid, 1183743U);
			this.SecureSession(true, "WSS_RESTRICTED_WPG_V4", SPUsageManager.TraceProvider.ETWSessionGuid, 512U);
			this.SecureSession(true, securityIdentifier, SPUsageManager.TraceProvider.ETWSessionGuid, 512U);
			this.SecureSession(true, securityIdentifier2, SPUsageManager.TraceProvider.ETWSessionGuid, 512U);
			this.SecureSession(true, "WSS_WPG", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 512U);
			this.SecureSession(true, "WSS_ADMIN_WPG", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 1183743U);
			this.SecureSession(true, "WSS_RESTRICTED_WPG_V4", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 512U);
			this.SecureSession(true, securityIdentifier, SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 512U);
			this.SecureSession(true, securityIdentifier2, SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 512U);
			if (SPAdvApi32.ServiceExists(SPConstants.TraceServiceName))
			{
				SPAdvApi32.CheckRestartService(SPConstants.TraceServiceName);
			}
			string text = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "LogDir", null) as string;
			if (text != null)
			{
				try
				{
					text = Environment.ExpandEnvironmentVariables(text);
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					DirectoryInfo directoryInfo = new DirectoryInfo(text);
					DirectorySecurity accessControl = directoryInfo.GetAccessControl();
					if (!accessControl.AreAccessRulesCanonical)
					{
						SPDiagnosticsService.CanonicalizeAcl<DirectorySecurity>(accessControl);
					}
					accessControl.SetAccessRuleProtection(true, false);
					accessControl.SetAccessRule(new FileSystemAccessRule("WSS_WPG", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule("WSS_ADMIN_WPG", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule("WSS_RESTRICTED_WPG_V4", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null), FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					directoryInfo.SetAccessControl(accessControl);
				}
				catch (UnauthorizedAccessException)
				{
					ULS.ShipAssertTag(1664186165U, ULSCat.msoulscat_ULS, false, "Cannot edit the ACL for current directory {0}", new object[] { text });
				}
			}
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
			string text2 = Path.Combine(folderPath, "Microsoft\\Windows\\Wer\\ReportQueue");
			string text3 = Path.Combine(folderPath, "Microsoft\\Windows\\Wer\\ReportArchive");
			string[] array = new string[] { text2, text3 };
			foreach (string text4 in array)
			{
				if (Directory.Exists(text4))
				{
					DirectoryInfo directoryInfo2 = new DirectoryInfo(text4);
					DirectorySecurity accessControl2 = directoryInfo2.GetAccessControl();
					if (!accessControl2.AreAccessRulesCanonical)
					{
						SPDiagnosticsService.CanonicalizeAcl<DirectorySecurity>(accessControl2);
					}
					accessControl2.SetAccessRule(new FileSystemAccessRule("WSS_WPG", FileSystemRights.ReadData | FileSystemRights.AppendData, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					directoryInfo2.SetAccessControl(accessControl2);
				}
			}
			SPDiagnosticsService.PushToRegistry(this, false);
			base.Provision();
		}

		// Token: 0x06005894 RID: 22676 RVA: 0x002A8FC0 File Offset: 0x002A71C0
		private static void CanonicalizeAcl<T>(T passedAcl) where T : FileSystemSecurity, new()
		{
			T t = new T();
			foreach (object obj in passedAcl.GetAccessRules(true, true, typeof(SecurityIdentifier)))
			{
				FileSystemAccessRule fileSystemAccessRule = (FileSystemAccessRule)obj;
				t.AddAccessRule(fileSystemAccessRule);
			}
			passedAcl.SetSecurityDescriptorSddlForm(t.GetSecurityDescriptorSddlForm(AccessControlSections.Access), AccessControlSections.Access);
		}

		// Token: 0x06005895 RID: 22677 RVA: 0x002A9058 File Offset: 0x002A7258
		public override bool OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.SetParameter("CEIPEnabled", this.CEIPEnabled);
			info.SetParameter("ErrorReportingEnabled", this.ErrorReportingEnabled);
			info.SetParameter("DownloadErrorReportingUpdates", this.DownloadErrorReportingUpdates);
			info.SetParameter("AppAnalyticsAutomaticUpload", this.AppAnalyticsAutomaticUpload);
			return base.OnBackup(sender, info);
		}

		// Token: 0x06005896 RID: 22678 RVA: 0x002A90D4 File Offset: 0x002A72D4
		public override bool OnRestore(object sender, SPRestoreInformation info)
		{
			bool flag = base.OnRestore(sender, info);
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			bool parameterAsBool = info.GetParameterAsBool("CEIPEnabled", this.CEIPEnabled);
			bool parameterAsBool2 = info.GetParameterAsBool("ErrorReportingEnabled", this.ErrorReportingEnabled);
			bool parameterAsBool3 = info.GetParameterAsBool("DownloadErrorReportingUpdates", this.DownloadErrorReportingUpdates);
			bool parameterAsBool4 = info.GetParameterAsBool("AppAnalyticsAutomaticUpload", this.AppAnalyticsAutomaticUpload);
			if (parameterAsBool != this.CEIPEnabled || parameterAsBool2 != this.ErrorReportingEnabled || parameterAsBool3 != this.DownloadErrorReportingUpdates || parameterAsBool4 != this.AppAnalyticsAutomaticUpload)
			{
				info.Log(SPBackupRestoreLogSeverity.WorkItem, SPResource.GetString("RestoreFarmSqmAndWatsonNotRestored", new object[0]));
			}
			return flag;
		}

		// Token: 0x06005897 RID: 22679 RVA: 0x002A9180 File Offset: 0x002A7380
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			SPFarm farm = base.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				string value = initializationSettings.GetValue<string>("DiagnosticsULSLocation");
				if (!string.IsNullOrEmpty(value))
				{
					this.LogLocation = value;
				}
				if (initializationSettings.ContainsKey("DiagnosticsLogCutInterval"))
				{
					this.LogCutInterval = initializationSettings.GetValue<int>("DiagnosticsLogCutInterval");
				}
				if (initializationSettings.ContainsKey("DiagnosticsEventLogFloodProtectionEnabled"))
				{
					this.EventLogFloodProtectionEnabled = initializationSettings.GetValue<bool>("DiagnosticsEventLogFloodProtectionEnabled");
				}
				if (initializationSettings.ContainsKey("DiagnosticsLogMaxDiskSpaceUsageEnabled"))
				{
					this.LogMaxDiskSpaceUsageEnabled = initializationSettings.GetValue<bool>("DiagnosticsLogMaxDiskSpaceUsageEnabled");
				}
				if (initializationSettings.ContainsKey("DiagnosticsLogDiskSpaceUsageGB"))
				{
					this.LogDiskSpaceUsageGB = initializationSettings.GetValue<int>("DiagnosticsLogDiskSpaceUsageGB");
				}
				if (initializationSettings.ContainsKey("BrowserCEIPEnabled"))
				{
					this.CEIPEnabled = initializationSettings.GetValue<bool>("BrowserCEIPEnabled");
				}
				if (initializationSettings.ContainsKey("ErrorReportingEnabled"))
				{
					this.ErrorReportingEnabled = initializationSettings.GetValue<bool>("ErrorReportingEnabled");
				}
				if (initializationSettings.ContainsKey("DownloadErrorReportingUpdates"))
				{
					this.DownloadErrorReportingUpdates = initializationSettings.GetValue<bool>("DownloadErrorReportingUpdates");
				}
				if (initializationSettings.ContainsKey("ErrorReportingAutomaticUpload"))
				{
					this.ErrorReportingAutomaticUpload = initializationSettings.GetValue<bool>("ErrorReportingAutomaticUpload");
				}
				if (initializationSettings.ContainsKey("ClientPerformanceMeasurementEnabled"))
				{
					this.ClientPerformanceMeasurementEnabled = initializationSettings.GetValue<bool>("ClientPerformanceMeasurementEnabled");
				}
				this.AppAnalyticsAutomaticUpload = initializationSettings.GetValueOrDefault<bool>("AppAnalyticsAutomaticUploadEnabled", this.AppAnalyticsAutomaticUpload);
			}
		}

		// Token: 0x06005898 RID: 22680 RVA: 0x002ABAC8 File Offset: 0x002A9CC8
		protected override IEnumerable<SPDiagnosticsArea> ProvideAreas()
		{
			yield return new SPDiagnosticsArea("Business Connectivity Services", 623575040U, 623575040U, false, new List<SPDiagnosticsCategory>
			{
				new SPDiagnosticsCategory("Business Data", null, TraceSeverity.Medium, EventSeverity.Information, 623607828U, 38973460U, false, false)
			});
			yield return new SPDiagnosticsArea("Services Infrastructure", 1328742400U, 1328742400U, false, new List<SPDiagnosticsCategory>
			{
				new SPDiagnosticsCategory("Browser Uls Logs", null, TraceSeverity.Medium, EventSeverity.Information, 1328775169U, 83046401U, false, false),
				new SPDiagnosticsCategory("bUls Beacon", null, TraceSeverity.Medium, EventSeverity.Information, 1328775170U, 83046402U, false, false),
				new SPDiagnosticsCategory("bUls Caching Host", null, TraceSeverity.Medium, EventSeverity.Information, 1328775172U, 83046404U, false, false),
				new SPDiagnosticsCategory("bUls Client Core", null, TraceSeverity.Medium, EventSeverity.Information, 1328775173U, 83046405U, false, false),
				new SPDiagnosticsCategory("bUls Upload Listener", null, TraceSeverity.Medium, EventSeverity.Information, 1328775174U, 83046406U, false, false),
				new SPDiagnosticsCategory("bUls Uploader", null, TraceSeverity.Medium, EventSeverity.Information, 1328775171U, 83046403U, false, false),
				new SPDiagnosticsCategory("Configuration", null, TraceSeverity.Medium, EventSeverity.Information, 1328775179U, 83046411U, false, false),
				new SPDiagnosticsCategory("Globalization", null, TraceSeverity.Medium, EventSeverity.Information, 1328775183U, 83046415U, false, false),
				new SPDiagnosticsCategory("Identity", null, TraceSeverity.Medium, EventSeverity.Information, 1328775185U, 83046417U, false, false),
				new SPDiagnosticsCategory("Office Log Sanitizer", null, TraceSeverity.Medium, EventSeverity.Information, 1328775176U, 83046408U, false, false),
				new SPDiagnosticsCategory("Office Performance Tracing", null, TraceSeverity.Medium, EventSeverity.Information, 1328775182U, 83046414U, false, false),
				new SPDiagnosticsCategory("Office Service Finder", null, TraceSeverity.Medium, EventSeverity.Information, 1328775180U, 83046412U, false, false),
				new SPDiagnosticsCategory("Services Infrastructure Assert", null, TraceSeverity.Medium, EventSeverity.Information, 1328775178U, 83046410U, false, false),
				new SPDiagnosticsCategory("Services Infrastructure Br Err", null, TraceSeverity.Medium, EventSeverity.Information, 1328775177U, 83046409U, false, false),
				new SPDiagnosticsCategory("Services Infrastructure Health", null, TraceSeverity.Medium, EventSeverity.Information, 1328775181U, 83046413U, false, false),
				new SPDiagnosticsCategory("Services Infrastructure Logging", null, TraceSeverity.Medium, EventSeverity.Information, 1328775175U, 83046407U, false, false),
				new SPDiagnosticsCategory("Unrepresented Portable Log Cats", null, TraceSeverity.Medium, EventSeverity.Information, 1328775184U, 83046416U, false, false)
			});
			yield return new SPDiagnosticsArea("SharePoint Foundation", 1874264064U, 1874264064U, false, new List<SPDiagnosticsCategory>
			{
				new SPDiagnosticsCategory("Unknown", null, TraceSeverity.Medium, EventSeverity.Error, 0U, uint.MaxValue, true, true),
				new SPDiagnosticsCategory("Abs", null, TraceSeverity.Medium, EventSeverity.Information, 1874296929U, 117141601U, false, false),
				new SPDiagnosticsCategory("Alerts", null, TraceSeverity.Medium, EventSeverity.Information, 1874296886U, 117141558U, false, false),
				new SPDiagnosticsCategory("App Auth", null, TraceSeverity.Medium, EventSeverity.Information, 1874296921U, 117141593U, false, false),
				new SPDiagnosticsCategory("App Deployment", null, TraceSeverity.Medium, EventSeverity.Information, 1874296877U, 117141549U, false, false),
				new SPDiagnosticsCategory("App Hosting Quota Management", null, TraceSeverity.Medium, EventSeverity.Information, 1874296917U, 117141589U, false, false),
				new SPDiagnosticsCategory("App Management", null, TraceSeverity.Medium, EventSeverity.Information, 1874296893U, 117141565U, false, false),
				new SPDiagnosticsCategory("App Marketplace", null, TraceSeverity.Medium, EventSeverity.Information, 1874296894U, 117141566U, false, false),
				new SPDiagnosticsCategory("App Monitoring", null, TraceSeverity.Medium, EventSeverity.Information, 1874296918U, 117141590U, false, false),
				new SPDiagnosticsCategory("App Site Contexts", null, TraceSeverity.Medium, EventSeverity.Information, 1874296916U, 117141588U, false, false),
				new SPDiagnosticsCategory("Application Authentication", null, TraceSeverity.Medium, EventSeverity.Information, 1874296897U, 117141569U, false, false),
				new SPDiagnosticsCategory("Asp Runtime", null, TraceSeverity.Medium, EventSeverity.Information, 1874296922U, 117141594U, false, false),
				new SPDiagnosticsCategory("Audience Validation", null, TraceSeverity.Medium, EventSeverity.Information, 1874296945U, 117141617U, false, false),
				new SPDiagnosticsCategory("Audit Optics", null, TraceSeverity.Medium, EventSeverity.Information, 1874296927U, 117141599U, false, false),
				new SPDiagnosticsCategory("Auditing", null, TraceSeverity.Medium, EventSeverity.Information, 1874296903U, 117141575U, false, false),
				new SPDiagnosticsCategory("Authentication Authorization", null, TraceSeverity.Medium, EventSeverity.Information, 1874296900U, 117141572U, false, false),
				new SPDiagnosticsCategory("Azure Access Control", null, TraceSeverity.Medium, EventSeverity.Information, 1874296898U, 117141570U, false, false),
				new SPDiagnosticsCategory("Backup and Restore", null, TraceSeverity.Medium, EventSeverity.Information, 1874296833U, 117141505U, false, false),
				new SPDiagnosticsCategory("BEC Web Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296907U, 117141579U, false, false),
				new SPDiagnosticsCategory("Browser SQM", null, TraceSeverity.Medium, EventSeverity.Information, 1874296888U, 117141560U, false, false),
				new SPDiagnosticsCategory("Business Data", null, TraceSeverity.Medium, EventSeverity.Information, 1874296852U, 117141524U, false, false),
				new SPDiagnosticsCategory("Claims Authentication", null, TraceSeverity.Medium, EventSeverity.Information, 1874296879U, 117141551U, false, false),
				new SPDiagnosticsCategory("Client File Access", null, TraceSeverity.Medium, EventSeverity.Information, 1874296882U, 117141554U, false, false),
				new SPDiagnosticsCategory("Cloud DNS", null, TraceSeverity.Medium, EventSeverity.Information, 1874296947U, 117141619U, false, false),
				new SPDiagnosticsCategory("Cobalt", null, TraceSeverity.Medium, EventSeverity.Information, 1874296895U, 117141567U, false, false),
				new SPDiagnosticsCategory("Compliance Settings", null, TraceSeverity.Medium, EventSeverity.Information, 1874296948U, 117141620U, false, false),
				new SPDiagnosticsCategory("Config Cache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296939U, 117141611U, false, false),
				new SPDiagnosticsCategory("Config DB", null, TraceSeverity.Medium, EventSeverity.Information, 1874296940U, 117141612U, false, false),
				new SPDiagnosticsCategory("Configuration", null, TraceSeverity.Medium, EventSeverity.Warning, 1874296834U, 117141506U, false, false),
				new SPDiagnosticsCategory("Content Migration", null, TraceSeverity.Medium, EventSeverity.Information, 1874296884U, 117141556U, false, false),
				new SPDiagnosticsCategory("CSOM", null, TraceSeverity.Medium, EventSeverity.Information, 1874296910U, 117141582U, false, false),
				new SPDiagnosticsCategory("CSOM Api", null, TraceSeverity.Medium, EventSeverity.Information, 1874296911U, 117141583U, false, false),
				new SPDiagnosticsCategory("Data Source Control", null, TraceSeverity.Medium, EventSeverity.Information, 1874296858U, 117141530U, false, false),
				new SPDiagnosticsCategory("Database", null, TraceSeverity.Medium, EventSeverity.Information, 1874296835U, 117141507U, false, false),
				new SPDiagnosticsCategory("Database Extensions", null, TraceSeverity.Medium, EventSeverity.Information, 1874296867U, 117141539U, false, false),
				new SPDiagnosticsCategory("Dev Events", null, TraceSeverity.Medium, EventSeverity.Information, 1874296915U, 117141587U, false, false),
				new SPDiagnosticsCategory("DistributedCache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296891U, 117141563U, false, false),
				new SPDiagnosticsCategory("Doc Conversion Communication", null, TraceSeverity.Medium, EventSeverity.Information, 1874296855U, 117141527U, false, false),
				new SPDiagnosticsCategory("Doc Conversion Timer Job", null, TraceSeverity.Medium, EventSeverity.Information, 1874296856U, 117141528U, false, false),
				new SPDiagnosticsCategory("Document Move", null, TraceSeverity.Medium, EventSeverity.Information, 1874296913U, 117141585U, false, false),
				new SPDiagnosticsCategory("Document Sharing", null, TraceSeverity.Medium, EventSeverity.Information, 1874296909U, 117141581U, false, false),
				new SPDiagnosticsCategory("Dynamic Claims", null, TraceSeverity.Medium, EventSeverity.Information, 1874296952U, 117141624U, false, false),
				new SPDiagnosticsCategory("E-Mail", null, TraceSeverity.Medium, EventSeverity.Information, 1874296836U, 117141508U, false, false),
				new SPDiagnosticsCategory("Expression Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296857U, 117141529U, false, false),
				new SPDiagnosticsCategory("Feature Infrastructure", null, TraceSeverity.Medium, EventSeverity.Information, 1874296837U, 117141509U, false, false),
				new SPDiagnosticsCategory("Fields", null, TraceSeverity.Medium, EventSeverity.Information, 1874296838U, 117141510U, false, false),
				new SPDiagnosticsCategory("Files", null, TraceSeverity.Medium, EventSeverity.Information, 1874296899U, 117141571U, false, false),
				new SPDiagnosticsCategory("Flighting Infrastructure", null, TraceSeverity.Medium, EventSeverity.Information, 1874296925U, 117141597U, false, false),
				new SPDiagnosticsCategory("General", null, TraceSeverity.Medium, EventSeverity.Information, 1874296839U, 117141511U, false, false),
				new SPDiagnosticsCategory("Health", null, TraceSeverity.Medium, EventSeverity.Information, 1874296840U, 117141512U, false, false),
				new SPDiagnosticsCategory("Http Cookies", null, TraceSeverity.Medium, EventSeverity.Information, 1874296969U, 117141641U, false, false),
				new SPDiagnosticsCategory("Http Throttling", null, TraceSeverity.Medium, EventSeverity.Information, 1874296850U, 117141522U, false, false),
				new SPDiagnosticsCategory("Information Rights Management", null, TraceSeverity.Medium, EventSeverity.Information, 1874296841U, 117141513U, false, false),
				new SPDiagnosticsCategory("Kill Switch", null, TraceSeverity.Medium, EventSeverity.Information, 1874296946U, 117141618U, false, false),
				new SPDiagnosticsCategory("Legacy Workflow Infrastructure", null, TraceSeverity.Medium, EventSeverity.Information, 1874296849U, 117141521U, false, false),
				new SPDiagnosticsCategory("List Uniqueness", null, TraceSeverity.Medium, EventSeverity.Information, 1874296876U, 117141548U, false, false),
				new SPDiagnosticsCategory("Logging Correlation Data", null, TraceSeverity.Medium, EventSeverity.Information, 1874296971U, 71729154U, false, true),
				new SPDiagnosticsCategory("Lookup Relationships", null, TraceSeverity.Medium, EventSeverity.Information, 1874296875U, 117141547U, false, false),
				new SPDiagnosticsCategory("Marketplace Web Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296914U, 117141586U, false, false),
				new SPDiagnosticsCategory("Micro Services", null, TraceSeverity.Medium, EventSeverity.Information, 1874296949U, 117141621U, false, false),
				new SPDiagnosticsCategory("Micro Trace", null, TraceSeverity.Medium, EventSeverity.Information, 1874296973U, 71729156U, false, true),
				new SPDiagnosticsCategory("Migration", null, TraceSeverity.Medium, EventSeverity.Information, 1874296928U, 117141600U, false, false),
				new SPDiagnosticsCategory("Monitoring", null, TraceSeverity.Medium, EventSeverity.Information, 1874296880U, 117141552U, false, false),
				new SPDiagnosticsCategory("Mount Point", null, TraceSeverity.Medium, EventSeverity.Information, 1874296930U, 117141602U, false, false),
				new SPDiagnosticsCategory("MultiGeo", null, TraceSeverity.Medium, EventSeverity.Information, 1874296958U, 117141630U, false, false),
				new SPDiagnosticsCategory("Network Telemetry", null, TraceSeverity.Medium, EventSeverity.Information, 1874296943U, 117141615U, false, false),
				new SPDiagnosticsCategory("Network Usage", null, TraceSeverity.Medium, EventSeverity.Information, 1874296905U, 117141577U, false, false),
				new SPDiagnosticsCategory("Object Cache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296878U, 117141550U, false, false),
				new SPDiagnosticsCategory("Office Parser", null, TraceSeverity.Medium, EventSeverity.Information, 1874296890U, 117141562U, false, false),
				new SPDiagnosticsCategory("Online App Principal", null, TraceSeverity.Medium, EventSeverity.Information, 1874296923U, 117141595U, false, false),
				new SPDiagnosticsCategory("Performance", null, TraceSeverity.Medium, EventSeverity.Information, 1874296881U, 117141553U, false, false),
				new SPDiagnosticsCategory("Policy Enforcement", null, TraceSeverity.Medium, EventSeverity.Information, 1874296951U, 117141623U, false, false),
				new SPDiagnosticsCategory("PowerShell", null, TraceSeverity.Medium, EventSeverity.Information, 1874296853U, 117141525U, false, false),
				new SPDiagnosticsCategory("Public and Private CDN", null, TraceSeverity.Medium, EventSeverity.Information, 1874296954U, 117141626U, false, false),
				new SPDiagnosticsCategory("Related Items", null, TraceSeverity.Medium, EventSeverity.Information, 1874296908U, 117141580U, false, false),
				new SPDiagnosticsCategory("Request Management", null, TraceSeverity.Medium, EventSeverity.Information, 1874296892U, 117141564U, false, false),
				new SPDiagnosticsCategory("Resolve", null, TraceSeverity.Medium, EventSeverity.Information, 1874296932U, 117141604U, false, false),
				new SPDiagnosticsCategory("RESTful List Data", null, TraceSeverity.Medium, EventSeverity.Information, 1874296912U, 117141584U, false, false),
				new SPDiagnosticsCategory("Runtime", null, TraceSeverity.Medium, EventSeverity.Information, 1874296842U, 117141514U, false, false),
				new SPDiagnosticsCategory("Sandboxed Code Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296870U, 117141542U, false, false),
				new SPDiagnosticsCategory("Search", null, TraceSeverity.Medium, EventSeverity.Information, 1874296931U, 117141603U, false, false),
				new SPDiagnosticsCategory("Security", null, TraceSeverity.Medium, EventSeverity.Information, 1874296902U, 117141574U, false, false),
				new SPDiagnosticsCategory("Security Token", null, TraceSeverity.Medium, EventSeverity.Information, 1874296956U, 117141628U, false, false),
				new SPDiagnosticsCategory("Security Token Handler", null, TraceSeverity.Medium, EventSeverity.Information, 1874296959U, 117141631U, false, false),
				new SPDiagnosticsCategory("Security Token Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296950U, 117141622U, false, false),
				new SPDiagnosticsCategory("Security Token Service Caller", null, TraceSeverity.Medium, EventSeverity.Information, 1874296960U, 117141632U, false, false),
				new SPDiagnosticsCategory("Send To External Repository", null, TraceSeverity.Medium, EventSeverity.Information, 1874296904U, 117141576U, false, false),
				new SPDiagnosticsCategory("Server Help", null, TraceSeverity.Medium, EventSeverity.Information, 1874296843U, 117141515U, false, false),
				new SPDiagnosticsCategory("Service Connections", null, TraceSeverity.Medium, EventSeverity.Information, 1874296889U, 117141561U, false, false),
				new SPDiagnosticsCategory("SharePoint Federated Directory API", null, TraceSeverity.Medium, EventSeverity.Information, 1874296944U, 117141616U, false, false),
				new SPDiagnosticsCategory("SharePoint Insights", null, TraceSeverity.Medium, EventSeverity.Information, 1874296941U, 117141613U, false, false),
				new SPDiagnosticsCategory("Site Cache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296936U, 117141608U, false, false),
				new SPDiagnosticsCategory("Site Collection Administrator Audit", null, TraceSeverity.Medium, EventSeverity.Warning, 1874296919U, 117141591U, false, false),
				new SPDiagnosticsCategory("Site Map", null, TraceSeverity.Medium, EventSeverity.Information, 1874296937U, 117141609U, false, false),
				new SPDiagnosticsCategory("Site Master", null, TraceSeverity.Medium, EventSeverity.Information, 1874296935U, 117141607U, false, false),
				new SPDiagnosticsCategory("Site Subscription", null, TraceSeverity.Medium, EventSeverity.Information, 1874296854U, 117141526U, false, false),
				new SPDiagnosticsCategory("SkySync REST Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296926U, 117141598U, false, false),
				new SPDiagnosticsCategory("Solution Exporter", null, TraceSeverity.Medium, EventSeverity.Information, 1874296920U, 117141592U, false, false),
				new SPDiagnosticsCategory("SPRequest", null, TraceSeverity.Medium, EventSeverity.Information, 1874296883U, 117141555U, false, false),
				new SPDiagnosticsCategory("SQM", null, TraceSeverity.Medium, EventSeverity.Information, 1874296972U, 71729155U, false, true),
				new SPDiagnosticsCategory("Stack Trace Collection", null, TraceSeverity.Medium, EventSeverity.Information, 1874296885U, 117141557U, false, false),
				new SPDiagnosticsCategory("Static Configuration", null, TraceSeverity.Medium, EventSeverity.Information, 1874296942U, 117141614U, false, false),
				new SPDiagnosticsCategory("Template Cache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296887U, 117141559U, false, false),
				new SPDiagnosticsCategory("Tenant Admin", null, TraceSeverity.Medium, EventSeverity.Information, 1874296957U, 117141629U, false, false),
				new SPDiagnosticsCategory("TenantRouting", null, TraceSeverity.Medium, EventSeverity.Information, 1874296953U, 117141625U, false, false),
				new SPDiagnosticsCategory("This is for ABS Pre Drain feature", null, TraceSeverity.Medium, EventSeverity.Information, 1874296955U, 117141627U, false, false),
				new SPDiagnosticsCategory("Timer", null, TraceSeverity.Medium, EventSeverity.Information, 1874296844U, 117141516U, false, false),
				new SPDiagnosticsCategory("Token Binding", null, TraceSeverity.Medium, EventSeverity.Information, 1874296961U, 117141633U, false, false),
				new SPDiagnosticsCategory("Topology", null, TraceSeverity.Medium, EventSeverity.Information, 1874296845U, 117141517U, false, false),
				new SPDiagnosticsCategory("Tracing Controller Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296974U, 71729157U, false, true),
				new SPDiagnosticsCategory("TWS API", null, TraceSeverity.Medium, EventSeverity.Information, 1874296924U, 117141596U, true, false),
				new SPDiagnosticsCategory("Unified Audit", null, TraceSeverity.Medium, EventSeverity.Information, 1874296938U, 117141610U, false, false),
				new SPDiagnosticsCategory("Unified Logging Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296970U, 71729153U, false, true),
				new SPDiagnosticsCategory("Upgrade", null, TraceSeverity.Medium, EventSeverity.Information, 1874296846U, 117141518U, false, false),
				new SPDiagnosticsCategory("Usage Infrastructure", null, TraceSeverity.Medium, EventSeverity.Information, 1874296851U, 117141523U, false, false),
				new SPDiagnosticsCategory("User Key", null, TraceSeverity.Medium, EventSeverity.Information, 1874296934U, 117141606U, false, false),
				new SPDiagnosticsCategory("User Settings Provider", null, TraceSeverity.Medium, EventSeverity.Information, 1874296901U, 117141573U, false, false),
				new SPDiagnosticsCategory("Web Controls", null, TraceSeverity.Medium, EventSeverity.Information, 1874296847U, 117141519U, false, false),
				new SPDiagnosticsCategory("Web Parts", null, TraceSeverity.Medium, EventSeverity.Information, 1874296848U, 117141520U, false, false),
				new SPDiagnosticsCategory("WOPI", null, TraceSeverity.Medium, EventSeverity.Information, 1874296906U, 117141578U, false, false),
				new SPDiagnosticsCategory("Workflow Services", null, TraceSeverity.Medium, EventSeverity.Information, 1874296896U, 117141568U, false, false)
			});
			yield return new SPDiagnosticsArea("SharePoint Foundation Search", 205586432U, 205586432U, false, new List<SPDiagnosticsCategory>
			{
				new SPDiagnosticsCategory("Admin Audit", null, TraceSeverity.Medium, EventSeverity.Information, 205619398U, 29626566U, false, false),
				new SPDiagnosticsCategory("Administration", null, TraceSeverity.Medium, EventSeverity.Information, 205619201U, 29626369U, false, false),
				new SPDiagnosticsCategory("Advanced Tracing", null, TraceSeverity.Medium, EventSeverity.Information, 205619305U, 29626473U, false, false),
				new SPDiagnosticsCategory("Analytics", null, TraceSeverity.Medium, EventSeverity.Information, 205619400U, 29626568U, false, false),
				new SPDiagnosticsCategory("App Model", null, TraceSeverity.Medium, EventSeverity.Information, 205619408U, 29626576U, false, false),
				new SPDiagnosticsCategory("Backup", null, TraceSeverity.Medium, EventSeverity.Information, 205619204U, 29626372U, true, false),
				new SPDiagnosticsCategory("CB Common", null, TraceSeverity.Medium, EventSeverity.Information, 205619205U, 29626373U, true, false),
				new SPDiagnosticsCategory("Connectors:Exchange", null, TraceSeverity.Medium, EventSeverity.Information, 205620505U, 29627673U, false, false),
				new SPDiagnosticsCategory("Connectors:File", null, TraceSeverity.Medium, EventSeverity.Information, 205620501U, 29627669U, false, false),
				new SPDiagnosticsCategory("Connectors:Framework", null, TraceSeverity.Medium, EventSeverity.Information, 205620507U, 29627675U, false, false),
				new SPDiagnosticsCategory("Connectors:HTTP", null, TraceSeverity.Medium, EventSeverity.Information, 205620502U, 29627670U, false, false),
				new SPDiagnosticsCategory("Connectors:Notes", null, TraceSeverity.Medium, EventSeverity.Information, 205620504U, 29627672U, false, false),
				new SPDiagnosticsCategory("Connectors:People", null, TraceSeverity.Medium, EventSeverity.Information, 205620503U, 29627671U, false, false),
				new SPDiagnosticsCategory("Connectors:SharePoint", null, TraceSeverity.Medium, EventSeverity.Information, 205620506U, 29627674U, false, false),
				new SPDiagnosticsCategory("Content Index Server", null, TraceSeverity.Medium, EventSeverity.Information, 205619375U, 29626543U, true, false),
				new SPDiagnosticsCategory("Crawler:Azure Plugin", null, TraceSeverity.Medium, EventSeverity.Information, 205620406U, 29627574U, false, false),
				new SPDiagnosticsCategory("Crawler:Common", null, TraceSeverity.Medium, EventSeverity.Information, 205620401U, 29627569U, false, false),
				new SPDiagnosticsCategory("Crawler:Content Plugin", null, TraceSeverity.Medium, EventSeverity.Information, 205620404U, 29627572U, false, false),
				new SPDiagnosticsCategory("Crawler:FilterDaemon", null, TraceSeverity.Medium, EventSeverity.Information, 205620405U, 29627573U, false, false),
				new SPDiagnosticsCategory("Crawler:Gatherer Plugin", null, TraceSeverity.Medium, EventSeverity.Information, 205620402U, 29627570U, false, false),
				new SPDiagnosticsCategory("Crawler:Gatherer Service", null, TraceSeverity.Medium, EventSeverity.Information, 205620403U, 29627571U, false, false),
				new SPDiagnosticsCategory("Discovery", null, TraceSeverity.Medium, EventSeverity.Information, 205619419U, 29626587U, false, false),
				new SPDiagnosticsCategory("DSSLogin", null, TraceSeverity.Medium, EventSeverity.Information, 205619227U, 29626395U, true, false),
				new SPDiagnosticsCategory("EventLog", null, TraceSeverity.Medium, EventSeverity.Information, 205619231U, 29626399U, true, false),
				new SPDiagnosticsCategory("Exceptions", null, TraceSeverity.Medium, EventSeverity.Information, 205619279U, 29626447U, true, false),
				new SPDiagnosticsCategory("Exchange Integration", null, TraceSeverity.Medium, EventSeverity.Information, 205619418U, 29626586U, false, false),
				new SPDiagnosticsCategory("FaultInjection", null, TraceSeverity.Medium, EventSeverity.Information, 205619271U, 29626439U, true, false),
				new SPDiagnosticsCategory("FDComponentSelection", null, TraceSeverity.Medium, EventSeverity.Information, 205619278U, 29626446U, true, false),
				new SPDiagnosticsCategory("FDFilter", null, TraceSeverity.Medium, EventSeverity.Information, 205619281U, 29626449U, true, false),
				new SPDiagnosticsCategory("FDNoiseWords", null, TraceSeverity.Medium, EventSeverity.Information, 205619283U, 29626451U, true, false),
				new SPDiagnosticsCategory("FDProtocolHandlerInternal", null, TraceSeverity.Medium, EventSeverity.Information, 205619284U, 29626452U, true, false),
				new SPDiagnosticsCategory("FDProtocolHandlerOutput", null, TraceSeverity.Medium, EventSeverity.Information, 205619285U, 29626453U, true, false),
				new SPDiagnosticsCategory("FDWordSink", null, TraceSeverity.Medium, EventSeverity.Information, 205619294U, 29626462U, true, false),
				new SPDiagnosticsCategory("FeatureExtractorPlugin", null, TraceSeverity.Medium, EventSeverity.Information, 205619232U, 29626400U, true, false),
				new SPDiagnosticsCategory("FTE", null, TraceSeverity.Medium, EventSeverity.Information, 205619235U, 29626403U, true, false),
				new SPDiagnosticsCategory("FTEAdmin", null, TraceSeverity.Medium, EventSeverity.Information, 205619277U, 29626445U, true, false),
				new SPDiagnosticsCategory("FTEFiles", null, TraceSeverity.Medium, EventSeverity.Information, 205619280U, 29626448U, true, false),
				new SPDiagnosticsCategory("FTEIndexingMaps", null, TraceSeverity.Medium, EventSeverity.Information, 205619282U, 29626450U, true, false),
				new SPDiagnosticsCategory("FTEQuery", null, TraceSeverity.Medium, EventSeverity.Information, 205619286U, 29626454U, true, false),
				new SPDiagnosticsCategory("HealthRule", null, TraceSeverity.Medium, EventSeverity.Information, 205619397U, 29626565U, false, false),
				new SPDiagnosticsCategory("IDXPIChunkBuffer", null, TraceSeverity.Medium, EventSeverity.Information, 205619250U, 29626418U, true, false),
				new SPDiagnosticsCategory("IDXPIDestruction", null, TraceSeverity.Medium, EventSeverity.Information, 205619251U, 29626419U, true, false),
				new SPDiagnosticsCategory("IDXPIEventLog", null, TraceSeverity.Medium, EventSeverity.Information, 205619252U, 29626420U, true, false),
				new SPDiagnosticsCategory("IDXPIFTECursor", null, TraceSeverity.Medium, EventSeverity.Information, 205619253U, 29626421U, true, false),
				new SPDiagnosticsCategory("IDXPIGlobalObjectManager", null, TraceSeverity.Medium, EventSeverity.Information, 205619254U, 29626422U, true, false),
				new SPDiagnosticsCategory("IDXPIPerfCntr", null, TraceSeverity.Medium, EventSeverity.Information, 205619255U, 29626423U, true, false),
				new SPDiagnosticsCategory("IDXPIPlugin", null, TraceSeverity.Medium, EventSeverity.Information, 205619256U, 29626424U, true, false),
				new SPDiagnosticsCategory("IDXPIPropMapper", null, TraceSeverity.Medium, EventSeverity.Information, 205619257U, 29626425U, true, false),
				new SPDiagnosticsCategory("IDXPIUpgrade", null, TraceSeverity.Medium, EventSeverity.Information, 205619258U, 29626426U, true, false),
				new SPDiagnosticsCategory("IDXPIWords", null, TraceSeverity.Medium, EventSeverity.Information, 205619259U, 29626427U, true, false),
				new SPDiagnosticsCategory("IndexerTimeTraces", null, TraceSeverity.Medium, EventSeverity.Information, 205619386U, 29626554U, true, false),
				new SPDiagnosticsCategory("PerfCounter Common", null, TraceSeverity.Medium, EventSeverity.Information, 205619270U, 29626438U, true, false),
				new SPDiagnosticsCategory("Query", null, TraceSeverity.Medium, EventSeverity.Information, 205619275U, 29626443U, false, false),
				new SPDiagnosticsCategory("Query Processor", null, TraceSeverity.Medium, EventSeverity.Information, 205619289U, 29626457U, false, false),
				new SPDiagnosticsCategory("Query Processor (advanced)", null, TraceSeverity.Medium, EventSeverity.Information, 205619276U, 29626444U, true, false),
				new SPDiagnosticsCategory("Query Processor Events", null, TraceSeverity.Medium, EventSeverity.Information, 205619378U, 29626546U, true, false),
				new SPDiagnosticsCategory("Query Throttling", null, TraceSeverity.Medium, EventSeverity.Information, 205619416U, 29626584U, false, false),
				new SPDiagnosticsCategory("QueryCache", null, TraceSeverity.Medium, EventSeverity.Information, 205619412U, 29626580U, false, false),
				new SPDiagnosticsCategory("QueryComponentSelection", null, TraceSeverity.Medium, EventSeverity.Information, 205619287U, 29626455U, true, false),
				new SPDiagnosticsCategory("QueryNoise", null, TraceSeverity.Medium, EventSeverity.Information, 205619288U, 29626456U, true, false),
				new SPDiagnosticsCategory("QueryRange", null, TraceSeverity.Medium, EventSeverity.Information, 205619290U, 29626458U, true, false),
				new SPDiagnosticsCategory("QueryRank", null, TraceSeverity.Medium, EventSeverity.Information, 205619291U, 29626459U, true, false),
				new SPDiagnosticsCategory("QueryThesaurus", null, TraceSeverity.Medium, EventSeverity.Information, 205619292U, 29626460U, true, false),
				new SPDiagnosticsCategory("QueryWords", null, TraceSeverity.Medium, EventSeverity.Information, 205619293U, 29626461U, true, false),
				new SPDiagnosticsCategory("RichErrorReporting", null, TraceSeverity.Medium, EventSeverity.Information, 205619295U, 29626463U, true, false),
				new SPDiagnosticsCategory("ScopesCompilation", null, TraceSeverity.Medium, EventSeverity.Information, 205619298U, 29626466U, true, false),
				new SPDiagnosticsCategory("ScopesPlugin", null, TraceSeverity.Medium, EventSeverity.Information, 205619299U, 29626467U, true, false),
				new SPDiagnosticsCategory("ScopesQuery", null, TraceSeverity.Medium, EventSeverity.Information, 205619300U, 29626468U, true, false),
				new SPDiagnosticsCategory("Search Featurization", null, TraceSeverity.Medium, EventSeverity.Information, 205619233U, 29626401U, true, false),
				new SPDiagnosticsCategory("Search foundation common task", null, TraceSeverity.Medium, EventSeverity.Information, 205619403U, 29626571U, false, false),
				new SPDiagnosticsCategory("Search service events", null, TraceSeverity.Medium, EventSeverity.Information, 205619373U, 29626541U, true, false),
				new SPDiagnosticsCategory("Tenant Graph Api", null, TraceSeverity.Medium, EventSeverity.Information, 205619420U, 29626588U, false, false),
				new SPDiagnosticsCategory("Tripoli BigTable", null, TraceSeverity.Medium, EventSeverity.Information, 205619307U, 29626475U, true, false),
				new SPDiagnosticsCategory("Tripoli BitStm", null, TraceSeverity.Medium, EventSeverity.Information, 205619308U, 29626476U, true, false),
				new SPDiagnosticsCategory("Tripoli Cat", null, TraceSeverity.Medium, EventSeverity.Information, 205619309U, 29626477U, true, false),
				new SPDiagnosticsCategory("Tripoli Content Index", null, TraceSeverity.Medium, EventSeverity.Information, 205619310U, 29626478U, true, false),
				new SPDiagnosticsCategory("Tripoli CU", null, TraceSeverity.Medium, EventSeverity.Information, 205619311U, 29626479U, true, false),
				new SPDiagnosticsCategory("Tripoli Cursor", null, TraceSeverity.Medium, EventSeverity.Information, 205619312U, 29626480U, true, false),
				new SPDiagnosticsCategory("Tripoli DocSum", null, TraceSeverity.Medium, EventSeverity.Information, 205619313U, 29626481U, true, false),
				new SPDiagnosticsCategory("Tripoli Exceptions", null, TraceSeverity.Medium, EventSeverity.Information, 205619314U, 29626482U, true, false),
				new SPDiagnosticsCategory("Tripoli Falloc", null, TraceSeverity.Medium, EventSeverity.Information, 205619315U, 29626483U, true, false),
				new SPDiagnosticsCategory("Tripoli Filter", null, TraceSeverity.Medium, EventSeverity.Information, 205619316U, 29626484U, true, false),
				new SPDiagnosticsCategory("Tripoli Filter Registration", null, TraceSeverity.Medium, EventSeverity.Information, 205619317U, 29626485U, true, false),
				new SPDiagnosticsCategory("Tripoli FilterWids", null, TraceSeverity.Medium, EventSeverity.Information, 205619318U, 29626486U, true, false),
				new SPDiagnosticsCategory("Tripoli FindFirst", null, TraceSeverity.Medium, EventSeverity.Information, 205619319U, 29626487U, true, false),
				new SPDiagnosticsCategory("Tripoli Fresh List", null, TraceSeverity.Medium, EventSeverity.Information, 205619321U, 29626489U, true, false),
				new SPDiagnosticsCategory("Tripoli FSNotify", null, TraceSeverity.Medium, EventSeverity.Information, 205619322U, 29626490U, true, false),
				new SPDiagnosticsCategory("Tripoli Heap", null, TraceSeverity.Medium, EventSeverity.Information, 205619323U, 29626491U, true, false),
				new SPDiagnosticsCategory("Tripoli Key Maker", null, TraceSeverity.Medium, EventSeverity.Information, 205619325U, 29626493U, true, false),
				new SPDiagnosticsCategory("Tripoli KeyList", null, TraceSeverity.Medium, EventSeverity.Information, 205619326U, 29626494U, true, false),
				new SPDiagnosticsCategory("Tripoli MergeLog", null, TraceSeverity.Medium, EventSeverity.Information, 205619327U, 29626495U, true, false),
				new SPDiagnosticsCategory("Tripoli Noise", null, TraceSeverity.Medium, EventSeverity.Information, 205619328U, 29626496U, true, false),
				new SPDiagnosticsCategory("Tripoli Normalize", null, TraceSeverity.Medium, EventSeverity.Information, 205619329U, 29626497U, true, false),
				new SPDiagnosticsCategory("Tripoli Parse", null, TraceSeverity.Medium, EventSeverity.Information, 205619330U, 29626498U, true, false),
				new SPDiagnosticsCategory("Tripoli PComp", null, TraceSeverity.Medium, EventSeverity.Information, 205619331U, 29626499U, true, false),
				new SPDiagnosticsCategory("Tripoli PDir", null, TraceSeverity.Medium, EventSeverity.Information, 205619332U, 29626500U, true, false),
				new SPDiagnosticsCategory("Tripoli Pending", null, TraceSeverity.Medium, EventSeverity.Information, 205619333U, 29626501U, true, false),
				new SPDiagnosticsCategory("Tripoli Perf", null, TraceSeverity.Medium, EventSeverity.Information, 205619334U, 29626502U, true, false),
				new SPDiagnosticsCategory("Tripoli PidTable", null, TraceSeverity.Medium, EventSeverity.Information, 205619335U, 29626503U, true, false),
				new SPDiagnosticsCategory("Tripoli PropStore", null, TraceSeverity.Medium, EventSeverity.Information, 205619336U, 29626504U, true, false),
				new SPDiagnosticsCategory("Tripoli PropTime", null, TraceSeverity.Medium, EventSeverity.Information, 205619337U, 29626505U, true, false),
				new SPDiagnosticsCategory("Tripoli Proxy", null, TraceSeverity.Medium, EventSeverity.Information, 205619338U, 29626506U, true, false),
				new SPDiagnosticsCategory("Tripoli Query", null, TraceSeverity.Medium, EventSeverity.Information, 205619339U, 29626507U, true, false),
				new SPDiagnosticsCategory("Tripoli QUtil", null, TraceSeverity.Medium, EventSeverity.Information, 205619340U, 29626508U, true, false),
				new SPDiagnosticsCategory("Tripoli Range Query", null, TraceSeverity.Medium, EventSeverity.Information, 205619341U, 29626509U, true, false),
				new SPDiagnosticsCategory("Tripoli Regex", null, TraceSeverity.Medium, EventSeverity.Information, 205619342U, 29626510U, true, false),
				new SPDiagnosticsCategory("Tripoli Results", null, TraceSeverity.Medium, EventSeverity.Information, 205619343U, 29626511U, true, false),
				new SPDiagnosticsCategory("Tripoli RowTime", null, TraceSeverity.Medium, EventSeverity.Information, 205619344U, 29626512U, true, false),
				new SPDiagnosticsCategory("Tripoli SecStore", null, TraceSeverity.Medium, EventSeverity.Information, 205619345U, 29626513U, true, false),
				new SPDiagnosticsCategory("Tripoli Srch", null, TraceSeverity.Medium, EventSeverity.Information, 205619346U, 29626514U, true, false),
				new SPDiagnosticsCategory("Tripoli Thesaurus", null, TraceSeverity.Medium, EventSeverity.Information, 205619347U, 29626515U, true, false),
				new SPDiagnosticsCategory("Tripoli VA", null, TraceSeverity.Medium, EventSeverity.Information, 205619349U, 29626517U, true, false),
				new SPDiagnosticsCategory("Tripoli WidList", null, TraceSeverity.Medium, EventSeverity.Information, 205619350U, 29626518U, true, false),
				new SPDiagnosticsCategory("Tripoli Words", null, TraceSeverity.Medium, EventSeverity.Information, 205619351U, 29626519U, true, false),
				new SPDiagnosticsCategory("Tripoli Workids", null, TraceSeverity.Medium, EventSeverity.Information, 205619352U, 29626520U, true, false),
				new SPDiagnosticsCategory("Tripoli YACC", null, TraceSeverity.Medium, EventSeverity.Information, 205619353U, 29626521U, true, false),
				new SPDiagnosticsCategory("TripoliBufferCache", null, TraceSeverity.Medium, EventSeverity.Information, 205619354U, 29626522U, true, false),
				new SPDiagnosticsCategory("Used Component", null, TraceSeverity.Medium, EventSeverity.Information, 205619355U, 29626523U, true, false)
			});
			yield break;
		}

		// Token: 0x04003592 RID: 13714
		private const string s_RegDaysToKeepLogs = "DaysToKeepLogs";

		// Token: 0x04003593 RID: 13715
		private const string s_RegLogMaxDiskSpaceUsageEnabled = "LogMaxDiskSpaceUsageEnabled";

		// Token: 0x04003594 RID: 13716
		private const string s_RegLogDiskSpaceUsageGB = "LogDiskSpaceUsageGB";

		// Token: 0x04003595 RID: 13717
		private const string s_RegLogCutInterval = "LogCutInterval";

		// Token: 0x04003596 RID: 13718
		private const string s_RegFloodProtectionEnabled = "FloodProtectionEnabled";

		// Token: 0x04003597 RID: 13719
		private const string s_RegFloodProtectionThreshold = "FloodProtectionThreshold";

		// Token: 0x04003598 RID: 13720
		private const string s_RegFloodProtectionTriggerPeriod = "FloodProtectionTriggerPeriod";

		// Token: 0x04003599 RID: 13721
		private const string s_RegFloodProtectionQuietPeriod = "FloodProtectionQuietPeriod";

		// Token: 0x0400359A RID: 13722
		private const string s_RegFloodProtectionNotifyInterval = "FloodProtectionNotifyInterval";

		// Token: 0x0400359B RID: 13723
		private const string s_RegWatsonEnabled = "WatsonEnabled";

		// Token: 0x0400359C RID: 13724
		private const string s_RegWatsonRCDownloadEnabled = "DownloadErrorReportingUpdates";

		// Token: 0x0400359D RID: 13725
		private const string s_RegEventThresholds = "EventThreshold";

		// Token: 0x0400359E RID: 13726
		private const string s_RegTraceThresholds = "TraceThreshold";

		// Token: 0x0400359F RID: 13727
		private const string s_RegAllowLegacyTraceProviders = "AllowLegacyTraceProviders";

		// Token: 0x040035A0 RID: 13728
		private const string s_RegSqmEnabled = "QMEnable";

		// Token: 0x040035A1 RID: 13729
		private const string s_RegSqmUID = "UID";

		// Token: 0x040035A2 RID: 13730
		private const string s_DiagnosticsSubkey = "Diagnostics";

		// Token: 0x040035A3 RID: 13731
		private const string s_WerReportingQueuePath = "Microsoft\\Windows\\Wer\\ReportQueue";

		// Token: 0x040035A4 RID: 13732
		private const string s_WerReportingArchivePath = "Microsoft\\Windows\\Wer\\ReportArchive";

		// Token: 0x040035A5 RID: 13733
		private const string s_WorkerProcessGroup = "WSS_WPG";

		// Token: 0x040035A6 RID: 13734
		private const string s_WSSAdminGroup = "WSS_ADMIN_WPG";

		// Token: 0x040035A7 RID: 13735
		private const string s_WSSRestrictedGroup = "WSS_RESTRICTED_WPG_V4";

		// Token: 0x040035A8 RID: 13736
		private const string s_RegWinEvtKey = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WINEVT\\Publishers\\{0:B}";

		// Token: 0x040035A9 RID: 13737
		private const string s_RegWinEvtValue = "MessageFileName";

		// Token: 0x040035AA RID: 13738
		private const int s_LogCutIntervalMin = 1;

		// Token: 0x040035AB RID: 13739
		private const int s_LogCutIntervalMax = 1440;

		// Token: 0x040035AC RID: 13740
		private const int s_DaysToKeepLogsMin = 1;

		// Token: 0x040035AD RID: 13741
		private const int s_DaysToKeepLogsMax = 366;

		// Token: 0x040035AE RID: 13742
		private const int s_LogDiskSpaceUsageGBMin = 1;

		// Token: 0x040035AF RID: 13743
		private const int s_LogDiskSpaceUsageGBMax = 1000;

		// Token: 0x040035B0 RID: 13744
		private const bool DEFAULT_FLOOD_PROTECTION_ENABLED = true;

		// Token: 0x040035B1 RID: 13745
		private const int MAX_SPAM_THRESHOLD = 100;

		// Token: 0x040035B2 RID: 13746
		private const int MAX_TIMESPAN_FOR_FLOODING_SETTING = 1440;

		// Token: 0x040035B3 RID: 13747
		private const int DEFAULT_FLOOD_PROTECTION_THRESHOLD = 5;

		// Token: 0x040035B4 RID: 13748
		private const int DEFAULT_FLOOD_PROTECTION_TRIGGER_PERIOD = 2;

		// Token: 0x040035B5 RID: 13749
		private const int DEFAULT_FLOOD_PROTECTION_QUIET_PERIOD = 2;

		// Token: 0x040035B6 RID: 13750
		private const int DEFAULT_FLOOD_PROTECTION_NOTIFY_INTERVAL = 5;

		// Token: 0x040035B7 RID: 13751
		private const bool DEFAULT_LOG_MAX_DISK_SPACE_USAGE_ENABLED = false;

		// Token: 0x040035B8 RID: 13752
		private const int DEFAULT_LOG_DISK_SPACE_USAGE_GB = 1000;

		// Token: 0x040035B9 RID: 13753
		private const int DEFAULT_DAYS_TO_KEEP_LOGS = 14;

		// Token: 0x040035BA RID: 13754
		private const int DEFAULT_LOG_CUT_INTERVAL = 30;

		// Token: 0x040035BB RID: 13755
		private const int DEFAULT_SCRIPT_ERROR_REPORTING_DELAY = 60;

		// Token: 0x040035BC RID: 13756
		private const bool DEFAULT_SCRIPT_ERROR_REPORTING_REQUIRE_AUTH = true;

		// Token: 0x040035BD RID: 13757
		private const bool DEFAULT_ALLOW_LEGACY_TRACE_PROVIDERS = false;

		// Token: 0x040035BE RID: 13758
		internal const int LOGPATHMAXLENGTH = 224;

		// Token: 0x040035BF RID: 13759
		private const string s_RegKeyRoot = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";

		// Token: 0x040035C0 RID: 13760
		private const string s_RegLogfileLocation = "LogDir";

		// Token: 0x040035C1 RID: 13761
		private static int MAX_THROTTLLING_CONFIG_SIZE = 8192;

		// Token: 0x040035C2 RID: 13762
		private static object s_lock = new object();

		// Token: 0x040035C3 RID: 13763
		private static bool REPORTING_DEFAULT_SETTING = false;

		// Token: 0x040035C4 RID: 13764
		private static bool SQMQOS_DEFAULT_SETTING = false;

		// Token: 0x040035C5 RID: 13765
		private static bool SQMRUM_DEFAULT_SETTING = true;

		// Token: 0x040035C6 RID: 13766
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_LogLocation = "";

		// Token: 0x040035C7 RID: 13767
		[Persisted]
		private int m_LogsToKeep;

		// Token: 0x040035C8 RID: 13768
		[Persisted]
		private int m_DaysToKeepLogs = 14;

		// Token: 0x040035C9 RID: 13769
		[Persisted]
		private bool m_LogMaxDiskSpaceUsageEnabled;

		// Token: 0x040035CA RID: 13770
		[Persisted]
		private int m_LogDiskSpaceUsageGB = 1000;

		// Token: 0x040035CB RID: 13771
		[Persisted]
		private int m_LogCutInterval = 30;

		// Token: 0x040035CC RID: 13772
		[Persisted]
		private bool m_EventLogFloodProtectionEnabled = true;

		// Token: 0x040035CD RID: 13773
		[Persisted]
		private int m_EventLogFloodProtectionThreshold = 5;

		// Token: 0x040035CE RID: 13774
		[Persisted]
		private int m_EventLogFloodProtectionTriggerPeriod = 2;

		// Token: 0x040035CF RID: 13775
		[Persisted]
		private int m_EventLogFloodProtectionQuietPeriod = 2;

		// Token: 0x040035D0 RID: 13776
		[Persisted]
		private int m_EventLogFloodProtectionNotifyInterval = 5;

		// Token: 0x040035D1 RID: 13777
		[Persisted]
		private int m_ScriptErrorReportingDelay = 60;

		// Token: 0x040035D2 RID: 13778
		[Persisted]
		private bool m_ScriptErrorReportingRequireAuth = true;

		// Token: 0x040035D3 RID: 13779
		[Persisted]
		private bool m_ScriptErrorReportingEnabled = SPDiagnosticsService.REPORTING_DEFAULT_SETTING;

		// Token: 0x040035D4 RID: 13780
		[Persisted]
		private bool m_AllowLegacyTraceProviders;

		// Token: 0x040035D5 RID: 13781
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_SqmEnabled = SPDiagnosticsService.REPORTING_DEFAULT_SETTING;

		// Token: 0x040035D6 RID: 13782
		[Persisted]
		private bool m_SqmQoSEnabled = SPDiagnosticsService.SQMQOS_DEFAULT_SETTING;

		// Token: 0x040035D7 RID: 13783
		[Persisted]
		private bool m_SqmQoSExtractionEnabled = SPDiagnosticsService.SQMQOS_DEFAULT_SETTING;

		// Token: 0x040035D8 RID: 13784
		[Persisted]
		private Dictionary<uint, string> m_SqmQoSExtractCriterias = new Dictionary<uint, string>();

		// Token: 0x040035D9 RID: 13785
		[Persisted]
		private bool m_SqmRUMEnabled = SPDiagnosticsService.SQMRUM_DEFAULT_SETTING;

		// Token: 0x040035DA RID: 13786
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private string m_TelemetryEmail;

		// Token: 0x040035DB RID: 13787
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_TelemetryEnabled = SPDiagnosticsService.REPORTING_DEFAULT_SETTING;

		// Token: 0x040035DC RID: 13788
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_WatsonEnabled = SPDiagnosticsService.REPORTING_DEFAULT_SETTING;

		// Token: 0x040035DD RID: 13789
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_DownloadErrorReportingUpdates = SPDiagnosticsService.REPORTING_DEFAULT_SETTING;

		// Token: 0x040035DE RID: 13790
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_ErrorReportingAutomaticUpload = SPDiagnosticsService.REPORTING_DEFAULT_SETTING;

		// Token: 0x040035DF RID: 13791
		private bool m_IsErrorReportingAutomaticUploadChanged;

		// Token: 0x040035E0 RID: 13792
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_AppAnalyticsAutomaticUpload;

		// Token: 0x040035E1 RID: 13793
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private bool m_CEIPandWatsonPopupSeen;

		// Token: 0x040035E2 RID: 13794
		private bool m_IsLogsKeepChanged;

		// Token: 0x040035E3 RID: 13795
		private bool m_IsDaysToKeepLogsChanged;

		// Token: 0x040035E4 RID: 13796
		private static readonly Guid s_EventPublisher = new Guid("6fb7e0cd-52e7-47dd-997a-241563931fc2");

		// Token: 0x02000869 RID: 2153
		internal class LegacyDiagnosticsWrapper : SPDiagnosticsServiceBase
		{
			// Token: 0x0600589A RID: 22682 RVA: 0x002ABB1C File Offset: 0x002A9D1C
			internal LegacyDiagnosticsWrapper(IDiagnosticsManager legacyManager)
			{
				SPPersistedObject sppersistedObject = legacyManager as SPPersistedObject;
				if (sppersistedObject == null)
				{
					throw new ArgumentOutOfRangeException("legacyManager");
				}
				this.m_legacyManager = legacyManager;
				base.Id = sppersistedObject.Id;
			}

			// Token: 0x0600589B RID: 22683 RVA: 0x002ABD54 File Offset: 0x002A9F54
			protected override IEnumerable<SPDiagnosticsArea> ProvideAreas()
			{
				List<SPDiagnosticsCategory> categories = new List<SPDiagnosticsCategory>();
				foreach (IDiagnosticsLevel diagnosticsLevel in this.m_legacyManager.GetItems())
				{
					TraceSeverity traceSeverity = diagnosticsLevel.TraceSeverity;
					EventSeverity eventSeverity = diagnosticsLevel.EventSeverity;
					this.m_legacyManager.ResetItem(diagnosticsLevel);
					TraceSeverity traceSeverity2 = diagnosticsLevel.TraceSeverity;
					EventSeverity eventSeverity2 = diagnosticsLevel.EventSeverity;
					diagnosticsLevel.TraceSeverity = traceSeverity;
					diagnosticsLevel.EventSeverity = eventSeverity;
					categories.Add(new SPDiagnosticsCategory(diagnosticsLevel.Id, diagnosticsLevel.Name, traceSeverity2, eventSeverity2, 0U, 0U, diagnosticsLevel.Hidden, false)
					{
						TraceSeverity = traceSeverity,
						EventSeverity = eventSeverity
					});
				}
				string typeName = this.m_legacyManager.GetType().Name;
				yield return new SPDiagnosticsArea("LegacyArea", SPResource.GetString("metrics_AreaUnknown", new object[] { typeName }), 0U, 0U, false, categories);
				yield break;
			}

			// Token: 0x0600589C RID: 22684 RVA: 0x002ABD74 File Offset: 0x002A9F74
			public override void Update()
			{
				foreach (SPDiagnosticsCategory spdiagnosticsCategory in base.Areas["LegacyArea"].Categories)
				{
					IDiagnosticsLevel item = this.m_legacyManager.GetItem(spdiagnosticsCategory.Name);
					item.TraceSeverity = spdiagnosticsCategory.TraceSeverity;
					item.EventSeverity = spdiagnosticsCategory.EventSeverity;
				}
				this.m_legacyManager.Update();
			}

			// Token: 0x040035E5 RID: 13797
			private IDiagnosticsManager m_legacyManager;
		}

		// Token: 0x0200086A RID: 2154
		private class DiagnosticsLevel : SPAutoSerializingObject
		{
		}

		// Token: 0x0200086B RID: 2155
		private static class NativeMethods
		{
			// Token: 0x0600589E RID: 22686
			[DllImport("advapi32.dll")]
			public static extern uint EventAccessControl(ref Guid guid, uint operation, byte[] sid, uint rights, [MarshalAs(UnmanagedType.Bool)] bool AllowOrDeny);

			// Token: 0x040035E6 RID: 13798
			public const uint EventSecurityAddDACL = 2U;

			// Token: 0x040035E7 RID: 13799
			public const uint WMIGUID_QUERY = 1U;

			// Token: 0x040035E8 RID: 13800
			public const uint WMIGUID_SET = 2U;

			// Token: 0x040035E9 RID: 13801
			public const uint WMIGUID_NOTIFICATION = 4U;

			// Token: 0x040035EA RID: 13802
			public const uint WMIGUID_READ_DESCRIPTION = 8U;

			// Token: 0x040035EB RID: 13803
			public const uint WMIGUID_EXECUTE = 16U;

			// Token: 0x040035EC RID: 13804
			public const uint TRACELOG_CREATE_REALTIME = 32U;

			// Token: 0x040035ED RID: 13805
			public const uint TRACELOG_CREATE_ONDISK = 64U;

			// Token: 0x040035EE RID: 13806
			public const uint TRACELOG_GUID_ENABLE = 128U;

			// Token: 0x040035EF RID: 13807
			public const uint TRACELOG_ACCESS_KERNEL_LOGGER = 256U;

			// Token: 0x040035F0 RID: 13808
			public const uint TRACELOG_LOG_EVENT = 512U;

			// Token: 0x040035F1 RID: 13809
			public const uint TRACELOG_ACCESS_REALTIME = 1024U;

			// Token: 0x040035F2 RID: 13810
			public const uint TRACELOG_REGISTER_GUIDS = 2048U;

			// Token: 0x040035F3 RID: 13811
			public const uint SYNCHRONIZE = 1048576U;

			// Token: 0x040035F4 RID: 13812
			public const uint STANDARD_RIGHTS_READ = 131072U;

			// Token: 0x040035F5 RID: 13813
			public const uint WMIGUID_ALL_ACCESS = 1183743U;

			// Token: 0x040035F6 RID: 13814
			public const uint ERROR_SUCCESS = 0U;
		}

		// Token: 0x0200086C RID: 2156
		[Guid("CC25E8E0-FC4D-4629-B574-55E066309037")]
		private class DiagnosticsServiceTimerJobDefinition : SPJobDefinition
		{
			// Token: 0x0600589F RID: 22687 RVA: 0x002ABE08 File Offset: 0x002AA008
			public DiagnosticsServiceTimerJobDefinition()
			{
			}

			// Token: 0x060058A0 RID: 22688 RVA: 0x002ABE10 File Offset: 0x002AA010
			public DiagnosticsServiceTimerJobDefinition(string name, SPService service)
				: base(name, service, null, SPJobLockType.None)
			{
			}

			// Token: 0x170018BD RID: 6333
			// (get) Token: 0x060058A1 RID: 22689 RVA: 0x002ABE1C File Offset: 0x002AA01C
			public override string Description
			{
				get
				{
					return SPResource.GetString("DiagnosticsServiceJobDescription", new object[0]);
				}
			}

			// Token: 0x170018BE RID: 6334
			// (get) Token: 0x060058A2 RID: 22690 RVA: 0x002ABE2E File Offset: 0x002AA02E
			public override string DisplayName
			{
				get
				{
					return SPResource.GetString("DiagnosticsServiceJobTitle", new object[0]);
				}
			}

			// Token: 0x060058A3 RID: 22691 RVA: 0x002ABE40 File Offset: 0x002AA040
			public override void Execute(Guid targetInstanceId)
			{
				ULS.SendTraceTag(1664186166U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Executing {0} timer job", new object[] { base.GetType() });
				SPDiagnosticsService local = SPDiagnosticsService.Local;
				SPDiagnosticsService.EnsureLogDirectory(local.LogLocation);
				SPDiagnosticsService.PushToRegistry(local, false);
			}
		}
	}
}
