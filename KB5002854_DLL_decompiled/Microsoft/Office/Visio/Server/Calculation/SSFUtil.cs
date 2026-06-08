using System;
using System.Text;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Server.TextServices;

namespace Microsoft.Office.Visio.Server.Calculation;

internal static class SSFUtil
{
	internal const char DtBoolVal = 'A';

	internal const char DtNumVal = 'B';

	internal const char DtUintVal = 'H';

	internal const char DtSintVal = 'I';

	internal const char DtLongVal = 'J';

	internal const char DtDwordVal = 'K';

	internal const char DtVstRef = 'S';

	internal const char DtTokRef = 'T';

	internal const char DtTokVal = 'V';

	internal const char DtVstVal = 'Z';

	internal const int GradientStopSizeStyle = 10;

	internal const double FuzzRad = 4.84813681109536E-06;

	private const double FuzzGen = 1E-09;

	private const double TextMaxWidth = 52.0;

	internal static bool IsFuzzyEqual(double num1, double num2)
	{
		return Helper.IsFuzzyEqual(num1, num2);
	}

	internal static bool IsFuzzyZero(double num, double fuzz)
	{
		return Math.Abs(num) < fuzz;
	}

	internal static int HSLtoRGBHelper(int m1, int m2, int hue)
	{
		int num;
		checked
		{
			if (hue > 240)
			{
				hue -= 240;
			}
			else if (hue < 0)
			{
				hue += 240;
			}
			num = ((hue < 40) ? (m1 + unchecked(checked((m2 - m1) * hue + 20) / 40)) : ((hue < 120) ? m2 : ((hue >= 160) ? m1 : (m1 + unchecked(checked((m2 - m1) * (160 - hue) + 20) / 40)))));
		}
		return checked(num * 255 + 120) / 240;
	}

	internal static Color HSLtoRGB(int hue, int sat, int lum)
	{
		if (hue > 240)
		{
			hue = 240;
		}
		int num = ((lum > 120) ? checked(lum + sat - unchecked(checked(lum * sat + 120) / 240)) : (checked(lum * (240 + sat) + 120) / 240));
		int m = checked(2 * lum - num);
		int red;
		int green;
		int blue;
		if (sat == 0)
		{
			red = (green = (blue = (checked(lum * 255 + 120) / 240) & 0xFF));
		}
		else
		{
			checked
			{
				red = HSLtoRGBHelper(m, num, hue + 80) & 0xFF;
				green = HSLtoRGBHelper(m, num, hue) & 0xFF;
				blue = HSLtoRGBHelper(m, num, hue - 80) & 0xFF;
			}
		}
		return Color.FromRgb(red, green, blue);
	}

	internal static FormulaToken ModifyHSL(EntryContext context, FormulaToken tokRGB, int delta, HSLSelectors hslsel)
	{
		int[] array = new int[3];
		Color color = TColor.ColorFromToken(tokRGB, context).Value;
		if (hslsel != HSLSelectors.Sat || color.R != color.G || color.G != color.B)
		{
			ColorHelper.RGBtoHSL(color.R, color.G, color.B, out array[0], out array[1], out array[2]);
			int num = 0;
			switch (hslsel)
			{
			case HSLSelectors.Lum:
				num = array[(int)hslsel];
				checked
				{
					num = ((delta < 0) ? (Math.Max(delta, unchecked(checked(delta * num) / 100)) + num) : (Math.Min(delta, unchecked(checked(delta * (240 - num)) / 100)) + num));
					break;
				}
			case HSLSelectors.Sat:
				num = array[(int)hslsel];
				num = checked(num + delta);
				break;
			}
			if (num < 0)
			{
				num = 0;
			}
			else if (num > 240)
			{
				num = 240;
			}
			array[(int)hslsel] = num;
			color = HSLtoRGB(array[0], array[1], array[2]);
		}
		return new TColor(color);
	}

	internal static FormulaToken MSOTintShadeHelper(EntryContext context, FormulaToken tokRGB, int delta, ColorAlgorithm algorithm)
	{
		Color value = TColor.ColorFromToken(tokRGB, context).Value;
		if (delta < 0)
		{
			switch (algorithm)
			{
			case ColorAlgorithm.MsoShade:
				algorithm = ColorAlgorithm.MsoTint;
				break;
			case ColorAlgorithm.MsoTint:
				algorithm = ColorAlgorithm.MsoShade;
				break;
			}
			delta = Math.Abs(delta);
		}
		return new TColor(algorithm switch
		{
			ColorAlgorithm.MsoTint => MsoTint(value, delta), 
			ColorAlgorithm.MsoShade => MsoShade(value, delta), 
			_ => Color.FromRgb(0, 0, 0), 
		});
	}

	internal static Color MsoTint(Color color, int percent)
	{
		return ColorHelper.MsoTint(color, percent);
	}

	internal static Color MsoShade(Color color, int percent)
	{
		return ColorHelper.MsoShade(color, percent);
	}

	internal static void MSOConvertRGBToHSL(Color color, out float hue, out float sat, out float lum)
	{
		ColorHelper.MsoConvertRgbToHsl(color, out hue, out sat, out lum);
	}

	internal static void MSOConvertFromHSLtoRGB(float hue, float sat, float lum, out Color color)
	{
		ColorHelper.MsoConvertFromHslToRgb(hue, sat, lum, out color);
	}

	internal static bool MSOIsEqual(float num1, float num2)
	{
		return MathHelper.MsoIsEqual(num1, num2);
	}

	internal static float MSORGBFromHue(float n1, float n2, float hue)
	{
		float result = n1;
		if (hue < 0f)
		{
			hue += 1f;
		}
		else if (hue > 1f)
		{
			hue -= 1f;
		}
		if (hue < 1f / 6f)
		{
			result = n1 + (n2 - n1) * hue * 6f;
		}
		else if (hue < 0.5f)
		{
			result = n2;
		}
		else if (hue < 2f / 3f)
		{
			result = n1 + (n2 - n1) * (2f / 3f - hue) * 6f;
		}
		return result;
	}

	internal static double NormalizeAngle360(double numIn)
	{
		double num = Math.PI * 2.0;
		double num2 = Math.IEEERemainder(numIn, num);
		if (num2 < 0.0)
		{
			num2 += num;
		}
		if (IsFuzzyEqual(num2, num))
		{
			num2 = 0.0;
		}
		return num2;
	}

	internal static double NormalizeAngle360PlusMinus(double numIn)
	{
		double num = Math.PI * 2.0;
		double num2 = numIn;
		if (numIn >= num || numIn <= num)
		{
			num2 = Math.IEEERemainder(numIn, num);
			if (IsFuzzyEqual(num2, num) || IsFuzzyEqual(num2, 0.0 - num))
			{
				num2 = 0.0;
			}
		}
		return num2;
	}

	internal static double BoundHelper(double numValue, BoundTypes typeBound, BoundRange[] ranges, int rangeCount, bool isAngle)
	{
		double num = numValue;
		int i;
		for (i = 0; i < rangeCount && (!(numValue >= ranges[i].NumMin) || !(numValue <= ranges[i].NumMax)); i = checked(i + 1))
		{
		}
		if (typeBound == BoundTypes.Inclusive && i == rangeCount)
		{
			num = GetInclusiveBoundValue(numValue, ranges, rangeCount, isAngle);
		}
		else if (typeBound == BoundTypes.Exclusive && i < rangeCount)
		{
			num = GetExclusiveBoundValue(numValue, ranges, rangeCount, num, i);
		}
		return num;
	}

	internal static FormulaToken CeilingFloor(EntryContext context, bool isCeiling, params FormulaToken[] args)
	{
		if (args.Length < 1 || args.Length > 2)
		{
			return null;
		}
		double num = 0.0;
		Result<INumericToken> result = Numeric.ValueFromToken(args[0], context);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			INumericToken value = result.Value;
			double numericValue = value.NumericValue;
			numericValue = UnitUtility.ConvertFromInternalUnits(numericValue, value.Unit);
			if (args.Length != 2 && 0 == 0)
			{
				num = ((!IsFuzzyEqual(numericValue, Math.Floor(numericValue)) && !IsFuzzyEqual(numericValue, Math.Ceiling(numericValue))) ? ((!(numericValue >= 0.0)) ? (isCeiling ? Math.Floor(numericValue) : Math.Ceiling(numericValue)) : (isCeiling ? Math.Ceiling(numericValue) : Math.Floor(numericValue))) : numericValue);
			}
			else
			{
				bool flag = numericValue < 0.0;
				double value2 = TDouble.ValueFromToken(args[1], context).Value;
				bool flag2 = value2 < 0.0;
				if (IsFuzzyEqual(numericValue, 0.0) || IsFuzzyEqual(value2, 0.0))
				{
					numericValue = 0.0;
				}
				else if (flag != flag2)
				{
					return ErrorToken.Num;
				}
				double num2 = 0.0;
				if (value2 != 0.0)
				{
					num2 = numericValue / value2;
				}
				double num3 = Math.Truncate(num2);
				bool flag3 = !IsFuzzyEqual(num2 - num3, 0.0);
				if (isCeiling && flag3)
				{
					num3 += 1.0;
				}
				num = num3 * value2;
			}
			num = UnitUtility.ConvertToInternalUnits(num, value.Unit);
			ValueToken valueToken = Numeric.Create(num, value.Unit);
			SetMultiDim(valueToken);
			return valueToken;
		}
		return ErrorToken.Value;
	}

	internal static bool TryGetCurrencyIdForOperators(FormulaToken arg0, FormulaToken arg1, out VisioCurrency currencyID)
	{
		currencyID = VisioCurrency.CYID_XXX;
		if (arg0.IsCurrency() && arg1.IsCurrency())
		{
			Currency currency = (Currency)(object)arg0;
			Currency currency2 = (Currency)(object)arg1;
			if (currency.CurrencyID != currency2.CurrencyID && currency.CurrencyID != VisioCurrency.CYID_XXX && currency2.CurrencyID != VisioCurrency.CYID_XXX)
			{
				return false;
			}
			if (currency.CurrencyID == VisioCurrency.CYID_XXX)
			{
				currencyID = currency2.CurrencyID;
			}
			else
			{
				currencyID = currency.CurrencyID;
			}
		}
		else if (arg0.IsCurrency())
		{
			currencyID = ((Currency)(object)arg0).CurrencyID;
		}
		else
		{
			currencyID = ((Currency)(object)arg1).CurrencyID;
		}
		return true;
	}

	internal static Unit GetSumUnitResult(FormulaToken token1, FormulaToken token2, bool isSubFunc)
	{
		Unit result = Unit.None;
		ValueToken valueToken = token1 as ValueToken;
		ValueToken valueToken2 = token2 as ValueToken;
		if (valueToken == null || valueToken2 == null)
		{
			return result;
		}
		if (isSubFunc)
		{
			if (valueToken.IsDateTime() && valueToken2.IsDateTime())
			{
				return new Unit(UnitCode.DurDFT);
			}
		}
		else
		{
			if (valueToken.IsDateTime())
			{
				return valueToken.Unit;
			}
			if (valueToken2.IsDateTime())
			{
				return valueToken2.Unit;
			}
		}
		if (valueToken2.IsUnitType())
		{
			result = valueToken2.Unit;
		}
		if (valueToken.IsUnitType() && (result.UnitCode == UnitCode.None || valueToken.Unit.UnitCode != UnitCode.NumDFT))
		{
			result = valueToken.Unit;
		}
		sbyte dimension = valueToken.Unit.Dimension;
		sbyte dimension2 = valueToken2.Unit.Dimension;
		result.Dimension = dimension;
		if (dimension == 0)
		{
			result.Dimension = dimension2;
		}
		else if (dimension2 == 0)
		{
			result.Dimension = dimension;
		}
		else if (dimension != dimension2)
		{
			result.Dimension = 1;
		}
		return result;
	}

	internal static bool TryGetMulUnitResult(FormulaToken token1, FormulaToken token2, bool isDiv, bool isAdjustDivUnits, out Unit newUnit)
	{
		newUnit = Unit.None;
		ValueToken valueToken = token1 as ValueToken;
		ValueToken valueToken2 = token2 as ValueToken;
		if (valueToken == null || valueToken2 == null)
		{
			return true;
		}
		if (valueToken.IsNumber())
		{
			newUnit = valueToken.Unit;
			if (isDiv)
			{
				return TryGetTypeAndDegreeForDivision(valueToken, valueToken2, ref newUnit, isAdjustDivUnits);
			}
			return TryGetTypeAndDegreeForMultiplication(valueToken, valueToken2, ref newUnit);
		}
		return true;
	}

	internal static ValueToken SetMultiDim(ValueToken tok)
	{
		if (tok == null)
		{
			return tok;
		}
		UnitCode unitCode = tok.Unit.UnitCode;
		if ((tok.Unit.UnitCode == UnitCode.UnitTypeFirst || tok.Unit.UnitCode == UnitCode.Hectare) && tok.Unit.Dimension != 2)
		{
			unitCode = UnitCode.NumDFT;
		}
		if (tok.Unit.Dimension == 0 || !tok.IsUnitType())
		{
			unitCode = UnitCode.None;
		}
		else if (tok.Unit.Dimension == 1)
		{
			if (!tok.IsNumber())
			{
				unitCode = UnitCode.None;
			}
		}
		else
		{
			switch (tok.Unit.UnitCode)
			{
			case UnitCode.FeetInches:
				unitCode = UnitCode.Feet;
				break;
			case UnitCode.AngDMS:
			case UnitCode.AngMin:
			case UnitCode.AngSec:
				unitCode = UnitCode.AngDD;
				break;
			case UnitCode.TypPP:
				unitCode = UnitCode.TypPI;
				break;
			case UnitCode.TypCD:
				unitCode = UnitCode.TypCI;
				break;
			}
		}
		return Numeric.Create(TDouble.ValueFromToken(tok, EntryContext.Empty).Value, new Unit(unitCode, tok.Unit.Dimension));
	}

	internal static Unit GetUnaryUnitResult(FormulaToken tok, EntryContext context)
	{
		if (tok == null)
		{
			return Unit.None;
		}
		if (tok.TokenType == TokenType.CellRef)
		{
			CellRefToken cellRefToken = (CellRefToken)tok;
			tok = cellRefToken.DerefToken(context);
		}
		if (tok != null || tok.IsUnitType())
		{
			ValueToken valueToken = (ValueToken)tok;
			return valueToken.Unit;
		}
		return Unit.None;
	}

	internal static FormulaToken GetIndexError(FormulaToken tokErr)
	{
		if (tokErr != null)
		{
			return tokErr;
		}
		return new TString(string.Empty);
	}

	internal static double GetExclusiveBoundValue(double numValue, BoundRange[] ranges, int rangeCount, double numResult, int indexMatch)
	{
		double numMin = ranges[indexMatch].NumMin;
		double numMax = ranges[indexMatch].NumMax;
		bool flag;
		do
		{
			flag = false;
			for (int i = 0; i < rangeCount; i = checked(i + 1))
			{
				if (numMin > ranges[i].NumMin && numMax < ranges[i].NumMax)
				{
					numMin = ranges[i].NumMin;
					numMax = ranges[i].NumMax;
					flag = true;
				}
				else if (numMin > ranges[i].NumMin && numMin < ranges[i].NumMax)
				{
					numMin = ranges[i].NumMin;
					flag = true;
				}
				else if (numMax > ranges[i].NumMin && numMax < ranges[i].NumMax)
				{
					numMax = ranges[i].NumMax;
					flag = true;
				}
			}
		}
		while (flag);
		numResult = ((!(numValue < numMin / 2.0 + numMax / 2.0)) ? numMax : numMin);
		return numResult;
	}

	internal static double GetInclusiveBoundValue(double numValue, BoundRange[] ranges, int rangeCount, bool isAngle)
	{
		bool flag = true;
		double num = 0.0;
		double num2 = 0.0;
		double result = numValue;
		for (int i = 0; i < rangeCount; i = checked(i + 1))
		{
			double num3 = Math.Abs(numValue - ranges[i].NumMin);
			double num4 = Math.Abs(numValue - ranges[i].NumMax);
			if (isAngle)
			{
				double num5 = Math.Abs(numValue - Math.PI * 2.0 - ranges[i].NumMin);
				double num6 = Math.Abs(numValue - Math.PI * 2.0 - ranges[i].NumMax);
				num3 = ((num3 < num5) ? num3 : num5);
				num4 = ((num4 < num6) ? num4 : num6);
			}
			if (flag || num3 < num || num4 < num)
			{
				flag = false;
				if (num3 < num4 || (IsFuzzyEqual(num3, num4) && numValue < ranges[i].NumMin))
				{
					num = num3;
					num2 = ranges[i].NumMin;
				}
				else
				{
					num = num4;
					num2 = ranges[i].NumMax;
				}
			}
		}
		if (!flag)
		{
			result = num2;
		}
		return result;
	}

	internal static bool TryGetTypeAndDegreeForMultiplication(ValueToken tok1, ValueToken tok2, ref Unit newUnit)
	{
		if (tok2.IsUnitType())
		{
			newUnit = tok2.Unit;
		}
		if (tok1.IsUnitType() && (newUnit.UnitCode == UnitCode.None || tok1.Unit.UnitCode != UnitCode.NumDFT))
		{
			newUnit = tok1.Unit;
		}
		if (tok1.Unit.UnitCode == UnitCode.Percent && tok2.Unit.UnitCode == UnitCode.Percent)
		{
			newUnit.Dimension = 1;
		}
		else if (tok1.Unit.UnitCode == UnitCode.Percent)
		{
			newUnit.Dimension = tok2.Unit.Dimension;
		}
		else if (tok2.Unit.UnitCode == UnitCode.Percent)
		{
			newUnit.Dimension = tok1.Unit.Dimension;
		}
		else
		{
			Result<sbyte> result = ConvertHelper.DoubleToSByte(checked(tok1.Unit.Dimension + tok2.Unit.Dimension));
			if (result.ErrorCode != ErrorCode.NoError)
			{
				return false;
			}
			newUnit.Dimension = result.Value;
		}
		return true;
	}

	internal static bool TryGetTypeAndDegreeForDivision(ValueToken tok1, ValueToken tok2, ref Unit newUnit, bool isAdjustDivUnit)
	{
		checked
		{
			if (!tok1.IsUnitType() && tok2.IsUnitType() && isAdjustDivUnit)
			{
				newUnit = tok2.Unit;
			}
			else if (tok1.IsUnitType() && !tok2.IsUnitType())
			{
				newUnit.Dimension = tok1.Unit.Dimension;
			}
			else if (tok1.Unit.UnitCode == UnitCode.Percent && tok2.Unit.UnitCode == UnitCode.Percent)
			{
				newUnit.Dimension = 1;
			}
			else if (tok1.Unit.UnitCode == UnitCode.Percent)
			{
				Result<sbyte> result = ConvertHelper.DoubleToSByte(-tok2.Unit.Dimension);
				if (result.ErrorCode != ErrorCode.NoError)
				{
					return false;
				}
				newUnit.Dimension = result.Value;
			}
			else if (tok2.Unit.UnitCode == UnitCode.Percent)
			{
				newUnit.Dimension = tok1.Unit.Dimension;
			}
			else
			{
				Result<sbyte> result2 = ConvertHelper.DoubleToSByte(tok1.Unit.Dimension - tok2.Unit.Dimension);
				if (result2.ErrorCode != ErrorCode.NoError)
				{
					return false;
				}
				newUnit.Dimension = result2.Value;
				newUnit.UnitCode = (tok1.IsUnitType() ? tok1.Unit.UnitCode : tok2.Unit.UnitCode);
			}
			return true;
		}
	}

	internal static Point LocalWCToLocalWC(Point srcPoint, VObject srcObj, VObject dstObj)
	{
		Matrix matrix = Helper.CalcTransformLocToPage(srcObj);
		Matrix matrix2 = Helper.CalcTransformLocToPage(dstObj);
		Point point = matrix.TransformPoint(srcPoint);
		return matrix2.InvertTransformPoint(point);
	}

	internal static double LocalAngleToLocalAngle(double srcAng, VObject srcObj, VObject dstObj)
	{
		Matrix matrix = Helper.CalcTransformLocToPage(srcObj);
		Matrix matrix2 = Helper.CalcTransformLocToPage(dstObj);
		Point point = new Point(0.0, 0.0);
		Point point2 = new Point(Math.Cos(srcAng), Math.Sin(srcAng));
		Point point3 = matrix.TransformPoint(point);
		Point point4 = matrix.TransformPoint(point2);
		Point point5 = matrix2.InvertTransformPoint(point3);
		Point point6 = matrix2.InvertTransformPoint(point4);
		return Math.Atan2(point6.Y - point5.Y, point6.X - point5.X);
	}

	internal static NameLanguage IntToNameLang(int lang)
	{
		return lang switch
		{
			0 => NameLanguage.NameLangLocal, 
			750 => NameLanguage.NameLangUniveral, 
			_ => NameLanguage.NameLangLocal, 
		};
	}

	internal static VObject GetVObjectFromTreeRef(VObject context, TreeRef treeRef)
	{
		if (treeRef.IsEmpty)
		{
			return context;
		}
		return (VObject)context.OwnerDocument.GetVObject(treeRef);
	}

	internal static bool ComputeTextWidthHeight(EntryContext context, FormulaToken[] args, bool isComputingWidth, ref float textWidth, ref float textHeight)
	{
		if (!(args[0] is CellRefToken cellRefToken))
		{
			return false;
		}
		VObject vObjectFromTreeRef = GetVObjectFromTreeRef(context.VObject, cellRefToken.OwnerPropertyRef.TreeRef);
		if (!(vObjectFromTreeRef is Shape shape))
		{
			return false;
		}
		if (!IsTheTextCellReference(cellRefToken, vObjectFromTreeRef))
		{
			return false;
		}
		if (!IsTextCached(shape, isComputingWidth))
		{
			if (shape.RichText == null || shape.RichText.TextEmpty)
			{
				double textWidth2 = 0.0;
				double textHeight2 = 0.0;
				SetTextWidthHeightForEmptyText(shape, out textWidth2, out textHeight2);
				textWidth = (float)textWidth2;
				textHeight = (float)textHeight2;
				return true;
			}
			SetTextWidthHeightFromTextService(context, args, shape, isComputingWidth);
		}
		if (shape.RichText != null)
		{
			textWidth = shape.RichText.TextWidth;
			textHeight = shape.RichText.TextHeight;
		}
		return true;
	}

	internal static bool IsTheTextCellReference(CellRefToken cellRefToken, VObject vobject)
	{
		PositionTreePath positionTreePath = new PositionTreePath(Shape.CoreProperty.Position, ShapeCore.EventsProperty.Position, Events.TheTextEventProperty.Position);
		MetaProperty metaProperty = PropertySheet.RetrieveProperty(vobject, cellRefToken.OwnerPropertyRef.TreePath);
		MetaProperty metaProperty2 = PropertySheet.RetrieveProperty(vobject, positionTreePath);
		if (metaProperty != null && metaProperty2 != null)
		{
			return metaProperty.Equals(metaProperty2);
		}
		return false;
	}

	internal static void ShapeTextDoDefaultCopy(StringBuilder result, char c)
	{
		if (Codepoint.IsCodepointValidForTextStream(c))
		{
			result.Append(c);
		}
	}

	internal static void CompactWhiteSpaces(string text, StringBuilder result)
	{
		bool flag = false;
		foreach (char c in text)
		{
			if (Codepoint.IsCodepointSpace(c) || c == '\t')
			{
				if (!flag)
				{
					result.Append(' ');
					flag = true;
				}
			}
			else
			{
				result.Append(c);
				flag = false;
			}
		}
	}

	private static void SetTextWidthHeightForEmptyText(Shape shape, out double textWidth, out double textHeight)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double lineSpacing = 0.0;
		double fontSize = 0.0;
		byte b = 0;
		PositionTreePath positionTreePath = new PositionTreePath(Shape.CoreProperty.Position, ShapeCore.TextBlockFormatProperty.Position);
		if (shape.RetrieveValue(positionTreePath) != null)
		{
			num = (double)shape.RetrieveValue(positionTreePath.Append(TextBlockFormat.LeftMarginProperty.Position));
			num2 = (double)shape.RetrieveValue(positionTreePath.Append(TextBlockFormat.RightMarginProperty.Position));
			num3 = (double)shape.RetrieveValue(positionTreePath.Append(TextBlockFormat.TopMarginProperty.Position));
			num4 = (double)shape.RetrieveValue(positionTreePath.Append(TextBlockFormat.BottomMarginProperty.Position));
			b = (byte)shape.RetrieveValue(positionTreePath.Append(TextBlockFormat.TextDirectionProperty.Position));
		}
		PositionTreePath positionTreePath2 = new PositionTreePath(Shape.ParagraphsProperty.Position, ParagraphFormatList.ParagraphFormatProperty.CreatePosition(0));
		if (shape.RetrieveValue(positionTreePath2) != null)
		{
			lineSpacing = (double)shape.RetrieveValue(positionTreePath2.Append(ParagraphFormat.LineSpacingProperty.Position));
		}
		PositionTreePath positionTreePath3 = new PositionTreePath(Shape.CharactersProperty.Position, CharacterFormatList.CharacterFormatProperty.CreatePosition(0));
		if (shape.RetrieveValue(positionTreePath3) != null)
		{
			fontSize = (double)shape.RetrieveValue(positionTreePath3.Append(CharacterFormat.SizeProperty.Position));
		}
		double lineSize = GetLineSize(lineSpacing, fontSize);
		if (b == 0)
		{
			textWidth = num + num2;
			textHeight = num3 + num4 + lineSize;
		}
		else
		{
			textWidth = num3 + num4;
			textHeight = num + num2 + lineSize;
		}
		double unScaleFactor = TextUnscaleFactor(shape);
		AdjustTextWidthHeight(unScaleFactor, 0.0, ref textWidth, ref textHeight);
	}

	private static double GetLineSize(double lineSpacing, double fontSize)
	{
		double num = 0.0;
		if (lineSpacing > 0.0)
		{
			return lineSpacing;
		}
		if (lineSpacing == 0.0)
		{
			return fontSize;
		}
		return -1.0 * lineSpacing * fontSize;
	}

	private static void SetTextWidthHeightFromTextService(EntryContext context, FormulaToken[] args, Shape shape, bool isComputingWidth)
	{
		PositionTreePath positionTreePath = new PositionTreePath(Shape.CoreProperty.Position, ShapeCore.TextBlockXFormProperty.Position);
		double num = TextUnscaleFactor(shape);
		double num3;
		double num2;
		if (args.Length > 1)
		{
			if (shape.RetrieveValue(positionTreePath) == null)
			{
				PositionTreePath positionTreePath2 = new PositionTreePath(Shape.CoreProperty.Position, ShapeCore.XFormProperty.Position);
				num2 = (double)shape.RetrieveValue(positionTreePath2.Append(XForm.WidthProperty.Position));
				num3 = (double)shape.RetrieveValue(positionTreePath2.Append(XForm.HeightProperty.Position));
			}
			else
			{
				num2 = (double)shape.RetrieveValue(positionTreePath.Append(TextBlockXForm.WidthProperty.Position));
				num3 = (double)shape.RetrieveValue(positionTreePath.Append(TextBlockXForm.HeightProperty.Position));
			}
			double value = TDouble.ValueFromToken(args[1], context).Value;
			value *= num;
			if (value > 52.0)
			{
				value = 52.0;
			}
			if (value < 0.0)
			{
				value = 0.0;
			}
			num2 = value;
		}
		else
		{
			num3 = double.PositiveInfinity;
			num2 = double.PositiveInfinity;
		}
		using Microsoft.Office.Visio.Server.TextServices.TextServices textServices = new Microsoft.Office.Visio.Server.TextServices.TextServices(shape);
		textServices.SetTextFrameHeight((float)num3);
		textServices.SetTextFrameWidth((float)num2);
		textServices.ComposeText(collectTextRuns: false, RecalcManager.ActivePage.ID);
		double textWidth = textServices.TextWidth;
		double textHeight = textServices.TextHeight;
		AdjustTextWidthHeight(num, 1E-09, ref textWidth, ref textHeight);
		SetTextCache(shape, textWidth, textHeight, isComputingWidth);
	}

	private static void AdjustTextWidthHeight(double unScaleFactor, double widthPadding, ref double textWidth, ref double textHeight)
	{
		if (!IsFuzzyZero(unScaleFactor, 1E-09))
		{
			if (!IsFuzzyZero(textWidth, 1E-09))
			{
				textWidth = textWidth / unScaleFactor + widthPadding;
			}
			else
			{
				textWidth = 0.0;
			}
			if (!IsFuzzyZero(textHeight, 1E-09))
			{
				textHeight /= unScaleFactor;
			}
			else
			{
				textHeight = 0.0;
			}
		}
	}

	private static bool IsTextCached(Shape shape, bool isComputingWidth)
	{
		if (!isComputingWidth)
		{
			return shape.RichText.TextHeightCached;
		}
		return shape.RichText.TextWidthCached;
	}

	private static void SetTextCache(Shape shape, double textWidth, double textHeight, bool isComputingWidth)
	{
		if (shape.RichText == null)
		{
			return;
		}
		if ((double)shape.RichText.TextWidth != textWidth || (double)shape.RichText.TextHeight != textHeight)
		{
			if (shape.Prototype is Shape shape2 && object.ReferenceEquals(shape.RichText, shape2.RichText))
			{
				shape.RichText = shape.RichText.Clone();
			}
			shape.RichText.TextWidth = (float)textWidth;
			shape.RichText.TextHeight = (float)textHeight;
		}
		if (IsShapeDataGraphic(shape))
		{
			if (isComputingWidth)
			{
				shape.RichText.TextWidthCached = true;
			}
			else
			{
				shape.RichText.TextHeightCached = true;
			}
		}
		else
		{
			shape.RichText.TextWidthCached = true;
			shape.RichText.TextHeightCached = true;
		}
	}

	private static bool IsShapeDataGraphic(Shape shape)
	{
		for (Shape shape2 = shape; shape2 != null; shape2 = shape2.Parent as Shape)
		{
			if (shape2.HasFlags(ValueTreeFlags.DataGraphic))
			{
				return true;
			}
		}
		return false;
	}

	private static double TextUnscaleFactor(Shape shape)
	{
		return Helper.GetDrawToPageScale(shape);
	}
}
