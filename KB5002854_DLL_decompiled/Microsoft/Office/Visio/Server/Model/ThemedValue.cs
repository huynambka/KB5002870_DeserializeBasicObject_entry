using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ThemedValue : ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	internal const string ThemedString = "Themed";

	public static readonly ThemedValue Instance = new ThemedValue();

	public TokenType TokenType => TokenType.Themed;

	public Unit Unit => Unit.None;

	private ThemedValue()
	{
	}

	public static ValueToken GetValueToken(EntryContext context)
	{
		return SchemeManager.ComputeThemedValue(context.VObject, context.TreePath);
	}

	public object GetTokenValue(EntryContext context)
	{
		return this;
	}

	public override string ToString()
	{
		return "Themed";
	}

	public string ToString(EntryContext context)
	{
		return "Themed";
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
		return 1;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteObject(this, position.RefOffset);
	}
}
