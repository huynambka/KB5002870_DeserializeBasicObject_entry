using System;
using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal sealed class Formula : FormulaBase, IFormulaProvider
{
	internal new static readonly IFormulaProvider Provider = new Formula();

	private Formula(FormulaBuffer buffer)
		: base(buffer)
	{
	}

	private Formula()
	{
	}

	public static Formula Parse(string text, EntryContext context)
	{
		using FormulaParser formulaParser = new FormulaParser(text, context);
		try
		{
			FormulaBuffer formulaBuffer = formulaParser.Parse();
			if (!formulaBuffer.IsEmpty)
			{
				return new Formula(formulaBuffer);
			}
			return null;
		}
		catch (FormulaParseException ex)
		{
			Logger.Current.LogMessageTag(1624204u, LogCategory.Parser, LogTraceLevel.Verbose, "Failed parsing a formula {0}. \n Exception is thrown : {1}. Exception Type : {2}", text, ex.ToString(), ex.GetType());
			return null;
		}
		catch (Exception ex2)
		{
			Logger.Current.LogMessageTag(1647070u, LogCategory.Parser, LogTraceLevel.Verbose, "Failed parsing a formula {0}. \n Unexpected exception is thrown : {1}. Exception Type : {2}", text, ex2.ToString(), ex2.GetType());
			throw;
		}
	}

	public static FormulaToken ParseToSingleNumberToken(string text)
	{
		using FormulaParser formulaParser = new FormulaParser(text, EntryContext.Empty);
		return formulaParser.ParseToUnitNumber();
	}

	public override FormulaToken Evaluate(EntryContext context)
	{
		FormulaEvaluator formulaEvaluator = new FormulaEvaluator(context);
		try
		{
			return formulaEvaluator.Evaluate(base.Tokens);
		}
		catch (Exception ex)
		{
			Logger.Current.LogMessageTag(1647071u, LogCategory.Recalc, LogTraceLevel.Verbose, "Unexpected exception is thrown in FormulaEvaluator : {0}", ex.ToString());
			throw;
		}
	}

	public override void IteratePredecessors(Action<PropertyRef> action, EntryContext context)
	{
		Stack<FormulaToken> stack = new Stack<FormulaToken>();
		CellRefToken lastCellRefToken = null;
		IEnumerator<FormulaToken> tokens = base.Tokens;
		while (tokens.MoveNext())
		{
			if (tokens.Current.TokenType == TokenType.CellRef)
			{
				CellRefToken cellRefToken = (CellRefToken)tokens.Current;
				stack.Push(cellRefToken);
				lastCellRefToken = cellRefToken;
				action(cellRefToken.OwnerPropertyRef);
			}
			else if (tokens.Current.TokenType == TokenType.Function)
			{
				FunctionToken functionToken = (FunctionToken)tokens.Current;
				ShapeSheetFunction shapeSheetFunction = ShapeSheetLibrary.FindFunction(functionToken.FunctionID);
				ProcessImplicitFunctionReference(context, action, stack, shapeSheetFunction.FunctionName, functionToken.ParameterCount, lastCellRefToken);
				stack.Push(functionToken);
			}
			else if (tokens.Current.TokenType == TokenType.FunctionRefs)
			{
				FunctionRefToken functionRefToken = (FunctionRefToken)tokens.Current;
				ShapeSheetFunction shapeSheetFunction2 = ShapeSheetLibrary.FindFunction(functionRefToken.FunctionID);
				ProcessImplicitFunctionReference(new EntryContext(functionRefToken.Owner), action, stack, shapeSheetFunction2.FunctionName, functionRefToken.ParameterCount, lastCellRefToken);
				stack.Push(functionRefToken);
			}
			else
			{
				stack.Push(tokens.Current);
			}
		}
	}

	FormulaBase IFormulaProvider.FromBuffer(FormulaBuffer buffer)
	{
		return new Formula(buffer);
	}

	FormulaBase IFormulaProvider.TryParse(string text, EntryContext context)
	{
		return Parse(text, context);
	}

	private static void ProcessImplicitFunctionReference(EntryContext context, Action<PropertyRef> action, Stack<FormulaToken> tokenStack, string FunctionName, uint ParameterCount, CellRefToken lastCellRefToken)
	{
		FormulaToken[] array = new FormulaToken[ParameterCount];
		checked
		{
			for (uint num = ParameterCount; num != 0; num--)
			{
				if (tokenStack.Count > 0)
				{
					array[num - 1] = tokenStack.Pop();
				}
			}
			ImplicitFunctionReferenceMethod implicitFunctionReferenceMethod = DependencyUtility.TryGetImplicitFunctionReferences(FunctionName);
			if (implicitFunctionReferenceMethod == null)
			{
				return;
			}
			PropertyRef[] array2 = implicitFunctionReferenceMethod(context, array, lastCellRefToken);
			if (array2 != null)
			{
				for (int i = 0; i < array2.Length; i++)
				{
					action(array2[i]);
				}
			}
		}
	}
}
