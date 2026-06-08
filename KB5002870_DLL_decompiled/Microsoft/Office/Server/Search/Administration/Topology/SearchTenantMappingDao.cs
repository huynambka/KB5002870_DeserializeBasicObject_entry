using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.Utils.Topology;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchTenantMappingDao : BaseDao<SearchTenantInfo>
{
	private class SearchTenantMappingDaoHelper : DaoHelper<SearchTenantInfo>
	{
		private readonly IndexSystemIndexType indexSystemType;

		public SearchTenantMappingDaoHelper(IndexSystemIndexType type)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			indexSystemType = type;
		}

		private long ToBitMap(IEnumerable<IndexedUpdateGroup> updateGroups)
		{
			int num = 0;
			foreach (IndexedUpdateGroup updateGroup in updateGroups)
			{
				num |= 1 << updateGroup.Bit;
			}
			return num;
		}

		protected override void IterateFields(SearchTenantInfo t, Action<string, object> func)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			func("TenantId", t.TenantId);
			func("IndexSystemType", indexSystemType);
			func("IndexSystem", (t.IndexSystem != null) ? t.IndexSystem.Ordinal : (-1));
			func("ScratchIndexSystem", (t.ScratchIndexSystem != null) ? t.ScratchIndexSystem.Ordinal : (-1));
			func("IdealStateOverride", (t.IdealStateOverride != null) ? t.IdealStateOverride.Ordinal : (-1));
			func("State", t.State);
			func("TimeStamp", (int)(t.TimeStamp - UnixEpoch).TotalSeconds);
			func("CrawlStartedTimestamp", (int)(t.CrawlStartedTimestamp - UnixEpoch).TotalSeconds);
			func("Size", t.Size);
			func("ScratchSize", t.ScratchSize);
			func("QueryStatistics", t.QueryStatistics);
			func("MovePriority", t.MovePriority);
			func("PendingUpdateGroups", ToBitMap(t.PendingUpdateGroups));
		}

		protected override void IterateFields(Action<string> func)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			IterateFields(new SearchTenantInfo(Guid.Empty), delegate(string s, object o)
			{
				func(s);
			});
		}
	}

	private const string TableName = "MSSTenantMappingData";

	private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private readonly IndexSystemIndexType indexSystemType;

	private readonly SearchTenantMappingDaoHelper helper;

	private readonly IIndexSystemRepository indexSystems;

	public SearchTenantMappingDao(ISearchServiceApplicationAccessor ssa, IndexSystemIndexType indexSystemType, IIndexSystemRepository indexSystems)
		: base(ssa)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.indexSystemType = indexSystemType;
		helper = new SearchTenantMappingDaoHelper(indexSystemType);
		this.indexSystems = indexSystems;
	}

	public bool TableExists()
	{
		return base.SqlSession.HasTable("MSSTenantMappingData");
	}

	public override SearchTenantInfo Load(Guid guid)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		return LoadFirst("SELECT * FROM MSSTenantMappingData WHERE TenantId=@TenantId AND IndexSystemType=@IndexSystemType", new Dictionary<string, object>
		{
			{ "@TenantId", guid },
			{ "@IndexSystemType", indexSystemType }
		});
	}

	public override List<SearchTenantInfo> LoadAllForParent(Guid parentGuid)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		return LoadAll("SELECT * FROM MSSTenantMappingData ORDER BY IndexSystemName WHERE IndexSystemType=" + (int)indexSystemType);
	}

	public override void Store(SearchTenantInfo t)
	{
		helper.Store(base.SqlSession, "MSSTenantMappingData", t);
	}

	private SearchIndexSystemInfo GetSystem(object record)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)record;
		if (num == -1)
		{
			return null;
		}
		return indexSystems.Get(num, indexSystemType);
	}

	private IEnumerable<IndexedUpdateGroup> GetUpdateGroups(int bitMap)
	{
		List<IndexedUpdateGroup> list = new List<IndexedUpdateGroup>();
		IndexedUpdateGroup[] allGroups = IndexedUpdateGroup.AllGroups;
		foreach (IndexedUpdateGroup val in allGroups)
		{
			if ((bitMap & (1 << val.Bit)) > 0)
			{
				list.Add(val);
			}
		}
		return list;
	}

	protected override SearchTenantInfo Load(IDataRecord record)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		SearchTenantInfo val = new SearchTenantInfo((Guid)record["TenantId"], GetSystem(record["IndexSystem"]));
		val.ScratchIndexSystem = GetSystem(record["ScratchIndexSystem"]);
		val.IdealStateOverride = GetSystem(record["IdealStateOverride"]);
		val.State = (TenantMappingState)record["State"];
		val.TimeStamp = UnixEpoch.AddSeconds((int)record["Timestamp"]);
		val.CrawlStartedTimestamp = UnixEpoch.AddSeconds((int)record["CrawlStartedTimestamp"]);
		val.Size = (int)record["Size"];
		val.ScratchSize = (int)record["ScratchSize"];
		val.MovePriority = (int)record["MovePriority"];
		val.QueryStatistics = (int)record["QueryStatistics"];
		SearchTenantInfo val2 = val;
		val2.PendingUpdateGroups.UnionWith(GetUpdateGroups((int)record["PendingUpdateGroups"]));
		return val2;
	}

	public List<SearchTenantInfo> GetTenantsForIndexSystem(SearchIndexSystemInfo indexSystem)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		return LoadAll("SELECT * FROM MSSTenantMappingData WHERE IndexSystem=@Ordinal AND IndexSystemType=@Type", new Dictionary<string, object>
		{
			{ "@Ordinal", indexSystem.Ordinal },
			{
				"@Type",
				(int)indexSystemType
			}
		});
	}

	public List<SearchTenantInfo> GetAll()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		return LoadAll("SELECT * FROM MSSTenantMappingData WHERE IndexSystemType=@Type", new Dictionary<string, object> { 
		{
			"@Type",
			(int)indexSystemType
		} });
	}

	public void Update(SearchTenantInfo newTenantMappingInfo, SearchTenantInfo oldTenantMappingInfo)
	{
		helper.UpdateData(base.SqlSession, "MSSTenantMappingData", newTenantMappingInfo, oldTenantMappingInfo);
	}

	public void ClearAll()
	{
		using SqlCommand command = new SqlCommand("DELETE FROM MSSTenantMappingData");
		base.SqlSession.ExecuteNonQuery(command);
	}
}
