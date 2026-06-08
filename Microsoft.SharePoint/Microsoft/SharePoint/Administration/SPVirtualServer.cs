using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A5E RID: 2654
	[Obsolete("Use SPWebApplication or SPIisSettings instead.", false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPVirtualServer
	{
		// Token: 0x17001F4A RID: 8010
		// (get) Token: 0x06006E70 RID: 28272 RVA: 0x00339E84 File Offset: 0x00338084
		public SPIisSettings IisWebSiteSettings
		{
			get
			{
				return this.Application.IisSettings[this.m_Zone];
			}
		}

		// Token: 0x17001F4B RID: 8011
		// (get) Token: 0x06006E71 RID: 28273 RVA: 0x00339E9C File Offset: 0x0033809C
		internal SPUrlZone Zone
		{
			get
			{
				return this.m_Zone;
			}
		}

		// Token: 0x17001F4C RID: 8012
		// (get) Token: 0x06006E72 RID: 28274 RVA: 0x00339EA4 File Offset: 0x003380A4
		// (set) Token: 0x06006E73 RID: 28275 RVA: 0x00339ED0 File Offset: 0x003380D0
		private SPWebApplication Application
		{
			get
			{
				if (this.m_Application == null)
				{
					throw new SPException(SPResource.GetString("V_K2_INSTANCE_NOT_FOUND", new object[0]));
				}
				return this.m_Application;
			}
			set
			{
				this.m_Application = value;
			}
		}

		// Token: 0x06006E74 RID: 28276 RVA: 0x00339ED9 File Offset: 0x003380D9
		internal SPVirtualServer(SPIisWebSite iisInstance)
		{
			this.InitializeIisComponents(iisInstance);
		}

		// Token: 0x06006E75 RID: 28277 RVA: 0x00339EF0 File Offset: 0x003380F0
		public SPVirtualServer(SPWebApplication application, SPUrlZone zone)
		{
			int num;
			SPIisWebSite.LookupByServerComment(application.IisSettings[zone].ServerComment, out num);
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
			{
				this.InitializeIisComponents(spiisWebSite);
			}
			this.InitializeApplicationComponents(application, zone);
		}

		// Token: 0x06006E76 RID: 28278 RVA: 0x00339F58 File Offset: 0x00338158
		internal SPVirtualServer(SPWebApplication application, SPUrlZone zone, SPIisWebSite iisInstance)
		{
			this.InitializeIisComponents(iisInstance);
			this.InitializeApplicationComponents(application, zone);
		}

		// Token: 0x06006E77 RID: 28279 RVA: 0x00339F78 File Offset: 0x00338178
		private void InitializeIisComponents(SPIisWebSite iisInstance)
		{
			this.m_InstanceId = iisInstance.InstanceId;
			this.m_Description = iisInstance.ServerComment;
			using (SPIisVirtualDirectory rootVirtualDirectory = iisInstance.RootVirtualDirectory)
			{
				if (rootVirtualDirectory != null)
				{
					this.m_ApplicationPoolId = rootVirtualDirectory.ApplicationPoolId;
					DirectoryInfo path = rootVirtualDirectory.Path;
					if (path != null)
					{
						this.m_VrPath = path.ToString();
						if (File.Exists(path.ToString() + "\\_vti_pvt\\services.cnf"))
						{
							this.m_State = SPVirtualServerState.NotAdministrable;
						}
					}
				}
			}
			string text = Uri.UriSchemeHttp;
			if (iisInstance.ServerBindings.Length == 0 && iisInstance.SecureBindings.Length == 0)
			{
				this.m_State = SPVirtualServerState.NotAdministrable;
				this.m_Host = Environment.MachineName;
				this.m_Port = 80;
			}
			else
			{
				string text2;
				if (iisInstance.ServerBindings.Length != 0)
				{
					text2 = iisInstance.ServerBindings[0];
				}
				else
				{
					text2 = iisInstance.SecureBindings[0];
					text = Uri.UriSchemeHttps;
				}
				string text3;
				int num;
				string text4;
				if (!SPServerBinding.TryParseBinding(text2, out text3, out num, out text4))
				{
					ULS.SendTraceTag(24499139U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, will use machine name as host and 80 as port, binding: {0}.", new object[] { text2 });
					this.m_Host = Environment.MachineName;
					this.m_Port = 80;
				}
				else
				{
					this.m_Port = num;
					this.m_Host = text4;
					if (string.IsNullOrEmpty(this.m_Host))
					{
						this.m_Host = text3;
					}
					if (string.IsNullOrEmpty(this.m_Host))
					{
						this.m_Host = Environment.MachineName;
					}
				}
			}
			this.m_Uri = new Uri(string.Format(CultureInfo.InstalledUICulture, "{0}://{1}:{2}", new object[] { text, this.m_Host, this.m_Port }));
		}

		// Token: 0x06006E78 RID: 28280 RVA: 0x0033A12C File Offset: 0x0033832C
		internal void InitializeApplicationComponents(SPWebApplication application, SPUrlZone zone)
		{
			this.Application = application;
			this.m_Zone = zone;
			this.m_SiteCollection = new SPSiteCollection(application, zone);
			this.m_Id = application.Id;
			this.m_ApplicationPoolId = application.ApplicationPool.Name;
			this.m_ContentDatabases = application.ContentDatabases;
			this.m_PresenceEnabled = application.PresenceEnabled;
			this.m_Uri = application.GetResponseUri(zone);
			this.m_Version = SPProvisioningAssistant.GetVersionOnIisWebSite(this.IISInstanceId);
			if (this.Version == SPVirtualServer.GetCurrentBuildVersion())
			{
				this.m_State = SPVirtualServerState.Ready;
				return;
			}
			this.m_State = SPVirtualServerState.NeedUpgrade;
		}

		// Token: 0x17001F4D RID: 8013
		// (get) Token: 0x06006E79 RID: 28281 RVA: 0x0033A1C8 File Offset: 0x003383C8
		public SPWebApplication WebApplication
		{
			get
			{
				return this.Application;
			}
		}

		// Token: 0x17001F4E RID: 8014
		// (get) Token: 0x06006E7A RID: 28282 RVA: 0x0033A1D0 File Offset: 0x003383D0
		public string HostName
		{
			get
			{
				return this.m_Host;
			}
		}

		// Token: 0x17001F4F RID: 8015
		// (get) Token: 0x06006E7B RID: 28283 RVA: 0x0033A1D8 File Offset: 0x003383D8
		public int Port
		{
			get
			{
				return this.m_Port;
			}
		}

		// Token: 0x17001F50 RID: 8016
		// (get) Token: 0x06006E7C RID: 28284 RVA: 0x0033A1E0 File Offset: 0x003383E0
		public Uri Url
		{
			get
			{
				return this.m_Uri;
			}
		}

		// Token: 0x17001F51 RID: 8017
		// (get) Token: 0x06006E7D RID: 28285 RVA: 0x0033A1E8 File Offset: 0x003383E8
		// (set) Token: 0x06006E7E RID: 28286 RVA: 0x0033A1EF File Offset: 0x003383EF
		[Obsolete("Use SPSecurity.CatchAccessDeniedException instead")]
		public bool CatchAccessDeniedException
		{
			get
			{
				return SPSecurity.CatchAccessDeniedException;
			}
			set
			{
				SPSecurity.CatchAccessDeniedException = value;
			}
		}

		// Token: 0x17001F52 RID: 8018
		// (get) Token: 0x06006E7F RID: 28287 RVA: 0x0033A1F7 File Offset: 0x003383F7
		public SPSiteCollection Sites
		{
			get
			{
				return this.m_SiteCollection;
			}
		}

		// Token: 0x06006E80 RID: 28288 RVA: 0x0033A200 File Offset: 0x00338400
		public SPWebTemplateCollection GetWebTemplates(uint LCID)
		{
			string webTemplates;
			using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
			{
				webTemplates = requestNoAuth.GetWebTemplates(LCID, 15);
			}
			SPWebTemplateCollection spwebTemplateCollection = new SPWebTemplateCollection(webTemplates, LCID);
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate", new object[0]));
			}
			foreach (SPPersistedCustomWebTemplate sppersistedCustomWebTemplate in contentService.GalleryCustomTemplates)
			{
				if (sppersistedCustomWebTemplate.LocaleId == LCID)
				{
					spwebTemplateCollection.Add(new SPCustomWebTemplate(sppersistedCustomWebTemplate));
				}
			}
			SQM.SetDpValue(SQMDP.DATAID_WEBTEMPLATEDEFINITIONS, Convert.ToUInt32(spwebTemplateCollection.Count));
			return spwebTemplateCollection;
		}

		// Token: 0x17001F53 RID: 8019
		// (get) Token: 0x06006E81 RID: 28289 RVA: 0x0033A2D0 File Offset: 0x003384D0
		public SPVirtualServerConfig Config
		{
			get
			{
				if (this.m_Config == null)
				{
					this.m_Config = new SPVirtualServerConfig(this);
				}
				return this.m_Config;
			}
		}

		// Token: 0x17001F54 RID: 8020
		// (get) Token: 0x06006E82 RID: 28290 RVA: 0x0033A2EC File Offset: 0x003384EC
		public int IISInstanceId
		{
			get
			{
				return this.m_InstanceId;
			}
		}

		// Token: 0x17001F55 RID: 8021
		// (get) Token: 0x06006E83 RID: 28291 RVA: 0x0033A2F4 File Offset: 0x003384F4
		public Guid VirtualServerId
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17001F56 RID: 8022
		// (get) Token: 0x06006E84 RID: 28292 RVA: 0x0033A2FC File Offset: 0x003384FC
		public string Description
		{
			get
			{
				return this.m_Description;
			}
		}

		// Token: 0x17001F57 RID: 8023
		// (get) Token: 0x06006E85 RID: 28293 RVA: 0x0033A304 File Offset: 0x00338504
		public bool PresenceEnabled
		{
			get
			{
				return this.Application.PresenceEnabled;
			}
		}

		// Token: 0x17001F58 RID: 8024
		// (get) Token: 0x06006E86 RID: 28294 RVA: 0x0033A311 File Offset: 0x00338511
		public Version Version
		{
			get
			{
				return this.m_Version;
			}
		}

		// Token: 0x17001F59 RID: 8025
		// (get) Token: 0x06006E87 RID: 28295 RVA: 0x0033A319 File Offset: 0x00338519
		public SPVirtualServerState State
		{
			get
			{
				return this.m_State;
			}
		}

		// Token: 0x17001F5A RID: 8026
		// (get) Token: 0x06006E88 RID: 28296 RVA: 0x0033A321 File Offset: 0x00338521
		public string ApplicationPoolId
		{
			get
			{
				return this.m_ApplicationPoolId;
			}
		}

		// Token: 0x17001F5B RID: 8027
		// (get) Token: 0x06006E89 RID: 28297 RVA: 0x0033A329 File Offset: 0x00338529
		internal string VrPath
		{
			get
			{
				return this.m_VrPath;
			}
		}

		// Token: 0x17001F5C RID: 8028
		// (get) Token: 0x06006E8A RID: 28298 RVA: 0x0033A334 File Offset: 0x00338534
		public string OutboundSmtpServer
		{
			get
			{
				SPOutboundMailServiceInstance outboundMailServiceInstance = this.WebApplication.OutboundMailServiceInstance;
				if (outboundMailServiceInstance != null)
				{
					return outboundMailServiceInstance.Server.Address;
				}
				return null;
			}
		}

		// Token: 0x17001F5D RID: 8029
		// (get) Token: 0x06006E8B RID: 28299 RVA: 0x0033A363 File Offset: 0x00338563
		public string MailFromAddress
		{
			get
			{
				return this.WebApplication.OutboundMailSenderAddress;
			}
		}

		// Token: 0x17001F5E RID: 8030
		// (get) Token: 0x06006E8C RID: 28300 RVA: 0x0033A370 File Offset: 0x00338570
		public string MailReplyToAddress
		{
			get
			{
				return this.WebApplication.OutboundMailReplyToAddress;
			}
		}

		// Token: 0x17001F5F RID: 8031
		// (get) Token: 0x06006E8D RID: 28301 RVA: 0x0033A37D File Offset: 0x0033857D
		public int MailCodePage
		{
			get
			{
				return this.WebApplication.OutboundMailCodePage;
			}
		}

		// Token: 0x06006E8E RID: 28302 RVA: 0x0033A38A File Offset: 0x0033858A
		public string MakeFullUrl(string strUrl)
		{
			return this.Application.GetResponseUri(this.m_Zone, strUrl).ToString();
		}

		// Token: 0x06006E8F RID: 28303 RVA: 0x0033A3A3 File Offset: 0x003385A3
		public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage)
		{
			this.WebApplication.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage);
		}

		// Token: 0x17001F60 RID: 8032
		// (get) Token: 0x06006E90 RID: 28304 RVA: 0x0033A3B5 File Offset: 0x003385B5
		public SPContentDatabaseCollection ContentDatabases
		{
			get
			{
				return this.Application.ContentDatabases;
			}
		}

		// Token: 0x06006E91 RID: 28305 RVA: 0x0033A3C2 File Offset: 0x003385C2
		[Obsolete("UpgradeVirtualServer() is a deprecated method")]
		public void UpgradeVirtualServer(bool bForceUpgrade)
		{
			this.WebApplication.Upgrade();
		}

		// Token: 0x06006E92 RID: 28306 RVA: 0x0033A3D0 File Offset: 0x003385D0
		private static Version GetCurrentBuildVersion()
		{
			if (SPVirtualServer.s_CurrentBuildVersion == null)
			{
				string text;
				using (SPRequest request = SPFarm.Request)
				{
					request.GetSTSVersion(out text);
				}
				SPVirtualServer.s_CurrentBuildVersion = new Version(text);
			}
			return SPVirtualServer.s_CurrentBuildVersion;
		}

		// Token: 0x04004086 RID: 16518
		private SPWebApplication m_Application;

		// Token: 0x04004087 RID: 16519
		private SPUrlZone m_Zone;

		// Token: 0x04004088 RID: 16520
		private string m_Host;

		// Token: 0x04004089 RID: 16521
		private int m_Port;

		// Token: 0x0400408A RID: 16522
		private Uri m_Uri;

		// Token: 0x0400408B RID: 16523
		private SPSiteCollection m_SiteCollection;

		// Token: 0x0400408C RID: 16524
		private int m_InstanceId;

		// Token: 0x0400408D RID: 16525
		private Guid m_Id;

		// Token: 0x0400408E RID: 16526
		private string m_Description;

		// Token: 0x0400408F RID: 16527
		private SPVirtualServerState m_State = SPVirtualServerState.NeedExtend;

		// Token: 0x04004090 RID: 16528
		private string m_ApplicationPoolId;

		// Token: 0x04004091 RID: 16529
		private string m_VrPath;

		// Token: 0x04004092 RID: 16530
		private SPContentDatabaseCollection m_ContentDatabases;

		// Token: 0x04004093 RID: 16531
		private bool m_PresenceEnabled;

		// Token: 0x04004094 RID: 16532
		private Version m_Version;

		// Token: 0x04004095 RID: 16533
		private static Version s_CurrentBuildVersion;

		// Token: 0x04004096 RID: 16534
		private SPVirtualServerConfig m_Config;
	}
}
