using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletRemoveContentDeploymentPath : SPRemoveCmdletBase<ContentDeploymentPath>
{
	private ContentDeploymentPath path;

	protected override string ConfirmationMessage => path.Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPContentDeploymentPathPipeBind Identity
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPContentDeploymentPathPipeBind>("Identity");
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
		path = ((SPCmdletPipeBind<ContentDeploymentPath>)Identity).Read();
	}

	protected override void DeleteDataObject()
	{
		//IL_000e: Expected O, but got Unknown
		try
		{
			path.Delete();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((SPCmdlet)this).WriteError((Exception)(object)ex2, (ErrorCategory)7, (object)path);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}
}
