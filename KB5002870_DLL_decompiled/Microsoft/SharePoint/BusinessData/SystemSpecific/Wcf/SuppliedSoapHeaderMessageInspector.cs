using System;
using System.Collections.ObjectModel;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class SuppliedSoapHeaderMessageInspector : IClientMessageInspector
{
	private Type soapHeaderType;

	private SecureString secureUsername;

	private SecureString securePassword;

	public SuppliedSoapHeaderMessageInspector(ISecureStoreProvider ssoProvider, string secondarySsoApplicationId, Type soapHeaderType)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected I4, but got Unknown
		if (ssoProvider == null)
		{
			throw new ArgumentNullException("ssoProvider");
		}
		if (string.IsNullOrEmpty(secondarySsoApplicationId))
		{
			throw new ArgumentNullException("secondarySsoApplicationId");
		}
		if (soapHeaderType == null)
		{
			throw new ArgumentNullException("soapHeaderType");
		}
		if (!soapHeaderType.IsSubclassOf(typeof(MessageHeader)))
		{
			throw new ArgumentException("soapHeaderType");
		}
		this.soapHeaderType = soapHeaderType;
		using (new SPMonitoredScope("SuppliedSoapHeaderMessageInspector.Ctor: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + ((object)ssoProvider).GetType()))
		{
			SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(secondarySsoApplicationId);
			try
			{
				if (restrictedCredentials == null)
				{
					return;
				}
				foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
				{
					SecureStoreCredentialType credentialType = item.CredentialType;
					switch ((int)credentialType)
					{
					case 0:
					case 5:
						secureUsername = item.Credential.Copy();
						break;
					case 1:
					case 6:
						securePassword = item.Credential.Copy();
						break;
					}
					if (securePassword != null && secureUsername != null)
					{
						break;
					}
				}
				if (secureUsername == null || securePassword == null)
				{
					throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
				}
			}
			finally
			{
				((IDisposable)restrictedCredentials)?.Dispose();
			}
		}
	}

	public void AfterReceiveReply(ref Message reply, object correlationState)
	{
	}

	public object BeforeSendRequest(ref Message request, IClientChannel channel)
	{
		object obj = Activator.CreateInstance(soapHeaderType);
		MessageHeader header = (MessageHeader)obj;
		IUsernamePassword val = (IUsernamePassword)((obj is IUsernamePassword) ? obj : null);
		if (val != null)
		{
			val.UserName = secureUsername;
			val.Password = securePassword;
		}
		request.Headers.Add(header);
		return null;
	}
}
