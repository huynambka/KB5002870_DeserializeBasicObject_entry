using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server;

internal interface IAuthenticator
{
	string UserAccount { get; }

	bool IsCheapToAuthenticate { get; }

	PSAuthentication AuthenticateUser();
}
