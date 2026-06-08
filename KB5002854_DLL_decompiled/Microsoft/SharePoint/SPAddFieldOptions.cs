using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AddFieldOptions", ServerTypeId = "{2b6ef6c5-00b4-48ef-bc7c-2db4eb650057}")]
[Flags]
[SubsetCallableType]
public enum SPAddFieldOptions
{
	[ClientCallable(Name = "DefaultValue")]
	Default = 0,
	AddToDefaultContentType = 1,
	AddToNoContentType = 2,
	AddToAllContentTypes = 4,
	AddFieldInternalNameHint = 8,
	AddFieldToDefaultView = 0x10,
	AddFieldCheckDisplayName = 0x20
}
