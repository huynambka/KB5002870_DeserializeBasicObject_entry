using System;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[Flags]
[Serializable]
internal enum BdcRightsInternal : ulong
{
	None = 0uL,
	Execute = 1uL,
	Edit = 2uL,
	SetPermissions = 4uL,
	UseInBusinessDataInLists = 8uL,
	SelectableInClients = 0x10uL
}
