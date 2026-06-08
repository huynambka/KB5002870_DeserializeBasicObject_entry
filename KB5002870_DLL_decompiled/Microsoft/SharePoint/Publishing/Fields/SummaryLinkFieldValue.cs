using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Xsl;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SummaryLinkFieldValue
{
	private const string DefaultHtmlTransform = "\r\n        <xsl:stylesheet\r\n            version='1.0' \r\n            exclude-result-prefixes='xsl' \r\n            xmlns:xsl='http://www.w3.org/1999/XSL/Transform'>\r\n\r\n          <xsl:output method='html' indent='no' />\r\n\r\n          <xsl:template match='/dsQueryResponse/Rows/Row'>\r\n              <div>\r\n                <xsl:value-of select='@Title' />\r\n              </div>\r\n          </xsl:template>\r\n\r\n          </xsl:stylesheet>\r\n\r\n        ";

	private const string DefaultTextTransform = "\r\n        <xsl:stylesheet\r\n            version='1.0' \r\n            exclude-result-prefixes='xsl' \r\n            xmlns:xsl='http://www.w3.org/1999/XSL/Transform'>\r\n\r\n          <xsl:output method='html' indent='no' />\r\n\r\n          <xsl:template match='/dsQueryResponse/Rows/Row'>\r\n                <xsl:value-of select='@Title' />\r\n          </xsl:template>\r\n\r\n          </xsl:stylesheet>\r\n\r\n        ";

	private int serializationSchemaVersion = 3;

	private SummaryLinkCollection summaryLinks;

	private int displayColumns = 1;

	private string linkStyle = "";

	private string groupStyle = "";

	private List<string> groups;

	private XslCompiledTransform htmlCompiledTransform;

	private XslCompiledTransform textCompiledTransform;

	public SummaryLinkCollection SummaryLinks => summaryLinks;

	public int DisplayColumns
	{
		get
		{
			return displayColumns;
		}
		set
		{
			if (value < 1)
			{
				displayColumns = 1;
			}
			else
			{
				displayColumns = value;
			}
		}
	}

	public string LinkStyle
	{
		get
		{
			return linkStyle;
		}
		set
		{
			linkStyle = value;
		}
	}

	public string GroupStyle
	{
		get
		{
			return groupStyle;
		}
		set
		{
			groupStyle = value;
		}
	}

	public List<string> Groups => groups;

	public string GetLinksAsHtml
	{
		get
		{
			if (htmlCompiledTransform == null)
			{
				using StringReader input = new StringReader("\r\n        <xsl:stylesheet\r\n            version='1.0' \r\n            exclude-result-prefixes='xsl' \r\n            xmlns:xsl='http://www.w3.org/1999/XSL/Transform'>\r\n\r\n          <xsl:output method='html' indent='no' />\r\n\r\n          <xsl:template match='/dsQueryResponse/Rows/Row'>\r\n              <div>\r\n                <xsl:value-of select='@Title' />\r\n              </div>\r\n          </xsl:template>\r\n\r\n          </xsl:stylesheet>\r\n\r\n        ");
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
				xmlReaderSettings.IgnoreComments = true;
				xmlReaderSettings.IgnoreWhitespace = true;
				xmlReaderSettings.IgnoreProcessingInstructions = true;
				using XmlReader stylesheet = XmlReader.Create(input, xmlReaderSettings);
				htmlCompiledTransform = new XslCompiledTransform();
				htmlCompiledTransform.Load(stylesheet, null, null);
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Auto;
			using XmlWriter results = XmlWriter.Create(stringBuilder, xmlWriterSettings);
			SummaryLinkNavigator input2 = new SummaryLinkNavigator(SummaryLinks);
			htmlCompiledTransform.Transform(input2, null, results, null);
			return stringBuilder.ToString();
		}
	}

	public string GetLinksAsText
	{
		get
		{
			if (textCompiledTransform == null)
			{
				using StringReader input = new StringReader("\r\n        <xsl:stylesheet\r\n            version='1.0' \r\n            exclude-result-prefixes='xsl' \r\n            xmlns:xsl='http://www.w3.org/1999/XSL/Transform'>\r\n\r\n          <xsl:output method='html' indent='no' />\r\n\r\n          <xsl:template match='/dsQueryResponse/Rows/Row'>\r\n                <xsl:value-of select='@Title' />\r\n          </xsl:template>\r\n\r\n          </xsl:stylesheet>\r\n\r\n        ");
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
				xmlReaderSettings.IgnoreComments = true;
				xmlReaderSettings.IgnoreWhitespace = true;
				xmlReaderSettings.IgnoreProcessingInstructions = true;
				using XmlReader stylesheet = XmlReader.Create(input, xmlReaderSettings);
				textCompiledTransform = new XslCompiledTransform();
				textCompiledTransform.Load(stylesheet, null, null);
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Auto;
			using XmlWriter results = XmlWriter.Create(stringBuilder, xmlWriterSettings);
			SummaryLinkNavigator input2 = new SummaryLinkNavigator(SummaryLinks);
			textCompiledTransform.Transform(input2, null, results, null);
			return stringBuilder.ToString();
		}
	}

	public SummaryLinkFieldValue()
	{
		summaryLinks = new SummaryLinkCollection();
		groups = new List<string>();
	}

	public SummaryLinkFieldValue(string serializedValue)
	{
		summaryLinks = new SummaryLinkCollection();
		groups = new List<string>();
		switch (deserialize(serializedValue))
		{
		case 1:
		case 2:
			insertGroupHeaderLinksForOldSchemaVersions();
			break;
		case 3:
			populateGroupsFromSummaryLinks();
			break;
		}
	}

	private void insertGroupHeaderLinksForOldSchemaVersions()
	{
		Hashtable hashtable = new Hashtable();
		SummaryLinkCollection summaryLinkCollection = summaryLinks;
		summaryLinks = new SummaryLinkCollection();
		string strA = string.Empty;
		foreach (SummaryLink item in summaryLinkCollection)
		{
			if (string.Compare(strA, item.Group, StringComparison.Ordinal) != 0)
			{
				SummaryLink summaryLink = new SummaryLink(item.Group);
				summaryLink.IsGroupHeader = true;
				SummaryLinks.Add(summaryLink);
				strA = item.Group;
				hashtable[item.Group] = null;
			}
			SummaryLinks.Add(item);
		}
		foreach (string group in Groups)
		{
			if (!hashtable.ContainsKey(group))
			{
				SummaryLink summaryLink2 = new SummaryLink(group);
				summaryLink2.IsGroupHeader = true;
				SummaryLinks.Add(summaryLink2);
			}
		}
	}

	private void populateGroupsFromSummaryLinks()
	{
		groups.Clear();
		foreach (SummaryLink summaryLink in SummaryLinks)
		{
			if (summaryLink.IsGroupHeader)
			{
				Groups.Add(summaryLink.Title);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return serialize();
	}

	internal void UpdateLinkProperties()
	{
		List<int> list = new List<int>(20);
		string text = string.Empty;
		int count = SummaryLinks.Count;
		checked
		{
			for (int i = 0; i < count; i++)
			{
				SummaryLink summaryLink = SummaryLinks[i];
				summaryLink.order = i + 1;
				if (summaryLink.IsGroupHeader)
				{
					text = summaryLink.Title;
					summaryLink.groupStyle = GroupStyle;
					list.Add(i);
				}
				else
				{
					summaryLink.Group = text;
				}
				summaryLink.beginColumn = false;
			}
			if (DisplayColumns > 1)
			{
				Hashtable hashtable = colStartGroups(DisplayColumns, list.Count);
				for (int j = 0; j < list.Count; j++)
				{
					if (hashtable.ContainsKey(j))
					{
						SummaryLinks[list[j]].beginColumn = true;
					}
				}
			}
			if (count > 0)
			{
				SummaryLinks[0].beginColumn = true;
			}
		}
	}

	private static int numGroupsForColumn(int colNum, int groupsPerColumn, int groupsLeftOver)
	{
		if (colNum <= groupsLeftOver)
		{
			return checked(groupsPerColumn + 1);
		}
		return groupsPerColumn;
	}

	private static Hashtable colStartGroups(int numCols, int numGroups)
	{
		Hashtable hashtable = new Hashtable();
		int num = 0;
		hashtable.Add(num, null);
		checked
		{
			if (numCols > 1)
			{
				int result;
				int groupsPerColumn = Math.DivRem(numGroups, numCols, out result);
				for (int i = 2; i <= numCols; i++)
				{
					int num2 = numGroupsForColumn(i - 1, groupsPerColumn, result);
					if (num2 > 0)
					{
						num += num2;
						if (num < numGroups)
						{
							hashtable.Add(num, null);
							ULS.SendTraceTag(913323312u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Summary Link webpart: Column {0} will start with the link at index position {1}", i, num);
						}
					}
				}
			}
			return hashtable;
		}
	}

	private int deserialize(string serializedValue)
	{
		int num = 1;
		if (string.IsNullOrEmpty(serializedValue))
		{
			return num;
		}
		StringReader stringReader = new StringReader(serializedValue);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		XmlReader xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);
		try
		{
			xmlReader.MoveToContent();
			do
			{
				if (xmlReader.IsStartElement() && !xmlReader.IsEmptyElement && xmlReader.LocalName == "div")
				{
					switch (xmlReader.GetAttribute("title"))
					{
					case "_schemaversion":
						num = deserializeSchemaVersion(xmlReader);
						break;
					case "_links":
						deserializeSummaryLinks(xmlReader, num);
						break;
					case "_groups":
						deserializeGroups(xmlReader);
						break;
					case "_view":
						deserializeViewProps(xmlReader);
						break;
					}
				}
			}
			while (xmlReader.Read());
		}
		catch (XmlException ex)
		{
			string text = string.Empty;
			if (SPAlternateUrl.ContextUri != null)
			{
				text = SPAlternateUrl.ContextUri.ToString();
			}
			ULS.SendTraceTag(2123344u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Summary link XML value corrupted: {0} on page '{1}'", ex.Message, text);
		}
		xmlReader.Close();
		stringReader.Close();
		return num;
	}

	private static int deserializeSchemaVersion(XmlReader reader)
	{
		int result = 1;
		string attribute = reader.GetAttribute("id");
		if (attribute.StartsWith("_", StringComparison.Ordinal) && attribute.Length > 1)
		{
			try
			{
				result = Convert.ToInt32(attribute.Substring(1), CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException)
			{
				ULS.SendTraceTag(926249013u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Summary link schema version not recognized: {0}", attribute);
			}
		}
		return result;
	}

	private void deserializeSummaryLinks(XmlReader reader, int deserializedSchemaVersion)
	{
		summaryLinks.Deserialize(reader, deserializedSchemaVersion);
	}

	private void deserializeGroups(XmlReader reader)
	{
		reader.ReadToDescendant("span");
		do
		{
			string attribute;
			if (reader.IsStartElement() && reader.LocalName == "span" && (attribute = reader.GetAttribute("title")) != null && attribute == "_title")
			{
				addGroup(reader.ReadString());
			}
		}
		while (reader.ReadToNextSibling("span"));
	}

	private void addGroup(string title)
	{
		Groups.Add(title);
	}

	private void deserializeViewProps(XmlReader reader)
	{
		reader.ReadToDescendant("span");
		do
		{
			if (reader.IsStartElement() && reader.LocalName == "span")
			{
				switch (reader.GetAttribute("title"))
				{
				case "_columns":
					displayColumns = Convert.ToInt32(reader.ReadString(), CultureInfo.InvariantCulture);
					break;
				case "_linkstyle":
					linkStyle = reader.ReadString();
					break;
				case "_groupstyle":
					groupStyle = reader.ReadString();
					break;
				}
			}
		}
		while (reader.ReadToNextSibling("span"));
	}

	private string serialize()
	{
		UpdateLinkProperties();
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.Indent = true;
		XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
		xmlWriter.WriteStartElement("div");
		xmlWriter.WriteAttributeString("title", "_schemaversion");
		xmlWriter.WriteAttributeString("id", "_" + serializationSchemaVersion.ToString(CultureInfo.InvariantCulture));
		SummaryLinkCollection summaryLinkCollection = SummaryLinks;
		if (summaryLinkCollection.Count > 0)
		{
			summaryLinkCollection.Serialize(xmlWriter);
		}
		xmlWriter.WriteStartElement("div");
		xmlWriter.WriteAttributeString("title", "_view");
		xmlWriter.WriteStartElement("span");
		xmlWriter.WriteAttributeString("title", "_columns");
		xmlWriter.WriteString(displayColumns.ToString(CultureInfo.InvariantCulture));
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("span");
		xmlWriter.WriteAttributeString("title", "_linkstyle");
		xmlWriter.WriteString(LinkStyle);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("span");
		xmlWriter.WriteAttributeString("title", "_groupstyle");
		xmlWriter.WriteString(GroupStyle);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		xmlWriter.Close();
		return stringBuilder.ToString();
	}
}
