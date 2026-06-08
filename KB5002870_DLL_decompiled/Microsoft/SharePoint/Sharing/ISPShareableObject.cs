using System;

namespace Microsoft.SharePoint.Sharing;

internal interface ISPShareableObject
{
	SPWeb Web { get; }

	Guid UniqueId { get; }

	string ProgID { get; }

	SPSecurableObject Securable { get; }
}
