using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchServiceApplicationProxy : SPRemoveCmdletBase<SearchServiceApplicationProxy>
{
	protected override string ConfirmationMessage => ((SPPersistedObject)base.DataObject).Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SearchServiceApplicationProxyPipeBind Identity
	{
		get
		{
			return (SearchServiceApplicationProxyPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SearchServiceApplicationProxy>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		((SPPersistedObject)base.DataObject).Delete();
	}
}
