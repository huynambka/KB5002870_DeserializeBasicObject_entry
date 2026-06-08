using System;

namespace Microsoft.SharePoint.Administration;

[Obsolete("This type is obsolete.")]
public enum SPFileOperationSetting
{
	UseWebSetting,
	AlwaysDirectToShredded,
	NeverDirectToShredded
}
