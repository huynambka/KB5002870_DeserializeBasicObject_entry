using System;

namespace Microsoft.Office.Visio.Server.Model;

internal class FunctionRefToken : FunctionToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private VObject owner;

	public override TokenType TokenType => TokenType.FunctionRefs;

	internal VObject Owner
	{
		get
		{
			return owner;
		}
		set
		{
			owner = value;
		}
	}

	internal FunctionRefToken(VObject owner, int functionID, uint paramCount)
		: base(functionID, paramCount)
	{
		this.owner = owner;
	}

	public new static FunctionRefToken FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return (FunctionRefToken)buffer.ReadObject(position.RefOffset);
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
