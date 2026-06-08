namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal enum ServiceUnavailableReason
{
	ConnectionFailed,
	ConnectionTimedOut,
	InternalError,
	Downtime,
	TooBusy,
	TimedOut,
	ExceededQuota,
	Unknown
}
