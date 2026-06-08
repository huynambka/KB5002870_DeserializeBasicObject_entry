using System;
using System.Collections;
using System.Web.UI;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class QuickLaunch : WebAdminPageBase
{
	protected ToolBarButton idNewNavNode;

	protected ToolBarButton BtnReorderNavNodes;

	protected ArrayList alLinkData = new ArrayList();

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected override void OnLoad(EventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		base.OnLoad(e);
		bool visible = false;
		SPNavigationNodeCollection quickLaunch = ((UnsecuredLayoutsPageBase)this).Web.Navigation.QuickLaunch;
		if (quickLaunch != null && ((SPBaseCollection)quickLaunch).Count > 0)
		{
			if (((SPBaseCollection)quickLaunch).Count > 1 || ((SPBaseCollection)quickLaunch[0].Children).Count > 1)
			{
				visible = true;
			}
			foreach (SPNavigationNode item in (SPBaseCollection)quickLaunch)
			{
				SPNavigationNode val = item;
				alLinkData.Add(new Triplet(val.Title, GenerateLink(val.Id), true));
				foreach (SPNavigationNode item2 in (SPBaseCollection)val.Children)
				{
					SPNavigationNode val2 = item2;
					alLinkData.Add(new Triplet(val2.Title, GenerateLink(val2.Id), false));
				}
			}
		}
		((Control)(object)idNewNavNode).Visible = quickLaunch != null && ((SPBaseCollection)quickLaunch).Count > 0;
		((Control)(object)BtnReorderNavNodes).Visible = visible;
	}

	private string GenerateLink(int id)
	{
		string text = CUtil.StrGetWebRelativePath((Page)(object)this) + "editnav.aspx";
		return text + "?ID=" + id + (IsMySiteQuickLaunchOrTopLinkItem() ? "&isMySiteQuickLaunchOrTopLinkItem=true" : "");
	}

	private bool IsMySiteQuickLaunchOrTopLinkItem()
	{
		return ((UnsecuredLayoutsPageBase)this).Web.WebTemplateId == 21;
	}
}
