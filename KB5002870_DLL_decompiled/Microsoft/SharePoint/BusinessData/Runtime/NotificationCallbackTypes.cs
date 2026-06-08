using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class NotificationCallbackTypes
{
	private static Lazy<NotificationCallbackTypes> instance = new Lazy<NotificationCallbackTypes>(() => new NotificationCallbackTypes());

	private Dictionary<string, BusinessNotificationCallbackType> callbackTypes;

	private readonly string CallbackTypeSchema = string.Format(CultureInfo.InvariantCulture, "<xs:schema id=\"CallbackType\"\r\n    targetNamespace=\"http://schemas.microsoft.com/windows/2012/BusinessDataCatalog/CallbackTypes.xsd\"\r\n    elementFormDefault=\"qualified\"\r\n    xmlns=\"http://schemas.microsoft.com/windows/2012/BusinessDataCatalog/CallbackTypes.xsd\"\r\n    xmlns:mstns=\"http://schemas.microsoft.com/windows/2012/BusinessDataCatalog/CallbackTypes.xsd\"\r\n    xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n>\r\n  <xs:element name=\"{0}\" type=\"BusinessNotifications\"/>\r\n  <xs:complexType name=\"BusinessNotifications\">\r\n    <xs:sequence minOccurs=\"1\" maxOccurs=\"1\">\r\n      <xs:element name=\"{1}\" type=\"CallbackTypes\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"CallbackTypes\">\r\n    <xs:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"{2}\" type=\"CallbackType\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"SubscriptionStore\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"{6}\"/>\r\n      <xs:enumeration value=\"{7}\" />\r\n      <xs:enumeration value=\"{8}\" />\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"CallbackType\">\r\n    <xs:sequence>\r\n      <xs:element name=\"{3}\" minOccurs=\"1\" maxOccurs=\"1\">\r\n        <xs:simpleType>\r\n          <xs:restriction base=\"xs:string\">\r\n            <xs:minLength value=\"1\"/>\r\n          </xs:restriction>\r\n        </xs:simpleType>\r\n      </xs:element>\r\n      <xs:element name=\"{4}\" type=\"SubscriptionStore\" minOccurs=\"1\" maxOccurs=\"1\"></xs:element>\r\n    </xs:sequence>\r\n    <xs:attribute name=\"{5}\" type=\"xs:string\"/>\r\n  </xs:complexType>\r\n</xs:schema>", BusinessSubscriptionContants.BusinessNotifications, BusinessSubscriptionContants.CallbackTypes, BusinessSubscriptionContants.CallbackType, BusinessSubscriptionContants.NotificationProcessor, BusinessSubscriptionContants.SubscriptionStore, BusinessSubscriptionContants.Name, SubscriptionStoreLocation.DeliveryAddressRelative.ToString(), SubscriptionStoreLocation.DefaultStore.ToString(), SubscriptionStoreLocation.CurrentContext.ToString());

	internal static NotificationCallbackTypes Instance => instance.Value;

	private string CallbackTypesXmlPath => SPUtility.GetVersionedGenericSetupPath(BusinessSubscriptionContants.CallbackTypesSchemaFile, 15);

	private Dictionary<string, BusinessNotificationCallbackType> CallbackTypes
	{
		get
		{
			if (callbackTypes == null)
			{
				callbackTypes = LoadCallbackTypes();
			}
			return callbackTypes;
		}
	}

	private NotificationCallbackTypes()
	{
	}

	internal SubscriptionStoreLocation GetUrlType(string callbackType)
	{
		if (!CallbackTypes.ContainsKey(callbackType))
		{
			ULS.SendTraceTag(1454536u, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.High, "Unsupported callbacktype {0} has been requested", callbackType);
			throw new BdcNotificationException(BdcNotificationErrorCode.InvalidCallbackType);
		}
		return CallbackTypes[callbackType].UrlType;
	}

	internal INotificationProcessor GetNotificationProcessor(string callbackTypeName)
	{
		if (string.IsNullOrEmpty(callbackTypeName))
		{
			ULS.SendTraceTag(1454537u, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.High, "Unsupported callbacktype=null has been requested");
			throw new ArgumentNullException("callbackTypeName");
		}
		if (!CallbackTypes.ContainsKey(callbackTypeName))
		{
			ULS.SendTraceTag(1454538u, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.High, "Unsupported callbacktype {0} has been requested", callbackTypeName);
			throw new BdcNotificationException(BdcNotificationErrorCode.InvalidCallbackType);
		}
		BusinessNotificationCallbackType businessNotificationCallbackType = CallbackTypes[callbackTypeName];
		try
		{
			Type type = Type.GetType(businessNotificationCallbackType.NotificationProcessor, throwOnError: true);
			return (INotificationProcessor)Activator.CreateInstance(type);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(832987u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not load NotificationProcessor for callbacktype={0}. Exception={1}. ", businessNotificationCallbackType, ex.ToString());
			throw new BdcNotificationException(BdcNotificationErrorCode.NotificationProcessorNotFound);
		}
	}

	private Dictionary<string, BusinessNotificationCallbackType> LoadCallbackTypes()
	{
		Dictionary<string, BusinessNotificationCallbackType> dictionary = new Dictionary<string, BusinessNotificationCallbackType>();
		XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(CallbackTypeSchema));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XmlTextReader schemaDocument = xmlTextReader;
		xmlSchemaSet.Add(null, schemaDocument);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Document;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.Schemas = xmlSchemaSet;
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				XmlReader reader = XmlReader.Create(CallbackTypesXmlPath, xmlReaderSettings);
				xmlDocument.Load(reader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			if (documentElement.Name != BusinessSubscriptionContants.BusinessNotifications)
			{
				throw new XmlSchemaValidationException("BusinessNotifications is not the root element");
			}
			XmlNodeList elementsByTagName = documentElement.GetElementsByTagName(BusinessSubscriptionContants.CallbackTypes);
			if (elementsByTagName == null || elementsByTagName.Count < 1)
			{
				throw new XmlSchemaValidationException("No CallbackTypes element present.");
			}
			XmlElement xmlElement = (XmlElement)elementsByTagName[0];
			foreach (XmlNode childNode in xmlElement.ChildNodes)
			{
				BusinessNotificationCallbackType businessNotificationCallbackType = BusinessNotificationCallbackType.Deserialize((XmlElement)childNode);
				dictionary[businessNotificationCallbackType.Name] = businessNotificationCallbackType;
			}
			return dictionary;
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(832988u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not load CallbackTypes.xml file. Exception {0}. ", ex.ToString());
			throw new BdcNotificationException(BdcNotificationErrorCode.CallbackTypesXmlNotLoaded);
		}
		catch (XmlSchemaValidationException ex2)
		{
			ULS.SendTraceTag(832989u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not load CallbackTypes.xml file. Exception {0}. ", ex2.ToString());
			throw new BdcNotificationException(BdcNotificationErrorCode.CallbackTypesXmlNotLoaded);
		}
	}
}
