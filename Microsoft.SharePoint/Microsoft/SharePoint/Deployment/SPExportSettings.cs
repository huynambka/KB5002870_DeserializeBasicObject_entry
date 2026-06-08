using System;
using System.Collections;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200181A RID: 6170
	[XmlType("ExportSettings")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPExportSettings : SPDeploymentSettings
	{
		// Token: 0x0600FE97 RID: 65175 RVA: 0x00641C1E File Offset: 0x0063FE1E
		public SPExportSettings()
		{
		}

		// Token: 0x0600FE98 RID: 65176 RVA: 0x00641C3B File Offset: 0x0063FE3B
		public SPExportSettings(Uri sourceSiteUrl, string dataFileLocation, string baseDataFileName)
			: base(sourceSiteUrl, dataFileLocation, true, baseDataFileName)
		{
		}

		// Token: 0x0600FE99 RID: 65177 RVA: 0x00641C5C File Offset: 0x0063FE5C
		public SPExportSettings(Uri sourceSiteUrl, string dataFileLocation)
			: base(sourceSiteUrl, dataFileLocation, false, null)
		{
		}

		// Token: 0x17004E14 RID: 19988
		// (get) Token: 0x0600FE9A RID: 65178 RVA: 0x00641C7D File Offset: 0x0063FE7D
		// (set) Token: 0x0600FE9B RID: 65179 RVA: 0x00641C85 File Offset: 0x0063FE85
		[XmlIgnore]
		public SPContentDatabase UnattachedContentDatabase
		{
			get
			{
				return this.m_UnattachedContentDb;
			}
			set
			{
				this.m_UnattachedContentDb = value;
			}
		}

		// Token: 0x17004E15 RID: 19989
		// (get) Token: 0x0600FE9C RID: 65180 RVA: 0x00641C8E File Offset: 0x0063FE8E
		// (set) Token: 0x0600FE9D RID: 65181 RVA: 0x00641C96 File Offset: 0x0063FE96
		[XmlAttribute(AttributeName = "IncludeAlerts")]
		public bool IncludeAlerts
		{
			get
			{
				return this.m_includeAlerts;
			}
			set
			{
				this.m_includeAlerts = value;
			}
		}

		// Token: 0x0600FE9E RID: 65182 RVA: 0x00641C9F File Offset: 0x0063FE9F
		public bool ShouldSerializeIncludeAlerts()
		{
			return this.m_includeAlerts;
		}

		// Token: 0x17004E16 RID: 19990
		// (get) Token: 0x0600FE9F RID: 65183 RVA: 0x00641CA7 File Offset: 0x0063FEA7
		// (set) Token: 0x0600FEA0 RID: 65184 RVA: 0x00641CAF File Offset: 0x0063FEAF
		[XmlAttribute(AttributeName = "IncludeVersions")]
		public SPIncludeVersions IncludeVersions
		{
			get
			{
				return this.m_includeVersions;
			}
			set
			{
				if (value < SPIncludeVersions.LastMajor || value > SPIncludeVersions.All)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_includeVersions = value;
			}
		}

		// Token: 0x17004E17 RID: 19991
		// (get) Token: 0x0600FEA1 RID: 65185 RVA: 0x00641CCB File Offset: 0x0063FECB
		public SPExportObjectCollection ExportObjects
		{
			get
			{
				if (this.m_exportObjects == null)
				{
					this.m_exportObjects = new SPExportObjectCollection();
				}
				return this.m_exportObjects;
			}
		}

		// Token: 0x17004E18 RID: 19992
		// (get) Token: 0x0600FEA2 RID: 65186 RVA: 0x00641CE6 File Offset: 0x0063FEE6
		// (set) Token: 0x0600FEA3 RID: 65187 RVA: 0x00641CEE File Offset: 0x0063FEEE
		[XmlIgnore]
		public bool OverwriteExistingDataFile
		{
			get
			{
				return this.m_overwriteExistingDataFile;
			}
			set
			{
				this.m_overwriteExistingDataFile = value;
			}
		}

		// Token: 0x17004E19 RID: 19993
		// (get) Token: 0x0600FEA4 RID: 65188 RVA: 0x00641CF7 File Offset: 0x0063FEF7
		// (set) Token: 0x0600FEA5 RID: 65189 RVA: 0x00641CFF File Offset: 0x0063FEFF
		[XmlIgnore]
		public int FileMaxSize
		{
			get
			{
				return this.m_FileMaxSize;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_FileMaxSize = value;
			}
		}

		// Token: 0x17004E1A RID: 19994
		// (get) Token: 0x0600FEA6 RID: 65190 RVA: 0x00641D17 File Offset: 0x0063FF17
		[XmlIgnore]
		public ArrayList DataFiles
		{
			get
			{
				return ArrayList.ReadOnly(base.InternalDataFiles);
			}
		}

		// Token: 0x17004E1B RID: 19995
		// (get) Token: 0x0600FEA7 RID: 65191 RVA: 0x00641D24 File Offset: 0x0063FF24
		// (set) Token: 0x0600FEA8 RID: 65192 RVA: 0x00641D2C File Offset: 0x0063FF2C
		[XmlAttribute(AttributeName = "ExportPublicSchema")]
		public bool ExportPublicSchema
		{
			get
			{
				return this.m_exportPublicSchema;
			}
			set
			{
				this.m_exportPublicSchema = value;
			}
		}

		// Token: 0x17004E1C RID: 19996
		// (get) Token: 0x0600FEA9 RID: 65193 RVA: 0x00641D35 File Offset: 0x0063FF35
		// (set) Token: 0x0600FEAA RID: 65194 RVA: 0x00641D3D File Offset: 0x0063FF3D
		[XmlAttribute(AttributeName = "ExportFrontEndFileStreams")]
		public bool ExportFrontEndFileStreams
		{
			get
			{
				return this.m_exportFrontEndFiles;
			}
			set
			{
				this.m_exportFrontEndFiles = value;
			}
		}

		// Token: 0x17004E1D RID: 19997
		// (get) Token: 0x0600FEAB RID: 65195 RVA: 0x00641D46 File Offset: 0x0063FF46
		// (set) Token: 0x0600FEAC RID: 65196 RVA: 0x00641D4E File Offset: 0x0063FF4E
		[XmlAttribute(AttributeName = "ExportMethod")]
		public SPExportMethodType ExportMethod
		{
			get
			{
				return this.m_exportMethod;
			}
			set
			{
				if (value < SPExportMethodType.ExportAll || value > SPExportMethodType.ExportChanges)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_exportMethod = value;
			}
		}

		// Token: 0x17004E1E RID: 19998
		// (get) Token: 0x0600FEAD RID: 65197 RVA: 0x00641D6A File Offset: 0x0063FF6A
		// (set) Token: 0x0600FEAE RID: 65198 RVA: 0x00641D88 File Offset: 0x0063FF88
		[XmlAttribute(AttributeName = "ExportChangeToken")]
		public string ExportChangeToken
		{
			get
			{
				if (!(this.m_exportChangeToken == null))
				{
					return this.m_exportChangeToken.ToString();
				}
				return null;
			}
			set
			{
				this.m_exportChangeToken = ((value == null) ? null : (this.m_exportChangeToken = new SPChangeToken(value)));
			}
		}

		// Token: 0x17004E1F RID: 19999
		// (get) Token: 0x0600FEAF RID: 65199 RVA: 0x00641DB0 File Offset: 0x0063FFB0
		// (set) Token: 0x0600FEB0 RID: 65200 RVA: 0x00641DCD File Offset: 0x0063FFCD
		[XmlIgnore]
		public string CurrentChangeToken
		{
			get
			{
				if (!(this.m_currentChangeToken == null))
				{
					return this.m_currentChangeToken.ToString();
				}
				return null;
			}
			internal set
			{
				this.m_currentChangeToken = ((value == null) ? null : new SPChangeToken(value));
			}
		}

		// Token: 0x17004E20 RID: 20000
		// (get) Token: 0x0600FEB1 RID: 65201 RVA: 0x00641DE1 File Offset: 0x0063FFE1
		// (set) Token: 0x0600FEB2 RID: 65202 RVA: 0x00641DE9 File Offset: 0x0063FFE9
		[XmlIgnore]
		public bool AutoGenerateDataFileName
		{
			get
			{
				return this.m_autoGenerateDataFileName;
			}
			set
			{
				this.m_autoGenerateDataFileName = value;
			}
		}

		// Token: 0x17004E21 RID: 20001
		// (get) Token: 0x0600FEB3 RID: 65203 RVA: 0x00641DF2 File Offset: 0x0063FFF2
		// (set) Token: 0x0600FEB4 RID: 65204 RVA: 0x00641DFA File Offset: 0x0063FFFA
		[XmlIgnore]
		public bool TestRun
		{
			get
			{
				return this.m_testRun;
			}
			set
			{
				this.m_testRun = value;
			}
		}

		// Token: 0x17004E22 RID: 20002
		// (get) Token: 0x0600FEB5 RID: 65205 RVA: 0x00641E03 File Offset: 0x00640003
		// (set) Token: 0x0600FEB6 RID: 65206 RVA: 0x00641E0B File Offset: 0x0064000B
		[XmlIgnore]
		public bool LogExportObjectsTable
		{
			get
			{
				return this.m_logExportObjectsTable;
			}
			set
			{
				this.m_logExportObjectsTable = value;
			}
		}

		// Token: 0x17004E23 RID: 20003
		// (get) Token: 0x0600FEB7 RID: 65207 RVA: 0x00641E14 File Offset: 0x00640014
		// (set) Token: 0x0600FEB8 RID: 65208 RVA: 0x00641E1C File Offset: 0x0064001C
		[XmlAttribute(AttributeName = "ExcludeDependencies")]
		public bool ExcludeDependencies
		{
			get
			{
				return this.m_excludeDependencies;
			}
			set
			{
				this.m_excludeDependencies = value;
			}
		}

		// Token: 0x17004E24 RID: 20004
		// (get) Token: 0x0600FEB9 RID: 65209 RVA: 0x00641E25 File Offset: 0x00640025
		// (set) Token: 0x0600FEBA RID: 65210 RVA: 0x00641E2D File Offset: 0x0064002D
		[XmlAttribute(AttributeName = "ToolName")]
		public string ToolName
		{
			get
			{
				return this.m_toolName;
			}
			set
			{
				this.m_toolName = value;
			}
		}

		// Token: 0x17004E25 RID: 20005
		// (get) Token: 0x0600FEBB RID: 65211 RVA: 0x00641E36 File Offset: 0x00640036
		// (set) Token: 0x0600FEBC RID: 65212 RVA: 0x00641E3E File Offset: 0x0064003E
		[XmlAttribute(AttributeName = "UploadMethod")]
		public SPUploadMethod UploadMethod
		{
			get
			{
				return this.m_uploadMethod;
			}
			set
			{
				this.m_uploadMethod = value;
			}
		}

		// Token: 0x0600FEBD RID: 65213 RVA: 0x00641E47 File Offset: 0x00640047
		public bool ShouldSerializeUploadMethod()
		{
			return this.UploadMethod != SPUploadMethod.None;
		}

		// Token: 0x17004E26 RID: 20006
		// (get) Token: 0x0600FEBE RID: 65214 RVA: 0x00641E55 File Offset: 0x00640055
		// (set) Token: 0x0600FEBF RID: 65215 RVA: 0x00641E5D File Offset: 0x0064005D
		[XmlAttribute(AttributeName = "SourceType")]
		public SPSourceType SourceType
		{
			get
			{
				return this.m_sourceType;
			}
			set
			{
				this.m_sourceType = value;
			}
		}

		// Token: 0x0600FEC0 RID: 65216 RVA: 0x00641E66 File Offset: 0x00640066
		public bool ShouldSerializeSourceType()
		{
			return this.SourceType != SPSourceType.Undefined;
		}

		// Token: 0x17004E27 RID: 20007
		// (get) Token: 0x0600FEC1 RID: 65217 RVA: 0x00641E74 File Offset: 0x00640074
		// (set) Token: 0x0600FEC2 RID: 65218 RVA: 0x00641E7C File Offset: 0x0064007C
		[XmlAttribute(AttributeName = "DetailedSource")]
		public string DetailedSource
		{
			get
			{
				return this.m_detailedSource;
			}
			set
			{
				this.m_detailedSource = value;
			}
		}

		// Token: 0x17004E28 RID: 20008
		// (get) Token: 0x0600FEC3 RID: 65219 RVA: 0x00641E88 File Offset: 0x00640088
		[XmlIgnore]
		internal long MaxCopyJobSize
		{
			get
			{
				long num = SPExportSettings.DefaultCopyJobMaxSize;
				if (SPFarm.Local.Properties.ContainsKey("CopyJobMaxSize") && !long.TryParse(SPFarm.Local.Properties["CopyJobMaxSize"].ToString(), out num))
				{
					num = SPExportSettings.DefaultCopyJobMaxSize;
				}
				return num;
			}
		}

		// Token: 0x0600FEC4 RID: 65220 RVA: 0x00641EDC File Offset: 0x006400DC
		public override void Validate()
		{
			if (base.WarnOnUsingLastMajor && this.IncludeVersions == SPIncludeVersions.LastMajor)
			{
				base.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("ExportingOnlyLastMajor", new object[0]));
			}
			base.Validate();
			if (this.ExportObjects.Count > 1)
			{
				foreach (object obj in this.ExportObjects)
				{
					SPExportObject spexportObject = (SPExportObject)obj;
					if (spexportObject.Type == SPDeploymentObjectType.Site)
					{
						throw new SPException(SPResource.GetString("InvalidExportObjectType", new object[0]));
					}
				}
			}
			foreach (object obj2 in this.ExportObjects)
			{
				SPExportObject spexportObject2 = (SPExportObject)obj2;
				spexportObject2.Validate();
				if (this.ExportMethod != SPExportMethodType.ExportAll && spexportObject2.Type != SPDeploymentObjectType.Web && spexportObject2.Type != SPDeploymentObjectType.Site)
				{
					throw new SPException(SPResource.GetString("InvalidExportObjectTypeForIncremental", new object[0]));
				}
			}
		}

		// Token: 0x04009D3C RID: 40252
		private bool m_overwriteExistingDataFile;

		// Token: 0x04009D3D RID: 40253
		private int m_FileMaxSize;

		// Token: 0x04009D3E RID: 40254
		private bool m_logExportObjectsTable;

		// Token: 0x04009D3F RID: 40255
		private SPExportMethodType m_exportMethod;

		// Token: 0x04009D40 RID: 40256
		private SPIncludeVersions m_includeVersions = SPIncludeVersions.LastMajor;

		// Token: 0x04009D41 RID: 40257
		private SPChangeToken m_exportChangeToken;

		// Token: 0x04009D42 RID: 40258
		private SPChangeToken m_currentChangeToken;

		// Token: 0x04009D43 RID: 40259
		private SPExportObjectCollection m_exportObjects;

		// Token: 0x04009D44 RID: 40260
		private bool m_autoGenerateDataFileName;

		// Token: 0x04009D45 RID: 40261
		private bool m_testRun;

		// Token: 0x04009D46 RID: 40262
		private bool m_exportPublicSchema = true;

		// Token: 0x04009D47 RID: 40263
		private bool m_excludeDependencies;

		// Token: 0x04009D48 RID: 40264
		private bool m_exportFrontEndFiles = true;

		// Token: 0x04009D49 RID: 40265
		private bool m_includeAlerts;

		// Token: 0x04009D4A RID: 40266
		private SPContentDatabase m_UnattachedContentDb;

		// Token: 0x04009D4B RID: 40267
		private string m_toolName;

		// Token: 0x04009D4C RID: 40268
		private SPUploadMethod m_uploadMethod;

		// Token: 0x04009D4D RID: 40269
		private SPSourceType m_sourceType;

		// Token: 0x04009D4E RID: 40270
		private string m_detailedSource;

		// Token: 0x04009D4F RID: 40271
		private static readonly long DefaultCopyJobMaxSize = 524288000L;
	}
}
