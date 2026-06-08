using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities;

internal static class ThemingColors
{
	private const string _crunchablehexcolor = "^\\#(?<r>[0-9a-fA-F])\\k<r>(?<g>[0-9a-fA-F])\\k<g>(?<b>[0-9a-fA-F])\\k<b>$";

	private static readonly Regex CrunchableHexColor = new Regex("^\\#(?<r>[0-9a-fA-F])\\k<r>(?<g>[0-9a-fA-F])\\k<g>(?<b>[0-9a-fA-F])\\k<b>$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	public static string GetColorString(Color c, bool crunch)
	{
		string text2;
		if (c.A < byte.MaxValue)
		{
			string text = ((double)(int)c.A / 255.0).ToString("F", CultureInfo.InvariantCulture);
			text2 = "rgba(" + c.R.ToString("D", CultureInfo.InvariantCulture) + ", " + c.G.ToString("D", CultureInfo.InvariantCulture) + ", " + c.B.ToString("D", CultureInfo.InvariantCulture) + ", " + text + ")";
		}
		else
		{
			text2 = ColorTranslator.ToHtml(c);
			if (crunch)
			{
				text2 = CrunchHexColor(text2);
			}
		}
		return text2;
	}

	internal static string GetMsFilterGradientColorString(Color c)
	{
		string aRGBFromColor = GetARGBFromColor(c);
		return string.Format(CultureInfo.InvariantCulture, "startColorstr={0}, endColorstr={0}", new object[1] { aRGBFromColor });
	}

	internal static Color GetColorFromARGB(string argb)
	{
		if (string.IsNullOrEmpty(argb))
		{
			throw new ArgumentNullException("argb", SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException"));
		}
		if (argb[0] != '#')
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException"), "argb");
		}
		byte result = byte.MaxValue;
		byte result2 = 0;
		byte result3 = 0;
		byte result4 = 0;
		if (argb.Length == 9)
		{
			string[] array = new string[4]
			{
				argb.Substring(1, 2),
				argb.Substring(3, 2),
				argb.Substring(5, 2),
				argb.Substring(7, 2)
			};
			if (!byte.TryParse(array[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result) || !byte.TryParse(array[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2) || !byte.TryParse(array[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result3) || !byte.TryParse(array[3], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result4))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException"), "argb");
			}
		}
		else if (argb.Length == 7)
		{
			string[] array2 = new string[3]
			{
				argb.Substring(1, 2),
				argb.Substring(3, 2),
				argb.Substring(5, 2)
			};
			if (!byte.TryParse(array2[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2) || !byte.TryParse(array2[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result3) || !byte.TryParse(array2[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result4))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException"), "argb");
			}
		}
		else
		{
			if (argb.Length != 4)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException"), "argb");
			}
			string[] array3 = new string[3]
			{
				string.Empty + argb[1] + argb[1],
				string.Empty + argb[2] + argb[2],
				string.Empty + argb[3] + argb[3]
			};
			if (!byte.TryParse(array3[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2) || !byte.TryParse(array3[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result3) || !byte.TryParse(array3[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result4))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ThemingBadColorFormatException"), "argb");
			}
		}
		return Color.FromArgb(result, result2, result3, result4);
	}

	internal static string GetARGBFromColor(Color c)
	{
		return "#" + c.A.ToString("x2", CultureInfo.InvariantCulture) + c.R.ToString("x2", CultureInfo.InvariantCulture) + c.G.ToString("x2", CultureInfo.InvariantCulture) + c.B.ToString("x2", CultureInfo.InvariantCulture);
	}

	private static string CrunchHexColor(string color)
	{
		Match match;
		if (!(match = CrunchableHexColor.Match(color)).Success)
		{
			return color;
		}
		return string.Format(CultureInfo.InvariantCulture, "#{0}{1}{2}", new object[3]
		{
			match.Result("${r}"),
			match.Result("${g}"),
			match.Result("${b}")
		}).ToLowerInvariant();
	}

	internal static int GetShadeIndexFromShadeName(string name)
	{
		return name switch
		{
			"Lightest" => 1, 
			"Lighter" => 2, 
			"Medium" => 3, 
			"Darker" => 4, 
			"Darkest" => 5, 
			_ => 0, 
		};
	}
}
