using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C33 RID: 11315
	internal sealed class WebSite : MetabaseObject
	{
		// Token: 0x0601B459 RID: 111705 RVA: 0x0095F13F File Offset: 0x0095D33F
		public WebSite(Site site)
		{
			this.m_Site = site;
		}

		// Token: 0x17008A7A RID: 35450
		// (get) Token: 0x0601B45A RID: 111706 RVA: 0x0095F14E File Offset: 0x0095D34E
		public long SiteID
		{
			get
			{
				return this.m_Site.Id;
			}
		}

		// Token: 0x17008A7B RID: 35451
		// (get) Token: 0x0601B45B RID: 111707 RVA: 0x0095F15B File Offset: 0x0095D35B
		public VirtualDirectory RootApplication
		{
			get
			{
				return this.Applications["/"];
			}
		}

		// Token: 0x17008A7C RID: 35452
		// (get) Token: 0x0601B45C RID: 111708 RVA: 0x0095F16D File Offset: 0x0095D36D
		public VirtualDirectoryCollection<VirtualDirectory> Applications
		{
			get
			{
				return new VirtualDirectoryCollection<VirtualDirectory>(this.m_Site.Applications);
			}
		}

		// Token: 0x17008A7D RID: 35453
		// (get) Token: 0x0601B45D RID: 111709 RVA: 0x0095F17F File Offset: 0x0095D37F
		// (set) Token: 0x0601B45E RID: 111710 RVA: 0x0095F18C File Offset: 0x0095D38C
		public string Name
		{
			get
			{
				return this.m_Site.Name;
			}
			set
			{
				this.m_Site.Name = value;
			}
		}

		// Token: 0x17008A7E RID: 35454
		// (get) Token: 0x0601B45F RID: 111711 RVA: 0x0095F19C File Offset: 0x0095D39C
		// (set) Token: 0x0601B460 RID: 111712 RVA: 0x0095F210 File Offset: 0x0095D410
		public IList ServerBindings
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
				return arrayList;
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
				foreach (object obj in value)
				{
					string text = (string)obj;
					bindings.Add(text, "http");
				}
			}
		}

		// Token: 0x17008A7F RID: 35455
		// (get) Token: 0x0601B461 RID: 111713 RVA: 0x0095F2D4 File Offset: 0x0095D4D4
		// (set) Token: 0x0601B462 RID: 111714 RVA: 0x0095F348 File Offset: 0x0095D548
		public IList SecureBindings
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
				return arrayList;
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
				foreach (object obj in value)
				{
					string text = (string)obj;
					bindings.Add(text, "https");
				}
			}
		}

		// Token: 0x17008A80 RID: 35456
		// (get) Token: 0x0601B463 RID: 111715 RVA: 0x0095F40C File Offset: 0x0095D60C
		// (set) Token: 0x0601B464 RID: 111716 RVA: 0x0095F49C File Offset: 0x0095D69C
		public IList AuthenticationProviders
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", this.m_Site.Name);
				ConfigurationElementCollection collection = section.GetCollection("providers");
				foreach (ConfigurationElement configurationElement in collection)
				{
					arrayList.Add(configurationElement.GetAttributeValue("value"));
				}
				return arrayList;
			}
			set
			{
				Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", this.m_Site.Name);
				section.OverrideMode = OverrideMode.Allow;
				ConfigurationElementCollection collection = section.GetCollection("providers");
				collection.Clear();
				foreach (object obj in value)
				{
					string text = (string)obj;
					ConfigurationElement configurationElement = collection.CreateElement();
					configurationElement.SetAttributeValue("value", text);
					collection.Add(configurationElement);
				}
			}
		}

		// Token: 0x17008A81 RID: 35457
		// (get) Token: 0x0601B465 RID: 111717 RVA: 0x0095F54C File Offset: 0x0095D74C
		// (set) Token: 0x0601B466 RID: 111718 RVA: 0x0095F624 File Offset: 0x0095D824
		public AuthenticationMethods AuthenticationMethods
		{
			get
			{
				AuthenticationMethods authenticationMethods = AuthenticationMethods.Undefined;
				Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", this.m_Site.Name);
				if ((bool)section.GetAttributeValue("enabled"))
				{
					authenticationMethods |= AuthenticationMethods.Anonymous;
				}
				ConfigurationSection section2 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/basicAuthentication", this.m_Site.Name);
				if ((bool)section2.GetAttributeValue("enabled"))
				{
					authenticationMethods |= AuthenticationMethods.Basic;
				}
				ConfigurationSection section3 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", this.m_Site.Name);
				if ((bool)section3.GetAttributeValue("enabled"))
				{
					authenticationMethods |= AuthenticationMethods.NTLM;
				}
				ConfigurationSection section4 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/digestAuthentication", this.m_Site.Name);
				if ((bool)section4.GetAttributeValue("enabled"))
				{
					authenticationMethods |= AuthenticationMethods.MD5;
				}
				return authenticationMethods;
			}
			set
			{
				Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", this.m_Site.Name);
				section.OverrideMode = OverrideMode.Allow;
				section.SetAttributeValue("enabled", (value & AuthenticationMethods.Anonymous) != AuthenticationMethods.Undefined);
				ConfigurationSection section2 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/basicAuthentication", this.m_Site.Name);
				section2.OverrideMode = OverrideMode.Allow;
				section2.SetAttributeValue("enabled", (value & AuthenticationMethods.Basic) != AuthenticationMethods.Undefined);
				ConfigurationSection section3 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", this.m_Site.Name);
				section3.OverrideMode = OverrideMode.Allow;
				section3.SetAttributeValue("enabled", (value & AuthenticationMethods.NTLM) != AuthenticationMethods.Undefined);
				ConfigurationSection section4 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/digestAuthentication", this.m_Site.Name);
				section4.OverrideMode = OverrideMode.Allow;
				section4.SetAttributeValue("enabled", (value & AuthenticationMethods.MD5) != AuthenticationMethods.Undefined);
			}
		}

		// Token: 0x17008A82 RID: 35458
		// (get) Token: 0x0601B467 RID: 111719 RVA: 0x0095F720 File Offset: 0x0095D920
		// (set) Token: 0x0601B468 RID: 111720 RVA: 0x0095F768 File Offset: 0x0095D968
		public AccessFlags AccessFlags
		{
			get
			{
				Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/handlers", this.m_Site.Name);
				return (AccessFlags)section.GetAttribute("AccessPolicy").Value;
			}
			set
			{
				Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/handlers", this.m_Site.Name);
				section.GetAttribute("AccessPolicy").Value = value;
			}
		}

		// Token: 0x17008A83 RID: 35459
		// (get) Token: 0x0601B469 RID: 111721 RVA: 0x0095F7AE File Offset: 0x0095D9AE
		// (set) Token: 0x0601B46A RID: 111722 RVA: 0x0095F7BB File Offset: 0x0095D9BB
		public bool AutoStart
		{
			get
			{
				return this.m_Site.ServerAutoStart;
			}
			set
			{
				this.m_Site.ServerAutoStart = value;
			}
		}

		// Token: 0x17008A84 RID: 35460
		// (get) Token: 0x0601B46B RID: 111723 RVA: 0x0095F7CC File Offset: 0x0095D9CC
		// (set) Token: 0x0601B46C RID: 111724 RVA: 0x0095F838 File Offset: 0x0095DA38
		public byte[] SslCertificateHash
		{
			get
			{
				byte[] array = null;
				foreach (Binding binding in this.m_Site.Bindings)
				{
					if ("https".Equals(binding.Protocol))
					{
						array = binding.CertificateHash;
						break;
					}
				}
				return array;
			}
			set
			{
				foreach (Binding binding in this.m_Site.Bindings)
				{
					if ("https".Equals(binding.Protocol))
					{
						binding.CertificateHash = value;
						break;
					}
				}
			}
		}

		// Token: 0x17008A85 RID: 35461
		// (get) Token: 0x0601B46D RID: 111725 RVA: 0x0095F8A0 File Offset: 0x0095DAA0
		// (set) Token: 0x0601B46E RID: 111726 RVA: 0x0095F90C File Offset: 0x0095DB0C
		public string SslStoreName
		{
			get
			{
				string text = null;
				foreach (Binding binding in this.m_Site.Bindings)
				{
					if ("https".Equals(binding.Protocol))
					{
						text = binding.CertificateStoreName;
						break;
					}
				}
				return text;
			}
			set
			{
				foreach (Binding binding in this.m_Site.Bindings)
				{
					if ("https".Equals(binding.Protocol))
					{
						binding.CertificateStoreName = value;
						break;
					}
				}
			}
		}

		// Token: 0x17008A86 RID: 35462
		// (get) Token: 0x0601B46F RID: 111727 RVA: 0x0095F974 File Offset: 0x0095DB74
		public X509Store SslStore
		{
			get
			{
				string sslStoreName = this.SslStoreName;
				if (sslStoreName == null || sslStoreName.Length == 0)
				{
					return null;
				}
				return new X509Store(sslStoreName, StoreLocation.LocalMachine);
			}
		}

		// Token: 0x17008A87 RID: 35463
		// (get) Token: 0x0601B470 RID: 111728 RVA: 0x0095F99C File Offset: 0x0095DB9C
		public X509Certificate2 SslCertificate
		{
			get
			{
				byte[] sslCertificateHash = this.SslCertificateHash;
				if (sslCertificateHash == null || sslCertificateHash.Length == 0)
				{
					return null;
				}
				X509Store sslStore = this.SslStore;
				if (sslStore == null)
				{
					return null;
				}
				X509Certificate2 x509Certificate = null;
				sslStore.Open(OpenFlags.ReadWrite);
				try
				{
					foreach (X509Certificate2 x509Certificate2 in sslStore.Certificates)
					{
						if (WebSite.ArrayEquals(x509Certificate2.GetCertHash(), sslCertificateHash))
						{
							x509Certificate = x509Certificate2;
							break;
						}
					}
				}
				finally
				{
					sslStore.Close();
				}
				return x509Certificate;
			}
		}

		// Token: 0x0601B471 RID: 111729 RVA: 0x0095FA1C File Offset: 0x0095DC1C
		private static bool ArrayEquals(byte[] array1, byte[] array2)
		{
			if (array1 == null && array2 == null)
			{
				return true;
			}
			if (array1 == null || array2 == null)
			{
				return false;
			}
			if (array1.Length != array2.Length)
			{
				return false;
			}
			for (int i = 0; i < array1.Length; i++)
			{
				if (array1[i] != array2[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04011F4A RID: 73546
		public const string RootApplicationPath = "/";

		// Token: 0x04011F4B RID: 73547
		private Site m_Site;
	}
}
