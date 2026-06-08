using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SharePointKpiEditFormControl : SharePointKpiNewFormControl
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
		return UpdateKPI(base.KpiListItem, base.KpiListItem.ParentList);
	}

	private void setComponents()
	{
		if (base.KpiListItem == null)
		{
			throw new ArgumentException("The KPI list item on list does not exist");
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
			SharePointIndicatorValue.ListUrl = KPIHelper.GetUrlFromProperty(base.KpiListItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
		}
		if (base.KpiListItem[new Guid("2C7DB8AF-02B0-4177-B77F-15C942C08427")] != null)
		{
			SharePointIndicatorValue.ListView = (string)base.KpiListItem[new Guid("2C7DB8AF-02B0-4177-B77F-15C942C08427")];
		}
		if (base.KpiListItem[new Guid("FC315A3F-6979-4da9-B5D5-3DC325556603")] != null)
		{
			SharePointIndicatorValue.ListViewName = (string)base.KpiListItem[new Guid("FC315A3F-6979-4da9-B5D5-3DC325556603")];
		}
		if (base.KpiListItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")] != null)
		{
			KPIStatusRule.GoalValue = (double)base.KpiListItem[new Guid("6E4B3AAD-350D-42fa-BD61-D1DE715B45DB")];
		}
		if (base.KpiListItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")] != null)
		{
			KPIStatusRule.WarningValue = (double)base.KpiListItem[new Guid("E84A049E-230D-4751-8D5C-8F615E968DF2")];
		}
		if (base.KpiListItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")] != null)
		{
			KPIStatusRule.LowerValuesAreBetter = (bool)base.KpiListItem[new Guid("56747800-D36E-4625-ABE3-B1BC74A7D5F8")];
		}
		if (base.KpiListItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] != null)
		{
			if ((bool)base.KpiListItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")])
			{
				SharePointUpdateRules.UpdateChoice = "UpdateRulesRecalcValue";
			}
			else
			{
				SharePointUpdateRules.UpdateChoice = "UpdateRulesStoreValue";
			}
		}
		try
		{
			if (base.KpiListItem[new Guid("93DF9772-1E34-40c5-8C54-4BF3CDD56B34")] != null && !string.IsNullOrEmpty((string)base.KpiListItem[new Guid("93DF9772-1E34-40c5-8C54-4BF3CDD56B34")]))
			{
				if (base.KpiListItem[new Guid("D43E8A19-F4F3-4e6a-B8C1-02E972C3ED6F")] != null && (bool)base.KpiListItem[new Guid("D43E8A19-F4F3-4e6a-B8C1-02E972C3ED6F")])
				{
					SharePointIndicatorValue.ValueChoice = "ValueRadios_Percentage";
					SharePointIndicatorValue.PopulatePercentDropDown((string)base.KpiListItem[new Guid("93DF9772-1E34-40c5-8C54-4BF3CDD56B34")]);
				}
				else
				{
					SharePointIndicatorValue.ValueChoice = "ValueRadios_Aggregation";
					SharePointIndicatorValue.PopulateAggregationDropDown((string)base.KpiListItem[new Guid("93DF9772-1E34-40c5-8C54-4BF3CDD56B34")]);
				}
			}
		}
		catch (XmlException ex)
		{
			ULS.SendExceptionTag(930116208u, ULSCat.msoulscat_SPS_BusinessData, ex, "Exception thrown trying to parse the percent query of SharePoint List Indicator - {0}.", base.KpiListItem.Title);
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2343));
		}
		if (base.KpiListItem[new Guid("9730102C-9470-4515-960E-6DFB2D89A68B")] != null)
		{
			DetailsLinkControl.DetailsLinkUrl = KPIHelper.GetUrlFromProperty(base.KpiListItem, new Guid("9730102C-9470-4515-960E-6DFB2D89A68B"));
		}
	}
}
