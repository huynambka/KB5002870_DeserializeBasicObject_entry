using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020013F1 RID: 5105
	[SubsetCallableType]
	[ClientCallableType(Name = "CalendarType", ServerTypeId = "{CD94D520-94F8-4bed-84A2-EA49EEDA9B93}")]
	public enum SPCalendarType
	{
		// Token: 0x04008336 RID: 33590
		None,
		// Token: 0x04008337 RID: 33591
		Gregorian,
		// Token: 0x04008338 RID: 33592
		Japan = 3,
		// Token: 0x04008339 RID: 33593
		Taiwan,
		// Token: 0x0400833A RID: 33594
		Korea,
		// Token: 0x0400833B RID: 33595
		Hijri,
		// Token: 0x0400833C RID: 33596
		Thai,
		// Token: 0x0400833D RID: 33597
		Hebrew,
		// Token: 0x0400833E RID: 33598
		GregorianMEFrench,
		// Token: 0x0400833F RID: 33599
		GregorianArabic,
		// Token: 0x04008340 RID: 33600
		GregorianXLITEnglish,
		// Token: 0x04008341 RID: 33601
		GregorianXLITFrench,
		// Token: 0x04008342 RID: 33602
		KoreaJapanLunar = 14,
		// Token: 0x04008343 RID: 33603
		ChineseLunar,
		// Token: 0x04008344 RID: 33604
		SakaEra,
		// Token: 0x04008345 RID: 33605
		UmAlQura = 23
	}
}
