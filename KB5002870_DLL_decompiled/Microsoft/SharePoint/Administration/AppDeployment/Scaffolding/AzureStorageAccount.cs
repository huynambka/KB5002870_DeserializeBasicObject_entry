using System;
using System.Collections.ObjectModel;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding;

internal class AzureStorageAccount
{
	private const string targetAppid = "__AzureCommonStorageAccount__";

	private string accountName;

	private string accountKey;

	private bool isInitialized;

	private static string sssProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public string AccountName
	{
		get
		{
			if (!isInitialized)
			{
				Init();
			}
			return accountName;
		}
	}

	public string Key
	{
		get
		{
			if (!isInitialized)
			{
				Init();
			}
			return accountKey;
		}
	}

	private void Init()
	{
		//IL_00a5: Expected O, but got Unknown
		//IL_00dc: Expected O, but got Unknown
		//IL_0114: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected I4, but got Unknown
		ISecureStoreProvider val = AzureAccount.CreateSecureStoreProvider(sssProvider);
		try
		{
			SecureStoreCredentialCollection credentials = val.GetCredentials("__AzureCommonStorageAccount__");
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
							if (accountName == null)
							{
								accountName = AzureAccount.GetStringFromSecureString(item.Credential);
							}
							break;
						case 1:
							if (accountKey == null)
							{
								accountKey = AzureAccount.GetStringFromSecureString(item.Credential);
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
			ULS.SendTraceTag(1835232049u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureStorageAccount - Unable to get the Azure storage account information for the tenant (target app name={0}.  Exception: {1}).", "__AzureCommonStorageAccount__", ((object)ex2).ToString());
		}
		catch (SecureStoreCredentialsNotFoundException ex3)
		{
			SecureStoreCredentialsNotFoundException ex4 = ex3;
			ULS.SendTraceTag(1835232050u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureStorageAccount - Unable to get the Azure storage account information for the tenant (target app name={0}.  Exception: {1}).", "__AzureCommonStorageAccount__", ((object)ex4).ToString());
		}
		catch (SecureStoreException ex5)
		{
			SecureStoreException ex6 = ex5;
			ULS.SendTraceTag(1835232051u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureStorageAccount - Unable to get the Azure storage account information for the tenant (target app name={0}.  Exception: {1})", "__AzureCommonStorageAccount__", ((object)ex6).ToString());
		}
		isInitialized = true;
	}
}
