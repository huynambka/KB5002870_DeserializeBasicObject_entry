using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002134 RID: 8500
	internal interface IRestoreStatusHandler
	{
		// Token: 0x06014D6E RID: 85358
		SPDocumentLibraryRestoreJobPayLoad GetRestorePayload();

		// Token: 0x06014D6F RID: 85359
		void UpdateRestorePayLoad(SPDocumentLibraryRestoreJobPayLoad payLoad);

		// Token: 0x06014D70 RID: 85360
		void UpdateRestoreLogWithEventsInfo(List<SPDocumentLibraryRollBackEvent> events, bool isReadOnlyMode);

		// Token: 0x06014D71 RID: 85361
		void UpdateRestoreLogWithSummary(SPDocumentLibraryRestoreWorkItemState state, string stateDetail);
	}
}
