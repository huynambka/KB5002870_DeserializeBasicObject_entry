using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class MapValueNode : GenericValueNode
{
	private Dictionary<string, Position> entries;

	internal MapValueNode(MetaType metaType, MetaProperty metaProperty)
		: base(metaType, metaProperty)
	{
	}

	private MapValueNode(MapValueNode source)
		: base(source)
	{
		entries = source.entries;
	}

	public override bool TryResolveName(string name, out Position position)
	{
		if (entries != null)
		{
			return entries.TryGetValue(name, out position);
		}
		position = Position.Invalid;
		return false;
	}

	protected internal override void PrimitiveSetValue(Position position, object value)
	{
		if (value is INameProvider { Name: not null } nameProvider)
		{
			if (entries == null)
			{
				entries = new Dictionary<string, Position>(StringComparer.OrdinalIgnoreCase);
			}
			entries[nameProvider.Name] = position;
		}
		base.PrimitiveSetValue(position, value);
	}

	protected internal override ValueNode Clone()
	{
		return new MapValueNode(this);
	}

	internal override void Merge(ValueNode source)
	{
		MapValueNode mapValueNode = (MapValueNode)source;
		base.Merge((ValueNode)mapValueNode);
		if (entries == null)
		{
			if (mapValueNode.entries != null)
			{
				entries = new Dictionary<string, Position>(mapValueNode.entries, StringComparer.OrdinalIgnoreCase);
			}
		}
		else
		{
			if (mapValueNode.entries == null)
			{
				return;
			}
			foreach (KeyValuePair<string, Position> entry in mapValueNode.entries)
			{
				entries[entry.Key] = entry.Value;
			}
		}
	}
}
