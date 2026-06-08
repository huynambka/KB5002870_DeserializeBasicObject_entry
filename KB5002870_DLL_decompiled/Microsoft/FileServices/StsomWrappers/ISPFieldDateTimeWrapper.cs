using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldDateTimeWrapper : ISPFieldWrapper
{
	SPDateTimeFieldFormatType DisplayFormat { get; set; }

	SPDateTimeFieldFriendlyFormatType FriendlyDisplayFormat { get; set; }
}
