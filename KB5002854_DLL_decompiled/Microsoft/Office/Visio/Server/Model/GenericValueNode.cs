using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal class GenericValueNode : ValueNode
{
	private class RenderingEqualityComparerImpl : IEqualityComparer<ValueToken>
	{
		public bool Equals(ValueToken token1, ValueToken token2)
		{
			if (!(token1 is GenericValueNode valueNode))
			{
				return object.ReferenceEquals(token1, token2);
			}
			if (!(token2 is GenericValueNode valueNode2))
			{
				return false;
			}
			return GenericValueNode.Equals(valueNode, valueNode2);
		}

		public int GetHashCode(ValueToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			return token.GetHashCode();
		}
	}

	internal static readonly IEqualityComparer<ValueToken> RenderingEqualityComparer = new RenderingEqualityComparerImpl();

	private MetaType metaType;

	private MetaProperty metaProperty;

	private EntryGroup[] entryGroups;

	internal GenericValueNode(MetaType metaType, MetaProperty metaProperty)
	{
		if (metaType == null)
		{
			throw new ArgumentNullException("metaType");
		}
		if (metaProperty != null && !MetaType.IsAssignableFrom(metaProperty.MetaTypeId, metaType))
		{
			throw new ArgumentException(null, "metaProperty");
		}
		this.metaType = metaType;
		this.metaProperty = metaProperty;
		entryGroups = new EntryGroup[this.metaType.PropertyGroupCount];
	}

	protected GenericValueNode(GenericValueNode source)
	{
		metaType = source.metaType;
		metaProperty = source.metaProperty;
		entryGroups = new EntryGroup[source.entryGroups.Length];
		for (int i = 0; i < entryGroups.Length; i = checked(i + 1))
		{
			ref EntryGroup reference = ref entryGroups[i];
			reference = source.entryGroups[i].Clone();
		}
	}

	public override MetaType GetMetaType()
	{
		return metaType;
	}

	public override MetaProperty GetMetaProperty()
	{
		return metaProperty;
	}

	protected internal override int PrimitiveGetEntryGroupCount()
	{
		return entryGroups.Length;
	}

	protected internal override int PrimitiveGetEntryCount(int group)
	{
		MetaPropertyGroup propertyGroup = GetMetaType().GetPropertyGroup(group);
		if (propertyGroup != null)
		{
			return entryGroups[group].GetEntryCount(propertyGroup);
		}
		return 0;
	}

	protected internal override Entry PrimitiveGetEntry(Position position)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			ValueToken valueToken = entryGroups[position.Group].GetValueToken(metaProperty, position.Index);
			if (!Entry.IsEmptyValue(valueToken))
			{
				return new EntryProxy(metaProperty, this, position);
			}
		}
		return null;
	}

	protected internal override EntryFlags TryGetValue(Position position, out bool value)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].TryGetValue(metaProperty, position.Index, out value);
		}
		value = false;
		return EntryFlags.Empty;
	}

	protected internal override EntryFlags TryGetValue(Position position, out byte value)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].TryGetValue(metaProperty, position.Index, out value);
		}
		value = 0;
		return EntryFlags.Empty;
	}

	protected internal override EntryFlags TryGetValue(Position position, out short value)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].TryGetValue(metaProperty, position.Index, out value);
		}
		value = 0;
		return EntryFlags.Empty;
	}

	protected internal override EntryFlags TryGetValue(Position position, out ushort value)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].TryGetValue(metaProperty, position.Index, out value);
		}
		value = 0;
		return EntryFlags.Empty;
	}

	protected internal override EntryFlags TryGetValue(Position position, out int value)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].TryGetValue(metaProperty, position.Index, out value);
		}
		value = 0;
		return EntryFlags.Empty;
	}

	protected internal override EntryFlags TryGetValue(Position position, out uint value)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].TryGetValue(metaProperty, position.Index, out value);
		}
		value = 0u;
		return EntryFlags.Empty;
	}

	protected internal override EntryFlags TryGetValue(Position position, out double value)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].TryGetValue(metaProperty, position.Index, out value);
		}
		value = 0.0;
		return EntryFlags.Empty;
	}

	protected internal override EntryFlags TryGetValue(Position position, out Color value)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].TryGetValue(metaProperty, position.Index, out value);
		}
		value = Color.Empty;
		return EntryFlags.Empty;
	}

	protected internal override object PrimitiveGetValue(Position position)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].GetValue(metaProperty, position.Index);
		}
		return EmptyValue.Instance;
	}

	protected internal override void PrimitiveSetValue(Position position, object value)
	{
		MetaProperty propertyAtPosition = GetMetaType().GetPropertyAtPosition(position);
		entryGroups[position.Group].SetValue(propertyAtPosition, position.Index, value);
	}

	protected internal override FormulaToken PrimitiveGetToken(Position position)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].GetToken(metaProperty, position.Index);
		}
		return null;
	}

	protected internal override ValueToken PrimitiveGetValueToken(Position position)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].GetValueToken(metaProperty, position.Index);
		}
		return null;
	}

	protected internal override void PrimitiveSetToken(Position position, FormulaToken token)
	{
		MetaProperty propertyAtPosition = GetMetaType().GetPropertyAtPosition(position);
		entryGroups[position.Group].SetToken(propertyAtPosition, position.Index, token);
	}

	protected internal override FormulaBase PrimitiveGetFormula(Position position)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].GetFormula(metaProperty, position.Index);
		}
		return null;
	}

	protected internal override void PrimitiveSetFormula(Position position, FormulaBase formula)
	{
		MetaProperty propertyAtPosition = GetMetaType().GetPropertyAtPosition(position);
		entryGroups[position.Group].SetFormula(propertyAtPosition, position.Index, formula);
	}

	protected internal override ErrorCode PrimitiveGetErrorCode(Position position)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].GetErrorCode(metaProperty, position.Index);
		}
		return ErrorCode.NoError;
	}

	protected internal override void PrimitiveSetErrorCode(Position position, ErrorCode errorCode)
	{
		MetaProperty propertyAtPosition = GetMetaType().GetPropertyAtPosition(position);
		entryGroups[position.Group].SetErrorCode(propertyAtPosition, position.Index, errorCode);
	}

	protected internal override PropertyRefCollection PrimitiveGetDependents(Position position)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyAtPosition(position);
		if (metaProperty != null)
		{
			return entryGroups[position.Group].GetDependents(position.Index);
		}
		return null;
	}

	protected internal override void PrimitiveSetDependents(Position position, PropertyRefCollection dependents)
	{
		entryGroups[position.Group].SetDependents(position.Index, dependents);
	}

	protected internal override bool PrimitiveInsertDependent(Position position, PropertyRef dependent)
	{
		return entryGroups[position.Group].InsertDependent(position.Index, dependent);
	}

	protected internal override bool PrimitiveRemoveDependent(Position position, PropertyRef dependent)
	{
		return entryGroups[position.Group].RemoveDependent(position.Index, dependent);
	}

	protected internal override void TrimExcess()
	{
		for (int i = 0; i < entryGroups.Length; i = checked(i + 1))
		{
			entryGroups[i].TrimExcess();
		}
	}

	protected internal override ValueNode Clone()
	{
		return new GenericValueNode(this);
	}

	public override bool Equals(object other)
	{
		return Equals(this, other as GenericValueNode);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	internal static bool Equals(GenericValueNode valueNode1, GenericValueNode valueNode2)
	{
		int num = valueNode1.entryGroups.Length;
		if (valueNode2.entryGroups.Length != num)
		{
			return false;
		}
		for (int i = 0; i < num; i = checked(i + 1))
		{
			if (!EntryGroup.Equals(valueNode1.entryGroups[i], valueNode2.entryGroups[i]))
			{
				return false;
			}
		}
		return true;
	}

	internal static bool Equals(GenericValueNode valueNode1, GenericValueNode valueNode2, MetaProperty property)
	{
		int num = valueNode1.entryGroups.Length;
		if (valueNode2.entryGroups.Length != num)
		{
			return false;
		}
		int num2 = property.Position.Group;
		checked
		{
			for (int i = 0; i < num2; i++)
			{
				if (!EntryGroup.Equals(valueNode1.entryGroups[i], valueNode2.entryGroups[i]))
				{
					return false;
				}
			}
			if (!EntryGroup.Equals(valueNode1.entryGroups[num2], valueNode2.entryGroups[num2], property))
			{
				return false;
			}
			for (int j = num2 + 1; j < num; j++)
			{
				if (!EntryGroup.Equals(valueNode1.entryGroups[j], valueNode2.entryGroups[j]))
				{
					return false;
				}
			}
			return true;
		}
	}

	internal override void Merge(ValueNode source)
	{
		GenericValueNode genericValueNode = (GenericValueNode)source;
		MetaType metaType = GetMetaType();
		for (int i = 0; i < metaType.PropertyGroupCount; i = checked(i + 1))
		{
			MetaPropertyGroup propertyGroup = metaType.GetPropertyGroup(i);
			if (propertyGroup.FirstProperty.IsIndexer)
			{
				entryGroups[i].MergeIndexerGroup(genericValueNode.entryGroups[i], (IndexerPropertyGroup)propertyGroup);
			}
			else
			{
				entryGroups[i].MergePropertyGroup(genericValueNode.entryGroups[i], (RegularPropertyGroup)propertyGroup);
			}
		}
	}
}
