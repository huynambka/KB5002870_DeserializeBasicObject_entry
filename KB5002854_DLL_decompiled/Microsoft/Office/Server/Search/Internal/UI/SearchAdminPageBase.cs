using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchAdminPageBase : LayoutsPageBase
{
	public static bool IsSearchSKU => SearchHelper.IsSearchSKU;

	public static string CentralAdministrationUrl => SearchAdminUtils.GetCentralAdministrationUrl();

	protected static SearchServiceApplicationProxy CurrentSearchApplicationProxy => (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);

	public SearchAdminPageBase()
	{
		((Control)this).Init += SearchAdminCanaryValidate;
		((Control)this).Init += DoAccessControl;
		((TemplateControl)this).Error += ErrorHandler;
	}

	internal void ErrorHandler(object sender, EventArgs e)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Exception lastError = ((Page)this).Server.GetLastError();
		Exception ex = lastError;
		while (ex.InnerException != null)
		{
			ex = ex.InnerException;
		}
		COMException ex2 = ex as COMException;
		if (ex is Microsoft.Office.Server.Search.Administration.DeletedConcurrencyException || ex is KeyNotFoundException || ex is FileNotFoundException || ex is InvalidOperationException || (ex2 != null && ex2.ErrorCode == -2147023838))
		{
			throw new SPException(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSSPSettings_SearchUnavailable_Error));
		}
		if (ex is Microsoft.Office.Server.Search.Administration.UpdatedConcurrencyException)
		{
			throw new SPException(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSSPSettings_SearchRefresh_Error));
		}
		throw lastError;
	}

	internal void SearchAdminCanaryValidate(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			SearchAdminCanaryValidate(fHasWriteOperations: true, fRedirectForInvalidCanary: true);
		}
	}

	private void DoAccessControl(object sender, EventArgs e)
	{
		SPSite site = SPContext.Current.Site;
		if (site != null && !IsCentralAdministrationSite(site) && !UserVerification.IsSiteAuditor(site) && !IsTenantAdminSite())
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	internal static void SearchAdminCanaryValidate(bool fHasWriteOperations, bool fRedirectForInvalidCanary)
	{
		if (fHasWriteOperations && !SPUtility.ValidateFormDigest())
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	protected static bool IsCentralAdministrationSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.WebApplication is SPAdministrationWebApplication)
		{
			return true;
		}
		return false;
	}

	protected static bool IsTenantAdminSite()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		return (int)SPContext.Current.Site.AdministrationSiteType == 1;
	}
}
