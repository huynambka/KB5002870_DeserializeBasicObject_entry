using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectCrossFirewallAccessZonePage : OperationsPage
{
	protected UrlZonePicker CrossFirewallUrlZonePicker;

	protected Button BtnSave;

	protected WebApplicationSelector Selector;

	private SPWebApplication CurrentWebApplication => ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;

	public void OnContextChange(object sender, EventArgs e)
	{
		if (BtnSave.Enabled = (SPPersistedObject)null != (SPPersistedObject)(object)CurrentWebApplication)
		{
			CrossFirewallUrlZonePicker.WebApplication = CurrentWebApplication;
			SelectCurrentUrlZoneItem();
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		ListItem selectedItem = ((ListControl)(object)CrossFirewallUrlZonePicker).SelectedItem;
		if (selectedItem != null)
		{
			int num = Convert.ToInt32(selectedItem.Value, CultureInfo.InvariantCulture);
			if (num == -1)
			{
				CurrentWebApplication.ExternalUrlZone = null;
			}
			else
			{
				CurrentWebApplication.ExternalUrlZone = (SPUrlZone)num;
			}
			((SPPersistedObject)CurrentWebApplication).Update();
			RedirectToApplicationManagementPage();
		}
	}

	private void SelectCurrentUrlZoneItem()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected I4, but got Unknown
		SPUrlZone? val = (((SPPersistedObject)null != (SPPersistedObject)(object)CurrentWebApplication) ? CurrentWebApplication.ExternalUrlZone : ((SPUrlZone?)null));
		if (!val.HasValue)
		{
			((ListControl)(object)CrossFirewallUrlZonePicker).SelectedIndex = 0;
			return;
		}
		string value = Convert.ToString((uint)(int)val.Value, CultureInfo.InvariantCulture);
		ListItem listItem = ((ListControl)(object)CrossFirewallUrlZonePicker).Items.FindByValue(value);
		if (listItem != null)
		{
			listItem.Selected = true;
		}
	}
}
