using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal static class QueryConverter
{
	private class QueryConverterContext : IQueryConverterContext
	{
		public bool UseRemoteJoinHint => false;

		public Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject GetNestedSource(string source)
		{
			return null;
		}

		public IEnumerable<string> QualifySource(string schema, string source)
		{
			yield return schema;
			yield return source;
		}

		public bool ForceAlias(string source)
		{
			return false;
		}

		public SqlString WrapProjectionExpression(SqlString expression)
		{
			return expression;
		}

		public int GetExternalReferenceCount(string source)
		{
			return 0;
		}
	}

	internal static SqlString CreateQueryTSQL(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, bool isNewQuery)
	{
		if (queryObject == null)
		{
			ULS.SendTraceTag(140040u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryConverter.CreateQueryTSQL: queryObject is null.");
			throw new ArgumentNullException("queryObject");
		}
		IQueryConverterContext context = new QueryConverterContext();
		if (queryObject.Parameters.Count == 0)
		{
			return CreateView(queryObject, context, isNewQuery);
		}
		return CreateTVF(queryObject, context, isNewQuery);
	}

	internal static SqlString CreateView(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, IQueryConverterContext context, bool fNewQuery)
	{
		return SqlString.Format("{0}{1} VIEW {2}\r\nAS{3}\r\n", GetCaption(queryObject), GetCreateOrUpdate(fNewQuery), GetQueryName(queryObject), GetSelectStatement(queryObject, context));
	}

	internal static SqlString CreateTVF(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, IQueryConverterContext context, bool fNew)
	{
		return SqlString.Format("{0}{1} FUNCTION {2}\r\n(\r\n{3}\r\n)\r\nRETURNS TABLE\r\nAS\r\nRETURN\r\n({4}\r\n)\r\n", GetCaption(queryObject), GetCreateOrUpdate(fNew), GetQueryName(queryObject), GetParameters(queryObject), QueryUtilities.AddIndent(GetSelectStatement(queryObject, context)));
	}

	internal static SqlString GetSelectStatement(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, IQueryConverterContext context)
	{
		if (queryObject == null)
		{
			ULS.SendTraceTag(140042u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryConverter.GetSelectStatement: queryObject is null.");
			throw new ArgumentNullException("queryObject");
		}
		int capacity = 2048;
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(capacity);
		if (OutputsConverter.ContainsOutputs(queryObject))
		{
			sqlStringBuilder.AppendLine();
			sqlStringBuilder.AppendLine(SqlString.Constant("SELECT ") + GetDistinctStatement(queryObject) + GetTopStatement(queryObject));
			sqlStringBuilder.Append(OutputsConverter.Convert(queryObject, context));
		}
		if (SourcesConverter.ContainsSources(queryObject))
		{
			sqlStringBuilder.AppendLine();
			sqlStringBuilder.AppendLine(SqlString.Constant("FROM "));
			sqlStringBuilder.Append(SourcesConverter.Convert(queryObject, context));
		}
		if (RestrictionConverter.ContainsRestriction(queryObject))
		{
			sqlStringBuilder.AppendLine();
			sqlStringBuilder.AppendLine(SqlString.Constant("WHERE "));
			sqlStringBuilder.Append(RestrictionConverter.Convert(queryObject));
		}
		if (GroupsConverter.ContainsGroups(queryObject))
		{
			sqlStringBuilder.AppendLine();
			sqlStringBuilder.AppendLine(SqlString.Constant("GROUP BY "));
			sqlStringBuilder.Append(GroupsConverter.Convert(queryObject));
		}
		if (GroupRestrictionConverter.ContainsGroupRestriction(queryObject))
		{
			sqlStringBuilder.AppendLine();
			sqlStringBuilder.AppendLine(SqlString.Constant("HAVING "));
			sqlStringBuilder.Append(GroupRestrictionConverter.Convert(queryObject));
		}
		if (!SqlString.IsNullOrEmpty(GetTopStatement(queryObject)) && OrderingConverter.ContainsOrders(queryObject))
		{
			sqlStringBuilder.AppendLine();
			sqlStringBuilder.AppendLine(SqlString.Constant("ORDER BY "));
			sqlStringBuilder.Append(OrderingConverter.ConvertToSql(queryObject));
		}
		return sqlStringBuilder.ToString();
	}

	internal static string GetOrderBy(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		string result = string.Empty;
		if (OrderingConverter.ContainsOrders(queryObject))
		{
			result = OrderingConverter.ConvertToXml(queryObject);
		}
		return result;
	}

	private static SqlString GetCreateOrUpdate(bool fNew)
	{
		return SqlString.Constant(fNew ? "CREATE" : "ALTER");
	}

	private static SqlString GetQueryName(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return SqlString.QualifiedIdentifier(queryObject.Namespace, queryObject.Name);
	}

	private static SqlString GetCaption(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		SqlString result = SqlString.Empty;
		if (!string.IsNullOrEmpty(queryObject.Caption))
		{
			result = SqlString.Comment(queryObject.Caption, isHeader: true);
		}
		return result;
	}

	private static SqlString GetDistinctStatement(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		SqlString result = SqlString.Empty;
		if (queryObject.IsDistinct)
		{
			result = SqlString.Constant("DISTINCT ");
		}
		return result;
	}

	private static SqlString GetTopStatement(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		SqlString result = SqlString.Empty;
		if (queryObject.TopRows.HasValue)
		{
			result = SqlString.Format("TOP {0} ", SqlString.ValueAsConstant(queryObject.TopRows.Value));
		}
		else if (queryObject.TopPercent.HasValue)
		{
			result = SqlString.Format("TOP {0} PERCENT ", SqlString.ValueAsConstant(queryObject.TopPercent.Value));
		}
		return result;
	}

	private static SqlString GetParameters(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return ParametersConverter.Convert(queryObject);
	}
}
