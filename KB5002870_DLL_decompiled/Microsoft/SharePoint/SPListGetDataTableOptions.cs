using System;

namespace Microsoft.SharePoint;

[Flags]
public enum SPListGetDataTableOptions
{
	None = 0,
	UseBooleanDataType = 1,
	RetrieveLookupIdsOnly = 2,
	UseCalculatedDataType = 4
}
