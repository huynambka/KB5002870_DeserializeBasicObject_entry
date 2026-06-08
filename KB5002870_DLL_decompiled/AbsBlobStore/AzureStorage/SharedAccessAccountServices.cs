using System;

namespace AbsBlobStore.AzureStorage;

[Flags]
public enum SharedAccessAccountServices
{
	None = 0,
	Blob = 1,
	File = 2,
	Queue = 4,
	Table = 8
}
