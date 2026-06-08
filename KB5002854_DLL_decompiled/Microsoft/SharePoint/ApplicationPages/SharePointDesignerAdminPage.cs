using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SharePointDesignerAdminPage : DialogAdminPageBase
{
	protected CheckBox cbxAllowDesigner;

	protected CheckBox cbxAllowRevertFromTemplate;

	protected CheckBox cbxAllowMasterPageEditing;

	protected CheckBox cbxShowURLStructure;

	protected WebApplicationSelector Selector;

	protected Button BtnOK;

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		if (!base.IsPostBack)
		{
			OnContextChange(null, null);
		}
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		bool flag = (SPPersistedObject)(object)currentItem != (SPPersistedObject)null;
		cbxAllowDesigner.Enabled = flag;
		cbxAllowRevertFromTemplate.Enabled = flag;
		cbxAllowMasterPageEditing.Enabled = flag;
		cbxShowURLStructure.Enabled = flag;
		BtnOK.Enabled = flag;
		if (flag)
		{
			cbxAllowDesigner.Checked = currentItem.AllowDesigner;
			cbxAllowRevertFromTemplate.Checked = currentItem.AllowRevertFromTemplate;
			cbxAllowMasterPageEditing.Checked = currentItem.AllowMasterPageEditing;
			cbxShowURLStructure.Checked = currentItem.ShowURLStructure;
		}
	}

	protected void BtnOK_Click(object sender, EventArgs args)
	{
		if (cbxAllowDesigner.Enabled)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.AllowDesigner = cbxAllowDesigner.Checked;
		}
		if (cbxAllowRevertFromTemplate.Enabled)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.AllowRevertFromTemplate = cbxAllowRevertFromTemplate.Checked;
		}
		if (cbxAllowMasterPageEditing.Enabled)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.AllowMasterPageEditing = cbxAllowMasterPageEditing.Checked;
		}
		if (cbxShowURLStructure.Enabled)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ShowURLStructure = cbxShowURLStructure.Checked;
		}
		((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Update();
		EndOperation();
	}
}
