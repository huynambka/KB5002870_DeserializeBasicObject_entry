using System;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class XmlUtils
{
	internal static string GetStringFromOptionalAttribute(XAttribute xa)
	{
		return xa?.Value;
	}

	internal static string GetAttribute(XAttribute xa, string valIfAbsent)
	{
		if (xa != null)
		{
			return xa.Value;
		}
		return valIfAbsent;
	}

	internal static bool GetBooleanFromAttribute(XAttribute xa, bool optional)
	{
		bool result = false;
		if (xa == null)
		{
			if (optional)
			{
				result = false;
			}
		}
		else
		{
			string value = xa.Value;
			result = value == "true";
		}
		return result;
	}

	internal static T GetFromAttribute<T>(XElement xe, string attributeName, T valIfMissing)
	{
		XAttribute xAttribute = xe.Attribute(attributeName);
		if (xAttribute == null)
		{
			return valIfMissing;
		}
		return (T)Convert.ChangeType(xAttribute.Value.Trim(), typeof(T));
	}

	internal static bool XmlNodeHasName(XmlNode node, string name)
	{
		string strA = node.Name.Trim();
		return string.Compare(strA, name, StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal static bool XmlNodeMatchesPropNameAttribute(XmlNode node, string propertyName)
	{
		if (node.Attributes != null && node.Attributes.GetNamedItem("propertyName") != null)
		{
			return string.Compare(node.Attributes.GetNamedItem("propertyName").Value, propertyName, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}
}
