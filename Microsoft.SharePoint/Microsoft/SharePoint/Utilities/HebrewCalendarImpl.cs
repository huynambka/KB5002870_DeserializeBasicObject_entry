using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A8 RID: 8616
	internal class HebrewCalendarImpl
	{
		// Token: 0x060152DE RID: 86750 RVA: 0x00825F0A File Offset: 0x0082410A
		internal bool IsYearLeap(int year)
		{
			return (year + 11) * 7 % 19 < 7;
		}

		// Token: 0x060152DF RID: 86751 RVA: 0x00825F18 File Offset: 0x00824118
		internal int MonthsInYear(int year)
		{
			if (!this.IsYearLeap(year))
			{
				return 12;
			}
			return 13;
		}

		// Token: 0x060152E0 RID: 86752 RVA: 0x00825F28 File Offset: 0x00824128
		internal int DateToJulianDay(int year, int month, int day)
		{
			int num = this.JulianDayAtYearStart(year);
			int num2 = this.JulianDayAtYearStart(year + 1);
			int num3 = num2 - num;
			bool flag = num3 > 365;
			if (flag)
			{
				num += (int)this._DaysAccumInMonths[1, num3 - 383, month - 1];
			}
			else
			{
				num += (int)this._DaysAccumInMonths[0, num3 - 353, month - 1];
			}
			return num + (day - 1);
		}

		// Token: 0x060152E1 RID: 86753 RVA: 0x00825F94 File Offset: 0x00824194
		internal void JulianDayToDate(int jDay, ref SimpleDate di)
		{
			di.Year = 400 * jDay / 146097 + 5361;
			if (this.JulianDayAtYearStart(di.Year + 1) <= jDay && jDay != 233296)
			{
				di.Year++;
			}
			int num = this.JulianDayAtYearStart(di.Year);
			int num2 = this.JulianDayAtYearStart(di.Year + 1);
			int num3 = num2 - num;
			bool flag = num3 > 365;
			jDay -= num;
			di.Month = 1 + (jDay >> 5);
			if (di.Month < 13 && jDay >= (int)this._DaysAccumInMonths[flag ? 1 : 0, flag ? (num3 - 383) : (num3 - 353), di.Month])
			{
				di.Month++;
			}
			di.Day = 1 + jDay - (int)this._DaysAccumInMonths[flag ? 1 : 0, flag ? (num3 - 383) : (num3 - 353), di.Month - 1];
		}

		// Token: 0x060152E2 RID: 86754 RVA: 0x00826098 File Offset: 0x00824298
		internal int DaysInMonth(int year, int month)
		{
			int num = this.JulianDayAtYearStart(year);
			int num2 = this.JulianDayAtYearStart(year + 1);
			int num3 = num2 - num;
			bool flag = num3 > 365;
			return (int)(this._DaysAccumInMonths[flag ? 1 : 0, flag ? (num3 - 383) : (num3 - 353), month] - this._DaysAccumInMonths[flag ? 1 : 0, flag ? (num3 - 383) : (num3 - 353), month - 1]);
		}

		// Token: 0x060152E3 RID: 86755 RVA: 0x00826113 File Offset: 0x00824313
		internal int JulianDayAtYearStart(int year)
		{
			return (year - 5361) * 146097 / 400 - 114 + (int)this._DaysAccumDiffInYears[year - 5361] - 30;
		}

		// Token: 0x0400DC17 RID: 56343
		private const int _Jday0From5361 = 114;

		// Token: 0x0400DC18 RID: 56344
		private const int _JdayMaxFrom5999 = 233296;

		// Token: 0x0400DC19 RID: 56345
		private readonly short[,,] _DaysAccumInMonths = new short[,,]
		{
			{
				{
					0, 30, 59, 88, 117, 147, 176, 206, 235, 265,
					294, 324, 353, 353
				},
				{
					0, 30, 59, 89, 118, 148, 177, 207, 236, 266,
					295, 325, 354, 354
				},
				{
					0, 30, 60, 90, 119, 149, 178, 208, 237, 267,
					296, 326, 355, 355
				}
			},
			{
				{
					0, 30, 59, 88, 117, 147, 177, 206, 236, 265,
					295, 324, 354, 383
				},
				{
					0, 30, 59, 89, 118, 148, 178, 207, 237, 266,
					296, 325, 355, 384
				},
				{
					0, 30, 60, 90, 119, 149, 179, 208, 238, 267,
					297, 326, 356, 385
				}
			}
		};

		// Token: 0x0400DC1A RID: 56346
		private readonly byte[] _DaysAccumDiffInYears = new byte[]
		{
			30, 48, 37, 27, 47, 34, 53, 43, 33, 50,
			39, 29, 49, 37, 25, 45, 34, 51, 41, 30,
			50, 37, 26, 46, 36, 53, 42, 32, 50, 39,
			28, 48, 38, 26, 44, 34, 52, 41, 30, 50,
			39, 27, 46, 35, 53, 43, 31, 51, 39, 29,
			47, 37, 25, 44, 33, 53, 41, 30, 49, 39,
			28, 46, 35, 53, 42, 32, 51, 40, 28, 48,
			37, 26, 44, 33, 53, 42, 30, 49, 39, 28,
			46, 35, 55, 42, 31, 51, 41, 29, 47, 37,
			26, 45, 33, 53, 42, 31, 49, 38, 28, 45,
			35, 54, 44, 32, 50, 40, 30, 48, 36, 26,
			46, 35, 52, 42, 31, 49, 38, 27, 47, 35,
			54, 43, 33, 51, 39, 29, 47, 37, 25, 45,
			33, 52, 41, 31, 49, 38, 28, 47, 36, 54,
			44, 32, 50, 40, 29, 48, 36, 26, 45, 34,
			52, 41, 31, 50, 38, 27, 47, 36, 54, 43,
			33, 50, 39, 29, 49, 37, 25, 45, 34, 54,
			41, 30, 50, 40, 27, 46, 36, 54, 43, 32,
			52, 42, 30, 48, 38, 27, 44, 34, 54, 43,
			30, 50, 39, 29, 46, 35, 55, 43, 32, 51,
			41, 29, 48, 37, 27, 45, 34, 53, 43, 32,
			50, 39, 28, 46, 36, 55, 44, 32, 52, 40,
			30, 48, 37, 26, 44, 34, 53, 42, 30, 49,
			39, 28, 46, 35, 55, 45, 33, 51, 41, 30,
			49, 37, 26, 46, 35, 53, 42, 32, 49, 38,
			28, 48, 35, 54, 44, 34, 51, 40, 30, 50,
			38, 26, 46, 35, 52, 42, 31, 51, 39, 27,
			47, 37, 55, 43, 33, 51, 41, 29, 49, 39,
			28, 45, 35, 53, 42, 31, 51, 40, 28, 47,
			36, 54, 44, 32, 52, 40, 30, 48, 38, 26,
			45, 35, 52, 42, 31, 51, 40, 29, 47, 37,
			54, 43, 33, 53, 41, 29, 49, 38, 27, 45,
			34, 54, 43, 31, 50, 40, 29, 47, 36, 56,
			43, 32, 52, 42, 31, 48, 38, 27, 47, 34,
			54, 43, 33, 50, 39, 29, 47, 35, 55, 45,
			33, 51, 41, 31, 49, 37, 27, 47, 36, 53,
			43, 32, 50, 39, 28, 48, 36, 56, 44, 34,
			52, 41, 30, 48, 38, 27, 46, 34, 53, 43,
			32, 50, 39, 29, 48, 37, 55, 45, 33, 51,
			41, 30, 49, 37, 27, 46, 35, 53, 42, 32,
			51, 39, 28, 48, 38, 55, 44, 34, 52, 40,
			30, 50, 39, 26, 46, 35, 55, 42, 31, 51,
			41, 28, 47, 37, 55, 44, 33, 53, 43, 31,
			49, 39, 28, 45, 35, 55, 44, 32, 51, 40,
			30, 48, 36, 56, 44, 34, 52, 42, 30, 49,
			38, 28, 46, 35, 54, 44, 33, 51, 40, 29,
			47, 37, 56, 45, 33, 53, 41, 31, 49, 38,
			28, 45, 35, 54, 44, 31, 50, 40, 30, 47,
			36, 56, 46, 34, 52, 42, 31, 48, 38, 27,
			47, 34, 54, 43, 33, 50, 39, 29, 49, 36,
			55, 45, 35, 53, 41, 31, 51, 40, 27, 47,
			36, 54, 43, 32, 52, 40, 28, 48, 38, 56,
			44, 34, 52, 42, 30, 50, 40, 29, 46, 36,
			54, 43, 32, 52, 41, 29, 49, 37, 55, 45,
			34, 53, 41, 31, 50, 39, 27, 46, 36, 53,
			43, 32, 52, 41, 30, 48, 38, 55, 44, 34,
			54, 42, 30, 50, 39, 28, 46, 35, 55, 43,
			32, 51, 41, 29, 47, 37, 57, 45, 33, 53,
			43, 32, 49, 39, 28, 48, 35, 55, 44, 34,
			51, 40, 30, 48, 36, 56, 46, 34, 52, 42,
			32, 50, 39, 28, 48, 37, 55, 44, 33, 51,
			41, 29, 49, 37, 57, 45, 35, 53, 42, 31,
			49, 39, 28, 47, 35, 54, 44, 33, 51, 40,
			30, 49, 38, 56, 46, 35, 52, 42, 31, 51
		};
	}
}
