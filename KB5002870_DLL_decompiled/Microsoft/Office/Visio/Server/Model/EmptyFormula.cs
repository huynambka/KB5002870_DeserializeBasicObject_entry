using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class EmptyFormula : FormulaBase
{
	public static readonly EmptyFormula Instance = new EmptyFormula();

	private EmptyFormula()
	{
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
		return "No Formula";
	}
}
