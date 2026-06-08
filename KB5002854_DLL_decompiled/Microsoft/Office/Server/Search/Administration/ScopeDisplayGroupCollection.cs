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
public sealed class ScopeDisplayGroupCollection : IEnumerable
{
	internal IDictionary<int, ScopeDisplayGroup> displayGroups;

	private ScopesManager parentScopes;

	private bool isPopulated;

	public ScopeDisplayGroup this[int id]
	{
		get
		{
			if (displayGroups.ContainsKey(id))
			{
				return displayGroups[id];
			}
			ScopeDisplayGroup scopeDisplayGroup;
			try
			{
				scopeDisplayGroup = new ScopeDisplayGroup(parentScopes, id);
			}
			catch (DeletedConcurrencyException)
			{
				throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_Name),
					id.ToString(CultureInfo.CurrentCulture)
				}));
			}
			displayGroups.Add(scopeDisplayGroup.ID, scopeDisplayGroup);
			return scopeDisplayGroup;
		}
	}

	public int Count
	{
		get
		{
			if (!isPopulated)
			{
				return parentScopes.GetDisplayGroupsCount();
			}
			return displayGroups.Count;
		}
	}

	private string LogPrefix => $"'{parentScopes.SearchApplicationDisplayName}', all display groups: ";

	public ScopeDisplayGroup Create(string name, string description, Uri owningSiteUrl, bool displayInAdminUI)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (name != null)
		{
			name = name.Trim();
		}
		DataVerification.ThrowIfInvalidString(name, "name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInName);
		DataVerification.ThrowIfInvalidString(description, "description", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInDescription);
		DataVerification.ThrowIfNull(owningSiteUrl, "owningSiteUrl");
		SPSite val = new SPSite(owningSiteUrl.ToString());
		try
		{
			UserVerification.ThrowIfNotSiteAdmin(val);
			SiteSettings.ThrowIfUpgraded(val, StringResourceManager.GetString(LocStringId.ScopeOperationObsolete));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return UnprotectedCreate(name, description, owningSiteUrl, displayInAdminUI, isUndeletable: false);
	}

	internal ScopeDisplayGroup UnprotectedCreate(string name, string description, Uri owningSiteUrl, bool displayInAdminUI, bool isUndeletable)
	{
		ULS.SendTraceTag(1684878388u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "creating new group '{0}'", name);
		ScopeDisplayGroup scopeDisplayGroup = new ScopeDisplayGroup(parentScopes, name, description, owningSiteUrl, !displayInAdminUI, isUndeletable);
		parentScopes.AddDisplayGroup(scopeDisplayGroup);
		displayGroups.Add(scopeDisplayGroup.id, scopeDisplayGroup);
		return scopeDisplayGroup;
	}

	public IEnumerator GetEnumerator()
	{
		return new ScopeDisplayGroupsEnumerator(this);
	}

	internal ScopeDisplayGroupCollection(ScopesManager parentScopes)
	{
		this.parentScopes = parentScopes;
		displayGroups = new Dictionary<int, ScopeDisplayGroup>();
	}

	internal IEnumerator<KeyValuePair<int, ScopeDisplayGroup>> GetEnumeratorInternal()
	{
		EnsurePopulated();
		return displayGroups.GetEnumerator();
	}

	internal void Remove(ScopeDisplayGroup displayGroup)
	{
		displayGroups.Remove(displayGroup.id);
	}

	internal void RemoveScope(Scope scope)
	{
		foreach (ScopeDisplayGroup value in displayGroups.Values)
		{
			value.Remove(scope);
		}
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		ULS.SendTraceTag(1684878389u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "populating");
		displayGroups = parentScopes.GetDisplayGroupsInfo();
		isPopulated = true;
	}
}
