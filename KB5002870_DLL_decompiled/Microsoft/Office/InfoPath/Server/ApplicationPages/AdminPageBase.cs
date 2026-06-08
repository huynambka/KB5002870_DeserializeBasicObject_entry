using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AdminPageBase : GlobalAdminPageBase
{
	private const string AdminDefaultHelpKey = "IFSAdminHelp";

	private const string HelpOverrideScriptId = "HelpOverrideKey";

	private SPWeb _web;

	protected virtual bool RequireMachineAdminRights => false;

	protected virtual string HelpOverrideKey => "IFSAdminHelp";

	internal SPWeb Web
	{
		get
		{
			if (_web == null)
			{
				_web = SPControl.GetContextWeb(((Control)(object)this).Context);
			}
			return _web;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (!FormServer.IsPremium)
		{
			Send404();
		}
		using (new GlobalStorageSingleContext())
		{
			CultureUtils.BypassCultureVerificationForRequest();
		}
		SPGlobalAdmin val = new SPGlobalAdmin();
		try
		{
			if (RequireMachineAdminRights && !val.IsCurrentUserMachineAdmin())
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminPagesErrorLocalAdminRequired);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((GlobalAdminPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)this).OnPreRender(e);
		if (!string.IsNullOrEmpty(HelpOverrideKey))
		{
			string script = string.Format(CultureInfo.InvariantCulture, "<SCRIPT type=\"text/javascript\">var navBarHelpOverrideKey = \"{0}\";</SCRIPT>", new object[1] { HelpOverrideKey });
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((Control)(object)this).Page.GetType(), "HelpOverrideKey", script);
		}
	}

	protected void HandleFinish()
	{
		((GlobalAdminPageBase)this).RedirectOnOK();
	}

	internal static void ReportError(string errorText)
	{
		SPUtility.TransferToErrorPage(errorText);
	}

	internal static void Send401(HttpResponse response)
	{
		response.Clear();
		response.StatusCode = 401;
		response.Write("401 UNAUTHORIZED");
		response.End();
	}

	internal static void Send404()
	{
		throw new FileNotFoundException();
	}

	internal static SPSite ActivationSiteByLocation(string siteLocation, FormTemplate formTemplate)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004f: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		SPSite val = null;
		if (!Uri.TryCreate(siteLocation, UriKind.RelativeOrAbsolute, out var result) || !result.IsAbsoluteUri)
		{
			ReportError(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminPagesErrorSiteNotFound), new object[2] { formTemplate.OriginalFileName, siteLocation }));
		}
		try
		{
			SPSite val2 = new SPSite(siteLocation);
			val = val2;
			SPSite val3 = val2;
			try
			{
				val = new SPSite(val.ID);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			ReportError(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminPagesErrorSiteNotFound), new object[2] { formTemplate.OriginalFileName, siteLocation }));
		}
		return val;
	}
}
