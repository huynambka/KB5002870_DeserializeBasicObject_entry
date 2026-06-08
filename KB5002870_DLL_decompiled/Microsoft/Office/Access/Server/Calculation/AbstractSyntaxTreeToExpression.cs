using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Calculation;

internal class AbstractSyntaxTreeToExpression
{
	internal string GetExpression(AbstractSyntaxTreeNode node)
	{
		StringBuilder stringBuilder = new StringBuilder("", 64);
		PreBuildExpression(stringBuilder);
		GetExpression(node, stringBuilder);
		PostBuildExpression(stringBuilder);
		return stringBuilder.ToString();
	}

	protected virtual void PreBuildExpression(StringBuilder expressionSB)
	{
		expressionSB.Append("=");
	}

	protected virtual void PostBuildExpression(StringBuilder expressionSB)
	{
	}

	protected virtual void GetExpression(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
	{
		switch (node.Operation)
		{
		case AbstractSyntaxTreeNode.AstOperation.Value:
			if (node.Value is string text)
			{
				expressionSB.Append('"');
				foreach (char c in text)
				{
					if (c == '"')
					{
						expressionSB.Append('"');
					}
					expressionSB.Append(c);
				}
				expressionSB.Append('"');
			}
			else if (node.Value == null)
			{
				expressionSB.Append("#NULL!");
			}
			else if (node.Value.GetType() == typeof(DateTime))
			{
				DateTime dateTime = (DateTime)node.Value;
				expressionSB.Append("DATETIME(");
				expressionSB.Append(dateTime.Year.ToString(CultureInfo.InvariantCulture));
				expressionSB.Append(", ");
				expressionSB.Append(dateTime.Month.ToString(CultureInfo.InvariantCulture));
				expressionSB.Append(", ");
				expressionSB.Append(dateTime.Day.ToString(CultureInfo.InvariantCulture));
				expressionSB.Append(", ");
				expressionSB.Append(dateTime.Hour.ToString(CultureInfo.InvariantCulture));
				expressionSB.Append(", ");
				expressionSB.Append(dateTime.Minute.ToString(CultureInfo.InvariantCulture));
				expressionSB.Append(", ");
				expressionSB.Append(dateTime.Second.ToString(CultureInfo.InvariantCulture));
				expressionSB.Append(")");
			}
			else
			{
				expressionSB.Append(Convert.ToString(node.Value, CultureInfo.InvariantCulture));
			}
			break;
		case AbstractSyntaxTreeNode.AstOperation.Error:
			GetExpressionError(node, expressionSB);
			break;
		case AbstractSyntaxTreeNode.AstOperation.Variable:
			GetExpressionVariable(node, expressionSB);
			break;
		case AbstractSyntaxTreeNode.AstOperation.Function:
			GetExpressionFunction(node, expressionSB);
			break;
		case AbstractSyntaxTreeNode.AstOperation.Property:
			GetExpressionProperty(node, expressionSB);
			break;
		case AbstractSyntaxTreeNode.AstOperation.UnaryMinus:
			GetExpressionUnaryOperand(node, expressionSB);
			break;
		case AbstractSyntaxTreeNode.AstOperation.Percent:
			GetExpressionUnaryOperand(node, expressionSB);
			break;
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
			GetExpressionBinaryOperand(node, expressionSB);
			break;
		default:
			ULS.SendTraceTag(129107u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpression: An unsupported operation occurred in: {0} during epxression creation.", node.Operation);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameEmpty, node.Operation.ToString());
		case AbstractSyntaxTreeNode.AstOperation.Nil:
			break;
		}
	}

	protected virtual void GetExpressionVariable(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
	{
		GetExpressionProperty(node, expressionSB);
	}

	protected virtual void GetExpressionProperty(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
	{
		int i = 0;
		int num = 0;
		string text = (string)node.Value;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		for (; i < text.Length; i++)
		{
			if (text[i] == '.' || text[i] == '!')
			{
				flag4 = false;
				if (flag3)
				{
					flag4 = true;
				}
				else if (flag2 && !flag)
				{
					flag4 = true;
				}
				if (flag4)
				{
					expressionSB.Append('[');
					expressionSB.Append(text, num, i - num);
					expressionSB.Append(']');
					expressionSB.Append(text[i]);
				}
				else
				{
					expressionSB.Append(text, num, i - num + 1);
				}
				flag = false;
				flag2 = false;
				flag3 = false;
				num = i + 1;
			}
			else if (char.IsLetter(text[i]))
			{
				flag = true;
			}
			else if (char.IsDigit(text[i]))
			{
				flag2 = true;
			}
			else
			{
				flag3 = true;
			}
		}
		flag4 = false;
		if (flag3)
		{
			flag4 = true;
		}
		else if (flag2 && !flag)
		{
			flag4 = true;
		}
		if (flag4)
		{
			expressionSB.Append('[');
		}
		expressionSB.Append(text, num, i - num);
		if (flag4)
		{
			expressionSB.Append(']');
		}
	}

	private static void GetExpressionError(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
	{
		string empty = string.Empty;
		switch ((CalcAstErrorCodes)node.Value)
		{
		case CalcAstErrorCodes.EvaluateDiv0:
			empty = "#DIV/0!";
			break;
		case CalcAstErrorCodes.EvaluateValue:
			empty = "#VALUE!";
			break;
		case CalcAstErrorCodes.EvaluateRef:
			empty = "#REF!";
			break;
		case CalcAstErrorCodes.EvaluateName:
			empty = "#NAME?";
			break;
		case CalcAstErrorCodes.EvaluateNum:
			empty = "#NUM!";
			break;
		case CalcAstErrorCodes.EvaluateNA:
			empty = "#N/A";
			break;
		case CalcAstErrorCodes.EvaluateNull:
			empty = "#NULL!";
			break;
		case CalcAstErrorCodes.EvaluateCircular:
			ULS.SendTraceTag(129108u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionError: Circular is not allowed value in expression ({0}).", node);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnknownErrorValue, node.ToString());
		default:
			ULS.SendTraceTag(129109u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionError: Circular is not allowed value in expression ({0}).", node);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnknownErrorValue, node.ToString());
		}
		expressionSB.Append(empty);
	}

	private static bool NodeNeedsParantheses(AbstractSyntaxTreeNode node)
	{
		if (node.Operation != AbstractSyntaxTreeNode.AstOperation.Function && node.Children != null)
		{
			return node.Children.Length != 0;
		}
		return false;
	}

	private void GetExpressionFunction(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
	{
		if (node.Children == null)
		{
			return;
		}
		expressionSB.Append(node.Value);
		expressionSB.Append("(");
		bool flag = true;
		AbstractSyntaxTreeNode[] children = node.Children;
		foreach (AbstractSyntaxTreeNode node2 in children)
		{
			if (!flag)
			{
				expressionSB.Append(", ");
			}
			else
			{
				flag = false;
			}
			GetExpression(node2, expressionSB);
		}
		expressionSB.Append(")");
	}

	private void GetExpressionUnaryOperand(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
	{
		if (node.Children.Length != 1)
		{
			ULS.SendTraceTag(129110u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionUnaryOperand: Unary operation with not one argument in node ({0}).", node);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnaryOperationWrongArgumentsCount, node.ToString());
		}
		switch (node.Operation)
		{
		case AbstractSyntaxTreeNode.AstOperation.UnaryMinus:
			expressionSB.Append("-");
			GetExpression(node[0], expressionSB);
			break;
		case AbstractSyntaxTreeNode.AstOperation.Percent:
			GetExpression(node[0], expressionSB);
			expressionSB.Append("%");
			break;
		default:
			ULS.SendTraceTag(129111u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionUnaryOperand: Unsupported unary operation in node ({0}).", node);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnsupportedUnaryOperation, node.ToString());
		}
	}

	private void GetExpressionBinaryOperand(AbstractSyntaxTreeNode node, StringBuilder expressionSB)
	{
		if (node.Children.Length != 2)
		{
			ULS.SendTraceTag(129112u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionBinaryOperand: Binary operation with not two argument in node ({0}).", node);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorBinaryOperationWrongArgumentsCount, node.ToString());
		}
		string value;
		switch (node.Operation)
		{
		case AbstractSyntaxTreeNode.AstOperation.Add:
			value = "+";
			break;
		case AbstractSyntaxTreeNode.AstOperation.Sub:
			value = "-";
			break;
		case AbstractSyntaxTreeNode.AstOperation.Mul:
			value = "*";
			break;
		case AbstractSyntaxTreeNode.AstOperation.Div:
			value = "/";
			break;
		case AbstractSyntaxTreeNode.AstOperation.Power:
			value = "^";
			break;
		case AbstractSyntaxTreeNode.AstOperation.LT:
			value = "<";
			break;
		case AbstractSyntaxTreeNode.AstOperation.LE:
			value = "<=";
			break;
		case AbstractSyntaxTreeNode.AstOperation.EQ:
			value = "=";
			break;
		case AbstractSyntaxTreeNode.AstOperation.GE:
			value = ">=";
			break;
		case AbstractSyntaxTreeNode.AstOperation.GT:
			value = ">";
			break;
		case AbstractSyntaxTreeNode.AstOperation.NE:
			value = "<>";
			break;
		case AbstractSyntaxTreeNode.AstOperation.Concat:
			value = "&";
			break;
		default:
			ULS.SendTraceTag(129113u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeToExpression.GetExpressionBinaryOperand: Unsupported binary operation in node ({0}).", node);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.ExpressionGeneratorUnsupportedBinaryOperation, node.ToString());
		}
		if (NodeNeedsParantheses(node[0]))
		{
			expressionSB.Append("(");
			GetExpression(node[0], expressionSB);
			expressionSB.Append(")");
		}
		else
		{
			GetExpression(node[0], expressionSB);
		}
		expressionSB.Append(value);
		if (NodeNeedsParantheses(node[1]))
		{
			expressionSB.Append("(");
			GetExpression(node[1], expressionSB);
			expressionSB.Append(")");
		}
		else
		{
			GetExpression(node[1], expressionSB);
		}
	}
}
