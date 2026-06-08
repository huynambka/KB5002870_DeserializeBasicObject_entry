using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036BA RID: 14010
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class MetadataObjectParser
	{
		// Token: 0x0602073E RID: 132926 RVA: 0x00B3CF5C File Offset: 0x00B3B15C
		protected MetadataObjectParser()
		{
		}

		// Token: 0x1700A5C5 RID: 42437
		// (get) Token: 0x0602073F RID: 132927 RVA: 0x00B3CF64 File Offset: 0x00B3B164
		internal static MetadataObjectParser Instance
		{
			get
			{
				return MetadataObjectParser.instance;
			}
		}

		// Token: 0x06020740 RID: 132928 RVA: 0x00B3CF6C File Offset: 0x00B3B16C
		internal static void ResolveMissingElement(string elementName, XmlReader xmlReader, ParseContext context)
		{
			context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectParser_ResolveMissingElement"), new object[] { elementName, xmlReader.Name }));
		}

		// Token: 0x06020741 RID: 132929 RVA: 0x00B3CFB0 File Offset: 0x00B3B1B0
		internal static void ResolveMissingAttribute(string attributeName, XmlReader xmlReader, ParseContext context)
		{
			context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectParser_ResolveMissingAttribute"), new object[] { attributeName, xmlReader.Name }));
		}

		// Token: 0x06020742 RID: 132930 RVA: 0x00B3CFF4 File Offset: 0x00B3B1F4
		internal static void ResolveInvalidElement(string elementName, string error, XmlReader xmlReader, ParseContext context)
		{
			context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectParser_ResolveInvalidElement"), new object[] { elementName, error }));
		}

		// Token: 0x06020743 RID: 132931 RVA: 0x00B3D030 File Offset: 0x00B3B230
		internal static void ResolveInvalidAttribute(string attributeName, string attributeValue, XmlReader xmlReader, ParseContext context)
		{
			context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectParser_ResolveInvalidElement"), new object[] { attributeName, attributeValue, xmlReader.Name }));
		}

		// Token: 0x06020744 RID: 132932 RVA: 0x00B3D078 File Offset: 0x00B3B278
		internal static string ReadXmlName(XmlReader xmlReader, ParseContext context)
		{
			string attribute = xmlReader.GetAttribute("Name");
			if (string.IsNullOrEmpty(attribute))
			{
				MetadataObjectParser.ResolveMissingAttribute("Name", xmlReader, context);
			}
			return attribute;
		}

		// Token: 0x06020745 RID: 132933 RVA: 0x00B3D0A8 File Offset: 0x00B3B2A8
		internal static string ReadXmlDisplayName(XmlReader xmlReader, ParseContext context)
		{
			return xmlReader.GetAttribute("DefaultDisplayName");
		}

		// Token: 0x06020746 RID: 132934 RVA: 0x00B3D0C4 File Offset: 0x00B3B2C4
		internal static bool ReadXmlIsCached(XmlReader xmlReader, ParseContext context)
		{
			string attribute = xmlReader.GetAttribute("IsCached");
			return attribute == null || XmlConvert.ToBoolean(attribute);
		}

		// Token: 0x06020747 RID: 132935 RVA: 0x00B3D0E8 File Offset: 0x00B3B2E8
		internal static void ReadXmlProperties(XmlReader xmlReader, ParseContext context, bool commit, IDictionary currentProperties, string metadataObjectName, Type metadataObjectType)
		{
			while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("Properties"))
			{
				xmlReader.Read();
				return;
			}
			if (xmlReader.Name.Equals("Properties"))
			{
				IDictionary<string, object> dictionary = new Dictionary<string, object>();
				foreach (object obj in currentProperties)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					dictionary[(string)dictionaryEntry.Key] = dictionaryEntry.Value;
				}
				if (xmlReader.ReadToDescendant("Property"))
				{
					string attribute;
					string attribute2;
					for (;;)
					{
						attribute = xmlReader.GetAttribute("Name");
						if (string.IsNullOrEmpty(attribute))
						{
							MetadataObjectParser.ResolveMissingAttribute("Name", xmlReader, context);
						}
						attribute2 = xmlReader.GetAttribute("Type");
						if (string.IsNullOrEmpty(attribute2))
						{
							MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
						}
						Type type = null;
						try
						{
							type = Type.GetType(attribute2, false);
							if (type == null && attribute2.StartsWith("System.Data.", StringComparison.OrdinalIgnoreCase))
							{
								type = typeof(CommandType).Assembly.GetType(attribute2, true);
							}
							else if (type == null)
							{
								type = Type.GetType(attribute2, true);
							}
						}
						catch (Exception ex)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyTypeParseException"), new object[]
							{
								attribute2,
								attribute,
								metadataObjectName + ex.Message
							}));
						}
						if (xmlReader.IsEmptyElement && !type.Equals(typeof(string)))
						{
							break;
						}
						object obj2 = MetadataObjectParser.GenericPropertyTreatment(type, metadataObjectType, xmlReader, context, attribute2, metadataObjectName, attribute);
						if (dictionary.ContainsKey(attribute) && commit)
						{
							context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PropertyCollectionAdmin_Exists"), new object[]
							{
								attribute,
								(obj2 != null) ? obj2.ToString() : "null",
								metadataObjectName
							}));
						}
						dictionary[attribute] = obj2;
						if (!xmlReader.Name.Equals("Property"))
						{
							goto Block_15;
						}
					}
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { attribute, attribute2, metadataObjectName }));
					Block_15:
					if (commit)
					{
						currentProperties.Clear();
						foreach (KeyValuePair<string, object> keyValuePair in dictionary)
						{
							currentProperties.Add(keyValuePair.Key, keyValuePair.Value);
						}
					}
				}
				xmlReader.Read();
			}
		}

		// Token: 0x06020748 RID: 132936 RVA: 0x00B3D3EC File Offset: 0x00B3B5EC
		internal static IList<KeyValuePair<KeyValuePair<string, object>, string>> ReadAllSlicedPropertyTriplets(XmlReader xmlReader, ParseContext context, string metadataObjectName, Type metadataObjectType)
		{
			IList<KeyValuePair<KeyValuePair<string, object>, string>> list = new List<KeyValuePair<KeyValuePair<string, object>, string>>();
			while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("Properties"))
			{
				xmlReader.Read();
				return list;
			}
			if (xmlReader.Name.Equals("Properties"))
			{
				if (xmlReader.ReadToDescendant("Property"))
				{
					string attribute;
					string attribute2;
					for (;;)
					{
						attribute = xmlReader.GetAttribute("Name");
						if (attribute == null)
						{
							MetadataObjectParser.ResolveMissingAttribute("Name", xmlReader, context);
						}
						attribute2 = xmlReader.GetAttribute("Type");
						if (attribute2 == null)
						{
							MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, context);
						}
						string attribute3 = xmlReader.GetAttribute("Slice");
						Type type = null;
						try
						{
							type = Type.GetType(attribute2, false);
							if (type == null && attribute2.StartsWith("System.Data.", StringComparison.OrdinalIgnoreCase))
							{
								type = typeof(CommandType).Assembly.GetType(attribute2, true);
							}
							else if (type == null)
							{
								type = Type.GetType(attribute2, true);
							}
						}
						catch (Exception)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyTypeParseException"), new object[] { attribute2, attribute, metadataObjectName }));
						}
						if (xmlReader.IsEmptyElement && !type.Equals(typeof(string)))
						{
							break;
						}
						object obj = MetadataObjectParser.GenericPropertyTreatment(type, metadataObjectType, xmlReader, context, attribute2, metadataObjectName, attribute);
						list.Add(MetadataObjectParser.CreatePropertyTriplet(attribute, obj, attribute3));
						if (!xmlReader.Name.Equals("Property"))
						{
							goto IL_01D0;
						}
					}
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { attribute, attribute2, metadataObjectName }));
				}
				IL_01D0:
				xmlReader.Read();
			}
			return list;
		}

		// Token: 0x06020749 RID: 132937 RVA: 0x00B3D5E4 File Offset: 0x00B3B7E4
		private static object GenericPropertyTreatment(Type type, Type metadataObjectType, XmlReader xmlReader, ParseContext context, string typeName, string metadataObjectName, string name)
		{
			object obj;
			if (type.Equals(typeof(DateTime)))
			{
				try
				{
					obj = XmlConvert.ToDateTime(xmlReader.ReadElementContentAsString(), "u");
				}
				catch (FormatException ex)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { name, typeName, metadataObjectName }), ex, context);
				}
				obj = ((DateTime)obj).ToLocalTime();
			}
			else
			{
				if (type.Equals(typeof(bool)))
				{
					try
					{
						return XmlConvert.ToBoolean(xmlReader.ReadElementContentAsString());
					}
					catch (FormatException ex2)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { name, typeName, metadataObjectName }), ex2, context);
					}
				}
				if (type.Equals(typeof(Guid)))
				{
					try
					{
						return XmlConvert.ToGuid(xmlReader.ReadElementContentAsString());
					}
					catch (FormatException ex3)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { name, typeName, metadataObjectName }), ex3, context);
					}
				}
				if (typeof(Enum).IsAssignableFrom(type))
				{
					string text = xmlReader.ReadElementString();
					if (text == null || !Enum.IsDefined(type, text.Trim()))
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { name, typeName, metadataObjectName }), context);
					}
					obj = Enum.Parse(type, text.Trim());
				}
				else if (typeof(char).IsAssignableFrom(type))
				{
					string text2 = xmlReader.ReadElementString();
					if (text2.Length != 1)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { name, typeName, metadataObjectName }));
					}
					obj = text2[0];
				}
				else
				{
					if (!type.Equals(typeof(long)) && !type.Equals(typeof(int)) && !type.Equals(typeof(short)) && !type.Equals(typeof(byte)) && !type.Equals(typeof(bool)) && !type.Equals(typeof(double)) && !type.Equals(typeof(DateTime)) && !type.Equals(typeof(decimal)) && !type.Equals(typeof(float)) && !type.Equals(typeof(string)) && !type.Equals(typeof(Guid)))
					{
						if (!type.Equals(typeof(ulong)) && !type.Equals(typeof(uint)) && !type.Equals(typeof(ushort)))
						{
							if (!type.Equals(typeof(sbyte)))
							{
								goto IL_03B9;
							}
						}
						try
						{
							return xmlReader.ReadElementContentAs(type, null);
						}
						catch (XmlException ex4)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { name, typeName, metadataObjectName }), ex4, context);
						}
						IL_03B9:
						throw new InvalidMetadataPropertyException("Unsupported type", name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
					}
					try
					{
						if (!xmlReader.IsEmptyElement)
						{
							obj = xmlReader.ReadElementContentAs(type, null);
						}
						else
						{
							obj = "";
							xmlReader.ReadElementString();
						}
					}
					catch (XmlException ex5)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[] { name, typeName, metadataObjectName }), ex5, context);
					}
				}
			}
			return obj;
		}

		// Token: 0x0602074A RID: 132938 RVA: 0x00B3DA64 File Offset: 0x00B3BC64
		internal static void ReadXmlLocalizedNames(XmlReader xmlReader, ParseContext context, bool commit, IDictionary currentLocalizedNames)
		{
			while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("LocalizedDisplayNames"))
			{
				xmlReader.Read();
				return;
			}
			if (xmlReader.Name.Equals("LocalizedDisplayNames"))
			{
				IDictionary<int, string> dictionary = new Dictionary<int, string>();
				foreach (object obj in currentLocalizedNames)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					dictionary[Convert.ToInt32(dictionaryEntry.Key, CultureInfo.InvariantCulture)] = (string)dictionaryEntry.Value;
				}
				if (xmlReader.ReadToDescendant("LocalizedDisplayName"))
				{
					do
					{
						string attribute = xmlReader.GetAttribute("LCID");
						if (attribute == null)
						{
							MetadataObjectParser.ResolveMissingAttribute("LCID", xmlReader, context);
						}
						int num = 0;
						try
						{
							num = (int)Convert.ToUInt32(attribute, NumberFormatInfo.InvariantInfo);
						}
						catch (FormatException)
						{
							MetadataObjectParser.ResolveInvalidAttribute("LCID", attribute, xmlReader, context);
						}
						catch (OverflowException)
						{
							MetadataObjectParser.ResolveInvalidAttribute("LCID", attribute, xmlReader, context);
						}
						if (xmlReader.IsEmptyElement)
						{
							MetadataObjectParser.ResolveInvalidElement("LocalizedDisplayName", "The Element is empty", xmlReader, context);
						}
						string text = xmlReader.ReadElementContentAsString();
						if (dictionary.ContainsKey(num) && commit)
						{
							context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedNameCollectionAdmin_Exists"), new object[] { text, num }));
						}
						dictionary[num] = text;
					}
					while (xmlReader.Name.Equals("LocalizedDisplayName"));
					if (commit)
					{
						currentLocalizedNames.Clear();
						foreach (KeyValuePair<int, string> keyValuePair in dictionary)
						{
							currentLocalizedNames.Add(keyValuePair.Key, keyValuePair.Value);
						}
					}
				}
				xmlReader.Read();
			}
		}

		// Token: 0x0602074B RID: 132939 RVA: 0x00B3DC9C File Offset: 0x00B3BE9C
		internal static IList<KeyValuePair<KeyValuePair<int, string>, string>> ReadAllSlicedLocalizedNameTriplets(XmlReader xmlReader, ParseContext context)
		{
			IList<KeyValuePair<KeyValuePair<int, string>, string>> list = new List<KeyValuePair<KeyValuePair<int, string>, string>>();
			while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("LocalizedDisplayNames"))
			{
				xmlReader.Read();
				return list;
			}
			if (xmlReader.Name.Equals("LocalizedDisplayNames"))
			{
				if (xmlReader.ReadToDescendant("LocalizedDisplayName"))
				{
					do
					{
						string attribute = xmlReader.GetAttribute("LCID");
						if (attribute == null)
						{
							MetadataObjectParser.ResolveMissingAttribute("LCID", xmlReader, context);
						}
						string attribute2 = xmlReader.GetAttribute("Slice");
						int num = 0;
						try
						{
							num = Convert.ToInt32(Convert.ToUInt32(attribute, NumberFormatInfo.InvariantInfo));
						}
						catch (FormatException)
						{
							MetadataObjectParser.ResolveInvalidAttribute("LCID", attribute, xmlReader, context);
						}
						if (xmlReader.IsEmptyElement)
						{
							MetadataObjectParser.ResolveInvalidElement("LocalizedDisplayName", "The Element is empty", xmlReader, context);
						}
						string text = xmlReader.ReadElementContentAsString();
						list.Add(MetadataObjectParser.CreateLocalizedNameTriplet(num, text, attribute2));
					}
					while (xmlReader.Name.Equals("LocalizedDisplayName"));
				}
				xmlReader.Read();
			}
			return list;
		}

		// Token: 0x0602074C RID: 132940 RVA: 0x00B3DDCC File Offset: 0x00B3BFCC
		private static KeyValuePair<KeyValuePair<int, string>, string> CreateLocalizedNameTriplet(int lcid, string value, string slice)
		{
			KeyValuePair<int, string> keyValuePair = new KeyValuePair<int, string>(lcid, value);
			KeyValuePair<KeyValuePair<int, string>, string> keyValuePair2 = new KeyValuePair<KeyValuePair<int, string>, string>(keyValuePair, slice);
			return keyValuePair2;
		}

		// Token: 0x0602074D RID: 132941 RVA: 0x00B3DDEC File Offset: 0x00B3BFEC
		private static KeyValuePair<KeyValuePair<string, object>, string> CreatePropertyTriplet(string name, object value, string slice)
		{
			KeyValuePair<string, object> keyValuePair = new KeyValuePair<string, object>(name, value);
			KeyValuePair<KeyValuePair<string, object>, string> keyValuePair2 = new KeyValuePair<KeyValuePair<string, object>, string>(keyValuePair, slice);
			return keyValuePair2;
		}

		// Token: 0x0401A8C0 RID: 108736
		private static MetadataObjectParser instance = new MetadataObjectParser();
	}
}
