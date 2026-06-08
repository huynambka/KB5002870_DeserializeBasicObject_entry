using System;
using System.Collections;
using System.Globalization;
using Microsoft.PerformancePoint.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

internal class ScorecardParseTreeValidationVisitor : ParseTreeValidationVisitor
{
	public override void Visit(FunctionNode node)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		ScorecardFunction scorecardFunction = node.SourceFunction as ScorecardFunction;
		if (((Function)scorecardFunction).Name == "CalculationIfThenElse")
		{
			ValidateIfFunction(node);
			return;
		}
		if (scorecardFunction == null || !scorecardFunction.AllowVariableParameters)
		{
			((ParseTreeValidationVisitor)this).Visit(node);
		}
		else
		{
			if (node.SourceFunction.ParameterCount > ((CollectionBase)(object)node.Parameters).Count)
			{
				throw new ExpressionFormatException(string.Format(CultureInfo.CurrentCulture, ((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("FunctionParameterCountInvalid"), new object[3]
				{
					node.SourceFunction.Name,
					node.SourceFunction.ParameterCount,
					((CollectionBase)(object)node.Parameters).Count
				}), ((ParseTreeNode)node).SourceToken);
			}
			foreach (ParseTreeNode item in (CollectionBase)(object)node.Parameters)
			{
				ParseTreeNode val = item;
				if (((ParseTreeValidationVisitor)this).IsValidNumberNode(val))
				{
					val.Accept((ParseTreeNodeVisitor)(object)this);
					continue;
				}
				throw new ExpressionFormatException(string.Format(CultureInfo.CurrentCulture, ((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("FunctionParameterInvalid"), new object[2]
				{
					val.SourceToken.Value,
					node.SourceFunction.Name
				}), val.SourceToken);
			}
		}
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	private void ValidateIfFunction(FunctionNode node)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (node.SourceFunction.ParameterCount != ((CollectionBase)(object)node.Parameters).Count)
		{
			throw new ExpressionFormatException(string.Format(CultureInfo.CurrentCulture, ((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("FunctionParameterCountInvalid"), new object[3]
			{
				Helper.GetString(node.SourceFunction.Name, ((ParseTreeNodeVisitor)this).ParserEnvironment.CurrentCulture),
				node.SourceFunction.ParameterCount,
				((CollectionBase)(object)node.Parameters).Count
			}), ((ParseTreeNode)node).SourceToken);
		}
		if (((ParseTreeValidationVisitor)this).IsValidBooleanNode(node.Parameters[0]))
		{
			node.Parameters[0].Accept((ParseTreeNodeVisitor)(object)this);
			for (int i = 1; i <= 2; i++)
			{
				ParseTreeNode val = node.Parameters[i];
				if (((ParseTreeValidationVisitor)this).IsValidNumberNode(val))
				{
					val.Accept((ParseTreeNodeVisitor)(object)this);
					continue;
				}
				throw new ExpressionFormatException(string.Format(CultureInfo.CurrentCulture, ((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("FunctionParameterInvalid"), new object[2]
				{
					val.SourceToken.Value,
					node.SourceFunction.Name
				}), val.SourceToken);
			}
			return;
		}
		throw new ExpressionFormatException(string.Format(CultureInfo.CurrentCulture, ((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("IfConditionInvalid")), ((ParseTreeNode)node).SourceToken);
	}

	protected override bool IsValidBooleanNode(ParseTreeNode node)
	{
		FunctionNode val = (FunctionNode)(object)((node is FunctionNode) ? node : null);
		if (val != null && val.SourceFunction is ScorecardFunction scorecardFunction && ((Function)scorecardFunction).Name == "CalculationIfThenElse")
		{
			if (((ParseTreeValidationVisitor)this).IsValidBooleanNode(val.Parameters[1]) && ((ParseTreeValidationVisitor)this).IsValidBooleanNode(val.Parameters[2]))
			{
				return true;
			}
			return false;
		}
		return ((ParseTreeValidationVisitor)this).IsValidBooleanNode(node);
	}

	protected override bool IsValidNumberNode(ParseTreeNode node)
	{
		if (((ParseTreeValidationVisitor)this).IsValidNumberNode(node))
		{
			return true;
		}
		NumberNode val = (NumberNode)(object)((node is NumberNode) ? node : null);
		if (val != null && string.Compare(val.Value, Helper.GetString("CalculationNull", ((ParseTreeNodeVisitor)this).ParserEnvironment.CurrentCulture), StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}
}
