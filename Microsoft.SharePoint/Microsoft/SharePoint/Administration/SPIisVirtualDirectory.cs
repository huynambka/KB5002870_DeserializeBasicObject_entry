using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200090D RID: 2317
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPIisVirtualDirectory : SPMetabaseObject
	{
		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x0600603F RID: 24639 RVA: 0x002DA550 File Offset: 0x002D8750
		public override bool Exists
		{
			get
			{
				bool flag;
				using (ServerManager serverManager = new ServerManager())
				{
					Site site = serverManager.Sites[this.m_Site.Name];
					flag = this.m_Application != null && site.Applications[this.m_Application.Path] != null;
				}
				return flag;
			}
		}

		// Token: 0x17001B04 RID: 6916
		// (get) Token: 0x06006040 RID: 24640 RVA: 0x002DA5C0 File Offset: 0x002D87C0
		public override string Name
		{
			get
			{
				return this.m_Application.Path;
			}
		}

		// Token: 0x17001B05 RID: 6917
		// (get) Token: 0x06006041 RID: 24641 RVA: 0x002DA5D0 File Offset: 0x002D87D0
		internal string LocationTag
		{
			get
			{
				string path = this.m_Application.Path;
				if (!this.m_IsApplication)
				{
					return path.Substring(1) + this.m_VirtualDirectory.Path;
				}
				if ("/".Equals(path))
				{
					return this.m_Site.Name;
				}
				return path.Substring(1);
			}
		}

		// Token: 0x17001B06 RID: 6918
		// (get) Token: 0x06006042 RID: 24642 RVA: 0x002DA629 File Offset: 0x002D8829
		internal Site CurrentSite
		{
			get
			{
				return this.m_Site;
			}
		}

		// Token: 0x17001B07 RID: 6919
		// (get) Token: 0x06006043 RID: 24643 RVA: 0x002DA631 File Offset: 0x002D8831
		// (set) Token: 0x06006044 RID: 24644 RVA: 0x002DA639 File Offset: 0x002D8839
		public bool IsApplication
		{
			get
			{
				return this.m_IsApplication;
			}
			set
			{
				this.m_IsApplication = value;
			}
		}

		// Token: 0x17001B08 RID: 6920
		// (get) Token: 0x06006045 RID: 24645 RVA: 0x002DA644 File Offset: 0x002D8844
		// (set) Token: 0x06006046 RID: 24646 RVA: 0x002DA6E0 File Offset: 0x002D88E0
		internal string AuthenticationProviders
		{
			get
			{
				string text = "";
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/security/authentication/windowsAuthentication", this.LocationTag);
				ConfigurationElementCollection collection = section.GetCollection("providers");
				foreach (ConfigurationElement configurationElement in collection)
				{
					text = text + configurationElement.GetAttributeValue("value") + ",";
				}
				return text.TrimEnd(new char[] { ',' });
			}
			set
			{
				string[] array = value.Split(new char[] { ',' });
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/security/authentication/windowsAuthentication", this.LocationTag);
				ConfigurationElementCollection collection = section.GetCollection("providers");
				collection.Clear();
				foreach (string text in array)
				{
					ConfigurationElement configurationElement = collection.CreateElement();
					configurationElement.SetAttributeValue("value", text);
					collection.Add(configurationElement);
				}
			}
		}

		// Token: 0x17001B09 RID: 6921
		// (get) Token: 0x06006047 RID: 24647 RVA: 0x002DA768 File Offset: 0x002D8968
		internal bool UsesKerberos
		{
			get
			{
				string authenticationProviders = this.AuthenticationProviders;
				return string.IsNullOrEmpty(authenticationProviders) || authenticationProviders.IndexOf("Negotiate", StringComparison.InvariantCultureIgnoreCase) >= 0;
			}
		}

		// Token: 0x17001B0A RID: 6922
		// (get) Token: 0x06006048 RID: 24648 RVA: 0x002DA798 File Offset: 0x002D8998
		// (set) Token: 0x06006049 RID: 24649 RVA: 0x002DA7D4 File Offset: 0x002D89D4
		public AccessFlags AccessFlags
		{
			get
			{
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/handlers", this.LocationTag);
				return (AccessFlags)section.GetAttribute("AccessPolicy").Value;
			}
			set
			{
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/handlers", this.LocationTag);
				section.GetAttribute("AccessPolicy").Value = value;
			}
		}

		// Token: 0x17001B0B RID: 6923
		// (get) Token: 0x0600604A RID: 24650 RVA: 0x002DA810 File Offset: 0x002D8A10
		// (set) Token: 0x0600604B RID: 24651 RVA: 0x002DA839 File Offset: 0x002D8A39
		public new DirectoryInfo Path
		{
			get
			{
				string physicalPath = this.m_RootVirtualDirectory.PhysicalPath;
				if (string.IsNullOrEmpty(physicalPath))
				{
					return null;
				}
				return new DirectoryInfo(physicalPath);
			}
			set
			{
				this.m_RootVirtualDirectory.PhysicalPath = value.ToString();
			}
		}

		// Token: 0x17001B0C RID: 6924
		// (get) Token: 0x0600604C RID: 24652 RVA: 0x002DA84C File Offset: 0x002D8A4C
		// (set) Token: 0x0600604D RID: 24653 RVA: 0x002DA859 File Offset: 0x002D8A59
		public string ApplicationPoolId
		{
			get
			{
				return this.m_Application.ApplicationPoolName;
			}
			set
			{
				if (!this.IsApplication)
				{
					throw new InvalidOperationException(SPResource.GetString("MakeDirIisApp", new object[0]));
				}
				this.m_Application.ApplicationPoolName = value;
			}
		}

		// Token: 0x17001B0D RID: 6925
		// (get) Token: 0x0600604E RID: 24654 RVA: 0x002DA888 File Offset: 0x002D8A88
		// (set) Token: 0x0600604F RID: 24655 RVA: 0x002DA950 File Offset: 0x002D8B50
		public TimeSpan Expires
		{
			get
			{
				TimeSpan timeSpan = default(TimeSpan);
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/staticContent", this.LocationTag);
				ConfigurationElement childElement = section.GetChildElement("clientCache");
				if (childElement["cacheControlMode"].Equals(3))
				{
					try
					{
						timeSpan = DateTime.Parse((string)childElement["httpExpires"]).Subtract(DateTime.Now);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to parse httpExpires {0}: {1}", new object[]
						{
							(string)childElement["httpExpires"],
							ex.ToString()
						});
					}
				}
				return timeSpan;
			}
			set
			{
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/staticContent", this.LocationTag);
				ConfigurationElement childElement = section.GetChildElement("clientCache");
				if (childElement["cacheControlMode"].Equals(3))
				{
					childElement["httpExpires"] = DateTime.Now.Add(value).ToString("r");
				}
			}
		}

		// Token: 0x17001B0E RID: 6926
		// (get) Token: 0x06006050 RID: 24656 RVA: 0x002DA9C0 File Offset: 0x002D8BC0
		// (set) Token: 0x06006051 RID: 24657 RVA: 0x002DAA6C File Offset: 0x002D8C6C
		public string[] CustomHeaders
		{
			get
			{
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/httpProtocol", this.LocationTag);
				ConfigurationElementCollection collection = section.GetCollection("customHeaders");
				List<string> list = new List<string>();
				foreach (ConfigurationElement configurationElement in collection)
				{
					string text = (string)configurationElement.GetAttributeValue("name") + ": " + (string)configurationElement.GetAttributeValue("value");
					list.Add(text);
				}
				return list.ToArray();
			}
			set
			{
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/httpProtocol", this.LocationTag);
				ConfigurationElementCollection collection = section.GetCollection("customHeaders");
				collection.Clear();
				for (int i = 0; i < value.Length; i++)
				{
					string text = value[i];
					ConfigurationElement configurationElement = collection.CreateElement();
					configurationElement.SetAttributeValue("name", text.Split(":".ToCharArray(), 2)[0]);
					configurationElement.SetAttributeValue("value", text.Split(":".ToCharArray(), 2)[1].TrimStart(new char[0]));
					collection.Add(configurationElement);
				}
			}
		}

		// Token: 0x17001B0F RID: 6927
		// (get) Token: 0x06006052 RID: 24658 RVA: 0x002DAB14 File Offset: 0x002D8D14
		// (set) Token: 0x06006053 RID: 24659 RVA: 0x002DAB9C File Offset: 0x002D8D9C
		public string[] ScriptMaps
		{
			get
			{
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/fastCgi", this.LocationTag);
				ConfigurationElementCollection collection = section.GetCollection();
				List<string> list = new List<string>();
				foreach (ConfigurationElement configurationElement in collection)
				{
					list.Add((string)configurationElement.GetAttributeValue("value"));
				}
				return list.ToArray();
			}
			set
			{
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/fastCgi", this.LocationTag);
				ConfigurationElementCollection collection = section.GetCollection();
				collection.Clear();
				for (int i = 0; i < value.Length; i++)
				{
					string text = value[i];
					ConfigurationElement configurationElement = collection.CreateElement();
					configurationElement.SetAttributeValue("value", text);
					collection.Add(configurationElement);
				}
			}
		}

		// Token: 0x17001B10 RID: 6928
		// (get) Token: 0x06006054 RID: 24660 RVA: 0x002DAC04 File Offset: 0x002D8E04
		// (set) Token: 0x06006055 RID: 24661 RVA: 0x002DACCC File Offset: 0x002D8ECC
		public SPIisVirtualDirectory.AuthorizationFlags AuthorizationProtocols
		{
			get
			{
				SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = (SPIisVirtualDirectory.AuthorizationFlags)0;
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/security/authentication/anonymousAuthentication", this.LocationTag);
				if ((bool)section.GetAttributeValue("enabled"))
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
				}
				ConfigurationSection section2 = this.m_Configuration.GetSection("system.webServer/security/authentication/basicAuthentication", this.LocationTag);
				if ((bool)section2.GetAttributeValue("enabled"))
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Basic;
				}
				ConfigurationSection section3 = this.m_Configuration.GetSection("system.webServer/security/authentication/windowsAuthentication", this.LocationTag);
				if ((bool)section3.GetAttributeValue("enabled"))
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.NTLM;
				}
				ConfigurationSection section4 = this.m_Configuration.GetSection("system.webServer/security/authentication/digestAuthentication", this.LocationTag);
				if ((bool)section4.GetAttributeValue("enabled"))
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.MD5;
				}
				return authorizationFlags;
			}
			set
			{
				ConfigurationSection section = this.m_Configuration.GetSection("system.webServer/security/authentication/anonymousAuthentication", this.LocationTag);
				section.SetAttributeValue("enabled", (value & SPIisVirtualDirectory.AuthorizationFlags.Anonymous) != (SPIisVirtualDirectory.AuthorizationFlags)0);
				ConfigurationSection section2 = this.m_Configuration.GetSection("system.webServer/security/authentication/basicAuthentication", this.LocationTag);
				section2.SetAttributeValue("enabled", (value & SPIisVirtualDirectory.AuthorizationFlags.Basic) != (SPIisVirtualDirectory.AuthorizationFlags)0);
				ConfigurationSection section3 = this.m_Configuration.GetSection("system.webServer/security/authentication/windowsAuthentication", this.LocationTag);
				section3.SetAttributeValue("enabled", (value & SPIisVirtualDirectory.AuthorizationFlags.NTLM) != (SPIisVirtualDirectory.AuthorizationFlags)0);
				ConfigurationSection section4 = this.m_Configuration.GetSection("system.webServer/security/authentication/digestAuthentication", this.LocationTag);
				section4.SetAttributeValue("enabled", (value & SPIisVirtualDirectory.AuthorizationFlags.MD5) != (SPIisVirtualDirectory.AuthorizationFlags)0);
			}
		}

		// Token: 0x17001B11 RID: 6929
		// (get) Token: 0x06006056 RID: 24662 RVA: 0x002DAD9A File Offset: 0x002D8F9A
		protected override string SchemaClassName
		{
			get
			{
				return SPConstants.IisVirtualDirectorySchemaClassName;
			}
		}

		// Token: 0x06006057 RID: 24663 RVA: 0x002DADA4 File Offset: 0x002D8FA4
		public SPIisVirtualDirectory(SPIisWebSite parent, string path)
			: base(parent, path)
		{
			base.ParentIsDisposable = false;
			this.m_IsApplication = true;
			string name = parent.Name;
			this.m_Site = base.CurrentServerManager.Sites[name];
			this.m_Application = this.m_Site.Applications[path];
			this.m_RootVirtualDirectory = this.m_Application.VirtualDirectories[0];
			if ("/".Equals(path))
			{
				this.m_Configuration = base.CurrentServerManager.GetApplicationHostConfiguration();
				return;
			}
			this.m_Configuration = base.CurrentServerManager.GetWebConfiguration(this.m_Site.Name);
		}

		// Token: 0x06006058 RID: 24664 RVA: 0x002DAE50 File Offset: 0x002D9050
		public SPIisVirtualDirectory(SPIisVirtualDirectory parent, string path)
			: base(parent, path)
		{
			base.ParentIsDisposable = false;
			this.m_IsApplication = false;
			string name = parent.Name;
			this.m_Site = parent.CurrentSite;
			this.m_Application = this.m_Site.Applications[name];
			this.m_RootVirtualDirectory = this.m_Application.VirtualDirectories[0];
			this.m_VirtualDirectory = this.m_Application.VirtualDirectories["/" + path];
			this.m_Configuration = base.CurrentServerManager.GetWebConfiguration(this.m_Site.Name);
		}

		// Token: 0x06006059 RID: 24665 RVA: 0x002DAEF4 File Offset: 0x002D90F4
		public override void Provision()
		{
			base.Provision();
			if (!this.m_IsApplication)
			{
				string path = this.m_Application.Path;
				this.m_Application = this.m_Site.Applications[path];
				this.m_RootVirtualDirectory = this.m_Application.VirtualDirectories[0];
				string path2 = this.m_VirtualDirectory.Path;
				this.m_VirtualDirectory = this.m_Application.VirtualDirectories[path2];
				this.m_Configuration = base.CurrentServerManager.GetWebConfiguration(this.m_Site.Name);
				return;
			}
			string path3 = this.m_Application.Path;
			this.m_Application = this.m_Site.Applications[path3];
			this.m_RootVirtualDirectory = this.m_Application.VirtualDirectories[0];
			if ("/".Equals(path3))
			{
				this.m_Configuration = base.CurrentServerManager.GetApplicationHostConfiguration();
				return;
			}
			this.m_Configuration = base.CurrentServerManager.GetWebConfiguration(this.m_Site.Name);
		}

		// Token: 0x0600605A RID: 24666 RVA: 0x002DB000 File Offset: 0x002D9200
		public void Unprovision()
		{
			if (this.m_IsApplication && this.m_Application != null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the Application, {0}", new object[] { this.m_Application.Path });
				try
				{
					this.m_Site.Applications.Remove(this.m_Application);
					base.CurrentServerManager.CommitChanges();
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned the Application {0}", new object[] { this.m_Application.Path });
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to unprovision the Application {0}: {1}", new object[]
					{
						this.m_Application.Path,
						ex.ToString()
					});
					return;
				}
			}
			if (!this.m_IsApplication && this.m_VirtualDirectory != null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the VirtualDirectory, {0}", new object[] { this.m_VirtualDirectory.Path });
				try
				{
					this.m_Application.VirtualDirectories.Remove(this.m_VirtualDirectory);
					base.CurrentServerManager.CommitChanges();
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned the VirtualDirectory {0}", new object[] { this.m_VirtualDirectory.Path });
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to unprovision the VirtualDirectory {0}: {1}", new object[]
					{
						this.m_VirtualDirectory.Path,
						ex2.ToString()
					});
				}
			}
		}

		// Token: 0x040039A3 RID: 14755
		internal const string AuthenticationProviders_Kerberos = "Negotiate";

		// Token: 0x040039A4 RID: 14756
		internal const string AuthenticationProviders_Integrated = "NTLM";

		// Token: 0x040039A5 RID: 14757
		private Site m_Site;

		// Token: 0x040039A6 RID: 14758
		private Application m_Application;

		// Token: 0x040039A7 RID: 14759
		private VirtualDirectory m_VirtualDirectory;

		// Token: 0x040039A8 RID: 14760
		private VirtualDirectory m_RootVirtualDirectory;

		// Token: 0x040039A9 RID: 14761
		private Configuration m_Configuration;

		// Token: 0x040039AA RID: 14762
		private bool m_IsApplication;

		// Token: 0x0200090E RID: 2318
		[Flags]
		public enum AuthorizationFlags
		{
			// Token: 0x040039AC RID: 14764
			Anonymous = 1,
			// Token: 0x040039AD RID: 14765
			Basic = 2,
			// Token: 0x040039AE RID: 14766
			NTLM = 4,
			// Token: 0x040039AF RID: 14767
			MD5 = 16,
			// Token: 0x040039B0 RID: 14768
			Passport = 64
		}
	}
}
