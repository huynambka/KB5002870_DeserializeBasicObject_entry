using System;

namespace Microsoft.Office.Server.Microfeed;

[Flags]
internal enum SPMicrofeedContentDataTypes
{
	AccountName = 4,
	ContentUri = 8,
	DataLink = 0x10,
	None = 0,
	String = 2,
	Tag = 0x20,
	Uri = 1
}
