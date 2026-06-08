using System;
using System.IO;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003424 RID: 13348
	internal class FileManifestResult
	{
		// Token: 0x0601F246 RID: 127558 RVA: 0x00AB624C File Offset: 0x00AB444C
		public FileManifestResult(Stream manifestStream, string ResourceId, string eTag)
		{
			this.ManifestStream = manifestStream;
			this.ResourceID = ResourceId;
			this.ETag = eTag;
		}

		// Token: 0x0601F247 RID: 127559 RVA: 0x00AB6269 File Offset: 0x00AB4469
		public FileManifestResult()
		{
		}

		// Token: 0x1700A082 RID: 41090
		// (get) Token: 0x0601F248 RID: 127560 RVA: 0x00AB6271 File Offset: 0x00AB4471
		// (set) Token: 0x0601F249 RID: 127561 RVA: 0x00AB6279 File Offset: 0x00AB4479
		public Stream ManifestStream { get; private set; }

		// Token: 0x1700A083 RID: 41091
		// (get) Token: 0x0601F24A RID: 127562 RVA: 0x00AB6282 File Offset: 0x00AB4482
		// (set) Token: 0x0601F24B RID: 127563 RVA: 0x00AB628A File Offset: 0x00AB448A
		public string ResourceID { get; private set; }

		// Token: 0x1700A084 RID: 41092
		// (get) Token: 0x0601F24C RID: 127564 RVA: 0x00AB6293 File Offset: 0x00AB4493
		// (set) Token: 0x0601F24D RID: 127565 RVA: 0x00AB629B File Offset: 0x00AB449B
		public string ETag { get; private set; }
	}
}
