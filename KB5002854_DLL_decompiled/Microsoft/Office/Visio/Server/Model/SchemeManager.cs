using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class SchemeManager
{
	private static readonly Dictionary<int, ColorScheme> DefaultColorSchemes = DefaultSchemeDefinition.CreateDefaultColorSchemes();

	private static readonly Dictionary<int, FontScheme> DefaultFontSchemes = DefaultSchemeDefinition.CreateDefaultFontSchemes();

	private static readonly Dictionary<int, EffectScheme> DefaultEffectSchemes = DefaultSchemeDefinition.CreateDefaultEffectSchemes();

	private static readonly Dictionary<int, EffectScheme> DefaultConnectorSchemes = DefaultSchemeDefinition.CreateDefaultConnectorSchemes();

	private static readonly Dictionary<string, PositionTreePath> propertyInfoTable = InitializePropertyInfoTable();

	private static readonly Dictionary<string, ColorItem> colorItemTable = InitializeColorItemTable();

	private static readonly Dictionary<string, byte> variationColorItemTable = InitializeVariationColorItemTable();

	private static readonly ColorScheme noThemeColorScheme = CreateNoThemeColorScheme();

	private static readonly Dictionary<string, ValueToken> noThemeValueTable = CreateNoThemeValueTable();

	private Dictionary<int, ColorScheme> colorSchemes;

	private Dictionary<int, FontScheme> fontSchemes;

	private Dictionary<int, EffectScheme> effectSchemes;

	private Dictionary<int, EffectScheme> connectorSchemes;

	private Dictionary<int, ThemeScheme> themeSchemes;

	private Dictionary<Guid, ColorScheme> customColorSchemes;

	public SchemeManager()
	{
		colorSchemes = new Dictionary<int, ColorScheme>();
		fontSchemes = new Dictionary<int, FontScheme>();
		effectSchemes = new Dictionary<int, EffectScheme>();
		connectorSchemes = new Dictionary<int, EffectScheme>();
		themeSchemes = new Dictionary<int, ThemeScheme>();
		customColorSchemes = new Dictionary<Guid, ColorScheme>();
	}

	public void PrepareBuiltInSchemes()
	{
		colorSchemes = new Dictionary<int, ColorScheme>(DefaultColorSchemes);
		fontSchemes = new Dictionary<int, FontScheme>(DefaultFontSchemes);
		effectSchemes = new Dictionary<int, EffectScheme>(DefaultEffectSchemes);
		connectorSchemes = new Dictionary<int, EffectScheme>(DefaultConnectorSchemes);
		themeSchemes = null;
		customColorSchemes = null;
	}

	public IEnumerator<ColorScheme> GetColorSchemeEnumerator()
	{
		return colorSchemes.Values.GetEnumerator();
	}

	public IEnumerator<FontScheme> GetFontSchemeEnumerator()
	{
		return fontSchemes.Values.GetEnumerator();
	}

	public IEnumerator<EffectScheme> GetEffectSchemeEnumerator()
	{
		return effectSchemes.Values.GetEnumerator();
	}

	public IEnumerator<EffectScheme> GetConnectorSchemeEnumerator()
	{
		return connectorSchemes.Values.GetEnumerator();
	}

	public ColorScheme GetColorScheme(int index)
	{
		if (colorSchemes.ContainsKey(index))
		{
			return colorSchemes[index];
		}
		return null;
	}

	public ColorScheme GetCustomColorScheme(Guid guid)
	{
		if (customColorSchemes != null && customColorSchemes.ContainsKey(guid))
		{
			return customColorSchemes[guid];
		}
		return null;
	}

	public FontScheme GetFontScheme(int index)
	{
		if (fontSchemes.ContainsKey(index))
		{
			return fontSchemes[index];
		}
		return null;
	}

	public EffectScheme GetEffectScheme(int index)
	{
		if (effectSchemes.ContainsKey(index))
		{
			return effectSchemes[index];
		}
		return null;
	}

	public EffectScheme GetConnectorScheme(int index)
	{
		if (connectorSchemes.ContainsKey(index))
		{
			return connectorSchemes[index];
		}
		return null;
	}

	public ThemeScheme GetThemeScheme(int index)
	{
		if (themeSchemes != null && themeSchemes.ContainsKey(index))
		{
			return themeSchemes[index];
		}
		return null;
	}

	public void AddColorScheme(int index, ColorScheme colorScheme)
	{
		if (!colorSchemes.ContainsKey(index))
		{
			colorSchemes.Add(index, colorScheme);
		}
	}

	public void AddCustomColorScheme(Guid guid, ColorScheme colorScheme)
	{
		if (!customColorSchemes.ContainsKey(guid))
		{
			customColorSchemes.Add(guid, colorScheme);
		}
	}

	public void AddFontScheme(int index, FontScheme fontScheme)
	{
		if (!fontSchemes.ContainsKey(index))
		{
			fontSchemes.Add(index, fontScheme);
		}
	}

	public void AddEffectScheme(int index, EffectScheme effectScheme)
	{
		if (!effectSchemes.ContainsKey(index))
		{
			effectSchemes.Add(index, effectScheme);
		}
	}

	public void AddConnectorScheme(int index, EffectScheme effectScheme)
	{
		if (!connectorSchemes.ContainsKey(index))
		{
			connectorSchemes.Add(index, effectScheme);
		}
	}

	public void AddThemeScheme(int index, ThemeScheme themeScheme)
	{
		if (!themeSchemes.ContainsKey(index))
		{
			themeSchemes.Add(index, themeScheme);
		}
	}

	public static Color GetColorFromNoThemeColorScheme(ColorItem colorItem)
	{
		return noThemeColorScheme.GetColor(colorItem, Color.Empty);
	}

	internal static bool TryResolveProperty(string propertyName, out PositionTreePath treePath)
	{
		if (propertyInfoTable.TryGetValue(propertyName, out treePath))
		{
			return true;
		}
		treePath = PositionTreePath.Empty;
		return false;
	}

	internal static bool TryResolveColorItem(string propertyName, out ColorItem colorItem)
	{
		return colorItemTable.TryGetValue(propertyName, out colorItem);
	}

	internal static bool TryResolveVariationColorItem(string propertyName, out byte colorIndex)
	{
		return variationColorItemTable.TryGetValue(propertyName, out colorIndex);
	}

	internal static bool TryHandlePropertyForNoTheme(string propertyName, out ValueToken valueToken)
	{
		return noThemeValueTable.TryGetValue(propertyName, out valueToken);
	}

	internal static ValueToken ComputeThemedValue(VObject vobject, ITreePath treePath)
	{
		ThemeInfo themeInfo = ThemeInfo.Create(vobject);
		if (!themeInfo.Exists)
		{
			return RetrieveDefaultValueToken(vobject, treePath);
		}
		return ComputeThemedValue(vobject, themeInfo, treePath);
	}

	internal static ValueToken ComputeThemedValue(VObject vobject, ThemeInfo themeInfo, ITreePath treePath)
	{
		Entry entry = new VirtualEntry(vobject, new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.QuickStyleProperty.Position));
		byte b = (byte)entry.GetValueAtPosition(QuickStyle.VariationProperty.Position);
		VisibleColorVariation fixColorToBeVisible = VisibleColorVariation.None;
		MetaType coreMetaType = MetadataRegistry.GetCoreMetaType(VObject.MetaTypeId);
		MetaProperty metaProperty = coreMetaType.TryGetProperty(treePath[0]);
		checked
		{
			switch (metaProperty.Index)
			{
			case 1:
				coreMetaType = MetadataRegistry.GetCoreMetaType(VObjectCore.MetaTypeId);
				metaProperty = coreMetaType.TryGetProperty(treePath[1]);
				switch (metaProperty.Index)
				{
				case 2:
				{
					coreMetaType = MetadataRegistry.GetCoreMetaType(LineFormat.MetaTypeId);
					metaProperty = coreMetaType.TryGetProperty(treePath[2]);
					int index = metaProperty.Index;
					if (index == 1)
					{
						if ((b & 4) != 0)
						{
							fixColorToBeVisible = VisibleColorVariation.VisibleLine;
						}
						return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.LineMatrixProperty, QuickStyle.LineColorProperty, EffectScheme.LineEffectProperty, null, treePath[2], fixColorToBeVisible);
					}
					return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.LineMatrixProperty, QuickStyle.LineColorProperty, EffectScheme.LineEffectProperty, null, treePath[2]);
				}
				case 3:
					coreMetaType = MetadataRegistry.GetCoreMetaType(FillFormat.MetaTypeId);
					metaProperty = coreMetaType.TryGetProperty(treePath[2]);
					switch (metaProperty.Index)
					{
					case 3:
					case 5:
					case 8:
					case 10:
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
						return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.EffectsMatrixProperty, QuickStyle.ShadowColorProperty, EffectScheme.FillEffectProperty, null, treePath[2]);
					case 0:
						if ((b & 8) != 0)
						{
							fixColorToBeVisible = VisibleColorVariation.VisibleFill;
						}
						return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.FillMatrixProperty, QuickStyle.FillColorProperty, EffectScheme.FillEffectProperty, null, treePath[2], fixColorToBeVisible);
					default:
						return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.FillMatrixProperty, QuickStyle.FillColorProperty, EffectScheme.FillEffectProperty, null, treePath[2]);
					}
				case 26:
					coreMetaType = MetadataRegistry.GetCoreMetaType(Gradient.MetaTypeId);
					metaProperty = coreMetaType.TryGetProperty(treePath[2]);
					switch (metaProperty.Index)
					{
					case 0:
					case 1:
					case 4:
						return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.LineMatrixProperty, QuickStyle.LineColorProperty, EffectScheme.GradientEffectProperty, GradientEffect.GradientProperty, treePath[2]);
					default:
						return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.FillMatrixProperty, QuickStyle.FillColorProperty, EffectScheme.GradientEffectProperty, GradientEffect.GradientProperty, treePath[2]);
					}
				case 29:
					return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.EffectsMatrixProperty, QuickStyle.FillColorProperty, EffectScheme.BevelEffectProperty, null, treePath[2]);
				case 28:
					coreMetaType = MetadataRegistry.GetCoreMetaType(Effects.MetaTypeId);
					metaProperty = coreMetaType.TryGetProperty(treePath[2]);
					if (IsSketchCell(metaProperty.Index))
					{
						return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.LineMatrixProperty, QuickStyle.LineColorProperty, EffectScheme.OtherEffectProperty, null, treePath[2]);
					}
					return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.EffectsMatrixProperty, QuickStyle.FillColorProperty, EffectScheme.OtherEffectProperty, null, treePath[2]);
				default:
					return RetrieveDefaultValueToken(vobject, treePath);
				}
			case 248:
				return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.LineMatrixProperty, QuickStyle.LineColorProperty, EffectScheme.GradientEffectProperty, GradientEffect.LineGradientStopProperty.Index + ((Position)treePath[1]).Index, treePath[2]);
			case 249:
				return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.FillMatrixProperty, QuickStyle.FillColorProperty, EffectScheme.GradientEffectProperty, GradientEffect.FillGradientStopProperty.Index + ((Position)treePath[1]).Index, treePath[2]);
			case 3:
				coreMetaType = MetadataRegistry.GetCoreMetaType(CharacterFormat.MetaTypeId);
				metaProperty = coreMetaType.TryGetProperty(treePath[2]);
				switch (metaProperty.Index)
				{
				case 1:
					if ((b & 2) != 0)
					{
						fixColorToBeVisible = VisibleColorVariation.VisibleText;
					}
					return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.FontMatrixProperty, QuickStyle.FontColorProperty, EffectScheme.FontEffectProperty, null, treePath[2], fixColorToBeVisible);
				case 2:
					return ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.FontMatrixProperty, QuickStyle.FontColorProperty, EffectScheme.FontEffectProperty, null, treePath[2]);
				case 0:
					if (themeInfo.FontScheme == null)
					{
						return RetrieveDefaultValueToken(vobject, treePath);
					}
					return new TString(themeInfo.FontScheme.LatinFontName);
				case 51:
				case 52:
					if (themeInfo.FontScheme == null)
					{
						return RetrieveDefaultValueToken(vobject, treePath);
					}
					return ComputeThemedNonLatinFontValue(vobject, themeInfo.FontScheme);
				default:
					return RetrieveDefaultValueToken(vobject, treePath);
				}
			default:
				return RetrieveDefaultValueToken(vobject, treePath);
			}
		}
	}

	private static ValueToken ComputeThemedValue(VObject vobject, ITreePath treePath, ThemeInfo themeInfo, MetaProperty effectMatrixProperty, MetaProperty colorMatrixProperty, MetaProperty effectProperty, object entryId1, object entryId2, VisibleColorVariation fixColorToBeVisible = VisibleColorVariation.None)
	{
		if (!themeInfo.Exists)
		{
			return RetrieveDefaultValueToken(vobject, treePath);
		}
		Entry entry = new VirtualEntry(vobject, new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.QuickStyleProperty.Position));
		if (IsShape1D(entry, vobject))
		{
			MetaType coreMetaType = MetadataRegistry.GetCoreMetaType(LineFormat.MetaTypeId);
			MetaProperty metaProperty = coreMetaType.TryGetProperty(entryId2);
			if (metaProperty != null)
			{
				switch (metaProperty.Index)
				{
				case 4:
				case 5:
				case 6:
				case 8:
					return RetrieveDefaultValueToken(vobject, treePath);
				}
			}
		}
		EffectScheme effectSchemeByQuickStyle = GetEffectSchemeByQuickStyle(vobject, themeInfo, entry);
		if (effectSchemeByQuickStyle == null)
		{
			return RetrieveDefaultValueToken(vobject, treePath);
		}
		byte b = (byte)entry.GetValueAtPosition(effectMatrixProperty.Position);
		if (b >= VariationStyleScheme.VariationStyleIndexBegin)
		{
			b = GetMatrixFromVariationStyle(themeInfo, effectMatrixProperty, b, vobject);
		}
		Position position = new Position(effectProperty.Position.Group, b);
		ValueNode valueNode = effectSchemeByQuickStyle.RootEntry.ValueNode.GetValueAtPosition(position) as ValueNode;
		if (valueNode == null)
		{
			return RetrieveDefaultValueToken(vobject, treePath);
		}
		if (entryId1 != null)
		{
			valueNode = valueNode.GetValueById(entryId1) as ValueNode;
			if (valueNode == null)
			{
				return RetrieveDefaultValueToken(vobject, treePath);
			}
		}
		MetaProperty metaProperty2 = valueNode.GetMetaType().TryGetProperty(entryId2);
		if (metaProperty2 == null)
		{
			return RetrieveDefaultValueToken(vobject, treePath);
		}
		ValueToken valueToken = valueNode.PrimitiveGetValueToken(metaProperty2.Position);
		if (Entry.IsEmptyValue(valueToken))
		{
			return RetrieveDefaultValueToken(vobject, treePath);
		}
		if (metaProperty2.SystemType != typeof(Color))
		{
			return valueToken;
		}
		TColor tColor = ComputeThemedColorValue(vobject, effectMatrixProperty, colorMatrixProperty, themeInfo.ColorScheme, valueNode, metaProperty2, valueToken);
		if (fixColorToBeVisible != VisibleColorVariation.None)
		{
			tColor = GetVisibleColor(vobject, themeInfo, fixColorToBeVisible, tColor);
		}
		return tColor;
	}

	private static TColor GetVisibleColor(VObject vobject, ThemeInfo themeInfo, VisibleColorVariation fixColorToBeVisible, TColor colorToken)
	{
		TColor tColor = new TColor(themeInfo.ColorScheme.GetColor(ColorItem.Background, ColorScheme.FallBackColorItem));
		EntryContext context = new EntryContext(vobject);
		double value = TDouble.ValueFromToken(ColorHelper.HSLDiff(context, colorToken, tColor, HSLSelectors.Lum), context).Value;
		if (Math.Abs(value) < 40.0)
		{
			ITreePath treePath = new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.LineFormatProperty.Position, LineFormat.ColorProperty.Position);
			ValueToken valueToken = ComputeThemedValue(vobject, treePath, themeInfo, QuickStyle.LineMatrixProperty, QuickStyle.LineColorProperty, EffectScheme.LineEffectProperty, null, treePath[2]);
			ITreePath treePath2 = new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.FillFormatProperty.Position, FillFormat.ForegroundColorProperty.Position);
			ValueToken valueToken2 = ComputeThemedValue(vobject, treePath2, themeInfo, QuickStyle.EffectsMatrixProperty, QuickStyle.ShadowColorProperty, EffectScheme.FillEffectProperty, null, treePath2[2]);
			double value2 = TDouble.ValueFromToken(ColorHelper.GetHSL(context, tColor, HSLSelectors.Lum), context).Value;
			switch (fixColorToBeVisible)
			{
			case VisibleColorVariation.VisibleFill:
				colorToken = ((value2 > 175.0) ? GetDarkerColor(colorToken, (TColor)(object)valueToken, context) : GetLighterColor(colorToken, (TColor)(object)valueToken, context));
				break;
			case VisibleColorVariation.VisibleLine:
				colorToken = ((value2 > 175.0) ? GetDarkerColor(colorToken, (TColor)(object)valueToken2, context) : new TColor(Color.FromRgb(255, 255, 255)));
				break;
			case VisibleColorVariation.VisibleText:
				colorToken = ((value2 > 175.0) ? GetDarkerColor(GetDarkerColor(colorToken, (TColor)(object)valueToken2, context), (TColor)(object)valueToken, context) : new TColor(Color.FromRgb(255, 255, 255)));
				break;
			}
		}
		return colorToken;
	}

	private static TColor GetDarkerColor(TColor color1, TColor color2, EntryContext context)
	{
		if (!(TDouble.ValueFromToken(ColorHelper.HSLDiff(context, color1, color2, HSLSelectors.Lum), context).Value > 0.0))
		{
			return color1;
		}
		return color2;
	}

	private static TColor GetLighterColor(TColor color1, TColor color2, EntryContext context)
	{
		if (!(TDouble.ValueFromToken(ColorHelper.HSLDiff(context, color1, color2, HSLSelectors.Lum), context).Value > 0.0))
		{
			return color2;
		}
		return color1;
	}

	private static byte GetMatrixFromVariationStyle(ThemeInfo themeInfo, MetaProperty matrixProperty, byte matrix, VObject vobject)
	{
		ushort computedSchemeIndex = GetComputedSchemeIndex(ThemeProperties.VariationStyleIndexProperty.Position, vobject);
		byte index = checked((byte)(matrix - VariationStyleScheme.VariationStyleIndexBegin));
		VariationStyleScheme variationStyleScheme = themeInfo.ThemeScheme.GetVariationStyleScheme(computedSchemeIndex);
		if (variationStyleScheme == null)
		{
			return EffectScheme.FallbackEffectIndex;
		}
		VariationStyle variationStyle = variationStyleScheme.GetVariationStyle(index);
		if (variationStyle == null)
		{
			return EffectScheme.FallbackEffectIndex;
		}
		if (matrixProperty == QuickStyle.FillMatrixProperty)
		{
			return variationStyle.FillIndex;
		}
		if (matrixProperty == QuickStyle.LineMatrixProperty)
		{
			return variationStyle.LineIndex;
		}
		if (matrixProperty == QuickStyle.EffectsMatrixProperty)
		{
			return variationStyle.EffectIndex;
		}
		if (matrixProperty == QuickStyle.FontMatrixProperty)
		{
			return variationStyle.FontIndex;
		}
		return matrix;
	}

	private static TColor ComputeThemedColorValue(VObject vobject, MetaProperty effectMatrixProperty, MetaProperty colorMatrixProperty, ColorScheme colorScheme, ValueNode effectValueNode, MetaProperty cellProperty, ValueToken cellValueToken)
	{
		if (cellValueToken.TokenType != TokenType.Color)
		{
			return new TColor(Color.Empty);
		}
		TColor tColor = (TColor)(object)cellValueToken;
		Color color = Color.Empty;
		if (tColor.IsColorPlaceHolder())
		{
			Entry entry = new VirtualEntry(vobject, new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.QuickStyleProperty.Position));
			byte colorMatrix = (byte)entry.GetValueAtPosition(colorMatrixProperty.Position);
			color = ComputeThemeColorFromColorMatrix(vobject, colorScheme, colorMatrix);
		}
		else
		{
			if (!tColor.IsColorItem())
			{
				Color colorValue = tColor.GetColorValue();
				return new TColor(colorValue);
			}
			if (tColor.TryGetColorItem(out var colorItem))
			{
				color = colorScheme.GetColor(colorItem, Color.Empty);
			}
		}
		FormulaBase formula = ModifyColorFormulaForFillBkgnd(effectMatrixProperty, effectValueNode, cellProperty);
		return new TColor(ColorFormula.Evaluate(formula, color));
	}

	public static Color ComputeThemeColorFromColorMatrix(VObject vobject, ColorScheme colorScheme, byte colorMatrix)
	{
		Color color = Color.Empty;
		if (colorMatrix >= VariationColorScheme.VariationColorIndexBegin)
		{
			ushort computedSchemeIndex = GetComputedSchemeIndex(ThemeProperties.VariationColorIndexProperty.Position, vobject);
			VariationColorScheme variationColorScheme = colorScheme.GetVariationColorScheme(computedSchemeIndex);
			int num;
			checked
			{
				if (colorMatrix >= VariationColorScheme.VariationColor2IndexBegin)
				{
					num = colorMatrix - VariationColorScheme.VariationColor2IndexBegin;
				}
				else
				{
					if (variationColorScheme != null && variationColorScheme.IsMonotone)
					{
						colorMatrix = VariationColorScheme.VariationColorIndexBegin;
					}
					num = colorMatrix - VariationColorScheme.VariationColorIndexBegin;
				}
			}
			if (variationColorScheme == null || !variationColorScheme.TryGetColor(num, out color))
			{
				color = colorScheme.GetColor((ColorItem)checked((byte)(unchecked((int)ColorScheme.FallBackColorItem) + num)), ColorScheme.FallBackColorItem);
			}
		}
		else
		{
			ColorItem item = (ColorItem)colorMatrix;
			color = colorScheme.GetColor(item, ColorScheme.FallBackColorItem);
		}
		return color;
	}

	private static FormulaBase ModifyColorFormulaForFillBkgnd(MetaProperty matrixProperty, ValueNode valueNode, MetaProperty property)
	{
		FormulaBase formulaBase = valueNode.PrimitiveGetFormula(property.Position);
		if (matrixProperty == QuickStyle.FillMatrixProperty && property.Index == 1 && formulaBase == null)
		{
			formulaBase = new ColorFormula();
			ColorFormula.AppendMod(formulaBase.Buffer, ColorMod.LumOff, ColorFormula.backgndColorLumOff);
		}
		return formulaBase;
	}

	private static ValueToken ComputeThemedNonLatinFontValue(VObject vobject, FontScheme fontScheme)
	{
		CultureInfo cultureInfoForDocument = Helper.GetCultureInfoForDocument(new EntryContext(vobject));
		if (ThemeHelper.IsLanguageFarEast(cultureInfoForDocument) || ThemeHelper.IsLanguageComplexScript(cultureInfoForDocument))
		{
			ScriptTag scriptTag = ThemeHelper.CultureInfoToScriptTagID(cultureInfoForDocument);
			if (scriptTag != ScriptTag.INVALID && fontScheme.TryGetFontNameFromScriptTag(scriptTag, out var fontName))
			{
				return new TString(fontName);
			}
		}
		return new TString(fontScheme.LatinFontName);
	}

	public static ValueToken ComputeThemedGradientStopColor(VObject vobject, ITreePath treePath, Color inColor)
	{
		ThemeInfo themeInfo = ThemeInfo.Create(vobject);
		if (!themeInfo.Exists)
		{
			return new TColor(inColor);
		}
		Entry entry = new VirtualEntry(vobject, new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.QuickStyleProperty.Position));
		EffectScheme effectSchemeByQuickStyle = GetEffectSchemeByQuickStyle(vobject, themeInfo, entry);
		if (effectSchemeByQuickStyle == null)
		{
			return new TColor(inColor);
		}
		byte b = (byte)entry.GetValueAtPosition(QuickStyle.FillMatrixProperty.Position);
		if (b == 0)
		{
			return new TColor(inColor);
		}
		Position position = new Position(EffectScheme.GradientEffectProperty.Position.Group, b);
		if (!(effectSchemeByQuickStyle.RootEntry.ValueNode.GetValueAtPosition(position) is ValueNode node))
		{
			return new TColor(inColor);
		}
		object entryId = checked(GradientEffect.FillGradientStopProperty.Index + ((Position)treePath[1]).Index);
		if (!(node.GetValueById(entryId) is ValueNode valueNode))
		{
			return new TColor(inColor);
		}
		MetaProperty metaProperty = valueNode.GetMetaType().TryGetProperty(treePath[2]);
		if (metaProperty == null)
		{
			return new TColor(inColor);
		}
		FormulaBase formula = valueNode.PrimitiveGetFormula(metaProperty.Position);
		return new TColor(ColorFormula.Evaluate(formula, inColor));
	}

	public static EffectScheme GetEffectSchemeByQuickStyle(VObject vobject, ThemeInfo themeInfo, Entry quickStyleEntry)
	{
		switch ((QuickStyleTypeCode)quickStyleEntry.GetValueAtPosition(QuickStyle.TypeCodeProperty.Position))
		{
		case QuickStyleTypeCode.Shape2D:
			return themeInfo.EffectScheme;
		case QuickStyleTypeCode.Shape1D:
		case QuickStyleTypeCode.Connector:
			return themeInfo.ConnectorScheme;
		default:
			return (Helper.IsConnector(vobject) || Helper.Is1D(vobject)) ? themeInfo.ConnectorScheme : themeInfo.EffectScheme;
		}
	}

	public static bool IsShape1D(Entry quickStyleEntry, VObject vobject)
	{
		switch ((QuickStyleTypeCode)quickStyleEntry.GetValueAtPosition(QuickStyle.TypeCodeProperty.Position))
		{
		case QuickStyleTypeCode.Shape1D:
			return true;
		case QuickStyleTypeCode.Default:
			if (Helper.Is1D(vobject))
			{
				return !Helper.IsConnector(vobject);
			}
			return false;
		default:
			return false;
		}
	}

	public static ushort GetComputedColorSchemeIndex(Position indexPropertyPosition, VObject vobject, out FormulaBase schemeIndexFormula)
	{
		Entry entry = new VirtualEntry(vobject, new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.ThemePropsProperty.Position));
		ushort num = (ushort)entry.GetValueAtPosition(indexPropertyPosition);
		if (num == 65534)
		{
			VObject parent = vobject.Parent;
			while (parent.GetTypeCode() == VObject.TypeCode.Shape || parent.GetTypeCode() == VObject.TypeCode.Page)
			{
				Entry entry2 = new VirtualEntry(parent, new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.ThemePropsProperty.Position));
				ushort num2 = (ushort)entry2.GetValueAtPosition(indexPropertyPosition);
				if (num2 != 65534)
				{
					schemeIndexFormula = entry2.GetEntryAtPosition(indexPropertyPosition).Formula;
					return num2;
				}
				parent = parent.Parent;
			}
			schemeIndexFormula = null;
			return 0;
		}
		schemeIndexFormula = entry.GetEntryAtPosition(indexPropertyPosition).Formula;
		return num;
	}

	public static ushort GetComputedSchemeIndex(Position indexPropertyPosition, VObject vobject)
	{
		Entry entry = new VirtualEntry(vobject, new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.ThemePropsProperty.Position));
		ushort num = (ushort)entry.GetValueAtPosition(indexPropertyPosition);
		if (num == 65534)
		{
			VObject parent = vobject.Parent;
			while (parent.GetTypeCode() == VObject.TypeCode.Shape || parent.GetTypeCode() == VObject.TypeCode.Page)
			{
				Entry entry2 = new VirtualEntry(parent, new PositionTreePath(VObject.CoreProperty.Position, VObjectCore.ThemePropsProperty.Position));
				ushort num2 = (ushort)entry2.GetValueAtPosition(indexPropertyPosition);
				if (num2 != 65534)
				{
					return num2;
				}
				parent = parent.Parent;
			}
			return 0;
		}
		return num;
	}

	private static ValueToken RetrieveDefaultValueToken(VObject vobject, ITreePath treePath)
	{
		if (vobject.OwnerDocument.Styles.IdTable.TryGetItem(0L, out var item))
		{
			return item.RetrieveValueToken(treePath);
		}
		return vobject.GetMetaTree().RetrieveValueToken(treePath);
	}

	private static bool IsSketchCell(int propertyIndex)
	{
		if (propertyIndex >= 8)
		{
			return propertyIndex <= 13;
		}
		return false;
	}

	private static ColorScheme CreateNoThemeColorScheme()
	{
		Color[] colors = new Color[9]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(192, 80, 70),
			Color.FromRgb(157, 187, 97),
			Color.FromRgb(171, 154, 192),
			Color.FromRgb(75, 172, 198),
			Color.FromRgb(245, 157, 86),
			Color.FromRgb(255, 192, 0),
			Color.FromRgb(255, 255, 255)
		};
		return new ColorScheme("visThemeColorNoneCompat", colors);
	}

	private static Dictionary<string, ValueToken> CreateNoThemeValueTable()
	{
		Dictionary<string, ValueToken> dictionary = new Dictionary<string, ValueToken>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("TextColor", new TColor(Color.FromRgb(0, 0, 0)));
		dictionary.Add("FillColor", new TColor(Color.FromRgb(150, 175, 207)));
		dictionary.Add("FillColor2", new TColor(Color.FromRgb(191, 206, 225)));
		dictionary.Add("LineColor", new TColor(Color.FromRgb(31, 71, 125)));
		dictionary.Add("ConnectorColor", new TColor(Color.FromRgb(31, 71, 125)));
		dictionary.Add("ShadowColor", new TColor(Color.FromRgb(70, 70, 70)));
		dictionary.Add("ConnectorEnd2", new TByte(4));
		return dictionary;
	}

	private static Dictionary<string, ColorItem> InitializeColorItemTable()
	{
		Dictionary<string, ColorItem> dictionary = new Dictionary<string, ColorItem>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("Dark", ColorItem.Dark);
		dictionary.Add("Light", ColorItem.Light);
		dictionary.Add("AccentColor", ColorItem.Accent1);
		dictionary.Add("AccentColor2", ColorItem.Accent2);
		dictionary.Add("AccentColor3", ColorItem.Accent3);
		dictionary.Add("AccentColor4", ColorItem.Accent4);
		dictionary.Add("AccentColor5", ColorItem.Accent5);
		dictionary.Add("AccentColor6", ColorItem.Accent6);
		dictionary.Add("BackgroundColor", ColorItem.Background);
		return dictionary;
	}

	private static Dictionary<string, byte> InitializeVariationColorItemTable()
	{
		Dictionary<string, byte> dictionary = new Dictionary<string, byte>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("VariantColor1", VariationColorScheme.VariationColor2IndexBegin);
		checked
		{
			dictionary.Add("VariantColor2", (byte)(VariationColorScheme.VariationColor2IndexBegin + 1));
			dictionary.Add("VariantColor3", (byte)(VariationColorScheme.VariationColor2IndexBegin + 2));
			dictionary.Add("VariantColor4", (byte)(VariationColorScheme.VariationColor2IndexBegin + 3));
			dictionary.Add("VariantColor5", (byte)(VariationColorScheme.VariationColor2IndexBegin + 4));
			dictionary.Add("VariantColor6", (byte)(VariationColorScheme.VariationColor2IndexBegin + 5));
			dictionary.Add("VariantColor7", (byte)(VariationColorScheme.VariationColor2IndexBegin + 6));
			return dictionary;
		}
	}

	private static Dictionary<string, PositionTreePath> InitializePropertyInfoTable()
	{
		Dictionary<string, PositionTreePath> dictionary = new Dictionary<string, PositionTreePath>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("LinePattern", LineFormat.PatternProperty.ValuePath);
		dictionary.Add("LineWeight", LineFormat.WeightProperty.ValuePath);
		dictionary.Add("LineColor", LineFormat.ColorProperty.ValuePath);
		dictionary.Add("LineBegin", LineFormat.BeginArrowProperty.ValuePath);
		dictionary.Add("LineEnd", LineFormat.EndArrowProperty.ValuePath);
		dictionary.Add("LineColorTrans", LineFormat.ColorTransparencyProperty.ValuePath);
		dictionary.Add("LineCompoundType", LineFormat.CompoundTypeProperty.ValuePath);
		dictionary.Add("LineBeginSize", LineFormat.BeginArrowSizeProperty.ValuePath);
		dictionary.Add("LineEndSize", LineFormat.EndArrowSizeProperty.ValuePath);
		dictionary.Add("LineRounding", LineFormat.RoundingProperty.ValuePath);
		dictionary.Add("LineCap", LineFormat.LineCapProperty.ValuePath);
		dictionary.Add("ConnectorPattern", LineFormat.PatternProperty.ValuePath);
		dictionary.Add("ConnectorWeight", LineFormat.WeightProperty.ValuePath);
		dictionary.Add("ConnectorColor", LineFormat.ColorProperty.ValuePath);
		dictionary.Add("ConnectorCap", LineFormat.LineCapProperty.ValuePath);
		dictionary.Add("ConnectorBegin", LineFormat.BeginArrowProperty.ValuePath);
		dictionary.Add("ConnectorEnd", LineFormat.EndArrowProperty.ValuePath);
		dictionary.Add("ConnectorEnd2", LineFormat.EndArrowProperty.ValuePath);
		dictionary.Add("ConnectorTransparency", LineFormat.ColorTransparencyProperty.ValuePath);
		dictionary.Add("ConnectorCompoundType", LineFormat.CompoundTypeProperty.ValuePath);
		dictionary.Add("ConnectorBeginSize", LineFormat.BeginArrowSizeProperty.ValuePath);
		dictionary.Add("ConnectorEndSize", LineFormat.EndArrowSizeProperty.ValuePath);
		dictionary.Add("ConnectorRounding", LineFormat.RoundingProperty.ValuePath);
		dictionary.Add("FillColor", FillFormat.ForegroundColorProperty.ValuePath);
		dictionary.Add("FillColor2", FillFormat.BackgroundColorProperty.ValuePath);
		dictionary.Add("FillTransparency", FillFormat.ForegroundTransparencyProperty.ValuePath);
		dictionary.Add("FillTransparencyBkgnd", FillFormat.BackgroundTransparencyProperty.ValuePath);
		dictionary.Add("FillPattern", FillFormat.FillPatternProperty.ValuePath);
		dictionary.Add("ShadowType", FillFormat.ShadowTypeProperty.ValuePath);
		dictionary.Add("ShadowColor", FillFormat.ShadowColorProperty.ValuePath);
		dictionary.Add("ShadowPattern", FillFormat.ShadowPatternProperty.ValuePath);
		dictionary.Add("ShadowDirection", FillFormat.ShadowObliqueAngleProperty.ValuePath);
		dictionary.Add("ShadowTransparency", FillFormat.ShadowColorTransparencyProperty.ValuePath);
		dictionary.Add("ShadowMagnification", FillFormat.ShadowScaleProperty.ValuePath);
		dictionary.Add("ShadowBlur", FillFormat.ShadowBlurProperty.ValuePath);
		dictionary.Add("ShadowXOffset", FillFormat.ShadowOffsetXProperty.ValuePath);
		dictionary.Add("ShadowYOffset", FillFormat.ShadowOffsetYProperty.ValuePath);
		dictionary.Add("LineGradientEnabled", Gradient.LineGradientEnabledProperty.ValuePath);
		dictionary.Add("LineGradientDir", Gradient.LineGradientDirectionProperty.ValuePath);
		dictionary.Add("LineGradientAngle", Gradient.LineGradientAngleProperty.ValuePath);
		dictionary.Add("FillGradientEnabled", Gradient.FillGradientEnabledProperty.ValuePath);
		dictionary.Add("FillGradientDir", Gradient.FillGradientDirectionProperty.ValuePath);
		dictionary.Add("FillGradientAngle", Gradient.FillGradientAngleProperty.ValuePath);
		dictionary.Add("RotateGradientWithShape", Gradient.RotateGradientWithShapeProperty.ValuePath);
		dictionary.Add("UseGroupGradient", Gradient.UseGroupGradientProperty.ValuePath);
		dictionary.Add("BevelType", Bevel.TopTypeProperty.ValuePath);
		dictionary.Add("BevelWidth", Bevel.TopWidthProperty.ValuePath);
		dictionary.Add("BevelHeight", Bevel.TopHeightProperty.ValuePath);
		dictionary.Add("BevelMaterial", Bevel.MaterialTypeProperty.ValuePath);
		dictionary.Add("BevelLighting", Bevel.LightingTypeProperty.ValuePath);
		dictionary.Add("BevelLightingAngle", Bevel.LightingAngleProperty.ValuePath);
		dictionary.Add("BevelTopType", Bevel.TopTypeProperty.ValuePath);
		dictionary.Add("BevelTopWidth", Bevel.TopWidthProperty.ValuePath);
		dictionary.Add("BevelTopHeight", Bevel.TopHeightProperty.ValuePath);
		dictionary.Add("BevelContourColor", Bevel.ContourColorProperty.ValuePath);
		dictionary.Add("BevelContourSize", Bevel.ContourSizeProperty.ValuePath);
		dictionary.Add("ReflectionBlur", Effects.ReflectionBlurProperty.ValuePath);
		dictionary.Add("ReflectionDist", Effects.ReflectionDistanceProperty.ValuePath);
		dictionary.Add("ReflectionSize", Effects.ReflectionSizeProperty.ValuePath);
		dictionary.Add("ReflectionTrans", Effects.ReflectionTransparencyProperty.ValuePath);
		dictionary.Add("SoftEdgesSize", Effects.SoftEdgesSizeProperty.ValuePath);
		dictionary.Add("GlowSize", Effects.GlowSizeProperty.ValuePath);
		dictionary.Add("GlowColor", Effects.GlowColorProperty.ValuePath);
		dictionary.Add("GlowTransparency", Effects.GlowColorTransparencyProperty.ValuePath);
		dictionary.Add("SketchAmount", Effects.SketchAmountProperty.ValuePath);
		dictionary.Add("SketchEnabled", Effects.SketchEnabledProperty.ValuePath);
		dictionary.Add("SketchFillChange", Effects.SketchFillChangeProperty.ValuePath);
		dictionary.Add("SketchLineChange", Effects.SketchLineChangeProperty.ValuePath);
		dictionary.Add("SketchLineWeight", Effects.SketchLineWeightProperty.ValuePath);
		PositionTreePath value = new PositionTreePath(VObject.CharactersProperty.Position, CharacterFormatList.CharacterFormatProperty.CreatePosition(0), CharacterFormat.FontProperty.Position);
		dictionary.Add("LatinFont", value);
		value = new PositionTreePath(VObject.CharactersProperty.Position, CharacterFormatList.CharacterFormatProperty.CreatePosition(0), CharacterFormat.ColorProperty.Position);
		dictionary.Add("TextColor", value);
		value = new PositionTreePath(VObject.CharactersProperty.Position, CharacterFormatList.CharacterFormatProperty.CreatePosition(0), CharacterFormat.ComplexScriptFontProperty.Position);
		dictionary.Add("ComplexFont", value);
		value = new PositionTreePath(VObject.CharactersProperty.Position, CharacterFormatList.CharacterFormatProperty.CreatePosition(0), CharacterFormat.AsianFontProperty.Position);
		dictionary.Add("AsianFont", value);
		checked
		{
			for (int i = 0; i < 10; i++)
			{
				value = new PositionTreePath(VObject.FillGradientStopsProperty.Position, FillGradientStopList.GradientStopProperty.CreatePosition(i), GradientStop.ColorProperty.Position);
				string key = string.Format(CultureInfo.InvariantCulture, "FillStop{0}Color", new object[1] { i + 1 });
				dictionary.Add(key, value);
				value = new PositionTreePath(VObject.FillGradientStopsProperty.Position, FillGradientStopList.GradientStopProperty.CreatePosition(i), GradientStop.ColorTransparencyProperty.Position);
				key = string.Format(CultureInfo.InvariantCulture, "FillStop{0}Transparency", new object[1] { i + 1 });
				dictionary.Add(key, value);
				value = new PositionTreePath(VObject.FillGradientStopsProperty.Position, FillGradientStopList.GradientStopProperty.CreatePosition(i), GradientStop.PositionProperty.Position);
				key = string.Format(CultureInfo.InvariantCulture, "FillStop{0}Position", new object[1] { i + 1 });
				dictionary.Add(key, value);
			}
			for (int j = 0; j < 10; j++)
			{
				value = new PositionTreePath(VObject.LineGradientStopsProperty.Position, FillGradientStopList.GradientStopProperty.CreatePosition(j), GradientStop.ColorProperty.Position);
				string key = string.Format(CultureInfo.InvariantCulture, "LineStop{0}Color", new object[1] { j + 1 });
				dictionary.Add(key, value);
				value = new PositionTreePath(VObject.LineGradientStopsProperty.Position, FillGradientStopList.GradientStopProperty.CreatePosition(j), GradientStop.ColorTransparencyProperty.Position);
				key = string.Format(CultureInfo.InvariantCulture, "LineStop{0}Transparency", new object[1] { j + 1 });
				dictionary.Add(key, value);
				value = new PositionTreePath(VObject.LineGradientStopsProperty.Position, FillGradientStopList.GradientStopProperty.CreatePosition(j), GradientStop.PositionProperty.Position);
				key = string.Format(CultureInfo.InvariantCulture, "LineStop{0}Position", new object[1] { j + 1 });
				dictionary.Add(key, value);
			}
			return dictionary;
		}
	}
}
