using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AddAnAppPage : StorefrontBase
{
	internal override string PageName => "addanapp.aspx";

	public override RequestResources RequestResources => (RequestResources)(((UnsecuredLayoutsPageBase)this).RequestResources | 1);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).RedirectToOneDrivePageIfDonMTSettingIsOn();
		((LayoutsPageBase)this).OnPreInit(e);
		if (base.HasDataTask)
		{
			((Page)(object)this).MasterPageFile = "/" + SPUtility.ContextLayoutsFolder + "/minimal.master";
		}
		if (SPContext.Current.Web.IsAppWeb)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAnApp_UnavailableInAppWeb", new object[0]));
		}
		if (IsNotAvailableToUser())
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		task = GetFormParameter("task");
		fullPage = false;
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Storefront.js", false, true);
		if (!base.HasTask || base.HasRenderTask)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n{0}\r\n\r\nfunction _registerStorefrontScript()\r\n{{\r\n    SP.Storefront.StorefrontPublic.startWithDefault('{1}');\r\n}}\r\n\r\nExecuteOrDelayUntilScriptLoaded(_registerStorefrontScript, 'sp.storefront.js');", new object[2]
			{
				WriteStorefrontContext((StorefrontHugState)(-1)),
				"ManagementView"
			});
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "SPStorefrontAppMain", text);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPFeatureActivationManager.ProvisionFieldsAndContentTypes(((Control)(object)this).Context);
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	internal static bool IsNotAvailableToUser()
	{
		bool flag = ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)1073741824);
		bool flag2 = ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)2048);
		bool flag3 = SPAppAdministrationSecurityContext.CheckForInstallRights(SPContext.Current.Web);
		if (!flag2 && !flag)
		{
			return !flag3;
		}
		return false;
	}
}
