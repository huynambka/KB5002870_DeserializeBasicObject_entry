using System;

namespace AbsBlobStore.AzureStorage;

[Flags]
public enum SharedAccessAccountResourceTypes
{
	None = 0,
	Service = 1,
	Container = 2,
	Object = 4
}
