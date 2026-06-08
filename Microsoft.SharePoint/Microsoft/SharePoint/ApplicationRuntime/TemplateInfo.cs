using System;
using System.IO;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FE9 RID: 4073
	internal abstract class TemplateInfo
	{
		// Token: 0x17003252 RID: 12882
		// (get) Token: 0x0600A588 RID: 42376
		internal abstract string TemplateUrl { get; }

		// Token: 0x17003253 RID: 12883
		// (get) Token: 0x0600A589 RID: 42377
		internal abstract string CacheKey { get; }

		// Token: 0x17003254 RID: 12884
		// (get) Token: 0x0600A58A RID: 42378
		internal abstract string Hash { get; }

		// Token: 0x0600A58B RID: 42379
		internal abstract Stream Open();

		// Token: 0x17003255 RID: 12885
		// (get) Token: 0x0600A58C RID: 42380
		internal abstract string VirtualPathProviderCacheKeyPrefix { get; }
	}
}
