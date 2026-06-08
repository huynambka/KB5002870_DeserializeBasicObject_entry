using System;
using System.Collections.ObjectModel;
using System.Security;
using System.ServiceModel;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class SecureStore
{
	private string userName;

	private SecureString password;

	private Credentials credential;

	private bool isWindowsCredential;

	internal Credentials Credential => credential;

	internal bool IsWindowsCredential => isWindowsCredential;

	internal SecureStore(string secureStoreTargetApplicationId)
	{
		//IL_016f: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected I4, but got Unknown
		if (string.IsNullOrEmpty(secureStoreTargetApplicationId))
		{
			ULSEvent.eventVsrvSecureStoreNotConfigured.Send("The Secure Store Target Application ID is null or empty.");
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)24));
		}
		try
		{
			ISecureStoreProvider val = SecureStoreProviderFactory.Create();
			SecureStoreCredentialCollection credentials = val.GetCredentials(secureStoreTargetApplicationId);
			try
			{
				if (credentials != null)
				{
					foreach (SecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)credentials)
					{
						SecureStoreCredential val2 = item;
						if (val2 != null)
						{
							SecureStoreCredentialType credentialType = val2.CredentialType;
							switch ((int)credentialType)
							{
							case 0:
								userName = StringUtility.MakeStringFromSecureString(val2.Credential);
								break;
							case 1:
								password = val2.Credential.Copy();
								break;
							case 5:
								userName = StringUtility.MakeStringFromSecureString(val2.Credential);
								isWindowsCredential = true;
								break;
							case 6:
								password = val2.Credential.Copy();
								isWindowsCredential = true;
								break;
							}
						}
					}
				}
			}
			finally
			{
				((IDisposable)credentials)?.Dispose();
			}
			if (userName == null || password == null)
			{
				ULSEvent.eventVsrvSecureStoreNotConfigured.Send("The Secure Store Service couldn't retreive the credential.");
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)24));
			}
			credential = new Credentials(userName, password);
		}
		catch (NullReferenceException)
		{
			ULSEvent.eventVsrvSecureStoreNotConfigured.Send("The Secure Store Service couldn't retreive the credential.");
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)24));
		}
		catch (SecureStoreException ex2)
		{
			SecureStoreException ex3 = ex2;
			ULS.SendTraceTag(2422876u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Unable to retrieve credentials from Secure Store: Exception={0}", ((object)ex3).ToString());
			ULSEvent.eventVsrvSecureStoreNotConfigured.Send("The Secure Store Service couldn't retreive the credential.");
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)24));
		}
		catch (FaultException<SecureStoreServiceFault> ex4)
		{
			ULS.SendTraceTag(2422877u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Unable to retrieve credentials from Secure Store: Exception={0}", ex4.ToString());
			ULSEvent.eventVsrvSecureStoreNotConfigured.Send("The Secure Store Service couldn't retreive the credential.");
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)24));
		}
	}
}
