using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[Flags]
[SubsetCallableType]
public enum SPRedirectFlags
{
	Default = 0,
	CheckUrl = 0,
	Static = 1,
	Trusted = 2,
	RelativeToLayoutsPage = 5,
	[Obsolete("Please use globalized pages in the root layouts directory instead.")]
	RelativeToLocalizedLayoutsPage = 0xD,
	UseSource = 0x10,
	DoNotEndResponse = 0x20,
	DoNotEncodeUrl = 0x40,
	DoNotInitWeb = 0x80,
	AttemptMDSNavigate = 0x100,
	RetainUrlHash = 0x200,
	ForceNonMDSRedirect = 0x400,
	AllowWebRelativeSource = 0x800
}
