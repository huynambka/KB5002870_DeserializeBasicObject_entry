using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.ApplicationPages;

public class PasswordSettingsPage : OperationsPage
{
	protected TextBox txtEmailAddress;

	protected TextBox txtMonitoringDays;

	protected TextBox txtGuardTime;

	protected TextBox txtRetries;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			SPFarm local = SPFarm.Local;
			txtEmailAddress.Text = local.PasswordChangeEmailAddress;
			txtMonitoringDays.Text = local.DaysBeforePasswordExpirationToSendEmail.ToString();
			txtGuardTime.Text = local.PasswordChangeGuardTime.ToString();
			txtRetries.Text = local.PasswordChangeMaximumTries.ToString();
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		if (base.IsValid)
		{
			SPFarm local = SPFarm.Local;
			local.PasswordChangeEmailAddress = txtEmailAddress.Text.Trim();
			local.DaysBeforePasswordExpirationToSendEmail = int.Parse(txtMonitoringDays.Text.Trim());
			local.PasswordChangeGuardTime = int.Parse(txtGuardTime.Text.Trim());
			local.PasswordChangeMaximumTries = int.Parse(txtRetries.Text.Trim());
			((SPPersistedObject)local).Update();
			RedirectToOperationsPage();
		}
	}
}
