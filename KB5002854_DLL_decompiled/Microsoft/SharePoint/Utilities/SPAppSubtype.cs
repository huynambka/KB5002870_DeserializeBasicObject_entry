using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Utilities;

[Flags]
internal enum SPAppSubtype
{
	None = 0,
	[Description("1")]
	Taskpane = 1,
	[Description("2")]
	Content = 2,
	[Description("3")]
	Contextual = 4,
	[Description("4")]
	Dictionary = 8,
	[Description("5")]
	SPApp = 0x10,
	[Description("6")]
	SPTheme = 0x20,
	All = 0x3F
}
