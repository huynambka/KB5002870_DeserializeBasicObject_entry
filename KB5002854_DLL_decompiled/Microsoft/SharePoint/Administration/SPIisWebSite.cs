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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[Upgradable]
public sealed class SPIisWebSite : SPMetabaseObject
{
	public enum SPIisServerState
	{
		Starting,
		Started,
		Stopping,
		Stopped,
		Unknown
	}

	internal static char[] s_IllegalServerCommentCharacters = new char[15]
	{
		';', '?', ':', '@', '&', '=', '+', '$', ',', '\\',
		'|', '"', '<', '>', '/'
	};

	private string m_Name;

	private static readonly string MB_SiteRoot = "/";

	private static readonly int s_DefaultPort = 80;

	internal static readonly string ASPNETRegistrationTool = "aspnet_regiis.exe";

	private SPUpgradeContext m_UpgradeContext;

	private static int? s_currentInstanceId = null;

	internal static readonly string ASPNET_ISAPI_DLL = "aspnet_isapi.dll";

	private Site m_Site;

	public override bool Exists
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			ServerManager val = new ServerManager();
			try
			{
				return m_Site != null && val.Sites[m_Site.Name] != null;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public override string Name => m_Site.Name;

	internal SPIisVirtualDirectory RootVirtualDirectory => new SPIisVirtualDirectory(this, MB_SiteRoot);

	protected override string SchemaClassName => SPConstants.IisWebSiteSchemaClassName;

	internal string AnonymousUserName
	{
		get
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", m_Site.Name);
			return (string)((ConfigurationElement)section)["userName"];
		}
	}

	public string ServerComment
	{
		get
		{
			if (m_Name == null)
			{
				m_Name = m_Site.Name;
			}
			return m_Name;
		}
		set
		{
			SPUtilityInternal.ValidateString(value, s_IllegalServerCommentCharacters);
			m_Site.Name = value;
		}
	}

	public HttpErrorsExistingResponseOptions HttpErrorsExistingResponse
	{
		get
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/httpErrors", m_Site.Name);
			return (HttpErrorsExistingResponseOptions)((ConfigurationElement)section).GetAttributeValue("existingResponse");
		}
		set
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/httpErrors", m_Site.Name);
			((ConfigurationElement)section).SetAttributeValue("existingResponse", (object)value);
		}
	}

	public int InstanceId => (int)m_Site.Id;

	public string[] ServerBindings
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
			return (string[])arrayList.ToArray(typeof(string));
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
			foreach (string text in value)
			{
				bindings.Add(text, "http");
			}
		}
	}

	internal string[] SecureBindings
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
			return (string[])arrayList.ToArray(typeof(string));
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
			foreach (string text in value)
			{
				bindings.Add(text, "https");
			}
		}
	}

	internal int[] ServerPorts
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)m_Site.Bindings)
			{
				if ("http".Equals(item.Protocol) && item.EndPoint != null)
				{
					arrayList.Add(item.EndPoint.Port);
				}
			}
			return (int[])arrayList.ToArray(typeof(int));
		}
	}

	internal int[] SecurePorts
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			foreach (Binding item in (ConfigurationElementCollectionBase<Binding>)(object)m_Site.Bindings)
			{
				if ("https".Equals(item.Protocol) && item.EndPoint != null)
				{
					arrayList.Add(item.EndPoint.Port);
				}
			}
			return (int[])arrayList.ToArray(typeof(int));
		}
	}

	public SPIisServerState ServerState => (SPIisServerState)m_Site.State;

	public bool StaticCompressionEnabled
	{
		get
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/urlCompression", Name);
			return ((ConfigurationElement)section)["doStaticCompression"].Equals(true);
		}
		set
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/urlCompression", Name);
			((ConfigurationElement)section)["doStaticCompression"] = value;
		}
	}

	public bool DynamicCompressionEnabled
	{
		get
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/urlCompression", Name);
			return ((ConfigurationElement)section)["doDynamicCompression"].Equals(true);
		}
		set
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/urlCompression", Name);
			((ConfigurationElement)section)["doDynamicCompression"] = value;
		}
	}

	public Site CurrentSite => m_Site;

	internal SPUpgradeContext UpgradeContext
	{
		get
		{
			if (m_UpgradeContext == null)
			{
				m_UpgradeContext = new SPUpgradeContext();
			}
			return m_UpgradeContext;
		}
	}

	internal static int CurrentInstanceId
	{
		get
		{
			if (!s_currentInstanceId.HasValue)
			{
				string applicationID = HostingEnvironment.ApplicationID;
				if (applicationID != null && applicationID.StartsWith("/LM/W3SVC/", StringComparison.Ordinal))
				{
					int num = applicationID.IndexOf('/', 10) - 10;
					if (num > 0)
					{
						applicationID = applicationID.Substring(10, num);
						s_currentInstanceId = int.Parse(applicationID, NumberFormatInfo.InvariantInfo);
					}
				}
				if (!s_currentInstanceId.HasValue)
				{
					object obj = SPThreadContext.Items["INSTANCE_ID"];
					if (obj != null)
					{
						s_currentInstanceId = (int)obj;
					}
					else
					{
						ULS.SendTraceTag(1634154292u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The IIS instance id could not be determined.");
						s_currentInstanceId = -1;
					}
				}
			}
			return s_currentInstanceId.Value;
		}
	}

	public SPIisWebSite(int instanceId)
		: base(new SPIisService(), instanceId.ToString(NumberFormatInfo.InvariantInfo))
	{
		if (instanceId == 0)
		{
			throw new ArgumentException(SPResource.GetString("InvalidIisInstanceId", instanceId));
		}
		try
		{
			m_Site = ((IEnumerable<Site>)base.CurrentServerManager.Sites).First((Site s) => s.Id == instanceId);
		}
		catch (Exception ex)
		{
			m_Site = null;
			ULS.SendTraceTag(36832832u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to get Site by Id {0}: {1}", instanceId, ex.ToString());
		}
	}

	public SPIisWebSite(int instanceId, string instanceName, string path)
		: base(new SPIisService(), instanceId.ToString(NumberFormatInfo.InvariantInfo))
	{
		try
		{
			m_Site = base.CurrentServerManager.Sites.Add(instanceName, path, s_DefaultPort);
			m_Site.Id = instanceId;
		}
		catch (Exception ex)
		{
			m_Site = null;
			ULS.SendTraceTag(36832833u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to create Site {0}: {1}", instanceName, ex.ToString());
		}
	}

	public void Unprovision()
	{
		ULS.SendTraceTag(36832834u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the Site, {0}", m_Site.Name);
		try
		{
			base.CurrentServerManager.Sites.Remove(m_Site);
			base.CurrentServerManager.CommitChanges();
			ULS.SendTraceTag(36832835u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned the Site {0}", m_Site.Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36832836u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to unprovision the Site {0}: {1}", m_Site.Name, ex.ToString());
		}
	}

	public override void Update()
	{
		base.Update();
		string name = m_Site.Name;
		m_Site = base.CurrentServerManager.Sites[name];
	}

	internal SPIisVirtualDirectory OpenSubDirectory(string path)
	{
		SPIisVirtualDirectory sPIisVirtualDirectory = new SPIisVirtualDirectory(RootVirtualDirectory, path);
		sPIisVirtualDirectory.ParentIsDisposable = true;
		return sPIisVirtualDirectory;
	}

	public override void Provision()
	{
		StaticCompressionEnabled = true;
		DynamicCompressionEnabled = true;
		base.Provision();
		string name = m_Site.Name;
		m_Site = base.CurrentServerManager.Sites[name];
	}

	internal static bool Restart(int instanceId)
	{
		using SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId);
		return sPIisWebSite.Restart();
	}

	internal bool Restart()
	{
		Stop();
		return Start();
	}

	internal bool Stop()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(36832837u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Stopping Site {0}.", m_Site.Name);
		bool result = false;
		try
		{
			m_Site.Stop();
			m_Site.ServerAutoStart = false;
			Update();
			Site val = new ServerManager().Sites[m_Site.Name];
			if ((int)val.State == 3)
			{
				result = true;
				ULS.SendTraceTag(36832838u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully stopped Site {0}.", m_Site.Name);
			}
			else
			{
				ULS.SendTraceTag(36832839u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempt to stop Site {0}, but current state is {1}.", m_Site.Name, ((object)m_Site.State).ToString());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36832840u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to stop Site {0}: {1}", m_Site.Name, ex.ToString());
		}
		ULS.SendTraceTag(36832841u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisWebSite.Stop()");
		return result;
	}

	internal bool Start()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(36832842u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Starting Site {0}.", m_Site.Name);
		bool result = false;
		try
		{
			m_Site.Start();
			m_Site.ServerAutoStart = true;
			Update();
			Site val = new ServerManager().Sites[m_Site.Name];
			if ((int)val.State == 1)
			{
				result = true;
				ULS.SendTraceTag(36832843u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully started Site {0}.", m_Site.Name);
			}
			else
			{
				ULS.SendTraceTag(36832844u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempt to start Site {0}, but current state is {1}.", m_Site.Name, ((object)m_Site.State).ToString());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36832845u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to start Site {0}: {1}", m_Site.Name, ex.ToString());
		}
		ULS.SendTraceTag(36832846u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisWebSite.Start()");
		return result;
	}

	internal static bool Lookup(Uri uri, out int instanceId)
	{
		return Lookup(uri, requireHighMatchLevel: false, out instanceId);
	}

	internal static bool Lookup(Uri uri, bool requireHighMatchLevel, out int instanceId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		instanceId = -1;
		MatchLevel matchLevel = MatchLevel.None;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = SPUtilityInternal.StsCompareStrings(uri.Scheme, Uri.UriSchemeHttps);
		ServerManager val = new ServerManager();
		try
		{
			SiteCollection sites = val.Sites;
			foreach (Site item in (ConfigurationElementCollectionBase<Site>)(object)sites)
			{
				Binding val2 = null;
				foreach (Binding item2 in (ConfigurationElementCollectionBase<Binding>)(object)item.Bindings)
				{
					if ((flag3 && "https".Equals(item2.Protocol)) || (!flag3 && "http".Equals(item2.Protocol)))
					{
						val2 = item2;
						break;
					}
				}
				if (val2 == null)
				{
					continue;
				}
				string[] array = val2.BindingInformation.Split(':');
				if (int.Parse(array[1], NumberFormatInfo.InvariantInfo) != uri.Port)
				{
					continue;
				}
				MatchLevel matchLevel2 = MatchLevel.Port;
				int num = (int)item.Id;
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
					using (SPIisWebSite sPIisWebSite = new SPIisWebSite(num))
					{
						flag = sPIisWebSite.ServerState != SPIisServerState.Started;
					}
					matchLevel = matchLevel2;
					instanceId = num;
					flag2 = true;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (flag2 && matchLevel == MatchLevel.Port && requireHighMatchLevel)
		{
			flag2 = false;
		}
		return flag2;
	}

	internal static bool LookupByServerComment(string serverComment, out int instanceId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		instanceId = -1;
		ServerManager val = new ServerManager();
		try
		{
			SiteCollection sites = val.Sites;
			foreach (Site item in (ConfigurationElementCollectionBase<Site>)(object)sites)
			{
				if (instanceId == -1)
				{
					string name = item.Name;
					if (SPUtilityInternal.StsCompareStrings(name, serverComment))
					{
						instanceId = (int)item.Id;
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return instanceId != -1;
	}

	internal static int GetUnusedInstanceId(int preferredInstanceId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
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
				((IEnumerable<Site>)new ServerManager().Sites).First((Site s) => s.Id == instanceId);
				instanceId = random.Next(1, int.MaxValue);
			}
			catch (InvalidOperationException)
			{
				return instanceId;
			}
		}
		throw new InvalidOperationException(SPResource.GetString("CannotFindUnusedInstanceId"));
	}

	internal static Version GetRegisteredRuntime(object[] scriptMaps)
	{
		Version result = null;
		try
		{
			for (int i = 0; i < scriptMaps.Length; i++)
			{
				string text = (string)scriptMaps[i];
				string[] array = text.Split(',');
				if (array.Length < 2)
				{
					continue;
				}
				string text2 = array[0].Trim().ToLower(CultureInfo.InvariantCulture);
				if (text2.EndsWith(".aspx"))
				{
					string text3 = array[1].Trim();
					if (text3.ToLower(CultureInfo.InvariantCulture).EndsWith(ASPNET_ISAPI_DLL))
					{
						FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text3);
						string productVersion = versionInfo.ProductVersion;
						result = new Version(productVersion);
					}
					break;
				}
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	internal Collection<Uri> GetUrisFromBindings()
	{
		Collection<Uri> collection = new Collection<Uri>();
		string[] serverBindings = ServerBindings;
		foreach (string binding in serverBindings)
		{
			collection.Add(GetUriFromBinding(binding, secure: false));
		}
		string[] secureBindings = SecureBindings;
		foreach (string binding2 in secureBindings)
		{
			collection.Add(GetUriFromBinding(binding2, secure: true));
		}
		return collection;
	}

	internal Uri GetUriFromBinding(string binding, bool secure)
	{
		if (!SPServerBinding.TryParseBinding(binding, out var ipAddress, out var port, out var hostHeader))
		{
			ULS.SendTraceTag(24499138u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", binding);
			throw new FormatException(SPResource.GetString("ParseIISBindingStringFailed"));
		}
		string text = ((!string.IsNullOrEmpty(hostHeader)) ? hostHeader : (string.IsNullOrEmpty(ipAddress) ? Environment.MachineName : ipAddress));
		if (Uri.CheckHostName(text) == UriHostNameType.Unknown)
		{
			text = Environment.MachineName;
		}
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}", new object[3]
		{
			secure ? Uri.UriSchemeHttps : Uri.UriSchemeHttp,
			text,
			port
		}));
	}

	internal DirectoryInfo GetRootVirtualDirectoryPhysicalPath()
	{
		Application val = m_Site.Applications[MB_SiteRoot];
		if (val == null)
		{
			return null;
		}
		VirtualDirectory val2 = ((ConfigurationElementCollectionBase<VirtualDirectory>)(object)val.VirtualDirectories)[0];
		if (val2 == null)
		{
			return null;
		}
		string physicalPath = val2.PhysicalPath;
		if (string.IsNullOrWhiteSpace(physicalPath))
		{
			return null;
		}
		return new DirectoryInfo(physicalPath);
	}
}
