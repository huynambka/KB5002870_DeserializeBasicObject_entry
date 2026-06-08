using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006FE RID: 1790
	internal interface IDeadAbsBlobsAbsHelper
	{
		// Token: 0x060045BC RID: 17852
		bool SendAzureJobsMessage(IEnumerable<BlobRecord> deadBlobs);
	}
}
