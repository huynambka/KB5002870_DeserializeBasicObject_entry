using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading;

namespace Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

internal class ShapeSheetFunctions
{
	internal enum BoundTypes
	{
		Inclusive,
		Exclusive,
		Disabled
	}

	internal enum HSLSelectors
	{
		Hue,
		Sat,
		Lum
	}

	internal enum ColorAlgorithm
	{
		MsoTint,
		MsoShade
	}

	internal struct BoundRange
	{
		internal double NumMin;

		internal double NumMax;
	}

	private const double FuzzGen = 1E-09;

	internal static bool IsFuzzyEqual(double num1, double num2)
	{
		if (num1 > num2)
		{
			return num1 - num2 <= 1E-09;
		}
		return num1 - num2 >= -1E-09;
	}

	internal static FormulaToken CeilingFloor(bool isCeiling, params FormulaToken[] args)
	{
		if (args.Length < 1 || args.Length > 2)
		{
			return null;
		}
		try
		{
			double num = 0.0;
			double tokenValueIU = args[0].AsDoubleMultiDim();
			tokenValueIU = FormulaToken.ConvertFromInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
			if (args.Length != 2 && 0 == 0)
			{
				num = ((!IsFuzzyEqual(tokenValueIU, Math.Floor(tokenValueIU)) && !IsFuzzyEqual(tokenValueIU, Math.Ceiling(tokenValueIU))) ? ((!(tokenValueIU >= 0.0)) ? (isCeiling ? Math.Floor(tokenValueIU) : Math.Ceiling(tokenValueIU)) : (isCeiling ? Math.Ceiling(tokenValueIU) : Math.Floor(tokenValueIU))) : tokenValueIU);
			}
			else
			{
				bool flag = tokenValueIU < 0.0;
				double num2 = args[1].ToDouble();
				bool flag2 = num2 < 0.0;
				if (IsFuzzyEqual(tokenValueIU, 0.0) || IsFuzzyEqual(num2, 0.0))
				{
					tokenValueIU = 0.0;
				}
				else if (flag != flag2)
				{
					return new FormulaToken(PTGErrs.Num);
				}
				double num3 = 0.0;
				if (num2 != 0.0)
				{
					num3 = tokenValueIU / num2;
				}
				double num4 = Math.Truncate(num3);
				bool flag3 = !IsFuzzyEqual(num3 - num4, 0.0);
				if (isCeiling && flag3)
				{
					num4 += 1.0;
				}
				num = num4 * num2;
			}
			num = FormulaToken.ConvertToInternalUnits(num, args[0].TokenType, args[0].Degree);
			FormulaToken formulaToken = new FormulaToken(args[0].TokenType, num);
			SetMultiDim(formulaToken);
			return formulaToken;
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal static void RGBtoHSL(int red, int green, int blue, out int hue, out int sat, out int lum)
	{
		int num = ((red > green && red > blue) ? red : ((green > blue) ? green : blue));
		int num2 = ((red < green && red < blue) ? red : ((green < blue) ? green : blue));
		lum = checked((num + num2) * 240 + 255) / 510;
		if (num == num2)
		{
			sat = 0;
			hue = 0;
			return;
		}
		int num3;
		int num4;
		checked
		{
			num3 = num - num2;
			num4 = num + num2;
		}
		if (lum <= 120)
		{
			sat = checked(num3 * 240 + unchecked(num4 / 2)) / num4;
		}
		else
		{
			sat = checked(num3 * 240 + unchecked(checked(510 - num4) / 2)) / checked(510 - num4);
		}
		checked
		{
			int num5;
			int num6;
			if (red == num)
			{
				num5 = green - blue;
				num6 = 0;
			}
			else if (green == num)
			{
				num5 = blue - red;
				num6 = 80;
			}
			else
			{
				num5 = red - green;
				num6 = 160;
			}
			int num7 = unchecked(num3 / 2);
			if (num7 != 0)
			{
				num7--;
			}
			if (num5 < 0)
			{
				num7 = -num7;
			}
			hue = num6 + unchecked(checked(num5 * 40 + num7) / num3);
			if (hue < 0)
			{
				hue += 240;
			}
			else if (hue >= 240)
			{
				hue -= 240;
			}
		}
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
		return Color.FromArgb(red, green, blue);
	}

	internal static Color MsoTint(Color color, int percent)
	{
		Color color2 = color;
		percent = Math.Max(0, Math.Min(percent, 100));
		switch (percent)
		{
		case 0:
			return color2;
		case 100:
			return Color.FromArgb(255, 255, 255);
		default:
		{
			percent = checked(100 - percent);
			MSOConvertRGBToHSL(color2, out var hue, out var sat, out var lum);
			lum *= (float)percent / 100f;
			lum += 1f - (float)percent / 100f;
			MSOConvertFromHSLtoRGB(hue, sat, lum, out color2);
			return color2;
		}
		}
	}

	internal static Color MsoShade(Color color, int percent)
	{
		Color color2 = color;
		percent = Math.Max(0, Math.Min(percent, 100));
		switch (percent)
		{
		case 0:
			return color2;
		case 100:
			return Color.FromArgb(0, 0, 0);
		default:
		{
			percent = checked(100 - percent);
			MSOConvertRGBToHSL(color2, out var hue, out var sat, out var lum);
			lum *= (float)percent / 100f;
			MSOConvertFromHSLtoRGB(hue, sat, lum, out color2);
			return color2;
		}
		}
	}

	internal static void MSOConvertRGBToHSL(Color color, out float hue, out float sat, out float lum)
	{
		float num = (float)(int)color.R / 255f;
		float num2 = (float)(int)color.G / 255f;
		float num3 = (float)(int)color.B / 255f;
		float num4 = Math.Max(Math.Max(num, num2), num3);
		float num5 = Math.Min(Math.Min(num, num2), num3);
		lum = (num4 + num5) / 2f;
		if (MSOIsEqual(num4, num5))
		{
			sat = 0f;
			hue = -1f;
			return;
		}
		float num6 = num4 - num5;
		float num7 = num4 + num5;
		if (lum <= 0.5f)
		{
			sat = num6 / num7;
		}
		else
		{
			sat = num6 / (2f - num7);
		}
		float num8 = (num4 - num) * (1f / 6f) / num6;
		float num9 = (num4 - num2) * (1f / 6f) / num6;
		float num10 = (num4 - num3) * (1f / 6f) / num6;
		if (MSOIsEqual(num, num4))
		{
			hue = num10 - num9;
		}
		else if (MSOIsEqual(num2, num4))
		{
			hue = 1f / 3f + num8 - num10;
		}
		else
		{
			hue = 2f / 3f + num9 - num8;
		}
		if (hue < 0f)
		{
			hue += 1f;
		}
		else if (hue > 1f)
		{
			hue -= 1f;
		}
	}

	internal static void MSOConvertFromHSLtoRGB(float hue, float sat, float lum, out Color color)
	{
		float num;
		float num2;
		float num3;
		if (sat == 0f)
		{
			num = (num2 = (num3 = lum));
		}
		else
		{
			float num4 = ((!(lum <= 0.5f)) ? (lum + sat - lum * sat) : (lum * (1f + sat)));
			float n = 2f * lum - num4;
			num = MSORGBFromHue(n, num4, hue + 1f / 3f);
			num2 = MSORGBFromHue(n, num4, hue);
			num3 = MSORGBFromHue(n, num4, hue - 1f / 3f);
		}
		color = checked(Color.FromArgb((int)(num * 255f), (int)(num2 * 255f), (int)(num3 * 255f)));
	}

	internal static bool MSOIsEqual(float num1, float num2)
	{
		return (double)Math.Abs(num1 - num2) < 2.384185791015625E-07;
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

	internal static FormulaToken GetHSL(VGSPage vgsPage, FormulaToken tokRGB, HSLSelectors hslsel)
	{
		PublishedDiagram publishedDiagram = vgsPage?.PublishedDiagram;
		tokRGB.ConvertToRGBValue(publishedDiagram);
		Color color = Color.FromArgb(tokRGB.ToInt());
		RGBtoHSL(color.R, color.G, color.B, out var hue, out var sat, out var lum);
		return new FormulaToken(PTGType.ptgInt, hslsel switch
		{
			HSLSelectors.Hue => hue, 
			HSLSelectors.Sat => sat, 
			_ => lum, 
		});
	}

	internal static FormulaToken ModifyHSL(VGSPage vgsPage, FormulaToken tokRGB, int delta, HSLSelectors hslsel)
	{
		PublishedDiagram publishedDiagram = vgsPage?.PublishedDiagram;
		tokRGB.ConvertToRGBValue(publishedDiagram);
		int[] array = new int[3];
		Color color = Color.FromArgb(tokRGB.ToInt());
		if (hslsel != HSLSelectors.Sat || color.R != color.G || color.G != color.B)
		{
			RGBtoHSL(color.R, color.G, color.B, out array[0], out array[1], out array[2]);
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
		return new FormulaToken(PTGType.ptgColorRGB, color.ToArgb());
	}

	internal static FormulaToken HSLDiff(VGSPage vgsPage, FormulaToken tokRGB1, FormulaToken tokRGB2, HSLSelectors hslsel)
	{
		PublishedDiagram publishedDiagram = vgsPage?.PublishedDiagram;
		tokRGB1.ConvertToRGBValue(publishedDiagram);
		tokRGB2.ConvertToRGBValue(publishedDiagram);
		int[] array = new int[3];
		int[] array2 = new int[3];
		Color color = Color.FromArgb(tokRGB1.ToInt());
		Color color2 = Color.FromArgb(tokRGB2.ToInt());
		RGBtoHSL(color.R, color.G, color.B, out array[0], out array[1], out array[2]);
		RGBtoHSL(color2.R, color2.G, color2.B, out array2[0], out array2[1], out array2[2]);
		checked
		{
			return new FormulaToken(PTGType.TOKCONSTFIRST, array[unchecked((int)hslsel)] - array2[unchecked((int)hslsel)]);
		}
	}

	internal static FormulaToken MSOTintShadeHelper(VGSPage vgsPage, FormulaToken tokRGB, int delta, ColorAlgorithm algorithm)
	{
		PublishedDiagram publishedDiagram = vgsPage?.PublishedDiagram;
		tokRGB.ConvertToRGBValue(publishedDiagram);
		Color color = Color.FromArgb(tokRGB.ToInt());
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
		return new FormulaToken(PTGType.ptgColorRGB, (algorithm switch
		{
			ColorAlgorithm.MsoTint => MsoTint(color, delta), 
			ColorAlgorithm.MsoShade => MsoShade(color, delta), 
			_ => Color.FromArgb(0, 0, 0), 
		}).ToArgb());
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

	internal static void SetMultiDim(FormulaToken tok)
	{
		PTGType tokenType = tok.TokenType;
		if ((tok.TokenType == PTGType.TOKUTYPEFIRST || tok.TokenType == PTGType.ptgHectare) && tok.Degree != 2)
		{
			tokenType = PTGType.ptgNumDFT;
		}
		if (tok.Degree == 0 || !tok.IsUType())
		{
			tokenType = PTGType.TOKCONSTFIRST;
		}
		else if (tok.Degree == 1)
		{
			if (!tok.IsNum())
			{
				tokenType = PTGType.TOKCONSTFIRST;
			}
		}
		else
		{
			switch (tok.TokenType)
			{
			case PTGType.ptgNumFI:
				tokenType = PTGType.ptgNumF;
				break;
			case PTGType.ptgAngDMS:
			case PTGType.ptgAngMin:
			case PTGType.ptgAngSec:
				tokenType = PTGType.ptgAngDD;
				break;
			case PTGType.ptgTypPP:
				tokenType = PTGType.ptgTypPI;
				break;
			case PTGType.ptgTypCD:
				tokenType = PTGType.ptgTypCI;
				break;
			}
		}
		tok.TokenType = tokenType;
	}

	internal static PTGType GetSumUnitResult(FormulaToken tok1, FormulaToken tok2, bool isSubFunc, out int newDegree)
	{
		PTGType pTGType = PTGType.TOKCONSTFIRST;
		newDegree = 1;
		if (tok1 == null || tok2 == null)
		{
			return PTGType.None;
		}
		if (tok1.IsCY())
		{
			return tok1.TokenType;
		}
		if (tok2.IsCY())
		{
			return tok2.TokenType;
		}
		if (isSubFunc)
		{
			if (tok1.IsDateTime() && tok2.IsDateTime())
			{
				return PTGType.TOKDURFIRST;
			}
		}
		else
		{
			if (tok1.IsDateTime())
			{
				return tok1.TokenType;
			}
			if (tok2.IsDateTime())
			{
				return tok2.TokenType;
			}
		}
		if (tok2.IsUType())
		{
			pTGType = tok2.TokenType;
		}
		if (tok1.IsUType() && (pTGType == PTGType.TOKCONSTFIRST || tok1.TokenType != PTGType.ptgNumDFT))
		{
			pTGType = tok1.TokenType;
		}
		int multiDimDegree = tok1.GetMultiDimDegree();
		int multiDimDegree2 = tok2.GetMultiDimDegree();
		newDegree = multiDimDegree;
		if (multiDimDegree == 0)
		{
			newDegree = multiDimDegree2;
		}
		else if (multiDimDegree2 == 0)
		{
			newDegree = multiDimDegree;
		}
		else if (multiDimDegree != multiDimDegree2)
		{
			newDegree = 1;
		}
		return pTGType;
	}

	internal static PTGType GetMulUnitResult(FormulaToken tok1, FormulaToken tok2, bool isDiv, out int newDegree)
	{
		PTGType newType = PTGType.TOKCONSTFIRST;
		newDegree = 1;
		if (tok1 == null || tok2 == null)
		{
			return PTGType.None;
		}
		if (tok1.IsCY())
		{
			return tok1.TokenType;
		}
		if (tok2.IsCY())
		{
			return tok2.TokenType;
		}
		if (tok1.IsNum())
		{
			newType = tok1.TokenType;
			if (isDiv)
			{
				GetTypeAndDegreeForDivision(tok1, tok2, ref newDegree, ref newType);
			}
			else
			{
				GetTypeAndDegreeForMultiplication(tok1, tok2, ref newDegree, ref newType);
			}
			if (!FormulaToken.IsDegreeValid(newDegree))
			{
				newDegree = 1;
			}
		}
		return newType;
	}

	internal static PTGType GetUnaryUnitResult(FormulaToken tok)
	{
		if (tok == null || !tok.IsNum())
		{
			return PTGType.TOKCONSTFIRST;
		}
		return tok.TokenType;
	}

	internal static FormulaToken GetIndexError(FormulaToken tokErr)
	{
		if (tokErr != null)
		{
			return tokErr;
		}
		return new FormulaToken("");
	}

	internal FormulaToken NoOp(params FormulaToken[] args)
	{
		return new FormulaToken(PTGType.ptgNOP, 0);
	}

	internal FormulaToken NA(params FormulaToken[] args)
	{
		return new FormulaToken(PTGErrs.NA);
	}

	internal FormulaToken IsErr(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		FormulaToken formulaToken = args[0];
		bool flag = formulaToken.IsError() && (PTGErrs)formulaToken.TokenValue != PTGErrs.NA;
		return new FormulaToken(PTGType.NOUNIT_CONST_FIRST, flag);
	}

	internal FormulaToken IsErrNA(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		FormulaToken formulaToken = args[0];
		bool flag = formulaToken.IsError() && (PTGErrs)formulaToken.TokenValue == PTGErrs.NA;
		return new FormulaToken(PTGType.NOUNIT_CONST_FIRST, flag);
	}

	internal FormulaToken IsError(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		FormulaToken formulaToken = args[0];
		return new FormulaToken(PTGType.NOUNIT_CONST_FIRST, formulaToken.IsError());
	}

	internal FormulaToken IsErrValue(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		FormulaToken formulaToken = args[0];
		bool flag = formulaToken.IsError() && (PTGErrs)formulaToken.TokenValue == PTGErrs.Value;
		return new FormulaToken(PTGType.NOUNIT_CONST_FIRST, flag);
	}

	internal FormulaToken Add(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		double value;
		try
		{
			value = args[0].AsDoubleMultiDim() + args[1].AsDoubleMultiDim();
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		int newDegree;
		PTGType sumUnitResult = GetSumUnitResult(args[0], args[1], isSubFunc: false, out newDegree);
		FormulaToken formulaToken = new FormulaToken(sumUnitResult, value, newDegree);
		if (formulaToken.TokenType != PTGType.ptgCy)
		{
			SetMultiDim(formulaToken);
		}
		return formulaToken;
	}

	internal FormulaToken Sub(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		double value;
		try
		{
			value = args[0].AsDoubleMultiDim() - args[1].AsDoubleMultiDim();
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		int newDegree;
		PTGType sumUnitResult = GetSumUnitResult(args[0], args[1], isSubFunc: true, out newDegree);
		FormulaToken formulaToken = new FormulaToken(sumUnitResult, value, newDegree);
		if (formulaToken.TokenType != PTGType.ptgCy)
		{
			SetMultiDim(formulaToken);
		}
		return formulaToken;
	}

	internal FormulaToken Mul(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		double value;
		try
		{
			value = args[0].AsDoubleMultiDim() * args[1].AsDoubleMultiDim();
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		int newDegree;
		PTGType mulUnitResult = GetMulUnitResult(args[0], args[1], isDiv: false, out newDegree);
		FormulaToken formulaToken = new FormulaToken(mulUnitResult, value, newDegree);
		SetMultiDim(formulaToken);
		return formulaToken;
	}

	internal FormulaToken Div(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		FormulaToken formulaToken = args[0];
		FormulaToken formulaToken2 = args[1];
		if (formulaToken == null || formulaToken2 == null)
		{
			return null;
		}
		double num;
		double num2;
		try
		{
			num = formulaToken.AsDoubleMultiDim();
			num2 = formulaToken2.AsDoubleMultiDim();
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		if (num2 == 0.0)
		{
			return new FormulaToken(PTGErrs.Div0);
		}
		int newDegree;
		PTGType mulUnitResult = GetMulUnitResult(formulaToken, formulaToken2, isDiv: true, out newDegree);
		double num3 = 0.0;
		if (!formulaToken.IsUType() && formulaToken2.IsUType() && FormulaToken.AdjustDivisionUnits)
		{
			formulaToken.TokenValue = FormulaToken.ConvertToInternalUnits(num, formulaToken2.TokenType, formulaToken2.Degree);
			num3 = FormulaToken.ConvertToInternalUnits(num / num2, formulaToken2.TokenType, formulaToken2.Degree);
		}
		else
		{
			num3 = num / num2;
		}
		FormulaToken formulaToken3 = new FormulaToken(mulUnitResult, num3, newDegree);
		SetMultiDim(formulaToken3);
		return formulaToken3;
	}

	internal FormulaToken UPlus(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		return new FormulaToken(GetUnaryUnitResult(args[0]), args[0].ToDouble());
	}

	internal FormulaToken UMinus(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		return new FormulaToken(GetUnaryUnitResult(args[0]), 0.0 - args[0].ToDouble());
	}

	internal FormulaToken Percent(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		return new FormulaToken(PTGType.ptgNumPct, args[0].ToDouble() / 100.0);
	}

	internal FormulaToken BitAnd(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		uint num = args[0].ToUInt();
		uint num2 = args[1].ToUInt();
		FormulaToken formulaToken = new FormulaToken(PTGType.ptgInt, num & num2);
		formulaToken.ConvertToUnsignedInt();
		return formulaToken;
	}

	internal FormulaToken BitOr(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		uint num = args[0].ToUInt();
		uint num2 = args[1].ToUInt();
		FormulaToken formulaToken = new FormulaToken(PTGType.ptgInt, num | num2);
		formulaToken.ConvertToUnsignedInt();
		return formulaToken;
	}

	internal FormulaToken BitXor(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		uint num = args[0].ToUInt();
		uint num2 = args[1].ToUInt();
		FormulaToken formulaToken = new FormulaToken(PTGType.ptgInt, num ^ num2);
		formulaToken.ConvertToUnsignedInt();
		return formulaToken;
	}

	internal FormulaToken BitNot(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		uint num = args[0].ToUInt();
		FormulaToken formulaToken = new FormulaToken(PTGType.ptgInt, ~num);
		formulaToken.ConvertToUnsignedInt();
		return formulaToken;
	}

	internal FormulaToken Cos(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double d;
		try
		{
			d = ((!args[0].IsAngle()) ? args[0].ToDouble() : FormulaToken.ConvertValue(args[0], PTGTypeUnitsFormatting.ptgAngRad, 1));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		double num = Math.Cos(d);
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken CosH(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double num = Math.Cosh(args[0].ToDouble());
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken Sin(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double a;
		try
		{
			a = ((!args[0].IsAngle()) ? args[0].ToDouble() : FormulaToken.ConvertValue(args[0], PTGTypeUnitsFormatting.ptgAngRad, 1));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		double num = Math.Sin(a);
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken ATan(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			double d = args[0].ToDouble();
			return new FormulaToken(PTGType.TOKANGLEFIRST, Math.Atan(d));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken SinH(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double num = Math.Sinh(args[0].ToDouble());
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken Tan(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double a;
		try
		{
			a = ((!args[0].IsAngle()) ? args[0].ToDouble() : FormulaToken.ConvertValue(args[0], PTGTypeUnitsFormatting.ptgAngRad, 1));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		double num = Math.Tan(a);
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken TanH(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double num = Math.Tanh(args[0].ToDouble());
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken Ln(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double num;
		try
		{
			num = args[0].ToDouble();
			if (num <= 0.0)
			{
				return new FormulaToken(PTGErrs.Num);
			}
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		double value = Math.Log(num);
		return new FormulaToken(args[0].TokenType, value, args[0].Degree);
	}

	internal FormulaToken Log10(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double num;
		try
		{
			num = args[0].ToDouble();
			if (num <= 0.0)
			{
				return new FormulaToken(PTGErrs.Num);
			}
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		double value = Math.Log10(num);
		return new FormulaToken(args[0].TokenType, value, args[0].Degree);
	}

	internal FormulaToken Rand(params FormulaToken[] args)
	{
		if (args.Length != 0)
		{
			return null;
		}
		Random random = new Random();
		double num = random.NextDouble();
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken TextHeight(VGSPage vgsPage, XAMLUpdater xamlUpdater, params FormulaToken[] args)
	{
		if (args.Length != 4)
		{
			return null;
		}
		string text = args[2].ToStringVal();
		double num = args[3].ToDouble();
		xamlUpdater.UpdateTextValue(vgsPage.PublishedDiagram.VGSApp.DocCulture.LCID, text, null);
		if (vgsPage != null && vgsPage.TxtTransformCache.TryGetValue(text, out var value))
		{
			num = value.Height;
		}
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken TextWidth(VGSPage vgsPage, XAMLUpdater xamlUpdater, params FormulaToken[] args)
	{
		if (args.Length != 4)
		{
			return null;
		}
		string text = args[2].ToStringVal();
		double num = args[3].ToDouble();
		xamlUpdater.UpdateTextValue(vgsPage.PublishedDiagram.VGSApp.DocCulture.LCID, text, 1000.0);
		if (vgsPage != null && vgsPage.TxtTransformCache.TryGetValue(text, out var value))
		{
			num = value.RenderedWidth;
		}
		return new FormulaToken(PTGType.TOKCONSTFIRST, num);
	}

	internal FormulaToken Date(params FormulaToken[] args)
	{
		if (args.Length != 3)
		{
			return null;
		}
		checked
		{
			try
			{
				int num = args[0].ToInt() & 0xFFFF;
				int num2 = args[1].ToInt();
				int num3 = args[2].ToInt();
				int num4 = 0;
				if (num < 30)
				{
					num += 2000;
				}
				else if (num < 100)
				{
					num += 1900;
				}
				if (num2 < 1)
				{
					num += unchecked(checked(num2 - 12) / 12);
					num2 = 12 + unchecked(num2 % 12);
				}
				else if (num2 > 12)
				{
					num += unchecked(checked(num2 - 1) / 12);
					num2 = 1 + unchecked(checked(num2 - 1) % 12);
				}
				if (num3 < 1 || num3 > DateTime.DaysInMonth(num, num2))
				{
					num4 = num3 - 1;
					num3 = 1;
				}
				if (num < 1899 || (num == 1900 && num2 < 12) || num2 < 1 || num2 > 12 || num3 < 1 || num3 > 31)
				{
					return new FormulaToken(PTGErrs.Num);
				}
				return new FormulaToken(PTGType.ptgDate, new DateTime(num, num2, num3).ToOADate() + (double)num4);
			}
			catch (FormulaTokenException)
			{
				return new FormulaToken(PTGErrs.Value);
			}
		}
	}

	internal FormulaToken Time(params FormulaToken[] args)
	{
		if (args.Length != 3)
		{
			return null;
		}
		try
		{
			int num = args[0].ToInt() & 0xFFFF;
			int num2 = args[1].ToInt() & 0xFFFF;
			int num3 = args[2].ToInt() & 0xFFFF;
			num3 = checked(num3 + (num2 * 60 + num * 3600));
			num3 %= 86400;
			return new FormulaToken(PTGType.ptgDate, (double)num3 / 86400.0);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Round(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		try
		{
			double tokenValueIU = args[0].ToDouble();
			tokenValueIU = FormulaToken.ConvertFromInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
			int num = args[1].ToInt();
			bool flag = tokenValueIU < 0.0;
			if (num > 15 || num < -308)
			{
				tokenValueIU = FormulaToken.ConvertToInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
				return new FormulaToken(args[0].TokenType, tokenValueIU, args[0].Degree);
			}
			double num2 = Math.Pow(10.0, num);
			if (IsFuzzyEqual(num2, 0.0))
			{
				return args[0];
			}
			if (flag)
			{
				tokenValueIU = 0.0 - tokenValueIU;
			}
			tokenValueIU *= num2;
			tokenValueIU += 0.5;
			tokenValueIU = Math.Truncate(tokenValueIU);
			tokenValueIU /= num2;
			if (flag)
			{
				tokenValueIU = 0.0 - tokenValueIU;
			}
			double tokenValue = tokenValueIU;
			tokenValue = FormulaToken.ConvertToInternalUnits(tokenValue, args[0].TokenType, args[0].Degree);
			return new FormulaToken(args[0].TokenType, tokenValue, args[0].Degree);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Trunc(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		try
		{
			double tokenValueIU = args[0].ToDouble();
			tokenValueIU = FormulaToken.ConvertFromInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
			int num = args[1].ToInt();
			double num2 = 0.0;
			bool flag = tokenValueIU < 0.0;
			if (num > 15 || num < -308)
			{
				tokenValueIU = FormulaToken.ConvertToInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
				return new FormulaToken(args[0].TokenType, tokenValueIU, args[0].Degree);
			}
			if (flag)
			{
				tokenValueIU = 0.0 - tokenValueIU;
			}
			double num3 = Math.Pow(10.0, num);
			if (IsFuzzyEqual(num3, 0.0))
			{
				return args[0];
			}
			if (num == 0)
			{
				num2 = Math.Truncate(tokenValueIU);
			}
			else if (num > 0)
			{
				double num4 = Math.Pow(10.0, num);
				tokenValueIU *= num4;
				tokenValueIU = Math.Truncate(tokenValueIU);
				tokenValueIU /= num4;
				num2 = tokenValueIU;
			}
			else if (num < 0)
			{
				double num5 = Math.Pow(10.0, checked(-num));
				tokenValueIU /= num5;
				tokenValueIU = Math.Truncate(tokenValueIU);
				tokenValueIU *= num5;
				num2 = tokenValueIU;
			}
			if (flag)
			{
				num2 = 0.0 - num2;
			}
			num2 = FormulaToken.ConvertToInternalUnits(num2, args[0].TokenType, args[0].Degree);
			return new FormulaToken(args[0].TokenType, num2, args[0].Degree);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken ACos(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			double num = args[0].ToDouble();
			if (num < -1.0 && IsFuzzyEqual(num, -1.0))
			{
				num = -1.0;
			}
			else if (num > 1.0 && IsFuzzyEqual(num, 1.0))
			{
				num = 1.0;
			}
			if (num < -1.0 || num > 1.0)
			{
				return new FormulaToken(PTGErrs.Num);
			}
			return new FormulaToken(PTGType.TOKANGLEFIRST, Math.Acos(num));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken ASin(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			double num = args[0].ToDouble();
			if (num < -1.0 && IsFuzzyEqual(num, -1.0))
			{
				num = -1.0;
			}
			else if (num > 1.0 && IsFuzzyEqual(num, 1.0))
			{
				num = 1.0;
			}
			if (num < -1.0 || num > 1.0)
			{
				return new FormulaToken(PTGErrs.Num);
			}
			return new FormulaToken(PTGType.TOKANGLEFIRST, Math.Asin(num));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Sign(params FormulaToken[] args)
	{
		if (args.Length < 1 || args.Length > 2)
		{
			return null;
		}
		double num;
		double num2;
		try
		{
			num = args[0].ToDouble();
			num2 = ((args.Length != 2) ? 1E-09 : Math.Abs(args[1].ToDouble()));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		double num3 = ((Math.Abs(num) <= num2) ? 0.0 : ((!(num > num2)) ? (-1.0) : 1.0));
		return new FormulaToken(PTGType.TOKCONSTFIRST, num3);
	}

	internal FormulaToken Intup(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			double tokenValueIU = args[0].ToDouble();
			tokenValueIU = FormulaToken.ConvertFromInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
			tokenValueIU = (IsFuzzyEqual(tokenValueIU, Math.Floor(tokenValueIU)) ? Math.Floor(tokenValueIU) : Math.Ceiling(tokenValueIU));
			tokenValueIU = FormulaToken.ConvertToInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
			return new FormulaToken(args[0].TokenType, tokenValueIU);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Int(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			double tokenValueIU = args[0].ToDouble();
			tokenValueIU = FormulaToken.ConvertFromInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
			if (!IsFuzzyEqual(tokenValueIU, Math.Ceiling(tokenValueIU)))
			{
				tokenValueIU = Math.Floor(tokenValueIU);
			}
			tokenValueIU = FormulaToken.ConvertToInternalUnits(tokenValueIU, args[0].TokenType, args[0].Degree);
			return new FormulaToken(args[0].TokenType, tokenValueIU);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Sum(params FormulaToken[] args)
	{
		double num = 0.0;
		for (int i = 0; i < args.Length; i = checked(i + 1))
		{
			if (args[i] == null)
			{
				return null;
			}
			num += args[i].ToDouble();
		}
		FormulaToken tok = ((args.Length > 0) ? args[0] : null);
		return new FormulaToken(GetUnaryUnitResult(tok), num);
	}

	internal FormulaToken Max(params FormulaToken[] args)
	{
		if (args.Length <= 0)
		{
			return null;
		}
		bool flag = true;
		double num = 0.0;
		FormulaToken formulaToken = new FormulaToken(PTGType.TOKCONSTFIRST, num, 0);
		for (int i = 0; i < args.Length; i = checked(i + 1))
		{
			if (args[i] == null)
			{
				return null;
			}
			try
			{
				FormulaToken formulaToken2 = args[i];
				double num2 = formulaToken2.ToDouble();
				if (flag || num2 > num)
				{
					num = num2;
					formulaToken = formulaToken2;
					flag = false;
				}
			}
			catch (FormulaTokenException)
			{
			}
		}
		FormulaToken formulaToken3 = new FormulaToken(GetUnaryUnitResult(formulaToken), num, formulaToken.Degree);
		SetMultiDim(formulaToken3);
		return formulaToken3;
	}

	internal FormulaToken Min(params FormulaToken[] args)
	{
		if (args.Length <= 0)
		{
			return null;
		}
		bool flag = true;
		double num = 0.0;
		FormulaToken formulaToken = new FormulaToken(PTGType.TOKCONSTFIRST, num, 0);
		for (int i = 0; i < args.Length; i = checked(i + 1))
		{
			if (args[i] == null)
			{
				return null;
			}
			try
			{
				FormulaToken formulaToken2 = args[i];
				double num2 = formulaToken2.ToDouble();
				if (flag || num2 < num)
				{
					num = num2;
					formulaToken = formulaToken2;
					flag = false;
				}
			}
			catch (FormulaTokenException)
			{
			}
		}
		FormulaToken formulaToken3 = new FormulaToken(GetUnaryUnitResult(formulaToken), num, formulaToken.Degree);
		SetMultiDim(formulaToken3);
		return formulaToken3;
	}

	internal FormulaToken Abs(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double value = Math.Abs(args[0].ToDouble());
		return new FormulaToken(args[0].TokenType, value, args[0].Degree);
	}

	internal FormulaToken Pow(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		try
		{
			double num = args[0].AsDoubleMultiDim();
			double num2 = args[1].AsDoubleMultiDim();
			if (num == 0.0 && num2 < 0.0)
			{
				return new FormulaToken(PTGErrs.Div0);
			}
			if ((num == 0.0 && num2 == 0.0) || (num < 0.0 && Math.Truncate(num2) != num2))
			{
				return new FormulaToken(PTGErrs.Num);
			}
			double num3 = Math.Pow(num, num2);
			double num4 = (double)args[0].Degree * num2;
			if (args[0].TokenType == PTGType.ptgNumPct)
			{
				num4 = 1.0;
			}
			FormulaToken formulaToken = ((num4 != 0.0) ? new FormulaToken(args[0].TokenType, num3, Convert.ToInt32(num4)) : new FormulaToken(PTGType.TOKCONSTFIRST, num3));
			SetMultiDim(formulaToken);
			return formulaToken;
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Sqrt(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		double num;
		try
		{
			num = args[0].AsDoubleMultiDim();
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		if (num < 0.0)
		{
			return new FormulaToken(PTGErrs.Num);
		}
		FormulaToken formulaToken;
		if (!args[0].IsUType())
		{
			formulaToken = new FormulaToken(PTGType.TOKCONSTFIRST, Math.Sqrt(num));
		}
		else
		{
			if (args[0].Degree % 2 != 0)
			{
				return new FormulaToken(PTGErrs.Dim);
			}
			formulaToken = new FormulaToken(args[0].TokenType, Math.Sqrt(num), args[0].Degree / 2);
		}
		SetMultiDim(formulaToken);
		return formulaToken;
	}

	internal FormulaToken Atan2(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		double num;
		double num2;
		try
		{
			num = args[0].ToDouble();
			num2 = args[1].ToDouble();
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		double num3 = ((num2 != 0.0 || num != 0.0) ? Math.Atan2(num, num2) : 0.0);
		return new FormulaToken(PTGType.TOKANGLEFIRST, num3);
	}

	internal FormulaToken Pi(params FormulaToken[] args)
	{
		if (args.Length != 0)
		{
			return null;
		}
		return new FormulaToken(PTGType.TOKCONSTFIRST, Math.PI);
	}

	internal FormulaToken Rad(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		if (args[0].IsAngle())
		{
			return new FormulaToken(PTGType.ptgAngRad, args[0].TokenValue);
		}
		try
		{
			double num = args[0].ToDouble();
			return new FormulaToken(PTGType.ptgAngRad, num * (Math.PI / 180.0));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Deg(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		if (args[0].IsAngle())
		{
			return new FormulaToken(PTGType.ptgAngDD, args[0].TokenValue);
		}
		try
		{
			double num = args[0].ToDouble();
			return new FormulaToken(PTGType.ptgAngDD, num);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Not(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		return new FormulaToken(!args[0].ToBool());
	}

	internal FormulaToken And(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		return new FormulaToken(args[0].ToBool());
	}

	internal FormulaToken Or(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		return new FormulaToken(args[0].ToBool());
	}

	internal FormulaToken EQfuzzy(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		FormulaToken formulaToken = null;
		try
		{
			return new FormulaToken(IsFuzzyEqual(args[0].ToDouble(), args[1].ToDouble()));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(value: false);
		}
	}

	internal FormulaToken EQexact(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		FormulaToken formulaToken = null;
		try
		{
			return new FormulaToken(args[0].ToDouble() == args[1].ToDouble());
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(value: false);
		}
	}

	internal FormulaToken NEfuzzy(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		FormulaToken formulaToken = null;
		try
		{
			return new FormulaToken(!IsFuzzyEqual(args[0].ToDouble(), args[1].ToDouble()));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(value: false);
		}
	}

	internal FormulaToken NEexact(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		FormulaToken formulaToken = null;
		try
		{
			return new FormulaToken(args[0].ToDouble() != args[1].ToDouble());
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(value: false);
		}
	}

	internal FormulaToken LEfuzzy(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		bool flag = false;
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			flag = num < num2 || IsFuzzyEqual(num, num2);
		}
		catch (FormulaTokenException)
		{
			flag = false;
		}
		return new FormulaToken(flag);
	}

	internal FormulaToken LEexact(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		bool flag = false;
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			flag = num <= num2;
		}
		catch (FormulaTokenException)
		{
			flag = false;
		}
		return new FormulaToken(flag);
	}

	internal FormulaToken GEfuzzy(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		bool flag = false;
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			flag = num > num2 || IsFuzzyEqual(num, num2);
		}
		catch (FormulaTokenException)
		{
			flag = false;
		}
		return new FormulaToken(flag);
	}

	internal FormulaToken GEexact(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		bool flag = false;
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			flag = num >= num2;
		}
		catch (FormulaTokenException)
		{
			flag = false;
		}
		return new FormulaToken(flag);
	}

	internal FormulaToken LTfuzzy(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		bool flag = false;
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			flag = num < num2 && !IsFuzzyEqual(num, num2);
		}
		catch (FormulaTokenException)
		{
			flag = false;
		}
		return new FormulaToken(flag);
	}

	internal FormulaToken LTexact(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		bool flag = false;
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			flag = num < num2;
		}
		catch (FormulaTokenException)
		{
			flag = false;
		}
		return new FormulaToken(flag);
	}

	internal FormulaToken GTfuzzy(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		bool flag = false;
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			flag = num > num2 && !IsFuzzyEqual(num, num2);
		}
		catch (FormulaTokenException)
		{
			flag = false;
		}
		return new FormulaToken(flag);
	}

	internal FormulaToken GTexact(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		bool flag = false;
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			flag = num > num2;
		}
		catch (FormulaTokenException)
		{
			flag = false;
		}
		return new FormulaToken(flag);
	}

	internal FormulaToken Concat(params FormulaToken[] args)
	{
		if (args.Length != 2)
		{
			return null;
		}
		try
		{
			return new FormulaToken(args[0].ToStringVal() + args[1].ToStringVal());
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Mid(params FormulaToken[] args)
	{
		if (args.Length != 3)
		{
			return null;
		}
		checked
		{
			try
			{
				string text = args[0].ToStringVal();
				int num = args[1].ToInt();
				int num2 = args[2].ToInt();
				if (num == 0)
				{
					return new FormulaToken(PTGErrs.Value);
				}
				if (num > text.Length || num < 0)
				{
					return new FormulaToken("");
				}
				if (num2 < 0)
				{
					num2 = text.Length;
				}
				num2 = Math.Min(num2, text.Length - num + 1);
				string strValue = text.Substring(num - 1, num2);
				return new FormulaToken(strValue);
			}
			catch (FormulaTokenException)
			{
				return new FormulaToken(PTGErrs.Value);
			}
		}
	}

	internal FormulaToken Replace(params FormulaToken[] args)
	{
		if (args.Length != 4)
		{
			return null;
		}
		checked
		{
			try
			{
				string text = args[0].ToStringVal();
				int num = args[1].ToInt();
				int num2 = args[2].ToInt();
				string text2 = args[3].ToStringVal();
				if (num2 < 0)
				{
					num2 = text.Length;
				}
				if (num < 1 || num > text.Length)
				{
					return new FormulaToken(text + text2);
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(text.Substring(0, num - 1));
				stringBuilder.Append(text2);
				stringBuilder.Append((num + num2 > text.Length) ? "" : text.Substring(num + num2 - 1));
				return new FormulaToken(stringBuilder.ToString());
			}
			catch (FormulaTokenException)
			{
				return new FormulaToken(PTGErrs.Value);
			}
		}
	}

	internal FormulaToken Trim(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		checked
		{
			try
			{
				string text = args[0].ToStringVal();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.EnsureCapacity(text.Length);
				int num = -1;
				for (int i = 0; i < text.Length; i++)
				{
					char c = text[i];
					if (num == -1)
					{
						if (!char.IsWhiteSpace(c))
						{
							num = i;
						}
					}
					else if (char.IsWhiteSpace(c))
					{
						if (i + 1 < text.Length)
						{
							stringBuilder.Append(text.Substring(num, i - num));
							stringBuilder.Append(" ");
						}
						num = -1;
					}
				}
				if (num != -1)
				{
					stringBuilder.Append(text.Substring(num));
				}
				if (stringBuilder.Length > 0 && char.IsWhiteSpace(stringBuilder[stringBuilder.Length - 1]))
				{
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
				return new FormulaToken(stringBuilder.ToString());
			}
			catch (FormulaTokenException)
			{
				return new FormulaToken(PTGErrs.Value);
			}
		}
	}

	internal FormulaToken Substitute(params FormulaToken[] args)
	{
		if (args.Length < 3)
		{
			return null;
		}
		checked
		{
			try
			{
				string text = args[0].ToStringVal();
				string text2 = args[1].ToStringVal();
				string text3 = args[2].ToStringVal();
				int num = ((args.Length >= 4 && !args[3].IsMissingArg()) ? args[3].ToInt() : 0);
				bool flag = args.Length == 5 && args[4].ToInt() != 0;
				int num2 = 0;
				int num3 = 0;
				string text4 = text;
				if (num >= 0)
				{
					StringComparison comparisonType = (flag ? StringComparison.CurrentCultureIgnoreCase : StringComparison.CurrentCulture);
					do
					{
						num3 = text4.IndexOf(text2, num2, comparisonType);
						if (num3 >= 0)
						{
							if (--num <= 0)
							{
								text4 = text4.Substring(0, num3) + text3 + text4.Substring(num3 + text2.Length);
								num2 = num3 + text3.Length;
							}
							else
							{
								num2 += num3 + text2.Length;
							}
						}
					}
					while (num3 >= 0 && num != 0);
				}
				return new FormulaToken(text4);
			}
			catch (FormulaTokenException)
			{
				return new FormulaToken(PTGErrs.Value);
			}
		}
	}

	internal FormulaToken Upper(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			string text = args[0].ToStringVal();
			return new FormulaToken(text.ToUpper(Thread.CurrentThread.CurrentCulture));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Lower(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			string text = args[0].ToStringVal();
			return new FormulaToken(text.ToLower(Thread.CurrentThread.CurrentCulture));
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Floor(params FormulaToken[] args)
	{
		return CeilingFloor(isCeiling: false, args);
	}

	internal FormulaToken Ceiling(params FormulaToken[] args)
	{
		return CeilingFloor(isCeiling: true, args);
	}

	internal FormulaToken Modulus(params FormulaToken[] args)
	{
		if (args.Length != 2 || args[0] == null || args[1] == null)
		{
			return null;
		}
		double num = args[0].ToDouble();
		double num2 = args[1].ToDouble();
		FormulaToken formulaToken = Div(args);
		if (formulaToken.IsError())
		{
			return formulaToken;
		}
		double value = num - Math.Floor(formulaToken.ToDouble()) * num2;
		return new FormulaToken(formulaToken.TokenType, value, formulaToken.Degree);
	}

	internal FormulaToken Lookup(params FormulaToken[] args)
	{
		if (args.Length < 2)
		{
			return null;
		}
		string text = args[0].ToStringVal();
		string text2 = args[1].ToStringVal();
		string text3 = ";";
		int length = text.Length;
		bool flag = false;
		int num = -1;
		if (args.Length == 3 && args[2] != null)
		{
			string text4 = args[2].ToStringVal().ToUpper(CultureInfo.InvariantCulture);
			if (text4.Length != 0)
			{
				text3 = text4;
			}
		}
		int length2 = text3.Length;
		checked
		{
			if (text.Contains(text3))
			{
				num = -1;
			}
			else if (text.Length == 0 && text2.Trim().Length == 0)
			{
				num = 0;
				flag = true;
			}
			else
			{
				int num2 = 0;
				while (num2 < text2.Length)
				{
					int num3 = text2.IndexOf(text3, num2, StringComparison.OrdinalIgnoreCase);
					int num4 = ((num3 >= 0) ? (num3 - num2) : (text2.Length - num2));
					num++;
					string text5 = text2.Substring(num2, num4);
					if (text5.Equals(text, StringComparison.OrdinalIgnoreCase) || text5.Trim().Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
					num2 += num4 + length2;
					if (num3 >= 0 && num2 == text2.Length && length == 0)
					{
						num++;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				num = -1;
			}
			return new FormulaToken(PTGType.ptgInt, num);
		}
	}

	internal FormulaToken Index(params FormulaToken[] args)
	{
		if (args.Length < 2)
		{
			return null;
		}
		int num = args[0].ToInt();
		string text = args[1].ToStringVal();
		string text2 = "";
		if (args.Length >= 3 && args[2] != null && !args[2].IsMissingArg())
		{
			text2 = args[2].ToStringVal();
		}
		if (text2.Length == 0)
		{
			text2 = ";";
		}
		FormulaToken tokErr = null;
		if (args.Length >= 4 && args[3] != null)
		{
			tokErr = args[3];
		}
		if (num < 0)
		{
			return GetIndexError(tokErr);
		}
		int num2 = 0;
		checked
		{
			while (num-- > 0 && (num2 = text.IndexOf(text2, num2, StringComparison.Ordinal)) >= 0)
			{
				num2 += text2.Length;
			}
			if (num2 < 0)
			{
				return GetIndexError(tokErr);
			}
			int num3 = text.IndexOf(text2, num2, StringComparison.Ordinal);
			if (num3 < 0)
			{
				num3 = text.Length;
			}
			string strValue = text.Substring(num2, num3 - num2);
			return new FormulaToken(strValue);
		}
	}

	internal FormulaToken FormatEx(VGSPage vgsPage, params FormulaToken[] args)
	{
		PublishedDiagram publishedDiagram = vgsPage?.PublishedDiagram;
		if (args.Length < 6)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		FormulaToken formulaToken = args[0];
		FormulaToken formulaToken2 = args[1];
		FormulaToken formulaToken3 = args[2];
		FormulaToken formulaToken4 = args[3];
		FormulaToken formulaToken5 = args[4];
		FormulaToken formulaToken6 = args[5];
		string formatString = formulaToken2.ToStringVal();
		if (formulaToken.TokenType == PTGType.ptgErr)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		PTGTypeUnitsFormatting srcUnit;
		if (formulaToken.IsUType())
		{
			srcUnit = PTGTypeUnitsFormatting.ptgNumI;
		}
		else if (formulaToken.IsCY())
		{
			srcUnit = PTGTypeUnitsFormatting.ptgCy;
		}
		else if (formulaToken.IsBoolean())
		{
			string strA = DataFormatter.ParseFormatPicture(formatString);
			if (string.Compare(strA, "{0}", StringComparison.Ordinal) == 0)
			{
				formulaToken.ConvertToBool();
			}
			else
			{
				formulaToken.ConvertToDouble();
			}
			srcUnit = (PTGTypeUnitsFormatting)formulaToken3.TokenType;
		}
		else
		{
			srcUnit = (PTGTypeUnitsFormatting)formulaToken3.TokenType;
		}
		PTGTypeUnitsFormatting tokenType = (PTGTypeUnitsFormatting)formulaToken4.TokenType;
		if (PTGType.TOKCONSTFIRST == formulaToken4.TokenType)
		{
			tokenType = (PTGTypeUnitsFormatting)formulaToken.TokenType;
		}
		ServerAction serverAction;
		UnitLabel unitLabel;
		VisioCurrency curID;
		PTGTypeUnitsFormatting displayUnitType;
		string formatString2 = DataFormatter.ParseFormatPictureElements(formatString, tokenType, out serverAction, out unitLabel, out curID, out displayUnitType);
		VisioDataType visioTypeFromPtgType = FormulaToken.GetVisioTypeFromPtgType(formulaToken.TokenType);
		try
		{
			string strValue = DataFormatter.Format(publishedDiagram, formulaToken.TokenValue, visioTypeFromPtgType, formatString2, srcUnit, displayUnitType, 1, formulaToken.Degree, formulaToken5.ToInt(), (VisioCalendar)formulaToken6.ToInt(), serverAction, unitLabel, curID);
			return new FormulaToken(strValue);
		}
		catch (ArgumentException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Magnitude(params FormulaToken[] args)
	{
		if (args.Length != 4)
		{
			return null;
		}
		try
		{
			if (args[1].Degree > 1 || args[3].Degree > 1)
			{
				return new FormulaToken(PTGErrs.Dim);
			}
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			double num3 = args[2].ToDouble();
			double num4 = args[3].ToDouble();
			double num5 = Math.Sqrt(num * num2 * num * num2 + num3 * num4 * num3 * num4);
			return new FormulaToken(PTGType.TOKCONSTFIRST, num5);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Ang360(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			double numIn = args[0].ToDouble();
			double num = NormalizeAngle360(numIn);
			PTGType ptgType = (args[0].IsAngle() ? args[0].TokenType : PTGType.TOKANGLEFIRST);
			return new FormulaToken(ptgType, num);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken Char(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		try
		{
			int num = args[0].ToInt();
			if (num < 1 || num > 255)
			{
				return new FormulaToken(PTGErrs.Value);
			}
			Encoding encoding = Encoding.GetEncoding(CultureInfo.InvariantCulture.TextInfo.ANSICodePage);
			Decoder decoder = encoding.GetDecoder();
			byte[] bytes = new byte[1] { Convert.ToByte(num) };
			char[] array = new char[1];
			decoder.GetChars(bytes, 0, 1, array, 0);
			string strValue = new string(array[0], 1);
			return new FormulaToken(strValue);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken IntersectX(params FormulaToken[] args)
	{
		if (args.Length != 6)
		{
			return null;
		}
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			double num3 = args[2].ToDouble();
			double num4 = args[3].ToDouble();
			double num5 = args[4].ToDouble();
			double num6 = args[5].ToDouble();
			double num7 = Math.Cos(num3);
			double num8 = Math.Sin(num3);
			double num9 = Math.Cos(num6);
			double num10 = Math.Sin(num6);
			double num11 = num7 * num10 - num8 * num9;
			if (IsFuzzyEqual(num11, 0.0))
			{
				return new FormulaToken(PTGErrs.Div0);
			}
			double num12 = (num9 * (num2 - num5) - num10 * (num - num4)) / num11;
			PTGType unitType = PTGType.TOKCONSTFIRST;
			int newDegree = 1;
			for (int i = 0; i < 5; i = checked(i + 1))
			{
				if (i != 2 && args[i].IsUType())
				{
					unitType = args[i].TokenType;
					newDegree = args[i].Degree;
					break;
				}
			}
			return new FormulaToken(unitType, num + num12 * num7, newDegree);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken IntersectY(params FormulaToken[] args)
	{
		if (args.Length != 6)
		{
			return null;
		}
		try
		{
			double num = args[0].ToDouble();
			double num2 = args[1].ToDouble();
			double num3 = args[2].ToDouble();
			double num4 = args[3].ToDouble();
			double num5 = args[4].ToDouble();
			double num6 = args[5].ToDouble();
			double num7 = Math.Cos(num3);
			double num8 = Math.Sin(num3);
			double num9 = Math.Cos(num6);
			double num10 = Math.Sin(num6);
			double num11 = num7 * num10 - num8 * num9;
			if (IsFuzzyEqual(num11, 0.0))
			{
				return new FormulaToken(PTGErrs.Div0);
			}
			double num12 = (num9 * (num2 - num5) - num10 * (num - num4)) / num11;
			PTGType unitType = PTGType.TOKCONSTFIRST;
			int newDegree = 1;
			for (int i = 0; i < 5; i = checked(i + 1))
			{
				if (i != 2 && args[i].IsUType())
				{
					unitType = args[i].TokenType;
					newDegree = args[i].Degree;
					break;
				}
			}
			return new FormulaToken(unitType, num2 + num12 * num8, newDegree);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken StrSame(params FormulaToken[] args)
	{
		if (args.Length < 2)
		{
			return null;
		}
		string @string = args[0].ToStringVal();
		string string2 = args[1].ToStringVal();
		CompareOptions options = CompareOptions.None;
		if (args.Length == 3 && args[2] != null && args[2].ToBool())
		{
			options = CompareOptions.IgnoreCase;
		}
		bool value = CultureInfo.CurrentCulture.CompareInfo.Compare(@string, string2, options) == 0;
		return new FormulaToken(value);
	}

	internal FormulaToken StrSameEx(params FormulaToken[] args)
	{
		if (args.Length != 4)
		{
			return null;
		}
		string @string = args[0].ToStringVal();
		string string2 = args[1].ToStringVal();
		int num = args[2].ToInt();
		int num2 = args[3].ToInt();
		if (num2 < 0)
		{
			return new FormulaToken(value: false);
		}
		CompareOptions compareOptions = CompareOptions.None;
		if ((num2 & 1) != 0)
		{
			compareOptions |= CompareOptions.IgnoreCase;
		}
		if ((num2 & 2) != 0)
		{
			compareOptions |= CompareOptions.IgnoreNonSpace;
		}
		if ((num2 & 4) != 0)
		{
			compareOptions |= CompareOptions.IgnoreSymbols;
		}
		if ((num2 & 0x1000) != 0)
		{
			compareOptions |= CompareOptions.StringSort;
		}
		if ((num2 & 0x10000) != 0)
		{
			compareOptions |= CompareOptions.IgnoreKanaType;
		}
		if ((num2 & 0x20000) != 0)
		{
			compareOptions |= CompareOptions.IgnoreWidth;
		}
		bool value = false;
		try
		{
			CultureInfo cultureInfo = ((num == 0) ? CultureInfo.InvariantCulture : CultureInfo.GetCultureInfo(num));
			value = cultureInfo.CompareInfo.Compare(@string, string2, compareOptions) == 0;
		}
		catch (ArgumentException)
		{
		}
		return new FormulaToken(value);
	}

	internal FormulaToken Find(params FormulaToken[] args)
	{
		if (args.Length < 2)
		{
			return null;
		}
		string text = args[0].ToStringVal();
		string text2 = args[1].ToStringVal();
		int num = 0;
		checked
		{
			if (args.Length > 2 && !args[2].IsMissingArg())
			{
				num = args[2].ToInt() - 1;
			}
			StringComparison comparisonType = ((args.Length > 3 && args[3].ToBool()) ? StringComparison.CurrentCultureIgnoreCase : StringComparison.CurrentCulture);
			if (text.Length == 0)
			{
				if (num >= text2.Length)
				{
					return new FormulaToken(PTGType.ptgInt, text2.Length + 1);
				}
				return new FormulaToken(PTGType.ptgInt, num + 1);
			}
			if (num < 0 || num >= text2.Length)
			{
				return new FormulaToken(PTGErrs.Value);
			}
			int num2 = text2.IndexOf(text, num, comparisonType);
			if (num2 == -1)
			{
				return new FormulaToken(PTGErrs.Value);
			}
			return new FormulaToken(PTGType.ptgInt, num2 + 1);
		}
	}

	internal FormulaToken Left(params FormulaToken[] args)
	{
		if (args.Length < 1)
		{
			return null;
		}
		string text = args[0].ToStringVal();
		int num = ((args.Length <= 1) ? 1 : args[1].ToInt());
		string strValue = text;
		if (text.Length > 0 && num >= 0 && num <= text.Length)
		{
			strValue = text.Substring(0, num);
		}
		return new FormulaToken(strValue);
	}

	internal FormulaToken Len(params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return null;
		}
		string text = args[0].ToStringVal();
		return new FormulaToken(PTGType.ptgInt, text.Length);
	}

	internal FormulaToken Right(params FormulaToken[] args)
	{
		if (args.Length < 1)
		{
			return null;
		}
		string text = args[0].ToStringVal();
		int num = ((args.Length <= 1) ? 1 : args[1].ToInt());
		string strValue = text;
		int num2 = checked(text.Length - num);
		if (num2 >= 0 && num2 <= text.Length)
		{
			strValue = text.Substring(num2);
		}
		return new FormulaToken(strValue);
	}

	internal FormulaToken Bound(params FormulaToken[] args)
	{
		if (args.Length < 2)
		{
			return null;
		}
		if (checked(args.Length - 2) % 3 != 0)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		bool flag = false;
		if (args[0].TokenType == PTGType.ptgPnt)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		double num;
		PTGType ptgType;
		if (args[0].IsNum())
		{
			num = args[0].ToDouble();
			ptgType = args[0].TokenType;
			flag = args[0].IsAngle();
			if (flag)
			{
				num = NormalizeAngle360(num);
			}
		}
		else if (args[0].IsMissingArg())
		{
			num = 0.0;
			ptgType = PTGType.TOKCONSTFIRST;
		}
		else
		{
			num = args[0].ToDouble();
			ptgType = PTGType.TOKCONSTFIRST;
		}
		BoundTypes boundTypes = (BoundTypes)args[1].ToInt();
		switch (boundTypes)
		{
		case BoundTypes.Disabled:
			return new FormulaToken(ptgType, num);
		default:
			return new FormulaToken(PTGErrs.Value);
		case BoundTypes.Inclusive:
		case BoundTypes.Exclusive:
		{
			BoundRange[] array = new BoundRange[checked(args.Length - 2) / 3];
			int num2 = 0;
			checked
			{
				for (int i = 2; i < args.Length; i += 3)
				{
					if (!args[i].ToBool())
					{
						double num3 = args[i + 1].ToDouble();
						double num4 = args[i + 2].ToDouble();
						if (flag)
						{
							num3 = NormalizeAngle360(num3);
							num4 = NormalizeAngle360(num4);
						}
						if (num4 < num3)
						{
							double num5 = num4;
							num4 = num3;
							num3 = num5;
						}
						array[num2].NumMin = num3;
						array[num2].NumMax = num4;
						num2++;
					}
				}
				double num6 = BoundHelper(num, boundTypes, array, num2, flag);
				return new FormulaToken(ptgType, num6);
			}
		}
		}
	}

	internal FormulaToken Now(params FormulaToken[] args)
	{
		double num = DateTime.Now.ToOADate();
		return new FormulaToken(PTGType.ptgDate, num);
	}

	internal FormulaToken RGBValue(params FormulaToken[] args)
	{
		checked
		{
			int red = (int)(args[0].ToUInt() & 0xFF);
			int green = (int)(args[1].ToUInt() & 0xFF);
			int blue = (int)(args[2].ToUInt() & 0xFF);
			int num = Color.FromArgb(red, green, blue).ToArgb();
			return new FormulaToken(PTGType.ptgColorRGB, num);
		}
	}

	internal FormulaToken HSL(params FormulaToken[] args)
	{
		if (args.Length < 3)
		{
			return null;
		}
		checked
		{
			int hue = (int)(args[0].ToUInt() & 0xFF);
			int sat = (int)(args[1].ToUInt() & 0xFF);
			int lum = (int)(args[2].ToUInt() & 0xFF);
			return new FormulaToken(PTGType.ptgColorRGB, HSLtoRGB(hue, sat, lum).ToArgb());
		}
	}

	internal FormulaToken Hue(VGSPage vgsPage, params FormulaToken[] args)
	{
		return GetHSL(vgsPage, args[0], HSLSelectors.Hue);
	}

	internal FormulaToken Sat(VGSPage vgsPage, params FormulaToken[] args)
	{
		return GetHSL(vgsPage, args[0], HSLSelectors.Sat);
	}

	internal FormulaToken Lum(VGSPage vgsPage, params FormulaToken[] args)
	{
		return GetHSL(vgsPage, args[0], HSLSelectors.Lum);
	}

	internal FormulaToken DateTimeValue(params FormulaToken[] args)
	{
		if (args.Length < 1)
		{
			return null;
		}
		try
		{
			double num;
			if (args[0].TokenType == PTGType.ptgStr1 || args[0].TokenType == PTGType.ptgStr2)
			{
				if (args.Length == 2)
				{
					string s = args[0].ToStringVal();
					int culture = args[1].ToInt();
					CultureInfo provider = new CultureInfo(culture);
					if (!DateTime.TryParse(s, provider, DateTimeStyles.None, out var result))
					{
						return new FormulaToken(PTGErrs.Value);
					}
					num = result.ToOADate();
				}
				else
				{
					string s2 = args[0].ToStringVal();
					if (!DateTime.TryParse(s2, out var result2))
					{
						return new FormulaToken(PTGErrs.Value);
					}
					num = result2.ToOADate();
				}
			}
			else
			{
				num = args[0].ToDouble();
			}
			return new FormulaToken(PTGType.ptgDate, num);
		}
		catch (FormulaTokenException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		catch (ArgumentException)
		{
			return new FormulaToken(PTGErrs.Value);
		}
	}

	internal FormulaToken DateValue(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double num = formulaToken.ToDouble();
			num = ((num < 0.0) ? Math.Ceiling(num) : Math.Floor(num));
			return new FormulaToken(PTGType.ptgDate, num);
		}
		return formulaToken;
	}

	internal FormulaToken TimeValue(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double num = formulaToken.ToDouble();
			num -= ((num < 0.0) ? Math.Ceiling(num) : Math.Floor(num));
			return new FormulaToken(PTGType.ptgDate, num);
		}
		return formulaToken;
	}

	internal FormulaToken Hour(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double d = formulaToken.ToDouble();
			return new FormulaToken(PTGType.ptgInt, DateTime.FromOADate(d).Hour);
		}
		return formulaToken;
	}

	internal FormulaToken Minute(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double d = formulaToken.ToDouble();
			return new FormulaToken(PTGType.ptgInt, DateTime.FromOADate(d).Minute);
		}
		return formulaToken;
	}

	internal FormulaToken Second(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double d = formulaToken.ToDouble();
			return new FormulaToken(PTGType.ptgInt, DateTime.FromOADate(d).Second);
		}
		return formulaToken;
	}

	internal FormulaToken Year(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double d = formulaToken.ToDouble();
			return new FormulaToken(PTGType.ptgInt, DateTime.FromOADate(d).Year);
		}
		return formulaToken;
	}

	internal FormulaToken Month(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double d = formulaToken.ToDouble();
			return new FormulaToken(PTGType.ptgInt, DateTime.FromOADate(d).Month);
		}
		return formulaToken;
	}

	internal FormulaToken Day(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double d = formulaToken.ToDouble();
			return new FormulaToken(PTGType.ptgInt, DateTime.FromOADate(d).Day);
		}
		return formulaToken;
	}

	internal FormulaToken WeekDay(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double d = formulaToken.ToDouble();
			int num = Convert.ToInt32(DateTime.FromOADate(d).DayOfWeek, CultureInfo.InvariantCulture);
			return new FormulaToken(PTGType.ptgInt, (num == 0) ? 7 : num);
		}
		return formulaToken;
	}

	internal FormulaToken DayOfYear(params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double d = formulaToken.ToDouble();
			return new FormulaToken(PTGType.ptgInt, DateTime.FromOADate(d).DayOfYear);
		}
		return formulaToken;
	}

	internal FormulaToken SetAtRef(params FormulaToken[] args)
	{
		FormulaToken formulaToken = new FormulaToken(PTGType.ptgInt, 0);
		FormulaToken formulaToken2 = formulaToken;
		if (args.Length == 0)
		{
			return formulaToken;
		}
		if (args.Length == 3 && args[2].ToBool())
		{
			return formulaToken;
		}
		return args[0];
	}

	internal FormulaToken CY(params FormulaToken[] args)
	{
		if (args.Length < 3)
		{
			return null;
		}
		FormulaToken formulaToken = args[0];
		PTGType ptgType = PTGType.ptgCy;
		VisioCurrency currencyID = (VisioCurrency)Convert.ToInt32(args[1].TokenValue, CultureInfo.InvariantCulture);
		string formatstr = Convert.ToString(args[2].TokenValue, CultureInfo.InvariantCulture);
		return new FormulaToken(ptgType, formulaToken.TokenValue, currencyID, formatstr);
	}

	internal FormulaToken Tint(VGSPage vgsPage, params FormulaToken[] args)
	{
		return ModifyHSL(vgsPage, args[0], args[1].ToInt(), HSLSelectors.Lum);
	}

	internal FormulaToken Shade(VGSPage vgsPage, params FormulaToken[] args)
	{
		return ModifyHSL(vgsPage, args[0], checked(-args[1].ToInt()), HSLSelectors.Lum);
	}

	internal FormulaToken SSMsoTint(VGSPage vgsPage, params FormulaToken[] args)
	{
		return MSOTintShadeHelper(vgsPage, args[0], args[1].ToInt(), ColorAlgorithm.MsoTint);
	}

	internal FormulaToken SSMsoShade(VGSPage vgsPage, params FormulaToken[] args)
	{
		return MSOTintShadeHelper(vgsPage, args[0], args[1].ToInt(), ColorAlgorithm.MsoShade);
	}

	internal FormulaToken Tone(VGSPage vgsPage, params FormulaToken[] args)
	{
		return ModifyHSL(vgsPage, args[0], checked(-args[1].ToInt()), HSLSelectors.Sat);
	}

	internal FormulaToken LumDiff(VGSPage vgsPage, params FormulaToken[] args)
	{
		return HSLDiff(vgsPage, args[0], args[1], HSLSelectors.Lum);
	}

	internal FormulaToken SatDiff(VGSPage vgsPage, params FormulaToken[] args)
	{
		return HSLDiff(vgsPage, args[0], args[1], HSLSelectors.Sat);
	}

	internal FormulaToken HueDiff(VGSPage vgsPage, params FormulaToken[] args)
	{
		return HSLDiff(vgsPage, args[0], args[1], HSLSelectors.Hue);
	}

	internal FormulaToken Blend(VGSPage vgsPage, params FormulaToken[] args)
	{
		PublishedDiagram publishedDiagram = vgsPage?.PublishedDiagram;
		FormulaToken formulaToken = args[0];
		FormulaToken formulaToken2 = args[1];
		formulaToken.ConvertToRGBValue(publishedDiagram);
		formulaToken2.ConvertToRGBValue(publishedDiagram);
		Color color = Color.FromArgb(formulaToken.ToInt());
		Color color2 = Color.FromArgb(formulaToken2.ToInt());
		double num = args[2].ToDouble();
		if (num < 0.0 || num > 1.0)
		{
			return new FormulaToken(PTGErrs.Value);
		}
		checked
		{
			int red = (int)((double)unchecked((int)color.R) + (double)(color2.R - color.R) * num);
			int green = (int)((double)unchecked((int)color.G) + (double)(color2.G - color.G) * num);
			int blue = (int)((double)unchecked((int)color.B) + (double)(color2.B - color.B) * num);
			return new FormulaToken(PTGType.ptgColorRGB, Color.FromArgb(red, green, blue).ToArgb());
		}
	}

	private static double GetExclusiveBoundValue(double numValue, BoundRange[] ranges, int rangeCount, double numResult, int indexMatch)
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

	private static double GetInclusiveBoundValue(double numValue, BoundRange[] ranges, int rangeCount, bool isAngle)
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

	private static void GetTypeAndDegreeForMultiplication(FormulaToken tok1, FormulaToken tok2, ref int newDegree, ref PTGType newType)
	{
		int multiDimDegree = tok1.GetMultiDimDegree();
		int multiDimDegree2 = tok2.GetMultiDimDegree();
		if (tok2.IsUType())
		{
			newType = tok2.TokenType;
		}
		if (tok1.IsUType() && (newType == PTGType.TOKCONSTFIRST || tok1.TokenType != PTGType.ptgNumDFT))
		{
			newType = tok1.TokenType;
		}
		if (tok1.TokenType == PTGType.ptgNumPct && tok2.TokenType == PTGType.ptgNumPct)
		{
			newDegree = 1;
		}
		else if (tok1.TokenType == PTGType.ptgNumPct)
		{
			newDegree = multiDimDegree2;
		}
		else if (tok2.TokenType == PTGType.ptgNumPct)
		{
			newDegree = multiDimDegree;
		}
		else
		{
			newDegree = checked(multiDimDegree + multiDimDegree2);
		}
	}

	private static void GetTypeAndDegreeForDivision(FormulaToken tok1, FormulaToken tok2, ref int newDegree, ref PTGType newType)
	{
		int multiDimDegree = tok1.GetMultiDimDegree();
		int multiDimDegree2 = tok2.GetMultiDimDegree();
		checked
		{
			if (!tok1.IsUType() && tok2.IsUType() && FormulaToken.AdjustDivisionUnits)
			{
				newDegree = multiDimDegree2;
				newType = tok2.TokenType;
			}
			else if (tok1.IsUType() && !tok2.IsUType())
			{
				newDegree = multiDimDegree;
			}
			else if (tok1.TokenType == PTGType.ptgNumPct && tok2.TokenType == PTGType.ptgNumPct)
			{
				newDegree = 1;
			}
			else if (tok1.TokenType == PTGType.ptgNumPct)
			{
				newDegree = -multiDimDegree2;
			}
			else if (tok2.TokenType == PTGType.ptgNumPct)
			{
				newDegree = multiDimDegree;
			}
			else
			{
				newDegree = multiDimDegree - multiDimDegree2;
			}
			if (newDegree == 0 || !FormulaToken.IsUType(newType))
			{
				newType = PTGType.TOKCONSTFIRST;
			}
			else if (newDegree == 1)
			{
				newType = (FormulaToken.IsNum(newType) ? newType : PTGType.TOKCONSTFIRST);
			}
		}
	}
}
