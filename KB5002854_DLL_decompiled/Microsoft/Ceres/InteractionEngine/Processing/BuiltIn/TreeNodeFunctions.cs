using System;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

[FunctionClassInfo(typeof(TreeNodeFunctions), "Tree node functions class")]
public static class TreeNodeFunctions
{
	[FunctionInfo("Parses an FQL expression.")]
	public static TreeNode ParseFql(string fqlQuery)
	{
		FqlParser fqlParser = new FqlParser();
		return fqlParser.Parse(fqlQuery);
	}

	[FunctionInfo("Parses an GQL expression.")]
	public static TreeNode ParseGql(string gqlQuery)
	{
		GqlParser gqlParser = new GqlParser();
		return gqlParser.Parse(gqlQuery);
	}

	[FunctionInfo("Prints an [F|G]QL expression.")]
	public static string ToString(TreeNode treeNode)
	{
		return ((object)treeNode).ToString();
	}

	[FunctionInfo("Prints an FQL expression.")]
	public static string ToFqlString(TreeNode treeNode)
	{
		if (treeNode == null)
		{
			return null;
		}
		FqlStringGenerator fqlStringGenerator = new FqlStringGenerator();
		treeNode.Accept((IQueryTreeNodeVisitor)(object)fqlStringGenerator);
		return fqlStringGenerator.ToString();
	}

	[FunctionInfo("Gets the text/token of a StringNode/TokenNode.")]
	public static string TryGetString(TreeNode node)
	{
		if (node == null)
		{
			return null;
		}
		StringNode val = (StringNode)(object)((node is StringNode) ? node : null);
		if (val != null)
		{
			return val.Text;
		}
		TokenNode val2 = (TokenNode)(object)((node is TokenNode) ? node : null);
		if (val2 != null)
		{
			return val2.Token;
		}
		return null;
	}

	[FunctionInfo("Gets the text/token of a StringNode/TokenNode.")]
	public static TreeNode TrySetString(TreeNode node, string text)
	{
		if (node == null)
		{
			return null;
		}
		StringNode val = (StringNode)(object)((node is StringNode) ? node : null);
		if (val != null)
		{
			val.Text = text;
			return (TreeNode)(object)val;
		}
		TokenNode val2 = (TokenNode)(object)((node is TokenNode) ? node : null);
		if (val2 != null)
		{
			val2.Token = text;
			return (TreeNode)(object)val2;
		}
		return null;
	}

	[FunctionInfo("Gets the TextualField of a TreeNode.")]
	public static ITextualField ToTextual(TreeNode node)
	{
		if (node == null)
		{
			return null;
		}
		TreeNodeField treeNodeField = new TreeNodeField();
		((UpdateableField)treeNodeField).Value = node;
		ITreeNodeField val = (ITreeNodeField)(object)treeNodeField;
		return val.TextualView;
	}

	[FunctionInfo("Normalizes the URLs in a TreeNode for PATH and SITE queries.")]
	public static TreeNode NormalizeURLs(TreeNode rootNode)
	{
		try
		{
			return new SPSpecialPropertyHandler().HandlePathSiteNormalization(rootNode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4468812u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.TreeNodeFunctions: Query tree could not be normalized. Exception occured: " + Logs.ExceptionInfo(ex));
			throw;
		}
	}
}
