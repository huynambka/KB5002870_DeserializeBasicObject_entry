using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchMetadataMapping : SPRemoveCmdletBase<Mapping>
{
	protected override string ConfirmationMessage
	{
		get
		{
			ManagedProperty parent = base.DataObject.parent.parent;
			return base.DataObject.CrawledPropertyName + " : " + parent.Name;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public MappingPipeBind Identity
	{
		get
		{
			return (MappingPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = ((SPCmdletPipeBind<Mapping>)Identity).Read();
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		ManagedProperty parent = base.DataObject.parent.parent;
		MappingCollection mappings = parent.GetMappings();
		if (mappings.Remove(base.DataObject))
		{
			parent.SetMappings(mappings);
		}
	}
}
