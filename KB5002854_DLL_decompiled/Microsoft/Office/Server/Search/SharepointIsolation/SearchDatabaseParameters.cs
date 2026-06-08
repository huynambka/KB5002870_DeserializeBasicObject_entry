using System.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.SharepointIsolation;

internal sealed class SearchDatabaseParameters : ISearchDatabaseParameters
{
	private readonly SPDatabaseParameters databaseParameters;

	public string Database => databaseParameters.Database;

	public string Server => databaseParameters.Server;

	public string Username => databaseParameters.Username;

	public string Password => databaseParameters.Password;

	public string FailoverPartner => databaseParameters.FailoverPartner;

	public SearchDatabaseParameters(string databaseName, string databaseServer)
	{
		databaseParameters = SPDatabaseParameters.CreateParameters(databaseName, databaseServer, (SPDatabaseParameterOptions)0);
	}

	public SearchDatabaseParameters(string databaseName, string databaseServer, string username, SecureString password, string failoverPartner)
	{
		databaseParameters = SPDatabaseParameters.CreateParameters(databaseName, databaseServer, username, password, failoverPartner, (SPDatabaseParameterOptions)0);
	}

	public SearchDatabaseParameters(SPDatabaseParameters databaseParameters)
	{
		this.databaseParameters = databaseParameters;
	}

	public void Validate(SPDatabaseValidation options)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		databaseParameters.Validate(options);
	}

	public SPDatabaseServiceInstance EnsureServiceInstance()
	{
		return databaseParameters.EnsureServiceInstance();
	}

	internal static ISearchDatabaseParameters CreateUniqueNameDatabase(string databaseName)
	{
		SPDatabaseParameters val = SPDatabaseParameters.CreateParameters(databaseName, (SPDatabaseParameterOptions)1);
		return new SearchDatabaseParameters(val);
	}
}
