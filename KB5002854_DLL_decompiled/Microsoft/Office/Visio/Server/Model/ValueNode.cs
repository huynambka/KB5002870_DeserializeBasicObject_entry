using System;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class ValueNode : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	[Browsable(false)]
	public virtual string NodeName => null;

	TokenType FormulaToken.TokenType => TokenType.Composite;

	Unit FormulaToken.Unit => Unit.None;

	internal static ValueNode FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return (ValueNode)buffer.ReadObject(position.RefOffset);
	}

	public abstract MetaType GetMetaType();

	public abstract MetaProperty GetMetaProperty();

	public virtual bool TryResolveIndex(int index, out Position position)
	{
		position = GetMetaType().TryResolvePropertyId(index);
		return Position.IsValid(position);
	}

	public virtual bool TryResolveName(string name, out Position position)
	{
		MetaProperty metaProperty = GetMetaType().TryGetPropertyByName(name);
		if (metaProperty != null && !metaProperty.IsIndexer)
		{
			position = metaProperty.Position;
			return true;
		}
		position = Position.Invalid;
		return false;
	}

	object ValueToken.GetTokenValue(EntryContext context)
	{
		return this;
	}

	protected internal abstract int PrimitiveGetEntryGroupCount();

	protected internal abstract int PrimitiveGetEntryCount(int group);

	protected internal abstract Entry PrimitiveGetEntry(Position position);

	protected internal abstract FormulaToken PrimitiveGetToken(Position position);

	protected internal abstract ValueToken PrimitiveGetValueToken(Position position);

	protected internal abstract void PrimitiveSetToken(Position position, FormulaToken token);

	protected internal abstract EntryFlags TryGetValue(Position position, out bool value);

	protected internal abstract EntryFlags TryGetValue(Position position, out byte value);

	protected internal abstract EntryFlags TryGetValue(Position position, out short value);

	protected internal abstract EntryFlags TryGetValue(Position position, out ushort value);

	protected internal abstract EntryFlags TryGetValue(Position position, out int value);

	protected internal abstract EntryFlags TryGetValue(Position position, out uint value);

	protected internal abstract EntryFlags TryGetValue(Position position, out double value);

	protected internal abstract EntryFlags TryGetValue(Position position, out Color value);

	protected internal abstract object PrimitiveGetValue(Position position);

	protected internal abstract void PrimitiveSetValue(Position position, object value);

	protected internal abstract FormulaBase PrimitiveGetFormula(Position position);

	protected internal abstract void PrimitiveSetFormula(Position position, FormulaBase formula);

	protected internal abstract ErrorCode PrimitiveGetErrorCode(Position position);

	protected internal abstract void PrimitiveSetErrorCode(Position position, ErrorCode errorCode);

	protected internal abstract PropertyRefCollection PrimitiveGetDependents(Position position);

	protected internal abstract void PrimitiveSetDependents(Position position, PropertyRefCollection dependents);

	protected internal abstract bool PrimitiveInsertDependent(Position position, PropertyRef dependent);

	protected internal abstract bool PrimitiveRemoveDependent(Position position, PropertyRef dependent);

	protected internal abstract void TrimExcess();

	protected internal abstract ValueNode Clone();

	public string ToString(EntryContext context)
	{
		Type systemType = GetMetaType().SystemType;
		if (systemType != null)
		{
			return systemType.FullName;
		}
		return string.Empty;
	}

	internal virtual void Merge(ValueNode source)
	{
		throw new InvalidOperationException();
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		return object.ReferenceEquals(this, other);
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		ValueNode valueNode = (ValueNode)valueToken;
		if (MetaType.IsAssignableFrom(GetMetaType().TypeId, valueNode.GetMetaType()))
		{
			return valueNode;
		}
		throw new ArgumentException("Not assignable", "valueToken");
	}

	int ISerializableToken.GetByteCount()
	{
		return 0;
	}

	int ISerializableToken.GetRefCount()
	{
		return 1;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteObject(this, position.RefOffset);
	}
}
