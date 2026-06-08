using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchServiceApplication : SPRemoveCmdletBase<SearchServiceApplication>
{
	protected override string ConfirmationMessage => ((SPPersistedObject)base.DataObject).Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SearchServiceApplicationPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter RemoveData { get; set; }

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SearchServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceApplication dataObject = base.DataObject;
		SwitchParameter removeData = RemoveData;
		((SPServiceApplication)dataObject).Unprovision(((SwitchParameter)(ref removeData)).IsPresent);
		((SPPersistedObject)base.DataObject).Delete();
	}
}
