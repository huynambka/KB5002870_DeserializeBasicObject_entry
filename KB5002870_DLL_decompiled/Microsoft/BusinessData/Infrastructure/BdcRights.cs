using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Infrastructure;

[Flags]
[Serializable]
public enum BdcRights : long
{
	[EnumMember]
	None = 0L,
	[EnumMember]
	Execute = 1L,
	[EnumMember]
	Edit = 2L,
	[EnumMember]
	SetPermissions = 4L,
	[EnumMember]
	UseInBusinessDataInLists = 8L,
	[EnumMember]
	SelectableInClients = 0x10L
}
