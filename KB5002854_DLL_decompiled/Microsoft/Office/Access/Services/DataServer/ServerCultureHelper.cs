namespace Microsoft.Office.Access.Services.DataServer;

internal static class ServerCultureHelper
{
	internal static void WriteToLogs(CultureLogState logState, Request request)
	{
		ExceptionHelper.VerifyArgumentNonNull(logState, "logState");
		ExceptionHelper.VerifyArgumentNonNull(request, "request");
		foreach (CultureMessageItem item in logState)
		{
			ExcelServerRegionalSettings.WriteToLogs(logState, request.Session.SessionId.ToString(), UserPrincipal.CurrentIdentityNameForTrace);
			_ = item.HasMessage;
		}
	}
}
