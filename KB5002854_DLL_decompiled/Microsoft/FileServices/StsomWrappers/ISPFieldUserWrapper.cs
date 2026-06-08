using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldUserWrapper : ISPFieldLookupWrapper, ISPFieldWrapper
{
	SPFieldUserSelectionMode SelectionMode { get; set; }
}
