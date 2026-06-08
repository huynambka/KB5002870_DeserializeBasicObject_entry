using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ScopesManager
{
	internal TimeSpan averageCompilationDuration;

	internal int compilationPercentComplete;

	internal ScopesCompilationScheduleType compilationScheduleType;

	internal string customCompilationSchedule;

	internal DateTime lastCompilationTime;

	internal DateTime nextCompilationTime;

	internal ScopesCompilationState compilationState;

	internal DateTime compilationStartTime;

	internal int scopesNeedingCompilation;

	internal ScopeCollection scopes;

	internal ScopeDisplayGroupCollection displayGroups;

	protected bool isPopulated;

	protected bool isChanged;

	protected DateTime lastRefreshTime;

	protected IDictionary<string, ManagedPropertyInfo> managedPropertiesByName;

	protected IDictionary<int, ManagedPropertyInfo> managedPropertiesById;

	internal static int MaxCharactersInName = 60;

	internal static int MaxCharactersInDescription = 300;

	internal static int MaxCharactersInUrl = 2047;

	internal static int MaxCharactersInFilter = 2047;

	private static readonly TimeSpan GauranteedFreshInterval = new TimeSpan(0, 0, 2);

	public abstract ScopesCompilationScheduleType CompilationScheduleType { get; set; }

	public TimeSpan AverageCompilationDuration
	{
		get
		{
			EnsureFresh();
			return averageCompilationDuration;
		}
	}

	public DateTime LastCompilationTime
	{
		get
		{
			EnsureFresh();
			return lastCompilationTime;
		}
	}

	public DateTime NextCompilationTime
	{
		get
		{
			EnsureFresh();
			return nextCompilationTime;
		}
	}

	public ScopesCompilationState CompilationState
	{
		get
		{
			EnsureFresh();
			return compilationState;
		}
	}

	public int CompilationPercentComplete
	{
		get
		{
			EnsureFresh();
			return compilationPercentComplete;
		}
	}

	public int ScopesNeedingCompilation
	{
		get
		{
			EnsureFresh();
			return scopesNeedingCompilation;
		}
	}

	public abstract ScopeDisplayGroupCollection AllDisplayGroups { get; }

	public abstract ScopeCollection AllScopes { get; }

	internal abstract string SearchApplicationName { get; }

	internal abstract IDictionary<string, ManagedPropertyInfo> ManagedPropertiesByName { get; }

	internal abstract IDictionary<int, ManagedPropertyInfo> ManagedPropertiesById { get; }

	internal abstract string SearchApplicationDisplayName { get; }

	internal abstract ConsumerCollection Consumers { get; }

	protected abstract string LogPrefix { get; }

	public abstract void Update();

	public abstract Scope GetSharedScope(string name);

	public abstract Scope GetScope(Uri siteUrl, string name);

	public abstract IEnumerable GetScopesForSite(Uri siteUrl);

	public abstract IEnumerable GetUnusedScopesForSite(Uri siteUrl);

	public abstract ScopeDisplayGroup GetDisplayGroup(Uri siteUrl, string name);

	internal abstract ScopeDisplayGroup GetDisplayGroup(Uri siteUrl, int id);

	public abstract IEnumerable GetDisplayGroupsForSite(Uri siteUrl);

	public abstract void StartCompilation();

	public abstract IEnumerable GetSharedScopes();

	internal abstract IEnumerable<string> GetContentSourceNames();

	internal abstract int GetPropertyQueryRuleCount(PropertyQueryScopeRule scopeRule);

	internal abstract int GetUrlRuleCount(UrlScopeRule scopeRule);

	internal abstract int GetScopeRowCount(Scope scope);

	internal abstract void CheckSearchAdministrationRights();

	internal abstract int GetScopesCount();

	internal abstract int GetVisibleScopesCount();

	internal abstract void AddScope(Scope scope);

	internal abstract IDictionary<int, Scope> GetScopesInfo();

	internal abstract ICollection GetContainingDisplayGroups(Scope scope);

	internal abstract void DropScope(Scope scope);

	internal abstract void SetScopeInfo(Scope scope);

	internal abstract void GetScopeInfo(Scope scope);

	internal abstract void GetVolatileScopeInfo(Scope scope);

	internal abstract int GetRulesCount(Scope scope);

	internal abstract ScopeRule GetRuleInfo(Scope scope, int id);

	internal abstract void AddRule(ScopeRule rule);

	internal abstract IDictionary<int, ScopeRule> GetRulesInfo(Scope scope);

	internal abstract void DropRule(ScopeRule rule);

	internal abstract void SetRuleInfo(ScopeRule rule);

	internal abstract int GetDisplayGroupsCount();

	internal abstract void AddDisplayGroup(ScopeDisplayGroup displayGroup);

	internal abstract IDictionary<int, ScopeDisplayGroup> GetDisplayGroupsInfo();

	internal abstract void DropDisplayGroup(ScopeDisplayGroup displayGroup);

	internal abstract void SetDisplayGroupInfo(ScopeDisplayGroup displayGroup);

	internal abstract void SetDisplayGroupListInfo(ScopeDisplayGroup displayGroup);

	internal abstract void GetDisplayGroupInfo(ScopeDisplayGroup displayGroup);

	internal abstract List<int> GetDisplayGroupListInfo(ScopeDisplayGroup displayGroup);

	internal abstract void DeleteConsumer(Consumer consumer);

	internal abstract IList<string> GetConsumers();

	internal abstract Consumer AddConsumer(string consumerName, ConsumerCollection owningCollection);

	internal abstract IList<string> GetConsumerChanges(ref long lastChangeTimeStamp);

	internal abstract ConsumerInfo GetConsumerInformation(string consumerName);

	internal abstract IEnumerable GetScopesForConsumer(string consumerName);

	internal abstract IEnumerable GetDisplayGroupsForConsumer(string consumerName);

	internal abstract bool CheckViewRights(Scope scope);

	protected void SetDisplayGroupDetails(ScopeDisplayGroup displayGroup, DisplayGroupInfo displayGroupInfo)
	{
		if (displayGroupInfo.IsDeleted)
		{
			DeletedConcurrencyException ex = new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_Name),
				string.IsNullOrEmpty(displayGroup.Name) ? displayGroup.ID.ToString() : displayGroup.Name
			}));
			displayGroup.isDeleted = true;
			throw ex;
		}
		displayGroup.name = displayGroupInfo.Name;
		displayGroup.description = displayGroupInfo.Description;
		if (!string.IsNullOrEmpty(displayGroupInfo.ConsumerName))
		{
			SPSite asSite = Consumer.GetAsSite(displayGroupInfo.ConsumerName);
			try
			{
				displayGroupInfo.SiteUrl = ((asSite != null) ? asSite.Url : null);
			}
			finally
			{
				((IDisposable)asSite)?.Dispose();
			}
		}
		string consumerName = displayGroupInfo.ConsumerName;
		displayGroup.owner = Consumers[consumerName];
		displayGroup.isHidden = !displayGroupInfo.DisplayInAdminUI;
		displayGroup.isUndeletable = displayGroupInfo.IsUndeletable;
		displayGroup.lastModifiedBy = displayGroupInfo.LastModifiedBy;
		displayGroup.lastModifiedTime = displayGroupInfo.LastModifiedTime;
		displayGroup.defaultScopeID = displayGroupInfo.DefaultScopeID;
	}

	protected ScopeRule ConstructRuleFromRuleInfo(Scope scope, RuleInfo ruleInfo, int ruleId)
	{
		if (ruleInfo.IsDeleted)
		{
			throw new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ScopeRule_Name),
				ruleId.ToString(CultureInfo.CurrentCulture)
			}));
		}
		ScopeRule scopeRule = null;
		scopeRule = ruleInfo.RuleType switch
		{
			ScopeRuleType.AllContent => new AllContentScopeRule(scope), 
			ScopeRuleType.Url => new UrlScopeRule(scope, ruleInfo.FilterBehavior, ruleInfo.UrlRuleType, ruleInfo.UserValue), 
			ScopeRuleType.PropertyQuery => new PropertyQueryScopeRule(scope, ruleInfo.FilterBehavior, ruleInfo.ManagedProperty, ruleInfo.UserValue), 
			_ => throw new ArgumentOutOfRangeException("ScopeRuleType", StringResourceManager.GetString(LocStringId.CorruptDatabaseMessage)), 
		};
		scopeRule.id = ruleInfo.Id;
		scopeRule.isBacked = true;
		return scopeRule;
	}

	protected IDictionary<int, ScopeRule> GetRulesInfo(Scope scope, List<RuleInfo> ruleInfos, int statusCode)
	{
		if (statusCode != 0)
		{
			DeletedConcurrencyException ex = new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Scope_Name),
				string.IsNullOrEmpty(scope.Name) ? scope.ID.ToString() : scope.Name
			}));
			scope.isDeleted = true;
			throw ex;
		}
		Dictionary<int, ScopeRule> dictionary = new Dictionary<int, ScopeRule>();
		foreach (RuleInfo ruleInfo in ruleInfos)
		{
			ScopeRule scopeRule = null;
			scopeRule = ruleInfo.RuleType switch
			{
				ScopeRuleType.AllContent => new AllContentScopeRule(scope), 
				ScopeRuleType.Url => new UrlScopeRule(scope, ruleInfo.FilterBehavior, ruleInfo.UrlRuleType, ruleInfo.UserValue), 
				ScopeRuleType.PropertyQuery => new PropertyQueryScopeRule(scope, ruleInfo.FilterBehavior, ruleInfo.ManagedProperty, ruleInfo.UserValue), 
				_ => throw new ArgumentOutOfRangeException("ScopeRuleType", StringResourceManager.GetString(LocStringId.CorruptDatabaseMessage)), 
			};
			scopeRule.id = ruleInfo.Id;
			scopeRule.isBacked = true;
			dictionary.Add(scopeRule.id, scopeRule);
		}
		return dictionary;
	}

	protected IEnumerable PruneScopeList(List<ScopeInfo> scopeInfos)
	{
		foreach (ScopeInfo scopeInfo in scopeInfos)
		{
			if (AllScopes.scopes.ContainsKey(scopeInfo.Id))
			{
				yield return AllScopes.scopes[scopeInfo.Id];
				continue;
			}
			Scope scope = ConstructScopeFromScopeInfo(scopeInfo);
			AllScopes.scopes.Add(scope.ID, scope);
			yield return scope;
		}
	}

	protected Scope ConstructScopeFromScopeInfo(ScopeInfo scopeInfo)
	{
		Scope scope = new Scope(this, scopeInfo.Name, scopeInfo.Description, (!string.IsNullOrEmpty(scopeInfo.SiteUrl)) ? new Uri(scopeInfo.SiteUrl) : null, !scopeInfo.DisplayInAdminUI, scopeInfo.AlternateResultsPage, scopeInfo.CompilationType, scopeInfo.Filter);
		scope.id = scopeInfo.Id;
		scope.compilationState = scopeInfo.CompilationState;
		scope.lastCompilationTime = scopeInfo.LastCompilationTime;
		scope.lastModifiedTime = scopeInfo.LastModifiedTime;
		scope.lastModifiedBy = scopeInfo.LastModifiedBy;
		return scope;
	}

	protected void SetScopeInfoOnScope(Scope scope, ScopeInfo scopeInfo)
	{
		if (scopeInfo.IsDeleted)
		{
			DeletedConcurrencyException ex = new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Scope_Name),
				string.IsNullOrEmpty(scope.Name) ? scope.ID.ToString() : scope.Name
			}));
			scope.isDeleted = true;
			throw ex;
		}
		scope.name = scopeInfo.Name;
		string consumerName = scopeInfo.ConsumerName;
		if (!string.IsNullOrEmpty(scopeInfo.ConsumerName))
		{
			SPSite asSite = Consumer.GetAsSite(scopeInfo.ConsumerName);
			try
			{
				scopeInfo.SiteUrl = ((asSite != null) ? asSite.Url : null);
			}
			finally
			{
				((IDisposable)asSite)?.Dispose();
			}
		}
		scope.owner = Consumers[consumerName];
		scope.isHidden = !scopeInfo.DisplayInAdminUI;
		scope.alternateResultsPage = scopeInfo.AlternateResultsPage;
		scope.compilationType = scopeInfo.CompilationType;
		scope.compilationState = scopeInfo.CompilationState;
		if (scopeInfo.LastCompilationTime > DateTime.MinValue)
		{
			scope.lastCompilationTime = scopeInfo.LastCompilationTime;
		}
		scope.lastModifiedTime = scopeInfo.LastModifiedTime;
		scope.lastModifiedBy = scopeInfo.LastModifiedBy;
		scope.description = scopeInfo.Description;
		scope.filter = scopeInfo.Filter;
	}

	protected ScopeDisplayGroup ConstructDisplayGroupFromInfo(DisplayGroupInfo displayGroupInfo)
	{
		ScopeDisplayGroup scopeDisplayGroup = new ScopeDisplayGroup(this, displayGroupInfo.Name, displayGroupInfo.Description, (!string.IsNullOrEmpty(displayGroupInfo.SiteUrl)) ? new Uri(displayGroupInfo.SiteUrl) : null, !displayGroupInfo.DisplayInAdminUI, displayGroupInfo.IsUndeletable);
		scopeDisplayGroup.id = displayGroupInfo.Id;
		scopeDisplayGroup.defaultScopeID = displayGroupInfo.DefaultScopeID;
		scopeDisplayGroup.lastModifiedTime = displayGroupInfo.LastModifiedTime;
		scopeDisplayGroup.lastModifiedBy = displayGroupInfo.LastModifiedBy;
		return scopeDisplayGroup;
	}

	protected IEnumerable PruneDisplayGroupList(List<DisplayGroupInfo> displayGroupInfos)
	{
		foreach (DisplayGroupInfo displayGroupInfo in displayGroupInfos)
		{
			if (AllDisplayGroups.displayGroups.ContainsKey(displayGroupInfo.Id))
			{
				yield return AllDisplayGroups[displayGroupInfo.Id];
				continue;
			}
			ScopeDisplayGroup group = ConstructDisplayGroupFromInfo(displayGroupInfo);
			AllDisplayGroups.displayGroups.Add(group.ID, group);
			yield return group;
		}
	}

	protected void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	protected void EnsureFresh()
	{
		if (!isPopulated)
		{
			Populate();
		}
		else if ((DateTime.Now - lastRefreshTime).CompareTo(GauranteedFreshInterval) > 0)
		{
			Refresh();
		}
	}

	protected void InitializeDetails(ScopesManagerInfo scopesManagerInfo)
	{
		ULS.SendTraceTag(1684878648u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "populating");
		averageCompilationDuration = scopesManagerInfo.AverageCompilationDuration;
		compilationPercentComplete = scopesManagerInfo.CompilationPercentComplete;
		compilationScheduleType = scopesManagerInfo.CompilationScheduleType;
		compilationStartTime = scopesManagerInfo.CompilationStartTime;
		compilationState = scopesManagerInfo.CompilationState;
		customCompilationSchedule = scopesManagerInfo.CustomCompilationSchedule;
		lastCompilationTime = scopesManagerInfo.LastCompilationTime;
		nextCompilationTime = scopesManagerInfo.NextCompilationTime;
		scopesNeedingCompilation = scopesManagerInfo.ScopesNeedingCompilation;
		lastRefreshTime = DateTime.Now;
		isPopulated = true;
		isChanged = false;
	}

	protected void InitializeVolatileDetails(VolatileScopesManagerInfo volatileScopesManagerInfo)
	{
		ULS.SendTraceTag(1684878649u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "refreshing");
		averageCompilationDuration = volatileScopesManagerInfo.AverageCompilationDuration;
		compilationPercentComplete = volatileScopesManagerInfo.CompilationPercentComplete;
		compilationStartTime = volatileScopesManagerInfo.CompilationStartTime;
		compilationState = volatileScopesManagerInfo.CompilationState;
		lastCompilationTime = volatileScopesManagerInfo.LastCompilationTime;
		nextCompilationTime = volatileScopesManagerInfo.NextCompilationTime;
		scopesNeedingCompilation = volatileScopesManagerInfo.ScopesNeedingCompilation;
		lastRefreshTime = DateTime.Now;
	}

	internal virtual void OnConsumerAdded(Consumer consumer)
	{
		ULS.SendTraceTag(1684878689u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "adding OOB consumer objects for consumer '{0}'", "<PII consumer.Name>");
		Scope scope = null;
		Scope scope2 = null;
		try
		{
			scope = AllScopes[1];
			scope2 = AllScopes[0];
		}
		catch (KeyNotFoundException)
		{
			ULS.SendTraceTag(1684878690u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, LogPrefix + "out-of-box scopes 'All Content' and/or 'People' are missing.");
		}
		Uri url = consumer.Url;
		ScopeDisplayGroup scopeDisplayGroup = AllDisplayGroups.UnprotectedCreate(StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_SearchDropdown_Name), StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_SearchDropdown_Description), url, displayInAdminUI: true, isUndeletable: true);
		if (scope != null)
		{
			scopeDisplayGroup.UnprotectedAdd(scope);
			scopeDisplayGroup.UnprotectedSetDefault(scope);
		}
		if (scope2 != null)
		{
			scopeDisplayGroup.UnprotectedAdd(scope2);
		}
		scopeDisplayGroup.UnprotectedUpdate();
		ScopeDisplayGroup scopeDisplayGroup2 = AllDisplayGroups.UnprotectedCreate(StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_AdvancedSearch_Name), StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_AdvancedSearch_Description), url, displayInAdminUI: true, isUndeletable: true);
		if (scope != null)
		{
			scopeDisplayGroup2.UnprotectedAdd(scope);
			scopeDisplayGroup2.UnprotectedSetDefault(scope);
			scopeDisplayGroup2.UnprotectedUpdate();
		}
		AllDisplayGroups.UnprotectedCreate(StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_SiteDirectories_Name), StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_SiteDirectories_Description), url, displayInAdminUI: false, isUndeletable: true);
	}

	internal virtual void OnConsumerDeleted(Consumer consumer)
	{
	}

	internal virtual void PopulateScopeInfoUrls(List<ScopeInfo> scopeInfoList)
	{
		foreach (ScopeInfo scopeInfo in scopeInfoList)
		{
			if (!string.IsNullOrEmpty(scopeInfo.ConsumerName))
			{
				SPSite asSite = Consumer.GetAsSite(scopeInfo.ConsumerName);
				try
				{
					scopeInfo.SiteUrl = ((asSite != null) ? asSite.Url : null);
				}
				finally
				{
					((IDisposable)asSite)?.Dispose();
				}
			}
		}
	}

	internal virtual void PopulateDisplayGroupInfoUrls(List<DisplayGroupInfo> displayGroupInfoList)
	{
		foreach (DisplayGroupInfo displayGroupInfo in displayGroupInfoList)
		{
			if (!string.IsNullOrEmpty(displayGroupInfo.ConsumerName))
			{
				SPSite asSite = Consumer.GetAsSite(displayGroupInfo.ConsumerName);
				try
				{
					displayGroupInfo.SiteUrl = ((asSite != null) ? asSite.Url : null);
				}
				finally
				{
					((IDisposable)asSite)?.Dispose();
				}
			}
		}
	}

	protected virtual void Populate()
	{
	}

	protected virtual void Refresh()
	{
	}

	internal static void AssertValidCompilationScheduleType(ScopesCompilationScheduleType type)
	{
	}

	internal static void ThrowIfInvalidScopesCompilationScheduleType(ScopesCompilationScheduleType type, string parameterName)
	{
		DataVerification.ThrowIfOutOfRange((int)type, parameterName, 0, 2);
	}

	internal static void AssertValidCompilationState(ScopesCompilationState state)
	{
	}

	internal static string EncodeForUseAsQueryLiteral(string s)
	{
		return s.Replace("'", "''");
	}
}
