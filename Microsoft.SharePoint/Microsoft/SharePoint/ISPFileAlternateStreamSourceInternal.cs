using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x0200144E RID: 5198
	internal interface ISPFileAlternateStreamSourceInternal : ISPFileAlternateStreamSource
	{
		// Token: 0x0600D18B RID: 53643
		void GenerateAlternateStream(ISPFileAlternateStreamProvider provider, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter);

		// Token: 0x0600D18C RID: 53644
		void CommitProperties(Dictionary<object, object> props);
	}
}
