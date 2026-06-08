using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SharePointKpiNewFormControl : KpiFormControlBase
{
	protected InputFormTextBox TextBoxName;

	protected InputFormTextBox TextBoxDescription;

	protected InputFormTextBox TextBoxComments;

	protected KpiDetailsLinkControl DetailsLinkControl;

	protected InputFormKPIStatusRule KPIStatusRule;

	protected InputFormSharePointIndicatorValue SharePointIndicatorValue;

	protected InputFormKPIUpdateRules SharePointUpdateRules;

	protected InputFormCustomValidator SharePointKPIStatusRuleValidator;

	protected override void OnLoad(EventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		((Control)(object)TextBoxName).Focus();
		if (!Page.IsPostBack)
		{
			SetLimits();
		}
		base.OnLoad(e);
	}

	protected override bool ApplyChanges()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = base.ParentList.AddItem();
		((SPItem)val)["ContentTypeId"] = (object)new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088402");
		return UpdateKPI(val, base.ParentList);
	}

	protected bool UpdateKPI(SPListItem kpiItem, SPList kpiList)
	{
		//IL_023e: Expected O, but got Unknown
		if (kpiItem == null)
		{
			throw new ArgumentNullException("kpiItem");
		}
		if (kpiList == null)
		{
			throw new ArgumentNullException("kpiList");
		}
		((SPItem)kpiItem)["Title"] = ((TextBox)(object)TextBoxName).Text;
		kpiItem[new Guid("249A1C1A-5A3E-4173-ABAD-779B01892510")] = ((TextBox)(object)TextBoxDescription).Text;
		_ = (string)kpiItem[new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")];
		kpiItem[new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")] = KPIHelper.CreateWSSUrlProperty(SharePointIndicatorValue.ListUrl);
		kpiItem[new Guid("2C7DB8AF-02B0-4177-B77F-15C942C08427")] = SharePointIndicatorValue.ListView;
		kpiItem[new Guid("FC315A3F-6979-4da9-B5D5-3DC325556603")] = SharePointIndicatorValue.ListViewName;
		kpiItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] = KPIStatusRule.GoalValue;
		kpiItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] = KPIStatusRule.WarningValue;
		kpiItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")] = KPIStatusRule.LowerValuesAreBetter;
		if (!string.IsNullOrEmpty(((TextBox)(object)TextBoxComments).Text))
		{
			kpiItem[new Guid("0121CB2B-4515-44f2-9D5A-0DCB3BF556AA")] = ((TextBox)(object)TextBoxComments).Text;
		}
		if (SharePointIndicatorValue.ValueChoice == "ValueRadios_Percentage")
		{
			string clause = SharePointIndicatorValue.GetClause();
			kpiItem[new Guid("93DF9772-1E34-40c5-8C54-4BF3CDD56B34")] = "<Where>" + clause + "</Where>";
			kpiItem[new Guid("D43E8A19-F4F3-4e6a-B8C1-02E972C3ED6F")] = true;
		}
		else if (SharePointIndicatorValue.ValueChoice == "ValueRadios_Aggregation")
		{
			kpiItem[new Guid("93DF9772-1E34-40c5-8C54-4BF3CDD56B34")] = SharePointIndicatorValue.GetAggregation();
			kpiItem[new Guid("D43E8A19-F4F3-4e6a-B8C1-02E972C3ED6F")] = false;
		}
		else
		{
			kpiItem[new Guid("93DF9772-1E34-40c5-8C54-4BF3CDD56B34")] = "";
			kpiItem[new Guid("D43E8A19-F4F3-4e6a-B8C1-02E972C3ED6F")] = false;
		}
		KPIConsts.KPIData kPIData;
		try
		{
			using SharePointKpi sharePointKpi = (SharePointKpi)KpiFactory.GetKpi(kpiItem);
			kPIData = sharePointKpi.CalculateKpiData(null, null, null);
		}
		catch (SPQueryThrottledException ex)
		{
			SPQueryThrottledException ex2 = ex;
			ULS.SendTraceTag(1630760313u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception thrown trying to create new SharePoint List Indicator {0}. Exception: {1}", ((TextBox)(object)TextBoxName).Text, ((object)ex2).ToString());
			((BaseValidator)(object)SharePointKPIStatusRuleValidator).IsValid = false;
			((BaseValidator)(object)SharePointKPIStatusRuleValidator).ErrorMessage = StringResourceManager.GetString((LocStringId)6018);
			return false;
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(930116205u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception thrown trying to create new SharePoint List Indicator {0}. Exception: {1}", ((TextBox)(object)TextBoxName).Text, ex3.ToString());
			((BaseValidator)(object)SharePointKPIStatusRuleValidator).IsValid = false;
			((BaseValidator)(object)SharePointKPIStatusRuleValidator).ErrorMessage = StringResourceManager.GetString((LocStringId)2342);
			return false;
		}
		if (SharePointUpdateRules.UpdateChoice == "UpdateRulesStoreValue")
		{
			kpiItem[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = (double.IsNaN(kPIData.Value) ? null : ((object)kPIData.Value));
			kpiItem[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = kPIData.FormattedValue;
			kpiItem[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = kPIData.FormattedWarning;
			kpiItem[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = kPIData.FormattedGoal;
			kpiItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] = false;
		}
		else
		{
			kpiItem[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = null;
			kpiItem[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = null;
			kpiItem[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = null;
			kpiItem[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = null;
			kpiItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] = true;
		}
		string text = ((!string.IsNullOrEmpty(DetailsLinkControl.DetailsLinkUrl)) ? KPIHelper.CreateWSSUrlProperty(DetailsLinkControl.DetailsLinkUrl) : null);
		kpiItem[new Guid("9730102C-9470-4515-960E-6DFB2D89A68B")] = text;
		kpiItem[new Guid("E247CBB0-ABB3-4759-B9F4-0128E37DD34A")] = string.Empty;
		((SPItem)kpiItem).Update();
		return true;
	}

	protected void ValidateStatusRule(object source, ServerValidateEventArgs args)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = KPIStatusRule.IsValid;
		((BaseValidator)(InputFormCustomValidator)source).ErrorMessage = KPIStatusRule.ErrorMessage;
	}

	protected void ValidateIndicatorValue(object source, ServerValidateEventArgs args)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = SharePointIndicatorValue.IsValid;
		((BaseValidator)(InputFormCustomValidator)source).ErrorMessage = SharePointIndicatorValue.ErrorMessage;
	}

	private void SetLimits()
	{
		((TextBox)(object)TextBoxName).MaxLength = 255;
		((TextBox)(object)TextBoxDescription).MaxLength = 2048;
		((TextBox)(object)TextBoxComments).MaxLength = 2048;
	}
}
