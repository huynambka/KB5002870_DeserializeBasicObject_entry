using System;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Remove", "SPInfoPathUserAgent", SupportsShouldProcess = true)]
internal sealed class RemoveUserAgentCmdlet : SPRemoveCmdletBase<ExemptUserAgent>
{
	private SPUserAgentPipeBind _identity;

	[Alias(new string[] { "Name" })]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPUserAgentPipeBind Identity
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
		base.DataObject = ((SPCmdletPipeBind<ExemptUserAgent>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			((SPPersistedChildCollection<ExemptUserAgent>)FormsService.GetLocal().ExemptUserAgents).Remove(((SPPersistedObject)base.DataObject).Id);
		}
		else
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)7, (object)this);
		}
	}
}
