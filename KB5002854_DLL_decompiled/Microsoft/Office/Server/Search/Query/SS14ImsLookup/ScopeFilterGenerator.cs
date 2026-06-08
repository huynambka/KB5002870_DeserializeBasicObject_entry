using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class ScopeFilterGenerator
{
	private const string SitePropertyName = "Site";

	private const string SitePathPropertyName = "SitePath";

	private readonly ScopeRuleCollection rules;

	private List<TreeNode> requireList = new List<TreeNode>();

	private List<TreeNode> includeList = new List<TreeNode>();

	private List<TreeNode> excludeList = new List<TreeNode>();

	internal ScopeFilterGenerator(ScopeRuleCollection rules)
	{
		this.rules = rules;
	}

	internal TreeNode CreateScopeFilter()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		ProcessRules();
		TreeNode first = BuildIncludeFilter();
		TreeNode second = BuildRequireFilter();
		TreeNode val = CombineFilters(first, second);
		if (val == null)
		{
			TreeNode val2 = BuildExcludeFilter();
			val = val2;
		}
		else if (excludeList.Count > 0)
		{
			AndNotNode val3 = new AndNotNode();
			((OrderedGroupNode)val3).PrimaryNode = val;
			foreach (TreeNode exclude in excludeList)
			{
				((OrderedGroupNode)val3).AddSecondaryNode(exclude);
			}
			val = (TreeNode)(object)val3;
		}
		return val;
	}

	private TreeNode CombineFilters(TreeNode first, TreeNode second)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (first == null)
		{
			return second;
		}
		if (second == null)
		{
			return first;
		}
		AndNode val = new AndNode();
		((GroupNode)val).AddNode(first);
		((GroupNode)val).AddNode(second);
		return (TreeNode)(object)val;
	}

	private TreeNode BuildExcludeFilter()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		switch (excludeList.Count)
		{
		case 0:
			return null;
		case 1:
		{
			NotNode val3 = new NotNode();
			((UnaryNode)val3).Node = excludeList[0];
			return (TreeNode)(object)val3;
		}
		default:
		{
			AndNode val = new AndNode();
			{
				foreach (TreeNode include in includeList)
				{
					NotNode val2 = new NotNode();
					((UnaryNode)val2).Node = include;
					((GroupNode)val).AddNode((TreeNode)(object)val2);
				}
				return (TreeNode)(object)val;
			}
		}
		}
	}

	private TreeNode BuildIncludeFilter()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		switch (includeList.Count)
		{
		case 0:
			return null;
		case 1:
			return includeList[0];
		default:
		{
			OrNode val = new OrNode();
			{
				foreach (TreeNode include in includeList)
				{
					((GroupNode)val).AddNode(include);
				}
				return (TreeNode)(object)val;
			}
		}
		}
	}

	private TreeNode BuildRequireFilter()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		switch (requireList.Count)
		{
		case 0:
			return null;
		case 1:
			return requireList[0];
		default:
		{
			AndNode val = new AndNode();
			{
				foreach (TreeNode require in requireList)
				{
					((GroupNode)val).AddNode(require);
				}
				return (TreeNode)(object)val;
			}
		}
		}
	}

	private void ProcessRules(bool queryStringMode = false)
	{
		foreach (ScopeRule rule3 in rules)
		{
			switch (rule3.RuleType)
			{
			case ScopeRuleType.PropertyQuery:
			{
				PropertyQueryScopeRule rule2 = rule3 as PropertyQueryScopeRule;
				ProcessPropertyQueryRule(rule2);
				break;
			}
			case ScopeRuleType.Url:
			{
				UrlScopeRule rule = rule3 as UrlScopeRule;
				ProcessUrlRule(rule, queryStringMode);
				break;
			}
			}
		}
	}

	private void ProcessPropertyQueryRule(PropertyQueryScopeRule rule)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (rule != null)
		{
			ScopeNode val = new ScopeNode(rule.Property.Name);
			TokenNode node = new TokenNode(rule.Value.ToLowerInvariant());
			((UnaryNode)val).Node = (TreeNode)(object)node;
			AddToFilterList(rule.FilterBehavior, (TreeNode)(object)val);
		}
	}

	private void ProcessUrlRule(UrlScopeRule rule, bool queryStringMode)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (rule != null)
		{
			TreeNode val = null;
			if (queryStringMode)
			{
				ScopeNode val2 = new ScopeNode("Site");
				((UnaryNode)val2).Node = (TreeNode)new WildcardNode(rule.MatchingString);
				val = (TreeNode)(object)val2;
			}
			else
			{
				string text = UrlFunctions.NormalizeQuerySite(rule.MatchingString, enforceAppendix: true);
				ScopeNode val3 = new ScopeNode("SitePath");
				((UnaryNode)val3).Node = (TreeNode)new WildcardNode(text);
				val = (TreeNode)(object)val3;
			}
			AddToFilterList(rule.FilterBehavior, val);
		}
	}

	private void AddToFilterList(ScopeRuleFilterBehavior behavior, TreeNode node)
	{
		switch (behavior)
		{
		case ScopeRuleFilterBehavior.Include:
			includeList.Add(node);
			break;
		case ScopeRuleFilterBehavior.Require:
			requireList.Add(node);
			break;
		case ScopeRuleFilterBehavior.Exclude:
			excludeList.Add(node);
			break;
		}
	}

	private string GetQueryFromScopeRuleTreeNode(TreeNode node)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (((object)node).GetType() != typeof(ScopeNode))
		{
			throw new ArgumentException();
		}
		ScopeNode val = (ScopeNode)node;
		string scope = val.Scope;
		string text = ((!(scope == "Site")) ? ((TokenNode)((UnaryNode)val).Node).Token : ((WildcardNode)((UnaryNode)val).Node).Token);
		string text2 = text.Replace("\"", "\"\"");
		string text3 = ((text.IndexOf(' ') == -1) ? text2 : ("\"" + text2 + "\""));
		return scope + ":" + text3;
	}

	internal string GetScopeQuery()
	{
		ProcessRules(queryStringMode: true);
		string first = BuildIncludeQuery();
		string second = BuildRequireQuery();
		string text = CombineQueries(first, second);
		if (text == null)
		{
			string text2 = BuildExcludeQuery();
			text = text2;
		}
		else if (excludeList.Count > 0)
		{
			text = "(" + text + ")";
			foreach (TreeNode exclude in excludeList)
			{
				text = text + " AND NOT " + GetQueryFromScopeRuleTreeNode(exclude);
			}
		}
		return text;
	}

	private string CombineQueries(string first, string second)
	{
		if (first == null)
		{
			return second;
		}
		if (second == null)
		{
			return first;
		}
		return "( " + first + " ) AND ( " + second + " )";
	}

	private string BuildExcludeQuery()
	{
		switch (excludeList.Count)
		{
		case 0:
			return null;
		case 1:
			return "NOT " + GetQueryFromScopeRuleTreeNode(excludeList[0]);
		default:
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (TreeNode include in includeList)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" AND ");
				}
				stringBuilder.Append("NOT ");
				stringBuilder.Append(GetQueryFromScopeRuleTreeNode(include));
			}
			return stringBuilder.ToString();
		}
		}
	}

	private string BuildIncludeQuery()
	{
		if (includeList.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (TreeNode include in includeList)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" OR ");
			}
			stringBuilder.Append(GetQueryFromScopeRuleTreeNode(include));
		}
		return stringBuilder.ToString();
	}

	private string BuildRequireQuery()
	{
		if (requireList.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (TreeNode require in requireList)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" AND ");
			}
			stringBuilder.Append(GetQueryFromScopeRuleTreeNode(require));
		}
		return stringBuilder.ToString();
	}
}
