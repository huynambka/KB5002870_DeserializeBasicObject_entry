using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ThemeInfo
{
	private readonly ColorScheme colorScheme;

	private readonly FontScheme fontScheme;

	private readonly EffectScheme effectScheme;

	private readonly EffectScheme connectorScheme;

	private readonly ThemeScheme themeScheme;

	private readonly bool exists;

	public bool Exists => exists;

	public ColorScheme ColorScheme => colorScheme;

	public FontScheme FontScheme => fontScheme;

	public EffectScheme EffectScheme => effectScheme;

	public EffectScheme ConnectorScheme => connectorScheme;

	public ThemeScheme ThemeScheme => themeScheme;

	private ThemeInfo(ColorScheme colorScheme, FontScheme fontScheme, EffectScheme effectScheme, EffectScheme connectorScheme, ThemeScheme themeScheme)
	{
		this.colorScheme = colorScheme;
		this.fontScheme = fontScheme;
		this.effectScheme = effectScheme;
		this.connectorScheme = connectorScheme;
		this.themeScheme = themeScheme;
		exists = this.colorScheme != null;
	}

	public static ThemeInfo Create(VObject vobject)
	{
		SchemeManager schemeManager = vobject.OwnerDocument.SchemeManager;
		FormulaBase schemeIndexFormula;
		ushort computedColorSchemeIndex = SchemeManager.GetComputedColorSchemeIndex(ThemeProperties.ColorSchemeIndexProperty.Position, vobject, out schemeIndexFormula);
		ushort computedSchemeIndex = SchemeManager.GetComputedSchemeIndex(ThemeProperties.FontSchemeIndexProperty.Position, vobject);
		ushort computedSchemeIndex2 = SchemeManager.GetComputedSchemeIndex(ThemeProperties.EffectSchemeIndexProperty.Position, vobject);
		ushort computedSchemeIndex3 = SchemeManager.GetComputedSchemeIndex(ThemeProperties.ConnectorSchemeIndexProperty.Position, vobject);
		ushort computedSchemeIndex4 = SchemeManager.GetComputedSchemeIndex(ThemeProperties.ThemeIndexProperty.Position, vobject);
		ColorScheme colorScheme = null;
		if (computedColorSchemeIndex == 0)
		{
			return new ThemeInfo(null, null, null, null, null);
		}
		if (computedColorSchemeIndex == ColorScheme.CustomColorSchemeIndex)
		{
			if (schemeIndexFormula != null)
			{
				FormulaToken firstToken = schemeIndexFormula.FirstToken;
				string str = TString.ValueFromToken(firstToken, new EntryContext(vobject));
				Result<Guid> result = TGuid.ValueFromString(str, EntryContext.Empty, ConvertOptions.Default);
				if (result.ErrorCode == ErrorCode.NoError)
				{
					colorScheme = schemeManager.GetCustomColorScheme(result.Value);
				}
			}
		}
		else
		{
			colorScheme = schemeManager.GetColorScheme(computedColorSchemeIndex);
		}
		return new ThemeInfo(colorScheme, schemeManager.GetFontScheme(computedSchemeIndex), schemeManager.GetEffectScheme(computedSchemeIndex2), schemeManager.GetConnectorScheme(computedSchemeIndex3), schemeManager.GetThemeScheme(computedSchemeIndex4));
	}
}
