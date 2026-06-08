using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DeleteWebApplicationPage : DialogAdminPageBase
{
	protected InputFormRadioButton RadNotDeleteContent;

	protected InputFormRadioButton RadDeleteContent;

	protected InputFormRadioButton RadNotDeleteIisWebSites;

	protected InputFormRadioButton RadDeleteIisWebSites;

	protected WebApplicationSelector Selector;

	protected Button BtnDeleteApp;

	protected override bool AccessibleBySharePointAdminGroup => false;

	protected void OnContextChange(object sender, EventArgs e)
	{
		BtnDeleteApp.Enabled = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		currentItem.UnprovisionGlobally(((CheckBox)(object)RadDeleteIisWebSites).Checked);
		if (((CheckBox)(object)RadDeleteContent).Checked)
		{
			foreach (SPContentDatabase contentDatabase in currentItem.ContentDatabases)
			{
				((SPPersistedObject)contentDatabase).Unprovision();
			}
		}
		((SPPersistedObject)currentItem).Delete();
		EndOperation();
	}
}
