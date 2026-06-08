using System;

namespace Microsoft.SharePoint.Client;

[Flags]
public enum AddFieldOptions
{
	DefaultValue = 0,
	AddToDefaultContentType = 1,
	AddToNoContentType = 2,
	AddToAllContentTypes = 4,
	AddFieldInternalNameHint = 8,
	AddFieldToDefaultView = 0x10,
	AddFieldCheckDisplayName = 0x20
}
