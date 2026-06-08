using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace Microsoft.Office.Access.Services.Data;

internal static class SQLToLinqTranslator
{
	public enum TextFilterOptions
	{
		Equals,
		StartsWith,
		Contains,
		CantRemote
	}

	public interface IParsedQuery
	{
		string LinkName { get; }
	}

	private class ParsedQueryDefinition : IParsedQuery
	{
		private QuerySpecification m_querySpec;

		private string m_linkName;

		public QuerySpecification QuerySpec => m_querySpec;

		public string LinkName => m_linkName;

		public ParsedQueryDefinition(QuerySpecification querySpec, string linkName)
		{
			m_querySpec = querySpec;
			m_linkName = linkName;
		}
	}

	private class GenerateLinqExpressionContext
	{
		private IExternalDataLink m_externalLink;

		private string m_expectedTableName;

		private IDictionary<string, string> m_aliasMap;

		private IDictionary<string, object> m_parameterMap;

		private ParameterExpression m_itemParam;

		public ParameterExpression ItemParam => m_itemParam;

		public IDictionary<string, object> Parameters => m_parameterMap;

		public GenerateLinqExpressionContext(IExternalDataLink externalLink, string tableName, IDictionary<string, string> aliasMap, IDictionary<string, object> parameterMap)
		{
			m_externalLink = externalLink;
			m_expectedTableName = tableName;
			m_aliasMap = aliasMap;
			m_itemParam = Expression.Parameter(m_externalLink.ItemType);
			m_parameterMap = parameterMap;
		}

		public string GetPropertyNameFromColumn(string tableName, string columnName)
		{
			if (!m_expectedTableName.Equals(tableName, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1115871u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Unexpected, "Unexpected source name found in column reference. Expected: {0}. Actual: {1}", m_expectedTableName, tableName);
				throw new InvalidOperationException();
			}
			return m_externalLink.GetPropertyNameFromColumn(columnName);
		}

		public string GetPropertyNameFromAlias(string alias)
		{
			string columnName = m_aliasMap[alias];
			return m_externalLink.GetPropertyNameFromColumn(columnName);
		}
	}

	private static class ProjectedColumnGenerator
	{
		private delegate ProjectedColumnInfo GetColumnNameAlias(SelectElement element, string sourceName);

		private static Dictionary<Type, GetColumnNameAlias> mapTypeToColumnParser = new Dictionary<Type, GetColumnNameAlias>
		{
			{
				typeof(SelectStarExpression),
				GetStarColumnNameAlias
			},
			{
				typeof(SelectScalarExpression),
				GetScalarColumnNameAlias
			}
		};

		public static IEnumerable<ProjectedColumnInfo> GetProjectedColumnsFromSelect(IList<SelectElement> selectElements, string sourceName)
		{
			foreach (SelectElement selectElement in selectElements)
			{
				yield return mapTypeToColumnParser[((object)selectElement).GetType()](selectElement, sourceName);
			}
		}

		private static ProjectedColumnInfo GetStarColumnNameAlias(SelectElement element, string sourceName)
		{
			ProjectedColumnInfo projectedColumnInfo = new ProjectedColumnInfo();
			projectedColumnInfo.Alias = "*";
			projectedColumnInfo.Name = "*";
			return projectedColumnInfo;
		}

		private static ProjectedColumnInfo GetScalarColumnNameAlias(SelectElement element, string sourceName)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			SelectScalarExpression val = (SelectScalarExpression)element;
			ColumnReferenceExpression val2 = (ColumnReferenceExpression)val.Expression;
			if (val2.MultiPartIdentifier.Count != 2 && val2.MultiPartIdentifier[0].Value.Equals(sourceName, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException();
			}
			ProjectedColumnInfo projectedColumnInfo = new ProjectedColumnInfo();
			projectedColumnInfo.Name = val2.MultiPartIdentifier[1].Value;
			projectedColumnInfo.Alias = ((val.ColumnName != null) ? val.ColumnName.Value : val2.MultiPartIdentifier[1].Value);
			return projectedColumnInfo;
		}
	}

	private static class LinqExpressionGenerators
	{
		public delegate Expression GenerateLinqExpression(object expr, GenerateLinqExpressionContext context);

		private static Dictionary<BooleanBinaryExpressionType, ExpressionType> sqlBooleanExpressionTypeToLinqExpressionTypeMap = new Dictionary<BooleanBinaryExpressionType, ExpressionType>
		{
			{
				(BooleanBinaryExpressionType)0,
				ExpressionType.AndAlso
			},
			{
				(BooleanBinaryExpressionType)1,
				ExpressionType.OrElse
			}
		};

		private static Dictionary<BooleanComparisonType, ExpressionType> sqlBooleanComparisonTypeToLinqExpressionTypeMap = new Dictionary<BooleanComparisonType, ExpressionType>
		{
			{
				(BooleanComparisonType)0,
				ExpressionType.Equal
			},
			{
				(BooleanComparisonType)1,
				ExpressionType.GreaterThan
			},
			{
				(BooleanComparisonType)3,
				ExpressionType.GreaterThanOrEqual
			},
			{
				(BooleanComparisonType)2,
				ExpressionType.LessThan
			},
			{
				(BooleanComparisonType)4,
				ExpressionType.LessThanOrEqual
			},
			{
				(BooleanComparisonType)5,
				ExpressionType.NotEqual
			},
			{
				(BooleanComparisonType)6,
				ExpressionType.NotEqual
			}
		};

		private static Dictionary<BinaryExpressionType, ExpressionType> sqlBinaryExpressionTypeToLinqExpressionTypeMap = new Dictionary<BinaryExpressionType, ExpressionType>
		{
			{
				(BinaryExpressionType)0,
				ExpressionType.Add
			},
			{
				(BinaryExpressionType)5,
				ExpressionType.And
			},
			{
				(BinaryExpressionType)6,
				ExpressionType.Or
			},
			{
				(BinaryExpressionType)3,
				ExpressionType.Divide
			},
			{
				(BinaryExpressionType)4,
				ExpressionType.Modulo
			},
			{
				(BinaryExpressionType)2,
				ExpressionType.Multiply
			},
			{
				(BinaryExpressionType)1,
				ExpressionType.Subtract
			}
		};

		private static Dictionary<Type, GenerateLinqExpression> typeToExpressionMakerMap = new Dictionary<Type, GenerateLinqExpression>
		{
			{
				typeof(BooleanBinaryExpression),
				GenerateLinqBooleanBinaryExpression
			},
			{
				typeof(BooleanComparisonExpression),
				GenerateLinqBooleanComparisonExpression
			},
			{
				typeof(BooleanParenthesisExpression),
				GenerateLinqBoolenParenthesisExpression
			},
			{
				typeof(IntegerLiteral),
				GenerateLinqIntegerConstantExpression
			},
			{
				typeof(StringLiteral),
				GenerateLinqStringConstantExpression
			},
			{
				typeof(NumericLiteral),
				GenerateLinqNumericConstantExpression
			},
			{
				typeof(RealLiteral),
				GenerateLinqRealConstantExpression
			},
			{
				typeof(NullLiteral),
				GenerateDBNullConstantExpression
			},
			{
				typeof(ColumnReferenceExpression),
				GenerateLinqColumnReferenceExpresion
			},
			{
				typeof(ParenthesisExpression),
				GenerateLinqParenthesisExpression
			},
			{
				typeof(BinaryExpression),
				GenerateLinqBinaryExpression
			},
			{
				typeof(BooleanIsNullExpression),
				GenerateLinqIsNullExpression
			},
			{
				typeof(BooleanNotExpression),
				GenerateLinqNotExpression
			},
			{
				typeof(VariableReference),
				GenerateParameterExpression
			},
			{
				typeof(UnaryExpression),
				GenerateLinqUnaryExpression
			},
			{
				typeof(LikePredicate),
				GenerateLinqLikeExpression
			}
		};

		public static GenerateLinqExpression GetLinqExpressionGeneratorByType(Type t)
		{
			return typeToExpressionMakerMap[t];
		}

		private static Expression GenerateLinqBooleanBinaryExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			BooleanBinaryExpression val = (BooleanBinaryExpression)o;
			return Expression.MakeBinary(sqlBooleanExpressionTypeToLinqExpressionTypeMap[val.BinaryExpressionType], GetLinqExpressionGeneratorByType(((object)val.FirstExpression).GetType())(val.FirstExpression, context), GetLinqExpressionGeneratorByType(((object)val.SecondExpression).GetType())(val.SecondExpression, context));
		}

		private static Expression GenerateLinqBoolenParenthesisExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			BooleanParenthesisExpression val = (BooleanParenthesisExpression)o;
			return GetLinqExpressionGeneratorByType(((object)val.Expression).GetType())(val.Expression, context);
		}

		private static Expression GenerateLinqBinaryExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			BinaryExpression val = (BinaryExpression)o;
			Expression left = GetLinqExpressionGeneratorByType(((object)val.FirstExpression).GetType())(val.FirstExpression, context);
			Expression right = GetLinqExpressionGeneratorByType(((object)val.SecondExpression).GetType())(val.SecondExpression, context);
			TypeComparisonHelper.CoerceBinaryExpressionTypes(ref left, ref right);
			return Expression.MakeBinary(sqlBinaryExpressionTypeToLinqExpressionTypeMap[val.BinaryExpressionType], left, right);
		}

		private static Expression GenerateLinqParenthesisExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			ParenthesisExpression val = (ParenthesisExpression)o;
			return GetLinqExpressionGeneratorByType(((object)val.Expression).GetType())(val.Expression, context);
		}

		private static Expression GenerateLinqBooleanComparisonExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Invalid comparison between Unknown and I4
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Invalid comparison between Unknown and I4
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			BooleanComparisonExpression val = (BooleanComparisonExpression)o;
			Expression left = GetLinqExpressionGeneratorByType(((object)val.FirstExpression).GetType())(val.FirstExpression, context);
			Expression right = GetLinqExpressionGeneratorByType(((object)val.SecondExpression).GetType())(val.SecondExpression, context);
			TypeComparisonHelper.CoerceBinaryExpressionTypes(ref left, ref right);
			if ((int)val.ComparisonType == 8)
			{
				BinaryExpression operand = Expression.MakeBinary(ExpressionType.GreaterThan, left, right);
				return Expression.MakeUnary(ExpressionType.Not, operand, typeof(bool));
			}
			if ((int)val.ComparisonType == 7)
			{
				BinaryExpression operand2 = Expression.MakeBinary(ExpressionType.LessThan, left, right);
				return Expression.MakeUnary(ExpressionType.Not, operand2, typeof(bool));
			}
			return Expression.MakeBinary(sqlBooleanComparisonTypeToLinqExpressionTypeMap[val.ComparisonType], left, right);
		}

		private static Expression GenerateLinqIntegerConstantExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			IntegerLiteral val = (IntegerLiteral)o;
			return Expression.Constant(int.Parse(((Literal)val).Value, CultureInfo.InvariantCulture), typeof(int?));
		}

		private static Expression GenerateLinqStringConstantExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			StringLiteral val = (StringLiteral)o;
			return Expression.Constant(((Literal)val).Value);
		}

		private static Expression GenerateLinqNumericConstantExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			NumericLiteral val = (NumericLiteral)o;
			return Expression.Constant(double.Parse(((Literal)val).Value, CultureInfo.InvariantCulture), typeof(double?));
		}

		private static Expression GenerateLinqRealConstantExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			RealLiteral val = (RealLiteral)o;
			return Expression.Constant(double.Parse(((Literal)val).Value, CultureInfo.InvariantCulture), typeof(double?));
		}

		private static Expression GenerateDBNullConstantExpression(object o, GenerateLinqExpressionContext context)
		{
			return Expression.Constant(DBNull.Value);
		}

		private static Expression GenerateLinqColumnReferenceExpresion(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			ColumnReferenceExpression val = (ColumnReferenceExpression)o;
			if (val.MultiPartIdentifier == null || val.MultiPartIdentifier.Identifiers == null)
			{
				throw new InvalidOperationException();
			}
			string propertyName;
			if (val.MultiPartIdentifier.Count == 1)
			{
				propertyName = context.GetPropertyNameFromAlias(val.MultiPartIdentifier[0].Value);
			}
			else
			{
				if (val.MultiPartIdentifier.Count != 2)
				{
					throw new InvalidOperationException();
				}
				propertyName = context.GetPropertyNameFromColumn(val.MultiPartIdentifier[0].Value, val.MultiPartIdentifier[1].Value);
			}
			return Expression.Property(context.ItemParam, propertyName);
		}

		private static Expression GenerateLinqIsNullExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			BooleanIsNullExpression val = (BooleanIsNullExpression)o;
			return Expression.MakeBinary(val.IsNot ? ExpressionType.NotEqual : ExpressionType.Equal, GetLinqExpressionGeneratorByType(((object)val.Expression).GetType())(val.Expression, context), Expression.Constant(null));
		}

		private static Expression GenerateLinqLikeExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			LikePredicate val = (LikePredicate)o;
			Expression matchExpression = GetLinqExpressionGeneratorByType(((object)val.FirstExpression).GetType())(val.FirstExpression, context);
			Expression likePattern = GetLinqExpressionGeneratorByType(((object)val.SecondExpression).GetType())(val.SecondExpression, context);
			return LinqLikeExpression(matchExpression, likePattern);
		}

		private static Expression LinqLikeExpressionWithRegex(Expression matchExpression, string likeTerm)
		{
			if (TryConvertToRegex(likeTerm, out var pattern))
			{
				Expression left = Expression.MakeBinary(ExpressionType.NotEqual, matchExpression, Expression.Constant(null));
				Expression right = Expression.Call(typeof(Regex).GetMethod("IsMatch", new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(RegexOptions)
				}), matchExpression, Expression.Constant(pattern), Expression.Constant(RegexOptions.IgnoreCase, typeof(RegexOptions)));
				return Expression.MakeBinary(ExpressionType.AndAlso, left, right);
			}
			return Expression.Constant(false);
		}

		private static Expression LinqLikeExpression(Expression matchExpression, Expression likePattern)
		{
			if (likePattern.Type != typeof(string) || likePattern.NodeType != ExpressionType.Constant)
			{
				ULS.ShipAssertTag(2394273u, ULSCat.msoulscat_ACCSRV_ExternalData, false, "LIKE expression should be string constant.");
				throw new InvalidOperationException();
			}
			string text = (string)(likePattern as ConstantExpression).Value;
			string valueWithoutEscape;
			switch (GetLinqSearchTermConvertOption(text, out valueWithoutEscape))
			{
			case TextFilterOptions.Contains:
				if (string.IsNullOrEmpty(valueWithoutEscape))
				{
					return Expression.Constant(true);
				}
				return Expression.Call(matchExpression, typeof(string).GetMethod("Contains", new Type[1] { typeof(string) }), Expression.Constant(valueWithoutEscape));
			case TextFilterOptions.StartsWith:
				return Expression.Call(matchExpression, typeof(string).GetMethod("StartsWith", new Type[1] { typeof(string) }), Expression.Constant(valueWithoutEscape));
			case TextFilterOptions.Equals:
				return Expression.MakeBinary(ExpressionType.Equal, matchExpression, Expression.Constant(valueWithoutEscape));
			default:
				return LinqLikeExpressionWithRegex(matchExpression, text);
			}
		}

		private static Expression GenerateLinqNotExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			BooleanNotExpression val = (BooleanNotExpression)o;
			return Expression.MakeUnary(ExpressionType.Not, GetLinqExpressionGeneratorByType(((object)val.Expression).GetType())(val.Expression, context), typeof(bool));
		}

		private static Expression GenerateParameterExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			VariableReference val = (VariableReference)o;
			object value = context.Parameters[val.Name];
			Type type = NullableTypeFromValue(value);
			return Expression.Constant(value, type);
		}

		private static Type NullableTypeFromValue(object value)
		{
			Type type;
			if (value == null)
			{
				type = typeof(object);
			}
			else
			{
				type = value.GetType();
				if (type == typeof(int))
				{
					type = typeof(int?);
				}
				else if (type == typeof(double))
				{
					type = typeof(double?);
				}
				else if (type == typeof(DateTime))
				{
					type = typeof(DateTime?);
				}
				else if (type == typeof(bool))
				{
					type = typeof(bool?);
				}
				else if (!(type == typeof(string)))
				{
					ULS.SendTraceTag(2204354u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Unexpected, "SqltoLinqTranslator.NullableTypeFromValue: Unsupported value type: {0}", type);
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unsupported value type: {0}", new object[1] { type }));
				}
			}
			return type;
		}

		private static Expression GenerateLinqUnaryExpression(object o, GenerateLinqExpressionContext context)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			UnaryExpression val = (UnaryExpression)o;
			UnaryExpressionType unaryExpressionType = val.UnaryExpressionType;
			if ((int)unaryExpressionType == 1)
			{
				ExpressionType unaryType = ExpressionType.Negate;
				return Expression.MakeUnary(unaryType, GetLinqExpressionGeneratorByType(((object)val.Expression).GetType())(val.Expression, context), null);
			}
			throw new ArgumentException("Unsupported unary expression type: " + ((object)val.UnaryExpressionType).ToString());
		}
	}

	private static class TypeComparisonHelper
	{
		private delegate void ConvertBinaryExpressionTypes(ref Expression left, ref Expression right);

		private static Dictionary<Tuple<Type, Type>, ConvertBinaryExpressionTypes> typePairsToConversionMethodMap = new Dictionary<Tuple<Type, Type>, ConvertBinaryExpressionTypes>
		{
			{
				Tuple.Create(typeof(int?), typeof(double?)),
				ConvertLeftNullableIntToNullableDouble
			},
			{
				Tuple.Create(typeof(double?), typeof(int?)),
				ConvertRightNullableIntToNullableDouble
			},
			{
				Tuple.Create(typeof(string), typeof(DateTime?)),
				ConvertLeftStringToNullableDateTime
			},
			{
				Tuple.Create(typeof(DateTime?), typeof(string)),
				ConvertRightStringToNullableDateTime
			},
			{
				Tuple.Create(typeof(bool?), typeof(int?)),
				ConvertRightNullableAnyToNullableBoolean
			},
			{
				Tuple.Create(typeof(int?), typeof(bool?)),
				ConvertLeftNullableAnyToNullableBoolean
			},
			{
				Tuple.Create(typeof(bool?), typeof(double?)),
				ConvertRightNullableAnyToNullableBoolean
			},
			{
				Tuple.Create(typeof(double?), typeof(bool?)),
				ConvertLeftNullableAnyToNullableBoolean
			}
		};

		public static void CoerceBinaryExpressionTypes(ref Expression left, ref Expression right)
		{
			Tuple<Type, Type> key = Tuple.Create(left.Type, right.Type);
			if (typePairsToConversionMethodMap.ContainsKey(key))
			{
				typePairsToConversionMethodMap[key](ref left, ref right);
			}
		}

		private static void ConvertLeftNullableIntToNullableDouble(ref Expression left, ref Expression right)
		{
			if (left.Type != typeof(int?))
			{
				throw new InvalidOperationException();
			}
			left = Expression.Convert(left, typeof(double?));
		}

		private static void ConvertRightNullableIntToNullableDouble(ref Expression left, ref Expression right)
		{
			if (right.Type != typeof(int?))
			{
				throw new InvalidOperationException();
			}
			right = Expression.Convert(right, typeof(double?));
		}

		private static void ConvertLeftStringToNullableDateTime(ref Expression left, ref Expression right)
		{
			if (left.Type != typeof(string))
			{
				throw new InvalidOperationException();
			}
			left = Expression.Convert(Expression.Call(typeof(DateTime), "Parse", null, left), typeof(DateTime?));
		}

		private static void ConvertRightStringToNullableDateTime(ref Expression left, ref Expression right)
		{
			if (right.Type != typeof(string))
			{
				throw new InvalidOperationException();
			}
			right = Expression.Convert(Expression.Call(typeof(DateTime), "Parse", null, right), typeof(DateTime?));
		}

		private static void ConvertLeftNullableAnyToNullableBoolean(ref Expression left, ref Expression right)
		{
			left = Expression.Convert(Expression.Call(typeof(Convert).GetMethod("ToBoolean", new Type[1] { left.Type }), Expression.Convert(left, typeof(object))), typeof(bool?));
		}

		private static void ConvertRightNullableAnyToNullableBoolean(ref Expression left, ref Expression right)
		{
			right = Expression.Convert(Expression.Call(typeof(Convert).GetMethod("ToBoolean", new Type[1] { right.Type }), Expression.Convert(right, typeof(object))), typeof(bool?));
		}
	}

	public static IParsedQuery Parse(string query)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		if (string.IsNullOrEmpty(query))
		{
			throw new InvalidOperationException();
		}
		TSql130Parser val = new TSql130Parser(false);
		IList<ParseError> list = default(IList<ParseError>);
		TSqlFragment val2 = ((TSqlParser)val).Parse((TextReader)new StringReader(query), ref list);
		TSqlScript val3 = (TSqlScript)(object)((val2 is TSqlScript) ? val2 : null);
		if ((list != null && list.Count > 0) || val3 == null)
		{
			throw new InvalidOperationException();
		}
		QuerySpecification querySpecificationFromSqlScript = GetQuerySpecificationFromSqlScript(val3);
		ValidateQuerySpec(querySpecificationFromSqlScript);
		NamedTableReference val4 = (NamedTableReference)querySpecificationFromSqlScript.FromClause.TableReferences[0];
		string value = val4.SchemaObject.BaseIdentifier.Value;
		return new ParsedQueryDefinition(querySpecificationFromSqlScript, value);
	}

	public static QueryInfo Translate(IParsedQuery parsedQuery, IExternalDataLink link, Array parameters)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (!(parsedQuery is ParsedQueryDefinition { QuerySpec: var querySpec } parsedQueryDefinition))
		{
			throw new InvalidOperationException();
		}
		QueryInfo queryInfo = new QueryInfo();
		queryInfo.ExternalLink = link;
		NamedTableReference val = (NamedTableReference)querySpec.FromClause.TableReferences[0];
		string text = ((((TableReferenceWithAlias)val).Alias != null) ? ((TableReferenceWithAlias)val).Alias.Value : parsedQueryDefinition.LinkName);
		queryInfo.ProjectedColumns = ProjectedColumnGenerator.GetProjectedColumnsFromSelect(querySpec.SelectElements, text).ToArray();
		IDictionary<string, string> aliasMap = queryInfo.ProjectedColumns.ToDictionary((ProjectedColumnInfo column) => column.Alias, (ProjectedColumnInfo column) => column.Name);
		int capacity = parameters?.Length ?? 0;
		IDictionary<string, object> dictionary = new Dictionary<string, object>(capacity);
		if (parameters != null)
		{
			int num = 0;
			foreach (object parameter in parameters)
			{
				dictionary.Add(string.Format(CultureInfo.InvariantCulture, "@p{0}", new object[1] { num }), parameter);
				num++;
			}
		}
		GenerateLinqExpressionContext context = new GenerateLinqExpressionContext(queryInfo.ExternalLink, text, aliasMap, dictionary);
		if (querySpec.WhereClause != null)
		{
			queryInfo.Where = GetExpressionFromWhereClause(querySpec.WhereClause, context);
		}
		if (((QueryExpression)querySpec).OrderByClause != null)
		{
			queryInfo.OrderBys = GetOrderBysFromClause(((QueryExpression)querySpec).OrderByClause, context);
		}
		return queryInfo;
	}

	public static bool TryConvertToRegex(string value, out string pattern)
	{
		ULS.SendTraceTag(2394270u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "SqlToLinqTranslator: Trying to convert LIKE term '{0}' to Regex pattern.", value);
		int num = 0;
		pattern = string.Empty;
		int num2 = 0;
		for (int i = 0; i < value.Length; i++)
		{
			if (value[i].Equals('['))
			{
				if (i + 2 >= value.Length || value[i + 1].Equals(']'))
				{
					pattern = null;
					return false;
				}
				if (value[i + 2].Equals(']') && value[i + 1].Equals('^'))
				{
					pattern += ".";
					i += 2;
					continue;
				}
				num2 = value.IndexOf(']', i + 2);
				if (num2 < 0)
				{
					pattern = null;
					return false;
				}
				pattern += value.Substring(i, num2 - i + 1).Replace("\\", "\\\\");
				i = num2;
			}
			else if (value[i].Equals('%'))
			{
				num++;
				if (num > ExternalDataCapabilities.MaxPercentageInLikeCondition)
				{
					ULS.SendTraceTag(2425289u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "SqlToLinqTranslator: The LIKE term '{0}' contains too many '%' wildcards.", value);
					throw new AccessWebServiceException(AccessServerMessageId.ExternalData_TooManyWildcards);
				}
				pattern += ".*";
			}
			else if (value[i].Equals('_'))
			{
				pattern += ".";
			}
			else
			{
				pattern += Regex.Escape(value[i].ToString());
			}
		}
		pattern = "^" + pattern + "$";
		ULS.SendTraceTag(2394271u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "SqlToLinqTranslator: The equivalent Regex pattern for LIKE term '{0}' is: '{1}'.", value, pattern);
		return true;
	}

	public static TextFilterOptions GetLinqSearchTermConvertOption(string value, out string valueWithoutEscape)
	{
		ULS.SendTraceTag(2394272u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "SqlToLinqTranslator: Trying to convert LIKE term '{0}' to LINQ search term.", value);
		TextFilterOptions textFilterOptions = TextFilterOptions.CantRemote;
		bool flag = value.EndsWith("%", StringComparison.OrdinalIgnoreCase);
		bool flag2 = value.StartsWith("%", StringComparison.OrdinalIgnoreCase);
		if (flag)
		{
			if (flag2)
			{
				value = value.Trim('%');
				textFilterOptions = TextFilterOptions.Contains;
			}
			else
			{
				value = value.TrimEnd('%');
				textFilterOptions = TextFilterOptions.StartsWith;
			}
		}
		else if (!flag2)
		{
			textFilterOptions = TextFilterOptions.Equals;
		}
		valueWithoutEscape = string.Empty;
		for (int i = 0; i < value.Length; i++)
		{
			if (value[i].Equals('['))
			{
				if (i + 2 >= value.Length || !value[i + 2].Equals(']') || value[i + 1].Equals('^'))
				{
					textFilterOptions = TextFilterOptions.CantRemote;
					break;
				}
				valueWithoutEscape += value[i + 1];
				i += 2;
			}
			else
			{
				if (value[i].Equals('_') || value[i].Equals('%'))
				{
					textFilterOptions = TextFilterOptions.CantRemote;
					break;
				}
				valueWithoutEscape += value[i];
			}
		}
		if (textFilterOptions == TextFilterOptions.CantRemote)
		{
			valueWithoutEscape = null;
		}
		return textFilterOptions;
	}

	private static void ValidateQuerySpec(QuerySpecification querySpec)
	{
		if (querySpec.FromClause == null)
		{
			throw new InvalidCastException();
		}
		if (querySpec.FromClause.TableReferences == null || querySpec.FromClause.TableReferences.Count != 1 || !(querySpec.FromClause.TableReferences[0] is NamedTableReference))
		{
			throw new InvalidOperationException();
		}
		if (querySpec.SelectElements == null)
		{
			throw new InvalidOperationException();
		}
	}

	private static QuerySpecification GetQuerySpecificationFromSqlScript(TSqlScript script)
	{
		QuerySpecification val = null;
		if (script.Batches.Count == 1)
		{
			TSqlBatch val2 = script.Batches[0];
			if (val2.Statements.Count == 1)
			{
				TSqlStatement val3 = val2.Statements[0];
				SelectStatement val4 = (SelectStatement)(object)((val3 is SelectStatement) ? val3 : null);
				if (val4 != null && val4.QueryExpression != null)
				{
					QueryExpression queryExpression = val4.QueryExpression;
					val = (QuerySpecification)(object)((queryExpression is QuerySpecification) ? queryExpression : null);
				}
			}
		}
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		return val;
	}

	private static Expression GetExpressionFromWhereClause(WhereClause whereClause, GenerateLinqExpressionContext context)
	{
		Expression body = LinqExpressionGenerators.GetLinqExpressionGeneratorByType(((object)whereClause.SearchCondition).GetType())(whereClause.SearchCondition, context);
		return Expression.Lambda(body, context.ItemParam);
	}

	private static IEnumerable<OrderByExpressionInfo> GetOrderBysFromClause(OrderByClause orderByClause, GenerateLinqExpressionContext context)
	{
		foreach (ExpressionWithSortOrder expr in orderByClause.OrderByElements)
		{
			Expression orderBy = LinqExpressionGenerators.GetLinqExpressionGeneratorByType(((object)expr.Expression).GetType())(expr.Expression, context);
			Expression orderByLambda = Expression.Lambda(orderBy, context.ItemParam);
			yield return new OrderByExpressionInfo
			{
				Expression = orderByLambda,
				Type = orderBy.Type,
				Descending = ((int)expr.SortOrder == 2)
			};
		}
	}
}
