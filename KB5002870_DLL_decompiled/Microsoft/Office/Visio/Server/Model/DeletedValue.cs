using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DeletedValue : ValueToken, FormulaToken, IEquatable<FormulaToken>
{
	private const string DeletedString = "Del";

	public static readonly DeletedValue Instance = new DeletedValue();

	public TokenType TokenType => TokenType.Deleted;

	public Unit Unit => Unit.None;

	private DeletedValue()
	{
	}

	public object GetTokenValue(EntryContext context)
	{
		return this;
	}

	public override string ToString()
	{
		return "Del";
	}

	public string ToString(EntryContext context)
	{
		return "Del";
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		return object.ReferenceEquals(this, other);
	}
}
