using System;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037A7 RID: 14247
	internal class BdcCustomXmlSoapHeaderMessageInspector : IClientMessageInspector
	{
		// Token: 0x06020FE0 RID: 135136 RVA: 0x00B6F21C File Offset: 0x00B6D41C
		public BdcCustomXmlSoapHeaderMessageInspector(ISecureStoreProvider ssoProvider, string secondarySsoApplicationId, string xmlBlob, string usernameKeyword, string passwordKeyword)
		{
			if (ssoProvider == null)
			{
				throw new ArgumentNullException("ssoProvider");
			}
			if (string.IsNullOrEmpty(secondarySsoApplicationId))
			{
				throw new ArgumentNullException("secondarySsoApplicationId");
			}
			if (string.IsNullOrEmpty(xmlBlob))
			{
				throw new ArgumentNullException("xmlBlob");
			}
			if (string.IsNullOrEmpty(usernameKeyword))
			{
				throw new ArgumentNullException("usernameKeyword");
			}
			if (string.IsNullOrEmpty(passwordKeyword))
			{
				throw new ArgumentNullException("passwordKeyword");
			}
			this.xmlBlob = xmlBlob;
			this.usernameKeyword = usernameKeyword;
			this.passwordKeyword = passwordKeyword;
			this.secondarySsoApplicationId = secondarySsoApplicationId;
			this.ssoProvider = ssoProvider;
		}

		// Token: 0x06020FE1 RID: 135137 RVA: 0x00B6F2B0 File Offset: 0x00B6D4B0
		public void AfterReceiveReply(ref Message reply, object correlationState)
		{
		}

		// Token: 0x06020FE2 RID: 135138 RVA: 0x00B6F2B4 File Offset: 0x00B6D4B4
		public object BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			ULS.SendTraceTag(1630892854U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Adding custom xml soap message header to request");
			SecureString secureString;
			SecureString secureString2;
			BdcSoapClientProtocolExtension.GetSsoApplicationCredentials(this.ssoProvider, this.secondarySsoApplicationId, out secureString, out secureString2);
			if (secureString == null || secureString2 == null)
			{
				ULS.SendTraceTag(1718171233U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "The secondary SSO credentials were null");
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
			}
			BdcCustomXmlSoapHeader bdcCustomXmlSoapHeader = new BdcCustomXmlSoapHeader(this.xmlBlob, this.usernameKeyword, this.passwordKeyword);
			bdcCustomXmlSoapHeader.UserName = secureString;
			bdcCustomXmlSoapHeader.Password = secureString2;
			request.Headers.Add(bdcCustomXmlSoapHeader);
			return null;
		}

		// Token: 0x0401ABF8 RID: 109560
		private string xmlBlob;

		// Token: 0x0401ABF9 RID: 109561
		private string usernameKeyword;

		// Token: 0x0401ABFA RID: 109562
		private string passwordKeyword;

		// Token: 0x0401ABFB RID: 109563
		private string secondarySsoApplicationId;

		// Token: 0x0401ABFC RID: 109564
		private ISecureStoreProvider ssoProvider;
	}
}
