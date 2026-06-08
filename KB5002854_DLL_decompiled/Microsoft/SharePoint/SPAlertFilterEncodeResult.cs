namespace Microsoft.SharePoint;

internal enum SPAlertFilterEncodeResult
{
	Success = 1,
	UnknownError = 0,
	TooLongFilterError = -100,
	QueryTagMoreThanOnceError = -200,
	StringCompError = -300,
	UnknownOperatorError = -400,
	TodayTokenOffsetDaysError = -500
}
