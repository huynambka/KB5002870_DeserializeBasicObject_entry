using System;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Flags]
internal enum MethodInstanceMatchFlags
{
	EqualTo = 0,
	SmallerThan = 1,
	LargerThan = 2,
	Closest = 3,
	DoNotThrow = 8
}
