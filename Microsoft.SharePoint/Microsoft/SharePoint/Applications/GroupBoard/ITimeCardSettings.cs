using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034E1 RID: 13537
	internal interface ITimeCardSettings
	{
		// Token: 0x1700A251 RID: 41553
		// (get) Token: 0x0601F8F9 RID: 129273
		// (set) Token: 0x0601F8FA RID: 129274
		bool CalcDetails { get; set; }

		// Token: 0x1700A252 RID: 41554
		// (get) Token: 0x0601F8FB RID: 129275
		// (set) Token: 0x0601F8FC RID: 129276
		DateTime CoreTimeEnd { get; set; }

		// Token: 0x1700A253 RID: 41555
		// (get) Token: 0x0601F8FD RID: 129277
		// (set) Token: 0x0601F8FE RID: 129278
		DateTime CoreTimeStart { get; set; }

		// Token: 0x1700A254 RID: 41556
		// (get) Token: 0x0601F8FF RID: 129279
		// (set) Token: 0x0601F900 RID: 129280
		DateTime AfternoonEnd { get; set; }

		// Token: 0x1700A255 RID: 41557
		// (get) Token: 0x0601F901 RID: 129281
		// (set) Token: 0x0601F902 RID: 129282
		DateTime AfternoonStart { get; set; }

		// Token: 0x1700A256 RID: 41558
		// (get) Token: 0x0601F903 RID: 129283
		// (set) Token: 0x0601F904 RID: 129284
		DateTime StartTimeOfADay { get; set; }

		// Token: 0x1700A257 RID: 41559
		// (get) Token: 0x0601F905 RID: 129285
		// (set) Token: 0x0601F906 RID: 129286
		int EndOfMonth { get; set; }

		// Token: 0x1700A258 RID: 41560
		// (get) Token: 0x0601F907 RID: 129287
		// (set) Token: 0x0601F908 RID: 129288
		bool Flex { get; set; }

		// Token: 0x0601F909 RID: 129289
		bool IsNonWorkingDay(int dayOfWeek);

		// Token: 0x1700A259 RID: 41561
		// (get) Token: 0x0601F90A RID: 129290
		// (set) Token: 0x0601F90B RID: 129291
		string NonWorkingDaysView { get; set; }

		// Token: 0x1700A25A RID: 41562
		// (get) Token: 0x0601F90C RID: 129292
		// (set) Token: 0x0601F90D RID: 129293
		DateTime MidnightEnd { get; set; }

		// Token: 0x1700A25B RID: 41563
		// (get) Token: 0x0601F90E RID: 129294
		// (set) Token: 0x0601F90F RID: 129295
		DateTime MidnightStart { get; set; }

		// Token: 0x1700A25C RID: 41564
		// (get) Token: 0x0601F910 RID: 129296
		// (set) Token: 0x0601F911 RID: 129297
		DateTime MorningEnd { get; set; }

		// Token: 0x1700A25D RID: 41565
		// (get) Token: 0x0601F912 RID: 129298
		// (set) Token: 0x0601F913 RID: 129299
		DateTime MorningStart { get; set; }

		// Token: 0x1700A25E RID: 41566
		// (get) Token: 0x0601F914 RID: 129300
		// (set) Token: 0x0601F915 RID: 129301
		DateTime OfficeEnd { get; set; }

		// Token: 0x1700A25F RID: 41567
		// (get) Token: 0x0601F916 RID: 129302
		// (set) Token: 0x0601F917 RID: 129303
		DateTime OfficeStart { get; set; }

		// Token: 0x1700A260 RID: 41568
		// (get) Token: 0x0601F918 RID: 129304
		// (set) Token: 0x0601F919 RID: 129305
		string RestTimeUnit { get; set; }

		// Token: 0x1700A261 RID: 41569
		// (get) Token: 0x0601F91A RID: 129306
		// (set) Token: 0x0601F91B RID: 129307
		int TimeUnit { get; set; }

		// Token: 0x1700A262 RID: 41570
		// (get) Token: 0x0601F91C RID: 129308
		// (set) Token: 0x0601F91D RID: 129309
		string ListName { get; set; }

		// Token: 0x1700A263 RID: 41571
		// (get) Token: 0x0601F91E RID: 129310
		// (set) Token: 0x0601F91F RID: 129311
		string ListDescription { get; set; }

		// Token: 0x1700A264 RID: 41572
		// (get) Token: 0x0601F920 RID: 129312
		// (set) Token: 0x0601F921 RID: 129313
		bool OnQuickLaunch { get; set; }

		// Token: 0x0601F922 RID: 129314
		void Update();
	}
}
