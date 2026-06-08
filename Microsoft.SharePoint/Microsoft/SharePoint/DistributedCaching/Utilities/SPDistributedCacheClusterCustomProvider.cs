using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A56 RID: 6742
	internal sealed class SPDistributedCacheClusterCustomProvider : ICustomProvider, IDisposable
	{
		// Token: 0x17005372 RID: 21362
		// (get) Token: 0x06010E80 RID: 69248 RVA: 0x0068C860 File Offset: 0x0068AA60
		private SPDistributedCacheClusterInfo CacheClusterInfo
		{
			get
			{
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				string text = "SPDistributedCacheCluster_" + SPFarm.Local.Id.ToString();
				return local.GetSPDistributedCacheClusterInfo(text);
			}
		}

		// Token: 0x06010E81 RID: 69249 RVA: 0x0068C8A0 File Offset: 0x0068AAA0
		public object BeginTransaction()
		{
			object sqlSession;
			try
			{
				ULS.SendTraceTag(1880208U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: BeginTransaction");
				SPConfigurationDatabase local = SPConfigurationDatabase.Local;
				if (!(local != null))
				{
					ULS.SendTraceTag(909912U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPDistributedCacheClusterCustomProvider:: BeginTransaction - SPConfigurationDatabase.Local is null");
					this.LogWindowsEvent("BeginTransaction", "Unable to connect to Share Point Config Database.");
					throw new ConfigStoreException("Unable to connect to Share Point Config Database.");
				}
				ULS.SendTraceTag(1880209U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: BeginTransaction");
				sqlSession = local.SqlSession;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909913U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: BeginTransaction - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("BeginTransaction", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			return sqlSession;
		}

		// Token: 0x06010E82 RID: 69250 RVA: 0x0068C97C File Offset: 0x0068AB7C
		public bool Delete(object transactionContext, string type, string key, long oldVersion)
		{
			bool flag;
			try
			{
				ULS.SendTraceTag(1880210U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type, string key, long oldVersion)");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_deleteCacheConfigEntry(key, type, new long?(oldVersion)))
				{
					SqlSession sqlSession = transactionContext as SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(1880211U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type, string key, long oldVersion)");
					flag = spsqlCommand.ReturnValue == 0;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909914U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type, string key, long oldVersion) - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("Delete(object transactionContext, string type, string key, long oldVersion)", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			return flag;
		}

		// Token: 0x06010E83 RID: 69251 RVA: 0x0068CA58 File Offset: 0x0068AC58
		public void Delete(object transactionContext, string type)
		{
			try
			{
				ULS.SendTraceTag(1880212U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type)");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_deleteCacheConfigEntries(type))
				{
					SqlSession sqlSession = transactionContext as SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(1880213U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type)");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909915U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Delete(object transactionContext, string type) - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("Delete(object transactionContext, string type)", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
		}

		// Token: 0x06010E84 RID: 69252 RVA: 0x0068CB1C File Offset: 0x0068AD1C
		public void EndTransaction(object transactionContext, bool rollback)
		{
		}

		// Token: 0x06010E85 RID: 69253 RVA: 0x0068CB20 File Offset: 0x0068AD20
		public ConfigStoreEntry GetEntry(object transactionContext, string type, string key)
		{
			ConfigStoreEntry configStoreEntry = null;
			ConfigStoreEntry configStoreEntry2;
			try
			{
				ULS.SendTraceTag(1880214U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: GetEntry(object transactionContext, string type, string key)");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getCacheConfigEntry(key, type))
				{
					SqlSession sqlSession = transactionContext as SqlSession;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								configStoreEntry = new ConfigStoreEntry(key, (byte[])sqlDataReader[1], (long)sqlDataReader[0]);
							}
						}
						ULS.SendTraceTag(1880215U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetEntry(object transactionContext, string type, string key)");
						configStoreEntry2 = configStoreEntry;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909916U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: GetEntry(object transactionContext, string type, string key) - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("GetEntry(object transactionContext, string type, string key)", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			return configStoreEntry2;
		}

		// Token: 0x06010E86 RID: 69254 RVA: 0x0068CC3C File Offset: 0x0068AE3C
		public ICollection<ConfigStoreEntry> GetEntries(object transactionContext, string type)
		{
			ICollection<ConfigStoreEntry> collection = new List<ConfigStoreEntry>();
			ICollection<ConfigStoreEntry> collection2;
			try
			{
				ULS.SendTraceTag(1880216U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: GetEntries(object transactionContext, string type)");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getCacheConfigEntries(type))
				{
					SqlSession sqlSession = transactionContext as SqlSession;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								ConfigStoreEntry configStoreEntry = new ConfigStoreEntry((string)sqlDataReader[0], (byte[])sqlDataReader[2], (long)sqlDataReader[1]);
								collection.Add(configStoreEntry);
							}
						}
						ULS.SendTraceTag(1880217U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetEntries(object transactionContext, string type)");
						collection2 = collection;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909917U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: GetEntries(object transactionContext, string type) - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("GetEntries(object transactionContext, string type)", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			return collection2;
		}

		// Token: 0x06010E87 RID: 69255 RVA: 0x0068CD6C File Offset: 0x0068AF6C
		public DateTime GetStoreUtcTime(object transactionContext)
		{
			DateTime dateTime;
			try
			{
				ULS.SendTraceTag(1880218U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: GetStoreUtcTime.");
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getCacheClusterConfigUtcTime(out sqlParameter))
				{
					SqlSession sqlSession = transactionContext as SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(1880219U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetStoreUtcTime");
					dateTime = (DateTime)sqlParameter.Value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909918U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: GetStoreUtcTime - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("GetStoreUtcTime", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			return dateTime;
		}

		// Token: 0x06010E88 RID: 69256 RVA: 0x0068CE44 File Offset: 0x0068B044
		public byte[] GetValue(object transactionContext, string type, string key)
		{
			byte[] array;
			try
			{
				ULS.SendTraceTag(1880220U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: GetValue(object transactionContext, string type, string key).");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getCacheConfigEntry(key, type))
				{
					SqlSession sqlSession = transactionContext as SqlSession;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						if (!sqlDataReader.HasRows || !sqlDataReader.Read())
						{
							ULS.SendTraceTag(1880222U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetValue(object transactionContext, string type, string key).");
							array = null;
						}
						else
						{
							ULS.SendTraceTag(1880221U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: GetValue(object transactionContext, string type, string key).");
							array = (byte[])sqlDataReader[1];
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909919U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: GetValue(object transactionContext, string type, string key) - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("GetValue(object transactionContext, string type, string key)", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			return array;
		}

		// Token: 0x06010E89 RID: 69257 RVA: 0x0068CF60 File Offset: 0x0068B160
		public void Initialize()
		{
			try
			{
				ULS.SendTraceTag(1880223U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Initialize.");
				this.CacheClusterInfo.IsInitialized = true;
				this.CacheClusterInfo.Update();
				ULS.SendTraceTag(1880224U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Initialize.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909920U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Initialize - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("Initialize", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
		}

		// Token: 0x06010E8A RID: 69258 RVA: 0x0068D008 File Offset: 0x0068B208
		public bool Insert(object transactionContext, string type, string key, byte[] data, long version)
		{
			bool flag;
			try
			{
				ULS.SendTraceTag(1880225U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Insert(object transactionContext, string type, string key, byte[] data, long version).");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_insertCacheConfigEntry(key, type, new long?(version), data))
				{
					SqlSession sqlSession = transactionContext as SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(1880226U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Insert(object transactionContext, string type, string key, byte[] data, long version).");
					flag = spsqlCommand.ReturnValue == 0;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909921U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Insert(object transactionContext, string type, string key, byte[] data, long version) - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("Insert(object transactionContext, string type, string key, byte[] data, long version)", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			return flag;
		}

		// Token: 0x06010E8B RID: 69259 RVA: 0x0068D0E4 File Offset: 0x0068B2E4
		public bool IsInitialized()
		{
			ULS.SendTraceTag(909922U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "IsCacheCluster initialized '{0}", new object[] { this.CacheClusterInfo.IsInitialized });
			return this.CacheClusterInfo.IsInitialized;
		}

		// Token: 0x06010E8C RID: 69260 RVA: 0x0068D130 File Offset: 0x0068B330
		public Version RetrieveStoreVersion()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			try
			{
				ULS.SendTraceTag(1880227U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: RetrieveStoreVersion.");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getCacheClusterConfigSchemaVersion())
				{
					SqlSession sqlSession = SPConfigurationDatabase.Local.SqlSession;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								num = sqlDataReader.GetInt32(0);
								num2 = sqlDataReader.GetInt32(1);
								num3 = sqlDataReader.GetInt32(2);
								num4 = sqlDataReader.GetInt32(3);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909923U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: RetrieveStoreVersion - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("RetrieveStoreVersion", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			Version version = new Version(num, num2, num3, num4);
			ULS.SendTraceTag(1880256U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: RetrieveStoreVersion.");
			return version;
		}

		// Token: 0x06010E8D RID: 69261 RVA: 0x0068D270 File Offset: 0x0068B470
		public void Open(string connectionString)
		{
		}

		// Token: 0x06010E8E RID: 69262 RVA: 0x0068D274 File Offset: 0x0068B474
		public bool Update(object transactionContext, string type, string key, byte[] data, long oldVersion)
		{
			bool flag;
			try
			{
				ULS.SendTraceTag(1880257U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Calling... SPDistributedCacheClusterCustomProvider:: Update(object transactionContext, string type, string key, byte[] data, long oldVersion).");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_updateCacheConfigEntry(key, type, new long?(oldVersion), data))
				{
					SqlSession sqlSession = transactionContext as SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(1880258U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Successfully executed... SPDistributedCacheClusterCustomProvider:: Update(object transactionContext, string type, string key, byte[] data, long oldVersion).");
					flag = spsqlCommand.ReturnValue == 0;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909952U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: Update(object transactionContext, string type, string key, byte[] data, long oldVersion) - Exception '{0}'.", new object[] { ex.ToString() });
				this.LogWindowsEvent("Update(object transactionContext, string type, string key, byte[] data, long oldVersion)", ex.ToString());
				throw new ConfigStoreException(ex.Message, ex);
			}
			return flag;
		}

		// Token: 0x06010E8F RID: 69263 RVA: 0x0068D350 File Offset: 0x0068B550
		public object AddUser(string machine, string user)
		{
			return null;
		}

		// Token: 0x06010E90 RID: 69264 RVA: 0x0068D353 File Offset: 0x0068B553
		public void RemoveUser(string machine, string user, object state)
		{
		}

		// Token: 0x06010E91 RID: 69265 RVA: 0x0068D355 File Offset: 0x0068B555
		public void TestConnection()
		{
		}

		// Token: 0x06010E92 RID: 69266 RVA: 0x0068D357 File Offset: 0x0068B557
		public void Cleanup()
		{
		}

		// Token: 0x06010E93 RID: 69267 RVA: 0x0068D359 File Offset: 0x0068B559
		public void Dispose()
		{
		}

		// Token: 0x06010E94 RID: 69268 RVA: 0x0068D35C File Offset: 0x0068B55C
		private void LogWindowsEvent(string method, string msg)
		{
			try
			{
				ULSEvent.eventWSS_DistributedCacheCustomProviderError.Send(method, msg);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17360396U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error in SPDistributedCacheClusterCustomProvider:: LogWindowsEvent - Exception '{0}'.", new object[] { ex.ToString() });
			}
		}
	}
}
