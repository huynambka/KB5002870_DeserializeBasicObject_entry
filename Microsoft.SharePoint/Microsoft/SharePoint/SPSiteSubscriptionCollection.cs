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

namespace Microsoft.SharePoint
{
	// Token: 0x0200167E RID: 5758
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSubscriptionCollection : SPBaseCollection, IEnumerable<SPSiteSubscription>, IEnumerable
	{
		// Token: 0x0600E9D0 RID: 59856 RVA: 0x005B7EE0 File Offset: 0x005B60E0
		internal SPSiteSubscriptionCollection(SPFarm farm)
		{
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			this.m_Farm = farm;
		}

		// Token: 0x0600E9D1 RID: 59857 RVA: 0x005B7F03 File Offset: 0x005B6103
		internal SPSiteSubscriptionCollection(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				throw new ArgumentNullException("webApplication");
			}
			this.m_WebApplication = webApplication;
			this.m_Farm = webApplication.Farm;
		}

		// Token: 0x0600E9D2 RID: 59858 RVA: 0x005B7F32 File Offset: 0x005B6132
		internal SPSiteSubscriptionCollection(SPContentDatabase contentDatabase)
		{
			if (null == contentDatabase)
			{
				throw new ArgumentNullException("contentDatabase");
			}
			this.m_ContentDatabase = contentDatabase;
			this.m_Farm = contentDatabase.Farm;
		}

		// Token: 0x1700476D RID: 18285
		// (get) Token: 0x0600E9D3 RID: 59859 RVA: 0x005B7F61 File Offset: 0x005B6161
		internal override bool IsDirty
		{
			get
			{
				return !this.m_SiteSubscriptionsInitialized;
			}
		}

		// Token: 0x1700476E RID: 18286
		// (get) Token: 0x0600E9D4 RID: 59860 RVA: 0x005B7F6C File Offset: 0x005B616C
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				bool flag = false;
				this.Initialize(out flag);
				if (flag)
				{
					ULS.SendTraceTag(20460429U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling Initialize() from SPSiteSubscription::Count property.");
				}
				return this.m_SiteSubscriptionIdList.Count;
			}
		}

		// Token: 0x1700476F RID: 18287
		// (get) Token: 0x0600E9D5 RID: 59861 RVA: 0x005B7FA7 File Offset: 0x005B61A7
		private bool AttemptSingletonLookup
		{
			get
			{
				return !this.m_SiteSubscriptionsInitialized && !this.m_bSingletonLookupAttempted && this.SupportsSingletonLookups;
			}
		}

		// Token: 0x0600E9D6 RID: 59862 RVA: 0x005B7FC1 File Offset: 0x005B61C1
		private bool CachedSingletonLookupSuccess(Guid id)
		{
			return this.m_singletonLookupSubscriptionId != null && this.m_singletonLookupSubscriptionId.Value == id;
		}

		// Token: 0x17004770 RID: 18288
		public SPSiteSubscription this[Guid id]
		{
			get
			{
				if (this.AttemptSingletonLookup)
				{
					this.m_bSingletonLookupAttempted = true;
					if (this.DoesSubscriptionExist(id))
					{
						ULS.SendTraceTag(6832206U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Singleton lookup of site subscription successful. Id = {0}", new object[] { id.ToString() });
						this.m_singletonLookupSubscriptionId = new Guid?(id);
						return new SPSiteSubscription(this, id, this.m_Farm);
					}
					ULS.SendTraceTag(6832207U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Singleton lookup of site subscription failed. Id = {0}", new object[] { id.ToString() });
					return null;
				}
				else
				{
					if (this.CachedSingletonLookupSuccess(id))
					{
						return new SPSiteSubscription(this, id, this.m_Farm);
					}
					if (this.m_SiteSubscriptionsInitialized || HttpContext.Current == null)
					{
						ULS.SendTraceTag(20460432U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling Initialize() from SPSiteSubscription::this[Guid] method. HttpContext.Current is null.");
						bool flag = false;
						this.Initialize(out flag);
						SPSiteSubscription spsiteSubscription = null;
						if (this.m_SiteSubscriptionIdHashSet == null)
						{
							this.m_SiteSubscriptionIdHashSet = new HashSet<Guid>(this.m_SiteSubscriptionIdList);
						}
						if (this.m_SiteSubscriptionIdHashSet.Contains(id))
						{
							spsiteSubscription = new SPSiteSubscription(this, id, this.m_Farm);
						}
						return spsiteSubscription;
					}
					if (this.DoesSubscriptionExist(id))
					{
						ULS.SendTraceTag(20460430U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Singleton lookup of Un-cached site subscription successful. Id = {0}", new object[] { id.ToString() });
						return new SPSiteSubscription(this, id, this.m_Farm);
					}
					ULS.SendTraceTag(20460431U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Singleton lookup of Un-cached site subscription failed. Id = {0}. Skipping Initialize().", new object[] { id.ToString() });
					return null;
				}
			}
		}

		// Token: 0x0600E9D8 RID: 59864 RVA: 0x005B8180 File Offset: 0x005B6380
		public void CopyTo(SPSiteSubscription[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x0600E9D9 RID: 59865 RVA: 0x005B818A File Offset: 0x005B638A
		IEnumerator<SPSiteSubscription> IEnumerable<SPSiteSubscription>.GetEnumerator()
		{
			return base.GetTypedEnumerator<SPSiteSubscription>();
		}

		// Token: 0x0600E9DA RID: 59866 RVA: 0x005B8194 File Offset: 0x005B6394
		internal override object ItemAtIndex(int index)
		{
			bool flag = false;
			this.Initialize(out flag);
			if (flag)
			{
				ULS.SendTraceTag(20460433U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling Initialize() from SPSiteSubscription::ItemAtIndex() method.");
			}
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return new SPSiteSubscription(this, this.m_SiteSubscriptionIdList[index], this.m_Farm);
		}

		// Token: 0x0600E9DB RID: 59867 RVA: 0x005B81F4 File Offset: 0x005B63F4
		internal override void Undirty()
		{
			bool flag = false;
			this.Initialize(out flag);
			if (flag)
			{
				ULS.SendTraceTag(20460434U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Calling Initialize() from SPSiteSubscription::Undirty() method.");
			}
		}

		// Token: 0x17004771 RID: 18289
		// (get) Token: 0x0600E9DC RID: 59868 RVA: 0x005B8224 File Offset: 0x005B6424
		private bool SupportsSingletonLookups
		{
			get
			{
				SPFarm spfarm = null;
				if (null != this.m_ContentDatabase)
				{
					spfarm = this.m_ContentDatabase.Farm;
				}
				else if (null != this.m_WebApplication)
				{
					spfarm = this.m_WebApplication.Farm;
				}
				else if (null != this.m_Farm)
				{
					spfarm = this.m_Farm;
				}
				if (spfarm != null)
				{
					ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = spfarm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
					return ispsiteLookupProviderSiteSubscription != null && ispsiteLookupProviderSiteSubscription.SupportsSingletonSubscriptionLookups();
				}
				return false;
			}
		}

		// Token: 0x0600E9DD RID: 59869 RVA: 0x005B82A8 File Offset: 0x005B64A8
		private bool DoesSubscriptionExist(Guid subscriptionId)
		{
			bool flag;
			try
			{
				if (null != this.m_ContentDatabase)
				{
					flag = this.DoesSubscriptionExistInDB(subscriptionId, this.m_ContentDatabase);
				}
				else if (null != this.m_WebApplication)
				{
					flag = this.DoesSubscriptionExistInWebApplication(subscriptionId, this.m_WebApplication);
				}
				else
				{
					if (!(null != this.m_Farm))
					{
						throw new NotSupportedException();
					}
					flag = this.DoesSubscriptionExistInFarm(subscriptionId, this.m_Farm);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(6832208U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to execute the sproc for some unexpected reason. {0}", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600E9DE RID: 59870 RVA: 0x005B8354 File Offset: 0x005B6554
		private bool DoesSubscriptionExistInFarm(Guid subscriptionId, SPFarm farm)
		{
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				return ispsiteLookupProviderSiteSubscription.DoesSubscriptionExist(subscriptionId, farm.Id, null, null);
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600E9DF RID: 59871 RVA: 0x005B839C File Offset: 0x005B659C
		private bool DoesSubscriptionExistInWebApplication(Guid subscriptionId, SPWebApplication wa)
		{
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = wa.Farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				return ispsiteLookupProviderSiteSubscription.DoesSubscriptionExist(subscriptionId, wa.Farm.Id, new Guid?(wa.Id), null);
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600E9E0 RID: 59872 RVA: 0x005B83EE File Offset: 0x005B65EE
		private bool DoesSubscriptionExistInDB(Guid subscriptionId, SPContentDatabase db)
		{
			return db.DoesSubscriptionExistInDB(subscriptionId);
		}

		// Token: 0x0600E9E1 RID: 59873 RVA: 0x005B83F8 File Offset: 0x005B65F8
		private void Initialize(out bool shouldLogExpensiveQuery)
		{
			shouldLogExpensiveQuery = false;
			if (!this.m_SiteSubscriptionsInitialized)
			{
				if (null != this.m_ContentDatabase)
				{
					ULS.SendTraceTag(6832209U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Initializing a site subscription collection for content DB {0}. That's going to be a lot of work.", new object[] { this.m_ContentDatabase.Id.ToString() });
					this.InitializeCollection(this.m_ContentDatabase);
				}
				else if (null != this.m_WebApplication)
				{
					ULS.SendTraceTag(6832210U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Initializing a site subscription collection for WebApplication {0}. That's going to be a lot of work.", new object[] { this.m_WebApplication.Id.ToString() });
					this.InitializeCollection(this.m_WebApplication);
				}
				else
				{
					if (!(null != this.m_Farm))
					{
						throw new InvalidOperationException();
					}
					ULS.SendTraceTag(6832211U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Initializing a site subscription collection for entire farm. That's going to be a lot of work.");
					this.InitializeCollection(this.m_Farm);
					shouldLogExpensiveQuery = true;
				}
			}
			this.m_SiteSubscriptionsInitialized = true;
		}

		// Token: 0x0600E9E2 RID: 59874 RVA: 0x005B8504 File Offset: 0x005B6704
		private void InitializeCollection(SPContentDatabase contentDatabase)
		{
			this.AssignSiteSubscriptionIds(SPSiteSubscriptionCollection.GetSiteSubscriptionsInContentDatabase(contentDatabase, false));
		}

		// Token: 0x0600E9E3 RID: 59875 RVA: 0x005B8513 File Offset: 0x005B6713
		internal static List<Guid> GetSiteSubscriptionsInContentDatabase(SPContentDatabase contentDatabase, bool onlySubsWithFunSites)
		{
			return contentDatabase.GetSiteSubscriptionsInContentDB(onlySubsWithFunSites);
		}

		// Token: 0x0600E9E4 RID: 59876 RVA: 0x005B851C File Offset: 0x005B671C
		private void InitializeCollection(SPWebApplication webApplication)
		{
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = webApplication.Farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				this.AssignSiteSubscriptionIds(ispsiteLookupProviderSiteSubscription.GetSiteSubscriptionsInWebApplication(webApplication.Id));
				return;
			}
			this.AssignSiteSubscriptionIds(new List<Guid>());
		}

		// Token: 0x0600E9E5 RID: 59877 RVA: 0x005B8560 File Offset: 0x005B6760
		private void InitializeCollection(SPFarm farm)
		{
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				this.AssignSiteSubscriptionIds(ispsiteLookupProviderSiteSubscription.GetSiteSubscriptionsInFarm());
				return;
			}
			this.AssignSiteSubscriptionIds(new List<Guid>());
		}

		// Token: 0x0600E9E6 RID: 59878 RVA: 0x005B8599 File Offset: 0x005B6799
		private void AssignSiteSubscriptionIds(List<Guid> siteSubscriptionIdList)
		{
			this.m_SiteSubscriptionIdList = siteSubscriptionIdList;
			this.m_SiteSubscriptionIdHashSet = null;
		}

		// Token: 0x0600E9E7 RID: 59879 RVA: 0x005B85AC File Offset: 0x005B67AC
		internal long GetDiskUsed(Guid subscriptionId)
		{
			if (subscriptionId == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", new object[] { subscriptionId }), "subscriptionId");
			}
			if (!this.m_bDiskUsedInited)
			{
				this.InitializeDiskUsed();
			}
			object obj = this.htDiskUsed[subscriptionId];
			long num;
			if (obj != null && obj.GetType() == typeof(long))
			{
				num = (long)obj;
			}
			else
			{
				num = 0L;
			}
			return num;
		}

		// Token: 0x0600E9E8 RID: 59880 RVA: 0x005B8634 File Offset: 0x005B6834
		internal void InitializeDiskUsed()
		{
			if (this.m_Farm == null)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			List<Guid> diskUsedDatabases = this.m_Farm.ConfigurationDatabase.GetDiskUsedDatabases((this.m_WebApplication != null) ? new Guid?(this.m_WebApplication.Id) : null, (this.m_ContentDatabase != null) ? new Guid?(this.m_ContentDatabase.Id) : null, null);
			this.htDiskUsed = new Hashtable();
			foreach (Guid guid in diskUsedDatabases)
			{
				this.QueryContentDatabase(guid);
			}
			this.m_bDiskUsedInited = true;
		}

		// Token: 0x0600E9E9 RID: 59881 RVA: 0x005B8728 File Offset: 0x005B6928
		private void QueryContentDatabase(Guid dbId)
		{
			SPContentDatabase spcontentDatabase = this.m_Farm.GetObject(dbId) as SPContentDatabase;
			if (spcontentDatabase == null)
			{
				ULS.SendTraceTag(3552150U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database Id = {0} cannot be located.", new object[] { dbId.ToString() });
				return;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDiskUsedBySubscription(null))
			{
				using (SqlDataReader sqlDataReader = spcontentDatabase.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0))
						{
							Guid guid = sqlDataReader.GetGuid(0);
							long @int = sqlDataReader.GetInt64(1);
							object obj = this.htDiskUsed[guid];
							if (obj != null && obj.GetType() == typeof(long))
							{
								this.htDiskUsed[guid] = (long)obj + @int;
							}
							else
							{
								this.htDiskUsed[guid] = @int;
							}
						}
					}
				}
			}
		}

		// Token: 0x040092D5 RID: 37589
		private SPFarm m_Farm;

		// Token: 0x040092D6 RID: 37590
		private SPWebApplication m_WebApplication;

		// Token: 0x040092D7 RID: 37591
		private SPContentDatabase m_ContentDatabase;

		// Token: 0x040092D8 RID: 37592
		private List<Guid> m_SiteSubscriptionIdList;

		// Token: 0x040092D9 RID: 37593
		private HashSet<Guid> m_SiteSubscriptionIdHashSet;

		// Token: 0x040092DA RID: 37594
		private bool m_SiteSubscriptionsInitialized;

		// Token: 0x040092DB RID: 37595
		private bool m_bSingletonLookupAttempted;

		// Token: 0x040092DC RID: 37596
		private Guid? m_singletonLookupSubscriptionId;

		// Token: 0x040092DD RID: 37597
		private Hashtable htDiskUsed;

		// Token: 0x040092DE RID: 37598
		private bool m_bDiskUsedInited;

		// Token: 0x0200167F RID: 5759
		private enum SDUFields
		{
			// Token: 0x040092E0 RID: 37600
			Min,
			// Token: 0x040092E1 RID: 37601
			SubscriptionId = 0,
			// Token: 0x040092E2 RID: 37602
			DiskUsed,
			// Token: 0x040092E3 RID: 37603
			Max
		}
	}
}
