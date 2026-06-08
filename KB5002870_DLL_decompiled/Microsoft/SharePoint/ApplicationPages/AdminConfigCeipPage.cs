using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class AdminConfigCeipPage : DialogAdminPageBase
{
	protected const string PrivacyHelpUrl = "https://go.microsoft.com/fwlink/?LinkId=521839";

	protected RadioButton FarmTelemetryEnabled;

	protected RadioButton FarmTelemetryDisabled;

	protected TextBox TxtEmailAddress;

	protected HyperLink PrivacyHelpLink;

	protected Button BtnOK;

	protected Label LabelErrorMessage;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		PrivacyHelpLink.NavigateUrl = "https://go.microsoft.com/fwlink/?LinkId=521839";
		if (!base.IsPostBack)
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			FarmTelemetryEnabled.Checked = local.FarmTelemetryEnabled;
			TxtEmailAddress.Text = local.FarmTelemetryEmailAddress;
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		SPDiagnosticsService local = SPDiagnosticsService.Local;
		local.CEIPandWatsonPopupSeen = true;
		if (FarmTelemetryEnabled.Checked)
		{
			try
			{
				local.EnableFarmTelemetry(TxtEmailAddress.Text.Trim());
			}
			catch (FormatException ex)
			{
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(ex.Message);
				return;
			}
		}
		else
		{
			local.DisableFarmTelemetry();
		}
		local.ErrorReportingEnabled = FarmTelemetryEnabled.Checked;
		local.DownloadErrorReportingUpdates = FarmTelemetryEnabled.Checked;
		local.ErrorReportingAutomaticUpload = FarmTelemetryEnabled.Checked;
		local.ScriptErrorReportingEnabled = FarmTelemetryEnabled.Checked;
		((SPPersistedObject)local).Update();
		EndOperation();
	}
}
