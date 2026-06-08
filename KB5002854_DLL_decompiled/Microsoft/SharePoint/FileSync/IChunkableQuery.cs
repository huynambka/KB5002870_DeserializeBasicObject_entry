using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal interface IChunkableQuery
{
	IEnumerable<string> ChunkedQuery { get; }

	string Query { get; }

	SPQuery.SPQueryOpt QueryOpt { get; }

	SPFolder Folder { get; }
}
