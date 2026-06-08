using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot("Tabs")]
public class SerializableTab
{
	[XmlElement("Pair")]
	public TextUriPair Pair;

	[XmlAttribute("Type")]
	public TabType TabType;

	private static readonly XmlSerializer s_srlTabList = new XmlSerializer(typeof(List<SerializableTab>));

	private static readonly XmlSerializer s_srlTab = new XmlSerializer(typeof(SerializableTab));

	public SerializableTab()
	{
	}

	public SerializableTab(SerializableTab tabCopy)
	{
		if (tabCopy != null && tabCopy.Pair != null && tabCopy.Pair.uri != null)
		{
			Pair = new TextUriPair(tabCopy.Pair.Text, new Uri(tabCopy.Pair.uri.AbsoluteUri));
			TabType = tabCopy.TabType;
		}
	}

	internal static string SerializeTab(SerializableTab tab)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		s_srlTab.Serialize(stringWriter, tab);
		return stringWriter.ToString();
	}

	internal static string SerializeTabList(List<SerializableTab> tabs)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		s_srlTabList.Serialize(stringWriter, tabs);
		return stringWriter.ToString();
	}

	internal static SerializableTab DeSerializeTab(string xml)
	{
		if (xml == null)
		{
			return null;
		}
		XmlReader xmlReader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings
		{
			XmlResolver = null
		});
		return (SerializableTab)s_srlTab.Deserialize(xmlReader);
	}

	internal static List<SerializableTab> DeSerializeTabList(string xml)
	{
		if (xml == null)
		{
			return new List<SerializableTab>();
		}
		XmlReader xmlReader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings
		{
			XmlResolver = null
		});
		return (List<SerializableTab>)s_srlTabList.Deserialize(xmlReader);
	}

	internal static int CompareSerializableTabs(SerializableTab tab1, SerializableTab tab2)
	{
		return string.Compare(tab1.Pair.Text, tab2.Pair.Text, StringComparison.CurrentCultureIgnoreCase);
	}
}
