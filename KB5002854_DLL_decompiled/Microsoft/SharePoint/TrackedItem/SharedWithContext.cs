using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.CrossFarm;

namespace Microsoft.SharePoint.TrackedItem;

internal class SharedWithContext
{
	public SharedWithEntryPointType SharedWithEntryPointType { get; set; }

	public SPListItem SourceItem { get; set; }

	internal SPTimeZone SourceItemTimeZone { get; set; }

	public SPUser SharedByUser { get; set; }

	public SPUser SharingInitiator { get; set; }

	public DateTime? SharingInitiatedDateTime { get; set; }

	public List<SPPrincipal> SharedToPrincipals { get; set; }

	public string ClickThroughId { get; set; }

	internal UserObjectTypeEnum SharedToUserObjectType { get; set; }

	internal List<string> SharedToUserObjects { get; set; }

	internal int SharedToPrincipalsCount { get; set; }

	internal List<string> SharedToUserObjectsAsLogin { get; set; }

	internal List<string> SharedToUserObjectsAsEmail { get; set; }

	internal SPUser SourceItemOwner { get; set; }

	internal SPWeb SourceItemParentWeb { get; set; }

	internal SPSite SourceItemParentSite { get; set; }

	internal DateTime? ContentMigrationDateTime { get; set; }
}
