using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "9631A3F1-DDC4-4C20-9D47-39549CE37FF7", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class LinkInfo
{
	internal Guid SharedObjectId { get; set; }

	[ClientCallableProperty(Name = "linkDetails")]
	public SharingLinkInfo LinkDetails { get; set; }

	[ClientCallableProperty(Name = "isInherited")]
	public bool IsInherited { get; set; }

	[ClientCallableProperty(Name = "linkMembers")]
	public List<Principal> LinkMembers { get; set; }
}
