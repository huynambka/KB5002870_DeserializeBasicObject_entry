using System;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[Flags]
internal enum SandboxOperationType : uint
{
	None = 0u,
	Add = 1u,
	Edit = 2u,
	Delete = 4u,
	Move = 8u,
	Copy = 0x10u,
	MembershipChange = 0x20u,
	Merge = 0x40u,
	All = uint.MaxValue
}
