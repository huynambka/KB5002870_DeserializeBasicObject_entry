namespace Microsoft.Office.Server.Search.Monitoring;

internal enum FreshnessConstants
{
	LessThan2Min = 2,
	LessThan5Min = 5,
	LessThan10Min = 10,
	LessThan20Min = 20,
	LessThan30Min = 30,
	LessThan45Min = 45,
	LessThan1Hour = 60,
	LessThan2Hours = 120,
	LessThan4Hours = 240,
	LessThan8Hours = 480,
	LessThan12Hours = 720,
	LessThan1Day = 1440,
	LessThan2Days = 2880,
	LessThan3Days = 4320,
	LessThan1Week = 10080,
	LessThan1Month = 43200,
	GreaterThan1Month = int.MaxValue,
	NumFreshnessBuckets = 17
}
