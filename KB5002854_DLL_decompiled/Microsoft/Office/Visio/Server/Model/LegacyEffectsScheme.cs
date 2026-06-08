using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal class LegacyEffectsScheme
{
	public const string UserCellName = "msvThemeEffects";

	private readonly ValueToken[] effectsValues;

	private readonly int EffectEntryCount = Enum.GetValues(typeof(LegacyEffectsItem)).Length;

	public string Name { get; private set; }

	public int EffectsItemCount => effectsValues.Length;

	public LegacyEffectsScheme(string name, ValueToken[] effectsValues)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(null, "name");
		}
		if (effectsValues == null)
		{
			throw new ArgumentNullException("effectsValues");
		}
		if (effectsValues.GetLength(0) != EffectEntryCount)
		{
			throw new ArgumentException(null, "effectsValues");
		}
		Name = name;
		this.effectsValues = effectsValues;
	}

	public bool TryGetEffects(LegacyEffectsItem item, int schemeIndex, EntryContext context, out ValueToken token)
	{
		token = null;
		if ((int)item >= 0 && (int)item < effectsValues.Length)
		{
			CultureInfo cultureInfoForDocument;
			if ((item == LegacyEffectsItem.AsianFont && ThemeHelper.IsLanguageFarEast(cultureInfoForDocument = Helper.GetCultureInfoForDocument(context))) || (item == LegacyEffectsItem.ComplexFont && ThemeHelper.IsLanguageComplexScript(cultureInfoForDocument = Helper.GetCultureInfoForDocument(context))))
			{
				if (LegacyFontScheme.TryGetFontFaceFromSchemeIndex(cultureInfoForDocument, schemeIndex, out var fontface))
				{
					token = new TString(fontface);
				}
			}
			else if (item == LegacyEffectsItem.ConnectorRounding || item == LegacyEffectsItem.LineRounding)
			{
				token = effectsValues[(uint)item];
				double drawToPageScale = Helper.GetDrawToPageScale(context.VObject);
				if (drawToPageScale != 1.0)
				{
					double value = (double)token.GetTokenValue(context) * drawToPageScale;
					token = Numeric.Create(value, token.Unit.UnitCode);
				}
			}
			if (token == null)
			{
				token = effectsValues[(uint)item];
			}
			return true;
		}
		return false;
	}
}
