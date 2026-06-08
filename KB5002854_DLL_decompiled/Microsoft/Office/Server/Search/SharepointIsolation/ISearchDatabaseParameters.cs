using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.SharepointIsolation;

internal interface ISearchDatabaseParameters
{
	string Database { get; }

	string Server { get; }

	string Username { get; }

	string Password { get; }

	string FailoverPartner { get; }

	void Validate(SPDatabaseValidation options);

	SPDatabaseServiceInstance EnsureServiceInstance();
}
