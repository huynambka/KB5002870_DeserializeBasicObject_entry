using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class RightsSensitiveVisibilityHelper
{
	private static readonly string PermissionsKeyName = "Permissions";

	private static readonly string PermissionModeKeyName = "PermissionMode";

	private static readonly string PermissionContextKeyName = "PermissionContext";

	private static readonly string PageModesKeyName = "PageModes";

	private static readonly string AuthenticationRestrictionsKeyName = "AuthenticationRestrictions";

	private static readonly string RequiredFeaturesKeyName = "RequiredFeatures";

	internal static readonly string QueryStringParametersToIncludeKeyName = "QueryStringParametersToInclude";

	internal static PageModes CurrentPageMode => PageModes.Normal;

	internal static AuthenticationRestrictions CurrentAuthenticationRestriction
	{
		get
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				return AuthenticationRestrictions.AnonymousUsersOnly;
			}
			return AuthenticationRestrictions.AuthenticatedUsersOnly;
		}
	}

	internal static SPBasePermissions GetPermissions(StateBag viewState, SPBasePermissions defaultValue)
	{
		object obj = viewState[PermissionsKeyName];
		if (obj != null)
		{
			return (SPBasePermissions)obj;
		}
		return defaultValue;
	}

	internal static void SetPermissions(StateBag viewState, SPBasePermissions value)
	{
		viewState[PermissionsKeyName] = value;
	}

	internal static PermissionMode GetPermissionMode(StateBag viewState, PermissionMode defaultValue)
	{
		object obj = viewState[PermissionModeKeyName];
		if (obj != null)
		{
			return (PermissionMode)obj;
		}
		return defaultValue;
	}

	internal static void SetPermissionMode(StateBag viewState, PermissionMode value)
	{
		viewState[PermissionModeKeyName] = value;
	}

	internal static PermissionContext GetPermissionContext(StateBag viewState, PermissionContext defaultValue)
	{
		object obj = viewState[PermissionContextKeyName];
		if (obj != null)
		{
			return (PermissionContext)obj;
		}
		return defaultValue;
	}

	internal static void SetPermissionContext(StateBag viewState, PermissionContext value)
	{
		viewState[PermissionContextKeyName] = value;
	}

	internal static PageModes GetPageModes(StateBag viewState, PageModes defaultValue)
	{
		object obj = viewState[PageModesKeyName];
		if (obj != null)
		{
			return (PageModes)obj;
		}
		return defaultValue;
	}

	internal static void SetPageModes(StateBag viewState, PageModes value)
	{
		viewState[PageModesKeyName] = value;
	}

	internal static AuthenticationRestrictions GetAuthenticationRestrictions(StateBag viewState, AuthenticationRestrictions defaultValue)
	{
		object obj = viewState[AuthenticationRestrictionsKeyName];
		if (obj != null)
		{
			return (AuthenticationRestrictions)obj;
		}
		return defaultValue;
	}

	internal static void SetAuthenticationRestrictions(StateBag viewState, AuthenticationRestrictions value)
	{
		viewState[AuthenticationRestrictionsKeyName] = value;
	}

	internal static string GetRequiredFeatures(StateBag viewState, string defaultValue)
	{
		object obj = viewState[RequiredFeaturesKeyName];
		if (obj != null)
		{
			return (string)obj;
		}
		return defaultValue;
	}

	internal static void SetRequiredFeatures(StateBag viewState, string value)
	{
		viewState[RequiredFeaturesKeyName] = value;
	}

	internal static string GetQueryStringParametersToInclude(StateBag viewState, string defaultValue)
	{
		object obj = viewState[QueryStringParametersToIncludeKeyName];
		if (obj != null)
		{
			return (string)obj;
		}
		return defaultValue;
	}

	internal static void SetQueryStringParametersToInclude(StateBag viewState, string value)
	{
		viewState[QueryStringParametersToIncludeKeyName] = value;
	}

	public static bool UserHasRights(PermissionContext permissionContext, SPBasePermissions permissions, PermissionMode permissionMode, SPList contextList)
	{
		return UserHasRights(permissionContext, permissions, permissionMode, null, null, contextList);
	}

	public static bool UserHasRights(PermissionContext permissionContext, SPBasePermissions permissions, PermissionMode permissionMode, SPContext context, SPWeb contextWeb, SPList contextList)
	{
		if (context == null)
		{
			context = SPContext.Current;
		}
		if (context == null)
		{
			throw new InvalidOperationException("This control only works in the context of a SharePoint site. SPContext.GetContext failed to return an SPContext for the current request context.");
		}
		SPBasePermissions[] array = ExpandPermissions(permissions, permissionMode);
		SPBasePermissions[] array2 = array;
		foreach (SPBasePermissions sPBasePermissions in array2)
		{
			switch (permissionContext)
			{
			case PermissionContext.CurrentItem:
				if (context != null && UserHasRightsOnCurrentListItem(sPBasePermissions, context) == 1)
				{
					return true;
				}
				break;
			case PermissionContext.CurrentList:
				if (contextList == null && context != null)
				{
					contextList = context.List;
				}
				if (contextList != null && contextList.DoesUserHavePermissionsForUI(sPBasePermissions))
				{
					return true;
				}
				break;
			case PermissionContext.CurrentFolder:
				if (contextList == null && context != null)
				{
					contextList = context.List;
				}
				if (contextList != null && contextList.DoesUserHavePermissionsForUI(sPBasePermissions, checkFolder: true))
				{
					return true;
				}
				break;
			case PermissionContext.CurrentSite:
				if (contextWeb == null)
				{
					contextWeb = context.Web;
				}
				if (contextWeb != null && contextWeb.DoesUserHavePermissions(sPBasePermissions))
				{
					return true;
				}
				break;
			case PermissionContext.RootSite:
				if (context.Web == null && context.Web != null && context.Web.Site != null)
				{
					contextWeb = context.Web.Site.RootWeb;
				}
				if (contextWeb != null && contextWeb.DoesUserHavePermissions(sPBasePermissions))
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	public static int UserHasRightsOnCurrentListItem(SPBasePermissions permissions, SPContext context)
	{
		if (context.PageBasePermissions.HasValue && context.PageBasePermissions.HasValue)
		{
			if ((context.PageBasePermissions.Value & permissions) == permissions)
			{
				return 1;
			}
			return 0;
		}
		if (context.ListItem != null)
		{
			if (!context.ListItem.IsNew && context.ListItem.DoesUserHavePermissionsForUI(permissions))
			{
				return 1;
			}
			return 0;
		}
		return -1;
	}

	internal static SPBasePermissions[] ExpandPermissions(SPBasePermissions permissions, PermissionMode permissionMode)
	{
		if (permissionMode == PermissionMode.All)
		{
			return new SPBasePermissions[1] { permissions };
		}
		List<SPBasePermissions> list = new List<SPBasePermissions>();
		for (SPBasePermissions sPBasePermissions = SPBasePermissions.ViewListItems; sPBasePermissions != SPBasePermissions.EmptyMask; sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions << 1))
		{
			if ((permissions & sPBasePermissions) != 0)
			{
				list.Add(sPBasePermissions);
			}
		}
		return list.ToArray();
	}

	internal static bool PageIsInMode(PageModes pageModes)
	{
		if (pageModes == PageModes.All || (CurrentPageMode & pageModes) != 0)
		{
			return true;
		}
		return false;
	}

	internal static bool AuthenticationRestrictionMatchesCurrentRequest(AuthenticationRestrictions authenticationRestrictions)
	{
		if (authenticationRestrictions == AuthenticationRestrictions.AllUsers || (CurrentAuthenticationRestriction & authenticationRestrictions) != 0)
		{
			return true;
		}
		return false;
	}

	internal static bool ShouldBeVisible(PermissionContext permissionContext, SPBasePermissions permissions, PermissionMode permissionMode, PageModes pageModes, AuthenticationRestrictions authenticationRestrictions, SPContext renderContext, SPList contextList)
	{
		if (UserHasRights(permissionContext, permissions, permissionMode, renderContext, null, contextList) && PageIsInMode(pageModes) && AuthenticationRestrictionMatchesCurrentRequest(authenticationRestrictions))
		{
			return true;
		}
		return false;
	}

	internal static string AppendQueryStringParameter(string url, NameValueCollection queryString, string parameterName)
	{
		string text = queryString[parameterName];
		bool flag = false;
		if (!string.IsNullOrEmpty(text))
		{
			flag = true;
		}
		else
		{
			string[] allKeys = queryString.AllKeys;
			foreach (string text2 in allKeys)
			{
				if (text2 == parameterName)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			url = (url.Contains("?") ? (url + '&') : (url + '?'));
			url += SPHttpUtility.UrlKeyValueEncode(parameterName, text);
		}
		return url;
	}

	internal static string AppendQueryStringParametersToInclude(string url, NameValueCollection queryString, string queryStringParametersToInclude)
	{
		if (string.IsNullOrEmpty(queryStringParametersToInclude))
		{
			return url;
		}
		string[] array = queryStringParametersToInclude.Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			url = AppendQueryStringParameter(url, queryString, text.Trim());
		}
		return url;
	}
}
