using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal interface IRestoreStatusHandler
{
	SPDocumentLibraryRestoreJobPayLoad GetRestorePayload();

	void UpdateRestorePayLoad(SPDocumentLibraryRestoreJobPayLoad payLoad);

	void UpdateRestoreLogWithEventsInfo(List<SPDocumentLibraryRollBackEvent> events, bool isReadOnlyMode);

	void UpdateRestoreLogWithSummary(SPDocumentLibraryRestoreWorkItemState state, string stateDetail);
}
