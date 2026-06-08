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

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200385B RID: 14427
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class NotificationCallbackTypes
	{
		// Token: 0x06021475 RID: 136309 RVA: 0x00B8ABB4 File Offset: 0x00B88DB4
		private NotificationCallbackTypes()
		{
		}

		// Token: 0x1700A84E RID: 43086
		// (get) Token: 0x06021476 RID: 136310 RVA: 0x00B8AC3F File Offset: 0x00B88E3F
		internal static NotificationCallbackTypes Instance
		{
			get
			{
				return NotificationCallbackTypes.instance.Value;
			}
		}

		// Token: 0x06021477 RID: 136311 RVA: 0x00B8AC4C File Offset: 0x00B88E4C
		internal SubscriptionStoreLocation GetUrlType(string callbackType)
		{
			if (!this.CallbackTypes.ContainsKey(callbackType))
			{
				ULS.SendTraceTag(1454536U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.High, "Unsupported callbacktype {0} has been requested", new object[] { callbackType });
				throw new BdcNotificationException(BdcNotificationErrorCode.InvalidCallbackType);
			}
			return this.CallbackTypes[callbackType].UrlType;
		}

		// Token: 0x06021478 RID: 136312 RVA: 0x00B8ACA4 File Offset: 0x00B88EA4
		internal INotificationProcessor GetNotificationProcessor(string callbackTypeName)
		{
			if (string.IsNullOrEmpty(callbackTypeName))
			{
				ULS.SendTraceTag(1454537U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.High, "Unsupported callbacktype=null has been requested");
				throw new ArgumentNullException("callbackTypeName");
			}
			if (!this.CallbackTypes.ContainsKey(callbackTypeName))
			{
				ULS.SendTraceTag(1454538U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.High, "Unsupported callbacktype {0} has been requested", new object[] { callbackTypeName });
				throw new BdcNotificationException(BdcNotificationErrorCode.InvalidCallbackType);
			}
			BusinessNotificationCallbackType businessNotificationCallbackType = this.CallbackTypes[callbackTypeName];
			INotificationProcessor notificationProcessor;
			try
			{
				Type type = Type.GetType(businessNotificationCallbackType.NotificationProcessor, true);
				notificationProcessor = (INotificationProcessor)Activator.CreateInstance(type);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(832987U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not load NotificationProcessor for callbacktype={0}. Exception={1}. ", new object[]
				{
					businessNotificationCallbackType,
					ex.ToString()
				});
				throw new BdcNotificationException(BdcNotificationErrorCode.NotificationProcessorNotFound);
			}
			return notificationProcessor;
		}

		// Token: 0x1700A84F RID: 43087
		// (get) Token: 0x06021479 RID: 136313 RVA: 0x00B8AD88 File Offset: 0x00B88F88
		private string CallbackTypesXmlPath
		{
			get
			{
				return SPUtility.GetVersionedGenericSetupPath(BusinessSubscriptionContants.CallbackTypesSchemaFile, 15);
			}
		}

		// Token: 0x1700A850 RID: 43088
		// (get) Token: 0x0602147A RID: 136314 RVA: 0x00B8AD96 File Offset: 0x00B88F96
		private Dictionary<string, BusinessNotificationCallbackType> CallbackTypes
		{
			get
			{
				if (this.callbackTypes == null)
				{
					this.callbackTypes = this.LoadCallbackTypes();
				}
				return this.callbackTypes;
			}
		}

		// Token: 0x0602147B RID: 136315 RVA: 0x00B8ADB4 File Offset: 0x00B88FB4
		private Dictionary<string, BusinessNotificationCallbackType> LoadCallbackTypes()
		{
			Dictionary<string, BusinessNotificationCallbackType> dictionary = new Dictionary<string, BusinessNotificationCallbackType>();
			XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.CallbackTypeSchema))
			{
				DtdProcessing = DtdProcessing.Prohibit
			};
			xmlSchemaSet.Add(null, xmlTextReader);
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
					XmlReader xmlReader = XmlReader.Create(this.CallbackTypesXmlPath, xmlReaderSettings);
					xmlDocument.Load(xmlReader);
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
				foreach (object obj in xmlElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					BusinessNotificationCallbackType businessNotificationCallbackType = BusinessNotificationCallbackType.Deserialize((XmlElement)xmlNode);
					dictionary[businessNotificationCallbackType.Name] = businessNotificationCallbackType;
				}
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(832988U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not load CallbackTypes.xml file. Exception {0}. ", new object[] { ex.ToString() });
				throw new BdcNotificationException(BdcNotificationErrorCode.CallbackTypesXmlNotLoaded);
			}
			catch (XmlSchemaValidationException ex2)
			{
				ULS.SendTraceTag(832989U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not load CallbackTypes.xml file. Exception {0}. ", new object[] { ex2.ToString() });
				throw new BdcNotificationException(BdcNotificationErrorCode.CallbackTypesXmlNotLoaded);
			}
			return dictionary;
		}

		// Token: 0x0401AF9F RID: 110495
		private static Lazy<NotificationCallbackTypes> instance = new Lazy<NotificationCallbackTypes>(() => new NotificationCallbackTypes());

		// Token: 0x0401AFA0 RID: 110496
		private Dictionary<string, BusinessNotificationCallbackType> callbackTypes;

		// Token: 0x0401AFA1 RID: 110497
		private readonly string CallbackTypeSchema = string.Format(CultureInfo.InvariantCulture, "<xs:schema id=\"CallbackType\"\r\n    targetNamespace=\"http://schemas.microsoft.com/windows/2012/BusinessDataCatalog/CallbackTypes.xsd\"\r\n    elementFormDefault=\"qualified\"\r\n    xmlns=\"http://schemas.microsoft.com/windows/2012/BusinessDataCatalog/CallbackTypes.xsd\"\r\n    xmlns:mstns=\"http://schemas.microsoft.com/windows/2012/BusinessDataCatalog/CallbackTypes.xsd\"\r\n    xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n>\r\n  <xs:element name=\"{0}\" type=\"BusinessNotifications\"/>\r\n  <xs:complexType name=\"BusinessNotifications\">\r\n    <xs:sequence minOccurs=\"1\" maxOccurs=\"1\">\r\n      <xs:element name=\"{1}\" type=\"CallbackTypes\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"CallbackTypes\">\r\n    <xs:sequence minOccurs=\"0\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"{2}\" type=\"CallbackType\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"SubscriptionStore\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"{6}\"/>\r\n      <xs:enumeration value=\"{7}\" />\r\n      <xs:enumeration value=\"{8}\" />\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"CallbackType\">\r\n    <xs:sequence>\r\n      <xs:element name=\"{3}\" minOccurs=\"1\" maxOccurs=\"1\">\r\n        <xs:simpleType>\r\n          <xs:restriction base=\"xs:string\">\r\n            <xs:minLength value=\"1\"/>\r\n          </xs:restriction>\r\n        </xs:simpleType>\r\n      </xs:element>\r\n      <xs:element name=\"{4}\" type=\"SubscriptionStore\" minOccurs=\"1\" maxOccurs=\"1\"></xs:element>\r\n    </xs:sequence>\r\n    <xs:attribute name=\"{5}\" type=\"xs:string\"/>\r\n  </xs:complexType>\r\n</xs:schema>", new object[]
		{
			BusinessSubscriptionContants.BusinessNotifications,
			BusinessSubscriptionContants.CallbackTypes,
			BusinessSubscriptionContants.CallbackType,
			BusinessSubscriptionContants.NotificationProcessor,
			BusinessSubscriptionContants.SubscriptionStore,
			BusinessSubscriptionContants.Name,
			SubscriptionStoreLocation.DeliveryAddressRelative.ToString(),
			SubscriptionStoreLocation.DefaultStore.ToString(),
			SubscriptionStoreLocation.CurrentContext.ToString()
		});
	}
}
