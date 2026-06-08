using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchObjectAccessChecker : ISearchObjectAccessChecker
{
	public bool CheckChildFarmRights(SearchObjectOwner owner, SearchObjectRight right, bool throwException)
	{
		if (owner.Level == SearchObjectLevel.Ssa)
		{
			return true;
		}
		if (!ValidateFormDigest(right, throwException))
		{
			return false;
		}
		if (!HasRightsToLevel(owner, right))
		{
			if (throwException)
			{
				throw new UnauthorizedAccessException();
			}
			return false;
		}
		return true;
	}

	public static bool CheckParentFarmRights(IInternalSearchServiceApplication app, SearchObjectLevel level, SearchObjectRight right, bool throwException)
	{
		if (level == SearchObjectLevel.Ssa && right == SearchObjectRight.Manage && !UserVerification.IsSearchAdmin(app))
		{
			if (throwException)
			{
				throw new UnauthorizedAccessException();
			}
			return false;
		}
		return true;
	}

	private bool HasRightsToLevel(SearchObjectOwner owner, SearchObjectRight right)
	{
		if (owner.Context == null)
		{
			ULS.SendTraceTag(632709u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchObjectAccessChecker.HasRightsToLevel - Tried to verify if the current user has access to owner {0}, but it was not cached. This is unexpected!", owner.ToString());
			return false;
		}
		bool result = false;
		switch (owner.Level)
		{
		case SearchObjectLevel.SPWeb:
			if (owner.SPWebId != Guid.Empty)
			{
				result = CurrentUserHasAccessToWeb(owner.Context, right);
			}
			break;
		case SearchObjectLevel.SPSite:
			if (owner.SPSiteId != Guid.Empty)
			{
				result = CurrentUserHasAccessToSite(owner.Context, right);
			}
			break;
		case SearchObjectLevel.SPSiteSubscription:
			if (owner.SPSiteSubscriptionId != Guid.Empty)
			{
				result = CurrentUserHasAccessToSiteSubscription(owner.Context, right);
			}
			break;
		}
		return result;
	}

	private bool CurrentUserHasAccessToWeb(SPContext context, SearchObjectRight right)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Web == null)
		{
			throw new InvalidOperationException("context.Web is Null");
		}
		if (context.Web.CurrentUser != null)
		{
			switch (right)
			{
			case SearchObjectRight.Manage:
				return SPSearchUtility.DoesUserHavePermissions(context.Web, (SPBasePermissions)256);
			case SearchObjectRight.Read:
				return SPSearchUtility.DoesUserHavePermissions(context.Web, (SPBasePermissions)131072);
			}
		}
		else
		{
			ULS.SendTraceTag(632710u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchObjectAccessChecker.CurrentUserHasAccessToWeb - Could not verify if the current user has access to the web {0}, because there's no current user in the passed web", context.Web.Url);
		}
		return false;
	}

	private bool CurrentUserHasAccessToSite(SPContext context, SearchObjectRight right)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Web == null)
		{
			throw new InvalidOperationException("context.Web is Null");
		}
		switch (right)
		{
		case SearchObjectRight.Manage:
			if (context.Web == null)
			{
				return false;
			}
			return context.Web.CurrentUser.IsSiteAdmin;
		case SearchObjectRight.Read:
			return CurrentUserHasAccessToWeb(context, SearchObjectRight.Read);
		default:
			return false;
		}
	}

	private bool CurrentUserHasAccessToSiteSubscription(SPContext context, SearchObjectRight right)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Site == null)
		{
			throw new InvalidOperationException("context.Site is Null");
		}
		switch (right)
		{
		case SearchObjectRight.Manage:
			if ((int)context.Site.AdministrationSiteType == 1)
			{
				return CurrentUserHasAccessToWeb(context, SearchObjectRight.Read);
			}
			return false;
		case SearchObjectRight.Read:
			return CurrentUserHasAccessToWeb(context, SearchObjectRight.Read);
		default:
			return false;
		}
	}

	private static bool ValidateFormDigest(SearchObjectRight right, bool throwException)
	{
		if (right == SearchObjectRight.Manage && !SPUtility.ValidateFormDigest())
		{
			if (throwException)
			{
				throw new UnauthorizedAccessException();
			}
			return false;
		}
		return true;
	}
}
