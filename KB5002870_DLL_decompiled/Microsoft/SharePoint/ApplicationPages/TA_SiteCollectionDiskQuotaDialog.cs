using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class TA_SiteCollectionDiskQuotaDialog : TenantAdminPageBase
{
	protected CheckBox CbStorageQuota;

	protected CheckBox CbStorageWarning;

	protected TextBox TxtStorageQuota;

	protected TextBox TxtStorageWarning;

	protected Label LabelDiskUsed;

	protected HiddenField HiddenSiteSelection;

	private uint bytesPerMB = 1048576u;

	private string siteUrl;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		CodeToRunElevated val = null;
		base.OnLoad(e);
		siteUrl = ParseSiteUrl(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "site"));
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				SPSite val2 = new SPSite(siteUrl);
				try
				{
					ValidateTargetSite(val2);
					LabelDiskUsed.Text = (val2.Usage.Storage / bytesPerMB).ToString("0.##");
					CbStorageQuota.Checked = val2.Quota.StorageMaximumLevel != 0;
					TxtStorageQuota.Text = (val2.Quota.StorageMaximumLevel / bytesPerMB).ToString("0.##");
					CbStorageWarning.Checked = val2.Quota.StorageWarningLevel != 0;
					TxtStorageWarning.Text = (val2.Quota.StorageWarningLevel / bytesPerMB).ToString("0.##");
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		SPUtility.ValidateFormDigest();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			SPSite val = new SPSite(siteUrl);
			try
			{
				ValidateTargetSite(val);
				SPQuota val2 = new SPQuota();
				val2.InitializeFromClone(val.Quota);
				val2.StorageMaximumLevel = (CbStorageQuota.Checked ? (Convert.ToInt64(TxtStorageQuota.Text) * bytesPerMB) : 0);
				val2.StorageWarningLevel = (CbStorageWarning.Checked ? (Convert.ToInt64(TxtStorageWarning.Text) * bytesPerMB) : 0);
				val.Quota = val2;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		((Page)(object)this).Response.Clear();
		((Page)(object)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(0, null);</script>");
		((Page)(object)this).Response.End();
	}
}
