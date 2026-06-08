using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MdsChromeControl
{
	internal static bool RenderDeltaNow(Control ctrl)
	{
		if (ctrl.Page is DeltaPage deltaPage)
		{
			return deltaPage.RenderDelta;
		}
		return false;
	}

	internal static void ValidateChromeControl(Control ctrl)
	{
		ValidateID(ctrl.ID);
	}

	private static void ValidateID(string ID)
	{
		if (string.IsNullOrEmpty(ID))
		{
			throw new ArgumentNullException("ID");
		}
	}

	public static void RegisterPageUpdateJson(string json, Control ctrl)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ValidateChromeControl(ctrl);
			if (RenderDeltaNow(ctrl))
			{
				SPPageContentManager.RegisterStartupScript(ctrl.Page, typeof(Page), "json" + ctrl.ID, "var data" + ctrl.ID + "= " + json + ";");
				RegisterPageUpdateOnLoad(ctrl);
			}
		}
	}

	internal static void RegisterPageUpdateOnLoad(Control ctrl)
	{
		SPPageContentManager.RegisterStartupScript(ctrl.Page, typeof(Page), "onload" + ctrl.ID, "_spBodyOnLoadFunctionNames.push('_cUpd" + ctrl.ID + "');");
	}

	public static void RegisterPageUpdateFunction(string function, Control ctrl)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ValidateChromeControl(ctrl);
			if (!RenderDeltaNow(ctrl))
			{
				SPPageContentManager.RegisterStartupScript(ctrl, typeof(Page), "updatemethod" + ctrl.ID, "function _cUpd" + ctrl.ID + "(){var myd = null; if (typeof(data" + ctrl.ID + ") != 'undefined') {myd = data" + ctrl.ID + ";} var myc = document.getElementById('" + ctrl.ClientID + "');_cUpdc" + ctrl.ID + "(myd, myc);}function _cUpdc" + ctrl.ID + "(data, ctrl){" + function + "}");
			}
		}
	}
}
