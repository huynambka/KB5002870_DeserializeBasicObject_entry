using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Access.Services.Expressions.Tree;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Expressions;

internal sealed class ScriptDecoder : TreeVisitor
{
	public const string NamespacePrefix = "Access.";

	public const string AccessApplicationPrefix = "Access.AccessApplication.";

	public const string NullLiteral = "Access.NullLiteral.Instance";

	private const string BitPrefix = "Access.Bit";

	private const string FloatPrefix = "Access.Float";

	private const string TextPrefix = "Access.Text";

	private const string FunctionNamePrefix = "Access.Functions.";

	private const string GetValueFunction = "Access.AccessApplication.GetValue";

	private const string DateConstructorName = "DateFromParts";

	private const string TimeConstructorName = "TimeFromParts";

	private const string DateTimeConstructorName = "DateWithTimeFromParts";

	private static readonly Dictionary<Function, string> FunctionNames = new Dictionary<Function, string>
	{
		{
			Function.Not,
			"Not"
		},
		{
			Function.UnaryPlus,
			"UnaryPlus"
		},
		{
			Function.UnaryMinus,
			"UnaryMinus"
		},
		{
			Function.Add,
			"Add"
		},
		{
			Function.Subtract,
			"Sub"
		},
		{
			Function.Multiply,
			"Mul"
		},
		{
			Function.Divide,
			"Div"
		},
		{
			Function.Mod,
			"Mod"
		},
		{
			Function.GreaterThan,
			"GT"
		},
		{
			Function.LessThan,
			"LT"
		},
		{
			Function.GreaterThanOrEqual,
			"GE"
		},
		{
			Function.LessThanOrEqual,
			"LE"
		},
		{
			Function.Equal,
			"EQ"
		},
		{
			Function.NotEqual,
			"NE"
		},
		{
			Function.And,
			"And"
		},
		{
			Function.Or,
			"Or"
		},
		{
			Function.Ceiling,
			"Ceiling"
		},
		{
			Function.Choose,
			"Choose"
		},
		{
			Function.Coalesce,
			"Coalesce"
		},
		{
			Function.Concat,
			"Concat"
		},
		{
			Function.DateAdd,
			"DateAdd"
		},
		{
			Function.DateDiff,
			"DateDiff"
		},
		{
			Function.DateFromParts,
			"DateFromParts"
		},
		{
			Function.DatePart,
			"DatePart"
		},
		{
			Function.DateWithTimeFromParts,
			"DateWithTimeFromParts"
		},
		{
			Function.Day,
			"Day"
		},
		{
			Function.Floor,
			"Floor"
		},
		{
			Function.IIf,
			"IIf"
		},
		{
			Function.IsNotNull,
			"IsNotNull"
		},
		{
			Function.IsNull,
			"IsNull"
		},
		{
			Function.Left,
			"Left"
		},
		{
			Function.Len,
			"Len"
		},
		{
			Function.Lower,
			"Lower"
		},
		{
			Function.LTrim,
			"LTrim"
		},
		{
			Function.Month,
			"Month"
		},
		{
			Function.Now,
			"Now"
		},
		{
			Function.Replace,
			"Replace"
		},
		{
			Function.Replicate,
			"Replicate"
		},
		{
			Function.Right,
			"Right"
		},
		{
			Function.Round,
			"Round"
		},
		{
			Function.RTrim,
			"RTrim"
		},
		{
			Function.Sqrt,
			"Sqrt"
		},
		{
			Function.Stuff,
			"Stuff"
		},
		{
			Function.SubString,
			"Substring"
		},
		{
			Function.TimeFromParts,
			"TimeFromParts"
		},
		{
			Function.Today,
			"Today"
		},
		{
			Function.Upper,
			"Upper"
		},
		{
			Function.UserDisplayName,
			"UserDisplayName"
		},
		{
			Function.UserEmailAddress,
			"UserEmailAddress"
		},
		{
			Function.Year,
			"Year"
		}
	};

	private StringBuilder m_expression;

	private ScriptDecoder()
	{
		m_expression = new StringBuilder(512);
	}

	public static string DecodeTree(TreeNode rootNode)
	{
		ScriptDecoder scriptDecoder = new ScriptDecoder();
		scriptDecoder.VisitTreeNode(rootNode);
		StringBuilder expression = scriptDecoder.m_expression;
		ULS.SendTraceTag(795864u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "ScriptDecoder.DecodeTree: Final length of script expression: {0}", expression.Length);
		return expression.ToString();
	}

	public static string FormatDate(DateTime date)
	{
		return string.Format(CultureInfo.InvariantCulture, "Access.DateValue.fromParts({0},{1},{2})", new object[3] { date.Year, date.Month, date.Day });
	}

	public static string FormatTime(DateTime date)
	{
		return string.Format(CultureInfo.InvariantCulture, "Access.TimeValue.fromParts({0},{1},{2},{3})", date.Hour, date.Minute, date.Second, date.Millisecond);
	}

	public static string FormatDateTime(DateTime date)
	{
		return string.Format(CultureInfo.InvariantCulture, "Access.DateTimeValue.fromParts({0},{1},{2},{3},{4},{5},{6})", date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, date.Millisecond);
	}

	public override TreeNode Visit(Parameter node)
	{
		throw new NotImplementedException("Parameter node type is not supported in JavaScript.");
	}

	public override TreeNode Visit(FieldReference node)
	{
		WriteEscapedString("Access.AccessApplication.GetValue", node.Name);
		return node;
	}

	public override TreeNode Visit(StringLiteral node)
	{
		WriteStringLiteral(node.Value);
		return node;
	}

	public override TreeNode Visit(NullLiteral node)
	{
		m_expression.Append("Access.NullLiteral.Instance");
		return node;
	}

	public override TreeNode Visit(DecimalLiteral node)
	{
		WriteNumericLiteral("Access.Float", (double)node.Value);
		return node;
	}

	public override TreeNode Visit(IntegerLiteral node)
	{
		WriteNumericLiteral("Access.Float", node.Value);
		return node;
	}

	public override TreeNode Visit(BitLiteral node)
	{
		WriteNumericLiteral("Access.Bit", node.Value ? 1 : 0);
		return node;
	}

	public override TreeNode Visit(DateLiteral node)
	{
		m_expression.Append(FormatDate(node.Value));
		return node;
	}

	public override TreeNode Visit(TimeLiteral node)
	{
		m_expression.Append(FormatTime(node.Value));
		return node;
	}

	public override TreeNode Visit(DateTimeLiteral node)
	{
		m_expression.Append(FormatDateTime(node.Value));
		return node;
	}

	public override TreeNode Visit(DatePartLiteral node)
	{
		m_expression.Append('\'');
		m_expression.Append(node.Value.ToString());
		m_expression.Append('\'');
		return node;
	}

	public override TreeNode Visit(FunctionCall node)
	{
		Function function = node.Function;
		if (function == Function.Cast)
		{
			return VisitTreeNode(node[0]);
		}
		if (!FunctionNames.TryGetValue(function, out var value))
		{
			ULS.SendTraceTag(795866u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ScriptDecoder.Visit_FunctionCall: Function '{0}' is not supported in JavaScript.", function);
			throw new ExpressionException(string.Concat("Function '", function, "' is not supported in JavaScript."));
		}
		bool flag = HasVariableLengthArgumentList(function);
		m_expression.Append("Access.Functions.");
		m_expression.Append(value);
		m_expression.Append('(');
		m_expression.Append(flag ? "[" : string.Empty);
		foreach (TreeNode argument in node.Arguments)
		{
			VisitTreeNode(argument);
			m_expression.Append(',');
		}
		if (node.NumArguments > 0)
		{
			m_expression.Length--;
		}
		m_expression.Append(flag ? "]" : string.Empty);
		m_expression.Append(')');
		return node;
	}

	private static bool HasVariableLengthArgumentList(Function function)
	{
		switch (function)
		{
		case Function.Choose:
		case Function.Coalesce:
		case Function.Concat:
			return true;
		default:
			return false;
		}
	}

	private void WriteEscapedString(string function, string value)
	{
		value = StringUtilities.CreateJavaScriptStringLiteral(value);
		m_expression.AppendFormat(CultureInfo.InvariantCulture, "{0}({1})", new object[2] { function, value });
	}

	private void WriteStringLiteral(string value)
	{
		WriteEscapedString("new Access.Text", value);
	}

	private void WriteNumericLiteral(string prefix, double value)
	{
		m_expression.AppendFormat(CultureInfo.InvariantCulture, "new {0}({1})", new object[2] { prefix, value });
	}
}
