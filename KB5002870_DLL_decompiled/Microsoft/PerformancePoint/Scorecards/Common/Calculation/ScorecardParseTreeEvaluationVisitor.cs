using System;
using System.Collections;
using System.Globalization;
using Microsoft.PerformancePoint.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

internal class ScorecardParseTreeEvaluationVisitor : ParseTreeEvaluationVisitor
{
	private readonly Type BooleanType = typeof(bool);

	private readonly Type DecimalType = typeof(decimal);

	private readonly Type DoubleType = typeof(double);

	public override void Initialize(IParserEnvironment parserEnvironment)
	{
		((ParseTreeEvaluationVisitor)this).Initialize(parserEnvironment);
		((ParseTreeEvaluationVisitor)this).Result = (TypeHandler)(object)new NullableTypeHandler(parserEnvironment);
	}

	private bool ContainsNullParameters(BinaryNode node)
	{
		object objectResult = ((ParseTreeEvaluationVisitor)this).GetObjectResult(node.FirstOperand);
		object objectResult2 = ((ParseTreeEvaluationVisitor)this).GetObjectResult(node.SecondOperand);
		if (objectResult == null || objectResult2 == null)
		{
			((ParseTreeEvaluationVisitor)this).SetResult((object)null);
			return true;
		}
		return false;
	}

	private bool ContainsNullParameters(FunctionNode node)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (ParseTreeNode item in (CollectionBase)(object)node.Parameters)
		{
			ParseTreeNode val = item;
			object objectResult = ((ParseTreeEvaluationVisitor)this).GetObjectResult(val);
			if (objectResult == null)
			{
				((ParseTreeEvaluationVisitor)this).SetResult((object)null);
				return true;
			}
		}
		return false;
	}

	public override void Visit(AddNode node)
	{
		if (ContainsNullParameters((BinaryNode)(object)node))
		{
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(SubtractNode node)
	{
		if (ContainsNullParameters((BinaryNode)(object)node))
		{
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(MultiplyNode node)
	{
		if (ContainsNullParameters((BinaryNode)(object)node))
		{
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(DivideNode node)
	{
		if (ContainsNullParameters((BinaryNode)(object)node))
		{
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(AndNode node)
	{
		if (ContainsNullParameters((BinaryNode)(object)node))
		{
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(OrNode node)
	{
		if (ContainsNullParameters((BinaryNode)(object)node))
		{
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(AffirmNode node)
	{
		object objectResult = ((ParseTreeEvaluationVisitor)this).GetObjectResult(((UnaryNode)node).Operand);
		if (objectResult == null)
		{
			((ParseTreeEvaluationVisitor)this).SetResult((object)null);
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(NegateNode node)
	{
		object objectResult = ((ParseTreeEvaluationVisitor)this).GetObjectResult(((UnaryNode)node).Operand);
		if (objectResult == null)
		{
			((ParseTreeEvaluationVisitor)this).SetResult((object)null);
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(NotNode node)
	{
		object objectResult = ((ParseTreeEvaluationVisitor)this).GetObjectResult(((UnaryNode)node).Operand);
		if (objectResult == null)
		{
			((ParseTreeEvaluationVisitor)this).SetResult((object)null);
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(NumberNode node)
	{
		if (string.Compare(node.Value, Helper.GetString("CalculationNull", ((ParseTreeNodeVisitor)this).ParserEnvironment.CurrentCulture), StringComparison.OrdinalIgnoreCase) == 0)
		{
			((ParseTreeEvaluationVisitor)this).SetResult((object)null);
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Visit(node);
		}
	}

	public override void Visit(EqualNode node)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		if (((ParseTreeEvaluationVisitor)this).ResolveVariables && ((ParseTreeEvaluationVisitor)this).EqualIsAssignment)
		{
			ParseTreeNode firstOperand = ((BinaryNode)node).FirstOperand;
			VariableNode val = (VariableNode)(object)((firstOperand is VariableNode) ? firstOperand : null);
			if (val != null)
			{
				((ParseTreeEvaluationVisitor)this).VariableResolver.Assign(val.VariableName, ((ParseTreeEvaluationVisitor)this).GetObjectResult(((BinaryNode)node).SecondOperand));
				return;
			}
		}
		((BinaryNode)node).FirstOperand.Accept((ParseTreeNodeVisitor)(object)this);
		if (((ParseTreeEvaluationVisitor)this).Result.CurrentType == DecimalType)
		{
			decimal num = ((ParseTreeEvaluationVisitor)this).Result.ToDecimal();
			((BinaryNode)node).SecondOperand.Accept((ParseTreeNodeVisitor)(object)this);
			if (((ParseTreeEvaluationVisitor)this).Result.CurrentType == DecimalType)
			{
				decimal num2 = ((ParseTreeEvaluationVisitor)this).Result.ToDecimal();
				((ParseTreeEvaluationVisitor)this).SetResult(num == num2);
			}
			else
			{
				if (!(((ParseTreeEvaluationVisitor)this).Result.CurrentType == typeof(object)))
				{
					throw new ExpressionFormatException(((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("ComparisonInvalid"), ((ParseTreeNode)node).SourceToken);
				}
				((ParseTreeEvaluationVisitor)this).SetResult(false);
			}
		}
		else if (((ParseTreeEvaluationVisitor)this).Result.CurrentType == DoubleType)
		{
			double num3 = ((ParseTreeEvaluationVisitor)this).Result.ToDouble();
			((BinaryNode)node).SecondOperand.Accept((ParseTreeNodeVisitor)(object)this);
			if (((ParseTreeEvaluationVisitor)this).Result.CurrentType == DoubleType)
			{
				double num4 = ((ParseTreeEvaluationVisitor)this).Result.ToDouble();
				((ParseTreeEvaluationVisitor)this).SetResult(num3 == num4);
			}
			else
			{
				if (!(((ParseTreeEvaluationVisitor)this).Result.CurrentType == typeof(object)))
				{
					throw new ExpressionFormatException(((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("ComparisonInvalid"), ((ParseTreeNode)node).SourceToken);
				}
				((ParseTreeEvaluationVisitor)this).SetResult(false);
			}
		}
		else if (((ParseTreeEvaluationVisitor)this).Result.CurrentType == BooleanType)
		{
			bool flag = ((ParseTreeEvaluationVisitor)this).Result.ToBoolean();
			((BinaryNode)node).SecondOperand.Accept((ParseTreeNodeVisitor)(object)this);
			if (!(((ParseTreeEvaluationVisitor)this).Result.CurrentType == BooleanType))
			{
				throw new ExpressionFormatException(((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("ComparisonInvalid"), ((ParseTreeNode)node).SourceToken);
			}
			bool flag2 = ((ParseTreeEvaluationVisitor)this).Result.ToBoolean();
			((ParseTreeEvaluationVisitor)this).SetResult(flag == flag2);
		}
		else if (((ParseTreeEvaluationVisitor)this).Result.CurrentType == typeof(object))
		{
			object obj = ((ParseTreeEvaluationVisitor)this).Result.ToObject();
			((BinaryNode)node).SecondOperand.Accept((ParseTreeNodeVisitor)(object)this);
			if (obj == ((ParseTreeEvaluationVisitor)this).Result.ToObject())
			{
				((ParseTreeEvaluationVisitor)this).SetResult(true);
			}
			else
			{
				((ParseTreeEvaluationVisitor)this).SetResult(false);
			}
		}
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(VariableNode node)
	{
		if (!((ParseTreeEvaluationVisitor)this).ResolveVariables)
		{
			throw new InvalidOperationException(((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("VariableNodeWithoutVariableResolver"));
		}
		try
		{
			if (((ParseTreeEvaluationVisitor)this).VariableResolver.Resolve(node.VariableName) == null)
			{
				((ParseTreeEvaluationVisitor)this).SetResult((object)null);
			}
			else if (((ParseTreeEvaluationVisitor)this).NumberType == DecimalType)
			{
				decimal result = Convert.ToDecimal(((ParseTreeEvaluationVisitor)this).VariableResolver.Resolve(node.VariableName), ((ParseTreeNodeVisitor)this).ParserEnvironment.CurrentCulture);
				((ParseTreeEvaluationVisitor)this).SetResult(result);
			}
			else if (((ParseTreeEvaluationVisitor)this).NumberType == DoubleType)
			{
				double result2 = Convert.ToDouble(((ParseTreeEvaluationVisitor)this).VariableResolver.Resolve(node.VariableName), ((ParseTreeNodeVisitor)this).ParserEnvironment.CurrentCulture);
				((ParseTreeEvaluationVisitor)this).SetResult(result2);
			}
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, ((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("VariableResolutionFailure"), new object[1] { node.VariableName }), innerException);
		}
		((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
	}

	public override void Visit(FunctionNode node)
	{
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		ScorecardFunction scorecardFunction = node.SourceFunction as ScorecardFunction;
		if (((Function)scorecardFunction).ParameterCount == ((CollectionBase)(object)node.Parameters).Count || (scorecardFunction.AllowVariableParameters && ((Function)scorecardFunction).ParameterCount < ((CollectionBase)(object)node.Parameters).Count))
		{
			string name = node.SourceFunction.Name;
			if (((ParseTreeNodeVisitor)this).ParserEnvironment.StringsMatch("CalculationSummation", name))
			{
				Sum(node);
			}
			else if (((ParseTreeNodeVisitor)this).ParserEnvironment.StringsMatch("CalculationAverage", name))
			{
				Avg(node);
			}
			else if (((ParseTreeNodeVisitor)this).ParserEnvironment.StringsMatch("CalculationMinimum", name))
			{
				MinFunction(node);
			}
			else if (((ParseTreeNodeVisitor)this).ParserEnvironment.StringsMatch("CalculationMaximum", name))
			{
				MaxFunction(node);
			}
			else if (((ParseTreeNodeVisitor)this).ParserEnvironment.StringsMatch("CalculationRound", name))
			{
				((ParseTreeEvaluationVisitor)this).Round(node);
			}
			else if (((ParseTreeNodeVisitor)this).ParserEnvironment.StringsMatch("CalculationIfThenElse", name))
			{
				IfFunction(node);
			}
			else
			{
				if (!((ParseTreeNodeVisitor)this).ParserEnvironment.StringsMatch("CalculationAbsolute", name))
				{
					throw new ExpressionFormatException(string.Format(CultureInfo.CurrentCulture, ((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("FunctionNameInvalid"), new object[1] { name }), ((ParseTreeNode)node).SourceToken);
				}
				((ParseTreeEvaluationVisitor)this).Abs(node);
			}
			((ParseTreeNodeVisitor)this).OnNodeVisited((ParseTreeNode)(object)node);
			return;
		}
		throw new ExpressionFormatException(string.Format(CultureInfo.CurrentCulture, ((ParseTreeNodeVisitor)this).ParserEnvironment.GetResourceString("FunctionParameterCountInvalid"), new object[3]
		{
			node.SourceFunction.Name,
			node.SourceFunction.ParameterCount,
			((CollectionBase)(object)node.Parameters).Count
		}), ((ParseTreeNode)node).SourceToken);
	}

	protected void Sum(FunctionNode node)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		if (((ParseTreeEvaluationVisitor)this).NumberType == DecimalType)
		{
			decimal result = 0m;
			foreach (ParseTreeNode item in (CollectionBase)(object)node.Parameters)
			{
				ParseTreeNode val = item;
				object objectResult = ((ParseTreeEvaluationVisitor)this).GetObjectResult(val);
				if (objectResult == null)
				{
					((ParseTreeEvaluationVisitor)this).SetResult((object)null);
					return;
				}
				result += ((ParseTreeEvaluationVisitor)this).Result.ToDecimal();
			}
			((ParseTreeEvaluationVisitor)this).SetResult(result);
		}
		else
		{
			if (!(((ParseTreeEvaluationVisitor)this).NumberType == DoubleType))
			{
				return;
			}
			double num = 0.0;
			foreach (ParseTreeNode item2 in (CollectionBase)(object)node.Parameters)
			{
				ParseTreeNode val2 = item2;
				object objectResult2 = ((ParseTreeEvaluationVisitor)this).GetObjectResult(val2);
				if (objectResult2 == null)
				{
					((ParseTreeEvaluationVisitor)this).SetResult((object)null);
					return;
				}
				num += ((ParseTreeEvaluationVisitor)this).Result.ToDouble();
			}
			((ParseTreeEvaluationVisitor)this).SetResult(num);
		}
	}

	protected void Avg(FunctionNode node)
	{
		Sum(node);
		if (((ParseTreeEvaluationVisitor)this).Result.ToObject() != null)
		{
			if (((ParseTreeEvaluationVisitor)this).NumberType == DecimalType)
			{
				decimal num = ((CollectionBase)(object)node.Parameters).Count;
				((ParseTreeEvaluationVisitor)this).SetResult(((ParseTreeEvaluationVisitor)this).Result.ToDecimal() / num);
			}
			else if (((ParseTreeEvaluationVisitor)this).NumberType == DoubleType)
			{
				double num2 = ((CollectionBase)(object)node.Parameters).Count;
				((ParseTreeEvaluationVisitor)this).SetResult(((ParseTreeEvaluationVisitor)this).Result.ToDouble() / num2);
			}
		}
	}

	protected void MinFunction(FunctionNode node)
	{
		if (((ParseTreeEvaluationVisitor)this).NumberType == DecimalType)
		{
			if (((ParseTreeEvaluationVisitor)this).GetObjectResult(node.Parameters[0]) == null)
			{
				((ParseTreeEvaluationVisitor)this).SetResult((object)null);
				return;
			}
			decimal num = ((ParseTreeEvaluationVisitor)this).Result.ToDecimal();
			for (int i = 1; i < ((CollectionBase)(object)node.Parameters).Count; i++)
			{
				ParseTreeNode val = node.Parameters[i];
				if (((ParseTreeEvaluationVisitor)this).GetObjectResult(val) == null)
				{
					((ParseTreeEvaluationVisitor)this).SetResult((object)null);
					return;
				}
				num = Math.Min(num, ((ParseTreeEvaluationVisitor)this).Result.ToDecimal());
			}
			((ParseTreeEvaluationVisitor)this).SetResult(num);
		}
		else
		{
			if (!(((ParseTreeEvaluationVisitor)this).NumberType == DoubleType))
			{
				return;
			}
			if (((ParseTreeEvaluationVisitor)this).GetObjectResult(node.Parameters[0]) == null)
			{
				((ParseTreeEvaluationVisitor)this).SetResult((object)null);
				return;
			}
			double num2 = ((ParseTreeEvaluationVisitor)this).Result.ToDouble();
			for (int j = 1; j < ((CollectionBase)(object)node.Parameters).Count; j++)
			{
				ParseTreeNode val2 = node.Parameters[j];
				if (((ParseTreeEvaluationVisitor)this).GetObjectResult(val2) == null)
				{
					((ParseTreeEvaluationVisitor)this).SetResult((object)null);
					return;
				}
				num2 = Math.Min(num2, ((ParseTreeEvaluationVisitor)this).Result.ToDouble());
			}
			((ParseTreeEvaluationVisitor)this).SetResult(num2);
		}
	}

	protected void MaxFunction(FunctionNode node)
	{
		if (((ParseTreeEvaluationVisitor)this).NumberType == DecimalType)
		{
			if (((ParseTreeEvaluationVisitor)this).GetObjectResult(node.Parameters[0]) == null)
			{
				((ParseTreeEvaluationVisitor)this).SetResult((object)null);
				return;
			}
			decimal num = ((ParseTreeEvaluationVisitor)this).Result.ToDecimal();
			for (int i = 1; i < ((CollectionBase)(object)node.Parameters).Count; i++)
			{
				ParseTreeNode val = node.Parameters[i];
				if (((ParseTreeEvaluationVisitor)this).GetObjectResult(val) == null)
				{
					((ParseTreeEvaluationVisitor)this).SetResult((object)null);
					return;
				}
				num = Math.Max(num, ((ParseTreeEvaluationVisitor)this).Result.ToDecimal());
			}
			((ParseTreeEvaluationVisitor)this).SetResult(num);
		}
		else
		{
			if (!(((ParseTreeEvaluationVisitor)this).NumberType == DoubleType))
			{
				return;
			}
			if (((ParseTreeEvaluationVisitor)this).GetObjectResult(node.Parameters[0]) == null)
			{
				((ParseTreeEvaluationVisitor)this).SetResult((object)null);
				return;
			}
			double num2 = ((ParseTreeEvaluationVisitor)this).Result.ToDouble();
			for (int j = 1; j < ((CollectionBase)(object)node.Parameters).Count; j++)
			{
				ParseTreeNode val2 = node.Parameters[j];
				if (((ParseTreeEvaluationVisitor)this).GetObjectResult(val2) == null)
				{
					((ParseTreeEvaluationVisitor)this).SetResult((object)null);
					return;
				}
				num2 = Math.Max(num2, ((ParseTreeEvaluationVisitor)this).Result.ToDouble());
			}
			((ParseTreeEvaluationVisitor)this).SetResult(num2);
		}
	}

	protected override void Round(FunctionNode node)
	{
		if (ContainsNullParameters(node))
		{
			((ParseTreeEvaluationVisitor)this).SetResult((object)null);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Round(node);
		}
	}

	protected override void Abs(FunctionNode node)
	{
		if (ContainsNullParameters(node))
		{
			((ParseTreeEvaluationVisitor)this).SetResult((object)null);
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).Abs(node);
		}
	}

	protected void IfFunction(FunctionNode node)
	{
		((ParseTreeEvaluationVisitor)this).EqualIsAssignment = false;
		bool booleanResult = ((ParseTreeEvaluationVisitor)this).GetBooleanResult(node.Parameters[0]);
		((ParseTreeEvaluationVisitor)this).EqualIsAssignment = true;
		if (booleanResult)
		{
			((ParseTreeEvaluationVisitor)this).SetResult(((ParseTreeEvaluationVisitor)this).GetObjectResult(node.Parameters[1]));
		}
		else
		{
			((ParseTreeEvaluationVisitor)this).SetResult(((ParseTreeEvaluationVisitor)this).GetObjectResult(node.Parameters[2]));
		}
	}

	protected override object GetObjectResult(ParseTreeNode node)
	{
		node.Accept((ParseTreeNodeVisitor)(object)this);
		if (((NullableTypeHandler)(object)((ParseTreeEvaluationVisitor)this).Result).IsNull())
		{
			return null;
		}
		if (((ParseTreeEvaluationVisitor)this).NumberType == DecimalType)
		{
			return ((ParseTreeEvaluationVisitor)this).Result.ToDecimal();
		}
		if (((ParseTreeEvaluationVisitor)this).NumberType == DoubleType)
		{
			return ((ParseTreeEvaluationVisitor)this).Result.ToDouble();
		}
		return ((ParseTreeEvaluationVisitor)this).Result.ToObject();
	}
}
