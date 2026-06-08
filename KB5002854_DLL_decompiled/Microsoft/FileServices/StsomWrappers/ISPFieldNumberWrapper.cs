using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldNumberWrapper : ISPFieldWrapper
{
	SPNumberFormatTypes DisplayFormat { get; set; }

	double MaximumValue { get; set; }

	double MinimumValue { get; set; }

	bool ShowAsPercentage { get; set; }
}
