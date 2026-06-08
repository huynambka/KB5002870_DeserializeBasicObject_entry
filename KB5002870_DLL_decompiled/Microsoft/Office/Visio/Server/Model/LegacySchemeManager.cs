using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal static class LegacySchemeManager
{
	internal enum SchemeType : byte
	{
		Color,
		Effect
	}

	internal struct SchemeLookup
	{
		private SchemeType type;

		private byte itemInType;

		public SchemeType Type => type;

		public byte ItemInType => itemInType;

		internal SchemeLookup(SchemeType type, byte item)
		{
			this.type = type;
			itemInType = item;
		}
	}

	internal struct ContextSchemeInfo
	{
		private byte builtInThemeIndex;

		private Master themeMaster;

		internal byte BuiltInIndex
		{
			get
			{
				return builtInThemeIndex;
			}
			set
			{
				builtInThemeIndex = value;
			}
		}

		internal Master CustomMaster
		{
			get
			{
				return themeMaster;
			}
			set
			{
				themeMaster = value;
			}
		}

		internal ContextSchemeInfo(byte index = 0)
		{
			builtInThemeIndex = index;
			themeMaster = null;
		}

		internal bool IsBuiltIn()
		{
			return themeMaster == null;
		}
	}

	private const string ThemeCellPrefix = "msvTheme";

	private const string ColorArgThemeItemIdentifier = "fillcolor";

	private const byte UseResultValue = 254;

	private static SchemeLookup ColorArgSchemeLookup = new SchemeLookup(SchemeType.Color, 1);

	private static Color DefaultFillColor = Color.FromRgb(255, 0, 0);

	private static readonly List<LegacyColorScheme> BuiltInLegacyColorSchemes = LegacyBuiltInSchemes.CreateBuiltInColorSchemes();

	private static readonly List<LegacyEffectsScheme> BuiltInLegacyEffectSchemes = LegacyBuiltInSchemes.CreateBuiltInEffectSchemes();

	private static Dictionary<string, SchemeLookup> ThemeItemLookup = CreateThemeItemLookup();

	internal static FormulaToken GetThemeValue(EntryContext context, string themeItemIdentifier)
	{
		if (ThemeItemLookup.TryGetValue(themeItemIdentifier, out var value))
		{
			return GetThemeValue(context, themeItemIdentifier, value);
		}
		return ErrorToken.Value;
	}

	internal static FormulaToken GetThemeValue(EntryContext context, string themeItemIdentifier, SchemeLookup schemeLookup)
	{
		ValueToken token = null;
		ContextSchemeInfo schemeInfoFromContext = GetSchemeInfoFromContext(context.VObject, schemeLookup);
		if (!schemeInfoFromContext.IsBuiltIn())
		{
			if (!TryGetValueFromMaster(schemeInfoFromContext.CustomMaster, themeItemIdentifier, out token))
			{
				schemeInfoFromContext.BuiltInIndex = 0;
			}
			if (schemeLookup.Type == SchemeType.Color && token.TokenType != TokenType.Color)
			{
				schemeInfoFromContext.BuiltInIndex = 0;
				token = null;
			}
		}
		if (token == null)
		{
			if (schemeLookup.Type == SchemeType.Color)
			{
				TryGetBuiltInColorSchemeItem(schemeInfoFromContext.BuiltInIndex, schemeLookup.ItemInType, out token);
			}
			else
			{
				TryGetBuiltInEffectSchemeItem(schemeInfoFromContext.BuiltInIndex, schemeLookup.ItemInType, context, out token);
			}
		}
		if (token != null)
		{
			return token;
		}
		return ErrorToken.Value;
	}

	internal static bool TryGetBuiltInColorSchemeItem(int schemeIndex, int itemInType, out ValueToken valuetoken)
	{
		valuetoken = null;
		if (schemeIndex < 0 || schemeIndex >= BuiltInLegacyColorSchemes.Count)
		{
			schemeIndex = 0;
		}
		Color color = BuiltInLegacyColorSchemes[schemeIndex].GetColor((LegacyColorItem)checked((byte)itemInType), Color.Empty);
		if (!color.Equals(Color.Empty))
		{
			valuetoken = new TColor(color);
			return true;
		}
		return false;
	}

	internal static bool TryGetBuiltInEffectSchemeItem(int schemeIndex, int itemInType, EntryContext context, out ValueToken token)
	{
		token = null;
		if (schemeIndex < 0 && schemeIndex >= BuiltInLegacyEffectSchemes.Count)
		{
			schemeIndex = 0;
		}
		if (BuiltInLegacyEffectSchemes[schemeIndex].TryGetEffects((LegacyEffectsItem)checked((byte)itemInType), schemeIndex, context, out token))
		{
			return true;
		}
		return false;
	}

	internal static bool TryGetValueFromMaster(Master master, string themeItemIdentifier, out ValueToken token)
	{
		token = null;
		if (master.Shapes.Count > 0)
		{
			Shape shape = master.Shapes[0];
			string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "msvTheme", themeItemIdentifier });
			TreePath treePath = new TreePath(VisSectionIndices.visSectionUser, text, VisCellIndices.visXFormPinX);
			if (shape.TryResolvePath(treePath, out var _))
			{
				object value = shape.RetrieveValue(treePath);
				if (!Entry.IsMissingValue(value))
				{
					token = shape.RetrieveValueToken(treePath);
				}
			}
		}
		return token != null;
	}

	private static ContextSchemeInfo GetSchemeInfoFromContext(VObject context, SchemeLookup schemeLookup)
	{
		string text = ((schemeLookup.Type == SchemeType.Color) ? "msvThemeColors" : "msvThemeEffects");
		ContextSchemeInfo result = default(ContextSchemeInfo);
		try
		{
			TreePath treePath = new TreePath(VisSectionIndices.visSectionUser, text, VisCellIndices.visXFormPinX);
			if (context.TryResolvePath(treePath, out var resolvedTreePath))
			{
				object value = context.RetrieveValue(treePath);
				if (!Entry.IsMissingValue(value))
				{
					byte b = Convert.ToByte(value, CultureInfo.InvariantCulture);
					if (b != 254)
					{
						result.BuiltInIndex = b;
					}
					else
					{
						Master masterFromUseFunction = Helper.GetMasterFromUseFunction(context, resolvedTreePath);
						if (masterFromUseFunction != null)
						{
							MasterUseTypes masterUseTypes = ((schemeLookup.Type == SchemeType.Color) ? MasterUseTypes.ThemeColor : MasterUseTypes.ThemeEffect);
							if (masterFromUseFunction.UseReferenceType == masterUseTypes)
							{
								result.CustomMaster = masterFromUseFunction;
							}
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	private static Dictionary<string, SchemeLookup> CreateThemeItemLookup()
	{
		Dictionary<string, SchemeLookup> dictionary = new Dictionary<string, SchemeLookup>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("textcolor", new SchemeLookup(SchemeType.Color, 0));
		dictionary.Add("fillcolor", new SchemeLookup(SchemeType.Color, 1));
		dictionary.Add("fillcolor2", new SchemeLookup(SchemeType.Color, 2));
		dictionary.Add("linecolor", new SchemeLookup(SchemeType.Color, 3));
		dictionary.Add("connectorcolor", new SchemeLookup(SchemeType.Color, 4));
		dictionary.Add("shadowcolor", new SchemeLookup(SchemeType.Color, 5));
		dictionary.Add("accentcolor", new SchemeLookup(SchemeType.Color, 6));
		dictionary.Add("accentcolor2", new SchemeLookup(SchemeType.Color, 6));
		dictionary.Add("accentcolor3", new SchemeLookup(SchemeType.Color, 7));
		dictionary.Add("accentcolor4", new SchemeLookup(SchemeType.Color, 8));
		dictionary.Add("accentcolor5", new SchemeLookup(SchemeType.Color, 9));
		dictionary.Add("backgroundcolor", new SchemeLookup(SchemeType.Color, 11));
		dictionary.Add("latinfont", new SchemeLookup(SchemeType.Effect, 0));
		dictionary.Add("asianfont", new SchemeLookup(SchemeType.Effect, 1));
		dictionary.Add("complexfont", new SchemeLookup(SchemeType.Effect, 2));
		dictionary.Add("linetransparency", new SchemeLookup(SchemeType.Effect, 3));
		dictionary.Add("linepattern", new SchemeLookup(SchemeType.Effect, 4));
		dictionary.Add("lineweight", new SchemeLookup(SchemeType.Effect, 5));
		dictionary.Add("linerounding", new SchemeLookup(SchemeType.Effect, 6));
		dictionary.Add("connectortransparency", new SchemeLookup(SchemeType.Effect, 7));
		dictionary.Add("connectorpattern", new SchemeLookup(SchemeType.Effect, 8));
		dictionary.Add("connectorweight", new SchemeLookup(SchemeType.Effect, 9));
		dictionary.Add("connectorrounding", new SchemeLookup(SchemeType.Effect, 10));
		dictionary.Add("connectorbegin", new SchemeLookup(SchemeType.Effect, 11));
		dictionary.Add("connectorend", new SchemeLookup(SchemeType.Effect, 12));
		dictionary.Add("connectorend2", new SchemeLookup(SchemeType.Effect, 13));
		dictionary.Add("connectorbeginsize", new SchemeLookup(SchemeType.Effect, 14));
		dictionary.Add("connectorendsize", new SchemeLookup(SchemeType.Effect, 15));
		dictionary.Add("filltransparency", new SchemeLookup(SchemeType.Effect, 16));
		dictionary.Add("fillpattern", new SchemeLookup(SchemeType.Effect, 17));
		dictionary.Add("shadowtransparency", new SchemeLookup(SchemeType.Effect, 18));
		dictionary.Add("shadowpattern", new SchemeLookup(SchemeType.Effect, 19));
		dictionary.Add("shadowstyle", new SchemeLookup(SchemeType.Effect, 20));
		dictionary.Add("shadowxoffset", new SchemeLookup(SchemeType.Effect, 21));
		dictionary.Add("shadowyoffset", new SchemeLookup(SchemeType.Effect, 22));
		dictionary.Add("shadowmagnification", new SchemeLookup(SchemeType.Effect, 23));
		dictionary.Add("shadowdirection", new SchemeLookup(SchemeType.Effect, 24));
		return dictionary;
	}

	internal static Color GetBaseColorForEvaluateColor(EntryContext context)
	{
		FormulaToken themeValue = GetThemeValue(context, "fillcolor", ColorArgSchemeLookup);
		if (themeValue != null && themeValue.TokenType == TokenType.Color)
		{
			return TColor.ColorFromToken(themeValue, context).Value;
		}
		return DefaultFillColor;
	}
}
