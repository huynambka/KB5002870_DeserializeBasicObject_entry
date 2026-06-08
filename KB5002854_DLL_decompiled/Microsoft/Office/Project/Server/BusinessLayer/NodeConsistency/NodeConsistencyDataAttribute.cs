using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal sealed class NodeConsistencyDataAttribute : Attribute
{
	private readonly NodeConsistencyDataTypes _type;

	private readonly int _ordinal;

	private readonly string _name;

	private readonly string _sqlName;

	public NodeConsistencyDataTypes Type => _type;

	public int Ordinal => _ordinal;

	public string Name => _name;

	public string SqlName => _sqlName;

	public NodeConsistencyDataAttribute(NodeConsistencyDataTypes type, int ordinal, string name, string sqlName)
	{
		_type = type;
		_ordinal = ordinal;
		_name = name;
		_sqlName = sqlName;
	}
}
