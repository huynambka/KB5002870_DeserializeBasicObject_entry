using System;
using System.Collections;
using System.IO;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x0200144D RID: 5197
	internal interface ISPFileAlternateStreamSource
	{
		// Token: 0x17003FAF RID: 16303
		// (get) Token: 0x0600D182 RID: 53634
		SPFileLevel Level { get; }

		// Token: 0x17003FB0 RID: 16304
		// (get) Token: 0x0600D183 RID: 53635
		int HistoricalVersion { get; }

		// Token: 0x17003FB1 RID: 16305
		// (get) Token: 0x0600D184 RID: 53636
		string ETag { get; }

		// Token: 0x17003FB2 RID: 16306
		// (get) Token: 0x0600D185 RID: 53637
		string ContentTag { get; }

		// Token: 0x17003FB3 RID: 16307
		// (get) Token: 0x0600D186 RID: 53638
		[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "A701C166-3819-46DF-9CB7-96A131ABD9E9")]
		string ServerRelativeUrl { get; }

		// Token: 0x17003FB4 RID: 16308
		// (get) Token: 0x0600D187 RID: 53639
		SPResourcePath ServerRelativePath { get; }

		// Token: 0x17003FB5 RID: 16309
		// (get) Token: 0x0600D188 RID: 53640
		SPWeb Web { get; }

		// Token: 0x0600D189 RID: 53641
		Stream OpenBinaryStream(SPOpenBinaryOptions options, out string etag, out string contentTag);

		// Token: 0x17003FB6 RID: 16310
		// (get) Token: 0x0600D18A RID: 53642
		Hashtable Properties { get; }
	}
}
