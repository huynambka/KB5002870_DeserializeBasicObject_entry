using System;
using System.Drawing;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021D5 RID: 8661
	internal static class ThemingAnnotations
	{
		// Token: 0x020021D6 RID: 8662
		internal class ReplaceColorAttribute
		{
			// Token: 0x0400DCD9 RID: 56537
			public const string AttributeName = "ReplaceColor";

			// Token: 0x0400DCDA RID: 56538
			public string themeColor;

			// Token: 0x0400DCDB RID: 56539
			public string color;

			// Token: 0x0400DCDC RID: 56540
			public float themeShade;

			// Token: 0x0400DCDD RID: 56541
			public float themeTint;

			// Token: 0x0400DCDE RID: 56542
			public float opacity = -1f;
		}

		// Token: 0x020021D7 RID: 8663
		internal class ReplaceTwoColorsAttribute
		{
			// Token: 0x0400DCDF RID: 56543
			public const string AttributeName = "ReplaceTwoColors";

			// Token: 0x0400DCE0 RID: 56544
			internal int colorIndex;

			// Token: 0x0400DCE1 RID: 56545
			public string themeColor1;

			// Token: 0x0400DCE2 RID: 56546
			public string themeColor2;

			// Token: 0x0400DCE3 RID: 56547
			public string color1;

			// Token: 0x0400DCE4 RID: 56548
			public string color2;

			// Token: 0x0400DCE5 RID: 56549
			public float themeShade1;

			// Token: 0x0400DCE6 RID: 56550
			public float themeShade2;

			// Token: 0x0400DCE7 RID: 56551
			public float themeTint1;

			// Token: 0x0400DCE8 RID: 56552
			public float themeTint2;

			// Token: 0x0400DCE9 RID: 56553
			public float opacity1 = -1f;

			// Token: 0x0400DCEA RID: 56554
			public float opacity2 = -1f;
		}

		// Token: 0x020021D8 RID: 8664
		internal class RecolorImageAttribute
		{
			// Token: 0x0400DCEB RID: 56555
			public const string AttributeName = "RecolorImage";

			// Token: 0x0400DCEC RID: 56556
			public string lightThemeColor;

			// Token: 0x0400DCED RID: 56557
			public string lightColor;

			// Token: 0x0400DCEE RID: 56558
			public string darkThemeColor;

			// Token: 0x0400DCEF RID: 56559
			public string darkColor;

			// Token: 0x0400DCF0 RID: 56560
			public string themeColor;

			// Token: 0x0400DCF1 RID: 56561
			public string method;

			// Token: 0x0400DCF2 RID: 56562
			public bool detach;

			// Token: 0x0400DCF3 RID: 56563
			public string hashOverride;

			// Token: 0x0400DCF4 RID: 56564
			public Rectangle includeRectangle;

			// Token: 0x0400DCF5 RID: 56565
			public Rectangle excludeRectangle;
		}

		// Token: 0x020021D9 RID: 8665
		internal class ReplaceFontAttribute
		{
			// Token: 0x0400DCF6 RID: 56566
			public const string AttributeName = "ReplaceFont";

			// Token: 0x0400DCF7 RID: 56567
			public string themeFont;

			// Token: 0x0400DCF8 RID: 56568
			public string preferredScript;
		}

		// Token: 0x020021DA RID: 8666
		internal class ReplaceBGImageAttribute
		{
			// Token: 0x0400DCF9 RID: 56569
			public const string AttributeName = "ReplaceBGImage";
		}
	}
}
