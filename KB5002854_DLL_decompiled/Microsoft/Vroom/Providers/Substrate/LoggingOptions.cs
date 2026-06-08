using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.Vroom.Providers.Substrate;

public class LoggingOptions
{
	internal SPComponentId ComponentId { get; set; }

	internal SPFeatureId FeatureId { get; set; }

	internal SPOperationId OperationId { get; set; }
}
