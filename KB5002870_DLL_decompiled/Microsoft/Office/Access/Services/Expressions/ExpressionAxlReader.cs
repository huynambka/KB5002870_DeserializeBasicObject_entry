using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security;
using System.Text;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Expressions.Tree;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Expressions;

internal class ExpressionAxlReader
{
	internal static class AxlNames
	{
		public static readonly XName BitLiteral = Axl.AxlNamespace + "BitLiteral";

		public static readonly XName DateLiteral = Axl.AxlNamespace + "DateLiteral";

		public static readonly XName DatePartLiteral = Axl.AxlNamespace + "DatePartLiteral";

		public static readonly XName DateTimeLiteral = Axl.AxlNamespace + "DateTimeLiteral";

		public static readonly XName Expression = Axl.AxlNamespace + "Expression";

		public static readonly XName DecimalLiteral = Axl.AxlNamespace + "DecimalLiteral";

		public static readonly XName FunctionCall = Axl.AxlNamespace + "FunctionCall";

		public static readonly XName Identifier = Axl.AxlNamespace + "Identifier";

		public static readonly XName IntegerLiteral = Axl.AxlNamespace + "IntegerLiteral";

		public static readonly XName NullLiteral = Axl.AxlNamespace + "NullLiteral";

		public static readonly XName Original = Axl.AxlNamespace + "Original";

		public static readonly XName StringLiteral = Axl.AxlNamespace + "StringLiteral";

		public static readonly XName TimeLiteral = Axl.AxlNamespace + "TimeLiteral";

		public static readonly XName TypeLiteral = Axl.AxlNamespace + "TypeLiteral";

		public static readonly XName Index = "Index";

		public static readonly XName Name = "Name";

		public static readonly XName Value = "Value";
	}

	private class FunctionInfo
	{
		public Function Function { get; private set; }

		public ExpressionContexts ValidContexts { get; private set; }

		public int MinArguments { get; private set; }

		public int MaxArguments { get; private set; }

		public FunctionInfo(Function function, ExpressionContexts contexts, int numArguments)
			: this(function, contexts, numArguments, numArguments)
		{
		}

		public FunctionInfo(Function function, ExpressionContexts contexts, int minArguments, int maxArguments)
		{
			Function = function;
			ValidContexts = contexts;
			MinArguments = minArguments;
			MaxArguments = maxArguments;
		}
	}

	private const string GenerateAxlFromJsonFunctionName = "Access.AccessApplication.GenerateAxlFromJson";

	private static readonly Dictionary<string, FunctionInfo> FunctionInfos = new Dictionary<string, FunctionInfo>(StringComparer.Ordinal)
	{
		{
			"+",
			new FunctionInfo(Function.Add, ExpressionContexts.All, 1, 2)
		},
		{
			"-",
			new FunctionInfo(Function.Subtract, ExpressionContexts.All, 1, 2)
		},
		{
			"*",
			new FunctionInfo(Function.Multiply, ExpressionContexts.All, 0, 2)
		},
		{
			"/",
			new FunctionInfo(Function.Divide, ExpressionContexts.All, 2)
		},
		{
			"%",
			new FunctionInfo(Function.Mod, ExpressionContexts.All, 2)
		},
		{
			">",
			new FunctionInfo(Function.GreaterThan, ExpressionContexts.All, 2)
		},
		{
			"<",
			new FunctionInfo(Function.LessThan, ExpressionContexts.All, 2)
		},
		{
			">=",
			new FunctionInfo(Function.GreaterThanOrEqual, ExpressionContexts.All, 2)
		},
		{
			"<=",
			new FunctionInfo(Function.LessThanOrEqual, ExpressionContexts.All, 2)
		},
		{
			"=",
			new FunctionInfo(Function.Equal, ExpressionContexts.All, 2)
		},
		{
			"<>",
			new FunctionInfo(Function.NotEqual, ExpressionContexts.All, 2)
		},
		{
			"And",
			new FunctionInfo(Function.And, ExpressionContexts.All, 2)
		},
		{
			"Between",
			new FunctionInfo(Function.Between, ExpressionContexts.DataTier, 3)
		},
		{
			"IsNull",
			new FunctionInfo(Function.IsNull, ExpressionContexts.All, 1)
		},
		{
			"Not",
			new FunctionInfo(Function.Not, ExpressionContexts.All, 1)
		},
		{
			"Or",
			new FunctionInfo(Function.Or, ExpressionContexts.All, 2)
		},
		{
			"Like",
			new FunctionInfo(Function.Like, ExpressionContexts.DataTier | ExpressionContexts.Filter, 2, 3)
		},
		{
			"In",
			new FunctionInfo(Function.In, ExpressionContexts.DataTier, 2, int.MaxValue)
		},
		{
			"Abs",
			new FunctionInfo(Function.Abs, ExpressionContexts.DataTier, 1)
		},
		{
			"Avg",
			new FunctionInfo(Function.Avg, ExpressionContexts.Sql, 1)
		},
		{
			"Cast",
			new FunctionInfo(Function.Cast, ExpressionContexts.Sql | ExpressionContexts.DataMacro | ExpressionContexts.ValidationAndDefaultValues, 2)
		},
		{
			"Ceiling",
			new FunctionInfo(Function.Ceiling, ExpressionContexts.All, 1)
		},
		{
			"CharIndex",
			new FunctionInfo(Function.CharIndex, ExpressionContexts.DataTier, 2, 3)
		},
		{
			"Choose",
			new FunctionInfo(Function.Choose, ExpressionContexts.All, 2, 254)
		},
		{
			"Coalesce",
			new FunctionInfo(Function.Coalesce, ExpressionContexts.All, 2, 254)
		},
		{
			"Concat",
			new FunctionInfo(Function.Concat, ExpressionContexts.All, 2, 254)
		},
		{
			"Count",
			new FunctionInfo(Function.Count, ExpressionContexts.Sql, 1)
		},
		{
			"DateAdd",
			new FunctionInfo(Function.DateAdd, ExpressionContexts.All, 3)
		},
		{
			"DateDiff",
			new FunctionInfo(Function.DateDiff, ExpressionContexts.All, 3)
		},
		{
			"DateFromParts",
			new FunctionInfo(Function.DateFromParts, ExpressionContexts.All, 3)
		},
		{
			"DatePart",
			new FunctionInfo(Function.DatePart, ExpressionContexts.All, 2)
		},
		{
			"DateWithTimeFromParts",
			new FunctionInfo(Function.DateWithTimeFromParts, ExpressionContexts.All, 6)
		},
		{
			"Day",
			new FunctionInfo(Function.Day, ExpressionContexts.All, 1)
		},
		{
			"EOMonth",
			new FunctionInfo(Function.EOMonth, ExpressionContexts.DataTier, 2)
		},
		{
			"Exp",
			new FunctionInfo(Function.Exp, ExpressionContexts.DataTier, 1)
		},
		{
			"Floor",
			new FunctionInfo(Function.Floor, ExpressionContexts.All, 1)
		},
		{
			"Format",
			new FunctionInfo(Function.Format, ExpressionContexts.Sql | ExpressionContexts.DataMacro | ExpressionContexts.ValidationAndDefaultValues, 2)
		},
		{
			"IIf",
			new FunctionInfo(Function.IIf, ExpressionContexts.All, 3)
		},
		{
			"Left",
			new FunctionInfo(Function.Left, ExpressionContexts.All, 2)
		},
		{
			"Len",
			new FunctionInfo(Function.Len, ExpressionContexts.All, 1)
		},
		{
			"Log",
			new FunctionInfo(Function.Log, ExpressionContexts.DataTier, 1, 2)
		},
		{
			"Log10",
			new FunctionInfo(Function.Log10, ExpressionContexts.DataTier, 1)
		},
		{
			"Lower",
			new FunctionInfo(Function.Lower, ExpressionContexts.All, 1)
		},
		{
			"LTrim",
			new FunctionInfo(Function.LTrim, ExpressionContexts.All, 1)
		},
		{
			"Max",
			new FunctionInfo(Function.Max, ExpressionContexts.Sql, 1)
		},
		{
			"Min",
			new FunctionInfo(Function.Min, ExpressionContexts.Sql, 1)
		},
		{
			"Month",
			new FunctionInfo(Function.Month, ExpressionContexts.All, 1)
		},
		{
			"Now",
			new FunctionInfo(Function.Now, ExpressionContexts.NoCalculatedColumn, 0)
		},
		{
			"Parse",
			new FunctionInfo(Function.Parse, ExpressionContexts.Sql | ExpressionContexts.DataMacro | ExpressionContexts.ValidationAndDefaultValues, 2)
		},
		{
			"Pi",
			new FunctionInfo(Function.Pi, ExpressionContexts.DataTier, 0)
		},
		{
			"Power",
			new FunctionInfo(Function.Power, ExpressionContexts.DataTier, 2)
		},
		{
			"Rand",
			new FunctionInfo(Function.Rand, ExpressionContexts.Sql | ExpressionContexts.DataMacro | ExpressionContexts.ValidationAndDefaultValues, 0, 1)
		},
		{
			"Replace",
			new FunctionInfo(Function.Replace, ExpressionContexts.All, 3)
		},
		{
			"Replicate",
			new FunctionInfo(Function.Replicate, ExpressionContexts.All, 2)
		},
		{
			"Right",
			new FunctionInfo(Function.Right, ExpressionContexts.All, 2)
		},
		{
			"Round",
			new FunctionInfo(Function.Round, ExpressionContexts.All, 2, 3)
		},
		{
			"RTrim",
			new FunctionInfo(Function.RTrim, ExpressionContexts.All, 1)
		},
		{
			"Sign",
			new FunctionInfo(Function.Sign, ExpressionContexts.DataTier, 1)
		},
		{
			"Sqrt",
			new FunctionInfo(Function.Sqrt, ExpressionContexts.All, 1)
		},
		{
			"StDev",
			new FunctionInfo(Function.StDev, ExpressionContexts.Sql, 1)
		},
		{
			"Stuff",
			new FunctionInfo(Function.Stuff, ExpressionContexts.All, 4)
		},
		{
			"SubString",
			new FunctionInfo(Function.SubString, ExpressionContexts.All, 3)
		},
		{
			"Sum",
			new FunctionInfo(Function.Sum, ExpressionContexts.Sql, 1)
		},
		{
			"TimeFromParts",
			new FunctionInfo(Function.TimeFromParts, ExpressionContexts.All, 3)
		},
		{
			"Today",
			new FunctionInfo(Function.Today, ExpressionContexts.NoCalculatedColumn, 0)
		},
		{
			"Try_Cast",
			new FunctionInfo(Function.TryCast, ExpressionContexts.Sql | ExpressionContexts.DataMacro | ExpressionContexts.ValidationAndDefaultValues, 2)
		},
		{
			"Try_Parse",
			new FunctionInfo(Function.TryParse, ExpressionContexts.Sql | ExpressionContexts.DataMacro | ExpressionContexts.ValidationAndDefaultValues, 2)
		},
		{
			"Update",
			new FunctionInfo(Function.Update, ExpressionContexts.DataMacro, 1)
		},
		{
			"Upper",
			new FunctionInfo(Function.Upper, ExpressionContexts.All, 1)
		},
		{
			"UserDisplayName",
			new FunctionInfo(Function.UserDisplayName, ExpressionContexts.JavaScript, 0)
		},
		{
			"UserEmailAddress",
			new FunctionInfo(Function.UserEmailAddress, ExpressionContexts.JavaScript, 0)
		},
		{
			"Var",
			new FunctionInfo(Function.Var, ExpressionContexts.Sql, 1)
		},
		{
			"Year",
			new FunctionInfo(Function.Year, ExpressionContexts.All, 1)
		}
	};

	private static readonly Dictionary<string, TypeLiteralValue> TypeLiterals = new Dictionary<string, TypeLiteralValue>(StringComparer.Ordinal)
	{
		{
			"FLOAT",
			TypeLiteralValue.Float
		},
		{
			"INTEGER",
			TypeLiteralValue.Integer
		},
		{
			"CURRENCY",
			TypeLiteralValue.Currency
		},
		{
			"YESNO",
			TypeLiteralValue.YesNo
		},
		{
			"TEXT",
			TypeLiteralValue.ShortText
		},
		{
			"SHORTTEXT",
			TypeLiteralValue.ShortText
		},
		{
			"LONGTEXT",
			TypeLiteralValue.LongText
		},
		{
			"DATEWITHTIME",
			TypeLiteralValue.DateWithTime
		},
		{
			"DATE",
			TypeLiteralValue.Date
		},
		{
			"TIME",
			TypeLiteralValue.Time
		}
	};

	private static readonly Dictionary<string, DatePartLiteralValue> DatePartLiterals = new Dictionary<string, DatePartLiteralValue>(StringComparer.Ordinal)
	{
		{
			"YEAR",
			DatePartLiteralValue.Year
		},
		{
			"QUARTER",
			DatePartLiteralValue.Quarter
		},
		{
			"MONTH",
			DatePartLiteralValue.Month
		},
		{
			"DAYOFYEAR",
			DatePartLiteralValue.DayOfYear
		},
		{
			"DAY",
			DatePartLiteralValue.Day
		},
		{
			"WEEK",
			DatePartLiteralValue.Week
		},
		{
			"WEEKDAY",
			DatePartLiteralValue.Weekday
		},
		{
			"HOUR",
			DatePartLiteralValue.Hour
		},
		{
			"MINUTE",
			DatePartLiteralValue.Minute
		},
		{
			"SECOND",
			DatePartLiteralValue.Second
		},
		{
			"MILLISECOND",
			DatePartLiteralValue.Millisecond
		},
		{
			"ISO_WEEK",
			DatePartLiteralValue.IsoWeek
		}
	};

	private readonly IExpressionReferenceResolver m_resolver;

	private readonly IExpressionReferenceAndTypeResolver m_typeResolver;

	private readonly ExpressionContexts m_contexts;

	private int m_treeNodeCount;

	public ExpressionAxlReader(ExpressionContexts contexts, IExpressionResolver referenceResolver)
	{
		if (contexts == ExpressionContexts.All || contexts == ExpressionContexts.DataTier || contexts == ExpressionContexts.NoCalculatedColumn)
		{
			throw new ArgumentOutOfRangeException("contexts");
		}
		m_contexts = contexts;
		m_resolver = referenceResolver as IExpressionReferenceResolver;
		m_typeResolver = referenceResolver as IExpressionReferenceAndTypeResolver;
	}

	public Expression Parse(XElement expression)
	{
		string accessExpression = (string)expression.Element(AxlNames.Original);
		XElement element = expression.Elements().Single((XElement e) => e.Name != AxlNames.Original);
		string name = GetName(expression);
		TreeNode node = ParseSubtree(element);
		TSqlTransformer tSqlTransformer = new TSqlTransformer();
		node = tSqlTransformer.VisitTreeNode(node);
		bool haveTypeInformation = m_typeResolver != null;
		return new Expression(expression, node, name, accessExpression, haveTypeInformation);
	}

	public static string GetName(XElement expression)
	{
		return (string)expression.Attribute(AxlNames.Name);
	}

	public static string GetOriginalExpression(XElement expression)
	{
		return (string)expression.Element(AxlNames.Original);
	}

	public static string SerializeAxlToScript(XElement expression)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("Access.AccessApplication.GenerateAxlFromJson");
		stringBuilder.Append('(');
		XElement xElement = expression.Element(AxlNames.FunctionCall);
		if (xElement == null)
		{
			ULS.SendTraceTag(5825686u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ExpressionAxlReader.SerializeAxlToScript: '{0}' element is missing from '{1}'", AxlNames.FunctionCall.LocalName, expression.ToString());
			throw new ExpressionException(string.Format(CultureInfo.InvariantCulture, "'{0}' element is missing from '{1}'", new object[2]
			{
				AxlNames.FunctionCall.LocalName,
				expression.ToString()
			}));
		}
		SerializeAxlElementToScript(stringBuilder, xElement);
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}

	public static XElement ReplaceFieldNames(XElement expressionAxl, FieldReferenceMap nameMap)
	{
		expressionAxl = new XElement(expressionAxl);
		foreach (XElement item in expressionAxl.DescendantsAndSelf(AxlNames.Identifier))
		{
			XAttribute xAttribute = item.Attribute(AxlNames.Name);
			string text = nameMap(xAttribute.Value);
			if (text != null)
			{
				xAttribute.Value = text;
			}
		}
		return expressionAxl;
	}

	private static void SerializeAxlElementToScript(StringBuilder script, XElement element)
	{
		if (element.Name == AxlNames.FunctionCall)
		{
			string str = (string)element.Attribute("Name");
			script.AppendFormat(CultureInfo.InvariantCulture, "{{'Type':'FunctionCall','Value':'{0}','Arguments':[", new object[1] { SecurityElement.Escape(str) });
			bool flag = true;
			foreach (XElement item in element.Elements())
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					script.Append(',');
				}
				SerializeAxlElementToScript(script, item);
			}
			script.Append("]}");
		}
		else if (element.Name != AxlNames.Original)
		{
			XName name = ((element.Name == AxlNames.Identifier) ? AxlNames.Name : AxlNames.Value);
			string str2 = (string)element.Attribute(name);
			script.AppendFormat(CultureInfo.InvariantCulture, "{{'Type':'{0}','Value':'{1}'}}", new object[2]
			{
				element.Name.LocalName,
				SecurityElement.Escape(str2)
			});
		}
	}

	private TreeNode ParseSubtree(XElement element)
	{
		if (element.Name == AxlNames.FunctionCall)
		{
			return ParseFunctionCall(element);
		}
		if (element.Name == AxlNames.Identifier)
		{
			return ParseIdentifier(element, isChildOfUpdate: false);
		}
		if (element.Name == AxlNames.NullLiteral)
		{
			return new NullLiteral();
		}
		XAttribute xAttribute = element.Attribute(AxlNames.Value);
		if (element.Name == AxlNames.DecimalLiteral)
		{
			return new DecimalLiteral((decimal)xAttribute);
		}
		if (element.Name == AxlNames.IntegerLiteral)
		{
			return new IntegerLiteral((int)xAttribute);
		}
		if (element.Name == AxlNames.StringLiteral)
		{
			return new StringLiteral(StringUtilities.NormalizeNewlines((string)xAttribute));
		}
		if (element.Name == AxlNames.DateLiteral)
		{
			return new DateLiteral((DateTime)xAttribute);
		}
		if (element.Name == AxlNames.TimeLiteral)
		{
			return new TimeLiteral((DateTime)xAttribute);
		}
		if (element.Name == AxlNames.DateTimeLiteral)
		{
			return new DateTimeLiteral((DateTime)xAttribute);
		}
		if (element.Name == AxlNames.BitLiteral)
		{
			return new BitLiteral((bool)xAttribute);
		}
		if (element.Name == AxlNames.TypeLiteral)
		{
			if (!TypeLiterals.TryGetValue((string)xAttribute, out var value))
			{
				ULS.SendTraceTag(864711u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "ExpressionAxlReader.ParseSubtree: Unknown type literal name '{0}'", xAttribute.Value);
				throw new ExpressionException("Unknown type literal: " + (string)xAttribute);
			}
			return new TypeLiteral(value);
		}
		if (element.Name == AxlNames.DatePartLiteral)
		{
			if (!DatePartLiterals.TryGetValue((string)xAttribute, out var value2))
			{
				ULS.SendTraceTag(864712u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "ExpressionAxlReader.ParseSubtree: Unknown date part literal name '{0}'", xAttribute.Value);
				throw new ExpressionException("Unknown date part literal: " + (string)xAttribute);
			}
			return new DatePartLiteral(value2);
		}
		throw new ExpressionException("Unknown element type which should have been prevented by XSD validation: " + element.Name);
	}

	private static int GetIndexAttribute(XElement element)
	{
		return (int)element.Attribute(AxlNames.Index);
	}

	private TreeNode ParseFunctionCall(XElement element)
	{
		m_treeNodeCount++;
		string value = element.Attribute(AxlNames.Name).Value;
		if (!FunctionInfos.TryGetValue(value, out var value2))
		{
			ULS.SendTraceTag(262864u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ExpressionAxlReader.ParseFunctionCall: Unknown function name '{0}'", value);
			throw new ExpressionException("Unknown function name: " + value);
		}
		if ((m_contexts & value2.ValidContexts) != m_contexts)
		{
			ULS.SendTraceTag(304610u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ExpressionAxlReader.ParseFunctionCall: Function '{0}' is not valid in contexts '{1}'.", value, m_contexts);
			throw new ExpressionException(string.Format(CultureInfo.InvariantCulture, "Function '{0}' is not valid in contexts '{1}'.", new object[2] { value, m_contexts }));
		}
		IEnumerable<XElement> enumerable = element.Elements().OrderBy(GetIndexAttribute);
		int num = enumerable.Count();
		IList<TreeNode> arguments = CreateArgumentList(value2, enumerable, num);
		Function function = value2.Function;
		if (function == Function.Add && num == 1)
		{
			function = Function.UnaryPlus;
		}
		else if (function == Function.Subtract && num == 1)
		{
			function = Function.UnaryMinus;
		}
		else if (function == Function.Multiply)
		{
			switch (num)
			{
			case 0:
				function = Function.NullaryStar;
				break;
			default:
				ULS.SendTraceTag(889090u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "ExpressionAxlReader.ParseFunctionCall: Star operator must have either 0 or 2 arguments.");
				throw new ExpressionException("Star operator must have either 0 or 2 arguments.");
			case 2:
				break;
			}
		}
		return new FunctionCall(function, arguments);
	}

	private IList<TreeNode> CreateArgumentList(FunctionInfo functionInfo, IEnumerable<XElement> childElements, int childElementCount)
	{
		if (childElementCount < functionInfo.MinArguments || childElementCount > functionInfo.MaxArguments)
		{
			ULS.SendTraceTag(262865u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ExpressionAxlReader.CreateArgumentArray: Function '{0}' has an incorrect number of arguments: {1}.  Expected between {2} and {3} arguments.", functionInfo.Function, childElementCount, functionInfo.MinArguments, functionInfo.MaxArguments);
			throw new ExpressionException(string.Format(CultureInfo.InvariantCulture, "Function '{0}' has an incorrect number of arguments: {1}.  Expected between {2} and {3} arguments.", functionInfo.Function, childElementCount, functionInfo.MinArguments, functionInfo.MaxArguments));
		}
		if (m_treeNodeCount + childElementCount > 1024)
		{
			ULS.SendTraceTag(402048u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ExpressionAxlReader.CreateArgumentArray: Maximum expression tree size exceeded.  A tree may not contain more than {0} nodes.", 1024);
			throw new ExpressionException(string.Format(CultureInfo.InvariantCulture, "Maximum expression tree size exceeded.  A tree may not contain more than {0} nodes.", new object[1] { 1024 }));
		}
		IList<TreeNode> list = new List<TreeNode>(childElementCount);
		if (functionInfo.Function == Function.Update)
		{
			HandleUpdateFunction(childElements, list);
		}
		else
		{
			int num = 0;
			foreach (XElement childElement in childElements)
			{
				if (GetIndexAttribute(childElement) != num)
				{
					ULS.SendTraceTag(542722u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ExpressionAxlReader.CreateArgumentArray: FunctionCall element has children with non-sequential Index attributes.");
					throw new ExpressionException("FunctionCall element has children with non-sequential Index attributes.");
				}
				num++;
				list.Add(ParseSubtree(childElement));
			}
		}
		return list;
	}

	private void HandleUpdateFunction(IEnumerable<XElement> childElements, IList<TreeNode> childTreeNodes)
	{
		XElement element;
		try
		{
			element = childElements.Single((XElement e) => e.Name == AxlNames.Identifier);
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(381210u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ExpressionAxlReader.CreateArgumentArray: Update function must contain exactly one child element which is an Identifier.");
			throw new ExpressionException("Update function must contain exactly one child element which is an Identifier.");
		}
		if (GetIndexAttribute(element) != 0)
		{
			ULS.SendTraceTag(542721u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "ExpressionAxlReader.CreateArgumentArray: Child of Update function must have Index = 0.");
			throw new ExpressionException("Child of Update function must have Index = 0.");
		}
		childTreeNodes.Add(ParseIdentifier(element, isChildOfUpdate: true));
	}

	private TreeNode ParseIdentifier(XElement element, bool isChildOfUpdate)
	{
		m_treeNodeCount++;
		string text = (string)element.Attribute(AxlNames.Name);
		string variableName;
		bool isParameter;
		SqlDbType sqlType;
		string widthString;
		if (m_typeResolver != null)
		{
			m_typeResolver.ResolveReference(text, isChildOfUpdate, out variableName, out var type, out isParameter);
			sqlType = type.Type;
			widthString = type.WidthString;
		}
		else
		{
			if (m_resolver != null)
			{
				m_resolver.ResolveReference(text, isChildOfUpdate, out variableName, out isParameter);
			}
			else
			{
				variableName = text;
				isParameter = false;
			}
			sqlType = SqlDbType.Variant;
			widthString = string.Empty;
		}
		Identifier identifier;
		if (isParameter)
		{
			if (isChildOfUpdate)
			{
				ULS.SendTraceTag(1127576u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "ExpressionAxlReader.ParseIdentifier: The Update() function cannot take a parameter as its argument.");
				throw new ExpressionException("The Update() function cannot take a parameter as its argument.");
			}
			identifier = new Parameter(variableName, sqlType);
		}
		else
		{
			identifier = new FieldReference(variableName, sqlType);
		}
		identifier.WidthString = widthString;
		return identifier;
	}
}
