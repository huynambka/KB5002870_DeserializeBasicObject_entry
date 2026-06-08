using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001822 RID: 6178
	[XmlType("ImportSettings")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPImportSettings : SPDeploymentSettings
	{
		// Token: 0x0600FF25 RID: 65317 RVA: 0x00646A38 File Offset: 0x00644C38
		public SPImportSettings()
		{
			this.InitTrusted();
		}

		// Token: 0x0600FF26 RID: 65318 RVA: 0x00646A5B File Offset: 0x00644C5B
		public SPImportSettings(Uri sourceSiteUrl, string dataFileLocation, string baseDataFileName)
			: base(sourceSiteUrl, dataFileLocation, true, baseDataFileName)
		{
			this.InitTrusted();
		}

		// Token: 0x0600FF27 RID: 65319 RVA: 0x00646A82 File Offset: 0x00644C82
		public SPImportSettings(Uri sourceSiteUrl, string dataFileLocation)
			: base(sourceSiteUrl, dataFileLocation, false, null)
		{
			this.InitTrusted();
		}

		// Token: 0x17004E3E RID: 20030
		// (get) Token: 0x0600FF28 RID: 65320 RVA: 0x00646AA9 File Offset: 0x00644CA9
		// (set) Token: 0x0600FF29 RID: 65321 RVA: 0x00646AB1 File Offset: 0x00644CB1
		[XmlAttribute(AttributeName = "WebId")]
		public new Guid WebId
		{
			get
			{
				return base.WebId;
			}
			set
			{
				base.WebId = value;
			}
		}

		// Token: 0x17004E3F RID: 20031
		// (get) Token: 0x0600FF2A RID: 65322 RVA: 0x00646ABA File Offset: 0x00644CBA
		// (set) Token: 0x0600FF2B RID: 65323 RVA: 0x00646AC4 File Offset: 0x00644CC4
		[XmlAttribute(AttributeName = "WebUrl", DataType = "string")]
		public string WebUrl
		{
			get
			{
				return this.m_webUrl;
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (value.StartsWith("http"))
					{
						value = SPUtilityInternal.GetServerRelUrlFromFullUrl(value);
					}
					if (!value.EndsWith("/"))
					{
						value += "/";
					}
					if (!SPUtility.StsStartsWith(value, "/"))
					{
						value = "/" + value;
					}
				}
				this.m_webUrl = value;
			}
		}

		// Token: 0x17004E40 RID: 20032
		// (get) Token: 0x0600FF2C RID: 65324 RVA: 0x00646B29 File Offset: 0x00644D29
		// (set) Token: 0x0600FF2D RID: 65325 RVA: 0x00646B31 File Offset: 0x00644D31
		[XmlAttribute(AttributeName = "RetainObjectIdentity")]
		public bool RetainObjectIdentity
		{
			get
			{
				return this.m_retainObjectIdentity;
			}
			set
			{
				this.m_retainObjectIdentity = value;
			}
		}

		// Token: 0x17004E41 RID: 20033
		// (get) Token: 0x0600FF2E RID: 65326 RVA: 0x00646B3A File Offset: 0x00644D3A
		// (set) Token: 0x0600FF2F RID: 65327 RVA: 0x00646B42 File Offset: 0x00644D42
		public SPIncludeUserCustomAction IncludeUserCustomAction
		{
			get
			{
				return this.m_includeUserCustomAction;
			}
			set
			{
				this.m_includeUserCustomAction = value;
			}
		}

		// Token: 0x17004E42 RID: 20034
		// (get) Token: 0x0600FF30 RID: 65328 RVA: 0x00646B4B File Offset: 0x00644D4B
		// (set) Token: 0x0600FF31 RID: 65329 RVA: 0x00646B53 File Offset: 0x00644D53
		[XmlAttribute(AttributeName = "IgnoreWebParts")]
		public bool IgnoreWebParts
		{
			get
			{
				return this.m_ignoreWebParts;
			}
			set
			{
				this.m_ignoreWebParts = value;
			}
		}

		// Token: 0x17004E43 RID: 20035
		// (get) Token: 0x0600FF32 RID: 65330 RVA: 0x00646B5C File Offset: 0x00644D5C
		// (set) Token: 0x0600FF33 RID: 65331 RVA: 0x00646B64 File Offset: 0x00644D64
		[XmlAttribute(AttributeName = "UpdateVersions")]
		public SPUpdateVersions UpdateVersions
		{
			get
			{
				return this.m_updateVersions;
			}
			set
			{
				this.m_updateVersions = value;
			}
		}

		// Token: 0x17004E44 RID: 20036
		// (get) Token: 0x0600FF34 RID: 65332 RVA: 0x00646B6D File Offset: 0x00644D6D
		// (set) Token: 0x0600FF35 RID: 65333 RVA: 0x00646B75 File Offset: 0x00644D75
		[XmlAttribute(AttributeName = "UserInfoDateTime")]
		public SPImportUserInfoDateTimeOption UserInfoDateTime
		{
			get
			{
				return this.m_userOption;
			}
			set
			{
				this.m_userOption = value;
			}
		}

		// Token: 0x17004E45 RID: 20037
		// (get) Token: 0x0600FF36 RID: 65334 RVA: 0x00646B7E File Offset: 0x00644D7E
		// (set) Token: 0x0600FF37 RID: 65335 RVA: 0x00646B86 File Offset: 0x00644D86
		[XmlAttribute(AttributeName = "SuppressAfterEvents")]
		public bool SuppressAfterEvents
		{
			get
			{
				return this.m_suppressAfterEvents;
			}
			set
			{
				this.m_suppressAfterEvents = value;
			}
		}

		// Token: 0x17004E46 RID: 20038
		// (get) Token: 0x0600FF38 RID: 65336 RVA: 0x00646B8F File Offset: 0x00644D8F
		// (set) Token: 0x0600FF39 RID: 65337 RVA: 0x00646B97 File Offset: 0x00644D97
		[XmlAttribute(AttributeName = "ActivateSolutions")]
		public bool ActivateSolutions
		{
			get
			{
				return this.m_activateSolutions;
			}
			set
			{
				this.m_activateSolutions = value;
			}
		}

		// Token: 0x17004E47 RID: 20039
		// (get) Token: 0x0600FF3A RID: 65338 RVA: 0x00646BA0 File Offset: 0x00644DA0
		// (set) Token: 0x0600FF3B RID: 65339 RVA: 0x00646BA8 File Offset: 0x00644DA8
		[XmlAttribute(AttributeName = "SkipContentTypeMetaDataNameUpdate")]
		public bool SkipContentTypeMetaDataNameUpdate
		{
			get
			{
				return this.m_skipContentTypeMetaDataNameUpdate;
			}
			set
			{
				this.m_skipContentTypeMetaDataNameUpdate = value;
			}
		}

		// Token: 0x17004E48 RID: 20040
		// (get) Token: 0x0600FF3C RID: 65340 RVA: 0x00646BB1 File Offset: 0x00644DB1
		// (set) Token: 0x0600FF3D RID: 65341 RVA: 0x00646BB9 File Offset: 0x00644DB9
		internal bool PreserveVersionHistory
		{
			get
			{
				return this.m_preserveVersionHistory;
			}
			set
			{
				this.m_preserveVersionHistory = value;
			}
		}

		// Token: 0x17004E49 RID: 20041
		// (get) Token: 0x0600FF3E RID: 65342 RVA: 0x00646BC2 File Offset: 0x00644DC2
		internal bool IsTrusted
		{
			get
			{
				return this.m_isTrusted;
			}
		}

		// Token: 0x17004E4A RID: 20042
		// (get) Token: 0x0600FF3F RID: 65343 RVA: 0x00646BCA File Offset: 0x00644DCA
		// (set) Token: 0x0600FF40 RID: 65344 RVA: 0x00646BD2 File Offset: 0x00644DD2
		internal bool UseConstrainedXSDValidation
		{
			get
			{
				return this.m_useConstrainedXSDValidation;
			}
			set
			{
				this.m_useConstrainedXSDValidation = value;
			}
		}

		// Token: 0x17004E4B RID: 20043
		// (get) Token: 0x0600FF41 RID: 65345 RVA: 0x00646BDB File Offset: 0x00644DDB
		// (set) Token: 0x0600FF42 RID: 65346 RVA: 0x00646BE3 File Offset: 0x00644DE3
		internal bool UseSecurityMappingDirectly
		{
			get
			{
				return this.m_useSecurityMappingDirectly;
			}
			set
			{
				this.m_useSecurityMappingDirectly = value;
			}
		}

		// Token: 0x17004E4C RID: 20044
		// (get) Token: 0x0600FF43 RID: 65347 RVA: 0x00646BEC File Offset: 0x00644DEC
		// (set) Token: 0x0600FF44 RID: 65348 RVA: 0x00646BF4 File Offset: 0x00644DF4
		[XmlAttribute(AttributeName = "PreserveDeletedUserMetadataReferences")]
		public bool PreserveDeletedUserMetadataReferences { get; set; }

		// Token: 0x17004E4D RID: 20045
		// (get) Token: 0x0600FF45 RID: 65349 RVA: 0x00646BFD File Offset: 0x00644DFD
		// (set) Token: 0x0600FF46 RID: 65350 RVA: 0x00646C05 File Offset: 0x00644E05
		internal Uri DestinationUri { get; set; }

		// Token: 0x17004E4E RID: 20046
		// (get) Token: 0x0600FF47 RID: 65351 RVA: 0x00646C0E File Offset: 0x00644E0E
		// (set) Token: 0x0600FF48 RID: 65352 RVA: 0x00646C16 File Offset: 0x00644E16
		internal SPMigrationNameConflictBehavior NameConflictBehavior { get; set; }

		// Token: 0x0600FF49 RID: 65353 RVA: 0x00646C1F File Offset: 0x00644E1F
		private void InitTrusted()
		{
			this.m_isTrusted = SPFarm.Local.CurrentUserIsAdministrator(true);
		}

		// Token: 0x0600FF4A RID: 65354 RVA: 0x00646C34 File Offset: 0x00644E34
		internal bool Validate(SPExportSettings exportSettings)
		{
			bool flag = false;
			string text = null;
			if (base.WarnOnUsingLastMajor && exportSettings.IncludeVersions == SPIncludeVersions.LastMajor)
			{
				flag = true;
				text = SPResource.GetString("ExportingOnlyLastMajor", new object[0]);
				base.Logger.Log(DeploymentLogSeverity.Warning, text);
			}
			if (exportSettings.IncludeSecurity < base.IncludeSecurity)
			{
				flag = true;
				text = SPResource.GetString("SecuritySettingDifferentOnImport", new object[]
				{
					base.IncludeSecurity.ToString(),
					exportSettings.IncludeSecurity.ToString()
				});
				base.Logger.Log(DeploymentLogSeverity.Warning, text);
				base.IncludeSecurity = exportSettings.IncludeSecurity;
			}
			if (base.IncludeSecurity == SPIncludeSecurity.All && this.UserInfoDateTime != SPImportUserInfoDateTimeOption.ImportAll)
			{
				flag = true;
				text = SPResource.GetString("UserSettingDifferentOnImport", new object[0]);
				base.Logger.Log(DeploymentLogSeverity.Warning, text);
			}
			if (flag && base.HaltOnWarning)
			{
				throw new SPException(text);
			}
			return true;
		}

		// Token: 0x04009D70 RID: 40304
		private string m_webUrl;

		// Token: 0x04009D71 RID: 40305
		private bool m_retainObjectIdentity;

		// Token: 0x04009D72 RID: 40306
		private bool m_ignoreWebParts;

		// Token: 0x04009D73 RID: 40307
		private SPUpdateVersions m_updateVersions = SPUpdateVersions.Append;

		// Token: 0x04009D74 RID: 40308
		private SPImportUserInfoDateTimeOption m_userOption;

		// Token: 0x04009D75 RID: 40309
		private SPIncludeUserCustomAction m_includeUserCustomAction = SPIncludeUserCustomAction.All;

		// Token: 0x04009D76 RID: 40310
		private bool m_suppressAfterEvents;

		// Token: 0x04009D77 RID: 40311
		private bool m_activateSolutions;

		// Token: 0x04009D78 RID: 40312
		private bool m_skipContentTypeMetaDataNameUpdate;

		// Token: 0x04009D79 RID: 40313
		private bool m_isTrusted;

		// Token: 0x04009D7A RID: 40314
		private bool m_useConstrainedXSDValidation;

		// Token: 0x04009D7B RID: 40315
		private bool m_useSecurityMappingDirectly;

		// Token: 0x04009D7C RID: 40316
		private bool m_preserveVersionHistory = true;
	}
}
