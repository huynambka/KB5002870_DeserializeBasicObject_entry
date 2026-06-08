using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001125 RID: 4389
	internal interface ISPFileStreamReader : ISPFileStreamReaderInterop
	{
		// Token: 0x0600B035 RID: 45109
		void SetInputLockBytesForRead(ref SPFileInfo fileInfo, SqlSession session, PrefetchResult prefetchResult, IEnumerable<SeedBlob> seedBlobs);

		// Token: 0x1700351E RID: 13598
		// (get) Token: 0x0600B036 RID: 45110
		SPMonitoredScope ScopeForInput { get; }
	}
}
