using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal abstract class DeleteStateServiceDatabaseCmdlet : SPRemoveCmdletBase<StateDatabase>
{
	private SPStateDatabasePipeBind _identity;

	[Alias(new string[] { "Name" })]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPStateDatabasePipeBind Identity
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

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected void DeleteDataObject(bool dropDb)
	{
		base.DataObject = ((SPCmdletPipeBind<StateDatabase>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ObjectNotFound"), "Identity"), (ErrorCategory)5, (object)this);
		}
		if (((Cmdlet)this).ShouldProcess(((SPPersistedObject)base.DataObject).Name))
		{
			base.DataObject.ServiceApplication = null;
			if (dropDb)
			{
				((SPPersistedObject)base.DataObject).Unprovision();
			}
			((SPPersistedObject)base.DataObject).Delete();
		}
	}
}
