using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal abstract class AbstractMaterializer : IMetadataObjectMaterializer
{
	private const string SpBumpCacheInvalidationCounter = "proc_ar_BumpCacheInvalidationCounter";

	private const int LockTimeout = 100000;

	internal static string dbConnString;

	internal static int dbgMaterializationSleepTime;

	private IDictionary<uint, MetadataObject> cache;

	private ReaderWriterLock rwLock;

	private uint cacheInvalidateStamp;

	public virtual uint CacheInvalidationStamp => cacheInvalidateStamp;

	protected abstract int MaxObjectCount { get; }

	static AbstractMaterializer()
	{
	}

	protected AbstractMaterializer()
	{
		cache = new Dictionary<uint, MetadataObject>();
		rwLock = new ReaderWriterLock();
		cacheInvalidateStamp = 0u;
	}

	public virtual void InvalidateCachedRelationships()
	{
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987170u, ULSCat.msoulscat_SPS_BusinessData, "Invalidating Cached Relationships for {0}", CreateShell().GetType().Name);
		}
		checked
		{
			if (cacheInvalidateStamp < uint.MaxValue)
			{
				cacheInvalidateStamp++;
			}
			else
			{
				cacheInvalidateStamp = 0u;
			}
		}
	}

	public virtual void InvalidateCachedObjects()
	{
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987171u, ULSCat.msoulscat_SPS_BusinessData, "Clearing cached {0} Metadata objects", CreateShell().GetType().Name);
		}
		LockCookie? lockCookie = AcquireCacheWriteLock();
		cache.Clear();
		ReleaseCacheWriteLock(lockCookie);
	}

	public virtual void InvalidateCache()
	{
		InvalidateCachedObjects();
		InvalidateCachedRelationships();
	}

	public virtual MetadataObject GetById(uint id)
	{
		AcquireCacheReadLock();
		try
		{
			return GetByIdInternal(id);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	internal static void DistributedCacheInvalidate()
	{
		DistributedCacheInvalidate(typeof(LobSystem), objectCache: false);
		DistributedCacheInvalidate(typeof(LobSystemInstance), objectCache: false);
		DistributedCacheInvalidate(typeof(DataClass), objectCache: false);
		DistributedCacheInvalidate(typeof(Entity), objectCache: false);
		DistributedCacheInvalidate(typeof(Identifier), objectCache: false);
		DistributedCacheInvalidate(typeof(Method), objectCache: false);
		DistributedCacheInvalidate(typeof(FilterDescriptor), objectCache: false);
		DistributedCacheInvalidate(typeof(MethodInstance), objectCache: false);
		DistributedCacheInvalidate(typeof(Parameter), objectCache: false);
		DistributedCacheInvalidate(typeof(TypeDescriptor), objectCache: false);
		DistributedCacheInvalidate(typeof(Association), objectCache: false);
		DistributedCacheInvalidate(typeof(System.Action), objectCache: false);
		DistributedCacheInvalidate(typeof(ActionParameter), objectCache: false);
		DistributedCacheInvalidate(typeof(MetadataObject), objectCache: true);
		DistributedCacheInvalidate(typeof(AccessControlledMetadataObject), objectCache: true);
		DistributedCacheInvalidate(typeof(LobSystem), objectCache: true);
		DistributedCacheInvalidate(typeof(LobSystemInstance), objectCache: true);
		DistributedCacheInvalidate(typeof(DataClass), objectCache: true);
		DistributedCacheInvalidate(typeof(Entity), objectCache: true);
		DistributedCacheInvalidate(typeof(Identifier), objectCache: true);
		DistributedCacheInvalidate(typeof(Method), objectCache: true);
		DistributedCacheInvalidate(typeof(FilterDescriptor), objectCache: true);
		DistributedCacheInvalidate(typeof(MethodInstance), objectCache: true);
		DistributedCacheInvalidate(typeof(Parameter), objectCache: true);
		DistributedCacheInvalidate(typeof(TypeDescriptor), objectCache: true);
		DistributedCacheInvalidate(typeof(Association), objectCache: true);
		DistributedCacheInvalidate(typeof(System.Action), objectCache: true);
		DistributedCacheInvalidate(typeof(ActionParameter), objectCache: true);
	}

	internal static void DistributedCacheInvalidate(Type metadataObjectType, bool objectCache)
	{
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987172u, ULSCat.msoulscat_SPS_BusinessData, "Request Received to invalidate " + (objectCache ? "object cache" : "relationship cache") + " for " + metadataObjectType.FullName);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_BumpCacheInvalidationCounter");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectType", metadataObjectType.FullName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@ObjectCache", objectCache ? 1 : 0);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		CacheInvalidationStateTracker.Instance.CheckStatus(null);
	}

	protected virtual bool SetById(uint id, MetadataObject o)
	{
		if (o != null && o.IsCached && !cache.ContainsKey(id))
		{
			LockCookie? lockCookie = AcquireCacheWriteLock();
			try
			{
				if (!cache.ContainsKey(id))
				{
					if (cache.Count < MaxObjectCount)
					{
						cache[id] = o;
						if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
						{
							PortalLog.LogStringTag(925987173u, ULSCat.msoulscat_SPS_BusinessData, "Added {0} with Id '{1}' to cache", o.GetType().Name, o.Id);
						}
						return true;
					}
					throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8567), new object[2]
					{
						MaxObjectCount,
						CreateShell().GetType().Name
					}), CreateShell().GetType(), MaxObjectCount);
				}
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987174u, ULSCat.msoulscat_SPS_BusinessData, "Not caching materialized {0} with Id '{1}'; a parallel thread already added it", o.GetType().Name, o.Id);
				}
				return false;
			}
			finally
			{
				ReleaseCacheWriteLock(lockCookie);
			}
		}
		return false;
	}

	protected virtual bool IsCachedById(uint id)
	{
		return cache.ContainsKey(id);
	}

	protected virtual MetadataObject GetByIdInternal(uint id)
	{
		if (id > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("Max Id for MetadataObjects is '" + int.MaxValue + "'");
		}
		if (IsCachedById(id))
		{
			MetadataObject result = cache[id];
			PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData);
			return result;
		}
		SqlCommand sqlCommand = new SqlCommand(GetLoadByIdStoredProcName());
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				MetadataObject metadataObject = CreateShell();
				if ((int)sqlDataReader[0] < 1)
				{
					throw new InvalidMetadataObjectException(metadataObject, "Id");
				}
				Convert.ToUInt32((int)sqlDataReader[0]);
				GetBuilder().MaterializeInto(metadataObject, sqlDataReader);
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987175u, ULSCat.msoulscat_SPS_BusinessData, "Materialized {0} with Id '{1}' from database", metadataObject.GetType().Name, metadataObject.Id);
				}
				if (metadataObject.IsCached)
				{
					if (SetById(id, metadataObject))
					{
						return metadataObject;
					}
					return GetByIdInternal(id);
				}
				return metadataObject;
			}
			throw new MetadataObjectNotFoundException(CreateShell().GetType(), "Id=" + id);
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	protected virtual bool TryGetByIdInternal(uint id)
	{
		if (id > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("id", "Max Id for MetadataObjects is '" + int.MaxValue + "'");
		}
		if (IsCachedById(id))
		{
			return true;
		}
		SqlCommand sqlCommand = new SqlCommand(GetLoadByIdStoredProcName());
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				MetadataObject metadataObject = CreateShell();
				if ((int)sqlDataReader[0] < 1)
				{
					throw new InvalidMetadataObjectException(metadataObject, "Id");
				}
				Convert.ToUInt32((int)sqlDataReader[0]);
				GetBuilder().MaterializeInto(metadataObject, sqlDataReader);
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987176u, ULSCat.msoulscat_SPS_BusinessData, "Materialized {0} with Id '{1}' from database", metadataObject.GetType().Name, metadataObject.Id);
				}
				SetById(id, metadataObject);
				return true;
			}
			return false;
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	protected virtual void ProcessRecordSet(uint[] metadataObjectIds, SqlDataReader sqlReader)
	{
		if (metadataObjectIds.Length == 0)
		{
			return;
		}
		AcquireCacheReadLock();
		try
		{
			uint num = 0u;
			while (sqlReader.Read())
			{
				if ((int)sqlReader["Id"] < 1)
				{
					throw new InvalidMetadataObjectException(CreateShell(), "Id");
				}
				uint num2 = Convert.ToUInt32((int)sqlReader["Id"]);
				if (!IsCachedById(num2))
				{
					MetadataObject metadataObject = CreateShell();
					GetBuilder().MaterializeInto(metadataObject, sqlReader);
					if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(925987177u, ULSCat.msoulscat_SPS_BusinessData, "Materialized {0} with Id '{1}' from database", metadataObject.GetType().Name, metadataObject.Id);
					}
					SetById(metadataObject.Id, metadataObject);
				}
				metadataObjectIds[num] = num2;
				num = checked(num + 1);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void AcquireCacheReadLock()
	{
		rwLock.AcquireReaderLock(100000);
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987178u, ULSCat.msoulscat_SPS_BusinessData, "Acquired Read lock on {0} cache", CreateShell().GetType().Name);
		}
	}

	protected void ReleaseCacheReadLock()
	{
		rwLock.ReleaseReaderLock();
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987179u, ULSCat.msoulscat_SPS_BusinessData, "Released Read lock on {0} cache", CreateShell().GetType().Name);
		}
	}

	protected LockCookie? AcquireCacheWriteLock()
	{
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987180u, ULSCat.msoulscat_SPS_BusinessData, "Attempting Write lock for {0} cache", CreateShell().GetType().Name);
		}
		if (rwLock.IsReaderLockHeld)
		{
			LockCookie? result = rwLock.UpgradeToWriterLock(100000);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987181u, ULSCat.msoulscat_SPS_BusinessData, "Upgraded Read lock to Write lock on {0} cache", CreateShell().GetType().Name);
			}
			return result;
		}
		rwLock.AcquireWriterLock(100000);
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987182u, ULSCat.msoulscat_SPS_BusinessData, "Acquired Write lock on {0} cache", CreateShell().GetType().Name);
		}
		return null;
	}

	protected void ReleaseCacheWriteLock(LockCookie? lockCookie)
	{
		if (lockCookie.HasValue)
		{
			LockCookie lockCookie2 = lockCookie.Value;
			rwLock.DowngradeFromWriterLock(ref lockCookie2);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987183u, ULSCat.msoulscat_SPS_BusinessData, "Downgraded Write lock to Read lock on {0} cache", CreateShell().GetType().Name);
			}
		}
		else
		{
			rwLock.ReleaseWriterLock();
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987184u, ULSCat.msoulscat_SPS_BusinessData, "Released Write lock on {0} cache", CreateShell().GetType().Name);
			}
		}
	}

	protected abstract string GetLoadByIdStoredProcName();

	protected abstract MetadataObject CreateShell();

	protected abstract MetadataObjectBuilder GetBuilder();
}
