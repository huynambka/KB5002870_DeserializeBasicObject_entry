using System;
using System.Collections.ObjectModel;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding;

internal class HostedServicePrefix
{
	private const string targetAppid = "__HostedServicePrefix__";

	private string endpoint;

	private string name;

	private bool isInitialized;

	private static string sssProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public string EndPoint
	{
		get
		{
			if (!isInitialized)
			{
				Init();
				if (string.IsNullOrWhiteSpace(endpoint))
				{
					endpoint = "https://management.core.windows.net";
				}
			}
			return endpoint;
		}
	}

	public string Name
	{
		get
		{
			if (!isInitialized)
			{
				Init();
			}
			return name;
		}
	}

	private void Init()
	{
		//IL_00d0: Expected O, but got Unknown
		//IL_0107: Expected O, but got Unknown
		//IL_013f: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		ISecureStoreProvider val = AzureAccount.CreateSecureStoreProvider(sssProvider);
		try
		{
			SecureStoreCredentialCollection credentials = val.GetCredentials("__HostedServicePrefix__");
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
						if ((int)credentialType != 0)
						{
							if ((int)credentialType == 4 && endpoint == null)
							{
								endpoint = AzureAccount.GetStringFromSecureString(item.Credential);
								ULS.SendTraceTag(1836136052u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "HostedServicePrefix - Retrieved EndPoint from SecureStore: {0}.", endpoint);
							}
						}
						else if (name == null)
						{
							name = AzureAccount.GetStringFromSecureString(item.Credential);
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
			ULS.SendTraceTag(1835232055u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "HostedServicePrefix - Unable to get the prefix for the target name (target app name={0}.  Exception: {1}).", "__HostedServicePrefix__", ((object)ex2).ToString());
		}
		catch (SecureStoreCredentialsNotFoundException ex3)
		{
			SecureStoreCredentialsNotFoundException ex4 = ex3;
			ULS.SendTraceTag(1835232056u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "HostedServicePrefix - Unable to get the prefix for the target name (target app name={0}.  Exception: {1}).", "__HostedServicePrefix__", ((object)ex4).ToString());
		}
		catch (SecureStoreException ex5)
		{
			SecureStoreException ex6 = ex5;
			ULS.SendTraceTag(1835232057u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "HostedServicePrefix - Unable to get the prefix for the target name (target app name={0}.  Exception: {1}).", "__HostedServicePrefix__", ((object)ex6).ToString());
		}
		isInitialized = true;
	}
}
