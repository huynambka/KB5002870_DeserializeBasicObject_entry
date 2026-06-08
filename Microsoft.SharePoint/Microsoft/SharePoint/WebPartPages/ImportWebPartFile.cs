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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003010 RID: 12304
	internal class ImportWebPartFile
	{
		// Token: 0x0601DCA1 RID: 122017 RVA: 0x00A4AC4C File Offset: 0x00A48E4C
		internal static WebPart Import(SPSerializationBinderBase serializationBinder, XmlReader reader)
		{
			WebPart webPart = null;
			string text = null;
			Type type = null;
			byte[] array = null;
			byte[] array2 = null;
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
				while (i < xmlNodeList2.Count)
				{
					if ("metaData" == xmlNodeList2[i].LocalName)
					{
						xmlNode2 = xmlNodeList2[i];
						break;
					}
					i++;
				}
				if (xmlNode2 == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetStringTemp("NullTypeName", "metaData", "webpart"));
				}
				XmlNode xmlNode3 = xmlNode2.SelectSingleNode("wpv3:importErrorMessage", xmlNamespaceManager);
				if (xmlNode3 != null)
				{
					text = ImportWebPartFile.ReadElementString(xmlNode3);
				}
				XmlNode xmlNode4 = xmlNode2.SelectSingleNode("wpv3:type", xmlNamespaceManager);
				if (xmlNode4 == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetStringTemp("NullTypeName", "type", "webpart"));
				}
				string xmlAttributeValue = ImportWebPartFile.GetXmlAttributeValue(xmlNode4, "name");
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
								XmlNodeList xmlNodeList4 = xmlNode7.SelectNodes("wpv3:property", xmlNamespaceManager);
								ImportWebPartFile.AddToProperyArrayLists(type, personalizableProperties, xmlNodeList4, binaryWebPartSerializerWriter, true);
							}
						}
						XmlNodeList xmlNodeList5 = xmlNode6.SelectNodes("wpv3:property", xmlNamespaceManager);
						ImportWebPartFile.AddToProperyArrayLists(type, personalizableProperties, xmlNodeList5, binaryWebPartSerializerWriter, false);
						array = ((IBinaryWebPartDatabaseSerializedData)binaryWebPartSerializerWriter).GetSharedData();
						array2 = ((IBinaryWebPartDatabaseSerializedData)binaryWebPartSerializerWriter).GetUserData();
					}
				}
				Guid typeId = SafeControls.GetTypeId(type, type.Assembly.FullName);
				BinaryWebPartDeserializer binaryWebPartDeserializer = BinaryWebPartDeserializer.CreateBinaryDeserializer(null, serializationBinder, null, typeId, type.Assembly.FullName, type.FullName, Guid.Empty, null, null, null, null, array2, array, null, null, new bool?(true), type, null, null, BinaryWebPartDeserializerFlag.DataNeedsValidation | BinaryWebPartDeserializerFlag.TreatPropertyNamesAsCaseSensitive | BinaryWebPartDeserializerFlag.IVersioningSupportForPropertySetValueErrors | BinaryWebPartDeserializerFlag.IgnoreAttachedProperties | BinaryWebPartDeserializerFlag.ValidateDataIsNotVersion1, null, null);
				webPart = binaryWebPartDeserializer.Deserialize();
			}
			catch (WebPartPageUserException)
			{
				throw;
			}
			catch (XmlException ex)
			{
				ImportWebPartFile.ThrowGenericXmlParseException(ex);
			}
			catch (Exception ex2)
			{
				if (null != type && !type.Assembly.GlobalAssemblyCache && !type.Assembly.IsDefined(typeof(AllowPartiallyTrustedCallersAttribute), true))
				{
					text = WebPartPageResource.GetString("ImportRequiresAPTCA");
				}
				if (string.IsNullOrEmpty(text))
				{
					text = WebPartPageResource.GetString("DefaultImportErrorMessage");
				}
				throw new WebPartPageUserException(text, ex2);
			}
			return webPart;
		}

		// Token: 0x0601DCA2 RID: 122018 RVA: 0x00A4AFC8 File Offset: 0x00A491C8
		private static bool IsTypeSafeToConvert(Type webPartType, string propertyName, Type propertyType)
		{
			bool flag = false;
			if (propertyType == typeof(int) || propertyType == typeof(short) || propertyType == typeof(int) || propertyType == typeof(long) || propertyType == typeof(bool) || propertyType == typeof(bool) || propertyType == typeof(Guid) || propertyType == typeof(Unit) || propertyType == typeof(uint))
			{
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(594359117U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Trying to type convert a non personalizable property in webpart {0}.  Property name {1}.  Property type {2}", new object[] { webPartType, propertyName, propertyType });
			}
			return flag;
		}

		// Token: 0x0601DCA3 RID: 122019 RVA: 0x00A4B0AC File Offset: 0x00A492AC
		private static void AddToProperyArrayLists(Type webPartType, Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties, XmlNodeList webPartPropertyNodes, BinaryWebPartSerializerWriter writer, bool isIPersonalizableProperties)
		{
			foreach (object obj in webPartPropertyNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string xmlAttributeValue = ImportWebPartFile.GetXmlAttributeValue(xmlNode, "name");
				string xmlAttributeValue2 = ImportWebPartFile.GetXmlAttributeValue(xmlNode, "type");
				string xmlAttributeValue3 = ImportWebPartFile.GetXmlAttributeValue(xmlNode, "scope");
				bool flag = string.Equals(ImportWebPartFile.GetXmlAttributeValue(xmlNode, "null"), "true", StringComparison.OrdinalIgnoreCase);
				string text = ImportWebPartFile.ReadElementString(xmlNode);
				if (string.IsNullOrEmpty(xmlAttributeValue))
				{
					ULS.SendTraceTag(98889U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Null propertyName importing WebPart file.");
					ImportWebPartFile.ThrowGenericXmlParseException(null);
				}
				if (!(xmlAttributeValue == "AuthorizationFilter") && !(xmlAttributeValue == "ZoneID") && !(xmlAttributeValue == "ZoneIndex"))
				{
					Type type = ((!string.IsNullOrEmpty(xmlAttributeValue2)) ? ImportWebPartFile.GetExportType(xmlAttributeValue2) : null);
					TypeConverter typeConverter = null;
					SPPersonalizablePropertyEntry sppersonalizablePropertyEntry;
					if (personalizableProperties.TryGetValue(xmlAttributeValue, out sppersonalizablePropertyEntry))
					{
						SPPropertyInfoPropertyEntry sppropertyInfoPropertyEntry = sppersonalizablePropertyEntry as SPPropertyInfoPropertyEntry;
						if (sppropertyInfoPropertyEntry != null && (null == type || type == sppropertyInfoPropertyEntry.PropertyType) && typeof(string) != sppropertyInfoPropertyEntry.PropertyType)
						{
							ExtendedPropertyInfo extendedPropertyInfo = new ExtendedPropertyInfo(webPartType, sppropertyInfoPropertyEntry.PropertyInfo);
							typeConverter = extendedPropertyInfo.TypeConverterForStringValues;
						}
					}
					if (typeConverter == null && null != type && typeof(string) != type && ImportWebPartFile.IsTypeSafeToConvert(webPartType, xmlAttributeValue, type))
					{
						typeConverter = TypeDescriptor.GetConverter(type);
						if (!ExtendedPropertyInfo.CanConvertToFrom(typeConverter, typeof(string)))
						{
							typeConverter = null;
						}
					}
					object obj2;
					if (flag)
					{
						obj2 = null;
					}
					else if (typeConverter != null)
					{
						obj2 = typeConverter.ConvertFromInvariantString(text);
					}
					else
					{
						obj2 = text;
					}
					PersonalizationScope personalizationScope = (string.Equals(xmlAttributeValue3, PersonalizationScope.Shared.ToString(), StringComparison.OrdinalIgnoreCase) ? PersonalizationScope.Shared : PersonalizationScope.User);
					if (isIPersonalizableProperties)
					{
						writer.AddIPersonalizableProperty(xmlAttributeValue, obj2, personalizationScope);
					}
					else
					{
						writer.AddPersonalizedProperty(xmlAttributeValue, obj2, personalizationScope, null);
					}
				}
			}
		}

		// Token: 0x0601DCA4 RID: 122020 RVA: 0x00A4B2C8 File Offset: 0x00A494C8
		private static string ReadElementString(XmlNode nodeElement)
		{
			string text = string.Empty;
			XmlNodeList childNodes = nodeElement.ChildNodes;
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNodeType nodeType = xmlNode.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
					break;
				default:
					switch (nodeType)
					{
					case XmlNodeType.Whitespace:
					case XmlNodeType.SignificantWhitespace:
						break;
					default:
						ImportWebPartFile.ThrowGenericXmlParseException(null);
						continue;
					}
					break;
				}
				text += xmlNode.Value;
			}
			return text;
		}

		// Token: 0x0601DCA5 RID: 122021 RVA: 0x00A4B368 File Offset: 0x00A49568
		private static string GetXmlAttributeValue(XmlNode xn, string attr)
		{
			XmlAttribute xmlAttribute = xn.Attributes[attr];
			if (xmlAttribute != null)
			{
				return xmlAttribute.Value;
			}
			return null;
		}

		// Token: 0x0601DCA6 RID: 122022 RVA: 0x00A4B390 File Offset: 0x00A49590
		private static Type GetExportType(string typeName)
		{
			switch (typeName)
			{
			case "string":
				return typeof(string);
			case "int":
				return typeof(int);
			case "bool":
				return typeof(bool);
			case "double":
				return typeof(double);
			case "single":
				return typeof(float);
			case "datetime":
				return typeof(DateTime);
			case "color":
				return typeof(Color);
			case "unit":
				return typeof(Unit);
			case "fontsize":
				return typeof(FontSize);
			case "direction":
				return typeof(ContentDirection);
			case "helpmode":
				return typeof(WebPartHelpMode);
			case "chromestate":
				return typeof(PartChromeState);
			case "chrometype":
				return typeof(PartChromeType);
			case "exportmode":
				return typeof(WebPartExportMode);
			case "object":
				return typeof(object);
			}
			return BuildManager.GetType(typeName, false);
		}

		// Token: 0x0601DCA7 RID: 122023 RVA: 0x00A4B580 File Offset: 0x00A49780
		private static void ThrowGenericXmlParseException(Exception innerException)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"), innerException);
		}
	}
}
