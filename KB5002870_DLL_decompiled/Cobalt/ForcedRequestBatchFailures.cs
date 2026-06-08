using System;

namespace Cobalt;

[AutoRandomEnum]
[Flags]
public enum ForcedRequestBatchFailures : uint
{
	IrmProtected = 1u,
	FileUnauthorizedAccess = 2u
}
