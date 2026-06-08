using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class PrivacyPage : OperationsPage
{
	protected const string MetricsHelpUrl = "https://go.microsoft.com/fwlink/?LinkId=521839";

	protected Button BtnSave;

	protected RadioButton RadFarmTelemetryOn;

	protected RadioButton RadFarmTelemetryOff;

	protected TextBox MetricsEmailAddress;

	protected Label LabelErrorMessage;

	protected HyperLink MetricsHelpLink;

	protected RadioButton RadCollectErrors;

	protected RadioButton RadIgnoreErrors;

	protected CheckBox ChkErrorSilent;

	protected CheckBox ChkScriptErrors;

	protected RadioButton RadOnlineHelp;

	protected RadioButton RadLocalHelp;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		MetricsHelpLink.NavigateUrl = "https://go.microsoft.com/fwlink/?LinkId=521839";
		if (!base.IsPostBack)
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			RadFarmTelemetryOn.Checked = local.FarmTelemetryEnabled;
			RadFarmTelemetryOff.Checked = !local.FarmTelemetryEnabled;
			MetricsEmailAddress.Text = local.FarmTelemetryEmailAddress;
			RadCollectErrors.Checked = local.ErrorReportingEnabled;
			RadIgnoreErrors.Checked = !local.ErrorReportingEnabled;
			ChkErrorSilent.Checked = local.ErrorReportingAutomaticUpload;
			ChkScriptErrors.Checked = local.ScriptErrorReportingEnabled;
			RadOnlineHelp.Checked = SPWebService.AdministrationService.OnlineHelpEnabled;
			RadLocalHelp.Checked = !SPWebService.AdministrationService.OnlineHelpEnabled;
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		if (RadFarmTelemetryOn.Checked && !base.IsValid)
		{
			return;
		}
		SPDiagnosticsService local = SPDiagnosticsService.Local;
		if (RadFarmTelemetryOn.Checked)
		{
			try
			{
				local.EnableFarmTelemetry(MetricsEmailAddress.Text.Trim());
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
		SPLongOperation val = new SPLongOperation((Page)this);
		val.Begin();
		local.ErrorReportingEnabled = RadCollectErrors.Checked;
		if (local.ErrorReportingEnabled)
		{
			local.DownloadErrorReportingUpdates = true;
			local.ErrorReportingAutomaticUpload = ChkErrorSilent.Checked;
			local.ScriptErrorReportingEnabled = ChkScriptErrors.Checked;
		}
		else
		{
			local.DownloadErrorReportingUpdates = false;
			local.ErrorReportingAutomaticUpload = false;
			local.ScriptErrorReportingEnabled = false;
		}
		SPWebService.AdministrationService.OnlineHelpEnabled = RadOnlineHelp.Checked;
		((SPPersistedObject)SPWebService.AdministrationService).Update();
		((SPPersistedObject)local).Update();
		val.End(PageToRedirectOnOK, (SPRedirectFlags)16, Context, (string)null);
		RedirectOnOK();
	}
}
