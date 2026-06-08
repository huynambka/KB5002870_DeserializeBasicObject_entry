using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

internal class ConnectionPropertyMapping
{
	internal string m_connectionName;

	internal ImportExportPropertyMap m_htImportMap;

	internal List<ImportExportPropertyMap> m_htExportMaps;

	internal static string SerializeMappingInfo(List<ConnectionPropertyMapping> mappingInfo)
	{
		if (mappingInfo == null)
		{
			return string.Empty;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("root");
		xmlDocument.AppendChild(xmlElement);
		foreach (ConnectionPropertyMapping item in mappingInfo)
		{
			XmlElement xmlElement2 = xmlDocument.CreateElement("connection-mapping");
			xmlElement2.SetAttribute("connection", item.m_connectionName);
			if (item.m_htImportMap != null)
			{
				XmlElement xmlElement3 = xmlDocument.CreateElement("import-map");
				xmlElement3.SetAttribute("Attribute", item.m_htImportMap.m_AttributeName);
				xmlElement2.AppendChild(xmlElement3);
			}
			List<ImportExportPropertyMap> htExportMaps = item.m_htExportMaps;
			if (htExportMaps != null)
			{
				XmlElement xmlElement4 = xmlDocument.CreateElement("export-maps");
				foreach (ImportExportPropertyMap item2 in htExportMaps)
				{
					XmlElement xmlElement5 = xmlDocument.CreateElement("export-map");
					xmlElement5.SetAttribute("Attribute", item2.m_AttributeName);
					xmlElement5.SetAttribute("RowIndex", item2.m_gridRowIndex.ToString());
					xmlElement4.AppendChild(xmlElement5);
				}
				xmlElement2.AppendChild(xmlElement4);
			}
			xmlElement.AppendChild(xmlElement2);
		}
		return xmlElement.InnerXml;
	}

	internal static List<ConnectionPropertyMapping> DeserializeMappingInfo(string serialized)
	{
		List<ConnectionPropertyMapping> list = new List<ConnectionPropertyMapping>();
		XmlDocument xmlDocument = new XmlDocument();
		serialized = "<root>" + serialized + "</root>";
		xmlDocument.LoadXml(serialized);
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlNode item in documentElement.SelectNodes("descendant::connection-mapping"))
		{
			ConnectionPropertyMapping connectionPropertyMapping = new ConnectionPropertyMapping();
			connectionPropertyMapping.m_connectionName = item.Attributes["connection"].Value;
			foreach (XmlNode childNode in item.ChildNodes)
			{
				if (childNode.Name.Equals("import-map"))
				{
					connectionPropertyMapping.m_htImportMap = new ImportExportPropertyMap();
					connectionPropertyMapping.m_htImportMap.m_AttributeName = childNode.Attributes["Attribute"].Value;
					connectionPropertyMapping.m_htImportMap.m_fImport = true;
				}
				else
				{
					if (!childNode.Name.Equals("export-maps"))
					{
						continue;
					}
					connectionPropertyMapping.m_htExportMaps = new List<ImportExportPropertyMap>();
					foreach (XmlNode item2 in childNode.SelectNodes("descendant::export-map"))
					{
						ImportExportPropertyMap importExportPropertyMap = new ImportExportPropertyMap();
						importExportPropertyMap.m_AttributeName = item2.Attributes["Attribute"].Value;
						importExportPropertyMap.m_gridRowIndex = _atoiWithDefault(item2.Attributes["RowIndex"].Value, -1);
						importExportPropertyMap.m_fImport = false;
						connectionPropertyMapping.m_htExportMaps.Add(importExportPropertyMap);
					}
				}
			}
			list.Add(connectionPropertyMapping);
		}
		return list;
	}

	internal static int _atoiWithDefault(string Text, int nDef)
	{
		if (Text.Trim().Length != 0)
		{
			return Convert.ToInt32(Text, NumberFormatInfo.CurrentInfo);
		}
		return nDef;
	}
}
