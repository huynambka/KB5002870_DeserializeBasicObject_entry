using System;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal interface IApplicationContext : IDisposable
{
	void ValidatePrivileges(UserPrivileges requiredPrivileges);

	void LogError(Exception exception);

	void LogCustomerAction(string customerAction);

	void LogUsageNote(string title, string note);
}
