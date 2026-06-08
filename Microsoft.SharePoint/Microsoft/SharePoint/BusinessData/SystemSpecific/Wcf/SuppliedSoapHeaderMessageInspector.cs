using System;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037AE RID: 14254
	internal class SuppliedSoapHeaderMessageInspector : IClientMessageInspector
	{
		// Token: 0x06020FFF RID: 135167 RVA: 0x00B701EC File Offset: 0x00B6E3EC
		public SuppliedSoapHeaderMessageInspector(ISecureStoreProvider ssoProvider, string secondarySsoApplicationId, Type soapHeaderType)
		{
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
			using (new SPMonitoredScope("SuppliedSoapHeaderMessageInspector.Ctor: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + ssoProvider.GetType()))
			{
				using (SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(secondarySsoApplicationId))
				{
					if (restrictedCredentials != null)
					{
						foreach (ISecureStoreCredential secureStoreCredential in restrictedCredentials)
						{
							switch (secureStoreCredential.CredentialType)
							{
							case SecureStoreCredentialType.UserName:
							case SecureStoreCredentialType.WindowsUserName:
								this.secureUsername = secureStoreCredential.Credential.Copy();
								break;
							case SecureStoreCredentialType.Password:
							case SecureStoreCredentialType.WindowsPassword:
								this.securePassword = secureStoreCredential.Credential.Copy();
								break;
							}
							if (this.securePassword != null && this.secureUsername != null)
							{
								break;
							}
						}
						if (this.secureUsername == null || this.securePassword == null)
						{
							throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
						}
					}
				}
			}
		}

		// Token: 0x06021000 RID: 135168 RVA: 0x00B70368 File Offset: 0x00B6E568
		public void AfterReceiveReply(ref Message reply, object correlationState)
		{
		}

		// Token: 0x06021001 RID: 135169 RVA: 0x00B7036C File Offset: 0x00B6E56C
		public object BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			object obj = Activator.CreateInstance(this.soapHeaderType);
			MessageHeader messageHeader = (MessageHeader)obj;
			IUsernamePassword usernamePassword = obj as IUsernamePassword;
			if (usernamePassword != null)
			{
				usernamePassword.UserName = this.secureUsername;
				usernamePassword.Password = this.securePassword;
			}
			request.Headers.Add(messageHeader);
			return null;
		}

		// Token: 0x0401AC1C RID: 109596
		private Type soapHeaderType;

		// Token: 0x0401AC1D RID: 109597
		private SecureString secureUsername;

		// Token: 0x0401AC1E RID: 109598
		private SecureString securePassword;
	}
}
