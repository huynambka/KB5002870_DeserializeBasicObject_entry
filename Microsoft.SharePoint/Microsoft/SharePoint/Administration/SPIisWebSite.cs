using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web.Hosting;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000910 RID: 2320
	[Upgradable]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPIisWebSite : SPMetabaseObject
	{
		// Token: 0x17001B12 RID: 6930
		// (get) Token: 0x0600605B RID: 24667 RVA: 0x002DB1B8 File Offset: 0x002D93B8
		public override bool Exists
		{
			get
			{
				bool flag;
				using (ServerManager serverManager = new ServerManager())
				{
					flag = this.m_Site != null && serverManager.Sites[this.m_Site.Name] != null;
				}
				return flag;
			}
		}

		// Token: 0x17001B13 RID: 6931
		// (get) Token: 0x0600605C RID: 24668 RVA: 0x002DB210 File Offset: 0x002D9410
		public override string Name
		{
			get
			{
				return this.m_Site.Name;
			}
		}

		// Token: 0x17001B14 RID: 6932
		// (get) Token: 0x0600605D RID: 24669 RVA: 0x002DB21D File Offset: 0x002D941D
		internal SPIisVirtualDirectory RootVirtualDirectory
		{
			get
			{
				return new SPIisVirtualDirectory(this, SPIisWebSite.MB_SiteRoot);
			}
		}

		// Token: 0x17001B15 RID: 6933
		// (get) Token: 0x0600605E RID: 24670 RVA: 0x002DB22A File Offset: 0x002D942A
		protected override string SchemaClassName
		{
			get
			{
				return SPConstants.IisWebSiteSchemaClassName;
			}
		}

		// Token: 0x17001B16 RID: 6934
		// (get) Token: 0x0600605F RID: 24671 RVA: 0x002DB234 File Offset: 0x002D9434
		internal string AnonymousUserName
		{
			get
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", this.m_Site.Name);
				return (string)section["userName"];
			}
		}

		// Token: 0x17001B17 RID: 6935
		// (get) Token: 0x06006060 RID: 24672 RVA: 0x002DB274 File Offset: 0x002D9474
		// (set) Token: 0x06006061 RID: 24673 RVA: 0x002DB295 File Offset: 0x002D9495
		public string ServerComment
		{
			get
			{
				if (this.m_Name == null)
				{
					this.m_Name = this.m_Site.Name;
				}
				return this.m_Name;
			}
			set
			{
				SPUtilityInternal.ValidateString(value, SPIisWebSite.s_IllegalServerCommentCharacters);
				this.m_Site.Name = value;
			}
		}

		// Token: 0x17001B18 RID: 6936
		// (get) Token: 0x06006062 RID: 24674 RVA: 0x002DB2B0 File Offset: 0x002D94B0
		// (set) Token: 0x06006063 RID: 24675 RVA: 0x002DB2F0 File Offset: 0x002D94F0
		public HttpErrorsExistingResponseOptions HttpErrorsExistingResponse
		{
			get
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/httpErrors", this.m_Site.Name);
				return (HttpErrorsExistingResponseOptions)section.GetAttributeValue("existingResponse");
			}
			set
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/httpErrors", this.m_Site.Name);
				section.SetAttributeValue("existingResponse", value);
			}
		}

		// Token: 0x17001B19 RID: 6937
		// (get) Token: 0x06006064 RID: 24676 RVA: 0x002DB331 File Offset: 0x002D9531
		public int InstanceId
		{
			get
			{
				return (int)this.m_Site.Id;
			}
		}

		// Token: 0x17001B1A RID: 6938
		// (get) Token: 0x06006065 RID: 24677 RVA: 0x002DB340 File Offset: 0x002D9540
		// (set) Token: 0x06006066 RID: 24678 RVA: 0x002DB3C8 File Offset: 0x002D95C8
		public string[] ServerBindings
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				foreach (Binding binding in this.m_Site.Bindings)
				{
					if ("http".Equals(binding.Protocol))
					{
						arrayList.Add(binding.BindingInformation);
					}
				}
				return (string[])arrayList.ToArray(typeof(string));
			}
			set
			{
				BindingCollection bindings = this.m_Site.Bindings;
				List<Binding> list = new List<Binding>(bindings);
				foreach (Binding binding in list)
				{
					if ("http".Equals(binding.Protocol))
					{
						bindings.Remove(binding);
					}
				}
				for (int i = 0; i < value.Length; i++)
				{
					string text = value[i];
					bindings.Add(text, "http");
				}
			}
		}

		// Token: 0x17001B1B RID: 6939
		// (get) Token: 0x06006067 RID: 24679 RVA: 0x002DB468 File Offset: 0x002D9668
		// (set) Token: 0x06006068 RID: 24680 RVA: 0x002DB4F0 File Offset: 0x002D96F0
		internal string[] SecureBindings
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				foreach (Binding binding in this.m_Site.Bindings)
				{
					if ("https".Equals(binding.Protocol))
					{
						arrayList.Add(binding.BindingInformation);
					}
				}
				return (string[])arrayList.ToArray(typeof(string));
			}
			set
			{
				BindingCollection bindings = this.m_Site.Bindings;
				List<Binding> list = new List<Binding>(bindings);
				foreach (Binding binding in list)
				{
					if ("https".Equals(binding.Protocol))
					{
						bindings.Remove(binding);
					}
				}
				for (int i = 0; i < value.Length; i++)
				{
					string text = value[i];
					bindings.Add(text, "https");
				}
			}
		}

		// Token: 0x17001B1C RID: 6940
		// (get) Token: 0x06006069 RID: 24681 RVA: 0x002DB590 File Offset: 0x002D9790
		internal int[] ServerPorts
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				foreach (Binding binding in this.m_Site.Bindings)
				{
					if ("http".Equals(binding.Protocol) && binding.EndPoint != null)
					{
						arrayList.Add(binding.EndPoint.Port);
					}
				}
				return (int[])arrayList.ToArray(typeof(int));
			}
		}

		// Token: 0x17001B1D RID: 6941
		// (get) Token: 0x0600606A RID: 24682 RVA: 0x002DB62C File Offset: 0x002D982C
		internal int[] SecurePorts
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				foreach (Binding binding in this.m_Site.Bindings)
				{
					if ("https".Equals(binding.Protocol) && binding.EndPoint != null)
					{
						arrayList.Add(binding.EndPoint.Port);
					}
				}
				return (int[])arrayList.ToArray(typeof(int));
			}
		}

		// Token: 0x17001B1E RID: 6942
		// (get) Token: 0x0600606B RID: 24683 RVA: 0x002DB6C8 File Offset: 0x002D98C8
		public SPIisWebSite.SPIisServerState ServerState
		{
			get
			{
				return (SPIisWebSite.SPIisServerState)this.m_Site.State;
			}
		}

		// Token: 0x17001B1F RID: 6943
		// (get) Token: 0x0600606C RID: 24684 RVA: 0x002DB6D8 File Offset: 0x002D98D8
		// (set) Token: 0x0600606D RID: 24685 RVA: 0x002DB71C File Offset: 0x002D991C
		public bool StaticCompressionEnabled
		{
			get
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/urlCompression", this.Name);
				return section["doStaticCompression"].Equals(true);
			}
			set
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/urlCompression", this.Name);
				section["doStaticCompression"] = value;
			}
		}

		// Token: 0x17001B20 RID: 6944
		// (get) Token: 0x0600606E RID: 24686 RVA: 0x002DB758 File Offset: 0x002D9958
		// (set) Token: 0x0600606F RID: 24687 RVA: 0x002DB79C File Offset: 0x002D999C
		public bool DynamicCompressionEnabled
		{
			get
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/urlCompression", this.Name);
				return section["doDynamicCompression"].Equals(true);
			}
			set
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/urlCompression", this.Name);
				section["doDynamicCompression"] = value;
			}
		}

		// Token: 0x17001B21 RID: 6945
		// (get) Token: 0x06006070 RID: 24688 RVA: 0x002DB7D8 File Offset: 0x002D99D8
		public Site CurrentSite
		{
			get
			{
				return this.m_Site;
			}
		}

		// Token: 0x17001B22 RID: 6946
		// (get) Token: 0x06006071 RID: 24689 RVA: 0x002DB7E0 File Offset: 0x002D99E0
		internal SPUpgradeContext UpgradeContext
		{
			get
			{
				if (this.m_UpgradeContext == null)
				{
					this.m_UpgradeContext = new SPUpgradeContext();
				}
				return this.m_UpgradeContext;
			}
		}

		// Token: 0x17001B23 RID: 6947
		// (get) Token: 0x06006072 RID: 24690 RVA: 0x002DB7FC File Offset: 0x002D99FC
		internal static int CurrentInstanceId
		{
			get
			{
				if (SPIisWebSite.s_currentInstanceId == null)
				{
					string text = HostingEnvironment.ApplicationID;
					if (text != null && text.StartsWith("/LM/W3SVC/", StringComparison.Ordinal))
					{
						int num = text.IndexOf('/', 10) - 10;
						if (num > 0)
						{
							text = text.Substring(10, num);
							SPIisWebSite.s_currentInstanceId = new int?(int.Parse(text, NumberFormatInfo.InvariantInfo));
						}
					}
					if (SPIisWebSite.s_currentInstanceId == null)
					{
						object obj = SPThreadContext.Items["INSTANCE_ID"];
						if (obj != null)
						{
							SPIisWebSite.s_currentInstanceId = new int?((int)obj);
						}
						else
						{
							ULS.SendTraceTag(1634154292U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The IIS instance id could not be determined.");
							SPIisWebSite.s_currentInstanceId = new int?(-1);
						}
					}
				}
				return SPIisWebSite.s_currentInstanceId.Value;
			}
		}

		// Token: 0x06006073 RID: 24691 RVA: 0x002DB8D8 File Offset: 0x002D9AD8
		public SPIisWebSite(int instanceId)
			: base(new SPIisService(), instanceId.ToString(NumberFormatInfo.InvariantInfo))
		{
			if (instanceId == 0)
			{
				throw new ArgumentException(SPResource.GetString("InvalidIisInstanceId", new object[] { instanceId }));
			}
			try
			{
				this.m_Site = base.CurrentServerManager.Sites.First<Site>((Site s) => s.Id == (long)instanceId);
			}
			catch (Exception ex)
			{
				this.m_Site = null;
				ULS.SendTraceTag(36832832U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to get Site by Id {0}: {1}", new object[]
				{
					instanceId,
					ex.ToString()
				});
			}
		}

		// Token: 0x06006074 RID: 24692 RVA: 0x002DB9BC File Offset: 0x002D9BBC
		public SPIisWebSite(int instanceId, string instanceName, string path)
			: base(new SPIisService(), instanceId.ToString(NumberFormatInfo.InvariantInfo))
		{
			try
			{
				this.m_Site = base.CurrentServerManager.Sites.Add(instanceName, path, SPIisWebSite.s_DefaultPort);
				this.m_Site.Id = (long)instanceId;
			}
			catch (Exception ex)
			{
				this.m_Site = null;
				ULS.SendTraceTag(36832833U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to create Site {0}: {1}", new object[]
				{
					instanceName,
					ex.ToString()
				});
			}
		}

		// Token: 0x06006075 RID: 24693 RVA: 0x002DBA54 File Offset: 0x002D9C54
		public void Unprovision()
		{
			ULS.SendTraceTag(36832834U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the Site, {0}", new object[] { this.m_Site.Name });
			try
			{
				base.CurrentServerManager.Sites.Remove(this.m_Site);
				base.CurrentServerManager.CommitChanges();
				ULS.SendTraceTag(36832835U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned the Site {0}", new object[] { this.m_Site.Name });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36832836U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to unprovision the Site {0}: {1}", new object[]
				{
					this.m_Site.Name,
					ex.ToString()
				});
			}
		}

		// Token: 0x06006076 RID: 24694 RVA: 0x002DBB24 File Offset: 0x002D9D24
		public override void Update()
		{
			base.Update();
			string name = this.m_Site.Name;
			this.m_Site = base.CurrentServerManager.Sites[name];
		}

		// Token: 0x06006077 RID: 24695 RVA: 0x002DBB5C File Offset: 0x002D9D5C
		internal SPIisVirtualDirectory OpenSubDirectory(string path)
		{
			return new SPIisVirtualDirectory(this.RootVirtualDirectory, path)
			{
				ParentIsDisposable = true
			};
		}

		// Token: 0x06006078 RID: 24696 RVA: 0x002DBB80 File Offset: 0x002D9D80
		public override void Provision()
		{
			this.StaticCompressionEnabled = true;
			this.DynamicCompressionEnabled = true;
			base.Provision();
			string name = this.m_Site.Name;
			this.m_Site = base.CurrentServerManager.Sites[name];
		}

		// Token: 0x06006079 RID: 24697 RVA: 0x002DBBC4 File Offset: 0x002D9DC4
		internal static bool Restart(int instanceId)
		{
			bool flag;
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(instanceId))
			{
				flag = spiisWebSite.Restart();
			}
			return flag;
		}

		// Token: 0x0600607A RID: 24698 RVA: 0x002DBBFC File Offset: 0x002D9DFC
		internal bool Restart()
		{
			this.Stop();
			return this.Start();
		}

		// Token: 0x0600607B RID: 24699 RVA: 0x002DBC0C File Offset: 0x002D9E0C
		internal bool Stop()
		{
			ULS.SendTraceTag(36832837U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Stopping Site {0}.", new object[] { this.m_Site.Name });
			bool flag = false;
			try
			{
				this.m_Site.Stop();
				this.m_Site.ServerAutoStart = false;
				this.Update();
				Site site = new ServerManager().Sites[this.m_Site.Name];
				if (site.State == ObjectState.Stopped)
				{
					flag = true;
					ULS.SendTraceTag(36832838U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully stopped Site {0}.", new object[] { this.m_Site.Name });
				}
				else
				{
					ULS.SendTraceTag(36832839U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempt to stop Site {0}, but current state is {1}.", new object[]
					{
						this.m_Site.Name,
						this.m_Site.State.ToString()
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36832840U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to stop Site {0}: {1}", new object[]
				{
					this.m_Site.Name,
					ex.ToString()
				});
			}
			ULS.SendTraceTag(36832841U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisWebSite.Stop()");
			return flag;
		}

		// Token: 0x0600607C RID: 24700 RVA: 0x002DBD6C File Offset: 0x002D9F6C
		internal bool Start()
		{
			ULS.SendTraceTag(36832842U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Starting Site {0}.", new object[] { this.m_Site.Name });
			bool flag = false;
			try
			{
				this.m_Site.Start();
				this.m_Site.ServerAutoStart = true;
				this.Update();
				Site site = new ServerManager().Sites[this.m_Site.Name];
				if (site.State == ObjectState.Started)
				{
					flag = true;
					ULS.SendTraceTag(36832843U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully started Site {0}.", new object[] { this.m_Site.Name });
				}
				else
				{
					ULS.SendTraceTag(36832844U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempt to start Site {0}, but current state is {1}.", new object[]
					{
						this.m_Site.Name,
						this.m_Site.State.ToString()
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36832845U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to start Site {0}: {1}", new object[]
				{
					this.m_Site.Name,
					ex.ToString()
				});
			}
			ULS.SendTraceTag(36832846U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisWebSite.Start()");
			return flag;
		}

		// Token: 0x0600607D RID: 24701 RVA: 0x002DBECC File Offset: 0x002DA0CC
		internal static bool Lookup(Uri uri, out int instanceId)
		{
			return SPIisWebSite.Lookup(uri, false, out instanceId);
		}

		// Token: 0x0600607E RID: 24702 RVA: 0x002DBED8 File Offset: 0x002DA0D8
		internal static bool Lookup(Uri uri, bool requireHighMatchLevel, out int instanceId)
		{
			instanceId = -1;
			MatchLevel matchLevel = MatchLevel.None;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = SPUtilityInternal.StsCompareStrings(uri.Scheme, Uri.UriSchemeHttps);
			using (ServerManager serverManager = new ServerManager())
			{
				SiteCollection sites = serverManager.Sites;
				foreach (Site site in sites)
				{
					Binding binding = null;
					foreach (Binding binding2 in site.Bindings)
					{
						if ((flag3 && "https".Equals(binding2.Protocol)) || (!flag3 && "http".Equals(binding2.Protocol)))
						{
							binding = binding2;
							break;
						}
					}
					if (binding != null)
					{
						string[] array = binding.BindingInformation.Split(new char[] { ':' });
						if (int.Parse(array[1], NumberFormatInfo.InvariantInfo) == uri.Port)
						{
							MatchLevel matchLevel2 = MatchLevel.Port;
							int num = (int)site.Id;
							if (!flag3 && SPUtilityInternal.StsCompareStrings(uri.Host, array[2]))
							{
								instanceId = num;
							}
							if (SPUtilityInternal.StsCompareStrings(uri.Host, array[0]))
							{
								matchLevel2 = MatchLevel.Ip;
							}
							if ((matchLevel2 == matchLevel && flag) || matchLevel2 > matchLevel)
							{
								using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
								{
									flag = spiisWebSite.ServerState != SPIisWebSite.SPIisServerState.Started;
								}
								matchLevel = matchLevel2;
								instanceId = num;
								flag2 = true;
							}
						}
					}
				}
			}
			if (flag2 && matchLevel == MatchLevel.Port && requireHighMatchLevel)
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0600607F RID: 24703 RVA: 0x002DC0D4 File Offset: 0x002DA2D4
		internal static bool LookupByServerComment(string serverComment, out int instanceId)
		{
			instanceId = -1;
			using (ServerManager serverManager = new ServerManager())
			{
				SiteCollection sites = serverManager.Sites;
				foreach (Site site in sites)
				{
					if (instanceId == -1)
					{
						string name = site.Name;
						if (SPUtilityInternal.StsCompareStrings(name, serverComment))
						{
							instanceId = (int)site.Id;
						}
					}
				}
			}
			return instanceId != -1;
		}

		// Token: 0x06006080 RID: 24704 RVA: 0x002DC184 File Offset: 0x002DA384
		internal static int GetUnusedInstanceId(int preferredInstanceId)
		{
			Random random = new Random();
			int num = 0;
			int instanceId = preferredInstanceId;
			if (instanceId < 1)
			{
				instanceId = random.Next(1, int.MaxValue);
			}
			while (++num < 25)
			{
				try
				{
					new ServerManager().Sites.First<Site>((Site s) => s.Id == (long)instanceId);
					instanceId = random.Next(1, int.MaxValue);
				}
				catch (InvalidOperationException)
				{
					return instanceId;
				}
			}
			throw new InvalidOperationException(SPResource.GetString("CannotFindUnusedInstanceId", new object[0]));
		}

		// Token: 0x06006081 RID: 24705 RVA: 0x002DC238 File Offset: 0x002DA438
		internal static Version GetRegisteredRuntime(object[] scriptMaps)
		{
			Version version = null;
			try
			{
				foreach (string text in scriptMaps)
				{
					string[] array = text.Split(new char[] { ',' });
					if (array.Length >= 2)
					{
						string text2 = array[0].Trim().ToLower(CultureInfo.InvariantCulture);
						if (text2.EndsWith(".aspx"))
						{
							string text3 = array[1].Trim();
							if (text3.ToLower(CultureInfo.InvariantCulture).EndsWith(SPIisWebSite.ASPNET_ISAPI_DLL))
							{
								FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text3);
								string productVersion = versionInfo.ProductVersion;
								version = new Version(productVersion);
								break;
							}
							break;
						}
					}
				}
			}
			catch
			{
				version = null;
			}
			return version;
		}

		// Token: 0x06006082 RID: 24706 RVA: 0x002DC304 File Offset: 0x002DA504
		internal Collection<Uri> GetUrisFromBindings()
		{
			Collection<Uri> collection = new Collection<Uri>();
			foreach (string text in this.ServerBindings)
			{
				collection.Add(this.GetUriFromBinding(text, false));
			}
			foreach (string text2 in this.SecureBindings)
			{
				collection.Add(this.GetUriFromBinding(text2, true));
			}
			return collection;
		}

		// Token: 0x06006083 RID: 24707 RVA: 0x002DC374 File Offset: 0x002DA574
		internal Uri GetUriFromBinding(string binding, bool secure)
		{
			string text;
			int num;
			string text2;
			if (!SPServerBinding.TryParseBinding(binding, out text, out num, out text2))
			{
				ULS.SendTraceTag(24499138U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", new object[] { binding });
				throw new FormatException(SPResource.GetString("ParseIISBindingStringFailed", new object[0]));
			}
			string text3;
			if (!string.IsNullOrEmpty(text2))
			{
				text3 = text2;
			}
			else if (!string.IsNullOrEmpty(text))
			{
				text3 = text;
			}
			else
			{
				text3 = Environment.MachineName;
			}
			if (Uri.CheckHostName(text3) == UriHostNameType.Unknown)
			{
				text3 = Environment.MachineName;
			}
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}", new object[]
			{
				secure ? Uri.UriSchemeHttps : Uri.UriSchemeHttp,
				text3,
				num
			}));
		}

		// Token: 0x06006084 RID: 24708 RVA: 0x002DC438 File Offset: 0x002DA638
		internal DirectoryInfo GetRootVirtualDirectoryPhysicalPath()
		{
			Application application = this.m_Site.Applications[SPIisWebSite.MB_SiteRoot];
			if (application == null)
			{
				return null;
			}
			Microsoft.Web.Administration.VirtualDirectory virtualDirectory = application.VirtualDirectories[0];
			if (virtualDirectory == null)
			{
				return null;
			}
			string physicalPath = virtualDirectory.PhysicalPath;
			if (string.IsNullOrWhiteSpace(physicalPath))
			{
				return null;
			}
			return new DirectoryInfo(physicalPath);
		}

		// Token: 0x040039B5 RID: 14773
		internal static char[] s_IllegalServerCommentCharacters = new char[]
		{
			';', '?', ':', '@', '&', '=', '+', '$', ',', '\\',
			'|', '"', '<', '>', '/'
		};

		// Token: 0x040039B6 RID: 14774
		private string m_Name;

		// Token: 0x040039B7 RID: 14775
		private static readonly string MB_SiteRoot = "/";

		// Token: 0x040039B8 RID: 14776
		private static readonly int s_DefaultPort = 80;

		// Token: 0x040039B9 RID: 14777
		internal static readonly string ASPNETRegistrationTool = "aspnet_regiis.exe";

		// Token: 0x040039BA RID: 14778
		private SPUpgradeContext m_UpgradeContext;

		// Token: 0x040039BB RID: 14779
		private static int? s_currentInstanceId = null;

		// Token: 0x040039BC RID: 14780
		internal static readonly string ASPNET_ISAPI_DLL = "aspnet_isapi.dll";

		// Token: 0x040039BD RID: 14781
		private Site m_Site;

		// Token: 0x02000911 RID: 2321
		public enum SPIisServerState
		{
			// Token: 0x040039BF RID: 14783
			Starting,
			// Token: 0x040039C0 RID: 14784
			Started,
			// Token: 0x040039C1 RID: 14785
			Stopping,
			// Token: 0x040039C2 RID: 14786
			Stopped,
			// Token: 0x040039C3 RID: 14787
			Unknown
		}
	}
}
