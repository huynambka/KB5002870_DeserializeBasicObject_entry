using System.Collections.Specialized;
using System.Data.OleDb;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class OleDbDataProvider : DataProvider
{
	private const string UserId = "UID";

	private const string Password = "PWD";

	private const string IntegratedSecurity = "Integrated Security";

	private const string SSPI = "SSPI";

	private const int OleDbPropertyIndex = 0;

	private const int SqlPropertyIndex = 1;

	private static readonly string[] SqlProviderNames = new string[4] { "SQLOLEDB", "SQLOLEDB.1", "SQLNCLI", "SQLNCLI.1" };

	private static readonly string[][] OleDbToSqlPropertyConversion = new string[11][]
	{
		new string[2] { "Integrated Security", "Integrated Security" },
		new string[2] { "Persist Security Info", "Persist Security Info" },
		new string[2] { "Data Source", "Data Source" },
		new string[2] { "Connect Timeout", "Connect Timeout" },
		new string[2] { "Packet Size", "Packet Size" },
		new string[2] { "Workstation ID", "Workstation ID" },
		new string[2] { "Initial Catalog", "Initial Catalog" },
		new string[2] { "Network Library", "Network Library" },
		new string[2] { "User ID", "User ID" },
		new string[2] { "Password", "Password" },
		new string[2] { "Use Encryption for Data", "Encrypt" }
	};

	private static StringCollection sqlProviderNames = InitializeSqlProviderNames();

	internal OleDbDataProvider(string providerId, DataProviderConnectionSettings connectionSettings)
		: base(providerId, connectionSettings)
	{
		base.ProviderType = (DataProviderType)1;
	}

	internal static bool CanConvertToSqlDataProvider(string providerId)
	{
		return sqlProviderNames.Contains(providerId);
	}

	internal static string MakeSqlDataProviderConnectionString(string oleDbConnectionString)
	{
		ULS.SendTraceTag(1647601780u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering OleDbDataProvider.MakeSqlDataProviderConnectionString");
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(oleDbConnectionString);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		for (int i = 0; i < OleDbToSqlPropertyConversion.GetLength(0); i = checked(i + 1))
		{
			if (oleDbConnectionStringBuilder.ContainsKey(OleDbToSqlPropertyConversion[i][0]))
			{
				object obj = oleDbConnectionStringBuilder[OleDbToSqlPropertyConversion[i][0]];
				if (!string.IsNullOrEmpty(obj.ToString()))
				{
					sqlConnectionStringBuilder.Add(OleDbToSqlPropertyConversion[i][1], obj);
				}
			}
		}
		return sqlConnectionStringBuilder.ToString();
	}

	internal static StringCollection InitializeSqlProviderNames()
	{
		StringCollection stringCollection = new StringCollection();
		stringCollection.AddRange(SqlProviderNames);
		return stringCollection;
	}

	internal override bool SupportBatchQuery()
	{
		return sqlProviderNames.Contains(base.ProviderId);
	}

	internal override string MakeConnectionStringWithCredentials(string connectionString, Credentials credentials)
	{
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(connectionString);
		if (credentials == null)
		{
			oleDbConnectionStringBuilder["Integrated Security"] = "SSPI";
			oleDbConnectionStringBuilder.Remove("UID");
			oleDbConnectionStringBuilder.Remove("PWD");
		}
		else
		{
			oleDbConnectionStringBuilder.Remove("Integrated Security");
			oleDbConnectionStringBuilder["UID"] = credentials.UserName;
			oleDbConnectionStringBuilder["PWD"] = StringUtility.MakeStringFromSecureString(credentials.Password);
		}
		return oleDbConnectionStringBuilder.ToString();
	}
}
