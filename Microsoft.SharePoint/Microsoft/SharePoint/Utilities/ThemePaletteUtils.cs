using System;
using System.Collections.Generic;
using System.Drawing;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021CF RID: 8655
	internal static class ThemePaletteUtils
	{
		// Token: 0x0601544A RID: 87114 RVA: 0x00830610 File Offset: 0x0082E810
		internal static void EnsureClassicThemeSlots(IDictionary<string, ThemeColor> palette)
		{
			foreach (ThemePaletteUtils.FabricSlotMapping fabricSlotMapping in ThemePaletteUtils.s_FabricToClassicMap)
			{
				ThemeColor themeColor;
				if (palette.TryGetValue(fabricSlotMapping.FabricSlot, out themeColor))
				{
					Color defaultColor = themeColor.DefaultColor;
					Color color = Color.FromArgb((int)fabricSlotMapping.Alpha, (int)defaultColor.R, (int)defaultColor.G, (int)defaultColor.B);
					foreach (string text in fabricSlotMapping.ClassicSlots)
					{
						if (!palette.ContainsKey(text))
						{
							palette.Add(text, new ThemeColor(color));
						}
					}
				}
			}
		}

		// Token: 0x0400DCC2 RID: 56514
		private static readonly ThemePaletteUtils.FabricSlotMapping[] s_FabricToClassicMap = new ThemePaletteUtils.FabricSlotMapping[]
		{
			new ThemePaletteUtils.FabricSlotMapping("themeDarker", byte.MaxValue, new string[] { "HyperlinkActive", "CommandLinksPressed", "NavigationPressed", "EmphasisHoverBorder", "TopBarPressedText", "HeaderNavigationPressedText", "Hyperlinkfollowed" }),
			new ThemePaletteUtils.FabricSlotMapping("themeDark", byte.MaxValue, new string[] { "EmphasisHoverBackground", "EmphasisBorder" }),
			new ThemePaletteUtils.FabricSlotMapping("themePrimary", byte.MaxValue, new string[]
			{
				"AccentText", "CommandLinksHover", "RowAccent", "NavigationAccent", "NavigationHover", "EmphasisBackground", "HeaderNavigationHoverText", "HeaderNavigationSelectedText", "SuiteBarBackground", "Hyperlink",
				"ContentAccent1"
			}),
			new ThemePaletteUtils.FabricSlotMapping("themeSecondary", byte.MaxValue, new string[] { "AccentLines", "HeaderAccentLines", "ButtonPressedBorder" }),
			new ThemePaletteUtils.FabricSlotMapping("themeTertiary", byte.MaxValue, new string[] { "SuiteBarHoverBackground" }),
			new ThemePaletteUtils.FabricSlotMapping("themeLight", byte.MaxValue, new string[] { "StrongLines", "HeaderStrongLines", "SuiteBarHoverText", "ButtonPressedBackground", "ButtonHoverBorder" }),
			new ThemePaletteUtils.FabricSlotMapping("themeLighter", byte.MaxValue, new string[] { "ButtonHoverBackground" }),
			new ThemePaletteUtils.FabricSlotMapping("themeLight", 127, new string[] { "SelectionBackground" }),
			new ThemePaletteUtils.FabricSlotMapping("themeLighter", 127, new string[] { "HoverBackground", "NavigationHoverBackground" }),
			new ThemePaletteUtils.FabricSlotMapping("white", byte.MaxValue, new string[] { "PageBackground", "EmphasisText", "SuiteBarText", "TileText" }),
			new ThemePaletteUtils.FabricSlotMapping("white", 216, new string[] { "BackgroundOverlay", "HeaderBackground", "FooterBackground" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralLighterAlt", byte.MaxValue, new string[] { "DisabledBackground", "HeaderDisabledBackground", "ButtonBackground", "ButtonDisabledBackground" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralLighter", byte.MaxValue, new string[] { "SubtleEmphasisBackground", "DialogBorder" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralLight", 198, new string[] { "NavigationSelectedBackground", "TopBarBackground" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralLight", byte.MaxValue, new string[] { "DisabledLines", "HeaderDisabledLines", "ButtonDisabledBorder", "SuiteBarDisabledText" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralTertiaryAlt", byte.MaxValue, new string[] { "SubtleLines", "HeaderSubtleLines", "ButtonGlyphDisabled" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralTertiary", byte.MaxValue, new string[] { "DisabledText", "CommandLinksDisabled", "HeaderDisableText", "ButtonDisabledText", "Lines", "HeaderLines", "ButtonBorder" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralSecondaryAlt", byte.MaxValue, new string[] { "SubtleBodyText", "HeaderSubtleText" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralSecondary", byte.MaxValue, new string[] { "CommandLinks", "Navigation", "SubtleEmphasisText", "TopBarText", "HeaderNavigationText", "ButtonGlyph" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralPrimary", byte.MaxValue, new string[] { "BodyText", "WebPartHeading", "HeaderText", "ButtonText", "ButtonGlyphActive", "TopBarHoverText" }),
			new ThemePaletteUtils.FabricSlotMapping("neutralDark", byte.MaxValue, new string[] { "StrongBodyText", "SiteTitle", "CommandLinksSecondary", "SubtleEmphasisCommandLinks", "HeaderSiteTitle" }),
			new ThemePaletteUtils.FabricSlotMapping("black", 127, new string[] { "TileBackgroundOverlay" }),
			new ThemePaletteUtils.FabricSlotMapping("error", byte.MaxValue, new string[] { "ErrorText" })
		};

		// Token: 0x020021D0 RID: 8656
		private struct FabricSlotMapping
		{
			// Token: 0x0601544C RID: 87116 RVA: 0x00830D0B File Offset: 0x0082EF0B
			public FabricSlotMapping(string fabricSlot, byte alpha, string[] classicSlots)
			{
				this.FabricSlot = fabricSlot;
				this.Alpha = alpha;
				this.ClassicSlots = classicSlots;
			}

			// Token: 0x0400DCC3 RID: 56515
			public string FabricSlot;

			// Token: 0x0400DCC4 RID: 56516
			public byte Alpha;

			// Token: 0x0400DCC5 RID: 56517
			public string[] ClassicSlots;
		}
	}
}
