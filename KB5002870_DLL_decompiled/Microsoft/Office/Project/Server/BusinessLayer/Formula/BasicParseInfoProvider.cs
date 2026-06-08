using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class BasicParseInfoProvider : IParseInfoProvider
{
	private static Dictionary<string, PredefinedFunction> functionInfo = SetupFunctionInfo();

	private static Dictionary<string, ConstantParseInfo> constantInfo = SetupConstantInfo();

	public char ListSeparator { get; set; }

	public BasicParseInfoProvider(CultureInfo ci)
	{
		ListSeparator = ci?.TextInfo.ListSeparator[0] ?? ',';
	}

	public BasicParseInfoProvider()
		: this(null)
	{
	}

	public bool IsFunction(string name)
	{
		return functionInfo.ContainsKey(name.ToLowerInvariant());
	}

	public PredefinedFunction GetFunction(string name)
	{
		string key = name.ToLowerInvariant();
		if (!functionInfo.TryGetValue(key, out var value))
		{
			return PredefinedFunction.None;
		}
		return value;
	}

	public bool IsConstant(string name)
	{
		return constantInfo.ContainsKey(name.ToLowerInvariant());
	}

	public ConstantParseInfo GetConstant(string name)
	{
		string key = name.ToLowerInvariant();
		if (constantInfo.ContainsKey(key))
		{
			return constantInfo[key];
		}
		throw new ArgumentException("There is no constant with the specified name.", "name");
	}

	private static Dictionary<string, ConstantParseInfo> SetupConstantInfo()
	{
		Dictionary<string, ConstantParseInfo> dictionary = new Dictionary<string, ConstantParseInfo>(50);
		dictionary["null"] = new ConstantParseInfo("null");
		dictionary["and"] = new ConstantParseInfo(Operation.And);
		dictionary["mod"] = new ConstantParseInfo(Operation.Mod);
		dictionary["not"] = new ConstantParseInfo(Operation.Not);
		dictionary["or"] = new ConstantParseInfo(Operation.Or);
		dictionary["pjdatedefault"] = new DateFormatConstantParseInfo("g");
		dictionary["pjdate_mm_dd_yy_hh_mmam"] = new DateFormatConstantParseInfo("M/d/yy h:mm tt");
		dictionary["pjdate_mm_dd_yy"] = new DateFormatConstantParseInfo("M/d/yy");
		dictionary["pjdate_mm_dd_yyyy"] = new DateFormatConstantParseInfo("M/d/yyyy");
		dictionary["pjdate_mmmm_dd_yyyy_hh_mmam"] = new DateFormatConstantParseInfo("MMMM d, yyyy h:mm tt");
		dictionary["pjdate_mmmm_dd_yyyy"] = new DateFormatConstantParseInfo("MMMM d, yyyy");
		dictionary["pjdate_mmm_dd_hh_mmam"] = new DateFormatConstantParseInfo("MMM d h:mm tt");
		dictionary["pjdate_mmm_dd_yyy"] = new DateFormatConstantParseInfo("MMM d, ‘yy");
		dictionary["pjdate_mmmm_dd"] = new DateFormatConstantParseInfo("MMMM d");
		dictionary["pjdate_mmm_dd"] = new DateFormatConstantParseInfo("MMM d");
		dictionary["pjdate_ddd_mm_dd_yy_hh_mmam"] = new DateFormatConstantParseInfo("ddd M/d/yy h:mm tt");
		dictionary["pjdate_ddd_mm_dd_yy"] = new DateFormatConstantParseInfo("ddd M/d/yy");
		dictionary["pjdate_ddd_mmm_dd_yyy"] = new DateFormatConstantParseInfo("ddd MMM d, ‘yy");
		dictionary["pjdate_ddd_hh_mmam"] = new DateFormatConstantParseInfo("ddd h:mm tt");
		dictionary["pjdate_mm_dd"] = new DateFormatConstantParseInfo("M/d");
		dictionary["pjdate_dd"] = new DateFormatConstantParseInfo("dd");
		dictionary["pjdate_hh_mmam"] = new DateFormatConstantParseInfo("h:mm tt");
		dictionary["pjdate_ddd_mmm_dd"] = new DateFormatConstantParseInfo("ddd MMM d");
		dictionary["pjdate_ddd_mm_dd"] = new DateFormatConstantParseInfo("ddd M/d");
		dictionary["pjdate_ddd_dd"] = new DateFormatConstantParseInfo("ddd d");
		dictionary["pjdate_www_dd"] = new DateFormatConstantParseInfo("g");
		dictionary["pjdate_www_dd_yy_hh_mmam"] = new DateFormatConstantParseInfo("g");
		dictionary["pjminutes"] = new ConstantParseInfo("3");
		dictionary["pjelapsedminutes"] = new ConstantParseInfo("4");
		dictionary["pjhours"] = new ConstantParseInfo("5");
		dictionary["pjelapsedhours"] = new ConstantParseInfo("6");
		dictionary["pjdays"] = new ConstantParseInfo("7");
		dictionary["pjelapseddays"] = new ConstantParseInfo("8");
		dictionary["pjweeks"] = new ConstantParseInfo("9");
		dictionary["pjelapsedweeks"] = new ConstantParseInfo("10");
		dictionary["pjmonths"] = new ConstantParseInfo("11");
		dictionary["pjelapsedmonths"] = new ConstantParseInfo("12");
		dictionary["pjminutesestimated"] = new ConstantParseInfo("35");
		dictionary["pjelapsedminutesestimated"] = new ConstantParseInfo("36");
		dictionary["pjhoursestimated"] = new ConstantParseInfo("37");
		dictionary["pjelapsedhoursestimated"] = new ConstantParseInfo("38");
		dictionary["pjdaysestimated"] = new ConstantParseInfo("39");
		dictionary["pjelapseddaysestimated"] = new ConstantParseInfo("40");
		dictionary["pjweeksestimated"] = new ConstantParseInfo("41");
		dictionary["pjelapsedweeksestimated"] = new ConstantParseInfo("42");
		dictionary["pjmonthsestimated"] = new ConstantParseInfo("43");
		dictionary["pjelapsedmonthsestimated"] = new ConstantParseInfo("44");
		return dictionary;
	}

	private static Dictionary<string, PredefinedFunction> SetupFunctionInfo()
	{
		Dictionary<string, PredefinedFunction> dictionary = new Dictionary<string, PredefinedFunction>(50);
		dictionary["abs"] = PredefinedFunction.Abs;
		dictionary["asc"] = PredefinedFunction.CharCode;
		dictionary["atn"] = PredefinedFunction.ArcTan;
		dictionary["choose"] = PredefinedFunction.Choose;
		dictionary["chr"] = PredefinedFunction.Char;
		dictionary["cbool"] = PredefinedFunction.Boolean;
		dictionary["cbyte"] = PredefinedFunction.Byte;
		dictionary["ccur"] = PredefinedFunction.Currency;
		dictionary["cdate"] = PredefinedFunction.Date;
		dictionary["cdbl"] = PredefinedFunction.Double;
		dictionary["cdec"] = PredefinedFunction.Decimal;
		dictionary["cint"] = PredefinedFunction.Integer;
		dictionary["clng"] = PredefinedFunction.Long;
		dictionary["csng"] = PredefinedFunction.Single;
		dictionary["cstr"] = PredefinedFunction.String;
		dictionary["cvar"] = PredefinedFunction.Variant;
		dictionary["cos"] = PredefinedFunction.Cos;
		dictionary["date"] = PredefinedFunction.CurrentDate;
		dictionary["datediff"] = PredefinedFunction.DateDiff;
		dictionary["datepart"] = PredefinedFunction.DatePart;
		dictionary["dateserial"] = PredefinedFunction.DateSerial;
		dictionary["datevalue"] = PredefinedFunction.DateValue;
		dictionary["day"] = PredefinedFunction.Day;
		dictionary["exp"] = PredefinedFunction.Exp;
		dictionary["fix"] = PredefinedFunction.Fix;
		dictionary["format"] = PredefinedFunction.Format;
		dictionary["hex"] = PredefinedFunction.Hex;
		dictionary["hour"] = PredefinedFunction.Hour;
		dictionary["iif"] = PredefinedFunction.Conditional;
		dictionary["instr"] = PredefinedFunction.FindString;
		dictionary["int"] = PredefinedFunction.Int;
		dictionary["isdate"] = PredefinedFunction.IsDate;
		dictionary["isnumeric"] = PredefinedFunction.IsNumeric;
		dictionary["isnull"] = PredefinedFunction.IsNull;
		dictionary["lcase"] = PredefinedFunction.LowerCase;
		dictionary["left"] = PredefinedFunction.Left;
		dictionary["len"] = PredefinedFunction.Length;
		dictionary["ltrim"] = PredefinedFunction.LeftTrim;
		dictionary["log"] = PredefinedFunction.Log;
		dictionary["mid"] = PredefinedFunction.Substring;
		dictionary["minute"] = PredefinedFunction.Minute;
		dictionary["month"] = PredefinedFunction.Month;
		dictionary["now"] = PredefinedFunction.Now;
		dictionary["oct"] = PredefinedFunction.Oct;
		dictionary["projdateconv"] = PredefinedFunction.DateConvert;
		dictionary["projdatediff"] = PredefinedFunction.ProjectDateDiff;
		dictionary["projdateadd"] = PredefinedFunction.ProjectDateAdd;
		dictionary["projdatesub"] = PredefinedFunction.ProjectDateSubtract;
		dictionary["projdatevalue"] = PredefinedFunction.ProjectDateValue;
		dictionary["projdurvalue"] = PredefinedFunction.ProjectDurationValue;
		dictionary["projdurconv"] = PredefinedFunction.DurationConvert;
		dictionary["right"] = PredefinedFunction.Right;
		dictionary["rnd"] = PredefinedFunction.Random;
		dictionary["rtrim"] = PredefinedFunction.RightTrim;
		dictionary["round"] = PredefinedFunction.Round;
		dictionary["second"] = PredefinedFunction.Second;
		dictionary["sgn"] = PredefinedFunction.Sign;
		dictionary["sin"] = PredefinedFunction.Sin;
		dictionary["space"] = PredefinedFunction.Space;
		dictionary["sqr"] = PredefinedFunction.SquareRoot;
		dictionary["str"] = PredefinedFunction.NumberToString;
		dictionary["string"] = PredefinedFunction.RepeatChar;
		dictionary["strcomp"] = PredefinedFunction.StringCompare;
		dictionary["strconv"] = PredefinedFunction.StringConvert;
		dictionary["switch"] = PredefinedFunction.Switch;
		dictionary["tan"] = PredefinedFunction.Tan;
		dictionary["time"] = PredefinedFunction.Time;
		dictionary["timer"] = PredefinedFunction.Timer;
		dictionary["timeserial"] = PredefinedFunction.TimeSerial;
		dictionary["timevalue"] = PredefinedFunction.TimeValue;
		dictionary["trim"] = PredefinedFunction.Trim;
		dictionary["ucase"] = PredefinedFunction.UpperCase;
		dictionary["weekday"] = PredefinedFunction.Weekday;
		dictionary["val"] = PredefinedFunction.Val;
		dictionary["year"] = PredefinedFunction.Year;
		dictionary["dateadd"] = PredefinedFunction.DateAdd;
		return dictionary;
	}
}
