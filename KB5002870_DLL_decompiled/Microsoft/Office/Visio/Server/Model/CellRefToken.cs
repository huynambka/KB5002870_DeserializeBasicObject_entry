using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class CellRefToken : ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public const byte ByteCount = 0;

	public const byte RefCount = 1;

	private PropertyRef propertyRef;

	public TokenType TokenType => TokenType.CellRef;

	public Unit Unit => Unit.None;

	internal PropertyRef OwnerPropertyRef
	{
		get
		{
			return propertyRef;
		}
		set
		{
			propertyRef = value;
		}
	}

	internal CellRefToken(PropertyRef pRef)
	{
		propertyRef = pRef;
	}

	public static CellRefToken FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return (CellRefToken)buffer.ReadObject(position.RefOffset);
	}

	public object GetTokenValue(EntryContext context)
	{
		return context.VObject.GetVirtualTree(propertyRef.TreeRef).RetrieveValue(propertyRef.TreePath);
	}

	public FormulaToken DerefToken(EntryContext context)
	{
		return context.VObject.GetVirtualTree(propertyRef.TreeRef).RetrieveToken(propertyRef.TreePath);
	}

	public string ToString(EntryContext context)
	{
		return PropertySheet.TreePathToString(context.VObject, context.TreePath);
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		return this == other;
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
