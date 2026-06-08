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
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037BA RID: 14266
	internal class WsdlSoapHeaderBehavior : IEndpointBehavior
	{
		// Token: 0x06021071 RID: 135281 RVA: 0x00B77713 File Offset: 0x00B75913
		static WsdlSoapHeaderBehavior()
		{
			WsdlSoapHeaderBehavior.xmlReaderSettings.IgnoreComments = true;
			WsdlSoapHeaderBehavior.xmlReaderSettings.IgnoreWhitespace = true;
		}

		// Token: 0x06021072 RID: 135282 RVA: 0x00B77738 File Offset: 0x00B75938
		public WsdlSoapHeaderBehavior(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			if (lobSystemInstanceProperties.ContainsKey("SoapHeaderUserNameMemberName") && lobSystemInstanceProperties.ContainsKey("SoapHeaderUserNameMemberFieldName") && lobSystemInstanceProperties.ContainsKey("SoapHeaderPasswordMemberName") && lobSystemInstanceProperties.ContainsKey("SoapHeaderPasswordMemberFieldName"))
			{
				ULS.SendTraceTag(1630893425U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring metadata exposed custom headers");
				Type type = WcfSystemPropertyParser.GetType(lobSystemInstanceProperties, "SoapHeaderUserNameMemberName");
				FieldInfo field = WcfSystemPropertyParser.GetField(lobSystemInstanceProperties, "SoapHeaderUserNameMemberFieldName", type);
				Type type2 = WcfSystemPropertyParser.GetType(lobSystemInstanceProperties, "SoapHeaderPasswordMemberName");
				FieldInfo field2 = WcfSystemPropertyParser.GetField(lobSystemInstanceProperties, "SoapHeaderPasswordMemberFieldName", type2);
				string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
				if (this.ssoProvider == null)
				{
					this.InitializeSsoProvider(lobSystemInstanceProperties);
				}
				this.clientMessageInspectors.Add(new WsdlSoapHeaderMessageInspector(this.ssoProvider, ssoApplicationId, type, field, type2, field2));
			}
			if (lobSystemInstanceProperties.ContainsKey("SoapHeaderXml") && lobSystemInstanceProperties.ContainsKey("SoapHeaderXmlUserNameToken") && lobSystemInstanceProperties.ContainsKey("SoapHeaderXmlPasswordToken"))
			{
				string @string = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderXml");
				this.EnsureValidXmlSoapHeader(@string);
				ULS.SendTraceTag(1630893426U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring XML blob custom headers");
				string string2 = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderXmlUserNameToken");
				string string3 = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderXmlPasswordToken");
				string ssoApplicationId2 = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
				if (this.ssoProvider == null)
				{
					this.InitializeSsoProvider(lobSystemInstanceProperties);
				}
				this.clientMessageInspectors.Add(new BdcCustomXmlSoapHeaderMessageInspector(this.ssoProvider, ssoApplicationId2, @string, string2, string3));
			}
			if (lobSystemInstanceProperties.ContainsKey("SoapHeaderLocale"))
			{
				ULS.SendTraceTag(1664449073U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring locale message header implementation");
				string string4 = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderLocale");
				string string5 = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderLocaleToken");
				string string6 = WcfSystemPropertyParser.GetString(lobSystemInstanceProperties, "SoapHeaderLocaleFormat");
				this.clientMessageInspectors.Add(new BdcLocaleSoapHeaderMessageInspector(string4, string5, string6));
			}
			if (lobSystemInstanceProperties.ContainsKey("SoapHeaderType"))
			{
				ULS.SendTraceTag(1630893427U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring custom message header implementation");
				string ssoApplicationId3 = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
				if (this.ssoProvider == null)
				{
					this.InitializeSsoProvider(lobSystemInstanceProperties);
				}
				Type soapHeaderType = WcfSystemPropertyParser.GetSoapHeaderType(lobSystemInstanceProperties, "SoapHeaderType");
				this.clientMessageInspectors.Add(new SuppliedSoapHeaderMessageInspector(this.ssoProvider, ssoApplicationId3, soapHeaderType));
			}
		}

		// Token: 0x06021073 RID: 135283 RVA: 0x00B77997 File Offset: 0x00B75B97
		public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x06021074 RID: 135284 RVA: 0x00B7799C File Offset: 0x00B75B9C
		public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
		{
			if (clientRuntime == null)
			{
				throw new ArgumentNullException("clientRuntime");
			}
			foreach (IClientMessageInspector clientMessageInspector in this.clientMessageInspectors)
			{
				clientRuntime.MessageInspectors.Add(clientMessageInspector);
			}
		}

		// Token: 0x06021075 RID: 135285 RVA: 0x00B77A04 File Offset: 0x00B75C04
		public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
		{
		}

		// Token: 0x06021076 RID: 135286 RVA: 0x00B77A06 File Offset: 0x00B75C06
		public void Validate(ServiceEndpoint endpoint)
		{
		}

		// Token: 0x06021077 RID: 135287 RVA: 0x00B77A08 File Offset: 0x00B75C08
		private void InitializeSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			string ssoProviderTypeName = LobSystemInstancePropertyParser.GetSsoProviderTypeName(lobSystemInstanceProperties, "SsoProviderImplementation");
			this.ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(ssoProviderTypeName);
		}

		// Token: 0x06021078 RID: 135288 RVA: 0x00B77A30 File Offset: 0x00B75C30
		private void EnsureValidXmlSoapHeader(string xmlBlob)
		{
			if (string.IsNullOrEmpty(xmlBlob))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CustomSoapHeader_InvalidSoapHeaderXml"), new object[] { "SoapHeaderXml", xmlBlob }));
			}
			XmlReader xmlReader = XmlReader.Create(new StringReader(xmlBlob), WsdlSoapHeaderBehavior.xmlReaderSettings);
			try
			{
				while (xmlReader.Read())
				{
				}
			}
			catch (XmlException)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CustomSoapHeader_InvalidSoapHeaderXml"), new object[] { "SoapHeaderXml", xmlBlob }));
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
		}

		// Token: 0x0401AC66 RID: 109670
		private readonly List<IClientMessageInspector> clientMessageInspectors = new List<IClientMessageInspector>(3);

		// Token: 0x0401AC67 RID: 109671
		private ISecureStoreProvider ssoProvider;

		// Token: 0x0401AC68 RID: 109672
		private static XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
	}
}
