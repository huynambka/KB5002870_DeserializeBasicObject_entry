using System;
using System.Drawing;

namespace Microsoft.SharePoint.Utilities;

public interface ISPTheme
{
	string Name { get; }

	Uri BackgroundImageUri { get; }

	string AccessibleDescription { get; }

	bool IsInverted { get; }

	Color GetThemeShadeByName(string colorName);

	Color? GetThemeShadeByNameOrNull(string colorName, bool fixContrast);

	ThemeFont GetThemeFontByName(string fontName);

	void ApplyTo(SPWeb web, bool shareGenerated);
}
