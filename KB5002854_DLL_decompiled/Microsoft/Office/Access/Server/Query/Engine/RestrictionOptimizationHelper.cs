using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal static class RestrictionOptimizationHelper
{
	private delegate bool IsParameterName(string name);

	private delegate object EvaluateBranchDelegate(AbstractSyntaxTreeNode astNode);

	private enum BranchDependencyLevel
	{
		Static,
		Dynamic,
		DataBound
	}

	private struct BranchDependencyLevelInfo
	{
		public BranchDependencyLevel HighestLevel { get; set; }

		public bool ContainsDynamicDependencies { get; set; }

		public void SetAsStaticlyDependent()
		{
			HighestLevel = BranchDependencyLevel.Static;
			ContainsDynamicDependencies = false;
		}
	}

	public static void PreExecuteStaticBranches(PlanCompilationContext compilationContext, AbstractSyntaxTreeNode topNode, out bool? result, out bool hasDynamicDependencies)
	{
		EngineAstCalcContext calcContext = new EngineAstCalcContext();
		EvaluateBranchDelegate evaluteBranchDelegate = delegate(AbstractSyntaxTreeNode astNode)
		{
			if (!astNode.Evaluate(calcContext, null, 0, compilationContext.CollationLocale.LCID, out var _, out var result2))
			{
				throw new QueryException(AccessServerMessageId.QueryException_FailedFilterOperation);
			}
			return result2;
		};
		IsParameterName isParameterNameDelegate = (string parameterName) => compilationContext.ExpectedParameters.ContainsKey(parameterName);
		BranchDependencyLevel execLevel = BranchDependencyLevel.Static;
		result = null;
		hasDynamicDependencies = false;
		BranchDependencyLevelInfo branchDependencyLevelInfo = WalkNode(topNode, execLevel, suppressOperationOnNode: false, isParameterNameDelegate, evaluteBranchDelegate);
		TryCoercePreExecutedRestrictionToBool(topNode, out result);
		if (branchDependencyLevelInfo.ContainsDynamicDependencies)
		{
			hasDynamicDependencies = true;
		}
	}

	public static void PreExecuteDynamicBranches(IDictionary<string, object> queryParameters, AbstractSyntaxTreeNode topNode, IEnumerable<string> fieldNames, int lcidCollationLocale, SPUser user, out bool? result)
	{
		EngineAstCalcContext calcContext = new EngineAstCalcContext(fieldNames, queryParameters, null, user);
		EvaluateBranchDelegate evaluteBranchDelegate = delegate(AbstractSyntaxTreeNode astNode)
		{
			if (!astNode.Evaluate(calcContext, null, 0, lcidCollationLocale, out var _, out var result2))
			{
				throw new QueryException(AccessServerMessageId.QueryException_FailedFilterOperation);
			}
			return result2;
		};
		IsParameterName isParameterNameDelegate = (string parameterName) => queryParameters != null && queryParameters.ContainsKey(parameterName);
		BranchDependencyLevel execLevel = BranchDependencyLevel.Dynamic;
		result = null;
		WalkNode(topNode, execLevel, suppressOperationOnNode: false, isParameterNameDelegate, evaluteBranchDelegate);
		TryCoercePreExecutedRestrictionToBool(topNode, out result);
	}

	public static bool IsExpressionAlwaysFalse(ExpressionContainer expression)
	{
		expression?.EvaluateExpressionIfAstIsNull();
		if (expression != null && expression.HasStaticValue && expression.StaticValue is bool && !(bool)expression.StaticValue)
		{
			return true;
		}
		return false;
	}

	[Conditional("DEBUG")]
	private static void ValidatePostConditions(AbstractSyntaxTreeNode topNode, BranchDependencyLevel execLevel, BranchDependencyLevelInfo topLevelInfo)
	{
		_ = topNode.Operation;
		_ = 80;
	}

	private static bool TryCoercePreExecutedRestrictionToBool(AbstractSyntaxTreeNode astNode, out bool? result)
	{
		result = null;
		if (astNode.Operation == AbstractSyntaxTreeNode.AstOperation.Value)
		{
			try
			{
				result = QueryUtilities.CoerceValueToBool(astNode.Value, treatNullAsFalse: true, throwQueryExceptionOnCalcError: true);
				return true;
			}
			catch (QueryException)
			{
				ULS.SendTraceTag(1651193975u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Pre-execution of a restriction expression failed because the result could not be coerced to a boolean type.");
				return false;
			}
		}
		return false;
	}

	private static BranchDependencyLevelInfo WalkNode(AbstractSyntaxTreeNode astNode, BranchDependencyLevel execLevel, bool suppressOperationOnNode, IsParameterName isParameterNameDelegate, EvaluateBranchDelegate evaluteBranchDelegate)
	{
		if (astNode.Operation == AbstractSyntaxTreeNode.AstOperation.Value)
		{
			return new BranchDependencyLevelInfo
			{
				HighestLevel = BranchDependencyLevel.Static
			};
		}
		BranchDependencyLevel levelOfNode = GetLevelOfNode(astNode, isParameterNameDelegate);
		BranchDependencyLevelInfo currentLevelInfo = new BranchDependencyLevelInfo
		{
			HighestLevel = levelOfNode,
			ContainsDynamicDependencies = (levelOfNode == BranchDependencyLevel.Dynamic)
		};
		bool flag = IsShortCircuitable(astNode);
		bool flag2 = !suppressOperationOnNode && levelOfNode <= execLevel;
		LinkedList<AbstractSyntaxTreeNode> linkedList = new LinkedList<AbstractSyntaxTreeNode>();
		foreach (AbstractSyntaxTreeNode item in QueryUtilities.AstNodeChildrenWrapper(astNode))
		{
			bool flag3 = flag2;
			if (flag)
			{
				flag3 = false;
			}
			BranchDependencyLevelInfo newLevelInfo = WalkNode(item, execLevel, flag3, isParameterNameDelegate, evaluteBranchDelegate);
			if (flag3 && newLevelInfo.HighestLevel <= execLevel)
			{
				linkedList.AddFirst(item);
				continue;
			}
			if (flag2 && newLevelInfo.HighestLevel > execLevel)
			{
				flag2 = false;
			}
			UpdateCurrentDependencyLevels(ref currentLevelInfo, newLevelInfo);
		}
		if (!flag2)
		{
			foreach (AbstractSyntaxTreeNode item2 in linkedList)
			{
				BranchDependencyLevelInfo newLevelInfo2 = WalkNode(item2, execLevel, suppressOperationOnNode: false, isParameterNameDelegate, evaluteBranchDelegate);
				UpdateCurrentDependencyLevels(ref currentLevelInfo, newLevelInfo2);
			}
		}
		if (flag)
		{
			ShortCircuitNode(astNode);
			if (astNode.Operation == AbstractSyntaxTreeNode.AstOperation.Value)
			{
				currentLevelInfo.SetAsStaticlyDependent();
			}
		}
		if (flag2 && currentLevelInfo.HighestLevel <= execLevel)
		{
			astNode.ReplaceWithValue(evaluteBranchDelegate(astNode));
			currentLevelInfo.SetAsStaticlyDependent();
		}
		return currentLevelInfo;
	}

	private static bool IsShortCircuitable(AbstractSyntaxTreeNode astNode)
	{
		if (astNode.Operation == AbstractSyntaxTreeNode.AstOperation.Function)
		{
			switch (astNode.GetCamlFunction())
			{
			case AbstractSyntaxTreeNode.AstCamlFunction.And:
			case AbstractSyntaxTreeNode.AstCamlFunction.Or:
				return true;
			}
		}
		return false;
	}

	private static void ShortCircuitNode(AbstractSyntaxTreeNode astNode)
	{
		if (astNode.Operation == AbstractSyntaxTreeNode.AstOperation.Function)
		{
			AbstractSyntaxTreeNode abstractSyntaxTreeNode = null;
			switch (astNode.GetCamlFunction())
			{
			case AbstractSyntaxTreeNode.AstCamlFunction.And:
				abstractSyntaxTreeNode = ShortCircuitCore(astNode, shortCircuitValue: false);
				break;
			case AbstractSyntaxTreeNode.AstCamlFunction.Or:
				abstractSyntaxTreeNode = ShortCircuitCore(astNode, shortCircuitValue: true);
				break;
			}
			if (abstractSyntaxTreeNode != null)
			{
				astNode.ReplaceWithNode(abstractSyntaxTreeNode);
			}
		}
	}

	private static AbstractSyntaxTreeNode ShortCircuitCore(AbstractSyntaxTreeNode astNode, bool shortCircuitValue)
	{
		List<AbstractSyntaxTreeNode> list = new List<AbstractSyntaxTreeNode>();
		AbstractSyntaxTreeNode[] children = astNode.Children;
		foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in children)
		{
			if (abstractSyntaxTreeNode.Operation != AbstractSyntaxTreeNode.AstOperation.Value || abstractSyntaxTreeNode.Value == null || (abstractSyntaxTreeNode.Value is AbstractSyntaxTreeInternalError && ((AbstractSyntaxTreeInternalError)abstractSyntaxTreeNode.Value).ErrorCode == CalcAstErrorCodes.EvaluateNull))
			{
				continue;
			}
			if (!TryCoercePreExecutedRestrictionToBool(abstractSyntaxTreeNode, out var result))
			{
				ULS.SendTraceTag(1664644727u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "Unexpected result type of AND/OR subexpression.");
				continue;
			}
			if (result.Value == shortCircuitValue)
			{
				ULS.SendTraceTag(1731557689u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "Short-circuiting AND/OR expression because short-circuit value was found.");
				return new AbstractSyntaxTreeNode(null, shortCircuitValue);
			}
			ULS.SendTraceTag(1731557729u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "Removing sub-expression from AND/OR expression because anti-short-circuit value was found.");
			list.Add(abstractSyntaxTreeNode);
		}
		foreach (AbstractSyntaxTreeNode item in list)
		{
			item.RemoveFromParent();
		}
		if (astNode.Children.Length == 0)
		{
			return new AbstractSyntaxTreeNode(null, !shortCircuitValue);
		}
		if (astNode.Children.Length == 1)
		{
			return astNode.Children.First();
		}
		return null;
	}

	private static void UpdateCurrentDependencyLevels(ref BranchDependencyLevelInfo currentLevelInfo, BranchDependencyLevelInfo newLevelInfo)
	{
		if (newLevelInfo.HighestLevel > currentLevelInfo.HighestLevel)
		{
			currentLevelInfo.HighestLevel = newLevelInfo.HighestLevel;
		}
		if (newLevelInfo.ContainsDynamicDependencies)
		{
			currentLevelInfo.ContainsDynamicDependencies = true;
		}
	}

	private static BranchDependencyLevel GetLevelOfNode(AbstractSyntaxTreeNode astNode, IsParameterName isParameterNameDelegate)
	{
		switch (astNode.Operation)
		{
		case AbstractSyntaxTreeNode.AstOperation.Nil:
		case AbstractSyntaxTreeNode.AstOperation.UnaryMinus:
		case AbstractSyntaxTreeNode.AstOperation.Add:
		case AbstractSyntaxTreeNode.AstOperation.Sub:
		case AbstractSyntaxTreeNode.AstOperation.Mul:
		case AbstractSyntaxTreeNode.AstOperation.Div:
		case AbstractSyntaxTreeNode.AstOperation.Power:
		case AbstractSyntaxTreeNode.AstOperation.LT:
		case AbstractSyntaxTreeNode.AstOperation.LE:
		case AbstractSyntaxTreeNode.AstOperation.EQ:
		case AbstractSyntaxTreeNode.AstOperation.GE:
		case AbstractSyntaxTreeNode.AstOperation.GT:
		case AbstractSyntaxTreeNode.AstOperation.NE:
		case AbstractSyntaxTreeNode.AstOperation.Concat:
		case AbstractSyntaxTreeNode.AstOperation.Percent:
		case AbstractSyntaxTreeNode.AstOperation.Value:
		case AbstractSyntaxTreeNode.AstOperation.Error:
			return BranchDependencyLevel.Static;
		case AbstractSyntaxTreeNode.AstOperation.Property:
			return BranchDependencyLevel.DataBound;
		case AbstractSyntaxTreeNode.AstOperation.Variable:
			return GetLevelOfVariable((string)astNode.Value, isParameterNameDelegate);
		case AbstractSyntaxTreeNode.AstOperation.Function:
			return GetLevelOfFunction(astNode);
		default:
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExpression);
		}
	}

	private static BranchDependencyLevel GetLevelOfVariable(string variableName, IsParameterName isParameterNameDelegate)
	{
		if (isParameterNameDelegate(variableName))
		{
			return BranchDependencyLevel.Dynamic;
		}
		return BranchDependencyLevel.DataBound;
	}

	private static BranchDependencyLevel GetLevelOfFunction(AbstractSyntaxTreeNode node)
	{
		return node.FunctionTypeInformation switch
		{
			AstFunctionTypeInformation.StaticFunction => BranchDependencyLevel.Static, 
			AstFunctionTypeInformation.DynamicFunction => BranchDependencyLevel.Dynamic, 
			AstFunctionTypeInformation.UserFunction => BranchDependencyLevel.Dynamic, 
			_ => BranchDependencyLevel.DataBound, 
		};
	}
}
