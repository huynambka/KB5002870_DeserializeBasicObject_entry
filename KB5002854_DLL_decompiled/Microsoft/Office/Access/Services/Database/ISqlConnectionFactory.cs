namespace Microsoft.Office.Access.Services.Database;

internal interface ISqlConnectionFactory
{
	SecureSqlConnection Connection { get; }

	void ResetConnection();
}
