using System;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveTenantSearchConfiguration : SPCmdlet
{
	private SearchServiceApplication searchServiceApplication;

	protected override string ConfirmationMessage => string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)4104), new object[2]
	{
		SiteSubscriptionId,
		((SPPersistedObject)searchServiceApplication).Name
	});

	[Alias(new string[] { "Identity" })]
	[Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
	public Guid SiteSubscriptionId { get; set; }

	[Parameter(Mandatory = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	protected override void InternalValidate()
	{
		if (SearchApplication == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		searchServiceApplication = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
	}

	protected override void InternalProcessRecord()
	{
		searchServiceApplication.RemoveSearchConfigurationForTenant(SiteSubscriptionId);
	}
}
