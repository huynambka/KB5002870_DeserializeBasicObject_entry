using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200169C RID: 5788
	internal enum SPAlertFilterEncodeResult
	{
		// Token: 0x040093E5 RID: 37861
		Success = 1,
		// Token: 0x040093E6 RID: 37862
		UnknownError = 0,
		// Token: 0x040093E7 RID: 37863
		TooLongFilterError = -100,
		// Token: 0x040093E8 RID: 37864
		QueryTagMoreThanOnceError = -200,
		// Token: 0x040093E9 RID: 37865
		StringCompError = -300,
		// Token: 0x040093EA RID: 37866
		UnknownOperatorError = -400,
		// Token: 0x040093EB RID: 37867
		TodayTokenOffsetDaysError = -500
	}
}
