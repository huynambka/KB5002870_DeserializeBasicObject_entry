using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[Flags]
public enum ShareUrlType
{
	None = 0,
	ReadOnly = 1,
	ReadWrite = 2
}
