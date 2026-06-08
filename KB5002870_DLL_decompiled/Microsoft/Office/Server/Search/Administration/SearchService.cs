using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("2103BB96-91C9-425F-AB99-501C505736CA")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SearchService : SPWindowsService, IBackupRestore
{
	[Persisted]
	private string contactEmail = string.Empty;

	[Persisted]
	private int connectionTimeout = 60;

	[Persisted]
	private int acknowledgementTimeout = 60;

	[Persisted]
	private ProxyType proxyType;

	[Persisted]
	private Uri proxyServer;

	[Persisted]
	private bool proxyBypassLocal = true;

	[Persisted]
	private string[] proxyBypassAddresses = new string[0];

	[Persisted]
	private string proxyUserName = string.Empty;

	[Persisted]
	private string proxyPassword = string.Empty;

	[Persisted]
	private string proxyDomain = string.Empty;

	[Persisted]
	private bool useProxyForFederation;

	[Persisted]
	private bool useProxyForFederationInitialized;

	[Persisted]
	private string internetIdentity = "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)";

	[Persisted]
	internal SearchPerformanceLevel perfLevel = SearchPerformanceLevel.PartlyReduced;

	[Persisted]
	internal bool ignoreSSLWarnings;

	[Persisted]
	internal string[] ruleSites = new string[0];

	[Persisted]
	internal int[] ruleHitRates = new int[0];

	[Persisted]
	private bool healthRuleRegistered;

	private static char[] invalidInternetIdentityChars = new char[1] { '"' };

	private SiteHitRulesCollection hitRules;

	private WebProxy proxy;

	private bool bInitialized;

	private object mtx = new object();

	public override string TypeName => StringResourceManager.GetString(LocStringId.SearchService_TypeName_Text);

	public override string Description => StringResourceManager.GetString(LocStringId.SearchService_Description_Text);

	public override string DisplayName => StringResourceManager.GetString(LocStringId.SearchService_DisplayName_Text);

	public override bool Required => true;

	public override bool SystemService => false;

	public string ContactEmail
	{
		get
		{
			return contactEmail;
		}
		set
		{
			if (value == null)
			{
				contactEmail = string.Empty;
			}
			else
			{
				contactEmail = value.Trim();
			}
		}
	}

	public int ConnectionTimeout
	{
		get
		{
			return connectionTimeout;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "ConnectionTimeout", 0, int.MaxValue);
			connectionTimeout = value;
		}
	}

	public int AcknowledgementTimeout
	{
		get
		{
			return acknowledgementTimeout;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "AcknowledgementTimeout", 0, int.MaxValue);
			acknowledgementTimeout = value;
		}
	}

	public ProxyType ProxyType
	{
		get
		{
			return proxyType;
		}
		set
		{
			if (!Enum.IsDefined(typeof(ProxyType), value))
			{
				throw new InvalidEnumArgumentException("ProxyType", (int)value, typeof(ProxyType));
			}
			proxyType = value;
		}
	}

	public WebProxy WebProxy
	{
		get
		{
			if (proxy == null)
			{
				proxy = new WebProxy(proxyServer, proxyBypassLocal, proxyBypassAddresses);
				if (!string.IsNullOrEmpty(proxyUserName) && !string.IsNullOrEmpty(proxyPassword))
				{
					if (!string.IsNullOrEmpty(proxyDomain))
					{
						proxy.Credentials = new NetworkCredential(proxyUserName, proxyPassword, proxyDomain);
					}
					else
					{
						proxy.Credentials = new NetworkCredential(proxyUserName, proxyPassword);
					}
				}
			}
			return proxy;
		}
	}

	public bool UseCrawlProxyForFederation
	{
		get
		{
			return UseCrawlProxyFederationInternal(useProxyForFederation);
		}
		set
		{
			useProxyForFederationInitialized = true;
			useProxyForFederation = value;
		}
	}

	public bool IgnoreSSLWarnings
	{
		get
		{
			return ignoreSSLWarnings;
		}
		set
		{
			ignoreSSLWarnings = value;
		}
	}

	public string InternetIdentity
	{
		get
		{
			return internetIdentity;
		}
		set
		{
			DataVerification.ThrowIfNull(value, "InternetIdentity");
			DataVerification.ThrowIfOutOfRange(value, "InternetIdentity", StringResourceManager.GetString(LocStringId.InternetIdentityInvalid), invalidInternetIdentityChars, 1, 255);
			internetIdentity = value;
		}
	}

	public SearchPerformanceLevel PerformanceLevel
	{
		get
		{
			return perfLevel;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange((int)value, "PerformanceLevel", 0, 2);
			perfLevel = value;
		}
	}

	public SiteHitRulesCollection SiteHitRules
	{
		get
		{
			ValidateState();
			return hitRules;
		}
	}

	public SPServiceApplicationCollection SearchApplications
	{
		get
		{
			SearchQueryAndSiteSettingsService searchQueryAndSiteSettingsService = EnsureSearchQueryAndSiteSettingsService(((SPPersistedObject)this).Farm);
			return ((SPService)searchQueryAndSiteSettingsService).Applications;
		}
	}

	public static SearchService Service => GetService(null);

	internal static SearchService Local => Service;

	internal static SearchQueryAndSiteSettingsService WebService => EnsureSearchQueryAndSiteSettingsService(SPFarm.Local);

	bool IBackupRestore.CanSelectForBackup
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired => 0uL;

	bool IBackupRestore.CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	bool IBackupRestore.CanRenameOnRestore => false;

	string IBackupRestore.Name
	{
		get
		{
			return StringResourceManager.GetString(LocStringId.SearchService_BR_Name_Text);
		}
		set
		{
		}
	}

	public IEnumerable<SearchServiceApplication> SearchServiceApplications => ((IEnumerable)SearchApplications).OfType<SearchServiceApplication>();

	public SearchService()
	{
	}

	public SearchService(string name, SPFarm farm)
		: base(name, farm)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (!name.Equals("OSearch16", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentOutOfRangeException("name", name, string.Empty);
		}
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("farm");
		}
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905436u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			ContactEmail = "someone@example.com";
			PerformanceLevel = SearchPerformanceLevel.Reduced;
		}
		else
		{
			PerformanceLevel = SearchPerformanceLevel.Maximum;
		}
		useProxyForFederationInitialized = true;
	}

	internal bool UseCrawlProxyFederationInternal(bool DefaultValueIfUnintialized)
	{
		if (!useProxyForFederationInitialized)
		{
			return DefaultValueIfUnintialized;
		}
		return useProxyForFederation;
	}

	internal void ResetHealthRulesRegistration()
	{
		healthRuleRegistered = false;
		((SPPersistedObject)this).Update();
	}

	internal List<VssData> GetVssData()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		IPGlobalProperties iPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
		string text = iPGlobalProperties.HostName + "." + iPGlobalProperties.DomainName;
		List<VssData> list = new List<VssData>();
		ULS.SendTraceTag(1413461u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Retrieving Index Paths in host : {0}", text);
		foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)Service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item2 as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null || (int)((SPPersistedObject)searchServiceApplication).Status != 0)
			{
				continue;
			}
			try
			{
				SystemClient systemClient = searchServiceApplication.GetSystemClient();
				IIndexControllerManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexControllerManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "IndexController");
				ULS.SendTraceTag(1413462u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Trying to get Index Paths");
				List<string> list2 = new List<string>();
				list2.AddRange(((IIndexBackupRestore)managementAgentClient).DiskLocations(text));
				if (list2.Count <= 0)
				{
					ULS.SendTraceTag(3470737u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping adding IndexComponentGroup for SSA {0}, since no Index components are present in server {1}", ((SPPersistedObject)searchServiceApplication).Name, text);
					continue;
				}
				List<string> indexPaths = list2.ConvertAll((string x) => x.Replace("/", "\\"));
				string groupComponentName = "IndexComponentGroup_" + searchServiceApplication.ApplicationName;
				VssData item = new VssData(groupComponentName, indexPaths);
				list.Add(item);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1413463u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Unable to retrieve Index Paths for Search Service Application - {0}: {1}", ((SPPersistedObject)searchServiceApplication).Name, ex);
				list.Clear();
				return list;
			}
		}
		return list;
	}

	internal void TraceLogForVSS(string msg)
	{
		ULS.SendTraceTag(1413464u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "VSS - {0}", msg);
	}

	public SearchServiceApplication CreateApplication(string name, SPDatabaseParameters adminDBParameters, SPDatabaseParameters propertyStoreDBParameters, SPDatabaseParameters crawlStoreDBParameters, SPIisWebServiceApplicationPool applicationPool, SPIisWebServiceApplicationPool adminApplicationPool)
	{
		string text = SearchAdminUtils.CleanupDatabaseName(name);
		SPDatabaseParameters analyticsReportingStoreDBParameters = SPDatabaseParameters.CreateParameters(text + "_AnalyticsReportingStoreDB", (SPDatabaseParameterOptions)1);
		SPDatabaseParameters linksStoreDBParameters = SPDatabaseParameters.CreateParameters(text + "_LinksStoreDB", (SPDatabaseParameterOptions)1);
		return CreateApplication(name, adminDBParameters, propertyStoreDBParameters, crawlStoreDBParameters, analyticsReportingStoreDBParameters, linksStoreDBParameters, applicationPool, adminApplicationPool);
	}

	public SearchServiceApplication CreateApplication(string name, SPDatabaseParameters adminDBParameters, SPDatabaseParameters propertyStoreDBParameters, SPDatabaseParameters crawlStoreDBParameters, SPDatabaseParameters analyticsReportingStoreDBParameters, SPDatabaseParameters linksStoreDBParameters, SPIisWebServiceApplicationPool applicationPool, SPIisWebServiceApplicationPool adminApplicationPool)
	{
		string text = SearchAdminUtils.CleanupDatabaseName(name);
		ISearchDatabaseParameters searchSettingsDBParameters = (SearchAdminUtils.IsSpo() ? SearchDatabaseParameters.CreateUniqueNameDatabase(text + "_SearchSettingsStoreDB") : null);
		return CreateApplication(name, new SearchDatabaseParameters(adminDBParameters), searchSettingsDBParameters, new SearchDatabaseParameters[1]
		{
			new SearchDatabaseParameters(crawlStoreDBParameters)
		}, new SearchDatabaseParameters[1]
		{
			new SearchDatabaseParameters(analyticsReportingStoreDBParameters)
		}, new SearchDatabaseParameters[1]
		{
			new SearchDatabaseParameters(linksStoreDBParameters)
		}, applicationPool, adminApplicationPool, SPPartitionOptions.UnPartitioned, cloudIndex: false);
	}

	internal SearchServiceApplication CreateApplication(string name, ISearchDatabaseParameters adminDBParameters, ISearchDatabaseParameters searchSettingsDBParameters, IEnumerable<ISearchDatabaseParameters> crawlStoreDBParameters, IEnumerable<ISearchDatabaseParameters> analyticsReportingStoreDBParameters, IEnumerable<ISearchDatabaseParameters> linksStoreDBParameters, SPIisWebServiceApplicationPool applicationPool, SPIisWebServiceApplicationPool adminApplicationPool, SPPartitionOptions partitionOptions, bool cloudIndex)
	{
		SearchQueryAndSiteSettingsService service = EnsureSearchQueryAndSiteSettingsService(((SPPersistedObject)this).Farm);
		VerifySearchServiceApplicationName(name);
		return SearchServiceApplication.Create(name, service, applicationPool, adminApplicationPool, adminDBParameters, searchSettingsDBParameters, crawlStoreDBParameters, analyticsReportingStoreDBParameters, linksStoreDBParameters, partitionOptions, cloudIndex);
	}

	public SearchServiceApplication RestoreApplication(string name, SearchTopologySettings topologySettings, SPIisWebServiceApplicationPool applicationPool, bool keepId)
	{
		return RestoreApplication(name, topologySettings, applicationPool, keepId, deferUpgradeActions: false);
	}

	public SearchServiceApplication RestoreApplication(string name, SearchTopologySettings topologySettings, SPIisWebServiceApplicationPool applicationPool, bool keepId, bool deferUpgradeActions)
	{
		SearchQueryAndSiteSettingsService service = EnsureSearchQueryAndSiteSettingsService(((SPPersistedObject)this).Farm);
		VerifySearchServiceApplicationName(name);
		SearchServiceApplication newApp = SearchServiceApplication.Restore(name, service, applicationPool, topologySettings, SPPartitionOptions.UnPartitioned, keepId, deferUpgradeActions);
		ULS.SendTraceTag(1684747113u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Provisioning search application '{0}'", name);
		SearchServiceApplication.UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceApplication.RestoreApplication: call Provision() on restored service application", (SearchServiceApplication.SearchServiceApplicationUpdateDelegate)((SPPersistedObject)newApp).Provision, (SearchServiceApplication.SearchServiceApplicationUpdateDelegate)delegate
		{
			SPPersistedObject val = (SPPersistedObject)(object)newApp;
			SearchServiceApplication searchServiceApplication = val.Clone() as SearchServiceApplication;
			((SPPersistedObject)searchServiceApplication).Provision();
		}, 3);
		ULS.SendTraceTag(1684747114u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}' provisioned", name);
		return newApp;
	}

	public SearchServiceApplication RestoreApplication(string name, SPDatabaseParameters adminDBParameters, SearchServiceInstance adminComponentInstance, SPIisWebServiceApplicationPool applicationPool)
	{
		SearchQueryAndSiteSettingsService service = EnsureSearchQueryAndSiteSettingsService(((SPPersistedObject)this).Farm);
		VerifySearchServiceApplicationName(name);
		SearchServiceApplication searchServiceApplication = SearchServiceApplication.Restore(name, service, applicationPool, adminDBParameters, adminComponentInstance);
		ULS.SendTraceTag(1684747115u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Provisioning search application '{0}'", name);
		((SPPersistedObject)searchServiceApplication).Provision();
		ULS.SendTraceTag(1684747116u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}' provisioned", name);
		return searchServiceApplication;
	}

	private void VerifySearchServiceApplicationName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)null != (SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchApplications).GetValue<SearchServiceApplication>(name))
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.Administration_DuplicateSearchApplicationName), name));
		}
	}

	public SearchServiceApplicationProxy CreateProxy(string name, SearchServiceApplication searchApp)
	{
		return CreateProxy(name, searchApp, SPPartitionOptions.UnPartitioned);
	}

	internal SearchServiceApplicationProxy CreateProxy(string name, SearchServiceApplication searchApp, SPPartitionOptions partitionOptions)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)searchApp)
		{
			throw new ArgumentNullException("searchApp");
		}
		SearchQueryAndSiteSettingsServiceProxy searchQueryAndSiteSettingsServiceProxy = (SearchQueryAndSiteSettingsServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(SearchQueryAndSiteSettingsServiceProxy));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)searchQueryAndSiteSettingsServiceProxy)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchWebServiceManagerServiceProxy));
		}
		SearchServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)searchQueryAndSiteSettingsServiceProxy).ApplicationProxies).GetValue<SearchServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			return value;
		}
		return new SearchServiceApplicationProxy(name, searchQueryAndSiteSettingsServiceProxy, ((SPIisWebServiceApplication)searchApp).Uri, partitionOptions);
	}

	public override void Update()
	{
		if (proxy != null)
		{
			proxyServer = proxy.Address;
			proxyBypassLocal = proxy.BypassProxyOnLocal;
			proxyBypassAddresses = proxy.BypassList;
			if (proxy.Credentials != null)
			{
				NetworkCredential networkCredential = (NetworkCredential)proxy.Credentials;
				proxyUserName = networkCredential.UserName;
				proxyPassword = networkCredential.Password;
				proxyDomain = networkCredential.Domain;
			}
		}
		((SPWindowsService)this).Update();
	}

	public override void Provision()
	{
		//IL_00b9: Expected O, but got Unknown
		ULS.SendTraceTag(1684747120u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchService.Provision: Begin.");
		try
		{
			((SPPersistedObject)this).Provision();
			if (string.IsNullOrEmpty(ContactEmail) || "someone@example.com".Equals(ContactEmail, StringComparison.OrdinalIgnoreCase))
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
				{
					string outboundMailSenderAddress = ((SPWebApplication)local).OutboundMailSenderAddress;
					if (!string.IsNullOrEmpty(outboundMailSenderAddress) && !ContactEmail.Equals(outboundMailSenderAddress, StringComparison.OrdinalIgnoreCase))
					{
						ContactEmail = outboundMailSenderAddress;
						ULS.SendTraceTag(1684747121u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchService.Provision: Setting contact e-mail.");
						((SPPersistedObject)this).Update();
					}
				}
			}
			if (healthRuleRegistered)
			{
				return;
			}
			SPHealthRulesList local2 = SPHealthRulesList.Local;
			try
			{
				if (local2 != null)
				{
					healthRuleRegistered = true;
					((SPPersistedObject)this).Update();
				}
			}
			finally
			{
				((IDisposable)local2)?.Dispose();
			}
		}
		catch (SPUpdatedConcurrencyException ex)
		{
			SPUpdatedConcurrencyException ex2 = ex;
			ULS.SendTraceTag(1684747122u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchService.Provision: The service instance will call this method again again in its Synchronize method; ignoring. {0}", ((object)ex2).ToString());
		}
		finally
		{
			ULS.SendTraceTag(1684747123u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchService.Provision: End.");
		}
	}

	public override void Unprovision()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		((SPPersistedObject)this).Unprovision();
		ULS.SendTraceTag(1718891576u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unprovisioning TraceDiagnosticsProvider.");
		TraceDiagnosticsProvider.UnprovisionJob(this);
		if ((int)((SPPersistedObject)this).Status != 1)
		{
			((SPPersistedObject)this).Status = (SPObjectStatus)1;
		}
		((SPPersistedObject)this).Update();
	}

	public override void Delete()
	{
		((SPPersistedObject)this).Unprovision();
		((SPService)this).Delete();
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
		((SPBackupRestoreInformation)info).SetParameter("SPName", (object)((SPPersistedObject)this).Name);
		return true;
	}

	bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
	{
		((SPBackupRestoreInformation)info).CurrentProgress = 50;
		return true;
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		((SPBackupRestoreInformation)info).CurrentProgress = 100;
		return true;
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString(LocStringId.SearchService_BR_Type_Text));
		val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.SearchService_BR_Description_Text));
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		SearchService service = GetService(null);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)service)
		{
			ULS.SendTraceTag(1684747124u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Restoring Search Service '{0}'", ((SPPersistedObject)service).Name);
			SiteHitRulesCollection siteHitRules = service.SiteHitRules;
			if (siteHitRules != null)
			{
				ULS.SendTraceTag(1684747125u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Restoring site hit rules.");
				List<SiteHitRule> list = new List<SiteHitRule>();
				foreach (SiteHitRule item in siteHitRules)
				{
					list.Add(item);
				}
				foreach (SiteHitRule item2 in list)
				{
					siteHitRules.Remove(item2);
				}
				foreach (SiteHitRule siteHitRule in SiteHitRules)
				{
					siteHitRules.Create(siteHitRule.Site, siteHitRule.HitRate, siteHitRule.Behavior);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1684747126u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchService.OnRestore: Search service is not running on the farm; skip site hit rules restore.");
		}
		((SPBackupRestoreInformation)info).CurrentProgress = 50;
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info != null)
		{
			((SPBackupRestoreInformation)info).CurrentProgress = 100;
		}
		return true;
	}

	internal static SearchService GetService(SPFarm farm)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
		{
			ULS.SendTraceTag(1684747127u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchService.GetService: Getting the farm the server is joined to.");
			farm = SPFarm.Local;
			if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
			{
				ULS.SendTraceTag(1684747128u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "This server is not joined to a farm.");
				return null;
			}
		}
		ULS.SendTraceTag(1684747129u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchService.GetService: Getting the search service from the farm.");
		return ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchService>("OSearch16");
	}

	internal SearchServiceApplicationProxy GetProxy(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)searchApp)
		{
			throw new ArgumentNullException("searchApp");
		}
		SearchQueryAndSiteSettingsServiceProxy searchQueryAndSiteSettingsServiceProxy = (SearchQueryAndSiteSettingsServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(SearchQueryAndSiteSettingsServiceProxy));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)searchQueryAndSiteSettingsServiceProxy)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchWebServiceManagerServiceProxy));
		}
		return ((IEnumerable)((SPServiceProxy)searchQueryAndSiteSettingsServiceProxy).ApplicationProxies).OfType<SearchServiceApplicationProxy>().FirstOrDefault((SearchServiceApplicationProxy x) => ((SPIisWebServiceApplicationProxy)x).ServiceEndpointUri == ((SPIisWebServiceApplication)searchApp).Uri);
	}

	public override void UpdateCredentials(string formerUsername)
	{
		SearchQueryAndSiteSettingsService value = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<SearchQueryAndSiteSettingsService>(string.Empty);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1715042421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchService.UpdateCredentials: SearchQuerAndSiteSettingsService not found.");
			return;
		}
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if (!((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null))
			{
				searchServiceApplication.SynchronizeDatabases();
			}
		}
	}

	private void ValidateState()
	{
		if (bInitialized)
		{
			return;
		}
		lock (mtx)
		{
			if (!bInitialized)
			{
				hitRules = new SiteHitRulesCollection(this);
				bInitialized = true;
			}
		}
	}

	private static SearchQueryAndSiteSettingsService EnsureSearchQueryAndSiteSettingsService(SPFarm farm)
	{
		SearchQueryAndSiteSettingsService searchQueryAndSiteSettingsService = (SearchQueryAndSiteSettingsService)(object)farm.GetObject(string.Empty, ((SPPersistedObject)farm).Id, typeof(SearchQueryAndSiteSettingsService));
		if ((SPPersistedObject)(object)searchQueryAndSiteSettingsService == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchWebServiceManagerService));
		}
		return searchQueryAndSiteSettingsService;
	}

	private static SearchQueryAndSiteSettingsServiceProxy EnsureSearchQueryAndSiteSettingsServiceProxy(SPFarm farm)
	{
		SearchQueryAndSiteSettingsServiceProxy searchQueryAndSiteSettingsServiceProxy = (SearchQueryAndSiteSettingsServiceProxy)(object)farm.GetObject(string.Empty, ((SPPersistedObject)farm).Id, typeof(SearchQueryAndSiteSettingsServiceProxy));
		if ((SPPersistedObject)(object)searchQueryAndSiteSettingsServiceProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchWebServiceManagerServiceProxy));
		}
		return searchQueryAndSiteSettingsServiceProxy;
	}

	private void RegisterHealthRule(SPHealthRulesList rulesList, SPHealthAnalysisRule rule)
	{
		if (rulesList == null)
		{
			throw new ArgumentNullException("rulesList");
		}
		rulesList.AddItem(rule, true);
	}

	internal SearchServiceApplication CreateApplicationWithDefaultTopology(string name, bool cloudIndex, SPIisWebServiceApplicationPool applicationPool, SPIisWebServiceApplicationPool searchAdminApplicationPool)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (SearchAdminUtils.IsNullOrEmptyString(name))
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)applicationPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("applicationPool");
		}
		if ((SPPersistedObject)(object)searchAdminApplicationPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchAdminApplicationPool");
		}
		SearchServiceApplication searchServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchApplications).GetValue<SearchServiceApplication>(name);
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			SearchServiceInstance searchServiceInstance = SearchServiceInstance.Local;
			if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
			{
				searchServiceInstance = ((IEnumerable)((SPService)Service).Instances).OfType<SearchServiceInstance>().FirstOrDefault();
				if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
				{
					throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoSearchServiceInstances));
				}
			}
			if ((int)((SPPersistedObject)searchServiceInstance).Status != 0)
			{
				SearchAdminUtils.EnsureServiceInstanceOnline((SPWindowsServiceInstance)(object)searchServiceInstance);
				searchServiceInstance = (SearchServiceInstance)((SPPersistedObject)searchServiceInstance).Clone();
			}
			VerifySearchServiceApplicationName(name);
			string text = SearchAdminUtils.CleanupDatabaseName(name);
			ISearchDatabaseParameters adminDBParameters = SearchDatabaseParameters.CreateUniqueNameDatabase(text + "_DB");
			ISearchDatabaseParameters searchDatabaseParameters = SearchDatabaseParameters.CreateUniqueNameDatabase(text + "_CrawlStoreDB");
			ISearchDatabaseParameters searchDatabaseParameters2 = SearchDatabaseParameters.CreateUniqueNameDatabase(text + "_AnalyticsReportingStoreDB");
			ISearchDatabaseParameters searchDatabaseParameters3 = SearchDatabaseParameters.CreateUniqueNameDatabase(text + "_LinksStoreDB");
			ISearchDatabaseParameters searchSettingsDBParameters = (SearchAdminUtils.IsSpo() ? SearchDatabaseParameters.CreateUniqueNameDatabase(text + "_SearchSettingsStoreDB") : null);
			searchServiceApplication = CreateApplication(name, adminDBParameters, searchSettingsDBParameters, new ISearchDatabaseParameters[1] { searchDatabaseParameters }, new ISearchDatabaseParameters[1] { searchDatabaseParameters2 }, new ISearchDatabaseParameters[1] { searchDatabaseParameters3 }, applicationPool, searchAdminApplicationPool, SPPartitionOptions.UnPartitioned, cloudIndex);
			ULS.SendTraceTag(1717645415u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "OOB people crawl needs to be set up for search application '{0}'", name);
			searchServiceApplication.ShouldSetupOOBPeopleCrawl = true;
			((SPPersistedObject)searchServiceApplication).Update();
			ULS.SendTraceTag(1684747130u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search application '{0}' created", name);
			searchServiceApplication.InitDefaultTopology(searchServiceInstance);
		}
		return searchServiceApplication;
	}
}
