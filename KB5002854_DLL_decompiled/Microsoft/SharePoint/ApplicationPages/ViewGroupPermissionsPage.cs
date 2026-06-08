using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ViewGroupPermissionsPage : WebAdminPageBase
{
	protected GroupPermissions GroupPerm;

	protected Label LabelGroupName;

	protected PlaceHolder PanelNoPerm;

	protected Button BtnClose;

	private SPGroup m_group;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)(object)this).EnableViewStateMac = true;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(3549325u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "ViewGroupPermissionsPage.OnInit: start");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "ID");
		if (!num.HasValue || num.Value < 0)
		{
			throw new SPException(SPResource.GetString("InvalidQueryString", new object[1] { "ID" }));
		}
		m_group = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups.GetByID(num.Value);
		LabelGroupName.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)m_group).Name);
		if (GroupPermissions.DoesCurrentUserHavePermission(((UnsecuredLayoutsPageBase)this).Web, m_group))
		{
			((Control)(object)GroupPerm).Visible = true;
			GroupPerm.GroupId = num.Value;
		}
		else
		{
			PanelNoPerm.Visible = true;
		}
		ULS.SendTraceTag(3549326u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "ViewGroupPermissionsPage.OnInit: success");
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)(object)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (BtnClose != null)
		{
			((Page)(object)this).SetFocus((Control)BtnClose);
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected void BtnClose_Click(object sender, EventArgs e)
	{
		if (m_group != null)
		{
			string layoutsRelativeGroupMembershipPage = CUtil.GetLayoutsRelativeGroupMembershipPage((SPMember)(object)m_group);
			SPUtility.Redirect(layoutsRelativeGroupMembershipPage, (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}
}
