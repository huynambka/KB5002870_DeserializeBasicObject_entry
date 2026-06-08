using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.ServerAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SkuUpgradePage : GlobalAdminPageBase
{
	private const int CheckJobPeriod = 20000;

	private const int MaxJobTries = 270;

	private const string SuccessRedirectPage = "/_admin/success.aspx?text=EnablePremiumFeaturesSuccessText&Source=EnableFeatures.aspx";

	private const string FailureRedirectPage = "/_admin/failure.aspx?text=EnablePremiumFeaturesFailureText";

	internal static readonly Guid HideSiteContentsKillSwitch = new Guid("f76d6946-9f18-4fd4-a471-b0897c6d2cf8");

	protected RadioButton RadioBtnStandardFeatures;

	protected RadioButton RadioBtnPremiumFeatures;

	protected Button BtnSaveTop;

	protected Button BtnSaveBottom;

	protected TextBox TextBoxPidKey;

	protected InputFormSection FormSectionPidKey;

	protected PageLevelError PageLevelError1;

	protected PageHeadTags PageHeader;

	protected Literal EncodedLiteral3;

	protected CustomValidator PidKeyValidator;

	protected RequiredFieldValidator PidKeyRequiredValidator;

	protected void ValidatePidKey(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		bool flag = false;
		string empty = string.Empty;
		string text = TextBoxPidKey.Text.Trim();
		text = text.Replace("-", string.Empty);
		if (text.Length == 25)
		{
			flag = (string.IsNullOrEmpty(empty = CheckForValidOfficeServerPremiumPidKey(text)) ? true : false);
		}
		else
		{
			flag = false;
			empty = StringResourceManager.GetString((LocStringId)7004);
		}
		e.IsValid = flag;
		PidKeyValidator.ErrorMessage = SPHttpUtility.NoEncode(empty);
	}

	private static string CheckForValidOfficeServerPremiumPidKey(string pidKey)
	{
		SetupLicensingError setupLicensingError = SetupLicensingError.Unknown;
		string errorMessageFromErrorCode = SetupLicensing.GetErrorMessageFromErrorCode(setupLicensingError);
		string text = null;
		try
		{
			text = Path.Combine(SetupUtility.InstallLocationBinPath, "pkeyconfig-office.xrm-ms");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(926508595u, ULSCat.msoulscat_OSRV_SetupUpgrade, ex, "Unable to get the path to the office server dpc file.");
			return errorMessageFromErrorCode;
		}
		PidKey pidKey2 = SetupLicensing.ValidatePidKey(pidKey, "82503<````=````=````=````=`````>@@@@@", text);
		if (pidKey2 != null && pidKey2.IsValid)
		{
			Guid guid = IdentifyConvertibleProduct();
			setupLicensingError = ((!(pidKey2.Acid == guid)) ? SetupLicensingError.OutOfRangePidKey : SetupLicensingError.Success);
		}
		errorMessageFromErrorCode = SetupLicensing.GetErrorMessageFromErrorCode(setupLicensingError);
		if (SetupLicensingError.OutOfRangePidKey == setupLicensingError)
		{
			errorMessageFromErrorCode = string.Format(CultureInfo.CurrentCulture, errorMessageFromErrorCode, new object[2]
			{
				StringResourceManager.GetString((LocStringId)7005),
				StringResourceManager.GetString((LocStringId)7006)
			});
		}
		return errorMessageFromErrorCode;
	}

	private static Guid IdentifyInstalledProduct()
	{
		if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerStandardTrial))
		{
			return SetupLicensingConstants.Acid.OfficeServerStandardTrial;
		}
		if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerStandard))
		{
			return SetupLicensingConstants.Acid.OfficeServerStandard;
		}
		if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerFisStandardTrial))
		{
			return SetupLicensingConstants.Acid.OfficeServerFisStandardTrial;
		}
		if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerFisStandard))
		{
			return SetupLicensingConstants.Acid.OfficeServerFisStandard;
		}
		return SetupLicensingConstants.Acid.OfficeServerPremium;
	}

	private static Guid IdentifyConvertibleProduct()
	{
		Guid result = Guid.Empty;
		if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerStandardTrial))
		{
			result = SetupLicensingConstants.Acid.OfficeServerPremiumTrial;
		}
		else if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerStandard))
		{
			result = SetupLicensingConstants.Acid.OfficeServerPremium;
		}
		return result;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!SPKillSwitch.IsActivated(HideSiteContentsKillSwitch, "8/4/2017", "HideSiteContentsLink"))
		{
			((GlobalAdminPageBase)this).OnLoad(e);
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerStandardTrial, SetupLicensingConstants.Acid.OfficeServerStandard))
			{
				RadioBtnStandardFeatures.Checked = true;
				BtnSaveTop.Enabled = false;
				BtnSaveBottom.Enabled = false;
			}
			else if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerFisStandardTrial, SetupLicensingConstants.Acid.OfficeServerFisStandard))
			{
				RadioBtnStandardFeatures.Enabled = false;
				RadioBtnPremiumFeatures.Enabled = false;
				RadioBtnStandardFeatures.Checked = true;
				BtnSaveTop.Enabled = false;
				BtnSaveBottom.Enabled = false;
				((Control)(object)FormSectionPidKey).Visible = false;
			}
			else
			{
				RadioBtnStandardFeatures.Enabled = false;
				RadioBtnPremiumFeatures.Enabled = false;
				RadioBtnPremiumFeatures.Checked = true;
				BtnSaveTop.Enabled = false;
				BtnSaveBottom.Enabled = false;
				((Control)(object)FormSectionPidKey).Visible = false;
			}
			string format = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7009));
			EncodedLiteral3.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentCulture, format, new object[2] { "<a href=javascript:HelpWindowKey(\"PremiumFeatures\")>", "</a>" }));
		}
		else if (RadioBtnStandardFeatures.Checked)
		{
			BtnSaveTop.Enabled = false;
			BtnSaveBottom.Enabled = false;
		}
		else
		{
			BtnSaveTop.Enabled = true;
			BtnSaveBottom.Enabled = true;
		}
	}

	protected void BtnSave_Click(object sender, EventArgs args)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Invalid comparison between Unknown and I4
		((Page)(object)this).Validate();
		if (!((Page)this).IsValid)
		{
			return;
		}
		SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PortalService>(string.Empty);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)7007);
			return;
		}
		SkuUpgradeJob value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<SkuUpgradeJob>("SkuUpgradeJob");
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value2)
		{
			string text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7010), new object[1] { ((SPPersistedObject)value2).DisplayName });
			PageLevelError1.ErrorText = SPHttpUtility.HtmlEncode(text);
			return;
		}
		string text2 = "/_admin/failure.aspx?text=EnablePremiumFeaturesFailureText";
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		val.Begin();
		try
		{
			value2 = new SkuUpgradeJob("SkuUpgradeJob", value);
			((SPJobDefinition)value2).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
			value2.FromProduct = IdentifyInstalledProduct();
			value2.ToProduct = IdentifyConvertibleProduct();
			((SPPersistedObject)value2).Update();
			Guid id = ((SPPersistedObject)value2).Id;
			int num = 0;
			bool flag = false;
			SPJobDefinition val2 = null;
			do
			{
				Thread.Sleep(20000);
				SPPersistedObject obj = SPFarm.Local.GetObject(id);
				val2 = (SPJobDefinition)(object)((obj is SPJobDefinition) ? obj : null);
				if ((SPPersistedObject)null == (SPPersistedObject)(object)val2)
				{
					foreach (SPJobHistory historyEntry in ((SPJobDefinition)value2).HistoryEntries)
					{
						if ((int)historyEntry.Status == 3)
						{
							flag = true;
						}
					}
				}
				num = checked(num + 1);
			}
			while ((SPPersistedObject)null != (SPPersistedObject)(object)val2 && num < 270);
			if (!flag && num < 270)
			{
				SetupLicensing.ConvertLicenseStateInFarm(value2.FromProduct, value2.ToProduct, overwrite: true);
				text2 = "/_admin/success.aspx?text=EnablePremiumFeaturesSuccessText&Source=EnableFeatures.aspx";
			}
		}
		finally
		{
			val.End(text2);
		}
	}
}
