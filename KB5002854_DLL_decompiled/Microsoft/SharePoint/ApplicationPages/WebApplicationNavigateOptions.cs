using System;

namespace Microsoft.SharePoint.ApplicationPages;

[Flags]
internal enum WebApplicationNavigateOptions
{
	None = 0,
	Privileged = 2,
	NoSelect = 4,
	AppendSelectionIdParameter = 0x10,
	DisableForCentralAdmin = 0x20,
	FullPage = 0,
	ModalDialog = 8
}
