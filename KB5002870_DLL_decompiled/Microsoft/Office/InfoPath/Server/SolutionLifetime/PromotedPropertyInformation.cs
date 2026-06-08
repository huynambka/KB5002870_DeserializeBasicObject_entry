using System;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class PromotedPropertyInformation : IBinaryDeserializable, IBinarySerializable
{
	private string _name;

	private string _columnName;

	private string _node;

	private string _type;

	private bool _isReadOnly;

	private string _columnTemplate;

	private string _aggregation;

	internal string PropName
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	internal string ColumnName
	{
		get
		{
			return _columnName;
		}
		set
		{
			_columnName = value;
		}
	}

	internal string Node
	{
		get
		{
			return _node;
		}
		set
		{
			_node = value;
		}
	}

	internal string Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	internal bool IsReadOnly
	{
		get
		{
			return _isReadOnly;
		}
		set
		{
			_isReadOnly = value;
		}
	}

	internal string ColumnTemplate
	{
		get
		{
			return _columnTemplate;
		}
		set
		{
			_columnTemplate = value;
		}
	}

	internal string Aggregation
	{
		get
		{
			return _aggregation;
		}
		set
		{
			_aggregation = value;
		}
	}

	void IBinaryDeserializable.Deserialize(EnhancedBinaryReader reader)
	{
		PropName = reader.ReadStringOrNull();
		ColumnName = reader.ReadStringOrNull();
		Node = reader.ReadStringOrNull();
		Type = reader.ReadStringOrNull();
		IsReadOnly = reader.ReadBoolean();
		ColumnTemplate = reader.ReadStringOrNull();
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(PropName);
		writer.WriteStringOrNull(ColumnName);
		writer.WriteStringOrNull(Node);
		writer.WriteStringOrNull(Type);
		writer.Write(IsReadOnly);
		writer.WriteStringOrNull(ColumnTemplate);
	}
}
