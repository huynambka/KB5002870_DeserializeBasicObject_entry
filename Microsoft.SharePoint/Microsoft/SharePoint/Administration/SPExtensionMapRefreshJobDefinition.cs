using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200089A RID: 2202
	[Guid("5b4768de-38ba-4934-8947-76eb5fe1ec53")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPExtensionMapRefreshJobDefinition : SPJobDefinition
	{
		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x06005A08 RID: 23048 RVA: 0x002B32C4 File Offset: 0x002B14C4
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleExtensionMapRefresh", new object[0]);
			}
		}

		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x06005A09 RID: 23049 RVA: 0x002B32D6 File Offset: 0x002B14D6
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionExtensionMapRefresh", new object[0]);
			}
		}

		// Token: 0x06005A0A RID: 23050 RVA: 0x002B32E8 File Offset: 0x002B14E8
		public SPExtensionMapRefreshJobDefinition()
		{
		}

		// Token: 0x06005A0B RID: 23051 RVA: 0x002B32F0 File Offset: 0x002B14F0
		public SPExtensionMapRefreshJobDefinition(string name, SPTimerService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x06005A0C RID: 23052 RVA: 0x002B32FC File Offset: 0x002B14FC
		protected override void Validate()
		{
			if (base.IsDisabled)
			{
				throw new SPException(SPResource.GetString("JobCannotBeDisabled", new object[] { this.DisplayName }));
			}
			base.Validate();
		}

		// Token: 0x06005A0D RID: 23053 RVA: 0x002B3338 File Offset: 0x002B1538
		public override void Delete()
		{
			throw new InvalidOperationException("This job definition can only be deleted internally.");
		}

		// Token: 0x06005A0E RID: 23054 RVA: 0x002B3344 File Offset: 0x002B1544
		public override void Execute(Guid targetInstanceId)
		{
			if (!SPExtensionMapCache.Local.IsFileSystemCacheEnabled)
			{
				ULS.SendTraceTag(7177632U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The Execution of SPExtensionMapRefreshJob does nothing because SPExtensionMapCache.IsFileSystemCacheEnabled is false.");
				return;
			}
			SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
			SPExtensionMapCache local = SPExtensionMapCache.Local;
			long lastRefreshRowVersion = local.GetLastRefreshRowVersion();
			ULS.SendTraceTag(7177633U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPExtensionMapRefreshJob is executed against database {0} based on last refresh row version {1} from file system cache.", new object[] { internalSiteMapProviderDatabase.Name, lastRefreshRowVersion });
			if (lastRefreshRowVersion == 9223372036854775807L)
			{
				ULS.SendTraceTag(7177634U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ExtensionMap in file system has a corrupted refresh row version.  Force cleanup and rebuild the cache.");
				local.InvalidateCache();
				return;
			}
			this.RefreshFSCache(internalSiteMapProviderDatabase, lastRefreshRowVersion);
		}

		// Token: 0x06005A0F RID: 23055 RVA: 0x002B33F0 File Offset: 0x002B15F0
		private long GetNewestRowVersion(SPDatabase db, long lastRefreshRowVersion)
		{
			long num = 0L;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT MAX(Version) FROM ExtensionMap (NOLOCK)"))
				{
					byte[] array = new byte[8];
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
					{
						if (sqlDataReader.Read())
						{
							sqlDataReader.GetBytes(0, 0L, array, 0, 8);
							foreach (byte b in array)
							{
								num = (num << 8) | (long)((ulong)b);
							}
						}
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(7177635U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "GetNewestRowVersion: Exception in fetching newest row version. Exception message :{0}", new object[] { ex.Message });
				num = lastRefreshRowVersion;
			}
			return num;
		}

		// Token: 0x06005A10 RID: 23056 RVA: 0x002B34D0 File Offset: 0x002B16D0
		private void CommitSubscriptionId(Guid subscriptionId, Dictionary<Guid, int> data)
		{
			if (data != null)
			{
				SPDatabaseExtensionLookup spdatabaseExtensionLookup = new SPDatabaseExtensionLookup();
				spdatabaseExtensionLookup.Data = data;
				SPExtensionMapCache.Local.LogActivity(SPExtensionMapCacheActivity.CacheRefresh, subscriptionId, data.Count, 0);
				SPExtensionMapCache.Local[subscriptionId] = spdatabaseExtensionLookup;
				return;
			}
			ULS.SendTraceTag(7177664U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "CommitSubscriptionId: invalid data for subscription [{0}]", new object[] { subscriptionId });
		}

		// Token: 0x06005A11 RID: 23057 RVA: 0x002B3540 File Offset: 0x002B1740
		private void RefreshFSCache(SPDatabase db, long lastRefreshRowVersion)
		{
			long newestRowVersion = this.GetNewestRowVersion(db, lastRefreshRowVersion);
			if (newestRowVersion > lastRefreshRowVersion)
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.Parameters.Add("@RowVersion", SqlDbType.BigInt).Value = lastRefreshRowVersion;
					spsqlCommand.SetQuery("\r\n                            SELECT \r\n                                SiteSubscriptionId, DatabaseId, MapValue\r\n                            FROM \r\n                                ExtensionMap WITH (NOLOCK)\r\n                            WHERE\r\n                                Version > @RowVersion\r\n                            ORDER BY\r\n                                SiteSubscriptionId, DatabaseId");
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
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
								this.CommitSubscriptionId(guid, dictionary);
								num2++;
								guid = guid2;
								dictionary = new Dictionary<Guid, int>();
							}
							dictionary[guid3] = @int;
							num++;
						}
						if (guid != Guid.Empty)
						{
							this.CommitSubscriptionId(guid, dictionary);
							num2++;
						}
						ULS.SendTraceTag(7177665U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPExtensionMapRefreshJob refreshes {0} cache files and {1} db entries. Version updated from {2} to {3}.", new object[] { num2, num, lastRefreshRowVersion, newestRowVersion });
					}
				}
				SPExtensionMapCache.Local.SetLastRefreshRowVersion(newestRowVersion);
			}
		}

		// Token: 0x0400368E RID: 13966
		internal const string DefaultName = "job-extensionmap-refresh";
	}
}
