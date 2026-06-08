using Cil;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities;

internal class SPUnifiedAppsSSRFetchQosEvent : SPUnifiedAppsOfficeBundleQosEventBase
{
	[LoggingField(LogProperty = true)]
	internal long StreamSizeInBytes { get; set; }

	internal SPUnifiedAppsSSRFetchQosEvent(SPFeatureId featureId)
		: base(featureId)
	{
		StreamSizeInBytes = -1L;
	}
}
