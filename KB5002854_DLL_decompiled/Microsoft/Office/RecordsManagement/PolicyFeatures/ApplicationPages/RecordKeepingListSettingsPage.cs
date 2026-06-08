using System;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class RecordKeepingListSettingsPage : LayoutsPageBase
{
	protected RadioButton recordUseSiteDefaultRadioButton;

	protected RadioButton recordAlwaysAllowManualRadioButton;

	protected RadioButton recordNeverAllowManualRadioButton;

	protected CheckBox autoDeclareCheckBox;

	protected Literal siteDefaultDescriptionLiteral;

	internal static string DefaultFinishUrl => "listedit.aspx?List=" + HttpContext.Current.Request.QueryString.Get("List");

	protected override void OnInit(EventArgs e)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Invalid comparison between Unknown and I4
		if (!((SPSecurableObject)SPContext.Current.List).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		string g = HttpContext.Current.Request.QueryString.Get("List");
		SPList val = SPContext.Current.Web.Lists[new Guid(g)];
		if (val.HasExternalDataSource)
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "feature_not_applicable_to_virtual_list"));
		}
		Hashtable properties = val.RootFolder.Properties;
		if (Records.GetAllowManualDeclarationForSiteOnPropertyBag(SPContext.Current.Site.RootWeb.Properties))
		{
			siteDefaultDescriptionLiteral.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "recordkeepinglistsettings_manualdeclare_sitedefaultbuttonpositive"));
		}
		else
		{
			siteDefaultDescriptionLiteral.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "recordkeepinglistsettings_manualdeclare_sitedefaultbuttonnegative"));
		}
		if (!Records.GetBoolValueFromHashtable(properties, "ecm_IPRListUseListSpecific"))
		{
			recordUseSiteDefaultRadioButton.Checked = true;
			recordAlwaysAllowManualRadioButton.Checked = false;
			recordNeverAllowManualRadioButton.Checked = false;
		}
		else if (Records.GetBoolValueFromHashtable(properties, "ecm_AllowManualDeclaration"))
		{
			recordUseSiteDefaultRadioButton.Checked = false;
			recordAlwaysAllowManualRadioButton.Checked = true;
			recordNeverAllowManualRadioButton.Checked = false;
		}
		else
		{
			recordUseSiteDefaultRadioButton.Checked = false;
			recordAlwaysAllowManualRadioButton.Checked = false;
			recordNeverAllowManualRadioButton.Checked = true;
		}
		bool boolValueFromHashtable = Records.GetBoolValueFromHashtable(properties, "ecm_AutoDeclareRecords");
		autoDeclareCheckBox.Checked = boolValueFromHashtable;
		if (boolValueFromHashtable)
		{
			recordNeverAllowManualRadioButton.Checked = true;
			recordAlwaysAllowManualRadioButton.Enabled = false;
			recordNeverAllowManualRadioButton.Enabled = false;
			recordUseSiteDefaultRadioButton.Enabled = false;
		}
		string text = "false";
		if (val != null && (int)val.BaseTemplate == 101)
		{
			text = "true";
		}
		string text2 = "\r\n            function CheckIfDocLib()\r\n            {\r\n                    return " + text + ";\r\n            }\r\n            ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "CheckIfDocLib", text2);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected void ButtonOkUpdateSettings_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		if (!((Page)this).IsValid)
		{
			return;
		}
		string g = HttpContext.Current.Request.QueryString.Get("List");
		SPList val = SPContext.Current.Web.Lists[new Guid(g)];
		bool needUpdate = false;
		if (recordUseSiteDefaultRadioButton.Checked)
		{
			Records.SetBoolIprPropertyCore(val, "ecm_IPRListUseListSpecific", false, updateNow: false, ref needUpdate);
		}
		else
		{
			Records.SetBoolIprPropertyCore(val, "ecm_IPRListUseListSpecific", true, updateNow: false, ref needUpdate);
			if (recordAlwaysAllowManualRadioButton.Checked)
			{
				Records.SetBoolIprPropertyCore(val, "ecm_AllowManualDeclaration", true, updateNow: false, ref needUpdate);
			}
			else if (recordNeverAllowManualRadioButton.Checked)
			{
				Records.SetBoolIprPropertyCore(val, "ecm_AllowManualDeclaration", false, updateNow: false, ref needUpdate);
			}
		}
		val.Update();
		Records.ConfigureListForAutoDeclarationCore(val, autoDeclareCheckBox.Checked, updateNow: true, ref needUpdate);
		SPUtility.Redirect(DefaultFinishUrl, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void ButtonCancelUpdateSettings_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(DefaultFinishUrl, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
