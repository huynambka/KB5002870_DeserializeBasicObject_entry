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
public class AnalysisServicesKpiEditFormControl : AnalysisServicesKpiNewFormControl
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
		if (base.KpiListItem[new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")] != null)
		{
			DataConnectionPicker.AssetUrl = KPIHelper.GetUrlFromProperty(base.KpiListItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F"));
			KpiPicker.DisplayFolder = (string)base.KpiListItem[new Guid("DD83A5ED-83C5-47b7-823A-415C6EA1B8A3")];
			KpiPicker.KpiName = (string)base.KpiListItem[new Guid("291AACDA-4CFB-4d59-968B-5E2EA0C9EAB7")];
		}
		if (base.KpiListItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")] != null)
		{
			if ((bool)base.KpiListItem[new Guid("96226EED-EC6F-4f0e-ADD5-9CFE66A441A0")])
			{
				KpiUpdateRules.UpdateChoice = "UpdateRulesRecalcValue";
			}
			else
			{
				KpiUpdateRules.UpdateChoice = "UpdateRulesStoreValue";
			}
		}
		if (base.KpiListItem[new Guid("F6DF49EC-807B-4d40-A7DA-A17684121F92")] != null)
		{
			KpiPicker.IncludeChildIndicators = (bool)base.KpiListItem[new Guid("F6DF49EC-807B-4d40-A7DA-A17684121F92")];
		}
		if (base.KpiListItem[new Guid("9730102C-9470-4515-960E-6DFB2D89A68B")] != null)
		{
			DetailsLinkControl.DetailsLinkUrl = KPIHelper.GetUrlFromProperty(base.KpiListItem, new Guid("9730102C-9470-4515-960E-6DFB2D89A68B"));
		}
		if (base.KpiListItem[new Guid("0121CB2B-4515-44f2-9D5A-0DCB3BF556AA")] != null)
		{
			((TextBox)(object)TextBoxComments).Text = (string)base.KpiListItem[new Guid("0121CB2B-4515-44f2-9D5A-0DCB3BF556AA")];
		}
	}
}
