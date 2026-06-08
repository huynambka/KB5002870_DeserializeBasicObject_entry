using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.SS14ImsLookup;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Scope
{
	internal int id;

	internal string name;

	internal string description;

	internal Consumer owner;

	internal bool isHidden;

	internal bool isUndeletable;

	internal string alternateResultsPage;

	internal ScopeCompilationType compilationType;

	internal ScopeCompilationState compilationState;

	internal DateTime lastCompilationTime;

	internal DateTime lastModifiedTime;

	internal string lastModifiedBy;

	internal string filter;

	private ScopeRuleCollection rules;

	private ScopesManager scopesManager;

	private bool isPopulated;

	private bool isChanged;

	internal bool isDeleted;

	private DateTime lastRefreshTime;

	private static readonly TimeSpan GauranteedFreshInterval = new TimeSpan(0, 0, 5);

	public int ID
	{
		get
		{
			ThrowIfDeleted();
			return id;
		}
	}

	public string Name
	{
		get
		{
			ThrowIfDeleted();
			EnsurePopulated();
			return name;
		}
		set
		{
			if (value != null)
			{
				value = value.Trim();
			}
			ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
			ThrowIfDeleted();
			DataVerification.ThrowIfInvalidString(value, "Name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong | StringRestrictions.MustNotContainIllegalKeywordQueryCharacters, ScopesManager.MaxCharactersInName);
			ULS.SendTraceTag(1684878448u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting name to '{0}'", value);
			EnsurePopulated();
			if (value != name)
			{
				isChanged = true;
				name = value;
			}
		}
	}

	public string Description
	{
		get
		{
			ThrowIfDeleted();
			EnsurePopulated();
			return description;
		}
		set
		{
			ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
			ThrowIfDeleted();
			DataVerification.ThrowIfInvalidString(value, "Description", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInDescription);
			ULS.SendTraceTag(1684878449u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting descrption to '{0}'", value);
			EnsurePopulated();
			if (value != description)
			{
				isChanged = true;
				description = value;
			}
		}
	}

	public SPSite OwningSite
	{
		get
		{
			ThrowIfDeleted();
			EnsurePopulated();
			if (owner != null)
			{
				return owner.SPSite;
			}
			return null;
		}
	}

	public bool DisplayInAdminUI
	{
		get
		{
			ThrowIfDeleted();
			EnsurePopulated();
			return !isHidden;
		}
		set
		{
			ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
			ThrowIfDeleted();
			ULS.SendTraceTag(1684878450u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting hidden status to '{0}'", name, (!value).ToString(CultureInfo.InvariantCulture));
			EnsurePopulated();
			if (!value != isHidden)
			{
				isChanged = true;
				isHidden = !value;
			}
		}
	}

	public string AlternateResultsPage
	{
		get
		{
			ThrowIfDeleted();
			EnsurePopulated();
			return alternateResultsPage;
		}
		set
		{
			ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
			ThrowIfDeleted();
			if (value != null)
			{
				DataVerification.ThrowIfInvalidString(value, "AlternateResultsPage", StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInUrl);
			}
			ULS.SendTraceTag(1684878451u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting alternate results page to '{0}'", value);
			EnsurePopulated();
			if (value != alternateResultsPage)
			{
				isChanged = true;
				alternateResultsPage = value;
			}
		}
	}

	public ScopeCompilationType CompilationType
	{
		get
		{
			ThrowIfDeleted();
			EnsurePopulated();
			return compilationType;
		}
		set
		{
			ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
			ThrowIfDeleted();
			ThrowIfInvalidScopeCompilationType(value, "CompilationType");
			ULS.SendTraceTag(1684878452u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting compilation type to '{0}'", Enum.GetName(typeof(ScopeCompilationType), value));
			EnsurePopulated();
			if (value != compilationType)
			{
				isChanged = true;
				compilationType = value;
			}
		}
	}

	public ScopeCompilationState CompilationState
	{
		get
		{
			ThrowIfDeleted();
			EnsureFresh();
			return compilationState;
		}
	}

	public DateTime LastCompilationTime
	{
		get
		{
			ThrowIfDeleted();
			EnsureFresh();
			return lastCompilationTime;
		}
	}

	public DateTime LastModifiedTime
	{
		get
		{
			ThrowIfDeleted();
			EnsurePopulated();
			return lastModifiedTime;
		}
	}

	public string LastModifiedBy
	{
		get
		{
			ThrowIfDeleted();
			EnsurePopulated();
			return lastModifiedBy;
		}
	}

	public int Count
	{
		get
		{
			ThrowIfDeleted();
			return scopesManager.GetScopeRowCount(this);
		}
	}

	public ICollection ContainingDisplayGroups
	{
		get
		{
			ThrowIfDeleted();
			return scopesManager.GetContainingDisplayGroups(this);
		}
	}

	public ScopeRuleCollection Rules
	{
		get
		{
			ThrowIfDeleted();
			return rules;
		}
	}

	public string Filter
	{
		get
		{
			ThrowIfDeleted();
			return filter;
		}
		set
		{
			ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
			ThrowIfDeleted();
			DataVerification.ThrowIfInvalidString(value, "Filter", StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInFilter);
			ULS.SendTraceTag(1731748213u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting filter to '{0}'", value);
			EnsurePopulated();
			if (value != filter)
			{
				filter = value;
				isChanged = true;
			}
		}
	}

	public bool CanBeDeleted
	{
		get
		{
			if (isUndeletable || (ID >= 0 && ID <= 3))
			{
				return false;
			}
			return true;
		}
	}

	internal int RulesCount => ScopesManager.GetRulesCount(this);

	internal ScopesManager Parent => scopesManager;

	internal ScopesManager ScopesManager => scopesManager;

	internal bool IsShared => OwningSite == null;

	private string LogPrefix => $"'{scopesManager.SearchApplicationDisplayName}', scope '{Name}': ";

	internal void InternalDelete()
	{
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878453u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "deleting");
		ScopesManager.DropScope(this);
		isDeleted = true;
	}

	public void Delete()
	{
		ThrowIfNotAdmin(sspAdminAlwaysAllowed: true);
		if (!CanBeDeleted)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.CannotBeDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Scope_Name),
				name
			}));
		}
		InternalDelete();
	}

	public void Update()
	{
		ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878454u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "updating");
		if (isChanged)
		{
			ScopesManager.SetScopeInfo(this);
			isChanged = false;
		}
	}

	public Source CreateResultSource()
	{
		FederationManager federationManager = ((!(scopesManager is RemoteScopes)) ? new FederationManager(((Scopes)scopesManager).searchApplication) : new FederationManager((SearchServiceApplicationProxy)((RemoteScopes)scopesManager).scopesAdministrationProxy));
		SearchObjectOwner searchObjectOwner = (IsShared ? new SearchObjectOwner(SearchObjectLevel.Ssa) : new SearchObjectOwner(SearchObjectLevel.SPSite, OwningSite.RootWeb));
		Source source = federationManager.CreateSource(searchObjectOwner);
		ScopeFilterGenerator scopeFilterGenerator = new ScopeFilterGenerator(rules);
		string scopeQuery = scopeFilterGenerator.GetScopeQuery();
		source.Name = Name;
		source.Description = Description;
		source.ConnectionUrlTemplate = string.Empty;
		source.ProviderId = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderGuid;
		source.AuthInfo = new AuthenticationInformation(FederationAuthType.LocalNTAuth);
		if (!string.IsNullOrWhiteSpace(scopeQuery))
		{
			source.CreateQueryTransform(null, "({searchTerms}) AND (" + scopeQuery + ")");
		}
		source.Commit();
		return source;
	}

	internal IDictionary<int, ScopeRule> GetRulesInfo()
	{
		return scopesManager.GetRulesInfo(this);
	}

	internal ScopeRule GetRuleInfo(int id)
	{
		return ScopesManager.GetRuleInfo(this, id);
	}

	internal Scope(ScopesManager scopesManager, string name, string description, Uri owningSiteUrl, bool isHidden, string alternateResultsPage, ScopeCompilationType compilationType, string filter)
	{
		this.scopesManager = scopesManager;
		this.name = name;
		this.description = description;
		string asConsumerName = Consumer.GetAsConsumerName(owningSiteUrl);
		owner = this.scopesManager.Consumers[asConsumerName];
		this.isHidden = isHidden;
		this.alternateResultsPage = alternateResultsPage;
		this.compilationType = compilationType;
		lastModifiedTime = DateTime.Now.ToUniversalTime();
		lastModifiedBy = Environment.UserName;
		rules = new ScopeRuleCollection(this);
		isPopulated = true;
		this.filter = filter;
	}

	internal Scope(ScopesManager scopesManager, int id)
	{
		this.scopesManager = scopesManager;
		this.id = id;
		ScopesManager.GetScopeInfo(this);
		rules = new ScopeRuleCollection(this);
		lastRefreshTime = DateTime.Now;
		isPopulated = true;
	}

	internal void OnRulesChanged()
	{
		if (rules.Count == 0)
		{
			compilationState = ScopeCompilationState.Empty;
			return;
		}
		bool flag = false;
		foreach (ScopeRule rule in rules)
		{
			if (ScopeRuleFilterBehavior.Exclude != rule.FilterBehavior)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			compilationState = ScopeCompilationState.Invalid;
		}
		else
		{
			compilationState = ScopeCompilationState.Compiled;
		}
	}

	internal void ThrowIfNotAdmin(bool sspAdminAlwaysAllowed)
	{
		SPSite sPSite = owner.SPSite;
		try
		{
			if (sPSite == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ScopeOperationObsolete));
			}
			SiteSettings.ThrowIfUpgraded(sPSite, StringResourceManager.GetString(LocStringId.ScopeOperationObsolete));
			if (sspAdminAlwaysAllowed)
			{
				try
				{
					scopesManager.CheckSearchAdministrationRights();
					return;
				}
				catch
				{
					UserVerification.ThrowIfNotSiteAdmin(sPSite);
					return;
				}
			}
			UserVerification.ThrowIfNotSiteAdmin(sPSite);
		}
		finally
		{
			((IDisposable)sPSite)?.Dispose();
		}
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void EnsureFresh()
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

	private void Populate()
	{
		ULS.SendTraceTag(1684878455u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "populating");
		ScopesManager.GetScopeInfo(this);
		lastRefreshTime = DateTime.Now;
		isPopulated = true;
		isChanged = false;
	}

	private void Refresh()
	{
		ULS.SendTraceTag(1684878456u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "refreshing");
		ScopesManager.GetVolatileScopeInfo(this);
		lastRefreshTime = DateTime.Now;
	}

	private void ThrowIfDeleted()
	{
		if (isDeleted)
		{
			ULS.SendTraceTag(1684878457u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Using deleted object {0}", name);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Scope_Name),
				name
			}));
		}
	}

	internal static void AssertValidCompilationState(ScopeCompilationState state)
	{
	}

	internal static void AssertValidCompilationType(ScopeCompilationType type)
	{
	}

	internal static void ThrowIfInvalidScopeCompilationType(ScopeCompilationType type, string parameterName)
	{
		DataVerification.ThrowIfOutOfRange((int)type, parameterName, 0, 1);
	}
}
