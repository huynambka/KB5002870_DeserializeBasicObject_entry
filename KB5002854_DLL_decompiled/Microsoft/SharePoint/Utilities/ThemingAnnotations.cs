using System.Drawing;

namespace Microsoft.SharePoint.Utilities;

internal static class ThemingAnnotations
{
	internal class ReplaceColorAttribute
	{
		public const string AttributeName = "ReplaceColor";

		public string themeColor;

		public string color;

		public float themeShade;

		public float themeTint;

		public float opacity = -1f;
	}

	internal class ReplaceTwoColorsAttribute
	{
		public const string AttributeName = "ReplaceTwoColors";

		internal int colorIndex;

		public string themeColor1;

		public string themeColor2;

		public string color1;

		public string color2;

		public float themeShade1;

		public float themeShade2;

		public float themeTint1;

		public float themeTint2;

		public float opacity1 = -1f;

		public float opacity2 = -1f;
	}

	internal class RecolorImageAttribute
	{
		public const string AttributeName = "RecolorImage";

		public string lightThemeColor;

		public string lightColor;

		public string darkThemeColor;

		public string darkColor;

		public string themeColor;

		public string method;

		public bool detach;

		public string hashOverride;

		public Rectangle includeRectangle;

		public Rectangle excludeRectangle;
	}

	internal class ReplaceFontAttribute
	{
		public const string AttributeName = "ReplaceFont";

		public string themeFont;

		public string preferredScript;
	}

	internal class ReplaceBGImageAttribute
	{
		public const string AttributeName = "ReplaceBGImage";
	}
}
