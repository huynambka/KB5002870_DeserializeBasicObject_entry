using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RemoteScopes : ScopesManager
{
	internal ISearchServiceApplication scopesAdministrationProxy;

	internal SearchObjectOwner searchObjectOwner;

	private ConsumerCollection consumers;

	private string searchApplicationDisplayName;

	private string searchApplicationName;

	protected override string LogPrefix => $"'{SearchApplicationDisplayName}', scopes manager: ";

	public override ScopesCompilationScheduleType CompilationScheduleType
	{
		get
		{
			EnsurePopulated();
			return compilationScheduleType;
		}
		set
		{
			CheckSearchAdministrationRights();
			ScopesManager.ThrowIfInvalidScopesCompilationScheduleType(value, "CompilationScheduleType");
			ULS.SendTraceTag(1684878445u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting compilation type to '{0}'", Enum.GetName(typeof(ScopesCompilationScheduleType), value));
			EnsurePopulated();
			if (value != compilationScheduleType)
			{
				isChanged = true;
				compilationScheduleType = value;
			}
		}
	}

	public override ScopeDisplayGroupCollection AllDisplayGroups => displayGroups;

	public override ScopeCollection AllScopes => scopes;

	internal override IDictionary<string, ManagedPropertyInfo> ManagedPropertiesByName
	{
		get
		{
			EnsureProperties();
			return managedPropertiesByName;
		}
	}

	internal override IDictionary<int, ManagedPropertyInfo> ManagedPropertiesById
	{
		get
		{
			EnsureProperties();
			return managedPropertiesById;
		}
	}

	internal override ConsumerCollection Consumers
	{
		get
		{
			if (consumers == null)
			{
				consumers = new ConsumerCollection(this);
			}
			return consumers;
		}
	}

	internal override string SearchApplicationDisplayName
	{
		get
		{
			if (searchApplicationDisplayName == null)
			{
				searchApplicationDisplayName = ((SPPersistedObject)(SearchServiceApplicationProxy)scopesAdministrationProxy).Name;
			}
			return searchApplicationDisplayName;
		}
	}

	internal override string SearchApplicationName
	{
		get
		{
			if (searchApplicationName == null)
			{
				searchApplicationName = ((SPPersistedObject)(SearchServiceApplicationProxy)scopesAdministrationProxy).Name;
			}
			return searchApplicationName;
		}
	}

	public RemoteScopes(SPServiceContext serviceContext)
	{
		DataVerification.ThrowIfNull(serviceContext, "serviceContext");
		Initialize(serviceContext);
	}

	public RemoteScopes(SPServiceContext serviceContext, SearchObjectOwner owner)
		: this(serviceContext)
	{
		searchObjectOwner = owner;
	}

	internal override void OnConsumerDeleted(Consumer consumer)
	{
		base.OnConsumerDeleted(consumer);
	}

	private void Initialize(SPServiceContext serviceContext)
	{
		try
		{
			scopesAdministrationProxy = serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
			if (scopesAdministrationProxy == null)
			{
				throw new SearchServiceNotFoundException();
			}
			scopes = new ScopeCollection(this);
			displayGroups = new ScopeDisplayGroupCollection(this);
		}
		catch (Exception ex)
		{
			if (scopesAdministrationProxy != null)
			{
				ULS.SendTraceTag(1684878444u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, LogPrefix + "could not create due to exception in constructor: " + ex.Message);
			}
			throw;
		}
	}

	protected override void Populate()
	{
		InitializeDetails(scopesAdministrationProxy.GetScopesManagerInfo());
	}

	protected override void Refresh()
	{
		InitializeVolatileDetails(scopesAdministrationProxy.GetVolatileScopesManagerInfo());
	}

	private void EnsureProperties()
	{
		if (managedPropertiesById != null)
		{
			return;
		}
		managedPropertiesById = new Dictionary<int, ManagedPropertyInfo>();
		managedPropertiesByName = new Dictionary<string, ManagedPropertyInfo>();
		foreach (ManagedPropertyInfo managedProperty in scopesAdministrationProxy.GetManagedProperties(null, 0, searchObjectOwner))
		{
			IDictionary<int, ManagedPropertyInfo> dictionary = managedPropertiesById;
			int pid = managedProperty.Pid;
			ManagedPropertyInfo value = (managedPropertiesByName[managedProperty.Name] = managedProperty);
			dictionary[pid] = value;
		}
	}

	public override void Update()
	{
		CheckSearchAdministrationRights();
		ULS.SendTraceTag(1684878446u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "updating");
		if (isChanged)
		{
			ScopesManagerInfo scopesManagerInfo = new ScopesManagerInfo();
			scopesManagerInfo.CompilationScheduleType = compilationScheduleType;
			scopesManagerInfo.CustomCompilationSchedule = customCompilationSchedule;
			scopesAdministrationProxy.SetScopesManagerInfo(scopesManagerInfo);
			isChanged = false;
		}
	}

	public override Scope GetSharedScope(string name)
	{
		DataVerification.ThrowIfInvalidString(name, "name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInName);
		int scopeIDFromName = scopesAdministrationProxy.GetScopeIDFromName("shared", name);
		return AllScopes[scopeIDFromName];
	}

	public override Scope GetScope(Uri siteUrl, string name)
	{
		DataVerification.ThrowIfInvalidString(name, "name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInName);
		string asConsumerName = Consumer.GetAsConsumerName(siteUrl);
		EnsureConsumerRegistered(asConsumerName);
		int scopeIDFromName = scopesAdministrationProxy.GetScopeIDFromName(asConsumerName, name);
		return AllScopes[scopeIDFromName];
	}

	public override IEnumerable GetSharedScopes()
	{
		List<ScopeInfo> scopesForConsumer = scopesAdministrationProxy.GetScopesForConsumer("shared");
		PopulateScopeInfoUrls(scopesForConsumer);
		return PruneScopeList(scopesForConsumer);
	}

	internal override IEnumerable GetScopesForConsumer(string consumerName)
	{
		List<ScopeInfo> scopesForConsumer = scopesAdministrationProxy.GetScopesForConsumer(consumerName);
		PopulateScopeInfoUrls(scopesForConsumer);
		return PruneScopeList(scopesForConsumer);
	}

	public override IEnumerable GetScopesForSite(Uri siteUrl)
	{
		string asConsumerName = Consumer.GetAsConsumerName(siteUrl);
		EnsureConsumerRegistered(asConsumerName);
		return GetScopesForConsumer(asConsumerName);
	}

	public override IEnumerable GetUnusedScopesForSite(Uri siteUrl)
	{
		string asConsumerName = Consumer.GetAsConsumerName(siteUrl);
		EnsureConsumerRegistered(asConsumerName);
		List<ScopeInfo> unusedScopesForConsumer = scopesAdministrationProxy.GetUnusedScopesForConsumer(asConsumerName);
		PopulateScopeInfoUrls(unusedScopesForConsumer);
		return PruneScopeList(unusedScopesForConsumer);
	}

	public override ScopeDisplayGroup GetDisplayGroup(Uri siteUrl, string name)
	{
		DataVerification.ThrowIfInvalidString(name, "name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInName);
		string asConsumerName = Consumer.GetAsConsumerName(siteUrl);
		EnsureConsumerRegistered(asConsumerName);
		int displayGroupIDFromName = scopesAdministrationProxy.GetDisplayGroupIDFromName(asConsumerName, name);
		return AllDisplayGroups[displayGroupIDFromName];
	}

	internal override ScopeDisplayGroup GetDisplayGroup(Uri siteUrl, int id)
	{
		string asConsumerName = Consumer.GetAsConsumerName(siteUrl);
		EnsureConsumerRegistered(asConsumerName);
		ScopeDisplayGroup scopeDisplayGroup = AllDisplayGroups[id];
		if (scopeDisplayGroup == null)
		{
			ULS.SendTraceTag(1885202u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Could not find group with ID '{0}'", id);
			return null;
		}
		if (scopeDisplayGroup.owner == null)
		{
			ULS.SendTraceTag(1885203u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Group with ID '{0}' does not have a owner", id);
			return null;
		}
		if (scopeDisplayGroup.owner.Name == asConsumerName)
		{
			ULS.SendTraceTag(1885204u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Found group '{0}' with ID '{1}' for consumer '{2}'.", scopeDisplayGroup.Name, id, scopeDisplayGroup.owner.Name);
			return scopeDisplayGroup;
		}
		return null;
	}

	internal override IEnumerable GetDisplayGroupsForConsumer(string consumerName)
	{
		List<DisplayGroupInfo> displayGroupsForConsumer = scopesAdministrationProxy.GetDisplayGroupsForConsumer(consumerName);
		PopulateDisplayGroupInfoUrls(displayGroupsForConsumer);
		return PruneDisplayGroupList(displayGroupsForConsumer);
	}

	internal override bool CheckViewRights(Scope scope)
	{
		if (scope == null || SPContext.Current == null || SPContext.Current.Site == null)
		{
			return true;
		}
		string text = SPContext.Current.Site.ID.ToString("D");
		if (scope.owner == null)
		{
			ULS.SendTraceTag(2389261u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Scope with ID '{0}' does not have a owner", scope.ID);
			return true;
		}
		if (scope.owner.Name == text || scope.owner.Name == "shared")
		{
			ULS.SendTraceTag(2389262u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Found scope '{0}' with ID '{1}' for consumer '{2}'.", scope.Name, scope.ID, scope.owner.Name);
			return true;
		}
		return false;
	}

	public override IEnumerable GetDisplayGroupsForSite(Uri siteUrl)
	{
		string asConsumerName = Consumer.GetAsConsumerName(siteUrl);
		EnsureConsumerRegistered(asConsumerName);
		return GetDisplayGroupsForConsumer(asConsumerName);
	}

	public override void StartCompilation()
	{
		CheckSearchAdministrationRights();
		ULS.SendTraceTag(1684878447u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "starting scope compilation");
		scopesAdministrationProxy.StartScopesCompilation();
	}

	internal override IEnumerable<string> GetContentSourceNames()
	{
		return scopesAdministrationProxy.GetContentSourceNames();
	}

	internal override int GetScopesCount()
	{
		return scopesAdministrationProxy.GetScopesCount();
	}

	internal override int GetVisibleScopesCount()
	{
		return scopesAdministrationProxy.GetVisibleScopesCount();
	}

	internal override void AddScope(Scope scope)
	{
		int statusCode;
		int id = scopesAdministrationProxy.AddScope(new ScopeInfo(scope), out statusCode);
		switch (statusCode)
		{
		case 1:
			throw new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.SiteCollection_Name),
				(scope.owner != null) ? scope.owner.Name : string.Empty
			}));
		case 2627:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DuplicateNameException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.A_Scope_Name),
				scope.Name
			}));
		default:
			throw new ArgumentException(scope.Name);
		case 0:
			scope.id = id;
			break;
		}
	}

	internal override IDictionary<int, Scope> GetScopesInfo()
	{
		Dictionary<int, Scope> dictionary = new Dictionary<int, Scope>();
		List<ScopeInfo> scopesInfo = scopesAdministrationProxy.GetScopesInfo();
		PopulateScopeInfoUrls(scopesInfo);
		foreach (ScopeInfo item in scopesInfo)
		{
			Scope scope = ConstructScopeFromScopeInfo(item);
			dictionary.Add(scope.ID, scope);
		}
		return dictionary;
	}

	internal override ICollection GetContainingDisplayGroups(Scope scope)
	{
		List<int> containingDisplayGroups = scopesAdministrationProxy.GetContainingDisplayGroups(scope.ID);
		List<ScopeDisplayGroup> list = new List<ScopeDisplayGroup>();
		foreach (int item in containingDisplayGroups)
		{
			list.Add(AllDisplayGroups[item]);
		}
		return list;
	}

	internal override void DropScope(Scope scope)
	{
		AllDisplayGroups.RemoveScope(scope);
		AllScopes.Remove(scope);
		scopesAdministrationProxy.DropScope(scope.ID);
	}

	internal override void SetScopeInfo(Scope scope)
	{
		scopesAdministrationProxy.SetScopeInfo(new ScopeInfo(scope));
	}

	internal override void GetScopeInfo(Scope scope)
	{
		ScopeInfo scopeInfo = scopesAdministrationProxy.GetScopeInfo(scope.ID);
		SetScopeInfoOnScope(scope, scopeInfo);
	}

	internal override void GetVolatileScopeInfo(Scope scope)
	{
		ScopeInfo volatileScopeInfo = scopesAdministrationProxy.GetVolatileScopeInfo(scope.ID);
		if (volatileScopeInfo.IsDeleted)
		{
			DeletedConcurrencyException ex = new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Scope_Name),
				string.IsNullOrEmpty(scope.Name) ? scope.ID.ToString() : scope.Name
			}));
			scope.isDeleted = true;
			throw ex;
		}
		scope.compilationState = volatileScopeInfo.CompilationState;
		if (volatileScopeInfo.LastCompilationTime > DateTime.MinValue)
		{
			scope.lastCompilationTime = volatileScopeInfo.LastCompilationTime;
		}
	}

	internal override int GetRulesCount(Scope scope)
	{
		int statusCode;
		int rulesCount = scopesAdministrationProxy.GetRulesCount(scope.ID, out statusCode);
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
		return rulesCount;
	}

	internal override ScopeRule GetRuleInfo(Scope scope, int id)
	{
		int statusCode;
		List<RuleInfo> rulesInfo = scopesAdministrationProxy.GetRulesInfo(scope.ID, out statusCode);
		if (rulesInfo != null)
		{
			foreach (RuleInfo item in rulesInfo)
			{
				if (item != null && item.Id == id)
				{
					return ConstructRuleFromRuleInfo(scope, item, id);
				}
			}
		}
		return null;
	}

	internal override void AddRule(ScopeRule rule)
	{
		rule.id = scopesAdministrationProxy.AddRule(new RuleInfo(rule), rule.Scope.ID);
		rule.isBacked = true;
	}

	internal override IDictionary<int, ScopeRule> GetRulesInfo(Scope scope)
	{
		int statusCode;
		List<RuleInfo> rulesInfo = scopesAdministrationProxy.GetRulesInfo(scope.ID, out statusCode);
		return GetRulesInfo(scope, rulesInfo, statusCode);
	}

	internal override void DropRule(ScopeRule rule)
	{
		scopesAdministrationProxy.DropRule(rule.ID);
	}

	internal override void SetRuleInfo(ScopeRule rule)
	{
		RuleInfo ruleInfo = new RuleInfo(rule);
		scopesAdministrationProxy.SetRuleInfo(ruleInfo);
	}

	internal override int GetDisplayGroupsCount()
	{
		return scopesAdministrationProxy.GetDisplayGroupsCount();
	}

	internal override void AddDisplayGroup(ScopeDisplayGroup displayGroup)
	{
		DisplayGroupInfo displayGroupInfo = new DisplayGroupInfo(displayGroup);
		int statusCode;
		int id = scopesAdministrationProxy.AddDisplayGroup(displayGroupInfo, out statusCode);
		switch (statusCode)
		{
		case 1:
		{
			DeletedConcurrencyException ex = new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.SiteCollection_Name),
				displayGroup.owner.Name
			}));
			displayGroup.isDeleted = true;
			throw ex;
		}
		case 2627:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DuplicateNameException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.A_ScopeDisplayGroup_Name),
				displayGroup.Name
			}));
		default:
			throw new ArgumentException(displayGroup.owner.Name);
		case 0:
			displayGroup.id = id;
			break;
		}
	}

	internal override IDictionary<int, ScopeDisplayGroup> GetDisplayGroupsInfo()
	{
		Dictionary<int, ScopeDisplayGroup> dictionary = new Dictionary<int, ScopeDisplayGroup>();
		List<DisplayGroupInfo> displayGroupsInfo = scopesAdministrationProxy.GetDisplayGroupsInfo();
		PopulateDisplayGroupInfoUrls(displayGroupsInfo);
		foreach (DisplayGroupInfo item in displayGroupsInfo)
		{
			ScopeDisplayGroup scopeDisplayGroup = ConstructDisplayGroupFromInfo(item);
			dictionary.Add(scopeDisplayGroup.ID, scopeDisplayGroup);
		}
		return dictionary;
	}

	internal override void DropDisplayGroup(ScopeDisplayGroup displayGroup)
	{
		scopesAdministrationProxy.DropDisplayGroup(displayGroup.ID);
	}

	internal override void SetDisplayGroupInfo(ScopeDisplayGroup displayGroup)
	{
		scopesAdministrationProxy.SetDisplayGroupInfo(new DisplayGroupInfo(displayGroup));
	}

	internal override void SetDisplayGroupListInfo(ScopeDisplayGroup displayGroup)
	{
		scopesAdministrationProxy.SetDisplayGroupListInfo(displayGroup.ID, displayGroup.scopeIDs);
	}

	internal override void GetDisplayGroupInfo(ScopeDisplayGroup displayGroup)
	{
		DisplayGroupInfo displayGroupInfo = scopesAdministrationProxy.GetDisplayGroupInfo(displayGroup.ID);
		SetDisplayGroupDetails(displayGroup, displayGroupInfo);
	}

	internal override List<int> GetDisplayGroupListInfo(ScopeDisplayGroup displayGroup)
	{
		return scopesAdministrationProxy.GetDisplayGroupListInfo(displayGroup.ID);
	}

	internal override void DeleteConsumer(Consumer consumer)
	{
		scopesAdministrationProxy.DeleteConsumer(consumer.Name);
	}

	internal override IList<string> GetConsumers()
	{
		return scopesAdministrationProxy.GetConsumers();
	}

	internal override Consumer AddConsumer(string consumerName, ConsumerCollection owningCollection)
	{
		int num = scopesAdministrationProxy.AddConsumer(consumerName);
		Consumer consumer = null;
		try
		{
			consumer = new Consumer(consumerName, owningCollection, this);
			if (num != 1)
			{
				OnConsumerAdded(consumer);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731343159u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "could not AddConsumer name: {0} due to exception: {1}", consumerName, ex.GetType());
			consumer?.Delete();
			throw;
		}
		return consumer;
	}

	private void EnsureConsumerRegistered(string consumerName)
	{
		Consumers.EnsureRegistered(consumerName);
	}

	internal override void CheckSearchAdministrationRights()
	{
	}

	internal override int GetScopeRowCount(Scope scope)
	{
		SPSite owningSite = scope.OwningSite;
		try
		{
			return scopesAdministrationProxy.GetScopeRowCount(scope.Name, (owningSite != null) ? owningSite.ID : Guid.Empty);
		}
		finally
		{
			((IDisposable)owningSite)?.Dispose();
		}
	}

	internal override int GetUrlRuleCount(UrlScopeRule scopeRule)
	{
		return scopesAdministrationProxy.GetUrlRuleCount(scopeRule.MatchingString);
	}

	internal override int GetPropertyQueryRuleCount(PropertyQueryScopeRule scopeRule)
	{
		return scopesAdministrationProxy.GetPropertyQueryRuleCount(scopeRule.Property.Name, scopeRule.Value);
	}

	internal override IList<string> GetConsumerChanges(ref long lastChangeTimeStamp)
	{
		return scopesAdministrationProxy.GetChangedConsumers(ref lastChangeTimeStamp);
	}

	internal override ConsumerInfo GetConsumerInformation(string consumerName)
	{
		return scopesAdministrationProxy.GetConsumerInformation(consumerName);
	}
}
