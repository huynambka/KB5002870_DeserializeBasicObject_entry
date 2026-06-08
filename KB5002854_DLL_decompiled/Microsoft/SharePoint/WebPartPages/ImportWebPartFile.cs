using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Security;
using System.Web.Compilation;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class ImportWebPartFile
{
	internal static System.Web.UI.WebControls.WebParts.WebPart Import(SPSerializationBinderBase serializationBinder, XmlReader reader)
	{
		System.Web.UI.WebControls.WebParts.WebPart result = null;
		string text = null;
		Type type = null;
		byte[] sharedData = null;
		byte[] userData = null;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(reader);
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wpv3", "http://schemas.microsoft.com/WebPart/v3");
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("webParts/wpv3:webPart", xmlNamespaceManager);
			if (1 > xmlNodeList.Count || xmlNodeList.Count == 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
			}
			XmlNode xmlNode = xmlNodeList[0];
			XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("wpv3:*", xmlNamespaceManager);
			int i = 0;
			XmlNode xmlNode2 = null;
			for (; i < xmlNodeList2.Count; i++)
			{
				if ("metaData" == xmlNodeList2[i].LocalName)
				{
					xmlNode2 = xmlNodeList2[i];
					break;
				}
			}
			if (xmlNode2 == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetStringTemp("NullTypeName", "metaData", "webpart"));
			}
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("wpv3:importErrorMessage", xmlNamespaceManager);
			if (xmlNode3 != null)
			{
				text = ReadElementString(xmlNode3);
			}
			XmlNode xmlNode4 = xmlNode2.SelectSingleNode("wpv3:type", xmlNamespaceManager);
			if (xmlNode4 == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetStringTemp("NullTypeName", "type", "webpart"));
			}
			string xmlAttributeValue = GetXmlAttributeValue(xmlNode4, "name");
			type = Type.GetType(xmlAttributeValue);
			if (null == type)
			{
				if (string.IsNullOrEmpty(text))
				{
					text = WebPartPageResource.GetString("DefaultImportErrorMessage");
				}
				throw new WebPartPageUserException(text);
			}
			XmlNode xmlNode5 = null;
			for (i++; i < xmlNodeList2.Count; i++)
			{
				if ("data" == xmlNodeList2[i].LocalName)
				{
					xmlNode5 = xmlNodeList2[i];
					break;
				}
			}
			if (xmlNode5 != null)
			{
				BinaryWebPartSerializerWriter binaryWebPartSerializerWriter = new BinaryWebPartSerializerWriter(serializationBinder, SerializationMode.UserAndShared);
				XmlNode xmlNode6 = xmlNode5.SelectSingleNode("wpv3:properties", xmlNamespaceManager);
				if (xmlNode6 != null)
				{
					Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(type);
					XmlNodeList xmlNodeList3 = xmlNode6.SelectNodes("wpv3:*", xmlNamespaceManager);
					if (xmlNodeList3.Count > 0)
					{
						XmlNode xmlNode7 = xmlNodeList3[0];
						if (xmlNode7.LocalName == "ipersonalizable")
						{
							XmlNodeList webPartPropertyNodes = xmlNode7.SelectNodes("wpv3:property", xmlNamespaceManager);
							AddToProperyArrayLists(type, personalizableProperties, webPartPropertyNodes, binaryWebPartSerializerWriter, isIPersonalizableProperties: true);
						}
					}
					XmlNodeList webPartPropertyNodes2 = xmlNode6.SelectNodes("wpv3:property", xmlNamespaceManager);
					AddToProperyArrayLists(type, personalizableProperties, webPartPropertyNodes2, binaryWebPartSerializerWriter, isIPersonalizableProperties: false);
					sharedData = ((IBinaryWebPartDatabaseSerializedData)binaryWebPartSerializerWriter).GetSharedData();
					userData = ((IBinaryWebPartDatabaseSerializedData)binaryWebPartSerializerWriter).GetUserData();
				}
			}
			Guid typeId = SafeControls.GetTypeId(type, type.Assembly.FullName);
			BinaryWebPartDeserializer binaryWebPartDeserializer = BinaryWebPartDeserializer.CreateBinaryDeserializer(null, serializationBinder, null, typeId, type.Assembly.FullName, type.FullName, Guid.Empty, null, null, null, null, userData, sharedData, null, null, true, type, null, null, BinaryWebPartDeserializerFlag.DataNeedsValidation | BinaryWebPartDeserializerFlag.TreatPropertyNamesAsCaseSensitive | BinaryWebPartDeserializerFlag.IVersioningSupportForPropertySetValueErrors | BinaryWebPartDeserializerFlag.IgnoreAttachedProperties | BinaryWebPartDeserializerFlag.ValidateDataIsNotVersion1);
			result = binaryWebPartDeserializer.Deserialize();
		}
		catch (WebPartPageUserException)
		{
			throw;
		}
		catch (XmlException innerException)
		{
			ThrowGenericXmlParseException(innerException);
		}
		catch (Exception inner)
		{
			if (null != type && !type.Assembly.GlobalAssemblyCache && !type.Assembly.IsDefined(typeof(AllowPartiallyTrustedCallersAttribute), inherit: true))
			{
				text = WebPartPageResource.GetString("ImportRequiresAPTCA");
			}
			if (string.IsNullOrEmpty(text))
			{
				text = WebPartPageResource.GetString("DefaultImportErrorMessage");
			}
			throw new WebPartPageUserException(text, inner);
		}
		return result;
	}

	private static bool IsTypeSafeToConvert(Type webPartType, string propertyName, Type propertyType)
	{
		bool flag = false;
		if (propertyType == typeof(int) || propertyType == typeof(short) || propertyType == typeof(int) || propertyType == typeof(long) || propertyType == typeof(bool) || propertyType == typeof(bool) || propertyType == typeof(Guid) || propertyType == typeof(Unit) || propertyType == typeof(uint))
		{
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(594359117u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Trying to type convert a non personalizable property in webpart {0}.  Property name {1}.  Property type {2}", webPartType, propertyName, propertyType);
		}
		return flag;
	}

	private static void AddToProperyArrayLists(Type webPartType, Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties, XmlNodeList webPartPropertyNodes, BinaryWebPartSerializerWriter writer, bool isIPersonalizableProperties)
	{
		foreach (XmlNode webPartPropertyNode in webPartPropertyNodes)
		{
			string xmlAttributeValue = GetXmlAttributeValue(webPartPropertyNode, "name");
			string xmlAttributeValue2 = GetXmlAttributeValue(webPartPropertyNode, "type");
			string xmlAttributeValue3 = GetXmlAttributeValue(webPartPropertyNode, "scope");
			bool flag = string.Equals(GetXmlAttributeValue(webPartPropertyNode, "null"), "true", StringComparison.OrdinalIgnoreCase);
			string text = ReadElementString(webPartPropertyNode);
			if (string.IsNullOrEmpty(xmlAttributeValue))
			{
				ULS.SendTraceTag(98889u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Null propertyName importing WebPart file.");
				ThrowGenericXmlParseException(null);
			}
			switch (xmlAttributeValue)
			{
			case "AuthorizationFilter":
			case "ZoneID":
			case "ZoneIndex":
				continue;
			}
			Type type = ((!string.IsNullOrEmpty(xmlAttributeValue2)) ? GetExportType(xmlAttributeValue2) : null);
			TypeConverter typeConverter = null;
			SPPropertyInfoPropertyEntry sPPropertyInfoPropertyEntry = null;
			if (personalizableProperties.TryGetValue(xmlAttributeValue, out var value) && value is SPPropertyInfoPropertyEntry sPPropertyInfoPropertyEntry2 && (null == type || type == sPPropertyInfoPropertyEntry2.PropertyType) && typeof(string) != sPPropertyInfoPropertyEntry2.PropertyType)
			{
				ExtendedPropertyInfo extendedPropertyInfo = new ExtendedPropertyInfo(webPartType, sPPropertyInfoPropertyEntry2.PropertyInfo);
				typeConverter = extendedPropertyInfo.TypeConverterForStringValues;
			}
			if (typeConverter == null && null != type && typeof(string) != type && IsTypeSafeToConvert(webPartType, xmlAttributeValue, type))
			{
				typeConverter = TypeDescriptor.GetConverter(type);
				if (!ExtendedPropertyInfo.CanConvertToFrom(typeConverter, typeof(string)))
				{
					typeConverter = null;
				}
			}
			object propValue = (flag ? null : ((typeConverter == null) ? text : typeConverter.ConvertFromInvariantString(text)));
			PersonalizationScope scope = (string.Equals(xmlAttributeValue3, PersonalizationScope.Shared.ToString(), StringComparison.OrdinalIgnoreCase) ? PersonalizationScope.Shared : PersonalizationScope.User);
			if (isIPersonalizableProperties)
			{
				writer.AddIPersonalizableProperty(xmlAttributeValue, propValue, scope);
			}
			else
			{
				writer.AddPersonalizedProperty(xmlAttributeValue, propValue, scope, null);
			}
		}
	}

	private static string ReadElementString(XmlNode nodeElement)
	{
		string text = string.Empty;
		XmlNodeList childNodes = nodeElement.ChildNodes;
		foreach (XmlNode item in childNodes)
		{
			switch (item.NodeType)
			{
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				text += item.Value;
				break;
			default:
				ThrowGenericXmlParseException(null);
				break;
			}
		}
		return text;
	}

	private static string GetXmlAttributeValue(XmlNode xn, string attr)
	{
		return xn.Attributes[attr]?.Value;
	}

	private static Type GetExportType(string typeName)
	{
		return typeName switch
		{
			"string" => typeof(string), 
			"int" => typeof(int), 
			"bool" => typeof(bool), 
			"double" => typeof(double), 
			"single" => typeof(float), 
			"datetime" => typeof(DateTime), 
			"color" => typeof(Color), 
			"unit" => typeof(Unit), 
			"fontsize" => typeof(FontSize), 
			"direction" => typeof(ContentDirection), 
			"helpmode" => typeof(WebPartHelpMode), 
			"chromestate" => typeof(PartChromeState), 
			"chrometype" => typeof(PartChromeType), 
			"exportmode" => typeof(WebPartExportMode), 
			"object" => typeof(object), 
			_ => BuildManager.GetType(typeName, throwOnError: false), 
		};
	}

	private static void ThrowGenericXmlParseException(Exception innerException)
	{
		throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"), innerException);
	}
}
