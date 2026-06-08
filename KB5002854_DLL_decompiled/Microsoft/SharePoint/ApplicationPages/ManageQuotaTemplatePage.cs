using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageQuotaTemplatePage : ApplicationsManagementPage
{
	protected TextBox TxtStorageQuota;

	protected TextBox TxtStorageWarning;

	protected TextBox TxtUserCodeMaximum;

	protected TextBox TxtUserCodeWarning;

	protected TextBox TxtUserQuota;

	protected TextBox TxtQuotaTemplateName;

	protected DropDownList DdlQTNew;

	protected DropDownList DdlQTEdit;

	protected Button BtnUpdateQuotaTemplate;

	protected Button BtnDeleteQuota;

	protected RadioButton RbCreate;

	protected RadioButton RbEdit;

	protected Label LabelErrorMessage;

	protected Label LabelDebug;

	protected Label LabelDebugOut;

	protected RangeValidator RangeTxtStorageWarning;

	protected RangeValidator RangeTxtStorageQuota;

	protected RangeValidator RangeTxtUserCodeWarning;

	protected RangeValidator RangeTxtUserCodeMaximum;

	protected RangeValidator RangeTxtUserQuota;

	protected RequiredFieldValidator ReqTxtStorageWarning;

	protected RequiredFieldValidator ReqTxtStorageQuota;

	protected RequiredFieldValidator ReqTxtUserCodeWarning;

	protected RequiredFieldValidator ReqTxtUserCodeMaximum;

	protected RequiredFieldValidator ReqTxtUserQuota;

	protected RequiredFieldValidator ReqTxtQuotaTemplateName;

	protected CompareValidator CompareToTxtUserCodeWarning;

	protected CheckBox CbUserQuota;

	protected CheckBox CbStorageQuota;

	protected CheckBox CbStorageWarning;

	protected CheckBox CbUserCodeWarning;

	protected InputFormSection UserQuotaSettingsSection;

	private static uint s_BytesPerMB = 1048576u;

	private SPQuotaTemplateCollection m_quotaTemplates;

	private SPQuotaTemplateCollection QuotaTemplates
	{
		get
		{
			if (m_quotaTemplates == null)
			{
				m_quotaTemplates = base.GlobalAdmin.Config.QuotaTemplates;
			}
			return m_quotaTemplates;
		}
	}

	private string UpdateQuotaTemplateName
	{
		get
		{
			if (RbEdit.Checked)
			{
				return SelectedQuotaTemplateName;
			}
			return TxtQuotaTemplateName.Text.Trim();
		}
	}

	private string SelectedQuotaTemplateName
	{
		get
		{
			if (RbEdit.Checked)
			{
				if (DdlQTEdit.SelectedItem == null)
				{
					return string.Empty;
				}
				return DdlQTEdit.SelectedItem.Value;
			}
			if (DdlQTNew.SelectedItem == null)
			{
				return string.Empty;
			}
			return DdlQTNew.SelectedItem.Value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)UserQuotaSettingsSection).Visible = base.GlobalAdmin.AccountCreationModeEnabled;
		if (!Page.IsPostBack)
		{
			FillDropDownLists();
			SetFormValues();
		}
	}

	protected bool IsUpdateTemplateValid()
	{
		if (RbCreate.Checked && QuotaTemplates[UpdateQuotaTemplateName] != null)
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("TemplateExists", new object[0]));
			return false;
		}
		if (UpdateQuotaTemplateName == string.Empty)
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("SelectEditTemplate", new object[0]));
			return false;
		}
		return true;
	}

	public override void Validate()
	{
		RangeTxtStorageQuota.Enabled = CbStorageQuota.Checked;
		RangeTxtStorageWarning.Enabled = CbStorageWarning.Checked;
		RangeTxtUserQuota.Enabled = CbUserQuota.Checked;
		RangeTxtUserCodeMaximum.Enabled = true;
		RangeTxtUserCodeWarning.Enabled = CbUserCodeWarning.Checked;
		ReqTxtStorageQuota.Enabled = CbStorageQuota.Checked;
		ReqTxtStorageWarning.Enabled = CbStorageWarning.Checked;
		ReqTxtUserQuota.Enabled = CbUserQuota.Checked;
		ReqTxtUserCodeMaximum.Enabled = true;
		ReqTxtUserCodeWarning.Enabled = CbUserCodeWarning.Checked;
		CompareToTxtUserCodeWarning.Enabled = RangeTxtUserCodeMaximum.Enabled && RangeTxtUserCodeWarning.Enabled;
		base.Validate();
	}

	protected void BtnUpdateQuota_Click(object sender, EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		if (base.IsValid && IsUpdateTemplateValid())
		{
			SPQuotaTemplate val = new SPQuotaTemplate();
			val.Name = UpdateQuotaTemplateName;
			((SPQuota)val).StorageMaximumLevel = (CbStorageQuota.Checked ? (Convert.ToInt64(TxtStorageQuota.Text) * s_BytesPerMB) : 0);
			((SPQuota)val).StorageWarningLevel = (CbStorageWarning.Checked ? (Convert.ToInt64(TxtStorageWarning.Text) * s_BytesPerMB) : 0);
			if (base.GlobalAdmin.AccountCreationModeEnabled)
			{
				((SPQuota)val).InvitedUserMaximumLevel = (CbUserQuota.Checked ? Convert.ToInt32(TxtUserQuota.Text) : 0);
			}
			else
			{
				((SPQuota)val).InvitedUserMaximumLevel = 0;
			}
			((SPQuota)val).UserCodeMaximumLevel = Convert.ToDouble(TxtUserCodeMaximum.Text);
			((SPQuota)val).UserCodeWarningLevel = (CbUserCodeWarning.Checked ? Convert.ToDouble(TxtUserCodeWarning.Text) : 0.0);
			QuotaTemplates[val.Name] = val;
			if (RbCreate.Checked)
			{
				FillDropDownLists();
				DdlQTEdit.SelectedIndex = DdlQTEdit.Items.Count - 1;
				RbEdit.Checked = true;
				RbCreate.Checked = false;
			}
			RedirectToApplicationManagementPage();
		}
	}

	protected void BtnDeleteQuota_Click(object sender, EventArgs e)
	{
		if (RbEdit.Checked && IsUpdateTemplateValid())
		{
			string value = DdlQTEdit.SelectedItem.Value;
			if (DdlQTNew.SelectedIndex > DdlQTEdit.SelectedIndex)
			{
				DdlQTNew.SelectedIndex--;
			}
			DdlQTEdit.SelectedIndex--;
			QuotaTemplates.Delete(value);
			FillDropDownLists();
			SetFormValues();
		}
	}

	protected void QuotaTemplateChanged(object sender, EventArgs e)
	{
		SetFormValues();
	}

	protected void FillDropDownLists()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		int num = DdlQTEdit.SelectedIndex;
		int num2 = DdlQTNew.SelectedIndex;
		DdlQTEdit.Items.Clear();
		DdlQTNew.Items.Clear();
		string text = SPResource.GetString("NewQTTitleInstructions", new object[0]);
		DdlQTNew.Items.Add(new ListItem(SPHttpUtility.NoEncode(text), SPHttpUtility.NoEncode(text)));
		foreach (SPQuotaTemplate item in (SPBaseCollection)QuotaTemplates)
		{
			SPQuotaTemplate val = item;
			DdlQTEdit.Items.Add(new ListItem(SPHttpUtility.NoEncode(val.Name), SPHttpUtility.NoEncode(val.Name)));
			DdlQTNew.Items.Add(new ListItem(SPHttpUtility.NoEncode(val.Name), SPHttpUtility.NoEncode(val.Name)));
		}
		bool flag = DdlQTEdit.Items.Count == 0;
		RadioButton rbEdit = RbEdit;
		bool visible = (RbEdit.Checked = !flag);
		rbEdit.Visible = visible;
		BtnDeleteQuota.Enabled = !flag;
		if (flag)
		{
			RbCreate.Checked = true;
		}
		else
		{
			if (num < 0)
			{
				num = 0;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
		}
		DdlQTEdit.SelectedIndex = Math.Min(num, DdlQTEdit.Items.Count - 1);
		DdlQTNew.SelectedIndex = Math.Min(num2, DdlQTNew.Items.Count - 1);
	}

	protected void SetFormValues()
	{
		SPQuotaTemplate val = QuotaTemplates[SelectedQuotaTemplateName];
		TxtStorageQuota.Text = "0";
		TxtStorageWarning.Text = "0";
		TxtUserCodeMaximum.Text = "0";
		TxtUserCodeWarning.Text = "0";
		TxtUserQuota.Text = "0";
		TxtQuotaTemplateName.Text = string.Empty;
		bool flag = RbEdit.Checked;
		BtnDeleteQuota.Visible = flag;
		DdlQTEdit.Enabled = flag;
		DdlQTNew.Enabled = !flag;
		TxtQuotaTemplateName.Enabled = !flag;
		ReqTxtQuotaTemplateName.Enabled = !flag;
		if (val != null)
		{
			CbStorageQuota.Checked = ((SPQuota)val).StorageMaximumLevel != 0;
			CbStorageWarning.Checked = ((SPQuota)val).StorageWarningLevel != 0;
			CbUserCodeWarning.Checked = ((SPQuota)val).UserCodeWarningLevel != 0.0;
			CbUserQuota.Checked = ((SPQuota)val).InvitedUserMaximumLevel != 0;
			TxtStorageQuota.Text = SPHttpUtility.NoEncode((object)((((SPQuota)val).StorageMaximumLevel / s_BytesPerMB == 0 && ((SPQuota)val).StorageMaximumLevel != 0) ? 1 : (((SPQuota)val).StorageMaximumLevel / s_BytesPerMB)));
			TxtStorageWarning.Text = SPHttpUtility.NoEncode((object)((((SPQuota)val).StorageWarningLevel / s_BytesPerMB == 0 && ((SPQuota)val).StorageWarningLevel != 0) ? 1 : (((SPQuota)val).StorageWarningLevel / s_BytesPerMB)));
			TxtUserCodeMaximum.Text = SPHttpUtility.NoEncode((object)((SPQuota)val).UserCodeMaximumLevel);
			TxtUserCodeWarning.Text = SPHttpUtility.NoEncode((object)((SPQuota)val).UserCodeWarningLevel);
			TxtUserQuota.Text = SPHttpUtility.NoEncode((object)((SPQuota)val).InvitedUserMaximumLevel);
			if (RbCreate.Checked)
			{
				TxtQuotaTemplateName.Text = SPHttpUtility.NoEncode(val.Name);
			}
		}
	}
}
