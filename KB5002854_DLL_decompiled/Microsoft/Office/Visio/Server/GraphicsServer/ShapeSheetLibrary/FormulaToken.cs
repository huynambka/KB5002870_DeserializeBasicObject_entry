using System;
using System.Drawing;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

internal class FormulaToken
{
	public const int DefaultDegree = 1;

	private static bool adjustDivisionUnits;

	private object tokenValue;

	private PTGType tokenType;

	private int degree;

	private VisioCurrency currID;

	private string cyformat;

	internal static bool AdjustDivisionUnits
	{
		get
		{
			return adjustDivisionUnits;
		}
		set
		{
			adjustDivisionUnits = value;
		}
	}

	internal object TokenValue
	{
		get
		{
			return tokenValue;
		}
		set
		{
			tokenValue = value;
		}
	}

	internal PTGType TokenType
	{
		get
		{
			return tokenType;
		}
		set
		{
			tokenType = value;
		}
	}

	internal int Degree
	{
		get
		{
			return degree;
		}
		set
		{
			degree = value;
		}
	}

	internal VisioCurrency TokenCurrencyID
	{
		get
		{
			return currID;
		}
		set
		{
			currID = value;
		}
	}

	internal string Cyformat
	{
		get
		{
			return cyformat;
		}
		set
		{
			cyformat = value;
		}
	}

	internal FormulaToken(PTGType ptgType, string ptgValueStr)
	{
		UpdateToken(ptgValueStr, ptgType, 1);
	}

	internal FormulaToken(PTGType ptgType, object value)
	{
		UpdateToken(value, ptgType, 1);
	}

	internal FormulaToken(string strValue)
	{
		UpdateToken(strValue, PTGType.ptgStr1, 1);
	}

	internal FormulaToken(bool value)
	{
		UpdateToken(value, PTGType.NOUNIT_CONST_FIRST, 1);
	}

	internal FormulaToken(PTGErrs err)
	{
		UpdateToken(err, PTGType.ptgErr, 1);
	}

	internal FormulaToken(PTGType unitType, double value, int newDegree)
	{
		UpdateToken(value, unitType, newDegree);
	}

	internal FormulaToken(PTGType ptgType, object value, VisioCurrency currencyID, string formatstr)
	{
		UpdateToken(value, ptgType, 1, currencyID, formatstr);
	}

	internal static void SetAdjustDivisionUnits(string denom, FormulaToken numer)
	{
		adjustDivisionUnits = false;
		char[] separator = new char[1] { ':' };
		string[] array = denom.Split(separator);
		if (array.Length <= 1)
		{
			return;
		}
		PTGType type = (PTGType)Convert.ToInt32(array[1], CultureInfo.InvariantCulture);
		PTGType type2 = numer.tokenType;
		if (!IsUType(type) || IsUType(type2))
		{
			return;
		}
		try
		{
			if (Convert.ToDouble(numer.TokenValue, CultureInfo.InvariantCulture) >= 0.0)
			{
				adjustDivisionUnits = true;
			}
		}
		catch (InvalidCastException)
		{
		}
	}

	internal static double GetConversionFactor(PTGType ptgType)
	{
		return FormulaInitialization.GetInternalUnitConversionValue(ptgType);
	}

	internal static VisioDataType GetVisioTypeFromPtgType(PTGType ptgType)
	{
		VisioDataType result = (VisioDataType)(-1);
		if (ptgType != PTGType.ptgErr && ptgType != PTGType.ptgInval)
		{
			if (IsCurrency(ptgType))
			{
				result = VisioDataType.Currency;
			}
			else if (IsDateTime(ptgType))
			{
				result = VisioDataType.Date;
			}
			else if (IsDuration(ptgType))
			{
				result = VisioDataType.Duration;
			}
			else if (ptgType == PTGType.NOUNIT_CONST_FIRST)
			{
				result = VisioDataType.Boolean;
			}
			else if (ptgType == PTGType.ptgStrVST || IsStr(ptgType))
			{
				result = VisioDataType.String;
			}
			else if (IsConst(ptgType))
			{
				result = VisioDataType.Number;
			}
		}
		return result;
	}

	internal static bool IsCurrency(PTGType id)
	{
		if (id != PTGType.ptgCy)
		{
			return id == PTGType.ptgCy7t;
		}
		return true;
	}

	internal static bool IsDateTime(PTGType id)
	{
		return id == PTGType.ptgDate;
	}

	internal static bool IsDuration(PTGType id)
	{
		if (id >= PTGType.TOKDURFIRST)
		{
			return id <= PTGType.ptgESec;
		}
		return false;
	}

	internal static bool IsConst(PTGType id)
	{
		if (id >= PTGType.TOKCONSTFIRST)
		{
			return id <= PTGType.ptgCy;
		}
		return false;
	}

	internal static bool IsDegreeValid(int degree)
	{
		if (degree <= 127)
		{
			return degree >= -128;
		}
		return false;
	}

	internal static bool IsUType(PTGType type)
	{
		if (type < PTGType.TOKUTYPEFIRST || type > PTGType.ptgAngSec)
		{
			return type == PTGType.ptgNumPct;
		}
		return true;
	}

	internal static bool IsNum(PTGType type)
	{
		if (type >= PTGType.TOKCONSTFIRST)
		{
			return type <= PTGType.ptgAngSec;
		}
		return false;
	}

	internal static bool IsStr(PTGType type)
	{
		if (type != PTGType.ptgStr1)
		{
			return type == PTGType.ptgStr2;
		}
		return true;
	}

	internal static bool IsPercent(PTGType type)
	{
		if (type != PTGType.ptgPercent)
		{
			return type == PTGType.ptgNumPct;
		}
		return true;
	}

	internal static bool IsMultiDim(PTGType type)
	{
		return type == PTGType.ptgNumMultiDim;
	}

	internal static bool IsInherentDegree2(PTGType type)
	{
		if (type != PTGType.TOKUTYPEFIRST)
		{
			return type == PTGType.ptgHectare;
		}
		return true;
	}

	internal static bool IsDefaultType(PTGType type)
	{
		if (type != PTGType.TOKANGLEFIRST && type != PTGType.TOKDURFIRST && type != PTGType.TOKDISTFIRST)
		{
			return type == PTGType.ptgPageDFT;
		}
		return true;
	}

	internal static double ConvertValue(FormulaToken tokenToConvert, PTGTypeUnitsFormatting dstUnit, int dstDegree)
	{
		double num = Convert.ToDouble(tokenToConvert.TokenValue, CultureInfo.InvariantCulture);
		double tokenValueIU = ConvertToInternalUnits(num, tokenToConvert.TokenType, tokenToConvert.Degree);
		return ConvertFromInternalUnits(tokenValueIU, (PTGType)dstUnit, dstDegree);
	}

	internal static double ConvertToInternalUnits(double tokenValue, PTGType tokenType, int degree)
	{
		double result = tokenValue;
		if (!IsMultiDim(tokenType))
		{
			if (tokenType == PTGType.ptgNumPct)
			{
				result = tokenValue / 100.0;
			}
			else if (IsUType(tokenType))
			{
				double num = GetConversionFactor(tokenType);
				if (degree != 1)
				{
					num = Math.Pow(num, degree);
				}
				result = tokenValue * num;
			}
		}
		return result;
	}

	internal static double ConvertFromInternalUnits(double tokenValueIU, PTGType tokenType, int degree)
	{
		double result = tokenValueIU;
		if (!IsMultiDim(tokenType) && IsUType(tokenType))
		{
			double num = ((degree == 1) ? GetConversionFactor(tokenType) : Math.Pow(GetConversionFactor(tokenType), degree));
			result = ((num == 1.0) ? tokenValueIU : (tokenValueIU / num));
		}
		return result;
	}

	internal bool ValidateArgumentType(char argType)
	{
		bool flag = true;
		switch (argType)
		{
		case 'A':
			return ConvertToBool();
		case 'B':
			return ConvertToDouble();
		case 'H':
			return ConvertToUnsignedInt();
		case 'I':
			return ConvertToSignedInt();
		case 'J':
			return ConvertToSignedLong();
		case 'K':
			return ConvertToUnsignedLong();
		case 'Y':
			return ConvertToCurrency();
		case 'S':
		case 'Z':
			return ConvertToString();
		case 'T':
		case 'V':
			return true;
		default:
			return false;
		}
	}

	internal void UpdateToken(object newVal, PTGType newType, int newDegree)
	{
		UpdateToken(newVal, newType, newDegree, VisioCurrency.CYID_SYS, "");
	}

	internal void UpdateToken(object newVal, PTGType newType, int newDegree, VisioCurrency currencyID, string formatstr)
	{
		tokenValue = newVal;
		tokenType = newType;
		degree = newDegree;
		currID = currencyID;
		cyformat = formatstr;
	}

	internal void UpdateTokenError()
	{
		tokenType = PTGType.ptgErr;
		degree = 1;
		string strA = tokenValue.ToString();
		if (string.Compare(strA, "#N/A", StringComparison.Ordinal) == 0)
		{
			tokenValue = PTGErrs.NA;
		}
		else if (string.Compare(strA, "#VALUE!", StringComparison.Ordinal) == 0)
		{
			tokenValue = PTGErrs.Value;
		}
		else if (string.Compare(strA, "#DIV/0!", StringComparison.Ordinal) == 0)
		{
			tokenValue = PTGErrs.Div0;
		}
		else if (string.Compare(strA, "#NUM!", StringComparison.Ordinal) == 0)
		{
			tokenValue = PTGErrs.Num;
		}
		else if (string.Compare(strA, "#DIM!", StringComparison.Ordinal) == 0)
		{
			tokenValue = PTGErrs.Dim;
		}
		else
		{
			tokenValue = PTGErrs.Undefined;
		}
	}

	internal void UpdateDouble(double newVal, PTGType newType)
	{
		UpdateToken(newVal, PTGType.TOKCONSTFIRST, 1);
	}

	internal void UpdateUNum(int newVal, PTGType newType)
	{
		UpdateToken(newVal, IsNum() ? tokenType : PTGType.TOKCONSTFIRST, 1);
	}

	internal bool IsRecalcReference()
	{
		return tokenType == PTGType.ptgRecalcRef;
	}

	internal bool IsDataBinding()
	{
		return tokenType == PTGType.ptgDataBinding;
	}

	internal bool IsBoolean()
	{
		return PTGType.NOUNIT_CONST_FIRST == tokenType;
	}

	internal bool IsNum()
	{
		return IsNum(tokenType);
	}

	internal bool IsInt()
	{
		if (tokenType >= PTGType.NOUNIT_CONST_FIRST)
		{
			return tokenType <= PTGType.ptgSgnLong;
		}
		return false;
	}

	internal bool IsAngle()
	{
		if (tokenType >= PTGType.TOKANGLEFIRST)
		{
			return tokenType <= PTGType.ptgAngSec;
		}
		return false;
	}

	internal bool IsUType()
	{
		return IsUType(tokenType);
	}

	internal int GetMultiDimDegree()
	{
		if (degree > 1)
		{
			return degree;
		}
		if (IsUType())
		{
			return 1;
		}
		return 0;
	}

	internal bool IsOp()
	{
		if (PTGType.TOKOPFIRST <= tokenType)
		{
			return tokenType <= PTGType.ptgNEexact;
		}
		return false;
	}

	internal bool IsFunction()
	{
		return (PTGType.TOKFUNCFIRSTA <= tokenType && tokenType <= PTGType.ptgXFuncVarRefs) || (PTGType.TOKFUNCFIRSTB <= tokenType && tokenType <= PTGType.ptgFuncVar) || (PTGType.TOKOPFIRST <= tokenType && tokenType <= PTGType.ptgNEexact) || tokenType == PTGType.ptgIXRGB;
	}

	internal bool IsNoUnitNum()
	{
		if (tokenType != PTGType.TOKCONSTFIRST && tokenType != PTGType.ptgNumPct)
		{
			return tokenType == PTGType.ptgInt;
		}
		return true;
	}

	internal bool IsMissingArg()
	{
		return tokenType == PTGType.ptgMissArg;
	}

	internal bool IsOptim()
	{
		if (PTGType.TOKOPTIMFIRST <= tokenType)
		{
			return tokenType <= PTGType.ptgPushTop;
		}
		return false;
	}

	internal bool IsFlow()
	{
		if (tokenType >= PTGType.TOKFLOWFIRST)
		{
			return tokenType <= PTGType.ptgJmpLabel;
		}
		return false;
	}

	internal bool IsConditionalFlow()
	{
		if (tokenType != PTGType.ptgJmpT && tokenType != PTGType.TOKFLOWFIRST)
		{
			return tokenType == PTGType.ptgJmpE;
		}
		return true;
	}

	internal bool IsPopJmp()
	{
		if (tokenType != PTGType.TOKFLOWFIRST)
		{
			return tokenType == PTGType.ptgJmpT;
		}
		return true;
	}

	internal bool IsPop()
	{
		return tokenType == PTGType.ptgPop;
	}

	internal bool IsPunctuation()
	{
		if (tokenType != PTGType.ptgParen && tokenType != PTGType.ptgNOP)
		{
			if (tokenType >= PTGType.TOKOPTIMFIRST)
			{
				return tokenType <= PTGType.ptgPushTop;
			}
			return false;
		}
		return true;
	}

	internal bool IsCY()
	{
		return tokenType == PTGType.ptgCy;
	}

	internal bool IsDateTime()
	{
		return tokenType == PTGType.ptgDate;
	}

	internal bool IsMultiDim()
	{
		return IsMultiDim(tokenType);
	}

	internal bool IsInherentDegree2()
	{
		return IsInherentDegree2(tokenType);
	}

	internal bool IsDimensional()
	{
		if ((tokenType < PTGType.TOKDISTFIRST || tokenType > PTGType.ptgNumNM) && tokenType != PTGType.TOKUTYPEFIRST)
		{
			return tokenType == PTGType.ptgHectare;
		}
		return true;
	}

	internal bool IsError()
	{
		return tokenType == PTGType.ptgErr;
	}

	internal bool IsNoOp()
	{
		return tokenType == PTGType.ptgNOP;
	}

	internal bool ConvertToBool()
	{
		bool result = true;
		try
		{
			tokenValue = ToBool();
			tokenType = PTGType.NOUNIT_CONST_FIRST;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToDouble()
	{
		bool result = true;
		try
		{
			tokenValue = ToDouble();
			tokenType = PTGType.TOKCONSTFIRST;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToFloat()
	{
		bool result = true;
		try
		{
			tokenValue = ToSingle();
			tokenType = PTGType.ptgFloat;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToSignedInt()
	{
		bool result = true;
		try
		{
			tokenValue = ToInt();
			tokenType = PTGType.TOKCONSTFIRST;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToUnsignedInt()
	{
		bool result = true;
		try
		{
			tokenValue = ToUInt();
			tokenType = PTGType.ptgInt;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToSignedLong()
	{
		bool result = true;
		try
		{
			tokenValue = ToLong();
			tokenType = PTGType.TOKCONSTFIRST;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToUnsignedLong()
	{
		bool result = true;
		try
		{
			tokenValue = ToULong();
			tokenType = PTGType.ptgUnsLong;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToCurrency()
	{
		bool result = true;
		try
		{
			tokenValue = ToDouble();
			tokenType = PTGType.ptgCy;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToString()
	{
		bool result = true;
		try
		{
			tokenValue = ToStringVal();
			tokenType = PTGType.ptgStr1;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToTypoPt()
	{
		bool result = true;
		try
		{
			float num = Convert.ToSingle(tokenValue, CultureInfo.InvariantCulture);
			tokenValue = num * 72f;
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal bool ConvertToRGBValue(PublishedDiagram publishedDiagram)
	{
		bool result = true;
		try
		{
			if (tokenType != PTGType.ptgColorRGB && publishedDiagram != null)
			{
				int index = ToInt();
				tokenValue = publishedDiagram.VGSDataGraphic.ColorTable.GetColorFromIndex(index);
				tokenType = PTGType.ptgColorRGB;
			}
		}
		catch (FormulaTokenException)
		{
			result = false;
		}
		return result;
	}

	internal double AsDoubleMultiDim()
	{
		if (IsStr(tokenType) && !ConvertToDouble())
		{
			tokenValue = 0;
			tokenType = PTGType.TOKCONSTFIRST;
		}
		if (degree <= 1)
		{
			if (IsUType(tokenType))
			{
				degree = 1;
			}
			else
			{
				degree = 0;
			}
		}
		return ToDouble();
	}

	internal string ToStringVal()
	{
		if (IsMissingArg())
		{
			return "";
		}
		if (IsDateTime())
		{
			try
			{
				long ticks = Convert.ToInt64(tokenValue, CultureInfo.InvariantCulture);
				return new DateTime(ticks).ToShortDateString();
			}
			catch (FormatException)
			{
				throw new FormulaTokenException();
			}
			catch (InvalidCastException)
			{
				throw new FormulaTokenException();
			}
			catch (OverflowException)
			{
				throw new FormulaTokenException();
			}
		}
		if (IsCY())
		{
			try
			{
				return Convert.ToDouble(tokenValue, CultureInfo.InvariantCulture).ToString(cyformat, CultureInfo.InvariantCulture);
			}
			catch (FormulaTokenException)
			{
				return Convert.ToString(tokenValue, CultureInfo.InvariantCulture);
			}
		}
		return Convert.ToString(tokenValue, CultureInfo.InvariantCulture);
	}

	internal bool ToBool()
	{
		bool flag = false;
		try
		{
			return Convert.ToBoolean(tokenValue, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			double num = ToDouble();
			if (num != 0.0)
			{
				return true;
			}
			return false;
		}
		catch (InvalidCastException)
		{
			throw new FormulaTokenException();
		}
	}

	internal int ToInt()
	{
		double num = 0.0;
		int num2 = 0;
		try
		{
			num = Convert.ToDouble(tokenValue, CultureInfo.InvariantCulture);
			num = ((num > 0.0) ? Math.Floor(num) : Math.Ceiling(num));
			return Convert.ToInt32(num, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			if (IsBoolean())
			{
				return Convert.ToInt32(ToBool(), CultureInfo.InvariantCulture);
			}
			throw new FormulaTokenException();
		}
		catch (InvalidCastException)
		{
			throw new FormulaTokenException();
		}
		catch (OverflowException)
		{
			throw new FormulaTokenException();
		}
	}

	internal uint ToUInt()
	{
		double num = 0.0;
		uint num2 = 0u;
		try
		{
			num = Convert.ToDouble(tokenValue, CultureInfo.InvariantCulture);
			num = ((num > 0.0) ? Math.Floor(num) : Math.Ceiling(num));
			num = ((!(num >= 0.0)) ? (Math.Ceiling(num) % 65536.0 + 65535.0 + 1.0) : (Math.Floor(num) % 65536.0));
			return Convert.ToUInt32(num, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			if (IsBoolean())
			{
				return Convert.ToUInt32(ToBool(), CultureInfo.InvariantCulture);
			}
			ULS.SendTraceTag(909208442u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Invalid format when converting token {0} to UInt", tokenValue);
			throw new InvalidOperationException();
		}
		catch (InvalidCastException)
		{
			ULS.SendTraceTag(909208624u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Invalid cast when converting token {0} to UInt", tokenValue);
			throw new InvalidOperationException();
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(909208625u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Overflow when converting token {0} to UInt", tokenValue);
			throw new InvalidOperationException();
		}
	}

	internal long ToLong()
	{
		double num = 0.0;
		long num2 = 0L;
		try
		{
			num = Convert.ToDouble(tokenValue, CultureInfo.InvariantCulture);
			num = ((num > 0.0) ? Math.Floor(num) : Math.Ceiling(num));
			return Convert.ToInt64(num, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			if (IsBoolean())
			{
				return Convert.ToInt64(ToBool(), CultureInfo.InvariantCulture);
			}
			throw new FormulaTokenException();
		}
		catch (InvalidCastException)
		{
			throw new FormulaTokenException();
		}
		catch (OverflowException)
		{
			throw new FormulaTokenException();
		}
	}

	internal ulong ToULong()
	{
		double num = 0.0;
		ulong num2 = 0uL;
		try
		{
			num = Convert.ToDouble(tokenValue, CultureInfo.InvariantCulture);
			num = ((num > 0.0) ? Math.Floor(num) : Math.Ceiling(num));
			num = ((!(num >= 0.0)) ? (Math.Ceiling(num) % 4294967296.0 + 4294967295.0 + 1.0) : (Math.Floor(num) % 4294967296.0));
			return Convert.ToUInt64(num, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			if (IsBoolean())
			{
				return Convert.ToUInt64(ToBool(), CultureInfo.InvariantCulture);
			}
			throw new FormulaTokenException();
		}
		catch (InvalidCastException)
		{
			throw new FormulaTokenException();
		}
		catch (OverflowException)
		{
			throw new FormulaTokenException();
		}
	}

	internal double ToDouble()
	{
		double num = 0.0;
		try
		{
			return Convert.ToDouble(tokenValue, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			if (IsBoolean())
			{
				return Convert.ToDouble(ToBool(), CultureInfo.InvariantCulture);
			}
			throw new FormulaTokenException();
		}
		catch (InvalidCastException)
		{
			throw new FormulaTokenException();
		}
		catch (OverflowException)
		{
			throw new FormulaTokenException();
		}
	}

	internal float ToSingle()
	{
		float num = 0f;
		try
		{
			return Convert.ToSingle(tokenValue, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			if (IsBoolean())
			{
				return Convert.ToSingle(ToBool(), CultureInfo.InvariantCulture);
			}
			throw new FormulaTokenException();
		}
		catch (InvalidCastException)
		{
			throw new FormulaTokenException();
		}
		catch (OverflowException)
		{
			throw new FormulaTokenException();
		}
	}

	internal string ToXAMLBool()
	{
		string result = "0";
		try
		{
			result = Convert.ToString(ToInt(), CultureInfo.InvariantCulture);
		}
		catch (FormulaTokenException)
		{
			ULS.SendTraceTag(909209206u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Invalid formula when converting token {0} to XAML bool", tokenValue);
		}
		return result;
	}

	internal string ToXAMLVisibility()
	{
		string result = "Visible";
		try
		{
			result = (ToBool() ? "Collapsed" : "Visible");
		}
		catch (FormulaTokenException)
		{
			ULS.SendTraceTag(909209655u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Invalid formula when converting token {0} to XAML visibility", tokenValue);
		}
		return result;
	}

	internal string ToXAMLColor(PublishedDiagram publishedDiagram)
	{
		string result = "";
		try
		{
			if (tokenType != PTGType.ptgColorRGB && publishedDiagram != null)
			{
				int index = checked((int)Math.Floor(ToDouble()));
				tokenValue = publishedDiagram.VGSDataGraphic.ColorTable.GetColorFromIndex(index);
				tokenType = PTGType.ptgColorRGB;
			}
			string text = ((!(tokenValue.GetType() == typeof(Color))) ? ToInt().ToString("X8", CultureInfo.InvariantCulture) : ((Color)tokenValue).Name);
			result = "#" + text;
		}
		catch (FormulaTokenException)
		{
			ULS.SendTraceTag(909209656u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Invalid formula when converting token {0} to XAML color", tokenValue);
		}
		return result;
	}

	internal DataGraphicRecalcColor.FillPatterns ToFillPattern()
	{
		DataGraphicRecalcColor.FillPatterns result = DataGraphicRecalcColor.FillPatterns.SolidPattern;
		try
		{
			int num = ToInt();
			result = (DataGraphicRecalcColor.FillPatterns)num;
		}
		catch (FormulaTokenException)
		{
			ULS.SendTraceTag(909209657u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Invalid formula when converting token {0} to Fill Pattern", tokenValue);
		}
		return result;
	}

	internal bool GetTokenAsXAMLValue(XAMLType xamlType, PublishedDiagram publishedDiagram, out string newValue)
	{
		switch (xamlType)
		{
		case XAMLType.Color:
			newValue = ToXAMLColor(publishedDiagram);
			if (newValue.Length == 0)
			{
				return false;
			}
			break;
		case XAMLType.Bool:
			newValue = ToXAMLBool();
			break;
		case XAMLType.Visibility:
			newValue = ToXAMLVisibility();
			break;
		default:
			newValue = ToStringVal();
			break;
		}
		return true;
	}

	internal void ConvertToInternalUnits()
	{
		try
		{
			double num = ToDouble();
			tokenValue = ConvertToInternalUnits(num, tokenType, degree);
		}
		catch (FormulaTokenException)
		{
		}
	}
}
