using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public static class AppearanceConverter
{
	public static string GetColorName(Color colorName)
	{
		string text = "";
		try
		{
			if (colorName.IsEmpty)
			{
				return "";
			}
			if (colorName.IsKnownColor || colorName.IsNamedColor || colorName.IsSystemColor)
			{
				return colorName.Name;
			}
			ColorConverter colorConverter = new ColorConverter();
			return colorConverter.ConvertToString(null, CultureInfo.InvariantCulture, colorName);
		}
		catch
		{
			return "";
		}
	}

	public static bool IsValidColor(string colorName, out Color color)
	{
		color = Color.Empty;
		bool result = false;
		try
		{
			if (!string.IsNullOrEmpty(colorName))
			{
				ColorConverter colorConverter = new ColorConverter();
				color = (Color)colorConverter.ConvertFromString(null, CultureInfo.InvariantCulture, colorName);
				result = true;
			}
			else
			{
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	public static void GetFillProperties(string[] arguments, int startIndex, out Color startColor, out Color endColor, out object gradientStyle, Type gradientStyleType, out object hatchingStyle, Type hatchingStyleType)
	{
		Verify.ArgumentNotNull(arguments, "arguments", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(gradientStyleType, "gradientStyleType", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(hatchingStyleType, "hatchingStyleType", 0u, ULSCat.msoulscat_mosschart);
		checked
		{
			if (arguments.Length < 4 + startIndex)
			{
				startColor = Color.Empty;
				endColor = Color.Empty;
				gradientStyle = null;
				hatchingStyle = null;
			}
			else
			{
				IsValidColor(arguments[startIndex], out startColor);
				IsValidColor(arguments[1 + startIndex], out endColor);
				gradientStyle = Enum.Parse(gradientStyleType, arguments[2 + startIndex]);
				hatchingStyle = Enum.Parse(hatchingStyleType, arguments[3 + startIndex]);
			}
		}
	}

	public static void GetBorderProperties(string[] arguments, int startIndex, out Color lineColor, out object lineStyle, Type lineStyleType, out float lineThickness)
	{
		Verify.ArgumentNotNull(arguments, "arguments", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(lineStyleType, "lineStyleType", 0u, ULSCat.msoulscat_mosschart);
		checked
		{
			if (arguments.Length < 3 + startIndex)
			{
				lineColor = Color.Empty;
				lineStyle = null;
				lineThickness = 0f;
			}
			else
			{
				IsValidColor(arguments[startIndex], out lineColor);
				lineStyle = Enum.Parse(lineStyleType, arguments[1 + startIndex]);
				lineThickness = float.Parse(arguments[2 + startIndex], CultureInfo.InvariantCulture);
			}
		}
	}

	public static void GetFontFromArgument(string[] arguments, int startIndex, out Font font, out Color color)
	{
		Verify.ArgumentNotNull(arguments, "arguments", 0u, ULSCat.msoulscat_mosschart);
		checked
		{
			if (arguments.Length < 7 + startIndex)
			{
				font = null;
				color = Color.Empty;
				return;
			}
			try
			{
				font = new Font(arguments[startIndex], float.Parse(arguments[startIndex + 1], CultureInfo.InvariantCulture), GetFontStyle(arguments[startIndex + 3], arguments[startIndex + 4], arguments[startIndex + 5], arguments[startIndex + 6]));
			}
			catch
			{
				font = null;
			}
			IsValidColor(arguments[startIndex + 2], out color);
		}
	}

	public static FontStyle GetFontStyle(string isBold, string isItalic, string isUnderline, string isStrikeout)
	{
		FontStyle fontStyle = FontStyle.Regular;
		if (isBold != null && string.Compare(isBold, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fontStyle |= FontStyle.Bold;
		}
		if (isItalic != null && string.Compare(isItalic, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fontStyle |= FontStyle.Italic;
		}
		if (isUnderline != null && string.Compare(isUnderline, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fontStyle |= FontStyle.Underline;
		}
		if (isStrikeout != null && string.Compare(isStrikeout, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fontStyle |= FontStyle.Strikeout;
		}
		return fontStyle;
	}

	public static Font FontFromStrings(string fontFamilyText, string fontSizeText, string fontStyleText)
	{
		try
		{
			FontStyle fontStyle = (FontStyle)Enum.Parse(typeof(FontStyle), fontStyleText);
			fontStyle = FontStyle.Regular;
			float emSize = float.Parse(fontSizeText, CultureInfo.InvariantCulture);
			return new Font(fontFamilyText, emSize, fontStyle);
		}
		catch
		{
			return null;
		}
	}
}
