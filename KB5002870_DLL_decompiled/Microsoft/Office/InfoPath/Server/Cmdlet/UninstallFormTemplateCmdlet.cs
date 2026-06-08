using System;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Uninstall", "SPInfoPathFormTemplate", SupportsShouldProcess = true)]
internal sealed class UninstallFormTemplateCmdlet : SPRemoveCmdletBase<FormTemplate>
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

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void DeleteDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<FormTemplate>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			FormsService.GetLocal().FormTemplates.RemoveFormTemplate(base.DataObject);
		}
		else
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)5, (object)this);
		}
	}
}
