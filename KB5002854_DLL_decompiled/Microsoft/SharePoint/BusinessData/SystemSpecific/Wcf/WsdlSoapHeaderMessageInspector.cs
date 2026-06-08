using System;
using System.Reflection;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class WsdlSoapHeaderMessageInspector : IClientMessageInspector
{
	private ISecureStoreProvider ssoProvider;

	private string ssoApplicationId;

	private Type soapHeaderUserNameType;

	private FieldInfo soapHeaderUserNameField;

	private Type soapHeaderPasswordType;

	private FieldInfo soapHeaderPasswordField;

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
		ssoApplicationId = secondarySsoApplicationId;
	}

	public void AfterReceiveReply(ref Message reply, object correlationState)
	{
	}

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
		BdcSoapClientProtocolExtension.GetSsoApplicationCredentials(ssoProvider, ssoApplicationId, out string username, out string password);
		if (username == null || password == null)
		{
			throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
		}
		MessageHeader messageHeader = (MessageHeader)Activator.CreateInstance(soapHeaderUserNameType);
		soapHeaderUserNameField.SetValue(messageHeader, username);
		MessageHeader messageHeader2 = (MessageHeader)Activator.CreateInstance(soapHeaderPasswordType);
		soapHeaderPasswordField.SetValue(messageHeader2, password);
		request.Headers.Add(messageHeader);
		request.Headers.Add(messageHeader2);
		return null;
	}
}
