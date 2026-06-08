using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E7 RID: 2279
	internal enum FileUrlRedirectResponse
	{
		// Token: 0x040038C2 RID: 14530
		Success,
		// Token: 0x040038C3 RID: 14531
		Concurrent,
		// Token: 0x040038C4 RID: 14532
		Fail,
		// Token: 0x040038C5 RID: 14533
		FileNotFound,
		// Token: 0x040038C6 RID: 14534
		FileNameInvalid,
		// Token: 0x040038C7 RID: 14535
		FileUrlRedirectManagerDisabled,
		// Token: 0x040038C8 RID: 14536
		NoInput,
		// Token: 0x040038C9 RID: 14537
		NoWebResponse,
		// Token: 0x040038CA RID: 14538
		ParseXMLFail,
		// Token: 0x040038CB RID: 14539
		InvalidProofKeyInput,
		// Token: 0x040038CC RID: 14540
		ProofKeysError,
		// Token: 0x040038CD RID: 14541
		UrlInvalid,
		// Token: 0x040038CE RID: 14542
		WOPIApplicationConflict,
		// Token: 0x040038CF RID: 14543
		WOPIApplicationNotExist,
		// Token: 0x040038D0 RID: 14544
		WebRequestNotFound,
		// Token: 0x040038D1 RID: 14545
		WebRequestUnauthorized
	}
}
