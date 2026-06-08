using System;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public static class Common
{
	public const int EmailMaxDisplayLength = 30;

	private const string CLID = "Microsoft.SharePoint.Spx.WebSite.ApplicationPages.Common";

	private static string systemFiles = "default.aspx|";

	private static string[] systemFilesList;

	public static string[] SystemFilesList
	{
		get
		{
			if (systemFilesList == null)
			{
				systemFilesList = systemFiles.Split('|');
			}
			return systemFilesList;
		}
		set
		{
			systemFilesList = value;
		}
	}

	public static string GetClientKey()
	{
		return SPContext.Current.Web.ID.ToString();
	}

	public static string CreateJSAlertScript(string msg)
	{
		return "<script type='text/javascript'>alert('" + AntiXss.JavaScriptEncode(msg, false) + "');</script>";
	}

	public static bool GetRoleFromList(string userRoles, string resourceId, out string roleName)
	{
		bool result;
		if (userRoles == null || userRoles.IndexOf(resourceId, StringComparison.OrdinalIgnoreCase) == -1)
		{
			result = false;
			roleName = string.Empty;
		}
		else
		{
			int num = userRoles.IndexOf('!', userRoles.IndexOf(resourceId, StringComparison.OrdinalIgnoreCase)) + 1;
			int num2 = userRoles.IndexOf('|', num);
			roleName = userRoles.Substring(num, num2 - num);
			result = true;
		}
		return result;
	}

	public static bool HasUserMgmtRights(int resourceCount)
	{
		if (resourceCount <= 0)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		return true;
	}

	public static bool IsAdminOnAnySubweb(SPWeb spwRoot)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		if (spwRoot == null)
		{
			throw new ArgumentNullException("spwRoot");
		}
		bool result = false;
		if (spwRoot.CurrentUser.IsSiteAdmin || ((SPMember)spwRoot.CurrentUser).ID == ((SPMember)spwRoot.Site.Owner).ID)
		{
			return true;
		}
		if (((SPSecurableObject)spwRoot).DoesUserHavePermissions((SPBasePermissions)33554432))
		{
			result = true;
		}
		else
		{
			foreach (SPWeb item in (SPBaseCollection)spwRoot.GetSubwebsForCurrentUser())
			{
				SPWeb val = item;
				SPWeb val2 = val;
				try
				{
					if (((SPSecurableObject)val).DoesUserHavePermissions((SPBasePermissions)33554432))
					{
						result = true;
						break;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		return result;
	}

	public static string GetUpdatedFormDigest()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		FormDigest val = new FormDigest();
		return val.DigestValue;
	}
}
