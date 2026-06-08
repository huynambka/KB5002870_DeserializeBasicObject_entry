using System;
using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal class FormulaEvaluator
{
	private Stack<FormulaToken> evaluationStack;

	private EntryContext context;

	internal FormulaEvaluator(EntryContext context)
	{
		evaluationStack = new Stack<FormulaToken>();
		this.context = context;
	}

	internal FormulaToken Evaluate(IEnumerator<FormulaToken> tokens)
	{
		FormulaToken formulaToken = null;
		while (tokens.MoveNext())
		{
			formulaToken = tokens.Current;
			switch (formulaToken.TokenType)
			{
			case TokenType.Error:
			case TokenType.Empty:
			case TokenType.Boolean:
			case TokenType.Byte:
			case TokenType.Int16:
			case TokenType.UInt16:
			case TokenType.Int32:
			case TokenType.UInt32:
			case TokenType.Double:
			case TokenType.String:
			case TokenType.Numeric:
			case TokenType.DateTime:
			case TokenType.Currency:
			case TokenType.Guid:
			case TokenType.Color:
			case TokenType.Point:
				evaluationStack.Push(formulaToken);
				break;
			case TokenType.CellRef:
				evaluationStack.Push(ResolvePropertyRef((CellRefToken)formulaToken));
				break;
			case TokenType.Function:
				evaluationStack.Push(EvaluateFunction((FunctionToken)formulaToken));
				break;
			case TokenType.FunctionRefs:
				evaluationStack.Push(EvaluateFunctionRef((FunctionRefToken)formulaToken));
				break;
			default:
			{
				string output = "Unexpected token in the evaluator. Token type: " + formulaToken.TokenType;
				Logger.Current.LogMessageTag(1443022u, LogCategory.Recalc, LogTraceLevel.Verbose, output);
				return null;
			}
			case TokenType.Label:
				break;
			}
		}
		return evaluationStack.Pop();
	}

	internal CellRefToken ResolvePropertyRef(CellRefToken token)
	{
		PropertyRef ownerPropertyRef = token.OwnerPropertyRef;
		TreeRef treeRef = ownerPropertyRef.TreeRef;
		if (context.VObject.ResolveTreeRef(ref treeRef))
		{
			token = new CellRefToken(new PropertyRef(treeRef, ownerPropertyRef.TreePath));
		}
		return token;
	}

	internal FormulaToken EvaluateFunction(FunctionToken functionToken)
	{
		return EvaluateFunction(functionToken, EntryContext.Empty);
	}

	internal FormulaToken EvaluateFunction(FunctionToken functionToken, EntryContext functionRefContext)
	{
		FormulaToken formulaToken = null;
		ShapeSheetFunction shapeSheetFunction = ShapeSheetLibrary.FindFunction(functionToken.FunctionID);
		if (evaluationStack == null || evaluationStack.Count < functionToken.ParameterCount)
		{
			Logger.Current.LogMessageTag(1443023u, LogCategory.Recalc, LogTraceLevel.Verbose, "Fails to evalute a function. There is not enough number of argument tokens for the function");
			return null;
		}
		checked
		{
			FormulaToken[] array;
			if (functionToken.FunctionID == 5)
			{
				array = (FormulaToken[])Array.CreateInstance(typeof(FormulaToken), functionToken.ParameterCount + 1);
				array[functionToken.ParameterCount] = TBoolean.FromBoolean(functionToken.AdjustDivisionUnits);
			}
			else
			{
				array = (FormulaToken[])Array.CreateInstance(typeof(FormulaToken), functionToken.ParameterCount);
			}
			for (uint num = functionToken.ParameterCount; num != 0; num--)
			{
				if (evaluationStack == null || evaluationStack.Count <= 0)
				{
					continue;
				}
				FormulaToken formulaToken2 = evaluationStack.Pop();
				if (formulaToken != null)
				{
					continue;
				}
				if ((formulaToken2.TokenType == TokenType.Error && !shapeSheetFunction.IsErrOK) || formulaToken2.TokenType == TokenType.NOP)
				{
					formulaToken = formulaToken2;
					Logger.Current.LogMessageTag(1443024u, LogCategory.Recalc, LogTraceLevel.Verbose, "Fails to evalute a function. There is an error token in the argument. ");
					continue;
				}
				int num2 = (int)num;
				char argType = ((num2 < shapeSheetFunction.ArgFormat.Length) ? shapeSheetFunction.ArgFormat[num2] : shapeSheetFunction.ArgFormat[shapeSheetFunction.ArgFormat.Length - 1]);
				if (!formulaToken2.IsError())
				{
					formulaToken2 = TypeUtility.CastType(formulaToken2, argType, context);
					if (formulaToken2.IsError())
					{
						formulaToken = ErrorToken.Value;
						Logger.Current.LogMessageTag(1443025u, LogCategory.Recalc, LogTraceLevel.Verbose, "Fails to evalute a function. One of arguments is not an expected type for the function ");
						continue;
					}
				}
				array[num - 1] = formulaToken2;
			}
			if (formulaToken == null || (formulaToken.TokenType != TokenType.Error && formulaToken.TokenType != TokenType.NOP))
			{
				formulaToken = ((functionRefContext.VObject != null) ? shapeSheetFunction.Evaluate(functionRefContext, array) : shapeSheetFunction.Evaluate(context, array));
				formulaToken = TypeUtility.CastType(formulaToken, shapeSheetFunction.ArgFormat[0], context);
				if (formulaToken.IsError())
				{
					Logger.Current.LogMessageTag(1443026u, LogCategory.Recalc, LogTraceLevel.Verbose, "Fails to evalute a function. Evaluated result is not an expected type of the function.");
				}
			}
			return formulaToken;
		}
	}

	internal FormulaToken EvaluateFunctionRef(FunctionRefToken token)
	{
		return EvaluateFunction(token, new EntryContext(token.Owner));
	}
}
