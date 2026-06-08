using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CommunityModerationEdit : LayoutsPageBase
{
	protected ReportedCommentsControl ReportedComments;

	protected HtmlGenericControl AbuseReportsCount;

	protected PlaceHolder ListFormWebPartPlaceHolder;

	private SPWeb m_web;

	private SPList m_list;

	private int m_discussionItemId;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		((SPSecurableObject)m_web).CheckPermissions((SPBasePermissions)4096);
		m_list = m_web.Lists.GetList(SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List", (SPRequestParameterSource)2).Value, true);
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "ID", (SPRequestParameterSource)2);
		m_discussionItemId = 0;
		if (num.HasValue)
		{
			m_discussionItemId = num.Value;
			AddListFormWebPart();
		}
	}

	protected Control FindNestedControl(string id, Control parentControl)
	{
		if (parentControl.ID == id)
		{
			return parentControl;
		}
		foreach (Control control2 in parentControl.Controls)
		{
			Control control = FindNestedControl(id, control2);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}

	private void AddListFormWebPart()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListFormWebPart val = new ListFormWebPart();
		((Control)(object)val).ID = "idCommunityEditFormWebPart";
		((IListWebPart)val).ListId = m_list.ID;
		((IListWebPart)val).PageType = (PAGETYPE)6;
		val.ListItemId = m_discussionItemId;
		((Part)(object)val).ChromeType = PartChromeType.None;
		val.TemplateName = "CommunityModerationEditForm";
		ListFormWebPartPlaceHolder.Controls.Add((Control)(object)val);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		CssRegistration.Register(CommunitiesConstants.CommunitiesCssFile);
		AbuseReportsCount = (HtmlGenericControl)FindNestedControl("AbuseReportsCount", ((Control)(object)this).Page);
		ReportedComments = (ReportedCommentsControl)FindNestedControl("ReportedComments", ((Control)(object)this).Page);
		SPListItem itemById = m_list.GetItemById(m_discussionItemId);
		if (ReportedComments != null && AbuseReportsCount != null)
		{
			ReportedComments.DiscussionItem = itemById;
			AbuseReportsCount.InnerHtml = itemById[CommunitiesConstants.AbuseReports_Count_FieldId].ToString();
		}
	}
}
