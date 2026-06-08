using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AnalyticsJobUtils
{
	internal const string TenantRefeedList = "TenantRefeedList";

	internal const string FullRefeed = "FullRefeed";

	internal const string ProcessImportTables = "ProcessImportTables";

	private const int MaxTenantIdsToLogPerMessage = 10;

	internal const string EverDoneSCSRefeedStr = "EverDoneSCSRefeed";

	private const string sqlexistscript = "\r\nSELECT COUNT(name) FROM dbo.sysobjects WHERE name LIKE '{0}_Processing'";

	private const string sqlrenamescript = "\r\nDECLARE @numrows INT\r\nDECLARE @idx INT\r\nDECLARE @oldname SYSNAME\r\nDECLARE @renamedname SYSNAME\r\n\r\nDECLARE @renamelist TABLE (\r\n  Id INT NOT NULL PRIMARY KEY IDENTITY(1,1),\r\n  originaltablename SYSNAME NOT NULL,\r\n  newtablename SYSNAME  NOT NULL\r\n);\r\n\r\nINSERT INTO @renamelist(originaltablename, newtablename)\r\nSELECT name, name + '_Processing' FROM dbo.sysobjects WHERE name LIKE '{0}'\r\n\r\nSET @numrows=@@ROWCOUNT\r\nSET @idx=0\r\nWHILE @idx<@numrows\r\n  BEGIN\r\n    SET @idx = @idx + 1\r\n    SELECT @oldname=originaltablename, @renamedname=newtablename FROM @renamelist WHERE Id=@idx\r\n    EXEC ('sp_rename @objname = N''dbo.' + @oldname + ''', @newname = N''' + @renamedname + '''')\r\n  END";

	private const string sqldeletescript = "\r\nDECLARE @numrows INT\r\nDECLARE @idx INT\r\nDECLARE @deletetablename SYSNAME\r\n\r\nDECLARE @deletelist TABLE (\r\n  Id INT NOT NULL PRIMARY KEY IDENTITY(1,1),\r\n  tablename SYSNAME NOT NULL\r\n);\r\n\r\nINSERT INTO @deletelist(tablename)\r\nSELECT name FROM dbo.sysobjects WHERE name LIKE '{0}_Processing'\r\n\r\nSET @numrows=@@ROWCOUNT\r\nSET @idx=0\r\nWHILE @idx<@numrows\r\n  BEGIN\r\n    SET @idx = @idx + 1\r\n    SELECT @deletetablename=tablename FROM @deletelist WHERE Id=@idx\r\n    EXEC ('DROP TABLE dbo.' + @deletetablename)\r\n  END";

	private static readonly Dictionary<string, List<string>> AnalysisUpdateGroupsMap = new Dictionary<string, List<string>>
	{
		{
			"SearchAnalytics",
			new List<string> { "Link analysis", "People analysis" }
		},
		{
			"UsageAnalytics",
			new List<string> { "Usage analysis" }
		},
		{
			"GraphIndexFeeder",
			new List<string> { "Graph index analysis" }
		},
		{
			"ExternalContent",
			new List<string> { "External content analysis" }
		},
		{
			"BuzzCounts",
			new List<string> { "Buzz analysis" }
		}
	};

	private static readonly Dictionary<string, List<string>> AnalysisImportTableMap = new Dictionary<string, List<string>>
	{
		{
			"BuzzCounts",
			new List<string> { "MSSBuzzCounts_TenantMoveTemp_%_Imported" }
		},
		{
			"Tags",
			new List<string> { "MSSTags_TenantMoveTemp_%_Imported" }
		},
		{
			"SignalStoreInput",
			new List<string> { "MSSFollows_TenantMoveTemp_%_Imported" }
		},
		{
			"UsageAnalytics",
			new List<string> { "RecsItemData_TenantMoveTemp_%_Imported", "AnalyticsItemData_TenantMoveTemp_%_Imported" }
		}
	};

	internal static IAnalysisEngineAgent GetAnalysisEngine(SystemClient systemClient, string eventPrefix, string jobDisplayName)
	{
		IAnalysisEngineAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)systemClient).NodeName, "AnalysisEngineComponent");
		if (managementAgentClient == null)
		{
			ULS.SendMappedEventTag(2122965u, (ULSEventBase)(object)ULSEvent.eventSearch_AnalyticsUnableToConnectToAnalysisEngine, new object[2] { eventPrefix, jobDisplayName });
			throw new ServiceNotFoundException("Could not find AnalysisEngine Service. This typically happens during startup when the timerjob is started before SSA is started or even provisioned.");
		}
		return managementAgentClient;
	}

	internal static SearchServiceApplication GetSearchServiceApplication(SPFarm farm, Guid ssaId, string eventPrefix, string jobDisplayName)
	{
		SearchServiceApplication searchServiceApplication = farm.GetObject(ssaId) as SearchServiceApplication;
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			ULS.SendMappedEventTag(2122966u, (ULSEventBase)(object)ULSEvent.eventSearch_AnalyticsUnableToResolveSSA, new object[2] { eventPrefix, jobDisplayName });
			throw new ServiceNotFoundException("Failed to locate Search Service Application");
		}
		return searchServiceApplication;
	}

	internal static SystemClient AnalyticsSystemClient(SPFarm farm, Guid ssaId, string eventPrefix, string jobDisplayName)
	{
		return GetSearchServiceApplication(farm, ssaId, eventPrefix, jobDisplayName).AnalyticsTopology.GetSystemClient();
	}

	internal static string GetDateTimeStringFromNullableDateTime(DateTime? nullableDate, bool assumeUtc = false)
	{
		if (nullableDate.HasValue)
		{
			DateTime value = nullableDate.Value;
			DateTimeKind kind = value.Kind;
			DateTime value2 = ((!(kind != DateTimeKind.Utc && !assumeUtc)) ? value : value.ToUniversalTime());
			return DateTime.SpecifyKind(value2, DateTimeKind.Utc).ToString(CultureInfo.InvariantCulture);
		}
		return string.Empty;
	}

	private static IEnumerable<IndexedUpdateGroup> GetAnalysisUpdateGroups(string analysisName)
	{
		if (!AnalysisUpdateGroupsMap.ContainsKey(analysisName))
		{
			return new List<IndexedUpdateGroup>();
		}
		List<string> analysisUpdateGroups = AnalysisUpdateGroupsMap[analysisName];
		return IndexedUpdateGroup.AllGroups.Where((IndexedUpdateGroup updateGroup) => analysisUpdateGroups.Contains(updateGroup.Name));
	}

	internal static string GetPendingTenantIdsForRefeed(ITenantDatabaseRepository tenantRepository, string analysisName)
	{
		IEnumerable<IndexedUpdateGroup> analysisUpdateGroups = GetAnalysisUpdateGroups(analysisName);
		if (!analysisUpdateGroups.Any())
		{
			ULS.SendTraceTag(5579778u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "No update groups registered for analysis {0}", new object[1] { analysisName });
			return string.Empty;
		}
		List<Guid> list = new List<Guid>();
		ISearchTenantDatabase val = tenantRepository[(IndexSystemIndexType)1];
		foreach (SearchTenantInfo item in val.GetAll())
		{
			if (item.PendingUpdateGroups.Overlaps(analysisUpdateGroups))
			{
				list.Add(item.TenantId);
			}
		}
		LogTenantRefeedList("Scheduled", analysisName, list);
		return SerializeTenantRefeedList(list);
	}

	internal static void ClearTenantsFromRefeedList(ITenantDatabaseRepository tenantRepository, string analysisName, string tenants)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		IEnumerable<IndexedUpdateGroup> analysisUpdateGroups = GetAnalysisUpdateGroups(analysisName);
		if (string.IsNullOrEmpty(tenants) || !analysisUpdateGroups.Any())
		{
			return;
		}
		List<Guid> list = DeserializeTenantRefeedList(tenants);
		ISearchTenantDatabase val = tenantRepository[(IndexSystemIndexType)1];
		foreach (Guid item in list)
		{
			SearchTenantInfo val2 = val[item];
			if (val2 == null)
			{
				ULS.SendTraceTag(5579779u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "ClearTenantsFromRefeedList: Analysis={0}, Could not retrieve tenantInfo from database for tenant {1}", new object[2] { analysisName, item });
				continue;
			}
			bool flag = false;
			SearchTenantInfo val3 = new SearchTenantInfo(val2);
			foreach (IndexedUpdateGroup item2 in analysisUpdateGroups)
			{
				if (val2.PendingUpdateGroups.Contains(item2))
				{
					val3.PendingUpdateGroups.Remove(item2);
					flag = true;
					continue;
				}
				ULS.SendTraceTag(5579780u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "ClearTenantsFromRefeedList: Analysis={0} No pending update group '{1}' for tenant {2}", new object[3] { analysisName, item2.Name, val2.TenantId });
			}
			if (flag)
			{
				val.Update(val3, val2);
			}
		}
		LogTenantRefeedList("Completed", analysisName, list);
	}

	private static void LogTenantRefeedList(string actionType, string analysisName, List<Guid> tenantIds)
	{
		if (tenantIds.Count == 0)
		{
			ULS.SendTraceTag(5579781u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: TenantRefeed: No tenants to process for {1}", new object[2] { analysisName, actionType });
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (Guid tenantId in tenantIds)
		{
			stringBuilder.Append(tenantId);
			num++;
			if (num >= 10)
			{
				ULS.SendTraceTag(4577494u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "{0}: TenantRefeed: {1} refeed of tenants(s) {2}", new object[3]
				{
					analysisName,
					actionType,
					stringBuilder.ToString()
				});
				stringBuilder.Clear();
				num = 0;
			}
			else
			{
				stringBuilder.Append(", ");
			}
		}
		if (num > 0)
		{
			ULS.SendTraceTag(4577495u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "{0}: TenantRefeed: {1} refeed of tenant(s) {2}", new object[3]
			{
				analysisName,
				actionType,
				stringBuilder.ToString(0, stringBuilder.Length - 2)
			});
		}
	}

	internal static string SerializeTenantRefeedList(List<Guid> tenantIds)
	{
		MemoryStream memoryStream = null;
		MemoryStream memoryStream2 = null;
		try
		{
			memoryStream2 = new MemoryStream();
			memoryStream = memoryStream2;
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream2);
			memoryStream2 = null;
			foreach (Guid tenantId in tenantIds)
			{
				binaryWriter.Write(tenantId.ToByteArray());
			}
			byte[] inArray = Compress(memoryStream);
			return Convert.ToBase64String(inArray);
		}
		finally
		{
			memoryStream2?.Dispose();
		}
	}

	internal static List<Guid> DeserializeTenantRefeedList(string serialized, bool throwOnError = true)
	{
		byte[] array = new byte[16];
		List<Guid> list = new List<Guid>();
		byte[] compressed = Convert.FromBase64String(serialized);
		using (MemoryStream memoryStream = DeCompress(compressed))
		{
			while (memoryStream.Position + 16 <= memoryStream.Length)
			{
				memoryStream.Read(array, 0, 16);
				Guid item = new Guid(array);
				list.Add(item);
			}
			if (memoryStream.Position != memoryStream.Length)
			{
				ULS.SendTraceTag(4577498u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "Length of guid string does not sum up correctly. Position={0} Length={1}", new object[2] { memoryStream.Position, memoryStream.Length });
				if (throwOnError)
				{
					throw new ArgumentException("TenantRefeedList: ms.Position != ms.Length");
				}
			}
		}
		return list;
	}

	private static byte[] Compress(MemoryStream input)
	{
		MemoryStream memoryStream = null;
		MemoryStream memoryStream2 = null;
		try
		{
			memoryStream2 = new MemoryStream();
			memoryStream = memoryStream2;
			using (DeflateStream deflateStream = new DeflateStream(memoryStream2, CompressionMode.Compress))
			{
				memoryStream2 = null;
				deflateStream.Write(input.ToArray(), 0, (int)input.Length);
			}
			return memoryStream.ToArray();
		}
		finally
		{
			memoryStream2?.Dispose();
		}
	}

	private static MemoryStream DeCompress(byte[] compressed)
	{
		MemoryStream memoryStream = null;
		MemoryStream memoryStream2 = null;
		MemoryStream result = null;
		try
		{
			memoryStream = new MemoryStream(compressed);
			try
			{
				memoryStream2 = new MemoryStream();
				using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Decompress))
				{
					memoryStream = null;
					deflateStream.CopyTo(memoryStream2);
				}
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				result = memoryStream2;
				memoryStream2 = null;
			}
			finally
			{
				memoryStream2?.Close();
			}
			return result;
		}
		finally
		{
			memoryStream?.Dispose();
		}
	}

	internal static bool ProcessingTablesExists(string analysisName, IEnumerable<SearchDatabase> databases)
	{
		if (!AnalysisImportTableMap.ContainsKey(analysisName))
		{
			return false;
		}
		foreach (string item in AnalysisImportTableMap[analysisName])
		{
			foreach (SearchDatabase database in databases)
			{
				string cmdText = string.Format(CultureInfo.InvariantCulture, "\r\nSELECT COUNT(name) FROM dbo.sysobjects WHERE name LIKE '{0}_Processing'", new object[1] { item });
				using SqlCommand command = new SqlCommand(cmdText);
				int num = 0;
				try
				{
					using SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(command);
					if (!sqlDataReader.Read())
					{
						continue;
					}
					num = (int)sqlDataReader[0];
					goto IL_00db;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8247430u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "TenantMove: Error checking if table {0} for analysis {1} exists : {2}", new object[3] { item, analysisName, ex });
				}
				goto end_IL_0069;
				IL_00db:
				ULS.SendTraceTag(8247431u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "TenantMove: Table exist check succeeded for table {0} for analysis {1}: {2} tables found", new object[3] { item, analysisName, num });
				if (num > 0)
				{
					return true;
				}
				end_IL_0069:;
			}
		}
		return false;
	}

	internal static void RenameImportTablesForAnalysis(string analysisName, IEnumerable<SearchDatabase> databases)
	{
		if (!AnalysisImportTableMap.ContainsKey(analysisName))
		{
			return;
		}
		foreach (string item in AnalysisImportTableMap[analysisName])
		{
			foreach (SearchDatabase database in databases)
			{
				string cmdText = string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @numrows INT\r\nDECLARE @idx INT\r\nDECLARE @oldname SYSNAME\r\nDECLARE @renamedname SYSNAME\r\n\r\nDECLARE @renamelist TABLE (\r\n  Id INT NOT NULL PRIMARY KEY IDENTITY(1,1),\r\n  originaltablename SYSNAME NOT NULL,\r\n  newtablename SYSNAME  NOT NULL\r\n);\r\n\r\nINSERT INTO @renamelist(originaltablename, newtablename)\r\nSELECT name, name + '_Processing' FROM dbo.sysobjects WHERE name LIKE '{0}'\r\n\r\nSET @numrows=@@ROWCOUNT\r\nSET @idx=0\r\nWHILE @idx<@numrows\r\n  BEGIN\r\n    SET @idx = @idx + 1\r\n    SELECT @oldname=originaltablename, @renamedname=newtablename FROM @renamelist WHERE Id=@idx\r\n    EXEC ('sp_rename @objname = N''dbo.' + @oldname + ''', @newname = N''' + @renamedname + '''')\r\n  END", new object[1] { item });
				using SqlCommand command = new SqlCommand(cmdText);
				try
				{
					database.SqlSession.ExecuteNonQuery(command);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8247432u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "TenantMove: Error renaming table {0} for analysis {1} : {2}", new object[3] { item, analysisName, ex });
					goto end_IL_0068;
				}
				ULS.SendTraceTag(8247433u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "TenantMove: Table rename succeeded for table {0} for analysis {1}", new object[2] { item, analysisName });
				end_IL_0068:;
			}
		}
	}

	internal static void DropImportTablesForAnalysis(string analysisName, IEnumerable<SearchDatabase> databases)
	{
		if (!AnalysisImportTableMap.ContainsKey(analysisName))
		{
			return;
		}
		foreach (string item in AnalysisImportTableMap[analysisName])
		{
			foreach (SearchDatabase database in databases)
			{
				string cmdText = string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @numrows INT\r\nDECLARE @idx INT\r\nDECLARE @deletetablename SYSNAME\r\n\r\nDECLARE @deletelist TABLE (\r\n  Id INT NOT NULL PRIMARY KEY IDENTITY(1,1),\r\n  tablename SYSNAME NOT NULL\r\n);\r\n\r\nINSERT INTO @deletelist(tablename)\r\nSELECT name FROM dbo.sysobjects WHERE name LIKE '{0}_Processing'\r\n\r\nSET @numrows=@@ROWCOUNT\r\nSET @idx=0\r\nWHILE @idx<@numrows\r\n  BEGIN\r\n    SET @idx = @idx + 1\r\n    SELECT @deletetablename=tablename FROM @deletelist WHERE Id=@idx\r\n    EXEC ('DROP TABLE dbo.' + @deletetablename)\r\n  END", new object[1] { item });
				using SqlCommand command = new SqlCommand(cmdText);
				try
				{
					database.SqlSession.ExecuteNonQuery(command);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8247434u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "TenantMove: Error dropping table {0} for analysis {1} : {2}", new object[3] { item, analysisName, ex });
					goto end_IL_0068;
				}
				ULS.SendTraceTag(8247435u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "TenantMove: Drop table succeeded for table {0} for analysis {1}", new object[2] { item, analysisName });
				end_IL_0068:;
			}
		}
	}

	internal static bool PreFullSCSRefeed(Dictionary<string, string> config, string triggerRefeedParameter, string analysisName)
	{
		bool result = true;
		if (config.ContainsKey("EverDoneSCSRefeed"))
		{
			if (!bool.TryParse(config["EverDoneSCSRefeed"], out result))
			{
				ULS.SendTraceTag(18630017u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)10, "Failed parsing the parameter {0} for analysis {1}. Expected value is true/false. Actual value is: {2}. Will not refeed.", new object[3]
				{
					"EverDoneSCSRefeed",
					analysisName,
					config["EverDoneSCSRefeed"]
				});
			}
		}
		else
		{
			result = false;
		}
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSDisableAnalyticsSCSFeeding) && !result)
		{
			config[triggerRefeedParameter] = bool.TrueString;
			ULS.SendTraceTag(18630018u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "SCS feeding is enabled for analysis {0}, but refeed has never been done. Triggering refeed of all items in the cache by enabling {1}.", new object[2] { analysisName, triggerRefeedParameter });
			return true;
		}
		return false;
	}

	internal static bool PostFullSCSRefeed(Dictionary<string, string> config, string triggerRefeedParameter, string analysisName)
	{
		bool result = false;
		if (config.ContainsKey(triggerRefeedParameter))
		{
			if (!bool.TryParse(config[triggerRefeedParameter], out result))
			{
				ULS.SendTraceTag(18630019u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)10, "Failed parsing the parameter {0} for analysis {1}. Expected value is true/false. Actual value is: {2}.", new object[3]
				{
					triggerRefeedParameter,
					analysisName,
					config[triggerRefeedParameter]
				});
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSDisableAnalyticsSCSFeeding) && result)
			{
				config["EverDoneSCSRefeed"] = bool.TrueString;
				config[triggerRefeedParameter] = bool.FalseString;
				ULS.SendTraceTag(18630020u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "SCS refeeding has been done for analysis {0}. Enabling {1} and disabling {2}.", new object[3] { analysisName, "EverDoneSCSRefeed", triggerRefeedParameter });
				return true;
			}
		}
		return false;
	}
}
