using System;

namespace Microsoft.SharePoint;

internal class SPFolderUpdateInformation
{
	internal bool UseIncomingLastModifiedTime { get; set; }

	internal bool UseIncomingCreatedTime { get; set; }

	internal string MatchingETag { get; set; }

	internal Guid OriginatorId { get; set; }

	internal bool UpdateNoVersion { get; set; }

	internal SPFolderUpdateInformation()
	{
		UseIncomingLastModifiedTime = false;
		UseIncomingCreatedTime = false;
		MatchingETag = null;
		OriginatorId = Guid.Empty;
		UpdateNoVersion = false;
	}
}
