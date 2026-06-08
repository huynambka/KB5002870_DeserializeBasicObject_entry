using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal interface ISearchSchemaDatabase
{
	void SetSchema(byte[] compressedSchema, DateTime lastModifiedTime, int maxVersionsToKeep);

	DateTime GetLastModifiedTime();
}
