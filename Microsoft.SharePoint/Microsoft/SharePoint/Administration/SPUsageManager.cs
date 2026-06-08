using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.SequenceNumbers;
using Microsoft.SharePoint.WebControls;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C1C RID: 3100
	[Guid("7E9120CB-1980-4b17-84FD-9B9F1C2E1943")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageManager : SPPersistedObject
	{
		// Token: 0x0600859B RID: 34203 RVA: 0x003B8D80 File Offset: 0x003B6F80
		public SPUsageManager()
		{
		}

		// Token: 0x0600859C RID: 34204 RVA: 0x003B8D9D File Offset: 0x003B6F9D
		public SPUsageManager(SPFarm farm)
			: base(SPConstants.DefaultLocalObjectName, farm)
		{
		}

		// Token: 0x170027C2 RID: 10178
		// (get) Token: 0x0600859D RID: 34205 RVA: 0x003B8DC0 File Offset: 0x003B6FC0
		// (set) Token: 0x0600859E RID: 34206 RVA: 0x003B8DDB File Offset: 0x003B6FDB
		public string UsageLogDir
		{
			get
			{
				if (this._UsageLogDir == null)
				{
					this._UsageLogDir = SPUsageManager.GetLogFileDir();
				}
				return this._UsageLogDir;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("UsageLogDir");
				}
				if (!SPUtilityInternal.IsLogLocationValid(value, 181))
				{
					throw new ArgumentException(SPResource.GetString("InvalidDirectoryName", new object[0]));
				}
				this._UsageLogDir = value;
			}
		}

		// Token: 0x0600859F RID: 34207 RVA: 0x003B8E18 File Offset: 0x003B7018
		internal static string GetLogFileDir()
		{
			string text = null;
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS"))
				{
					if (registryKey != null)
					{
						text = Convert.ToString(registryKey.GetValue("UsageLogDir"), CultureInfo.InvariantCulture);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1698260344U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Unable to access registry to get the registry key for the usage manager. Exception: {0}", new object[] { ex });
			}
			return text;
		}

		// Token: 0x170027C3 RID: 10179
		// (get) Token: 0x060085A0 RID: 34208 RVA: 0x003B8EA0 File Offset: 0x003B70A0
		// (set) Token: 0x060085A1 RID: 34209 RVA: 0x003B8ECC File Offset: 0x003B70CC
		public uint UsageLogMaxSpaceGB
		{
			get
			{
				if (this._UsageLogMaxSpaceGB < 1U || this._UsageLogMaxSpaceGB > 20U || this._UsageLogMaxSpaceGB == 0U)
				{
					this._UsageLogMaxSpaceGB = 5U;
				}
				return this._UsageLogMaxSpaceGB;
			}
			set
			{
				if (value < 1U || value > 20U)
				{
					throw new SPException(SPResource.GetString("ValueOutOfRange", new object[] { "UsageLogMaxSpaceGB", 1U, 20U }));
				}
				this._UsageLogMaxSpaceGB = value;
			}
		}

		// Token: 0x170027C4 RID: 10180
		// (get) Token: 0x060085A2 RID: 34210 RVA: 0x003B8F1C File Offset: 0x003B711C
		// (set) Token: 0x060085A3 RID: 34211 RVA: 0x003B8F24 File Offset: 0x003B7124
		public bool UsageLogDiskUsageEnabled
		{
			get
			{
				return this._UsageLogDiskUsageEnabled;
			}
			set
			{
				this._UsageLogDiskUsageEnabled = value;
			}
		}

		// Token: 0x170027C5 RID: 10181
		// (get) Token: 0x060085A4 RID: 34212 RVA: 0x003B8F2D File Offset: 0x003B712D
		// (set) Token: 0x060085A5 RID: 34213 RVA: 0x003B8F54 File Offset: 0x003B7154
		public uint UsageLogCutTime
		{
			get
			{
				if (this._UsageLogCutTime == 0U || this._UsageLogCutTime > 1440U)
				{
					this._UsageLogCutTime = 5U;
				}
				return this._UsageLogCutTime;
			}
			set
			{
				if (value == 0U || value > 1440U)
				{
					throw new SPException(SPResource.GetString("ValueOutOfRange", new object[] { "UsageLogCutTime", 1, 1440U }));
				}
				this._UsageLogCutTime = value;
			}
		}

		// Token: 0x170027C6 RID: 10182
		// (get) Token: 0x060085A6 RID: 34214 RVA: 0x003B8FA9 File Offset: 0x003B71A9
		// (set) Token: 0x060085A7 RID: 34215 RVA: 0x003B8FD8 File Offset: 0x003B71D8
		public uint UsageLogMaxFileSize
		{
			get
			{
				if (this._UsageLogMaxFileSize < 524288U || this._UsageLogMaxFileSize > 67108864U)
				{
					this._UsageLogMaxFileSize = 67108864U;
				}
				return this._UsageLogMaxFileSize;
			}
			set
			{
				if (value < 524288U || value > 67108864U)
				{
					throw new SPException(SPResource.GetString("ValueOutOfRange", new object[] { "MaxUsageFileSize", 1, 67108864U }));
				}
				this._UsageLogMaxFileSize = value;
			}
		}

		// Token: 0x170027C7 RID: 10183
		// (get) Token: 0x060085A8 RID: 34216 RVA: 0x003B9032 File Offset: 0x003B7232
		// (set) Token: 0x060085A9 RID: 34217 RVA: 0x003B903A File Offset: 0x003B723A
		public bool LoggingEnabled
		{
			get
			{
				return this._LoggingEnabled;
			}
			set
			{
				this._LoggingEnabled = value;
			}
		}

		// Token: 0x170027C8 RID: 10184
		// (get) Token: 0x060085AA RID: 34218 RVA: 0x003B9043 File Offset: 0x003B7243
		// (set) Token: 0x060085AB RID: 34219 RVA: 0x003B904B File Offset: 0x003B724B
		internal bool TableLockBulkImportEnabled
		{
			get
			{
				return this._TableLockBulkImportEnabled;
			}
			set
			{
				this._TableLockBulkImportEnabled = value;
			}
		}

		// Token: 0x170027C9 RID: 10185
		// (get) Token: 0x060085AC RID: 34220 RVA: 0x003B9054 File Offset: 0x003B7254
		public static SPUsageManager Local
		{
			get
			{
				SPUsageManager spusageManager = SPThreadContext.Items["SPUsageManager.Local"] as SPUsageManager;
				if (spusageManager == null)
				{
					SPFarm local = SPFarm.Local;
					if (local != null)
					{
						spusageManager = (SPThreadContext.Items["SPUsageManager.Local"] = local.GetChild<SPUsageManager>(SPConstants.DefaultLocalObjectName));
					}
				}
				return spusageManager;
			}
		}

		// Token: 0x060085AD RID: 34221 RVA: 0x003B90AB File Offset: 0x003B72AB
		public static int CompareUsageDefinition(SPUsageDefinition left, SPUsageDefinition right)
		{
			return string.Compare(left.Description, right.Description, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x170027CA RID: 10186
		// (get) Token: 0x060085AE RID: 34222 RVA: 0x003B90BF File Offset: 0x003B72BF
		public SPUsageDefinitionCollection RegisteredUsageDefinitions
		{
			get
			{
				return new SPUsageDefinitionCollection(base.Farm, new Comparison<SPUsageDefinition>(SPUsageManager.CompareUsageDefinition));
			}
		}

		// Token: 0x060085AF RID: 34223 RVA: 0x003B90D8 File Offset: 0x003B72D8
		public bool LogUsage(SPUsageEntry usageEntry)
		{
			return this.LogUsageInternal(usageEntry, SPControl.TryGetContextWeb(HttpContext.Current));
		}

		// Token: 0x060085B0 RID: 34224 RVA: 0x003B90EB File Offset: 0x003B72EB
		internal bool LogUsageNative(SPUsageEntry usageEntry)
		{
			return this.LogUsageInternal(usageEntry, null);
		}

		// Token: 0x060085B1 RID: 34225 RVA: 0x003B90F8 File Offset: 0x003B72F8
		private bool LogUsageInternal(SPUsageEntry usageEntry, SPWeb web)
		{
			bool flag = false;
			try
			{
				if (usageEntry == null)
				{
					throw new ArgumentNullException("usageEntry");
				}
				if (!this.LoggingEnabled)
				{
					return true;
				}
				SPUsageDefinition spusageDefinition = null;
				Type parentType = usageEntry.ParentType;
				if (parentType != null)
				{
					spusageDefinition = (SPUsageDefinition)base.Farm.GetObject(usageEntry.ParentInstanceName, base.Farm.Id, parentType);
				}
				if (spusageDefinition != null && spusageDefinition.Enabled)
				{
					if (usageEntry.SiteSubscriptionId == Guid.Empty)
					{
						HttpContext httpContext = HttpContext.Current;
						Guid guid;
						if (this.TryGetSiteSubscriptionId(httpContext, web, usageEntry.PersistEmptySiteSubscriptionId, out guid))
						{
							usageEntry.SiteSubscriptionId = guid;
						}
						SPFileUsageEntry spfileUsageEntry = usageEntry as SPFileUsageEntry;
						if (spfileUsageEntry != null && web != null)
						{
							spfileUsageEntry.SiteUrl = web.Url;
							if (web.Site != null && web.Site.WebApplication != null)
							{
								spfileUsageEntry.WebApplicationId = web.Site.WebApplication.Id;
							}
						}
					}
					if (usageEntry.FarmId == Guid.Empty)
					{
						usageEntry.FarmId = base.Farm.Id;
					}
					if (usageEntry.CorrelationId == Guid.Empty && !usageEntry.PersistEmptyCorrelationId)
					{
						SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
						usageEntry.CorrelationId = ((spmonitoredScope != null) ? spmonitoredScope.Id : ULS.CorrelationGet());
					}
					if (string.IsNullOrEmpty(usageEntry.User) || (!SPKillSwitch.IsActivated(SPUsageManager.ReplaceUserLoginWithPuidKillSwitch, "03/01/2018", "MI6_ReplaceUserLoginWithPuid") && SPGlobal.IsSPO && usageEntry.User.Contains("@")))
					{
						SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(false);
						if (SPKillSwitch.IsActivated(SPUsageManager.ReplaceUserLoginWithPuidKillSwitch, "03/01/2018", "MI6_ReplaceUserLoginWithPuid") || !SPGlobal.IsSPO)
						{
							if (currentIdentityLoggingInfo != null && !string.IsNullOrEmpty(currentIdentityLoggingInfo.Name))
							{
								usageEntry.User = currentIdentityLoggingInfo.Name;
							}
						}
						else if (currentIdentityLoggingInfo != null)
						{
							usageEntry.User = this.GetPUIDStringWithSpecialCases(currentIdentityLoggingInfo.Name, currentIdentityLoggingInfo.UserKey);
						}
						if (string.IsNullOrEmpty(usageEntry.User))
						{
							this.TryPopulateUserFromAuditRecord(usageEntry as SPLogEventUsageEntry);
						}
						if (!SPGlobal.IsSPO && string.IsNullOrEmpty(usageEntry.User))
						{
							usageEntry.User = Environment.UserDomainName.ToLowerInvariant() + "\\" + Environment.UserName.ToLowerInvariant();
						}
					}
					flag = SPUsageManager.LogUsageEntry(spusageDefinition, usageEntry);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9058327U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception in LogUsageInternal's full method: " + ex.ToString());
			}
			return flag;
		}

		// Token: 0x060085B2 RID: 34226 RVA: 0x003B9398 File Offset: 0x003B7598
		private string GetPUIDStringWithSpecialCases(string userName, string userKey)
		{
			string text = string.Empty;
			if (string.IsNullOrEmpty(userName))
			{
				ULS.SendTraceTag(36508416U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "UserLogin was not present; returning empty PUID");
			}
			else if (string.IsNullOrEmpty(userKey))
			{
				ULS.SendTraceTag(36508417U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "UserKey was empty or null though UserName wasn't; returning empty PUID");
			}
			else
			{
				string text2 = string.Empty;
				if (userName.Contains(SPUsageManager.syntheticTenantDomainPrefixSentinel))
				{
					text2 = "_" + SPUsageManager.syntheticTenantDomainPrefixSentinel + ":";
				}
				else if (userName.EndsWith("app@sharepoint", StringComparison.OrdinalIgnoreCase))
				{
					text2 = "_AppAtSP:";
				}
				text = text2 + userKey.Replace("i:0h.f|membership|", string.Empty).Replace("@live.com", string.Empty);
			}
			return text;
		}

		// Token: 0x060085B3 RID: 34227 RVA: 0x003B9454 File Offset: 0x003B7654
		private bool TryGetSiteSubscriptionId(HttpContext ctx, SPWeb web, bool persistEmptySiteSubscriptionId, out Guid siteSubscriptionId)
		{
			if (SPUtility.TryGetCurrentSiteSubscriptionId(ctx, web, out siteSubscriptionId))
			{
				return true;
			}
			if (!persistEmptySiteSubscriptionId && web == null && ctx != null && ctx.Items["HttpHandlerSPSiteSubscriptionId"] == null && this.TryForceGetSiteSubscriptionId(ctx, out siteSubscriptionId))
			{
				return true;
			}
			siteSubscriptionId = Guid.Empty;
			return false;
		}

		// Token: 0x060085B4 RID: 34228 RVA: 0x003B94A4 File Offset: 0x003B76A4
		private bool TryForceGetSiteSubscriptionId(HttpContext ctx, out Guid siteSubscriptionId)
		{
			int num = 1;
			try
			{
				if (ctx.Items["LogUsageInternal_RecursionLevel"] != null)
				{
					num = (int)ctx.Items["LogUsageInternal_RecursionLevel"] + 1;
				}
				if (num > 3)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Maximum Recursion Level [{0}] reached!", new object[] { 3 }));
				}
				ctx.Items["LogUsageInternal_RecursionLevel"] = num;
				try
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					if (ctx.Items["HttpHandlerSPSiteSubscriptionId"] != null)
					{
						ULS.SendTraceTag(22351945U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Monitorable, "Got subscriptionId from HttpContext after populating ContextUri");
						siteSubscriptionId = (Guid)ctx.Items["HttpHandlerSPSiteSubscriptionId"];
						return true;
					}
					ULS.SendTraceTag(22351946U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Monitorable, "Populating ContextUri did not load the current site subscription id, attempting to lookup the site info");
					string text = null;
					string text2 = null;
					string text3 = null;
					string text4 = null;
					bool flag;
					Guid guid;
					Guid guid2;
					Guid guid3;
					SPUrlZone spurlZone;
					string text5;
					bool flag2;
					bool flag3;
					Uri uri;
					SPSite.LookupSiteInfo(SPFarm.Local, true, false, ref contextUri, out flag, out guid, out guid2, out guid3, out siteSubscriptionId, out spurlZone, out text5, out flag2, out flag3, out text, out text2, out text3, out text4, out uri);
					return true;
				}
				finally
				{
					HttpContext.Current.Items["LogUsageInternal_RecursionLevel"] = num - 1;
				}
			}
			catch (NullReferenceException ex)
			{
				ULS.SendTraceTag(22351947U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Could not get SubscriptionId in TryForceGetSiteSubscriptionId: {0}", new object[] { ex });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22351948U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Exception in TryForceGetSiteSubscriptionId: {0}", new object[] { ex2 });
			}
			siteSubscriptionId = Guid.Empty;
			return false;
		}

		// Token: 0x060085B5 RID: 34229 RVA: 0x003B9690 File Offset: 0x003B7890
		private void TryPopulateUserFromAuditRecord(SPLogEventUsageEntry usageEntry)
		{
			if (usageEntry == null)
			{
				return;
			}
			if (SPKillSwitch.IsActivated(SPUsageManager.ReplaceUserLoginWithPuidKillSwitch, "03/01/2018", "MI6_ReplaceUserLoginWithPuid"))
			{
				object obj;
				if (usageEntry.ParentInstanceName == typeof(SPUnifiedAuditEntry).Name && usageEntry.CustomProperties.TryGetValue("SerializedData", out obj))
				{
					string text = obj.ToString();
					int num = text.IndexOf("<UserId>\":\"", StringComparison.OrdinalIgnoreCase);
					int length = "<UserId>\":\"".Length;
					if (num > 0)
					{
						int num2 = num + length;
						int num3 = text.IndexOf("\"", num2, StringComparison.OrdinalIgnoreCase);
						while (text[num3 - 1] == '\\')
						{
							num3 = text.IndexOf("\"", num3 + 1, StringComparison.OrdinalIgnoreCase);
						}
						string text2 = text.Substring(num2, num3 - num2).Replace("\\\\", "\\").Replace("\\\"", "\"");
						object obj2;
						if (usageEntry.CustomProperties.TryGetValue("UserKey", out obj2))
						{
							string text3 = obj2.ToString();
							if (SPClaimEncodingManager.IsEncodedClaim(text3))
							{
								string originalIssuer = SPClaimEncodingManager.DecodeClaim(text3).OriginalIssuer;
								text2 = SPClaimEncodingManager.EncodeClaim(SPClaimTypes.UserLogonName, text2, SPClaimValueTypes.String, originalIssuer);
							}
						}
						usageEntry.User = text2;
					}
				}
				return;
			}
			object obj3;
			if (usageEntry.ParentInstanceName == typeof(SPUnifiedAuditEntry).Name && usageEntry.CustomProperties.TryGetValue("SerializedData", out obj3))
			{
				string text4 = obj3.ToString();
				string text5 = "<UserId>\":\"";
				string text6 = "UserKey\":\"";
				string text7 = this.ExtractValueFromAuditSerializedData(text4, text5, usageEntry);
				if (!SPGlobal.IsSPO)
				{
					usageEntry.User = text7;
					return;
				}
				string text8 = this.ExtractValueFromAuditSerializedData(text4, text6, usageEntry);
				usageEntry.User = this.GetPUIDStringWithSpecialCases(text7, text8);
			}
		}

		// Token: 0x060085B6 RID: 34230 RVA: 0x003B9850 File Offset: 0x003B7A50
		private string ExtractValueFromAuditSerializedData(string auditData, string formattedKeyPattern, SPLogEventUsageEntry usageEntry)
		{
			string text = string.Empty;
			int num = auditData.IndexOf(formattedKeyPattern, StringComparison.OrdinalIgnoreCase);
			int length = formattedKeyPattern.Length;
			if (num > -1)
			{
				int num2 = num + length;
				int num3 = auditData.IndexOf("\"", num2, StringComparison.OrdinalIgnoreCase);
				while (auditData[num3 - 1] == '\\')
				{
					num3 = auditData.IndexOf("\"", num3 + 1, StringComparison.OrdinalIgnoreCase);
				}
				text = auditData.Substring(num2, num3 - num2).Replace("\\\\", "\\").Replace("\\\"", "\"");
				object obj;
				if (formattedKeyPattern.Equals("<UserId>\":\"") && usageEntry.CustomProperties.TryGetValue("UserKey", out obj))
				{
					string text2 = obj.ToString();
					if (SPClaimEncodingManager.IsEncodedClaim(text2))
					{
						string originalIssuer = SPClaimEncodingManager.DecodeClaim(text2).OriginalIssuer;
						text = SPClaimEncodingManager.EncodeClaim(SPClaimTypes.UserLogonName, text, SPClaimValueTypes.String, originalIssuer);
					}
				}
			}
			return text;
		}

		// Token: 0x060085B7 RID: 34231 RVA: 0x003B992E File Offset: 0x003B7B2E
		protected override void OnDeserialization()
		{
			if (SPSecurity.CurrentProcessIsTimerService())
			{
				SPUsageService.RegisterUsageTypes();
			}
		}

		// Token: 0x060085B8 RID: 34232 RVA: 0x003B993C File Offset: 0x003B7B3C
		public override void Update()
		{
			foreach (SPUsageDefinition spusageDefinition in this.RegisteredUsageDefinitions)
			{
				base.Properties[spusageDefinition.GetType().GUID] = spusageDefinition.Id;
			}
			if (SPServer.LocalServerRole == SPServerRole.SingleServerFarm || SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer)
				{
					ULS.SendTraceTag(7905506U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				SPUsageManager.UsageManagerServiceTimerJobDefinition.EnsureUsageLogDirectory(this);
				SPUsageManager.UsageManagerServiceTimerJobDefinition.PushToRegistry(this);
			}
			else
			{
				SPUsageManager.UsageManagerServiceTimerJobDefinition.CreateTimerJob(base.Farm, null);
			}
			base.Update();
		}

		// Token: 0x060085B9 RID: 34233 RVA: 0x003B99F8 File Offset: 0x003B7BF8
		public override void Provision()
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServerFarm || SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer)
				{
					ULS.SendTraceTag(7905507U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				SPUsageManager.UsageManagerServiceTimerJobDefinition.EnsureUsageLogDirectory(this);
				SPUsageManager.UsageManagerServiceTimerJobDefinition.PushToRegistry(this);
			}
			else
			{
				SPUsageManager.UsageManagerServiceTimerJobDefinition.CreateTimerJob(base.Farm, SPServer.Local);
			}
			base.Provision();
		}

		// Token: 0x170027CB RID: 10187
		// (get) Token: 0x060085BA RID: 34234 RVA: 0x003B9A57 File Offset: 0x003B7C57
		// (set) Token: 0x060085BB RID: 34235 RVA: 0x003B9A5F File Offset: 0x003B7C5F
		internal bool FilteringEnabled
		{
			get
			{
				return this._FilteringEnabled;
			}
			set
			{
				this._FilteringEnabled = value;
			}
		}

		// Token: 0x060085BC RID: 34236 RVA: 0x003B9A68 File Offset: 0x003B7C68
		private static void LogUsageEntryToCil(SPUsageDefinition usageDefinition, SPUsageEntry usageEntry)
		{
			try
			{
				if (SPUtility.IsSandboxProcess())
				{
					ULS.SendTraceTag(21307477U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Logging to CIL is not supported in the SharePoint sandbox proxy process");
				}
				else if (!usageDefinition.CILLoggingEnabled)
				{
					ULS.SendTraceTag(21307478U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Usage Event {0} of type {1} is disabled for CIL", new object[]
					{
						usageEntry.ParentInstanceName,
						usageEntry.GetType()
					});
				}
				else if (!(usageEntry is SPLogEventUsageEntry))
				{
					ULS.SendTraceTag(21307479U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Logging Usage Event {0} of type {1} to CIL", new object[]
					{
						usageEntry.ParentType,
						usageEntry.GetType()
					});
					SPLogger.LogEvent(usageEntry, SPLogLevel.Information, "LogUsageEntryToCil", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageManager.cs", 1671);
					ULS.SendTraceTag(21307480U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Logged Usage Event {0} of type {1} to CIL", new object[]
					{
						usageEntry.ParentType,
						usageEntry.GetType()
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21307485U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception caught when logging to CIL: {0}", new object[] { ex });
			}
		}

		// Token: 0x060085BD RID: 34237 RVA: 0x003B9BA0 File Offset: 0x003B7DA0
		internal static bool LogUsageEntry(SPUsageDefinition usageDefinition, SPUsageEntry usageEntry)
		{
			if (usageEntry == null)
			{
				throw new ArgumentNullException("usageEntry");
			}
			if (usageDefinition == null)
			{
				throw new ArgumentNullException("usageDefinition");
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1680894074U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Starting write trace for type {0} with correlationID {1}", new object[]
				{
					usageEntry.GetType(),
					usageEntry.CorrelationId
				});
			}
			usageEntry.Timestamp = DateTime.Now.ToUniversalTime();
			uint num;
			bool flag = (num = SPUsageManager.TP.WriteTrace(usageDefinition, usageEntry)) == 0U;
			SPUsageManager.LogUsageEntryToCil(usageDefinition, usageEntry);
			if (flag && ULS.ShouldTrace(ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1680894256U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Successful wrote trace for type {0}", new object[] { usageEntry.GetType() });
			}
			if (!flag)
			{
				string text = usageEntry.GetType().ToString();
				SPLogEventUsageEntry splogEventUsageEntry = usageEntry as SPLogEventUsageEntry;
				if (splogEventUsageEntry != null)
				{
					text = text + ":" + splogEventUsageEntry.ParentInstanceName;
				}
				ULS.SendTraceTag(1680894257U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Monitorable, "Write trace failed for type {0} with errorCode {1}", new object[] { text, num });
			}
			SPLogEventUsageEntry splogEventUsageEntry2 = usageEntry as SPLogEventUsageEntry;
			object obj;
			if (splogEventUsageEntry2 != null && splogEventUsageEntry2.CustomProperties.TryGetValue("SequenceNumber", out obj) && (string)splogEventUsageEntry2.CustomProperties["EventType"] == "Microsoft.SharePoint.Instrumentation.DataContract.AuditingEvent")
			{
				SequenceMetricEmitter.EmitSequenceNumberMonitoredEvent((long)obj, AuditPipelineCheckpoint.EmitToTrace);
			}
			return flag;
		}

		// Token: 0x04004ADF RID: 19167
		internal const uint USAGE_SPACE_GB_MIN = 1U;

		// Token: 0x04004AE0 RID: 19168
		internal const uint USAGE_SPACE_GB_MAX = 20U;

		// Token: 0x04004AE1 RID: 19169
		internal const uint MAX_USAGELOGCUTTIME = 1440U;

		// Token: 0x04004AE2 RID: 19170
		internal const uint MIN_USAGEFILESIZE = 524288U;

		// Token: 0x04004AE3 RID: 19171
		internal const uint MAX_USAGEFILESIZE = 67108864U;

		// Token: 0x04004AE4 RID: 19172
		internal const int MAX_USAGELOGDIRLENGTH = 181;

		// Token: 0x04004AE5 RID: 19173
		private const uint DEFAULT_USAGE_SPACE_GB = 5U;

		// Token: 0x04004AE6 RID: 19174
		private const uint DEFAULT_USAGELOGCUTTIME = 5U;

		// Token: 0x04004AE7 RID: 19175
		private const uint DEFAULT_USAGELOGMAXFILESIZE = 67108864U;

		// Token: 0x04004AE8 RID: 19176
		private const string REGISTRY_KEY_USAGE_LOG_DIR = "UsageLogDir";

		// Token: 0x04004AE9 RID: 19177
		private const string REGISTRY_KEY_USAGE_LOG_MAX_SPACE_ENABLED = "UsageLogDiskUsageEnabled";

		// Token: 0x04004AEA RID: 19178
		private const string REGISTRY_KEY_USAGE_LOG_MAX_SPACE_GB = "UsageLogMaxSpaceGB";

		// Token: 0x04004AEB RID: 19179
		private const string REGISTRY_KEY_USAGE_LOG_CUT_TIME = "UsageLogCutTime";

		// Token: 0x04004AEC RID: 19180
		private const string REGISTRY_KEY_USAGE_LOG_MAX_FILE_SIZE = "UsageLogMaxFileSize";

		// Token: 0x04004AED RID: 19181
		private const string USAGEMANAGER_KEY = "SPUsageManager.Local";

		// Token: 0x04004AEE RID: 19182
		private static readonly string syntheticTenantDomainPrefixSentinel = "a830edad9050849";

		// Token: 0x04004AEF RID: 19183
		private static SPUsageManager.TraceProvider TP = new SPUsageManager.TraceProvider();

		// Token: 0x04004AF0 RID: 19184
		private static Guid ReplaceUserLoginWithPuidKillSwitch = new Guid("c4f2a41a-ce15-49c7-8d40-4590613072a7");

		// Token: 0x04004AF1 RID: 19185
		[Persisted]
		private string _UsageLogDir;

		// Token: 0x04004AF2 RID: 19186
		[Persisted]
		private uint _UsageLogMaxSpaceGB;

		// Token: 0x04004AF3 RID: 19187
		[Persisted]
		private uint _UsageLogCutTime;

		// Token: 0x04004AF4 RID: 19188
		[Persisted]
		private uint _UsageLogMaxFileSize;

		// Token: 0x04004AF5 RID: 19189
		[Persisted]
		private bool _UsageLogDiskUsageEnabled = true;

		// Token: 0x04004AF6 RID: 19190
		[Persisted]
		private bool _LoggingEnabled = true;

		// Token: 0x04004AF7 RID: 19191
		[Persisted]
		private bool _FilteringEnabled = true;

		// Token: 0x04004AF8 RID: 19192
		[Persisted]
		private bool _TableLockBulkImportEnabled;

		// Token: 0x02000C1D RID: 3101
		internal class TraceProvider
		{
			// Token: 0x060085BF RID: 34239 RVA: 0x003B9D58 File Offset: 0x003B7F58
			public TraceProvider()
			{
				OperatingSystem osversion = Environment.OSVersion;
				SPUsageManager.TraceProvider.fUseCrimsonAPI = osversion.Version.Major >= 6;
				SPUsageManager.TraceProvider.RegisterTraceProvider();
			}

			// Token: 0x060085C0 RID: 34240 RVA: 0x003B9D8C File Offset: 0x003B7F8C
			~TraceProvider()
			{
				SPUsageManager.TraceProvider.UnregisterTraceProvider();
			}

			// Token: 0x060085C1 RID: 34241 RVA: 0x003B9DB8 File Offset: 0x003B7FB8
			internal unsafe uint WriteTrace(SPUsageDefinition usageDefinition, SPUsageEntry usageEntry)
			{
				uint num;
				if (SPUsageManager.TraceProvider.fUseCrimsonAPI)
				{
					if (SPUsageManager.TraceProvider.hTraceReg == 0UL)
					{
						return 0U;
					}
					SPUsageManager.TraceProvider.NativeMethods.EVENT_DATA_DESCRIPTOR[] array = new SPUsageManager.TraceProvider.NativeMethods.EVENT_DATA_DESCRIPTOR[1];
					SPUsageManager.TraceProvider.NativeMethods.EVENT_DESCRIPTOR event_DESCRIPTOR = default(SPUsageManager.TraceProvider.NativeMethods.EVENT_DESCRIPTOR);
					byte[] array2 = SPUsageEntryTextFormatter.Serialize(usageDefinition, usageEntry);
					fixed (byte* ptr = &array2[0])
					{
						array[0].data = ptr;
						array[0].Size = (uint)array2.Length;
						array[0].Reserved = 0U;
						num = SPUsageManager.TraceProvider.NativeMethods.EventWrite(SPUsageManager.TraceProvider.hTraceReg, ref event_DESCRIPTOR, 1U, array);
					}
				}
				else
				{
					if (SPUsageManager.TraceProvider.hTraceLog == 0UL)
					{
						return 0U;
					}
					ushort num2 = (ushort)Marshal.SizeOf(typeof(SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE_HEADER));
					byte[] array3 = SPUsageEntryTextFormatter.Serialize(usageDefinition, usageEntry);
					fixed (byte* ptr2 = &array3[0])
					{
						SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE_HEADER* ptr3 = (SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE_HEADER*)ptr2;
						ptr3->Flags = 131072U;
						ptr3->Size = (ushort)(array3.Length + (int)num2);
						num = SPUsageManager.TraceProvider.NativeMethods.TraceEvent(SPUsageManager.TraceProvider.hTraceLog, ptr2);
					}
				}
				return num;
			}

			// Token: 0x060085C2 RID: 34242 RVA: 0x003B9ED5 File Offset: 0x003B80D5
			internal static void RegisterTraceProvider()
			{
				SecurityContext.RunAsProcess(delegate
				{
					if (SPUsageManager.TraceProvider.fUseCrimsonAPI)
					{
						SPUsageManager.TraceProvider.NativeMethods.EventRegister(ref SPUsageManager.TraceProvider.ETWSessionGuid, IntPtr.Zero, null, out SPUsageManager.TraceProvider.hTraceReg);
						return;
					}
					SPUsageManager.TraceProvider.NativeMethods.RegisterTraceGuids(SPUsageManager.TraceProvider.etwControlCallback, null, ref SPUsageManager.TraceProvider.ETWSessionGuid, 0U, IntPtr.Zero, null, null, out SPUsageManager.TraceProvider.hTraceReg);
				});
			}

			// Token: 0x060085C3 RID: 34243 RVA: 0x003B9F19 File Offset: 0x003B8119
			internal static void UnregisterTraceProvider()
			{
				if (SPUsageManager.TraceProvider.hTraceReg != 0UL)
				{
					SecurityContext.RunAsProcess(delegate
					{
						if (SPUsageManager.TraceProvider.fUseCrimsonAPI)
						{
							SPUsageManager.TraceProvider.NativeMethods.EventUnregister(SPUsageManager.TraceProvider.hTraceReg);
							return;
						}
						SPUsageManager.TraceProvider.NativeMethods.UnregisterTraceGuids(SPUsageManager.TraceProvider.hTraceReg);
					});
					SPUsageManager.TraceProvider.hTraceReg = 0UL;
				}
			}

			// Token: 0x060085C4 RID: 34244 RVA: 0x003B9F50 File Offset: 0x003B8150
			private unsafe static uint ControlCallback(SPUsageManager.TraceProvider.NativeMethods.WMIDPREQUESTCODE RequestCode, IntPtr Context, uint* InOutBufferSize, IntPtr Buffer)
			{
				uint num;
				switch (RequestCode)
				{
				case SPUsageManager.TraceProvider.NativeMethods.WMIDPREQUESTCODE.WMI_ENABLE_EVENTS:
					SPUsageManager.TraceProvider.hTraceLog = SPUsageManager.TraceProvider.NativeMethods.GetTraceLoggerHandle(Buffer);
					num = 0U;
					break;
				case SPUsageManager.TraceProvider.NativeMethods.WMIDPREQUESTCODE.WMI_DISABLE_EVENTS:
					SPUsageManager.TraceProvider.hTraceLog = 0UL;
					num = 0U;
					break;
				default:
					num = 87U;
					break;
				}
				*InOutBufferSize = 0U;
				return num;
			}

			// Token: 0x04004AF9 RID: 19193
			public static Guid ETWSessionGuid = new Guid("{EAFDA664-5959-43f8-886E-D6EA3413420E}");

			// Token: 0x04004AFA RID: 19194
			private static ulong hTraceLog;

			// Token: 0x04004AFB RID: 19195
			private static ulong hTraceReg;

			// Token: 0x04004AFC RID: 19196
			private static bool fUseCrimsonAPI;

			// Token: 0x04004AFD RID: 19197
			public static BinaryFormatter formatter = new BinaryFormatter();

			// Token: 0x04004AFE RID: 19198
			private static SPUsageManager.TraceProvider.NativeMethods.EtwProc etwControlCallback = new SPUsageManager.TraceProvider.NativeMethods.EtwProc(SPUsageManager.TraceProvider.ControlCallback);

			// Token: 0x02000C1E RID: 3102
			internal static class NativeMethods
			{
				// Token: 0x060085C8 RID: 34248
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
				internal unsafe static extern uint RegisterTraceGuids([In] SPUsageManager.TraceProvider.NativeMethods.EtwProc cbFunc, [In] void* context, [In] ref Guid controlGuid, [In] uint guidCount, IntPtr guidReg, [In] string mofImagePath, [In] string mofResourceName, out ulong regHandle);

				// Token: 0x060085C9 RID: 34249
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
				internal static extern uint UnregisterTraceGuids([In] ulong regHandle);

				// Token: 0x060085CA RID: 34250
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
				internal static extern ulong GetTraceLoggerHandle([In] IntPtr Buffer);

				// Token: 0x060085CB RID: 34251
				[DllImport("advapi32.dll")]
				internal unsafe static extern uint TraceEvent([In] ulong traceHandle, [In] byte* buffer);

				// Token: 0x060085CC RID: 34252
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
				public static extern long OpenTraceW(ref SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE_LOGFILE Logfile);

				// Token: 0x060085CD RID: 34253
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
				public static extern int ProcessTrace(long[] HandleArray, uint HandleCount, IntPtr StartTime, IntPtr EndTime);

				// Token: 0x060085CE RID: 34254
				[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
				public static extern int CloseTrace(long TraceHandle);

				// Token: 0x060085CF RID: 34255
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
				public unsafe static extern uint EventRegister([In] ref Guid providerId, IntPtr enableCallback, [In] void* context, out ulong regHandle);

				// Token: 0x060085D0 RID: 34256
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
				public static extern uint EventUnregister([In] ulong regHandle);

				// Token: 0x060085D1 RID: 34257
				[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
				public static extern uint EventWrite([In] ulong regHandle, [In] ref SPUsageManager.TraceProvider.NativeMethods.EVENT_DESCRIPTOR EventDescriptor, uint UserDataCount, [MarshalAs(UnmanagedType.LPArray)] SPUsageManager.TraceProvider.NativeMethods.EVENT_DATA_DESCRIPTOR[] UserData);

				// Token: 0x04004B01 RID: 19201
				internal const int TRACE_VERSION_CURRENT = 1;

				// Token: 0x04004B02 RID: 19202
				internal const int ERROR_SUCCESS = 0;

				// Token: 0x04004B03 RID: 19203
				internal const int ERROR_INVALID_PARAMETER = 87;

				// Token: 0x04004B04 RID: 19204
				internal const int ERROR_INVALID_HANDLE = 6;

				// Token: 0x04004B05 RID: 19205
				internal const int WNODE_FLAG_TRACED_GUID = 131072;

				// Token: 0x04004B06 RID: 19206
				internal static Guid EventTraceGuid = new Guid("{68fdd900-4a3e-11d1-84f4-0000f80464e3}");

				// Token: 0x02000C1F RID: 3103
				internal struct EVENT_TRACE_HEADER_CLASS
				{
					// Token: 0x04004B07 RID: 19207
					public byte Type;

					// Token: 0x04004B08 RID: 19208
					public byte Level;

					// Token: 0x04004B09 RID: 19209
					public ushort Version;
				}

				// Token: 0x02000C20 RID: 3104
				internal struct EVENT_TRACE_HEADER
				{
					// Token: 0x04004B0A RID: 19210
					public ushort Size;

					// Token: 0x04004B0B RID: 19211
					public ushort FieldTypeFlags;

					// Token: 0x04004B0C RID: 19212
					public SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE_HEADER_CLASS Class;

					// Token: 0x04004B0D RID: 19213
					public uint ThreadId;

					// Token: 0x04004B0E RID: 19214
					public uint ProcessId;

					// Token: 0x04004B0F RID: 19215
					public long TimeStamp;

					// Token: 0x04004B10 RID: 19216
					public Guid Guid;

					// Token: 0x04004B11 RID: 19217
					public uint ClientContext;

					// Token: 0x04004B12 RID: 19218
					public uint Flags;
				}

				// Token: 0x02000C21 RID: 3105
				internal enum WMIDPREQUESTCODE
				{
					// Token: 0x04004B14 RID: 19220
					WMI_GET_ALL_DATA,
					// Token: 0x04004B15 RID: 19221
					WMI_GET_SINGLE_INSTANCE,
					// Token: 0x04004B16 RID: 19222
					WMI_SET_SINGLE_INSTANCE,
					// Token: 0x04004B17 RID: 19223
					WMI_SET_SINGLE_ITEM,
					// Token: 0x04004B18 RID: 19224
					WMI_ENABLE_EVENTS,
					// Token: 0x04004B19 RID: 19225
					WMI_DISABLE_EVENTS,
					// Token: 0x04004B1A RID: 19226
					WMI_ENABLE_COLLECTION,
					// Token: 0x04004B1B RID: 19227
					WMI_DISABLE_COLLECTION,
					// Token: 0x04004B1C RID: 19228
					WMI_REGINFO,
					// Token: 0x04004B1D RID: 19229
					WMI_EXECUTE_METHOD
				}

				// Token: 0x02000C22 RID: 3106
				internal struct EVENT_TRACE
				{
					// Token: 0x04004B1E RID: 19230
					public SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE_HEADER Header;

					// Token: 0x04004B1F RID: 19231
					public uint InstanceId;

					// Token: 0x04004B20 RID: 19232
					public uint ParentInstanceId;

					// Token: 0x04004B21 RID: 19233
					public Guid ParentGuid;

					// Token: 0x04004B22 RID: 19234
					public IntPtr MofData;

					// Token: 0x04004B23 RID: 19235
					public uint MofLength;

					// Token: 0x04004B24 RID: 19236
					public uint ClientContext;
				}

				// Token: 0x02000C23 RID: 3107
				internal struct SYSTEMTIME
				{
					// Token: 0x04004B25 RID: 19237
					private short wYear;

					// Token: 0x04004B26 RID: 19238
					private short wMonth;

					// Token: 0x04004B27 RID: 19239
					private short wDayOfWeek;

					// Token: 0x04004B28 RID: 19240
					private short wDay;

					// Token: 0x04004B29 RID: 19241
					private short wHour;

					// Token: 0x04004B2A RID: 19242
					private short wMinute;

					// Token: 0x04004B2B RID: 19243
					private short wSecond;

					// Token: 0x04004B2C RID: 19244
					private short wMilliseconds;
				}

				// Token: 0x02000C24 RID: 3108
				[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
				internal struct TIME_ZONE_INFORMATION
				{
					// Token: 0x04004B2D RID: 19245
					private uint Bias;

					// Token: 0x04004B2E RID: 19246
					[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
					private string StandardName;

					// Token: 0x04004B2F RID: 19247
					private SPUsageManager.TraceProvider.NativeMethods.SYSTEMTIME StandardDate;

					// Token: 0x04004B30 RID: 19248
					private uint StandardBias;

					// Token: 0x04004B31 RID: 19249
					[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
					private string DaylightName;

					// Token: 0x04004B32 RID: 19250
					private SPUsageManager.TraceProvider.NativeMethods.SYSTEMTIME DaylightDate;

					// Token: 0x04004B33 RID: 19251
					private uint DaylightBias;
				}

				// Token: 0x02000C25 RID: 3109
				internal struct TRACE_LOGFILE_HEADER
				{
					// Token: 0x04004B34 RID: 19252
					private uint BufferSize;

					// Token: 0x04004B35 RID: 19253
					private uint Version;

					// Token: 0x04004B36 RID: 19254
					private uint ProviderVersion;

					// Token: 0x04004B37 RID: 19255
					private uint NumberOfProcessors;

					// Token: 0x04004B38 RID: 19256
					private long EndTime;

					// Token: 0x04004B39 RID: 19257
					private uint TimerResolution;

					// Token: 0x04004B3A RID: 19258
					private uint MaximumFileSize;

					// Token: 0x04004B3B RID: 19259
					private uint LogFileMode;

					// Token: 0x04004B3C RID: 19260
					private uint BuffersWritten;

					// Token: 0x04004B3D RID: 19261
					private uint StartBuffers;

					// Token: 0x04004B3E RID: 19262
					private uint PointerSize;

					// Token: 0x04004B3F RID: 19263
					private uint EventsLost;

					// Token: 0x04004B40 RID: 19264
					private uint CpuSpeedInMHz;

					// Token: 0x04004B41 RID: 19265
					private IntPtr LoggerName;

					// Token: 0x04004B42 RID: 19266
					private IntPtr LogFileName;

					// Token: 0x04004B43 RID: 19267
					private SPUsageManager.TraceProvider.NativeMethods.TIME_ZONE_INFORMATION TimeZone;

					// Token: 0x04004B44 RID: 19268
					private long BootTime;

					// Token: 0x04004B45 RID: 19269
					private long PerfFreq;

					// Token: 0x04004B46 RID: 19270
					private long StartTime;

					// Token: 0x04004B47 RID: 19271
					private uint ReservedFlags;

					// Token: 0x04004B48 RID: 19272
					private uint BuffersLost;
				}

				// Token: 0x02000C26 RID: 3110
				internal struct EVENT_TRACE_LOGFILE
				{
					// Token: 0x04004B49 RID: 19273
					[MarshalAs(UnmanagedType.LPWStr)]
					public string LogFileName;

					// Token: 0x04004B4A RID: 19274
					[MarshalAs(UnmanagedType.LPWStr)]
					private string LoggerName;

					// Token: 0x04004B4B RID: 19275
					private ulong CurrentTime;

					// Token: 0x04004B4C RID: 19276
					private uint BuffersRead;

					// Token: 0x04004B4D RID: 19277
					private uint LogFileMode;

					// Token: 0x04004B4E RID: 19278
					private SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE CurrentEvent;

					// Token: 0x04004B4F RID: 19279
					private SPUsageManager.TraceProvider.NativeMethods.TRACE_LOGFILE_HEADER LogfileHeader;

					// Token: 0x04004B50 RID: 19280
					private IntPtr pBufferCallback;

					// Token: 0x04004B51 RID: 19281
					private uint BufferSize;

					// Token: 0x04004B52 RID: 19282
					private uint Filled;

					// Token: 0x04004B53 RID: 19283
					private uint EventsLost;

					// Token: 0x04004B54 RID: 19284
					public SPUsageManager.TraceProvider.NativeMethods.EventCallback pEventCallback;

					// Token: 0x04004B55 RID: 19285
					private uint IsKernelTrace;

					// Token: 0x04004B56 RID: 19286
					private IntPtr Context;
				}

				// Token: 0x02000C27 RID: 3111
				internal struct EVENT_DESCRIPTOR
				{
					// Token: 0x04004B57 RID: 19287
					public ushort Id;

					// Token: 0x04004B58 RID: 19288
					public byte Version;

					// Token: 0x04004B59 RID: 19289
					public byte Channel;

					// Token: 0x04004B5A RID: 19290
					public byte Level;

					// Token: 0x04004B5B RID: 19291
					public byte Opcode;

					// Token: 0x04004B5C RID: 19292
					public ushort Task;

					// Token: 0x04004B5D RID: 19293
					public ulong Keyword;
				}

				// Token: 0x02000C28 RID: 3112
				internal struct EVENT_DATA_DESCRIPTOR
				{
					// Token: 0x04004B5E RID: 19294
					public unsafe byte* data;

					// Token: 0x04004B5F RID: 19295
					public uint Size;

					// Token: 0x04004B60 RID: 19296
					public uint Reserved;
				}

				// Token: 0x02000C29 RID: 3113
				// (Invoke) Token: 0x060085D4 RID: 34260
				internal delegate void EventCallback(ref SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE pEvent);

				// Token: 0x02000C2A RID: 3114
				// (Invoke) Token: 0x060085D8 RID: 34264
				internal unsafe delegate uint EtwProc(SPUsageManager.TraceProvider.NativeMethods.WMIDPREQUESTCODE requestCode, IntPtr requestContext, uint* bufferSize, IntPtr buffer);
			}

			// Token: 0x02000C2B RID: 3115
			internal sealed class TraceSessionHandle : SafeHandleMinusOneIsInvalid
			{
				// Token: 0x060085DB RID: 34267 RVA: 0x003B9FCF File Offset: 0x003B81CF
				private TraceSessionHandle()
					: base(true)
				{
				}

				// Token: 0x060085DC RID: 34268 RVA: 0x003B9FD8 File Offset: 0x003B81D8
				[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
				protected override bool ReleaseHandle()
				{
					return this.CloseTrace() == 0;
				}

				// Token: 0x060085DD RID: 34269 RVA: 0x003B9FE3 File Offset: 0x003B81E3
				internal static bool IsNullOrInvalid(SPUsageManager.TraceProvider.TraceSessionHandle traceHandle)
				{
					return traceHandle == null || traceHandle.IsInvalid;
				}

				// Token: 0x060085DE RID: 34270 RVA: 0x003B9FF0 File Offset: 0x003B81F0
				internal static SPUsageManager.TraceProvider.TraceSessionHandle OpenTrace(string logFile, SPUsageManager.TraceProvider.NativeMethods.EventCallback eventCallback)
				{
					if (string.IsNullOrEmpty(logFile))
					{
						throw new ArgumentNullException("logFile");
					}
					if (eventCallback == null)
					{
						throw new ArgumentNullException("eventCallback");
					}
					SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE_LOGFILE event_TRACE_LOGFILE = default(SPUsageManager.TraceProvider.NativeMethods.EVENT_TRACE_LOGFILE);
					event_TRACE_LOGFILE.LogFileName = logFile;
					event_TRACE_LOGFILE.pEventCallback = eventCallback;
					long num = SPUsageManager.TraceProvider.NativeMethods.OpenTraceW(ref event_TRACE_LOGFILE);
					SPUsageManager.TraceProvider.TraceSessionHandle traceSessionHandle = new SPUsageManager.TraceProvider.TraceSessionHandle();
					traceSessionHandle.SetHandle(new IntPtr(num));
					if (SPUsageManager.TraceProvider.TraceSessionHandle.IsNullOrInvalid(traceSessionHandle))
					{
						Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
					}
					return traceSessionHandle;
				}

				// Token: 0x060085DF RID: 34271 RVA: 0x003BA064 File Offset: 0x003B8264
				internal static int ProcessTrace(SPUsageManager.TraceProvider.TraceSessionHandle traceHandle)
				{
					if (SPUsageManager.TraceProvider.TraceSessionHandle.IsNullOrInvalid(traceHandle))
					{
						throw new ArgumentNullException("traceHandle");
					}
					int num = SPUsageManager.TraceProvider.NativeMethods.ProcessTrace(new long[] { traceHandle.handle.ToInt64() }, 1U, IntPtr.Zero, IntPtr.Zero);
					if (num != 0)
					{
						Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
					}
					return num;
				}

				// Token: 0x060085E0 RID: 34272 RVA: 0x003BA0BC File Offset: 0x003B82BC
				[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
				private int CloseTrace()
				{
					int num = 0;
					if (!base.IsClosed && !this.IsInvalid)
					{
						num = SPUsageManager.TraceProvider.NativeMethods.CloseTrace(this.handle.ToInt64());
						if (num != 0)
						{
							ULS.SendTraceTag(943010424U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Could not close handle to usage log file. The last Win32 Error was: '{0}'.", new object[] { Marshal.GetLastWin32Error() });
						}
					}
					return num;
				}
			}
		}

		// Token: 0x02000C2C RID: 3116
		[Guid("4C44C850-9550-4287-90B0-0A409B4DA258")]
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private class UsageManagerServiceTimerJobDefinition : SPAdministrationServiceJobDefinition
		{
			// Token: 0x060085E1 RID: 34273 RVA: 0x003BA11B File Offset: 0x003B831B
			public UsageManagerServiceTimerJobDefinition()
			{
			}

			// Token: 0x060085E2 RID: 34274 RVA: 0x003BA123 File Offset: 0x003B8323
			public UsageManagerServiceTimerJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
				: base(name, service, server, lockType)
			{
				base.Retry = true;
			}

			// Token: 0x170027CC RID: 10188
			// (get) Token: 0x060085E3 RID: 34275 RVA: 0x003BA137 File Offset: 0x003B8337
			public override string DisplayName
			{
				get
				{
					return SPResource.GetString("UsageManagerServiceJobTitle", new object[0]);
				}
			}

			// Token: 0x170027CD RID: 10189
			// (get) Token: 0x060085E4 RID: 34276 RVA: 0x003BA149 File Offset: 0x003B8349
			public override string Description
			{
				get
				{
					return SPResource.GetString("UsageManagerServiceTimerJobDefinitionDescription", new object[0]);
				}
			}

			// Token: 0x060085E5 RID: 34277 RVA: 0x003BA15C File Offset: 0x003B835C
			public override void Execute(Guid targetInstanceId)
			{
				ULS.SendTraceTag(943010425U, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Executing {0} timer job", new object[] { base.GetType() });
				SPUsageManager child = base.Farm.GetChild<SPUsageManager>();
				if (child != null)
				{
					SPUsageManager.UsageManagerServiceTimerJobDefinition.EnsureUsageLogDirectory(child);
					SPUsageManager.UsageManagerServiceTimerJobDefinition.PushToRegistry(child);
					return;
				}
				ULS.SendTraceTag(943010426U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Usage Manager should not be null");
			}

			// Token: 0x060085E6 RID: 34278 RVA: 0x003BA1C8 File Offset: 0x003B83C8
			internal static void CreateTimerJob(SPFarm farm, SPServer server)
			{
				if (farm == null)
				{
					throw new ArgumentNullException("farm");
				}
				if (!farm.WasJustCreated)
				{
					string text = "UsageManagerServiceTimerJobDefinition";
					if (server != null)
					{
						text = text + ':' + server.Name;
					}
					SPUsageManager.UsageManagerServiceTimerJobDefinition value = farm.TimerService.JobDefinitions.GetValue<SPUsageManager.UsageManagerServiceTimerJobDefinition>(text);
					if (value != null)
					{
						try
						{
							value.Delete();
						}
						catch (ArgumentException)
						{
						}
					}
					new SPUsageManager.UsageManagerServiceTimerJobDefinition(text, farm.TimerService, server, SPJobLockType.None)
					{
						Schedule = new SPOneTimeSchedule(DateTime.Now)
					}.Update(true);
					ULS.SendTraceTag(943010657U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully scheduled '{0}' Timer Job", new object[] { text });
				}
			}

			// Token: 0x060085E7 RID: 34279 RVA: 0x003BA298 File Offset: 0x003B8498
			internal static void PushToRegistry(SPUsageManager UM)
			{
				try
				{
					using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS"))
					{
						if (registryKey != null)
						{
							registryKey.SetValue("UsageLogDir", UM.UsageLogDir, RegistryValueKind.String);
							registryKey.SetValue("UsageLogDiskUsageEnabled", UM.UsageLogDiskUsageEnabled, RegistryValueKind.DWord);
							registryKey.SetValue("UsageLogMaxSpaceGB", UM.UsageLogMaxSpaceGB, RegistryValueKind.DWord);
							registryKey.SetValue("UsageLogCutTime", UM.UsageLogCutTime, RegistryValueKind.DWord);
							registryKey.SetValue("UsageLogMaxFileSize", UM.UsageLogMaxFileSize, RegistryValueKind.DWord);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943010658U, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Unable to access registry to save the registry key for the usage manager. Exception: {0}", new object[] { ex });
					throw;
				}
			}

			// Token: 0x060085E8 RID: 34280 RVA: 0x003BA378 File Offset: 0x003B8578
			internal static void EnsureUsageLogDirectory(SPUsageManager UM)
			{
				if (UM == null)
				{
					throw new ArgumentNullException("UM");
				}
				SPDiagnosticsService.EnsureLogDirectory(UM.UsageLogDir);
			}
		}
	}
}
