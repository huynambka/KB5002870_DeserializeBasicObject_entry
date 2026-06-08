using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Remove", "SPEnterpriseSearchServiceApplicationSiteSettings", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchServiceApplicationSiteSettings : SPRemoveCmdletBase<SiteSettings>
{
	private Guid _tenantId = SearchObjectOwner.DefaultTenantId;

	protected override string ConfirmationMessage => base.DataObject.SiteId.ToString();

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SiteSettingsPipeBind Identity
	{
		get
		{
			return (SiteSettingsPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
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
	public Guid TenantId
	{
		get
		{
			return _tenantId;
		}
		set
		{
			_tenantId = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(Identity, TenantId, SearchApplication);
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
