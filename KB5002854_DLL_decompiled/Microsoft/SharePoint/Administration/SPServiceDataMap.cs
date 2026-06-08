using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

public sealed class SPServiceDataMap
{
	private class TenantServiceDataEntry
	{
		public DateTime TimeStamp { get; set; }

		public List<SPContentDatabase> Databases { get; set; }

		public TenantServiceDataEntry(List<SPContentDatabase> databases)
		{
			TimeStamp = DateTime.Now;
			Databases = databases;
		}
	}

	private static SPVolatileCache<string, TenantServiceDataEntry> g_cacheServiceDsn = new SPVolatileCache<string, TenantServiceDataEntry>();

	private static int g_ServiceDsnCacheTTLSeconds = 60;

	private static Dictionary<int, string> s_dictServiceTypeToColumn = null;

	private static SPConfigurationDatabase ConfigurationDatabase => SPConfigurationDatabase.Local;

	private static bool ExtensionIndexHasDefaultDatabase(int index)
	{
		return ExtensionIndexContainsType(index, ServiceExtensionType.DefaultDatabase);
	}

	internal static int ExtensionIndexAddDefaultDatabase(int index)
	{
		return ExtensionIndexFromType(index, ServiceExtensionType.DefaultDatabase);
	}

	internal static SPContentDatabaseExtension GetExtensionFromServiceType(SPContentDatabase contentDatabase, ServiceExtensionType serviceType)
	{
		if (contentDatabase == null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		SPContentDatabaseExtensionCollection databaseExtensions = contentDatabase.DatabaseExtensions;
		if (databaseExtensions != null)
		{
			foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)databaseExtensions)
			{
				if (ObjectTypeMatchServiceType(item, serviceType))
				{
					ULS.SendTraceTag(5309528u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found extension of type '{0}' for service type '{1}' in content database '{2}'", item.GetType().FullName, serviceType, contentDatabase.DisplayName);
					return item;
				}
			}
		}
		ULS.SendTraceTag(5309529u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Could not find extension for service type '{0}' in content database '{1}'", serviceType, contentDatabase.DisplayName);
		return null;
	}

	private static int ExtensionIndexFromType(int index, ServiceExtensionType type)
	{
		return index | (int)type;
	}

	private static int ExtensionIndexFromTypes(List<ServiceExtensionType> types)
	{
		int num = 0;
		foreach (ServiceExtensionType type in types)
		{
			num = ExtensionIndexFromType(num, type);
		}
		return num;
	}

	private static bool ExtensionIndexContainsType(int index, ServiceExtensionType type)
	{
		return ((uint)index & (uint)type) == (uint)type;
	}

	private static List<ServiceExtensionType> ExtensionTypesFromIndex(int index)
	{
		List<ServiceExtensionType> list = new List<ServiceExtensionType>();
		foreach (ServiceExtensionType value in Enum.GetValues(typeof(ServiceExtensionType)))
		{
			if (ExtensionIndexContainsType(index, value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	private static bool ObjectTypeMatchServiceType(SPContentDatabaseExtension ex, ServiceExtensionType servicetype)
	{
		string text = ex.GetType().ToString();
		return servicetype switch
		{
			ServiceExtensionType.Project => text == "Microsoft.Office.Project.Server.Database.Extension.ProjectDatabaseExtension", 
			ServiceExtensionType.BDC => text == "Microsoft.SharePoint.BusinessData.SharedService.BdcDatabaseExtension", 
			ServiceExtensionType.Securityobjects => text == "Microsoft.Office.SecureStoreService.Server.SecureStoreServiceDatabaseExtension", 
			ServiceExtensionType.AppManagement => text == "Microsoft.SharePoint.Administration.SPAppManagementExtension", 
			ServiceExtensionType.UserProfile => text == "Microsoft.Office.Server.ProfileDatabaseExtension", 
			ServiceExtensionType.SPSearch => text == "Microsoft.SharePoint.Administration.SPSearchDatabaseExtension", 
			_ => false, 
		};
	}

	private static string GetKey(Guid siteSubscriptionId, ServiceExtensionType servicetype)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			siteSubscriptionId,
			servicetype.ToString()
		});
	}

	internal static void InvalidateInMemCache(Guid siteSubscriptionId)
	{
		string value = siteSubscriptionId.ToString();
		List<string> list = new List<string>();
		string[] keys = g_cacheServiceDsn.Keys;
		foreach (string text in keys)
		{
			if (text.StartsWith(value))
			{
				list.Add(text);
			}
		}
		foreach (string item in list)
		{
			g_cacheServiceDsn.Invalidate(item);
		}
	}

	internal static void FlushInMemCache()
	{
		g_cacheServiceDsn.Clear();
	}

	private static List<SPContentDatabase> GetFromInMemCache(Guid siteSubscriptionId, ServiceExtensionType servicetype)
	{
		string key = GetKey(siteSubscriptionId, servicetype);
		TenantServiceDataEntry tenantServiceDataEntry = g_cacheServiceDsn[key];
		if (tenantServiceDataEntry != null)
		{
			if (!((DateTime.Now - tenantServiceDataEntry.TimeStamp).TotalSeconds > (double)g_ServiceDsnCacheTTLSeconds))
			{
				return tenantServiceDataEntry.Databases;
			}
			g_cacheServiceDsn[key] = null;
		}
		return null;
	}

	private static void RefreshInMemCache(Guid siteSubscriptionId, ServiceExtensionType servicetype, SPContentDatabase database)
	{
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		list.Add(database);
		RefreshInMemCache(siteSubscriptionId, servicetype, list);
	}

	private static void RefreshInMemCache(Guid siteSubscriptionId, ServiceExtensionType servicetype, List<SPContentDatabase> databases)
	{
		string key = GetKey(siteSubscriptionId, servicetype);
		TenantServiceDataEntry value = new TenantServiceDataEntry(databases);
		g_cacheServiceDsn[key] = value;
	}

	private static Dictionary<int, string> EnsureServiceTypeToColumnDict()
	{
		if (s_dictServiceTypeToColumn == null)
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[2] = "Project";
			dictionary[4] = "UserProfile";
			dictionary[8] = "SiteSubscription";
			dictionary[16] = "BDC";
			dictionary[32] = "SecureStore";
			dictionary[64] = "Taxonomy";
			dictionary[128] = "AppManagement";
			dictionary[256] = "SPSearch";
			Interlocked.CompareExchange(ref s_dictServiceTypeToColumn, dictionary, null);
		}
		return s_dictServiceTypeToColumn;
	}

	private static string GlobalSchemaUpdateClauseFromServiceType(ServiceExtensionType serviceExtensionType, SubscriptionMapFlags flags, bool set)
	{
		string text = null;
		Dictionary<int, string> dictionary = EnsureServiceTypeToColumnDict();
		bool flag = false;
		foreach (ServiceExtensionType value in Enum.GetValues(typeof(ServiceExtensionType)))
		{
			if (dictionary.ContainsKey((int)value) && (value & serviceExtensionType) != 0)
			{
				if (flag)
				{
					text += ", ";
				}
				else
				{
					flag = true;
				}
				text = ((!set) ? (text + string.Format(CultureInfo.InvariantCulture, "{0} = {0} & ~({1})", new object[2]
				{
					dictionary[(int)value],
					(int)flags
				})) : (text + string.Format(CultureInfo.InvariantCulture, "{0} = CASE WHEN {0} IS NULL THEN ({1}) ELSE {0} | ({1}) END", new object[2]
				{
					dictionary[(int)value],
					(int)flags
				})));
			}
		}
		return text;
	}

	private static string GlobalSchemaColumnsFromServiceType(ServiceExtensionType serviceExtensionType)
	{
		string text = null;
		Dictionary<int, string> dictionary = EnsureServiceTypeToColumnDict();
		bool flag = false;
		foreach (ServiceExtensionType value in Enum.GetValues(typeof(ServiceExtensionType)))
		{
			if (dictionary.ContainsKey((int)value) && (value & serviceExtensionType) != 0)
			{
				if (flag)
				{
					text += ", ";
				}
				else
				{
					flag = true;
				}
				text += dictionary[(int)value];
			}
		}
		return text;
	}

	private static int ExtensionMapValueFromSubscriptionMapValue(int project, int bdc, int secureStore, int appManagement, int userProfile, int taxonomy, int sitesubscription, int spSearch)
	{
		int num = 0;
		if ((project & 1) != 0)
		{
			num |= 2;
		}
		if ((bdc & 1) != 0)
		{
			num |= 0x10;
		}
		if ((secureStore & 1) != 0)
		{
			num |= 0x20;
		}
		if ((appManagement & 1) != 0)
		{
			num |= 0x80;
		}
		if ((userProfile & 1) != 0)
		{
			num |= 4;
		}
		if ((taxonomy & 1) != 0)
		{
			num |= 0x40;
		}
		if ((sitesubscription & 1) != 0)
		{
			num |= 8;
		}
		if ((spSearch & 1) != 0)
		{
			num |= 0x100;
		}
		return num;
	}

	internal static void SetSubscriptionMap(SqlSession sqlSession, Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SubscriptionMapFlags flags)
	{
		string text = string.Format(CultureInfo.InvariantCulture, SPServiceDsnSqlstr.SetSubscriptionMap, new object[2]
		{
			GlobalSchemaUpdateClauseFromServiceType(serviceExtensionType, flags, set: true),
			GlobalSchemaColumnsFromServiceType(serviceExtensionType)
		});
		try
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetQuery(text);
			sPSqlCommand.Parameters.AddWithValue("@SubscriptionId", siteSubscriptionId);
			sPSqlCommand.Parameters.AddWithValue("@Flags", (int)flags);
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			ULS.SendTraceTag(6571351u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SUCCESS: SetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}]", sqlSession.ConnectionString, serviceExtensionType.ToString(), siteSubscriptionId, flags.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5611738u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling SetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}] query [{4}]: {5}", sqlSession.ConnectionString, serviceExtensionType.ToString(), siteSubscriptionId, flags.ToString(), text, ex.ToString());
			throw;
		}
	}

	internal static void ResetSubscriptionMap(SqlSession sqlSession, Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SubscriptionMapFlags flags)
	{
		try
		{
			using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
			{
				sPSqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, SPServiceDsnSqlstr.ResetSubscriptionMap, new object[1] { GlobalSchemaUpdateClauseFromServiceType(serviceExtensionType, flags, set: false) }));
				sPSqlCommand.Parameters.AddWithValue("@SubscriptionId", siteSubscriptionId);
				sqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			ULS.SendTraceTag(6571352u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SUCCESS: ResetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}]", sqlSession.ConnectionString, serviceExtensionType.ToString(), siteSubscriptionId, flags.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5611739u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling ResetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}]: {4}", sqlSession.ConnectionString, serviceExtensionType.ToString(), siteSubscriptionId, flags.ToString(), ex.ToString());
			throw;
		}
	}

	internal static bool GetSubscriptionMap(SqlSession sqlSession, Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SubscriptionMapFlags flags)
	{
		bool result = false;
		try
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, SPServiceDsnSqlstr.GetSubscriptionMap, new object[1] { GlobalSchemaColumnsFromServiceType(serviceExtensionType) }));
			sPSqlCommand.Parameters.AddWithValue("@SubscriptionId", siteSubscriptionId);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(0);
				result = ((uint)@int & (uint)flags) == (uint)flags;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5611740u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling GetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}]: {4}", sqlSession.ConnectionString, serviceExtensionType.ToString(), siteSubscriptionId, flags.ToString(), ex.ToString());
			throw;
		}
		return result;
	}

	internal static int GetExtensionMapFromGlobalSchema(SqlSession sqlSession, Dictionary<Guid, int> dict)
	{
		int num = 0;
		try
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetQuery(SPServiceDsnSqlstr.GetExtensionMapFromGlobalSchema);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				int project = ((!sqlDataReader.IsDBNull(1)) ? sqlDataReader.GetInt32(1) : 0);
				int bdc = ((!sqlDataReader.IsDBNull(2)) ? sqlDataReader.GetInt32(2) : 0);
				int secureStore = ((!sqlDataReader.IsDBNull(3)) ? sqlDataReader.GetInt32(3) : 0);
				int appManagement = ((!sqlDataReader.IsDBNull(4)) ? sqlDataReader.GetInt32(4) : 0);
				int userProfile = ((!sqlDataReader.IsDBNull(5)) ? sqlDataReader.GetInt32(5) : 0);
				int taxonomy = ((!sqlDataReader.IsDBNull(6)) ? sqlDataReader.GetInt32(6) : 0);
				int sitesubscription = ((!sqlDataReader.IsDBNull(7)) ? sqlDataReader.GetInt32(7) : 0);
				int spSearch = ((!sqlDataReader.IsDBNull(8)) ? sqlDataReader.GetInt32(8) : 0);
				int num2 = (dict[guid] = ExtensionMapValueFromSubscriptionMapValue(project, bdc, secureStore, appManagement, userProfile, taxonomy, sitesubscription, spSearch));
				num |= num2;
			}
			return num;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5611741u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling GetExtensionMapFromGlobalSchema on content database [{0}] : {1}", sqlSession.ConnectionString, ex.ToString());
			throw;
		}
	}

	public static List<Guid> GetServiceDataSubscription(ServiceExtensionType servicetype, SPContentDatabase db)
	{
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		GetExtensionMapFromGlobalSchema(db.SqlSession, dictionary);
		List<Guid> list = new List<Guid>();
		foreach (KeyValuePair<Guid, int> item in dictionary)
		{
			if (ExtensionIndexContainsType(item.Value, servicetype))
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public static void SetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db)
	{
		SetServiceDataDsn(siteSubscriptionId, serviceExtensionType, db, skipContentDatabaseUpdate: false);
	}

	internal static void SetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db, bool skipContentDatabaseUpdate)
	{
		ULS.SendTraceTag(6571353u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SetServiceDataDsn called with site subscription [{0}] extention [{1}] and database [{2}]", siteSubscriptionId, serviceExtensionType.ToString(), db.ToString());
		int mapValue = ExtensionIndexFromType(0, serviceExtensionType);
		ISPSiteLookupProviderExtensionMap iSPSiteLookupProviderExtensionMap = ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
		List<SPContentDatabase> serviceDataDsn = GetServiceDataDsn(siteSubscriptionId, serviceExtensionType, ServiceExtensionOption.NoCache);
		if (serviceDataDsn != null && serviceDataDsn.Count > 0)
		{
			bool flag = false;
			foreach (SPContentDatabase item in serviceDataDsn)
			{
				if (item.Id == db.Id)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				string message = $"Site Subscription [{siteSubscriptionId}] already has service data type [{serviceExtensionType}] stored in a database different than [{db.Id}]";
				throw new InvalidOperationException(message);
			}
		}
		if (!skipContentDatabaseUpdate)
		{
			SetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.AddData);
		}
		iSPSiteLookupProviderExtensionMap.SetExtensionMap(siteSubscriptionId, db.Id, mapValue);
		RefreshInMemCache(siteSubscriptionId, serviceExtensionType, db);
	}

	internal static void ResetDsnAndDeleteServiceData(Guid siteSubscriptionId)
	{
		ULS.SendTraceTag(7868810u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering ResetServiceData for subid [{0}]", siteSubscriptionId);
		ISPSiteLookupProviderExtensionMap iSPSiteLookupProviderExtensionMap = ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
		Dictionary<Guid, int> extensionMap = iSPSiteLookupProviderExtensionMap.GetExtensionMap(siteSubscriptionId);
		if (extensionMap != null)
		{
			foreach (KeyValuePair<Guid, int> item in extensionMap)
			{
				SPContentDatabase contentDatabase = SPServiceDsnObjectProvider.GetContentDatabase(item.Key);
				if (contentDatabase == null)
				{
					ULS.SendTraceTag(7868811u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Content database [{0}] does not exist. Most likely the clean up on detach was not done properly.", item.Key);
				}
				else
				{
					contentDatabase.RemoveOneSubscriptionMap(siteSubscriptionId);
					ResetServiceDataDsn(siteSubscriptionId, ServiceExtensionType.All, contentDatabase);
				}
			}
		}
		ULS.SendTraceTag(7868812u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Leaving ResetServiceData for subid [{0}]", siteSubscriptionId);
	}

	public static void ResetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db)
	{
		ULS.SendTraceTag(7868813u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering ResetServiceData for subid [{0}], database [{1}]", siteSubscriptionId, db);
		int mapValue = ExtensionIndexFromType(0, serviceExtensionType);
		ISPSiteLookupProviderExtensionMap iSPSiteLookupProviderExtensionMap = ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
		ResetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.AddData);
		iSPSiteLookupProviderExtensionMap.ResetExtensionMap(siteSubscriptionId, db.Id, mapValue);
		ULS.SendTraceTag(7868814u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Leaving ResetServiceData for subid [{0}], database [{1}]", siteSubscriptionId, db);
		InvalidateInMemCache(siteSubscriptionId);
	}

	public static void SetServiceDataLock(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db, bool setLock)
	{
		if (setLock)
		{
			SetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.Lock);
		}
		else
		{
			ResetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.Lock);
		}
	}

	public static bool GetServiceDataLock(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db)
	{
		return GetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.Lock);
	}

	public static void SetServiceDataLock(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, bool setLock)
	{
		List<SPContentDatabase> serviceDataDsn = GetServiceDataDsn(siteSubscriptionId, serviceExtensionType, ServiceExtensionOption.NoCache);
		foreach (SPContentDatabase item in serviceDataDsn)
		{
			SetServiceDataLock(siteSubscriptionId, serviceExtensionType, item, setLock);
		}
	}

	public static bool GetServiceDataLock(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType)
	{
		List<SPContentDatabase> serviceDataDsn = GetServiceDataDsn(siteSubscriptionId, serviceExtensionType, ServiceExtensionOption.NoCache);
		bool? flag = null;
		foreach (SPContentDatabase item in serviceDataDsn)
		{
			bool serviceDataLock = GetServiceDataLock(siteSubscriptionId, serviceExtensionType, item);
			if (!flag.HasValue)
			{
				flag = serviceDataLock;
			}
			else if (flag != serviceDataLock)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Inconsistent lock state for subscription [{0}]", new object[1] { siteSubscriptionId }));
			}
		}
		if (!flag.HasValue)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "No lock state found for subscription [{0}]", new object[1] { siteSubscriptionId }));
		}
		if (flag != true)
		{
			return false;
		}
		return true;
	}

	public static List<SPContentDatabase> GetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType servicetype, ServiceExtensionOption option = ServiceExtensionOption.QueryExisting)
	{
		SPExtensionMapCacheType cacheType;
		return GetServiceDataDsn(siteSubscriptionId, servicetype, option, out cacheType);
	}

	internal static List<SPContentDatabase> GetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType servicetype, ServiceExtensionOption option, out SPExtensionMapCacheType cacheType)
	{
		List<SPContentDatabase> list = null;
		Guid guid = Guid.Empty;
		Dictionary<Guid, int> dictionary = null;
		bool isFileSystemCacheEnabled = SPExtensionMapCache.Local.IsFileSystemCacheEnabled;
		ISPSiteLookupProviderExtensionMap iSPSiteLookupProviderExtensionMap = ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
		cacheType = SPExtensionMapCacheType.Miss;
		if ((option & ServiceExtensionOption.NoCache) == 0)
		{
			ULS.SendTraceTag(5611742u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Entering GetServiceDataDsn for subid [{0}], extension [{1}]", siteSubscriptionId, servicetype.ToString());
			list = GetFromInMemCache(siteSubscriptionId, servicetype);
			cacheType = SPExtensionMapCacheType.InMemory;
			if (list == null && isFileSystemCacheEnabled)
			{
				dictionary = SPExtensionMapCache.Local.GetFromCache(siteSubscriptionId);
				cacheType = SPExtensionMapCacheType.FileSystem;
				if (dictionary != null)
				{
					ULS.SendTraceTag(7868815u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetServiceDataDsn for subid [{0}], extension [{1}] returned from file system cache", siteSubscriptionId, servicetype.ToString());
				}
			}
		}
		else
		{
			ULS.SendTraceTag(7903364u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering GetServiceDataDsn for subid [{0}], extension [{1}] with NO CACHE option", siteSubscriptionId, servicetype.ToString());
		}
		if (list == null && (dictionary == null || dictionary.Count == 0))
		{
			dictionary = iSPSiteLookupProviderExtensionMap.GetExtensionMap(siteSubscriptionId);
			cacheType = SPExtensionMapCacheType.Database;
		}
		if (dictionary != null)
		{
			_ = dictionary.Count;
			list = new List<SPContentDatabase>();
			foreach (KeyValuePair<Guid, int> item in dictionary)
			{
				SPContentDatabase contentDatabase = SPServiceDsnObjectProvider.GetContentDatabase(item.Key);
				if (contentDatabase == null)
				{
					ULS.SendTraceTag(4542621u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Content database [{0}] does not exist. Most likely the clean up on detach was not done properly.", item.Key);
					continue;
				}
				if (ExtensionIndexHasDefaultDatabase(item.Value))
				{
					guid = item.Key;
				}
				if (!ExtensionIndexContainsType(item.Value, servicetype))
				{
					continue;
				}
				SPContentDatabaseExtensionCollection databaseExtensions = contentDatabase.DatabaseExtensions;
				bool flag = false;
				if ((option & ServiceExtensionOption.TypeVerification) != ServiceExtensionOption.QueryExisting)
				{
					if (databaseExtensions != null)
					{
						foreach (SPContentDatabaseExtension item2 in (IEnumerable<SPContentDatabaseExtension>)databaseExtensions)
						{
							if (ObjectTypeMatchServiceType(item2, servicetype))
							{
								ULS.SendTraceTag(5611743u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetServiceDataDsn found a match for subid [{0}], extension [{1}] in database [{2}]", siteSubscriptionId, servicetype.ToString(), item2.ToString());
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Content database [{0}] contains service type [{1}] according to the extension map. But the class is not properly registered", new object[2] { contentDatabase.DisplayName, servicetype }));
					}
				}
				list.Add(contentDatabase);
			}
			if (list.Count > 0)
			{
				RefreshInMemCache(siteSubscriptionId, servicetype, list);
			}
		}
		if ((option & ServiceExtensionOption.CreateIsolate) != ServiceExtensionOption.QueryExisting)
		{
			throw new InvalidOperationException("Not currently supported. the caller must create the db and call SetTenantServiceDataDsn");
		}
		if ((option & ServiceExtensionOption.CreateNew) != ServiceExtensionOption.QueryExisting)
		{
			if (list.Count > 0)
			{
				throw new InvalidOperationException("This service data type already exists. Do not support create multiple isolated db. the caller must create the db and call SetTenantServiceDataDsn");
			}
			if (guid == Guid.Empty)
			{
				guid = iSPSiteLookupProviderExtensionMap.GetDefaultExtensionDataHost(siteSubscriptionId);
				if (guid == Guid.Empty)
				{
					throw new InvalidOperationException("The extension map does not contain a default database id");
				}
			}
			SPContentDatabase contentDatabase2 = SPServiceDsnObjectProvider.GetContentDatabase(guid);
			if (contentDatabase2 != null)
			{
				list.Add(contentDatabase2);
			}
		}
		return list;
	}

	public static IEnumerable<SPContentDatabase> GetAllServiceDataDsn(ServiceExtensionType servicetype, ServiceExtensionOption option = ServiceExtensionOption.QueryExisting)
	{
		ISPSiteLookupProviderExtensionMap provider = ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
		ULS.SendTraceTag(5611744u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering GetAllServiceDataDsn for extension [{0}]", servicetype.ToString());
		int index = ExtensionIndexFromType(0, servicetype);
		Dictionary<Guid, int> extensionmap = provider.GetAllExtensionMap(index);
		foreach (KeyValuePair<Guid, int> kv in extensionmap)
		{
			KeyValuePair<Guid, int> keyValuePair = kv;
			SPContentDatabase contentDatabase = SPServiceDsnObjectProvider.GetContentDatabase(keyValuePair.Key);
			bool foundMatch = false;
			if (contentDatabase == null)
			{
				ULSCat msoulscat_WSS_Database = ULSCat.msoulscat_WSS_Database;
				object[] array = new object[1];
				KeyValuePair<Guid, int> keyValuePair2 = kv;
				array[0] = keyValuePair2.Key;
				ULS.SendTraceTag(4542622u, msoulscat_WSS_Database, ULSTraceLevel.Medium, "Content database [{0}] does not exist. Most likely the clean up on detach was not done properly.", array);
				continue;
			}
			KeyValuePair<Guid, int> keyValuePair3 = kv;
			if (!ExtensionIndexContainsType(keyValuePair3.Value, servicetype))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Content database [{0}] does not contains service type [{1}]", new object[2] { contentDatabase.DisplayName, servicetype }));
			}
			if ((option & ServiceExtensionOption.TypeVerification) != ServiceExtensionOption.QueryExisting)
			{
				SPContentDatabaseExtensionCollection databaseExtensions = contentDatabase.DatabaseExtensions;
				if (databaseExtensions != null)
				{
					foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)databaseExtensions)
					{
						if (ObjectTypeMatchServiceType(item, servicetype))
						{
							ULS.SendTraceTag(5611745u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetAllServiceDataDsn found a match for extension [{0}] in database [{1}]", servicetype.ToString(), item.ToString());
							foundMatch = true;
							break;
						}
					}
				}
				if (!foundMatch)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Content database [{0}] contains service type [{1}] according to the extension map. But the class is not properly registered", new object[2] { contentDatabase.DisplayName, servicetype }));
				}
			}
			yield return contentDatabase;
		}
	}
}
