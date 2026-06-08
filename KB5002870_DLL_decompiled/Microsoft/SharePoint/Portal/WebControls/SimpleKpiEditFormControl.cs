using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SimpleKpiEditFormControl : SimpleKpiNewFormControl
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
		return UpdateKPI(base.KpiListItem, base.ParentList);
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
		if (base.KpiListItem[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")] != null)
		{
			((TextBox)(object)TextBoxValue).Text = ((double)base.KpiListItem[new Guid("F0816223-FD98-41f9-AA57-B7F7DB462FAA")]).ToString(CultureInfo.CurrentCulture);
		}
		if (base.KpiListItem[new Guid("9730102C-9470-4515-960E-6DFB2D89A68B")] != null)
		{
			DetailsLinkControl.DetailsLinkUrl = KPIHelper.GetUrlFromProperty(base.KpiListItem, new Guid("9730102C-9470-4515-960E-6DFB2D89A68B"));
		}
	}
}
