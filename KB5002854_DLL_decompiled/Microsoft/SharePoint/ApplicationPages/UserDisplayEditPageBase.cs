using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UserDisplayEditPageBase : LayoutsPageBase
{
	protected FormComponent UserListForm;

	protected Label LabelTitle;

	private int m_userid;

	protected int UserId
	{
		get
		{
			return m_userid;
		}
		set
		{
			m_userid = value;
		}
	}

	public override RequestResources RequestResources
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			RequestResources requestResources = ((UnsecuredLayoutsPageBase)this).RequestResources;
			return (RequestResources)(requestResources | 1);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "ID"))
		{
			num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "ID") ?? 0;
			if (num <= 0)
			{
				throw new SPException(SPResource.GetString("InvalidQueryString", new object[1] { "ID" }));
			}
		}
		else
		{
			num = ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID;
			if (num <= 0)
			{
				throw new SPException(SPResource.GetString("InvalidQueryString", new object[1] { "ID" }));
			}
			UserListForm.ItemId = num;
		}
		UserId = num;
		UserListForm.ListId = ((UnsecuredLayoutsPageBase)this).Web.SiteUserInfoList.ID;
		UserListForm.ComponentRequiresPostback = false;
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			LabelTitle.Text = SPHttpUtility.HtmlEncode((string)((SPItem)UserListForm.ListItem)["Title"]) + "&#160;-&#160;" + SPHttpUtility.HtmlEncode((string)((SPItem)UserListForm.ListItem)["Name"]);
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}
}
