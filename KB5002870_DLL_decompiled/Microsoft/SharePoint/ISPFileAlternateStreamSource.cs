using System.Collections;
using System.IO;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal interface ISPFileAlternateStreamSource
{
	SPFileLevel Level { get; }

	int HistoricalVersion { get; }

	string ETag { get; }

	string ContentTag { get; }

	[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "A701C166-3819-46DF-9CB7-96A131ABD9E9")]
	string ServerRelativeUrl { get; }

	SPResourcePath ServerRelativePath { get; }

	SPWeb Web { get; }

	Hashtable Properties { get; }

	Stream OpenBinaryStream(SPOpenBinaryOptions options, out string etag, out string contentTag);
}
