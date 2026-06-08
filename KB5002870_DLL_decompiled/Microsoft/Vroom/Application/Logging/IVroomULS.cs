using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Vroom.Application.Logging;

internal interface IVroomULS
{
	void SendTraceTag(string throwsiteId, string message, ULSTraceLevel? traceLevelOverride = null, ULSCat traceCategoryOverride = null);

	TriggerOnIdAction SendTraceTag(string message, ULSTraceLevel? traceLevelOverride = null, ULSCat traceCategoryOverride = null);
}
