using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class URLNormalizationProducer : ScopeIteratorProducerBase<URLNormalizationOperator>
{
	private static string componentName = typeof(URLNormalizationProducer).FullName;

	public URLNormalizationProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
	{
		ScopeNode val = (ScopeNode)(object)((scopeSubQueryTree is ScopeNode) ? scopeSubQueryTree : null);
		if (val != null)
		{
			((UnaryNode)val).Node = UrlNormalizeInTreeNode(((UnaryNode)val).Node);
			return (TreeNode)(object)val;
		}
		return UrlNormalizeInTreeNode(scopeSubQueryTree);
	}

	private TreeNode UrlNormalizeInTreeNode(TreeNode treeNode)
	{
		StringNode val = (StringNode)(object)((treeNode is StringNode) ? treeNode : null);
		TokenNode val2 = (TokenNode)(object)((treeNode is TokenNode) ? treeNode : null);
		WildcardNode val3 = (WildcardNode)(object)((treeNode is WildcardNode) ? treeNode : null);
		BoundaryNode val4 = (BoundaryNode)(object)((treeNode is BoundaryNode) ? treeNode : null);
		if (val4 != null)
		{
			TreeNode firstChild = treeNode.FirstChild;
			TokenNode val5 = (TokenNode)(object)((firstChild is TokenNode) ? firstChild : null);
			if (val5 != null)
			{
				string text = UrlFunctions.NormalizeUrl(val5.Token);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(5871307u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, $"{componentName} : BoundaryNode Url '<name>{val5.Token}</name>' has been normalized to '{text}");
				}
				val5.Token = text;
			}
			return treeNode;
		}
		if (val != null)
		{
			string text2 = UrlFunctions.NormalizeUrl(val.Text);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(5871308u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, $"{componentName} : StringNode Url '<name>{val.Text}</name>' has been normalized to '{text2}");
			}
			val.Text = text2;
			TreeNode firstChild2 = ((TreeNode)val).FirstChild;
			TokenNode val6 = (TokenNode)(object)((firstChild2 is TokenNode) ? firstChild2 : null);
			if (val6 != null)
			{
				text2 = UrlFunctions.NormalizeUrl(val6.Token);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(5871309u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, $"{componentName} : TokenInStringNode Url '<name>{val6.Token}</name>' has been normalized to '{text2}");
				}
				val6.Token = text2;
			}
			return (TreeNode)(object)val;
		}
		if (val2 != null)
		{
			string text3 = UrlFunctions.NormalizeUrl(val2.Token);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(5871310u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, $"{componentName} : TokenNode Url '<name>{val2.Token}</name>' has been normalized to '{text3}");
			}
			val2.Token = text3;
			return (TreeNode)(object)val2;
		}
		if (val3 != null)
		{
			string text4 = UrlFunctions.NormalizeUrl(val3.Token);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(5871311u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, $"{componentName} : WildcardNode Url '<name>{val3.Token}</name>' has been normalized to '{text4}");
			}
			val3.Token = text4;
			return (TreeNode)(object)val3;
		}
		return treeNode;
	}
}
