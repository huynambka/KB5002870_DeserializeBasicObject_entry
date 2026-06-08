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

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class MetadataObjectParser
{
	private static MetadataObjectParser instance = new MetadataObjectParser();

	internal static MetadataObjectParser Instance => instance;

	protected MetadataObjectParser()
	{
	}

	internal static void ResolveMissingElement(string elementName, XmlReader xmlReader, ParseContext context)
	{
		context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectParser_ResolveMissingElement"), new object[2] { elementName, xmlReader.Name }));
	}

	internal static void ResolveMissingAttribute(string attributeName, XmlReader xmlReader, ParseContext context)
	{
		context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectParser_ResolveMissingAttribute"), new object[2] { attributeName, xmlReader.Name }));
	}

	internal static void ResolveInvalidElement(string elementName, string error, XmlReader xmlReader, ParseContext context)
	{
		context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectParser_ResolveInvalidElement"), new object[2] { elementName, error }));
	}

	internal static void ResolveInvalidAttribute(string attributeName, string attributeValue, XmlReader xmlReader, ParseContext context)
	{
		context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectParser_ResolveInvalidElement"), new object[3] { attributeName, attributeValue, xmlReader.Name }));
	}

	internal static string ReadXmlName(XmlReader xmlReader, ParseContext context)
	{
		string attribute = xmlReader.GetAttribute("Name");
		if (string.IsNullOrEmpty(attribute))
		{
			ResolveMissingAttribute("Name", xmlReader, context);
		}
		return attribute;
	}

	internal static string ReadXmlDisplayName(XmlReader xmlReader, ParseContext context)
	{
		return xmlReader.GetAttribute("DefaultDisplayName");
	}

	internal static bool ReadXmlIsCached(XmlReader xmlReader, ParseContext context)
	{
		string attribute = xmlReader.GetAttribute("IsCached");
		if (attribute == null)
		{
			return true;
		}
		return XmlConvert.ToBoolean(attribute);
	}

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
		}
		else
		{
			if (!xmlReader.Name.Equals("Properties"))
			{
				return;
			}
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (DictionaryEntry currentProperty in currentProperties)
			{
				dictionary[(string)currentProperty.Key] = currentProperty.Value;
			}
			if (xmlReader.ReadToDescendant("Property"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("Name");
					if (string.IsNullOrEmpty(attribute))
					{
						ResolveMissingAttribute("Name", xmlReader, context);
					}
					string attribute2 = xmlReader.GetAttribute("Type");
					if (string.IsNullOrEmpty(attribute2))
					{
						ResolveMissingAttribute("Type", xmlReader, context);
					}
					Type type = null;
					try
					{
						type = Type.GetType(attribute2, throwOnError: false);
						if (type == null && attribute2.StartsWith("System.Data.", StringComparison.OrdinalIgnoreCase))
						{
							type = typeof(CommandType).Assembly.GetType(attribute2, throwOnError: true);
						}
						else if (type == null)
						{
							type = Type.GetType(attribute2, throwOnError: true);
						}
					}
					catch (Exception ex)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyTypeParseException"), new object[3]
						{
							attribute2,
							attribute,
							metadataObjectName + ex.Message
						}));
					}
					if (xmlReader.IsEmptyElement && !type.Equals(typeof(string)))
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { attribute, attribute2, metadataObjectName }));
					}
					object obj = null;
					obj = GenericPropertyTreatment(type, metadataObjectType, xmlReader, context, attribute2, metadataObjectName, attribute);
					if (dictionary.ContainsKey(attribute) && commit)
					{
						context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PropertyCollectionAdmin_Exists"), new object[3]
						{
							attribute,
							(obj != null) ? obj.ToString() : "null",
							metadataObjectName
						}));
					}
					dictionary[attribute] = obj;
				}
				while (xmlReader.Name.Equals("Property"));
				if (commit)
				{
					currentProperties.Clear();
					foreach (KeyValuePair<string, object> item in dictionary)
					{
						currentProperties.Add(item.Key, item.Value);
					}
				}
			}
			xmlReader.Read();
		}
	}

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
				do
				{
					string attribute = xmlReader.GetAttribute("Name");
					if (attribute == null)
					{
						ResolveMissingAttribute("Name", xmlReader, context);
					}
					string attribute2 = xmlReader.GetAttribute("Type");
					if (attribute2 == null)
					{
						ResolveMissingAttribute("Type", xmlReader, context);
					}
					string attribute3 = xmlReader.GetAttribute("Slice");
					Type type = null;
					try
					{
						type = Type.GetType(attribute2, throwOnError: false);
						if (type == null && attribute2.StartsWith("System.Data.", StringComparison.OrdinalIgnoreCase))
						{
							type = typeof(CommandType).Assembly.GetType(attribute2, throwOnError: true);
						}
						else if (type == null)
						{
							type = Type.GetType(attribute2, throwOnError: true);
						}
					}
					catch (Exception)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyTypeParseException"), new object[3] { attribute2, attribute, metadataObjectName }));
					}
					if (xmlReader.IsEmptyElement && !type.Equals(typeof(string)))
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { attribute, attribute2, metadataObjectName }));
					}
					object obj = null;
					obj = GenericPropertyTreatment(type, metadataObjectType, xmlReader, context, attribute2, metadataObjectName, attribute);
					list.Add(CreatePropertyTriplet(attribute, obj, attribute3));
				}
				while (xmlReader.Name.Equals("Property"));
			}
			xmlReader.Read();
		}
		return list;
	}

	private static object GenericPropertyTreatment(Type type, Type metadataObjectType, XmlReader xmlReader, ParseContext context, string typeName, string metadataObjectName, string name)
	{
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (type.Equals(typeof(DateTime)))
		{
			try
			{
				obj = XmlConvert.ToDateTime(xmlReader.ReadElementContentAsString(), "u");
			}
			catch (FormatException inner)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { name, typeName, metadataObjectName }), inner, context);
			}
			obj = ((DateTime)obj).ToLocalTime();
		}
		else if (type.Equals(typeof(bool)))
		{
			try
			{
				obj = XmlConvert.ToBoolean(xmlReader.ReadElementContentAsString());
			}
			catch (FormatException inner2)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { name, typeName, metadataObjectName }), inner2, context);
			}
		}
		else if (type.Equals(typeof(Guid)))
		{
			try
			{
				obj = XmlConvert.ToGuid(xmlReader.ReadElementContentAsString());
			}
			catch (FormatException inner3)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { name, typeName, metadataObjectName }), inner3, context);
			}
		}
		else if (typeof(Enum).IsAssignableFrom(type))
		{
			string text = xmlReader.ReadElementString();
			if (text == null || !Enum.IsDefined(type, text.Trim()))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { name, typeName, metadataObjectName }), context);
			}
			obj = Enum.Parse(type, text.Trim());
		}
		else if (typeof(char).IsAssignableFrom(type))
		{
			string text2 = xmlReader.ReadElementString();
			if (text2.Length != 1)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { name, typeName, metadataObjectName }));
			}
			obj = text2[0];
		}
		else if (!type.Equals(typeof(long)) && !type.Equals(typeof(int)) && !type.Equals(typeof(short)) && !type.Equals(typeof(byte)) && !type.Equals(typeof(bool)) && !type.Equals(typeof(double)) && !type.Equals(typeof(DateTime)) && !type.Equals(typeof(decimal)) && !type.Equals(typeof(float)) && !type.Equals(typeof(string)) && !type.Equals(typeof(Guid)))
		{
			if (!type.Equals(typeof(ulong)) && !type.Equals(typeof(uint)) && !type.Equals(typeof(ushort)) && !type.Equals(typeof(sbyte)))
			{
				throw new InvalidMetadataPropertyException("Unsupported type", name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
			}
			try
			{
				obj = xmlReader.ReadElementContentAs(type, null);
			}
			catch (XmlException inner4)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { name, typeName, metadataObjectName }), inner4, context);
			}
		}
		else
		{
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
			catch (XmlException inner5)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_PackagePropertyParseException"), new object[3] { name, typeName, metadataObjectName }), inner5, context);
			}
		}
		return obj;
	}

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
		}
		else
		{
			if (!xmlReader.Name.Equals("LocalizedDisplayNames"))
			{
				return;
			}
			IDictionary<int, string> dictionary = new Dictionary<int, string>();
			foreach (DictionaryEntry currentLocalizedName in currentLocalizedNames)
			{
				dictionary[Convert.ToInt32(currentLocalizedName.Key, CultureInfo.InvariantCulture)] = (string)currentLocalizedName.Value;
			}
			if (xmlReader.ReadToDescendant("LocalizedDisplayName"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("LCID");
					if (attribute == null)
					{
						ResolveMissingAttribute("LCID", xmlReader, context);
					}
					int num = 0;
					try
					{
						num = (int)Convert.ToUInt32(attribute, NumberFormatInfo.InvariantInfo);
					}
					catch (FormatException)
					{
						ResolveInvalidAttribute("LCID", attribute, xmlReader, context);
					}
					catch (OverflowException)
					{
						ResolveInvalidAttribute("LCID", attribute, xmlReader, context);
					}
					if (xmlReader.IsEmptyElement)
					{
						ResolveInvalidElement("LocalizedDisplayName", "The Element is empty", xmlReader, context);
					}
					string text = xmlReader.ReadElementContentAsString();
					if (dictionary.ContainsKey(num) && commit)
					{
						context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedNameCollectionAdmin_Exists"), new object[2] { text, num }));
					}
					dictionary[num] = text;
				}
				while (xmlReader.Name.Equals("LocalizedDisplayName"));
				if (commit)
				{
					currentLocalizedNames.Clear();
					foreach (KeyValuePair<int, string> item in dictionary)
					{
						currentLocalizedNames.Add(item.Key, item.Value);
					}
				}
			}
			xmlReader.Read();
		}
	}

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
						ResolveMissingAttribute("LCID", xmlReader, context);
					}
					string attribute2 = xmlReader.GetAttribute("Slice");
					int lcid = 0;
					try
					{
						lcid = Convert.ToInt32(Convert.ToUInt32(attribute, NumberFormatInfo.InvariantInfo));
					}
					catch (FormatException)
					{
						ResolveInvalidAttribute("LCID", attribute, xmlReader, context);
					}
					if (xmlReader.IsEmptyElement)
					{
						ResolveInvalidElement("LocalizedDisplayName", "The Element is empty", xmlReader, context);
					}
					string value = xmlReader.ReadElementContentAsString();
					list.Add(CreateLocalizedNameTriplet(lcid, value, attribute2));
				}
				while (xmlReader.Name.Equals("LocalizedDisplayName"));
			}
			xmlReader.Read();
		}
		return list;
	}

	private static KeyValuePair<KeyValuePair<int, string>, string> CreateLocalizedNameTriplet(int lcid, string value, string slice)
	{
		KeyValuePair<int, string> key = new KeyValuePair<int, string>(lcid, value);
		return new KeyValuePair<KeyValuePair<int, string>, string>(key, slice);
	}

	private static KeyValuePair<KeyValuePair<string, object>, string> CreatePropertyTriplet(string name, object value, string slice)
	{
		KeyValuePair<string, object> key = new KeyValuePair<string, object>(name, value);
		return new KeyValuePair<KeyValuePair<string, object>, string>(key, slice);
	}
}
