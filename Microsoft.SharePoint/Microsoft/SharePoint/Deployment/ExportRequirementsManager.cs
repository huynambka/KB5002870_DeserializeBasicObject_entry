using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001798 RID: 6040
	internal class ExportRequirementsManager : RequirementsManager
	{
		// Token: 0x0600FAE6 RID: 64230 RVA: 0x006298BB File Offset: 0x00627ABB
		public ExportRequirementsManager(ExportDataFileManager dataFileManager, SPSite site)
			: base(dataFileManager, site)
		{
			this.m_exportDataFileManager = dataFileManager;
			this.m_RequirementList = new Dictionary<string, SPRequirementObject>();
		}

		// Token: 0x0600FAE7 RID: 64231 RVA: 0x006298D8 File Offset: 0x00627AD8
		public void Close()
		{
			this.Writer.WriteEndElement();
			this.Writer.WriteEndDocument();
			if (this.m_XmlWriter != null)
			{
				this.m_exportDataFileManager.PrepareMetadataFileForClose(this.m_XmlWriter, base.RequirementFile);
				this.m_XmlWriter.Close();
			}
			if (this.m_Stream != null)
			{
				this.m_Stream.Close();
			}
		}

		// Token: 0x17004D3A RID: 19770
		// (get) Token: 0x0600FAE8 RID: 64232 RVA: 0x00629938 File Offset: 0x00627B38
		internal XmlWriter Writer
		{
			get
			{
				if (this.m_XmlWriter == null)
				{
					this.m_Stream = this.m_exportDataFileManager.GetStream(base.RequirementFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
					this.m_XmlWriter = new XmlTextWriter(this.m_Stream, Encoding.UTF8);
					this.m_XmlWriter.Formatting = Formatting.Indented;
					this.m_XmlWriter.Indentation = 4;
					this.m_XmlWriter.WriteStartDocument();
					this.m_XmlWriter.WriteStartElement("Requirements", "urn:deployment-requirements-schema");
				}
				return this.m_XmlWriter;
			}
		}

		// Token: 0x0600FAE9 RID: 64233 RVA: 0x006299BB File Offset: 0x00627BBB
		public bool AddWebPart(Guid typeId, string name, string assemblyFullName, string typeFullName, Guid solutionId, string fileUrl)
		{
			return this.Add(SPRequirementObjectType.WebPart, name, typeId.ToString(), fileUrl);
		}

		// Token: 0x0600FAEA RID: 64234 RVA: 0x006299D4 File Offset: 0x00627BD4
		public bool AddWebTemplate(int id, string name, uint lcid)
		{
			string text = null;
			for (int i = 0; i < base.InstalledLanguages.Count; i++)
			{
				if ((long)base.InstalledLanguages[i].LCID == (long)((ulong)lcid))
				{
					text = base.InstalledLanguages[i].DisplayName;
				}
			}
			return this.Add(SPRequirementObjectType.WebTemplate, name + "#" + id.ToString(CultureInfo.InvariantCulture), lcid.ToString(CultureInfo.InvariantCulture), text);
		}

		// Token: 0x0600FAEB RID: 64235 RVA: 0x00629A4C File Offset: 0x00627C4C
		public bool AddFeatureDefinition(SPFeatureDefinition featureDef)
		{
			string text = featureDef.RootDirectory;
			int num = text.LastIndexOf("\\") + 1;
			if (num >= 0)
			{
				text = text.Substring(num);
			}
			return this.Add(SPRequirementObjectType.FeatureDefinition, featureDef.Id.ToString(), text, featureDef.Version.ToString(4));
		}

		// Token: 0x0600FAEC RID: 64236 RVA: 0x00629AA8 File Offset: 0x00627CA8
		public bool AddLanguage(uint lcid)
		{
			string text = lcid.ToString(CultureInfo.InvariantCulture);
			string text2 = text;
			if (this.m_RequirementList.ContainsKey(text))
			{
				return false;
			}
			for (int i = 0; i < base.InstalledLanguages.Count; i++)
			{
				if ((long)base.InstalledLanguages[i].LCID == (long)((ulong)lcid))
				{
					text2 = base.InstalledLanguages[i].DisplayName;
				}
			}
			return this.Add(SPRequirementObjectType.Language, text, text2);
		}

		// Token: 0x0600FAED RID: 64237 RVA: 0x00629B1B File Offset: 0x00627D1B
		private bool Add(SPRequirementObjectType type, string id, string name)
		{
			return this.Add(type, id, name, null);
		}

		// Token: 0x0600FAEE RID: 64238 RVA: 0x00629B27 File Offset: 0x00627D27
		private bool Add(SPRequirementObjectType type, string id, string name, string data)
		{
			if (this.m_RequirementList.ContainsKey(id))
			{
				return false;
			}
			this.m_RequirementList[id] = new SPRequirementObject(type, id, name, data);
			return true;
		}

		// Token: 0x0600FAEF RID: 64239 RVA: 0x00629B50 File Offset: 0x00627D50
		public void Serialize()
		{
			try
			{
				IDictionaryEnumerator dictionaryEnumerator = this.m_RequirementList.GetEnumerator();
				while (dictionaryEnumerator.MoveNext())
				{
					SPRequirementObject sprequirementObject = (SPRequirementObject)dictionaryEnumerator.Value;
					this.Writer.WriteStartElement("Requirement");
					this.Writer.WriteAttributeString("Type", sprequirementObject.RequirementType.ToString());
					this.Writer.WriteAttributeString("Id", sprequirementObject.Id);
					this.Writer.WriteAttributeString("Name", sprequirementObject.Name);
					if (!string.IsNullOrEmpty(sprequirementObject.Data))
					{
						this.Writer.WriteAttributeString("Data", sprequirementObject.Data);
					}
					this.Writer.WriteEndElement();
				}
			}
			finally
			{
				this.Close();
			}
		}

		// Token: 0x04009B10 RID: 39696
		private Stream m_Stream;

		// Token: 0x04009B11 RID: 39697
		private XmlTextWriter m_XmlWriter;

		// Token: 0x04009B12 RID: 39698
		private ExportDataFileManager m_exportDataFileManager;

		// Token: 0x04009B13 RID: 39699
		private Dictionary<string, SPRequirementObject> m_RequirementList;
	}
}
