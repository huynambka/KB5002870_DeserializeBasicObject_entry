using System;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Flags]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
public enum BdcRights : ulong
{
	None = 0uL,
	Execute = 1uL,
	Edit = 2uL,
	SetPermissions = 4uL,
	UseInBusinessDataInLists = 8uL,
	SelectableInClients = 0x10uL
}
