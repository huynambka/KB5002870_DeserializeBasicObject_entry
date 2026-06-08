using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RTEV4Action : ConsoleAction
{
	private const string RteRenderingFlag = "SPRteRendering";

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.EditingTools.CPEditTab" };
	}

	public override void RegisterClientData()
	{
		HtmlEditor.DownloadPubRteFilesOnDemand(Page);
	}

	protected override bool ShouldRenderWithoutTabs()
	{
		return IsRteRenderingInEditMode();
	}

	public override bool IsCurrentlyEnabled()
	{
		if (SkipRteRegistration(Page))
		{
			return false;
		}
		return true;
	}

	internal static bool IsRteRenderingInEditMode()
	{
		HttpContext current = HttpContext.Current;
		if (current != null && current.Items.Contains("SPRteRendering"))
		{
			try
			{
				return (bool)current.Items["SPRteRendering"];
			}
			catch (InvalidCastException)
			{
			}
		}
		return false;
	}

	internal static bool SkipRteRegistration(Page page)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (page is WikiEditPage && !IsRteRenderingInEditMode())
		{
			return (int)ConsoleUtilities.FormContextMode != 2;
		}
		return false;
	}
}
