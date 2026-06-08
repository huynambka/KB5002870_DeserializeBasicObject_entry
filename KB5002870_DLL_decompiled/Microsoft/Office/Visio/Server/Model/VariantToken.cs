using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct VariantToken : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	internal const byte ByteCount = 0;

	internal const byte RefCount = 1;

	internal const string NullString = "null";

	public static readonly VariantToken Null = new VariantToken(null);

	private readonly ValueToken valueToken;

	public ValueToken ValueToken => valueToken;

	public TokenType TokenType => TokenType.Variant;

	public Unit Unit
	{
		get
		{
			if (valueToken == null)
			{
				return Unit.None;
			}
			return valueToken.Unit;
		}
	}

	private VariantToken(ValueToken valueToken)
	{
		this.valueToken = valueToken;
	}

	internal static ValueToken FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return (ValueToken)buffer.ReadObject(position.RefOffset);
	}

	public object GetTokenValue(EntryContext context)
	{
		if (valueToken != null)
		{
			return valueToken.GetTokenValue(context);
		}
		return null;
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Variant)
		{
			return false;
		}
		VariantToken variantToken = (VariantToken)(object)other;
		if (valueToken == null)
		{
			return variantToken.valueToken == null;
		}
		return valueToken.Equals(variantToken.valueToken);
	}

	public FormulaToken CoerceValueToken(ValueToken token, EntryContext context, ConvertOptions options = ConvertOptions.EvaluateFormula)
	{
		switch (token.TokenType)
		{
		case TokenType.Variant:
			return (VariantToken)(object)token;
		case TokenType.CellRef:
		{
			FormulaToken formulaToken = ((CellRefToken)token).DerefToken(context);
			if (formulaToken.IsError())
			{
				return formulaToken;
			}
			return new VariantToken((ValueToken)formulaToken);
		}
		default:
			return new VariantToken(token);
		}
	}

	public string ToString(EntryContext context)
	{
		if (valueToken != null)
		{
			return valueToken.ToString(context);
		}
		return string.Empty;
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
		buffer.WriteObject(valueToken, position.RefOffset);
	}
}
