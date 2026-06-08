using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.Caching;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Security;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class DatabaseVersionManager
{
	private const int CacheEvictionMinutes = 60;

	private const string CacheName = "Database Version";

	private static MemoryCache DatabaseVersionMemoryCache => PSMemoryCache.GetNamedInstance("Database Version");

	public static bool IsUpgradeInstalled(IProjectServerSqlSession session, System.Version upgraderVersion)
	{
		System.Version databaseVersion = GetDatabaseVersion(session);
		if (databaseVersion != null)
		{
			return databaseVersion >= upgraderVersion;
		}
		return false;
	}

	public static bool IsUpgradeInstalled(IProjectServerSqlSessionProvider sessionProvider, System.Version upgraderVersion)
	{
		bool isInstalled = false;
		sessionProvider.RunInNonTransactionedSession(delegate(IProjectServerSqlSession session)
		{
			isInstalled = IsUpgradeInstalled(session, upgraderVersion);
		});
		return isInstalled;
	}

	public static void ClearCache()
	{
		PSMemoryCache.ClearNamedInstance("Database Version");
	}

	public static bool IsVersionStale(IProjectServerSqlSession session)
	{
		System.Version version = ReadDatabaseInfoFromVersionTable(session);
		if (version == null)
		{
			ULS.SendTraceTag(3547656u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Could not read project database version from version table.");
			return false;
		}
		System.Version cachedDatabaseVersion = GetCachedDatabaseVersion(session);
		if (cachedDatabaseVersion != null)
		{
			return version != cachedDatabaseVersion;
		}
		return false;
	}

	public static void CreateCachedDatabaseVersion(IProjectServerSqlSession session, System.Version upgraderVersion)
	{
		System.Version cachedDatabaseVersion = GetCachedDatabaseVersion(session);
		if (cachedDatabaseVersion == null)
		{
			string cacheKey = GetCacheKey(session);
			DatabaseVersionMemoryCache.Set(cacheKey, upgraderVersion, new CacheItemPolicy
			{
				SlidingExpiration = TimeSpan.FromMinutes(60.0)
			});
		}
	}

	private static string GetCacheKey(IProjectServerSqlSession session)
	{
		return session.ConnectionStringForLogging;
	}

	private static System.Version GetCachedDatabaseVersion(IProjectServerSqlSession session)
	{
		string cacheKey = GetCacheKey(session);
		return DatabaseVersionMemoryCache.Get(cacheKey) as System.Version;
	}

	public static System.Version GetDatabaseVersion(IProjectServerSqlSessionProvider sessionProvider)
	{
		System.Version dbver = null;
		sessionProvider.RunInNonTransactionedSession(delegate(IProjectServerSqlSession session)
		{
			dbver = GetCachedDatabaseVersion(session);
		});
		return dbver;
	}

	public static System.Version GetDatabaseVersion(IProjectServerSqlSession session)
	{
		System.Version version = GetCachedDatabaseVersion(session);
		if (version == null)
		{
			version = ReadDatabaseInfoFromVersionTable(session);
			if (version != null)
			{
				string cacheKey = GetCacheKey(session);
				DatabaseVersionMemoryCache.Set(cacheKey, version, new CacheItemPolicy
				{
					SlidingExpiration = TimeSpan.FromMinutes(60.0)
				});
			}
		}
		return version;
	}

	private static System.Version ReadDatabaseInfoFromVersionTable(IProjectServerSqlSession session)
	{
		string cmdText = string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID('dbo.Versions'))\r\n                    SELECT TOP 1 Version, VersionId\r\n                    FROM dbo.Versions WITH (NOLOCK) \r\n                    WHERE VersionId IN ('{0}', '{1}')\r\n                    ORDER BY Id DESC", new object[2]
		{
			DatabaseConstants.ConsolidatedVersionGuid,
			DatabaseConstants.ContentDBVersionGuid
		});
		System.Version dbVersion = null;
		SecurityContext.RunAsProcess(delegate
		{
			using SqlCommand command = new SqlCommand(cmdText);
			using IProjectServerDataReader projectServerDataReader = session.ExecuteCommandDataReader(command);
			if (projectServerDataReader.Read())
			{
				dbVersion = new System.Version(projectServerDataReader.GetString(0));
			}
		});
		return dbVersion;
	}
}
