using System;

namespace Microsoft.SharePoint.ApplicationPages;

[Flags]
internal enum ServiceApplicationNavigateOptions
{
	None = 0,
	AppendSelectionIdParameter = 0x10,
	FullPage = 0,
	ModalDialog = 8
}
