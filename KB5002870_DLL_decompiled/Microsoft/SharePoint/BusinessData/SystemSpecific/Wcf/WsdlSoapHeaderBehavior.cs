using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class WsdlSoapHeaderBehavior : IEndpointBehavior
{
	private readonly List<IClientMessageInspector> clientMessageInspectors = new List<IClientMessageInspector>(3);

	private ISecureStoreProvider ssoProvider;

	private static XmlReaderSettings xmlReaderSettings;

	static WsdlSoapHeaderBehavior()
	{
		xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
	}

	public WsdlSoapHeaderBehavior(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderUserNameMemberName") && ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderUserNameMemberFieldName") && ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderPasswordMemberName") && ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderPasswordMemberFieldName"))
		{
			ULS.SendTraceTag(1630893425u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring metadata exposed custom headers");
			Type type = WcfSystemPropertyParser.GetType(lobSystemInstanceProperties, "SoapHeaderUserNameMemberName");
			FieldInfo field = WcfSystemPropertyParser.GetField(lobSystemInstanceProperties, "SoapHeaderUserNameMemberFieldName", type);
			Type type2 = WcfSystemPropertyParser.GetType(lobSystemInstanceProperties, "SoapHeaderPasswordMemberName");
			FieldInfo field2 = WcfSystemPropertyParser.GetField(lobSystemInstanceProperties, "SoapHeaderPasswordMemberFieldName", type2);
			string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
			if (ssoProvider == null)
			{
				InitializeSsoProvider(lobSystemInstanceProperties);
			}
			clientMessageInspectors.Add(new WsdlSoapHeaderMessageInspector(ssoProvider, ssoApplicationId, type, field, type2, field2));
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderXml") && ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderXmlUserNameToken") && ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderXmlPasswordToken"))
		{
			string xmlBlob = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderXml");
			EnsureValidXmlSoapHeader(xmlBlob);
			ULS.SendTraceTag(1630893426u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring XML blob custom headers");
			string usernameKeyword = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderXmlUserNameToken");
			string passwordKeyword = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderXmlPasswordToken");
			string ssoApplicationId2 = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
			if (ssoProvider == null)
			{
				InitializeSsoProvider(lobSystemInstanceProperties);
			}
			clientMessageInspectors.Add(new BdcCustomXmlSoapHeaderMessageInspector(ssoProvider, ssoApplicationId2, xmlBlob, usernameKeyword, passwordKeyword));
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderLocale"))
		{
			ULS.SendTraceTag(1664449073u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring locale message header implementation");
			string xmlBlob2 = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderLocale");
			string localeKeyword = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderLocaleToken");
			string localeFormat = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderLocaleFormat");
			clientMessageInspectors.Add(new BdcLocaleSoapHeaderMessageInspector(xmlBlob2, localeKeyword, localeFormat));
		}
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SoapHeaderType"))
		{
			ULS.SendTraceTag(1630893427u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring custom message header implementation");
			string ssoApplicationId3 = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
			if (ssoProvider == null)
			{
				InitializeSsoProvider(lobSystemInstanceProperties);
			}
			Type soapHeaderType = WcfSystemPropertyParser.GetSoapHeaderType(lobSystemInstanceProperties, "SoapHeaderType");
			clientMessageInspectors.Add(new SuppliedSoapHeaderMessageInspector(ssoProvider, ssoApplicationId3, soapHeaderType));
		}
	}

	public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
	{
		if (clientRuntime == null)
		{
			throw new ArgumentNullException("clientRuntime");
		}
		foreach (IClientMessageInspector clientMessageInspector in clientMessageInspectors)
		{
			clientRuntime.MessageInspectors.Add(clientMessageInspector);
		}
	}

	public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
	{
	}

	public void Validate(ServiceEndpoint endpoint)
	{
	}

	private void InitializeSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		string ssoProviderTypeName = LobSystemInstancePropertyParser.GetSsoProviderTypeName(lobSystemInstanceProperties, "SsoProviderImplementation");
		ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(ssoProviderTypeName);
	}

	private void EnsureValidXmlSoapHeader(string xmlBlob)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(xmlBlob))
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CustomSoapHeader_InvalidSoapHeaderXml"), new object[2] { "SoapHeaderXml", xmlBlob }));
		}
		XmlReader xmlReader = XmlReader.Create(new StringReader(xmlBlob), xmlReaderSettings);
		try
		{
			while (xmlReader.Read())
			{
			}
		}
		catch (XmlException)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CustomSoapHeader_InvalidSoapHeaderXml"), new object[2] { "SoapHeaderXml", xmlBlob }));
		}
		finally
		{
			xmlReader?.Close();
		}
	}
}
