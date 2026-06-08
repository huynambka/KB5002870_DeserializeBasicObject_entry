using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities.Geneva;

internal interface IGenevaTag
{
	SPComponentId Component { get; }

	SPFeatureId Feature { get; }

	SPOperationId Operation { get; }
}
