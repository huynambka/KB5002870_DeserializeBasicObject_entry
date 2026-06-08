using System;
using System.Threading;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteQuotaPage : ApplicationsManagementPage
{
	protected TextBox TxtStorageQuota;

	protected TextBox TxtStorageWarning;

	protected TextBox TxtUserQuota;

	protected TextBox TxtUserCodeMaximum;

	protected TextBox TxtUserCodeWarning;

	protected DropDownList DdlQuotaTemplateName;

	protected CheckBox CbStorageQuota;

	protected CheckBox CbStorageWarning;

	protected CheckBox CbUserQuota;

	protected CheckBox CbUserCodeWarning;

	protected TextBox TxtLockIssueCode;

	protected Button BtnSiteUpdateQuota;

	protected Label LabelSiteOwner;

	protected Label LabelDiskUsed;

	protected Label LabelUsers;

	protected Label LblLockIssueCode;

	protected Label LabelCurrentResourceUsage;

	protected Label LabelAverageResourceUsage;

	protected Label LabelAverageResourceUsageWindow;

	protected Label LabelSiteMaintenanceMode;

	protected PlaceHolder PanelUserQuotaSettings;

	protected InputFormRangeValidator RangeTxtStorageQuota;

	protected InputFormRangeValidator RangeTxtUserQuota;

	protected InputFormRangeValidator RangeTxtStorageWarning;

	protected InputFormRangeValidator RangeTxtUserCodeMaximum;

	protected InputFormRangeValidator RangeTxtUserCodeWarning;

	protected InputFormCompareValidator CompareToTxtUserCodeWarning;

	protected SiteAdministrationSelector Selector;

	protected InputFormControl InputFormLockReason;

	protected InputFormRadioButton RbNoLock;

	protected InputFormRadioButton RbAddLock;

	protected InputFormRadioButton RbWriteLock;

	protected InputFormRadioButton RbReadLock;

	protected CheckBox CbArchived;

	protected CheckBox CbReadOnlyMode;

	public bool bNotStandalone;

	private SPGlobalConfig m_Config;

	private uint bytesPerMB = 1048576u;

	private string IndividualQuotaTemplate = SPResource.GetString("IndividualQuota", new object[0]);

	private bool ValidSiteSelected => SelectedSite != null;

	private SPGlobalConfig Config
	{
		get
		{
			if (m_Config == null)
			{
				m_Config = base.GlobalAdmin.Config;
			}
			return m_Config;
		}
	}

	private SPSiteAdministration SelectedSite => ((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem;

	private string SelectedQuotaTemplateName
	{
		get
		{
			if (DdlQuotaTemplateName.SelectedItem != null)
			{
				return DdlQuotaTemplateName.SelectedItem.Value;
			}
			return null;
		}
	}

	private bool IsDatabaseReadOnly
	{
		get
		{
			if (ValidSiteSelected && SelectedSite.ReadOnly && SelectedSite.WriteLocked)
			{
				return ((SPDatabase)SelectedSite.ContentDatabase).IsReadOnly;
			}
			return false;
		}
	}

	private bool IsSiteInMaintenanceMode
	{
		get
		{
			if (ValidSiteSelected)
			{
				return SelectedSite.MaintenanceMode;
			}
			return false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		int selectedIndex = ((SelectedQuotaTemplateName != null) ? DdlQuotaTemplateName.SelectedIndex : (bNotStandalone ? (-1) : 0));
		DdlQuotaTemplateName.Items.Clear();
		if (!bNotStandalone)
		{
			DdlQuotaTemplateName.Items.Add(new ListItem(SPHttpUtility.NoEncode(IndividualQuotaTemplate), SPHttpUtility.NoEncode(IndividualQuotaTemplate)));
		}
		foreach (SPQuotaTemplate item in (SPBaseCollection)Config.QuotaTemplates)
		{
			SPQuotaTemplate val = item;
			DdlQuotaTemplateName.Items.Add(new ListItem(SPHttpUtility.NoEncode(val.Name), SPHttpUtility.NoEncode(val.Name)));
		}
		DdlQuotaTemplateName.SelectedIndex = selectedIndex;
		SetSiteQuotaToSelector();
		SetFormValues();
		SetControls();
	}

	public override void Validate()
	{
		if (CbUserCodeWarning.Enabled && CbUserCodeWarning.Checked)
		{
			((WebControl)(object)CompareToTxtUserCodeWarning).Enabled = true;
		}
		else
		{
			((WebControl)(object)CompareToTxtUserCodeWarning).Enabled = false;
		}
		base.Validate();
	}

	protected void SetSiteQuotaToSelector()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (!ValidSiteSelected)
		{
			return;
		}
		string text = null;
		foreach (SPQuotaTemplate item in (SPBaseCollection)Config.QuotaTemplates)
		{
			SPQuotaTemplate val = item;
			if (((SPQuota)val).QuotaID == SelectedSite.Quota.QuotaID)
			{
				text = val.Name;
				break;
			}
		}
		if (text == null)
		{
			text = IndividualQuotaTemplate;
		}
		for (int i = 0; i < DdlQuotaTemplateName.Items.Count; i++)
		{
			if (text == DdlQuotaTemplateName.Items[i].Text)
			{
				DdlQuotaTemplateName.SelectedIndex = i;
				break;
			}
		}
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		PanelUserQuotaSettings.Visible = ValidSiteSelected && base.GlobalAdmin.AccountCreationModeEnabled;
		SetSiteQuotaToSelector();
		SetFormValues();
		SetControls();
	}

	protected void SetControls()
	{
		if (!IsSiteInMaintenanceMode)
		{
			DdlQuotaTemplateName.Enabled = ValidSiteSelected;
			BtnSiteUpdateQuota.Enabled = ValidSiteSelected;
			SetEditableControls(ValidSiteSelected && SelectedQuotaTemplateName == IndividualQuotaTemplate);
		}
		else
		{
			DdlQuotaTemplateName.Enabled = false;
			BtnSiteUpdateQuota.Enabled = false;
			SetEditableControls(b: false);
		}
	}

	protected void SetEditableControls(bool b)
	{
		CbStorageQuota.Enabled = b;
		CbStorageWarning.Enabled = b;
		CbUserQuota.Enabled = b;
		CbUserCodeWarning.Enabled = b;
		if (!b)
		{
			TxtStorageWarning.Enabled = b;
			TxtUserQuota.Enabled = b;
			TxtStorageQuota.Enabled = b;
			TxtUserCodeMaximum.Enabled = b;
			TxtUserCodeWarning.Enabled = b;
		}
		else
		{
			TxtStorageQuota.Enabled = CbStorageQuota.Checked;
			TxtStorageWarning.Enabled = CbStorageWarning.Checked;
			TxtUserCodeMaximum.Enabled = true;
			TxtUserCodeWarning.Enabled = CbUserCodeWarning.Checked;
		}
	}

	private string FormatResourceQuota(double dblQuota)
	{
		return dblQuota.ToString("0.###", Thread.CurrentThread.CurrentCulture);
	}

	protected void SetFormValues()
	{
		if (!ValidSiteSelected)
		{
			return;
		}
		LabelSiteOwner.Text = SPHttpUtility.HtmlEncode(SelectedSite.OwnerLoginName);
		LabelDiskUsed.Text = SPHttpUtility.NoEncode((object)((SelectedSite.DiskUsed + 524288) / 1048576));
		LabelUsers.Text = SPHttpUtility.NoEncode((object)SelectedSite.UsersCount);
		LabelCurrentResourceUsage.Text = SPHttpUtility.NoEncode(FormatResourceQuota(SelectedSite.CurrentResourceUsage));
		LabelAverageResourceUsage.Text = SPHttpUtility.NoEncode(FormatResourceQuota(SelectedSite.AverageResourceUsage));
		int num = 0;
		try
		{
			SPUserCodeService local = SPUserCodeService.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				num = local.ResourceUsageRetentionDays;
			}
		}
		catch
		{
		}
		string text = num.ToString(Thread.CurrentThread.CurrentCulture);
		LabelAverageResourceUsageWindow.Text = SPHttpUtility.NoEncode(text);
		SPQuota val = null;
		val = (SPQuota)((!(SelectedQuotaTemplateName == IndividualQuotaTemplate)) ? ((object)Config.QuotaTemplates[SelectedQuotaTemplateName]) : ((object)SelectedSite.Quota));
		CbStorageQuota.Checked = val.StorageMaximumLevel != 0;
		CbStorageWarning.Checked = val.StorageWarningLevel != 0;
		CbUserQuota.Checked = val.InvitedUserMaximumLevel != 0;
		CbUserCodeWarning.Checked = val.UserCodeWarningLevel != 0.0;
		TxtStorageQuota.Text = SPHttpUtility.NoEncode((object)((val.StorageMaximumLevel / bytesPerMB == 0 && val.StorageMaximumLevel != 0) ? 1 : (val.StorageMaximumLevel / bytesPerMB)));
		TxtStorageWarning.Text = SPHttpUtility.NoEncode((object)((val.StorageWarningLevel / bytesPerMB == 0 && val.StorageWarningLevel != 0) ? 1 : (val.StorageWarningLevel / bytesPerMB)));
		TxtUserQuota.Text = SPHttpUtility.NoEncode((object)val.InvitedUserMaximumLevel);
		TxtUserCodeMaximum.Text = SPHttpUtility.NoEncode((object)val.UserCodeMaximumLevel);
		TxtUserCodeWarning.Text = SPHttpUtility.NoEncode((object)val.UserCodeWarningLevel);
		((CheckBox)(object)RbReadLock).Checked = SelectedSite.ReadLocked;
		((CheckBox)(object)RbAddLock).Checked = !SelectedSite.ReadLocked && SelectedSite.WriteLocked && !SelectedSite.ReadOnly;
		((CheckBox)(object)RbWriteLock).Checked = !SelectedSite.ReadLocked && SelectedSite.ReadOnly;
		((CheckBox)(object)RbNoLock).Checked = !SelectedSite.ReadLocked && !SelectedSite.WriteLocked && !SelectedSite.ReadOnly;
		CbArchived.Checked = SelectedSite.Archived;
		CbReadOnlyMode.Checked = SelectedSite.ReadOnlyMode;
		TxtLockIssueCode.TextMode = TextBoxMode.MultiLine;
		TxtLockIssueCode.Text = SPHttpUtility.NoEncode(SelectedSite.LockIssue);
		if (IsSiteInMaintenanceMode)
		{
			if (IsDatabaseReadOnly)
			{
				LabelSiteMaintenanceMode.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ContentDatabaseReadOnly", new object[0]));
			}
			else
			{
				LabelSiteMaintenanceMode.Text = SPHttpUtility.HtmlEncode(GetResource("sitequota_maintenanceMode"));
			}
			LabelSiteMaintenanceMode.Visible = true;
			((WebControl)(object)RbNoLock).Enabled = false;
			((WebControl)(object)RbAddLock).Enabled = false;
			((WebControl)(object)RbWriteLock).Enabled = false;
			((WebControl)(object)RbReadLock).Enabled = false;
			TxtLockIssueCode.Enabled = false;
		}
		else
		{
			LabelSiteMaintenanceMode.Visible = false;
		}
	}

	protected void QTIndexChanged(object sender, EventArgs e)
	{
		SetFormValues();
		SetControls();
	}

	protected void BtnSiteUpdateQuota_Click(object sender, EventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (base.IsValid && ValidSiteSelected)
		{
			SPQuota val = null;
			if (SelectedQuotaTemplateName != null)
			{
				val = (SPQuota)(object)Config.QuotaTemplates[SelectedQuotaTemplateName];
			}
			if (val == null)
			{
				val = new SPQuota();
				val.StorageMaximumLevel = (CbStorageQuota.Checked ? (Convert.ToInt64(TxtStorageQuota.Text) * bytesPerMB) : 0);
				val.StorageWarningLevel = (CbStorageWarning.Checked ? (Convert.ToInt64(TxtStorageWarning.Text) * bytesPerMB) : 0);
				val.InvitedUserMaximumLevel = ((CbUserQuota.Checked && base.GlobalAdmin.AccountCreationModeEnabled) ? Convert.ToInt32(TxtUserQuota.Text) : 0);
				val.UserCodeMaximumLevel = Convert.ToDouble(TxtUserCodeMaximum.Text);
				val.UserCodeWarningLevel = (CbUserCodeWarning.Checked ? Convert.ToDouble(TxtUserCodeWarning.Text) : 0.0);
			}
			SelectedSite.Quota = val;
			((ContextSelector<SPSiteAdministration>)(object)Selector).RefreshCurrentItem();
			if (((CheckBox)(object)RbNoLock).Checked)
			{
				SelectedSite.ReadLocked = false;
				SelectedSite.WriteLocked = false;
				SelectedSite.ReadOnlyMode = false;
				SelectedSite.Archived = false;
				TxtLockIssueCode.Text = string.Empty;
			}
			else if (((CheckBox)(object)RbWriteLock).Checked)
			{
				SelectedSite.ReadLocked = false;
				SelectedSite.WriteLocked = true;
				SelectedSite.ReadOnlyMode = CbReadOnlyMode.Checked;
				SelectedSite.Archived = CbArchived.Checked;
			}
			else if (((CheckBox)(object)RbAddLock).Checked)
			{
				SelectedSite.ReadLocked = false;
				SelectedSite.ReadOnlyMode = false;
				SelectedSite.Archived = false;
				SelectedSite.WriteLocked = true;
			}
			else if (((CheckBox)(object)RbReadLock).Checked)
			{
				SelectedSite.ReadOnlyMode = false;
				SelectedSite.Archived = false;
				SelectedSite.ReadLocked = true;
				SelectedSite.WriteLocked = true;
			}
			SelectedSite.LockIssue = TxtLockIssueCode.Text;
			RedirectToApplicationManagementPage();
		}
	}
}
