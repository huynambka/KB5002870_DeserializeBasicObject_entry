using System;
using System.Collections;

namespace Microsoft.Office.Visio.Server.Model;

internal static class ValueNodeExtensions
{
	public static bool TryResolveEntryId(this ValueNode node, object entryId, out Position position)
	{
		switch (Type.GetTypeCode(entryId.GetType()))
		{
		case TypeCode.Int32:
			return node.TryResolveIndex((int)entryId, out position);
		case TypeCode.String:
			return node.TryResolveName((string)entryId, out position);
		case TypeCode.Object:
			if (entryId is IPositionProvider positionProvider)
			{
				MetaProperty metaProperty = node.GetMetaType().TryGetPropertyAtPosition(positionProvider.Position);
				if (metaProperty != null)
				{
					position = positionProvider.Position;
					return true;
				}
			}
			position = Position.Invalid;
			return false;
		default:
			position = Position.Invalid;
			return false;
		}
	}

	public static int GetEntryCount(this ValueNode node, int group)
	{
		if (group < 0 || group >= node.GetMetaType().PropertyGroupCount)
		{
			throw new ArgumentException(null, "group");
		}
		return node.PrimitiveGetEntryCount(group);
	}

	public static IEnumerator GetValueEnumerator(this ValueNode node, int group)
	{
		int count = node.GetEntryCount(group);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			object value = node.GetValueAtPosition(new Position(group, i));
			if (!Entry.IsMissingValue(value))
			{
				yield return value;
			}
		}
	}

	public static ValueNode EnsureNodeById(this ValueNode node, object entryId, int metaTypeId = -1, string name = null)
	{
		switch (Type.GetTypeCode(entryId.GetType()))
		{
		case TypeCode.Int32:
			return node.EnsureNodeAtIndex((int)entryId, metaTypeId, name);
		case TypeCode.String:
			return node.EnsureNodeByName((string)entryId, metaTypeId);
		case TypeCode.Object:
			if (entryId is IPositionProvider positionProvider)
			{
				return node.EnsureNodeAtPosition(positionProvider.Position, metaTypeId, name);
			}
			break;
		}
		throw new ArgumentException(null, "entryId");
	}

	public static ValueNode EnsureNodeAtPosition(this ValueNode parent, Position position, int metaTypeId = -1, string name = null)
	{
		MetaProperty metaProperty = parent.GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty == null)
		{
			throw new ArgumentException(null, "position");
		}
		if (!metaProperty.IsComposite)
		{
			throw new ArgumentException(null, "position");
		}
		object obj = parent.PrimitiveGetValue(position);
		if (!Entry.IsMissingValue(obj))
		{
			return (ValueNode)obj;
		}
		MetaType metaType = MetaType.FromTypeId(metaProperty.MetaTypeId);
		if (metaType.IsAbstract && metaTypeId != -1)
		{
			metaType = MetaType.FromTypeId(metaTypeId);
		}
		ValueNode valueNode = metaType.CreateNode(metaProperty, name);
		parent.PrimitiveSetValue(position, valueNode);
		return valueNode;
	}

	public static ValueNode EnsureNode(this ValueNode node, MetaProperty property, int metaTypeId = -1, string name = null)
	{
		if (property.IsIndexer)
		{
			throw new ArgumentException(null, "property");
		}
		return node.EnsureNodeAtPosition(property.Position, metaTypeId, name);
	}

	public static ValueNode EnsureNodeAtIndex(this ValueNode node, int index, int metaTypeId = -1, string name = null)
	{
		if (!node.TryResolveIndex(index, out var position))
		{
			throw new ArgumentException(null, "index");
		}
		return node.EnsureNodeAtPosition(position, metaTypeId, name);
	}

	public static ValueNode EnsureNodeByName(this ValueNode node, string name, int metaTypeId = -1)
	{
		if (!node.TryResolveName(name, out var position))
		{
			throw new ArgumentException(null, "name");
		}
		return node.EnsureNodeAtPosition(position, metaTypeId, name);
	}

	public static object GetValueById(this ValueNode node, object entryId)
	{
		switch (Type.GetTypeCode(entryId.GetType()))
		{
		case TypeCode.Int32:
			return node.GetValueAtIndex((int)entryId);
		case TypeCode.String:
			return node.GetValueByName((string)entryId);
		case TypeCode.Object:
			if (entryId is IPositionProvider positionProvider)
			{
				return node.GetValueAtPosition(positionProvider.Position);
			}
			break;
		}
		throw new ArgumentException(null, "entryId");
	}

	public static object GetValueAtPosition(this ValueNode node, Position position)
	{
		if (position.Group < 0 || position.Group >= node.GetMetaType().PropertyGroupCount)
		{
			throw new ArgumentException(null, "position");
		}
		if (position.Index < 0)
		{
			throw new ArgumentException(null, "position");
		}
		return node.PrimitiveGetValue(position);
	}

	public static object GetValue(this ValueNode node, MetaProperty property)
	{
		if (property.IsIndexer)
		{
			throw new ArgumentException(null, "property");
		}
		return node.GetValueAtPosition(property.Position);
	}

	public static object GetValueAtIndex(this ValueNode node, int index)
	{
		if (!node.TryResolveIndex(index, out var position))
		{
			throw new ArgumentException(null, "index");
		}
		return node.PrimitiveGetValue(position);
	}

	public static object GetValueByName(this ValueNode node, string name)
	{
		if (!node.TryResolveName(name, out var position))
		{
			throw new ArgumentException(null, "name");
		}
		return node.PrimitiveGetValue(position);
	}

	public static void SetValueById(this ValueNode node, object entryId, object value)
	{
		switch (Type.GetTypeCode(entryId.GetType()))
		{
		case TypeCode.Int32:
			node.SetValueAtIndex((int)entryId, value);
			break;
		case TypeCode.String:
			node.SetValueByName((string)entryId, value);
			break;
		case TypeCode.Object:
			if (entryId is IPositionProvider positionProvider)
			{
				node.SetValueAtPosition(positionProvider.Position, value);
				break;
			}
			throw new ArgumentException(null, "entryId");
		default:
			throw new ArgumentException(null, "entryId");
		}
	}

	public static void SetValueAtPosition(this ValueNode node, Position position, object value)
	{
		MetaProperty metaProperty = node.GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty == null)
		{
			throw new ArgumentException(null, "position");
		}
		if (metaProperty.IsComposite && !Entry.IsDeletedValue(value))
		{
			throw new ArgumentException(null, "position");
		}
		node.PrimitiveSetValue(position, value);
	}

	public static void SetValue(this ValueNode node, MetaProperty property, object value)
	{
		if (property.IsIndexer)
		{
			throw new ArgumentException(null, "property");
		}
		node.SetValueAtPosition(property.Position, value);
	}

	public static void SetValueAtIndex(this ValueNode node, int index, object value)
	{
		if (!node.TryResolveIndex(index, out var position))
		{
			throw new ArgumentException(null, "index");
		}
		node.SetValueAtPosition(position, value);
	}

	public static void SetValueByName(this ValueNode node, string name, object value)
	{
		if (!node.TryResolveName(name, out var position))
		{
			throw new ArgumentException(null, "name");
		}
		node.SetValueAtPosition(position, value);
	}

	public static Entry GetEntryById(this ValueNode node, object entryId)
	{
		switch (Type.GetTypeCode(entryId.GetType()))
		{
		case TypeCode.Int32:
			return node.GetEntryAtIndex((int)entryId);
		case TypeCode.String:
			return node.GetEntryByName((string)entryId);
		case TypeCode.Object:
			if (entryId is IPositionProvider positionProvider)
			{
				return node.GetEntryAtPosition(positionProvider.Position);
			}
			break;
		}
		throw new ArgumentException(null, "entryId");
	}

	public static Entry GetEntryAtPosition(this ValueNode node, Position position)
	{
		if (position.Group < 0 || position.Group >= node.GetMetaType().PropertyGroupCount)
		{
			throw new ArgumentException(null, "position");
		}
		if (position.Index < 0)
		{
			throw new ArgumentException(null, "position");
		}
		return node.PrimitiveGetEntry(position);
	}

	public static Entry GetEntry(this ValueNode node, MetaProperty property)
	{
		if (property.IsIndexer)
		{
			throw new ArgumentException(null, "property");
		}
		return node.GetEntryAtPosition(property.Position);
	}

	public static Entry GetEntryAtIndex(this ValueNode node, int index)
	{
		if (!node.TryResolveIndex(index, out var position))
		{
			throw new ArgumentException(null, "index");
		}
		return node.PrimitiveGetEntry(position);
	}

	public static Entry GetEntryByName(this ValueNode node, string name)
	{
		if (!node.TryResolveName(name, out var position))
		{
			throw new ArgumentException(null, "name");
		}
		return node.PrimitiveGetEntry(position);
	}
}
