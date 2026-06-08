using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021DB RID: 8667
	internal static class ThemingColors
	{
		// Token: 0x06015463 RID: 87139 RVA: 0x0083167C File Offset: 0x0082F87C
		public static string GetColorString(Color c, bool crunch)
		{
			string text2;
			if (c.A < 255)
			{
				string text = ((double)c.A / 255.0).ToString("F", CultureInfo.InvariantCulture);
				text2 = string.Concat(new string[]
				{
					"rgba(",
					c.R.ToString("D", CultureInfo.InvariantCulture),
					", ",
					c.G.ToString("D", CultureInfo.InvariantCulture),
					", ",
					c.B.ToString("D", CultureInfo.InvariantCulture),
					", ",
					text,
					")"
				});
			}
			else
			{
				text2 = ColorTranslator.ToHtml(c);
				if (crunch)
				{
					text2 = ThemingColors.CrunchHexColor(text2);
				}
			}
			return text2;
		}

		// Token: 0x06015464 RID: 87140 RVA: 0x00831768 File Offset: 0x0082F968
		internal static string GetMsFilterGradientColorString(Color c)
		{
			string argbfromColor = ThemingColors.GetARGBFromColor(c);
			return string.Format(CultureInfo.InvariantCulture, "startColorstr={0}, endColorstr={0}", new object[] { argbfromColor });
		}

		// Token: 0x06015465 RID: 87141 RVA: 0x00831798 File Offset: 0x0082F998
		internal static Color GetColorFromARGB(string argb)
		{
			if (string.IsNullOrEmpty(argb))
			{
				throw new ArgumentNullException("argb", SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException", new object[0]));
			}
			if (argb[0] != '#')
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException", new object[0]), "argb");
			}
			byte maxValue = byte.MaxValue;
			byte b = 0;
			byte b2 = 0;
			byte b3 = 0;
			if (argb.Length == 9)
			{
				string[] array = new string[]
				{
					argb.Substring(1, 2),
					argb.Substring(3, 2),
					argb.Substring(5, 2),
					argb.Substring(7, 2)
				};
				if (!byte.TryParse(array[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out maxValue) || !byte.TryParse(array[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b) || !byte.TryParse(array[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b2) || !byte.TryParse(array[3], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b3))
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException", new object[0]), "argb");
				}
			}
			else if (argb.Length == 7)
			{
				string[] array2 = new string[]
				{
					argb.Substring(1, 2),
					argb.Substring(3, 2),
					argb.Substring(5, 2)
				};
				if (!byte.TryParse(array2[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b) || !byte.TryParse(array2[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b2) || !byte.TryParse(array2[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b3))
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException", new object[0]), "argb");
				}
			}
			else
			{
				if (argb.Length != 4)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException", new object[0]), "argb");
				}
				string[] array3 = new string[]
				{
					string.Empty + argb[1] + argb[1],
					string.Empty + argb[2] + argb[2],
					string.Empty + argb[3] + argb[3]
				};
				if (!byte.TryParse(array3[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b) || !byte.TryParse(array3[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b2) || !byte.TryParse(array3[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b3))
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException", new object[0]), "argb");
				}
			}
			return Color.FromArgb((int)maxValue, (int)b, (int)b2, (int)b3);
		}

		// Token: 0x06015466 RID: 87142 RVA: 0x00831A7C File Offset: 0x0082FC7C
		internal static string GetARGBFromColor(Color c)
		{
			return string.Concat(new string[]
			{
				"#",
				c.A.ToString("x2", CultureInfo.InvariantCulture),
				c.R.ToString("x2", CultureInfo.InvariantCulture),
				c.G.ToString("x2", CultureInfo.InvariantCulture),
				c.B.ToString("x2", CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x06015467 RID: 87143 RVA: 0x00831B10 File Offset: 0x0082FD10
		private static string CrunchHexColor(string color)
		{
			Match match;
			if (!(match = ThemingColors.CrunchableHexColor.Match(color)).Success)
			{
				return color;
			}
			return string.Format(CultureInfo.InvariantCulture, "#{0}{1}{2}", new object[]
			{
				match.Result("${r}"),
				match.Result("${g}"),
				match.Result("${b}")
			}).ToLowerInvariant();
		}

		// Token: 0x06015468 RID: 87144 RVA: 0x00831B7C File Offset: 0x0082FD7C
		internal static int GetShadeIndexFromShadeName(string name)
		{
			if (name != null)
			{
				if (name == "Lightest")
				{
					return 1;
				}
				if (name == "Lighter")
				{
					return 2;
				}
				if (name == "Medium")
				{
					return 3;
				}
				if (name == "Darker")
				{
					return 4;
				}
				if (name == "Darkest")
				{
					return 5;
				}
			}
			return 0;
		}

		// Token: 0x0400DCFA RID: 56570
		private const string _crunchablehexcolor = "^\\#(?<r>[0-9a-fA-F])\\k<r>(?<g>[0-9a-fA-F])\\k<g>(?<b>[0-9a-fA-F])\\k<b>$";

		// Token: 0x0400DCFB RID: 56571
		private static readonly Regex CrunchableHexColor = new Regex("^\\#(?<r>[0-9a-fA-F])\\k<r>(?<g>[0-9a-fA-F])\\k<g>(?<b>[0-9a-fA-F])\\k<b>$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}
}
