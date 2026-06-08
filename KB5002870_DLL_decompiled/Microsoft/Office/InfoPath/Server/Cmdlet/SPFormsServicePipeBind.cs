using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

public sealed class SPFormsServicePipeBind : SPCmdletPipeBind<FormsService>
{
	public SPFormsServicePipeBind(FormsService formService)
		: base(formService)
	{
	}

	public override FormsService Read()
	{
		return FormsService.GetLocal();
	}

	protected override void Discover(FormsService instance)
	{
	}
}
