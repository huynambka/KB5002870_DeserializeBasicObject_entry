using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

internal static class ShapeSheetLibrary
{
	internal class ShapeSheetFunctionDictionary : Dictionary<string, ShapeSheetFunction>
	{
		private ShapeSheetFunctions ssfuncs;

		internal void AddFunction(string name, EvaluateFunctionMethod evalFunction, int minArgs, string initArgFormat, bool isErrOK)
		{
			Add(name, new ShapeSheetFunction(name, evalFunction, minArgs, initArgFormat, isErrOK));
		}

		internal void AddFunctionWithPage(string name, EvaluateFunctionWithPageMethod evalFunction, int minArgs, string initArgFormat, bool isErrOK)
		{
			Add(name, new ShapeSheetFunction(name, evalFunction, minArgs, initArgFormat, isErrOK));
		}

		internal void AddFunctionWithPageAndUpdater(string name, EvaluateFunctionWithPageAndUpdaterMethod evalFunction, int minArgs, string initArgFormat, bool isErrOK)
		{
			Add(name, new ShapeSheetFunction(name, evalFunction, minArgs, initArgFormat, isErrOK));
		}

		internal void Load()
		{
			ULS.SendTraceTag(1647601971u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering ShapeSheetFunctionDictionary.Load");
			ssfuncs = new ShapeSheetFunctions();
			AddFunction("3", ssfuncs.Add, 2, "VTT", isErrOK: false);
			AddFunction("4", ssfuncs.Sub, 2, "VTT", isErrOK: false);
			AddFunction("5", ssfuncs.Mul, 2, "VTT", isErrOK: false);
			AddFunction("6", ssfuncs.Div, 2, "VTT", isErrOK: false);
			AddFunction("7", ssfuncs.Pow, 2, "TTB", isErrOK: false);
			AddFunction("8", ssfuncs.Concat, 2, "SSS", isErrOK: false);
			AddFunction("9", ssfuncs.LTfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("10", ssfuncs.LEfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("11", ssfuncs.EQfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("12", ssfuncs.GEfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("13", ssfuncs.GTfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("14", ssfuncs.NEfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("18", ssfuncs.UPlus, 1, "BB", isErrOK: false);
			AddFunction("19", ssfuncs.UMinus, 1, "BB", isErrOK: false);
			AddFunction("20", ssfuncs.Percent, 1, "VB", isErrOK: false);
			AddFunction("21", ssfuncs.LTexact, 2, "ATT", isErrOK: false);
			AddFunction("22", ssfuncs.LEexact, 2, "ATT", isErrOK: false);
			AddFunction("23", ssfuncs.EQexact, 2, "ATT", isErrOK: false);
			AddFunction("24", ssfuncs.GEexact, 2, "ATT", isErrOK: false);
			AddFunction("25", ssfuncs.GTexact, 2, "ATT", isErrOK: false);
			AddFunction("26", ssfuncs.NEexact, 2, "ATT", isErrOK: false);
			AddFunction("_ADD", ssfuncs.Add, 2, "VTT", isErrOK: false);
			AddFunction("_SUB", ssfuncs.Sub, 2, "VTT", isErrOK: false);
			AddFunction("_MUL", ssfuncs.Mul, 2, "VTT", isErrOK: false);
			AddFunction("_DIV", ssfuncs.Div, 2, "VTT", isErrOK: false);
			AddFunction("_UPLUS", ssfuncs.UPlus, 1, "BB", isErrOK: false);
			AddFunction("_UMINUS", ssfuncs.UMinus, 1, "BB", isErrOK: false);
			AddFunction("_PCT", ssfuncs.Percent, 1, "VB", isErrOK: false);
			AddFunction("SUM", ssfuncs.Sum, 1, "BBB", isErrOK: false);
			AddFunction("MAX", ssfuncs.Max, 1, "TTT", isErrOK: false);
			AddFunction("MIN", ssfuncs.Min, 1, "TTT", isErrOK: false);
			AddFunction("PNT", ssfuncs.NoOp, 2, "TTT", isErrOK: false);
			AddFunction("ABS", ssfuncs.Abs, 1, "BB", isErrOK: false);
			AddFunction("POW", ssfuncs.Pow, 2, "TTB", isErrOK: false);
			AddFunction("SQRT", ssfuncs.Sqrt, 1, "TT", isErrOK: false);
			AddFunction("ATAN2", ssfuncs.Atan2, 2, "VBB", isErrOK: false);
			AddFunction("PI", ssfuncs.Pi, 0, "B", isErrOK: false);
			AddFunction("RAD", ssfuncs.Rad, 1, "TT", isErrOK: false);
			AddFunction("DEG", ssfuncs.Deg, 1, "TT", isErrOK: false);
			AddFunction("IF", ssfuncs.NoOp, 0, "TATT", isErrOK: false);
			AddFunction("_FLT", ssfuncs.LTfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("_FLE", ssfuncs.LEfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("_FEQ", ssfuncs.EQfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("_FGE", ssfuncs.GEfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("_FGT", ssfuncs.GTfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("_FNE", ssfuncs.NEfuzzy, 2, "ATT", isErrOK: false);
			AddFunction("AND", ssfuncs.And, 1, "AB", isErrOK: false);
			AddFunction("OR", ssfuncs.Or, 1, "AB", isErrOK: false);
			AddFunction("NOT", ssfuncs.Not, 1, "AA", isErrOK: false);
			AddFunction("BITAND", ssfuncs.BitAnd, 2, "HHH", isErrOK: false);
			AddFunction("BITOR", ssfuncs.BitOr, 2, "HHH", isErrOK: false);
			AddFunction("BITXOR", ssfuncs.BitXor, 2, "HHH", isErrOK: false);
			AddFunction("BITNOT", ssfuncs.BitNot, 1, "HH", isErrOK: false);
			AddFunction("COS", ssfuncs.Cos, 1, "VB", isErrOK: false);
			AddFunction("COSH", ssfuncs.CosH, 1, "VB", isErrOK: false);
			AddFunction("SIN", ssfuncs.Sin, 1, "VB", isErrOK: false);
			AddFunction("SINH", ssfuncs.SinH, 1, "VB", isErrOK: false);
			AddFunction("TAN", ssfuncs.Tan, 1, "VB", isErrOK: false);
			AddFunction("TANH", ssfuncs.TanH, 1, "VB", isErrOK: false);
			AddFunction("LN", ssfuncs.Ln, 1, "TT", isErrOK: false);
			AddFunction("LOG10", ssfuncs.Log10, 1, "TT", isErrOK: false);
			AddFunction("RAND", ssfuncs.Rand, 0, "B", isErrOK: false);
			AddFunctionWithPageAndUpdater("TEXTHEIGHT", ssfuncs.TextHeight, 4, "TTTTB", isErrOK: false);
			AddFunctionWithPageAndUpdater("TEXTWIDTH", ssfuncs.TextWidth, 4, "TTTTB", isErrOK: false);
			AddFunction("DATE", ssfuncs.Date, 3, "VHII", isErrOK: false);
			AddFunction("TIME", ssfuncs.Time, 3, "VHHH", isErrOK: false);
			AddFunction("NOW", ssfuncs.Now, 0, "V", isErrOK: false);
			AddFunction("INT", ssfuncs.Int, 1, "TT", isErrOK: false);
			AddFunction("ROUND", ssfuncs.Round, 2, "TTI", isErrOK: false);
			AddFunction("TRUNC", ssfuncs.Trunc, 2, "TTI", isErrOK: false);
			AddFunction("GUARD", ssfuncs.NoOp, 0, "TT", isErrOK: false);
			AddFunction("MAGNITUDE", ssfuncs.Magnitude, 4, "VBTBT", isErrOK: false);
			AddFunction("_ELT", ssfuncs.LTexact, 2, "ATT", isErrOK: false);
			AddFunction("_ELE", ssfuncs.LEexact, 2, "ATT", isErrOK: false);
			AddFunction("_EEQ", ssfuncs.EQexact, 2, "ATT", isErrOK: false);
			AddFunction("_EGE", ssfuncs.GEexact, 2, "ATT", isErrOK: false);
			AddFunction("_EGT", ssfuncs.GTexact, 2, "ATT", isErrOK: false);
			AddFunction("_ENE", ssfuncs.NEexact, 2, "ATT", isErrOK: false);
			AddFunction("_CAT", ssfuncs.Concat, 2, "SSS", isErrOK: false);
			AddFunction("ACOS", ssfuncs.ACos, 1, "VB", isErrOK: false);
			AddFunction("ASIN", ssfuncs.ASin, 1, "VB", isErrOK: false);
			AddFunction("ATAN", ssfuncs.ATan, 1, "VB", isErrOK: false);
			AddFunction("SIGN", ssfuncs.Sign, 1, "BBB", isErrOK: false);
			AddFunction("INTUP", ssfuncs.Intup, 1, "TT", isErrOK: false);
			AddFunction("ANG360", ssfuncs.Ang360, 1, "TT", isErrOK: false);
			AddFunction("FLOOR", ssfuncs.Floor, 1, "TTT", isErrOK: false);
			AddFunction("CEILING", ssfuncs.Ceiling, 1, "TTT", isErrOK: false);
			AddFunction("MODULUS", ssfuncs.Modulus, 2, "TTB", isErrOK: false);
			AddFunction("CHAR", ssfuncs.Char, 1, "VH", isErrOK: false);
			AddFunction("LOOKUP", ssfuncs.Lookup, 2, "ITTT", isErrOK: false);
			AddFunction("INDEX", ssfuncs.Index, 2, "TITTT", isErrOK: true);
			AddFunction("RGB", ssfuncs.RGBValue, 3, "VHHH", isErrOK: false);
			AddFunction("HSL", ssfuncs.HSL, 3, "VHHH", isErrOK: false);
			AddFunctionWithPage("HUE", ssfuncs.Hue, 1, "HT", isErrOK: false);
			AddFunctionWithPage("SAT", ssfuncs.Sat, 1, "HT", isErrOK: false);
			AddFunctionWithPage("LUM", ssfuncs.Lum, 1, "HT", isErrOK: false);
			AddFunction("DATEVALUE", ssfuncs.DateValue, 1, "VTT", isErrOK: false);
			AddFunction("TIMEVALUE", ssfuncs.TimeValue, 1, "VTT", isErrOK: false);
			AddFunction("DATETIME", ssfuncs.DateTimeValue, 1, "VTT", isErrOK: false);
			AddFunction("HOUR", ssfuncs.Hour, 1, "VTT", isErrOK: false);
			AddFunction("MINUTE", ssfuncs.Minute, 1, "VTT", isErrOK: false);
			AddFunction("SECOND", ssfuncs.Second, 1, "VTT", isErrOK: false);
			AddFunction("YEAR", ssfuncs.Year, 1, "VTT", isErrOK: false);
			AddFunction("MONTH", ssfuncs.Month, 1, "VTT", isErrOK: false);
			AddFunction("DAY", ssfuncs.Day, 1, "VTT", isErrOK: false);
			AddFunction("WEEKDAY", ssfuncs.WeekDay, 1, "VTT", isErrOK: false);
			AddFunction("DAYOFYEAR", ssfuncs.DayOfYear, 1, "VTT", isErrOK: false);
			AddFunction("CY", ssfuncs.CY, 3, "VTTT", isErrOK: false);
			AddFunction("UPPER", ssfuncs.Upper, 1, "SS", isErrOK: false);
			AddFunction("LOWER", ssfuncs.Lower, 1, "SS", isErrOK: false);
			AddFunctionWithPage("FORMATEX", ssfuncs.FormatEx, 6, "VTTTTTT", isErrOK: true);
			AddFunction("INTERSECTX", ssfuncs.IntersectX, 6, "VTTTTTT", isErrOK: false);
			AddFunction("INTERSECTY", ssfuncs.IntersectY, 6, "VTTTTTT", isErrOK: false);
			AddFunction("STRSAME", ssfuncs.StrSame, 2, "ASSA", isErrOK: false);
			AddFunction("STRSAMEEX", ssfuncs.StrSameEx, 4, "ASSJJ", isErrOK: false);
			AddFunction("FIND", ssfuncs.Find, 2, "VSSTA", isErrOK: false);
			AddFunction("LEFT", ssfuncs.Left, 1, "VSH", isErrOK: false);
			AddFunction("LEN", ssfuncs.Len, 1, "VS", isErrOK: false);
			AddFunction("MID", ssfuncs.Mid, 3, "VSJJ", isErrOK: false);
			AddFunction("REPLACE", ssfuncs.Replace, 4, "VSJJS", isErrOK: false);
			AddFunction("RIGHT", ssfuncs.Right, 1, "VSH", isErrOK: false);
			AddFunction("TRIM", ssfuncs.Trim, 1, "VS", isErrOK: false);
			AddFunction("BOUND", ssfuncs.Bound, 5, "VTHBBB", isErrOK: false);
			AddFunction("SUBSTITUTE", ssfuncs.Substitute, 3, "VSSSTA", isErrOK: false);
			AddFunction("SETATREF", ssfuncs.SetAtRef, 1, "VTTA", isErrOK: false);
			AddFunction("SETATREFEXPR", ssfuncs.SetAtRef, 0, "VT", isErrOK: false);
			AddFunction("SETATREFEVAL", ssfuncs.SetAtRef, 1, "VT", isErrOK: false);
			AddFunction("THEME", ssfuncs.NoOp, 0, "VT", isErrOK: false);
			AddFunctionWithPage("TINT", ssfuncs.Tint, 2, "VTI", isErrOK: false);
			AddFunctionWithPage("SHADE", ssfuncs.Shade, 2, "VTI", isErrOK: false);
			AddFunctionWithPage("TONE", ssfuncs.Tone, 2, "VTI", isErrOK: false);
			AddFunctionWithPage("LUMDIFF", ssfuncs.LumDiff, 2, "ITT", isErrOK: false);
			AddFunctionWithPage("SATDIFF", ssfuncs.SatDiff, 2, "ITT", isErrOK: false);
			AddFunctionWithPage("HUEDIFF", ssfuncs.HueDiff, 2, "ITT", isErrOK: false);
			AddFunctionWithPage("BLEND", ssfuncs.Blend, 3, "VTTB", isErrOK: false);
			AddFunction("THEMEGUARD", ssfuncs.NoOp, 0, "TT", isErrOK: false);
			AddFunction("CELLISTHEMED", ssfuncs.NoOp, 0, "AA", isErrOK: false);
			AddFunctionWithPage("MSOTINT", ssfuncs.SSMsoTint, 2, "VTI", isErrOK: false);
			AddFunctionWithPage("MSOSHADE", ssfuncs.SSMsoShade, 2, "VTI", isErrOK: false);
			AddFunction("ISERROR", ssfuncs.IsError, 1, "AT", isErrOK: true);
			AddFunction("ISERR", ssfuncs.IsErr, 1, "AT", isErrOK: true);
			AddFunction("ISERRNA", ssfuncs.IsErrNA, 1, "AT", isErrOK: true);
			AddFunction("ISERRVALUE", ssfuncs.IsErrValue, 1, "AT", isErrOK: true);
			AddFunction("NA", ssfuncs.NA, 0, "V", isErrOK: false);
		}
	}

	private static ShapeSheetFunctionDictionary shapeSheetDictionary;

	static ShapeSheetLibrary()
	{
		object obj = new object();
		lock (obj)
		{
			shapeSheetDictionary = new ShapeSheetFunctionDictionary();
			shapeSheetDictionary.Load();
		}
	}

	internal static bool FindFunction(string functionName, out ShapeSheetFunction shapeSheetFunction)
	{
		bool result = false;
		shapeSheetFunction = null;
		if (shapeSheetDictionary.TryGetValue(functionName, out shapeSheetFunction))
		{
			result = true;
		}
		return result;
	}
}
