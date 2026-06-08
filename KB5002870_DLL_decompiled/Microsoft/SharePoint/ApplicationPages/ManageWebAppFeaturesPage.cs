using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageWebAppFeaturesPage : DialogAdminPageBase
{
	protected WebApplicationSelector Selector;

	protected FeatureActivator featact;

	protected Label lblPageDescription;

	protected override void OnLoad(EventArgs evtargs)
	{
		base.OnLoad(evtargs);
		OnSelectorContextChange(null, null);
		((Control)(object)Selector).Visible = !base.IsPopUI;
	}

	protected void OnSelectorContextChange(object objSender, EventArgs evtargs)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)(object)currentItem != (SPPersistedObject)null)
		{
			featact.WebApplication = currentItem;
		}
	}

	protected void BtnDone_Click(object sender, EventArgs e)
	{
		EndOperation(0);
	}
}
