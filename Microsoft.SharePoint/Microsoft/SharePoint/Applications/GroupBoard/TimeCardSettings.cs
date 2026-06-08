using System;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034E5 RID: 13541
	internal sealed class TimeCardSettings : ITimeCardSettings
	{
		// Token: 0x0601F92F RID: 129327 RVA: 0x00AF6384 File Offset: 0x00AF4584
		public static ITimeCardSettings Create(Guid listGuid)
		{
			return new TimeCardSettings(GroupBoardUtility.GetSharePointWeb().RegionalSettings.WorkDays, GroupBoardUtility.GetSharePointWeb().Lists.GetList(listGuid, true));
		}

		// Token: 0x1700A269 RID: 41577
		// (get) Token: 0x0601F930 RID: 129328 RVA: 0x00AF63AB File Offset: 0x00AF45AB
		private SPList List
		{
			get
			{
				return this.m_list;
			}
		}

		// Token: 0x1700A26A RID: 41578
		// (get) Token: 0x0601F931 RID: 129329 RVA: 0x00AF63B3 File Offset: 0x00AF45B3
		public IGbwListProperty ListProperty
		{
			get
			{
				return this.m_listProperty;
			}
		}

		// Token: 0x0601F932 RID: 129330 RVA: 0x00AF63BB File Offset: 0x00AF45BB
		public TimeCardSettings(short workDays, SPList list)
		{
			this.m_workDays = workDays;
			this.m_list = list;
			this.m_listProperty = new TimecardV4Property(list);
		}

		// Token: 0x1700A26B RID: 41579
		// (get) Token: 0x0601F933 RID: 129331 RVA: 0x00AF63E0 File Offset: 0x00AF45E0
		// (set) Token: 0x0601F934 RID: 129332 RVA: 0x00AF642F File Offset: 0x00AF462F
		public DateTime OfficeStart
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["OfficeStart"]))
				{
					return new DateTime(2006, 1, 1, 9, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["OfficeStart"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["OfficeStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A26C RID: 41580
		// (get) Token: 0x0601F935 RID: 129333 RVA: 0x00AF6454 File Offset: 0x00AF4654
		// (set) Token: 0x0601F936 RID: 129334 RVA: 0x00AF64A3 File Offset: 0x00AF46A3
		public DateTime OfficeEnd
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["OfficeEnd"]))
				{
					return new DateTime(2006, 1, 1, 17, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["OfficeEnd"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["OfficeEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A26D RID: 41581
		// (get) Token: 0x0601F937 RID: 129335 RVA: 0x00AF64C8 File Offset: 0x00AF46C8
		// (set) Token: 0x0601F938 RID: 129336 RVA: 0x00AF6517 File Offset: 0x00AF4717
		public DateTime MidnightStart
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["MidnightStart"]))
				{
					return new DateTime(2006, 1, 1, 22, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["MidnightStart"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["MidnightStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A26E RID: 41582
		// (get) Token: 0x0601F939 RID: 129337 RVA: 0x00AF653C File Offset: 0x00AF473C
		// (set) Token: 0x0601F93A RID: 129338 RVA: 0x00AF658A File Offset: 0x00AF478A
		public DateTime MidnightEnd
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["MidnightEnd"]))
				{
					return new DateTime(2006, 1, 1, 5, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["MidnightEnd"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["MidnightEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A26F RID: 41583
		// (get) Token: 0x0601F93B RID: 129339 RVA: 0x00AF65B0 File Offset: 0x00AF47B0
		// (set) Token: 0x0601F93C RID: 129340 RVA: 0x00AF65FF File Offset: 0x00AF47FF
		public DateTime MorningStart
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["MorningStart"]))
				{
					return new DateTime(2006, 1, 1, 9, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["MorningStart"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["MorningStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A270 RID: 41584
		// (get) Token: 0x0601F93D RID: 129341 RVA: 0x00AF6624 File Offset: 0x00AF4824
		// (set) Token: 0x0601F93E RID: 129342 RVA: 0x00AF6673 File Offset: 0x00AF4873
		public DateTime MorningEnd
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["MorningEnd"]))
				{
					return new DateTime(2006, 1, 1, 12, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["MorningEnd"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["MorningEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A271 RID: 41585
		// (get) Token: 0x0601F93F RID: 129343 RVA: 0x00AF6698 File Offset: 0x00AF4898
		// (set) Token: 0x0601F940 RID: 129344 RVA: 0x00AF66E7 File Offset: 0x00AF48E7
		public DateTime AfternoonStart
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["AfternoonStart"]))
				{
					return new DateTime(2006, 1, 1, 13, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["AfternoonStart"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["AfternoonStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A272 RID: 41586
		// (get) Token: 0x0601F941 RID: 129345 RVA: 0x00AF670C File Offset: 0x00AF490C
		// (set) Token: 0x0601F942 RID: 129346 RVA: 0x00AF675B File Offset: 0x00AF495B
		public DateTime AfternoonEnd
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["AfternoonEnd"]))
				{
					return new DateTime(2006, 1, 1, 17, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["AfternoonEnd"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["AfternoonEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A273 RID: 41587
		// (get) Token: 0x0601F943 RID: 129347 RVA: 0x00AF6780 File Offset: 0x00AF4980
		// (set) Token: 0x0601F944 RID: 129348 RVA: 0x00AF67CE File Offset: 0x00AF49CE
		public DateTime StartTimeOfADay
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["StartTimeOfADay"]))
				{
					return new DateTime(2006, 1, 1, 5, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["StartTimeOfADay"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["StartTimeOfADay"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A274 RID: 41588
		// (get) Token: 0x0601F945 RID: 129349 RVA: 0x00AF67F1 File Offset: 0x00AF49F1
		// (set) Token: 0x0601F946 RID: 129350 RVA: 0x00AF6827 File Offset: 0x00AF4A27
		public int EndOfMonth
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["EndOfMonth"]))
				{
					return 31;
				}
				return Convert.ToInt32(this.ListProperty["EndOfMonth"], CultureInfo.InvariantCulture);
			}
			set
			{
				this.ListProperty["EndOfMonth"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700A275 RID: 41589
		// (get) Token: 0x0601F947 RID: 129351 RVA: 0x00AF6845 File Offset: 0x00AF4A45
		// (set) Token: 0x0601F948 RID: 129352 RVA: 0x00AF687A File Offset: 0x00AF4A7A
		public int TimeUnit
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["TimeUnit"]))
				{
					return 5;
				}
				return Convert.ToInt32(this.ListProperty["TimeUnit"], CultureInfo.InvariantCulture);
			}
			set
			{
				this.ListProperty["TimeUnit"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700A276 RID: 41590
		// (get) Token: 0x0601F949 RID: 129353 RVA: 0x00AF6898 File Offset: 0x00AF4A98
		// (set) Token: 0x0601F94A RID: 129354 RVA: 0x00AF68C7 File Offset: 0x00AF4AC7
		public string RestTimeUnit
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["RestTimeUnit"]))
				{
					return "01:00";
				}
				return this.ListProperty["RestTimeUnit"];
			}
			set
			{
				this.ListProperty["RestTimeUnit"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700A277 RID: 41591
		// (get) Token: 0x0601F94B RID: 129355 RVA: 0x00AF68E4 File Offset: 0x00AF4AE4
		// (set) Token: 0x0601F94C RID: 129356 RVA: 0x00AF6919 File Offset: 0x00AF4B19
		public bool CalcDetails
		{
			get
			{
				return !string.IsNullOrEmpty(this.ListProperty["CalcDetails"]) && this.ListProperty["CalcDetails"] == "1";
			}
			set
			{
				if (value)
				{
					this.ListProperty["CalcDetails"] = "1";
					return;
				}
				this.ListProperty["CalcDetails"] = "0";
			}
		}

		// Token: 0x1700A278 RID: 41592
		// (get) Token: 0x0601F94D RID: 129357 RVA: 0x00AF6949 File Offset: 0x00AF4B49
		// (set) Token: 0x0601F94E RID: 129358 RVA: 0x00AF697E File Offset: 0x00AF4B7E
		public bool Flex
		{
			get
			{
				return !string.IsNullOrEmpty(this.ListProperty["FlexKey"]) && this.ListProperty["FlexKey"] == "1";
			}
			set
			{
				if (value)
				{
					this.ListProperty["FlexKey"] = "1";
					return;
				}
				this.ListProperty["FlexKey"] = "0";
			}
		}

		// Token: 0x0601F94F RID: 129359 RVA: 0x00AF69AE File Offset: 0x00AF4BAE
		public bool IsNonWorkingDay(int dayOfWeek)
		{
			GroupBoardUtility.Assert(dayOfWeek <= 6);
			return (this.m_workDays & (short)Math.Pow(2.0, (double)(6 - dayOfWeek))) <= 0;
		}

		// Token: 0x1700A279 RID: 41593
		// (get) Token: 0x0601F950 RID: 129360 RVA: 0x00AF69DC File Offset: 0x00AF4BDC
		// (set) Token: 0x0601F951 RID: 129361 RVA: 0x00AF6A34 File Offset: 0x00AF4C34
		public string NonWorkingDaysView
		{
			get
			{
				if (!string.IsNullOrEmpty(this.ListProperty["NonWorkDaysViewKey"]))
				{
					return this.ListProperty["NonWorkDaysViewKey"];
				}
				SPView defaultNonWorkingDaysView = GroupBoardUtility.GetDefaultNonWorkingDaysView();
				if (defaultNonWorkingDaysView == null)
				{
					return string.Empty;
				}
				return defaultNonWorkingDaysView.ID.ToString();
			}
			set
			{
				this.ListProperty["NonWorkDaysViewKey"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700A27A RID: 41594
		// (get) Token: 0x0601F952 RID: 129362 RVA: 0x00AF6A54 File Offset: 0x00AF4C54
		// (set) Token: 0x0601F953 RID: 129363 RVA: 0x00AF6AA3 File Offset: 0x00AF4CA3
		public DateTime CoreTimeEnd
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["CoreTimeEnd"]))
				{
					return new DateTime(2006, 1, 1, 15, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["CoreTimeEnd"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["CoreTimeEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x1700A27B RID: 41595
		// (get) Token: 0x0601F954 RID: 129364 RVA: 0x00AF6AC8 File Offset: 0x00AF4CC8
		// (set) Token: 0x0601F955 RID: 129365 RVA: 0x00AF6B17 File Offset: 0x00AF4D17
		public DateTime CoreTimeStart
		{
			get
			{
				if (string.IsNullOrEmpty(this.ListProperty["CoreTimeStart"]))
				{
					return new DateTime(2006, 1, 1, 11, 0, 0);
				}
				return DateTime.Parse(this.ListProperty["CoreTimeStart"], DateTimeFormatInfo.InvariantInfo);
			}
			set
			{
				this.ListProperty["CoreTimeStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
			}
		}

		// Token: 0x0601F956 RID: 129366 RVA: 0x00AF6B3A File Offset: 0x00AF4D3A
		public void Update()
		{
			this.ListProperty.Update();
			this.List.Update();
		}

		// Token: 0x1700A27C RID: 41596
		// (get) Token: 0x0601F957 RID: 129367 RVA: 0x00AF6B52 File Offset: 0x00AF4D52
		// (set) Token: 0x0601F958 RID: 129368 RVA: 0x00AF6B5F File Offset: 0x00AF4D5F
		public string ListName
		{
			get
			{
				return this.List.Title;
			}
			set
			{
				this.List.Title = value;
			}
		}

		// Token: 0x1700A27D RID: 41597
		// (get) Token: 0x0601F959 RID: 129369 RVA: 0x00AF6B6D File Offset: 0x00AF4D6D
		// (set) Token: 0x0601F95A RID: 129370 RVA: 0x00AF6B7A File Offset: 0x00AF4D7A
		public string ListDescription
		{
			get
			{
				return this.List.Description;
			}
			set
			{
				this.List.Description = value;
			}
		}

		// Token: 0x1700A27E RID: 41598
		// (get) Token: 0x0601F95B RID: 129371 RVA: 0x00AF6B88 File Offset: 0x00AF4D88
		// (set) Token: 0x0601F95C RID: 129372 RVA: 0x00AF6B95 File Offset: 0x00AF4D95
		public bool OnQuickLaunch
		{
			get
			{
				return this.List.OnQuickLaunch;
			}
			set
			{
				this.List.OnQuickLaunch = value;
			}
		}

		// Token: 0x04019E05 RID: 105989
		private SPList m_list;

		// Token: 0x04019E06 RID: 105990
		private IGbwListProperty m_listProperty;

		// Token: 0x04019E07 RID: 105991
		private short m_workDays;
	}
}
