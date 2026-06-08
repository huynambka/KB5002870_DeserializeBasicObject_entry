using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002042 RID: 8258
	public static class UnicodeCategoryLookup
	{
		// Token: 0x06014541 RID: 83265 RVA: 0x007DDAF4 File Offset: 0x007DBCF4
		private static UnicodeCategoryLookup.CategoryRange[] GetCategoryRange()
		{
			UnicodeCategoryLookup.CategoryRange[] array = new UnicodeCategoryLookup.CategoryRange[]
			{
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 1376,
					EndingCodePoint = 1376,
					RangeCategory = UnicodeCategory.LowercaseLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 1416,
					EndingCodePoint = 1416,
					RangeCategory = UnicodeCategory.LowercaseLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 1519,
					EndingCodePoint = 1519,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 1565,
					EndingCodePoint = 1565,
					RangeCategory = UnicodeCategory.OtherPunctuation
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 2045,
					EndingCodePoint = 2045,
					RangeCategory = UnicodeCategory.NonSpacingMark
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 2046,
					EndingCodePoint = 2047,
					RangeCategory = UnicodeCategory.CurrencySymbol
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 2144,
					EndingCodePoint = 2154,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 2160,
					EndingCodePoint = 2183,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 2229,
					EndingCodePoint = 2248,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 2249,
					EndingCodePoint = 2249,
					RangeCategory = UnicodeCategory.ModifierLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 2250,
					EndingCodePoint = 2273,
					RangeCategory = UnicodeCategory.NonSpacingMark
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 11218,
					EndingCodePoint = 11243,
					RangeCategory = UnicodeCategory.OtherSymbol
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 11248,
					EndingCodePoint = 11263,
					RangeCategory = UnicodeCategory.OtherSymbol
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 11843,
					EndingCodePoint = 11855,
					RangeCategory = UnicodeCategory.OtherPunctuation
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 12032,
					EndingCodePoint = 12245,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 13312,
					EndingCodePoint = 19903,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 131072,
					EndingCodePoint = 173791,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 173824,
					EndingCodePoint = 177977,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 177984,
					EndingCodePoint = 178205,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 178208,
					EndingCodePoint = 183969,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 183984,
					EndingCodePoint = 191456,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 191472,
					EndingCodePoint = 192093,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 194560,
					EndingCodePoint = 195103,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 196608,
					EndingCodePoint = 201546,
					RangeCategory = UnicodeCategory.OtherLetter
				},
				new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = 201552,
					EndingCodePoint = 205743,
					RangeCategory = UnicodeCategory.OtherLetter
				}
			};
			foreach (UnicodeCategoryLookup.CategoryRange categoryRange in array)
			{
				if (categoryRange.StartingCodePoint > categoryRange.EndingCodePoint)
				{
					throw new InvalidOperationException(string.Format("Invalid range: StartingCodePoint {0} is greater than EndingCodePoint {1}.", categoryRange.StartingCodePoint, categoryRange.EndingCodePoint));
				}
			}
			Array.Sort<UnicodeCategoryLookup.CategoryRange>(array);
			return array;
		}

		// Token: 0x06014542 RID: 83266 RVA: 0x007DDFD4 File Offset: 0x007DC1D4
		public static UnicodeCategory GetUnicodeCategory(int codePoint)
		{
			if (codePoint < 0 || codePoint > 1114111)
			{
				return UnicodeCategory.OtherNotAssigned;
			}
			UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(char.ConvertFromUtf32(codePoint), 0);
			if (unicodeCategory == UnicodeCategory.OtherNotAssigned)
			{
				UnicodeCategoryLookup.CategoryRange categoryRange = new UnicodeCategoryLookup.CategoryRange
				{
					StartingCodePoint = codePoint,
					EndingCodePoint = codePoint
				};
				int num = Array.BinarySearch<UnicodeCategoryLookup.CategoryRange>(UnicodeCategoryLookup.CategoryRanges, categoryRange);
				if (num >= 0)
				{
					unicodeCategory = UnicodeCategoryLookup.CategoryRanges[num].RangeCategory;
				}
				else
				{
					int num2 = ~num;
					if (num2 > 0)
					{
						UnicodeCategoryLookup.CategoryRange categoryRange2 = UnicodeCategoryLookup.CategoryRanges[num2 - 1];
						if (categoryRange2.Contains(codePoint))
						{
							unicodeCategory = categoryRange2.RangeCategory;
						}
					}
				}
			}
			return unicodeCategory;
		}

		// Token: 0x06014543 RID: 83267 RVA: 0x007DE060 File Offset: 0x007DC260
		public static bool IsAllowedCategory(UnicodeCategory category)
		{
			switch (category)
			{
			case UnicodeCategory.Control:
			case UnicodeCategory.Surrogate:
			case UnicodeCategory.PrivateUse:
				break;
			case UnicodeCategory.Format:
				return true;
			default:
				if (category != UnicodeCategory.OtherNotAssigned)
				{
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x0400D4E3 RID: 54499
		private static readonly UnicodeCategoryLookup.CategoryRange[] CategoryRanges = UnicodeCategoryLookup.GetCategoryRange();

		// Token: 0x02002043 RID: 8259
		private class CategoryRange : IComparable<UnicodeCategoryLookup.CategoryRange>
		{
			// Token: 0x06014545 RID: 83269 RVA: 0x007DE09C File Offset: 0x007DC29C
			public int CompareTo(UnicodeCategoryLookup.CategoryRange other)
			{
				if (other == null)
				{
					return 1;
				}
				return this.StartingCodePoint.CompareTo(other.StartingCodePoint);
			}

			// Token: 0x06014546 RID: 83270 RVA: 0x007DE0B4 File Offset: 0x007DC2B4
			public bool Contains(int codePoint)
			{
				return codePoint >= this.StartingCodePoint && codePoint <= this.EndingCodePoint;
			}

			// Token: 0x0400D4E4 RID: 54500
			public int StartingCodePoint;

			// Token: 0x0400D4E5 RID: 54501
			public int EndingCodePoint;

			// Token: 0x0400D4E6 RID: 54502
			public UnicodeCategory RangeCategory;
		}
	}
}
