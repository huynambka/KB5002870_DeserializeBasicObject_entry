using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class AntiVirusConfigPage : OperationsPage
{
	protected CheckBox ChkDownloadEnabled;

	protected CheckBox ChkUploadEnabled;

	protected CheckBox ChkCleaningEnabled;

	protected CheckBox ChkAllowDownload;

	protected TextBox TxtTimeout;

	protected TextBox TxtThreads;

	protected RequiredFieldValidator ReqValThreads;

	protected RangeValidator RangeValThreads;

	protected RequiredFieldValidator ReqValTimeout;

	protected RangeValidator RangeValTimeout;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			try
			{
				SPAntivirusSettings antivirusSettings = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>().AntivirusSettings;
				ChkDownloadEnabled.Checked = antivirusSettings.DownloadScanEnabled;
				ChkUploadEnabled.Checked = antivirusSettings.UploadScanEnabled;
				ChkCleaningEnabled.Checked = antivirusSettings.CleaningEnabled;
				ChkAllowDownload.Checked = antivirusSettings.AllowDownload;
				TxtTimeout.Text = SPHttpUtility.NoEncode((object)antivirusSettings.Timeout.TotalSeconds);
				TxtThreads.Text = SPHttpUtility.NoEncode((object)antivirusSettings.NumberOfThreads);
			}
			catch
			{
				ChkDownloadEnabled.Checked = false;
				ChkUploadEnabled.Checked = false;
				ChkCleaningEnabled.Checked = false;
				TxtTimeout.Text = "300";
				TxtThreads.Text = "5";
			}
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
			SPAntivirusSettings antivirusSettings = value.AntivirusSettings;
			antivirusSettings.DownloadScanEnabled = ChkDownloadEnabled.Checked;
			antivirusSettings.UploadScanEnabled = ChkUploadEnabled.Checked;
			antivirusSettings.AllowDownload = ChkAllowDownload.Checked;
			if (antivirusSettings.DownloadScanEnabled || antivirusSettings.UploadScanEnabled)
			{
				antivirusSettings.CleaningEnabled = ChkCleaningEnabled.Checked;
				antivirusSettings.Timeout = new TimeSpan(0, 0, int.Parse(TxtTimeout.Text));
				antivirusSettings.NumberOfThreads = int.Parse(TxtThreads.Text);
			}
			else
			{
				antivirusSettings.CleaningEnabled = false;
			}
			antivirusSettings.SetVendorId();
			antivirusSettings.IncrementVendorUpdateCount();
			((SPPersistedObject)value).Update();
			RedirectToOperationsPage();
		}
	}

	public override void Validate()
	{
		bool enabled = ChkDownloadEnabled.Checked || ChkUploadEnabled.Checked;
		ReqValThreads.Enabled = enabled;
		ReqValTimeout.Enabled = enabled;
		RangeValThreads.Enabled = enabled;
		RangeValTimeout.Enabled = enabled;
		base.Validate();
	}
}
