using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class CachedEntry : Entry, IVirtualEntry
{
	private ValueNode cachedNode;

	private VirtualValueTree currentTree;

	private VirtualValueTree virtualTree;

	private PositionTreePath treePath;

	public override MetaProperty OwnerProperty => cachedNode.GetMetaProperty();

	public override FormulaToken Token
	{
		get
		{
			return cachedNode;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override ValueToken ValueToken => cachedNode;

	public override object Value
	{
		get
		{
			return cachedNode;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override FormulaBase Formula
	{
		get
		{
			return BasicFormula.Create(ValueToken);
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override ErrorCode ErrorCode
	{
		get
		{
			return ErrorCode.NoError;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override PropertyRefCollection Dependents
	{
		get
		{
			return null;
		}
		internal set
		{
			throw new InvalidOperationException();
		}
	}

	public ValueTree ValueTree => virtualTree;

	public ITreePath TreePath => treePath;

	public CachedEntry(ValueNode valueNode, VirtualEntry virtualEntry)
	{
		cachedNode = valueNode;
		currentTree = (virtualTree = (VirtualValueTree)virtualEntry.ValueTree);
		treePath = (PositionTreePath)(object)virtualEntry.TreePath;
	}

	public override EntryFlags TryGetValue(out bool value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out byte value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out short value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out ushort value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out int value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out uint value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out double value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out Color value)
	{
		throw new InvalidOperationException();
	}

	public override object GetValueAtPosition(Position position)
	{
		object obj = cachedNode.PrimitiveGetValue(position);
		if (!Entry.IsEmptyValue(obj))
		{
			if (Entry.IsThemedValue(obj))
			{
				ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
				cachedNode.PrimitiveSetToken(position, token);
				return GetValueAtPosition(position);
			}
			return obj;
		}
		while (currentTree != null)
		{
			ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
			currentTree = currentTree.GetPrototypeTree(treePath);
			if (valueNode != null)
			{
				cachedNode.Merge(valueNode);
				obj = valueNode.PrimitiveGetValue(position);
				if (!Entry.IsEmptyValue(obj))
				{
					return GetValueAtPosition(position);
				}
			}
		}
		MetaType metaType = cachedNode.GetMetaType();
		MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
		obj = propertyAtPosition.DefaultValue;
		if (obj is ValueNode valueNode2)
		{
			obj = valueNode2.GetMetaType().CreateNode(propertyAtPosition);
		}
		cachedNode.PrimitiveSetValue(position, obj);
		return GetValueAtPosition(position);
	}

	public override EntryFlags TryGetValueAtPosition(Position position, out bool value)
	{
		EntryFlags entryFlags = cachedNode.TryGetValue(position, out value);
		switch (entryFlags)
		{
		case EntryFlags.Themed:
		{
			ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
			cachedNode.PrimitiveSetToken(position, token);
			return TryGetValueAtPosition(position, out value);
		}
		default:
			return entryFlags;
		case EntryFlags.Empty:
		{
			currentTree = virtualTree;
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
					if (valueNode.TryGetValue(position, out value) != EntryFlags.Empty)
					{
						return TryGetValueAtPosition(position, out value);
					}
				}
			}
			MetaType metaType = cachedNode.GetMetaType();
			MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
			value = (bool)propertyAtPosition.DefaultValue;
			cachedNode.PrimitiveSetValue(position, value);
			return EntryFlags.Value;
		}
		}
	}

	public override EntryFlags TryGetValueAtPosition(Position position, out byte value)
	{
		EntryFlags entryFlags = cachedNode.TryGetValue(position, out value);
		switch (entryFlags)
		{
		case EntryFlags.Themed:
		{
			ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
			cachedNode.PrimitiveSetToken(position, token);
			return TryGetValueAtPosition(position, out value);
		}
		default:
			return entryFlags;
		case EntryFlags.Empty:
		{
			currentTree = virtualTree;
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
					if (valueNode.TryGetValue(position, out value) != EntryFlags.Empty)
					{
						return TryGetValueAtPosition(position, out value);
					}
				}
			}
			MetaType metaType = cachedNode.GetMetaType();
			MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
			value = (byte)propertyAtPosition.DefaultValue;
			cachedNode.PrimitiveSetValue(position, value);
			return EntryFlags.Value;
		}
		}
	}

	public override EntryFlags TryGetValueAtPosition(Position position, out short value)
	{
		EntryFlags entryFlags = cachedNode.TryGetValue(position, out value);
		switch (entryFlags)
		{
		case EntryFlags.Themed:
		{
			ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
			cachedNode.PrimitiveSetToken(position, token);
			return TryGetValueAtPosition(position, out value);
		}
		default:
			return entryFlags;
		case EntryFlags.Empty:
		{
			currentTree = virtualTree;
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
					if (valueNode.TryGetValue(position, out value) != EntryFlags.Empty)
					{
						return TryGetValueAtPosition(position, out value);
					}
				}
			}
			MetaType metaType = cachedNode.GetMetaType();
			MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
			value = (short)propertyAtPosition.DefaultValue;
			cachedNode.PrimitiveSetValue(position, value);
			return EntryFlags.Value;
		}
		}
	}

	public override EntryFlags TryGetValueAtPosition(Position position, out ushort value)
	{
		EntryFlags entryFlags = cachedNode.TryGetValue(position, out value);
		switch (entryFlags)
		{
		case EntryFlags.Themed:
		{
			ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
			cachedNode.PrimitiveSetToken(position, token);
			return TryGetValueAtPosition(position, out value);
		}
		default:
			return entryFlags;
		case EntryFlags.Empty:
		{
			currentTree = virtualTree;
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
					if (valueNode.TryGetValue(position, out value) != EntryFlags.Empty)
					{
						return TryGetValueAtPosition(position, out value);
					}
				}
			}
			MetaType metaType = cachedNode.GetMetaType();
			MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
			value = (ushort)propertyAtPosition.DefaultValue;
			cachedNode.PrimitiveSetValue(position, value);
			return EntryFlags.Value;
		}
		}
	}

	public override EntryFlags TryGetValueAtPosition(Position position, out int value)
	{
		EntryFlags entryFlags = cachedNode.TryGetValue(position, out value);
		switch (entryFlags)
		{
		case EntryFlags.Themed:
		{
			ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
			cachedNode.PrimitiveSetToken(position, token);
			return TryGetValueAtPosition(position, out value);
		}
		default:
			return entryFlags;
		case EntryFlags.Empty:
		{
			currentTree = virtualTree;
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
					if (valueNode.TryGetValue(position, out value) != EntryFlags.Empty)
					{
						return TryGetValueAtPosition(position, out value);
					}
				}
			}
			MetaType metaType = cachedNode.GetMetaType();
			MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
			value = (int)propertyAtPosition.DefaultValue;
			cachedNode.PrimitiveSetValue(position, value);
			return EntryFlags.Value;
		}
		}
	}

	public override EntryFlags TryGetValueAtPosition(Position position, out uint value)
	{
		EntryFlags entryFlags = cachedNode.TryGetValue(position, out value);
		switch (entryFlags)
		{
		case EntryFlags.Themed:
		{
			ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
			cachedNode.PrimitiveSetToken(position, token);
			return TryGetValueAtPosition(position, out value);
		}
		default:
			return entryFlags;
		case EntryFlags.Empty:
		{
			currentTree = virtualTree;
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
					if (valueNode.TryGetValue(position, out value) != EntryFlags.Empty)
					{
						return TryGetValueAtPosition(position, out value);
					}
				}
			}
			MetaType metaType = cachedNode.GetMetaType();
			MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
			value = (uint)propertyAtPosition.DefaultValue;
			cachedNode.PrimitiveSetValue(position, value);
			return EntryFlags.Value;
		}
		}
	}

	public override EntryFlags TryGetValueAtPosition(Position position, out double value)
	{
		EntryFlags entryFlags = cachedNode.TryGetValue(position, out value);
		switch (entryFlags)
		{
		case EntryFlags.Themed:
		{
			ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
			cachedNode.PrimitiveSetToken(position, token);
			return TryGetValueAtPosition(position, out value);
		}
		default:
			return entryFlags;
		case EntryFlags.Empty:
		{
			currentTree = virtualTree;
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
					if (valueNode.TryGetValue(position, out value) != EntryFlags.Empty)
					{
						return TryGetValueAtPosition(position, out value);
					}
				}
			}
			MetaType metaType = cachedNode.GetMetaType();
			MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
			value = (double)propertyAtPosition.DefaultValue;
			cachedNode.PrimitiveSetValue(position, value);
			return EntryFlags.Value;
		}
		}
	}

	public override EntryFlags TryGetValueAtPosition(Position position, out Color value)
	{
		EntryFlags entryFlags = cachedNode.TryGetValue(position, out value);
		switch (entryFlags)
		{
		case EntryFlags.Themed:
		{
			ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
			cachedNode.PrimitiveSetToken(position, token);
			return TryGetValueAtPosition(position, out value);
		}
		default:
			return entryFlags;
		case EntryFlags.Empty:
		{
			currentTree = virtualTree;
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
					if (valueNode.TryGetValue(position, out value) != EntryFlags.Empty)
					{
						return TryGetValueAtPosition(position, out value);
					}
				}
			}
			MetaType metaType = cachedNode.GetMetaType();
			MetaProperty propertyAtPosition = metaType.GetPropertyAtPosition(position);
			value = (Color)propertyAtPosition.DefaultValue;
			cachedNode.PrimitiveSetValue(position, value);
			return EntryFlags.Value;
		}
		}
	}

	public override void SetValueAtPosition(Position valuePosition, object value)
	{
		throw new InvalidOperationException();
	}

	public override bool InsertDependent(PropertyRef dependent)
	{
		throw new InvalidOperationException();
	}

	public override bool RemoveDependent(PropertyRef dependent)
	{
		throw new InvalidOperationException();
	}

	public override Entry Clone()
	{
		throw new InvalidOperationException();
	}

	public override Position ResolveName(string nameToResolve)
	{
		throw new InvalidOperationException();
	}

	public override int CountEntries(int group)
	{
		MetaType metaType = cachedNode.GetMetaType();
		MetaPropertyGroup propertyGroup = metaType.GetPropertyGroup(group);
		MetaProperty firstProperty = propertyGroup.FirstProperty;
		if (firstProperty.IsIndexer)
		{
			while (currentTree != null)
			{
				ValueNode valueNode = currentTree.RetrieveLocalValue(treePath) as ValueNode;
				currentTree = currentTree.GetPrototypeTree(treePath);
				if (valueNode != null)
				{
					cachedNode.Merge(valueNode);
				}
			}
			return cachedNode.GetEntryCount(group);
		}
		return propertyGroup.MaxCapacity;
	}

	public override Entry GetEntryAtPosition(Position position)
	{
		object obj = cachedNode.PrimitiveGetValue(position);
		MetaType metaType;
		MetaProperty propertyAtPosition;
		if (!Entry.IsEmptyValue(obj))
		{
			if (obj is ValueNode valueNode)
			{
				VirtualEntry virtualEntry = new VirtualEntry(virtualTree, treePath.Append(position));
				return new CachedEntry(valueNode, virtualEntry);
			}
			if (Entry.IsThemedValue(obj))
			{
				ValueToken token = SchemeManager.ComputeThemedValue((VObject)virtualTree, treePath.Append(position));
				cachedNode.PrimitiveSetToken(position, token);
			}
			metaType = cachedNode.GetMetaType();
			propertyAtPosition = metaType.GetPropertyAtPosition(position);
			return new EntryProxy(propertyAtPosition, cachedNode, position);
		}
		while (currentTree != null)
		{
			ValueNode valueNode2 = currentTree.RetrieveLocalValue(treePath) as ValueNode;
			currentTree = currentTree.GetPrototypeTree(treePath);
			if (valueNode2 != null)
			{
				cachedNode.Merge(valueNode2);
				obj = valueNode2.PrimitiveGetValue(position);
				if (!Entry.IsEmptyValue(obj))
				{
					return GetEntryAtPosition(position);
				}
			}
		}
		metaType = cachedNode.GetMetaType();
		propertyAtPosition = metaType.GetPropertyAtPosition(position);
		obj = propertyAtPosition.DefaultValue;
		if (obj is ValueNode valueNode3)
		{
			obj = valueNode3.GetMetaType().CreateNode(propertyAtPosition);
		}
		cachedNode.PrimitiveSetValue(position, obj);
		return GetEntryAtPosition(position);
	}

	public override Entry GetEntryByName(string entryName)
	{
		throw new InvalidOperationException();
	}
}
