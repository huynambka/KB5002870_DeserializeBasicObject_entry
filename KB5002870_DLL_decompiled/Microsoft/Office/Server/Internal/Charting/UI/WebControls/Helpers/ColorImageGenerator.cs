using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls.Helpers;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ColorImageGenerator
{
	private static readonly Color[] predefinedColorsOrder = new Color[140]
	{
		Color.Transparent,
		Color.Black,
		Color.DimGray,
		Color.Gray,
		Color.DarkGray,
		Color.Silver,
		Color.Gainsboro,
		Color.WhiteSmoke,
		Color.White,
		Color.RosyBrown,
		Color.IndianRed,
		Color.Brown,
		Color.Firebrick,
		Color.LightCoral,
		Color.Maroon,
		Color.DarkRed,
		Color.Red,
		Color.Snow,
		Color.MistyRose,
		Color.Salmon,
		Color.Tomato,
		Color.DarkSalmon,
		Color.Coral,
		Color.OrangeRed,
		Color.LightSalmon,
		Color.Sienna,
		Color.SeaShell,
		Color.Chocolate,
		Color.SaddleBrown,
		Color.SandyBrown,
		Color.PeachPuff,
		Color.Peru,
		Color.Linen,
		Color.Bisque,
		Color.DarkOrange,
		Color.BurlyWood,
		Color.Tan,
		Color.AntiqueWhite,
		Color.NavajoWhite,
		Color.BlanchedAlmond,
		Color.PapayaWhip,
		Color.Moccasin,
		Color.Orange,
		Color.Wheat,
		Color.OldLace,
		Color.FloralWhite,
		Color.DarkGoldenrod,
		Color.Goldenrod,
		Color.Cornsilk,
		Color.Gold,
		Color.Khaki,
		Color.LemonChiffon,
		Color.PaleGoldenrod,
		Color.DarkKhaki,
		Color.Beige,
		Color.LightGoldenrodYellow,
		Color.Olive,
		Color.Yellow,
		Color.LightYellow,
		Color.Ivory,
		Color.OliveDrab,
		Color.YellowGreen,
		Color.DarkOliveGreen,
		Color.GreenYellow,
		Color.Chartreuse,
		Color.LawnGreen,
		Color.DarkSeaGreen,
		Color.ForestGreen,
		Color.LimeGreen,
		Color.LightGreen,
		Color.PaleGreen,
		Color.DarkGreen,
		Color.Green,
		Color.Lime,
		Color.Honeydew,
		Color.SeaGreen,
		Color.MediumSeaGreen,
		Color.SpringGreen,
		Color.MintCream,
		Color.MediumSpringGreen,
		Color.MediumAquamarine,
		Color.Aquamarine,
		Color.Turquoise,
		Color.LightSeaGreen,
		Color.MediumTurquoise,
		Color.DarkSlateGray,
		Color.PaleTurquoise,
		Color.Teal,
		Color.DarkCyan,
		Color.Aqua,
		Color.Cyan,
		Color.LightCyan,
		Color.Azure,
		Color.DarkTurquoise,
		Color.CadetBlue,
		Color.PowderBlue,
		Color.LightBlue,
		Color.DeepSkyBlue,
		Color.SkyBlue,
		Color.LightSkyBlue,
		Color.SteelBlue,
		Color.AliceBlue,
		Color.DodgerBlue,
		Color.SlateGray,
		Color.LightSlateGray,
		Color.LightSteelBlue,
		Color.CornflowerBlue,
		Color.RoyalBlue,
		Color.MidnightBlue,
		Color.Lavender,
		Color.Navy,
		Color.DarkBlue,
		Color.MediumBlue,
		Color.Blue,
		Color.GhostWhite,
		Color.SlateBlue,
		Color.DarkSlateBlue,
		Color.MediumSlateBlue,
		Color.MediumPurple,
		Color.BlueViolet,
		Color.Indigo,
		Color.DarkOrchid,
		Color.DarkViolet,
		Color.MediumOrchid,
		Color.Thistle,
		Color.Plum,
		Color.Violet,
		Color.Purple,
		Color.DarkMagenta,
		Color.Magenta,
		Color.Fuchsia,
		Color.Orchid,
		Color.MediumVioletRed,
		Color.DeepPink,
		Color.HotPink,
		Color.LavenderBlush,
		Color.PaleVioletRed,
		Color.Crimson,
		Color.Pink,
		Color.LightPink
	};

	public static Color[] PredefinedColorsOrder => predefinedColorsOrder;

	public static void GenerateImageColors(Size imageSize, float dpiX, float dpiY, ImageFormat format, string path)
	{
		Verify.ArgumentNotNull(imageSize, "imageSize", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(format, "format", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(path, "path", 0u, ULSCat.msoulscat_mosschart);
		Rectangle rect = new Rectangle(0, 0, imageSize.Width, imageSize.Height);
		Color[] array = PredefinedColorsOrder;
		for (int i = 0; i < array.Length; i++)
		{
			Color color = array[i];
			Bitmap bitmap = new Bitmap(imageSize.Width, imageSize.Height);
			bitmap.SetResolution(dpiX, dpiY);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.FillRectangle(new SolidBrush(color), rect);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			bitmap.Save(path + "\\Color_" + color.Name + "." + format.ToString(), format);
			graphics.Dispose();
			bitmap.Dispose();
		}
	}
}
