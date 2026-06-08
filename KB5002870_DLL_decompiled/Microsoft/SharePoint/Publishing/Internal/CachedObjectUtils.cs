using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedObjectUtils
{
	internal const int ListEmptySize = 40;

	internal const int ListEntrySize = 10;

	internal const int DictionaryEmptySize = 50;

	internal const int DictionaryEntrySize = 30;

	internal const int ThreadSafeCacheEmptySize = 250;

	internal const int ThreadSafeCacheEntrySize = 35;

	internal const int PortalSiteMapNodeSize = 750;

	internal static int NextPowerOfTwo(int x)
	{
		checked
		{
			if (x > 0)
			{
				x--;
				x |= x >> 1;
				x |= x >> 2;
				x |= x >> 4;
				x |= x >> 8;
				x |= x >> 16;
				return x + 1;
			}
			return x;
		}
	}

	internal static int EstimateSizeOfDictionaryOnly<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
	{
		if (dictionary == null)
		{
			return IntPtr.Size;
		}
		checked
		{
			int num = EstimateSize(default(TKey)) + EstimateSize(default(TValue));
			num += 4 * IntPtr.Size;
			int num2 = dictionary.Count * 2;
			return num * num2;
		}
	}

	internal static int PreviousPowerOfTwo(int x)
	{
		return NextPowerOfTwo(x) / 2;
	}

	internal static int EstimateSize(object value)
	{
		if (value != null)
		{
			int result = 0;
			if (value is ValueType)
			{
				result = ((value is DateTime) ? 8 : ((!(value is Enum)) ? Marshal.SizeOf(value) : Marshal.SizeOf(Enum.GetUnderlyingType(value.GetType()))));
			}
			else if (value is StringShrinker stringShrinker)
			{
				result = stringShrinker.GetEstimatedSize();
			}
			else
			{
				SPResourcePath val = (SPResourcePath)((value is SPResourcePath) ? value : null);
				string text = ((!(val != (SPResourcePath)null)) ? (value as string) : val.DecodedUrl);
				if (text != null)
				{
					result = checked(NextPowerOfTwo(text.Length * 2) + IntPtr.Size);
				}
			}
			return result;
		}
		return IntPtr.Size;
	}
}
