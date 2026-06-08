using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Utils.Topology;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchIndexSystemDao : BaseDao<SearchIndexSystemInfo>
{
	private class SearchIndexSystemDaoHelper : DaoHelper<SearchIndexSystemInfo>
	{
		private readonly string constellationName;

		internal SearchIndexSystemDaoHelper(string constellationName)
		{
			this.constellationName = constellationName;
		}

		protected override void IterateFields(SearchIndexSystemInfo t, Action<string, object> func)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			string persistedIndexSystemName = GetPersistedIndexSystemName(t.IndexSystemName, constellationName);
			func("Id", t.Id);
			func("Type", t.Type);
			func("IndexSystemName", persistedIndexSystemName);
			func("SizeCategory", t.MaxPartitions);
			func("State", t.State);
			func("Ordinal", t.Ordinal);
			func("Size", 0);
			func("QueryLoad", 0);
			func("Partitions", SerializePartitions(t));
			func("LastCrawlCheckTime", (int)(t.LastCrawlCheckTime - SearchIndexSystemInfo.UnixEpoch).TotalSeconds);
		}

		protected override void IterateFields(Action<string> func)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			IterateFields(new SearchIndexSystemInfo("", 0), delegate(string s, object o)
			{
				func(s);
			});
		}
	}

	private const string TableName = "MSSIndexSystemData";

	private readonly string constellationName;

	private readonly SearchIndexSystemDaoHelper helper;

	private static string SerializePartitions(SearchIndexSystemInfo info)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SearchIndexPartitionInfo indexPartition in info.IndexPartitions)
		{
			stringBuilder.Append(indexPartition.Ordinal);
			stringBuilder.Append(':');
			stringBuilder.Append(string.Join(",", indexPartition.ComponentOrdinals));
			stringBuilder.Append(';');
		}
		return stringBuilder.ToString();
	}

	private static IEnumerable<SearchIndexPartitionInfo> ParsePartitions(string partitionList)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		List<SearchIndexPartitionInfo> list = new List<SearchIndexPartitionInfo>();
		string[] array = partitionList.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(':');
			SearchIndexPartitionInfo val = new SearchIndexPartitionInfo(int.Parse(array3[0], NumberStyles.None));
			if (array3.Any())
			{
				string[] array4 = array3[1].Split(',');
				foreach (string s in array4)
				{
					val.ComponentOrdinals.Add(int.Parse(s, NumberStyles.None));
				}
			}
			list.Add(val);
		}
		return list;
	}

	public SearchIndexSystemDao(ISearchServiceApplicationAccessor ssa, string constellationName)
		: base(ssa)
	{
		this.constellationName = constellationName;
		helper = new SearchIndexSystemDaoHelper(constellationName);
	}

	public bool TableExists()
	{
		return base.SqlSession.HasTable("MSSIndexSystemData");
	}

	public override SearchIndexSystemInfo Load(Guid guid)
	{
		return LoadFirst("SELECT * FROM MSSIndexSystemData WHERE Id = @Id", new Dictionary<string, object> { { "@Id", guid } });
	}

	public override List<SearchIndexSystemInfo> LoadAllForParent(Guid parentGuid)
	{
		throw new NotImplementedException();
	}

	public SearchIndexSystemInfo Load(string indexSystemName)
	{
		string persistedIndexSystemName = GetPersistedIndexSystemName(indexSystemName, constellationName);
		return LoadFirst("SELECT * FROM MSSIndexSystemData WHERE IndexSystemName = @IndexSystemName", new Dictionary<string, object> { { "@IndexSystemName", persistedIndexSystemName } });
	}

	public List<SearchIndexSystemInfo> LoadAll()
	{
		return (from info in LoadAll("SELECT * FROM MSSIndexSystemData", new Dictionary<string, object>())
			where info != null
			select info).ToList();
	}

	public override void Store(SearchIndexSystemInfo t)
	{
		helper.Store(base.SqlSession, "MSSIndexSystemData", t);
	}

	public void Delete(SearchIndexSystemInfo indexSystem)
	{
		using SqlCommand sqlCommand = new SqlCommand("DELETE FROM MSSIndexSystemData WHERE Id = @IndexSystemId");
		sqlCommand.Parameters.AddWithValue("@IndexSystemId", indexSystem.Id);
		base.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	public void Update(SearchIndexSystemInfo nw, SearchIndexSystemInfo old)
	{
		helper.UpdateData(base.SqlSession, "MSSIndexSystemData", nw, old);
	}

	protected override SearchIndexSystemInfo Load(IDataRecord record)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		string persistedValue = (string)record["IndexSystemName"];
		string constellationNameFromPersistedValue = GetConstellationNameFromPersistedValue(persistedValue);
		if (IsIndexConstellation(constellationName) ? (!constellationName.Equals(constellationNameFromPersistedValue, StringComparison.OrdinalIgnoreCase)) : (constellationNameFromPersistedValue != null))
		{
			return null;
		}
		SearchIndexSystemInfo val = new SearchIndexSystemInfo((Guid)record["Id"], GetIndexSystemNameFromPersistedValue(persistedValue), (int)record["Ordinal"], (IndexSystemIndexType)record["Type"]);
		val.State = (long)record["State"];
		DateTime unixEpoch = SearchIndexSystemInfo.UnixEpoch;
		val.LastCrawlCheckTime = unixEpoch.AddSeconds((int)record["LastCrawlCheckTime"]);
		val.MaxPartitions = (int)record["SizeCategory"];
		SearchIndexSystemInfo val2 = val;
		val2.IndexPartitions.AddRange(ParsePartitions((string)record["Partitions"]));
		return val2;
	}

	private static bool IsIndexConstellation(string constellationName)
	{
		return constellationName?.StartsWith("i", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	private static string GetPersistedIndexSystemName(string indexSystemName, string constellationName)
	{
		if (!IsIndexConstellation(constellationName))
		{
			return indexSystemName;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { constellationName, indexSystemName });
	}

	private static string GetIndexSystemNameFromPersistedValue(string persistedValue)
	{
		string[] array = persistedValue.Split('_');
		if (array.Length <= 1)
		{
			return persistedValue;
		}
		return array[1];
	}

	private static string GetConstellationNameFromPersistedValue(string persistedValue)
	{
		string[] array = persistedValue.Split('_');
		if (array.Length <= 1)
		{
			return null;
		}
		return array[0];
	}
}
