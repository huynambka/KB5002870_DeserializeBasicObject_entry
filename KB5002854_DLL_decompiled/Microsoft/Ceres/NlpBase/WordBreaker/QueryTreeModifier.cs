using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public sealed class QueryTreeModifier
{
	private const string ComponentName = "QueryWordBreaker";

	private Dictionary<TreeNode, List<TreeNode>> expansionSubTrees;

	private Dictionary<TreeNode, TreeNode> stringNodes;

	private Dictionary<TreeNode, string> stringNodesUnderScopeNames;

	private static bool IsOptimizeOnearForExpandSegmentsEnabled;

	public List<TreeNode> StringNodes => stringNodes.Keys.ToList();

	public QueryTreeModifier(TreeNode root)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (root == null)
		{
			throw new ArgumentNullException("root");
		}
		StringNodeVisitor stringNodeVisitor = new StringNodeVisitor(root);
		root.Accept((IQueryTreeNodeVisitor)(object)stringNodeVisitor);
		stringNodes = stringNodeVisitor.StringNodes;
		stringNodesUnderScopeNames = stringNodeVisitor.StringNodesUnderScopeNames;
		expansionSubTrees = new Dictionary<TreeNode, List<TreeNode>>((IEqualityComparer<TreeNode>)new TreeNodeReferenceComparer());
	}

	public bool IsScopeAwareFeatureEnabled(Func<string, string, Guid, Guid, bool> isFeatureEnabled, TreeNode treeNode, string indexSystem, Guid tenantId, Guid siteCollectionId, out string scopeName)
	{
		if (stringNodesUnderScopeNames.TryGetValue(treeNode, out scopeName))
		{
			return isFeatureEnabled(scopeName, indexSystem, tenantId, siteCollectionId);
		}
		return false;
	}

	public TreeNode Expand(StringNode stringNode)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (stringNode == null)
		{
			throw new ArgumentNullException("stringNode");
		}
		if (!expansionSubTrees.TryGetValue((TreeNode)(object)stringNode, out var value))
		{
			throw new ArgumentException("Invalid string node specified for query expansion at: " + stringNode);
		}
		if (value.Count > 0)
		{
			TreeNode val;
			if (value.Count == 1)
			{
				val = value[0];
			}
			else
			{
				val = GetExpansionOperator(stringNode);
				GroupNode val2 = (GroupNode)(object)((val is GroupNode) ? val : null);
				if (val2 != null)
				{
					foreach (TreeNode item in value)
					{
						val2.AddNode(item);
					}
				}
				else
				{
					OrderedGroupNode val3 = (OrderedGroupNode)(object)((val is OrderedGroupNode) ? val : null);
					if (val3 != null)
					{
						((OnearNode)val3).ExtraTermsAllowed = 0;
						val3.PrimaryNode = value[0];
						for (int i = 1; i < value.Count; i++)
						{
							val3.AddSecondaryNode(value[i]);
						}
					}
				}
			}
			((TreeNode)stringNode).FirstChild = val;
		}
		if (!stringNodes.TryGetValue((TreeNode)(object)stringNode, out var _))
		{
			throw new InvalidOperationException("String node without registered parent node detected: " + stringNode);
		}
		return (TreeNode)(object)stringNode;
	}

	public void ExpandStringNode(TreeNode stringNode, List<QueryWordBreakerOutput> altTokens, List<QueryWordBreakerOutput> tokens, bool expandAsDecomposition, bool prefixAllQueryTerms)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between I4 and Unknown
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected O, but got Unknown
		if (stringNode == null)
		{
			throw new ArgumentNullException("stringNode");
		}
		if (altTokens == null)
		{
			throw new ArgumentNullException("altTokens");
		}
		if (tokens == null)
		{
			throw new ArgumentNullException("tokens");
		}
		bool flag = false;
		StringNode val = (StringNode)(object)((stringNode is StringNode) ? stringNode : null);
		if (val != null)
		{
			flag = 0 == (int)val.Mode;
		}
		if (!expansionSubTrees.TryGetValue(stringNode, out var value))
		{
			value = new List<TreeNode>();
			expansionSubTrees.Add(stringNode, value);
		}
		if (altTokens.Count >= 0 && tokens.Count > 0)
		{
			TreeNode val2;
			if (tokens.Count == 1)
			{
				val2 = ((altTokens.Count != 0) ? CreateTokenNode(tokens[0], prefixAllQueryTerms, flag) : CreateTokenNode(tokens[0], prefixAllQueryTerms, flag, ignoreWeight: true));
			}
			else if (altTokens.Count == 0 || flag)
			{
				int extraTermsAllowed = 0;
				if (expandAsDecomposition)
				{
					extraTermsAllowed = 15;
				}
				bool flag2 = false;
				if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)756325155) && VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-87847990)))
				{
					if (tokens.Count > 5)
					{
						flag2 = true;
					}
					if (!IsOptimizeOnearForExpandSegmentsEnabled)
					{
						IsOptimizeOnearForExpandSegmentsEnabled = true;
						ULS.SendTraceTag(21320905u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "QueryWordBreaker: The OptimizeOnearForExpandSegments flight is lit up. Onear operator will be replaced by And operator if number of tokens is larger than 5");
					}
				}
				else
				{
					IsOptimizeOnearForExpandSegmentsEnabled = false;
				}
				if (flag2)
				{
					AndNode val3 = new AndNode();
					for (int i = 0; i < tokens.Count; i++)
					{
						((GroupNode)val3).AddNode(CreateTokenNode(tokens[i], prefixAllQueryTerms, flag));
					}
					val2 = (TreeNode)(object)val3;
				}
				else
				{
					OnearNode val4 = new OnearNode();
					val4.ExtraTermsAllowed = extraTermsAllowed;
					OnearNode val5 = val4;
					((OrderedGroupNode)val5).PrimaryNode = CreateTokenNode(tokens[0], prefixAllQueryTerms, flag);
					for (int j = 1; j < tokens.Count; j++)
					{
						((OrderedGroupNode)val5).AddSecondaryNode(CreateTokenNode(tokens[j], prefixAllQueryTerms, flag));
					}
					val2 = (TreeNode)(object)val5;
				}
			}
			else
			{
				AndNode val6 = new AndNode();
				for (int k = 0; k < tokens.Count; k++)
				{
					((GroupNode)val6).AddNode(CreateTokenNode(tokens[k], prefixAllQueryTerms, flag));
				}
				val2 = (TreeNode)(object)val6;
			}
			if (altTokens.Count == 0)
			{
				value.Add(val2);
				return;
			}
			if (val2 is GroupNode || val2 is OrderedGroupNode)
			{
				OrNode val7 = new OrNode();
				((GroupNode)val7).AddNode(val2);
				foreach (QueryWordBreakerOutput altToken in altTokens)
				{
					((GroupNode)val7).AddNode(CreateTokenNode(altToken, prefixAllQueryTerms, flag));
				}
				value.Add((TreeNode)(object)val7);
				return;
			}
			WordsNode val8 = new WordsNode();
			((OrderedGroupNode)val8).PrimaryNode = val2;
			WordsNode val9 = val8;
			foreach (QueryWordBreakerOutput altToken2 in altTokens)
			{
				((OrderedGroupNode)val9).AddSecondaryNode(CreateTokenNode(altToken2, prefixAllQueryTerms, flag));
			}
			value.Add((TreeNode)(object)val9);
		}
		else if (altTokens.Count == 1)
		{
			value.Add(CreateTokenNode(altTokens[0], prefixAllQueryTerms, flag, ignoreWeight: true));
		}
		else if (altTokens.Count > 1)
		{
			WordsNode val10 = new WordsNode();
			((OrderedGroupNode)val10).PrimaryNode = CreateTokenNode(altTokens[0], prefixAllQueryTerms, flag);
			WordsNode val11 = val10;
			for (int l = 1; l < altTokens.Count; l++)
			{
				((OrderedGroupNode)val11).AddSecondaryNode(CreateTokenNode(altTokens[l], prefixAllQueryTerms, flag));
			}
			value.Add((TreeNode)(object)val11);
		}
	}

	private static TreeNode GetExpansionOperator(StringNode stringNode)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		if (stringNode == null)
		{
			throw new ArgumentNullException("stringNode");
		}
		StringOperatorMode mode = stringNode.Mode;
		return (TreeNode)((int)mode switch
		{
			1 => (object)new AndNode(), 
			2 => (object)new OrNode(), 
			3 => (object)new OrNode(), 
			0 => (object)new OnearNode(), 
			_ => throw new ArgumentException("Unsupported StringOperatorMode in the StringNode:" + stringNode), 
		});
	}

	private static TreeNode CreateTokenNode(QueryWordBreakerOutput token, bool prefixAllQueryTerms, bool isPhraseMode, bool ignoreWeight = false)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		TreeNode val;
		if (token.IsWildCard || (prefixAllQueryTerms && !isPhraseMode))
		{
			string text = token.TokenText;
			if (!token.IsWildCard)
			{
				text += "*";
			}
			val = (TreeNode)new WildcardNode(text);
		}
		else
		{
			TokenNode val2 = new TokenNode(token.TokenText);
			val2.Length = ((token.LengthOfSegment == 0) ? 1 : token.LengthOfSegment);
			if (token.IsNormalized && !ignoreWeight)
			{
				val2.Weight = token.Weight;
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QueryWordBreakerExpansions, 1L);
			}
			val = (TreeNode)(object)val2;
		}
		val.Start = token.Start;
		val.End = token.End;
		return val;
	}
}
