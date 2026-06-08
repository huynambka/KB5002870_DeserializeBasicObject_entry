using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPIisVirtualDirectory : SPMetabaseObject
{
	[Flags]
	public enum AuthorizationFlags
	{
		Anonymous = 1,
		Basic = 2,
		NTLM = 4,
		MD5 = 0x10,
		Passport = 0x40
	}

	internal const string AuthenticationProviders_Kerberos = "Negotiate";

	internal const string AuthenticationProviders_Integrated = "NTLM";

	private Site m_Site;

	private Application m_Application;

	private VirtualDirectory m_VirtualDirectory;

	private VirtualDirectory m_RootVirtualDirectory;

	private Configuration m_Configuration;

	private bool m_IsApplication;

	public override bool Exists
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			ServerManager val = new ServerManager();
			try
			{
				Site val2 = val.Sites[m_Site.Name];
				return m_Application != null && val2.Applications[m_Application.Path] != null;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public override string Name => m_Application.Path;

	internal string LocationTag
	{
		get
		{
			string path = m_Application.Path;
			if (m_IsApplication)
			{
				if ("/".Equals(path))
				{
					return m_Site.Name;
				}
				return path.Substring(1);
			}
			return path.Substring(1) + m_VirtualDirectory.Path;
		}
	}

	internal Site CurrentSite => m_Site;

	public bool IsApplication
	{
		get
		{
			return m_IsApplication;
		}
		set
		{
			m_IsApplication = value;
		}
	}

	internal string AuthenticationProviders
	{
		get
		{
			string text = "";
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/security/authentication/windowsAuthentication", LocationTag);
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection("providers");
			foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
			{
				text = string.Concat(text, item.GetAttributeValue("value"), ",");
			}
			return text.TrimEnd(',');
		}
		set
		{
			string[] array = value.Split(',');
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/security/authentication/windowsAuthentication", LocationTag);
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection("providers");
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
			string[] array2 = array;
			foreach (string text in array2)
			{
				ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement();
				val.SetAttributeValue("value", (object)text);
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
			}
		}
	}

	internal bool UsesKerberos
	{
		get
		{
			string authenticationProviders = AuthenticationProviders;
			if (string.IsNullOrEmpty(authenticationProviders))
			{
				return true;
			}
			return authenticationProviders.IndexOf("Negotiate", StringComparison.InvariantCultureIgnoreCase) >= 0;
		}
	}

	public AccessFlags AccessFlags
	{
		get
		{
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/handlers", LocationTag);
			return (AccessFlags)((ConfigurationElement)section).GetAttribute("AccessPolicy").Value;
		}
		set
		{
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/handlers", LocationTag);
			((ConfigurationElement)section).GetAttribute("AccessPolicy").Value = value;
		}
	}

	public new DirectoryInfo Path
	{
		get
		{
			string physicalPath = m_RootVirtualDirectory.PhysicalPath;
			if (string.IsNullOrEmpty(physicalPath))
			{
				return null;
			}
			return new DirectoryInfo(physicalPath);
		}
		set
		{
			m_RootVirtualDirectory.PhysicalPath = value.ToString();
		}
	}

	public string ApplicationPoolId
	{
		get
		{
			return m_Application.ApplicationPoolName;
		}
		set
		{
			if (!IsApplication)
			{
				throw new InvalidOperationException(SPResource.GetString("MakeDirIisApp"));
			}
			m_Application.ApplicationPoolName = value;
		}
	}

	public TimeSpan Expires
	{
		get
		{
			TimeSpan result = default(TimeSpan);
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/staticContent", LocationTag);
			ConfigurationElement childElement = ((ConfigurationElement)section).GetChildElement("clientCache");
			if (childElement["cacheControlMode"].Equals(3))
			{
				try
				{
					result = DateTime.Parse((string)childElement["httpExpires"]).Subtract(DateTime.Now);
					return result;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to parse httpExpires {0}: {1}", (string)childElement["httpExpires"], ex.ToString());
				}
			}
			return result;
		}
		set
		{
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/staticContent", LocationTag);
			ConfigurationElement childElement = ((ConfigurationElement)section).GetChildElement("clientCache");
			if (childElement["cacheControlMode"].Equals(3))
			{
				childElement["httpExpires"] = DateTime.Now.Add(value).ToString("r");
			}
		}
	}

	public string[] CustomHeaders
	{
		get
		{
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/httpProtocol", LocationTag);
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection("customHeaders");
			List<string> list = new List<string>();
			foreach (ConfigurationElement item2 in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
			{
				string item = (string)item2.GetAttributeValue("name") + ": " + (string)item2.GetAttributeValue("value");
				list.Add(item);
			}
			return list.ToArray();
		}
		set
		{
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/httpProtocol", LocationTag);
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection("customHeaders");
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
			foreach (string text in value)
			{
				ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement();
				val.SetAttributeValue("name", (object)text.Split(":".ToCharArray(), 2)[0]);
				val.SetAttributeValue("value", (object)text.Split(":".ToCharArray(), 2)[1].TrimStart());
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
			}
		}
	}

	public string[] ScriptMaps
	{
		get
		{
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/fastCgi", LocationTag);
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
			List<string> list = new List<string>();
			foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
			{
				list.Add((string)item.GetAttributeValue("value"));
			}
			return list.ToArray();
		}
		set
		{
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/fastCgi", LocationTag);
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
			foreach (string text in value)
			{
				ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement();
				val.SetAttributeValue("value", (object)text);
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
			}
		}
	}

	public AuthorizationFlags AuthorizationProtocols
	{
		get
		{
			AuthorizationFlags authorizationFlags = (AuthorizationFlags)0;
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/security/authentication/anonymousAuthentication", LocationTag);
			if ((bool)((ConfigurationElement)section).GetAttributeValue("enabled"))
			{
				authorizationFlags |= AuthorizationFlags.Anonymous;
			}
			ConfigurationSection section2 = m_Configuration.GetSection("system.webServer/security/authentication/basicAuthentication", LocationTag);
			if ((bool)((ConfigurationElement)section2).GetAttributeValue("enabled"))
			{
				authorizationFlags |= AuthorizationFlags.Basic;
			}
			ConfigurationSection section3 = m_Configuration.GetSection("system.webServer/security/authentication/windowsAuthentication", LocationTag);
			if ((bool)((ConfigurationElement)section3).GetAttributeValue("enabled"))
			{
				authorizationFlags |= AuthorizationFlags.NTLM;
			}
			ConfigurationSection section4 = m_Configuration.GetSection("system.webServer/security/authentication/digestAuthentication", LocationTag);
			if ((bool)((ConfigurationElement)section4).GetAttributeValue("enabled"))
			{
				authorizationFlags |= AuthorizationFlags.MD5;
			}
			return authorizationFlags;
		}
		set
		{
			ConfigurationSection section = m_Configuration.GetSection("system.webServer/security/authentication/anonymousAuthentication", LocationTag);
			((ConfigurationElement)section).SetAttributeValue("enabled", (object)((value & AuthorizationFlags.Anonymous) != 0));
			ConfigurationSection section2 = m_Configuration.GetSection("system.webServer/security/authentication/basicAuthentication", LocationTag);
			((ConfigurationElement)section2).SetAttributeValue("enabled", (object)((value & AuthorizationFlags.Basic) != 0));
			ConfigurationSection section3 = m_Configuration.GetSection("system.webServer/security/authentication/windowsAuthentication", LocationTag);
			((ConfigurationElement)section3).SetAttributeValue("enabled", (object)((value & AuthorizationFlags.NTLM) != 0));
			ConfigurationSection section4 = m_Configuration.GetSection("system.webServer/security/authentication/digestAuthentication", LocationTag);
			((ConfigurationElement)section4).SetAttributeValue("enabled", (object)((value & AuthorizationFlags.MD5) != 0));
		}
	}

	protected override string SchemaClassName => SPConstants.IisVirtualDirectorySchemaClassName;

	public SPIisVirtualDirectory(SPIisWebSite parent, string path)
		: base(parent, path)
	{
		base.ParentIsDisposable = false;
		m_IsApplication = true;
		string name = parent.Name;
		m_Site = base.CurrentServerManager.Sites[name];
		m_Application = m_Site.Applications[path];
		m_RootVirtualDirectory = ((ConfigurationElementCollectionBase<VirtualDirectory>)(object)m_Application.VirtualDirectories)[0];
		if ("/".Equals(path))
		{
			m_Configuration = base.CurrentServerManager.GetApplicationHostConfiguration();
		}
		else
		{
			m_Configuration = base.CurrentServerManager.GetWebConfiguration(m_Site.Name);
		}
	}

	public SPIisVirtualDirectory(SPIisVirtualDirectory parent, string path)
		: base(parent, path)
	{
		base.ParentIsDisposable = false;
		m_IsApplication = false;
		string name = parent.Name;
		m_Site = parent.CurrentSite;
		m_Application = m_Site.Applications[name];
		m_RootVirtualDirectory = ((ConfigurationElementCollectionBase<VirtualDirectory>)(object)m_Application.VirtualDirectories)[0];
		m_VirtualDirectory = m_Application.VirtualDirectories["/" + path];
		m_Configuration = base.CurrentServerManager.GetWebConfiguration(m_Site.Name);
	}

	public override void Provision()
	{
		base.Provision();
		if (m_IsApplication)
		{
			string path = m_Application.Path;
			m_Application = m_Site.Applications[path];
			m_RootVirtualDirectory = ((ConfigurationElementCollectionBase<VirtualDirectory>)(object)m_Application.VirtualDirectories)[0];
			if ("/".Equals(path))
			{
				m_Configuration = base.CurrentServerManager.GetApplicationHostConfiguration();
			}
			else
			{
				m_Configuration = base.CurrentServerManager.GetWebConfiguration(m_Site.Name);
			}
		}
		else
		{
			string path2 = m_Application.Path;
			m_Application = m_Site.Applications[path2];
			m_RootVirtualDirectory = ((ConfigurationElementCollectionBase<VirtualDirectory>)(object)m_Application.VirtualDirectories)[0];
			string path3 = m_VirtualDirectory.Path;
			m_VirtualDirectory = m_Application.VirtualDirectories[path3];
			m_Configuration = base.CurrentServerManager.GetWebConfiguration(m_Site.Name);
		}
	}

	public void Unprovision()
	{
		if (m_IsApplication && m_Application != null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the Application, {0}", m_Application.Path);
			try
			{
				((ConfigurationElementCollectionBase<Application>)(object)m_Site.Applications).Remove(m_Application);
				base.CurrentServerManager.CommitChanges();
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned the Application {0}", m_Application.Path);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to unprovision the Application {0}: {1}", m_Application.Path, ex.ToString());
				return;
			}
		}
		if (!m_IsApplication && m_VirtualDirectory != null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the VirtualDirectory, {0}", m_VirtualDirectory.Path);
			try
			{
				((ConfigurationElementCollectionBase<VirtualDirectory>)(object)m_Application.VirtualDirectories).Remove(m_VirtualDirectory);
				base.CurrentServerManager.CommitChanges();
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned the VirtualDirectory {0}", m_VirtualDirectory.Path);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to unprovision the VirtualDirectory {0}: {1}", m_VirtualDirectory.Path, ex2.ToString());
			}
		}
	}
}
