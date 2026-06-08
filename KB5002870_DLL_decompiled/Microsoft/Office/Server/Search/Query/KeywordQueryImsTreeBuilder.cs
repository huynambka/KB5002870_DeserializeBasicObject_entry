using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.SS14ImsLookup;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class KeywordQueryImsTreeBuilder
{
	private enum RangeNodeType
	{
		Int,
		Double,
		DateTime
	}

	private class RangeNodeValues
	{
		public string Start { get; set; }

		public string End { get; set; }

		public bool StartInclusive { get; set; }

		public bool EndInclusive { get; set; }

		public RangeNodeType NodeType { get; set; }
	}

	private class TreeNodeHelper
	{
		public static TreeNode CreateRangeNode(int start, int end, bool startInclusive, bool endInclusive)
		{
			RangeNode<int> val = new RangeNode<int>();
			val.Start = start;
			val.End = end;
			val.StartInclusive = startInclusive;
			val.EndInclusive = endInclusive;
			return (TreeNode)(object)val;
		}

		public static TreeNode CreateRangeNode(double start, double end, bool startInclusive, bool endInclusive)
		{
			RangeNode<double> val = new RangeNode<double>();
			val.Start = start;
			val.End = end;
			val.StartInclusive = startInclusive;
			val.EndInclusive = endInclusive;
			return (TreeNode)(object)val;
		}

		public static TreeNode CreateRangeNode(DateTime start, DateTime end, bool startInclusive, bool endInclusive)
		{
			RangeNode<DateTime> val = new RangeNode<DateTime>();
			val.Start = start;
			val.End = end;
			val.StartInclusive = startInclusive;
			val.EndInclusive = endInclusive;
			return (TreeNode)(object)val;
		}

		public static TreeNode CreateStringNode(string text, StringOperatorMode mode, int weight, bool enableLinguistics)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			StringNode val = new StringNode(text);
			val.Mode = mode;
			val.Weight = weight;
			val.Linguistics = enableLinguistics;
			return (TreeNode)(object)val;
		}

		public static ScopeNode CreateScopeNode(string propertyName)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			return new ScopeNode(propertyName);
		}

		public static TreeNode AddNotNodeAsParent(TreeNode childNode)
		{
			NotNode val = CreateNotNode();
			AddChild((UnaryNode)(object)val, childNode);
			return (TreeNode)(object)val;
		}

		public static NotNode CreateNotNode()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			return new NotNode();
		}

		public static AndNode CreateAndNode()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			return new AndNode();
		}

		public static OrNode CreateOrNode()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			return new OrNode();
		}

		public static void AddChild(GroupNode parent, TreeNode newChild)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			parent.AddNode(newChild);
		}

		public static void AddChild(UnaryNode parent, TreeNode newChild)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			parent.Node = newChild;
		}

		public static bool TryGetPropertyFromPropertyRestrictionSubtree(TreeNode node, out string propertyName)
		{
			TreeNode val = node;
			propertyName = null;
			NotNode val2 = (NotNode)(object)((val is NotNode) ? val : null);
			if (val2 != null)
			{
				val = ((TreeNode)val2).FirstChild;
			}
			ScopeNode val3 = (ScopeNode)(object)((val is ScopeNode) ? val : null);
			if (val3 != null)
			{
				propertyName = val3.Scope;
				return true;
			}
			return false;
		}
	}

	private const string ScopeManagedPropertyName = "Scope";

	private const string SiteManagedPropertyName = "Site";

	private const string SiteFieldName = "Site";

	private const string DuplicatesManagedPropertyName = "Duplicates";

	private KeywordQueryLexer m_lexer;

	private Guid m_siteId;

	private Guid m_searchServiceApplicationId;

	private SearchServiceApplication m_SearchApplicaton;

	private bool m_duplicatesQuery;

	internal bool DuplicatesQuery
	{
		get
		{
			return m_duplicatesQuery;
		}
		set
		{
			m_duplicatesQuery = value;
		}
	}

	private ParseToken CurrentToken => m_lexer.CurrentToken;

	internal KeywordQueryImsTreeBuilder(string keywords, ISchemaService schemaInfoGetter, Guid searchApplicationId, Guid siteId)
	{
		m_searchServiceApplicationId = searchApplicationId;
		m_siteId = siteId;
		m_lexer = new KeywordQueryLexer(keywords, schemaInfoGetter, searchApplicationId);
	}

	internal void Parse(out TreeNode queryTree, out string searchTerms)
	{
		queryTree = Start();
		searchTerms = m_lexer.SearchTerms;
		if (string.IsNullOrEmpty(searchTerms) && queryTree == null && m_lexer.TokenCount > 0)
		{
			throw new QueryMalformedException();
		}
	}

	internal static TreeNode CombineRestrictionTreesWithAndNode(TreeNode subtree1, TreeNode subtree2)
	{
		if (subtree1 == null)
		{
			return subtree2;
		}
		if (subtree2 == null)
		{
			return subtree1;
		}
		AndNode val = (AndNode)(object)((subtree2 is AndNode) ? subtree2 : null);
		if (val != null)
		{
			TreeNodeHelper.AddChild((GroupNode)(object)val, subtree1);
			return subtree2;
		}
		AndNode val2 = (AndNode)(object)((subtree1 is AndNode) ? subtree1 : null);
		if (val2 != null)
		{
			TreeNodeHelper.AddChild((GroupNode)(object)val2, subtree2);
			return subtree1;
		}
		AndNode val3 = TreeNodeHelper.CreateAndNode();
		TreeNodeHelper.AddChild((GroupNode)(object)val3, subtree1);
		TreeNodeHelper.AddChild((GroupNode)(object)val3, subtree2);
		return (TreeNode)(object)val3;
	}

	internal static TreeNode CombineRestrictionTreesWithAnyNode(TreeNode subtree1, TreeNode subtree2)
	{
		if (subtree1 == null)
		{
			return subtree2;
		}
		if (subtree2 == null)
		{
			return subtree1;
		}
		OrNode val = (OrNode)(object)((subtree2 is OrNode) ? subtree2 : null);
		if (val != null)
		{
			TreeNodeHelper.AddChild((GroupNode)(object)val, subtree1);
			return subtree2;
		}
		OrNode val2 = (OrNode)(object)((subtree1 is OrNode) ? subtree1 : null);
		if (val2 != null)
		{
			TreeNodeHelper.AddChild((GroupNode)(object)val2, subtree2);
			return subtree1;
		}
		OrNode val3 = TreeNodeHelper.CreateOrNode();
		TreeNodeHelper.AddChild((GroupNode)(object)val3, subtree1);
		TreeNodeHelper.AddChild((GroupNode)(object)val3, subtree2);
		return (TreeNode)(object)val3;
	}

	private static TreeNode CreateRestrictionTreeForFreeTextPart(string freeTextTerms)
	{
		if (string.IsNullOrEmpty(freeTextTerms))
		{
			return null;
		}
		FullTextQueryLexer lexer = new FullTextQueryLexer(freeTextTerms, 10);
		FullTextQueryParser fullTextQueryParser = new FullTextQueryParser(lexer);
		return fullTextQueryParser.CreateRestrictionTree();
	}

	private static TreeNode CreateLeafNode(ParseTokenProperty tokenProperty)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		switch (PropertyInformation.GetManagedTypeFromType(tokenProperty.PropertyInformation.Type))
		{
		case ManagedDataType.Decimal:
		{
			NumericNode<float> val3 = new NumericNode<float>();
			val3.Value = float.Parse(tokenProperty.Value.Value);
			return (TreeNode)(object)val3;
		}
		case ManagedDataType.Integer:
		{
			NumericNode<int> val2 = new NumericNode<int>();
			val2.Value = int.Parse(tokenProperty.Value.Value);
			return (TreeNode)(object)val2;
		}
		case ManagedDataType.DateTime:
		{
			NumericNode<DateTime> val = new NumericNode<DateTime>();
			val.Value = DateTime.Parse(tokenProperty.Value.Value);
			return (TreeNode)(object)val;
		}
		default:
		{
			StringOperatorMode stringNodeMode = GetStringNodeMode(tokenProperty);
			return TreeNodeHelper.CreateStringNode(tokenProperty.Value.Value, stringNodeMode, 0, enableLinguistics: false);
		}
		}
	}

	private TreeNode CreatePropertySubtree(ParseTokenProperty tokenProperty)
	{
		if (tokenProperty == null)
		{
			return null;
		}
		TreeNode result = null;
		bool flag = (tokenProperty.Excluded && (tokenProperty.Op == ParseOperation.Equals || tokenProperty.Op == ParseOperation.Colon)) || (!tokenProperty.Excluded && tokenProperty.Op == ParseOperation.NotEquals);
		if (tokenProperty.PropertyInformation.Name.Equals("Scope", StringComparison.OrdinalIgnoreCase))
		{
			result = CreateGeneralScopeFilter(tokenProperty.Value.Value, m_siteId);
			if (flag)
			{
				result = TreeNodeHelper.AddNotNodeAsParent(result);
			}
			return result;
		}
		if (tokenProperty.PropertyInformation.Name.Equals("Site", StringComparison.OrdinalIgnoreCase))
		{
			result = CreateSiteFilter(tokenProperty.Value.Value);
			if (flag)
			{
				result = TreeNodeHelper.AddNotNodeAsParent(result);
			}
			return result;
		}
		if (tokenProperty.PropertyInformation.Name.Equals("Duplicates", StringComparison.OrdinalIgnoreCase))
		{
			DuplicatesQuery = true;
		}
		ScopeNode val = TreeNodeHelper.CreateScopeNode(tokenProperty.PropertyInformation.Name);
		RangeNodeValues rangeNodeValues = null;
		switch (tokenProperty.Op)
		{
		case ParseOperation.Colon:
		case ParseOperation.Equals:
		case ParseOperation.NotEquals:
		{
			TreeNode val2 = null;
			val2 = CreateLeafNode(tokenProperty);
			TreeNodeHelper.AddChild((UnaryNode)(object)val, val2);
			result = (TreeNode)(object)val;
			if (flag)
			{
				result = TreeNodeHelper.AddNotNodeAsParent((TreeNode)(object)val);
			}
			break;
		}
		case ParseOperation.GreaterThan:
		{
			RangeNodeValues rangeNodeValues4 = new RangeNodeValues();
			rangeNodeValues4.StartInclusive = false;
			rangeNodeValues4.EndInclusive = tokenProperty.Excluded;
			rangeNodeValues4.Start = ((!tokenProperty.Excluded) ? tokenProperty.Value.Value : string.Empty);
			rangeNodeValues4.End = ((!tokenProperty.Excluded) ? string.Empty : tokenProperty.Value.Value);
			rangeNodeValues4.NodeType = GetRangeNodeType(tokenProperty.PropertyInformation);
			rangeNodeValues = rangeNodeValues4;
			break;
		}
		case ParseOperation.GreaterThanEquals:
		{
			RangeNodeValues rangeNodeValues5 = new RangeNodeValues();
			rangeNodeValues5.StartInclusive = !tokenProperty.Excluded;
			rangeNodeValues5.EndInclusive = false;
			rangeNodeValues5.Start = ((!tokenProperty.Excluded) ? tokenProperty.Value.Value : string.Empty);
			rangeNodeValues5.End = ((!tokenProperty.Excluded) ? string.Empty : tokenProperty.Value.Value);
			rangeNodeValues5.NodeType = GetRangeNodeType(tokenProperty.PropertyInformation);
			rangeNodeValues = rangeNodeValues5;
			break;
		}
		case ParseOperation.LessThan:
		{
			RangeNodeValues rangeNodeValues3 = new RangeNodeValues();
			rangeNodeValues3.StartInclusive = tokenProperty.Excluded;
			rangeNodeValues3.EndInclusive = false;
			rangeNodeValues3.Start = (tokenProperty.Excluded ? tokenProperty.Value.Value : string.Empty);
			rangeNodeValues3.End = (tokenProperty.Excluded ? string.Empty : tokenProperty.Value.Value);
			rangeNodeValues3.NodeType = GetRangeNodeType(tokenProperty.PropertyInformation);
			rangeNodeValues = rangeNodeValues3;
			break;
		}
		case ParseOperation.LessThanEquals:
		{
			RangeNodeValues rangeNodeValues2 = new RangeNodeValues();
			rangeNodeValues2.StartInclusive = false;
			rangeNodeValues2.EndInclusive = !tokenProperty.Excluded;
			rangeNodeValues2.Start = (tokenProperty.Excluded ? tokenProperty.Value.Value : string.Empty);
			rangeNodeValues2.End = (tokenProperty.Excluded ? string.Empty : tokenProperty.Value.Value);
			rangeNodeValues2.NodeType = GetRangeNodeType(tokenProperty.PropertyInformation);
			rangeNodeValues = rangeNodeValues2;
			break;
		}
		}
		if (rangeNodeValues == null)
		{
			return result;
		}
		TreeNode val3 = null;
		switch (rangeNodeValues.NodeType)
		{
		case RangeNodeType.Int:
			val3 = TreeNodeHelper.CreateRangeNode(string.IsNullOrEmpty(rangeNodeValues.Start) ? int.MinValue : int.Parse(rangeNodeValues.Start), string.IsNullOrEmpty(rangeNodeValues.End) ? int.MaxValue : int.Parse(rangeNodeValues.End), rangeNodeValues.StartInclusive, rangeNodeValues.EndInclusive);
			break;
		case RangeNodeType.Double:
			val3 = TreeNodeHelper.CreateRangeNode(string.IsNullOrEmpty(rangeNodeValues.Start) ? double.MinValue : double.Parse(rangeNodeValues.Start), string.IsNullOrEmpty(rangeNodeValues.End) ? double.MaxValue : double.Parse(rangeNodeValues.End), rangeNodeValues.StartInclusive, rangeNodeValues.EndInclusive);
			break;
		case RangeNodeType.DateTime:
			val3 = TreeNodeHelper.CreateRangeNode(string.IsNullOrEmpty(rangeNodeValues.Start) ? DateTime.MinValue : DateTime.Parse(rangeNodeValues.Start), string.IsNullOrEmpty(rangeNodeValues.End) ? DateTime.MaxValue : DateTime.Parse(rangeNodeValues.End), rangeNodeValues.StartInclusive, rangeNodeValues.EndInclusive);
			break;
		}
		if (val3 != null)
		{
			TreeNodeHelper.AddChild((UnaryNode)(object)val, val3);
			result = (TreeNode)(object)val;
		}
		return result;
	}

	private static RangeNodeType GetRangeNodeType(PropertyInformation propertyInformation)
	{
		return PropertyInformation.GetManagedTypeFromType(propertyInformation.Type) switch
		{
			ManagedDataType.DateTime => RangeNodeType.DateTime, 
			ManagedDataType.Integer => RangeNodeType.Int, 
			ManagedDataType.Decimal => RangeNodeType.Double, 
			_ => throw new QueryMalformedException(), 
		};
	}

	private static StringOperatorMode GetStringNodeMode(ParseTokenProperty tokenProperty)
	{
		ParseValueType type = tokenProperty.Value.Type;
		if (type != ParseValueType.QuotedValue)
		{
			return (StringOperatorMode)1;
		}
		return (StringOperatorMode)0;
	}

	private void NextToken()
	{
		m_lexer.NextToken();
	}

	private TreeNode Start()
	{
		TreeNode subtree = Expr(topLevel: true);
		TreeNode subtree2 = CreateRestrictionTreeForFreeTextPart(m_lexer.SearchTerms);
		return CombineRestrictionTreesWithAndNode(subtree2, subtree);
	}

	private TreeNode Expr(bool topLevel)
	{
		AndNode val = TreeNodeHelper.CreateAndNode();
		Dictionary<string, OrNode> dictionary = new Dictionary<string, OrNode>(StringComparer.OrdinalIgnoreCase);
		while (CurrentToken.TokenType != ParseTokenType.EOT)
		{
			if (CurrentToken.TokenType == ParseTokenType.RBracket)
			{
				if (!topLevel)
				{
					break;
				}
				NextToken();
			}
			TreeNode val2 = Or();
			if (val2 == null)
			{
				continue;
			}
			string propertyName = null;
			if (TreeNodeHelper.TryGetPropertyFromPropertyRestrictionSubtree(val2, out propertyName) && propertyName != null)
			{
				if (!dictionary.ContainsKey(propertyName))
				{
					dictionary.Add(propertyName, TreeNodeHelper.CreateOrNode());
				}
				TreeNodeHelper.AddChild((GroupNode)(object)dictionary[propertyName], val2);
			}
			else
			{
				TreeNodeHelper.AddChild((GroupNode)(object)val, val2);
			}
		}
		foreach (OrNode value in dictionary.Values)
		{
			if (((TreeNode)value).FirstChild != null)
			{
				if (((TreeNode)value).FirstChild.NextSibling == null)
				{
					TreeNodeHelper.AddChild((GroupNode)(object)val, ((TreeNode)value).FirstChild);
				}
				else
				{
					TreeNodeHelper.AddChild((GroupNode)(object)val, (TreeNode)(object)value);
				}
			}
		}
		if (((TreeNode)val).FirstChild == null)
		{
			return null;
		}
		if (((TreeNode)val).FirstChild.NextSibling == null)
		{
			return ((TreeNode)val).FirstChild;
		}
		return (TreeNode)(object)val;
	}

	private TreeNode Or()
	{
		OrNode val = TreeNodeHelper.CreateOrNode();
		bool flag = false;
		int num = 0;
		while (!flag)
		{
			switch (CurrentToken.TokenType)
			{
			case ParseTokenType.EOT:
			case ParseTokenType.RBracket:
				flag = true;
				continue;
			}
			TreeNode val2 = And();
			if (val2 != null)
			{
				TreeNodeHelper.AddChild((GroupNode)(object)val, val2);
				num++;
			}
			if (CurrentToken.TokenType == ParseTokenType.OR)
			{
				NextToken();
			}
			else
			{
				flag = true;
			}
		}
		return (TreeNode)(num switch
		{
			0 => null, 
			1 => ((TreeNode)val).FirstChild, 
			_ => val, 
		});
	}

	private TreeNode And()
	{
		AndNode val = TreeNodeHelper.CreateAndNode();
		bool flag = false;
		int num = 0;
		while (!flag)
		{
			switch (CurrentToken.TokenType)
			{
			case ParseTokenType.EOT:
			case ParseTokenType.RBracket:
				flag = true;
				continue;
			}
			TreeNode val2 = Not();
			if (val2 != null)
			{
				TreeNodeHelper.AddChild((GroupNode)(object)val, val2);
				num++;
			}
			if (CurrentToken.TokenType == ParseTokenType.AND)
			{
				NextToken();
			}
			else
			{
				flag = true;
			}
		}
		return (TreeNode)(num switch
		{
			0 => null, 
			1 => ((TreeNode)val).FirstChild, 
			_ => val, 
		});
	}

	private TreeNode Not()
	{
		bool flag = false;
		if (CurrentToken.TokenType == ParseTokenType.NOT)
		{
			flag = true;
			NextToken();
		}
		TreeNode val = Restr();
		if (flag && val != null)
		{
			return TreeNodeHelper.AddNotNodeAsParent(val);
		}
		return val;
	}

	private TreeNode Restr()
	{
		TreeNode val = null;
		switch (CurrentToken.TokenType)
		{
		case ParseTokenType.Property:
		{
			ParseTokenProperty tokenProperty = (ParseTokenProperty)CurrentToken;
			val = CreatePropertySubtree(tokenProperty);
			NextToken();
			break;
		}
		case ParseTokenType.LBracket:
			NextToken();
			val = Expr(topLevel: false);
			if (CurrentToken.TokenType == ParseTokenType.RBracket)
			{
				NextToken();
			}
			break;
		default:
			val = null;
			break;
		}
		return val;
	}

	internal TreeNode CreateGeneralScopeFilter(string scopeName, Guid siteId)
	{
		SearchServiceApplication searchServiceApplication = GetSearchServiceApplication();
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(538718u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "KeywordQueryImsTreeBuilder::CreateGeneralScopeFilter Unable to retrieve SearchServiceApplication");
			return null;
		}
		ScopeCache scopeCache = ScopeCache.GetScopeCache(searchServiceApplication);
		if (scopeCache == null)
		{
			ULS.SendTraceTag(538719u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "KeywordQueryImsTreeBuilder::CreateGeneralScopeFilter Unable to retrieve ScopeCache");
			return null;
		}
		ScopeInformation scopeInformation = FindScopeInCache(scopeName, scopeCache, siteId);
		if (scopeInformation == null)
		{
			ULS.SendTraceTag(538720u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "KeywordQueryImsTreeBuilder::CreateGeneralScopeFilter Unable to find scope in scope cache.");
			return null;
		}
		TreeNode val = null;
		if (!string.IsNullOrWhiteSpace(scopeInformation.Filter))
		{
			val = CreateScopeFilterFromQuery(scopeInformation.Filter);
		}
		if (val == null)
		{
			val = CreateScopeFilterFromRules(scopeCache, scopeInformation);
		}
		return val;
	}

	internal TreeNode CreateScopeFilterFromQuery(string filterQuery)
	{
		FqlParser fqlParser = new FqlParser();
		try
		{
			return fqlParser.Parse(filterQuery);
		}
		catch (ParseException ex)
		{
			ULS.SendTraceTag(538721u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "KeywordQueryImsTreeBuilder::CreateScopeFilterFromQuery Parsing error for filter, Exception: {0}", Logs.ExceptionInfo((Exception)ex));
			return null;
		}
	}

	internal TreeNode CreateScopeFilterFromRules(ScopeCache cache, ScopeInformation scopeInfo)
	{
		ScopeCollection allScopes = cache.ScopesManager.AllScopes;
		foreach (Scope item in allScopes)
		{
			if (item.ID == scopeInfo.ID)
			{
				ScopeFilterGenerator scopeFilterGenerator = new ScopeFilterGenerator(item.Rules);
				return scopeFilterGenerator.CreateScopeFilter();
			}
		}
		return null;
	}

	internal static ScopeInformation FindScopeInCache(string scopeName, ScopeCache cache, Guid siteId)
	{
		if (cache.TryGetScope(siteId, scopeName, out var scope))
		{
			return scope;
		}
		if (cache.TryGetSharedScope(scopeName, out scope))
		{
			return scope;
		}
		return null;
	}

	internal TreeNode CreateSiteFilter(string sitePath)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		string text = UrlFunctions.NormalizeQuerySite(sitePath, enforceAppendix: true);
		ScopeNode val = new ScopeNode("Site");
		((UnaryNode)val).Node = (TreeNode)new WildcardNode(text);
		return (TreeNode)(object)val;
	}

	private SearchServiceApplication GetSearchServiceApplication()
	{
		if ((SPPersistedObject)(object)m_SearchApplicaton == (SPPersistedObject)null)
		{
			m_SearchApplicaton = SearchServiceApplication.GetApplication(m_searchServiceApplicationId);
		}
		return m_SearchApplicaton;
	}
}
