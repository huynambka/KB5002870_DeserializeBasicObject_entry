namespace System.Web.OData.Query;

[Flags]
public enum AllowedFunctions
{
	None = 0,
	StartsWith = 1,
	EndsWith = 2,
	Contains = 4,
	Length = 8,
	IndexOf = 0x10,
	Concat = 0x20,
	Substring = 0x40,
	ToLower = 0x80,
	ToUpper = 0x100,
	Trim = 0x200,
	Cast = 0x400,
	Year = 0x800,
	Date = 0x1000,
	Month = 0x2000,
	Time = 0x4000,
	Day = 0x8000,
	Hour = 0x20000,
	Minute = 0x80000,
	Second = 0x200000,
	FractionalSeconds = 0x400000,
	Round = 0x800000,
	Floor = 0x1000000,
	Ceiling = 0x2000000,
	IsOf = 0x4000000,
	Any = 0x8000000,
	All = 0x10000000,
	AllStringFunctions = 0x3FF,
	AllDateTimeFunctions = 0x6AF800,
	AllMathFunctions = 0x3800000,
	AllFunctions = 0x1FEAFFFF
}
