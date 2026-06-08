using System.Data.Odbc;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class OdbcDataProvider : DataProvider
{
	private const string UserId = "UID";

	private const string Password = "PWD";

	private const string IntegratedSecurity = "Trusted_Connection";

	private const string IntegratedSecurityOn = "yes";

	private const string IntegratedSecurityOff = "no";

	internal OdbcDataProvider(string providerId, DataProviderConnectionSettings connectionSettings, bool hasDsn)
		: base(providerId, connectionSettings)
	{
		base.ProviderType = (DataProviderType)(hasDsn ? 4 : 3);
	}

	internal override string MakeConnectionStringWithCredentials(string connectionString, Credentials credentials)
	{
		ULS.SendTraceTag(1647601778u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering OdbcDataProvider.MakeConnectionStringWithCredentials");
		OdbcConnectionStringBuilder odbcConnectionStringBuilder = new OdbcConnectionStringBuilder(connectionString);
		if (credentials == null)
		{
			odbcConnectionStringBuilder["Trusted_Connection"] = "yes";
			odbcConnectionStringBuilder.Remove("UID");
			odbcConnectionStringBuilder.Remove("PWD");
		}
		else
		{
			odbcConnectionStringBuilder["Trusted_Connection"] = "no";
			odbcConnectionStringBuilder["UID"] = credentials.UserName;
			odbcConnectionStringBuilder["PWD"] = StringUtility.MakeStringFromSecureString(credentials.Password);
		}
		return odbcConnectionStringBuilder.ToString();
	}
}
