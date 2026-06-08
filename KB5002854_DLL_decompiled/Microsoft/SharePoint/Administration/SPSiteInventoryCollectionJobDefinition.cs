using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("1ecc664c-bc95-40bd-b1e9-db438f2c8d10")]
[Obsolete("Site inventory collection is no longer necessary for the new analytics platform.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteInventoryCollectionJobDefinition : SPAllSitesJobDefinition
{
	public const string DefaultName = "job-site-inventory-usage-collection";

	internal const string DefaultSchedule = "daily between 03:00:00 and 06:00:00";

	public override string DisplayName => SPResource.GetString("SPSiteInventoryJobDefinitionTitle");

	public override bool EnableBackup => true;

	public override string Description => SPResource.GetString("SPSiteInventoryCollectionJobDefinitionDescription");

	public SPSiteInventoryCollectionJobDefinition()
	{
	}

	internal SPSiteInventoryCollectionJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
	}

	public override void ProcessSite(SPSite site, SPJobState jobState)
	{
		throw new NotImplementedException();
	}
}
