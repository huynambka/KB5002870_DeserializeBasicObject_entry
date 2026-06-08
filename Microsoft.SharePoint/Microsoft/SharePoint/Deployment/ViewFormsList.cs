using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018AC RID: 6316
	internal class ViewFormsList
	{
		// Token: 0x0600FFD7 RID: 65495 RVA: 0x0064A95C File Offset: 0x00648B5C
		public ViewFormsList(DataFileManager manager)
		{
			this.m_DataFileManager = manager;
			this.m_ViewFormsList = new Dictionary<Guid, WebPartType>();
			this.m_ViewFormsFile = new FileInfo(DataFileManager.SafePathCombine(this.m_DataFileManager.DataFilePath, "ViewFormsList.xml"));
		}

		// Token: 0x0600FFD8 RID: 65496 RVA: 0x0064A996 File Offset: 0x00648B96
		public bool IsForms(Guid id)
		{
			return this.m_ViewFormsList.ContainsKey(id) && this.m_ViewFormsList[id] == WebPartType.Forms;
		}

		// Token: 0x0600FFD9 RID: 65497 RVA: 0x0064A9B7 File Offset: 0x00648BB7
		public bool IsViewOrForms(Guid id)
		{
			return this.m_ViewFormsList.ContainsKey(id);
		}

		// Token: 0x0600FFDA RID: 65498 RVA: 0x0064A9C5 File Offset: 0x00648BC5
		public void AddViewOrForms(Guid id, WebPartType type)
		{
			if (type == WebPartType.File)
			{
				return;
			}
			if (!this.m_ViewFormsList.ContainsKey(id))
			{
				this.m_ViewFormsList.Add(id, type);
			}
		}

		// Token: 0x0600FFDB RID: 65499 RVA: 0x0064A9E8 File Offset: 0x00648BE8
		public void Serialize()
		{
			Stream stream = null;
			XmlTextWriter xmlTextWriter = null;
			if (this.m_ViewFormsList == null || this.m_ViewFormsList.Count == 0)
			{
				return;
			}
			try
			{
				stream = ((ExportDataFileManager)this.m_DataFileManager).GetStream(this.m_ViewFormsFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
				xmlTextWriter = new XmlTextWriter(stream, Encoding.UTF8);
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlTextWriter.Indentation = 4;
				xmlTextWriter.WriteStartDocument();
				xmlTextWriter.WriteStartElement("ViewFormsList", "urn:deployment-viewformlist-schema");
				IDictionaryEnumerator dictionaryEnumerator = this.m_ViewFormsList.GetEnumerator();
				while (dictionaryEnumerator.MoveNext())
				{
					xmlTextWriter.WriteStartElement("ViewForm");
					xmlTextWriter.WriteAttributeString("Id", dictionaryEnumerator.Key.ToString());
					xmlTextWriter.WriteAttributeString("Type", dictionaryEnumerator.Value.ToString());
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndDocument();
				((ExportDataFileManager)this.m_DataFileManager).PrepareMetadataFileForClose(xmlTextWriter, this.m_ViewFormsFile);
			}
			finally
			{
				if (xmlTextWriter != null)
				{
					xmlTextWriter.Close();
				}
				if (stream != null)
				{
					stream.Close();
				}
			}
		}

		// Token: 0x0600FFDC RID: 65500 RVA: 0x0064AAFC File Offset: 0x00648CFC
		public void Deserialize(bool useConstrainedXSDValidation)
		{
			if (!this.m_ViewFormsFile.Exists)
			{
				return;
			}
			FileStream fileStream = null;
			XmlReader xmlReader = null;
			try
			{
				fileStream = this.m_ViewFormsFile.OpenRead();
				xmlReader = SPImport.CreateXmlReader(fileStream, "urn:deployment-viewformlist-schema", "DeploymentViewFormsList.xsd", useConstrainedXSDValidation);
				while (xmlReader.Read())
				{
					if (xmlReader.IsStartElement("ViewForm"))
					{
						string attribute = xmlReader.GetAttribute("Id");
						string attribute2 = xmlReader.GetAttribute("Type");
						this.AddViewOrForms(new Guid(attribute), (WebPartType)Enum.Parse(typeof(WebPartType), attribute2));
					}
				}
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
		}

		// Token: 0x0400A0D3 RID: 41171
		internal const string g_ViewFormsFile = "ViewFormsList.xml";

		// Token: 0x0400A0D4 RID: 41172
		private DataFileManager m_DataFileManager;

		// Token: 0x0400A0D5 RID: 41173
		private FileInfo m_ViewFormsFile;

		// Token: 0x0400A0D6 RID: 41174
		private Dictionary<Guid, WebPartType> m_ViewFormsList;
	}
}
