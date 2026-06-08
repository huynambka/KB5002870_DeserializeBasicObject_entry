using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class Base : Page
{
	internal const string GlobalOperationsPageUrl = "/_admin/operations.aspx";

	internal const string ServerPageUrl = "/_admin/server.aspx";

	internal virtual string PageToRedirectOnCancel => "/_admin/operations.aspx";

	public Base()
	{
		base.Error += ErrorHandler;
	}

	private void ErrorHandler(object sender, EventArgs e)
	{
		Exception lastError = base.Server.GetLastError();
		string errorMessage = ErrorUtility.ReportUnhandledPageLevelException(lastError, null);
		ErrorUtility.RedirectToStandardErrorPage(errorMessage);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		base.OnLoad(e);
		SPGlobalAdmin val = new SPGlobalAdmin();
		try
		{
			if (!val.IsCurrentUserMachineAdmin())
			{
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException(SPResource.GetString("AdminVs401Message", new object[0])));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		SPUtility.Redirect(PageToRedirectOnCancel, (SPRedirectFlags)0, HttpContext.Current);
	}
}
