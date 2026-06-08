using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities;

public static class UnicodeCategoryLookup
{
	private class CategoryRange : IComparable<CategoryRange>
	{
		public int StartingCodePoint;

		public int EndingCodePoint;

		public UnicodeCategory RangeCategory;

		public int CompareTo(CategoryRange other)
		{
			if (other == null)
			{
				return 1;
			}
			return StartingCodePoint.CompareTo(other.StartingCodePoint);
		}

		public bool Contains(int codePoint)
		{
			if (codePoint >= StartingCodePoint)
			{
				return codePoint <= EndingCodePoint;
			}
			return false;
		}
	}

	private static readonly CategoryRange[] CategoryRanges = GetCategoryRange();

	private static CategoryRange[] GetCategoryRange()
	{
		CategoryRange[] array = new CategoryRange[25]
		{
			new CategoryRange
			{
				StartingCodePoint = 1376,
				EndingCodePoint = 1376,
				RangeCategory = UnicodeCategory.LowercaseLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 1416,
				EndingCodePoint = 1416,
				RangeCategory = UnicodeCategory.LowercaseLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 1519,
				EndingCodePoint = 1519,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 1565,
				EndingCodePoint = 1565,
				RangeCategory = UnicodeCategory.OtherPunctuation
			},
			new CategoryRange
			{
				StartingCodePoint = 2045,
				EndingCodePoint = 2045,
				RangeCategory = UnicodeCategory.NonSpacingMark
			},
			new CategoryRange
			{
				StartingCodePoint = 2046,
				EndingCodePoint = 2047,
				RangeCategory = UnicodeCategory.CurrencySymbol
			},
			new CategoryRange
			{
				StartingCodePoint = 2144,
				EndingCodePoint = 2154,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 2160,
				EndingCodePoint = 2183,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 2229,
				EndingCodePoint = 2248,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 2249,
				EndingCodePoint = 2249,
				RangeCategory = UnicodeCategory.ModifierLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 2250,
				EndingCodePoint = 2273,
				RangeCategory = UnicodeCategory.NonSpacingMark
			},
			new CategoryRange
			{
				StartingCodePoint = 11218,
				EndingCodePoint = 11243,
				RangeCategory = UnicodeCategory.OtherSymbol
			},
			new CategoryRange
			{
				StartingCodePoint = 11248,
				EndingCodePoint = 11263,
				RangeCategory = UnicodeCategory.OtherSymbol
			},
			new CategoryRange
			{
				StartingCodePoint = 11843,
				EndingCodePoint = 11855,
				RangeCategory = UnicodeCategory.OtherPunctuation
			},
			new CategoryRange
			{
				StartingCodePoint = 12032,
				EndingCodePoint = 12245,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 13312,
				EndingCodePoint = 19903,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 131072,
				EndingCodePoint = 173791,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 173824,
				EndingCodePoint = 177977,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 177984,
				EndingCodePoint = 178205,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 178208,
				EndingCodePoint = 183969,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 183984,
				EndingCodePoint = 191456,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 191472,
				EndingCodePoint = 192093,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 194560,
				EndingCodePoint = 195103,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 196608,
				EndingCodePoint = 201546,
				RangeCategory = UnicodeCategory.OtherLetter
			},
			new CategoryRange
			{
				StartingCodePoint = 201552,
				EndingCodePoint = 205743,
				RangeCategory = UnicodeCategory.OtherLetter
			}
		};
		CategoryRange[] array2 = array;
		foreach (CategoryRange categoryRange in array2)
		{
			if (categoryRange.StartingCodePoint > categoryRange.EndingCodePoint)
			{
				throw new InvalidOperationException($"Invalid range: StartingCodePoint {categoryRange.StartingCodePoint} is greater than EndingCodePoint {categoryRange.EndingCodePoint}.");
			}
		}
		Array.Sort(array);
		return array;
	}

	public static UnicodeCategory GetUnicodeCategory(int codePoint)
	{
		if (codePoint < 0 || codePoint > 1114111)
		{
			return UnicodeCategory.OtherNotAssigned;
		}
		UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(char.ConvertFromUtf32(codePoint), 0);
		if (unicodeCategory == UnicodeCategory.OtherNotAssigned)
		{
			CategoryRange categoryRange = new CategoryRange();
			categoryRange.StartingCodePoint = codePoint;
			categoryRange.EndingCodePoint = codePoint;
			CategoryRange value = categoryRange;
			int num = Array.BinarySearch(CategoryRanges, value);
			if (num >= 0)
			{
				unicodeCategory = CategoryRanges[num].RangeCategory;
			}
			else
			{
				int num2 = ~num;
				if (num2 > 0)
				{
					CategoryRange categoryRange2 = CategoryRanges[num2 - 1];
					if (categoryRange2.Contains(codePoint))
					{
						unicodeCategory = categoryRange2.RangeCategory;
					}
				}
			}
		}
		return unicodeCategory;
	}

	public static bool IsAllowedCategory(UnicodeCategory category)
	{
		switch (category)
		{
		case UnicodeCategory.Control:
		case UnicodeCategory.Surrogate:
		case UnicodeCategory.PrivateUse:
		case UnicodeCategory.OtherNotAssigned:
			return false;
		default:
			return true;
		}
	}
}
