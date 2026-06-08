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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021DC RID: 8668
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class ThemeColor
	{
		// Token: 0x0601546A RID: 87146 RVA: 0x00831BF2 File Offset: 0x0082FDF2
		internal ThemeColor(XPathNavigator navigator, XmlNamespaceManager namespaces)
		{
			this.useXml = true;
			this.navigator = navigator;
			if (!this.navigator.MoveToFirstChild())
			{
				throw new SPException(SPResource.GetString("ThemeColorFormatExceptionMessage", new object[0]));
			}
			this.namespaces = namespaces;
		}

		// Token: 0x0601546B RID: 87147 RVA: 0x00831C32 File Offset: 0x0082FE32
		internal ThemeColor(string value)
		{
			this.useXml = false;
			this.defaultColor = new Color?(ThemingColors.GetColorFromARGB("#" + value));
		}

		// Token: 0x0601546C RID: 87148 RVA: 0x00831C5C File Offset: 0x0082FE5C
		internal ThemeColor(Color value)
		{
			this.useXml = false;
			this.defaultColor = new Color?(value);
		}

		// Token: 0x17006522 RID: 25890
		// (get) Token: 0x0601546D RID: 87149 RVA: 0x00831C78 File Offset: 0x0082FE78
		// (set) Token: 0x0601546E RID: 87150 RVA: 0x00831D68 File Offset: 0x0082FF68
		public Color DefaultColor
		{
			get
			{
				if (this.defaultColor == null)
				{
					if (!this.useXml)
					{
						throw new SPException(SPResource.GetString("ThemeColorFormatExceptionMessage", new object[0]));
					}
					string value = this.navigator.SelectSingleNode("./@val").Value;
					string localName;
					if ((localName = this.navigator.LocalName) != null)
					{
						if (localName == "srgbClr")
						{
							this.defaultColor = new Color?(ThemingColors.GetColorFromARGB("#" + value));
							goto IL_00D7;
						}
						if (localName == "sysClr")
						{
							Color color = Color.FromName(value);
							this.defaultColor = new Color?(Color.FromArgb((int)color.A, (int)color.R, (int)color.G, (int)color.B));
							goto IL_00D7;
						}
					}
					throw new SPException(SPResource.GetString("ThemeColorFormatExceptionMessage", new object[0]));
				}
				IL_00D7:
				return this.defaultColor.Value;
			}
			set
			{
				if (!this.useXml)
				{
					throw new InvalidOperationException();
				}
				this.navigator.DeleteSelf();
				if (value.IsSystemColor)
				{
					this.navigator.AppendChildElement("a", "sysClr", "http://schemas.openxmlformats.org/drawingml/2006/main", null);
					this.navigator.MoveToFirstChild();
					this.navigator.CreateAttribute(null, "val", null, value.Name);
				}
				else
				{
					this.navigator.AppendChildElement("a", "srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main", null);
					this.navigator.MoveToFirstChild();
					value = Color.FromArgb((int)value.A, (int)value.R, (int)value.G, (int)value.B);
					string argbfromColor = ThemingColors.GetARGBFromColor(value);
					this.navigator.CreateAttribute(null, "val", null, argbfromColor.Remove(0, 1));
				}
				this.defaultColor = new Color?(value);
				this.shades = null;
			}
		}

		// Token: 0x17006523 RID: 25891
		// (get) Token: 0x0601546F RID: 87151 RVA: 0x00831E57 File Offset: 0x00830057
		public ReadOnlyCollection<Color> Shades
		{
			get
			{
				if (this.shades == null)
				{
					this.shades = ThemeColor.GetShadesForColor(this.DefaultColor);
				}
				return this.shades;
			}
		}

		// Token: 0x06015470 RID: 87152 RVA: 0x00831E78 File Offset: 0x00830078
		public static ReadOnlyCollection<Color> GetShadesForColor(Color color)
		{
			HslColor hslColor = HslColor.FromRgbColor(color);
			List<Color> list = new List<Color>(6);
			list.Add(color);
			if (color.ToArgb() == Color.White.ToArgb())
			{
				for (int i = 0; i < ThemeColor.WhiteShadeTable.Length; i++)
				{
					HslColor hslColor2 = hslColor;
					hslColor2.Darken((float)ThemeColor.WhiteShadeTable[i] / 100f);
					list.Add(hslColor2.ToRgbColor());
				}
			}
			else if (color.ToArgb() == Color.Black.ToArgb())
			{
				for (int j = 0; j < ThemeColor.BlackTintTable.Length; j++)
				{
					HslColor hslColor2 = hslColor;
					hslColor2.Lighten((float)ThemeColor.BlackTintTable[j] / 100f);
					list.Add(hslColor2.ToRgbColor());
				}
			}
			else if ((double)hslColor.Luminance < 0.2)
			{
				for (int k = 0; k < ThemeColor.LumTintTable.Length; k++)
				{
					HslColor hslColor2 = hslColor;
					hslColor2.Lighten((float)ThemeColor.LumTintTable[k] / 100f);
					list.Add(hslColor2.ToRgbColor());
				}
			}
			else if ((double)hslColor.Luminance > 0.8)
			{
				for (int l = 0; l < ThemeColor.LumShadeTable.Length; l++)
				{
					HslColor hslColor2 = hslColor;
					hslColor2.Darken((float)ThemeColor.LumShadeTable[l] / 100f);
					list.Add(hslColor2.ToRgbColor());
				}
			}
			else
			{
				for (int m = 0; m < ThemeColor.ColorTintTable.Length + ThemeColor.ColorShadeTable.Length; m++)
				{
					HslColor hslColor2 = hslColor;
					if (m < ThemeColor.ColorTintTable.Length)
					{
						hslColor2.Lighten((float)ThemeColor.ColorTintTable[m] / 100f);
					}
					else
					{
						hslColor2.Darken((float)ThemeColor.ColorShadeTable[m - ThemeColor.ColorTintTable.Length] / 100f);
					}
					list.Add(hslColor2.ToRgbColor());
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x06015471 RID: 87153 RVA: 0x0083205C File Offset: 0x0083025C
		internal static string GetLocalizedColorName(string color, CultureInfo ci)
		{
			string text;
			if (ci == null)
			{
				text = SPResource.GetString("Color" + color, new object[0]);
			}
			else
			{
				text = SPResource.GetString(ci, "Color" + color, new object[0]);
			}
			return text;
		}

		// Token: 0x06015472 RID: 87154 RVA: 0x008320A0 File Offset: 0x008302A0
		public static string GetScreenNameForColor(Color color)
		{
			return ThemeColor.GetScreenNameForColor(color, null);
		}

		// Token: 0x06015473 RID: 87155 RVA: 0x008320AC File Offset: 0x008302AC
		internal static string GetScreenNameForColor(Color color, CultureInfo culture)
		{
			HslColor hslColor = HslColor.FromRgbColor(color);
			byte b = (byte)(hslColor.Luminance * 255f);
			byte b2 = (byte)(hslColor.Saturation * 255f);
			byte b3 = (byte)(hslColor.Hue * 255f);
			if (b > 240)
			{
				return ThemeColor.GetLocalizedColorName("White", culture);
			}
			if (b < 20)
			{
				return ThemeColor.GetLocalizedColorName("Black", culture);
			}
			if (b2 <= 20)
			{
				if (b > 170)
				{
					return ThemeColor.GetLocalizedColorName("Gray25", culture);
				}
				if (b > 100)
				{
					return ThemeColor.GetLocalizedColorName("Gray50", culture);
				}
				return ThemeColor.GetLocalizedColorName("Gray80", culture);
			}
			else
			{
				int num = 0;
				while (num < ThemeColor.SATURATION_RANGES.Length && (int)b2 >= ThemeColor.SATURATION_RANGES[num])
				{
					num++;
				}
				int num2 = 0;
				while (num2 < ThemeColor.COLOR_NAMES_MID.Length && (int)b3 >= ThemeColor.HUE_LIMITS_PER_SATURATION_LEVEL[num, num2])
				{
					num2++;
				}
				if ((int)b > ThemeColor.LUM_LIMITS_FOR_HUE_INDEX[1, num2])
				{
					return ThemeColor.GetLocalizedColorName(ThemeColor.COLOR_NAMES_LIGHT[num2], culture);
				}
				if ((int)b < ThemeColor.LUM_LIMITS_FOR_HUE_INDEX[0, num2])
				{
					return ThemeColor.GetLocalizedColorName(ThemeColor.COLOR_NAMES_DARK[num2], culture);
				}
				return ThemeColor.GetLocalizedColorName(ThemeColor.COLOR_NAMES_MID[num2], culture);
			}
		}

		// Token: 0x06015474 RID: 87156 RVA: 0x008321DC File Offset: 0x008303DC
		internal bool IsDarkerThan(ThemeColor c)
		{
			return HslColor.GetLuminance(this.DefaultColor) < HslColor.GetLuminance(c.DefaultColor);
		}

		// Token: 0x0400DCFC RID: 56572
		private const string SystemColorLocalName = "sysClr";

		// Token: 0x0400DCFD RID: 56573
		private const string ArgbColorLocalName = "srgbClr";

		// Token: 0x0400DCFE RID: 56574
		internal const double s_LuminanceLow = 0.2;

		// Token: 0x0400DCFF RID: 56575
		internal const double s_LuminanceHigh = 0.8;

		// Token: 0x0400DD00 RID: 56576
		private Color? defaultColor;

		// Token: 0x0400DD01 RID: 56577
		private ReadOnlyCollection<Color> shades;

		// Token: 0x0400DD02 RID: 56578
		private bool useXml;

		// Token: 0x0400DD03 RID: 56579
		private XPathNavigator navigator;

		// Token: 0x0400DD04 RID: 56580
		private XmlNamespaceManager namespaces;

		// Token: 0x0400DD05 RID: 56581
		private static readonly int[] WhiteShadeTable = new int[] { 95, 85, 75, 65, 50 };

		// Token: 0x0400DD06 RID: 56582
		private static readonly int[] BlackTintTable = new int[] { 50, 65, 75, 85, 95 };

		// Token: 0x0400DD07 RID: 56583
		private static readonly int[] ColorTintTable = new int[] { 20, 40, 60 };

		// Token: 0x0400DD08 RID: 56584
		private static readonly int[] ColorShadeTable = new int[] { 75, 50 };

		// Token: 0x0400DD09 RID: 56585
		private static readonly int[] LumTintTable = new int[] { 10, 25, 50, 75, 90 };

		// Token: 0x0400DD0A RID: 56586
		private static readonly int[] LumShadeTable = new int[] { 90, 75, 50, 25, 10 };

		// Token: 0x0400DD0B RID: 56587
		private static readonly string[] COLOR_NAMES_LIGHT = new string[]
		{
			"Coral", "Rose", "LightOrange", "Tan", "Tan", "LightYellow", "LightYellow", "Tan", "LightGreen", "Lime",
			"LightGreen", "LightGreen", "Aqua", "SkyBlue", "LightTurquoise", "PaleBlue", "LightBlue", "IceBlue", "Periwinkle", "Lavender",
			"Pink", "Tan", "Rose"
		};

		// Token: 0x0400DD0C RID: 56588
		private static readonly string[] COLOR_NAMES_MID = new string[]
		{
			"Coral", "Red", "Orange", "Brown", "Tan", "Gold", "Yellow", "OliveGreen", "OliveGreen", "Green",
			"Green", "BrightGreen", "Teal", "Aqua", "Turquoise", "PaleBlue", "Blue", "BlueGray", "Indigo", "Purple",
			"Pink", "Brown", "Red"
		};

		// Token: 0x0400DD0D RID: 56589
		private static readonly string[] COLOR_NAMES_DARK = new string[]
		{
			"Brown", "DarkRed", "Brown", "Brown", "Brown", "DarkYellow", "DarkYellow", "Brown", "DarkGreen", "DarkGreen",
			"DarkGreen", "DarkGreen", "DarkTeal", "DarkTeal", "DarkTeal", "DarkBlue", "DarkBlue", "BlueGray", "Indigo", "DarkPurple",
			"Plum", "Brown", "DarkRed"
		};

		// Token: 0x0400DD0E RID: 56590
		private static readonly int[,] HUE_LIMITS_PER_SATURATION_LEVEL = new int[,]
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

		// Token: 0x0400DD0F RID: 56591
		private static readonly int[] SATURATION_RANGES = new int[] { 75, 115, 150, 240 };

		// Token: 0x0400DD10 RID: 56592
		private static readonly int[,] LUM_LIMITS_FOR_HUE_INDEX = new int[,]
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
	}
}
