using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ExcelKpiEditFormControl : ExcelKpiNewFormControl
{
	protected override void OnPreRender(EventArgs e)
	{
		if (!Page.IsPostBack)
		{
			setComponents();
		}
		base.OnPreRender(e);
	}

	protected override bool ApplyChanges()
	{
		return UpdateKPI(base.KpiListItem);
	}

	private void setComponents()
	{
		if (base.KpiListItem == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2347));
		}
		if (((SPItem)base.KpiListItem)["Title"] != null)
		{
			((TextBox)(object)TextBoxName).Text = (string)((SPItem)base.KpiListItem)["Title"];
		}
		if (base.KpiListItem[new Guid("249A1C1A-5A3E-4173-ABAD-779B01892510")] != null)
		{
			((TextBox)(object)TextBoxDescription).Text = (string)base.KpiListItem[new Guid("249A1C1A-5A3E-4173-ABAD-779B01892510")];
		}
		if (base.KpiListItem[new Guid("0121CB2B-4515-44f2-9D5A-0DCB3BF556AA")] != null)
		{
			((TextBox)(object)TextBoxComments).Text = (string)base.KpiListItem[new Guid("0121CB2B-4515-44f2-9D5A-0DCB3BF556AA")];
		}
		if (base.KpiListItem[new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")] != null)
		{
			WorkbookUrl.WorkBookUrl = KPIHelper.GetUrlFromProperty(base.KpiListItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
		}
		if (base.KpiListItem[new Guid("3B32F47B-F1A1-45ff-B5AD-7B28B84C720A")] != null)
		{
			WorkbookCellValue.CellAddress = (string)base.KpiListItem[new Guid("3B32F47B-F1A1-45ff-B5AD-7B28B84C720A")];
		}
		if (base.KpiListItem[new Guid("20906227-D1C8-430c-989A-30A62E3E40B2")] != null)
		{
			if (!(bool)base.KpiListItem[new Guid("20906227-D1C8-430c-989A-30A62E3E40B2")])
			{
				if (base.KpiListItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] != null)
				{
					ExcelKPIStatusRule.GoalValue = base.KpiListItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")].ToString();
				}
			}
			else if (base.KpiListItem[new Guid("4181B96A-3125-4f75-B823-3A4D675C6B19")] != null)
			{
				ExcelKPIStatusRule.GoalValue = (string)base.KpiListItem[new Guid("4181B96A-3125-4f75-B823-3A4D675C6B19")];
			}
		}
		if (base.KpiListItem[new Guid("3C6188A0-2761-4e0a-9FC0-EE32D47E4D49")] != null)
		{
			if (!(bool)base.KpiListItem[new Guid("3C6188A0-2761-4e0a-9FC0-EE32D47E4D49")])
			{
				if (base.KpiListItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] != null)
				{
					ExcelKPIStatusRule.WarningValue = base.KpiListItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")].ToString();
				}
			}
			else if (base.KpiListItem[new Guid("EEAABF1D-F6AE-4dc6-873F-7397A17C36F0")] != null)
			{
				ExcelKPIStatusRule.WarningValue = (string)base.KpiListItem[new Guid("EEAABF1D-F6AE-4dc6-873F-7397A17C36F0")];
			}
		}
		if (base.KpiListItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")] != null)
		{
			ExcelKPIStatusRule.LowerValuesAreBetter = (bool)base.KpiListItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")];
		}
		if (base.KpiListItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] != null)
		{
			if ((bool)base.KpiListItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")])
			{
				WorkbookUpdateRules.UpdateChoice = "UpdateRulesRecalcValue";
			}
			else
			{
				WorkbookUpdateRules.UpdateChoice = "UpdateRulesStoreValue";
			}
		}
		if (base.KpiListItem[new Guid("9730102C-9470-4515-960E-6DFB2D89A68B")] != null)
		{
			DetailsLinkControl.DetailsLinkUrl = KPIHelper.GetUrlFromProperty(base.KpiListItem, new Guid("9730102C-9470-4515-960E-6DFB2D89A68B"));
		}
	}
}
