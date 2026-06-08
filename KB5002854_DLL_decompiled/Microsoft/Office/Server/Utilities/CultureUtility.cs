using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal static class CultureUtility
{
	private struct Tag2Lcid : IComparable<Tag2Lcid>
	{
		public string Tag;

		public int Lcid;

		public Tag2Lcid(string tag, int lcid)
		{
			Tag = tag;
			Lcid = lcid;
		}

		public int CompareTo(Tag2Lcid other)
		{
			return string.Compare(Tag, other.Tag, StringComparison.OrdinalIgnoreCase);
		}
	}

	public delegate void CodeToRunWithCultureScope();

	private static Tag2Lcid[] s_map;

	private static object s_initMapLock = new object();

	private static Tag2Lcid[] GetTag2LcidMap()
	{
		Tag2Lcid[] array = new Tag2Lcid[26]
		{
			new Tag2Lcid("az-AZ-Cyrl", 2092),
			new Tag2Lcid("az-AZ-Latn", 1068),
			new Tag2Lcid("div", 101),
			new Tag2Lcid("div-MV", 1125),
			new Tag2Lcid("en-CB", 9225),
			new Tag2Lcid("es-ES-Ts", 1034),
			new Tag2Lcid("sr-SP-Cyrl", 3098),
			new Tag2Lcid("sr-SP-Latn", 2074),
			new Tag2Lcid("uz-UZ-Cyrl", 2115),
			new Tag2Lcid("uz-UZ-Latn", 1091),
			new Tag2Lcid("zh-CHS", 4),
			new Tag2Lcid("zh-CHT", 31748),
			new Tag2Lcid("az-Cyrl-AZ", 2092),
			new Tag2Lcid("az-Latn-AZ", 1068),
			new Tag2Lcid("dv", 101),
			new Tag2Lcid("dv-MV", 1125),
			new Tag2Lcid("en-029", 9225),
			new Tag2Lcid("es-ES_tradnl", 1034),
			new Tag2Lcid("sr-Cyrl-CS", 3098),
			new Tag2Lcid("sr-Latn-CS", 2074),
			new Tag2Lcid("sr-Cyrl-SP", 3098),
			new Tag2Lcid("sr-Latn-SP", 2074),
			new Tag2Lcid("uz-Cyrl-UZ", 2115),
			new Tag2Lcid("uz-Latn-UZ", 1091),
			new Tag2Lcid("zh-Hans", 4),
			new Tag2Lcid("zh-Hant", 31748)
		};
		Array.Sort(array);
		return array;
	}

	public static CultureInfo GetCultureInfo(string cultureName)
	{
		try
		{
			return new CultureInfo(cultureName);
		}
		catch (ArgumentException)
		{
			if (s_map == null)
			{
				lock (s_initMapLock)
				{
					if (s_map == null)
					{
						s_map = GetTag2LcidMap();
					}
				}
			}
			int num = Array.BinarySearch(value: new Tag2Lcid(cultureName, 0), array: s_map);
			if (num > 0)
			{
				return new CultureInfo(s_map[num].Lcid);
			}
			return CultureInfo.InvariantCulture;
		}
	}

	public static void RunWithCultureScope(CodeToRunWithCultureScope code)
	{
		if (code == null)
		{
			throw new ArgumentNullException("code");
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		try
		{
			code();
		}
		catch
		{
			throw;
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
		}
	}

	public static void RunWithWebCulture(SPWeb web, CodeToRunWithCultureScope code)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (code == null)
		{
			throw new ArgumentNullException("code");
		}
		RunWithCultureScope(delegate
		{
			Thread.CurrentThread.CurrentCulture = web.Locale;
			Thread.CurrentThread.CurrentUICulture = web.UICulture;
			code();
		});
	}
}
