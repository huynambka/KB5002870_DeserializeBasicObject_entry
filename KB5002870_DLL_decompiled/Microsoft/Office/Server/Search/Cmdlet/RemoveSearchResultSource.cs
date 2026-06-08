using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchResultSource : SPRemoveCmdletBase<Source>
{
	private SearchServiceApplication searchApp;

	protected override string ConfirmationMessage => base.DataObject.Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ResultSourcePipeBind Identity
	{
		get
		{
			return (ResultSourcePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = true)]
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

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	protected override void InternalValidate()
	{
		if (SearchApplication != null)
		{
			searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		}
		base.DataObject = Identity.Read(SearchApplication, Owner);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		FederationManager val = new FederationManager(searchApp);
		val.RemoveSource(base.DataObject);
	}
}
