using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScopeCollection : IEnumerable
{
	private ConcurrentDictionary<int, Scope> concurrentScopes;

	private ScopesManager scopesManager;

	private bool isPopulated;

	internal IDictionary<int, Scope> scopes => concurrentScopes;

	public Scope this[int id]
	{
		get
		{
			Scope scope = null;
			if (!concurrentScopes.TryGetValue(id, out scope))
			{
				try
				{
					scope = new Scope(scopesManager, id);
				}
				catch (DeletedConcurrencyException)
				{
					throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
					{
						StringResourceManager.GetString(LocStringId.Scope_Name),
						id.ToString(CultureInfo.CurrentCulture)
					}));
				}
				concurrentScopes.AddOrUpdate(scope.ID, scope, (int key, Scope oldValue) => scope);
			}
			if (!scopesManager.CheckViewRights(scope))
			{
				return null;
			}
			return scope;
		}
	}

	public int Count
	{
		get
		{
			scopesManager.CheckSearchAdministrationRights();
			if (!isPopulated)
			{
				return scopesManager.GetScopesCount();
			}
			return scopes.Count;
		}
	}

	internal int VisibleCount
	{
		get
		{
			scopesManager.CheckSearchAdministrationRights();
			if (!isPopulated)
			{
				return scopesManager.GetVisibleScopesCount();
			}
			int num = 0;
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Scope scope = (Scope)enumerator.Current;
					if (scope.DisplayInAdminUI)
					{
						num++;
					}
				}
				return num;
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}
	}

	private string LogPrefix => $"'{scopesManager.SearchApplicationDisplayName}', all scopes: ";

	public Scope Create(string name, string description, Uri owningSiteUrl, bool displayInAdminUI, string alternateResultsPage, ScopeCompilationType compilationType)
	{
		return Create(name, description, owningSiteUrl, displayInAdminUI, alternateResultsPage, compilationType, null);
	}

	public Scope Create(string name, string description, Uri owningSiteUrl, bool displayInAdminUI, string alternateResultsPage, ScopeCompilationType compilationType, string filter)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (name != null)
		{
			name = name.Trim();
		}
		if (owningSiteUrl != null)
		{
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
			DataVerification.ThrowIfInvalidString(name, "name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong | StringRestrictions.MustNotContainIllegalKeywordQueryCharacters, ScopesManager.MaxCharactersInName);
			DataVerification.ThrowIfInvalidString(description, "description", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInDescription);
			if (alternateResultsPage != null)
			{
				DataVerification.ThrowIfInvalidString(alternateResultsPage, "alternateResultsPage", StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInUrl);
			}
			if (filter != null)
			{
				DataVerification.ThrowIfInvalidString(filter, "filter", StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInFilter);
			}
			Scope.ThrowIfInvalidScopeCompilationType(compilationType, "compilationType");
			ULS.SendTraceTag(1684878458u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "creating new scope '{0}'", name);
			Scope scope = new Scope(scopesManager, name, description, owningSiteUrl, !displayInAdminUI, alternateResultsPage, compilationType, filter);
			scopesManager.AddScope(scope);
			scopes.Add(scope.id, scope);
			return scope;
		}
		scopesManager.CheckSearchAdministrationRights();
		throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ScopeOperationObsolete));
	}

	public IEnumerator GetEnumerator()
	{
		scopesManager.CheckSearchAdministrationRights();
		return new ScopesEnumerator(this);
	}

	internal ScopeCollection(ScopesManager scopesManager)
	{
		this.scopesManager = scopesManager;
		concurrentScopes = new ConcurrentDictionary<int, Scope>();
	}

	internal IEnumerator<KeyValuePair<int, Scope>> GetEnumeratorInternal()
	{
		EnsurePopulated();
		return scopes.GetEnumerator();
	}

	internal void Remove(Scope scope)
	{
		scopes.Remove(scope.id);
	}

	internal void RemoveById(int id)
	{
		scopes.Remove(id);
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
		ULS.SendTraceTag(1684878640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "populating");
		concurrentScopes = new ConcurrentDictionary<int, Scope>(scopesManager.GetScopesInfo());
		isPopulated = true;
	}
}
