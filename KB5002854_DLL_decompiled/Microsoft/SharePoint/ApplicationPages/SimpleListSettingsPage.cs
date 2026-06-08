using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SimpleListSettingsPage : ListEditPage
{
	protected TextBox TxtListTitle;

	protected TextBox TxtListDescription;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			TxtListTitle.Text = spList.Title;
			TxtListDescription.Text = spList.Description;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!((Page)(object)this).IsPostBack)
		{
			TxtListTitle.Focus();
		}
	}

	protected override void SetSectionLinks()
	{
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		spList.Title = TxtListTitle.Text;
		spList.Description = TxtListDescription.Text;
		spList.Update();
		SPUtility.Redirect(spList.DefaultViewUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}
}
