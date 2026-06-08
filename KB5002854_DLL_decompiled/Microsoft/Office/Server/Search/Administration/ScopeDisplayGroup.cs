using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScopeDisplayGroup : IEnumerable
{
	internal int id;

	internal string name;

	internal string description;

	internal Consumer owner;

	internal bool isHidden;

	internal bool isUndeletable;

	internal DateTime lastModifiedTime;

	internal string lastModifiedBy;

	internal List<int> scopeIDs;

	internal int defaultScopeID;

	internal ScopesManager parentScopes;

	internal bool isDeleted;

	private bool isChanged;

	private bool isListPopulated;

	private bool isListChanged;

	public Scope this[int index]
	{
		get
		{
			ThrowIfDeleted();
			EnsureListPopulated();
			return parentScopes.AllScopes[scopeIDs[index]];
		}
	}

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
			return name;
		}
		set
		{
			if (value != null)
			{
				value = value.Trim();
			}
			ThrowIfNotAdmin();
			ThrowIfDeleted();
			DataVerification.ThrowIfInvalidString(value, "Name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInName);
			ULS.SendTraceTag(1684878194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting name to '{0}'", value);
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
			return description;
		}
		set
		{
			ThrowIfNotAdmin();
			ThrowIfDeleted();
			DataVerification.ThrowIfInvalidString(value, "Description", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInDescription);
			ULS.SendTraceTag(1684878195u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting description to '{0}'", value);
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
			return owner.SPSite;
		}
	}

	public bool DisplayInAdminUI
	{
		get
		{
			ThrowIfDeleted();
			return !isHidden;
		}
		set
		{
			ThrowIfNotAdmin();
			ThrowIfDeleted();
			ULS.SendTraceTag(1684878196u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting hidden state to '{0}'", (!value).ToString(CultureInfo.InvariantCulture));
			if (!value != isHidden)
			{
				isChanged = true;
				isHidden = !value;
			}
		}
	}

	public DateTime LastModifiedTime
	{
		get
		{
			ThrowIfDeleted();
			return lastModifiedTime;
		}
	}

	public string LastModifiedBy
	{
		get
		{
			ThrowIfDeleted();
			return lastModifiedBy;
		}
	}

	public Scope Default
	{
		get
		{
			ThrowIfDeleted();
			if (-1 == defaultScopeID)
			{
				return null;
			}
			return parentScopes.AllScopes[defaultScopeID];
		}
		set
		{
			ThrowIfNotAdmin();
			UnprotectedSetDefault(value);
		}
	}

	public int Count
	{
		get
		{
			ThrowIfDeleted();
			EnsureListPopulated();
			return scopeIDs.Count;
		}
	}

	internal bool IsUndeletable => isUndeletable;

	private string LogPrefix => $"'{parentScopes.SearchApplicationDisplayName}', scope display group '{Name}': ";

	internal void UnprotectedSetDefault(Scope scope)
	{
		DataVerification.ThrowIfNull(scope, "scope");
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878197u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "setting default scope to '{0}'", scope.Name);
		if (scope.ID != defaultScopeID)
		{
			isChanged = true;
			defaultScopeID = scope.ID;
		}
	}

	public IEnumerator GetEnumerator()
	{
		return new ScopeDisplayGroupEnumerator(this);
	}

	public void Add(Scope scope)
	{
		DataVerification.ThrowIfNull(scope, "scope");
		ThrowIfNotAdmin();
		UnprotectedAdd(scope);
	}

	internal void UnprotectedAdd(Scope scope)
	{
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878198u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "adding scope '{0}'", scope.Name);
		EnsureListPopulated();
		scopeIDs.Add(scope.ID);
		if (-1 == defaultScopeID)
		{
			defaultScopeID = scope.ID;
			isChanged = true;
		}
		isListChanged = true;
	}

	public void Clear()
	{
		ThrowIfNotAdmin();
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878199u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "clearing");
		EnsureListPopulated();
		scopeIDs.Clear();
		isListChanged = true;
	}

	public bool Contains(Scope scope)
	{
		DataVerification.ThrowIfNull(scope, "scope");
		ThrowIfDeleted();
		EnsureListPopulated();
		return scopeIDs.Contains(scope.ID);
	}

	public int IndexOf(Scope scope)
	{
		DataVerification.ThrowIfNull(scope, "scope");
		ThrowIfDeleted();
		EnsureListPopulated();
		return scopeIDs.IndexOf(scope.ID);
	}

	public void Insert(int index, Scope scope)
	{
		DataVerification.ThrowIfOutOfRange(index, "index", 0, Count);
		DataVerification.ThrowIfNull(scope, "scope");
		ThrowIfNotAdmin();
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878200u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "inserting scope '{0}' at index '{1}'", scope.Name, index.ToString(CultureInfo.InvariantCulture));
		EnsureListPopulated();
		scopeIDs.Insert(index, scope.ID);
		isListChanged = true;
	}

	public void Remove(Scope scope)
	{
		DataVerification.ThrowIfNull(scope, "scope");
		ThrowIfNotAdmin();
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878201u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "removing scope '{0}'", scope.Name);
		EnsureListPopulated();
		scopeIDs.Remove(scope.ID);
		if (scope.ID == defaultScopeID)
		{
			defaultScopeID = -1;
		}
		isListChanged = true;
	}

	public void RemoveAt(int index)
	{
		DataVerification.ThrowIfOutOfRange(index, "index", 0, Count - 1);
		ThrowIfNotAdmin();
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878202u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "removing scope at index '{0}'", index.ToString(CultureInfo.InvariantCulture));
		EnsureListPopulated();
		scopeIDs.RemoveAt(index);
		isListChanged = true;
	}

	public void Delete()
	{
		ThrowIfNotAdmin();
		if (isUndeletable)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.CannotBeDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_Name),
				name
			}));
		}
		InternalDelete();
	}

	internal void InternalDelete()
	{
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878384u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "deleting");
		parentScopes.AllDisplayGroups.Remove(this);
		parentScopes.DropDisplayGroup(this);
		isDeleted = true;
	}

	public void Update()
	{
		ThrowIfNotAdmin();
		UnprotectedUpdate();
	}

	internal void UnprotectedUpdate()
	{
		ThrowIfDeleted();
		ULS.SendTraceTag(1684878385u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "updating");
		if (isChanged)
		{
			parentScopes.SetDisplayGroupInfo(this);
			isChanged = false;
		}
		if (isListChanged)
		{
			parentScopes.SetDisplayGroupListInfo(this);
			isListChanged = false;
		}
	}

	internal ScopeDisplayGroup(ScopesManager parentScopes, string name, string description, Uri owningSiteUrl, bool isHidden, bool isUndeletable)
	{
		this.parentScopes = parentScopes;
		this.name = name;
		this.description = description;
		string asConsumerName = Consumer.GetAsConsumerName(owningSiteUrl);
		owner = this.parentScopes.Consumers[asConsumerName];
		this.isHidden = isHidden;
		this.isUndeletable = isUndeletable;
		scopeIDs = new List<int>();
		defaultScopeID = -1;
		lastModifiedTime = DateTime.Now.ToUniversalTime();
		lastModifiedBy = Environment.UserName;
	}

	internal ScopeDisplayGroup(ScopesManager parentScopes, int id)
	{
		this.parentScopes = parentScopes;
		this.id = id;
		this.parentScopes.GetDisplayGroupInfo(this);
	}

	internal IEnumerator<int> GetEnumeratorInternal()
	{
		EnsureListPopulated();
		return scopeIDs.GetEnumerator();
	}

	private void EnsureListPopulated()
	{
		if (!isListPopulated)
		{
			PopulateList();
		}
	}

	private void PopulateList()
	{
		ULS.SendTraceTag(1684878386u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "populating scope list");
		scopeIDs = parentScopes.GetDisplayGroupListInfo(this);
		isListPopulated = true;
		isListChanged = false;
	}

	private void ThrowIfNotAdmin()
	{
		SPSite sPSite = owner.SPSite;
		try
		{
			if (sPSite == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ScopeOperationObsolete));
			}
			UserVerification.ThrowIfNotSiteAdmin(sPSite);
			SiteSettings.ThrowIfUpgraded(sPSite, StringResourceManager.GetString(LocStringId.ScopeOperationObsolete));
		}
		finally
		{
			((IDisposable)sPSite)?.Dispose();
		}
	}

	private void ThrowIfDeleted()
	{
		if (isDeleted)
		{
			ULS.SendTraceTag(1684878387u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Using deleted object {0}", name);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_Name),
				name
			}));
		}
	}
}
