using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class ComponentPropertyDao : BaseDao<Tuple<Guid, string, string>>
{
	private const string FieldComponentId = "ComponentId";

	private const string FieldProperty = "Property";

	private const string FieldValue = "Value";

	public ComponentPropertyDao(ISearchServiceApplicationAccessor ssa)
		: base(ssa)
	{
	}

	public override Tuple<Guid, string, string> Load(Guid guid)
	{
		throw new NotImplementedException();
	}

	public override List<Tuple<Guid, string, string>> LoadAllForParent(Guid parentGuid)
	{
		return LoadAll("SELECT * FROM MSSTopologyComponentProperty WHERE ComponentId = @ComponentId", new Dictionary<string, object> { { "@ComponentId", parentGuid } });
	}

	public void DeleteAllForParent(Guid componentId)
	{
		using SqlCommand sqlCommand = new SqlCommand("DELETE FROM MSSTopologyComponentProperty WHERE ComponentId = @ComponentId");
		sqlCommand.Parameters.AddWithValue("@ComponentId", componentId);
		base.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	public override void Store(Tuple<Guid, string, string> t)
	{
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO MSSTopologyComponentProperty (ComponentId, Property, Value) VALUES (@ComponentId, @Property, @Value)");
		sqlCommand.Parameters.AddWithValue("@ComponentId", t.Item1);
		sqlCommand.Parameters.AddWithValue("@Property", t.Item2);
		sqlCommand.Parameters.AddWithValue("@Value", t.Item3);
		base.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	protected override Tuple<Guid, string, string> Load(IDataRecord record)
	{
		return new Tuple<Guid, string, string>((Guid)record["ComponentId"], (string)record["Property"], (string)record["Value"]);
	}
}
