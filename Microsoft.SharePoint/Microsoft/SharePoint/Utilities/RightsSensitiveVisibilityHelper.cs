using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002326 RID: 8998
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class RightsSensitiveVisibilityHelper
	{
		// Token: 0x06016138 RID: 90424 RVA: 0x0086FD2C File Offset: 0x0086DF2C
		internal static SPBasePermissions GetPermissions(StateBag viewState, SPBasePermissions defaultValue)
		{
			object obj = viewState[RightsSensitiveVisibilityHelper.PermissionsKeyName];
			if (obj != null)
			{
				return (SPBasePermissions)obj;
			}
			return defaultValue;
		}

		// Token: 0x06016139 RID: 90425 RVA: 0x0086FD50 File Offset: 0x0086DF50
		internal static void SetPermissions(StateBag viewState, SPBasePermissions value)
		{
			viewState[RightsSensitiveVisibilityHelper.PermissionsKeyName] = value;
		}

		// Token: 0x0601613A RID: 90426 RVA: 0x0086FD64 File Offset: 0x0086DF64
		internal static PermissionMode GetPermissionMode(StateBag viewState, PermissionMode defaultValue)
		{
			object obj = viewState[RightsSensitiveVisibilityHelper.PermissionModeKeyName];
			if (obj != null)
			{
				return (PermissionMode)obj;
			}
			return defaultValue;
		}

		// Token: 0x0601613B RID: 90427 RVA: 0x0086FD88 File Offset: 0x0086DF88
		internal static void SetPermissionMode(StateBag viewState, PermissionMode value)
		{
			viewState[RightsSensitiveVisibilityHelper.PermissionModeKeyName] = value;
		}

		// Token: 0x0601613C RID: 90428 RVA: 0x0086FD9C File Offset: 0x0086DF9C
		internal static PermissionContext GetPermissionContext(StateBag viewState, PermissionContext defaultValue)
		{
			object obj = viewState[RightsSensitiveVisibilityHelper.PermissionContextKeyName];
			if (obj != null)
			{
				return (PermissionContext)obj;
			}
			return defaultValue;
		}

		// Token: 0x0601613D RID: 90429 RVA: 0x0086FDC0 File Offset: 0x0086DFC0
		internal static void SetPermissionContext(StateBag viewState, PermissionContext value)
		{
			viewState[RightsSensitiveVisibilityHelper.PermissionContextKeyName] = value;
		}

		// Token: 0x0601613E RID: 90430 RVA: 0x0086FDD4 File Offset: 0x0086DFD4
		internal static PageModes GetPageModes(StateBag viewState, PageModes defaultValue)
		{
			object obj = viewState[RightsSensitiveVisibilityHelper.PageModesKeyName];
			if (obj != null)
			{
				return (PageModes)obj;
			}
			return defaultValue;
		}

		// Token: 0x0601613F RID: 90431 RVA: 0x0086FDF8 File Offset: 0x0086DFF8
		internal static void SetPageModes(StateBag viewState, PageModes value)
		{
			viewState[RightsSensitiveVisibilityHelper.PageModesKeyName] = value;
		}

		// Token: 0x06016140 RID: 90432 RVA: 0x0086FE0C File Offset: 0x0086E00C
		internal static AuthenticationRestrictions GetAuthenticationRestrictions(StateBag viewState, AuthenticationRestrictions defaultValue)
		{
			object obj = viewState[RightsSensitiveVisibilityHelper.AuthenticationRestrictionsKeyName];
			if (obj != null)
			{
				return (AuthenticationRestrictions)obj;
			}
			return defaultValue;
		}

		// Token: 0x06016141 RID: 90433 RVA: 0x0086FE30 File Offset: 0x0086E030
		internal static void SetAuthenticationRestrictions(StateBag viewState, AuthenticationRestrictions value)
		{
			viewState[RightsSensitiveVisibilityHelper.AuthenticationRestrictionsKeyName] = value;
		}

		// Token: 0x06016142 RID: 90434 RVA: 0x0086FE44 File Offset: 0x0086E044
		internal static string GetRequiredFeatures(StateBag viewState, string defaultValue)
		{
			object obj = viewState[RightsSensitiveVisibilityHelper.RequiredFeaturesKeyName];
			if (obj != null)
			{
				return (string)obj;
			}
			return defaultValue;
		}

		// Token: 0x06016143 RID: 90435 RVA: 0x0086FE68 File Offset: 0x0086E068
		internal static void SetRequiredFeatures(StateBag viewState, string value)
		{
			viewState[RightsSensitiveVisibilityHelper.RequiredFeaturesKeyName] = value;
		}

		// Token: 0x06016144 RID: 90436 RVA: 0x0086FE78 File Offset: 0x0086E078
		internal static string GetQueryStringParametersToInclude(StateBag viewState, string defaultValue)
		{
			object obj = viewState[RightsSensitiveVisibilityHelper.QueryStringParametersToIncludeKeyName];
			if (obj != null)
			{
				return (string)obj;
			}
			return defaultValue;
		}

		// Token: 0x06016145 RID: 90437 RVA: 0x0086FE9C File Offset: 0x0086E09C
		internal static void SetQueryStringParametersToInclude(StateBag viewState, string value)
		{
			viewState[RightsSensitiveVisibilityHelper.QueryStringParametersToIncludeKeyName] = value;
		}

		// Token: 0x06016146 RID: 90438 RVA: 0x0086FEAA File Offset: 0x0086E0AA
		public static bool UserHasRights(PermissionContext permissionContext, SPBasePermissions permissions, PermissionMode permissionMode, SPList contextList)
		{
			return RightsSensitiveVisibilityHelper.UserHasRights(permissionContext, permissions, permissionMode, null, null, contextList);
		}

		// Token: 0x06016147 RID: 90439 RVA: 0x0086FEB8 File Offset: 0x0086E0B8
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
			SPBasePermissions[] array = RightsSensitiveVisibilityHelper.ExpandPermissions(permissions, permissionMode);
			foreach (SPBasePermissions spbasePermissions in array)
			{
				switch (permissionContext)
				{
				case PermissionContext.CurrentSite:
					if (contextWeb == null)
					{
						contextWeb = context.Web;
					}
					if (contextWeb != null && contextWeb.DoesUserHavePermissions(spbasePermissions))
					{
						return true;
					}
					break;
				case PermissionContext.CurrentList:
					if (contextList == null && context != null)
					{
						contextList = context.List;
					}
					if (contextList != null && contextList.DoesUserHavePermissionsForUI(spbasePermissions))
					{
						return true;
					}
					break;
				case PermissionContext.CurrentItem:
					if (context != null && RightsSensitiveVisibilityHelper.UserHasRightsOnCurrentListItem(spbasePermissions, context) == 1)
					{
						return true;
					}
					break;
				case PermissionContext.RootSite:
					if (context.Web == null && context.Web != null && context.Web.Site != null)
					{
						contextWeb = context.Web.Site.RootWeb;
					}
					if (contextWeb != null && contextWeb.DoesUserHavePermissions(spbasePermissions))
					{
						return true;
					}
					break;
				case PermissionContext.CurrentFolder:
					if (contextList == null && context != null)
					{
						contextList = context.List;
					}
					if (contextList != null && contextList.DoesUserHavePermissionsForUI(spbasePermissions, true))
					{
						return true;
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x06016148 RID: 90440 RVA: 0x0086FFF0 File Offset: 0x0086E1F0
		public static int UserHasRightsOnCurrentListItem(SPBasePermissions permissions, SPContext context)
		{
			if (context.PageBasePermissions != null && context.PageBasePermissions != null)
			{
				if ((context.PageBasePermissions.Value & permissions) == permissions)
				{
					return 1;
				}
				return 0;
			}
			else
			{
				if (context.ListItem == null)
				{
					return -1;
				}
				if (!context.ListItem.IsNew && context.ListItem.DoesUserHavePermissionsForUI(permissions))
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x06016149 RID: 90441 RVA: 0x0087005C File Offset: 0x0086E25C
		internal static SPBasePermissions[] ExpandPermissions(SPBasePermissions permissions, PermissionMode permissionMode)
		{
			if (permissionMode == PermissionMode.All)
			{
				return new SPBasePermissions[] { permissions };
			}
			List<SPBasePermissions> list = new List<SPBasePermissions>();
			for (SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems; spbasePermissions != SPBasePermissions.EmptyMask; spbasePermissions <<= 1)
			{
				if ((permissions & spbasePermissions) != SPBasePermissions.EmptyMask)
				{
					list.Add(spbasePermissions);
				}
			}
			return list.ToArray();
		}

		// Token: 0x17006954 RID: 26964
		// (get) Token: 0x0601614A RID: 90442 RVA: 0x008700A1 File Offset: 0x0086E2A1
		internal static PageModes CurrentPageMode
		{
			get
			{
				return PageModes.Normal;
			}
		}

		// Token: 0x17006955 RID: 26965
		// (get) Token: 0x0601614B RID: 90443 RVA: 0x008700A4 File Offset: 0x0086E2A4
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

		// Token: 0x0601614C RID: 90444 RVA: 0x008700B0 File Offset: 0x0086E2B0
		internal static bool PageIsInMode(PageModes pageModes)
		{
			return pageModes == PageModes.All || (RightsSensitiveVisibilityHelper.CurrentPageMode & pageModes) != (PageModes)0;
		}

		// Token: 0x0601614D RID: 90445 RVA: 0x008700C6 File Offset: 0x0086E2C6
		internal static bool AuthenticationRestrictionMatchesCurrentRequest(AuthenticationRestrictions authenticationRestrictions)
		{
			return authenticationRestrictions == AuthenticationRestrictions.AllUsers || (RightsSensitiveVisibilityHelper.CurrentAuthenticationRestriction & authenticationRestrictions) != (AuthenticationRestrictions)0;
		}

		// Token: 0x0601614E RID: 90446 RVA: 0x008700DC File Offset: 0x0086E2DC
		internal static bool ShouldBeVisible(PermissionContext permissionContext, SPBasePermissions permissions, PermissionMode permissionMode, PageModes pageModes, AuthenticationRestrictions authenticationRestrictions, SPContext renderContext, SPList contextList)
		{
			return RightsSensitiveVisibilityHelper.UserHasRights(permissionContext, permissions, permissionMode, renderContext, null, contextList) && RightsSensitiveVisibilityHelper.PageIsInMode(pageModes) && RightsSensitiveVisibilityHelper.AuthenticationRestrictionMatchesCurrentRequest(authenticationRestrictions);
		}

		// Token: 0x0601614F RID: 90447 RVA: 0x00870104 File Offset: 0x0086E304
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
				foreach (string text2 in queryString.AllKeys)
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
				if (!url.Contains("?"))
				{
					url += '?';
				}
				else
				{
					url += '&';
				}
				url += SPHttpUtility.UrlKeyValueEncode(parameterName, text);
			}
			return url;
		}

		// Token: 0x06016150 RID: 90448 RVA: 0x00870194 File Offset: 0x0086E394
		internal static string AppendQueryStringParametersToInclude(string url, NameValueCollection queryString, string queryStringParametersToInclude)
		{
			if (string.IsNullOrEmpty(queryStringParametersToInclude))
			{
				return url;
			}
			string[] array = queryStringParametersToInclude.Split(new char[] { ',' });
			foreach (string text in array)
			{
				url = RightsSensitiveVisibilityHelper.AppendQueryStringParameter(url, queryString, text.Trim());
			}
			return url;
		}

		// Token: 0x0400E24C RID: 57932
		private static readonly string PermissionsKeyName = "Permissions";

		// Token: 0x0400E24D RID: 57933
		private static readonly string PermissionModeKeyName = "PermissionMode";

		// Token: 0x0400E24E RID: 57934
		private static readonly string PermissionContextKeyName = "PermissionContext";

		// Token: 0x0400E24F RID: 57935
		private static readonly string PageModesKeyName = "PageModes";

		// Token: 0x0400E250 RID: 57936
		private static readonly string AuthenticationRestrictionsKeyName = "AuthenticationRestrictions";

		// Token: 0x0400E251 RID: 57937
		private static readonly string RequiredFeaturesKeyName = "RequiredFeatures";

		// Token: 0x0400E252 RID: 57938
		internal static readonly string QueryStringParametersToIncludeKeyName = "QueryStringParametersToInclude";
	}
}
