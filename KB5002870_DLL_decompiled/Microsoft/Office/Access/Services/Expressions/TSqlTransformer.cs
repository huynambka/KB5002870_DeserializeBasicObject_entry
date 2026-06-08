using System.Collections.Generic;
using Microsoft.Office.Access.Services.Expressions.Tree;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Expressions;

internal sealed class TSqlTransformer : TreeVisitor
{
	public override TreeNode Visit(FunctionCall node)
	{
		node = (FunctionCall)base.Visit(node);
		switch (node.Function)
		{
		case Function.Not:
			return TransformNot(node);
		case Function.CharIndex:
			return TransformCharIndex(node);
		case Function.Stuff:
		case Function.SubString:
			return TransformSubstringOrStuff(node);
		case Function.Format:
		case Function.Parse:
		case Function.TryParse:
			return TransformParseOrFormat(node);
		case Function.DateWithTimeFromParts:
		case Function.TimeFromParts:
			return TransformTimeFromParts(node);
		default:
			return node;
		}
	}

	public override TreeNode Visit(IntegerLiteral node)
	{
		return new DecimalLiteral(node.Value);
	}

	private static TreeNode TransformParseOrFormat(FunctionCall node)
	{
		StringLiteral item = new StringLiteral(ContextScope.Current.Application.Culture.Name);
		node.Arguments.Add(item);
		return node;
	}

	private static TreeNode TransformCharIndex(FunctionCall node)
	{
		if (node.NumArguments >= 3)
		{
			InsertConvertToInt(node, 2);
		}
		return node;
	}

	private static TreeNode TransformSubstringOrStuff(FunctionCall node)
	{
		InsertConvertToInt(node, 1);
		InsertConvertToInt(node, 2);
		return node;
	}

	private static void InsertConvertToInt(FunctionCall node, int index)
	{
		IList<TreeNode> list = new List<TreeNode>(2);
		list.Add(node[index]);
		list.Add(new TypeLiteral(TypeLiteralValue.Integer));
		FunctionCall value = new FunctionCall(Function.Cast, list);
		node.Arguments[index] = value;
	}

	private static TreeNode TransformTimeFromParts(FunctionCall node)
	{
		node.Arguments.Add(new IntegerLiteral(0));
		node.Arguments.Add(new IntegerLiteral(0));
		return node;
	}

	private static TreeNode TransformNot(FunctionCall node)
	{
		if (!(node[0] is FunctionCall functionCall))
		{
			ULS.SendTraceTag(795869u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "TSqlTransformer.Visit_FunctionCall: NOT operator must have a child that is a FunctionCall node.  Found node of type: {0}", (node[0] != null) ? node[0].GetType().ToString() : "<null>");
			throw new ExpressionException(AccessServerMessageId.AccessSqlException_SqlError4145);
		}
		return functionCall.Function switch
		{
			Function.Between => new FunctionCall(Function.NotBetween, functionCall.Arguments), 
			Function.In => new FunctionCall(Function.NotIn, functionCall.Arguments), 
			Function.Like => new FunctionCall(Function.NotLike, functionCall.Arguments), 
			Function.IsNull => new FunctionCall(Function.IsNotNull, functionCall.Arguments), 
			_ => node, 
		};
	}
}
