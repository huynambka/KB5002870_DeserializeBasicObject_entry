using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Office.Server.OpenXml;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal class ExcelWorksheetRelatedDataReferenceCollection
{
	private string m_strCollectionTagName;

	private string m_strChildTagName;

	private bool m_writeCount;

	private int m_nextId;

	private List<KeyValuePair<string, string>> m_links = new List<KeyValuePair<string, string>>(256);

	public int Count => m_links.Count;

	public int CurrentId => m_nextId;

	public ExcelWorksheetRelatedDataReferenceCollection(string strCollectionTagName, string strChildTagName)
		: this(strCollectionTagName, strChildTagName, writeCount: true)
	{
	}

	public ExcelWorksheetRelatedDataReferenceCollection(string strCollectionTagName, string strChildTagName, bool writeCount)
	{
		m_strCollectionTagName = strCollectionTagName;
		m_strChildTagName = strChildTagName;
		m_writeCount = writeCount;
	}

	public void Reset()
	{
		m_links.Clear();
	}

	public void AddRelatedDataRelationship(string strRelId)
	{
		AddRelatedDataReference(null, strRelId);
	}

	public void AddRelatedDataReference(string strRef)
	{
		AddRelatedDataReference(strRef, null);
	}

	public void AddRelatedDataReference(string strRef, string strRelId)
	{
		m_nextId++;
		m_links.Add(new KeyValuePair<string, string>(strRef, strRelId));
	}

	public static void WriteRelatedDataRelationship(XmlTextWriter xmlwrtr, string strChildTagName, string strRelId)
	{
		WriteRelatedDataReference(xmlwrtr, strChildTagName, null, strRelId);
	}

	public static void WriteRelatedDataReference(XmlTextWriter xmlwrtr, string strChildTagName, string strRef)
	{
		WriteRelatedDataReference(xmlwrtr, strChildTagName, strRef, null);
	}

	public static void WriteRelatedDataReference(XmlTextWriter xmlwrtr, string strChildTagName, string strRef, string strRelId)
	{
		xmlwrtr.WriteStartElement(strChildTagName);
		if (!string.IsNullOrEmpty(strRef))
		{
			xmlwrtr.WriteAttributeString("ref", strRef);
		}
		if (!string.IsNullOrEmpty(strRelId))
		{
			xmlwrtr.WriteAttributeString("r", "id", OfficePackage.OfficeRelationshipsNS, strRelId);
		}
		xmlwrtr.WriteEndElement();
	}

	public void WriteRelatedDataReferences(XmlTextWriter xmlwrtr)
	{
		if (Count <= 0)
		{
			return;
		}
		xmlwrtr.WriteStartElement(m_strCollectionTagName);
		if (m_writeCount)
		{
			xmlwrtr.WriteAttributeString("count", Count.ToString(CultureInfo.InvariantCulture));
		}
		foreach (KeyValuePair<string, string> link in m_links)
		{
			WriteRelatedDataReference(xmlwrtr, m_strChildTagName, link.Key, link.Value);
		}
		xmlwrtr.WriteEndElement();
	}
}
