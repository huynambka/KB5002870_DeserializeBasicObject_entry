using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchTopologyDao : BaseDao<SearchTopology>
{
	private const string FieldTopologyId = "TopologyId";

	private const string FieldConstellationName = "ConstellationName";

	private const string FieldConstellationType = "ConstellationType";

	private const string FieldCreationDate = "CreationDate";

	private const string FieldState = "State";

	private readonly SearchTopologyManager manager;

	private static readonly Version ContellationNameVersion = new Version("16.0.77.0");

	private static readonly Guid DontReadConstellationNamesFromDbOnSearchTopologyHydrationKillSwitch = new Guid("75ef0f6e-75a1-4dbe-92e5-9983ad206206");

	public SearchTopologyDao(SearchTopologyManager manager)
		: base(manager.SearchApplicationAccessor)
	{
		this.manager = manager;
	}

	public override SearchTopology Load(Guid guid)
	{
		return LoadFirst("SELECT * FROM MSSTopologyState WHERE TopologyId = @TopologyId", new Dictionary<string, object> { { "@TopologyId", guid } });
	}

	public SearchTopology LoadActive()
	{
		return LoadFirst("SELECT * FROM MSSTopologyState WHERE State = @State OR State = @State2 ORDER BY State", new Dictionary<string, object>
		{
			{ "@State", 1 },
			{ "@State2", 3 }
		});
	}

	public List<SearchTopology> LoadAllActive()
	{
		return LoadAll("SELECT * FROM MSSTopologyState WHERE State = @State OR State = @State2 ORDER BY State", new Dictionary<string, object>
		{
			{ "@State", 1 },
			{ "@State2", 3 }
		});
	}

	public override List<SearchTopology> LoadAllForParent(Guid parentGuid)
	{
		return LoadAll("SELECT * FROM MSSTopologyState ORDER BY CreationDate");
	}

	public List<string> LoadAllConstellationNames()
	{
		List<string> list = new List<string>();
		using SqlCommand command = new SqlCommand("SELECT DISTINCT ConstellationName FROM MSSTopologyState WHERE ConstellationName IS NOT NULL");
		using IDataReader dataReader = base.SqlSession.ExecuteReader(command);
		while (dataReader.Read())
		{
			list.Add((string)dataReader["ConstellationName"]);
		}
		return list;
	}

	public override void Store(SearchTopology t)
	{
		string cmdText;
		if (DbHasConstellationName())
		{
			if (t.TopologyId == default(Guid))
			{
				t.TopologyId = base.SqlSession.GetNewGuid();
				cmdText = "INSERT INTO MSSTopologyState (TopologyId, ConstellationName, ConstellationType, CreationDate, State) VALUES (@TopologyId, @ConstellationName, @ConstellationType, @CreationDate, @State)";
			}
			else
			{
				cmdText = "UPDATE MSSTopologyState SET ConstellationName = @ConstellationName, ConstellationType = @ConstellationType, CreationDate = @CreationDate, State = @State WHERE TopologyId = @TopologyId";
			}
		}
		else if (t.TopologyId == default(Guid))
		{
			t.TopologyId = base.SqlSession.GetNewGuid();
			cmdText = "INSERT INTO MSSTopologyState (TopologyId, CreationDate, State) VALUES (@TopologyId, @CreationDate, @State)";
		}
		else
		{
			cmdText = "UPDATE MSSTopologyState SET CreationDate = @CreationDate, State = @State WHERE TopologyId = @TopologyId";
		}
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.AddWithValue("@TopologyId", t.TopologyId);
		if (DbHasConstellationName())
		{
			sqlCommand.Parameters.AddWithValue("@ConstellationName", t.ConstellationName);
			sqlCommand.Parameters.AddWithValue("@ConstellationType", t.ConstellationType);
		}
		sqlCommand.Parameters.AddWithValue("@CreationDate", t.CreationDate);
		sqlCommand.Parameters.AddWithValue("@State", t.State);
		base.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	protected override SearchTopology Load(IDataRecord record)
	{
		ConstellationTypes constellationType = (DbHasConstellationName() ? ((ConstellationTypes)record["ConstellationType"]) : ConstellationTypes.Full);
		SearchTopology.ComponentValueProviderDelegate componentValueProvider = (Guid topologyId) => new ComponentDao(SsaAccessor).LoadAllForParent(topologyId);
		if (SPKillSwitch.IsActivated(DontReadConstellationNamesFromDbOnSearchTopologyHydrationKillSwitch, "9/5/2016", "FAST_DontReadConstellationNamesFromDbOnSearchTopologyHydration"))
		{
			SearchTopology searchTopology = new SearchTopology(manager, constellationType, componentValueProvider);
			searchTopology.TopologyId = (Guid)record["TopologyId"];
			searchTopology.ConstellationName = ((!DbHasConstellationName()) ? null : ((record["ConstellationName"] is DBNull) ? null : ((string)record["ConstellationName"])));
			searchTopology.CreationDate = (DateTime)record["CreationDate"];
			searchTopology.State = (SearchTopologyState)record["State"];
			return searchTopology;
		}
		return new SearchTopology(manager, constellationType, componentValueProvider, (Guid)record["TopologyId"], (!DbHasConstellationName()) ? null : ((record["ConstellationName"] is DBNull) ? null : ((string)record["ConstellationName"])), (DateTime)record["CreationDate"], (SearchTopologyState)record["State"]);
	}

	public override void LoadReferences(SearchTopology topology)
	{
		if (SPKillSwitch.IsActivated(SearchTopology.LazyLoadingKillSwitch, "2016-06-22", "FASTSFX_LazyLoading"))
		{
			ULS.SendTraceTag(19416908u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "KillSwitch for Lazy loading active. Loading references for SearchTopology Id={0}", topology.TopologyId);
			topology.Components = new ComponentDao(SsaAccessor).LoadAllForParent(topology.TopologyId);
		}
	}

	public bool Delete(SearchTopology t)
	{
		using SqlCommand sqlCommand = new SqlCommand("DELETE FROM MSSTopologyState WHERE TopologyId = @TopologyId");
		sqlCommand.Parameters.AddWithValue("@TopologyId", t.TopologyId);
		return base.SqlSession.ExecuteNonQuery(sqlCommand) > 0;
	}

	private bool DbHasConstellationName()
	{
		return manager.SearchApplication.SearchAdminDatabase.GetDBVersion() >= ContellationNameVersion;
	}
}
