using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5b4768de-38ba-4934-8947-76eb5fe1ec53")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPExtensionMapRefreshJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-extensionmap-refresh";

	public override string DisplayName => SPResource.GetString("TimerJobTitleExtensionMapRefresh");

	public override string Description => SPResource.GetString("TimerJobDescriptionExtensionMapRefresh");

	public SPExtensionMapRefreshJobDefinition()
	{
	}

	public SPExtensionMapRefreshJobDefinition(string name, SPTimerService service)
		: base(name, service, null, SPJobLockType.None)
	{
	}

	protected override void Validate()
	{
		if (base.IsDisabled)
		{
			throw new SPException(SPResource.GetString("JobCannotBeDisabled", DisplayName));
		}
		base.Validate();
	}

	public override void Delete()
	{
		throw new InvalidOperationException("This job definition can only be deleted internally.");
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (!SPExtensionMapCache.Local.IsFileSystemCacheEnabled)
		{
			ULS.SendTraceTag(7177632u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The Execution of SPExtensionMapRefreshJob does nothing because SPExtensionMapCache.IsFileSystemCacheEnabled is false.");
			return;
		}
		SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
		SPExtensionMapCache local = SPExtensionMapCache.Local;
		long lastRefreshRowVersion = local.GetLastRefreshRowVersion();
		ULS.SendTraceTag(7177633u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPExtensionMapRefreshJob is executed against database {0} based on last refresh row version {1} from file system cache.", internalSiteMapProviderDatabase.Name, lastRefreshRowVersion);
		if (lastRefreshRowVersion == long.MaxValue)
		{
			ULS.SendTraceTag(7177634u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ExtensionMap in file system has a corrupted refresh row version.  Force cleanup and rebuild the cache.");
			local.InvalidateCache();
		}
		else
		{
			RefreshFSCache(internalSiteMapProviderDatabase, lastRefreshRowVersion);
		}
	}

	private long GetNewestRowVersion(SPDatabase db, long lastRefreshRowVersion)
	{
		long num = 0L;
		try
		{
			using SqlCommand command = new SqlCommand("SELECT MAX(Version) FROM ExtensionMap (NOLOCK)");
			byte[] array = new byte[8];
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				sqlDataReader.GetBytes(0, 0L, array, 0, 8);
				byte[] array2 = array;
				foreach (byte b in array2)
				{
					num = (num << 8) | b;
				}
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(7177635u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "GetNewestRowVersion: Exception in fetching newest row version. Exception message :{0}", ex.Message);
			num = lastRefreshRowVersion;
		}
		return num;
	}

	private void CommitSubscriptionId(Guid subscriptionId, Dictionary<Guid, int> data)
	{
		if (data != null)
		{
			SPDatabaseExtensionLookup sPDatabaseExtensionLookup = new SPDatabaseExtensionLookup();
			sPDatabaseExtensionLookup.Data = data;
			SPExtensionMapCache.Local.LogActivity(SPExtensionMapCacheActivity.CacheRefresh, subscriptionId, data.Count, 0);
			SPExtensionMapCache.Local[subscriptionId] = sPDatabaseExtensionLookup;
		}
		else
		{
			ULS.SendTraceTag(7177664u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CommitSubscriptionId: invalid data for subscription [{0}]", subscriptionId);
		}
	}

	private void RefreshFSCache(SPDatabase db, long lastRefreshRowVersion)
	{
		long newestRowVersion = GetNewestRowVersion(db, lastRefreshRowVersion);
		if (newestRowVersion <= lastRefreshRowVersion)
		{
			return;
		}
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			sPSqlCommand.Parameters.Add("@RowVersion", SqlDbType.BigInt).Value = lastRefreshRowVersion;
			sPSqlCommand.SetQuery("\r\n                            SELECT \r\n                                SiteSubscriptionId, DatabaseId, MapValue\r\n                            FROM \r\n                                ExtensionMap WITH (NOLOCK)\r\n                            WHERE\r\n                                Version > @RowVersion\r\n                            ORDER BY\r\n                                SiteSubscriptionId, DatabaseId");
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			int num = 0;
			int num2 = 0;
			Guid guid = Guid.Empty;
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			while (sqlDataReader.Read())
			{
				Guid guid2 = sqlDataReader.GetGuid(0);
				Guid guid3 = sqlDataReader.GetGuid(1);
				int @int = sqlDataReader.GetInt32(2);
				if (guid == Guid.Empty)
				{
					guid = guid2;
				}
				else if (guid2 != guid)
				{
					CommitSubscriptionId(guid, dictionary);
					num2++;
					guid = guid2;
					dictionary = new Dictionary<Guid, int>();
				}
				dictionary[guid3] = @int;
				num++;
			}
			if (guid != Guid.Empty)
			{
				CommitSubscriptionId(guid, dictionary);
				num2++;
			}
			ULS.SendTraceTag(7177665u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPExtensionMapRefreshJob refreshes {0} cache files and {1} db entries. Version updated from {2} to {3}.", num2, num, lastRefreshRowVersion, newestRowVersion);
		}
		SPExtensionMapCache.Local.SetLastRefreshRowVersion(newestRowVersion);
	}
}
