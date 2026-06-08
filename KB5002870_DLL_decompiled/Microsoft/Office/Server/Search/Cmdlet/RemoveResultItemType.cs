using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveResultItemType : SPRemoveCmdletBase<ResultItemType>
{
	private ISearchSiteAdministrationServiceApplication searchApp;

	protected override string ConfirmationMessage => base.DataObject.Name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ResultItemTypePipeBind Identity
	{
		get
		{
			return (ResultItemTypePipeBind)((SPCmdlet)this).Fields["Identity"];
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

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchServiceApplicationProxyPipeBind SearchApplicationProxy { get; set; }

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SearchObjectOwner)((SPCmdlet)this).Fields["Owner"];
		}
		set
		{
			((SPCmdlet)this).Fields["Owner"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (SearchApplicationProxy != null)
		{
			searchApp = (ISearchSiteAdministrationServiceApplication)(object)((SPCmdletPipeBind<SearchServiceApplicationProxy>)SearchApplicationProxy).Read();
		}
		else if (SearchApplication != null)
		{
			searchApp = (ISearchSiteAdministrationServiceApplication)(object)((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		}
		base.DataObject = Identity.Read(searchApp, Owner);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (searchApp == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		ResultItemTypeManager val = new ResultItemTypeManager(searchApp);
		val.DeleteResultItemType(base.DataObject);
	}
}
