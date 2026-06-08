using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.MSSITLB;
using Microsoft.Search.Administration.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class GathererApplication : Gatherer
{
	internal const string SSS_PROPKEY_DELETED_COUNT_SYNC = "gatherer:deletedcount-synchronization-threshold";

	internal const string SSS_PROPKEY_HOST_HIT_TIMING = "gatherer:host-hit-timing";

	internal const string SSS_SECURITY_TRIMMING_PROP = "indexer:ci:EmbeddedCISecurityEnabled";

	internal const string SSS_REQUESTED_HITS_MULT_PROP = "indexer:ci:RequestedHitsMultiplier";

	internal const int SSS_DELETED_COUNT_SYNC_VALUE = 100;

	internal const string SSS_PROPKEY_USE_CHECKPOINTS = "gatherer:use-check-points";

	internal const string SSS_PROPKEY_GATHERER_LOG_PROVIDER = "gatherer:LogProviderProgID";

	private PrimaryGathererProject m_PrimaryGathererProject;

	private IGatherApplication2 m_ApplicationObject;

	private IProjects m_ProjectsObject;

	private IApplicationPlugins m_ApplicationPluginsObject;

	private string m_ApplicationPath = string.Empty;

	private ComponentRole componentRole;

	private int componentID;

	private bool m_CloudIndex;

	private bool? settingsInRegistry;

	internal string ApplicationPath
	{
		get
		{
			return m_ApplicationPath;
		}
		set
		{
			if (value == null)
			{
				m_ApplicationPath = string.Empty;
				return;
			}
			m_ApplicationPath = value.Trim();
			if (m_ApplicationPath.Length > 0 && !m_ApplicationPath.EndsWith("\\", StringComparison.OrdinalIgnoreCase))
			{
				m_ApplicationPath += "\\";
			}
		}
	}

	internal bool SettingsInRegistry
	{
		set
		{
			settingsInRegistry = value;
		}
	}

	internal PrimaryGathererProject PrimaryGathererProject
	{
		get
		{
			return m_PrimaryGathererProject;
		}
		set
		{
			m_PrimaryGathererProject = value;
		}
	}

	internal ComponentRole ComponentRole => componentRole;

	internal int ComponentID => componentID;

	internal IGatherApplication2 ApplicationObject
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			EnsureComServer();
			if (m_ApplicationObject == null && base.ApplicationsObject != null)
			{
				m_ApplicationObject = (IGatherApplication2)base.ApplicationsObject[base.Name];
			}
			return m_ApplicationObject;
		}
		set
		{
			m_ApplicationObject = value;
		}
	}

	protected IApplicationPlugins ApplicationPluginsObject
	{
		get
		{
			EnsureComServer();
			if (m_ApplicationPluginsObject == null && ApplicationObject != null)
			{
				m_ApplicationPluginsObject = ApplicationObject.ApplicationPlugins;
			}
			return m_ApplicationPluginsObject;
		}
	}

	internal IProjects ProjectsObject
	{
		get
		{
			EnsureComServer();
			if (m_ProjectsObject == null)
			{
				if (ApplicationObject == null)
				{
					return null;
				}
				m_ProjectsObject = ApplicationObject.GatherProjects;
			}
			return m_ProjectsObject;
		}
	}

	internal bool CloudIndex
	{
		get
		{
			return m_CloudIndex;
		}
		set
		{
			m_CloudIndex = value;
		}
	}

	internal GathererApplication(string name)
		: base(name)
	{
	}

	protected GathererApplication(SearchServiceInstance searchServiceInstance, SearchServiceApplication searchApplication, ComponentRole componentRole, int componentID, string localStoragePath, string stringUserProcessGroup, string stringAdminProcessGroup)
		: base(searchServiceInstance, searchApplication, stringUserProcessGroup, stringAdminProcessGroup)
	{
		this.componentRole = componentRole;
		this.componentID = componentID;
		m_ApplicationPath = localStoragePath;
	}

	internal virtual void SetBootstrapInformationInRegistry()
	{
		ULS.SendTraceTag(1684812133u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}", $"Setting the bootstrap values for component {base.Name}: role {ComponentRole}, id {ComponentID}, path {ApplicationPath}");
		ComponentRegistry componentRegistry = new ComponentRegistry(base.Name);
		componentRegistry.SetRole((int)ComponentRole);
		componentRegistry.SetID(ComponentID);
		componentRegistry.SetLocalStoragePath(ApplicationPath);
		componentRegistry.SetComponentRole((int)ComponentRole);
		componentRegistry.SetComponentID(ComponentID);
		componentRegistry.SetApplicationPath(ApplicationPath);
	}

	internal override bool Provision()
	{
		try
		{
			ResetCOMReferences();
			bool result = ProvisionGathererApplication();
			base.Provision();
			string text = NormalizeDisplayName(((SPPersistedObject)base.SearchApplication).DisplayName);
			if (text != null && text.Trim().Length > 0 && string.Compare(text, ApplicationObject.DisplayName, StringComparison.InvariantCultureIgnoreCase) != 0)
			{
				ApplicationObject.DisplayName = text;
				base.IsDirty = true;
			}
			ProvisionProtocols();
			ProvisionPlugins();
			ProvisionGathererProjects();
			if (base.IsDirty && ComponentRole == ComponentRole.Admin)
			{
				base.IsDirty = false;
			}
			ResetCOMReferences();
			return result;
		}
		catch (Exception ex)
		{
			string text2 = ex.Message;
			if (ex is COMException { ErrorCode: -2147024890 })
			{
				text2 = "An error occured while provisioning the search service. Try restarting the search service to recover.";
			}
			ULS.SendTraceTag(1684812134u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': {1}.\nFailed while configuring the gatherer application with an exception.\n{2}", base.Name, text2, ex.ToString());
			ULS.SendTraceTag(1684812136u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': Attempting to clean up the search gatherer application...", base.Name);
			try
			{
				if (ComponentRole != ComponentRole.Admin || !settingsInRegistry.HasValue || !settingsInRegistry.Value)
				{
					Unprovision();
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1684812137u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': {1}.\nFailed to clean up the gatherer application with an exception. Attempting to clean up the registry and dismount the gatherer application... {2}", base.Name, ex3.Message, ex3.ToString());
				try
				{
					if (ComponentRole != ComponentRole.Admin || !settingsInRegistry.HasValue || !settingsInRegistry.Value)
					{
						CleanGathererApplication(installConnectionString: true);
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1684812138u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': {1}.\nFailed to remove the registry and dismount the gatherer application with an exception. {2}", base.Name, ex4.Message, ex4.ToString());
				}
			}
			throw;
		}
	}

	internal override void Unprovision()
	{
		ResetCOMReferences();
		if (ApplicationObject == null)
		{
			try
			{
				CleanGathererApplication(installConnectionString: false);
				return;
			}
			catch (InvalidOperationException ex)
			{
				if (ex.InnerException == null)
				{
					throw;
				}
				if (!(ex.InnerException is Win32Exception ex2))
				{
					throw;
				}
				if (ex2.NativeErrorCode != 1058)
				{
					throw;
				}
				ULS.SendTraceTag(1684812139u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': Cannot unprovision the gatherer application because the service is disabled. This is fine though, since we removed the registry entry.", base.Name);
				return;
			}
		}
		base.ApplicationsObject.Remove(base.Name);
		ResetCOMReferences();
		CleanGathererApplication(installConnectionString: false);
		base.IsDirty = true;
		ResetCOMReferences();
	}

	internal override void ResetCOMReferences()
	{
		m_ProjectsObject = null;
		m_ApplicationPluginsObject = null;
		m_ApplicationObject = null;
		base.ResetCOMReferences();
	}

	internal void Reset()
	{
		if (ApplicationObject != null && ApplicationObject.IsMounted)
		{
			PrimaryGathererProject.Reset();
			base.IsDirty = true;
		}
	}

	private bool ProvisionGathererApplication()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Expected O, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		DirectoryInfo directoryInfo = new DirectoryInfo(ApplicationPath);
		if ((int)SPServer.LocalServerRole == 3 || ApplicationPath.TrimEnd('\\').Equals(SearchAdminUtils.DefaultInstallationIndexLocation.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
		{
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
		}
		else
		{
			ULS.SendTraceTag(1684812140u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': Ensure that the index location '{1}' exists and ACLed properly...", base.Name, ApplicationPath);
			directoryInfo = SPServer.CreateSecureDirectory(ApplicationPath);
		}
		ULS.SendTraceTag(1684812141u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': Ensure that the search NT service has access to the index location...", base.Name);
		SearchService searchService = ((SPServiceInstance)base.SearchServiceInstance).Service as SearchService;
		new FileSystem("WSS_WPG", "WSS_ADMIN_WPG").EnsureACL(directoryInfo, ((SPWindowsService)searchService).ProcessIdentity.Username);
		ApplicationRegistry.InstallConnectionStrings(base.SearchApplication, base.Name);
		SetBootstrapInformationInRegistry();
		if (settingsInRegistry.HasValue)
		{
			if (ComponentRole == ComponentRole.Crawl || settingsInRegistry.Value)
			{
				try
				{
					ULS.SendTraceTag(1684812142u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': Mount the gatherer application...", base.Name);
					ApplicationObject = (IGatherApplication2)base.ApplicationsObject.Mount(base.Name);
					return false;
				}
				catch (COMException ex)
				{
					ULS.SendTraceTag(1684812143u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': {1}.\nFailed to Mount the gatherer application with a COM exception ({2}). {3}", base.Name, ex.Message, ex.ErrorCode, ex.ToString());
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1684812144u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': {1}.\nFailed to Mount the gatherer application. {2}", base.Name, ex2.Message, ex2.ToString());
					throw;
				}
			}
		}
		else
		{
			try
			{
				ULS.SendTraceTag(1684812145u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': Mount the gatherer application...", base.Name);
				ApplicationObject = (IGatherApplication2)base.ApplicationsObject.Mount(base.Name);
				return false;
			}
			catch (COMException ex3)
			{
				ULS.SendTraceTag(1684812146u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': {1}.\nFailed to Mount the gatherer application with a COM exception ({2}). {3}", base.Name, ex3.Message, ex3.ErrorCode, ex3.ToString());
				throw;
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(1684812147u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Gatherer application '{0}': *Ignoring* an expected FileNotFoundException exception. It occurs when there's no BLOB in the DB (or it's empty) and the registry is empty. Creating a new application...", base.Name);
				if (ComponentRole == ComponentRole.Crawl)
				{
					throw;
				}
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(1684812148u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Gatherer application '{0}': {1}.\nFailed to Mount the gatherer application. {2}", base.Name, ex5.Message, ex5.ToString());
				throw;
			}
		}
		ULS.SendTraceTag(1684812149u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Adding search gatherer application '{0}' at '{1}'...", base.Name, ApplicationPath);
		ApplicationObject = (IGatherApplication2)base.ApplicationsObject.Add(base.Name, (int)ComponentRole, ComponentID, ApplicationPath, base.GathererPluginProgId);
		ULS.SendTraceTag(1684812150u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Added search gatherer application '{0}'.", base.Name);
		base.IsDirty = true;
		ProvisionProperties();
		return true;
	}

	protected virtual void ProvisionProtocols()
	{
	}

	protected virtual void ProvisionGathererProjects()
	{
		PrimaryGathererProject.Provision();
	}

	private void CleanGathererApplication(bool installConnectionString)
	{
		if (ApplicationObject != null)
		{
			base.ApplicationsObject.Dismount(base.Name);
		}
		new ApplicationRegistry(base.Name).Unprovision();
		if (installConnectionString)
		{
			ApplicationRegistry.InstallConnectionStrings(base.SearchApplication, base.Name);
		}
	}

	private object GetProperty(string propertyName)
	{
		try
		{
			return ApplicationObject.GetProperty(propertyName);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	private void ProvisionProperties()
	{
		object obj = null;
		obj = GetProperty("gatherer:deletedcount-synchronization-threshold");
		if (obj == null || !(obj is int) || (int)obj != 100)
		{
			ApplicationObject.SetProperty("gatherer:deletedcount-synchronization-threshold", (object)100);
			base.IsDirty = true;
		}
		obj = GetProperty("gatherer:host-hit-timing");
		if (obj == null || !(obj is bool) || !(bool)obj)
		{
			ApplicationObject.SetProperty("gatherer:host-hit-timing", (object)true);
			base.IsDirty = true;
		}
		obj = GetProperty("indexer:ci:EmbeddedCISecurityEnabled");
		if (obj == null || !(obj is bool) || (bool)obj)
		{
			ApplicationObject.SetProperty("indexer:ci:EmbeddedCISecurityEnabled", (object)false);
			base.IsDirty = true;
		}
		obj = GetProperty("indexer:ci:RequestedHitsMultiplier");
		if (obj == null || !(obj is int) || (int)obj != 1)
		{
			ApplicationObject.SetProperty("indexer:ci:RequestedHitsMultiplier", (object)1);
			base.IsDirty = true;
		}
		obj = GetProperty("gatherer:use-check-points");
		if (obj == null || !(obj is bool) || !(bool)obj)
		{
			ApplicationObject.SetProperty("gatherer:use-check-points", (object)true);
			base.IsDirty = true;
		}
	}

	private string NormalizeDisplayName(string displayName)
	{
		displayName = displayName.Replace('/', '_');
		displayName = displayName.Replace('\\', '_');
		displayName = displayName.Replace('@', '_');
		displayName = displayName.Replace('#', '_');
		displayName = displayName.Replace('|', '_');
		displayName = displayName.Replace(' ', '_');
		return displayName;
	}

	protected virtual void ProvisionPlugins()
	{
	}

	protected void EnsurePlugin(string stringProgId)
	{
		if (FindPlugin(stringProgId) == null)
		{
			ApplicationPluginsObject.Add(stringProgId);
			base.IsDirty = true;
		}
	}

	protected IApplicationPlugin FindPlugin(string stringProgId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (IApplicationPlugin item in ApplicationPluginsObject)
		{
			IApplicationPlugin val = item;
			if (string.Compare(val.ProgId, stringProgId, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				return val;
			}
		}
		return null;
	}
}
