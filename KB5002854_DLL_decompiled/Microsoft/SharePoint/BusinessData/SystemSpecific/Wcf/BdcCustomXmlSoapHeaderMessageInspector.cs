using System;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class BdcCustomXmlSoapHeaderMessageInspector : IClientMessageInspector
{
	private string xmlBlob;

	private string usernameKeyword;

	private string passwordKeyword;

	private string secondarySsoApplicationId;

	private ISecureStoreProvider ssoProvider;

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

	public void AfterReceiveReply(ref Message reply, object correlationState)
	{
	}

	public object BeforeSendRequest(ref Message request, IClientChannel channel)
	{
		ULS.SendTraceTag(1630892854u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Adding custom xml soap message header to request");
		BdcSoapClientProtocolExtension.GetSsoApplicationCredentials(ssoProvider, secondarySsoApplicationId, out SecureString username, out SecureString password);
		if (username == null || password == null)
		{
			ULS.SendTraceTag(1718171233u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "The secondary SSO credentials were null");
			throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
		}
		BdcCustomXmlSoapHeader bdcCustomXmlSoapHeader = new BdcCustomXmlSoapHeader(xmlBlob, usernameKeyword, passwordKeyword);
		bdcCustomXmlSoapHeader.UserName = username;
		bdcCustomXmlSoapHeader.Password = password;
		request.Headers.Add(bdcCustomXmlSoapHeader);
		return null;
	}
}
