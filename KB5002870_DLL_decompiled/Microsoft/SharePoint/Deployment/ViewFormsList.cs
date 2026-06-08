using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class ViewFormsList
{
	internal const string g_ViewFormsFile = "ViewFormsList.xml";

	private DataFileManager m_DataFileManager;

	private FileInfo m_ViewFormsFile;

	private Dictionary<Guid, WebPartType> m_ViewFormsList;

	public ViewFormsList(DataFileManager manager)
	{
		m_DataFileManager = manager;
		m_ViewFormsList = new Dictionary<Guid, WebPartType>();
		m_ViewFormsFile = new FileInfo(DataFileManager.SafePathCombine(m_DataFileManager.DataFilePath, "ViewFormsList.xml"));
	}

	public bool IsForms(Guid id)
	{
		if (m_ViewFormsList.ContainsKey(id))
		{
			return m_ViewFormsList[id] == WebPartType.Forms;
		}
		return false;
	}

	public bool IsViewOrForms(Guid id)
	{
		return m_ViewFormsList.ContainsKey(id);
	}

	public void AddViewOrForms(Guid id, WebPartType type)
	{
		if (type != WebPartType.File && !m_ViewFormsList.ContainsKey(id))
		{
			m_ViewFormsList.Add(id, type);
		}
	}

	public void Serialize()
	{
		Stream stream = null;
		XmlTextWriter xmlTextWriter = null;
		if (m_ViewFormsList == null || m_ViewFormsList.Count == 0)
		{
			return;
		}
		try
		{
			stream = ((ExportDataFileManager)m_DataFileManager).GetStream(m_ViewFormsFile, FileMode.Create, FileAccess.Write);
			xmlTextWriter = new XmlTextWriter(stream, Encoding.UTF8);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlTextWriter.Indentation = 4;
			xmlTextWriter.WriteStartDocument();
			xmlTextWriter.WriteStartElement("ViewFormsList", "urn:deployment-viewformlist-schema");
			IDictionaryEnumerator dictionaryEnumerator = m_ViewFormsList.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				xmlTextWriter.WriteStartElement("ViewForm");
				xmlTextWriter.WriteAttributeString("Id", dictionaryEnumerator.Key.ToString());
				xmlTextWriter.WriteAttributeString("Type", dictionaryEnumerator.Value.ToString());
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			((ExportDataFileManager)m_DataFileManager).PrepareMetadataFileForClose(xmlTextWriter, m_ViewFormsFile);
		}
		finally
		{
			xmlTextWriter?.Close();
			stream?.Close();
		}
	}

	public void Deserialize(bool useConstrainedXSDValidation)
	{
		if (!m_ViewFormsFile.Exists)
		{
			return;
		}
		FileStream fileStream = null;
		XmlReader xmlReader = null;
		try
		{
			fileStream = m_ViewFormsFile.OpenRead();
			xmlReader = SPImport.CreateXmlReader(fileStream, "urn:deployment-viewformlist-schema", "DeploymentViewFormsList.xsd", useConstrainedXSDValidation);
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement("ViewForm"))
				{
					string attribute = xmlReader.GetAttribute("Id");
					string attribute2 = xmlReader.GetAttribute("Type");
					AddViewOrForms(new Guid(attribute), (WebPartType)Enum.Parse(typeof(WebPartType), attribute2));
				}
			}
		}
		finally
		{
			xmlReader?.Close();
			fileStream?.Close();
		}
	}
}
