using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "442958de-c36c-4ef2-a4b9-cf37aa2891b1", ValueObject = true, Name = "RenderListFormDataOptions", IsBeta = true)]
[Flags]
internal enum SPRenderExtendedListFormDataOptions
{
	None = 0,
	ExcludeListSchema = 1,
	IncludeAttachments = 2,
	IncludeListViewData = 4,
	IncludeAppendOnlyData = 8
}
