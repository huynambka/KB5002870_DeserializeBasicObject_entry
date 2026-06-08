using System.Collections.Generic;
using System.Drawing;

namespace Microsoft.SharePoint.Utilities;

internal static class ThemePaletteUtils
{
	private struct FabricSlotMapping
	{
		public string FabricSlot;

		public byte Alpha;

		public string[] ClassicSlots;

		public FabricSlotMapping(string fabricSlot, byte alpha, string[] classicSlots)
		{
			FabricSlot = fabricSlot;
			Alpha = alpha;
			ClassicSlots = classicSlots;
		}
	}

	private static readonly FabricSlotMapping[] s_FabricToClassicMap = new FabricSlotMapping[23]
	{
		new FabricSlotMapping("themeDarker", byte.MaxValue, new string[7] { "HyperlinkActive", "CommandLinksPressed", "NavigationPressed", "EmphasisHoverBorder", "TopBarPressedText", "HeaderNavigationPressedText", "Hyperlinkfollowed" }),
		new FabricSlotMapping("themeDark", byte.MaxValue, new string[2] { "EmphasisHoverBackground", "EmphasisBorder" }),
		new FabricSlotMapping("themePrimary", byte.MaxValue, new string[11]
		{
			"AccentText", "CommandLinksHover", "RowAccent", "NavigationAccent", "NavigationHover", "EmphasisBackground", "HeaderNavigationHoverText", "HeaderNavigationSelectedText", "SuiteBarBackground", "Hyperlink",
			"ContentAccent1"
		}),
		new FabricSlotMapping("themeSecondary", byte.MaxValue, new string[3] { "AccentLines", "HeaderAccentLines", "ButtonPressedBorder" }),
		new FabricSlotMapping("themeTertiary", byte.MaxValue, new string[1] { "SuiteBarHoverBackground" }),
		new FabricSlotMapping("themeLight", byte.MaxValue, new string[5] { "StrongLines", "HeaderStrongLines", "SuiteBarHoverText", "ButtonPressedBackground", "ButtonHoverBorder" }),
		new FabricSlotMapping("themeLighter", byte.MaxValue, new string[1] { "ButtonHoverBackground" }),
		new FabricSlotMapping("themeLight", 127, new string[1] { "SelectionBackground" }),
		new FabricSlotMapping("themeLighter", 127, new string[2] { "HoverBackground", "NavigationHoverBackground" }),
		new FabricSlotMapping("white", byte.MaxValue, new string[4] { "PageBackground", "EmphasisText", "SuiteBarText", "TileText" }),
		new FabricSlotMapping("white", 216, new string[3] { "BackgroundOverlay", "HeaderBackground", "FooterBackground" }),
		new FabricSlotMapping("neutralLighterAlt", byte.MaxValue, new string[4] { "DisabledBackground", "HeaderDisabledBackground", "ButtonBackground", "ButtonDisabledBackground" }),
		new FabricSlotMapping("neutralLighter", byte.MaxValue, new string[2] { "SubtleEmphasisBackground", "DialogBorder" }),
		new FabricSlotMapping("neutralLight", 198, new string[2] { "NavigationSelectedBackground", "TopBarBackground" }),
		new FabricSlotMapping("neutralLight", byte.MaxValue, new string[4] { "DisabledLines", "HeaderDisabledLines", "ButtonDisabledBorder", "SuiteBarDisabledText" }),
		new FabricSlotMapping("neutralTertiaryAlt", byte.MaxValue, new string[3] { "SubtleLines", "HeaderSubtleLines", "ButtonGlyphDisabled" }),
		new FabricSlotMapping("neutralTertiary", byte.MaxValue, new string[7] { "DisabledText", "CommandLinksDisabled", "HeaderDisableText", "ButtonDisabledText", "Lines", "HeaderLines", "ButtonBorder" }),
		new FabricSlotMapping("neutralSecondaryAlt", byte.MaxValue, new string[2] { "SubtleBodyText", "HeaderSubtleText" }),
		new FabricSlotMapping("neutralSecondary", byte.MaxValue, new string[6] { "CommandLinks", "Navigation", "SubtleEmphasisText", "TopBarText", "HeaderNavigationText", "ButtonGlyph" }),
		new FabricSlotMapping("neutralPrimary", byte.MaxValue, new string[6] { "BodyText", "WebPartHeading", "HeaderText", "ButtonText", "ButtonGlyphActive", "TopBarHoverText" }),
		new FabricSlotMapping("neutralDark", byte.MaxValue, new string[5] { "StrongBodyText", "SiteTitle", "CommandLinksSecondary", "SubtleEmphasisCommandLinks", "HeaderSiteTitle" }),
		new FabricSlotMapping("black", 127, new string[1] { "TileBackgroundOverlay" }),
		new FabricSlotMapping("error", byte.MaxValue, new string[1] { "ErrorText" })
	};

	internal static void EnsureClassicThemeSlots(IDictionary<string, ThemeColor> palette)
	{
		FabricSlotMapping[] array = s_FabricToClassicMap;
		for (int i = 0; i < array.Length; i++)
		{
			FabricSlotMapping fabricSlotMapping = array[i];
			if (!palette.TryGetValue(fabricSlotMapping.FabricSlot, out var value))
			{
				continue;
			}
			Color defaultColor = value.DefaultColor;
			Color value2 = Color.FromArgb(fabricSlotMapping.Alpha, defaultColor.R, defaultColor.G, defaultColor.B);
			string[] classicSlots = fabricSlotMapping.ClassicSlots;
			foreach (string key in classicSlots)
			{
				if (!palette.ContainsKey(key))
				{
					palette.Add(key, new ThemeColor(value2));
				}
			}
		}
	}
}
