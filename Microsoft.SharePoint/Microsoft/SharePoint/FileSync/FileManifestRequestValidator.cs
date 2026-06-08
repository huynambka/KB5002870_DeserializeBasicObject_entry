using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003412 RID: 13330
	internal class FileManifestRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F200 RID: 127488 RVA: 0x00AB57B5 File Offset: 0x00AB39B5
		protected override bool IsRequestValid()
		{
			base.StatusCode = HttpStatusCode.OK;
			return true;
		}
	}
}
