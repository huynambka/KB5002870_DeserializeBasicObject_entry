using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AddIncomingUrlPage : IncomingUrlPage
{
	protected AlternateUrlCollectionSelector Selector;

	protected Button btnSave;

	protected override SPAlternateUrlCollection Collection => ((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem;

	protected void OnContextChange(object sender, EventArgs e)
	{
		btnSave.Enabled = (SPPersistedObject)(object)((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem != (SPPersistedObject)null;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		txtAlternateUrl.Focus();
	}
}
