using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class BasicFormula : FormulaBase
{
	private BasicFormula(ValueToken valueToken)
		: base((ISerializableToken)valueToken)
	{
	}

	public static BasicFormula Create(ValueToken valueToken)
	{
		if (valueToken.TokenType == TokenType.Variant)
		{
			VariantToken variantToken = (VariantToken)(object)valueToken;
			if (variantToken.ValueToken == null)
			{
				return new BasicFormula(EmptyValue.Instance);
			}
			return new BasicFormula(variantToken.ValueToken);
		}
		return new BasicFormula(valueToken);
	}

	public override FormulaToken Evaluate(EntryContext context)
	{
		return base.FirstToken;
	}

	public override void IteratePredecessors(Action<PropertyRef> action, EntryContext context)
	{
	}

	public override string ToString()
	{
		return base.FirstToken.ToString();
	}
}
