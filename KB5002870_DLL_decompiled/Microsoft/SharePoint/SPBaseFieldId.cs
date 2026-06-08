using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint;

internal class SPBaseFieldId
{
	private static Dictionary<SPBaseType, Dictionary<Guid, bool>> s_dict;

	private static Array s_baseTypeValues = Enum.GetValues(typeof(SPBaseType));

	internal static bool Contains(SPBaseType bt, Guid fid)
	{
		if (s_dict == null)
		{
			BuildDict();
		}
		if (s_dict.ContainsKey(bt))
		{
			return s_dict[bt].ContainsKey(fid);
		}
		return false;
	}

	internal static Dictionary<Guid, bool> FieldIdsOfBaseType(SPBaseType bt)
	{
		if (s_dict == null)
		{
			BuildDict();
		}
		if (!s_dict.ContainsKey(bt))
		{
			return null;
		}
		return s_dict[bt];
	}

	internal static int BaseTypesFromFieldId(Guid fid)
	{
		int num = 0;
		foreach (SPBaseType s_baseTypeValue in s_baseTypeValues)
		{
			if (Contains(s_baseTypeValue, fid))
			{
				num |= 1 << (int)s_baseTypeValue;
			}
		}
		return num;
	}

	private static void BuildDict()
	{
		Dictionary<Guid, bool> dictionary = null;
		SPBaseType sPBaseType = SPBaseType.UnspecifiedBaseType;
		Dictionary<SPBaseType, Dictionary<Guid, bool>> dictionary2 = new Dictionary<SPBaseType, Dictionary<Guid, bool>>();
		XmlDocument globalXmlDocument = SPXmlDocCache.GetGlobalXmlDocument("Global\\xml\\onet.xml", null);
		XmlNodeList xmlNodeList = globalXmlDocument.DocumentElement.SelectNodes("/Project/BaseTypes/BaseType");
		foreach (XmlNode item in xmlNodeList)
		{
			XmlElement xmlElement = item as XmlElement;
			if (xmlElement.HasAttribute("Type"))
			{
				string value = xmlElement.Attributes["Type"].Value;
				int num = int.Parse(value, CultureInfo.InvariantCulture);
				if (num >= 0 && num <= 5)
				{
					sPBaseType = (SPBaseType)num;
					dictionary = ProcessBaseType(xmlElement);
					dictionary2.Add(sPBaseType, dictionary);
				}
			}
		}
		s_dict = dictionary2;
	}

	private static Dictionary<Guid, bool> ProcessBaseType(XmlElement xe)
	{
		XmlNodeList xmlNodeList = xe.SelectNodes("MetaData/Fields/Field");
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		foreach (XmlNode item in xmlNodeList)
		{
			XmlElement xmlElement = item as XmlElement;
			if (xmlElement.HasAttribute("ID"))
			{
				dictionary.Add(new Guid(xmlElement.Attributes["ID"].Value), value: true);
			}
		}
		return dictionary;
	}
}
