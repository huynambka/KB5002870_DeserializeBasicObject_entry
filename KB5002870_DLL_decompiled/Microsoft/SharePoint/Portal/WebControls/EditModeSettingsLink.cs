using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EditModeSettingsLink : Control, IDesignTimeHtmlProvider
{
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return StringResourceManager.GetString((LocStringId)1731);
	}

	protected override void Render(HtmlTextWriter output)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		PageInfo pageInfo = PageInfo.GetPageInfo();
		if (pageInfo != null && (pageInfo.IsInEditMode || pageInfo.CategoryId == Guid.Empty) && LocControlsHelper.ShouldShowSettingsDropDown(Page))
		{
			SettingsLink val = new SettingsLink();
			Controls.Add((Control)(object)val);
			((Control)(object)val).RenderControl(output);
			Controls.Remove((Control)(object)val);
		}
	}
}
