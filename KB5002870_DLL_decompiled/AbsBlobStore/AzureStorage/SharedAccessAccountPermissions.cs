using System;

namespace AbsBlobStore.AzureStorage;

[Flags]
public enum SharedAccessAccountPermissions
{
	None = 0,
	Read = 1,
	Add = 2,
	Create = 4,
	Update = 8,
	ProcessMessages = 0x10,
	Write = 0x20,
	Delete = 0x40,
	List = 0x80
}
