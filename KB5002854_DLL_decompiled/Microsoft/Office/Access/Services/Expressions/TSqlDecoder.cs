using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Access.Services.Expressions.Tree;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Expressions;

internal class TSqlDecoder : TreeVisitor
{
	private abstract class DecoderInfo
	{
		public int Precedence { get; private set; }

		protected DecoderInfo(int precedence)
		{
			Precedence = precedence;
		}

		public abstract void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor);
	}

	private class FunctionInfo : DecoderInfo
	{
		private const int FunctionPrecedence = int.MaxValue;

		public string Name { get; private set; }

		public FunctionInfo(string name)
			: base(int.MaxValue)
		{
			Name = name;
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			expression.Append(Name);
			expression.Append('(');
			foreach (TreeNode argument in functionCall.Arguments)
			{
				visitor.VisitTreeNode(argument);
				expression.Append(", ");
			}
			if (functionCall.NumArguments > 0)
			{
				expression.Length -= ", ".Length;
			}
			expression.Append(')');
		}
	}

	private class CastFunctionInfo : FunctionInfo
	{
		public CastFunctionInfo(string name)
			: base(name)
		{
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			expression.Append(base.Name);
			expression.Append('(');
			visitor.VisitTreeNode(functionCall[0]);
			expression.Append(" AS ");
			visitor.VisitTreeNode(functionCall[1]);
			expression.Append(')');
		}
	}

	private class ParseFunctionInfo : FunctionInfo
	{
		public ParseFunctionInfo(string name)
			: base(name)
		{
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			expression.Append(base.Name);
			expression.Append('(');
			visitor.VisitTreeNode(functionCall[0]);
			expression.Append(" AS ");
			visitor.VisitTreeNode(functionCall[1]);
			expression.Append(" USING ");
			visitor.VisitTreeNode(functionCall[2]);
			expression.Append(')');
		}
	}

	private class NullaryOperatorInfo : DecoderInfo
	{
		private const int NullaryOperatorPrecedence = 0;

		public string Output { get; private set; }

		public NullaryOperatorInfo(string output)
			: base(0)
		{
			Output = output;
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			expression.Append(Output);
		}
	}

	private class UnaryPrefixOperatorInfo : DecoderInfo
	{
		public string Output { get; private set; }

		public UnaryPrefixOperatorInfo(string output, int precedence)
			: base(precedence)
		{
			Output = output;
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			expression.Append(Output);
			visitor.VisitTreeNode(functionCall[0]);
		}
	}

	private class BinaryOperatorInfo : DecoderInfo
	{
		public string Output { get; private set; }

		public BinaryOperatorInfo(string output, int precedence)
			: base(precedence)
		{
			Output = output;
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			visitor.VisitTreeNode(functionCall[0]);
			expression.Append(Output);
			visitor.VisitTreeNode(functionCall[1]);
		}
	}

	private abstract class NegatableOperatorInfo : DecoderInfo
	{
		protected bool IsNegated { get; private set; }

		public NegatableOperatorInfo(int precedence, bool isNegated)
			: base(precedence)
		{
			IsNegated = isNegated;
		}
	}

	private class InOperatorInfo : NegatableOperatorInfo
	{
		private const int InOperatorPrecedence = 4;

		public InOperatorInfo(bool isNegated)
			: base(4, isNegated)
		{
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			visitor.VisitTreeNode(functionCall[0]);
			expression.Append(base.IsNegated ? " NOT IN (" : " IN (");
			for (int i = 1; i < functionCall.NumArguments; i++)
			{
				visitor.VisitTreeNode(functionCall[i]);
				expression.Append(", ");
			}
			expression.Length -= ", ".Length;
			expression.Append(')');
		}
	}

	private class LikeOperatorInfo : NegatableOperatorInfo
	{
		private const int LikeOperatorPrecedence = 4;

		public LikeOperatorInfo(bool isNegated)
			: base(4, isNegated)
		{
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			visitor.VisitTreeNode(functionCall[0]);
			expression.Append(base.IsNegated ? " NOT LIKE " : " LIKE ");
			visitor.VisitTreeNode(functionCall[1]);
			if (functionCall.NumArguments == 3)
			{
				expression.Append(" ESCAPE ");
				visitor.VisitTreeNode(functionCall[2]);
			}
		}
	}

	private class BetweenOperatorInfo : NegatableOperatorInfo
	{
		private const int BetweenOperatorPrecedence = 4;

		public BetweenOperatorInfo(bool isNegated)
			: base(4, isNegated)
		{
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			visitor.VisitTreeNode(functionCall[0]);
			expression.Append(base.IsNegated ? " NOT BETWEEN " : " BETWEEN ");
			visitor.VisitTreeNode(functionCall[1]);
			expression.Append(" AND ");
			visitor.VisitTreeNode(functionCall[2]);
		}
	}

	private class IsNullOperatorInfo : NegatableOperatorInfo
	{
		private const int IsNullOperatorPrecedence = 4;

		public IsNullOperatorInfo(bool isNegated)
			: base(4, isNegated)
		{
		}

		public override void WriteFunctionCall(StringBuilder expression, FunctionCall functionCall, TreeVisitor visitor)
		{
			visitor.VisitTreeNode(functionCall[0]);
			expression.Append(base.IsNegated ? " IS NOT NULL" : " IS NULL");
		}
	}

	private const string CustomFunctionQualifier = "AccessSystem.";

	private const string DateConstructorName = "DATEFROMPARTS";

	private const string TimeConstructorName = "TIMEFROMPARTS";

	private const string DateTimeConstructorName = "DATETIME2FROMPARTS";

	private const string ArgumentSeparator = ", ";

	private static readonly Dictionary<Function, DecoderInfo> DecoderInfos = new Dictionary<Function, DecoderInfo>
	{
		{
			Function.Not,
			new UnaryPrefixOperatorInfo("NOT ", 3)
		},
		{
			Function.UnaryPlus,
			new UnaryPrefixOperatorInfo("+", 8)
		},
		{
			Function.UnaryMinus,
			new UnaryPrefixOperatorInfo("-", 8)
		},
		{
			Function.NullaryStar,
			new NullaryOperatorInfo("*")
		},
		{
			Function.Add,
			new BinaryOperatorInfo(" + ", 6)
		},
		{
			Function.Subtract,
			new BinaryOperatorInfo(" - ", 6)
		},
		{
			Function.Multiply,
			new BinaryOperatorInfo(" * ", 7)
		},
		{
			Function.Divide,
			new BinaryOperatorInfo(" / ", 7)
		},
		{
			Function.Mod,
			new BinaryOperatorInfo(" % ", 7)
		},
		{
			Function.GreaterThan,
			new BinaryOperatorInfo(" > ", 5)
		},
		{
			Function.LessThan,
			new BinaryOperatorInfo(" < ", 5)
		},
		{
			Function.GreaterThanOrEqual,
			new BinaryOperatorInfo(" >= ", 5)
		},
		{
			Function.LessThanOrEqual,
			new BinaryOperatorInfo(" <= ", 5)
		},
		{
			Function.Equal,
			new BinaryOperatorInfo(" = ", 5)
		},
		{
			Function.NotEqual,
			new BinaryOperatorInfo(" <> ", 5)
		},
		{
			Function.And,
			new BinaryOperatorInfo(" AND ", 2)
		},
		{
			Function.Or,
			new BinaryOperatorInfo(" OR ", 1)
		},
		{
			Function.Between,
			new BetweenOperatorInfo(isNegated: false)
		},
		{
			Function.NotBetween,
			new BetweenOperatorInfo(isNegated: true)
		},
		{
			Function.IsNull,
			new IsNullOperatorInfo(isNegated: false)
		},
		{
			Function.IsNotNull,
			new IsNullOperatorInfo(isNegated: true)
		},
		{
			Function.Like,
			new LikeOperatorInfo(isNegated: false)
		},
		{
			Function.NotLike,
			new LikeOperatorInfo(isNegated: true)
		},
		{
			Function.In,
			new InOperatorInfo(isNegated: false)
		},
		{
			Function.NotIn,
			new InOperatorInfo(isNegated: true)
		},
		{
			Function.Abs,
			new FunctionInfo("ABS")
		},
		{
			Function.Avg,
			new FunctionInfo("AVG")
		},
		{
			Function.Cast,
			new CastFunctionInfo("CAST")
		},
		{
			Function.Ceiling,
			new FunctionInfo("CEILING")
		},
		{
			Function.CharIndex,
			new FunctionInfo("CHARINDEX")
		},
		{
			Function.Choose,
			new FunctionInfo("CHOOSE")
		},
		{
			Function.Coalesce,
			new FunctionInfo("COALESCE")
		},
		{
			Function.Concat,
			new FunctionInfo("CONCAT")
		},
		{
			Function.Count,
			new FunctionInfo("COUNT")
		},
		{
			Function.DateAdd,
			new FunctionInfo("DATEADD")
		},
		{
			Function.DateDiff,
			new FunctionInfo("DATEDIFF")
		},
		{
			Function.DateFromParts,
			new FunctionInfo("DATEFROMPARTS")
		},
		{
			Function.DatePart,
			new FunctionInfo("DATEPART")
		},
		{
			Function.DateWithTimeFromParts,
			new FunctionInfo("DATETIME2FROMPARTS")
		},
		{
			Function.Day,
			new FunctionInfo("DAY")
		},
		{
			Function.EOMonth,
			new FunctionInfo("EOMONTH")
		},
		{
			Function.Exp,
			new FunctionInfo("EXP")
		},
		{
			Function.Floor,
			new FunctionInfo("FLOOR")
		},
		{
			Function.Format,
			new FunctionInfo("FORMAT")
		},
		{
			Function.IIf,
			new FunctionInfo("IIF")
		},
		{
			Function.Left,
			new FunctionInfo("LEFT")
		},
		{
			Function.Len,
			new FunctionInfo("LEN")
		},
		{
			Function.Log,
			new FunctionInfo("LOG")
		},
		{
			Function.Log10,
			new FunctionInfo("LOG10")
		},
		{
			Function.Lower,
			new FunctionInfo("LOWER")
		},
		{
			Function.LTrim,
			new FunctionInfo("LTRIM")
		},
		{
			Function.Max,
			new FunctionInfo("MAX")
		},
		{
			Function.Min,
			new FunctionInfo("MIN")
		},
		{
			Function.Month,
			new FunctionInfo("MONTH")
		},
		{
			Function.Now,
			new FunctionInfo("AccessSystem.NOW")
		},
		{
			Function.Parse,
			new ParseFunctionInfo("PARSE")
		},
		{
			Function.Pi,
			new FunctionInfo("PI")
		},
		{
			Function.Power,
			new FunctionInfo("POWER")
		},
		{
			Function.Rand,
			new FunctionInfo("RAND")
		},
		{
			Function.Replace,
			new FunctionInfo("REPLACE")
		},
		{
			Function.Replicate,
			new FunctionInfo("REPLICATE")
		},
		{
			Function.Right,
			new FunctionInfo("RIGHT")
		},
		{
			Function.Round,
			new FunctionInfo("ROUND")
		},
		{
			Function.RTrim,
			new FunctionInfo("RTRIM")
		},
		{
			Function.Sign,
			new FunctionInfo("SIGN")
		},
		{
			Function.Sqrt,
			new FunctionInfo("SQRT")
		},
		{
			Function.StDev,
			new FunctionInfo("STDEV")
		},
		{
			Function.Stuff,
			new FunctionInfo("STUFF")
		},
		{
			Function.SubString,
			new FunctionInfo("SUBSTRING")
		},
		{
			Function.Sum,
			new FunctionInfo("SUM")
		},
		{
			Function.TimeFromParts,
			new FunctionInfo("TIMEFROMPARTS")
		},
		{
			Function.Today,
			new FunctionInfo("AccessSystem.TODAY")
		},
		{
			Function.TryCast,
			new CastFunctionInfo("TRY_CAST")
		},
		{
			Function.TryParse,
			new ParseFunctionInfo("TRY_PARSE")
		},
		{
			Function.Update,
			new FunctionInfo("UPDATE")
		},
		{
			Function.Upper,
			new FunctionInfo("UPPER")
		},
		{
			Function.Var,
			new FunctionInfo("VAR")
		},
		{
			Function.Year,
			new FunctionInfo("YEAR")
		}
	};

	private static readonly Dictionary<TypeLiteralValue, string> TypeLiteralTranslations = new Dictionary<TypeLiteralValue, string>
	{
		{
			TypeLiteralValue.Float,
			"float"
		},
		{
			TypeLiteralValue.Integer,
			"int"
		},
		{
			TypeLiteralValue.Currency,
			"decimal(28,6)"
		},
		{
			TypeLiteralValue.YesNo,
			"bit"
		},
		{
			TypeLiteralValue.ShortText,
			"nvarchar(4000)"
		},
		{
			TypeLiteralValue.LongText,
			"nvarchar(max)"
		},
		{
			TypeLiteralValue.DateWithTime,
			"datetime2(3)"
		},
		{
			TypeLiteralValue.Date,
			"date"
		},
		{
			TypeLiteralValue.Time,
			"time(3)"
		}
	};

	private static readonly Dictionary<DatePartLiteralValue, string> DatePartLiteralTranslations = new Dictionary<DatePartLiteralValue, string>
	{
		{
			DatePartLiteralValue.Year,
			"year"
		},
		{
			DatePartLiteralValue.Quarter,
			"quarter"
		},
		{
			DatePartLiteralValue.Month,
			"month"
		},
		{
			DatePartLiteralValue.DayOfYear,
			"dayofyear"
		},
		{
			DatePartLiteralValue.Day,
			"day"
		},
		{
			DatePartLiteralValue.Week,
			"week"
		},
		{
			DatePartLiteralValue.Weekday,
			"weekday"
		},
		{
			DatePartLiteralValue.Hour,
			"hour"
		},
		{
			DatePartLiteralValue.Minute,
			"minute"
		},
		{
			DatePartLiteralValue.Second,
			"second"
		},
		{
			DatePartLiteralValue.Millisecond,
			"millisecond"
		},
		{
			DatePartLiteralValue.IsoWeek,
			"iso_week"
		}
	};

	protected StringBuilder Expression { get; private set; }

	protected TSqlDecoder()
	{
		Expression = new StringBuilder(512);
	}

	public static string DecodeTree(TreeNode rootNode)
	{
		TSqlDecoder tSqlDecoder = new TSqlDecoder();
		tSqlDecoder.VisitTreeNode(rootNode);
		StringBuilder expression = tSqlDecoder.Expression;
		ULS.SendTraceTag(262869u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "TSqlDecoder.DecodeTree: Final length of T-SQL expression: {0}", expression.Length);
		return expression.ToString();
	}

	public override TreeNode Visit(FieldReference node)
	{
		string alias;
		string nameWithAlias = StringUtilities.GetNameWithAlias(node.Name, allowFiveParts: true, out alias);
		if (!string.IsNullOrEmpty(alias))
		{
			Expression.Append(SqlSecurity.EscapeIdentifier(alias));
			Expression.Append('.');
		}
		Expression.Append(SqlSecurity.EscapeIdentifier(nameWithAlias));
		return node;
	}

	public override TreeNode Visit(Parameter node)
	{
		Expression.Append('@');
		Expression.Append(SqlSecurity.EnsureSafeVariableName(node.Name));
		return node;
	}

	public override TreeNode Visit(NullLiteral node)
	{
		Expression.Append("NULL");
		return node;
	}

	public override TreeNode Visit(StringLiteral node)
	{
		string value = SqlSecurity.EscapeValue(node.Value);
		Expression.Append(value);
		return node;
	}

	public override TreeNode Visit(DecimalLiteral node)
	{
		string text = node.Value.ToString("G", CultureInfo.InvariantCulture);
		Expression.Append(text);
		if (!text.Contains("."))
		{
			Expression.Append(".0");
		}
		return node;
	}

	public override TreeNode Visit(IntegerLiteral node)
	{
		Expression.AppendFormat(CultureInfo.InvariantCulture, "{0:D}", new object[1] { node.Value });
		return node;
	}

	public override TreeNode Visit(DateLiteral node)
	{
		WriteDateTimeLiteral(Expression, node.Value, "DATEFROMPARTS", isDate: true, isTime: false);
		return node;
	}

	public override TreeNode Visit(TimeLiteral node)
	{
		WriteDateTimeLiteral(Expression, node.Value, "TIMEFROMPARTS", isDate: false, isTime: true);
		return node;
	}

	public override TreeNode Visit(DateTimeLiteral node)
	{
		WriteDateTimeLiteral(Expression, node.Value, "DATETIME2FROMPARTS", isDate: true, isTime: true);
		return node;
	}

	public override TreeNode Visit(FunctionCall node)
	{
		Function function = node.Function;
		DecoderInfo decoderInfo = DecoderInfos[function];
		if (node.NeedsParentheses)
		{
			Expression.Append('(');
		}
		ParenthesizeChildren(node, decoderInfo);
		decoderInfo.WriteFunctionCall(Expression, node, this);
		if (node.NeedsParentheses)
		{
			Expression.Append(')');
		}
		return node;
	}

	public override TreeNode Visit(BitLiteral node)
	{
		Expression.AppendFormat(CultureInfo.InvariantCulture, "CAST('{0}' AS bit)", new object[1] { node.Value });
		return node;
	}

	public override TreeNode Visit(TypeLiteral node)
	{
		string value = TypeLiteralTranslations[node.Value];
		Expression.Append(value);
		return node;
	}

	public override TreeNode Visit(DatePartLiteral node)
	{
		string value = DatePartLiteralTranslations[node.Value];
		Expression.Append(value);
		return node;
	}

	private static void ParenthesizeChildren(FunctionCall node, DecoderInfo info)
	{
		if (info is UnaryPrefixOperatorInfo)
		{
			int precedence = info.Precedence;
			if (node[0] is FunctionCall functionCall && precedence > DecoderInfos[functionCall.Function].Precedence)
			{
				functionCall.NeedsParentheses = true;
			}
		}
		else if (info is BinaryOperatorInfo)
		{
			int precedence2 = info.Precedence;
			if (node[0] is FunctionCall functionCall2 && precedence2 > DecoderInfos[functionCall2.Function].Precedence)
			{
				functionCall2.NeedsParentheses = true;
			}
			if (node[1] is FunctionCall functionCall3 && precedence2 >= DecoderInfos[functionCall3.Function].Precedence)
			{
				functionCall3.NeedsParentheses = true;
			}
		}
	}

	private static void WriteDateTimeLiteral(StringBuilder expression, DateTime value, string functionName, bool isDate, bool isTime)
	{
		expression.Append(functionName);
		expression.Append('(');
		if (isDate)
		{
			expression.AppendFormat(CultureInfo.InvariantCulture, "{0}, {1}, {2}", new object[3] { value.Year, value.Month, value.Day });
			if (isTime)
			{
				expression.Append(", ");
			}
		}
		if (isTime)
		{
			expression.AppendFormat(CultureInfo.InvariantCulture, "{0}, {1}, {2}", new object[3] { value.Hour, value.Minute, value.Second });
			expression.Append(", 0, 3");
		}
		expression.Append(')');
	}
}
