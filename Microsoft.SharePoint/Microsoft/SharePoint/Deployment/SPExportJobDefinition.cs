using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001812 RID: 6162
	[Guid("C3565D38-3CEB-4FA3-B89F-AFE7F80A53CA")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class SPExportJobDefinition : SPUnattachedContentDatabaseJobDefinition
	{
		// Token: 0x0600FE74 RID: 65140 RVA: 0x0064177B File Offset: 0x0063F97B
		public SPExportJobDefinition()
		{
		}

		// Token: 0x0600FE75 RID: 65141 RVA: 0x006417A0 File Offset: 0x0063F9A0
		public SPExportJobDefinition(SPSite site, string url, string filename, bool overwrite, SPIncludeVersions versions, bool includeUserSecurty)
			: base("Export Site", site)
		{
			this.m_Filename = filename;
			this.m_Overwrite = overwrite;
			this.m_Url = url;
			this.m_Versions = versions;
			this.m_IncludeUserSecurity = includeUserSecurty;
		}

		// Token: 0x17004E05 RID: 19973
		// (get) Token: 0x0600FE76 RID: 65142 RVA: 0x006417FC File Offset: 0x0063F9FC
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ExportTimerJobName", new object[0]);
			}
		}

		// Token: 0x17004E06 RID: 19974
		// (get) Token: 0x0600FE77 RID: 65143 RVA: 0x0064180E File Offset: 0x0063FA0E
		public string Url
		{
			get
			{
				return this.m_Url;
			}
		}

		// Token: 0x17004E07 RID: 19975
		// (get) Token: 0x0600FE78 RID: 65144 RVA: 0x00641816 File Offset: 0x0063FA16
		// (set) Token: 0x0600FE79 RID: 65145 RVA: 0x0064181E File Offset: 0x0063FA1E
		public Guid WebId
		{
			get
			{
				return this.m_WebId;
			}
			set
			{
				this.m_WebId = value;
			}
		}

		// Token: 0x17004E08 RID: 19976
		// (get) Token: 0x0600FE7A RID: 65146 RVA: 0x00641827 File Offset: 0x0063FA27
		// (set) Token: 0x0600FE7B RID: 65147 RVA: 0x0064182F File Offset: 0x0063FA2F
		public Guid ListId
		{
			get
			{
				return this.m_ListId;
			}
			set
			{
				this.m_ListId = value;
			}
		}

		// Token: 0x17004E09 RID: 19977
		// (get) Token: 0x0600FE7C RID: 65148 RVA: 0x00641838 File Offset: 0x0063FA38
		public string Filename
		{
			get
			{
				return this.m_Filename;
			}
		}

		// Token: 0x17004E0A RID: 19978
		// (get) Token: 0x0600FE7D RID: 65149 RVA: 0x00641840 File Offset: 0x0063FA40
		public string LogFilename
		{
			get
			{
				return this.m_Filename + ".export.log";
			}
		}

		// Token: 0x17004E0B RID: 19979
		// (get) Token: 0x0600FE7E RID: 65150 RVA: 0x00641852 File Offset: 0x0063FA52
		public bool Overwrite
		{
			get
			{
				return this.m_Overwrite;
			}
		}

		// Token: 0x17004E0C RID: 19980
		// (get) Token: 0x0600FE7F RID: 65151 RVA: 0x0064185A File Offset: 0x0063FA5A
		public override string Description
		{
			get
			{
				return SPResource.GetString("ExportJobDefinitionDesctiption", new object[0]);
			}
		}

		// Token: 0x0600FE80 RID: 65152 RVA: 0x0064186C File Offset: 0x0063FA6C
		public override void Run()
		{
			SPExportSettings spexportSettings = new SPExportSettings();
			SPExport spexport = new SPExport(spexportSettings);
			spexportSettings.CommandLineVerbose = false;
			spexportSettings.HaltOnNonfatalError = false;
			spexportSettings.HaltOnWarning = false;
			spexportSettings.ExportMethod = SPExportMethodType.ExportAll;
			spexportSettings.FileCompression = true;
			spexportSettings.ExcludeDependencies = true;
			spexportSettings.SiteUrl = base.SiteCollectionUrl;
			spexportSettings.FileLocation = Path.GetDirectoryName(this.m_Filename);
			spexportSettings.BaseFileName = Path.GetFileName(this.m_Filename);
			spexportSettings.LogFilePath = this.LogFilename;
			spexportSettings.IncludeVersions = this.m_Versions;
			if (this.m_IncludeUserSecurity)
			{
				spexportSettings.IncludeSecurity = SPIncludeSecurity.All;
			}
			else
			{
				spexportSettings.IncludeSecurity = SPIncludeSecurity.None;
			}
			if (!base.Database.IsAttachedToFarm)
			{
				spexportSettings.UnattachedContentDatabase = base.Database;
			}
			spexportSettings.OverwriteExistingDataFile = this.m_Overwrite;
			if (this.WebId != Guid.Empty)
			{
				using (SPSite spsite = base.Database.Sites[base.SiteCollectionUrl])
				{
					using (SPWeb spweb = spsite.AllWebs[this.WebId])
					{
						SPExportObject spexportObject = new SPExportObject();
						spexportObject.ExcludeChildren = false;
						if (this.ListId == Guid.Empty)
						{
							spexportObject.Id = this.WebId;
							spexportObject.Type = SPDeploymentObjectType.Web;
							spexportObject.Url = spweb.ServerRelativeUrl;
						}
						else
						{
							spexportObject.Id = this.ListId;
							spexportObject.Type = SPDeploymentObjectType.List;
						}
						spexportSettings.ExportObjects.Add(spexportObject);
					}
				}
			}
			spexport.Run();
		}

		// Token: 0x04009D1A RID: 40218
		[Persisted]
		private bool m_Overwrite;

		// Token: 0x04009D1B RID: 40219
		[Persisted]
		private string m_Filename;

		// Token: 0x04009D1C RID: 40220
		[Persisted]
		private string m_Url;

		// Token: 0x04009D1D RID: 40221
		[Persisted]
		private SPIncludeVersions m_Versions = SPIncludeVersions.All;

		// Token: 0x04009D1E RID: 40222
		[Persisted]
		private bool m_IncludeUserSecurity;

		// Token: 0x04009D1F RID: 40223
		[Persisted]
		private Guid m_WebId = Guid.Empty;

		// Token: 0x04009D20 RID: 40224
		[Persisted]
		private Guid m_ListId = Guid.Empty;
	}
}
