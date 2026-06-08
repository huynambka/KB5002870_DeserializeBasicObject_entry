using System;
using System.Collections.ObjectModel;
using System.Security;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding;

internal class SqlAzureAccount
{
	private const string targetAppid = "__SqlAzureMasterDb__";

	private string adminName;

	private string serverName;

	private bool isInitialized;

	private SecureString password;

	private static string sssProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public string AdminName
	{
		get
		{
			if (!isInitialized)
			{
				Init();
			}
			return adminName;
		}
	}

	public SecureString Password
	{
		get
		{
			if (!isInitialized)
			{
				Init();
			}
			return password;
		}
	}

	public string ServerName
	{
		get
		{
			if (!isInitialized)
			{
				Init();
			}
			return serverName;
		}
	}

	private void Init()
	{
		//IL_00d2: Expected O, but got Unknown
		//IL_0109: Expected O, but got Unknown
		//IL_0141: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected I4, but got Unknown
		ISecureStoreProvider val = AzureAccount.CreateSecureStoreProvider(sssProvider);
		try
		{
			SecureStoreCredentialCollection credentials = val.GetCredentials("__SqlAzureMasterDb__");
			try
			{
				if (credentials != null)
				{
					foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)credentials)
					{
						if (item == null)
						{
							continue;
						}
						SecureStoreCredentialType credentialType = item.CredentialType;
						switch ((int)credentialType)
						{
						case 0:
							if (adminName == null)
							{
								adminName = AzureAccount.GetStringFromSecureString(item.Credential);
							}
							break;
						case 1:
							if (password == null)
							{
								password = item.Credential.Copy();
							}
							break;
						case 4:
							if (serverName == null)
							{
								serverName = AzureAccount.GetStringFromSecureString(item.Credential);
							}
							break;
						}
					}
				}
			}
			finally
			{
				((IDisposable)credentials)?.Dispose();
			}
		}
		catch (SecureStoreTargetApplicationNotFoundException ex)
		{
			SecureStoreTargetApplicationNotFoundException ex2 = ex;
			ULS.SendTraceTag(1835232052u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SqlAzureAccount - Unable to get the SQL Azure account information for the tenant (target app name={0}.  Exception: {1}).", "__SqlAzureMasterDb__", ((object)ex2).ToString());
		}
		catch (SecureStoreCredentialsNotFoundException ex3)
		{
			SecureStoreCredentialsNotFoundException ex4 = ex3;
			ULS.SendTraceTag(1835232053u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SqlAzureAccount - Unable to get the SQL Azure account information for the tenant (target app name={0}.  Exception: {1}).", "__SqlAzureMasterDb__", ((object)ex4).ToString());
		}
		catch (SecureStoreException ex5)
		{
			SecureStoreException ex6 = ex5;
			ULS.SendTraceTag(1835232054u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SqlAzureAccount - Unable to get the SQL Azure account information for the tenant {target app name={0}.  Exception: {1}", "__SqlAzureMasterDb__", ((object)ex6).ToString());
		}
		isInitialized = true;
	}
}
