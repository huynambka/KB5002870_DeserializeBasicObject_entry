using System.Collections.Generic;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal interface ISPFileStreamReader : ISPFileStreamReaderInterop
{
	SPMonitoredScope ScopeForInput { get; }

	void SetInputLockBytesForRead(ref SPFileInfo fileInfo, SqlSession session, PrefetchResult prefetchResult, IEnumerable<SeedBlob> seedBlobs);
}
