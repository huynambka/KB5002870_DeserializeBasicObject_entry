using System;

namespace Microsoft.Office.Visio.Server.Model;

[Flags]
internal enum MetaPropertyFlags
{
	Indexer = 1,
	NameIndexer = 3,
	Extension = 0x80
}
