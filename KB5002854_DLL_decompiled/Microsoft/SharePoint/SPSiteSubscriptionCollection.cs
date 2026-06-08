using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSubscriptionCollection : SPBaseCollection, IEnumerable<SPSiteSubscription>, IEnumerable
{
	private enum SDUFields
	{
		Min = 0,
		SubscriptionId = 0,
		DiskUsed = 1,
		Max = 2
	}

	private SPFarm m_Farm;

	private SPWebApplication m_WebApplication;

	private SPContentDatabase m_ContentDatabase;

	private List<Guid> m_SiteSubscriptionIdList;

	private HashSet<Guid> m_SiteSubscriptionIdHashSet;

	private bool m_SiteSubscriptionsInitialized;

	private bool m_bSingletonLookupAttempted;

	private Guid? m_singletonLookupSubscriptionId;

	private Hashtable htDiskUsed;

	private bool m_bDiskUsedInited;

	internal override bool IsDirty => !m_SiteSubscriptionsInitialized;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			bool shouldLogExpensiveQuery = false;
			Initialize(out shouldLogExpensiveQuery);
			if (shouldLogExpensiveQuery)
			{
				ULS.SendTraceTag(20460429u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling Initialize() from SPSiteSubscription::Count property.");
			}
			return m_SiteSubscriptionIdList.Count;
		}
	}

	private bool AttemptSingletonLookup
	{
		get
		{
			if (!m_SiteSubscriptionsInitialized && !m_bSingletonLookupAttempted)
			{
				return SupportsSingletonLookups;
			}
			return false;
		}
	}

	public SPSiteSubscription this[Guid id]
	{
		get
		{
			if (AttemptSingletonLookup)
			{
				m_bSingletonLookupAttempted = true;
				if (DoesSubscriptionExist(id))
				{
					ULS.SendTraceTag(6832206u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Singleton lookup of site subscription successful. Id = {0}", id.ToString());
					m_singletonLookupSubscriptionId = id;
					return new SPSiteSubscription(this, id, m_Farm);
				}
				ULS.SendTraceTag(6832207u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Singleton lookup of site subscription failed. Id = {0}", id.ToString());
				return null;
			}
			if (CachedSingletonLookupSuccess(id))
			{
				return new SPSiteSubscription(this, id, m_Farm);
			}
			if (!m_SiteSubscriptionsInitialized && HttpContext.Current != null)
			{
				if (DoesSubscriptionExist(id))
				{
					ULS.SendTraceTag(20460430u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Singleton lookup of Un-cached site subscription successful. Id = {0}", id.ToString());
					return new SPSiteSubscription(this, id, m_Farm);
				}
				ULS.SendTraceTag(20460431u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Singleton lookup of Un-cached site subscription failed. Id = {0}. Skipping Initialize().", id.ToString());
				return null;
			}
			ULS.SendTraceTag(20460432u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling Initialize() from SPSiteSubscription::this[Guid] method. HttpContext.Current is null.");
			bool shouldLogExpensiveQuery = false;
			Initialize(out shouldLogExpensiveQuery);
			SPSiteSubscription result = null;
			if (m_SiteSubscriptionIdHashSet == null)
			{
				m_SiteSubscriptionIdHashSet = new HashSet<Guid>(m_SiteSubscriptionIdList);
			}
			if (m_SiteSubscriptionIdHashSet.Contains(id))
			{
				result = new SPSiteSubscription(this, id, m_Farm);
			}
			return result;
		}
	}

	private bool SupportsSingletonLookups
	{
		get
		{
			SPFarm sPFarm = null;
			if (null != m_ContentDatabase)
			{
				sPFarm = m_ContentDatabase.Farm;
			}
			else if (null != m_WebApplication)
			{
				sPFarm = m_WebApplication.Farm;
			}
			else if (null != m_Farm)
			{
				sPFarm = m_Farm;
			}
			if (sPFarm != null)
			{
				if (sPFarm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)
				{
					return iSPSiteLookupProviderSiteSubscription.SupportsSingletonSubscriptionLookups();
				}
				return false;
			}
			return false;
		}
	}

	internal SPSiteSubscriptionCollection(SPFarm farm)
	{
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		m_Farm = farm;
	}

	internal SPSiteSubscriptionCollection(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		m_WebApplication = webApplication;
		m_Farm = webApplication.Farm;
	}

	internal SPSiteSubscriptionCollection(SPContentDatabase contentDatabase)
	{
		if (null == contentDatabase)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		m_ContentDatabase = contentDatabase;
		m_Farm = contentDatabase.Farm;
	}

	private bool CachedSingletonLookupSuccess(Guid id)
	{
		if (m_singletonLookupSubscriptionId.HasValue)
		{
			return m_singletonLookupSubscriptionId.Value == id;
		}
		return false;
	}

	public void CopyTo(SPSiteSubscription[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	IEnumerator<SPSiteSubscription> IEnumerable<SPSiteSubscription>.GetEnumerator()
	{
		return GetTypedEnumerator<SPSiteSubscription>();
	}

	internal override object ItemAtIndex(int index)
	{
		bool shouldLogExpensiveQuery = false;
		Initialize(out shouldLogExpensiveQuery);
		if (shouldLogExpensiveQuery)
		{
			ULS.SendTraceTag(20460433u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling Initialize() from SPSiteSubscription::ItemAtIndex() method.");
		}
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		return new SPSiteSubscription(this, m_SiteSubscriptionIdList[index], m_Farm);
	}

	internal override void Undirty()
	{
		bool shouldLogExpensiveQuery = false;
		Initialize(out shouldLogExpensiveQuery);
		if (shouldLogExpensiveQuery)
		{
			ULS.SendTraceTag(20460434u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling Initialize() from SPSiteSubscription::Undirty() method.");
		}
	}

	private bool DoesSubscriptionExist(Guid subscriptionId)
	{
		try
		{
			if (null != m_ContentDatabase)
			{
				return DoesSubscriptionExistInDB(subscriptionId, m_ContentDatabase);
			}
			if (null != m_WebApplication)
			{
				return DoesSubscriptionExistInWebApplication(subscriptionId, m_WebApplication);
			}
			if (null != m_Farm)
			{
				return DoesSubscriptionExistInFarm(subscriptionId, m_Farm);
			}
			throw new NotSupportedException();
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(6832208u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to execute the sproc for some unexpected reason. {0}", ex.ToString());
			return false;
		}
	}

	private bool DoesSubscriptionExistInFarm(Guid subscriptionId, SPFarm farm)
	{
		if (farm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)
		{
			return iSPSiteLookupProviderSiteSubscription.DoesSubscriptionExist(subscriptionId, farm.Id, null, null);
		}
		throw new NotSupportedException();
	}

	private bool DoesSubscriptionExistInWebApplication(Guid subscriptionId, SPWebApplication wa)
	{
		if (wa.Farm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)
		{
			return iSPSiteLookupProviderSiteSubscription.DoesSubscriptionExist(subscriptionId, wa.Farm.Id, wa.Id, null);
		}
		throw new NotSupportedException();
	}

	private bool DoesSubscriptionExistInDB(Guid subscriptionId, SPContentDatabase db)
	{
		return db.DoesSubscriptionExistInDB(subscriptionId);
	}

	private void Initialize(out bool shouldLogExpensiveQuery)
	{
		shouldLogExpensiveQuery = false;
		if (!m_SiteSubscriptionsInitialized)
		{
			if (null != m_ContentDatabase)
			{
				ULS.SendTraceTag(6832209u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Initializing a site subscription collection for content DB {0}. That's going to be a lot of work.", m_ContentDatabase.Id.ToString());
				InitializeCollection(m_ContentDatabase);
			}
			else if (null != m_WebApplication)
			{
				ULS.SendTraceTag(6832210u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Initializing a site subscription collection for WebApplication {0}. That's going to be a lot of work.", m_WebApplication.Id.ToString());
				InitializeCollection(m_WebApplication);
			}
			else
			{
				if (!(null != m_Farm))
				{
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(6832211u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Initializing a site subscription collection for entire farm. That's going to be a lot of work.");
				InitializeCollection(m_Farm);
				shouldLogExpensiveQuery = true;
			}
		}
		m_SiteSubscriptionsInitialized = true;
	}

	private void InitializeCollection(SPContentDatabase contentDatabase)
	{
		AssignSiteSubscriptionIds(GetSiteSubscriptionsInContentDatabase(contentDatabase, onlySubsWithFunSites: false));
	}

	internal static List<Guid> GetSiteSubscriptionsInContentDatabase(SPContentDatabase contentDatabase, bool onlySubsWithFunSites)
	{
		return contentDatabase.GetSiteSubscriptionsInContentDB(onlySubsWithFunSites);
	}

	private void InitializeCollection(SPWebApplication webApplication)
	{
		if (webApplication.Farm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)
		{
			AssignSiteSubscriptionIds(iSPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInWebApplication(webApplication.Id));
		}
		else
		{
			AssignSiteSubscriptionIds(new List<Guid>());
		}
	}

	private void InitializeCollection(SPFarm farm)
	{
		if (farm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)
		{
			AssignSiteSubscriptionIds(iSPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInFarm());
		}
		else
		{
			AssignSiteSubscriptionIds(new List<Guid>());
		}
	}

	private void AssignSiteSubscriptionIds(List<Guid> siteSubscriptionIdList)
	{
		m_SiteSubscriptionIdList = siteSubscriptionIdList;
		m_SiteSubscriptionIdHashSet = null;
	}

	internal long GetDiskUsed(Guid subscriptionId)
	{
		if (subscriptionId == Guid.Empty)
		{
			throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", subscriptionId), "subscriptionId");
		}
		if (!m_bDiskUsedInited)
		{
			InitializeDiskUsed();
		}
		object obj = htDiskUsed[subscriptionId];
		if (obj != null && obj.GetType() == typeof(long))
		{
			return (long)obj;
		}
		return 0L;
	}

	internal void InitializeDiskUsed()
	{
		if (m_Farm == null)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		List<Guid> diskUsedDatabases = m_Farm.ConfigurationDatabase.GetDiskUsedDatabases((m_WebApplication != null) ? new Guid?(m_WebApplication.Id) : ((Guid?)null), (m_ContentDatabase != null) ? new Guid?(m_ContentDatabase.Id) : ((Guid?)null), null);
		htDiskUsed = new Hashtable();
		foreach (Guid item in diskUsedDatabases)
		{
			QueryContentDatabase(item);
		}
		m_bDiskUsedInited = true;
	}

	private void QueryContentDatabase(Guid dbId)
	{
		SPContentDatabase sPContentDatabase = m_Farm.GetObject(dbId) as SPContentDatabase;
		if (sPContentDatabase == null)
		{
			ULS.SendTraceTag(3552150u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database Id = {0} cannot be located.", dbId.ToString());
			return;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDiskUsedBySubscription(null);
		using SqlDataReader sqlDataReader = sPContentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			if (!sqlDataReader.IsDBNull(0))
			{
				Guid guid = sqlDataReader.GetGuid(0);
				long @int = sqlDataReader.GetInt64(1);
				object obj = htDiskUsed[guid];
				if (obj != null && obj.GetType() == typeof(long))
				{
					htDiskUsed[guid] = (long)obj + @int;
				}
				else
				{
					htDiskUsed[guid] = @int;
				}
			}
		}
	}
}
