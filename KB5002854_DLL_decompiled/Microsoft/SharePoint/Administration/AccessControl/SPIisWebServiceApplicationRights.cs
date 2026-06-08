using System;

namespace Microsoft.SharePoint.Administration.AccessControl;

[Flags]
public enum SPIisWebServiceApplicationRights : ulong
{
	FullControl = ulong.MaxValue,
	ChangePermissions = 9223372036854775808uL,
	Write = 0x200000000000000uL,
	Read = 0x100000000000000uL,
	None = 0uL
}
