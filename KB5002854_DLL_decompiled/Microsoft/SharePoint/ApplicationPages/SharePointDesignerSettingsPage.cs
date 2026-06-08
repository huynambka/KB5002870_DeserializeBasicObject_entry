using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SharePointDesignerSettingsPage : WebAdminPageBase
{
	protected CheckBox cbxAllowDesigner;

	protected CheckBox cbxAllowRevertFromTemplate;

	protected CheckBox cbxAllowMasterPageEditing;

	protected CheckBox cbxShowURLStructure;

	protected Label lblAllowDesignerDisabled;

	protected Label lblAllowRevertFromTemplateDisabled;

	protected Label lblAllowMasterPageEditingDisabled;

	protected Label lblShowURLStructureDisabled;

	protected Button BtnOK;

	protected override bool RequireSiteAdministrator => true;

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		if (!((Page)(object)this).IsPostBack)
		{
			OnContextChange(null, null);
		}
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		SPWebApplication webApplication = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication;
		cbxAllowDesigner.Enabled = webApplication.AllowDesigner;
		cbxAllowRevertFromTemplate.Enabled = webApplication.AllowRevertFromTemplate;
		cbxAllowMasterPageEditing.Enabled = webApplication.AllowMasterPageEditing;
		cbxShowURLStructure.Enabled = webApplication.ShowURLStructure;
		BtnOK.Enabled = webApplication.AllowDesigner || webApplication.AllowRevertFromTemplate || webApplication.AllowMasterPageEditing || webApplication.ShowURLStructure;
		cbxAllowDesigner.Checked = ((UnsecuredLayoutsPageBase)this).Web.Site.AllowDesigner;
		lblAllowDesignerDisabled.Visible = !webApplication.AllowDesigner;
		cbxAllowRevertFromTemplate.Checked = ((UnsecuredLayoutsPageBase)this).Web.Site.AllowRevertFromTemplate;
		lblAllowRevertFromTemplateDisabled.Visible = !webApplication.AllowRevertFromTemplate;
		cbxAllowMasterPageEditing.Checked = ((UnsecuredLayoutsPageBase)this).Web.Site.AllowMasterPageEditing;
		lblAllowMasterPageEditingDisabled.Visible = !webApplication.AllowMasterPageEditing;
		cbxShowURLStructure.Checked = ((UnsecuredLayoutsPageBase)this).Web.Site.ShowURLStructure;
		lblShowURLStructureDisabled.Visible = !webApplication.ShowURLStructure;
	}

	protected void BtnOK_Click(object sender, EventArgs args)
	{
		try
		{
			if (cbxAllowDesigner.Enabled)
			{
				((UnsecuredLayoutsPageBase)this).Web.Site.AllowDesigner = cbxAllowDesigner.Checked;
			}
			if (cbxAllowRevertFromTemplate.Enabled)
			{
				((UnsecuredLayoutsPageBase)this).Web.Site.AllowRevertFromTemplate = cbxAllowRevertFromTemplate.Checked;
			}
			if (cbxAllowMasterPageEditing.Enabled)
			{
				((UnsecuredLayoutsPageBase)this).Web.Site.AllowMasterPageEditing = cbxAllowMasterPageEditing.Checked;
			}
			if (cbxShowURLStructure.Enabled)
			{
				((UnsecuredLayoutsPageBase)this).Web.Site.ShowURLStructure = cbxShowURLStructure.Checked;
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
