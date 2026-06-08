using System;

namespace Microsoft.SharePoint;

internal class SPFileUpdateInformation
{
	internal bool MigrationSemantics { get; set; }

	internal bool SystemUpdate { get; set; }

	internal bool UseIncomingLastModifiedTime { get; set; }

	internal bool UseIncomingCreatedTime { get; set; }

	internal string MatchingETag { get; set; }

	internal string CheckLockId { get; set; }

	internal Guid OriginatorId { get; set; }

	internal bool IncrementItemVersion { get; set; }

	internal bool UpdateNoVersion { get; set; }

	internal SPFileUpdateInformation()
	{
		MigrationSemantics = false;
		SystemUpdate = false;
		UseIncomingLastModifiedTime = false;
		UseIncomingCreatedTime = false;
		MatchingETag = null;
		CheckLockId = null;
		OriginatorId = default(Guid);
		IncrementItemVersion = true;
		UpdateNoVersion = false;
	}
}
