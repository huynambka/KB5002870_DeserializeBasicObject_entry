using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum XmlHelperFlags
{
	None = 0,
	AddNameSpace = 1,
	AddPermissions = 2,
	AddServerRedir = 4,
	AllProperties = 8,
	AppendOnlyHistory = 0x10,
	AllowRichText = 0x20,
	SkipFieldsWithInvalidName = 0x40,
	RemoveInvalidXmlChars = 0x80,
	Workflow = 0x100,
	ForceBrowserRender = 0x200,
	IncludeDenyMask = 0x400,
	TrimScopes = 0x800
}
