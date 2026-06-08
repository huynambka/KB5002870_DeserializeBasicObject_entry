using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class EmptyValue : ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private const string EmptyString = "Empty";

	public static readonly EmptyValue Instance = new EmptyValue();

	public TokenType TokenType => TokenType.Empty;

	public Unit Unit => Unit.None;

	private EmptyValue()
	{
	}

	public object GetTokenValue(EntryContext context)
	{
		return this;
	}

	public string ToString(EntryContext context)
	{
		return string.Empty;
	}

	public override string ToString()
	{
		return "Empty";
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		return object.ReferenceEquals(this, other);
	}

	int ISerializableToken.GetByteCount()
	{
		return 0;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
	}
}
