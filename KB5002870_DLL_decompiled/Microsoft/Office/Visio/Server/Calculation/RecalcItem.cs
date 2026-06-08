using System;
using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal sealed class RecalcItem
{
	internal sealed class Comparer : IEqualityComparer<RecalcItem>
	{
		public bool Equals(RecalcItem x, RecalcItem y)
		{
			if (x == null)
			{
				throw new ArgumentNullException("x");
			}
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			return x.Equals(y);
		}

		public int GetHashCode(RecalcItem i)
		{
			if (i == null)
			{
				throw new ArgumentNullException("i");
			}
			return i.GetHashCode();
		}
	}

	private const int MaxRecalcCount = 40;

	private readonly PropertyRef propertyRef;

	private int recalcCount;

	private RecalcState state;

	internal RecalcState State
	{
		get
		{
			return state;
		}
		set
		{
			state = value;
		}
	}

	internal RecalcItem(PropertyRef propertyRef)
	{
		this.propertyRef = propertyRef;
		recalcCount = 0;
		state = RecalcState.Unsolved;
	}

	internal void Recalculate(VObject context)
	{
		if (state != RecalcState.Unsolved)
		{
			return;
		}
		if (checked(++recalcCount) > 40)
		{
			state = RecalcState.Cyclic;
			return;
		}
		VirtualValueTree virtualTree = context.GetVirtualTree(propertyRef.TreeRef);
		PositionTreePath treePath = propertyRef.TreePath;
		FormulaBase formulaBase = virtualTree.RetrieveFormula(propertyRef.TreePath);
		if (formulaBase == null)
		{
			state = RecalcState.Error;
			string text = "Recalc: failed to get a formula for a recalc item.";
			Logger.Current.LogMessageTag(1443027u, LogCategory.Recalc, LogTraceLevel.Verbose, text);
			throw new InvalidOperationException(text);
		}
		EntryContext context2 = new EntryContext((VObject)virtualTree, treePath);
		FormulaToken formulaToken = formulaBase.Evaluate(context2);
		if (formulaToken == null || formulaToken.IsError())
		{
			state = RecalcState.Error;
			return;
		}
		switch (formulaToken.TokenType)
		{
		case TokenType.Empty:
			state = RecalcState.Error;
			return;
		case TokenType.NOP:
			Logger.Current.LogMessageTag(1443028u, LogCategory.Recalc, LogTraceLevel.Verbose, "Recalc failed: Unsupported function");
			return;
		}
		bool flag = false;
		if (checked((short)(formulaBase.FormulaType & FormulaType.Guard)) != 0)
		{
			flag = true;
			formulaBase.FormulaType = (FormulaType)checked((short)(formulaBase.FormulaType ^ FormulaType.Guard));
		}
		virtualTree.SetValue(treePath, formulaToken, allowChaining: false);
		if (flag)
		{
			formulaBase.FormulaType = (FormulaType)checked((short)(formulaBase.FormulaType | FormulaType.Guard));
		}
		if (!formulaToken.IsError())
		{
			state = RecalcState.Solved;
		}
		else
		{
			state = RecalcState.Error;
		}
	}

	public override int GetHashCode()
	{
		return propertyRef.GetHashCode();
	}

	public bool Equals(RecalcItem other)
	{
		return propertyRef.CompareTo(other.propertyRef) == 0;
	}
}
