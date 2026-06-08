using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TopNavigation : WebAdminPageBase
{
	protected Repeater rptrNavNodes;

	protected ToolBarButton idNewNavNode;

	protected ToolBarButton BtnReorderNavNodes;

	protected ToolBarButton BtnInheritTopNav;

	protected ToolBarButton BtnUniqueTopNav;

	protected Label LblPageDescription;

	protected HtmlInputHidden hdnOperation;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected override void OnLoad(EventArgs e)
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack)
		{
			bool flag = true;
			string value = hdnOperation.Value;
			if (value == "topnavInherit")
			{
				((UnsecuredLayoutsPageBase)this).Web.Navigation.UseShared = true;
			}
			else if (value == "topnavUnique")
			{
				((UnsecuredLayoutsPageBase)this).Web.Navigation.UseShared = false;
			}
			else
			{
				flag = false;
			}
			if (flag)
			{
				SPUtility.Redirect("topnav.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
			}
		}
		hdnOperation.Value = string.Empty;
		bool flag2 = ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb || !((UnsecuredLayoutsPageBase)this).Web.Navigation.UseShared;
		((Control)(object)idNewNavNode).Visible = flag2;
		((Control)(object)BtnUniqueTopNav).Visible = !flag2;
		((Control)(object)BtnInheritTopNav).Visible = !((UnsecuredLayoutsPageBase)this).Web.IsRootWeb && !((UnsecuredLayoutsPageBase)this).Web.Navigation.UseShared;
		string text = (((UnsecuredLayoutsPageBase)this).Web.Navigation.UseShared ? "topnav_pagedescriptionWebInherit" : "topnav_description");
		LblPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString(text, new object[0]));
		ArrayList arrayList = null;
		SPNavigationNodeCollection val = (((UnsecuredLayoutsPageBase)this).Web.Navigation.UseShared ? null : ((UnsecuredLayoutsPageBase)this).Web.Navigation.TopNavigationBar);
		if (val != null && ((SPBaseCollection)val).Count > 0)
		{
			arrayList = new ArrayList();
			foreach (SPNavigationNode item in (SPBaseCollection)val)
			{
				SPNavigationNode val2 = item;
				arrayList.Add(new Pair(val2.Title, GenerateLink(val2.Id)));
			}
		}
		((Control)(object)BtnReorderNavNodes).Visible = flag2 && arrayList != null && arrayList.Count > 1;
		rptrNavNodes.DataSource = arrayList;
		rptrNavNodes.DataBind();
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
