using System;
using System.Collections;
using System.Collections.Specialized;
using System.Net;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.MSSITLB;
using Microsoft.Search.Administration.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class Gatherer : Resources
{
	[Flags]
	internal enum PermissionsFlags
	{
		permQuery = 1,
		permWrite = 2,
		permControl = 4,
		permFullControl = 7
	}

	private SearchServiceApplication m_SearchApplication;

	private SearchServiceInstance m_searchServiceInstance;

	private IGatherManagerAdmin3 m_AdminObject;

	private IGatherApplications2 m_ApplicationsObject;

	private bool m_IsDirty;

	private string serverName;

	private string name;

	internal bool IsDirty
	{
		get
		{
			return m_IsDirty;
		}
		set
		{
			m_IsDirty = value;
		}
	}

	internal string Name
	{
		get
		{
			if (name == null)
			{
				name = MakeName();
			}
			return name;
		}
	}

	internal SearchServiceInstance SearchServiceInstance => m_searchServiceInstance;

	protected string ServerName
	{
		get
		{
			if (string.IsNullOrEmpty(serverName))
			{
				serverName = ((SPPersistedObject)((SPServiceInstance)SearchServiceInstance).Server).Name;
			}
			return serverName;
		}
	}

	internal IGatherManagerAdmin3 AdminObject
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			if (m_AdminObject != null)
			{
				EnsureComServer();
			}
			if (m_AdminObject == null)
			{
				m_AdminObject = (IGatherManagerAdmin3)new CGatheringManagerClass();
			}
			return m_AdminObject;
		}
	}

	internal IGatherApplications2 ApplicationsObject
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			EnsureComServer();
			if (m_ApplicationsObject == null && m_AdminObject != null)
			{
				m_ApplicationsObject = (IGatherApplications2)AdminObject.GatherApplications;
			}
			return m_ApplicationsObject;
		}
	}

	internal SearchServiceApplication SearchApplication
	{
		get
		{
			return m_SearchApplication;
		}
		set
		{
			m_SearchApplication = value;
		}
	}

	internal string GathererPluginProgId => "OSearch16.Gatherer.1";

	internal string PluginManagerProgId => "OSearch16.Indexer.1";

	internal string ScopesPluginProgId => "OSearch16.ScopesPlugin.1";

	internal string FeatureExtractorPluginProgId => "OSearch16.FeatureExtractorPlugin.1";

	internal string ContentPluginProgId => "OSearch16.ContentPI.1";

	internal string AzurePluginProgId => "OSearch16.AzurePI.1";

	internal Gatherer()
	{
	}

	protected Gatherer(string name)
	{
		this.name = name;
	}

	internal Gatherer(SearchServiceInstance searchServiceInstance, SearchServiceApplication searchApplication, string stringUserProcessGroup, string stringAdminProcessGroup)
		: base(stringUserProcessGroup, stringAdminProcessGroup)
	{
		m_searchServiceInstance = searchServiceInstance;
		SearchApplication = searchApplication;
		name = null;
	}

	internal override bool Provision()
	{
		ResetCOMReferences();
		ProvisionGlobalProperties();
		ProvisionAccessList();
		ResetCOMReferences();
		return true;
	}

	internal override void Unprovision()
	{
		ResetCOMReferences();
	}

	internal virtual void ResetCOMReferences()
	{
		m_ApplicationsObject = null;
		m_AdminObject = null;
	}

	protected void EnsureComServer()
	{
		try
		{
			if (m_AdminObject == null)
			{
				_ = AdminObject.ConnectTimeout;
			}
			else
			{
				_ = m_AdminObject.ConnectTimeout;
			}
		}
		catch (COMException ex)
		{
			ULS.SendTraceTag(4071833u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Refreshing local DCOM interfaces in Gatherer::EnsureComServer. Exception ErrorCode: {0}; refreshing search admin COM interfaces. {1}", ex.ErrorCode, ex.ToString());
			ResetCOMReferences();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4071834u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unexpected exception caught in Gatherer::EnsureComServer. {0}", ex2.ToString());
			ResetCOMReferences();
			throw;
		}
	}

	internal IDictionary GetApplications()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		IDictionary dictionary = new HybridDictionary(caseInsensitive: true);
		if (ApplicationsObject == null)
		{
			return dictionary;
		}
		foreach (IGatherApplication2 item in ApplicationsObject)
		{
			IGatherApplication2 val = item;
			dictionary.Add(val.Name, true);
		}
		return dictionary;
	}

	internal void ProvisionGlobalProperties()
	{
		//IL_0373: Expected O, but got Unknown
		SearchService searchService = ((SPServiceInstance)SearchServiceInstance).Service as SearchService;
		short num = (short)((short)searchService.PerformanceLevel * 2 + 1);
		if (num > 5)
		{
			num = 5;
		}
		string internetIdentity = searchService.InternetIdentity;
		string[] ruleSites = searchService.ruleSites;
		int[] ruleHitRates = searchService.ruleHitRates;
		bool ignoreSSLWarnings = searchService.IgnoreSSLWarnings;
		ProxyType proxyType = searchService.ProxyType;
		Uri address = searchService.WebProxy.Address;
		bool bypassProxyOnLocal = searchService.WebProxy.BypassProxyOnLocal;
		string[] bypassList = searchService.WebProxy.BypassList;
		string text = string.Empty;
		string text2 = string.Empty;
		if (searchService.WebProxy.Credentials != null)
		{
			NetworkCredential networkCredential = (NetworkCredential)searchService.WebProxy.Credentials;
			text = networkCredential.UserName;
			text2 = networkCredential.Password;
			string domain = networkCredential.Domain;
			if (!string.IsNullOrEmpty(domain))
			{
				text = domain + '\\' + text;
			}
		}
		string text3 = (((SPPersistedObject)searchService).Properties["DefaultCrawlTarget"] as string) ?? string.Empty;
		bool flag = (((SPPersistedObject)searchService).Properties["UseSslWithDct"] as bool?) ?? true;
		bool flag2 = (((SPPersistedObject)searchService).Properties["UseDctForIntranet"] as bool?) ?? false;
		string contactEmail = searchService.ContactEmail;
		int num2 = (int)((SPPersistedObject)searchService).Version;
		int configurationVersion = AdminObject.ConfigurationVersion;
		if (num2 != configurationVersion)
		{
			ULS.SendTraceTag(4071835u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Updating NT Search Service global settings: Old version={0}; New version={1}", configurationVersion, num2);
			if (contactEmail != null && contactEmail.Trim().Length > 0 && string.Compare(AdminObject.From, contactEmail, StringComparison.InvariantCultureIgnoreCase) != 0)
			{
				AdminObject.From = contactEmail;
				IsDirty = true;
			}
			AdminObject.UserAgent = internetIdentity;
			AdminObject.PerformanceLevel = num;
			AdminObject.IgnoreCertCNError = ignoreSSLWarnings;
			if (proxyType == ProxyType.Direct)
			{
				AdminObject.SetProxy((short)1, false, 0, (string)null, (string)null, string.Empty, string.Empty);
			}
			else if (address == null || proxyType == ProxyType.Default)
			{
				AdminObject.SetProxy((short)0, false, 0, (string)null, (string)null, string.Empty, string.Empty);
			}
			else
			{
				AdminObject.SetProxy((short)2, bypassProxyOnLocal, 0, address.AbsoluteUri.TrimEnd('/'), string.Join(";", bypassList), text, text2);
			}
			AdminObject.Servers.RemoveAll();
			for (int i = 0; i < ruleSites.Length; i++)
			{
				IGatherSiteHit val = AdminObject.Servers.Add(ruleSites[i]);
				val.HitInterval = ruleHitRates[i];
			}
			AdminObject.ConnectTimeout = searchService.ConnectionTimeout;
			AdminObject.DataTimeout = searchService.AcknowledgementTimeout;
			AdminObject.SetDefaultCrawlTarget(text3, flag, flag2);
			AdminObject.ConfigurationVersion = num2;
		}
		if (SearchServiceInstance.lastFarmAdminCredentialsVersion != ((SPPersistedObject)((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity).Version)
		{
			ProvisionAccessList();
			SearchServiceInstance.lastFarmAdminCredentialsVersion = ((SPPersistedObject)((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity).Version;
			try
			{
				((SPPersistedObject)SearchServiceInstance).Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				SPUpdatedConcurrencyException ex2 = ex;
				ULS.SendTraceTag(4071839u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "*ignore* the update concurrency failure to update the lastFarmAdminCredentialsVersion property b/c it will be retried soon. {0}.", ((object)ex2).ToString());
			}
		}
	}

	protected virtual void ProvisionAccessList()
	{
		GrantSearchServiceAccess(new string[3]
		{
			base.UserProcessGroup.Value,
			base.AdminProcessGroup.Value,
			((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity.Username
		});
	}

	internal void GrantSearchServiceAccess(string[] accounts)
	{
		Array array = Array.CreateInstance(typeof(object), accounts.Length, 2);
		for (int i = 0; i < accounts.Length; i++)
		{
			array.SetValue(accounts[i], i, 0);
			array.SetValue(PermissionsFlags.permFullControl, i, 1);
		}
		object obj = array;
		ISearchAccessList accessList = AdminObject.AccessList;
		accessList.SetAccessList(ref obj, false);
	}

	protected virtual string MakeName()
	{
		if ((SPPersistedObject)(object)SearchApplication != (SPPersistedObject)null)
		{
			return SearchApplication.ApplicationName;
		}
		return string.Empty;
	}
}
