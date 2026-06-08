using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class ComponentDao : BaseDao<Component>
{
	private const string FieldType = "Type";

	private const string FieldComponentId = "ComponentId";

	private const string FieldTopologyId = "TopologyId";

	private const string FieldName = "Name";

	private const string FieldServerId = "ServerId";

	private static readonly Dictionary<int, Type> ComponentTypes = new Dictionary<int, Type>
	{
		{
			1,
			typeof(AdminComponent)
		},
		{
			2,
			typeof(ContentProcessingComponent)
		},
		{
			3,
			typeof(QueryProcessingComponent)
		},
		{
			4,
			typeof(IndexComponent)
		},
		{
			5,
			typeof(CrawlComponent)
		},
		{
			6,
			typeof(AnalyticsProcessingComponent)
		}
	};

	public ComponentDao(ISearchServiceApplicationAccessor ssa)
		: base(ssa)
	{
	}

	public override Component Load(Guid guid)
	{
		return LoadFirst("SELECT * FROM MSSTopologyComponent WHERE ComponentId = @ComponentId", new Dictionary<string, object> { { "@ComponentId", guid } });
	}

	public override List<Component> LoadAllForParent(Guid parentGuid)
	{
		return LoadAll("SELECT * FROM MSSTopologyComponent WHERE TopologyId = @TopologyId", new Dictionary<string, object> { { "@TopologyId", parentGuid } });
	}

	public override void Store(Component component)
	{
		string cmdText;
		if (component.ComponentId == default(Guid))
		{
			component.ComponentId = base.SqlSession.GetNewGuid();
			cmdText = "INSERT INTO MSSTopologyComponent (Type, TopologyId, Name, ServerId, ComponentId) VALUES (@Type, @TopologyId, @Name, @ServerId, @ComponentId)";
		}
		else
		{
			cmdText = "UPDATE MSSTopologyComponent SET Type = @Type, TopologyId = @TopologyId, Name = @Name, ServerId = @ServerId WHERE ComponentId = @ComponentId";
		}
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.Parameters.AddWithValue("@ComponentId", component.ComponentId);
			sqlCommand.Parameters.AddWithValue("@Type", ComponentTypes.First((KeyValuePair<int, Type> kv) => kv.Value == component.GetType()).Key);
			sqlCommand.Parameters.AddWithValue("@TopologyId", component.TopologyId);
			sqlCommand.Parameters.AddWithValue("@Name", component.Name);
			sqlCommand.Parameters.AddWithValue("@ServerId", component.ServerId);
			base.SqlSession.ExecuteNonQuery(sqlCommand);
		}
		Dictionary<string, string> properties = component.Properties;
		ComponentPropertyDao componentPropertyDao = new ComponentPropertyDao(SsaAccessor);
		componentPropertyDao.DeleteAllForParent(component.ComponentId);
		foreach (KeyValuePair<string, string> item in properties)
		{
			componentPropertyDao.Store(new Tuple<Guid, string, string>(component.ComponentId, item.Key, item.Value));
		}
	}

	protected override Component Load(IDataRecord record)
	{
		Type type = ComponentTypes[(int)record["Type"]];
		Component component = (Component)Activator.CreateInstance(type);
		component.ComponentId = (Guid)record["ComponentId"];
		component.TopologyId = (Guid)record["TopologyId"];
		component.ServerId = (Guid)record["ServerId"];
		component.Name = (string)record["Name"];
		component.PropertyValueProvider = delegate(Guid componentId)
		{
			List<Tuple<Guid, string, string>> source = new ComponentPropertyDao(SsaAccessor).LoadAllForParent(componentId);
			return source.ToDictionary((Tuple<Guid, string, string> property) => property.Item2, (Tuple<Guid, string, string> property) => property.Item3);
		};
		return component;
	}

	public override void LoadReferences(Component component)
	{
		if (SPKillSwitch.IsActivated(SearchTopology.LazyLoadingKillSwitch, "2016-06-22", "FASTSFX_LazyLoading"))
		{
			ULS.SendTraceTag(19416905u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "KillSwitch for Lazy loading active. Loading references for Component Id={0}", component.ComponentId);
			List<Tuple<Guid, string, string>> source = new ComponentPropertyDao(SsaAccessor).LoadAllForParent(component.ComponentId);
			component.Properties = source.ToDictionary((Tuple<Guid, string, string> property) => property.Item2, (Tuple<Guid, string, string> property) => property.Item3);
		}
	}

	public bool Delete(Component component)
	{
		using SqlCommand sqlCommand = new SqlCommand("DELETE FROM MSSTopologyComponent WHERE ComponentId = @ComponentId");
		sqlCommand.Parameters.AddWithValue("@ComponentId", component.ComponentId);
		return base.SqlSession.ExecuteNonQuery(sqlCommand) > 0;
	}
}
