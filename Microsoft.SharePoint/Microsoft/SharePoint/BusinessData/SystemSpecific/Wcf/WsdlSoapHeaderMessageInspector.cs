using System;
using System.Reflection;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037BB RID: 14267
	internal class WsdlSoapHeaderMessageInspector : IClientMessageInspector
	{
		// Token: 0x06021079 RID: 135289 RVA: 0x00B77AF0 File Offset: 0x00B75CF0
		public WsdlSoapHeaderMessageInspector(ISecureStoreProvider ssoProvider, string secondarySsoApplicationId, Type soapHeaderUserNameType, FieldInfo soapHeaderUserNameField, Type soapHeaderPasswordType, FieldInfo soapHeaderPasswordField)
		{
			if (ssoProvider == null)
			{
				throw new ArgumentNullException("ssoProvider");
			}
			if (string.IsNullOrEmpty(secondarySsoApplicationId))
			{
				throw new ArgumentNullException("secondarySsoApplicationId");
			}
			if (soapHeaderUserNameType == null)
			{
				throw new ArgumentNullException("soapHeaderUserNameType");
			}
			if (soapHeaderUserNameField == null)
			{
				throw new ArgumentNullException("soapHeaderUserNameField");
			}
			if (soapHeaderPasswordType == null)
			{
				throw new ArgumentNullException("soapHeaderPasswordType");
			}
			if (soapHeaderPasswordField == null)
			{
				throw new ArgumentNullException("soapHeaderPasswordField");
			}
			this.soapHeaderUserNameType = soapHeaderUserNameType;
			this.soapHeaderUserNameField = soapHeaderUserNameField;
			this.soapHeaderPasswordType = soapHeaderPasswordType;
			this.soapHeaderPasswordField = soapHeaderPasswordField;
			this.ssoProvider = ssoProvider;
			this.ssoApplicationId = secondarySsoApplicationId;
		}

		// Token: 0x0602107A RID: 135290 RVA: 0x00B77BA4 File Offset: 0x00B75DA4
		public void AfterReceiveReply(ref Message reply, object correlationState)
		{
		}

		// Token: 0x0602107B RID: 135291 RVA: 0x00B77BA8 File Offset: 0x00B75DA8
		public object BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			if (channel == null)
			{
				throw new ArgumentNullException("channel");
			}
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string text;
			string text2;
			BdcSoapClientProtocolExtension.GetSsoApplicationCredentials(this.ssoProvider, this.ssoApplicationId, out text, out text2);
			if (text == null || text2 == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
			}
			MessageHeader messageHeader = (MessageHeader)Activator.CreateInstance(this.soapHeaderUserNameType);
			this.soapHeaderUserNameField.SetValue(messageHeader, text);
			MessageHeader messageHeader2 = (MessageHeader)Activator.CreateInstance(this.soapHeaderPasswordType);
			this.soapHeaderPasswordField.SetValue(messageHeader2, text2);
			request.Headers.Add(messageHeader);
			request.Headers.Add(messageHeader2);
			return null;
		}

		// Token: 0x0401AC69 RID: 109673
		private ISecureStoreProvider ssoProvider;

		// Token: 0x0401AC6A RID: 109674
		private string ssoApplicationId;

		// Token: 0x0401AC6B RID: 109675
		private Type soapHeaderUserNameType;

		// Token: 0x0401AC6C RID: 109676
		private FieldInfo soapHeaderUserNameField;

		// Token: 0x0401AC6D RID: 109677
		private Type soapHeaderPasswordType;

		// Token: 0x0401AC6E RID: 109678
		private FieldInfo soapHeaderPasswordField;
	}
}
