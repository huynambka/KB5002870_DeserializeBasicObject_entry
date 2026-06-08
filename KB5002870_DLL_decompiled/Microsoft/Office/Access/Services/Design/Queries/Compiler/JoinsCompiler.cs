using System;
using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class JoinsCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Join";

	internal JoinsCompiler()
		: base("Join")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Left");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "LeftProperty");
		string axlAttribute3 = QueryUtilities.GetAxlAttribute(xmlReader, "Right");
		string axlAttribute4 = QueryUtilities.GetAxlAttribute(xmlReader, "RightProperty");
		string axlAttribute5 = QueryUtilities.GetAxlAttribute(xmlReader, "Type");
		QueryObjectJoin.JoinKeyPair joinKeyPair = CompileJoinKeyPair(queryObject, axlAttribute, axlAttribute2, axlAttribute3, axlAttribute4);
		QueryObjectJoin.QueryObjectJoinType queryObjectJoinType = CompileJoinType(axlAttribute5, queryObject.Name);
		UpdateJoinSourcePositions(queryObject, joinKeyPair, queryObjectJoinType);
		QueryObjectJoinTreeNode queryObjectJoinTreeNode = joinKeyPair.LeftSource;
		while (queryObjectJoinTreeNode.Parent != null)
		{
			queryObjectJoinTreeNode = queryObjectJoinTreeNode.Parent;
		}
		QueryObjectJoinTreeNode queryObjectJoinTreeNode2 = joinKeyPair.RightSource;
		while (queryObjectJoinTreeNode2.Parent != null)
		{
			queryObjectJoinTreeNode2 = queryObjectJoinTreeNode2.Parent;
		}
		if (queryObjectJoinTreeNode == queryObjectJoinTreeNode2)
		{
			QueryObjectJoin queryObjectJoin = FindFirstCommonAncestor(joinKeyPair.LeftSource, joinKeyPair.RightSource);
			if (queryObjectJoin.Type != queryObjectJoinType)
			{
				ULS.SendTraceTag(139968u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "Invalid join types provided for a circular join.");
				throw new QueryException(AccessServerMessageId.QueryException_AmbiguousJoins);
			}
			queryObjectJoin.AddJoinKeyPair(joinKeyPair);
		}
		else
		{
			QueryObjectJoin queryObjectJoin2 = (queryObjectJoinTreeNode2.Parent = (queryObjectJoinTreeNode.Parent = new QueryObjectJoin(null, queryObjectJoinTreeNode, queryObjectJoinTreeNode2, queryObjectJoinType, joinKeyPair)));
			queryObject.Joins.Remove(queryObjectJoinTreeNode);
			queryObject.Joins.Remove(queryObjectJoinTreeNode2);
			queryObject.Joins.Add(queryObjectJoin2);
		}
	}

	private static void UpdateJoinSourcePositions(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, QueryObjectJoin.JoinKeyPair joinKeyPair, QueryObjectJoin.QueryObjectJoinType originalJoinType)
	{
		QueryObjectSource queryObjectSource = joinKeyPair.LeftSource;
		QueryObjectSource queryObjectSource2 = joinKeyPair.RightSource;
		QueryObjectJoin.QueryObjectJoinType queryObjectJoinType = originalJoinType;
		if (originalJoinType.Equals(QueryObjectJoin.QueryObjectJoinType.RightOuter))
		{
			queryObjectJoinType = QueryObjectJoin.QueryObjectJoinType.LeftOuter;
			queryObjectSource = joinKeyPair.RightSource;
			queryObjectSource2 = joinKeyPair.LeftSource;
		}
		if (queryObjectJoinType.Equals(QueryObjectJoin.QueryObjectJoinType.LeftOuter))
		{
			queryObject.Joins.OuterJoinsExist = true;
			if (queryObjectSource.JoinPosition.Equals(QueryObjectSource.SourceJoinPosition.None))
			{
				queryObjectSource.JoinPosition = QueryObjectSource.SourceJoinPosition.Left;
			}
			if (queryObjectSource2.JoinPosition.Equals(QueryObjectSource.SourceJoinPosition.Right) || queryObjectSource2.JoinPosition.Equals(QueryObjectSource.SourceJoinPosition.Inner))
			{
				ULS.SendTraceTag(291029u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "JoinsCompiler.UpdateJoinSourcePositions: RHS of a Left Outer Join is also a part of an inner join or at the RHS of another left outer join.");
				throw new QueryException(AccessServerMessageId.QueryException_AmbiguousJoins);
			}
			queryObjectSource2.JoinPosition = QueryObjectSource.SourceJoinPosition.Right;
		}
		else
		{
			if (queryObjectSource.JoinPosition.Equals(QueryObjectSource.SourceJoinPosition.Right) || queryObjectSource2.JoinPosition.Equals(QueryObjectSource.SourceJoinPosition.Right))
			{
				ULS.SendTraceTag(291030u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "JoinsCompiler.UpdateJoinSourcePositions: RHS of a Left Outer Join is also a part of an inner join.");
				throw new QueryException(AccessServerMessageId.QueryException_AmbiguousJoins);
			}
			queryObjectSource.JoinPosition = QueryObjectSource.SourceJoinPosition.Inner;
			queryObjectSource2.JoinPosition = QueryObjectSource.SourceJoinPosition.Inner;
		}
	}

	private static QueryObjectJoin FindFirstCommonAncestor(QueryObjectSource leftSource, QueryObjectSource rightSource)
	{
		QueryObjectJoin parent = leftSource.Parent;
		QueryObjectJoin parent2 = rightSource.Parent;
		while (parent != null)
		{
			while (parent2 != null)
			{
				if (parent == parent2)
				{
					return parent;
				}
				parent2 = parent2.Parent;
			}
			parent = parent.Parent;
			parent2 = rightSource.Parent;
		}
		return null;
	}

	private static QueryObjectJoin.JoinKeyPair CompileJoinKeyPair(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, string left, string leftProperty, string right, string rightProperty)
	{
		if (string.IsNullOrEmpty(left))
		{
			ULS.SendTraceTag(139971u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "JoinsCompiler.CompileJoinKeyPair: Empty source name provided for left join key.");
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (!DesignUtilities.ValidQualifiedFieldName(leftProperty))
		{
			ULS.SendTraceTag(139972u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "JoinsCompiler.CompileJoinKeyPair: Empty or invalid propertyname provided for left join key. Property name:{0}", leftProperty);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (string.IsNullOrEmpty(right))
		{
			ULS.SendTraceTag(139973u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "JoinsCompiler.CompileJoinKeyPair: Empty source name provided for right join key.");
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (!DesignUtilities.ValidQualifiedFieldName(rightProperty))
		{
			ULS.SendTraceTag(139974u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "JoinsCompiler.CompileJoinKeyPair: Empty or invalid propertyname provided for right join key. Property name:{0}", rightProperty);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		QueryObjectSource queryObjectSource = queryObject.Sources.Find(left);
		if (queryObjectSource == null)
		{
			ULS.SendTraceTag(139975u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "JoinsCompiler.CompileJoinKeyPair: The source name in left join key, {0}, is not in sources list.", left);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		QueryObjectSource queryObjectSource2 = queryObject.Sources.Find(right);
		if (queryObjectSource2 == null)
		{
			ULS.SendTraceTag(139976u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "JoinsCompiler.CompileJoinKeyPair: The source name in right join key, {0}, is not in sources list.", right);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		return new QueryObjectJoin.JoinKeyPair(queryObjectSource, queryObjectSource2, leftProperty, rightProperty);
	}

	private static QueryObjectJoin.QueryObjectJoinType CompileJoinType(string type, string queryName)
	{
		if (string.IsNullOrEmpty(type) || string.Equals(type, "Inner", StringComparison.Ordinal))
		{
			return QueryObjectJoin.QueryObjectJoinType.Inner;
		}
		if (string.Equals(type, "Left Outer", StringComparison.Ordinal))
		{
			return QueryObjectJoin.QueryObjectJoinType.LeftOuter;
		}
		if (string.Equals(type, "Right Outer", StringComparison.Ordinal))
		{
			return QueryObjectJoin.QueryObjectJoinType.RightOuter;
		}
		ULS.SendTraceTag(139977u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "JoinsCompiler.ExecuteCompilation: Invalid join type '{0}'.", type);
		throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryName);
	}
}
