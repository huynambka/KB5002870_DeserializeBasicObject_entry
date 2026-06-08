using System.Text;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class XPathPrintVisitor : XPathVisitor
{
	private StringBuilder _stringBuilder;

	internal string XPath => _stringBuilder.ToString();

	internal XPathPrintVisitor()
	{
		_stringBuilder = new StringBuilder();
	}

	internal static string Print(AstNode astNode)
	{
		XPathPrintVisitor xPathPrintVisitor = new XPathPrintVisitor();
		xPathPrintVisitor.VisitAstNode(astNode, null);
		return xPathPrintVisitor.XPath;
	}

	internal static string PrintSingleAxis(Axis axis)
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (axis.TypeOfAxis)
		{
		case Axis.AxisType.Attribute:
			stringBuilder.Append("@");
			break;
		default:
			stringBuilder.Append(ComputeAxisName(axis));
			stringBuilder.Append("::");
			break;
		case Axis.AxisType.Child:
			break;
		}
		stringBuilder.Append(ComputeAxisNameTest(axis));
		return stringBuilder.ToString();
	}

	internal override void VisitAxis(Axis axis, AstNode followingContext)
	{
		if (axis.Input != null)
		{
			VisitAstNode(axis.Input, axis);
		}
		if (axis.Input != null && axis.Input.Type != AstNode.AstType.Root)
		{
			_stringBuilder.Append('/');
		}
		bool flag = false;
		switch (axis.TypeOfAxis)
		{
		case Axis.AxisType.Child:
			_stringBuilder.Append(ComputeAxisNameTest(axis));
			flag = true;
			break;
		case Axis.AxisType.Attribute:
			_stringBuilder.Append("@");
			_stringBuilder.Append(ComputeAxisNameTest(axis));
			flag = true;
			break;
		case Axis.AxisType.Self:
			if (axis.NodeType == XPathNodeType.All)
			{
				_stringBuilder.Append(".");
				flag = true;
			}
			break;
		case Axis.AxisType.Parent:
			if (axis.NodeType == XPathNodeType.All)
			{
				_stringBuilder.Append("..");
				flag = true;
			}
			break;
		case Axis.AxisType.DescendantOrSelf:
			if (axis.NodeType == XPathNodeType.All && axis.Input != null && followingContext != null)
			{
				flag = true;
			}
			break;
		}
		if (!flag)
		{
			_stringBuilder.Append(ComputeAxisName(axis));
			_stringBuilder.Append("::");
			_stringBuilder.Append(ComputeAxisNameTest(axis));
		}
	}

	internal static string ComputeAxisName(Axis axis)
	{
		return axis.TypeOfAxis switch
		{
			Axis.AxisType.Ancestor => "ancestor", 
			Axis.AxisType.AncestorOrSelf => "ancestor-or-self", 
			Axis.AxisType.Attribute => "attribute", 
			Axis.AxisType.Child => "child", 
			Axis.AxisType.Descendant => "descendant", 
			Axis.AxisType.DescendantOrSelf => "descendant-or-self", 
			Axis.AxisType.Following => "following", 
			Axis.AxisType.FollowingSibling => "following-sibling", 
			Axis.AxisType.Namespace => "namespace", 
			Axis.AxisType.Parent => "parent", 
			Axis.AxisType.Preceding => "preceding", 
			Axis.AxisType.PrecedingSibling => "preceding-sibling", 
			Axis.AxisType.Self => "self", 
			Axis.AxisType.None => throw new InfoPathException("No Axis"), 
			_ => throw new InfoPathException("Invalid Axis"), 
		};
	}

	internal static string ComputeAxisNameTest(Axis axis)
	{
		switch (axis.NodeType)
		{
		case XPathNodeType.Element:
		case XPathNodeType.Attribute:
		{
			string text2 = "";
			if (axis.Prefix.Length != 0)
			{
				text2 = text2 + axis.Prefix + ":";
			}
			if (axis.Name.Length != 0)
			{
				return text2 + axis.Name;
			}
			return text2 + "*";
		}
		case XPathNodeType.All:
			return "node()";
		case XPathNodeType.ProcessingInstruction:
		{
			string text = "processing-instruction(";
			if (axis.Name != null)
			{
				text = text + "'" + axis.Name + "'";
			}
			return text + ")";
		}
		case XPathNodeType.Comment:
			return "comment()";
		case XPathNodeType.Text:
			return "text()";
		default:
			throw new InfoPathException("unexpected axis NameTest type");
		}
	}

	internal override void VisitFilter(Filter filter, AstNode followingContext)
	{
		VisitAstNode(filter.Input, followingContext);
		_stringBuilder.Append('[');
		VisitAstNode(filter.Condition, null);
		_stringBuilder.Append(']');
	}

	internal override void VisitGroup(Group group, AstNode followingContext)
	{
		_stringBuilder.Append('(');
		VisitAstNode(group.GroupNode, followingContext);
		_stringBuilder.Append(')');
	}

	internal override void VisitFunction(Function function, AstNode followingContext)
	{
		bool flag = false;
		_stringBuilder.Append(ComputeFunctionName(function));
		_stringBuilder.Append('(');
		foreach (AstNode argument in function.ArgumentList)
		{
			if (flag)
			{
				_stringBuilder.Append(',');
			}
			flag = true;
			VisitAstNode(argument, null);
		}
		_stringBuilder.Append(')');
	}

	internal static string ComputeFunctionName(Function function)
	{
		switch (function.TypeOfFunction)
		{
		case Function.FunctionType.FuncLast:
			return "last";
		case Function.FunctionType.FuncPosition:
			return "position";
		case Function.FunctionType.FuncCount:
			return "count";
		case Function.FunctionType.FuncLocalName:
			return "local-name";
		case Function.FunctionType.FuncNameSpaceUri:
			return "namespace-uri";
		case Function.FunctionType.FuncName:
			return "name";
		case Function.FunctionType.FuncString:
			return "string";
		case Function.FunctionType.FuncBoolean:
			return "boolean";
		case Function.FunctionType.FuncNumber:
			return "number";
		case Function.FunctionType.FuncTrue:
			return "true";
		case Function.FunctionType.FuncFalse:
			return "false";
		case Function.FunctionType.FuncNot:
			return "not";
		case Function.FunctionType.FuncID:
			return "id";
		case Function.FunctionType.FuncConcat:
			return "concat";
		case Function.FunctionType.FuncStartsWith:
			return "starts-with";
		case Function.FunctionType.FuncContains:
			return "contains";
		case Function.FunctionType.FuncSubstringBefore:
			return "substring-before";
		case Function.FunctionType.FuncSubstringAfter:
			return "substring-after";
		case Function.FunctionType.FuncSubstring:
			return "substring";
		case Function.FunctionType.FuncStringLength:
			return "string-length";
		case Function.FunctionType.FuncNormalize:
			return "normalize-space";
		case Function.FunctionType.FuncTranslate:
			return "translate";
		case Function.FunctionType.FuncLang:
			return "lang";
		case Function.FunctionType.FuncSum:
			return "sum";
		case Function.FunctionType.FuncFloor:
			return "floor";
		case Function.FunctionType.FuncCeiling:
			return "ceiling";
		case Function.FunctionType.FuncRound:
			return "round";
		case Function.FunctionType.FuncUserDefined:
		{
			string text = "";
			if (function.Prefix.Length != 0)
			{
				text = text + function.Prefix + ':';
			}
			return text + function.Name;
		}
		default:
			throw new InfoPathException("Error FunctionType");
		}
	}

	internal override void VisitOperand(Operand operand)
	{
		switch (operand.ReturnType)
		{
		case XPathResultType.Number:
			_stringBuilder.Append(operand.OperandValue.ToString());
			break;
		case XPathResultType.String:
			EscapeQuotesForXPath(_stringBuilder, operand.OperandValue.ToString());
			break;
		default:
			throw new InfoPathException("Unknown literal operand value");
		}
	}

	internal override void VisitOperator(Operator oper)
	{
		VisitAstNode(oper.Operand1, null);
		_stringBuilder.Append(' ');
		_stringBuilder.Append(ComputeOperator(oper));
		_stringBuilder.Append(' ');
		VisitAstNode(oper.Operand2, null);
	}

	internal virtual string ComputeOperator(Operator oper)
	{
		return oper.OperatorType switch
		{
			Operator.Op.PLUS => "+", 
			Operator.Op.MINUS => "-", 
			Operator.Op.MUL => "multiply", 
			Operator.Op.MOD => "mod", 
			Operator.Op.DIV => "div", 
			Operator.Op.LT => "<", 
			Operator.Op.GT => ">", 
			Operator.Op.LE => "<=", 
			Operator.Op.GE => ">=", 
			Operator.Op.EQ => "=", 
			Operator.Op.NE => "!=", 
			Operator.Op.OR => "or", 
			Operator.Op.AND => "and", 
			Operator.Op.UNION => "union", 
			Operator.Op.INVALID => throw new InfoPathException("Invalid operator type"), 
			_ => throw new InfoPathException("Unknown operator type"), 
		};
	}

	internal override void VisitRoot(Root root, AstNode followingContext)
	{
		_stringBuilder.Append('/');
	}

	internal override void VisitVariable(Variable variable)
	{
		_stringBuilder.Append('$');
		if (!string.IsNullOrEmpty(variable.Prefix))
		{
			_stringBuilder.Append(variable.Prefix);
			_stringBuilder.Append(":");
		}
		_stringBuilder.Append(variable.Localname);
	}

	internal static string EscapeQuotesForXPath(string xPath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		EscapeQuotesForXPath(stringBuilder, xPath);
		return stringBuilder.ToString();
	}

	internal static void EscapeQuotesForXPath(StringBuilder stringBuilder, string xPath)
	{
		string[] array = xPath.Split('\'');
		if (array.Length <= 1)
		{
			stringBuilder.Append('\'');
			stringBuilder.Append(xPath);
			stringBuilder.Append('\'');
			return;
		}
		string[] array2 = xPath.Split('"');
		if (array2.Length <= 1)
		{
			stringBuilder.Append('"');
			stringBuilder.Append(xPath);
			stringBuilder.Append('"');
			return;
		}
		stringBuilder.Append("concat(");
		for (int i = 0; i < array.Length; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(",\"'\",");
			}
			stringBuilder.Append('\'');
			stringBuilder.Append(array[i]);
			stringBuilder.Append('\'');
		}
		stringBuilder.Append(")");
	}
}
