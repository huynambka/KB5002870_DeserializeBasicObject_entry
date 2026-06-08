namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class DataConnectionSettings
{
	private string connectionString;

	private string commandText;

	private CredentialsMethod credentialsMethod;

	private string secureStoreTargetApplicationId;

	private bool allowServiceAccount;

	internal string ConnectionString
	{
		get
		{
			return connectionString;
		}
		set
		{
			connectionString = value;
		}
	}

	internal string CommandText
	{
		get
		{
			return commandText;
		}
		set
		{
			commandText = value;
		}
	}

	internal string SecureStoreTargetApplicationId => secureStoreTargetApplicationId;

	internal CredentialsMethod CredentialsMethod
	{
		get
		{
			return credentialsMethod;
		}
		set
		{
			credentialsMethod = value;
		}
	}

	internal bool AllowServiceAccount
	{
		get
		{
			return allowServiceAccount;
		}
		set
		{
			allowServiceAccount = value;
		}
	}

	internal DataConnectionSettings(string connectionString)
	{
		Init(connectionString, string.Empty, CredentialsMethod.Integrated, string.Empty);
	}

	internal DataConnectionSettings(string connectionString, string commandText, CredentialsMethod credentialsMethod, string sssTagetApplicationId)
	{
		Init(connectionString, commandText, credentialsMethod, sssTagetApplicationId);
	}

	private void Init(string connectString, string cmdText, CredentialsMethod crdMethod, string sssTagetAppId)
	{
		connectionString = connectString;
		commandText = cmdText;
		credentialsMethod = crdMethod;
		secureStoreTargetApplicationId = sssTagetAppId;
	}
}
