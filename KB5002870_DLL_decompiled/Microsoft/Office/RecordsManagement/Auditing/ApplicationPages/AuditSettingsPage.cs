using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Auditing.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AuditSettingsPage : LayoutsPageBase
{
	protected const string KEY_CancelSource = "CancelSource";

	protected const string strSettingsPage = "settings.aspx";

	protected Button BtnUpdateAuditSettings;

	protected Label LabelComplianceCenterMsg;

	protected InputFormControl IfcTrimAuditLog;

	protected RadioButton RadTrimAuditLogYes;

	protected RadioButton RadTrimAuditLogNo;

	protected InputFormControl IfcTrimRetention;

	protected InputFormTextBox TxtTrimRetention;

	protected InputFormTextBox TxtReportStorageLocation;

	protected HtmlInputSubmit BtnBrowseReportStorageLocation;

	protected CheckBox CheckBoxAuditEdit;

	protected CheckBox CheckBoxAuditCheckInOut;

	protected CheckBox CheckBoxAuditMoveCopy;

	protected CheckBox CheckBoxAuditDeleteRestore;

	protected CheckBox CheckBoxAuditColumnsContentType;

	protected CheckBox CheckBoxAuditSearch;

	protected CheckBox CheckBoxAuditPerms;

	protected CustomValidator retentionTooLargeValidation;

	protected override bool RequireSiteAdministrator => true;

	protected static bool IsSPO => Utility.GetSPGlobalIsSPO();

	protected int MaxRetentionDays => ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.MaxAuditLogTrimmingRetention;

	public AuditSettingsPage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected void ValidateRetentionTooLarge(object sender, ServerValidateEventArgs e)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition))
		{
			int result = 0;
			int.TryParse(e.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
			e.IsValid = result <= 90;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			RadTrimAuditLogYes.Visible = true;
			RadTrimAuditLogNo.Visible = true;
			((Control)(object)TxtTrimRetention).Visible = true;
			RadTrimAuditLogYes.Checked = ((UnsecuredLayoutsPageBase)this).Web.Site.TrimAuditLog;
			RadTrimAuditLogNo.Checked = !RadTrimAuditLogYes.Checked;
			int auditLogTrimmingRetention = ((UnsecuredLayoutsPageBase)this).Web.Site.AuditLogTrimmingRetention;
			if (auditLogTrimmingRetention > 0)
			{
				((TextBox)(object)TxtTrimRetention).Text = auditLogTrimmingRetention.ToString(CultureInfo.InvariantCulture);
			}
			string text = AuditLogTrimmingReportCallout.GetAuditReportStorageLocationUrl(((UnsecuredLayoutsPageBase)this).Web.Site);
			if (string.IsNullOrEmpty(text) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition))
			{
				text = AuditLogTrimmingReportCallout.GetAuditReportStorageLocationUrlFromMaintenanceLogs(((UnsecuredLayoutsPageBase)this).Web.Site);
			}
			((TextBox)(object)TxtReportStorageLocation).Text = SPHttpUtility.HtmlEncode(text);
			SetControlsFromAuditFlags(((UnsecuredLayoutsPageBase)this).Web.Site.Audit.AuditFlags);
			DisableControlsIfAuditPolicyApplied();
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition))
			{
				RadTrimAuditLogNo.Enabled = false;
				RadTrimAuditLogYes.Enabled = false;
			}
		}
	}

	protected void SetControlsFromAuditFlags(SPAuditMaskType flags)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		CheckBoxAuditEdit.Checked = (flags & 0x10) != 0;
		CheckBoxAuditCheckInOut.Checked = (flags & 3) != 0;
		CheckBoxAuditMoveCopy.Checked = (flags & 0x1800) != 0;
		CheckBoxAuditDeleteRestore.Checked = (flags & 0x208) != 0;
		CheckBoxAuditColumnsContentType.Checked = (flags & 0xA0) != 0;
		CheckBoxAuditSearch.Checked = (flags & 0x2000) != 0;
		CheckBoxAuditPerms.Checked = (flags & 0x100) != 0;
	}

	protected SPAuditMaskType GetAuditFlagsFromControls()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		SPAuditMaskType val = (SPAuditMaskType)0;
		if (CheckBoxAuditEdit.Checked)
		{
			val = (SPAuditMaskType)(val | 0x10);
		}
		if (CheckBoxAuditCheckInOut.Checked)
		{
			val = (SPAuditMaskType)(val | 3);
		}
		if (CheckBoxAuditMoveCopy.Checked)
		{
			val = (SPAuditMaskType)(val | 0x1800);
		}
		if (CheckBoxAuditDeleteRestore.Checked)
		{
			val = (SPAuditMaskType)(val | 0x208);
		}
		if (CheckBoxAuditColumnsContentType.Checked)
		{
			val = (SPAuditMaskType)(val | 0xA0);
		}
		if (CheckBoxAuditSearch.Checked)
		{
			val = (SPAuditMaskType)(val | 0x2000);
		}
		if (CheckBoxAuditPerms.Checked)
		{
			val = (SPAuditMaskType)(val | 0x100);
		}
		return val;
	}

	protected void BtnUpdateAuditSettings_Click(object sender, EventArgs e)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		retentionTooLargeValidation.Validate();
		if (!retentionTooLargeValidation.IsValid)
		{
			return;
		}
		string text = ((TextBox)(object)TxtReportStorageLocation).Text;
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		if (RadTrimAuditLogYes.Checked && (string.IsNullOrWhiteSpace(text) || !SPFolderHierarchy.TryGetFolderByUrl(contextWeb, text, out var folder) || !folder.Exists))
		{
			throw new SPException(string.Format(CultureInfo.InvariantCulture, ((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "reporting_InvalidRptStgLoc") as string, new object[1] { text }));
		}
		if (RadTrimAuditLogYes.Checked && !((UnsecuredLayoutsPageBase)this).Web.Site.TrimAuditLog)
		{
			((UnsecuredLayoutsPageBase)this).Web.Site.TrimAuditLog = true;
		}
		else if (RadTrimAuditLogNo.Checked && ((UnsecuredLayoutsPageBase)this).Web.Site.TrimAuditLog)
		{
			((UnsecuredLayoutsPageBase)this).Web.Site.TrimAuditLog = false;
		}
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			if (RadTrimAuditLogYes.Checked)
			{
				if (!string.IsNullOrEmpty(((TextBox)(object)TxtTrimRetention).Text) && int.TryParse(((TextBox)(object)TxtTrimRetention).Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					if (((UnsecuredLayoutsPageBase)this).Web.Site.AuditLogTrimmingRetention != result)
					{
						((UnsecuredLayoutsPageBase)this).Web.Site.AuditLogTrimmingRetention = ((result >= 0) ? result : 0);
					}
				}
				else
				{
					((UnsecuredLayoutsPageBase)this).Web.Site.AuditLogTrimmingRetention = 0;
				}
				AuditLogTrimmingReportCallout.SetAuditReportStorageLocation(((UnsecuredLayoutsPageBase)this).Web.Site, ((TextBox)(object)TxtReportStorageLocation).Text);
			}
			SPAudit audit = ((UnsecuredLayoutsPageBase)this).Web.Site.Audit;
			SPAuditMaskType auditFlagsFromControls = GetAuditFlagsFromControls();
			if (audit.AuditFlags != auditFlagsFromControls)
			{
				audit.AuditFlags = auditFlagsFromControls;
				audit.Update();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void CancelButtonClick(object sender, EventArgs e)
	{
		string text = ((Control)(object)this).Context.Request.QueryString["CancelSource"];
		if (SPUtility.RedirectValidate(text, ((Control)(object)this).Context))
		{
			SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	private static bool IsAuditPolicyUIFlight()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.IPAuditPolicyUI);
	}

	private void DisableControlsIfAuditPolicyApplied()
	{
		if (IsAuditPolicyUIFlight() && SPAuditHelper.FetchAuditPolicyAppliedFlag(((UnsecuredLayoutsPageBase)this).Web.Site))
		{
			RadTrimAuditLogYes.Enabled = false;
			RadTrimAuditLogNo.Enabled = false;
			((TextBox)(object)TxtTrimRetention).ReadOnly = true;
			((TextBox)(object)TxtReportStorageLocation).ReadOnly = true;
			BtnBrowseReportStorageLocation.Disabled = true;
			CheckBoxAuditEdit.Enabled = false;
			CheckBoxAuditCheckInOut.Enabled = false;
			CheckBoxAuditMoveCopy.Enabled = false;
			CheckBoxAuditDeleteRestore.Enabled = false;
			CheckBoxAuditColumnsContentType.Enabled = false;
			CheckBoxAuditSearch.Enabled = false;
			CheckBoxAuditPerms.Enabled = false;
			if (LabelComplianceCenterMsg != null)
			{
				LabelComplianceCenterMsg.Visible = true;
			}
		}
	}
}
