using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.SharedService;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class CacheInvalidationStateTracker
{
	private const string SpGetCacheInvalidationCountersWithCount = "proc_ar_GetCacheInvalidationCountersWithCount";

	private const string ColNameMetadataObjectTypeName = "MetadataObjectType";

	private const string ColNameObjectCacheCounter = "ObjectCacheCounter";

	private const string ColNameRelationshipCacheCounter = "RelationshipCacheCounter";

	private static object syncRoot = new object();

	private static CacheInvalidationStateTracker instance;

	private Timer cacheInvalidationTimer;

	private ApplicationRegistryServiceApplicationProxy applicationProxy;

	private Type[] metadataObjectType;

	private int[] objectCacheCounter;

	private int[] relationshipCacheCounter;

	public static CacheInvalidationStateTracker Instance
	{
		get
		{
			if (instance == null || instance.cacheInvalidationTimer == null)
			{
				lock (syncRoot)
				{
					if (instance == null)
					{
						instance = new CacheInvalidationStateTracker();
					}
					if (instance.cacheInvalidationTimer == null)
					{
						instance.applicationProxy = SqlSessionProvider.Instance().TryGetCurrentProxy();
						if ((SPPersistedObject)(object)instance.applicationProxy != (SPPersistedObject)null)
						{
							instance.cacheInvalidationTimer = new Timer(instance.CheckStatus, null, 60000, 60000);
						}
						else if (PortalLog.ShouldLog(PortalLogLevel.Unexpected, ULSCat.msoulscat_SPS_BusinessData))
						{
							PortalLog.LogStringTag(1731492406u, ULSCat.msoulscat_SPS_BusinessData, "Cache invalidation doesn't have a proxy, so no timer will be created. Call stack: " + new StackTrace());
						}
					}
				}
			}
			return instance;
		}
	}

	public ApplicationRegistryServiceApplicationProxy ApplicationProxy
	{
		get
		{
			return applicationProxy;
		}
		set
		{
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("value");
			}
			lock (syncRoot)
			{
				applicationProxy = value;
				metadataObjectType = null;
				objectCacheCounter = null;
				relationshipCacheCounter = null;
				CheckStatus(null);
			}
		}
	}

	private SqlSession SqlSession => ApplicationProxy.SqlSession;

	private CacheInvalidationStateTracker()
	{
	}

	public void CheckStatus(object stateInfo)
	{
		if ((SPPersistedObject)(object)ApplicationProxy == (SPPersistedObject)null)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(926507636u, ULSCat.msoulscat_SPS_BusinessData, "Skipping cache invalidation job because of null ServerContext in AppDomain '" + AppDomain.CurrentDomain.FriendlyName + "' ");
			}
			ULSEvent.eventSpsBdcMetadataException.Send(AppDomain.CurrentDomain.FriendlyName, "Cache invalidation job has no server context.");
			return;
		}
		lock (syncRoot)
		{
			try
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(926507638u, ULSCat.msoulscat_SPS_BusinessData, "Initiating BDC Cache Invalidation Check in AppDomain '" + AppDomain.CurrentDomain.FriendlyName + "' ");
					if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(926507639u, ULSCat.msoulscat_SPS_BusinessData, "Cache Invalidation Check sourced from: " + Environment.StackTrace);
					}
				}
				SqlCommand sqlCommand = new SqlCommand("proc_ar_GetCacheInvalidationCountersWithCount");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlDataReader sqlDataReader = null;
				bool flag = metadataObjectType == null;
				try
				{
					sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
					sqlDataReader.Read();
					if (flag)
					{
						metadataObjectType = new Type[(int)sqlDataReader[0]];
						objectCacheCounter = new int[(int)sqlDataReader[0]];
						relationshipCacheCounter = new int[(int)sqlDataReader[0]];
					}
					sqlDataReader.NextResult();
					int num = 0;
					while (sqlDataReader.Read())
					{
						if (flag)
						{
							metadataObjectType[num] = Type.GetType((string)sqlDataReader["MetadataObjectType"], throwOnError: true);
							objectCacheCounter[num] = (int)sqlDataReader["ObjectCacheCounter"];
							relationshipCacheCounter[num] = (int)sqlDataReader["RelationshipCacheCounter"];
						}
						else
						{
							if (objectCacheCounter[num] != (int)sqlDataReader["ObjectCacheCounter"])
							{
								ClearObjectCache(metadataObjectType[num]);
							}
							if (relationshipCacheCounter[num] != (int)sqlDataReader["RelationshipCacheCounter"])
							{
								ClearRelationshipCache(metadataObjectType[num]);
							}
							objectCacheCounter[num] = (int)sqlDataReader["ObjectCacheCounter"];
							relationshipCacheCounter[num] = (int)sqlDataReader["RelationshipCacheCounter"];
						}
						num = checked(num + 1);
					}
				}
				finally
				{
					sqlDataReader?.Close();
				}
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(926507640u, ULSCat.msoulscat_SPS_BusinessData, "Completed BDC Cache Invalidation Check in AppDomain '" + AppDomain.CurrentDomain.FriendlyName + "'");
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(930642532u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "SQLException while Executing the cache invalidation simple timer job. We will not abort the job, and will retry in 60 seconds: " + ex.ToString());
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(959541604u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "InvalidOperationException while Executing the cache invalidation simple timer job. We will not abort the job, and will retry in 60 seconds: " + ex2.ToString());
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(930114678u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "An exception occured while Executing the cache invalidation simple timer job: " + ex3.ToString());
				ULS.ShipAssertTag(930114679u, ULSCat.msoulscat_SPS_BusinessData, false, "An exception occured while Executing the cache invalidation simple timer job: " + ex3.ToString());
				ULS.FlushTrace();
				try
				{
					ClearRelationshipCache(typeof(LobSystem));
					ClearRelationshipCache(typeof(LobSystemInstance));
					ClearRelationshipCache(typeof(DataClass));
					ClearRelationshipCache(typeof(Entity));
					ClearRelationshipCache(typeof(Identifier));
					ClearRelationshipCache(typeof(Method));
					ClearRelationshipCache(typeof(FilterDescriptor));
					ClearRelationshipCache(typeof(MethodInstance));
					ClearRelationshipCache(typeof(Parameter));
					ClearRelationshipCache(typeof(TypeDescriptor));
					ClearRelationshipCache(typeof(Association));
					ClearRelationshipCache(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action));
					ClearRelationshipCache(typeof(ActionParameter));
					ClearObjectCache(typeof(MetadataObject));
					ClearObjectCache(typeof(AccessControlledMetadataObject));
					ClearObjectCache(typeof(LobSystem));
					ClearObjectCache(typeof(LobSystemInstance));
					ClearObjectCache(typeof(DataClass));
					ClearObjectCache(typeof(Entity));
					ClearObjectCache(typeof(Identifier));
					ClearObjectCache(typeof(Method));
					ClearObjectCache(typeof(FilterDescriptor));
					ClearObjectCache(typeof(MethodInstance));
					ClearObjectCache(typeof(Parameter));
					ClearObjectCache(typeof(TypeDescriptor));
					ClearObjectCache(typeof(Association));
					ClearObjectCache(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action));
					ClearObjectCache(typeof(ActionParameter));
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(930114680u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "An exception occured while invalidating cache because of an exception that occured while testing whether invalidation was required: ");
					ULS.SendTraceTag(930114681u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.ToString());
					ULS.FlushTrace();
				}
			}
		}
	}

	private void ClearObjectCache(Type metadataObjectType)
	{
		if (metadataObjectType.Equals(typeof(LobSystem)))
		{
			MaterializerFactory.CreateLobSystemMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507824u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(LobSystemInstance)))
		{
			MaterializerFactory.CreateLobSystemInstanceMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507825u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(DataClass)))
		{
			MaterializerFactory.CreateDataClassMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507826u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(Entity)))
		{
			MaterializerFactory.CreateEntityMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507827u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(Identifier)))
		{
			MaterializerFactory.CreateIdentifierMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507828u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(Method)))
		{
			MaterializerFactory.CreateMethodMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507829u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(MethodInstance)))
		{
			MaterializerFactory.CreateMethodInstanceMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507830u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(FilterDescriptor)))
		{
			MaterializerFactory.CreateFilterDescriptorMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507831u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(Parameter)))
		{
			MaterializerFactory.CreateParameterMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507832u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(TypeDescriptor)))
		{
			MaterializerFactory.CreateTypeDescriptorMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507833u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action)))
		{
			MaterializerFactory.CreateActionMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507873u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(ActionParameter)))
		{
			MaterializerFactory.CreateActionParameterMaterializer().InvalidateCachedObjects();
			PortalLog.LogStringTag(926507874u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(AccessControlledMetadataObject)))
		{
			MaterializerFactory.CreateAccessControlListMaterializer().InvalidateCache();
			PortalLog.LogStringTag(926507875u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else if (metadataObjectType.Equals(typeof(Association)))
		{
			MaterializerFactory.CreateAssociationMaterializer().InvalidateCache();
			PortalLog.LogStringTag(926507876u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Object cache");
		}
		else
		{
			if (!metadataObjectType.Equals(typeof(MetadataObject)))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8995), new object[1] { metadataObjectType.Name }));
			}
			MaterializerFactory.CreatePropertyMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507877u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Property cache");
		}
		BdcEventBroker.Instance.NotifyObjectCacheInvalidation(metadataObjectType);
	}

	private void ClearRelationshipCache(Type metadataObjectType)
	{
		if (metadataObjectType.Equals(typeof(LobSystem)))
		{
			MaterializerFactory.CreateLobSystemMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507878u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(LobSystemInstance)))
		{
			MaterializerFactory.CreateLobSystemInstanceMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507879u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(DataClass)))
		{
			MaterializerFactory.CreateDataClassMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507880u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(Entity)))
		{
			MaterializerFactory.CreateEntityMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507881u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(Identifier)))
		{
			MaterializerFactory.CreateIdentifierMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507882u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(Method)))
		{
			MaterializerFactory.CreateMethodMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507883u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(MethodInstance)))
		{
			MaterializerFactory.CreateMethodInstanceMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507884u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(FilterDescriptor)))
		{
			MaterializerFactory.CreateFilterDescriptorMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507885u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(Parameter)))
		{
			MaterializerFactory.CreateParameterMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507886u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(TypeDescriptor)))
		{
			MaterializerFactory.CreateTypeDescriptorMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507887u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action)))
		{
			MaterializerFactory.CreateActionMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507888u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else if (metadataObjectType.Equals(typeof(ActionParameter)))
		{
			MaterializerFactory.CreateActionParameterMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507889u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		else
		{
			if (!metadataObjectType.Equals(typeof(Association)))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8996), new object[1] { metadataObjectType.Name }));
			}
			MaterializerFactory.CreateAssociationMaterializer().InvalidateCachedRelationships();
			PortalLog.LogStringTag(926507890u, ULSCat.msoulscat_SPS_BusinessData, "Cleared " + metadataObjectType.Name + " Relationship cache");
		}
		BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(metadataObjectType);
	}
}
