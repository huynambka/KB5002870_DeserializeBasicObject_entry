using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchLinksDatabase : SPRemoveCmdletBase<LinksStore>
{
	protected override string ConfirmationMessage => base.DataObject.Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public LinksStorePipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void DeleteDataObject()
	{
		base.DataObject.Delete();
	}
}
