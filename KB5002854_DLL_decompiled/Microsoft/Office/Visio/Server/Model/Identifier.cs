using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Identifier : FormulaToken, IEquatable<FormulaToken>
{
	private string name;

	public string Name => name;

	public TokenType TokenType => TokenType.Identifier;

	public Unit Unit => Unit.None;

	public Identifier(string name)
	{
		this.name = name;
	}

	public string ToString(EntryContext context)
	{
		return name;
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Identifier)
		{
			return false;
		}
		return name == ((Identifier)other).name;
	}
}
