using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class MetaType : ValueNode
{
	internal const int NoTypeId = -1;

	private readonly int typeId;

	private readonly int baseTypeId;

	private readonly Type systemType;

	private readonly bool isExtension;

	private readonly List<MetaPropertyGroup> propertyGroups;

	private readonly Dictionary<string, MetaProperty> propertyNameTable;

	private Func<Entry, MetaObject> objectConstructor;

	private Func<MetaType, MetaProperty, string, ValueNode> nodeConstructor;

	private bool hasNameIndexer;

	private int lastPropertyId = -1;

	private int byteCount = 6;

	private int refCount;

	public int TypeId => typeId;

	public int BaseTypeId => baseTypeId;

	public Type SystemType => systemType;

	public bool IsCore => !isExtension;

	public bool IsExtension => isExtension;

	public bool IsAbstract => objectConstructor == null;

	public int PropertyGroupCount => propertyGroups.Count;

	internal Func<VirtualEntry, MetaObject> ObjectConstructor => objectConstructor;

	internal Func<MetaType, MetaProperty, string, ValueNode> NodeConstructor => nodeConstructor;

	internal int LastPropertyId => lastPropertyId;

	internal int ByteCount => byteCount;

	internal int RefCount => refCount;

	internal MetaType(int typeId, int baseTypeId, Type systemType)
	{
		this.typeId = typeId;
		this.baseTypeId = baseTypeId;
		this.systemType = systemType;
		isExtension = systemType == null;
		propertyGroups = new List<MetaPropertyGroup>();
		propertyNameTable = new Dictionary<string, MetaProperty>(StringComparer.OrdinalIgnoreCase);
	}

	internal MetaType(MetaType source)
	{
		typeId = source.typeId;
		baseTypeId = source.baseTypeId;
		systemType = source.systemType;
		isExtension = true;
		propertyGroups = CloneGroups(source.propertyGroups);
		propertyNameTable = new Dictionary<string, MetaProperty>(source.propertyNameTable);
		objectConstructor = source.objectConstructor;
		nodeConstructor = source.nodeConstructor;
		hasNameIndexer = source.hasNameIndexer;
		lastPropertyId = source.lastPropertyId;
		byteCount = source.byteCount;
		refCount = source.refCount;
	}

	public static MetaType Register(Type systemType, int baseTypeId, TypeMetadata metadata = null)
	{
		MetaType metaType = MetadataRegistry.RegisterType(systemType, baseTypeId);
		if (metadata != null)
		{
			metaType.objectConstructor = metadata.ObjectConstructor;
			metaType.nodeConstructor = metadata.NodeConstructor;
		}
		return metaType;
	}

	public static MetaType RegisterEx(Type systemType = null)
	{
		return MetadataRegistry.RegisterTypeEx(systemType);
	}

	public static MetaType FromTypeId(int typeId)
	{
		return MetadataRegistry.GetMetaType(typeId);
	}

	public static bool IsAssignableFrom(int typeId, MetaType metaType)
	{
		if (typeId == -1)
		{
			throw new ArgumentException(null, "typeId");
		}
		if (metaType == null)
		{
			throw new ArgumentNullException("metaType");
		}
		if (typeId == metaType.TypeId)
		{
			return true;
		}
		if (typeId == metaType.baseTypeId)
		{
			return true;
		}
		return false;
	}

	public Position TryResolvePropertyId(int id)
	{
		int count = propertyGroups.Count;
		checked
		{
			for (int i = 0; i < count; i++)
			{
				MetaPropertyGroup metaPropertyGroup = propertyGroups[i];
				if (metaPropertyGroup != null && id >= metaPropertyGroup.FirstIndex)
				{
					int num = id - metaPropertyGroup.FirstIndex;
					if (num < metaPropertyGroup.MaxCapacity)
					{
						return new Position(i, num);
					}
				}
			}
			return Position.Invalid;
		}
	}

	public MetaProperty GetPropertyAtPosition(Position position)
	{
		return propertyGroups[position.Group].GetPropertyAtIndex(position.Index);
	}

	public MetaProperty TryGetPropertyAtPosition(Position position)
	{
		if (position.Group >= 0 && position.Group < propertyGroups.Count)
		{
			MetaPropertyGroup metaPropertyGroup = propertyGroups[position.Group];
			if (metaPropertyGroup != null)
			{
				if (position.Index != 65535)
				{
					return metaPropertyGroup.TryGetPropertyAtIndex(position.Index);
				}
				MetaProperty firstProperty = metaPropertyGroup.FirstProperty;
				if (firstProperty.IsIndexer)
				{
					return firstProperty;
				}
			}
		}
		return null;
	}

	public MetaProperty GetPropertyByName(string name)
	{
		return propertyNameTable[name];
	}

	public MetaProperty TryGetPropertyByName(string name)
	{
		Position position;
		return TryGetPropertyByName(name, out position);
	}

	public MetaProperty TryGetPropertyByName(string name, out Position position)
	{
		if (propertyNameTable.TryGetValue(name, out var value))
		{
			position = value.Position;
			return value;
		}
		position = Position.Invalid;
		return null;
	}

	public MetaProperty TryGetPropertyById(int id)
	{
		Position position;
		return TryGetPropertyById(id, out position);
	}

	public MetaProperty TryGetPropertyById(int id, out Position position)
	{
		int count = propertyGroups.Count;
		checked
		{
			for (int i = 0; i < count; i++)
			{
				MetaPropertyGroup metaPropertyGroup = propertyGroups[i];
				if (metaPropertyGroup != null && id >= metaPropertyGroup.FirstIndex)
				{
					int num = id - metaPropertyGroup.FirstIndex;
					if (num < metaPropertyGroup.MaxCapacity)
					{
						position = new Position(i, num);
						return metaPropertyGroup.GetPropertyAtIndex(num);
					}
				}
			}
			position = Position.Invalid;
			return null;
		}
	}

	public MetaProperty TryGetProperty(object hint)
	{
		Position position;
		return TryGetProperty(hint, out position);
	}

	public MetaProperty TryGetProperty(object hint, out Position position)
	{
		switch (Type.GetTypeCode(hint.GetType()))
		{
		case TypeCode.Int32:
			return TryGetPropertyById((int)hint, out position);
		case TypeCode.String:
			return TryGetPropertyByName((string)hint, out position);
		case TypeCode.Object:
			if (hint is IPositionProvider positionProvider)
			{
				position = positionProvider.Position;
				return TryGetPropertyAtPosition(position);
			}
			break;
		}
		throw new ArgumentException(null, "hint");
	}

	public void IterateProperties(Action<MetaProperty> action)
	{
		int count = propertyGroups.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			propertyGroups[i]?.IterateProperties(action);
		}
	}

	public override MetaProperty GetMetaProperty()
	{
		return null;
	}

	public override MetaType GetMetaType()
	{
		return this;
	}

	protected internal override int PrimitiveGetEntryGroupCount()
	{
		return PropertyGroupCount;
	}

	protected internal override int PrimitiveGetEntryCount(int group)
	{
		MetaPropertyGroup propertyGroup = GetPropertyGroup(group);
		MetaProperty firstProperty = propertyGroup.FirstProperty;
		if (!firstProperty.IsIndexer)
		{
			return propertyGroup.MaxCapacity;
		}
		return 0;
	}

	protected internal override Entry PrimitiveGetEntry(Position position)
	{
		return GetPropertyAtPosition(position);
	}

	protected internal override EntryFlags TryGetValue(Position position, out bool value)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		value = (bool)propertyAtPosition.DefaultValue;
		return EntryFlags.Value;
	}

	protected internal override EntryFlags TryGetValue(Position position, out byte value)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		value = (byte)propertyAtPosition.DefaultValue;
		return EntryFlags.Value;
	}

	protected internal override EntryFlags TryGetValue(Position position, out short value)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		value = (short)propertyAtPosition.DefaultValue;
		return EntryFlags.Value;
	}

	protected internal override EntryFlags TryGetValue(Position position, out ushort value)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		value = (ushort)propertyAtPosition.DefaultValue;
		return EntryFlags.Value;
	}

	protected internal override EntryFlags TryGetValue(Position position, out int value)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		value = (int)propertyAtPosition.DefaultValue;
		return EntryFlags.Value;
	}

	protected internal override EntryFlags TryGetValue(Position position, out uint value)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		value = (uint)propertyAtPosition.DefaultValue;
		return EntryFlags.Value;
	}

	protected internal override EntryFlags TryGetValue(Position position, out double value)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		value = (double)propertyAtPosition.DefaultValue;
		return EntryFlags.Value;
	}

	protected internal override EntryFlags TryGetValue(Position position, out Color value)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		value = (Color)propertyAtPosition.DefaultValue;
		return EntryFlags.Value;
	}

	protected internal override object PrimitiveGetValue(Position position)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		return propertyAtPosition.DefaultToken.GetTokenValue(EntryContext.Empty);
	}

	protected internal override void PrimitiveSetValue(Position position, object value)
	{
		throw new InvalidOperationException();
	}

	protected internal override FormulaToken PrimitiveGetToken(Position position)
	{
		return PrimitiveGetValueToken(position);
	}

	protected internal override ValueToken PrimitiveGetValueToken(Position position)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		return propertyAtPosition.DefaultToken;
	}

	protected internal override void PrimitiveSetToken(Position position, FormulaToken token)
	{
		throw new InvalidOperationException();
	}

	protected internal override FormulaBase PrimitiveGetFormula(Position position)
	{
		MetaProperty propertyAtPosition = GetPropertyAtPosition(position);
		return propertyAtPosition.DefaultFormula;
	}

	protected internal override void PrimitiveSetFormula(Position position, FormulaBase formula)
	{
		throw new InvalidOperationException();
	}

	protected internal override ErrorCode PrimitiveGetErrorCode(Position position)
	{
		return ErrorCode.NoError;
	}

	protected internal override void PrimitiveSetErrorCode(Position position, ErrorCode errorCode)
	{
		throw new InvalidOperationException();
	}

	protected internal override PropertyRefCollection PrimitiveGetDependents(Position position)
	{
		return null;
	}

	protected internal override void PrimitiveSetDependents(Position position, PropertyRefCollection dependents)
	{
		throw new InvalidOperationException();
	}

	protected internal override bool PrimitiveInsertDependent(Position position, PropertyRef dependent)
	{
		throw new InvalidOperationException();
	}

	protected internal override bool PrimitiveRemoveDependent(Position position, PropertyRef dependent)
	{
		throw new InvalidOperationException();
	}

	protected internal override void TrimExcess()
	{
		throw new InvalidOperationException();
	}

	protected internal override ValueNode Clone()
	{
		throw new InvalidOperationException();
	}

	internal MetaPropertyGroup GetPropertyGroup(int index)
	{
		return propertyGroups[index];
	}

	internal void RegisterProperty(MetaProperty property)
	{
		if (property.OwnerTypeId == -1)
		{
			AddNewProperty(property);
			property.OwnerTypeId = TypeId;
		}
		else
		{
			AddBaseProperty(property);
		}
		if (property.IsNameIndexer)
		{
			hasNameIndexer = true;
		}
	}

	internal MetaObject CreateObject(Entry entry)
	{
		if (objectConstructor != null)
		{
			return objectConstructor(entry);
		}
		throw new InvalidOperationException();
	}

	internal ValueNode CreateNode(MetaProperty property, string name = null)
	{
		if (nodeConstructor != null)
		{
			return nodeConstructor(this, property, name);
		}
		if (hasNameIndexer)
		{
			return new MapValueNode(this, property);
		}
		if (property != null && property.IsNameIndexer)
		{
			return new NamedValueNode(this, property, name);
		}
		return new GenericValueNode(this, property);
	}

	private static List<MetaPropertyGroup> CloneGroups(List<MetaPropertyGroup> source)
	{
		List<MetaPropertyGroup> list = new List<MetaPropertyGroup>(source.Count);
		for (int i = 0; i < source.Count; i = checked(i + 1))
		{
			MetaPropertyGroup metaPropertyGroup = source[i];
			if (metaPropertyGroup != null)
			{
				list.Add(metaPropertyGroup.Clone());
			}
			else
			{
				list.Add(null);
			}
		}
		return list;
	}

	private void AddNewProperty(MetaProperty property)
	{
		if (propertyNameTable.ContainsKey(property.Name))
		{
			throw new ArgumentException(null, "property");
		}
		int count = propertyGroups.Count;
		checked
		{
			MetaPropertyGroup metaPropertyGroup = ((count > 0) ? propertyGroups[count - 1] : null);
			if (property.Index == -1)
			{
				if (!property.IsExtension)
				{
					throw new ArgumentException(null, "property");
				}
				property.Index = lastPropertyId + 1;
			}
			else if (metaPropertyGroup != null && property.Index <= metaPropertyGroup.LastIndex)
			{
				throw new ArgumentException(null, "property");
			}
			propertyNameTable[property.Name] = property;
			if (metaPropertyGroup != null && metaPropertyGroup.TryAdd(property))
			{
				int index = (property.IsIndexer ? 65535 : (metaPropertyGroup.MaxCapacity - 1));
				property.Position = new Position(count - 1, index);
			}
			else
			{
				propertyGroups.Add(MetaPropertyGroup.Create(property));
				int index2 = (property.IsIndexer ? 65535 : 0);
				property.Position = new Position(count, index2);
				byteCount = 6;
				refCount = 0;
			}
			lastPropertyId = property.Index;
			property.RefOffset = refCount;
			property.ByteOffset = byteCount;
			byteCount += property.ByteCount;
			refCount += property.RefCount;
		}
	}

	private void AddBaseProperty(MetaProperty property)
	{
		if (property.OwnerTypeId != baseTypeId)
		{
			throw new ArgumentException(null, "property");
		}
		if (propertyNameTable.ContainsKey(property.Name))
		{
			throw new ArgumentException(null, "property");
		}
		int num = property.Position.Group;
		checked
		{
			int num2 = propertyGroups.Count - 1;
			if (num < num2)
			{
				throw new ArgumentException(null, "property");
			}
			if (num == num2)
			{
				MetaPropertyGroup metaPropertyGroup = propertyGroups[num2];
				if (!metaPropertyGroup.TryAdd(property))
				{
					throw new ArgumentException(null, "property");
				}
			}
			else
			{
				for (num2++; num2 < num; num2++)
				{
					propertyGroups.Add(null);
				}
				propertyGroups.Add(MetaPropertyGroup.Create(property));
				byteCount = 6;
				refCount = 0;
			}
			propertyNameTable[property.Name] = property;
			lastPropertyId = property.Index;
			byteCount += property.ByteCount;
			refCount += property.RefCount;
		}
	}
}
