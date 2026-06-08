using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WebPartPageSettingsPage : DialogAdminPageBase
{
	protected RadioButton RadSWPOn;

	protected RadioButton RadSWPOff;

	protected RadioButton RadP2POn;

	protected RadioButton RadP2POff;

	protected RadioButton RadGlobalCatalogOn;

	protected RadioButton RadGlobalCatalogOff;

	protected Button BtnRestore;

	protected Button BtnSubmit;

	protected Button BtnCancel;

	protected WebApplicationSelector Selector;

	public void OnContextChange(object sender, EventArgs e)
	{
		bool flag = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;
		BtnRestore.Enabled = flag;
		BtnSubmit.Enabled = flag;
		RadSWPOn.Enabled = flag;
		RadSWPOff.Enabled = flag;
		RadP2POn.Enabled = flag;
		RadP2POff.Enabled = flag;
		RadGlobalCatalogOn.Enabled = flag;
		RadGlobalCatalogOff.Enabled = flag;
		if (flag)
		{
			InitUIFromProperties();
		}
	}

	protected void InitUIFromProperties()
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		RadSWPOn.Checked = currentItem.AllowContributorsToEditScriptableParts;
		RadSWPOff.Checked = !RadSWPOn.Checked;
		RadP2POn.Checked = currentItem.AllowPartToPartCommunication;
		RadP2POff.Checked = !RadP2POn.Checked;
		RadGlobalCatalogOn.Checked = currentItem.AllowAccessToWebPartCatalog;
		RadGlobalCatalogOff.Checked = !RadGlobalCatalogOn.Checked;
	}

	protected void BtnRestore_Click(object sender, EventArgs e)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		currentItem.AllowPartToPartCommunication = true;
		currentItem.AllowAccessToWebPartCatalog = true;
		currentItem.AllowContributorsToEditScriptableParts = false;
		((SPPersistedObject)currentItem).Update();
		InitUIFromProperties();
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		currentItem.AllowPartToPartCommunication = RadP2POn.Checked;
		currentItem.AllowAccessToWebPartCatalog = RadGlobalCatalogOn.Checked;
		currentItem.AllowContributorsToEditScriptableParts = RadSWPOn.Checked;
		((SPPersistedObject)currentItem).Update();
		EndOperation(0);
	}
}
