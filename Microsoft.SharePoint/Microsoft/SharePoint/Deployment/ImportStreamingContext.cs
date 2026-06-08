using System;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017BB RID: 6075
	internal class ImportStreamingContext : DeploymentStreamingContext
	{
		// Token: 0x0600FCA0 RID: 64672 RVA: 0x00636E3F File Offset: 0x0063503F
		public ImportStreamingContext(ImportObjectManager objectManager, ImportDataFileManager importFileManager, SPImportSettings importSettings, ViewFormsList viewList)
			: base(objectManager, importFileManager, viewList)
		{
			this.m_settings = importSettings;
		}

		// Token: 0x17004DA4 RID: 19876
		// (get) Token: 0x0600FCA1 RID: 64673 RVA: 0x00636E52 File Offset: 0x00635052
		// (set) Token: 0x0600FCA2 RID: 64674 RVA: 0x00636E5A File Offset: 0x0063505A
		internal XmlReader XmlReader
		{
			get
			{
				return this.m_xmlReader;
			}
			set
			{
				this.m_xmlReader = value;
			}
		}

		// Token: 0x17004DA5 RID: 19877
		// (get) Token: 0x0600FCA3 RID: 64675 RVA: 0x00636E63 File Offset: 0x00635063
		internal ImportDataFileManager ImportFileManager
		{
			get
			{
				return base.FileManager as ImportDataFileManager;
			}
		}

		// Token: 0x17004DA6 RID: 19878
		// (get) Token: 0x0600FCA4 RID: 64676 RVA: 0x00636E70 File Offset: 0x00635070
		internal new ImportObjectManager ObjectManager
		{
			get
			{
				return base.ObjectManager as ImportObjectManager;
			}
		}

		// Token: 0x17004DA7 RID: 19879
		// (get) Token: 0x0600FCA5 RID: 64677 RVA: 0x00636E7D File Offset: 0x0063507D
		// (set) Token: 0x0600FCA6 RID: 64678 RVA: 0x00636E85 File Offset: 0x00635085
		internal SPImportSettings Settings
		{
			get
			{
				return this.m_settings;
			}
			set
			{
				this.m_settings = value;
			}
		}

		// Token: 0x04009BB3 RID: 39859
		private XmlReader m_xmlReader;

		// Token: 0x04009BB4 RID: 39860
		private SPImportSettings m_settings;
	}
}
