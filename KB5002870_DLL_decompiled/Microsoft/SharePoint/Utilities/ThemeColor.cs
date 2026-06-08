using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class ThemeColor
{
	private const string SystemColorLocalName = "sysClr";

	private const string ArgbColorLocalName = "srgbClr";

	internal const double s_LuminanceLow = 0.2;

	internal const double s_LuminanceHigh = 0.8;

	private Color? defaultColor;

	private ReadOnlyCollection<Color> shades;

	private bool useXml;

	private XPathNavigator navigator;

	private XmlNamespaceManager namespaces;

	private static readonly int[] WhiteShadeTable = new int[5] { 95, 85, 75, 65, 50 };

	private static readonly int[] BlackTintTable = new int[5] { 50, 65, 75, 85, 95 };

	private static readonly int[] ColorTintTable = new int[3] { 20, 40, 60 };

	private static readonly int[] ColorShadeTable = new int[2] { 75, 50 };

	private static readonly int[] LumTintTable = new int[5] { 10, 25, 50, 75, 90 };

	private static readonly int[] LumShadeTable = new int[5] { 90, 75, 50, 25, 10 };

	private static readonly string[] COLOR_NAMES_LIGHT = new string[23]
	{
		"Coral", "Rose", "LightOrange", "Tan", "Tan", "LightYellow", "LightYellow", "Tan", "LightGreen", "Lime",
		"LightGreen", "LightGreen", "Aqua", "SkyBlue", "LightTurquoise", "PaleBlue", "LightBlue", "IceBlue", "Periwinkle", "Lavender",
		"Pink", "Tan", "Rose"
	};

	private static readonly string[] COLOR_NAMES_MID = new string[23]
	{
		"Coral", "Red", "Orange", "Brown", "Tan", "Gold", "Yellow", "OliveGreen", "OliveGreen", "Green",
		"Green", "BrightGreen", "Teal", "Aqua", "Turquoise", "PaleBlue", "Blue", "BlueGray", "Indigo", "Purple",
		"Pink", "Brown", "Red"
	};

	private static readonly string[] COLOR_NAMES_DARK = new string[23]
	{
		"Brown", "DarkRed", "Brown", "Brown", "Brown", "DarkYellow", "DarkYellow", "Brown", "DarkGreen", "DarkGreen",
		"DarkGreen", "DarkGreen", "DarkTeal", "DarkTeal", "DarkTeal", "DarkBlue", "DarkBlue", "BlueGray", "Indigo", "DarkPurple",
		"Plum", "Brown", "DarkRed"
	};

	private static readonly int[,] HUE_LIMITS_PER_SATURATION_LEVEL = new int[5, 23]
	{
		{
			8, 0, 0, 44, 0, 0, 0, 63, 0, 0,
			122, 0, 134, 0, 0, 0, 0, 166, 176, 241,
			0, 256, 0
		},
		{
			0, 10, 0, 32, 46, 0, 0, 0, 61, 0,
			106, 0, 136, 144, 0, 0, 0, 158, 166, 241,
			0, 0, 256
		},
		{
			0, 8, 0, 0, 39, 46, 0, 0, 0, 71,
			120, 0, 131, 144, 0, 0, 163, 0, 177, 211,
			249, 0, 256
		},
		{
			0, 11, 26, 0, 0, 38, 45, 0, 0, 56,
			100, 121, 129, 0, 140, 0, 180, 0, 0, 224,
			241, 0, 256
		},
		{
			0, 13, 27, 0, 0, 36, 45, 0, 0, 59,
			118, 0, 127, 136, 142, 0, 185, 0, 0, 216,
			239, 0, 256
		}
	};

	private static readonly int[] SATURATION_RANGES = new int[4] { 75, 115, 150, 240 };

	private static readonly int[,] LUM_LIMITS_FOR_HUE_INDEX = new int[2, 23]
	{
		{
			130, 100, 115, 100, 100, 100, 110, 75, 100, 90,
			100, 100, 100, 100, 80, 100, 100, 100, 100, 100,
			100, 100, 100
		},
		{
			170, 170, 170, 155, 170, 170, 170, 170, 170, 115,
			170, 170, 170, 170, 170, 170, 170, 170, 150, 150,
			170, 140, 165
		}
	};

	public Color DefaultColor
	{
		get
		{
			if (!defaultColor.HasValue)
			{
				if (!useXml)
				{
					throw new SPException(SPResource.GetString("ThemeColorFormatExceptionMessage"));
				}
				string value = navigator.SelectSingleNode("./@val").Value;
				switch (navigator.LocalName)
				{
				case "srgbClr":
					defaultColor = ThemingColors.GetColorFromARGB("#" + value);
					break;
				case "sysClr":
				{
					Color color = Color.FromName(value);
					defaultColor = Color.FromArgb(color.A, color.R, color.G, color.B);
					break;
				}
				default:
					throw new SPException(SPResource.GetString("ThemeColorFormatExceptionMessage"));
				}
			}
			return defaultColor.Value;
		}
		set
		{
			if (!useXml)
			{
				throw new InvalidOperationException();
			}
			navigator.DeleteSelf();
			if (value.IsSystemColor)
			{
				navigator.AppendChildElement("a", "sysClr", "http://schemas.openxmlformats.org/drawingml/2006/main", null);
				navigator.MoveToFirstChild();
				navigator.CreateAttribute(null, "val", null, value.Name);
			}
			else
			{
				navigator.AppendChildElement("a", "srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main", null);
				navigator.MoveToFirstChild();
				value = Color.FromArgb(value.A, value.R, value.G, value.B);
				string aRGBFromColor = ThemingColors.GetARGBFromColor(value);
				navigator.CreateAttribute(null, "val", null, aRGBFromColor.Remove(0, 1));
			}
			defaultColor = value;
			shades = null;
		}
	}

	public ReadOnlyCollection<Color> Shades
	{
		get
		{
			if (shades == null)
			{
				shades = GetShadesForColor(DefaultColor);
			}
			return shades;
		}
	}

	internal ThemeColor(XPathNavigator navigator, XmlNamespaceManager namespaces)
	{
		useXml = true;
		this.navigator = navigator;
		if (!this.navigator.MoveToFirstChild())
		{
			throw new SPException(SPResource.GetString("ThemeColorFormatExceptionMessage"));
		}
		this.namespaces = namespaces;
	}

	internal ThemeColor(string value)
	{
		useXml = false;
		defaultColor = ThemingColors.GetColorFromARGB("#" + value);
	}

	internal ThemeColor(Color value)
	{
		useXml = false;
		defaultColor = value;
	}

	public static ReadOnlyCollection<Color> GetShadesForColor(Color color)
	{
		HslColor hslColor = HslColor.FromRgbColor(color);
		List<Color> list = new List<Color>(6);
		list.Add(color);
		if (color.ToArgb() == Color.White.ToArgb())
		{
			for (int i = 0; i < WhiteShadeTable.Length; i++)
			{
				HslColor hslColor2 = hslColor;
				hslColor2.Darken((float)WhiteShadeTable[i] / 100f);
				list.Add(hslColor2.ToRgbColor());
			}
		}
		else if (color.ToArgb() == Color.Black.ToArgb())
		{
			for (int j = 0; j < BlackTintTable.Length; j++)
			{
				HslColor hslColor2 = hslColor;
				hslColor2.Lighten((float)BlackTintTable[j] / 100f);
				list.Add(hslColor2.ToRgbColor());
			}
		}
		else if ((double)hslColor.Luminance < 0.2)
		{
			for (int k = 0; k < LumTintTable.Length; k++)
			{
				HslColor hslColor2 = hslColor;
				hslColor2.Lighten((float)LumTintTable[k] / 100f);
				list.Add(hslColor2.ToRgbColor());
			}
		}
		else if ((double)hslColor.Luminance > 0.8)
		{
			for (int l = 0; l < LumShadeTable.Length; l++)
			{
				HslColor hslColor2 = hslColor;
				hslColor2.Darken((float)LumShadeTable[l] / 100f);
				list.Add(hslColor2.ToRgbColor());
			}
		}
		else
		{
			for (int m = 0; m < ColorTintTable.Length + ColorShadeTable.Length; m++)
			{
				HslColor hslColor2 = hslColor;
				if (m < ColorTintTable.Length)
				{
					hslColor2.Lighten((float)ColorTintTable[m] / 100f);
				}
				else
				{
					hslColor2.Darken((float)ColorShadeTable[m - ColorTintTable.Length] / 100f);
				}
				list.Add(hslColor2.ToRgbColor());
			}
		}
		return list.AsReadOnly();
	}

	internal static string GetLocalizedColorName(string color, CultureInfo ci)
	{
		string text = null;
		if (ci == null)
		{
			return SPResource.GetString("Color" + color);
		}
		return SPResource.GetString(ci, "Color" + color);
	}

	public static string GetScreenNameForColor(Color color)
	{
		return GetScreenNameForColor(color, null);
	}

	internal static string GetScreenNameForColor(Color color, CultureInfo culture)
	{
		HslColor hslColor = HslColor.FromRgbColor(color);
		byte b = (byte)(hslColor.Luminance * 255f);
		byte b2 = (byte)(hslColor.Saturation * 255f);
		byte b3 = (byte)(hslColor.Hue * 255f);
		if (b > 240)
		{
			return GetLocalizedColorName("White", culture);
		}
		if (b < 20)
		{
			return GetLocalizedColorName("Black", culture);
		}
		if (b2 <= 20)
		{
			if (b > 170)
			{
				return GetLocalizedColorName("Gray25", culture);
			}
			if (b > 100)
			{
				return GetLocalizedColorName("Gray50", culture);
			}
			return GetLocalizedColorName("Gray80", culture);
		}
		int i;
		for (i = 0; i < SATURATION_RANGES.Length && b2 >= SATURATION_RANGES[i]; i++)
		{
		}
		int j;
		for (j = 0; j < COLOR_NAMES_MID.Length && b3 >= HUE_LIMITS_PER_SATURATION_LEVEL[i, j]; j++)
		{
		}
		if (b > LUM_LIMITS_FOR_HUE_INDEX[1, j])
		{
			return GetLocalizedColorName(COLOR_NAMES_LIGHT[j], culture);
		}
		if (b < LUM_LIMITS_FOR_HUE_INDEX[0, j])
		{
			return GetLocalizedColorName(COLOR_NAMES_DARK[j], culture);
		}
		return GetLocalizedColorName(COLOR_NAMES_MID[j], culture);
	}

	internal bool IsDarkerThan(ThemeColor c)
	{
		if (HslColor.GetLuminance(DefaultColor) < HslColor.GetLuminance(c.DefaultColor))
		{
			return true;
		}
		return false;
	}
}
