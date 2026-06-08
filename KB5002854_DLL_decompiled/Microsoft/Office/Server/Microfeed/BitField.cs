using System;

namespace Microsoft.Office.Server.Microfeed;

[Flags]
internal enum BitField : uint
{
	crossGeoCallMade = 4u,
	distributedCacheFailure = 2u,
	entityCleanupHappened = 0x40u,
	entityRepopFailed = 0x10u,
	entityRepopHappened = 8u,
	failedRequest = 1u,
	invalid = uint.MaxValue,
	missingLMTRegionFound = 0x20u
}
