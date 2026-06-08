using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardConnectToDataStep4 : WizardStepControl
{
	protected Literal litHeader;

	protected Literal litHeaderJump;

	protected Binding ctlChartBinding;

	private WizardConnectToDataPage WizardPage => (WizardConnectToDataPage)(object)Page;

	public override void LoadFromModel()
	{
		ctlChartBinding.LoadUI();
		litHeader.Visible = !WizardPage.chartAlreadyHasBindingInfoFlag;
		litHeaderJump.Visible = WizardPage.chartAlreadyHasBindingInfoFlag;
	}

	public override void SaveToModel()
	{
		ctlChartBinding.SaveUI();
	}
}
