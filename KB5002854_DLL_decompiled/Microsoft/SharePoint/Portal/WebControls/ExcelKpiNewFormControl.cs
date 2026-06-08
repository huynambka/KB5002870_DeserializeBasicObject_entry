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
public class ExcelKpiNewFormControl : KpiFormControlBase
{
	protected InputFormTextBox TextBoxName;

	protected InputFormTextBox TextBoxDescription;

	protected InputFormTextBox TextBoxComments;

	protected KpiDetailsLinkControl DetailsLinkControl;

	protected InputFormWorkbookUrl WorkbookUrl;

	protected InputFormExcelSpecifyValue WorkbookCellValue;

	protected InputFormExcelKPIStatusRule ExcelKPIStatusRule;

	protected InputFormKPIUpdateRules WorkbookUpdateRules;

	protected InputFormCustomValidator ExcelKPIStatusRuleValidator;

	protected InputFormCustomValidator ExcelKPIWorkbookUrlValueValidator;

	protected override void OnLoad(EventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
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
		((SPItem)val)["ContentTypeId"] = (object)new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088403");
		return UpdateKPI(val);
	}

	protected bool UpdateKPI(SPListItem kpiItem)
	{
		if (kpiItem == null)
		{
			throw new ArgumentNullException("kpiItem");
		}
		((SPItem)kpiItem)["Title"] = ((TextBox)(object)TextBoxName).Text;
		kpiItem[new Guid("249A1C1A-5A3E-4173-ABAD-779B01892510")] = ((TextBox)(object)TextBoxDescription).Text;
		kpiItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")] = ExcelKPIStatusRule.LowerValuesAreBetter;
		kpiItem[new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")] = KPIHelper.CreateWSSUrlProperty(WorkbookUrl.WorkBookUrl);
		if (!string.IsNullOrEmpty(((TextBox)(object)TextBoxComments).Text))
		{
			kpiItem[new Guid("0121CB2B-4515-44f2-9D5A-0DCB3BF556AA")] = ((TextBox)(object)TextBoxComments).Text;
		}
		double value = 0.0;
		double value2 = 0.0;
		double value3 = 0.0;
		string formattedValue = null;
		string formattedValue2 = null;
		string formattedValue3 = null;
		if (double.TryParse(ExcelKPIStatusRule.GoalValue, out var result))
		{
			kpiItem[new Guid("20906227-D1C8-430c-989A-30A62E3E40B2")] = false;
			kpiItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] = (value2 = result);
			formattedValue = ((SPItem)kpiItem).Fields[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")].GetFieldValueAsText((object)value2);
		}
		else
		{
			kpiItem[new Guid("20906227-D1C8-430c-989A-30A62E3E40B2")] = true;
			kpiItem[new Guid("4181B96A-3125-4f75-B823-3A4D675C6B19")] = ExcelKPIStatusRule.GoalValue;
		}
		if (double.TryParse(ExcelKPIStatusRule.WarningValue, out result))
		{
			kpiItem[new Guid("3C6188A0-2761-4e0a-9FC0-EE32D47E4D49")] = false;
			kpiItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] = (value3 = result);
			formattedValue3 = ((SPItem)kpiItem).Fields[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")].GetFieldValueAsText((object)value3);
		}
		else
		{
			kpiItem[new Guid("3C6188A0-2761-4e0a-9FC0-EE32D47E4D49")] = true;
			kpiItem[new Guid("EEAABF1D-F6AE-4dc6-873F-7397A17C36F0")] = ExcelKPIStatusRule.WarningValue;
		}
		kpiItem[new Guid("3B32F47B-F1A1-45ff-B5AD-7B28B84C720A")] = WorkbookCellValue.CellAddress;
		string sessionID = string.Empty;
		try
		{
			sessionID = KPIHelper.GetSessionIDFromWorkbook(KPIHelper.GetUrlFromProperty(kpiItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")));
			KPIHelper.GetValueFromWorkbook(sessionID, (string)kpiItem[new Guid("3B32F47B-F1A1-45ff-B5AD-7B28B84C720A")], out value, out formattedValue2);
			if ((bool)kpiItem[new Guid("20906227-D1C8-430c-989A-30A62E3E40B2")])
			{
				KPIHelper.GetValueFromWorkbook(sessionID, (string)kpiItem[new Guid("4181B96A-3125-4f75-B823-3A4D675C6B19")], out value2, out formattedValue);
			}
			if ((bool)kpiItem[new Guid("3C6188A0-2761-4e0a-9FC0-EE32D47E4D49")])
			{
				KPIHelper.GetValueFromWorkbook(sessionID, (string)kpiItem[new Guid("EEAABF1D-F6AE-4dc6-873F-7397A17C36F0")], out value3, out formattedValue3);
			}
			if (ExcelKPIStatusRule.LowerValuesAreBetter && value2 > value3)
			{
				((BaseValidator)(object)ExcelKPIStatusRuleValidator).IsValid = false;
				((BaseValidator)(object)ExcelKPIStatusRuleValidator).ErrorMessage = StringResourceManager.GetString((LocStringId)2476);
				return false;
			}
			if (!ExcelKPIStatusRule.LowerValuesAreBetter && value2 < value3)
			{
				((BaseValidator)(object)ExcelKPIStatusRuleValidator).IsValid = false;
				((BaseValidator)(object)ExcelKPIStatusRuleValidator).ErrorMessage = StringResourceManager.GetString((LocStringId)2475);
				return false;
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(946108538u, ULSCat.msoulscat_SPS_BusinessData, ex, "Exception thrown trying to create new Excel indicator named {0}.", ((TextBox)(object)TextBoxName).Text);
			((BaseValidator)(object)ExcelKPIWorkbookUrlValueValidator).IsValid = false;
			((BaseValidator)(object)ExcelKPIWorkbookUrlValueValidator).ErrorMessage = ex.Message;
			return false;
		}
		finally
		{
			try
			{
				KPIHelper.CloseExcelSession(sessionID);
			}
			catch (ArgumentException ex2)
			{
				ULS.SendExceptionTag(947206263u, ULSCat.msoulscat_SPS_BusinessData, ex2, "An error occurred while closing the workbook after creating or modifing an Excel KPI. Ignoring because no further use of ECS is needed.");
			}
		}
		if (WorkbookUpdateRules.UpdateChoice == "UpdateRulesStoreValue")
		{
			kpiItem[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = value;
			kpiItem[new Guid("3366AAE9-30A9-43f5-A2CB-1A6EE44E2CE4")] = formattedValue2;
			kpiItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] = value2;
			kpiItem[new Guid("E9DF93F4-7951-474b-8CC4-E240C2F5E600")] = formattedValue;
			kpiItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] = value3;
			kpiItem[new Guid("F53D350D-854E-4962-9318-89D56D30773A")] = formattedValue3;
			kpiItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] = false;
		}
		else
		{
			kpiItem[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] = null;
			kpiItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] = true;
		}
		string text = ((!string.IsNullOrEmpty(DetailsLinkControl.DetailsLinkUrl)) ? KPIHelper.CreateWSSUrlProperty(DetailsLinkControl.DetailsLinkUrl) : null);
		kpiItem[new Guid("9730102C-9470-4515-960E-6DFB2D89A68B")] = text;
		kpiItem[new Guid("E247CBB0-ABB3-4759-B9F4-0128E37DD34A")] = string.Empty;
		((SPItem)kpiItem).Update();
		return true;
	}

	protected void ValidateWorkbookUrl(object source, ServerValidateEventArgs args)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		InputFormCustomValidator val = (InputFormCustomValidator)source;
		string workBookUrl = WorkbookUrl.WorkBookUrl;
		if (string.IsNullOrEmpty(workBookUrl))
		{
			args.IsValid = false;
			((BaseValidator)(object)val).ErrorMessage = StringResourceManager.GetString((LocStringId)2471);
		}
		else if (!KPIHelper.isValidUrl(workBookUrl))
		{
			args.IsValid = false;
			((BaseValidator)(object)val).ErrorMessage = StringResourceManager.GetString((LocStringId)2473);
		}
		else if (!workBookUrl.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) && !workBookUrl.EndsWith(".xls", StringComparison.OrdinalIgnoreCase) && !workBookUrl.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && !workBookUrl.EndsWith(".xlsb", StringComparison.OrdinalIgnoreCase) && !workBookUrl.EndsWith(".xlsm", StringComparison.OrdinalIgnoreCase))
		{
			args.IsValid = false;
			((BaseValidator)(object)val).ErrorMessage = StringResourceManager.GetString((LocStringId)2474);
		}
		else
		{
			args.IsValid = true;
		}
	}

	protected void ValidateWorkbookCell(object source, ServerValidateEventArgs args)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		InputFormCustomValidator val = (InputFormCustomValidator)source;
		if (string.IsNullOrEmpty(WorkbookCellValue.CellAddress))
		{
			args.IsValid = false;
			((BaseValidator)(object)val).ErrorMessage = StringResourceManager.GetString((LocStringId)2477);
		}
		else
		{
			args.IsValid = true;
		}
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
		args.IsValid = ExcelKPIStatusRule.IsValid;
		((BaseValidator)(InputFormCustomValidator)source).ErrorMessage = ExcelKPIStatusRule.ErrorMessage;
	}

	private void SetLimits()
	{
		((TextBox)(object)TextBoxName).MaxLength = 255;
		((TextBox)(object)TextBoxDescription).MaxLength = 2048;
		((TextBox)(object)TextBoxComments).MaxLength = 2048;
		((Control)(object)TextBoxName).Focus();
	}
}
