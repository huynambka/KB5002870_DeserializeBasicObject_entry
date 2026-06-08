using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Registry;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Fast.DescriptiveMonitoring.Bootstrap.Reliability;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Search.Administration.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("A138DA09-202B-4404-8019-713E316377FD")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SearchServiceInstance : SPWindowsServiceInstance, ISharedServiceInstance
{
	internal const uint COM_INVALID_PASSWORD = 2147943469u;

	[Obsolete]
	[Persisted]
	private Role m_Role;

	[Persisted]
	private string m_DefaultIndexLocation = string.Empty;

	[Persisted]
	internal long lastFarmAdminCredentialsVersion = -1L;

	[Persisted]
	private int minutesBetweenCrawlSchedulingAttempts = IndexingScheduleJobDefinition.DefaultScheduleMinutes;

	private object compatibilityCheckLock;

	private object compatibilityCheckForComponent;

	public static readonly Guid AutohealStuckOperations;

	[Obsolete("This value is no longer meaningful.")]
	public Role Role => m_Role;

	[Obsolete("This setting is no longer used. To enforce a dedicated Web front end for crawling, modify the hosts file wherever crawl components are created.")]
	public SPServer DedicatedWebFrontEndServer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string DefaultIndexLocation
	{
		get
		{
			ULS.SendTraceTag(1684758838u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Getting SearchServiceInstance.DefaultIndexLocation '{0}'.", m_DefaultIndexLocation);
			if (string.IsNullOrEmpty(m_DefaultIndexLocation))
			{
				SearchApi searchApi = SearchApiFactory.CreateSearchApi(((SPServiceInstance)this).Server);
				string defaultInstallationIndexLocation = searchApi.DefaultInstallationIndexLocation;
				searchApi.ValidateApplicationPath(defaultInstallationIndexLocation, int.Parse("60000000"));
				ULS.SendTraceTag(7870431u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing SearchServiceInstance.DefaultIndexLocation from '{0}' to '{1}'.", m_DefaultIndexLocation, defaultInstallationIndexLocation);
				m_DefaultIndexLocation = defaultInstallationIndexLocation;
			}
			return m_DefaultIndexLocation;
		}
		set
		{
			string text = ((value == null) ? string.Empty : value.Trim());
			ULS.SendTraceTag(1684758839u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing SearchServiceInstance.DefaultIndexLocation from '{0}' to '{1}'.", m_DefaultIndexLocation, text);
			SearchApi searchApi = SearchApiFactory.CreateSearchApi(((SPServiceInstance)this).Server);
			if (text.Length == 0)
			{
				text = searchApi.DefaultInstallationIndexLocation;
				ULS.SendTraceTag(1684758840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing SearchServiceInstance.DefaultIndexLocation to '{0}'.", text);
			}
			searchApi.ValidateApplicationPath(text, int.Parse("60000000"));
			m_DefaultIndexLocation = text;
			ULS.SendTraceTag(1684758841u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceInstance.DefaultIndexLocation is set.");
		}
	}

	[Obsolete("This information is available as the IndexLocation property of individual components.")]
	public NameValueCollection IndexLocations
	{
		get
		{
			NameValueCollection result = new NameValueCollection();
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.SearchApplications)
			{
				SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
				_ = (SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null;
			}
			return result;
		}
	}

	public override string Description => StringResourceManager.GetString(LocStringId.SearchService_Description_Text);

	public override SPActionLink ManageLink => new SPActionLink("/searchfarmdashboard.aspx");

	public override SPActionLink ProvisionLink => new SPActionLink((SPActionLinkType)3, "/_admin/serviceapplications.aspx", StringResourceManager.GetString(LocStringId.StartTopology_Confirmation_Text));

	public override SPActionLink UnprovisionLink => new SPActionLink((SPActionLinkType)3, "/_admin/serviceapplications.aspx", StringResourceManager.GetString(LocStringId.StopTopology_Confirmation_Text));

	public int MinutesBetweenCrawlSchedulingAttempts
	{
		get
		{
			return minutesBetweenCrawlSchedulingAttempts;
		}
		set
		{
			minutesBetweenCrawlSchedulingAttempts = value;
		}
	}

	public ReadOnlyCollection<CrawlComponent> CrawlComponents
	{
		get
		{
			List<CrawlComponent> list = new List<CrawlComponent>();
			SearchService searchService = ((SPServiceInstance)this).Service as SearchService;
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)searchService.SearchApplications)
			{
				SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
				if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
				{
					continue;
				}
				foreach (CrawlComponent item2 in (IEnumerable<CrawlComponent>)searchServiceApplication.CrawlComponents)
				{
					if (SearchAdminUtils.ServerNameEquals(item2.ServerName, ((SPServiceInstance)this).Server.Address))
					{
						list.Add(item2);
					}
				}
			}
			return new ReadOnlyCollection<CrawlComponent>(list);
		}
	}

	public ReadOnlyCollection<AdminComponent> AdminComponents
	{
		get
		{
			List<AdminComponent> list = new List<AdminComponent>();
			SearchService searchService = ((SPServiceInstance)this).Service as SearchService;
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)searchService.SearchApplications)
			{
				SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
				if (!((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null) && SearchAdminUtils.ServerNameEquals(searchServiceApplication.AdminComponent.ServerName, ((SPServiceInstance)this).Server.Address))
				{
					list.Add(searchServiceApplication.AdminComponent);
				}
			}
			return new ReadOnlyCollection<AdminComponent>(list);
		}
	}

	public ReadOnlyCollection<SearchComponent> Components
	{
		get
		{
			List<SearchComponent> list = new List<SearchComponent>();
			foreach (CrawlComponent crawlComponent in CrawlComponents)
			{
				list.Add(crawlComponent);
			}
			foreach (AdminComponent adminComponent in AdminComponents)
			{
				list.Add(adminComponent);
			}
			return new ReadOnlyCollection<SearchComponent>(list);
		}
	}

	protected override bool ProvisionAutoStart => false;

	protected override bool ProvisionUpdateStatus => false;

	internal static SearchServiceInstance Local
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)SPServer.Local)
			{
				return null;
			}
			return ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
		}
	}

	internal object BackwardsCompatibilityCheckForComponent
	{
		get
		{
			lock (CompatibilityCheckLock)
			{
				object result = compatibilityCheckForComponent;
				if (compatibilityCheckForComponent != null)
				{
					compatibilityCheckForComponent = null;
				}
				return result;
			}
		}
	}

	private SearchService SearchService => (SearchService)(object)((SPServiceInstance)this).Service;

	private object CompatibilityCheckLock
	{
		get
		{
			if (compatibilityCheckLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref compatibilityCheckLock, value, null);
			}
			return compatibilityCheckLock;
		}
	}

	public bool RequiresAdministrationService => (int)SPServer.LocalServerRole != 3;

	static SearchServiceInstance()
	{
		AutohealStuckOperations = new Guid("e2e8c974-9697-4186-91e6-dcc90946a79f");
		RegistryUtils.ProductName = "Office Server\\16.0\\Search";
	}

	public SearchServiceInstance()
	{
	}

	public SearchServiceInstance(SPServer server, SPWindowsService service)
		: this(string.Empty, server, service)
	{
	}

	public SearchServiceInstance(string name, SPServer server, SPService service)
		: this(name, server, (SPWindowsService)(object)((service is SPWindowsService) ? service : null))
	{
	}

	public SearchServiceInstance(string name, SPServer server, SPWindowsService service)
		: base(name, server, service)
	{
		if (typeof(SearchService) != ((object)service).GetType())
		{
			throw new ArgumentException("service");
		}
		UnsafeNativeMethods.TraceLocalGroups();
	}

	internal bool IsAdmin(SearchServiceApplication application)
	{
		if ((SPPersistedObject)(object)application.AdminComponent.Server != (SPPersistedObject)null)
		{
			return (SPPersistedObject)(object)application.AdminComponent.Server == (SPPersistedObject)(object)this;
		}
		return false;
	}

	public override void Provision()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Invalid comparison between Unknown and I4
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Invalid comparison between Unknown and I4
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Invalid comparison between Unknown and I4
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(1684759091u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceInstance: Entering Provision().");
		if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoFarm));
		}
		SearchService service = ((SPServiceInstance)this).Service as SearchService;
		if (string.IsNullOrEmpty(service.ContactEmail))
		{
			SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceInstance.Provision: update the contact email of SearchService.", delegate
			{
				if (string.IsNullOrEmpty(service.ContactEmail))
				{
					service.ContactEmail = "someone@example.com";
					((SPPersistedObject)service).Update();
				}
			}, delegate
			{
				service = ((SPPersistedObject)service).Clone() as SearchService;
			});
		}
		if ((int)((SPPersistedObject)service).Status != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_ServiceIsOffline));
		}
		if ((int)SPServer.LocalServerRole != 3 && (int)((SPWindowsService)service).ProcessIdentity.CurrentIdentityType != 3)
		{
			bool flag = true;
			SPProcessAccount defaultServiceAccount = SPFarm.Local.DefaultServiceAccount;
			if (defaultServiceAccount != null)
			{
				string defaultServiceAccountUserName = defaultServiceAccount.LookupName();
				if (!string.IsNullOrEmpty(defaultServiceAccountUserName))
				{
					IdentityType identityType = SearchAdminUtils.GetIdentityType(defaultServiceAccountUserName);
					if ((int)identityType == 3)
					{
						SPProcessIdentity searchServiceAccount = ((SPWindowsService)service).ProcessIdentity;
						if ((SPPersistedObject)(object)searchServiceAccount == (SPPersistedObject)null)
						{
							throw new ArgumentNullException("service.ProcessIdentity");
						}
						SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceInstance.Provision: update the search service account to DefaultService Account.", delegate
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_000c: Invalid comparison between Unknown and I4
							if ((int)searchServiceAccount.CurrentIdentityType != 3 || !string.Equals(searchServiceAccount.Username, defaultServiceAccountUserName, StringComparison.InvariantCultureIgnoreCase))
							{
								searchServiceAccount.CurrentIdentityType = (IdentityType)3;
								searchServiceAccount.Username = defaultServiceAccountUserName;
								((SPPersistedObject)searchServiceAccount).Update();
							}
						}, delegate
						{
							ref SPProcessIdentity reference = ref searchServiceAccount;
							object obj = ((SPPersistedObject)searchServiceAccount).Clone();
							reference = (SPProcessIdentity)((obj is SPProcessIdentity) ? obj : null);
						});
						flag = false;
					}
					else if (!SearchAdminUtils.DisableVirtualAccount && (int)identityType == 10)
					{
						SPProcessIdentity searchServiceAccount2 = ((SPWindowsService)service).ProcessIdentity;
						if ((SPPersistedObject)(object)searchServiceAccount2 == (SPPersistedObject)null)
						{
							throw new ArgumentNullException("service.ProcessIdentity");
						}
						SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("SearchServiceInstance.Provision: update the search service account to Windows service virtual Account.", delegate
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_000d: Invalid comparison between Unknown and I4
							if ((int)searchServiceAccount2.CurrentIdentityType != 10)
							{
								searchServiceAccount2.CurrentIdentityType = (IdentityType)10;
								searchServiceAccount2.Username = SearchAdminUtils.GetNTServiceVirtualAccountName(((SPPersistedObject)service).Name);
								((SPPersistedObject)searchServiceAccount2).Update();
							}
						}, delegate
						{
							ref SPProcessIdentity reference = ref searchServiceAccount2;
							object obj = ((SPPersistedObject)searchServiceAccount2).Clone();
							reference = (SPProcessIdentity)((obj is SPProcessIdentity) ? obj : null);
						});
						flag = false;
					}
				}
			}
			if (flag)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchServiceInstance_NonBuiltinAccount));
			}
		}
		UnsafeNativeMethods.TraceLocalGroups();
		bool flag2 = false;
		if (DefaultIndexLocation == null || DefaultIndexLocation.Trim().Length == 0)
		{
			DefaultIndexLocation = SearchApiFactory.CreateSearchApi(((SPServiceInstance)this).Server).DefaultInstallationIndexLocation;
			flag2 = true;
		}
		if ((int)((SPPersistedObject)this).Status != 4)
		{
			ULS.SendTraceTag(1684759092u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceInstance: Changing Status from '{0}' to 'Provisioning'...", ((SPPersistedObject)this).Status);
			((SPPersistedObject)this).Status = (SPObjectStatus)4;
			flag2 = true;
		}
		if (flag2)
		{
			((SPPersistedObject)this).Update();
			flag2 = false;
		}
		((SPPersistedObject)service).Provision();
		if ((SPPersistedObject)(object)SPServer.Local != (SPPersistedObject)(object)((SPServiceInstance)this).Server)
		{
			throw new InvalidOperationException(string.Format(StringResourceManager.GetString(LocStringId.IncorrectServer), ((SPPersistedObject)((SPServiceInstance)this).Server).Name));
		}
		for (int num = 0; num < 3; num++)
		{
			try
			{
				if ((int)SPServer.LocalServerRole != 3)
				{
					ULS.SendTraceTag(594827u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Provisioning SearchRuntimeServiceInstance as part of SearchServiceInstance.Provision()");
					((SPPersistedObject)SearchRuntimeServiceInstance.Local).Provision();
					break;
				}
			}
			catch (SqlException ex)
			{
				if (ex.Number == 1205)
				{
					ULS.SendTraceTag(8266905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Encountered SQL deadlock while trying to provision SearchRuntimeServiceInstance: {0}. Number of tries = {1}", ex, num);
					Thread.Sleep(2000);
					continue;
				}
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(594828u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed while trying to provision SearchRuntimeServiceInstance: {0}. Number of tries = {1}", ex2, num);
				break;
			}
		}
		((SPWindowsServiceInstance)this).Stop();
		string username = ((SPWindowsService)service).ProcessIdentity.Username;
		ULS.SendTraceTag(1684759093u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Provisioning Microsoft Search Server with Windows service account '{0}'.", username);
		new RegistryRoot("WSS_WPG", "WSS_ADMIN_WPG", "Software\\Microsoft\\Office Server\\16.0\\Search").EnsureACL(username);
		new ServiceRegistry("WSS_WPG", "WSS_ADMIN_WPG", "0FF1CE16-0200-0000-0000-000000000000").EnsureACL(username);
		new TasksFolder("WSS_WPG", "WSS_ADMIN_WPG").EnsureACL(username);
		new BinFolder("WSS_WPG", "WSS_ADMIN_WPG").EnsureACL(username);
		SPServer.GrantVssAccess(username);
		ULS.SendTraceTag(1684759095u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Allow the service account FC over the default index location");
		ULS.SendTraceTag(1684759096u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Allow the service account FC over '{0}.", DefaultIndexLocation);
		DirectoryInfo directoryInfo = SPServer.CreateSecureDirectory(DefaultIndexLocation);
		new FileSystem("WSS_WPG", "WSS_ADMIN_WPG").EnsureACL(directoryInfo, username);
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<SPWebService>("");
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)value.WebApplications)
		{
			SearchAdminUtils.EnsureFullReadAccess(item, username);
		}
		((SPWindowsServiceInstance)this).Provision();
		ULS.SendTraceTag(1684759097u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Configuring the Microsoft Search Server Windows service global properties & access list...");
		new Gatherer(this, null, "WSS_WPG", "WSS_ADMIN_WPG").Provision();
		if ((int)((SPPersistedObject)this).Status != 0)
		{
			ULS.SendTraceTag(1684759344u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceInstance: Changing Status from '{0}' to 'Online'...", ((object)((SPPersistedObject)this).Status).ToString());
			((SPPersistedObject)this).Status = (SPObjectStatus)0;
			((SPPersistedObject)this).Update();
		}
		UnsafeNativeMethods.TraceLocalGroups();
	}

	public override void Unprovision()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Invalid comparison between Unknown and I4
		SPObjectStatus status = ((SPPersistedObject)this).Status;
		ULS.SendTraceTag(1684759345u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Unprovision this SearchServiceInstance. Status = '{0}'", ((object)((SPPersistedObject)this).Status).ToString());
		try
		{
			ThrowIfComponentsRunning();
			if ((int)((SPPersistedObject)this).Status != 3)
			{
				ULS.SendTraceTag(1684759346u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Changing status of SearchServiceInstance to 'Unprovisioning'...");
				((SPPersistedObject)this).Status = (SPObjectStatus)3;
				((SPPersistedObject)this).Update();
			}
			IndexingScheduleJobDefinition jobDefinition = IndexingScheduleJobDefinition.GetJobDefinition(((SPServiceInstance)this).Service as SearchService, ((SPServiceInstance)this).Server);
			if ((SPPersistedObject)(object)jobDefinition != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1684759347u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting the scheduling job IndexingScheduleJobDefinition (id='{0}')...", ((SPPersistedObject)jobDefinition).Id.ToString());
				((SPPersistedObject)jobDefinition).Delete();
			}
			if ((SPPersistedObject)(object)SPServer.Local != (SPPersistedObject)(object)((SPServiceInstance)this).Server)
			{
				throw new InvalidOperationException(string.Format(StringResourceManager.GetString(LocStringId.IncorrectServer), ((SPPersistedObject)((SPServiceInstance)this).Server).Name));
			}
			try
			{
				ULS.SendTraceTag(1369227u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unprovisioning SearchRuntimeServiceInstance as part of SearchServiceInstance.Unprovision()");
				((SPPersistedObject)SearchRuntimeServiceInstance.Local).Unprovision();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1369228u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unprovisioning SearchRuntimeServiceInstance as part of SearchServiceInstance.Unprovision() failed. {0}", ex.ToString());
				throw;
			}
			((SPWindowsServiceInstance)this).Unprovision();
			if ((int)((SPPersistedObject)this).Status != 1)
			{
				ULS.SendTraceTag(1684759600u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceInstance: Setting status to Disabled...");
				((SPPersistedObject)this).Status = (SPObjectStatus)1;
				((SPPersistedObject)this).Update();
			}
		}
		catch
		{
			try
			{
				if (((SPPersistedObject)this).Status != status)
				{
					ULS.SendTraceTag(1684759601u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Changing status of SearchServiceInstance back to '{0}'...", ((object)status).ToString());
					((SPPersistedObject)this).Status = status;
					((SPPersistedObject)this).Update();
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1684759602u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Throwing original exception. *ignoring* this inner failure to set status back to '{0}'. {1}", ((object)status).ToString(), ex2.ToString());
			}
			throw;
		}
		ULS.SendTraceTag(1684759603u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchServiceInstance::Unprovision - End.");
	}

	public override void Delete()
	{
		IndexingScheduleJobDefinition jobDefinition = IndexingScheduleJobDefinition.GetJobDefinition(((SPServiceInstance)this).Service as SearchService, ((SPServiceInstance)this).Server);
		if ((SPPersistedObject)(object)jobDefinition != (SPPersistedObject)null)
		{
			((SPPersistedObject)jobDefinition).Delete();
		}
		((SPPersistedObject)this).Delete();
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole)
		{
			return 6 == (int)serverRole;
		}
		return true;
	}

	internal ReadOnlyCollection<CrawlComponent> GetLocalCrawlComponents(SearchServiceApplication application)
	{
		List<CrawlComponent> list = new List<CrawlComponent>();
		foreach (CrawlComponent item in (IEnumerable<CrawlComponent>)application.CrawlComponents)
		{
			if ((SPPersistedObject)(object)item.Server == (SPPersistedObject)(object)this)
			{
				list.Add(item);
			}
		}
		return new ReadOnlyCollection<CrawlComponent>(list);
	}

	internal ReadOnlyCollection<ISearchComponent> GetLocalSearchComponents(SearchServiceApplication application)
	{
		List<ISearchComponent> list = (from searchComponent in application.ActiveTopology.GetComponents()
			where searchComponent.ServerId.Equals(((SPPersistedObject)((SPServiceInstance)this).Server).Id)
			select searchComponent).ToList();
		return new ReadOnlyCollection<ISearchComponent>(list);
	}

	public void Synchronize()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1684759605u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "synchronizing search service instance");
			Flighting.InitializeSharePointFlighting();
			List<Exception> list = new List<Exception>();
			if (SearchAdminUtils.IsPostSetupConfigurationRunning())
			{
				return;
			}
			if ((SPPersistedObject)(object)SPServer.Local != (SPPersistedObject)(object)((SPServiceInstance)this).Server)
			{
				throw new InvalidOperationException(string.Format(StringResourceManager.GetString(LocStringId.IncorrectServer), ((SPPersistedObject)((SPServiceInstance)this).Server).Name));
			}
			UnsafeNativeMethods.TraceLocalGroups();
			if ((int)((SPPersistedObject)((SPServiceInstance)this).Service).Status != 0)
			{
				ULS.SendTraceTag(1684759606u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "The Office Search service is not Online ('{0}'); Skipping.", ((SPPersistedObject)((SPServiceInstance)this).Service).Status);
				return;
			}
			((SPPersistedObject)((SPServiceInstance)this).Service).Provision();
			ULS.SendTraceTag(1684759607u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Looking for the Microsoft Search Server data access service instance 'SearchDataAccessServiceInstance'.");
			SearchDataAccessServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPServiceInstance)this).Server.ServiceInstances).GetValue<SearchDataAccessServiceInstance>();
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
			{
				try
				{
					value.Synchronize(calledFromSearchServiceInstance: true);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1719102002u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to synchronize the search data access service: {0}", ex);
					list.Add(ex);
				}
			}
			new Gatherer(this, null, "WSS_WPG", "WSS_ADMIN_WPG").ProvisionGlobalProperties();
			bool foundAtLeastOneAdminComponent = false;
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.SearchApplications)
			{
				SearchServiceApplication searchServiceApplication = ((SPPersistedObject)item).Clone() as SearchServiceApplication;
				if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(2151944u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Service application '{0}' is not a search service application. Skipping SearchServiceInstance synchronization.", ((SPPersistedObject)item).Name);
					continue;
				}
				if (searchServiceApplication.ActiveRestoreIsRunning)
				{
					ULS.SendTraceTag(2151945u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Skipping SearchServiceInstance synchronization for search application : '{0}' since an active restore operation is running.", ((SPPersistedObject)searchServiceApplication).Name);
					continue;
				}
				try
				{
					if ((int)((SPPersistedObject)searchServiceApplication).Status != 0)
					{
						ULS.SendTraceTag(1684759608u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "skipping synchronization because application {0} is not Online", ((SPPersistedObject)searchServiceApplication).Name);
						continue;
					}
					if ((SPPersistedObject)(object)searchServiceApplication.SearchAdminDatabase == (SPPersistedObject)null || (int)((SPPersistedObject)searchServiceApplication.SearchAdminDatabase).Status != 0)
					{
						ULS.SendTraceTag(1684759609u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "skipping synchronization for application {0} because the search admin database is not Online", ((SPPersistedObject)searchServiceApplication).Name);
						continue;
					}
					try
					{
						SynchronizeAdminComponent(searchServiceApplication);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1719102003u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to synchronize the admin component for application {0}: {1}", ((SPPersistedObject)searchServiceApplication).DisplayName, ex2);
						list.Add(ex2);
					}
					if (searchServiceApplication.AdminComponent.Initialized)
					{
						try
						{
							searchServiceApplication.SearchApi.GetConnectorProperty("collection");
						}
						catch (KeyNotFoundException)
						{
							try
							{
								searchServiceApplication.SearchApi.SetConnectorProperty("collection", "Microsoft.CrawlerFlow");
							}
							catch (Exception ex4)
							{
								ULS.SendTraceTag(594829u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to set default collection for application {0}: {1}", ((SPPersistedObject)searchServiceApplication).DisplayName, ex4);
							}
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(594830u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to get default collection for application {0}: {1}", ((SPPersistedObject)searchServiceApplication).DisplayName, ex5);
						}
						try
						{
							SynchronizeCrawlComponents(searchServiceApplication);
						}
						catch (Exception ex6)
						{
							ULS.SendTraceTag(1719102004u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to synchronize the crawl components for application {0}: {1}", ((SPPersistedObject)searchServiceApplication).DisplayName, ex6);
							list.Add(ex6);
						}
						try
						{
							CredentialManager.Refresh(searchServiceApplication);
						}
						catch (Exception ex7)
						{
							ULS.SendTraceTag(1719102007u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to refresh the credential manager for application {0}: {1}", ((SPPersistedObject)searchServiceApplication).DisplayName, ex7);
							list.Add(ex7);
						}
						if ((SPPersistedObject)(object)searchServiceApplication.AdminComponent.Server == (SPPersistedObject)(object)this)
						{
							BootstrapReliabilityMonitor val = SearchTopologyDescriptiveMonitoringUtil.GetSynchronizeScenario().StartMonitor();
							try
							{
								int count = list.Count;
								try
								{
									searchServiceApplication.Synchronize();
								}
								catch (Exception ex8)
								{
									ULS.SendTraceTag(20739086u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to synchronize application {0}: {1}", ((SPPersistedObject)searchServiceApplication).DisplayName, ex8);
									list.Add(ex8);
									val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.SynchronizeApplication);
								}
								try
								{
									foreach (CrawlStore item2 in (IEnumerable<CrawlStore>)searchServiceApplication.CrawlStores)
									{
										searchServiceApplication.SettingsSearchApi.SetConnectionString(((SPPersistedObject)item2.Database).Id, ((SPDatabase)item2.Database).DatabaseConnectionString);
									}
								}
								catch (Exception ex9)
								{
									ULS.SendTraceTag(20739087u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to set connection strings for search service application {0}: {1}", ((SPPersistedObject)searchServiceApplication).DisplayName, ex9);
									list.Add(ex9);
									val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.SynchronizeCrawlstore);
								}
								if (list.Count == count)
								{
									val.Success(SearchTopologyDescriptiveMonitoringUtil.SearchServiceInstance);
								}
							}
							finally
							{
								((IDisposable)val)?.Dispose();
							}
						}
					}
					if (SearchTopologyUtils.IsSearchTopologyMainJobEnabled)
					{
						DistributedSearchTopologiesSynchronization(searchServiceApplication, list, ref foundAtLeastOneAdminComponent);
					}
					else
					{
						LegacySearchTopologiesSynchronization(searchServiceApplication, list, ref foundAtLeastOneAdminComponent);
					}
					AnalyticsServiceAdministration.ProvisionServiceInstance(searchServiceApplication);
				}
				catch (Exception ex10)
				{
					ULS.SendTraceTag(17154714u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to synchronize the search service instance for application {0}: {1}", ((SPPersistedObject)searchServiceApplication).DisplayName, ex10);
					ULS.SendMappedEventTag(17154715u, ULSEvent.eventSearchAdminComponentFailed, ((SPPersistedObject)searchServiceApplication).DisplayName, ex10.ToString());
					list.Add(ex10);
				}
			}
			try
			{
				if (SearchRuntimeServiceInstance.Local.PrimaryHostController)
				{
					SearchRuntimeService service = SearchRuntimeService.GetService(SPFarm.Local);
					if (service.PrimaryRepositoryVersion != SearchRuntimeServiceInstance.Local.RepositoryVersion && SearchRuntimeServiceInstance.Local.RepositoryVersion != -1)
					{
						ULS.SendTraceTag(2199700u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SharePoint Search HostController primary repository version update detected.");
						service.PrimaryRepositoryVersion = SearchRuntimeServiceInstance.Local.RepositoryVersion;
						((SPPersistedObject)service).Update();
					}
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex13)
			{
				ULS.SendTraceTag(2199701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to update hostcontroller primary repository  version: {0}", ex13);
				list.Add(ex13);
			}
			if ((SPPersistedObject)(object)SearchService != (SPPersistedObject)null)
			{
				AnalyticsServiceAdministration.UnProvisionStaleFileShares(SearchService.SearchApplications);
			}
			if (foundAtLeastOneAdminComponent)
			{
				try
				{
					IndexingScheduleJobDefinition.EnsureJobDefinition(this);
				}
				catch (Exception ex14)
				{
					ULS.SendTraceTag(1719102009u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to create the indexing schedule job: {0}", ex14);
					list.Add(ex14);
				}
				try
				{
					EnsureSearchSQMTimerJob();
				}
				catch (Exception ex15)
				{
					ULS.SendTraceTag(1394626u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to ensure Search SQM reporting timer job: {0}", ex15);
					list.Add(ex15);
				}
			}
			if (list.Count > 0)
			{
				throw new AggregateException(list);
			}
			ULS.SendTraceTag(1684759858u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Done synchronizing SearchServiceInstance.");
		}
		catch (COMException ex16)
		{
			if (ex16.ErrorCode == -2147023827)
			{
				throw new COMException(StringResourceManager.GetString(LocStringId.SearchServerPasswordExpired), ex16.ErrorCode);
			}
			throw;
		}
	}

	private void DistributedSearchTopologiesSynchronization(SearchServiceApplication application, List<Exception> exceptions, ref bool foundAtLeastOneAdminComponent)
	{
		ISearchTopology[] source = application.ActiveTopologies.ToArray();
		IEnumerable<ISearchTopologyOperationsQueue> source2 = source.Select((ISearchTopology t) => SearchTopologyOperationsQueue.GetInstance(application, t.ConstellationName));
		IEnumerable<ISearchTopologyOperationsQueue> enumerable = source2.Where((ISearchTopologyOperationsQueue q) => q.IsNextOperationHostname(SPServer.Local.Address));
		if (enumerable.Any())
		{
			ULS.SendTraceTag(20739088u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found {0} topologies that requested operations on this Server", enumerable.Count());
		}
		foreach (ISearchTopologyOperationsQueue item3 in enumerable)
		{
			try
			{
				SearchTopologyOperation searchTopologyOperation = item3.PeekOperation();
				if (searchTopologyOperation != null)
				{
					SearchTopologyMainJobDefinition job = null;
					if (!searchTopologyOperation.TryCreateJob(application, out job))
					{
						ULS.SendTraceTag(20739089u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Could not create TimerJob for {0} from {1}", searchTopologyOperation.OperationType, item3.QueueName);
					}
					else
					{
						ULS.SendTraceTag(20739090u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting {0} for Topology (ID : {1} from : {2})", searchTopologyOperation.OperationType, searchTopologyOperation.TopologyId, item3.QueueName);
						((SPJobDefinition)job).RunNow();
					}
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception item)
			{
				exceptions.Add(item);
			}
		}
		if (!application.AdminComponent.Initialized || !((SPPersistedObject)(object)application.AdminComponent.Server == (SPPersistedObject)(object)this))
		{
			return;
		}
		if (source.Any((ISearchTopology t) => t.ConstellationType == ConstellationTypes.Full))
		{
			foundAtLeastOneAdminComponent = true;
		}
		List<SPServer> onlineServers = SearchTopologyUtils.GetAppropriateServersForTopologyOperations();
		Parallel.ForEach(source, delegate(ISearchTopology topology)
		{
			try
			{
				ISearchTopologyOperationsQueue instance = SearchTopologyOperationsQueue.GetInstance(application, topology.ConstellationName);
				List<SearchTopologyOperation> allOperations = instance.GetAllOperations();
				foreach (SearchTopologyOperation item4 in allOperations.Where((SearchTopologyOperation op) => !onlineServers.Any((SPServer s) => s.Address.Equals(op.Hostname, StringComparison.OrdinalIgnoreCase))))
				{
					ULS.SendTraceTag(20739091u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Found operation {0} from {1} which is refering to hostname {2} that is currenly unavailable. Replacing...", item4.OperationId, instance.QueueName, item4.Hostname);
					SearchTopologyOperation operationToAdd = item4.CloneWithNewIdentifiedHost(application);
					instance.RequeueOperation(item4.OperationId, operationToAdd);
				}
				if (!SPKillSwitch.IsActivated(AutohealStuckOperations, "7/6/2017", "Fast_TWS_SBC_hkbrten Autoheal stuck topology operations"))
				{
					SearchTopologyOperation searchTopologyOperation2 = instance.PeekOperation();
					SearchTopologyMainJobDefinition existingJob = SearchTopologyMainJobDefinition.GetExistingJob(application, topology.ConstellationName);
					SearchTopologyActivationMarkers activationFailurePoint = SearchSynchronizationProxy.GetInstance(application, topology.ConstellationName).ActivationFailurePoint;
					if ((SPPersistedObject)(object)existingJob == (SPPersistedObject)null && searchTopologyOperation2.HoursSinceCeation > 4)
					{
						ULS.SendTraceTag(23458308u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Trying to relocate operation [{0}] which has been waiting for [{1}] hours", searchTopologyOperation2, searchTopologyOperation2.HoursSinceCeation);
						SearchTopologyUtils.RelocateTopologyOperation(application, topology);
					}
					else if (searchTopologyOperation2.HoursSinceCeation > 48)
					{
						ULS.SendTraceTag(25261906u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Operation [{0}] has been running for [{1}] hours. ActivationPoint is [{2}] ", searchTopologyOperation2, searchTopologyOperation2.HoursSinceCeation, activationFailurePoint);
					}
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception item2)
			{
				exceptions.Add(item2);
			}
		});
	}

	private void LegacySearchTopologiesSynchronization(SearchServiceApplication application, List<Exception> exceptions, ref bool foundAtLeastOneAdminComponent)
	{
		ISearchTopology[] source = application.ActiveTopologies.ToArray();
		try
		{
			SynchronizeSearchTopology(source.First((ISearchTopology t) => t.ConstellationType == ConstellationTypes.Full) as SearchTopology, application, ref exceptions, ref foundAtLeastOneAdminComponent);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17154708u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to synchronize the full topology for application {0}: {1}", ((SPPersistedObject)application).DisplayName, ex2);
			ULS.SendMappedEventTag(17154709u, ULSEvent.eventSearchAdminComponentFailed, ((SPPersistedObject)application).DisplayName, ex2.ToString());
			exceptions.Add(ex2);
		}
		int num = source.Count((ISearchTopology t) => t.ConstellationType == ConstellationTypes.Index);
		ULS.SendTraceTag(17154710u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Number of Index Constellations {0}: {1}.", num, string.Join(", ", (from t in source
			where t.ConstellationType == ConstellationTypes.Index
			select t.ConstellationName).ToList()));
		if (num <= 0)
		{
			return;
		}
		foreach (ISearchTopology item in source.Where((ISearchTopology t) => t.ConstellationType == ConstellationTypes.Index))
		{
			ULS.SendTraceTag(17319685u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting to synchronize Index Constellation: {0}", item.ConstellationName);
			try
			{
				SynchronizeSearchTopology(item as SearchTopology, application, ref exceptions, ref foundAtLeastOneAdminComponent);
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(17154711u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to synchronize the index topology for application {0}, constellation {1}: {2}", ((SPPersistedObject)application).DisplayName, (item as SearchTopology).ConstellationName, ex4);
				ULS.SendMappedEventTag(17154712u, ULSEvent.eventSearchAdminComponentFailed, ((SPPersistedObject)application).DisplayName, ex4.ToString());
				exceptions.Add(ex4);
			}
		}
		try
		{
			application.Synchronize();
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(17154713u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "failed to synchronize application {0}: {1}", ((SPPersistedObject)application).DisplayName, ex6);
			exceptions.Add(ex6);
		}
	}

	private void SynchronizeSearchTopology(SearchTopology activeTopology, SearchServiceApplication application, ref List<Exception> exceptions, ref bool foundAtLeastOneAdminComponent)
	{
		if (activeTopology == null)
		{
			throw new InvalidTopologyException("The search topology instance is null for : " + ((SPPersistedObject)application).DisplayName);
		}
		int count = exceptions.Count;
		SearchTopologyDescriptiveMonitoringUtil.CreateSearchTopologyEvent(activeTopology);
		BootstrapReliabilityMonitor val = SearchTopologyDescriptiveMonitoringUtil.GetSynchronizeScenario().StartMonitor();
		try
		{
			if (application.SearchTopologyManager.IsTopologyActivationInProgress(activeTopology.ConstellationName))
			{
				string output = $"Skipping search topology (Name : {activeTopology.ConstellationName} ID : {activeTopology.TopologyId}) synchronization because there is a topology activation job ({((SPPersistedObject)SearchTopologyManager.GetActivationJob(application)).Id}) which is currently running.";
				ULS.SendTraceTag(18469268u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, output);
				val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.ActivationInProgress);
				return;
			}
			if (application.SearchTopologyManager.IsRemoveAllNodesInProgress)
			{
				string output2 = $"Skipping search topology (Name : {activeTopology.ConstellationName} ID : {activeTopology.TopologyId}) synchronization because there is a topology removal job which is currently running.";
				ULS.SendTraceTag(20739092u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, output2);
				return;
			}
			if (activeTopology.ConstellationType == ConstellationTypes.Full)
			{
				if (activeTopology.State == SearchTopologyState.Active)
				{
					try
					{
						SearchTopologyUtils.SynchronizeLegacyAdministrationComponent(application, activeTopology, this, DefaultIndexLocation);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1664320u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to synchronize legacy admin: {0}", ex);
					}
				}
				else
				{
					ULS.SendTraceTag(1664321u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping legacy admin synchronize, because the system has a topology activation in progress");
				}
			}
			if (application.AdminComponent.Initialized && (SPPersistedObject)(object)application.AdminComponent.Server == (SPPersistedObject)(object)this)
			{
				try
				{
					if (activeTopology.ComponentCount <= 0)
					{
						ULS.SendTraceTag(1664322u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Skipping Topology Synchronize.The active topology does not have any Components, constellation {0}.", activeTopology.ConstellationName);
						val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.NoComponents);
					}
					else if (activeTopology.State == SearchTopologyState.Active)
					{
						activeTopology.Synchronize();
					}
					else
					{
						ULS.SendTraceTag(594832u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Not performing search topology synchronize for application '{0}' with non-active topology '{1}'", ((SPPersistedObject)application).DisplayName, activeTopology);
						val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.NotActive);
					}
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (ThreadAbortException)
				{
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(594833u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to synchronize Search Topology, constellation {0}: {1}", activeTopology.ConstellationName, ex4);
					exceptions.Add(ex4);
					val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.SynchronizeActivate);
				}
				try
				{
					activeTopology.RetryPendingRollback();
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(2446035u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Topology Rollback failed. Will try again. Meanwhile, topology activation will not be possible, constellation {0}: {1}", activeTopology.ConstellationName, ex6);
					exceptions.Add(ex6);
					val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.SynchronizeRollback);
				}
				try
				{
					SearchTopologyUtils.CleanupOrphanNodesInSystem(application, activeTopology);
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex8)
				{
					ULS.SendTraceTag(2446036u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to cleanup orphan nodes, constellation {0}: {1}", activeTopology.ConstellationName, ex8);
					exceptions.Add(ex8);
					val.UnexpectedFailure(SearchTopologyDescriptiveMonitoringUtil.SynchronizeCleanupOrphanNode);
				}
				if (activeTopology.ConstellationType == ConstellationTypes.Full)
				{
					foundAtLeastOneAdminComponent = true;
					if (SearchRuntimeService.GetService(((SPPersistedObject)this).Farm).PrimaryHostURL == null)
					{
						ULS.SendTraceTag(3015298u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "There is no primary HostController set in the system.");
						ULS.SendMappedEventTag(3015299u, (ULSEventBase)(object)ULSEvent.eventSearch_PrimaryHostControllerUrlInvalid, new object[0]);
					}
				}
			}
			if (exceptions.Count == count)
			{
				val.Success(SearchTopologyDescriptiveMonitoringUtil.SearchServiceInstance);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Exception PreserveStackTrace(Exception exception)
	{
		return exception;
	}

	internal static SearchServiceInstance GetInstance(string serverName)
	{
		if (string.IsNullOrEmpty(serverName))
		{
			return null;
		}
		SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers).GetValue<SPServer>(serverName);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684759860u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "unable to find a search service instance for server {0}", serverName);
			return null;
		}
		return ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SearchServiceInstance>("");
	}

	internal static SearchServiceInstance GetInstance(Guid serverId)
	{
		if (serverId == Guid.Empty)
		{
			return null;
		}
		SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers).GetValue<SPServer>(serverId);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1717922866u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "unable to find a search service instance for server {0}", serverId);
			return null;
		}
		return ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SearchServiceInstance>("");
	}

	internal static void AddIncompatibleDatabasesForComponent(SearchDatabase database, TriState state, ref Dictionary<SearchDatabase, TriState> incompatibleDatabaseDictionary)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (incompatibleDatabaseDictionary == null)
		{
			incompatibleDatabaseDictionary = new Dictionary<SearchDatabase, TriState>();
		}
		if (!incompatibleDatabaseDictionary.ContainsKey(database))
		{
			incompatibleDatabaseDictionary.Add(database, state);
		}
	}

	public override bool IsReadyForRoleConversion(SPServerRole newRole, out IEnumerable<string> errorMessages)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		errorMessages = Enumerable.Empty<string>();
		if ((int)newRole == 6 || (int)newRole == 9 || (int)newRole == 4 || (int)((SPPersistedObject)this).Status != 0)
		{
			return true;
		}
		try
		{
			ThrowIfComponentsRunning();
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(19223186u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "Search components must be moved manually before a server is being converted away from a search role.");
			string item = StringResourceManager.GetString(LocStringId.ServerRoleConversion_SearchComponentNotRemoved);
			List<string> list = new List<string>();
			list.Add(item);
			errorMessages = list;
			return false;
		}
		return true;
	}

	private bool ValidateBackwardsCompatibilityCheck(SearchComponent component, SearchServiceApplication application, ref Dictionary<SearchDatabase, TriState> incompatibleDatabaseDictionary)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Invalid comparison between Unknown and I4
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Invalid comparison between Unknown and I4
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		_ = component.ComponentRole;
		try
		{
			SearchAdminDatabase searchAdminDatabase = application.SearchAdminDatabase;
			if ((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null)
			{
				lock (CompatibilityCheckLock)
				{
					compatibilityCheckForComponent = component;
				}
				TriState isBackwardsCompatible = ((SPPersistedUpgradableObject)searchAdminDatabase).IsBackwardsCompatible;
				if ((int)isBackwardsCompatible != 1)
				{
					flag = false;
					AddIncompatibleDatabasesForComponent(searchAdminDatabase, isBackwardsCompatible, ref incompatibleDatabaseDictionary);
				}
			}
			foreach (LinksStore item in (IEnumerable<LinksStore>)application.LinksStores)
			{
				SearchLinksDatabase database = item.Database;
				if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
				{
					lock (CompatibilityCheckLock)
					{
						compatibilityCheckForComponent = component;
					}
					TriState isBackwardsCompatible2 = ((SPPersistedUpgradableObject)database).IsBackwardsCompatible;
					if ((int)isBackwardsCompatible2 != 1)
					{
						flag = false;
						AddIncompatibleDatabasesForComponent(database, isBackwardsCompatible2, ref incompatibleDatabaseDictionary);
					}
				}
			}
			foreach (AnalyticsReportingStore item2 in (IEnumerable<AnalyticsReportingStore>)application.AnalyticsReportingStores)
			{
				SearchAnalyticsReportingDatabase database2 = item2.Database;
				if ((SPPersistedObject)(object)database2 != (SPPersistedObject)null)
				{
					lock (CompatibilityCheckLock)
					{
						compatibilityCheckForComponent = component;
					}
					TriState isBackwardsCompatible3 = ((SPPersistedUpgradableObject)database2).IsBackwardsCompatible;
					if ((int)isBackwardsCompatible3 != 1)
					{
						flag = false;
						AddIncompatibleDatabasesForComponent(database2, isBackwardsCompatible3, ref incompatibleDatabaseDictionary);
					}
				}
			}
			if (flag)
			{
				foreach (CrawlStore item3 in (IEnumerable<CrawlStore>)application.CrawlStores)
				{
					SearchGathererDatabase database3 = item3.Database;
					if ((SPPersistedObject)(object)database3 != (SPPersistedObject)null)
					{
						lock (CompatibilityCheckLock)
						{
							compatibilityCheckForComponent = component;
						}
						TriState isBackwardsCompatible4 = ((SPPersistedUpgradableObject)database3).IsBackwardsCompatible;
						if ((int)isBackwardsCompatible4 != 1)
						{
							flag = false;
							AddIncompatibleDatabasesForComponent(database3, isBackwardsCompatible4, ref incompatibleDatabaseDictionary);
						}
					}
				}
			}
		}
		finally
		{
			lock (CompatibilityCheckLock)
			{
				if (compatibilityCheckForComponent != null)
				{
					compatibilityCheckForComponent = null;
				}
			}
		}
		return flag;
	}

	private void SynchronizeAdminComponent(SearchServiceApplication application)
	{
		ULS.SendTraceTag(1684759861u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "synchronizing admin component for application {0} (desired server {1}, server {2})", ((SPPersistedObject)application).Name, ((SPPersistedObject)(object)application.AdminComponent.DesiredServer == (SPPersistedObject)null) ? "[none]" : ((SPPersistedObject)((SPServiceInstance)application.AdminComponent.DesiredServer).Server).Name, ((SPPersistedObject)(object)application.AdminComponent.Server == (SPPersistedObject)null) ? "[none]" : ((SPPersistedObject)((SPServiceInstance)application.AdminComponent.Server).Server).Name);
		bool flag = (SPPersistedObject)(object)application.AdminComponent.DesiredServer != (SPPersistedObject)null && (SPPersistedObject)(object)application.AdminComponent.DesiredServer == (SPPersistedObject)(object)this;
		bool flag2 = (SPPersistedObject)(object)application.AdminComponent.Server != (SPPersistedObject)null && (SPPersistedObject)(object)application.AdminComponent.Server == (SPPersistedObject)(object)this;
		if (flag2 && !string.Equals(((SPPersistedObject)SPServer.Local).Name, application.AdminComponent.ServerNameInTable, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1717922867u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Refreshing admin component name from {0} to {1}", application.AdminComponent.ServerNameInTable, ((SPPersistedObject)SPServer.Local).Name);
			application.SearchApi.SetAdminComponentServerName(((SPPersistedObject)SPServer.Local).Name);
		}
		if (!flag && !flag2)
		{
			return;
		}
		if (!flag && flag2)
		{
			application.SearchApi.RemoveApp(SearchApi.MakeAdminComponentName(application), application.AdminComponent.IndexLocation);
			application.AdminComponent.Initialized = false;
			return;
		}
		bool flag3 = false;
		Dictionary<SearchDatabase, TriState> incompatibleDatabaseDictionary = null;
		if (!ValidateBackwardsCompatibilityCheck(application.AdminComponent, application, ref incompatibleDatabaseDictionary))
		{
			SearchAdminUtils.HandleLoggingForCompatibilityMismatch(application, application.AdminComponent, incompatibleDatabaseDictionary, ((SPPersistedObject)SPServer.Local).Name);
		}
		else if (!flag || !flag2)
		{
			bool flag4 = application.AdminComponent.Initialized;
			if (flag4 && (SPPersistedObject)(object)application.AdminComponent.Server == (SPPersistedObject)null)
			{
				application.AdminComponent.Initialized = false;
				flag4 = false;
			}
			if (!flag4)
			{
				ULS.SendTraceTag(1684760114u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "creating gatherer application for the admin component");
				SearchApi searchApi = SearchApiFactory.CreateSearchApi(((SPServiceInstance)this).Server, application);
				searchApi.AddApp(application.AdminComponent.ComponentRole, application.AdminComponent.SettingsInRegistry, 0, application.AdminComponent.DesiredIndexLocation, master: false, Guid.Empty);
				searchApi.MountApp(application.AdminComponent.Name);
				application.AdminComponent.Initialized = true;
			}
		}
	}

	private void SynchronizeCrawlComponents(SearchServiceApplication application)
	{
		ULS.SendTraceTag(1684760369u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "synchronizing crawl components for application {0}", ((SPPersistedObject)application).Name);
		Exception ex = null;
		SearchApi searchApi = SearchApiFactory.CreateSearchApi(((SPServiceInstance)this).Server, application);
		bool flag = false;
		bool flag2 = false;
		ReadOnlyCollection<CrawlComponent> localCrawlComponents = GetLocalCrawlComponents(application);
		foreach (CrawlComponent item in localCrawlComponents)
		{
			try
			{
				if (!flag2)
				{
					Dictionary<SearchDatabase, TriState> incompatibleDatabaseDictionary = null;
					flag2 = ValidateBackwardsCompatibilityCheck(item, application, ref incompatibleDatabaseDictionary);
					if (!flag2)
					{
						SearchAdminUtils.HandleLoggingForCompatibilityMismatch(application, item, incompatibleDatabaseDictionary, ((SPPersistedObject)SPServer.Local).Name);
						return;
					}
				}
				if (!string.Equals(((SPPersistedObject)SPServer.Local).Name, item.ServerNameInTable, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(1717922869u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Refreshing crawl component name from {0} to {1}", item.ServerNameInTable, ((SPPersistedObject)SPServer.Local).Name);
					application.SettingsSearchApi.SetCrawlComponentServerName(item.Id, ((SPPersistedObject)SPServer.Local).Name);
				}
				if (item.DesiredState == CrawlComponentState.Ready && item.State == CrawlComponentState.Uninitialized)
				{
					ULS.SendTraceTag(1684760370u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "creating gatherer application for crawl component {0}", item.Name);
					searchApi.RemoveApp(item.Name, item.IndexLocation);
					try
					{
						searchApi.AddApp(ComponentRole.Crawl, settingInRegistry: true, item.Number, item.IndexLocation, item.Master, Guid.Empty);
					}
					catch (DirectoryNotFoundException ex2)
					{
						ULS.SendMappedEventTag(1714972723u, ULSEvent.eventSearchComponentInvalidIndexPath, item.Name, ((SPPersistedObject)application).DisplayName, ex2.Message);
						item.SetState(CrawlComponentState.Uninitialized);
						throw;
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendMappedEventTag(1714972724u, ULSEvent.eventSearchComponentIndexPathUnauthorized, item.Name, ((SPPersistedObject)application).DisplayName, item.IndexLocation);
						item.SetState(CrawlComponentState.Uninitialized);
						throw;
					}
					catch (Exception)
					{
						item.SetState(CrawlComponentState.Uninitialized);
						throw;
					}
					item.SetState(CrawlComponentState.Ready);
					searchApi.MountApp(item.Name);
				}
				if (item.State != CrawlComponentState.Uninitialized && item.State != CrawlComponentState.DisableForRemove && item.DesiredState == CrawlComponentState.Uninitialized)
				{
					application.SearchApi.DisableCrawlComponent((uint)item.Number);
				}
				if (item.DesiredState == CrawlComponentState.Uninitialized)
				{
					searchApi.RemoveApp(item.Name, item.IndexLocation);
					item.SetState(CrawlComponentState.Uninitialized);
					continue;
				}
				if (flag && item.State != CrawlComponentState.Inactive)
				{
					searchApi.DismountApp(item.Name);
				}
				else if (!flag && item.State == CrawlComponentState.Inactive)
				{
					searchApi.MountApp(item.Name);
				}
				item.ShareTempPath();
				item.VerifyLocalStoragePath();
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(1684760371u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "synchronization of crawl component {0} for application {1} failed with exception {2}", item.Name, ((SPPersistedObject)application).DisplayName, ex5.ToString());
				if (ex == null)
				{
					ex = ex5;
				}
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private void EnsureSearchSQMTimerJob()
	{
		ULS.SendTraceTag(1394627u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Ensure Search SQM Timer Job existence");
		SearchService service = ((SPServiceInstance)this).Service as SearchService;
		SearchSQMTimerJobDefinition.EnsureJobExistence(service);
	}

	private void ThrowIfComponentsRunning()
	{
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1369225u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SPServiceApplication instance is null or it cannot be converted to SearchServiceApplication type.");
			}
			else if (GetLocalSearchComponents(searchServiceApplication).Count > 0)
			{
				ULS.SendTraceTag(1369226u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Invalid search instance unprovisioning: Application '{0}' still has one or more running search components on server '{1}'", ((SPPersistedObject)searchServiceApplication).Name, ((SPPersistedObject)((SPServiceInstance)this).Server).Name);
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Administration_InvalidSearchInstanceUnprovisioning), new object[3]
				{
					((SPPersistedObject)searchServiceApplication).Name,
					"in search service instance",
					((SPPersistedObject)((SPServiceInstance)this).Server).Name
				}));
			}
		}
	}
}
