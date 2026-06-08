using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletRemoveContentDeploymentJob : SPRemoveCmdletBase<ContentDeploymentJob>
{
	private ContentDeploymentJob job;

	protected override string ConfirmationMessage => job.Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPContentDeploymentJobPipeBind Identity
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPContentDeploymentJobPipeBind>("Identity");
		}
		set
		{
			((SPCmdlet)this).SetProp("Identity", (object)value);
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		CommonUtilities.ConfirmNotNull(Identity, "Identity");
		job = ((SPCmdletPipeBind<ContentDeploymentJob>)Identity).Read();
	}

	protected override void DeleteDataObject()
	{
		//IL_000e: Expected O, but got Unknown
		try
		{
			job.Delete();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((SPCmdlet)this).WriteError((Exception)(object)ex2, (ErrorCategory)7, (object)job);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}
}
