using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Start", "SPInfoPathFormTemplate", SupportsShouldProcess = true)]
internal sealed class StartFormTemplateCmdlet : SPSetCmdletBase<FormTemplate>
{
	private SPFormTemplatePipeBind _identity;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPFormTemplatePipeBind Identity
	{
		get
		{
			return _identity;
		}
		set
		{
			_identity = value;
		}
	}

	protected override void UpdateDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<FormTemplate>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			base.DataObject.Unquiesce();
			((SPPersistedObject)base.DataObject).Update();
		}
	}
}
