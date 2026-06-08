using System;

namespace Microsoft.Office.Server.Search.Administration;

[Flags]
public enum HybridFeaturesFlags
{
	FlagsValid = 1,
	CustomClaimsMapping = 2,
	HybridClaimMapping = 4,
	MsodsSidMapping = 8
}
