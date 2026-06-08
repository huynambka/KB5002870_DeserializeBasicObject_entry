using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[Flags]
[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
public enum SPCalculationOptions
{
	None = 0,
	PreserveEmptyValues = 1,
	StrictTypeCoercion = 2
}
