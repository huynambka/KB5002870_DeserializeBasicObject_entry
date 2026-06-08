using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Calculation;

internal static class ShapeSheetLibrary
{
	internal struct ShapeSheetFunctionDictionary
	{
		private readonly ShapeSheetFunctions ssfuncs;

		private readonly List<ShapeSheetFunction> idTable;

		private readonly Dictionary<string, ShapeSheetFunction> nameTable;

		internal ShapeSheetFunctionDictionary(List<ShapeSheetFunction> idTable, Dictionary<string, ShapeSheetFunction> nameTable)
		{
			ssfuncs = new ShapeSheetFunctions();
			this.idTable = idTable;
			this.nameTable = nameTable;
		}

		internal ShapeSheetFunction GetFunctionInfo(string functionName)
		{
			if (nameTable.TryGetValue(functionName, out var value))
			{
				return value;
			}
			return null;
		}

		internal ShapeSheetFunction GetFunctionInfo(int functionID)
		{
			if (functionID >= 0 && functionID < idTable.Count)
			{
				return idTable[functionID];
			}
			return null;
		}

		internal void AddFunctionWithContext(string name, EvaluateFunctionWithContextMethod evalFunction, int minArgs, char[] initArgFormat, bool isFixed)
		{
			int count = idTable.Count;
			string initArgFormat2 = new string(initArgFormat);
			ShapeSheetFunction shapeSheetFunction = new ShapeSheetFunction(count, name, evalFunction, minArgs, initArgFormat2, isFixed);
			idTable.Add(shapeSheetFunction);
			nameTable.Add(shapeSheetFunction.FunctionName, shapeSheetFunction);
		}

		internal void AddFunctionWithContext(string name, EvaluateFunctionWithContextMethod evalFunction, int minArgs, char[] initArgFormat, bool isFixed, bool isFunctionRefOk)
		{
			int count = idTable.Count;
			string initArgFormat2 = new string(initArgFormat);
			ShapeSheetFunction shapeSheetFunction = new ShapeSheetFunction(count, name, evalFunction, minArgs, initArgFormat2, isFixed, isErrOK: false, isFunctionRefOk);
			idTable.Add(shapeSheetFunction);
			nameTable.Add(shapeSheetFunction.FunctionName, shapeSheetFunction);
		}

		internal void AddFunctionWithContext(string name, EvaluateFunctionWithContextMethod evalFunction, int minArgs, char[] initArgFormat, bool isFixed, bool isFunctionRefOk, bool isErrOk)
		{
			int count = idTable.Count;
			string initArgFormat2 = new string(initArgFormat);
			ShapeSheetFunction shapeSheetFunction = new ShapeSheetFunction(count, name, evalFunction, minArgs, initArgFormat2, isFixed, isErrOk, isFunctionRefOk);
			idTable.Add(shapeSheetFunction);
			nameTable.Add(shapeSheetFunction.FunctionName, shapeSheetFunction);
		}

		internal void Load()
		{
			char[] initArgFormat = new char[2] { 'A', 'A' };
			char[] initArgFormat2 = new char[3] { 'A', 'A', 'A' };
			char[] initArgFormat3 = new char[2] { 'A', 'T' };
			char[] initArgFormat4 = new char[3] { 'A', 'T', 'T' };
			char[] initArgFormat5 = new char[4] { 'A', 'S', 'S', 'A' };
			char[] initArgFormat6 = new char[5] { 'A', 'S', 'S', 'K', 'K' };
			char[] initArgFormat7 = new char[1] { 'B' };
			char[] initArgFormat8 = new char[2] { 'B', 'B' };
			char[] initArgFormat9 = new char[3] { 'B', 'B', 'B' };
			char[] initArgFormat10 = new char[3] { 'I', 'T', 'T' };
			char[] initArgFormat11 = new char[4] { 'I', 'T', 'T', 'T' };
			char[] initArgFormat12 = new char[1] { 'H' };
			char[] initArgFormat13 = new char[2] { 'H', 'H' };
			char[] initArgFormat14 = new char[3] { 'H', 'H', 'H' };
			char[] initArgFormat15 = new char[2] { 'H', 'T' };
			char[] initArgFormat16 = new char[2] { 'S', 'S' };
			char[] initArgFormat17 = new char[3] { 'S', 'S', 'S' };
			char[] initArgFormat18 = new char[2] { 'T', 'T' };
			char[] initArgFormat19 = new char[3] { 'T', 'T', 'T' };
			char[] initArgFormat20 = new char[4] { 'T', 'T', 'T', 'T' };
			char[] initArgFormat21 = new char[4] { 'T', 'A', 'T', 'T' };
			char[] initArgFormat22 = new char[3] { 'T', 'T', 'B' };
			char[] initArgFormat23 = new char[4] { 'T', 'T', 'B', 'B' };
			char[] initArgFormat24 = new char[3] { 'T', 'T', 'I' };
			char[] initArgFormat25 = new char[5] { 'T', 'I', 'T', 'T', 'T' };
			char[] initArgFormat26 = new char[3] { 'T', 'T', 'H' };
			char[] initArgFormat27 = new char[1] { 'V' };
			char[] initArgFormat28 = new char[2] { 'V', 'B' };
			char[] initArgFormat29 = new char[3] { 'V', 'B', 'B' };
			char[] initArgFormat30 = new char[5] { 'V', 'B', 'T', 'B', 'T' };
			char[] initArgFormat31 = new char[2] { 'V', 'T' };
			char[] initArgFormat32 = new char[3] { 'V', 'T', 'T' };
			char[] initArgFormat33 = new char[3] { 'V', 'T', 'H' };
			char[] initArgFormat34 = new char[4] { 'V', 'T', 'T', 'A' };
			char[] initArgFormat35 = new char[4] { 'V', 'T', 'T', 'B' };
			char[] initArgFormat36 = new char[7] { 'V', 'T', 'T', 'T', 'T', 'T', 'T' };
			char[] initArgFormat37 = new char[3] { 'V', 'T', 'I' };
			char[] initArgFormat38 = new char[6] { 'V', 'T', 'H', 'B', 'B', 'B' };
			char[] initArgFormat39 = new char[2] { 'V', 'S' };
			char[] initArgFormat40 = new char[3] { 'V', 'S', 'K' };
			char[] initArgFormat41 = new char[4] { 'V', 'S', 'K', 'K' };
			char[] initArgFormat42 = new char[5] { 'V', 'S', 'K', 'K', 'S' };
			char[] initArgFormat43 = new char[5] { 'V', 'S', 'S', 'T', 'A' };
			char[] initArgFormat44 = new char[6] { 'V', 'S', 'S', 'S', 'T', 'A' };
			char[] initArgFormat45 = new char[2] { 'V', 'H' };
			char[] initArgFormat46 = new char[4] { 'V', 'H', 'I', 'I' };
			char[] initArgFormat47 = new char[4] { 'V', 'H', 'H', 'H' };
			AddFunctionWithContext(null, ssfuncs.UPlus, 1, initArgFormat8, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.UMinus, 1, initArgFormat8, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.Percent, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.Pow, 2, initArgFormat22, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.Mul, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.Div, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.Add, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.Sub, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.Concat, 2, initArgFormat17, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.LTfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.LEfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.GEfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.GTfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.LTexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.LEexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.GTexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.GEexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.EQfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.NEfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.EQexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext(null, ssfuncs.NEexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("SETATREF", ssfuncs.SetAtRef, 1, initArgFormat34, isFixed: false);
			AddFunctionWithContext("GUARD", ssfuncs.PassThrough, 1, initArgFormat31, isFixed: true);
			AddFunctionWithContext("BOUND", ssfuncs.Bound, 5, initArgFormat38, isFixed: false);
			AddFunctionWithContext("SHEETREF", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("CONTAINERSHEETREF", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("LISTSHEETREF", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("PAGENUMBER", ssfuncs.PageNum, 0, initArgFormat31, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("PAGENAME", ssfuncs.CurPageName, 0, initArgFormat31, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("_ADD", ssfuncs.Add, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext("_SUB", ssfuncs.Sub, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext("_MUL", ssfuncs.Mul, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext("_DIV", ssfuncs.Div, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext("_UPLUS", ssfuncs.UPlus, 1, initArgFormat8, isFixed: true);
			AddFunctionWithContext("_UMINUS", ssfuncs.UMinus, 1, initArgFormat8, isFixed: true);
			AddFunctionWithContext("_PCT", ssfuncs.Percent, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("POW", ssfuncs.Pow, 2, initArgFormat22, isFixed: true);
			AddFunctionWithContext("_FLT", ssfuncs.LTfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_FLE", ssfuncs.LEfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_FEQ", ssfuncs.EQfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_FGE", ssfuncs.GEfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_FGT", ssfuncs.GTfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_FNE", ssfuncs.NEfuzzy, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_ELT", ssfuncs.LTexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_ELE", ssfuncs.LEexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_EEQ", ssfuncs.EQexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_EGE", ssfuncs.GEexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_EGT", ssfuncs.GTexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_ENE", ssfuncs.NEexact, 2, initArgFormat4, isFixed: true);
			AddFunctionWithContext("_CAT", ssfuncs.Concat, 2, initArgFormat17, isFixed: true);
			AddFunctionWithContext("SUM", ssfuncs.Sum, 1, initArgFormat9, isFixed: false);
			AddFunctionWithContext("MAX", ssfuncs.Max, 1, initArgFormat19, isFixed: false);
			AddFunctionWithContext("MIN", ssfuncs.Min, 1, initArgFormat19, isFixed: false);
			AddFunctionWithContext("ABS", ssfuncs.Abs, 1, initArgFormat8, isFixed: true);
			AddFunctionWithContext("SQRT", ssfuncs.Sqrt, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("LN", ssfuncs.Ln, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("LOG10", ssfuncs.Log10, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("RAND", ssfuncs.Rand, 0, initArgFormat7, isFixed: true);
			AddFunctionWithContext("INT", ssfuncs.Int, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("ROUND", ssfuncs.Round, 2, initArgFormat24, isFixed: true);
			AddFunctionWithContext("TRUNC", ssfuncs.Trunc, 2, initArgFormat24, isFixed: true);
			AddFunctionWithContext("MAGNITUDE", ssfuncs.Magnitude, 4, initArgFormat30, isFixed: true);
			AddFunctionWithContext("INTUP", ssfuncs.Intup, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("FLOOR", ssfuncs.Floor, 1, initArgFormat19, isFixed: false);
			AddFunctionWithContext("CEILING", ssfuncs.Ceiling, 1, initArgFormat19, isFixed: false);
			AddFunctionWithContext("MODULUS", ssfuncs.Modulus, 2, initArgFormat22, isFixed: true);
			AddFunctionWithContext("INTERSECTX", ssfuncs.IntersectX, 6, initArgFormat36, isFixed: true);
			AddFunctionWithContext("INTERSECTY", ssfuncs.IntersectY, 6, initArgFormat36, isFixed: true);
			AddFunctionWithContext("ANG360", ssfuncs.Ang360, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("COS", ssfuncs.Cos, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("COSH", ssfuncs.CosH, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("SIN", ssfuncs.Sin, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("SINH", ssfuncs.SinH, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("TAN", ssfuncs.Tan, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("TANH", ssfuncs.TanH, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("ATAN2", ssfuncs.Atan2, 2, initArgFormat29, isFixed: true);
			AddFunctionWithContext("ATAN", ssfuncs.ATan, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("ACOS", ssfuncs.ACos, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("ASIN", ssfuncs.ASin, 1, initArgFormat28, isFixed: true);
			AddFunctionWithContext("SIGN", ssfuncs.Sign, 1, initArgFormat9, isFixed: false);
			AddFunctionWithContext("PI", ssfuncs.Pi, 0, initArgFormat7, isFixed: true);
			AddFunctionWithContext("RAD", ssfuncs.Rad, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("DEG", ssfuncs.Deg, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("AND", ssfuncs.And, 1, initArgFormat2, isFixed: false);
			AddFunctionWithContext("OR", ssfuncs.Or, 1, initArgFormat2, isFixed: false);
			AddFunctionWithContext("NOT", ssfuncs.Not, 1, initArgFormat, isFixed: true);
			AddFunctionWithContext("BITAND", ssfuncs.BitAnd, 2, initArgFormat14, isFixed: true);
			AddFunctionWithContext("BITOR", ssfuncs.BitOr, 2, initArgFormat14, isFixed: true);
			AddFunctionWithContext("BITXOR", ssfuncs.BitXor, 2, initArgFormat14, isFixed: true);
			AddFunctionWithContext("BITNOT", ssfuncs.BitNot, 1, initArgFormat13, isFixed: true);
			AddFunctionWithContext("CY", ssfuncs.CY, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("DATE", ssfuncs.Date, 3, initArgFormat46, isFixed: true);
			AddFunctionWithContext("TIME", ssfuncs.Time, 3, initArgFormat47, isFixed: true);
			AddFunctionWithContext("NOW", ssfuncs.Now, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("DATEVALUE", ssfuncs.DateValue, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("TIMEVALUE", ssfuncs.TimeValue, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("DATETIME", ssfuncs.DateTimeValue, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("HOUR", ssfuncs.Hour, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("MINUTE", ssfuncs.Minute, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("SECOND", ssfuncs.Second, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("YEAR", ssfuncs.Year, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("MONTH", ssfuncs.Month, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("DAY", ssfuncs.Day, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("WEEKDAY", ssfuncs.WeekDay, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("DAYOFYEAR", ssfuncs.DayOfYear, 1, initArgFormat32, isFixed: false);
			AddFunctionWithContext("CHAR", ssfuncs.Char, 1, initArgFormat45, isFixed: true);
			AddFunctionWithContext("LOOKUP", ssfuncs.Lookup, 2, initArgFormat11, isFixed: false);
			AddFunctionWithContext("STRSAME", ssfuncs.StrSame, 2, initArgFormat5, isFixed: false);
			AddFunctionWithContext("STRSAMEEX", ssfuncs.StrSameEx, 4, initArgFormat6, isFixed: true);
			AddFunctionWithContext("INDEX", ssfuncs.Index, 2, initArgFormat25, isFixed: false);
			AddFunctionWithContext("FORMAT", ssfuncs.Format, 2, initArgFormat32, isFixed: true);
			AddFunctionWithContext("FORMATEX", ssfuncs.FormatEx, 2, initArgFormat36, isFixed: false);
			AddFunctionWithContext("FIELDPICTURE", ssfuncs.FieldPicture, 1, initArgFormat31, isFixed: true);
			AddFunctionWithContext("FIND", ssfuncs.Find, 2, initArgFormat43, isFixed: false);
			AddFunctionWithContext("LEFT", ssfuncs.Left, 1, initArgFormat40, isFixed: false);
			AddFunctionWithContext("LEN", ssfuncs.Len, 1, initArgFormat39, isFixed: true);
			AddFunctionWithContext("MID", ssfuncs.Mid, 3, initArgFormat41, isFixed: true);
			AddFunctionWithContext("REPLACE", ssfuncs.Replace, 4, initArgFormat42, isFixed: true);
			AddFunctionWithContext("RIGHT", ssfuncs.Right, 1, initArgFormat40, isFixed: false);
			AddFunctionWithContext("TRIM", ssfuncs.Trim, 1, initArgFormat39, isFixed: true);
			AddFunctionWithContext("SUBSTITUTE", ssfuncs.Substitute, 3, initArgFormat44, isFixed: false);
			AddFunctionWithContext("UPPER", ssfuncs.Upper, 1, initArgFormat16, isFixed: true);
			AddFunctionWithContext("LOWER", ssfuncs.Lower, 1, initArgFormat16, isFixed: true);
			AddFunctionWithContext("NA", ssfuncs.NA, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("REF", ssfuncs.REF, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("ISERROR", ssfuncs.IsError, 1, initArgFormat3, isFixed: true, isFunctionRefOk: false, isErrOk: true);
			AddFunctionWithContext("ISERR", ssfuncs.IsErr, 1, initArgFormat3, isFixed: true, isFunctionRefOk: false, isErrOk: true);
			AddFunctionWithContext("ISERRNA", ssfuncs.IsErrNA, 1, initArgFormat3, isFixed: true, isFunctionRefOk: false, isErrOk: true);
			AddFunctionWithContext("ISERRVALUE", ssfuncs.IsErrValue, 1, initArgFormat3, isFixed: true, isFunctionRefOk: false, isErrOk: true);
			AddFunctionWithContext("RGB", ssfuncs.RGBValue, 3, initArgFormat47, isFixed: true);
			AddFunctionWithContext("HSL", ssfuncs.HSL, 3, initArgFormat47, isFixed: true);
			AddFunctionWithContext("HUE", ssfuncs.Hue, 1, initArgFormat15, isFixed: true);
			AddFunctionWithContext("SAT", ssfuncs.Sat, 1, initArgFormat15, isFixed: true);
			AddFunctionWithContext("LUM", ssfuncs.Lum, 1, initArgFormat15, isFixed: true);
			AddFunctionWithContext("TINT", ssfuncs.Tint, 2, initArgFormat37, isFixed: true);
			AddFunctionWithContext("SHADE", ssfuncs.Shade, 2, initArgFormat37, isFixed: true);
			AddFunctionWithContext("TONE", ssfuncs.Tone, 2, initArgFormat37, isFixed: true);
			AddFunctionWithContext("LUMDIFF", ssfuncs.LumDiff, 2, initArgFormat10, isFixed: true);
			AddFunctionWithContext("SATDIFF", ssfuncs.SatDiff, 2, initArgFormat10, isFixed: true);
			AddFunctionWithContext("HUEDIFF", ssfuncs.HueDiff, 2, initArgFormat10, isFixed: true);
			AddFunctionWithContext("BLEND", ssfuncs.Blend, 3, initArgFormat35, isFixed: true);
			AddFunctionWithContext("MSOTINT", ssfuncs.SSMsoTint, 2, initArgFormat37, isFixed: true);
			AddFunctionWithContext("MSOSHADE", ssfuncs.SSMsoShade, 2, initArgFormat37, isFixed: true);
			AddFunctionWithContext("PNT", ssfuncs.Pnt, 2, initArgFormat19, isFixed: true);
			AddFunctionWithContext("PNTX", ssfuncs.PntXPart, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("PNTY", ssfuncs.PntYPart, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("IF", ssfuncs.IfThenElse, 3, initArgFormat21, isFixed: true);
			AddFunctionWithContext("IFERROR", ssfuncs.IfError, 2, initArgFormat19, isFixed: true, isFunctionRefOk: false, isErrOk: true);
			AddFunctionWithContext("UNICHAR", ssfuncs.UniChar, 1, initArgFormat45, isFixed: true);
			AddFunctionWithContext("GRAVITY", ssfuncs.Gravity, 1, initArgFormat23, isFixed: false);
			AddFunctionWithContext("LOC", ssfuncs.Loc, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("PAR", ssfuncs.Par, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("LOCTOLOC", ssfuncs.LocToLoc, 3, initArgFormat20, isFixed: true);
			AddFunctionWithContext("LOCTOPAR", ssfuncs.LocToPar, 3, initArgFormat20, isFixed: true);
			AddFunctionWithContext("ANGLETOLOC", ssfuncs.AngToLoc, 3, initArgFormat20, isFixed: true);
			AddFunctionWithContext("ANGLETOPAR", ssfuncs.AngToPar, 3, initArgFormat20, isFixed: true);
			AddFunctionWithContext("BKGPAGENAME", ssfuncs.BkgPageName, 0, initArgFormat31, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("MASTERNAME", ssfuncs.ObjMastName, 0, initArgFormat31, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("ID", ssfuncs.ObjID, 0, initArgFormat31, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("NAME", ssfuncs.ObjName, 0, initArgFormat31, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("PAGECOUNT", ssfuncs.DocPageCount, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("DOCCREATION", ssfuncs.DocCreateDT, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("DOCLASTPRINT", ssfuncs.DocPrintDT, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("DOCLASTSAVE", ssfuncs.DocLastSaveDT, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("DOCLASTEDIT", ssfuncs.DocLastEditDT, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("DIRECTORY", ssfuncs.Directory, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("FILENAME", ssfuncs.Filename, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("HYPERLINKBASE", ssfuncs.DocHLBase, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("VERSION", ssfuncs.Version, 0, initArgFormat12, isFixed: true);
			AddFunctionWithContext("CREATOR", ssfuncs.DocCreator, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("DESCRIPTION", ssfuncs.DocDesc, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("KEYWORDS", ssfuncs.DocKeyWords, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("SUBJECT", ssfuncs.DocSubject, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("TITLE", ssfuncs.DocTitle, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("MANAGER", ssfuncs.DocManager, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("COMPANY", ssfuncs.DocCompany, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("CATEGORY", ssfuncs.DocCategory, 0, initArgFormat27, isFixed: true);
			AddFunctionWithContext("IS1D", ssfuncs.Is1D, 0, initArgFormat31, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("HASCATEGORY", ssfuncs.HasCategory, 1, initArgFormat3, isFixed: false, isFunctionRefOk: true);
			AddFunctionWithContext("SETATREFEXPR", ssfuncs.SetAtRefExpr, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("SETATREFEVAL", ssfuncs.PassThrough, 1, initArgFormat31, isFixed: true);
			AddFunctionWithContext("THEMEGUARD", ssfuncs.PassThrough, 1, initArgFormat31, isFixed: true);
			AddFunctionWithContext("GETVAL", ssfuncs.GetVal, 1, initArgFormat31, isFixed: true);
			AddFunctionWithContext("DEPENDSON", ssfuncs.DependsOn, 1, initArgFormat31, isFixed: false);
			AddFunctionWithContext("USE", ssfuncs.Use, 1, initArgFormat31, isFixed: false);
			AddFunctionWithContext("NURBS", ssfuncs.Nurbs, 4, initArgFormat31, isFixed: false);
			AddFunctionWithContext("POLYLINE", ssfuncs.Polyline, 2, initArgFormat31, isFixed: false);
			AddFunctionWithContext("ISTHEMED", ssfuncs.IsThemed, 0, initArgFormat3, isFixed: true);
			AddFunctionWithContext("THEMEVAL", ssfuncs.ThemeVal, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("THEMEPROP", ssfuncs.ThemeProp, 1, initArgFormat31, isFixed: true);
			AddFunctionWithContext("THEMECBV", ssfuncs.ThemeCBV, 2, initArgFormat33, isFixed: true);
			AddFunctionWithContext("TEXTWIDTH", ssfuncs.TextWidth, 1, initArgFormat22, isFixed: false);
			AddFunctionWithContext("TEXTHEIGHT", ssfuncs.TextHeight, 2, initArgFormat22, isFixed: false);
			AddFunctionWithContext("THEME", ssfuncs.Theme, 1, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CELLISTHEMED", ssfuncs.CellIsThemed, 1, initArgFormat, isFixed: true);
			AddFunctionWithContext("THEMERESTORE", ssfuncs.ThemeRestore, 1, initArgFormat31, isFixed: false);
			AddFunctionWithContext("SHAPETEXT", ssfuncs.ShapeText, 0, initArgFormat26, isFixed: false);
			AddFunctionWithContext("LANGUAGE", ssfuncs.Language, 1, initArgFormat18, isFixed: true);
			AddFunctionWithContext("FORMULAEXISTS", ssfuncs.FormulaExists, 1, initArgFormat18, isFixed: true, isFunctionRefOk: false, isErrOk: true);
			AddFunctionWithContext("LOCALFORMULAEXISTS", ssfuncs.LocalFormulaExists, 1, initArgFormat18, isFixed: true, isFunctionRefOk: false, isErrOk: true);
			AddFunctionWithContext("EXTENSION", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_GLUELOC", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_GLUEPAR", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_MARKER", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UMARKER", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_MOD", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("DEFAULTEVENT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("OPENTEXTWIN", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("OPENGROUPWIN", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("OPENSHEETWIN", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("DOOLEVERB", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("GOTOPAGE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("RUNADDON", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("HELP", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("OPENPAGE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("RECTSECT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("USERUI", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_C1", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_C2", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_D1", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_D2", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_X1", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_X2", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_Y1", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_Y2", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_SIMPLE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_BEGTYP", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_ENDTYP", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_WALKGLUE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_SHAPEMIN", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_SHAPEMAX", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_XFTRIGGER", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_C3", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_D3", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_X3", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_Y3", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_UCON_GEOTYP", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("RUNADDONWARGS", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("OPENFILE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("PLAYSOUND", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("DOCMD", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("RED", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("GREEN", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("BLUE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CALLTHIS", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("HYPERLINK", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("BOUNDINGBOXRECT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("BOUNDINGBOXDIST", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("LISTMEMBERCOUNT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("LISTORDER", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CONTAINERCOUNT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CONTAINERMEMBERCOUNT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CALLOUTCOUNT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("AGGCOUNT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("GETREF", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_NYI", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_ELLIPSE_THETA", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_ELLIPSE_ECC", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("EVALTEXT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_GLUELOCPCT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_GLUEPARPCT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("LOTUSNOTES", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("SETF", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("_POLYARC", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("DATA1", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("DATA2", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("DATA3", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("LISTSEP", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("TYPE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("TYPEDESC", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("DECIMALSEP", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("RUNMACRO", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("REPT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("QUEUEMARKEREVENT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("BLOB", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("REWIDEN", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("EVALCELL", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("ARG", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("FONTTOID", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("PATHLENGTH", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("POINTALONGPATH", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("ANGLEALONGPATH", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("NEARESTPOINTONPATH", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("DISTTOPATH", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CALLOUTTARGETREF", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("ROLE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("ONLAYER", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CONTAINERMEMBERS", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("LISTMEMBERS", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CALLOUTS", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("PARENTCONTAINERS", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("SHAPESONPAGE", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("CONNECTEDSHAPES", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("GLUEDSHAPES", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("FILTERSET", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("SEGMENTCOUNT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("PATHSEGMENT", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
			AddFunctionWithContext("ONBOUNDARYOF", ssfuncs.NoOp, 0, initArgFormat31, isFixed: false);
		}
	}

	internal const int OpDivFunctionID = 5;

	internal const int SetAtRefFunctionID = 21;

	internal const int GuardFunctionID = 22;

	internal const int BoundFunctionID = 23;

	internal const int SheetRefFunctionID = 24;

	internal const int ContainerSheetRefFunctionID = 25;

	internal const int ListSheetRefFunctionID = 26;

	internal const int PageNumberFunctionID = 27;

	internal const int PageNameFunctionID = 28;

	private static ShapeSheetFunctionDictionary shapeSheetDictionary = CreateShapeSheetFunctionDictionary();

	internal static ShapeSheetFunction FindFunction(int functionID)
	{
		return shapeSheetDictionary.GetFunctionInfo(functionID);
	}

	internal static ShapeSheetFunction FindFunction(string functionName)
	{
		return shapeSheetDictionary.GetFunctionInfo(functionName);
	}

	private static ShapeSheetFunctionDictionary CreateShapeSheetFunctionDictionary()
	{
		List<ShapeSheetFunction> idTable = new List<ShapeSheetFunction>();
		Dictionary<string, ShapeSheetFunction> nameTable = new Dictionary<string, ShapeSheetFunction>(StringComparer.OrdinalIgnoreCase);
		ShapeSheetFunctionDictionary result = new ShapeSheetFunctionDictionary(idTable, nameTable);
		result.Load();
		return result;
	}
}
