using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

internal sealed class SPDistributedCacheClusterCustomProvider : ICustomProvider, IDisposable
{
	private SPDistributedCacheClusterInfo CacheClusterInfo
	{
		get
		{
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			string clusterName = "SPDistributedCacheCluster_" + SPFarm.Local.Id.ToString();
			return local.GetSPDistributedCacheClusterInfo(clusterName);
		}
	}

	public object BeginTransaction()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1880208u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: BeginTransaction");
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (local != null)
			{
				ULS.SendTraceTag(1880209u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: BeginTransaction");
				return local.SqlSession;
			}
			ULS.SendTraceTag(909912u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPDistributedCacheClusterCustomProvider:: BeginTransaction - SPConfigurationDatabase.Local is null");
			LogWindowsEvent("BeginTransaction", "Unable to connect to Share Point Config Database.");
			throw new ConfigStoreException("Unable to connect to Share Point Config Database.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909913u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: BeginTransaction - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("BeginTransaction", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public bool Delete(object transactionContext, string type, string key, long oldVersion)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1880210u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type, string key, long oldVersion)");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_deleteCacheConfigEntry(key, type, oldVersion);
			SqlSession sqlSession = transactionContext as SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			ULS.SendTraceTag(1880211u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type, string key, long oldVersion)");
			return sPSqlCommand.ReturnValue == 0;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909914u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type, string key, long oldVersion) - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("Delete(object transactionContext, string type, string key, long oldVersion)", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public void Delete(object transactionContext, string type)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1880212u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type)");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_deleteCacheConfigEntries(type);
			SqlSession sqlSession = transactionContext as SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			ULS.SendTraceTag(1880213u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type)");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909915u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type) - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("Delete(object transactionContext, string type)", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public void EndTransaction(object transactionContext, bool rollback)
	{
	}

	public ConfigStoreEntry GetEntry(object transactionContext, string type, string key)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		ConfigStoreEntry result = null;
		try
		{
			ULS.SendTraceTag(1880214u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: GetEntry(object transactionContext, string type, string key)");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getCacheConfigEntry(key, type);
			SqlSession sqlSession = transactionContext as SqlSession;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					result = new ConfigStoreEntry(key, (byte[])sqlDataReader[1], (long)sqlDataReader[0]);
				}
			}
			ULS.SendTraceTag(1880215u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetEntry(object transactionContext, string type, string key)");
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909916u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: GetEntry(object transactionContext, string type, string key) - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("GetEntry(object transactionContext, string type, string key)", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public ICollection<ConfigStoreEntry> GetEntries(object transactionContext, string type)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		ICollection<ConfigStoreEntry> collection = new List<ConfigStoreEntry>();
		try
		{
			ULS.SendTraceTag(1880216u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: GetEntries(object transactionContext, string type)");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getCacheConfigEntries(type);
			SqlSession sqlSession = transactionContext as SqlSession;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					ConfigStoreEntry item = new ConfigStoreEntry((string)sqlDataReader[0], (byte[])sqlDataReader[2], (long)sqlDataReader[1]);
					collection.Add(item);
				}
			}
			ULS.SendTraceTag(1880217u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetEntries(object transactionContext, string type)");
			return collection;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909917u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: GetEntries(object transactionContext, string type) - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("GetEntries(object transactionContext, string type)", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public DateTime GetStoreUtcTime(object transactionContext)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1880218u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: GetStoreUtcTime.");
			SqlParameter ServerTime;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getCacheClusterConfigUtcTime(out ServerTime);
			SqlSession sqlSession = transactionContext as SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			ULS.SendTraceTag(1880219u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetStoreUtcTime");
			return (DateTime)ServerTime.Value;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909918u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: GetStoreUtcTime - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("GetStoreUtcTime", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public byte[] GetValue(object transactionContext, string type, string key)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1880220u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: GetValue(object transactionContext, string type, string key).");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getCacheConfigEntry(key, type);
			SqlSession sqlSession = transactionContext as SqlSession;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.HasRows && sqlDataReader.Read())
			{
				ULS.SendTraceTag(1880221u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetValue(object transactionContext, string type, string key).");
				return (byte[])sqlDataReader[1];
			}
			ULS.SendTraceTag(1880222u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetValue(object transactionContext, string type, string key).");
			return null;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909919u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: GetValue(object transactionContext, string type, string key) - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("GetValue(object transactionContext, string type, string key)", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public void Initialize()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1880223u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Initialize.");
			CacheClusterInfo.IsInitialized = true;
			CacheClusterInfo.Update();
			ULS.SendTraceTag(1880224u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Initialize.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909920u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Initialize - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("Initialize", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public bool Insert(object transactionContext, string type, string key, byte[] data, long version)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1880225u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Insert(object transactionContext, string type, string key, byte[] data, long version).");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_insertCacheConfigEntry(key, type, version, data);
			SqlSession sqlSession = transactionContext as SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			ULS.SendTraceTag(1880226u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Insert(object transactionContext, string type, string key, byte[] data, long version).");
			return sPSqlCommand.ReturnValue == 0;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909921u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Insert(object transactionContext, string type, string key, byte[] data, long version) - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("Insert(object transactionContext, string type, string key, byte[] data, long version)", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public bool IsInitialized()
	{
		ULS.SendTraceTag(909922u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "IsCacheCluster initialized '{0}", CacheClusterInfo.IsInitialized);
		return CacheClusterInfo.IsInitialized;
	}

	public Version RetrieveStoreVersion()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		int major = 0;
		int minor = 0;
		int build = 0;
		int revision = 0;
		try
		{
			ULS.SendTraceTag(1880227u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: RetrieveStoreVersion.");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getCacheClusterConfigSchemaVersion();
			SqlSession sqlSession = SPConfigurationDatabase.Local.SqlSession;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					major = sqlDataReader.GetInt32(0);
					minor = sqlDataReader.GetInt32(1);
					build = sqlDataReader.GetInt32(2);
					revision = sqlDataReader.GetInt32(3);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909923u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: RetrieveStoreVersion - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("RetrieveStoreVersion", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
		Version result = new Version(major, minor, build, revision);
		ULS.SendTraceTag(1880256u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: RetrieveStoreVersion.");
		return result;
	}

	public void Open(string connectionString)
	{
	}

	public bool Update(object transactionContext, string type, string key, byte[] data, long oldVersion)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1880257u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Update(object transactionContext, string type, string key, byte[] data, long oldVersion).");
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_updateCacheConfigEntry(key, type, oldVersion, data);
			SqlSession sqlSession = transactionContext as SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			ULS.SendTraceTag(1880258u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Update(object transactionContext, string type, string key, byte[] data, long oldVersion).");
			return sPSqlCommand.ReturnValue == 0;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909952u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Update(object transactionContext, string type, string key, byte[] data, long oldVersion) - Exception '{0}'.", ex.ToString());
			LogWindowsEvent("Update(object transactionContext, string type, string key, byte[] data, long oldVersion)", ex.ToString());
			throw new ConfigStoreException(ex.Message, ex);
		}
	}

	public object AddUser(string machine, string user)
	{
		return null;
	}

	public void RemoveUser(string machine, string user, object state)
	{
	}

	public void TestConnection()
	{
	}

	public void Cleanup()
	{
	}

	public void Dispose()
	{
	}

	private void LogWindowsEvent(string method, string msg)
	{
		try
		{
			ULSEvent.eventWSS_DistributedCacheCustomProviderError.Send(method, msg);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17360396u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: LogWindowsEvent - Exception '{0}'.", ex.ToString());
		}
	}
}
