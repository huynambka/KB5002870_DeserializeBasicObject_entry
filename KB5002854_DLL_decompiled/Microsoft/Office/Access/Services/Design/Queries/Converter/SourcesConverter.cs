using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal static class SourcesConverter
{
	internal static SqlString Convert(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, IQueryConverterContext context)
	{
		return GetJoinTrees(queryObject, context).SeparateBy("\r\nCROSS JOIN\r\n");
	}

	private static IEnumerable<SqlString> GetJoinTrees(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, IQueryConverterContext context)
	{
		foreach (QueryObjectJoinTreeNode joinRoot in queryObject.Joins)
		{
			yield return DisplayJoinTreeNode(joinRoot, context);
		}
	}

	private static SqlString DisplayJoinTreeNode(QueryObjectJoinTreeNode joinTreeNode, IQueryConverterContext context)
	{
		SqlString empty = SqlString.Empty;
		if (joinTreeNode is QueryObjectJoin queryObjectJoin)
		{
			return DisplayJoin(queryObjectJoin, context);
		}
		if (joinTreeNode is QueryObjectSource source)
		{
			return DisplaySource(source, context);
		}
		return empty;
	}

	private static int GetExternalReferenceCountOfNode(QueryObjectJoinTreeNode joinNode, IQueryConverterContext context)
	{
		if (joinNode is QueryObjectSource)
		{
			return context.GetExternalReferenceCount(((QueryObjectSource)joinNode).Name);
		}
		if (joinNode is QueryObjectJoin)
		{
			QueryObjectJoin queryObjectJoin = (QueryObjectJoin)joinNode;
			return GetExternalReferenceCountOfNode(queryObjectJoin.LeftChild, context) + GetExternalReferenceCountOfNode(queryObjectJoin.RightChild, context);
		}
		throw new InvalidOperationException();
	}

	private static QueryObjectJoin AdjustQueryObjectJoinForRemoteOrderingRequirements(QueryObjectJoin join, IQueryConverterContext context)
	{
		if (IsJoinKeyBatchCompatable(join))
		{
			int externalReferenceCountOfNode = GetExternalReferenceCountOfNode(join.LeftChild, context);
			int externalReferenceCountOfNode2 = GetExternalReferenceCountOfNode(join.RightChild, context);
			if (externalReferenceCountOfNode > externalReferenceCountOfNode2)
			{
				QueryObjectJoin.JoinKeyPair joinKeyPair = join.KeyPairs.Single();
				QueryObjectJoin.JoinKeyPair joinKeyPair2 = new QueryObjectJoin.JoinKeyPair(joinKeyPair.RightSource, joinKeyPair.LeftSource, joinKeyPair.RightProperty, joinKeyPair.LeftProperty);
				join = new QueryObjectJoin(null, join.RightChild, join.LeftChild, join.Type, joinKeyPair2);
			}
		}
		return join;
	}

	private static bool ShouldUseRemoteJoinHint(QueryObjectJoin join, IQueryConverterContext context)
	{
		if (IsJoinKeyBatchCompatable(join))
		{
			QueryObjectSource rightSource = join.KeyPairs.Single().RightSource;
			if (context.GetExternalReferenceCount(rightSource.Name) > 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsJoinKeyBatchCompatable(QueryObjectJoin join)
	{
		if (join.Type == QueryObjectJoin.QueryObjectJoinType.Inner && join.KeyPairs.Count == 1)
		{
			return true;
		}
		return false;
	}

	private static SqlString DisplayJoin(QueryObjectJoin join, IQueryConverterContext context)
	{
		bool useRemoteHint = false;
		if (context.UseRemoteJoinHint)
		{
			join = AdjustQueryObjectJoinForRemoteOrderingRequirements(join, context);
			useRemoteHint = ShouldUseRemoteJoinHint(join, context);
		}
		return SqlString.Format("{0}\r\n{1}\r\n{2}\r\nON\r\n{3}", DisplayJoinTreeNode(join.LeftChild, context), DisplayJoinType(join.Type, useRemoteHint), DisplayJoinTreeNode(join.RightChild, context), DisplayJoinExpression(join.KeyPairs));
	}

	private static SqlString DisplaySource(QueryObjectSource source, IQueryConverterContext context)
	{
		Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject nestedSource = context.GetNestedSource(source.Name);
		SqlString result;
		if (nestedSource != null)
		{
			result = DisplaySubquery(nestedSource, source.DisplayName, context);
		}
		else
		{
			result = SqlString.Tab + SqlString.QualifiedIdentifier(context.QualifySource(source.Namespace, source.Name));
			if (source.Parameters != null && source.Parameters.Count > 0)
			{
				result += SqlScript.EncloseInParens(ConvertSourceParameters(source.Parameters));
			}
			if (source.Alias != null || context.ForceAlias(source.Name))
			{
				result += SqlString.Constant(" AS ") + SqlString.Identifier(source.DisplayName);
			}
		}
		return result;
	}

	private static SqlString DisplaySubquery(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject subQuery, string alias, IQueryConverterContext context)
	{
		return SqlString.Format("\t(\r\n{0}\r\n) AS {1}", QueryConverter.GetSelectStatement(subQuery, context), SqlString.Identifier(alias));
	}

	private static SqlString ConvertSourceParameters(QueryObjectParameters parameters)
	{
		return GetParameterNames(parameters).SeparateBy(", ");
	}

	private static IEnumerable<SqlString> GetParameterNames(QueryObjectParameters parameters)
	{
		foreach (QueryObjectParameter parameter in parameters)
		{
			yield return SqlString.Ampersat + SqlString.SafeVariableName(parameter.Name);
		}
	}

	private static SqlString DisplayJoinType(QueryObjectJoin.QueryObjectJoinType type, bool useRemoteHint)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(25);
		switch (type)
		{
		case QueryObjectJoin.QueryObjectJoinType.Inner:
			sqlStringBuilder.AppendConstant("INNER");
			break;
		case QueryObjectJoin.QueryObjectJoinType.LeftOuter:
			sqlStringBuilder.AppendConstant("LEFT OUTER");
			break;
		case QueryObjectJoin.QueryObjectJoinType.RightOuter:
			sqlStringBuilder.AppendConstant("RIGHT OUTER");
			break;
		case QueryObjectJoin.QueryObjectJoinType.FullOuter:
			sqlStringBuilder.AppendConstant("FULL OUTER");
			break;
		default:
			ULS.SendTraceTag(140051u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "OutputsConverter.DisplayJoinType: Invalid join type provided.");
			throw new ArgumentException("OutputsConverter.DisplayJoinType: Invalid join type provided.");
		}
		if (useRemoteHint)
		{
			sqlStringBuilder.AppendConstant(" REMOTE");
		}
		sqlStringBuilder.AppendConstant(" JOIN");
		return sqlStringBuilder.ToString();
	}

	private static SqlString DisplayJoinExpression(IEnumerable<QueryObjectJoin.JoinKeyPair> keys)
	{
		return GetKeys(keys).SeparateBy(" AND\r\n");
	}

	private static IEnumerable<SqlString> GetKeys(IEnumerable<QueryObjectJoin.JoinKeyPair> keys)
	{
		foreach (QueryObjectJoin.JoinKeyPair key in keys)
		{
			yield return SqlString.Format("\t{0}.{1} =  {2}.{3}", SqlString.Identifier(key.LeftSource.DisplayName), SqlString.Identifier(key.LeftProperty), SqlString.Identifier(key.RightSource.DisplayName), SqlString.Identifier(key.RightProperty));
		}
	}

	internal static bool ContainsSources(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		return queryObject.Joins.Count > 0;
	}
}
