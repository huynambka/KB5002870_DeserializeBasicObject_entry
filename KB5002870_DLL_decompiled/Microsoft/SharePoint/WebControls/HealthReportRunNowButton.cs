using System.ComponentModel;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HealthReportRunNowButton : HealthRuleRunNowButton
{
	private string m_command = "Ribbon.ListForm.Display.HealthActions.HealthReportRunNow";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	protected override string RuleItemUrl => (string)base.ListItem["HealthRuleReportLink"];

	protected override string RuleService => GetAssociatedRuleProperty<string>("HealthRuleService");

	protected override bool RepairAutomatically => GetAssociatedRuleProperty<bool>("HealthRuleAutoRepairEnabled");

	protected override SPHealthCheckScope RuleScope => ParseScope(GetAssociatedRuleProperty<string>("HealthRuleScope"));

	protected override void InitUI()
	{
		if (Visible && string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPUtility.GetLocalizedString("$Resources:core,cui_ButListFormDisplayHealthReportRunNow;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
		}
		base.InitUI();
	}

	internal T GetAssociatedRuleProperty<T>(string name)
	{
		using SPHealthRulesList sPHealthRulesList = SPHealthRulesList.Local;
		SPListItemCollection itemsByTitle = sPHealthRulesList.GetItemsByTitle(base.ListItem.Title, 1u);
		if (itemsByTitle.Count < 1)
		{
			return default(T);
		}
		return (T)itemsByTitle[0][name];
	}
}
