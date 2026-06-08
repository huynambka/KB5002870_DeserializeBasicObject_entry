using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200144C RID: 5196
	internal interface ISPFileAlternateStreamProvider
	{
		// Token: 0x0600D181 RID: 53633
		void GenerateStream(ISPFileAlternateStreamSource file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter);
	}
}
