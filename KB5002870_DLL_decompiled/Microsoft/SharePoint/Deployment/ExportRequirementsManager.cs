using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Deployment;

internal class ExportRequirementsManager : RequirementsManager
{
	private Stream m_Stream;

	private XmlTextWriter m_XmlWriter;

	private ExportDataFileManager m_exportDataFileManager;

	private Dictionary<string, SPRequirementObject> m_RequirementList;

	internal XmlWriter Writer
	{
		get
		{
			if (m_XmlWriter == null)
			{
				m_Stream = m_exportDataFileManager.GetStream(base.RequirementFile, FileMode.Create, FileAccess.Write);
				m_XmlWriter = new XmlTextWriter(m_Stream, Encoding.UTF8);
				m_XmlWriter.Formatting = Formatting.Indented;
				m_XmlWriter.Indentation = 4;
				m_XmlWriter.WriteStartDocument();
				m_XmlWriter.WriteStartElement("Requirements", "urn:deployment-requirements-schema");
			}
			return m_XmlWriter;
		}
	}

	public ExportRequirementsManager(ExportDataFileManager dataFileManager, SPSite site)
		: base(dataFileManager, site)
	{
		m_exportDataFileManager = dataFileManager;
		m_RequirementList = new Dictionary<string, SPRequirementObject>();
	}

	public void Close()
	{
		Writer.WriteEndElement();
		Writer.WriteEndDocument();
		if (m_XmlWriter != null)
		{
			m_exportDataFileManager.PrepareMetadataFileForClose(m_XmlWriter, base.RequirementFile);
			m_XmlWriter.Close();
		}
		if (m_Stream != null)
		{
			m_Stream.Close();
		}
	}

	public bool AddWebPart(Guid typeId, string name, string assemblyFullName, string typeFullName, Guid solutionId, string fileUrl)
	{
		return Add(SPRequirementObjectType.WebPart, name, typeId.ToString(), fileUrl);
	}

	public bool AddWebTemplate(int id, string name, uint lcid)
	{
		string data = null;
		for (int i = 0; i < base.InstalledLanguages.Count; i++)
		{
			if (base.InstalledLanguages[i].LCID == lcid)
			{
				data = base.InstalledLanguages[i].DisplayName;
			}
		}
		return Add(SPRequirementObjectType.WebTemplate, name + "#" + id.ToString(CultureInfo.InvariantCulture), lcid.ToString(CultureInfo.InvariantCulture), data);
	}

	public bool AddFeatureDefinition(SPFeatureDefinition featureDef)
	{
		bool flag = true;
		string text = featureDef.RootDirectory;
		int num = text.LastIndexOf("\\") + 1;
		if (num >= 0)
		{
			text = text.Substring(num);
		}
		return Add(SPRequirementObjectType.FeatureDefinition, featureDef.Id.ToString(), text, featureDef.Version.ToString(4));
	}

	public bool AddLanguage(uint lcid)
	{
		string text = lcid.ToString(CultureInfo.InvariantCulture);
		string name = text;
		if (m_RequirementList.ContainsKey(text))
		{
			return false;
		}
		for (int i = 0; i < base.InstalledLanguages.Count; i++)
		{
			if (base.InstalledLanguages[i].LCID == lcid)
			{
				name = base.InstalledLanguages[i].DisplayName;
			}
		}
		return Add(SPRequirementObjectType.Language, text, name);
	}

	private bool Add(SPRequirementObjectType type, string id, string name)
	{
		return Add(type, id, name, null);
	}

	private bool Add(SPRequirementObjectType type, string id, string name, string data)
	{
		if (m_RequirementList.ContainsKey(id))
		{
			return false;
		}
		m_RequirementList[id] = new SPRequirementObject(type, id, name, data);
		return true;
	}

	public void Serialize()
	{
		try
		{
			IDictionaryEnumerator dictionaryEnumerator = m_RequirementList.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				SPRequirementObject sPRequirementObject = (SPRequirementObject)dictionaryEnumerator.Value;
				Writer.WriteStartElement("Requirement");
				Writer.WriteAttributeString("Type", sPRequirementObject.RequirementType.ToString());
				Writer.WriteAttributeString("Id", sPRequirementObject.Id);
				Writer.WriteAttributeString("Name", sPRequirementObject.Name);
				if (!string.IsNullOrEmpty(sPRequirementObject.Data))
				{
					Writer.WriteAttributeString("Data", sPRequirementObject.Data);
				}
				Writer.WriteEndElement();
			}
		}
		finally
		{
			Close();
		}
	}
}
