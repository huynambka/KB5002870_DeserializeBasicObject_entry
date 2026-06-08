using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldChoiceWrapper : ISPFieldMultiChoiceWrapper, ISPFieldWrapper
{
	SPChoiceFormatType EditFormat { get; set; }
}
