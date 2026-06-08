using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200340A RID: 13322
	internal class SyncEnumerationRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1D2 RID: 127442 RVA: 0x00AB400E File Offset: 0x00AB220E
		protected override bool IsRequestValid()
		{
			if (!base.IsSyncRequest())
			{
				throw new ClientSyncBadRequestException(base.ErrorMessage);
			}
			return true;
		}
	}
}
