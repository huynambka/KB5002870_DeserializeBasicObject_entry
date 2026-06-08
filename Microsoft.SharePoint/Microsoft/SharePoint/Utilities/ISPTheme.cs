using System;
using System.Drawing;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200218E RID: 8590
	public interface ISPTheme
	{
		// Token: 0x170064B3 RID: 25779
		// (get) Token: 0x0601517E RID: 86398
		string Name { get; }

		// Token: 0x170064B4 RID: 25780
		// (get) Token: 0x0601517F RID: 86399
		Uri BackgroundImageUri { get; }

		// Token: 0x170064B5 RID: 25781
		// (get) Token: 0x06015180 RID: 86400
		string AccessibleDescription { get; }

		// Token: 0x170064B6 RID: 25782
		// (get) Token: 0x06015181 RID: 86401
		bool IsInverted { get; }

		// Token: 0x06015182 RID: 86402
		Color GetThemeShadeByName(string colorName);

		// Token: 0x06015183 RID: 86403
		Color? GetThemeShadeByNameOrNull(string colorName, bool fixContrast);

		// Token: 0x06015184 RID: 86404
		ThemeFont GetThemeFontByName(string fontName);

		// Token: 0x06015185 RID: 86405
		void ApplyTo(SPWeb web, bool shareGenerated);
	}
}
