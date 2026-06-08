using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TextFormula : FormulaBase
{
	public TextFormula(string text)
		: base(FormulaType.Generic, new TString(text))
	{
	}

	public static FormulaBase FromString(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			SpecialStringId specialStringId = Helper.GetSpecialStringId(str);
			if (SpecialStringId.InheritedFormula != specialStringId)
			{
				if (SpecialStringId.NoFormulaFormula != specialStringId)
				{
					return new TextFormula(str);
				}
				return EmptyFormula.Instance;
			}
		}
		return null;
	}

	public override FormulaToken Evaluate(EntryContext context)
	{
		throw new InvalidOperationException();
	}

	public override void IteratePredecessors(Action<PropertyRef> action, EntryContext context)
	{
		throw new InvalidOperationException();
	}

	public override string ToString()
	{
		return ((TString)(object)base.FirstToken).Value;
	}
}
