using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPUserCollectionFlags
{
	UCF_Nil = 0,
	UCF_FetchExtToken = 1,
	UCF_FetchSTSToken = 2,
	UCF_IgnoreNonNormalizedUser = 4
}
