using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class Context
{
	private Credentials clientCredentials;

	private Credentials serviceCredentials;

	private bool allowServiceAccount;

	internal Credentials ClientCredentials
	{
		get
		{
			return clientCredentials;
		}
		set
		{
			clientCredentials = value;
		}
	}

	internal Credentials ServiceCredentials
	{
		get
		{
			return serviceCredentials;
		}
		set
		{
			serviceCredentials = value;
		}
	}

	private Context()
	{
	}

	internal static Context Create(DataConnectionSettings settings)
	{
		Context context = new Context();
		context.BuildCredentials(settings);
		return context;
	}

	internal void BuildCredentials(DataConnectionSettings settings)
	{
		ULS.SendTraceTag(1647601515u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering Context.BuildCredentials");
		SQMDP sQMDP = (SQMDP)0;
		switch (settings.CredentialsMethod)
		{
		case CredentialsMethod.Integrated:
			clientCredentials = Credentials.GetCurrent();
			serviceCredentials = null;
			sQMDP = SQMDP.DATAID_VISIOSERVER_SQLAUTHENTICATION_KERBEROS;
			allowServiceAccount = true;
			break;
		case CredentialsMethod.None:
			clientCredentials = LowPrivilegedAccount.Credential;
			serviceCredentials = null;
			sQMDP = SQMDP.DATAID_VISIOSERVER_SQLAUTHENTICATION_UNATTENDED;
			break;
		case CredentialsMethod.Stored:
		{
			SecureStore secureStore = new SecureStore(settings.SecureStoreTargetApplicationId);
			if (secureStore.IsWindowsCredential)
			{
				clientCredentials = secureStore.Credential;
				serviceCredentials = null;
				sQMDP = SQMDP.DATAID_VISIOSERVER_SQLAUTHENTICATION_SECURESTORE_WINDOWS;
			}
			else
			{
				clientCredentials = LowPrivilegedAccount.Credential;
				serviceCredentials = secureStore.Credential;
				sQMDP = SQMDP.DATAID_VISIOSERVER_SQLAUTHENTICATION_SECURESTORE_DATABASE;
			}
			break;
		}
		default:
			throw new InvalidOperationException();
		}
		if (sQMDP != 0)
		{
			SQM.DpIncrementOne(sQMDP);
		}
	}

	internal void Execute(CodeToBeExecuted code)
	{
		ClientCredentials.Execute(code, allowServiceAccount);
	}

	internal void SetCredentials(SetCredentials setCredentials)
	{
		setCredentials(ServiceCredentials);
	}
}
