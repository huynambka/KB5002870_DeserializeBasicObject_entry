using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class Security
{
	internal const TaxonomyRights ContributorFineGrainedPermissions = TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet;

	internal const TaxonomyRights ContributorFullPermissions = TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.Contributor;

	internal const TaxonomyRights GroupManagerFineGrainedPermissions = TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions;

	internal const TaxonomyRights GroupManagerFullPermissions = TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.GroupManager;

	internal const TaxonomyRights TermStoreAdminFineGrainedPermissions = TaxonomyRights.ManageTermStore;

	internal const TaxonomyRights TermStoreAdminFullPermissions = TaxonomyRights.ManageTermStore | TaxonomyRights.TermStoreAdministrator;

	internal const string SiteCollectionIdName = "SiteCollectionId:";

	internal const string SiteCollectionUrlName = "SiteCollectionUrl:";

	private const string WellKnownSidTypeIUSER = "S-1-5-17";

	internal const TaxonomyRights TermStoreAdminImpliedEffectivePermissions = TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions | TaxonomyRights.ManageTermStore;

	private const int DeletedUserCacheDurationMinutes = 720;

	private const int DeletedUserCacheMaxSize = 10000;

	private static readonly ConcurrentDictionary<string, DateTime> deletedPrincipals = new ConcurrentDictionary<string, DateTime>(checked(Environment.ProcessorCount * 4), 97, StringComparer.OrdinalIgnoreCase);

	internal static bool CanUserSeeTerm(Term term)
	{
		if (term.TermStore.IsElevatedForReading)
		{
			return true;
		}
		TermSet termSet = term.TermSet;
		if (termSet == null)
		{
			return false;
		}
		bool flag = false;
		if (!termSet.IsAvailableForTagging && termSet.Type != TermSetType.Orphaned)
		{
			Group obj = term.TermSet.Group;
			if (DoesUserHavePermissions(TaxonomyRights.EditTermSet, term.TermStore.GetEffectiveRights(obj.SharedGroup.Acl, obj.Id), term.TermStore, obj, term.TermSet))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	internal static bool CanUserSeeTermSet(TermSet termSet)
	{
		if (termSet.TermStore.IsElevatedForReading)
		{
			return true;
		}
		bool flag = false;
		if (!termSet.IsAvailableForTagging)
		{
			if (termSet.Type == TermSetType.Orphaned)
			{
				return true;
			}
			Group obj = termSet.Group;
			if (DoesUserHavePermissions(TaxonomyRights.EditTermSet, termSet.TermStore.GetEffectiveRights(obj.SharedGroup.Acl, obj.Id), termSet.TermStore, obj, termSet))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	internal static void CheckPermissions(TaxonomyRights permissions, TaxonomyRights effectiveRights, TermStore termStore, Group group, TermSet termSet)
	{
		if (!DoesUserHavePermissions(permissions, effectiveRights, termStore, group, termSet))
		{
			throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
		}
	}

	internal static void CheckPermissions(TaxonomyRights permissions, SPAcl<TaxonomyRights> acl, TermStore termStore, Group group, TermSet termSet)
	{
		CheckPermissions(permissions, acl, termStore, group, termSet, isSiteCollectionGroupCreate: false, null);
	}

	internal static void CheckPermissions(TaxonomyRights permissions, SPAcl<TaxonomyRights> acl, TermStore termStore, Group group, TermSet termSet, bool isSiteCollectionGroupCreate, SPSite siteCollectionForGroup)
	{
		if (!DoesUserHavePermissions(permissions, acl, termStore, group, termSet, isSiteCollectionGroupCreate, siteCollectionForGroup))
		{
			throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
		}
	}

	internal static bool DoesUserHavePermissions(TaxonomyRights permissions, TaxonomyRights effectiveRights, TermStore termStore, Group currentGroup, TermSet termSet)
	{
		return DoesUserHavePermissions(permissions, effectiveRights, termStore, currentGroup, termSet, isSiteCollectionGroupCreate: false, null);
	}

	internal static bool DoesUserHavePermissions(TaxonomyRights permissions, TaxonomyRights effectiveRights, TermStore termStore, Group currentGroup, TermSet termSet, bool isSiteCollectionGroupCreate, SPSite siteCollectionForGroup)
	{
		try
		{
			TaxonomySession session = termStore.Session;
			if (session == null)
			{
				ULS.SendTraceTag(25531668u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "IsAccessibleLocalTermSet: termStore Taxonomy session is null");
				return false;
			}
			if (SPAppRequestContext.Current != null)
			{
				AppPermission appPermission = null;
				try
				{
					appPermission = session.AppPermission;
				}
				catch (UnauthorizedAccessException)
				{
					return false;
				}
				if (!appPermission.CanAccessTermStore)
				{
					return false;
				}
				if ((permissions & (TaxonomyRights.EditTerm | TaxonomyRights.EditTermSet | TaxonomyRights.EditGroup | TaxonomyRights.AddTermSetEditPermissions)) != 0 && !session.AppPermission.CanModifyTermStore)
				{
					return false;
				}
			}
			if (permissions == TaxonomyRights.None)
			{
				return true;
			}
			if (termStore.IsElevated)
			{
				return true;
			}
			if (termSet != null && termStore.ElevatedTermSetIds != null && termStore.ElevatedTermSetIds.Contains(termSet.Id))
			{
				return true;
			}
			if (permissions == TaxonomyRights.AddManageTermStorePermissions)
			{
				if (termStore == null || session == null)
				{
					return false;
				}
				return DoesUserHaveServiceAdminPermissions(session.Context);
			}
			if ((effectiveRights & permissions) == permissions)
			{
				return true;
			}
			TaxonomyRights effectiveRights2 = termStore.GetEffectiveRights(termStore.SharedTermStore.Acl, Guid.Empty);
			if ((effectiveRights2 & TaxonomyRights.ManageTermStore) == TaxonomyRights.ManageTermStore && (permissions & TaxonomyRights.AddManageTermStorePermissions) != TaxonomyRights.AddManageTermStorePermissions)
			{
				return true;
			}
			if (currentGroup != null || isSiteCollectionGroupCreate)
			{
				SPWeb webForPermissions = session.WebForPermissions;
				SPList listForPermissions = session.ListForPermissions;
				bool flag = false;
				SPSite val = null;
				if (webForPermissions != null && ((SPSecurableObject)webForPermissions).DoesUserHavePermissions((SPBasePermissions)2048))
				{
					flag = true;
					val = webForPermissions.Site;
				}
				else if (listForPermissions != null && ((SPSecurableObject)listForPermissions).DoesUserHavePermissions((SPBasePermissions)2048))
				{
					flag = true;
					val = listForPermissions.ParentWeb.Site;
				}
				if (flag && val != null)
				{
					Group siteCollectionGroup = termStore.GetSiteCollectionGroup(val, createIfMissing: false);
					if (siteCollectionGroup != null && currentGroup != null && currentGroup.Id == siteCollectionGroup.Id)
					{
						return true;
					}
					if (isSiteCollectionGroupCreate && currentGroup == null && siteCollectionGroup == null && siteCollectionForGroup != null && siteCollectionForGroup.ID == val.ID)
					{
						return true;
					}
				}
			}
			if (currentGroup != null && currentGroup.DoesCurrentUserHaveFullSiteCollectionGroupPermissions())
			{
				return true;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(25531669u, ULSCat.msoulscat_OSRV_Taxonomy, ex2, "DoesUserHavePermissions: Unexpected exception occurred");
		}
		return false;
	}

	internal static bool DoesUserHavePermissions(TaxonomyRights permissions, SPAcl<TaxonomyRights> acl, TermStore termStore, Group currentGroup, TermSet termSet)
	{
		return DoesUserHavePermissions(permissions, acl, termStore, currentGroup, termSet, isSiteCollectionGroupCreate: false, null);
	}

	internal static bool DoesUserHavePermissions(TaxonomyRights permissions, SPAcl<TaxonomyRights> acl, TermStore termStore, Group currentGroup, TermSet termSet, bool isSiteCollectionGroupCreate, SPSite siteCollectionForGroup)
	{
		return DoesUserHavePermissions(permissions, acl.EffectivePermissions(), termStore, currentGroup, termSet, isSiteCollectionGroupCreate, siteCollectionForGroup);
	}

	internal static bool GetIsCurrentUserAuthenticated()
	{
		bool result = false;
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			result = ((IIdentity)val).IsAuthenticated;
		}
		else
		{
			using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
			if (!windowsIdentity.IsAnonymous && windowsIdentity.User != null)
			{
				result = !windowsIdentity.User.Value.Equals("S-1-5-17", StringComparison.OrdinalIgnoreCase);
			}
		}
		return result;
	}

	internal static bool DoesUserHaveServiceAdminPermissions(TaxonomySessionContext context)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between I4 and Unknown
		bool flag = false;
		if (SPFarm.Local.CurrentUserIsAdministrator(true))
		{
			flag = true;
		}
		else
		{
			SPSite siteOrNull = context.SiteOrNull;
			if (siteOrNull != null)
			{
				if (1 == (int)siteOrNull.AdministrationSiteType)
				{
					flag = GetIsCurrentUserAuthenticated();
				}
			}
			else
			{
				flag = false;
				ULS.SendTraceTag(1668165937u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Tenant admin security check failed because TaxonomySession was not constructed with an SPSite.");
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(566080u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The current user has service admin permission.");
		}
		return flag;
	}

	internal static void DeletePermissions(SPAcl<TaxonomyRights> acl)
	{
		acl.Clear();
	}

	internal static void DeletePermissions(string principalName, SPAcl<TaxonomyRights> acl)
	{
		if (acl[principalName] != null)
		{
			acl.Remove(principalName);
			return;
		}
		throw new ArgumentException(Resources.GetString("ErrorUnknownUserForPermissionDelete"), "principalName");
	}

	private static void ProcessDeletedUser(string principalName)
	{
		if (deletedPrincipals.Count > 10000)
		{
			ULS.SendTraceTag(5858896u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deleted users cache reached its max size (count: {0}). Clearing the cache.", deletedPrincipals.Count);
			deletedPrincipals.Clear();
		}
		DateTime value = DateTime.UtcNow.AddMinutes(720.0);
		deletedPrincipals.TryAdd(principalName, value);
	}

	private static bool IsUserDeleted(string principalName)
	{
		if (!deletedPrincipals.TryGetValue(principalName, out var value))
		{
			return false;
		}
		if (DateTime.UtcNow < value)
		{
			return true;
		}
		deletedPrincipals.TryRemove(principalName, out value);
		return false;
	}

	internal static void DeserializePermission(IDataReader dataReader, SPAcl<TaxonomyRights> acl, List<Guid> siteCollectionIds, SharedUrlStringCollection siteCollectionUrls)
	{
		string text = dataReader.GetString("a2");
		TaxonomyRights grantedPermissions = (TaxonomyRights)checked((ulong)dataReader.GetInt("a4"));
		if (text.StartsWith("SiteCollectionId:", StringComparison.Ordinal))
		{
			if (siteCollectionIds != null)
			{
				try
				{
					Guid item = new Guid(text.Substring("SiteCollectionId:".Length));
					siteCollectionIds.Add(item);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1735484725u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to deserialize Site collection group '{0}'.", text);
				}
			}
		}
		else if (text.StartsWith("SiteCollectionUrl:", StringComparison.OrdinalIgnoreCase))
		{
			siteCollectionUrls?.Add(text.Substring("SiteCollectionUrl:".Length));
		}
		else
		{
			if (IsUserDeleted(text))
			{
				return;
			}
			try
			{
				AddPermission(acl, text, grantedPermissions);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1869145u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Failed to deserialize permission. Exception: {0}", ex2.ToString());
				object obj = ex2.Data["IsUserDeleted"];
				if (obj is bool && (bool)obj)
				{
					ProcessDeletedUser(text);
				}
			}
		}
	}

	internal static void DeserializePermissions(IDataReader dataReader, SPAcl<TaxonomyRights> acl)
	{
		if (!dataReader.NextResult())
		{
			return;
		}
		while (dataReader.Read())
		{
			if (dataReader.LocalName.Equals("P", StringComparison.OrdinalIgnoreCase))
			{
				DeserializePermission(dataReader, acl, null, null);
			}
		}
	}

	internal static SPAce<TaxonomyRights> AddPermission(SPAcl<TaxonomyRights> acl, string principalName, TaxonomyRights grantedPermissions)
	{
		return acl.Add(principalName, grantedPermissions, TaxonomyRights.None);
	}

	internal static void AddPermissions(SPAcl<TaxonomyRights> acl, ICollection<KeyValuePair<string, TaxonomyRights>> permissions)
	{
		if (permissions == null || permissions.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, TaxonomyRights> permission in permissions)
		{
			try
			{
				AddPermission(acl, permission.Key, permission.Value);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8982690u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Failed to deserialize permission. Exception: {0}", ex.ToString());
			}
		}
	}

	internal static SPAcl<TaxonomyRights> GetPermissions(TaxonomyRights rightsToMatch, bool exactMatch, SPAcl<TaxonomyRights> acl)
	{
		SPAcl<TaxonomyRights> val = new SPAcl<TaxonomyRights>();
		foreach (SPAce<TaxonomyRights> item in acl)
		{
			bool flag = false;
			if (exactMatch && item.GrantRightsMask == rightsToMatch)
			{
				flag = true;
			}
			else if (!exactMatch && (item.GrantRightsMask & rightsToMatch) == rightsToMatch)
			{
				flag = true;
			}
			if (flag)
			{
				val.Add(item);
			}
		}
		return val;
	}

	internal static void SetPermissions(string principalName, TaxonomyRights rights, bool doAppend, SPAcl<TaxonomyRights> acl)
	{
		TaxonomyRights taxonomyRights = rights;
		if (acl[principalName] != null)
		{
			if (doAppend)
			{
				taxonomyRights |= acl[principalName].GrantRightsMask;
			}
			acl.Remove(principalName);
		}
		AddPermission(acl, principalName, taxonomyRights);
	}

	internal static TaxonomyRights GetTaxonomyRights(SPAcl<TaxonomyRights> acl)
	{
		return acl.EffectivePermissions();
	}
}
