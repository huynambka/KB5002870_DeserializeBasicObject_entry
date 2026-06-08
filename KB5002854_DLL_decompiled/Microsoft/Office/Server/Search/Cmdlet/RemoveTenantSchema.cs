using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.PowerShell.cmdlets.OSS.PipeBind;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveTenantSchema : SPRemoveCmdletBase<Schema>
{
	protected override string ConfirmationMessage => string.Concat("Schema(s) for tenant: ", base.DataObject.TenantId, (base.DataObject.SiteCollectionId == Guid.Empty) ? string.Empty : (" and  site collection: " + base.DataObject.SiteCollectionId), " in search application: ", ((IBackupRestore)base.DataObject.SearchApplication).Name);

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public TenantSchemaPipeBind Identity
	{
		get
		{
			return (TenantSchemaPipeBind)((SPCmdlet)this).Fields["Identity"];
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

	[Parameter(Mandatory = false)]
	public Guid SiteCollection
	{
		get
		{
			if (((SPCmdlet)this).Fields["SiteCollection"] == null)
			{
				return Guid.Empty;
			}
			return (Guid)((SPCmdlet)this).Fields["SiteCollection"];
		}
		set
		{
			((SPCmdlet)this).Fields["SiteCollection"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication, SiteCollection);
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
		base.DataObject.DeleteSchema();
	}
}
