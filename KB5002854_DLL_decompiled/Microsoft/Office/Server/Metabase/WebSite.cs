using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Metabase;

internal sealed class WebSite : MetabaseObject
{
	public const string RootApplicationPath = "/";

	private Site m_Site;

	public long SiteID => m_Site.Id;

	public VirtualDirectory RootApplication => Applications["/"];

	public VirtualDirectoryCollection<VirtualDirectory> Applications => new VirtualDirectoryCollection<VirtualDirectory>(m_Site.Applications);

	public string Name
	{
		get
		{
			return m_Site.Name;
		}
		set
		{
			m_Site.Name = value;
		}
	}

	public IList ServerBindings
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)m_Site.Bindings)
			{
				if ("http".Equals(item.Protocol))
				{
					arrayList.Add(item.BindingInformation);
				}
			}
			return arrayList;
		}
		set
		{
			BindingCollection bindings = m_Site.Bindings;
			List<Binding> list = new List<Binding>((IEnumerable<Binding>)bindings);
			foreach (Binding item in list)
			{
				if ("http".Equals(item.Protocol))
				{
					bindings.Remove(item);
				}
			}
			foreach (string item2 in value)
			{
				bindings.Add(item2, "http");
			}
		}
	}

	public IList SecureBindings
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)m_Site.Bindings)
			{
				if ("https".Equals(item.Protocol))
				{
					arrayList.Add(item.BindingInformation);
				}
			}
			return arrayList;
		}
		set
		{
			BindingCollection bindings = m_Site.Bindings;
			List<Binding> list = new List<Binding>((IEnumerable<Binding>)bindings);
			foreach (Binding item in list)
			{
				if ("https".Equals(item.Protocol))
				{
					bindings.Remove(item);
				}
			}
			foreach (string item2 in value)
			{
				bindings.Add(item2, "https");
			}
		}
	}

	public IList AuthenticationProviders
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", m_Site.Name);
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection("providers");
			foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
			{
				arrayList.Add(item.GetAttributeValue("value"));
			}
			return arrayList;
		}
		set
		{
			Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", m_Site.Name);
			section.OverrideMode = (OverrideMode)2;
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection("providers");
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
			foreach (string item in value)
			{
				ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement();
				val.SetAttributeValue("value", (object)item);
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
			}
		}
	}

	public AuthenticationMethods AuthenticationMethods
	{
		get
		{
			AuthenticationMethods authenticationMethods = AuthenticationMethods.Undefined;
			Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", m_Site.Name);
			if ((bool)((ConfigurationElement)section).GetAttributeValue("enabled"))
			{
				authenticationMethods |= AuthenticationMethods.Anonymous;
			}
			ConfigurationSection section2 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/basicAuthentication", m_Site.Name);
			if ((bool)((ConfigurationElement)section2).GetAttributeValue("enabled"))
			{
				authenticationMethods |= AuthenticationMethods.Basic;
			}
			ConfigurationSection section3 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", m_Site.Name);
			if ((bool)((ConfigurationElement)section3).GetAttributeValue("enabled"))
			{
				authenticationMethods |= AuthenticationMethods.NTLM;
			}
			ConfigurationSection section4 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/digestAuthentication", m_Site.Name);
			if ((bool)((ConfigurationElement)section4).GetAttributeValue("enabled"))
			{
				authenticationMethods |= AuthenticationMethods.MD5;
			}
			return authenticationMethods;
		}
		set
		{
			Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", m_Site.Name);
			section.OverrideMode = (OverrideMode)2;
			((ConfigurationElement)section).SetAttributeValue("enabled", (object)((value & AuthenticationMethods.Anonymous) != 0));
			ConfigurationSection section2 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/basicAuthentication", m_Site.Name);
			section2.OverrideMode = (OverrideMode)2;
			((ConfigurationElement)section2).SetAttributeValue("enabled", (object)((value & AuthenticationMethods.Basic) != 0));
			ConfigurationSection section3 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", m_Site.Name);
			section3.OverrideMode = (OverrideMode)2;
			((ConfigurationElement)section3).SetAttributeValue("enabled", (object)((value & AuthenticationMethods.NTLM) != 0));
			ConfigurationSection section4 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/digestAuthentication", m_Site.Name);
			section4.OverrideMode = (OverrideMode)2;
			((ConfigurationElement)section4).SetAttributeValue("enabled", (object)((value & AuthenticationMethods.MD5) != 0));
		}
	}

	public AccessFlags AccessFlags
	{
		get
		{
			Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/handlers", m_Site.Name);
			return (AccessFlags)((ConfigurationElement)section).GetAttribute("AccessPolicy").Value;
		}
		set
		{
			Configuration applicationHostConfiguration = base.InternalServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/handlers", m_Site.Name);
			((ConfigurationElement)section).GetAttribute("AccessPolicy").Value = value;
		}
	}

	public bool AutoStart
	{
		get
		{
			return m_Site.ServerAutoStart;
		}
		set
		{
			m_Site.ServerAutoStart = value;
		}
	}

	public byte[] SslCertificateHash
	{
		get
		{
			byte[] result = null;
			foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)m_Site.Bindings)
			{
				if ("https".Equals(item.Protocol))
				{
					result = item.CertificateHash;
					break;
				}
			}
			return result;
		}
		set
		{
			foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)m_Site.Bindings)
			{
				if ("https".Equals(item.Protocol))
				{
					item.CertificateHash = value;
					break;
				}
			}
		}
	}

	public string SslStoreName
	{
		get
		{
			string result = null;
			foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)m_Site.Bindings)
			{
				if ("https".Equals(item.Protocol))
				{
					result = item.CertificateStoreName;
					break;
				}
			}
			return result;
		}
		set
		{
			foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)m_Site.Bindings)
			{
				if ("https".Equals(item.Protocol))
				{
					item.CertificateStoreName = value;
					break;
				}
			}
		}
	}

	public X509Store SslStore
	{
		get
		{
			string sslStoreName = SslStoreName;
			if (sslStoreName == null || sslStoreName.Length == 0)
			{
				return null;
			}
			return new X509Store(sslStoreName, StoreLocation.LocalMachine);
		}
	}

	public X509Certificate2 SslCertificate
	{
		get
		{
			byte[] sslCertificateHash = SslCertificateHash;
			if (sslCertificateHash == null || sslCertificateHash.Length == 0)
			{
				return null;
			}
			X509Store sslStore = SslStore;
			if (sslStore == null)
			{
				return null;
			}
			X509Certificate2 result = null;
			sslStore.Open(OpenFlags.ReadWrite);
			try
			{
				X509Certificate2Enumerator enumerator = sslStore.Certificates.GetEnumerator();
				while (enumerator.MoveNext())
				{
					X509Certificate2 current = enumerator.Current;
					if (ArrayEquals(current.GetCertHash(), sslCertificateHash))
					{
						result = current;
						break;
					}
				}
			}
			finally
			{
				sslStore.Close();
			}
			return result;
		}
	}

	public WebSite(Site site)
	{
		m_Site = site;
	}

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
		for (int i = 0; i < array1.Length; i = checked(i + 1))
		{
			if (array1[i] != array2[i])
			{
				return false;
			}
		}
		return true;
	}
}
