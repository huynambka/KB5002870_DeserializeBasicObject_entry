using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.Office.Workflow;

internal class IPFields
{
	private IPFields()
	{
	}

	internal static IDictionary<string, IPFieldProperty> GenerateFieldListFromFieldXml(string xmlFormFields)
	{
		if (string.IsNullOrEmpty(xmlFormFields))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(xmlFormFields);
			using XmlReader reader = XmlReader.Create(stringReader);
			stringReader = null;
			xmlDocument.Load(reader);
		}
		catch (XmlException)
		{
			return null;
		}
		finally
		{
			if (stringReader != null)
			{
				stringReader.Close();
				stringReader = null;
			}
		}
		IDictionary<string, IPFieldProperty> dictionary = new Dictionary<string, IPFieldProperty>();
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/Fields");
		if (xmlNode == null)
		{
			return null;
		}
		foreach (XmlElement childNode in xmlNode.ChildNodes)
		{
			if (childNode.Attributes != null && childNode.Attributes["Name"] != null)
			{
				IPFieldProperty iPFieldProperty = new IPFieldProperty();
				iPFieldProperty.Name = childNode.Attributes["Name"].Value;
				if (childNode.Attributes["FormType"] != null)
				{
					iPFieldProperty.FormType = childNode.Attributes["FormType"].Value;
				}
				if (childNode.Attributes["MaxLength"] != null)
				{
					iPFieldProperty.MaxLength = Convert.ToInt32(childNode.Attributes["MaxLength"].Value, CultureInfo.InvariantCulture);
				}
				if (childNode.Attributes["DisplayName"] != null)
				{
					iPFieldProperty.DisplayName = childNode.Attributes["DisplayName"].Value;
				}
				if (childNode.Attributes["Description"] != null)
				{
					iPFieldProperty.Description = childNode.Attributes["Description"].Value;
				}
				if (childNode.Attributes["Direction"] != null)
				{
					iPFieldProperty.Direction = childNode.Attributes["Direction"].Value;
				}
				if (childNode.Attributes["Type"] != null)
				{
					iPFieldProperty.Type = childNode.Attributes["Type"].Value;
				}
				dictionary.Add(iPFieldProperty.Name, iPFieldProperty);
			}
		}
		return dictionary;
	}
}
