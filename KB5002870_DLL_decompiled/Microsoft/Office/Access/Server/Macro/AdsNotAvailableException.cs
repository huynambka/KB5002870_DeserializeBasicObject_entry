namespace Microsoft.Office.Access.Server.Macro;

internal class AdsNotAvailableException : MacroExecutionException
{
	internal AdsNotAvailableException()
		: base(-4005, AccessServerMessageId.MacroExecutionException_MacroLimitExceeded)
	{
	}
}
