using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("E4CCCDDF-F320-479F-9EFD-588F4EC91C84")]
[Obsolete("This class is obsolete now. Please use SearchServiceApplication and SearchServiceApplicationProxy instead.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchContext
{
	private ServerContext serverContext;

	private SPServiceContext serviceContext;

	private SearchServiceApplication searchApplication;

	private string name;

	private ConsumerCollection consumers;

	public static SearchContext Current => GetContext(SPServiceContext.Current, cached: true);

	[Obsolete("This property is deprecated.")]
	public ServerContext ServerContext => serverContext;

	internal SPServiceContext ServiceContext => serviceContext;

	public string Name
	{
		get
		{
			if (!((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null))
			{
				return searchApplication.ApplicationName;
			}
			return name;
		}
	}

	public bool DiacriticSensitive
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
			}
			return searchApplication.DiacriticSensitive;
		}
	}

	public bool QueryLoggingEnabled
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
			}
			return searchApplication.QueryLoggingEnabled;
		}
	}

	public string AlertNotificationFormat
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
			}
			return searchApplication.AlertNotificationFormat;
		}
	}

	public int AlertNotificationQuota
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
			}
			return searchApplication.AlertNotificationQuota;
		}
	}

	internal string ApplicationName => Name;

	internal string DisplayName
	{
		get
		{
			if (!((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null))
			{
				return ((SPPersistedObject)SearchApplication).Name;
			}
			return name;
		}
	}

	internal bool IsConfigurationOnline
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			ULS.SendTraceTag(1684747060u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "IsConfigurationOnline: Search application '{0}' status is '{1}'. Search application database status is '{2}'.", ((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null) ? "none" : ((SPPersistedObject)SearchApplication).Name, ((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null) ? "none" : ((object)((SPPersistedObject)SearchApplication).Status).ToString(), ((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null || (SPPersistedObject)(object)SearchApplication.SearchAdminDatabase == (SPPersistedObject)null) ? "none" : ((object)((SPPersistedObject)SearchApplication.SearchAdminDatabase).Status).ToString());
			if ((SPPersistedObject)(object)SearchApplication != (SPPersistedObject)null && (int)((SPPersistedObject)SearchApplication).Status == 0 && (SPPersistedObject)(object)SearchApplication.SearchAdminDatabase != (SPPersistedObject)null && (int)((SPPersistedObject)SearchApplication.SearchAdminDatabase).Status == 0)
			{
				return true;
			}
			return false;
		}
	}

	public SearchServiceApplication SearchApplication => searchApplication;

	internal SearchAdminDatabase SearchAdminDatabase
	{
		get
		{
			if (!((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null))
			{
				return searchApplication.SearchAdminDatabase;
			}
			return null;
		}
	}

	internal ConsumerCollection Consumers
	{
		get
		{
			if (consumers == null)
			{
				consumers = new ConsumerCollection(new Scopes(searchApplication));
			}
			return consumers;
		}
	}

	public static SearchContext GetCurrent(bool cached)
	{
		return GetContext(SPServiceContext.Current, cached);
	}

	[Obsolete("This method is deprecated. Use GetContext(SearchServiceApplication app).")]
	public static SearchContext GetContext(ServerContext serverContext)
	{
		return GetContext(serverContext, cached: true);
	}

	public static SearchContext GetContext(SPSite site)
	{
		return GetContext(site, cached: true);
	}

	public static SearchContext GetContext(string searchApplicationName)
	{
		return new SearchContext(searchApplicationName);
	}

	public static SearchContext GetContext(SearchServiceApplication searchApplication)
	{
		return GetContext(searchApplication, cached: true);
	}

	public void Reset(bool disableAlerts)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
		}
		searchApplication.Reset(disableAlerts);
	}

	public void UpdateDiacriticSensitive(bool diacriticSensitive)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
		}
		searchApplication.DiacriticSensitive = diacriticSensitive;
		((SPPersistedObject)searchApplication).Update();
	}

	public void UpdateQueryLoggingEnabled(bool enableQueryLogging)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
		}
		searchApplication.QueryLoggingEnabled = enableQueryLogging;
		((SPPersistedObject)searchApplication).Update();
	}

	public void UpdateAlertNotificationFormat(string alertNotificationFormat)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
		}
		searchApplication.AlertNotificationFormat = alertNotificationFormat;
		((SPPersistedObject)searchApplication).Update();
	}

	public void UpdateAlertNotificationQuota(int alertNotificationQuota)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
		}
		searchApplication.AlertNotificationQuota = alertNotificationQuota;
		((SPPersistedObject)searchApplication).Update();
	}

	internal static SearchContext GetContext(SPSite site, bool cached)
	{
		SearchContext context = GetContext(SPServiceContext.GetContext(site), cached);
		if ((SPPersistedObject)(object)context.SearchApplication == (SPPersistedObject)null)
		{
			context = GetContext(ServerContext.GetContext(site), cached);
		}
		context.serverContext = ServerContext.GetContext(site);
		return context;
	}

	internal static SearchContext GetContext(SPServiceContext serviceContext, bool cached)
	{
		if (serviceContext == (SPServiceContext)null)
		{
			return null;
		}
		return new SearchContext(serviceContext, cached);
	}

	[Obsolete("This method is deprecated. Use GetContext(SearchServiceApplication app).")]
	internal static SearchContext GetContext(ServerContext serverContext, bool cached)
	{
		return GetContext(serverContext.ServiceContext, cached);
	}

	public static SearchContext GetContext(SearchServiceApplication searchApplication, bool cached)
	{
		return new SearchContext(searchApplication, cached);
	}

	private SearchContext(SearchServiceApplication searchApp, bool cached)
	{
		searchApplication = searchApp;
		if (!cached && (SPPersistedObject)(object)searchApplication != (SPPersistedObject)null)
		{
			searchApplication = ((SPPersistedObject)searchApplication).Clone() as SearchServiceApplication;
		}
	}

	private SearchContext(SPServiceContext serviceContext, bool cached)
	{
		this.serviceContext = serviceContext;
		SPServiceApplicationProxy defaultProxy = serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
		SearchServiceApplicationProxy searchServiceApplicationProxy = defaultProxy as SearchServiceApplicationProxy;
		if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
		{
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
			{
				SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
				if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null && ((SPServiceApplication)searchServiceApplication).IsConnected((SPServiceApplicationProxy)(object)searchServiceApplicationProxy))
				{
					searchApplication = searchServiceApplication;
				}
			}
		}
		if (!cached && (SPPersistedObject)(object)searchApplication != (SPPersistedObject)null)
		{
			searchApplication = ((SPPersistedObject)searchApplication).Clone() as SearchServiceApplication;
		}
	}

	private SearchContext(string searchApplicationName)
	{
		if (searchApplicationName == null || searchApplicationName.Trim().Length == 0)
		{
			throw new ArgumentNullException("searchApplicationName");
		}
		searchApplication = SearchServiceApplication.GetApplicationByName(searchApplicationName, cached: true);
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			name = searchApplicationName;
		}
	}
}
