using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class ScopeFilterAdderProducer : TransformationBasedProducer<ScopeFilterAdderOperator>
{
	private const string ScopePropertyName = "scope";

	private const string PeopleSearchScopeName = "people";

	private const string AllSitesScopeName = "all sites";

	private const string ContentClassPropertyName = "contentclass";

	private const string PeopleSearchContentClass = "urn:content-class:spspeople";

	private static string componentName = typeof(ScopeFilterAdderProducer).FullName;

	private int queryFieldPos;

	private int hiddenConstraintsFieldPos;

	private int siteIdFieldPos;

	protected override void Initialize(TransformationHandler handler)
	{
		queryFieldPos = ((RecordProducerBase<ScopeFilterAdderOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ScopeFilterAdderOperator>)(object)this).Operator.QueryTreeFieldName);
		hiddenConstraintsFieldPos = ((RecordProducerBase<ScopeFilterAdderOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ScopeFilterAdderOperator>)(object)this).Operator.HiddenConstraintsFieldName);
		siteIdFieldPos = ((RecordProducerBase<ScopeFilterAdderOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ScopeFilterAdderOperator>)(object)this).Operator.SiteIdFieldName);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		IUpdateableTreeNodeField val = (IUpdateableTreeNodeField)((IFieldTuple)record)[queryFieldPos];
		TreeNode treeNode = val.TreeNode;
		string stringValue = ((IStringField)((IFieldTuple)record)[hiddenConstraintsFieldPos]).StringValue;
		Guid siteId = Guid.Empty;
		if ((int)(IGuidField)((IFieldTuple)record)[siteIdFieldPos] != 0)
		{
			Guid? guidValue = ((IGuidField)((IFieldTuple)record)[siteIdFieldPos]).GuidValue;
			siteId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
		}
		val.TreeNode = AddScopeFilter(treeNode, stringValue, siteId);
		base.SetNextRecord();
	}

	internal TreeNode AddScopeFilter(TreeNode original, string hiddenConstraints, Guid siteId)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2200276u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : siteId=" + siteId.ToString());
		}
		if (string.IsNullOrEmpty(hiddenConstraints))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200277u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Null or empty hiddenConstraints");
			}
			return original;
		}
		HiddenConstraintsParser hiddenConstraintsParser = new HiddenConstraintsParser(hiddenConstraints);
		IDictionary<string, string> dictionary = hiddenConstraintsParser.Parse();
		if (dictionary.TryGetValue("scope", out var value))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200278u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Got parsed scope: " + value);
			}
			value = value.ToLowerInvariant();
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200280u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Creating general scope filter for scope");
			}
			TreeNode val = CreateGeneralScopeFilter(value, siteId);
			if (val == null)
			{
				return original;
			}
			AndNode val2 = new AndNode();
			((GroupNode)val2).AddNode(original);
			FilterNode val3 = new FilterNode();
			((UnaryNode)val3).Node = val;
			FilterNode val4 = val3;
			((GroupNode)val2).AddNode((TreeNode)(object)val4);
			return (TreeNode)(object)val2;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2200279u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Didn't find scope information in HiddenConstraints");
		}
		return original;
	}

	internal TreeNode CreateGeneralScopeFilter(string scopeName, Guid siteId)
	{
		SearchServiceApplication searchApp = GetSearchApp();
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(2200281u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unable to retrieve SearchServiceApplication");
			return null;
		}
		ScopeCache scopeCache = ScopeCache.GetScopeCache(searchApp);
		if (scopeCache == null)
		{
			ULS.SendTraceTag(2200282u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unable to retrieve ScopeCache");
			return null;
		}
		ScopeInformation val = FindScopeInCache(scopeName, scopeCache, siteId);
		if (val == null)
		{
			ULS.SendTraceTag(2200283u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unable to find scope in scope cache");
			return null;
		}
		TreeNode val2 = null;
		if (!string.IsNullOrWhiteSpace(val.Filter))
		{
			val2 = CreateScopeFilterFromQuery(val.Filter);
		}
		if (val2 == null)
		{
			val2 = CreateScopeFilterFromRules(scopeCache, val);
		}
		return val2;
	}

	internal TreeNode CreateScopeFilterFromRules(ScopeCache cache, ScopeInformation scopeInfo)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		ScopeCollection allScopes = cache.ScopesManager.AllScopes;
		foreach (Scope item in allScopes)
		{
			Scope val = item;
			if (val.ID == scopeInfo.ID)
			{
				ScopeFilterGenerator val2 = new ScopeFilterGenerator(val.Rules);
				return val2.CreateScopeFilter();
			}
		}
		return null;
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
			ULS.SendTraceTag(2200284u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Parsing error for filter query: " + Logs.ExceptionInfo((Exception)ex));
			return null;
		}
	}

	internal TreeNode CreateBuiltInScopeFilter(BuiltInScopeIndex idx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)idx == 0)
		{
			return CreatePeopleScope();
		}
		if ((int)idx == 1)
		{
			return CreateAllSitesScope();
		}
		return null;
	}

	internal TreeNode CreatePeopleScope()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		TokenNode node = new TokenNode("urn:content-class:spspeople");
		ScopeNode val = new ScopeNode("contentclass");
		((UnaryNode)val).Node = (TreeNode)(object)node;
		return (TreeNode)(object)val;
	}

	internal TreeNode CreateAllSitesScope()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		NotNode val = new NotNode();
		((UnaryNode)val).Node = CreatePeopleScope();
		return (TreeNode)(object)val;
	}

	public static string GetScopeInfo(string siteId)
	{
		SearchServiceApplication searchApp = GetSearchApp();
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			return "Unable to retrieve SearchServiceApplication";
		}
		ScopeCache scopeCache = ScopeCache.GetScopeCache(searchApp);
		if (scopeCache == null)
		{
			return "Unable to retrieve ScopeCache";
		}
		ScopesManager scopesManager = scopeCache.ScopesManager;
		if (scopesManager == null)
		{
			return "Unable to retrieve ScopesManager";
		}
		StringBuilder stringBuilder = new StringBuilder("ScopeCache=");
		stringBuilder.Append(ScopeCacheToString(scopeCache, siteId));
		stringBuilder.Append("\nScopesManager=");
		stringBuilder.Append(ScopesToString(scopesManager, searchApp));
		return stringBuilder.ToString();
	}

	public static SearchServiceApplication GetSearchApp()
	{
		SPServiceApplication obj = ((IEnumerable<SPServiceApplication>)SearchService.Service.SearchApplications).First();
		return (SearchServiceApplication)(object)((obj is SearchServiceApplication) ? obj : null);
	}

	internal static ScopeInformation FindScopeInCache(string scopeName, ScopeCache cache, Guid siteId)
	{
		foreach (ScopeInformation sharedScope in cache.GetSharedScopes())
		{
			if (scopeName.Equals(sharedScope.Name.ToLowerInvariant()))
			{
				return sharedScope;
			}
		}
		foreach (ScopeInformation scope in cache.GetScopes(siteId))
		{
			if (scopeName.Equals(scope.Name.ToLowerInvariant()))
			{
				return scope;
			}
		}
		return null;
	}

	public static string ScopeCacheToString(ScopeCache cache, string siteId)
	{
		if (cache == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("{SharedScopes=(");
		foreach (ScopeInformation sharedScope in cache.GetSharedScopes())
		{
			stringBuilder.Append(ScopeInformationToString(sharedScope)).Append(",");
		}
		stringBuilder.Append(")");
		if (!string.IsNullOrEmpty(siteId))
		{
			Guid guid = new Guid(siteId);
			stringBuilder.Append(",SiteScopes=(");
			foreach (ScopeInformation scope in cache.GetScopes(guid))
			{
				stringBuilder.Append(ScopeInformationToString(scope)).Append(",");
			}
			stringBuilder.Append(")");
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	public static string ScopesToString(ScopesManager scopes, SearchServiceApplication ssa)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (scopes == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("{");
		stringBuilder.Append("AllScopes=").Append(ScopeCollectionToString(scopes.AllScopes, ssa));
		stringBuilder.Append(",AllDisplayGroups=").Append(ScopeDisplayGroupCollectionToString(scopes.AllDisplayGroups));
		stringBuilder.Append(",AverageCompilationDuration=").Append(scopes.AverageCompilationDuration);
		stringBuilder.Append(",CompilationPercentComplete=").Append(scopes.CompilationPercentComplete);
		stringBuilder.Append(",CompilationScheduleType=").Append(scopes.CompilationScheduleType);
		stringBuilder.Append(",CompilationState=").Append(scopes.CompilationState);
		stringBuilder.Append(",LastCompilationTime=").Append(scopes.LastCompilationTime);
		stringBuilder.Append(",NextCompilationTime=").Append(scopes.NextCompilationTime);
		stringBuilder.Append(",ScopesNeedingCompilation=").Append(scopes.ScopesNeedingCompilation);
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	public static string ScopeDisplayGroupCollectionToString(ScopeDisplayGroupCollection coll)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		if (coll == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("Count=").Append(coll.Count).Append(",");
		foreach (ScopeDisplayGroup item in coll)
		{
			ScopeDisplayGroup val = item;
			stringBuilder.Append(ScopeDisplayGroupToString(val)).Append(",");
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ScopeName(Scope scope)
	{
		if (scope != null)
		{
			return scope.Name;
		}
		return "null";
	}

	public static string ScopeDisplayGroupItemsToString(ScopeDisplayGroup group)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (group == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		foreach (Scope item in group)
		{
			Scope scope = item;
			stringBuilder.Append(ScopeName(scope)).Append(",");
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ScopeDisplayGroupToString(ScopeDisplayGroup group)
	{
		if (group == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("Name=").Append(group.Name);
		stringBuilder.Append(",ID=").Append(group.ID);
		stringBuilder.Append(",Description=").Append(group.Description);
		stringBuilder.Append(",Count=").Append(group.Count);
		stringBuilder.Append(",Default=").Append(ScopeName(group.Default));
		stringBuilder.Append(",DisplayInAdminUI=").Append(group.DisplayInAdminUI);
		stringBuilder.Append(",Items=").Append(ScopeDisplayGroupItemsToString(group));
		stringBuilder.Append(",LastModifiedBy=").Append(group.LastModifiedBy);
		stringBuilder.Append(",LastModifiedTime=").Append(group.LastModifiedTime);
		stringBuilder.Append(",OwningSite=").Append("<Not Displayed>");
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ScopeCollectionToString(ScopeCollection coll, SearchServiceApplication ssa)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		if (coll == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("Count=").Append(coll.Count).Append(",");
		foreach (Scope item in coll)
		{
			Scope s = item;
			stringBuilder.Append(ScopeToString(s, ssa)).Append(",");
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ScopeToString(Scope s, SearchServiceApplication ssa)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (s == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("Name=").Append(s.Name);
		stringBuilder.Append(",ID=").Append(s.ID);
		stringBuilder.Append(",Description=").Append(s.Description);
		stringBuilder.Append(",AlternateResultsPage=").Append(s.AlternateResultsPage);
		stringBuilder.Append(",CanBeDeleted=").Append(s.CanBeDeleted);
		stringBuilder.Append(",CompilationState=").Append(s.CompilationState);
		stringBuilder.Append(",CompilationType=").Append(s.CompilationType);
		stringBuilder.Append(",ContainingDisplayGroups=").Append(ContainingDisplayGroupsToString(s.ContainingDisplayGroups));
		stringBuilder.Append(",DisplayInAdminUI=").Append(s.DisplayInAdminUI);
		stringBuilder.Append(",Filter=").Append(s.Filter);
		stringBuilder.Append(",LastCompilationTime=").Append(s.LastCompilationTime);
		stringBuilder.Append(",LastModifiedBy=").Append(s.LastModifiedBy);
		stringBuilder.Append(",LastModifiedTime=").Append(s.LastModifiedTime);
		stringBuilder.Append(",OwningSite=").Append("<Not Displayed>");
		stringBuilder.Append(",Rules=").Append(ScopeRuleCollectionToString(s.Rules, ssa));
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ContainingDisplayGroupsToString(ICollection coll)
	{
		if (coll == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		foreach (object item in coll)
		{
			stringBuilder.Append(item.ToString()).Append(",");
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ScopeRuleCollectionToString(ScopeRuleCollection coll, SearchServiceApplication ssa)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		if (coll == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("Count=").Append(coll.Count).Append(",");
		foreach (ScopeRule item in coll)
		{
			ScopeRule rule = item;
			stringBuilder.Append(ScopeRuleToString(rule, ssa));
			stringBuilder.Append(",");
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ScopeRuleToString(ScopeRule rule, SearchServiceApplication ssa)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (rule == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("ID=").Append(rule.ID);
		stringBuilder.Append(",FilterBehavior=").Append(rule.FilterBehavior);
		stringBuilder.Append(",RuleType=").Append(rule.RuleType);
		RuleInfo ruleInfo = GetRuleInfo(rule.ID, ssa);
		stringBuilder.Append(",RuleInfo=").Append(RuleInfoToString(ruleInfo));
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static RuleInfo GetRuleInfo(int ruleId, SearchServiceApplication ssa)
	{
		return ssa.GetRuleInfo(ruleId);
	}

	public static string RuleInfoToString(RuleInfo ruleInfo)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (ruleInfo == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("Id=").Append(ruleInfo.Id);
		stringBuilder.Append(",FilterBehavior=").Append(ruleInfo.FilterBehavior);
		stringBuilder.Append(",IsDeleted=").Append(ruleInfo.IsDeleted);
		stringBuilder.Append(",ManagedProperty=").Append(ManagedPropertyInfoToString(ruleInfo.ManagedProperty));
		stringBuilder.Append(",RuleType=").Append(ruleInfo.RuleType);
		stringBuilder.Append(",UrlRuleType=").Append(ruleInfo.UrlRuleType);
		stringBuilder.Append(",UserValue=").Append(ruleInfo.UserValue);
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ManagedPropertyInfoToString(ManagedPropertyInfo info)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (info == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("Name").Append(((BaseInfo)info).Name);
		stringBuilder.Append(",Pid").Append(info.Pid);
		stringBuilder.Append(",EnabledForScoping").Append(info.EnabledForScoping);
		stringBuilder.Append(",ManagedType").Append(info.ManagedType);
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public static string ScopeInformationToString(ScopeInformation info)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (info == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder("(");
		stringBuilder.Append("Name=").Append(info.Name);
		stringBuilder.Append(",ID=").Append(info.ID);
		stringBuilder.Append(",AlternateResultsPage=").Append(info.AlternateResultsPage);
		stringBuilder.Append(",Description=").Append(info.Description);
		stringBuilder.Append(",Filter=").Append(info.Filter);
		stringBuilder.Append(",IsReady=").Append(info.IsReady);
		stringBuilder.Append(",State=").Append(info.State);
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
