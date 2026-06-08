using System;
using System.IO;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001797 RID: 6039
	internal abstract class RequirementsManager
	{
		// Token: 0x0600FADE RID: 64222 RVA: 0x00629809 File Offset: 0x00627A09
		public RequirementsManager(DataFileManager dataFileManager, SPSite site)
		{
			this.m_DataFileManager = dataFileManager;
			this.m_Site = site;
			this.SetInstalledLanguages(site);
		}

		// Token: 0x17004D35 RID: 19765
		// (get) Token: 0x0600FADF RID: 64223 RVA: 0x00629826 File Offset: 0x00627A26
		// (set) Token: 0x0600FAE0 RID: 64224 RVA: 0x0062982E File Offset: 0x00627A2E
		internal SPSite Site
		{
			get
			{
				return this.m_Site;
			}
			set
			{
				this.m_Site = value;
			}
		}

		// Token: 0x17004D36 RID: 19766
		// (get) Token: 0x0600FAE1 RID: 64225 RVA: 0x00629838 File Offset: 0x00627A38
		public FileInfo RequirementFile
		{
			get
			{
				if (this.m_RequirementFile == null)
				{
					string text = DataFileManager.SafePathCombine(this.m_DataFileManager.DataFilePath, "Requirements.xml");
					this.m_RequirementFile = new FileInfo(text);
				}
				return this.m_RequirementFile;
			}
		}

		// Token: 0x17004D37 RID: 19767
		// (get) Token: 0x0600FAE2 RID: 64226 RVA: 0x00629875 File Offset: 0x00627A75
		public string RequirementFileName
		{
			get
			{
				if (this.m_RequirementFileName == null)
				{
					this.m_RequirementFileName = "Requirements.xml";
				}
				return this.m_RequirementFileName;
			}
		}

		// Token: 0x17004D38 RID: 19768
		// (get) Token: 0x0600FAE3 RID: 64227 RVA: 0x00629890 File Offset: 0x00627A90
		public DataFileManager DataFileManager
		{
			get
			{
				return this.m_DataFileManager;
			}
		}

		// Token: 0x17004D39 RID: 19769
		// (get) Token: 0x0600FAE4 RID: 64228 RVA: 0x00629898 File Offset: 0x00627A98
		public SPLanguageCollection InstalledLanguages
		{
			get
			{
				return this.m_Languages;
			}
		}

		// Token: 0x0600FAE5 RID: 64229 RVA: 0x006298A0 File Offset: 0x00627AA0
		private void SetInstalledLanguages(SPSite site)
		{
			this.m_Languages = SPLanguageSettings.GetInstalledLanguages(site.Request, null, site.CompatibilityLevel, 0U);
		}

		// Token: 0x04009B0A RID: 39690
		internal const string g_RequirementFile = "Requirements.xml";

		// Token: 0x04009B0B RID: 39691
		private FileInfo m_RequirementFile;

		// Token: 0x04009B0C RID: 39692
		private string m_RequirementFileName;

		// Token: 0x04009B0D RID: 39693
		private SPLanguageCollection m_Languages;

		// Token: 0x04009B0E RID: 39694
		private SPSite m_Site;

		// Token: 0x04009B0F RID: 39695
		protected DataFileManager m_DataFileManager;
	}
}
