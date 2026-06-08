using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200178D RID: 6029
	internal class ImportObjectManager : ObjectManager
	{
		// Token: 0x0600FA1B RID: 64027 RVA: 0x00622FA4 File Offset: 0x006211A4
		internal void EnableRetry()
		{
			if (this.m_retryObjectDesc != null)
			{
				throw new SPException("Retry object already enabled, cannont be nested");
			}
			this.m_retryObjectDesc = new ImportObjectManager.RetryObjectDesc();
		}

		// Token: 0x0600FA1C RID: 64028 RVA: 0x00622FC4 File Offset: 0x006211C4
		internal void DisableRetry()
		{
			if (this.m_retryObjectDesc == null)
			{
				throw new SPException("Retry was not enabled");
			}
			this.m_retryObjectDesc = null;
		}

		// Token: 0x0600FA1D RID: 64029 RVA: 0x00622FE0 File Offset: 0x006211E0
		internal bool SetRetryState(int ErrorCode)
		{
			if (this.m_retryObjectDesc == null)
			{
				return false;
			}
			this.m_retryObjectDesc.LastError = ErrorCode;
			this.m_retryObjectDesc.RetryCount++;
			if (this.m_retryObjectDesc.ShouldRetry())
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Important, string.Concat(new object[]
				{
					"Retrying due to error ",
					ErrorCode,
					", attempt ",
					this.m_retryObjectDesc.RetryCount
				}));
				return true;
			}
			this.ImportSettings.Logger.Log(DeploymentLogSeverity.Important, "Retry for error " + ErrorCode + " exceeded maximum attempt");
			return false;
		}

		// Token: 0x0600FA1E RID: 64030 RVA: 0x00623096 File Offset: 0x00621296
		internal void ClearRetryState()
		{
			if (this.m_retryObjectDesc == null)
			{
				return;
			}
			this.m_retryObjectDesc.LastError = 0;
		}

		// Token: 0x0600FA1F RID: 64031 RVA: 0x006230AD File Offset: 0x006212AD
		internal bool ShouldRetry()
		{
			return this.m_retryObjectDesc != null && this.m_retryObjectDesc.ShouldRetry();
		}

		// Token: 0x0600FA20 RID: 64032 RVA: 0x006230C4 File Offset: 0x006212C4
		protected ImportObjectManager()
		{
		}

		// Token: 0x0600FA21 RID: 64033 RVA: 0x006230E0 File Offset: 0x006212E0
		public ImportObjectManager(SPDeployment deploymentDriver, SPSite site, SPImportSettings importSettings, SqlSession sqlSession, ImportDataFileManager dataFileManager, ViewFormsList viewForms)
			: base(deploymentDriver, site, sqlSession, importSettings)
		{
			this.m_importSettings = importSettings;
			this.m_deploymentContext = new ImportStreamingContext(this, dataFileManager, importSettings, viewForms);
			this.m_serializer = new ObjectSerializer(this.m_deploymentContext);
			this.m_userGroupMap = new Hashtable();
			this.m_userGroupNotFoundMap = new List<int>();
			this.m_groupNotResolvedMap = new List<int>();
			this.m_pendingFieldUniqueUpdates = new List<SPField>();
			this.m_pendingFieldRIUpdates = new List<ImportObjectManager.FieldRIUpdate>();
			this.m_roleMap = new Dictionary<string, int>();
		}

		// Token: 0x17004D04 RID: 19716
		// (get) Token: 0x0600FA22 RID: 64034 RVA: 0x00623176 File Offset: 0x00621376
		// (set) Token: 0x0600FA23 RID: 64035 RVA: 0x0062317E File Offset: 0x0062137E
		public SPExportSettings ExportSettings
		{
			get
			{
				return this.m_exportSettings;
			}
			set
			{
				this.m_exportSettings = value;
			}
		}

		// Token: 0x17004D05 RID: 19717
		// (get) Token: 0x0600FA24 RID: 64036 RVA: 0x00623187 File Offset: 0x00621387
		public SPImportSettings ImportSettings
		{
			get
			{
				return this.m_importSettings;
			}
		}

		// Token: 0x17004D06 RID: 19718
		// (get) Token: 0x0600FA25 RID: 64037 RVA: 0x0062318F File Offset: 0x0062138F
		public ImportStreamingContext Context
		{
			get
			{
				return this.m_deploymentContext;
			}
		}

		// Token: 0x17004D07 RID: 19719
		// (get) Token: 0x0600FA26 RID: 64038 RVA: 0x00623197 File Offset: 0x00621397
		// (set) Token: 0x0600FA27 RID: 64039 RVA: 0x0062319F File Offset: 0x0062139F
		internal int DefaultDictionarySize
		{
			get
			{
				return this.m_defaultDictionarySize;
			}
			set
			{
				if (value < 1)
				{
					return;
				}
				this.m_defaultDictionarySize = value;
			}
		}

		// Token: 0x17004D08 RID: 19720
		// (get) Token: 0x0600FA28 RID: 64040 RVA: 0x006231AD File Offset: 0x006213AD
		public Dictionary<Guid, SPImportObject> RootObjectMap
		{
			get
			{
				if (this.m_rootObjectMap == null)
				{
					this.m_rootObjectMap = new Dictionary<Guid, SPImportObject>();
				}
				return this.m_rootObjectMap;
			}
		}

		// Token: 0x17004D09 RID: 19721
		// (get) Token: 0x0600FA29 RID: 64041 RVA: 0x006231C8 File Offset: 0x006213C8
		public Dictionary<object, Dictionary<string, DeploymentLookupField>> BrokenLookupMap
		{
			get
			{
				if (this.m_brokenLookupMap == null)
				{
					this.m_brokenLookupMap = new Dictionary<object, Dictionary<string, DeploymentLookupField>>();
				}
				return this.m_brokenLookupMap;
			}
		}

		// Token: 0x17004D0A RID: 19722
		// (get) Token: 0x0600FA2A RID: 64042 RVA: 0x006231E3 File Offset: 0x006213E3
		public List<DeploymentLookupField> ToBeDeletedMap
		{
			get
			{
				if (this.m_toBeDeletedMap == null)
				{
					this.m_toBeDeletedMap = new List<DeploymentLookupField>();
				}
				return this.m_toBeDeletedMap;
			}
		}

		// Token: 0x17004D0B RID: 19723
		// (get) Token: 0x0600FA2B RID: 64043 RVA: 0x006231FE File Offset: 0x006213FE
		public Dictionary<Guid, List<object>> LookupListToBrokenLookupMap
		{
			get
			{
				if (this.m_lookupListToBrokenLookupMap == null)
				{
					this.m_lookupListToBrokenLookupMap = new Dictionary<Guid, List<object>>(this.DefaultDictionarySize);
				}
				return this.m_lookupListToBrokenLookupMap;
			}
		}

		// Token: 0x17004D0C RID: 19724
		// (get) Token: 0x0600FA2C RID: 64044 RVA: 0x0062321F File Offset: 0x0062141F
		public Dictionary<Guid, List<object>> LookupItemToBrokenLookupMap
		{
			get
			{
				if (this.m_lookupItemToBrokenLookupMap == null)
				{
					this.m_lookupItemToBrokenLookupMap = new Dictionary<Guid, List<object>>(this.DefaultDictionarySize / 2);
				}
				return this.m_lookupItemToBrokenLookupMap;
			}
		}

		// Token: 0x17004D0D RID: 19725
		// (get) Token: 0x0600FA2D RID: 64045 RVA: 0x00623242 File Offset: 0x00621442
		public Dictionary<Guid, object> LookupListNotFoundMap
		{
			get
			{
				if (this.m_lookupListNotFoundMap == null)
				{
					this.m_lookupListNotFoundMap = new Dictionary<Guid, object>();
				}
				return this.m_lookupListNotFoundMap;
			}
		}

		// Token: 0x17004D0E RID: 19726
		// (get) Token: 0x0600FA2E RID: 64046 RVA: 0x0062325D File Offset: 0x0062145D
		public Dictionary<Guid, object> LookupItemNotFoundMap
		{
			get
			{
				if (this.m_lookupItemNotFoundMap == null)
				{
					this.m_lookupItemNotFoundMap = new Dictionary<Guid, object>();
				}
				return this.m_lookupItemNotFoundMap;
			}
		}

		// Token: 0x17004D0F RID: 19727
		// (get) Token: 0x0600FA2F RID: 64047 RVA: 0x00623278 File Offset: 0x00621478
		public Dictionary<Guid, DeploymentLookupItem> SourceIdToLookupItemMap
		{
			get
			{
				if (this.m_sourceIdToLookupItemMap == null)
				{
					this.m_sourceIdToLookupItemMap = new Dictionary<Guid, DeploymentLookupItem>();
				}
				return this.m_sourceIdToLookupItemMap;
			}
		}

		// Token: 0x17004D10 RID: 19728
		// (get) Token: 0x0600FA30 RID: 64048 RVA: 0x00623293 File Offset: 0x00621493
		public Dictionary<Guid, Dictionary<Guid, DeploymentLinkInfo>> BrokenLinkMap
		{
			get
			{
				if (this.m_brokenLinkMap == null)
				{
					this.m_brokenLinkMap = new Dictionary<Guid, Dictionary<Guid, DeploymentLinkInfo>>(this.DefaultDictionarySize / 2);
				}
				return this.m_brokenLinkMap;
			}
		}

		// Token: 0x17004D11 RID: 19729
		// (get) Token: 0x0600FA31 RID: 64049 RVA: 0x006232B6 File Offset: 0x006214B6
		public Dictionary<Guid, List<object>> TargetFileToBrokenLinkMap
		{
			get
			{
				if (this.m_targetFileToBrokenLinkMap == null)
				{
					this.m_targetFileToBrokenLinkMap = new Dictionary<Guid, List<object>>();
				}
				return this.m_targetFileToBrokenLinkMap;
			}
		}

		// Token: 0x17004D12 RID: 19730
		// (get) Token: 0x0600FA32 RID: 64050 RVA: 0x006232D1 File Offset: 0x006214D1
		public List<ImportObjectManager.RelatedItemsItemInfo> ItemsWithRelatedItems
		{
			get
			{
				if (this.m_itemsWithRelatedItems == null)
				{
					this.m_itemsWithRelatedItems = new List<ImportObjectManager.RelatedItemsItemInfo>();
				}
				return this.m_itemsWithRelatedItems;
			}
		}

		// Token: 0x17004D13 RID: 19731
		// (get) Token: 0x0600FA33 RID: 64051 RVA: 0x006232EC File Offset: 0x006214EC
		public Dictionary<Guid, Dictionary<int, int>> ListItemIdMap
		{
			get
			{
				if (this.m_listItemIdMap == null)
				{
					this.m_listItemIdMap = new Dictionary<Guid, Dictionary<int, int>>();
				}
				return this.m_listItemIdMap;
			}
		}

		// Token: 0x17004D14 RID: 19732
		// (get) Token: 0x0600FA34 RID: 64052 RVA: 0x00623307 File Offset: 0x00621507
		public Dictionary<Guid, SerializationInfoHelper> FileInfoCache
		{
			get
			{
				if (this.m_fileInfoCache == null)
				{
					this.m_fileInfoCache = new Dictionary<Guid, SerializationInfoHelper>(this.DefaultDictionarySize);
				}
				return this.m_fileInfoCache;
			}
		}

		// Token: 0x17004D15 RID: 19733
		// (get) Token: 0x0600FA35 RID: 64053 RVA: 0x00623328 File Offset: 0x00621528
		internal bool ResolvedAllGroups
		{
			get
			{
				return this.m_groupNotResolvedMap.Count == 0;
			}
		}

		// Token: 0x17004D16 RID: 19734
		// (get) Token: 0x0600FA36 RID: 64054 RVA: 0x00623338 File Offset: 0x00621538
		internal Dictionary<Guid, Guid> SourceIdMap
		{
			get
			{
				if (this.m_sourceIdMap == null)
				{
					this.m_sourceIdMap = new Dictionary<Guid, Guid>(this.DefaultDictionarySize);
				}
				return this.m_sourceIdMap;
			}
		}

		// Token: 0x17004D17 RID: 19735
		// (get) Token: 0x0600FA37 RID: 64055 RVA: 0x00623359 File Offset: 0x00621559
		internal XmlFormatter XmlFormatter
		{
			get
			{
				return this.m_serializer.Formatter as XmlFormatter;
			}
		}

		// Token: 0x17004D18 RID: 19736
		// (get) Token: 0x0600FA38 RID: 64056 RVA: 0x0062336B File Offset: 0x0062156B
		private Dictionary<Guid, Guid> SourceIdToParentMap
		{
			get
			{
				if (this.m_sourceIdToParentMap == null)
				{
					this.m_sourceIdToParentMap = new Dictionary<Guid, Guid>(this.DefaultDictionarySize);
				}
				return this.m_sourceIdToParentMap;
			}
		}

		// Token: 0x17004D19 RID: 19737
		// (get) Token: 0x0600FA39 RID: 64057 RVA: 0x0062338C File Offset: 0x0062158C
		internal Dictionary<Guid, string> SourceIdToDestUrlMap
		{
			get
			{
				if (this.m_sourceIdToDestUrlMap == null)
				{
					this.m_sourceIdToDestUrlMap = new Dictionary<Guid, string>(this.DefaultDictionarySize);
				}
				return this.m_sourceIdToDestUrlMap;
			}
		}

		// Token: 0x0600FA3A RID: 64058 RVA: 0x006233AD File Offset: 0x006215AD
		protected override void OnCurrentWebClosed()
		{
			base.OnCurrentWebClosed();
			this.m_currentList = null;
		}

		// Token: 0x0600FA3B RID: 64059 RVA: 0x006233BC File Offset: 0x006215BC
		internal bool NonContentDatabaseSystemUrl(SPFile file, string targetUrl, out string newTargetFileUrl)
		{
			bool flag = false;
			newTargetFileUrl = null;
			if (file == null)
			{
				return flag;
			}
			if (targetUrl.StartsWith("/_layouts/images/", StringComparison.OrdinalIgnoreCase) || targetUrl.StartsWith("/_layouts/15/images/", StringComparison.OrdinalIgnoreCase) || targetUrl.StartsWith("/_controltemplates/", StringComparison.OrdinalIgnoreCase))
			{
				newTargetFileUrl = targetUrl;
				return true;
			}
			foreach (string text in SPRequestModule.PathsToRewrite)
			{
				int num = targetUrl.IndexOf(text, StringComparison.OrdinalIgnoreCase);
				if (num > -1)
				{
					string text2 = null;
					if (num > 0)
					{
						text2 = targetUrl.Substring(0, num);
					}
					newTargetFileUrl = this.ConvertToDestinationServerRelativeUrl(targetUrl, file.Web, text2);
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x17004D1A RID: 19738
		// (get) Token: 0x0600FA3C RID: 64060 RVA: 0x00623455 File Offset: 0x00621655
		private Dictionary<string, Guid> ParentWebIdToUrlMap
		{
			get
			{
				if (this.m_parentWebIdToUrlMap == null)
				{
					this.m_parentWebIdToUrlMap = new Dictionary<string, Guid>();
				}
				return this.m_parentWebIdToUrlMap;
			}
		}

		// Token: 0x17004D1B RID: 19739
		// (get) Token: 0x0600FA3D RID: 64061 RVA: 0x00623470 File Offset: 0x00621670
		private Dictionary<string, Guid> ParentListIdToUrlMap
		{
			get
			{
				if (this.m_parentListIdToUrlMap == null)
				{
					this.m_parentListIdToUrlMap = new Dictionary<string, Guid>();
				}
				return this.m_parentListIdToUrlMap;
			}
		}

		// Token: 0x17004D1C RID: 19740
		// (get) Token: 0x0600FA3E RID: 64062 RVA: 0x0062348B File Offset: 0x0062168B
		private Dictionary<int, SPUser> SiteUsersCache
		{
			get
			{
				if (this.m_siteUsersCache == null)
				{
					this.m_siteUsersCache = new Dictionary<int, SPUser>();
				}
				return this.m_siteUsersCache;
			}
		}

		// Token: 0x17004D1D RID: 19741
		// (get) Token: 0x0600FA3F RID: 64063 RVA: 0x006234A6 File Offset: 0x006216A6
		public Dictionary<Guid, ArrayList> FileWebPartMap
		{
			get
			{
				if (this.m_FileWebPartMap == null)
				{
					this.m_FileWebPartMap = new Dictionary<Guid, ArrayList>();
				}
				return this.m_FileWebPartMap;
			}
		}

		// Token: 0x17004D1E RID: 19742
		// (get) Token: 0x0600FA40 RID: 64064 RVA: 0x006234C1 File Offset: 0x006216C1
		public Dictionary<Guid, ImportObjectManager.WebStructureMapEntry> WebStructureMap
		{
			get
			{
				if (this.m_webStructureMap == null)
				{
					this.m_webStructureMap = new Dictionary<Guid, ImportObjectManager.WebStructureMapEntry>();
				}
				return this.m_webStructureMap;
			}
		}

		// Token: 0x17004D1F RID: 19743
		// (get) Token: 0x0600FA41 RID: 64065 RVA: 0x006234DC File Offset: 0x006216DC
		public List<ListModifiedTimeLookupField> ModifiedTimeLookupList
		{
			get
			{
				if (this.m_ListLastModifiedLookupList == null)
				{
					this.m_ListLastModifiedLookupList = new List<ListModifiedTimeLookupField>();
				}
				return this.m_ListLastModifiedLookupList;
			}
		}

		// Token: 0x17004D20 RID: 19744
		// (get) Token: 0x0600FA42 RID: 64066 RVA: 0x006234F7 File Offset: 0x006216F7
		// (set) Token: 0x0600FA43 RID: 64067 RVA: 0x006234FF File Offset: 0x006216FF
		internal bool IsFinalFixup
		{
			get
			{
				return this.m_bFinalFixup;
			}
			set
			{
				this.m_bFinalFixup = value;
			}
		}

		// Token: 0x17004D21 RID: 19745
		// (get) Token: 0x0600FA44 RID: 64068 RVA: 0x00623508 File Offset: 0x00621708
		// (set) Token: 0x0600FA45 RID: 64069 RVA: 0x00623510 File Offset: 0x00621710
		internal bool IsFinalGroupFixup
		{
			get
			{
				return this.m_bFinalGroupFixup;
			}
			set
			{
				this.m_bFinalGroupFixup = value;
			}
		}

		// Token: 0x17004D22 RID: 19746
		// (get) Token: 0x0600FA46 RID: 64070 RVA: 0x00623519 File Offset: 0x00621719
		internal Dictionary<Guid, string> ListIdToRootFolderUrlMap
		{
			get
			{
				if (this.m_listIdToRootFolderUrlMap == null)
				{
					this.m_listIdToRootFolderUrlMap = new Dictionary<Guid, string>();
				}
				return this.m_listIdToRootFolderUrlMap;
			}
		}

		// Token: 0x17004D23 RID: 19747
		// (get) Token: 0x0600FA47 RID: 64071 RVA: 0x00623534 File Offset: 0x00621734
		// (set) Token: 0x0600FA48 RID: 64072 RVA: 0x0062353C File Offset: 0x0062173C
		internal SPWeb ExportObjectWeb { get; set; }

		// Token: 0x17004D24 RID: 19748
		// (get) Token: 0x0600FA49 RID: 64073 RVA: 0x00623548 File Offset: 0x00621748
		internal string ExportObjectRootLevelUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_exportObjectRootLevelUrl) && this.ExportSettings != null && this.ExportSettings.ExportObjects.Count > 0)
				{
					string siteUrl = this.ExportSettings.SiteUrl;
					int num = siteUrl.IndexOf("//");
					int num2 = siteUrl.IndexOf('/', num + 2);
					string text = siteUrl.Substring(0, num2);
					string url = this.ExportSettings.ExportObjects[0].Url;
					if (!string.IsNullOrEmpty(url))
					{
						this.m_exportObjectRootLevelUrl = text + url.Substring(0, url.LastIndexOf('/'));
					}
				}
				return this.m_exportObjectRootLevelUrl;
			}
		}

		// Token: 0x17004D25 RID: 19749
		// (get) Token: 0x0600FA4A RID: 64074 RVA: 0x006235F4 File Offset: 0x006217F4
		internal string exportObjectWebUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_exportObjectWebUrl) && this.ExportSettings != null && this.ExportSettings.ExportObjects.Count > 0 && this.ImportSettings.MigrationJobWorkItem != null)
				{
					try
					{
						SPMigrationWorkItemPayload spmigrationWorkItemPayload;
						using (MemoryStream memoryStream = new MemoryStream(this.ImportSettings.MigrationJobWorkItem.BinaryPayload))
						{
							spmigrationWorkItemPayload = new BinaryFormatter().Deserialize(memoryStream) as SPMigrationWorkItemPayload;
						}
						ULS.SendTraceTag(33568608U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get source web URL {0} from payload.", new object[] { spmigrationWorkItemPayload.siteUrl });
						ULS.SendTraceTag(33568609U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get source web URL for deleting source file.");
						MultiGeoCopyRestApiClient multiGeoCopyRestApiClient = new MultiGeoCopyRestApiClient(new Uri(this.ExportObjectRootLevelUrl), new Uri(this.ImportSettings.SiteUrl), null, null);
						string text = string.Empty;
						XmlDocument xmlDocument = new XmlDocument();
						using (HttpWebResponse httpWebResponse = multiGeoCopyRestApiClient.SendRESTResquestGetWebRelativeURL(new Uri(this.ExportObjectRootLevelUrl)))
						{
							using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
							{
								string text2 = streamReader.ReadToEnd();
								xmlDocument.LoadXml(text2);
								XmlNode xmlNode = xmlDocument.GetElementsByTagName("d:Url")[0];
								text = xmlNode.InnerText;
								ULS.SendTraceTag(33568610U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get source web relative URL {0} from REST request.", new object[] { text });
								this.m_exportObjectWebUrl = text;
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(33568611U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Cross-Geo Move: Failed to get source web Url due to error {0}", new object[] { ex });
						throw;
					}
				}
				return this.m_exportObjectWebUrl;
			}
		}

		// Token: 0x17004D26 RID: 19750
		// (get) Token: 0x0600FA4B RID: 64075 RVA: 0x00623814 File Offset: 0x00621A14
		// (set) Token: 0x0600FA4C RID: 64076 RVA: 0x0062381C File Offset: 0x00621A1C
		internal SPUser CopyJobUser { get; set; }

		// Token: 0x0600FA4D RID: 64077 RVA: 0x00623825 File Offset: 0x00621A25
		public void DeserializeViewForms(bool useConstrainedXSDValidation)
		{
			this.m_deploymentContext.ViewForms.Deserialize(useConstrainedXSDValidation);
		}

		// Token: 0x0600FA4E RID: 64078 RVA: 0x00623838 File Offset: 0x00621A38
		public DeploymentObject ProcessObject(XmlReader xmlReader)
		{
			((ImportStreamingContext)this.m_serializer.DeploymentContext).XmlReader = xmlReader;
			return this.m_serializer.Deserialize(null);
		}

		// Token: 0x0600FA4F RID: 64079 RVA: 0x0062385C File Offset: 0x00621A5C
		public void GetParentWebIdAndListId(SPResourcePath objectPath, Type objectType, ref Guid guidWeb, ref Guid guidList)
		{
			string text = SPResourcePath.ToDecodedUrl(objectPath);
			if (!this.ParentWebIdToUrlMap.ContainsKey(text) || !this.ParentListIdToUrlMap.ContainsKey(text))
			{
				ObjectHelper objectHelper = base.GetObjectHelper(objectType);
				objectHelper.GetParentWebIdAndListId(text, ref guidWeb, ref guidList);
				if (!this.ParentWebIdToUrlMap.ContainsKey(text))
				{
					this.ParentWebIdToUrlMap.Add(text, guidWeb);
				}
				if (!this.ParentListIdToUrlMap.ContainsKey(text))
				{
					this.ParentListIdToUrlMap.Add(text, guidList);
					return;
				}
			}
			else
			{
				guidWeb = this.ParentWebIdToUrlMap[text];
				guidList = this.ParentListIdToUrlMap[text];
			}
		}

		// Token: 0x0600FA50 RID: 64080 RVA: 0x00623905 File Offset: 0x00621B05
		public SPWeb GetParentWeb(SPResourcePath objectUrl, Type objectType)
		{
			return this.GetParentWeb(SPResourcePath.GetDecodedUrlOrDefault(objectUrl), objectType);
		}

		// Token: 0x0600FA51 RID: 64081 RVA: 0x00623914 File Offset: 0x00621B14
		public SPWeb GetParentWeb(string objectUrl, Type objectType)
		{
			Guid guid;
			if (!this.ParentWebIdToUrlMap.ContainsKey(objectUrl))
			{
				ObjectHelper objectHelper = base.GetObjectHelper(objectType);
				guid = objectHelper.GetParentWebId(objectUrl);
				this.ParentWebIdToUrlMap.Add(objectUrl, guid);
			}
			else
			{
				guid = this.ParentWebIdToUrlMap[objectUrl];
			}
			SPWeb spweb = null;
			if (guid != Guid.Empty)
			{
				spweb = base.GetWeb(guid);
			}
			else
			{
				ULS.SendTraceTag(24417092U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "No valid web id is returned based on child object url [{0}]", new object[] { objectUrl });
			}
			return spweb;
		}

		// Token: 0x0600FA52 RID: 64082 RVA: 0x00623998 File Offset: 0x00621B98
		public void EnsureParentWebId(DeploymentObject deployObject)
		{
			if (this.ImportSettings.RetainObjectIdentity && deployObject.ParentWebId == Guid.Empty)
			{
				ObjectHelper objectHelper = base.GetObjectHelper(deployObject.ObjectType);
				deployObject.ParentWebId = objectHelper.GetParentWebId(deployObject.Id);
			}
		}

		// Token: 0x0600FA53 RID: 64083 RVA: 0x006239E4 File Offset: 0x00621BE4
		public void EnsureParentWebIdAndListId(DeploymentObject deployObject)
		{
			if (this.ImportSettings.RetainObjectIdentity && (deployObject.ParentWebId == Guid.Empty || deployObject.ParentId == Guid.Empty))
			{
				ObjectHelper objectHelper = base.GetObjectHelper(deployObject.ObjectType);
				if (deployObject.ParentWebId == Guid.Empty && deployObject.ParentId == Guid.Empty)
				{
					Guid empty = Guid.Empty;
					Guid empty2 = Guid.Empty;
					objectHelper.GetParentWebIdAndListId(deployObject.Id, ref empty, ref empty2);
					deployObject.ParentId = empty2;
					deployObject.ParentWebId = empty;
					return;
				}
				deployObject.ParentWebId = objectHelper.GetParentWebId(deployObject.Id);
			}
		}

		// Token: 0x0600FA54 RID: 64084 RVA: 0x00623A94 File Offset: 0x00621C94
		public SPList GetList(SPWeb parentWeb, string listTitle)
		{
			SPList splist = null;
			if (this.m_currentList != null && this.m_currentList.Title == listTitle && this.m_currentList.ParentWeb.ID == parentWeb.ID)
			{
				return this.m_currentList;
			}
			try
			{
				splist = parentWeb.Lists[listTitle];
			}
			catch (ArgumentException)
			{
				splist = null;
			}
			if (splist != null && base.CurrentWeb != null && base.CurrentWeb.ID == parentWeb.ID)
			{
				this.m_currentList = splist;
			}
			return splist;
		}

		// Token: 0x0600FA55 RID: 64085 RVA: 0x00623B34 File Offset: 0x00621D34
		public SPList GetList(SPWeb parentWeb, Guid listId)
		{
			return this.GetList(parentWeb, listId, false);
		}

		// Token: 0x0600FA56 RID: 64086 RVA: 0x00623B40 File Offset: 0x00621D40
		public SPList GetListAndCacheIfMissing(SPWeb parentWeb, Guid listId)
		{
			if (this.m_missingLists == null)
			{
				this.m_missingLists = new Dictionary<Guid, object>();
			}
			if (this.m_missingLists.ContainsKey(listId))
			{
				return null;
			}
			SPList list = this.GetList(parentWeb, listId, false);
			if (list == null)
			{
				this.m_missingLists.Add(listId, null);
			}
			return list;
		}

		// Token: 0x0600FA57 RID: 64087 RVA: 0x00623B90 File Offset: 0x00621D90
		public SPList GetList(SPWeb parentWeb, Guid listId, bool fetchMetaData)
		{
			SPList splist = null;
			if (this.m_currentList != null && this.m_currentList.ID == listId)
			{
				return this.m_currentList;
			}
			try
			{
				splist = parentWeb.Lists.GetList(listId, fetchMetaData);
			}
			catch (ArgumentException)
			{
			}
			catch (SPException)
			{
			}
			if (splist != null && base.CurrentWeb != null && base.CurrentWeb.ID == parentWeb.ID)
			{
				this.m_currentList = splist;
			}
			return splist;
		}

		// Token: 0x0600FA58 RID: 64088 RVA: 0x00623C20 File Offset: 0x00621E20
		[PoundPercentUnsafe(Message = "Use GetListFromFolderUrl(SPResourcePath, SPWeb) instead", ID = "6cc496b9-f204-4a3e-8bcd-ca7e962870d7")]
		public SPList GetListFromFolderUrl(string folderUrl, SPWeb parentWeb)
		{
			return this.GetListFromFolderUrl(SPResourcePath.FromLegacyUrl(folderUrl), parentWeb);
		}

		// Token: 0x0600FA59 RID: 64089 RVA: 0x00623C30 File Offset: 0x00621E30
		public SPList GetListFromFolderUrl(SPResourcePath folderPath, SPWeb parentWeb)
		{
			SPList splist = null;
			if (parentWeb == null)
			{
				parentWeb = this.GetParentWeb(folderPath, typeof(SPFolder));
			}
			if (parentWeb != null)
			{
				SPFolder folder = parentWeb.GetFolder(folderPath);
				Guid parentListId = folder.ParentListId;
				if (parentListId != Guid.Empty)
				{
					splist = this.GetList(parentWeb, parentListId);
				}
			}
			return splist;
		}

		// Token: 0x0600FA5A RID: 64090 RVA: 0x00623C7E File Offset: 0x00621E7E
		public void SetCurrentList(SPList list)
		{
			this.m_currentList = list;
		}

		// Token: 0x0600FA5B RID: 64091 RVA: 0x00623C87 File Offset: 0x00621E87
		public static bool IsUserInfoList(string serverRelativeUrl)
		{
			return serverRelativeUrl.EndsWith("/_catalogs/users");
		}

		// Token: 0x0600FA5C RID: 64092 RVA: 0x00623C94 File Offset: 0x00621E94
		public SPResourcePath CombineUrl(SPResourcePath parent, SPResourcePath child)
		{
			string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(parent);
			string decodedUrlOrDefault2 = SPResourcePath.GetDecodedUrlOrDefault(child);
			return SPResourcePath.FromDecodedUrl(this.CombineUrl(decodedUrlOrDefault, decodedUrlOrDefault2));
		}

		// Token: 0x0600FA5D RID: 64093 RVA: 0x00623CBC File Offset: 0x00621EBC
		public string CombineUrl(string parentUrl, string childUrl)
		{
			if (string.IsNullOrEmpty(childUrl))
			{
				return parentUrl;
			}
			if (string.IsNullOrEmpty(childUrl))
			{
				return childUrl;
			}
			if ((parentUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase) && !childUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase)) || (!parentUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase) && childUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase)))
			{
				return parentUrl + childUrl;
			}
			if (parentUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase) && childUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				return parentUrl + childUrl.Substring(1);
			}
			return parentUrl + "/" + childUrl;
		}

		// Token: 0x0600FA5E RID: 64094 RVA: 0x00623D53 File Offset: 0x00621F53
		public SPResourcePath ConvertToDestinationServerRelativeUrl(SPResourcePath sourceUrl)
		{
			return SPResourcePath.FromDecodedUrl(this.ConvertToDestinationServerRelativeUrl(SPResourcePath.GetDecodedUrlOrDefault(sourceUrl), null, null));
		}

		// Token: 0x0600FA5F RID: 64095 RVA: 0x00623D68 File Offset: 0x00621F68
		public string ConvertToDestinationServerRelativeUrl(string sourceUrl)
		{
			return this.ConvertToDestinationServerRelativeUrl(sourceUrl, null, null);
		}

		// Token: 0x0600FA60 RID: 64096 RVA: 0x00623D74 File Offset: 0x00621F74
		public string ConvertToDestinationServerRelativeUrl(string sourceUrl, SPWeb web, string sourceWebServerRelativeUrl)
		{
			if (sourceUrl.Length == 0)
			{
				sourceUrl = "/";
			}
			else if (sourceUrl.Length > 0 && sourceUrl[0] != '/')
			{
				sourceUrl = "/" + sourceUrl;
			}
			string text;
			string text2;
			if (web != null && sourceWebServerRelativeUrl != null && SPUtility.StsStartsWith(sourceUrl, sourceWebServerRelativeUrl))
			{
				text = SPUtility.ConvertToServiceRelUrl(sourceUrl, sourceWebServerRelativeUrl);
				text2 = web.ServerRelativeUrl;
			}
			else
			{
				string siteUrl = this.ExportSettings.SiteUrl;
				if (string.IsNullOrEmpty(siteUrl))
				{
					text = sourceUrl;
				}
				else
				{
					string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(siteUrl);
					string text3 = this.CombineUrl(serverRelUrlFromFullUrl, "/");
					string text4 = this.CombineUrl(sourceUrl, "/");
					if (!text4.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
					{
						return sourceUrl;
					}
					text = SPUtility.ConvertToServiceRelUrl(sourceUrl, serverRelUrlFromFullUrl);
				}
				text2 = base.Site.ServerRelativeUrl;
			}
			if (text.Length > 0)
			{
				if (!text2.EndsWith("/") && !text.StartsWith("/"))
				{
					text2 += '/';
				}
				text2 += text;
			}
			return text2;
		}

		// Token: 0x0600FA61 RID: 64097 RVA: 0x00623E6E File Offset: 0x0062206E
		public string GetTargetUrl(Guid objectId)
		{
			return SPResourcePath.GetDecodedUrlOrDefault(this.GetTargetPath(objectId));
		}

		// Token: 0x0600FA62 RID: 64098 RVA: 0x00623E7C File Offset: 0x0062207C
		public SPResourcePath GetTargetPath(Guid objectId)
		{
			string text = null;
			if (this.SourceIdToDestUrlMap.ContainsKey(objectId))
			{
				text = this.SourceIdToDestUrlMap[objectId];
			}
			return SPResourcePath.FromDecodedUrl(text);
		}

		// Token: 0x0600FA63 RID: 64099 RVA: 0x00623EAC File Offset: 0x006220AC
		public Guid GetTargetId(Guid objectId)
		{
			Guid guid = objectId;
			if (this.SourceIdMap.ContainsKey(objectId))
			{
				guid = this.SourceIdMap[objectId];
			}
			return guid;
		}

		// Token: 0x0600FA64 RID: 64100 RVA: 0x00623ED8 File Offset: 0x006220D8
		public int GetTargetListItemId(Guid targetListId, int sourceItemId)
		{
			int num = sourceItemId;
			Dictionary<int, int> dictionary;
			if (this.ListItemIdMap.TryGetValue(targetListId, out dictionary) && dictionary.ContainsKey(sourceItemId))
			{
				num = dictionary[sourceItemId];
			}
			return num;
		}

		// Token: 0x0600FA65 RID: 64101 RVA: 0x00623F0C File Offset: 0x0062210C
		public string GetTargetName(Guid objectId)
		{
			string text = null;
			if (this.RootObjectMap.ContainsKey(objectId) && this.RootObjectMap[objectId] != null)
			{
				text = this.RootObjectMap[objectId].TargetName;
			}
			return text;
		}

		// Token: 0x0600FA66 RID: 64102 RVA: 0x00623F4C File Offset: 0x0062214C
		public SPResourcePath GetTargetParentPath(Guid objectId, Guid parentId)
		{
			return SPResourcePath.FromDecodedUrl(this.GetTargetParentUrl(objectId, parentId));
		}

		// Token: 0x0600FA67 RID: 64103 RVA: 0x00623F6C File Offset: 0x0062216C
		public string GetTargetParentUrl(Guid objectId, Guid parentId)
		{
			string text = null;
			if (this.RootObjectMap != null && this.RootObjectMap.ContainsKey(objectId) && this.RootObjectMap[objectId] != null)
			{
				text = this.RootObjectMap[objectId].TargetParentUrl;
			}
			else if (parentId != Guid.Empty && this.SourceIdToDestUrlMap.ContainsKey(parentId))
			{
				text = this.SourceIdToDestUrlMap[parentId];
			}
			if (text != null && !text.EndsWith("/"))
			{
				text += "/";
			}
			return text;
		}

		// Token: 0x0600FA68 RID: 64104 RVA: 0x00623FF8 File Offset: 0x006221F8
		public void MapObjectId(Guid sourceId, Guid targetId)
		{
			if (this.SourceIdMap.ContainsKey(sourceId))
			{
				this.SourceIdMap[sourceId] = targetId;
				return;
			}
			this.SourceIdMap.Add(sourceId, targetId);
		}

		// Token: 0x0600FA69 RID: 64105 RVA: 0x00624023 File Offset: 0x00622223
		public void MapParentId(Guid sourceId, Guid targetParentId)
		{
			if (this.SourceIdToParentMap.ContainsKey(sourceId))
			{
				this.SourceIdToParentMap[sourceId] = targetParentId;
				return;
			}
			this.SourceIdToParentMap.Add(sourceId, targetParentId);
		}

		// Token: 0x0600FA6A RID: 64106 RVA: 0x0062404E File Offset: 0x0062224E
		public void MapObjectUrl(Guid sourceId, SPResourcePath targetUrl)
		{
			if (this.SourceIdToDestUrlMap.ContainsKey(sourceId))
			{
				this.SourceIdToDestUrlMap[sourceId] = SPResourcePath.GetDecodedUrlOrDefault(targetUrl);
				return;
			}
			this.SourceIdToDestUrlMap.Add(sourceId, SPResourcePath.GetDecodedUrlOrDefault(targetUrl));
		}

		// Token: 0x0600FA6B RID: 64107 RVA: 0x00624084 File Offset: 0x00622284
		public bool IgnoreObjectInRootWebOnlyList(SPWeb parentWeb, SerializationInfoHelper infoHelper, SPLoggerObject loggerObject, string listIdAttribute)
		{
			Guid empty = Guid.Empty;
			if (!infoHelper.Contains(listIdAttribute))
			{
				return false;
			}
			empty = new Guid(infoHelper.Info.GetString(listIdAttribute));
			if (base.RootWebOnlyList.ContainsKey(empty) && base.RootWebOnlyList[empty] && !parentWeb.IsRootWeb)
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, SPResource.GetString("SkippingImport", new object[0]));
				return true;
			}
			return false;
		}

		// Token: 0x0600FA6C RID: 64108 RVA: 0x00624100 File Offset: 0x00622300
		public bool CheckLookupListExists(Guid listId, Guid webId, ref Guid targetListId, ref Guid targetWebId)
		{
			if (this.LookupListNotFoundMap.ContainsKey(listId))
			{
				return false;
			}
			if (this.SourceIdMap.ContainsKey(listId))
			{
				targetListId = this.SourceIdMap[listId];
				targetWebId = this.SourceIdToParentMap[listId];
				return true;
			}
			SPResourcePath spresourcePath = null;
			if (base.LookupListMap.ContainsKey(listId))
			{
				DeploymentLookupList deploymentLookupList = base.LookupListMap[listId];
				spresourcePath = this.ConvertToDestinationServerRelativeUrl(SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ImportObjectManager.ImportObjectPathKillSwtich, "04/03/2016", "ImportObjectPathKillSwtich") ? SPResourcePath.FromDecodedUrl(deploymentLookupList.RootFolderUrl) : SPResourcePath.FromLegacyUrl(deploymentLookupList.RootFolderUrl));
			}
			if (this.ImportSettings.RetainObjectIdentity && !base.SystemObjectMap.ContainsKey(listId) && !base.SystemObjectMap.ContainsKey(webId))
			{
				SPWeb spweb = base.GetWeb(webId);
				if (spweb == null)
				{
					spweb = base.Site.RootWeb;
					webId = (targetWebId = spweb.ID);
				}
				if (spweb != null)
				{
					SPList list = this.GetList(spweb, listId);
					if (list != null)
					{
						targetListId = listId;
						this.MapObjectId(listId, listId);
						this.MapParentId(listId, webId);
						return true;
					}
				}
			}
			else
			{
				if (base.LookupListMap.ContainsKey(listId) && base.LookupListMap[listId].IncludedInPackage)
				{
					return false;
				}
				if (spresourcePath == null)
				{
					return false;
				}
				this.GetParentWebIdAndListId(spresourcePath, typeof(SPList), ref targetWebId, ref targetListId);
				if (targetListId != Guid.Empty && targetWebId != Guid.Empty)
				{
					return true;
				}
			}
			if (base.LookupListMap.ContainsKey(listId) && base.LookupListMap[listId].IncludedInPackage)
			{
				return false;
			}
			string @string = SPResource.GetString("LookupListNotFound", new object[] { SPResourcePath.ToDecodedUrl(spresourcePath) });
			SPImportObject spimportObject = new SPImportObject(listId, SPDeploymentObjectType.List, SPResourcePath.ToDecodedUrl(spresourcePath));
			this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, spimportObject, @string);
			if (this.ImportSettings.HaltOnWarning)
			{
				throw new SPException(@string);
			}
			this.LookupListNotFoundMap.Add(listId, null);
			return false;
		}

		// Token: 0x0600FA6D RID: 64109 RVA: 0x00624315 File Offset: 0x00622515
		internal static bool IsLookupField(SPField field)
		{
			return field.Type == SPFieldType.Lookup || field is SPFieldLookup;
		}

		// Token: 0x0600FA6E RID: 64110 RVA: 0x0062432C File Offset: 0x0062252C
		internal bool UpdateFieldSchema(XmlNode packageXml, SPField existingField)
		{
			bool flag = false;
			try
			{
				if (existingField.Fields.ReadOnly)
				{
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, string.Format(CultureInfo.InvariantCulture, "Cannot update field {0} because the field collection is read-only.", new object[] { existingField.InternalName }));
					return flag;
				}
				if (!ImportObjectManager.FieldSchemaEquals(packageXml, existingField))
				{
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, string.Format(CultureInfo.InvariantCulture, "Updating field {0}.", new object[] { existingField.InternalName }));
					if (existingField.Sealed && !SPBuiltInFieldId.Contains(existingField.Id) && !existingField.HasExternalDataSource)
					{
						existingField.Sealed = false;
					}
					ImportObjectManager.FixFormula(ref packageXml, existingField);
					existingField.SchemaXml = packageXml.OuterXml;
					flag = true;
				}
				if (existingField.CanToggleHidden)
				{
					XmlAttribute xmlAttribute = packageXml.Attributes["Hidden"];
					if (xmlAttribute != null)
					{
						bool flag2 = packageXml.Attributes["Hidden"].Value == "TRUE";
						if (flag2 != existingField.Hidden)
						{
							this.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, string.Format(CultureInfo.InvariantCulture, "Updating field {0} with Hidden : {1}.", new object[] { existingField.InternalName, flag2 }));
							existingField.Hidden = flag2;
							existingField.Update();
							flag = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
				if (this.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
			return flag;
		}

		// Token: 0x0600FA6F RID: 64111 RVA: 0x006244DC File Offset: 0x006226DC
		internal static void FixFormula(ref XmlNode packageXml, SPField existingField)
		{
			string text = string.Empty;
			XmlNode xmlNode = null;
			foreach (object obj in packageXml.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				if (xmlNode2.Name == "Formula")
				{
					xmlNode = xmlNode2;
					text = xmlNode2.InnerText;
					break;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				List<Guid> list = new List<Guid>();
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				string text2 = string.Empty;
				bool flag = false;
				if (!text.Contains("["))
				{
					text2 = SPField.ResolveFormulaFieldName(existingField.Fields.Web, text, null, null);
				}
				SPField.ParseFormula(existingField.Fields.Web, text2, list, list2, list3);
				for (int i = 0; i < list.Count; i++)
				{
					if (existingField.Fields.Contains(list[i]))
					{
						SPField spfield = existingField.Fields[list[i]];
						text2 = text2.Replace("[" + list3[i] + "]", "[" + spfield.Title + "]");
						flag = true;
					}
				}
				if (flag && text2 != text)
				{
					xmlNode.InnerText = text2;
				}
			}
		}

		// Token: 0x0600FA70 RID: 64112 RVA: 0x00624650 File Offset: 0x00622850
		internal static void RemoveLookupDefaultValue(ref string fieldsXml)
		{
			if (fieldsXml.IndexOf("<Default>", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<p>" + fieldsXml + "</p>");
			XmlElement documentElement = xmlDocument.DocumentElement;
			bool flag = false;
			XmlNodeList xmlNodeList = documentElement.FirstChild.SelectNodes("//Field");
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (ImportObjectManager.IsLookupField(xmlNode) && xmlNode.HasChildNodes)
				{
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						if (xmlNode2.NodeType == XmlNodeType.Element && xmlNode2.HasChildNodes && string.Equals(xmlNode2.Name, "Default", StringComparison.OrdinalIgnoreCase))
						{
							xmlNode.RemoveChild(xmlNode2);
							flag = true;
							break;
						}
					}
				}
			}
			if (flag)
			{
				fieldsXml = documentElement.InnerXml;
			}
		}

		// Token: 0x0600FA71 RID: 64113 RVA: 0x00624790 File Offset: 0x00622990
		internal static bool FieldSchemaEquals(XmlNode package, SPField existingField)
		{
			if (package == null)
			{
				throw new ArgumentNullException("package");
			}
			if (existingField == null)
			{
				throw new ArgumentNullException("existingField");
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(existingField.SchemaXmlWithResourceTokens)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode firstChild = xmlDocument.FirstChild;
			string text = null;
			XmlComparer.ListOfSpecialCases listOfSpecialCases = new XmlComparer.ListOfSpecialCases(StringComparison.OrdinalIgnoreCase);
			listOfSpecialCases.Add("Field", "Id", 0);
			listOfSpecialCases.Add("Field", "Version", 0);
			listOfSpecialCases.Add("Field", "Hidden", 0);
			listOfSpecialCases.Add("Field", "Sealed", 0);
			Dictionary<string, object> specialHandlingDictionary = listOfSpecialCases.GetSpecialHandlingDictionary();
			return XmlComparer.CompareNodeAttributes(package, firstChild, StringComparison.OrdinalIgnoreCase, specialHandlingDictionary, true, ref text) && XmlComparer.CompareChildren(package, firstChild, StringComparison.OrdinalIgnoreCase, null, ref text);
		}

		// Token: 0x0600FA72 RID: 64114 RVA: 0x00624894 File Offset: 0x00622A94
		internal static bool IsLookupField(XmlNode fieldNode)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "Type");
			if (string.IsNullOrEmpty(namedStringItem))
			{
				return false;
			}
			SPFieldType fieldType = SPField.GetFieldType(namedStringItem);
			return ImportObjectManager.IsLookupField(fieldType, fieldNode);
		}

		// Token: 0x0600FA73 RID: 64115 RVA: 0x006248C5 File Offset: 0x00622AC5
		internal static bool IsLookupField(SPFieldType fieldType, XmlNode fieldNode)
		{
			return fieldType == SPFieldType.Lookup || !string.IsNullOrEmpty(SPGlobal.GetNamedStringItem(fieldNode, "List"));
		}

		// Token: 0x0600FA74 RID: 64116 RVA: 0x006248E0 File Offset: 0x00622AE0
		public bool CheckLookupItemsExist(Guid lookupListId, bool isUserLookup, string userLogin, Guid targetLookupListId, ref string mvlVal)
		{
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(mvlVal);
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			bool flag = true;
			bool flag2 = true;
			foreach (SPFieldLookupValue spfieldLookupValue in spfieldLookupValueCollection)
			{
				int num = 0;
				bool flag3 = this.CheckLookupItemExists(spfieldLookupValue.LookupId, lookupListId, isUserLookup, userLogin, targetLookupListId, ref num);
				if (flag2)
				{
					stringBuilder.AppendFormat("{0};#", num);
					stringBuilder2.AppendFormat("{0};#", spfieldLookupValue.LookupId);
					flag2 = false;
				}
				else
				{
					stringBuilder.AppendFormat(";#{0};#", num);
					stringBuilder2.AppendFormat(";#{0};#", spfieldLookupValue.LookupId);
				}
				if (!flag3)
				{
					flag = false;
				}
			}
			if (flag)
			{
				mvlVal = stringBuilder.ToString();
			}
			else
			{
				mvlVal = stringBuilder2.ToString();
			}
			return flag;
		}

		// Token: 0x0600FA75 RID: 64117 RVA: 0x006249E0 File Offset: 0x00622BE0
		public bool CheckLookupItemExists(int lookupItemId, Guid lookupListId, bool isUserLookup, string userLogin, Guid targetLookupListId, ref int targetItemId)
		{
			if (isUserLookup)
			{
				targetItemId = 0;
				return true;
			}
			if (lookupListId == Guid.Empty)
			{
				targetItemId = lookupItemId;
				return true;
			}
			if (this.LookupListNotFoundMap.ContainsKey(lookupListId))
			{
				return false;
			}
			if (!base.LookupListMap.ContainsKey(lookupListId))
			{
				string text = string.Format("Lookup list {0} was not found in LookupListMap.xml", lookupListId.ToString());
				ULS.SendTraceTag(23700935U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text);
				throw new SPException(text);
			}
			DeploymentLookupList deploymentLookupList = base.LookupListMap[lookupListId];
			DeploymentLookupItem deploymentLookupItem = deploymentLookupList.Items[lookupItemId];
			if (this.LookupItemNotFoundMap.ContainsKey(deploymentLookupItem.DocId))
			{
				return false;
			}
			DeploymentLookupItem deploymentLookupItem2 = null;
			if (deploymentLookupItem.IncludedInPackage && this.SourceIdToLookupItemMap.TryGetValue(deploymentLookupItem.DocId, out deploymentLookupItem2))
			{
				if (targetLookupListId == deploymentLookupItem2.ListId)
				{
					targetItemId = deploymentLookupItem2.ItemId;
					return true;
				}
			}
			else if (!deploymentLookupItem.IncludedInPackage)
			{
				if (this.SourceIdToLookupItemMap.TryGetValue(deploymentLookupItem.DocId, out deploymentLookupItem2))
				{
					targetItemId = deploymentLookupItem2.ItemId;
					return true;
				}
				bool flag;
				if (this.ImportSettings.RetainObjectIdentity && !base.SystemObjectMap.ContainsKey(deploymentLookupItem.DocId))
				{
					bool flag2;
					flag = this.FindListItemInDatabase(targetLookupListId, deploymentLookupItem.DocId, out flag2, out targetItemId);
				}
				else
				{
					string text2 = this.ConvertToDestinationServerRelativeUrl(deploymentLookupItem.Url);
					bool flag2;
					flag = this.FindListItemInDatabase(targetLookupListId, text2, out flag2, out targetItemId);
				}
				if (flag)
				{
					DeploymentLookupItem deploymentLookupItem3 = new DeploymentLookupItem(targetItemId, targetLookupListId);
					deploymentLookupItem3.IncludedInPackage = false;
					this.SourceIdToLookupItemMap.Add(deploymentLookupItem.DocId, deploymentLookupItem3);
					return true;
				}
				this.LookupItemNotFoundMap.Add(deploymentLookupItem.DocId, null);
			}
			return false;
		}

		// Token: 0x0600FA76 RID: 64118 RVA: 0x00624B84 File Offset: 0x00622D84
		public void AddBrokenMvl(SPListItem listItem, string fieldName, Guid lookupListId, Guid uniqueId, bool isUserLookup, string userLogin, string strMvl)
		{
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(strMvl);
			Guid id = listItem.ParentList.ParentWeb.ID;
			Guid id2 = listItem.ParentList.ID;
			int id3 = listItem.ID;
			if (!isUserLookup)
			{
				ListItemMvl listItemMvl = new ListItemMvl(id, id2, id3, fieldName, lookupListId, 0, isUserLookup, strMvl);
				listItemMvl.InitDocIds(spfieldLookupValueCollection, base.LookupListMap);
				this.AddBrokenLookup(uniqueId, fieldName, listItemMvl);
			}
			foreach (SPFieldLookupValue spfieldLookupValue in spfieldLookupValueCollection)
			{
				ListItemLookup listItemLookup = new ListItemLookup(id, id2, id3, fieldName, lookupListId, spfieldLookupValue.LookupId, isUserLookup, userLogin);
				this.AddBrokenLookup(uniqueId, fieldName, listItemLookup);
			}
		}

		// Token: 0x0600FA77 RID: 64119 RVA: 0x00624C54 File Offset: 0x00622E54
		public void AddBrokenLookup(object parentId, string fieldName, DeploymentLookupField lookupInfo)
		{
			if (this.BrokenLookupMap.ContainsKey(parentId))
			{
				if (!this.BrokenLookupMap[parentId].ContainsKey(fieldName))
				{
					this.BrokenLookupMap[parentId].Add(fieldName, lookupInfo);
				}
			}
			else
			{
				Dictionary<string, DeploymentLookupField> dictionary = new Dictionary<string, DeploymentLookupField>();
				dictionary.Add(fieldName, lookupInfo);
				this.BrokenLookupMap.Add(parentId, dictionary);
			}
			ListItemMvl listItemMvl = lookupInfo as ListItemMvl;
			ListItemLookup listItemLookup = lookupInfo as ListItemLookup;
			if (listItemMvl != null)
			{
				return;
			}
			if (listItemLookup != null && !listItemLookup.IsUserLookup)
			{
				this.MapLookupItemToBrokenLookup((Guid)parentId, listItemLookup);
				return;
			}
			this.MapLookupListToBrokenLookup(parentId, lookupInfo);
		}

		// Token: 0x0600FA78 RID: 64120 RVA: 0x00624CE6 File Offset: 0x00622EE6
		public void AddToBeDeleted(DeploymentLookupField lookupInfo)
		{
			if (lookupInfo == null)
			{
				throw new ArgumentNullException("lookupInfo");
			}
			this.ToBeDeletedMap.Add(lookupInfo);
		}

		// Token: 0x0600FA79 RID: 64121 RVA: 0x00624D02 File Offset: 0x00622F02
		public void AddLastTimeModifiedLookup(ListModifiedTimeLookupField lookupField)
		{
			this.ModifiedTimeLookupList.Add(lookupField);
		}

		// Token: 0x0600FA7A RID: 64122 RVA: 0x00624D10 File Offset: 0x00622F10
		private void MapLookupListToBrokenLookup(object parentId, DeploymentLookupField lookupInfo)
		{
			if (this.LookupListToBrokenLookupMap.ContainsKey(lookupInfo.LookupListId))
			{
				this.LookupListToBrokenLookupMap[lookupInfo.LookupListId].Add(parentId);
				return;
			}
			List<object> list = new List<object>();
			list.Add(parentId);
			this.LookupListToBrokenLookupMap.Add(lookupInfo.LookupListId, list);
		}

		// Token: 0x0600FA7B RID: 64123 RVA: 0x00624D68 File Offset: 0x00622F68
		private void MapLookupItemToBrokenLookup(Guid parentId, ListItemLookup lookupInfo)
		{
			DeploymentLookupItem deploymentLookupItem = base.LookupListMap[lookupInfo.LookupListId].Items[lookupInfo.LookupItemId];
			lookupInfo.LookupDocId = deploymentLookupItem.DocId;
			if (this.LookupItemToBrokenLookupMap.ContainsKey(deploymentLookupItem.DocId))
			{
				this.LookupItemToBrokenLookupMap[deploymentLookupItem.DocId].Add(parentId);
				return;
			}
			List<object> list = new List<object>();
			list.Add(parentId);
			this.LookupItemToBrokenLookupMap.Add(deploymentLookupItem.DocId, list);
		}

		// Token: 0x0600FA7C RID: 64124 RVA: 0x00624DF8 File Offset: 0x00622FF8
		public void FixBrokenLookupsForList(Guid sourceLookupListId)
		{
			List<object> list = null;
			if (this.LookupListToBrokenLookupMap.TryGetValue(sourceLookupListId, out list))
			{
				foreach (object obj in list)
				{
					if (this.BrokenLookupMap.ContainsKey(obj))
					{
						this.FixBrokenLookupsForObject(sourceLookupListId, this.BrokenLookupMap[obj]);
					}
				}
			}
		}

		// Token: 0x0600FA7D RID: 64125 RVA: 0x00624E74 File Offset: 0x00623074
		public void FixBrokenLookupsForListItem(Guid sourceLookupItemId)
		{
			List<object> list = null;
			if (this.LookupItemToBrokenLookupMap.TryGetValue(sourceLookupItemId, out list))
			{
				foreach (object obj in list)
				{
					if (this.BrokenLookupMap.ContainsKey(obj))
					{
						this.FixBrokenLookupsForObject(sourceLookupItemId, this.BrokenLookupMap[obj]);
					}
				}
			}
		}

		// Token: 0x0600FA7E RID: 64126 RVA: 0x00624EF0 File Offset: 0x006230F0
		private void FixBrokenLookupsForObject(Guid sourceObjectId, Dictionary<string, DeploymentLookupField> brokenFieldMap)
		{
			SPImportContext.Current.FixingBrokenLookups = true;
			try
			{
				foreach (KeyValuePair<string, DeploymentLookupField> keyValuePair in brokenFieldMap)
				{
					if (keyValuePair.Value is ListItemLookup)
					{
						ListItemLookup listItemLookup = keyValuePair.Value as ListItemLookup;
						if ((listItemLookup != null && listItemLookup.LookupDocId == sourceObjectId) || keyValuePair.Value.LookupListId == sourceObjectId)
						{
							this.FixBrokenLookup(keyValuePair.Value);
						}
					}
					else if (keyValuePair.Value is ListLookupField)
					{
						ListLookupField listLookupField = keyValuePair.Value as ListLookupField;
						if (listLookupField != null && listLookupField.LookupListId == sourceObjectId)
						{
							this.FixBrokenLookup(keyValuePair.Value);
						}
					}
				}
			}
			finally
			{
				SPImportContext.Current.FixingBrokenLookups = false;
			}
		}

		// Token: 0x0600FA7F RID: 64127 RVA: 0x00624FEC File Offset: 0x006231EC
		private bool FixBrokenLookup(DeploymentLookupField brokenField)
		{
			if (brokenField != null && brokenField.IsFixed)
			{
				return brokenField.IsFixed;
			}
			try
			{
				ListLookupField listLookupField = brokenField as ListLookupField;
				if (listLookupField != null)
				{
					brokenField.IsFixed = this.FixBrokenLookupInList(listLookupField);
				}
				else
				{
					ContentTypeLookupField contentTypeLookupField = brokenField as ContentTypeLookupField;
					if (contentTypeLookupField != null)
					{
						brokenField.IsFixed = this.FixBrokenLookupInContentType(contentTypeLookupField);
					}
					else
					{
						FieldTemplateLookup fieldTemplateLookup = brokenField as FieldTemplateLookup;
						if (fieldTemplateLookup != null)
						{
							brokenField.IsFixed = this.FixBrokenLookupInFieldTemplate(fieldTemplateLookup);
						}
						else
						{
							ListItemMvl listItemMvl = brokenField as ListItemMvl;
							if (listItemMvl != null)
							{
								brokenField.IsFixed = this.FixBrokenMvlInListItem(listItemMvl);
							}
							else
							{
								ListItemLookup listItemLookup = brokenField as ListItemLookup;
								if (listItemLookup != null)
								{
									brokenField.IsFixed = this.FixBrokenLookupInListItem(listItemLookup);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
			}
			return brokenField.IsFixed;
		}

		// Token: 0x0600FA80 RID: 64128 RVA: 0x006250BC File Offset: 0x006232BC
		private bool FixBrokenLookupInList(ListLookupField brokenField)
		{
			SPWeb web = base.GetWeb(brokenField.WebId);
			SPList list = this.GetList(web, brokenField.ListId);
			if (this.SourceIdMap.ContainsKey(brokenField.LookupListId))
			{
				XmlNode xmlNode = this.FixLookupFieldSchema(brokenField.LookupListId, brokenField.FieldSchema);
				if (xmlNode == null)
				{
					return false;
				}
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(brokenField.FieldName, false);
				if (fieldByInternalName == null)
				{
					list.Fields.AddFieldAsXmlInternal(xmlNode.OuterXml, false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint);
				}
				else
				{
					this.UpdateFieldSchema(xmlNode, fieldByInternalName);
				}
			}
			return true;
		}

		// Token: 0x0600FA81 RID: 64129 RVA: 0x00625148 File Offset: 0x00623348
		private bool FixLastModifiedInList(ListModifiedTimeLookupField lookupField)
		{
			SPWeb web = base.GetWeb(lookupField.WebId);
			SPList list = this.GetList(web, lookupField.ListId);
			try
			{
				if (lookupField.LastTimeModified != null)
				{
					list.LastItemModifiedDate = lookupField.LastTimeModified.Value;
				}
				if (lookupField.LastTimeUserModified != null)
				{
					list.LastItemUserModifiedDate = lookupField.LastTimeUserModified.Value;
				}
				list.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2102621U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to update LastTimeModified for list " + lookupField.ListId + ex.StackTrace);
				return false;
			}
			return true;
		}

		// Token: 0x0600FA82 RID: 64130 RVA: 0x00625208 File Offset: 0x00623408
		private bool FixBrokenLookupInContentType(ContentTypeLookupField brokenField)
		{
			SPWeb web = base.GetWeb(brokenField.WebId);
			SPContentType spcontentType;
			if (brokenField.ListId == Guid.Empty)
			{
				spcontentType = web.AvailableContentTypes[brokenField.ContentTypeId];
			}
			else
			{
				SPList list = this.GetList(web, brokenField.ListId);
				spcontentType = list.ContentTypes[brokenField.ContentTypeId];
			}
			XmlNode xmlNode = this.FixLookupFieldSchema(brokenField.LookupListId, brokenField.FieldSchema);
			if (xmlNode == null)
			{
				return false;
			}
			SPFieldCollection spfieldCollection = ((spcontentType.List == null) ? spcontentType.Web.Fields : spcontentType.List.Fields);
			SPField fieldByInternalName = spfieldCollection.GetFieldByInternalName(brokenField.FieldName, false);
			if (fieldByInternalName == null)
			{
				if (spcontentType.List == null)
				{
					spfieldCollection.AddFieldAsXmlInternal(xmlNode.OuterXml, false, SPAddFieldOptions.Default, true, true);
				}
				else
				{
					spfieldCollection.AddFieldAsXml(xmlNode.OuterXml);
				}
			}
			else
			{
				this.UpdateFieldSchema(xmlNode, fieldByInternalName);
			}
			SPFieldLink spfieldLink = null;
			try
			{
				spfieldLink = spcontentType.FieldLinks[fieldByInternalName.Id];
			}
			catch (ArgumentException)
			{
			}
			if (spfieldLink == null)
			{
				spfieldLink = new SPFieldLink(fieldByInternalName);
				spcontentType.FieldLinks.Add(spfieldLink);
			}
			return true;
		}

		// Token: 0x0600FA83 RID: 64131 RVA: 0x00625334 File Offset: 0x00623534
		private bool FixBrokenLookupInFieldTemplate(FieldTemplateLookup brokenField)
		{
			SPWeb web = base.GetWeb(this.GetTargetId(brokenField.WebId));
			XmlNode xmlNode = this.FixLookupFieldSchema(brokenField.LookupListId, brokenField.FieldSchema);
			if (xmlNode == null)
			{
				return false;
			}
			SPField spfield = FieldTemplateSerializer.GetField(brokenField.FieldId, web);
			if (spfield == null && !this.ImportSettings.RetainObjectIdentity)
			{
				spfield = FieldTemplateSerializer.GetField(brokenField.FieldName, web);
			}
			try
			{
				if (spfield == null)
				{
					web.Fields.AddFieldAsXmlInternal(xmlNode.OuterXml, false, SPAddFieldOptions.Default, true, true);
				}
				else
				{
					this.UpdateFieldSchema(xmlNode, spfield);
				}
			}
			catch (Exception ex)
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
			}
			return true;
		}

		// Token: 0x0600FA84 RID: 64132 RVA: 0x006253E4 File Offset: 0x006235E4
		private bool FixBrokenLookupInListItem(ListItemLookup brokenField)
		{
			bool isUserLookup = brokenField.IsUserLookup;
			SPWeb web = base.GetWeb(brokenField.WebId);
			SPList list = this.GetList(web, brokenField.ListId);
			SPListItem splistItem = null;
			try
			{
				splistItem = list.GetItemById(brokenField.ItemId);
			}
			catch (ArgumentException)
			{
				return false;
			}
			if (splistItem == null || !this.SourceIdToLookupItemMap.ContainsKey(brokenField.LookupDocId))
			{
				return false;
			}
			DeploymentLookupItem deploymentLookupItem = this.SourceIdToLookupItemMap[brokenField.LookupDocId];
			SPFieldLookup spfieldLookup = splistItem.Fields.GetFieldByInternalName(brokenField.FieldName) as SPFieldLookup;
			Guid guid = Guid.Empty;
			try
			{
				guid = new Guid(spfieldLookup.LookupList);
			}
			catch
			{
			}
			if (guid == deploymentLookupItem.ListId)
			{
				splistItem[brokenField.FieldName] = deploymentLookupItem.ItemId;
				try
				{
					splistItem.SystemUpdate();
				}
				catch
				{
					return false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600FA85 RID: 64133 RVA: 0x006254EC File Offset: 0x006236EC
		private bool FixBrokenMvlInListItem(ListItemMvl brokenField)
		{
			bool isUserLookup = brokenField.IsUserLookup;
			SPWeb web = base.GetWeb(brokenField.WebId);
			SPList list = this.GetList(web, brokenField.ListId);
			SPListItem itemById = list.GetItemById(brokenField.ItemId);
			SPFieldLookup spfieldLookup = itemById.Fields.GetFieldByInternalName(brokenField.FieldName) as SPFieldLookup;
			bool flag = true;
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
			foreach (Guid guid in brokenField.DocIds)
			{
				if (!this.SourceIdToLookupItemMap.ContainsKey(guid))
				{
					flag = false;
					if (!this.IsFinalFixup)
					{
						break;
					}
				}
				else
				{
					DeploymentLookupItem deploymentLookupItem = this.SourceIdToLookupItemMap[guid];
					spfieldLookupValueCollection.Add(new SPFieldLookupValue(deploymentLookupItem.ItemId, string.Empty));
				}
			}
			if (flag || (this.IsFinalFixup && spfieldLookupValueCollection.Count > 0))
			{
				itemById[spfieldLookup.Id] = spfieldLookupValueCollection;
				try
				{
					itemById.SystemUpdate();
				}
				catch
				{
					return false;
				}
			}
			return flag || this.IsFinalFixup;
		}

		// Token: 0x0600FA86 RID: 64134 RVA: 0x0062561C File Offset: 0x0062381C
		public void FixBrokenListModifiedTime()
		{
			foreach (ListModifiedTimeLookupField listModifiedTimeLookupField in this.ModifiedTimeLookupList)
			{
				this.FixLastModifiedInList(listModifiedTimeLookupField);
			}
		}

		// Token: 0x0600FA87 RID: 64135 RVA: 0x00625670 File Offset: 0x00623870
		private XmlNode FixLookupFieldSchema(Guid lookupListId, XmlNode fieldNode)
		{
			if (!this.SourceIdMap.ContainsKey(lookupListId))
			{
				return null;
			}
			Guid guid = this.SourceIdMap[lookupListId];
			Guid guid2 = this.SourceIdToParentMap[lookupListId];
			ImportObjectManager.ReplaceListIdAndWebIdInFieldDefinition(fieldNode, guid, guid2);
			return fieldNode;
		}

		// Token: 0x0600FA88 RID: 64136 RVA: 0x006256B0 File Offset: 0x006238B0
		internal static void ReplaceListIdAndWebIdInFieldDefinition(XmlNode fieldNode, Guid targetListId, Guid targetWebId)
		{
			ImportObjectManager.ReplaceListIdAndWebIdInFieldDefinition(fieldNode, SPGlobal.GetNamedStringItem(fieldNode, "List"), targetListId, targetWebId);
		}

		// Token: 0x0600FA89 RID: 64137 RVA: 0x006256C8 File Offset: 0x006238C8
		internal static void ReplaceListIdAndWebIdInFieldDefinition(XmlNode fieldNode, string originalListIdStr, Guid targetListId, Guid targetWebId)
		{
			SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "List", (originalListIdStr != null && originalListIdStr.Contains("{")) ? targetListId.ToString("B") : targetListId.ToString());
			SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "WebId", targetWebId.ToString());
		}

		// Token: 0x0600FA8A RID: 64138 RVA: 0x00625734 File Offset: 0x00623934
		public void ImportWebStructure()
		{
			try
			{
				foreach (KeyValuePair<Guid, ImportObjectManager.WebStructureMapEntry> keyValuePair in this.WebStructureMap)
				{
					SPWeb web = base.GetWeb(keyValuePair.Key);
					bool flag = true;
					foreach (string text in keyValuePair.Value.XmlList)
					{
						web.Request.ImportNavigationXml(web.Url, text, flag);
						flag = false;
					}
					if (!web.IsRootWeb)
					{
						web.Navigation.UseShared = keyValuePair.Value.UseShared;
					}
				}
			}
			catch (SqlException ex)
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
				if (this.ImportSettings.HaltOnNonfatalError)
				{
					throw;
				}
			}
		}

		// Token: 0x0600FA8B RID: 64139 RVA: 0x00625844 File Offset: 0x00623A44
		public void FixBrokenLookups()
		{
			SPImportContext.Current.FixingBrokenLookups = true;
			try
			{
				foreach (KeyValuePair<object, Dictionary<string, DeploymentLookupField>> keyValuePair in this.BrokenLookupMap)
				{
					Dictionary<string, DeploymentLookupField> value = keyValuePair.Value;
					foreach (KeyValuePair<string, DeploymentLookupField> keyValuePair2 in value)
					{
						DeploymentLookupField value2 = keyValuePair2.Value;
						if (!value2.IsFixed)
						{
							ListItemLookup listItemLookup = value2 as ListItemLookup;
							ListItemMvl listItemMvl = value2 as ListItemMvl;
							if (listItemLookup == null && this.LookupListNotFoundMap.ContainsKey(value2.LookupListId))
							{
								string @string = SPResource.GetString("BrokenLookupListMissing", new object[] { value2.LookupListId.ToString() });
								this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, @string);
							}
							else if (listItemLookup != null && listItemMvl == null && this.LookupItemNotFoundMap.ContainsKey(listItemLookup.LookupDocId))
							{
								string string2 = SPResource.GetString("BrokenLookupListItemMissing", new object[]
								{
									listItemLookup.LookupItemId,
									value2.LookupListId.ToString()
								});
								this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string2);
							}
							else if (!this.FixBrokenLookup(value2))
							{
								string string3 = SPResource.GetString("BrokenLookupListGeneralError", new object[] { value2.LookupListId.ToString() });
								this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string3);
							}
						}
					}
				}
			}
			finally
			{
				SPImportContext.Current.FixingBrokenLookups = false;
			}
		}

		// Token: 0x0600FA8C RID: 64140 RVA: 0x00625A64 File Offset: 0x00623C64
		public void FixToBeDeletedLookups()
		{
			if (this.ToBeDeletedMap.Count == 0)
			{
				return;
			}
			this.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Deleting lookups.", new object[0]));
			try
			{
				this.ToBeDeletedMap.Reverse();
				this.FixToBeDeletedLookupsInternal(true);
				this.FixToBeDeletedLookupsInternal(false);
				this.m_FinalToBeDeletedPass = true;
				this.FixToBeDeletedLookupsInternal(false);
			}
			catch (Exception ex)
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, ex, false);
			}
		}

		// Token: 0x0600FA8D RID: 64141 RVA: 0x00625AF4 File Offset: 0x00623CF4
		private void FixToBeDeletedLookupsInternal(bool skipSiteObjects)
		{
			foreach (DeploymentLookupField deploymentLookupField in this.ToBeDeletedMap)
			{
				if ((!skipSiteObjects || !(deploymentLookupField.LookupListId == Guid.Empty) || !(deploymentLookupField.WebId == base.Site.RootWeb.ID)) && !deploymentLookupField.IsFixed)
				{
					ContentTypeLookupField contentTypeLookupField = deploymentLookupField as ContentTypeLookupField;
					if (contentTypeLookupField != null)
					{
						deploymentLookupField.IsFixed = this.FixDeletedContentType(contentTypeLookupField);
					}
					else
					{
						FieldTemplateLookup fieldTemplateLookup = deploymentLookupField as FieldTemplateLookup;
						if (fieldTemplateLookup != null)
						{
							deploymentLookupField.IsFixed = this.FixDeletedFieldTemplate(fieldTemplateLookup);
						}
					}
				}
			}
		}

		// Token: 0x0600FA8E RID: 64142 RVA: 0x00625BAC File Offset: 0x00623DAC
		private bool FixDeletedContentType(ContentTypeLookupField brokenField)
		{
			if (brokenField == null)
			{
				throw new ArgumentNullException("brokenField");
			}
			SPWeb web = base.GetWeb(brokenField.WebId);
			SPLoggerObject sploggerObject = null;
			SPContentTypeCollection spcontentTypeCollection;
			if (brokenField.ListId == Guid.Empty)
			{
				spcontentTypeCollection = web.ContentTypes;
				sploggerObject = new SPLoggerObject("ContentType", web.ServerRelativeUrl);
			}
			else
			{
				SPList list = this.GetList(web, brokenField.ListId);
				spcontentTypeCollection = list.ContentTypes;
				sploggerObject = new SPLoggerObject("ContentTypeList", list.RootFolder.ServerRelativeUrl);
			}
			try
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, sploggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting content type {0}.", new object[] { brokenField.FieldName }));
				spcontentTypeCollection.Delete(brokenField.ContentTypeId);
				return true;
			}
			catch (ArgumentException)
			{
			}
			catch (Exception ex)
			{
				if (this.m_FinalToBeDeletedPass)
				{
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, sploggerObject, ex, false);
				}
			}
			return false;
		}

		// Token: 0x0600FA8F RID: 64143 RVA: 0x00625CB8 File Offset: 0x00623EB8
		private bool FixDeletedFieldTemplate(FieldTemplateLookup tobeDeletedField)
		{
			if (tobeDeletedField == null)
			{
				throw new ArgumentNullException("tobeDeletedField");
			}
			SPWeb web = base.GetWeb(tobeDeletedField.WebId);
			SPLoggerObject sploggerObject = null;
			SPField field = FieldTemplateSerializer.GetField(tobeDeletedField.FieldId, web);
			try
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, sploggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting field {0}.", new object[] { tobeDeletedField.FieldName }));
				field.AllowDeletion = new bool?(true);
				field.Fields.Delete(field.InternalName);
				return true;
			}
			catch (Exception ex)
			{
				if (this.m_FinalToBeDeletedPass)
				{
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, sploggerObject, ex, false);
				}
			}
			return false;
		}

		// Token: 0x0600FA90 RID: 64144 RVA: 0x00625D7C File Offset: 0x00623F7C
		public bool FixLinkInFile(string fileUrl, Guid webId, bool useCachedWeb, string oldTargetUrl, string newTargetUrl)
		{
			string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(this.ExportSettings.SiteUrl);
			int num = this.ExportSettings.SiteUrl.LastIndexOf(serverRelUrlFromFullUrl, StringComparison.OrdinalIgnoreCase);
			string text;
			if (num >= 0)
			{
				text = this.ExportSettings.SiteUrl.Remove(num) + oldTargetUrl;
			}
			else
			{
				text = this.ExportSettings.SiteUrl + oldTargetUrl;
			}
			SPWeb web = base.GetWeb(webId, ref useCachedWeb);
			try
			{
				web.Request.PatchUrl(web.Url, web.GetWebRelativeUrlFromUrl(fileUrl), text, newTargetUrl, 2);
				web.Request.PatchUrl(web.Url, web.GetWebRelativeUrlFromUrl(fileUrl), oldTargetUrl, newTargetUrl, 2);
			}
			catch (UnauthorizedAccessException)
			{
				return false;
			}
			catch (ArgumentException ex)
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Debug, string.Format(CultureInfo.InvariantCulture, "FileUrl = [{0}], oldUrl = [{1}], newUrl = [{2}]", new object[] { fileUrl, oldTargetUrl, newTargetUrl }));
				return false;
			}
			finally
			{
				if (!useCachedWeb)
				{
					web.Close();
				}
			}
			return true;
		}

		// Token: 0x0600FA91 RID: 64145 RVA: 0x00625EBC File Offset: 0x006240BC
		public void AddBrokenLink(Guid fileId, string fileUrl, Guid webId, Guid targetFileId, string targetFileUrl)
		{
			DeploymentLinkInfo deploymentLinkInfo = new DeploymentLinkInfo(fileId, webId, fileUrl, targetFileId, targetFileUrl);
			if (this.BrokenLinkMap.ContainsKey(fileId))
			{
				if (!this.BrokenLinkMap[fileId].ContainsKey(targetFileId))
				{
					this.BrokenLinkMap[fileId].Add(targetFileId, deploymentLinkInfo);
				}
			}
			else
			{
				Dictionary<Guid, DeploymentLinkInfo> dictionary = new Dictionary<Guid, DeploymentLinkInfo>();
				dictionary.Add(targetFileId, deploymentLinkInfo);
				this.BrokenLinkMap.Add(fileId, dictionary);
			}
			if (this.TargetFileToBrokenLinkMap.ContainsKey(targetFileId))
			{
				if (!this.TargetFileToBrokenLinkMap[targetFileId].Contains(fileId))
				{
					this.TargetFileToBrokenLinkMap[targetFileId].Add(fileId);
					return;
				}
			}
			else
			{
				List<object> list = new List<object>();
				list.Add(fileId);
				this.TargetFileToBrokenLinkMap.Add(targetFileId, list);
			}
		}

		// Token: 0x0600FA92 RID: 64146 RVA: 0x00625F90 File Offset: 0x00624190
		[PoundPercentUnsafe(Message = "Make sure the url input is clean", ID = "e246fb73-3911-4469-b41e-1b55d4cea4ab")]
		public void FixBrokenLinksForFile(Guid targetFileId, string targetFileUrl)
		{
			List<object> list = null;
			if (this.TargetFileToBrokenLinkMap.TryGetValue(targetFileId, out list))
			{
				foreach (object obj in list)
				{
					Guid guid = (Guid)obj;
					if (this.BrokenLinkMap.ContainsKey(guid))
					{
						DeploymentLinkInfo deploymentLinkInfo = null;
						if (this.BrokenLinkMap[guid].TryGetValue(targetFileId, out deploymentLinkInfo))
						{
							string text = null;
							if (!deploymentLinkInfo.IsFixed)
							{
								if (!this.SourceIdToDestUrlMap.TryGetValue(targetFileId, out text))
								{
									text = this.ConvertToDestinationServerRelativeUrl(deploymentLinkInfo.TargetFileUrl);
								}
								deploymentLinkInfo.IsFixed = this.FixLinkInFile(deploymentLinkInfo.FileUrl, deploymentLinkInfo.WebId, false, deploymentLinkInfo.TargetFileUrl, text);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600FA93 RID: 64147 RVA: 0x00626064 File Offset: 0x00624264
		public void FixBrokenLinks()
		{
			foreach (KeyValuePair<Guid, Dictionary<Guid, DeploymentLinkInfo>> keyValuePair in this.BrokenLinkMap)
			{
				Dictionary<Guid, DeploymentLinkInfo> value = keyValuePair.Value;
				foreach (KeyValuePair<Guid, DeploymentLinkInfo> keyValuePair2 in value)
				{
					DeploymentLinkInfo value2 = keyValuePair2.Value;
					if (!value2.IsFixed)
					{
						string text = null;
						if (!this.SourceIdToDestUrlMap.TryGetValue(value2.TargetFileId, out text))
						{
							text = this.ConvertToDestinationServerRelativeUrl(value2.TargetFileUrl);
						}
						if (text != null)
						{
							if (value2.FileId != Guid.Empty && this.SourceIdToDestUrlMap.ContainsKey(value2.FileId))
							{
								value2.IsFixed = this.FixLinkInFile(this.SourceIdToDestUrlMap[value2.FileId], value2.WebId, false, value2.TargetFileUrl, text);
							}
							else
							{
								value2.IsFixed = this.FixLinkInFile(value2.FileUrl, value2.WebId, false, value2.TargetFileUrl, text);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600FA94 RID: 64148 RVA: 0x006261C8 File Offset: 0x006243C8
		public bool FindListItemInDatabase(Guid listId, Guid docId, out bool isDeleted, out int listItemId)
		{
			listItemId = 0;
			SqlSession sqlSession = base.SqlSession;
			using (SqlCommand commandToSearchListItemById = this.GetCommandToSearchListItemById())
			{
				commandToSearchListItemById.Parameters["@SiteId"].Value = base.Site.ID;
				commandToSearchListItemById.Parameters["@ListId"].Value = listId;
				commandToSearchListItemById.Parameters["@DocId"].Value = docId;
				sqlSession.ExecuteNonQuery(commandToSearchListItemById);
				isDeleted = (bool)commandToSearchListItemById.Parameters["@IsDeleted"].Value;
				if (!(commandToSearchListItemById.Parameters["@ListItemId"].Value is DBNull))
				{
					listItemId = (int)commandToSearchListItemById.Parameters["@ListItemId"].Value;
				}
			}
			return listItemId > 0;
		}

		// Token: 0x0600FA95 RID: 64149 RVA: 0x006262C4 File Offset: 0x006244C4
		public bool FindListItemInDatabase(Guid listId, string url, out bool isDeleted, out int listItemId)
		{
			listItemId = 0;
			SqlSession sqlSession = base.SqlSession;
			using (SqlCommand commandToSearchListItemByUrl = this.GetCommandToSearchListItemByUrl())
			{
				commandToSearchListItemByUrl.Parameters["@SiteId"].Value = base.Site.ID;
				commandToSearchListItemByUrl.Parameters["@ListId"].Value = listId;
				string text;
				string text2;
				Utility.SplitUrl(url, out text, out text2);
				commandToSearchListItemByUrl.Parameters["@DirName"].Value = text;
				commandToSearchListItemByUrl.Parameters["@LeafName"].Value = text2;
				sqlSession.ExecuteNonQuery(commandToSearchListItemByUrl);
				isDeleted = (bool)commandToSearchListItemByUrl.Parameters["@IsDeleted"].Value;
				if (!(commandToSearchListItemByUrl.Parameters["@ListItemId"].Value is DBNull))
				{
					listItemId = (int)commandToSearchListItemByUrl.Parameters["@ListItemId"].Value;
				}
			}
			return listItemId > 0;
		}

		// Token: 0x0600FA96 RID: 64150 RVA: 0x006263D8 File Offset: 0x006245D8
		public bool FindListItemAndReserveId(Guid listId, Guid origDocId, Guid webId, int originalListItemId, bool isListItem, bool deleteRecycleBinItems, ref SPResourcePath listItemUrl, out Guid destDocId, out bool isDeleted, out int listItemId, out bool isIdTaken)
		{
			listItemId = 0;
			destDocId = Guid.Empty;
			SqlSession sqlSession = base.SqlSession;
			bool flag2;
			using (SqlCommand commandToSearchListItemAndReserveId = this.GetCommandToSearchListItemAndReserveId())
			{
				commandToSearchListItemAndReserveId.Parameters["@SiteId"].Value = base.Site.ID;
				commandToSearchListItemAndReserveId.Parameters["@ListId"].Value = listId;
				if (this.ImportSettings.RetainObjectIdentity)
				{
					commandToSearchListItemAndReserveId.Parameters["@DocId"].Value = origDocId;
				}
				else if (isListItem)
				{
					commandToSearchListItemAndReserveId.Parameters["@DocId"].Value = DBNull.Value;
				}
				else
				{
					commandToSearchListItemAndReserveId.Parameters["@DocId"].Value = (SPResourcePath.IsNullOrEmpty(listItemUrl) ? origDocId : DBNull.Value);
				}
				commandToSearchListItemAndReserveId.Parameters["@WebId"].Value = webId;
				commandToSearchListItemAndReserveId.Parameters["@OriginalListItemId"].Value = originalListItemId;
				if (!SPResourcePath.IsNullOrEmpty(listItemUrl))
				{
					listItemUrl = SPUtility.ConvertToServiceRelUrl(listItemUrl, SPResourcePath.DirectorySeparator);
					commandToSearchListItemAndReserveId.Parameters["@ListItemUrl"].Value = listItemUrl.DecodedUrl;
				}
				else
				{
					commandToSearchListItemAndReserveId.Parameters["@ListItemUrl"].Value = DBNull.Value;
				}
				if (deleteRecycleBinItems)
				{
					commandToSearchListItemAndReserveId.Parameters["@DeleteRecycleBinItems"].Value = 1;
				}
				commandToSearchListItemAndReserveId.Parameters["@IsListItem"].Value = (isListItem ? 1 : 0);
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationRemoveItemFromRecycleBin3);
				if (flag && base.Site.ContentDatabase.SupportsGetListItemAndReserveIdV2WantFlags)
				{
					int num = 0;
					commandToSearchListItemAndReserveId.Parameters["@WantFlags"].Value = num;
				}
				sqlSession.ExecuteNonQuery(commandToSearchListItemAndReserveId);
				int num2 = (int)commandToSearchListItemAndReserveId.Parameters["@ReturnValue"].Value;
				isIdTaken = (bool)commandToSearchListItemAndReserveId.Parameters["@IsIdTaken"].Value;
				isDeleted = (bool)commandToSearchListItemAndReserveId.Parameters["@IsDeleted"].Value;
				if (!(commandToSearchListItemAndReserveId.Parameters["@ListItemId"].Value is DBNull))
				{
					listItemId = (int)commandToSearchListItemAndReserveId.Parameters["@ListItemId"].Value;
				}
				if (num2 > 0)
				{
					if (!(commandToSearchListItemAndReserveId.Parameters["@ListItemUrl"].Value is DBNull))
					{
						listItemUrl = SPResourcePath.FromDecodedUrl((string)commandToSearchListItemAndReserveId.Parameters["@ListItemUrl"].Value);
					}
					if (!(commandToSearchListItemAndReserveId.Parameters["@DocId"].Value is DBNull))
					{
						destDocId = (Guid)commandToSearchListItemAndReserveId.Parameters["@DocId"].Value;
					}
				}
				flag2 = num2 > 0;
			}
			return flag2;
		}

		// Token: 0x0600FA97 RID: 64151 RVA: 0x0062670C File Offset: 0x0062490C
		public bool FindListItemAndReserveId(Guid listId, Guid origDocId, Guid webId, int originalListItemId, bool isListItem, bool deleteRecycleBinItems, ref string listItemUrl, out Guid destDocId, out bool isDeleted, out int listItemId, out bool isIdTaken)
		{
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(listItemUrl);
			bool flag = this.FindListItemAndReserveId(listId, origDocId, webId, originalListItemId, isListItem, deleteRecycleBinItems, ref spresourcePath, out destDocId, out isDeleted, out listItemId, out isIdTaken);
			listItemUrl = SPResourcePath.GetDecodedUrlOrDefault(spresourcePath);
			return flag;
		}

		// Token: 0x0600FA98 RID: 64152 RVA: 0x00626748 File Offset: 0x00624948
		private SqlCommand GetCommandToSearchListItemById()
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "proc_DeplGetListItemByDocId ";
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters.Add(new SqlParameter("@ListItemId", SqlDbType.Int));
			sqlCommand.Parameters.Add(new SqlParameter("@IsDeleted", SqlDbType.Bit));
			sqlCommand.Parameters["@IsDeleted"].Direction = ParameterDirection.Output;
			sqlCommand.Parameters["@ListItemId"].Direction = ParameterDirection.Output;
			return sqlCommand;
		}

		// Token: 0x0600FA99 RID: 64153 RVA: 0x00626810 File Offset: 0x00624A10
		private SqlCommand GetCommandToSearchListItemByUrl()
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "proc_DeplGetListItemByUrl ";
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters.Add(new SqlParameter("@DirName", SqlDbType.NVarChar, SPGlobal.MAX_DIRNAME_LENGTH));
			sqlCommand.Parameters.Add(new SqlParameter("@LeafName", SqlDbType.NVarChar, SPGlobal.MAX_LEAFNAME_LENGTH));
			sqlCommand.Parameters.Add(new SqlParameter("@ListItemId", SqlDbType.Int));
			sqlCommand.Parameters.Add(new SqlParameter("@IsDeleted", SqlDbType.Bit));
			sqlCommand.Parameters["@IsDeleted"].Direction = ParameterDirection.Output;
			sqlCommand.Parameters["@ListItemId"].Direction = ParameterDirection.Output;
			return sqlCommand;
		}

		// Token: 0x0600FA9A RID: 64154 RVA: 0x006268FC File Offset: 0x00624AFC
		private SqlCommand GetCommandToSearchListItemAndReserveId()
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "proc_DeplGetListItemAndReserveId ";
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationRemoveItemFromRecycleBin3);
			bool supportsGetListItemAndReserveIdV2Sproc = base.Site.ContentDatabase.SupportsGetListItemAndReserveIdV2Sproc;
			if (flag && supportsGetListItemAndReserveIdV2Sproc)
			{
				sqlCommand.CommandText = "proc_DeplGetListItemAndReserveIdV2 ";
			}
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@DocId"].Direction = ParameterDirection.InputOutput;
			sqlCommand.Parameters.Add(new SqlParameter("@ListItemId", SqlDbType.Int));
			sqlCommand.Parameters["@ListItemId"].Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add(new SqlParameter("@IsDeleted", SqlDbType.Bit));
			sqlCommand.Parameters.Add(new SqlParameter("@IsListItem", SqlDbType.Bit));
			sqlCommand.Parameters["@IsDeleted"].Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add(new SqlParameter("@WebId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters.Add(new SqlParameter("@OriginalListItemId", SqlDbType.Int));
			sqlCommand.Parameters.Add(new SqlParameter("@IsIdTaken", SqlDbType.Bit));
			sqlCommand.Parameters["@IsIdTaken"].Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add(new SqlParameter("@ListItemUrl", SqlDbType.NVarChar, SPGlobal.MAX_FULL_URL_LENGTH));
			sqlCommand.Parameters["@ListItemUrl"].Direction = ParameterDirection.InputOutput;
			sqlCommand.Parameters.Add(new SqlParameter("@DeleteRecycleBinItems", SqlDbType.Bit));
			if (flag && base.Site.ContentDatabase.SupportsGetListItemAndReserveIdV2WantFlags)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@RequestGuid", SqlDbType.UniqueIdentifier));
				sqlCommand.Parameters["@RequestGuid"].Direction = ParameterDirection.InputOutput;
				sqlCommand.Parameters.Add(new SqlParameter("@WantFlags", SqlDbType.Int));
			}
			sqlCommand.Parameters.Add(new SqlParameter("@ReturnValue", SqlDbType.Int));
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			return sqlCommand;
		}

		// Token: 0x0600FA9B RID: 64155 RVA: 0x00626B4C File Offset: 0x00624D4C
		private bool EnsureUser(byte[] sid, string login, bool isRole, string display, string email, string notes, string mobilePhone, int flags, bool deleted, int idOld, out int idNew)
		{
			if (this.ImportSettings.UseSecurityMappingDirectly)
			{
				ULS.SendTraceTag(24995469U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Directly mapping security ids for user '{0}'", new object[] { login });
				idNew = idOld;
				return true;
			}
			bool flag = true;
			idNew = -1;
			if (SPClaimProviderOperations.IsDynamicClaim(new Uri(base.Site.Url), login))
			{
				ULS.SendTraceTag(24995470U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "User '{0}' is a dynamic claim", new object[] { login });
				flags = 256;
			}
			if (SecurityCheck.OnUserGroupImport(this.Context))
			{
				try
				{
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("UserImportExport", new object[]
					{
						SPResource.GetString("Importing", new object[0]),
						login
					}));
					base.Site.Request.EnsureUserExists(base.Site.Url, login, email, display, notes, mobilePhone, flags, isRole, false, true, ref sid, deleted, out idNew);
					goto IL_024F;
				}
				catch (Exception ex)
				{
					SPImportObject spimportObject = new SPImportObject();
					spimportObject.SourceUrl = login;
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, spimportObject, ex, false);
					if (this.ImportSettings.HaltOnWarning || DeploymentLogger.IsCatastrophicSystemError(ex))
					{
						throw;
					}
					flag = false;
					goto IL_024F;
				}
			}
			try
			{
				if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(SPUtility.GetProviderName(login)))
				{
					flag = SecurityObjectSerializer.ResolveUser(this.Context, base.Site.RootWeb, login, ref idNew);
					ULS.SendTraceTag(24995471U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Resolved user from login '{0}' to new id {1}", new object[] { login, idNew });
				}
				else
				{
					flag = SecurityObjectSerializer.ResolveUser(this.Context, base.Site.RootWeb, sid, ref idNew);
					ULS.SendTraceTag(24995472U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Resolved user from sid '{0}' to new id {1}", new object[] { sid, idNew });
				}
			}
			catch (Exception ex2)
			{
				flag = false;
				SPException ex3 = new SPException(SPResource.GetString("UserCouldNotBeFound", new object[] { login }), ex2);
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex3, false);
				if (this.ImportSettings.HaltOnWarning)
				{
					throw ex3;
				}
			}
			IL_024F:
			if (!flag)
			{
				ULS.SendTraceTag(24995473U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure user login '{0}' with sid {1}", new object[] { login, sid });
			}
			return flag;
		}

		// Token: 0x0600FA9C RID: 64156 RVA: 0x00626DF4 File Offset: 0x00624FF4
		private bool EnsureGroup(string name, string description, int owner, bool ownerIsUser, bool selfOwner, string requestToJoinLeaveEmailSetting, int flags, int[] members, int userid, out int idNew)
		{
			if (this.ImportSettings.UseSecurityMappingDirectly)
			{
				ULS.SendTraceTag(24995474U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Directly mapping security ids for group '{0}'", new object[] { name });
				idNew = userid;
				return true;
			}
			bool flag = true;
			idNew = -1;
			if (SecurityCheck.OnUserGroupImport(this.Context))
			{
				try
				{
					int num = -1;
					bool flag2 = false;
					if (!selfOwner)
					{
						ULS.SendTraceTag(24995475U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "The group is not an owner of itself");
						num = this.ConvertToDestUserId(owner, false, false, ref flag2);
						ownerIsUser = !flag2;
						if (num == -1)
						{
							ULS.SendTraceTag(24995476U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Failed to resolve group owner");
							if (!this.m_groupNotResolvedMap.Contains(userid))
							{
								this.m_groupNotResolvedMap.Add(userid);
							}
							bool flag3 = SecurityObjectSerializer.ResolveGroup(this.Context, base.Site.RootWeb, name, false, ref idNew);
							if (flag3)
							{
								ULS.SendTraceTag(24995477U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Group '{0}' already exists. Skipping owner update unless it can be resolved later", new object[] { name });
								return true;
							}
							if (this.IsFinalGroupFixup)
							{
								SPImportObject spimportObject = new SPImportObject();
								spimportObject.SourceUrl = name;
								this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, spimportObject, SPResource.GetString("GroupImportExport", new object[]
								{
									SPResource.GetString("Importing", new object[0]),
									name
								}));
								return false;
							}
							ULS.SendTraceTag(24995478U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Not yet in final group fixups");
							flag2 = true;
							ownerIsUser = false;
							selfOwner = true;
						}
					}
					idNew = base.Site.Request.AddGroup(base.Site.Url, name, description, num, ownerIsUser, 0UL, -1, true, selfOwner, false);
					ULS.SendTraceTag(24995479U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Mapping group '{0}' to new id {1}", new object[] { name, idNew });
					if (selfOwner)
					{
						ULS.SendTraceTag(24995480U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Updating owner id the group's new id {0}", new object[] { idNew });
						num = idNew;
					}
					base.Site.Request.UpdateGroup(base.Site.Url, idNew, name, description, num, ownerIsUser, num, null, null, null, 0, 0, string.Empty, requestToJoinLeaveEmailSetting, flags);
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupImportExport", new object[]
					{
						SPResource.GetString("Importing", new object[0]),
						name
					}));
					if (members != null)
					{
						ULS.SendTraceTag(24995481U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Importing '{0}' group members", new object[] { members.Length });
						for (int i = 0; i < members.Length; i++)
						{
							int[] array = new int[1];
							bool flag4 = this.ExportSettings.ExportMethod != SPExportMethodType.ExportChanges;
							array[0] = this.ConvertToDestUserId(members[i], false, flag4, ref flag2);
							if (array[0] == 1073741823)
							{
								this.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupMemberImportExport", new object[]
								{
									SPResource.GetString("Importing", new object[0]),
									base.Site.SystemAccount.Name
								}));
							}
							else if (array[0] != -1 && !flag2)
							{
								object obj = array;
								object obj2 = null;
								Guid empty = Guid.Empty;
								base.Site.Request.UpdateMembers(base.Site.Url, 0U, string.Empty, ref empty, idNew, num, ref obj2, ref obj, ref obj2, ref obj2, false, false);
								ImportObjectManager.ImportUser importUser = this.m_userGroupMap[array[0]] as ImportObjectManager.ImportUser;
								this.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupMemberImportExport", new object[]
								{
									SPResource.GetString("Importing", new object[0]),
									(importUser == null || string.IsNullOrEmpty(importUser.Login)) ? array[0].ToString(CultureInfo.InvariantCulture) : importUser.Login
								}));
							}
							else
							{
								ULS.SendTraceTag(24995482U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to resolve member with source id {0} because the user could not be found or the member is a group", new object[] { members[i] });
							}
						}
					}
					else
					{
						ULS.SendTraceTag(24995483U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "There are no group members to import");
					}
					goto IL_0537;
				}
				catch (Exception ex)
				{
					SPImportObject spimportObject2 = new SPImportObject();
					spimportObject2.SourceUrl = name;
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, spimportObject2, ex, false);
					if (this.ImportSettings.HaltOnWarning || DeploymentLogger.IsCatastrophicSystemError(ex))
					{
						throw;
					}
					flag = false;
					goto IL_0537;
				}
			}
			flag = SecurityObjectSerializer.ResolveGroup(this.Context, base.Site.RootWeb, name, ref idNew);
			ULS.SendTraceTag(24995484U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Resolving group '{0}' to new id {1}", new object[] { name, idNew });
			IL_0537:
			if (!flag)
			{
				ULS.SendTraceTag(24995485U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure group '{0}'", new object[] { name });
			}
			return flag;
		}

		// Token: 0x0600FA9D RID: 64157 RVA: 0x00627380 File Offset: 0x00625580
		internal bool AddUser(int id, byte[] sid, string login, bool isRole, bool isSiteAdmin, string display, string email, string notes, string mobilePhone, int flags, bool deleted, bool bResolve)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			CultureInfo cultureInfo;
			if (base.Site.RootWeb != null)
			{
				cultureInfo = new CultureInfo((int)base.Site.RootWeb.Language);
			}
			else
			{
				cultureInfo = CultureInfo.InvariantCulture;
			}
			if (id == 1073741823)
			{
				ULS.SendTraceTag(23888281U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Replacing input with default System Account on site id {0}", new object[] { base.Site.ID });
				display = SPResource.GetString(cultureInfo, "SystemAccount_DisplayName", new object[0]);
				login = "SHAREPOINT\\system";
				email = string.Empty;
				mobilePhone = string.Empty;
				isRole = false;
				isSiteAdmin = false;
				deleted = false;
				byte[] array = new byte[12];
				array[0] = 1;
				array[1] = 1;
				sid = array;
				flags = 0;
			}
			else if (id == 1073741822)
			{
				ULS.SendTraceTag(23888282U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Replacing input with default App Service Account on site id {0}", new object[] { base.Site.ID });
				display = SPResource.GetString("ApplicationUserAccount_DisplayName", new object[0]);
				new SPManagedCodeInterop().GetSharePointAppAccount(out login);
				email = string.Empty;
				mobilePhone = string.Empty;
				isRole = false;
				isSiteAdmin = false;
				deleted = false;
				sid = SPUtility.GetBinaryUserId(login);
				flags = 0;
			}
			int num = 0;
			if (this.m_userGroupMap.ContainsKey(id))
			{
				ULS.SendTraceTag(24995486U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Adding user with id {0}", new object[] { id });
				if (bResolve)
				{
					ImportObjectManager.ImportUser importUser = (ImportObjectManager.ImportUser)this.m_userGroupMap[id];
					if (importUser.Resolved == TriState.NA)
					{
						if (this.EnsureUser(sid, login, isRole, display, email, notes, mobilePhone, flags, deleted, id, out num))
						{
							ULS.SendTraceTag(24995487U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Ensured login '{0}' with source id {1} and new id {2}", new object[] { login, id, num });
							importUser.Resolved = TriState.True;
							importUser.DestId = num;
							importUser.Deleted = deleted;
							if (importUser.Deleted)
							{
								ULS.SendTraceTag(24995488U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "User '{0}' is deleted", new object[] { login });
								importUser.DisplayName = display;
								importUser.Email = email;
								importUser.Login = login;
								goto IL_06CA;
							}
							ULS.SendTraceTag(24995489U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Retreiving user '{0}' attributes from the SiteUsers", new object[] { login });
							try
							{
								SPUser byID = base.Site.RootWeb.SiteUsers.GetByID(num);
								importUser.DisplayName = byID.Name;
								importUser.Email = byID.EmailWithFallback;
								importUser.Login = byID.LoginName;
								if (isSiteAdmin && this.ImportSettings.IncludeSecurity == SPIncludeSecurity.All && this.Context.IsCurrentUserSiteAdmin)
								{
									ULS.SendTraceTag(24995490U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Marking user '{0}' as site admin", new object[] { login });
									byID.IsSiteAdmin = true;
									byID.Update();
								}
								goto IL_06CA;
							}
							catch (SPException)
							{
								ULS.SendTraceTag(24995491U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to retreive user '{0}' attributes from the SiteUsers; falling back to passed in values", new object[] { login });
								importUser.DisplayName = display;
								importUser.Email = email;
								importUser.Login = login;
								goto IL_06CA;
							}
						}
						ULS.SendTraceTag(24995520U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure user '{0}'", new object[] { login });
						importUser.Resolved = TriState.False;
					}
				}
				else
				{
					ULS.SendTraceTag(24995521U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Skipping user resolution with id {0} and login '{1}'", new object[] { id, login });
				}
			}
			else
			{
				ULS.SendTraceTag(24995522U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Updating user group map with user id {0} and login '{1}'", new object[] { id, login });
				ImportObjectManager.ImportUser importUser2 = new ImportObjectManager.ImportUser();
				importUser2.SrcId = id;
				if (bResolve)
				{
					ULS.SendTraceTag(24995523U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Resolving user id {0} with login '{1}'", new object[] { id, login });
					if (this.EnsureUser(sid, login, isRole, display, email, notes, mobilePhone, flags, deleted, id, out num))
					{
						ULS.SendTraceTag(24995524U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Ensured user '{0}' with new id {1}", new object[] { login, num });
						importUser2.Resolved = TriState.True;
						importUser2.DestId = num;
						importUser2.Deleted = deleted;
						if (importUser2.Deleted)
						{
							ULS.SendTraceTag(24995525U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "User '{0}' is marked as deleted", new object[] { login });
							importUser2.DisplayName = display;
							importUser2.Email = email;
							importUser2.Login = login;
							goto IL_06B7;
						}
						ULS.SendTraceTag(24995526U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Retreiving user '{0}' attributes from the SiteUsers", new object[] { login });
						try
						{
							SPUser byID2 = base.Site.RootWeb.SiteUsers.GetByID(num);
							importUser2.DisplayName = byID2.Name;
							importUser2.Email = byID2.EmailWithFallback;
							importUser2.Login = byID2.LoginName;
							if (isSiteAdmin && this.ImportSettings.IncludeSecurity == SPIncludeSecurity.All && this.Context.IsCurrentUserSiteAdmin)
							{
								ULS.SendTraceTag(24995527U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Marking user '{0}' as site admin", new object[] { login });
								byID2.IsSiteAdmin = true;
								byID2.Update();
							}
							goto IL_06B7;
						}
						catch (SPException)
						{
							ULS.SendTraceTag(24995528U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to retreive user '{0}' attributes from the SiteUsers; falling back to passed in values", new object[] { login });
							importUser2.DisplayName = display;
							importUser2.Email = email;
							importUser2.Login = login;
							goto IL_06B7;
						}
					}
					ULS.SendTraceTag(24995529U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure user '{0}'", new object[] { login });
					importUser2.Resolved = TriState.False;
				}
				else
				{
					ULS.SendTraceTag(24995530U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Skipping site user resolution and using passed in values as user attributes");
					importUser2.Sid = sid;
					importUser2.Login = login;
					importUser2.IsRole = isRole;
					importUser2.DisplayName = display;
					importUser2.Email = email;
					importUser2.Notes = notes;
					importUser2.MobilePhone = mobilePhone;
					importUser2.Flags = flags;
					importUser2.Deleted = deleted;
				}
				IL_06B7:
				this.m_userGroupMap.Add(id, importUser2);
			}
			IL_06CA:
			stopwatch.Stop();
			long num2 = (long)stopwatch.Elapsed.TotalMilliseconds;
			this.m_importSettings.Logger.Statistics.IncrementObjectStats(typeof(SPUser).Name, num2, true);
			this.m_importSettings.Logger.RealTimeLogger.LogJobProgress(this.m_importSettings.Logger.Statistics);
			ULS.SendTraceTag(24995531U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Adding a user took {0} milliseconds", new object[] { num2 });
			DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(this.m_importSettings);
			return true;
		}

		// Token: 0x0600FA9E RID: 64158 RVA: 0x00627B14 File Offset: 0x00625D14
		internal bool IsUserDeleted(string login)
		{
			foreach (object obj in this.m_userGroupMap)
			{
				ImportObjectManager.ImportUser importUser = ((DictionaryEntry)obj).Value as ImportObjectManager.ImportUser;
				if (importUser != null && string.Equals(importUser.Login, login, StringComparison.OrdinalIgnoreCase))
				{
					return importUser.Deleted;
				}
			}
			return false;
		}

		// Token: 0x0600FA9F RID: 64159 RVA: 0x00627B94 File Offset: 0x00625D94
		internal bool InvalidateGroup(string groupName)
		{
			foreach (object obj in this.m_userGroupMap)
			{
				ImportObjectManager.ImportGroup importGroup = ((DictionaryEntry)obj).Value as ImportObjectManager.ImportGroup;
				if (importGroup != null && string.Equals(importGroup.Name, groupName, StringComparison.OrdinalIgnoreCase))
				{
					importGroup.Resolved = TriState.NA;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600FAA0 RID: 64160 RVA: 0x00627C18 File Offset: 0x00625E18
		internal bool AddGroup(int id, string name, string description, int owner, bool ownerIsUser, string requestToJoinLeaveEmailSetting, int flags, int[] members, bool bResolve)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			bool flag = false;
			int num = 0;
			if (this.m_userGroupMap.ContainsKey(id))
			{
				ULS.SendTraceTag(24995532U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Adding group with id {0}", new object[] { id });
				if (bResolve)
				{
					ImportObjectManager.ImportGroup importGroup = (ImportObjectManager.ImportGroup)this.m_userGroupMap[id];
					if (importGroup.Resolved == TriState.NA || (this.IsFinalGroupFixup && this.m_groupNotResolvedMap.Contains(id)))
					{
						if (this.EnsureGroup(name, description, owner, ownerIsUser, flag, requestToJoinLeaveEmailSetting, flags, members, id, out num))
						{
							ULS.SendTraceTag(24995533U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Ensured group '{0}' with source id {1} and new id {2}", new object[] { name, id, num });
							importGroup.Resolved = TriState.True;
							importGroup.DestId = num;
							try
							{
								SPGroup byID = base.Site.RootWeb.SiteGroups.GetByID(num);
								importGroup.Name = byID.Name;
								importGroup.Description = byID.Description;
							}
							catch (SPException)
							{
								ULS.SendTraceTag(24995534U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to get group '{0}' from site groups; falling back to passed in values", new object[] { name });
								importGroup.Name = name;
								importGroup.Description = description;
							}
							if (this.IsFinalGroupFixup && this.m_groupNotResolvedMap.Contains(id))
							{
								ULS.SendTraceTag(24995535U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Group '{0}' has been resolved", new object[] { name });
								this.m_groupNotResolvedMap.Remove(id);
							}
						}
						else
						{
							ULS.SendTraceTag(24995536U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure group '{0}'", new object[] { name });
							importGroup.Resolved = TriState.False;
							importGroup.Name = name;
							importGroup.Description = description;
						}
					}
				}
				else
				{
					ULS.SendTraceTag(24995537U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Skipping group {0} resolution with id {1}", new object[] { name, id });
				}
			}
			else
			{
				ULS.SendTraceTag(24995538U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Updating user group map with group id {0} and name '{1}'", new object[] { id, name });
				ImportObjectManager.ImportGroup importGroup2 = new ImportObjectManager.ImportGroup();
				importGroup2.SrcId = id;
				if (id == owner)
				{
					ULS.SendTraceTag(24995539U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Group is self owning");
					ownerIsUser = false;
					flag = true;
				}
				if (bResolve)
				{
					if (this.EnsureGroup(name, description, owner, ownerIsUser, flag, requestToJoinLeaveEmailSetting, flags, members, id, out num))
					{
						ULS.SendTraceTag(24995540U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Ensured group '{0}' with new id {1}", new object[] { name, num });
						importGroup2.Resolved = TriState.True;
						importGroup2.DestId = num;
						ULS.SendTraceTag(24995541U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Retreiving group '{0}' attributes from the SiteGroups", new object[] { name });
						try
						{
							SPGroup byID2 = base.Site.RootWeb.SiteGroups.GetByID(num);
							importGroup2.Name = byID2.Name;
							importGroup2.Description = byID2.Description;
							goto IL_03F3;
						}
						catch (SPException)
						{
							ULS.SendTraceTag(24995542U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to retreive group '{0}' attributes from the SiteUsers; falling back to passed in values", new object[] { name });
							importGroup2.Name = name;
							importGroup2.Description = description;
							goto IL_03F3;
						}
					}
					ULS.SendTraceTag(24995543U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure group '{0}'", new object[] { name });
					importGroup2.Resolved = TriState.False;
					importGroup2.Name = name;
					importGroup2.Description = description;
				}
				else
				{
					ULS.SendTraceTag(24995544U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Skipping site group resolution");
				}
				IL_03F3:
				importGroup2.Members = members;
				importGroup2.Owner = owner;
				importGroup2.OwnerIsUser = ownerIsUser;
				importGroup2.SelfOwner = flag;
				importGroup2.RequestToJoinLeaveEmailSetting = requestToJoinLeaveEmailSetting;
				importGroup2.Flags = flags;
				this.m_userGroupMap.Add(id, importGroup2);
			}
			stopwatch.Stop();
			long num2 = (long)stopwatch.Elapsed.TotalMilliseconds;
			this.m_importSettings.Logger.Statistics.IncrementObjectStats(typeof(SPGroup).Name, num2, true);
			this.m_importSettings.Logger.RealTimeLogger.LogJobProgress(this.m_importSettings.Logger.Statistics);
			ULS.SendTraceTag(24995545U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Adding a group took {0} milliseconds", new object[] { num2 });
			DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(this.m_importSettings);
			return true;
		}

		// Token: 0x0600FAA1 RID: 64161 RVA: 0x0062811C File Offset: 0x0062631C
		internal int ConvertToDestUserId(int userid)
		{
			bool flag = false;
			return this.ConvertToDestUserId(userid, true, true, ref flag);
		}

		// Token: 0x0600FAA2 RID: 64162 RVA: 0x00628136 File Offset: 0x00626336
		internal int ConvertToDestUserId(int userid, bool bAllowFallback, ref bool bIsGroup)
		{
			return this.ConvertToDestUserId(userid, bAllowFallback, true, ref bIsGroup);
		}

		// Token: 0x0600FAA3 RID: 64163 RVA: 0x00628144 File Offset: 0x00626344
		internal int ConvertToDestUserId(int userid, bool bAllowFallback, bool logWarning, ref bool bIsGroup)
		{
			object obj = this.m_userGroupMap[userid];
			SPImportUserInfoDateTimeOption userInfoDateTime = this.m_importSettings.UserInfoDateTime;
			if (bAllowFallback)
			{
				if (userInfoDateTime == SPImportUserInfoDateTimeOption.None)
				{
					ULS.SendTraceTag(24995546U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Falling back to the current user id {0}", new object[] { this.Context.CurrentUserId });
					return this.Context.CurrentUserId;
				}
				if (userInfoDateTime == SPImportUserInfoDateTimeOption.ReplaceUserWithSystemAccount)
				{
					ULS.SendTraceTag(24995547U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Falling back to the system user id {0}", new object[] { 1073741823 });
					return 1073741823;
				}
			}
			if (userid == 1073741823)
			{
				ULS.SendTraceTag(24995548U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "This is the system account");
				return userid;
			}
			bIsGroup = false;
			if (obj != null && obj is ImportObjectManager.ImportUser)
			{
				int num = 0;
				ImportObjectManager.ImportUser importUser = (ImportObjectManager.ImportUser)obj;
				if (importUser.Resolved == TriState.NA)
				{
					ULS.SendTraceTag(24995549U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Attempting to resolve user '{0}' and source id {1}", new object[] { importUser.Login, importUser.SrcId });
					if (this.EnsureUser(importUser.Sid, importUser.Login, importUser.IsRole, importUser.DisplayName, importUser.Email, importUser.Notes, importUser.MobilePhone, importUser.Flags, importUser.Deleted, importUser.SrcId, out num))
					{
						importUser.Resolved = TriState.True;
						importUser.DestId = num;
						ULS.SendTraceTag(24995550U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Resolved user '{0}' to destination user id {1}", new object[] { importUser.Login, importUser.DestId });
					}
					else
					{
						importUser.Resolved = TriState.False;
						ULS.SendTraceTag(24995551U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to resolve user '{0}' to destination user id", new object[] { importUser.Login });
					}
				}
				if (importUser.Resolved == TriState.True)
				{
					ULS.SendTraceTag(24995552U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "User '{0}' has been resolved to destination user id {1}", new object[] { importUser.Login, importUser.DestId });
					return importUser.DestId;
				}
			}
			else if (obj != null && obj is ImportObjectManager.ImportGroup)
			{
				int num2 = 0;
				ImportObjectManager.ImportGroup importGroup = (ImportObjectManager.ImportGroup)obj;
				if (importGroup.Resolved == TriState.NA)
				{
					ULS.SendTraceTag(24995553U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Attempting to resolve group with name '{0}' and source id {1}", new object[] { importGroup.Name, importGroup.SrcId });
					if (this.EnsureGroup(importGroup.Name, importGroup.Description, importGroup.Owner, importGroup.OwnerIsUser, importGroup.SelfOwner, importGroup.RequestToJoinLeaveEmailSetting, importGroup.Flags, importGroup.Members, userid, out num2))
					{
						importGroup.Resolved = TriState.True;
						importGroup.DestId = num2;
						ULS.SendTraceTag(24995554U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Resolved group '{0}' to destination group id {1}", new object[] { importGroup.Name, importGroup.DestId });
					}
					else
					{
						importGroup.Resolved = TriState.False;
						ULS.SendTraceTag(24995555U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to resolve group '{0}' to destination user id", new object[] { importGroup.Name });
					}
				}
				if (importGroup.Resolved == TriState.True)
				{
					ULS.SendTraceTag(24995584U, ULSCat.msoulscat_WSS_Migration, this.GetLogLevelForUserGroupLogs(), "Group '{0}' has been resolved to destination group id {1}", new object[] { importGroup.Name, importGroup.DestId });
					bIsGroup = true;
					return importGroup.DestId;
				}
			}
			else
			{
				ULS.SendTraceTag(24995585U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to resolve id {0} to either a user or group", new object[] { userid });
				if (!this.m_userGroupNotFoundMap.Contains(userid))
				{
					this.m_userGroupNotFoundMap.Add(userid);
					if (logWarning)
					{
						string @string = SPResource.GetString("UserGroupFailedImportExport", new object[] { userid });
						this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, @string);
						if (this.ImportSettings.HaltOnWarning)
						{
							throw new SPException(@string);
						}
					}
				}
			}
			ULS.SendTraceTag(24995586U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to convert to destination user ID");
			return -1;
		}

		// Token: 0x0600FAA4 RID: 64164 RVA: 0x006285C8 File Offset: 0x006267C8
		internal string ResolveSingleUserId(string strUser)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			int num = int.Parse(strUser, CultureInfo.InvariantCulture);
			bool flag = false;
			int num2 = this.ConvertToDestUserId(num, false, ref flag);
			if (num2 != -1)
			{
				string text = " ";
				object obj = this.m_userGroupMap[num];
				if (obj != null && obj is ImportObjectManager.ImportUser)
				{
					text = (obj as ImportObjectManager.ImportUser).DisplayName;
				}
				else if (obj != null && obj is ImportObjectManager.ImportGroup)
				{
					text = (obj as ImportObjectManager.ImportGroup).Name;
				}
				stringBuilder.AppendFormat("{0};#{1}", num2, text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600FAA5 RID: 64165 RVA: 0x0062866C File Offset: 0x0062686C
		internal string ResolveMultipleUserId(string strMvl)
		{
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(strMvl);
			StringBuilder stringBuilder = new StringBuilder("");
			bool flag = true;
			bool flag2 = false;
			foreach (SPFieldLookupValue spfieldLookupValue in spfieldLookupValueCollection)
			{
				int lookupId = spfieldLookupValue.LookupId;
				int num = this.ConvertToDestUserId(lookupId, false, ref flag2);
				if (num != -1)
				{
					string text = " ";
					object obj = this.m_userGroupMap[lookupId];
					if (obj != null && obj is ImportObjectManager.ImportUser)
					{
						text = (obj as ImportObjectManager.ImportUser).DisplayName;
					}
					else if (obj != null && obj is ImportObjectManager.ImportGroup)
					{
						text = (obj as ImportObjectManager.ImportGroup).Name;
					}
					if (flag)
					{
						stringBuilder.AppendFormat("{0};#{1}", num, text);
						flag = false;
					}
					else
					{
						stringBuilder.AppendFormat(";#{0};#{1}", num, text);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600FAA6 RID: 64166 RVA: 0x0062877C File Offset: 0x0062697C
		internal bool ShouldImportAuthorEditorInfo()
		{
			return this.m_importSettings.UserInfoDateTime != SPImportUserInfoDateTimeOption.None;
		}

		// Token: 0x0600FAA7 RID: 64167 RVA: 0x0062878F File Offset: 0x0062698F
		public bool ShouldImportUser()
		{
			return this.m_importSettings.IncludeSecurity == SPIncludeSecurity.All || this.m_importSettings.UserInfoDateTime == SPImportUserInfoDateTimeOption.ImportAll;
		}

		// Token: 0x0600FAA8 RID: 64168 RVA: 0x006287AF File Offset: 0x006269AF
		public bool ShouldImportGroup()
		{
			return this.m_importSettings.IncludeSecurity == SPIncludeSecurity.All || this.m_importSettings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}

		// Token: 0x0600FAA9 RID: 64169 RVA: 0x006287CF File Offset: 0x006269CF
		public bool ShouldResolveUserObjectsNow()
		{
			return this.m_importSettings.IncludeSecurity == SPIncludeSecurity.All;
		}

		// Token: 0x0600FAAA RID: 64170 RVA: 0x006287DF File Offset: 0x006269DF
		public bool ShouldResolveGroupObjectsNow()
		{
			return this.m_importSettings.IncludeSecurity == SPIncludeSecurity.All || this.m_importSettings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}

		// Token: 0x0600FAAB RID: 64171 RVA: 0x00628800 File Offset: 0x00626A00
		public void AddRoleMap(SPWeb web, int ridSrc, int rid)
		{
			string text = web.ID.ToString() + ridSrc.ToString(CultureInfo.InvariantCulture);
			if (this.m_roleMap.ContainsKey(text))
			{
				this.m_roleMap.Remove(text);
			}
			this.m_roleMap.Add(text, rid);
		}

		// Token: 0x0600FAAC RID: 64172 RVA: 0x0062885C File Offset: 0x00626A5C
		public bool GetMappedRole(SPWeb web, int ridIn, out int ridOut)
		{
			string text = web.ID.ToString() + ridIn.ToString(CultureInfo.InvariantCulture);
			object obj = null;
			if (this.m_roleMap.ContainsKey(text))
			{
				obj = this.m_roleMap[text];
			}
			ridOut = -1;
			if (obj == null)
			{
				return false;
			}
			ridOut = (int)obj;
			return true;
		}

		// Token: 0x0600FAAD RID: 64173 RVA: 0x006288C4 File Offset: 0x00626AC4
		public SPUser GetUser(SerializationInfoHelper infoHelper, SPWeb web, string attributeName)
		{
			SPUser spuser = null;
			if (this.ShouldImportAuthorEditorInfo() && infoHelper.Contains(attributeName))
			{
				string @string = infoHelper.Info.GetString(attributeName);
				int num = Convert.ToInt32(@string, CultureInfo.InvariantCulture);
				spuser = this.GetUser(web, num);
			}
			return spuser;
		}

		// Token: 0x0600FAAE RID: 64174 RVA: 0x00628908 File Offset: 0x00626B08
		internal SPUser GetUser(SPWeb web, int userid)
		{
			SPUser spuser = null;
			if (this.ShouldImportAuthorEditorInfo())
			{
				int num = this.ConvertToDestUserId(userid);
				if (num != -1)
				{
					if (this.m_userGroupNotFoundMap.Contains(userid))
					{
						spuser = null;
					}
					else if (this.SiteUsersCache.ContainsKey(num))
					{
						spuser = this.SiteUsersCache[num];
					}
					else
					{
						try
						{
							spuser = web.SiteUsers.GetByID(num);
							this.SiteUsersCache.Add(num, spuser);
						}
						catch (SPException ex)
						{
							spuser = null;
							this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
							if (this.ImportSettings.HaltOnWarning || DeploymentLogger.IsCatastrophicSystemError(ex))
							{
								throw;
							}
							this.m_userGroupNotFoundMap.Add(userid);
						}
					}
				}
			}
			return spuser;
		}

		// Token: 0x0600FAAF RID: 64175 RVA: 0x006289C8 File Offset: 0x00626BC8
		internal ImportObjectManager.ImportUser GetImportUser(SerializationInfoHelper infoHelper, SPWeb web, string attributeName)
		{
			ImportObjectManager.ImportUser importUser = null;
			if (this.ShouldImportAuthorEditorInfo() && infoHelper.Contains(attributeName))
			{
				string @string = infoHelper.Info.GetString(attributeName);
				int num = Convert.ToInt32(@string, CultureInfo.InvariantCulture);
				importUser = this.GetImportUser(num);
			}
			return importUser;
		}

		// Token: 0x0600FAB0 RID: 64176 RVA: 0x00628A0C File Offset: 0x00626C0C
		internal ImportObjectManager.ImportUser GetImportUser(int sourceUserId)
		{
			ImportObjectManager.ImportUser importUser = null;
			int num = this.ConvertToDestUserId(sourceUserId);
			if (num != -1)
			{
				if (num == 1073741823)
				{
					importUser = new ImportObjectManager.ImportUser
					{
						Login = base.Site.SystemAccount.LoginName,
						DisplayName = base.Site.SystemAccount.Name,
						SrcId = 1073741823,
						DestId = 1073741823
					};
				}
				else if (this.m_userGroupMap.ContainsKey(sourceUserId))
				{
					importUser = (ImportObjectManager.ImportUser)this.m_userGroupMap[sourceUserId];
				}
				else
				{
					SPException ex = new SPException(SPResource.GetString("CannotFindUser", new object[0]));
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
					if (this.ImportSettings.HaltOnWarning)
					{
						throw ex;
					}
				}
			}
			return importUser;
		}

		// Token: 0x0600FAB1 RID: 64177 RVA: 0x00628AE3 File Offset: 0x00626CE3
		public void AddToPendingUniqueFields(SPField field)
		{
			this.m_pendingFieldUniqueUpdates.Add(field);
		}

		// Token: 0x0600FAB2 RID: 64178 RVA: 0x00628AF1 File Offset: 0x00626CF1
		public void AddToPendingRIFields(ImportObjectManager.FieldRIUpdate fldUpdate)
		{
			this.m_pendingFieldRIUpdates.Add(fldUpdate);
		}

		// Token: 0x0600FAB3 RID: 64179 RVA: 0x00628B00 File Offset: 0x00626D00
		public void ApplyPendingFieldUpdates()
		{
			foreach (SPField spfield in this.m_pendingFieldUniqueUpdates)
			{
				string text = spfield.Title;
				if (string.IsNullOrEmpty(text))
				{
					text = spfield.InternalName;
				}
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("PendingUniqueFieldUpdate", new object[]
				{
					text,
					spfield.ParentList.Title
				}));
				try
				{
					spfield.EnforceUniqueValues = true;
					spfield.Update();
				}
				catch (Exception ex)
				{
					SPImportObject spimportObject = new SPImportObject();
					spimportObject.SourceUrl = text;
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, spimportObject, ex, false);
					if (this.ImportSettings.HaltOnWarning)
					{
						throw;
					}
				}
			}
			foreach (ImportObjectManager.FieldRIUpdate fieldRIUpdate in this.m_pendingFieldRIUpdates)
			{
				SPFieldLookup spfieldLookup = null;
				try
				{
					spfieldLookup = fieldRIUpdate.Field;
				}
				catch
				{
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("SkippingRIUpdateParentListNotFound", new object[0]));
					continue;
				}
				string text2 = spfieldLookup.Title;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = spfieldLookup.InternalName;
				}
				string lookupList = spfieldLookup.LookupList;
				Guid empty = Guid.Empty;
				bool flag = true;
				if (!SPUtility.TryParseGuid(lookupList, out empty))
				{
					flag = false;
				}
				else
				{
					try
					{
						SPList splist = spfieldLookup.ParentList.ParentWeb.Lists[empty];
					}
					catch (ArgumentException)
					{
						flag = false;
					}
					catch (SPException)
					{
						flag = false;
					}
				}
				if (!flag)
				{
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("SkippingRIUpdateLookupListNotFound", new object[]
					{
						text2,
						spfieldLookup.ParentList.Title
					}));
				}
				else
				{
					this.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("PendingRIUpdate", new object[]
					{
						text2,
						spfieldLookup.ParentList.Title
					}));
					try
					{
						spfieldLookup.RelationshipDeleteBehavior = fieldRIUpdate.RelationshipDeleteBehavior;
						spfieldLookup.Update();
					}
					catch (Exception ex2)
					{
						SPImportObject spimportObject2 = new SPImportObject();
						spimportObject2.SourceUrl = text2;
						this.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, spimportObject2, ex2, false);
						if (this.ImportSettings.HaltOnWarning)
						{
							throw;
						}
					}
				}
			}
		}

		// Token: 0x0600FAB4 RID: 64180 RVA: 0x00628E28 File Offset: 0x00627028
		public void ResolveUsersAndGroups()
		{
			if (this.ShouldImportGroup() && SecurityCheck.OnUserGroupImport(this.m_serializer.DeploymentContext))
			{
				int num = -1;
				foreach (object obj in this.m_userGroupMap)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionaryEntry.Value is ImportObjectManager.ImportUser)
					{
						ImportObjectManager.ImportUser importUser = (ImportObjectManager.ImportUser)dictionaryEntry.Value;
						if (importUser.Resolved == TriState.NA)
						{
							if (this.EnsureUser(importUser.Sid, importUser.Login, importUser.IsRole, importUser.DisplayName, importUser.Email, importUser.Notes, importUser.MobilePhone, importUser.Flags, importUser.Deleted, importUser.SrcId, out num))
							{
								importUser.Resolved = TriState.True;
								importUser.DestId = num;
							}
							else
							{
								importUser.Resolved = TriState.False;
							}
						}
					}
					else
					{
						ImportObjectManager.ImportGroup importGroup = (ImportObjectManager.ImportGroup)dictionaryEntry.Value;
						if (importGroup.Resolved == TriState.NA)
						{
							if (this.EnsureGroup(importGroup.Name, importGroup.Description, importGroup.Owner, importGroup.OwnerIsUser, importGroup.SelfOwner, importGroup.RequestToJoinLeaveEmailSetting, importGroup.Flags, importGroup.Members, (int)dictionaryEntry.Key, out num))
							{
								importGroup.Resolved = TriState.True;
								importGroup.DestId = num;
							}
							else
							{
								importGroup.Resolved = TriState.False;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600FAB5 RID: 64181 RVA: 0x00628FB0 File Offset: 0x006271B0
		internal void FixBrokenRelatedItems()
		{
			foreach (ImportObjectManager.RelatedItemsItemInfo relatedItemsItemInfo in this.ItemsWithRelatedItems)
			{
				SPWeb web = base.GetWeb(relatedItemsItemInfo.WebId);
				SPList list = this.GetList(web, relatedItemsItemInfo.ListId);
				SPListItem itemById = list.GetItemById(relatedItemsItemInfo.ItemId);
				if (itemById.Fields.Contains(SPBuiltInFieldId.RelatedItems))
				{
					string text = itemById[SPBuiltInFieldId.RelatedItems] as string;
					List<SerializedRelatedItem> list2 = RelatedItemManager.DeserializeRelatedItems(text);
					if (list2 != null && list2.Count > 0)
					{
						foreach (SerializedRelatedItem serializedRelatedItem in list2)
						{
							Guid guid = Guid.Empty;
							Guid guid2;
							if (serializedRelatedItem.WebId != null && Guid.TryParse(serializedRelatedItem.WebId, out guid2))
							{
								guid = this.GetTargetId(guid2);
							}
							Guid guid3 = Guid.Empty;
							Guid guid4;
							if (serializedRelatedItem.ListId == null)
							{
								guid3 = list.ID;
							}
							else if (Guid.TryParse(serializedRelatedItem.ListId, out guid4))
							{
								guid3 = this.GetTargetId(guid4);
							}
							if (guid != Guid.Empty && serializedRelatedItem.WebId != guid.ToString() && serializedRelatedItem.ListId != guid3.ToString())
							{
								serializedRelatedItem.ListId = guid3.ToString();
								serializedRelatedItem.WebId = guid.ToString();
							}
							if (guid3 != Guid.Empty)
							{
								serializedRelatedItem.ItemId = this.GetTargetListItemId(guid3, serializedRelatedItem.ItemId);
							}
						}
						string text2 = RelatedItemManager.SerializeRelatedItems(list2);
						if (text2 != text)
						{
							bool flag = this.ImportSettings.MigrationType == SPMigrationType.Copy;
							itemById[SPBuiltInFieldId.RelatedItems] = text2;
							itemById.MigrationAddOrUpdate(false, false, Guid.Empty, true, true, flag);
						}
					}
				}
			}
		}

		// Token: 0x0600FAB6 RID: 64182 RVA: 0x006291F8 File Offset: 0x006273F8
		private ULSTraceLevel GetLogLevelForUserGroupLogs()
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableImportObjectManagerUserDebug))
			{
				return ULSTraceLevel.Medium;
			}
			return ULSTraceLevel.Verbose;
		}

		// Token: 0x04009AAB RID: 39595
		private static Guid ImportObjectPathKillSwtich = new Guid("9273e873-162a-46e2-bb6b-7e03331013ad");

		// Token: 0x04009AAC RID: 39596
		private SPImportSettings m_importSettings;

		// Token: 0x04009AAD RID: 39597
		private SPExportSettings m_exportSettings;

		// Token: 0x04009AAE RID: 39598
		private Dictionary<Guid, SPImportObject> m_rootObjectMap;

		// Token: 0x04009AAF RID: 39599
		private Dictionary<Guid, Guid> m_sourceIdMap;

		// Token: 0x04009AB0 RID: 39600
		private Dictionary<Guid, Guid> m_sourceIdToParentMap;

		// Token: 0x04009AB1 RID: 39601
		private Dictionary<Guid, string> m_sourceIdToDestUrlMap;

		// Token: 0x04009AB2 RID: 39602
		private Dictionary<string, Guid> m_parentWebIdToUrlMap;

		// Token: 0x04009AB3 RID: 39603
		private Dictionary<string, Guid> m_parentListIdToUrlMap;

		// Token: 0x04009AB4 RID: 39604
		private Dictionary<object, Dictionary<string, DeploymentLookupField>> m_brokenLookupMap;

		// Token: 0x04009AB5 RID: 39605
		private List<DeploymentLookupField> m_toBeDeletedMap;

		// Token: 0x04009AB6 RID: 39606
		private bool m_FinalToBeDeletedPass;

		// Token: 0x04009AB7 RID: 39607
		private Dictionary<Guid, List<object>> m_lookupListToBrokenLookupMap;

		// Token: 0x04009AB8 RID: 39608
		private Dictionary<Guid, object> m_lookupListNotFoundMap;

		// Token: 0x04009AB9 RID: 39609
		private Dictionary<Guid, DeploymentLookupItem> m_sourceIdToLookupItemMap;

		// Token: 0x04009ABA RID: 39610
		private Dictionary<Guid, List<object>> m_lookupItemToBrokenLookupMap;

		// Token: 0x04009ABB RID: 39611
		private Dictionary<Guid, object> m_lookupItemNotFoundMap;

		// Token: 0x04009ABC RID: 39612
		private Dictionary<Guid, Dictionary<Guid, DeploymentLinkInfo>> m_brokenLinkMap;

		// Token: 0x04009ABD RID: 39613
		private Dictionary<Guid, List<object>> m_targetFileToBrokenLinkMap;

		// Token: 0x04009ABE RID: 39614
		private ImportStreamingContext m_deploymentContext;

		// Token: 0x04009ABF RID: 39615
		private ObjectSerializer m_serializer;

		// Token: 0x04009AC0 RID: 39616
		private SPList m_currentList;

		// Token: 0x04009AC1 RID: 39617
		private Hashtable m_userGroupMap;

		// Token: 0x04009AC2 RID: 39618
		private List<int> m_userGroupNotFoundMap;

		// Token: 0x04009AC3 RID: 39619
		private List<int> m_groupNotResolvedMap;

		// Token: 0x04009AC4 RID: 39620
		private List<SPField> m_pendingFieldUniqueUpdates;

		// Token: 0x04009AC5 RID: 39621
		private List<ImportObjectManager.FieldRIUpdate> m_pendingFieldRIUpdates;

		// Token: 0x04009AC6 RID: 39622
		private Dictionary<string, int> m_roleMap;

		// Token: 0x04009AC7 RID: 39623
		private Dictionary<Guid, ImportObjectManager.WebStructureMapEntry> m_webStructureMap;

		// Token: 0x04009AC8 RID: 39624
		private Dictionary<Guid, object> m_missingLists;

		// Token: 0x04009AC9 RID: 39625
		private Dictionary<Guid, SerializationInfoHelper> m_fileInfoCache;

		// Token: 0x04009ACA RID: 39626
		private Dictionary<int, SPUser> m_siteUsersCache;

		// Token: 0x04009ACB RID: 39627
		private Dictionary<Guid, ArrayList> m_FileWebPartMap;

		// Token: 0x04009ACC RID: 39628
		private List<ListModifiedTimeLookupField> m_ListLastModifiedLookupList;

		// Token: 0x04009ACD RID: 39629
		private bool m_bFinalFixup;

		// Token: 0x04009ACE RID: 39630
		private bool m_bFinalGroupFixup;

		// Token: 0x04009ACF RID: 39631
		private Dictionary<Guid, string> m_listIdToRootFolderUrlMap;

		// Token: 0x04009AD0 RID: 39632
		private int m_defaultDictionarySize = 100;

		// Token: 0x04009AD1 RID: 39633
		private List<ImportObjectManager.RelatedItemsItemInfo> m_itemsWithRelatedItems;

		// Token: 0x04009AD2 RID: 39634
		private Dictionary<Guid, Dictionary<int, int>> m_listItemIdMap;

		// Token: 0x04009AD3 RID: 39635
		private string m_exportObjectRootLevelUrl = string.Empty;

		// Token: 0x04009AD4 RID: 39636
		private string m_exportObjectWebUrl;

		// Token: 0x04009AD5 RID: 39637
		private ImportObjectManager.RetryObjectDesc m_retryObjectDesc;

		// Token: 0x0200178E RID: 6030
		public class WebStructureMapEntry
		{
			// Token: 0x0600FAB8 RID: 64184 RVA: 0x0062921C File Offset: 0x0062741C
			public WebStructureMapEntry(bool useShared, XmlReader reader, ImportObjectManager objectManager)
			{
				this.UseShared = useShared;
				this.XmlList = new List<string>();
				this.m_objectManager = objectManager;
				this.SplitXmlIntoGroups(reader, 100);
			}

			// Token: 0x17004D27 RID: 19751
			// (get) Token: 0x0600FAB9 RID: 64185 RVA: 0x0062924D File Offset: 0x0062744D
			// (set) Token: 0x0600FABA RID: 64186 RVA: 0x00629255 File Offset: 0x00627455
			public bool UseShared
			{
				get
				{
					return this.m_useShared;
				}
				set
				{
					this.m_useShared = value;
				}
			}

			// Token: 0x17004D28 RID: 19752
			// (get) Token: 0x0600FABB RID: 64187 RVA: 0x0062925E File Offset: 0x0062745E
			// (set) Token: 0x0600FABC RID: 64188 RVA: 0x00629266 File Offset: 0x00627466
			public List<string> XmlList
			{
				get
				{
					return this.m_xmlList;
				}
				set
				{
					this.m_xmlList = value;
				}
			}

			// Token: 0x0600FABD RID: 64189 RVA: 0x00629270 File Offset: 0x00627470
			private void SplitXmlIntoGroups(XmlReader reader, int nodesPerGroup)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = reader.Depth + 1;
				int num2 = 1;
				int num3 = 0;
				int num4 = 0;
				bool flag = true;
				List<string> list = new List<string>();
				list.Add("-1");
				list.Add("0");
				while (reader.Read())
				{
					int num5 = reader.Depth - num;
					XmlNodeType nodeType = reader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType == XmlNodeType.EndElement)
						{
							if (reader.Name == "Structure")
							{
								break;
							}
							if (reader.Name == "Element")
							{
								if (num5 >= num2)
								{
									stringBuilder.Append("</" + reader.Name + ">");
									num3--;
								}
								else if (stringBuilder.Length > 0)
								{
									stringBuilder.Append("</Structure></Data>");
									this.XmlList.Add(stringBuilder.ToString());
									stringBuilder = new StringBuilder();
									flag = true;
								}
							}
							else
							{
								stringBuilder.Append("</" + reader.Name + ">");
							}
						}
					}
					else
					{
						string name = reader.Name;
						bool isEmptyElement = reader.IsEmptyElement;
						if (!(name == "Structure"))
						{
							if (name == "Element")
							{
								if (num4 >= nodesPerGroup && !flag)
								{
									for (int i = 1; i <= num3; i++)
									{
										stringBuilder.Append("</Element>");
									}
									stringBuilder.Append("</Structure></Data>");
									this.XmlList.Add(stringBuilder.ToString());
									stringBuilder = new StringBuilder();
									flag = true;
								}
								if (flag)
								{
									flag = false;
									num4 = 0;
									num2 = num5;
									num3 = 0;
									stringBuilder.Append("<Data><Structure Id=\"" + list[num2] + "\">");
								}
								num4++;
								if (!isEmptyElement)
								{
									num3++;
								}
							}
							stringBuilder.Append("<" + reader.Name);
							while (reader.MoveToNextAttribute())
							{
								if (reader.Name == "Id" && name == "Element")
								{
									if (list.Count > num5 + 1)
									{
										list.RemoveAt(num5 + 1);
										list.Insert(num5 + 1, reader.Value);
									}
									else
									{
										list.Add(reader.Value);
									}
								}
								if (reader.Name == "Url" && name == "Element" && !string.IsNullOrEmpty(reader.Value) && reader.Value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										" ",
										reader.Name,
										"=\"",
										this.m_objectManager.ConvertToDestinationServerRelativeUrl(reader.Value),
										"\""
									}));
								}
								else
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										" ",
										reader.Name,
										"=\"",
										SPHttpUtility.HtmlEncode(reader.Value),
										"\""
									}));
								}
							}
							stringBuilder.Append(isEmptyElement ? "/>" : ">");
						}
					}
				}
				reader.Read();
				reader.Read();
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("</Structure></Data>");
					this.XmlList.Add(stringBuilder.ToString());
				}
			}

			// Token: 0x04009AD8 RID: 39640
			private bool m_useShared = true;

			// Token: 0x04009AD9 RID: 39641
			private List<string> m_xmlList;

			// Token: 0x04009ADA RID: 39642
			private ImportObjectManager m_objectManager;
		}

		// Token: 0x0200178F RID: 6031
		[Flags]
		private enum procGetListItemAndReserveIdKillSwitchFlags
		{
			// Token: 0x04009ADC RID: 39644
			None = 0,
			// Token: 0x04009ADD RID: 39645
			KillDeleteItemsFromRecycleBin3UpdatedChange = 1
		}

		// Token: 0x02001790 RID: 6032
		internal class FieldRIUpdate
		{
			// Token: 0x17004D29 RID: 19753
			// (get) Token: 0x0600FABE RID: 64190 RVA: 0x006295EB File Offset: 0x006277EB
			internal SPList List
			{
				get
				{
					return this.m_list;
				}
			}

			// Token: 0x17004D2A RID: 19754
			// (get) Token: 0x0600FABF RID: 64191 RVA: 0x006295F4 File Offset: 0x006277F4
			internal SPFieldLookup Field
			{
				get
				{
					if (this.m_field == null)
					{
						if (this.m_list == null)
						{
							this.m_list = this.m_parentWeb.Lists[this.m_listId];
						}
						this.m_field = (SPFieldLookup)this.m_list.Fields[this.m_fieldId];
					}
					return this.m_field;
				}
			}

			// Token: 0x17004D2B RID: 19755
			// (get) Token: 0x0600FAC0 RID: 64192 RVA: 0x00629654 File Offset: 0x00627854
			internal SPRelationshipDeleteBehavior RelationshipDeleteBehavior
			{
				get
				{
					return this.m_relationshipDeleteBehavior;
				}
			}

			// Token: 0x0600FAC1 RID: 64193 RVA: 0x0062965C File Offset: 0x0062785C
			internal FieldRIUpdate(SPWeb parentWeb, SPList list, SPFieldLookup field, SPRelationshipDeleteBehavior relationshipDeleteBehavior)
			{
				this.FieldRIUpdateCore(parentWeb, list, list.ID, field, field.Id, relationshipDeleteBehavior);
			}

			// Token: 0x0600FAC2 RID: 64194 RVA: 0x0062967B File Offset: 0x0062787B
			internal FieldRIUpdate(SPWeb parentWeb, SPList list, Guid fieldId, SPRelationshipDeleteBehavior relationshipDeleteBehavior)
			{
				this.FieldRIUpdateCore(parentWeb, list, list.ID, null, fieldId, relationshipDeleteBehavior);
			}

			// Token: 0x0600FAC3 RID: 64195 RVA: 0x00629695 File Offset: 0x00627895
			internal FieldRIUpdate(SPWeb parentWeb, Guid listId, Guid fieldId, SPRelationshipDeleteBehavior relationshipDeleteBehavior)
			{
				this.FieldRIUpdateCore(parentWeb, null, listId, null, fieldId, relationshipDeleteBehavior);
			}

			// Token: 0x0600FAC4 RID: 64196 RVA: 0x006296AA File Offset: 0x006278AA
			private void FieldRIUpdateCore(SPWeb parentWeb, SPList list, Guid listId, SPFieldLookup field, Guid fieldId, SPRelationshipDeleteBehavior relationshipDeleteBehavior)
			{
				this.m_parentWeb = parentWeb;
				this.m_list = list;
				this.m_listId = listId;
				this.m_field = field;
				this.m_fieldId = fieldId;
				this.m_relationshipDeleteBehavior = relationshipDeleteBehavior;
			}

			// Token: 0x04009ADE RID: 39646
			private SPWeb m_parentWeb;

			// Token: 0x04009ADF RID: 39647
			private SPList m_list;

			// Token: 0x04009AE0 RID: 39648
			private SPFieldLookup m_field;

			// Token: 0x04009AE1 RID: 39649
			private Guid m_listId;

			// Token: 0x04009AE2 RID: 39650
			private Guid m_fieldId;

			// Token: 0x04009AE3 RID: 39651
			private SPRelationshipDeleteBehavior m_relationshipDeleteBehavior;
		}

		// Token: 0x02001791 RID: 6033
		private class RetryObjectDesc
		{
			// Token: 0x17004D2C RID: 19756
			// (get) Token: 0x0600FAC5 RID: 64197 RVA: 0x006296D9 File Offset: 0x006278D9
			// (set) Token: 0x0600FAC6 RID: 64198 RVA: 0x006296E1 File Offset: 0x006278E1
			internal int LastError { get; set; }

			// Token: 0x17004D2D RID: 19757
			// (get) Token: 0x0600FAC7 RID: 64199 RVA: 0x006296EA File Offset: 0x006278EA
			// (set) Token: 0x0600FAC8 RID: 64200 RVA: 0x006296F2 File Offset: 0x006278F2
			internal int RetryCount { get; set; }

			// Token: 0x0600FAC9 RID: 64201 RVA: 0x006296FB File Offset: 0x006278FB
			internal bool ShouldRetry()
			{
				return this.LastError != 0 && this.RetryCount < 3;
			}

			// Token: 0x04009AE4 RID: 39652
			private const int MaxRetry = 3;
		}

		// Token: 0x02001792 RID: 6034
		internal class ImportUser
		{
			// Token: 0x04009AE7 RID: 39655
			public TriState Resolved = TriState.NA;

			// Token: 0x04009AE8 RID: 39656
			public int SrcId = -1;

			// Token: 0x04009AE9 RID: 39657
			public int DestId = -1;

			// Token: 0x04009AEA RID: 39658
			public byte[] Sid;

			// Token: 0x04009AEB RID: 39659
			public string Login;

			// Token: 0x04009AEC RID: 39660
			public bool IsRole;

			// Token: 0x04009AED RID: 39661
			public string DisplayName;

			// Token: 0x04009AEE RID: 39662
			public string Email;

			// Token: 0x04009AEF RID: 39663
			public string Notes;

			// Token: 0x04009AF0 RID: 39664
			public string MobilePhone;

			// Token: 0x04009AF1 RID: 39665
			public int Flags;

			// Token: 0x04009AF2 RID: 39666
			public bool Deleted;
		}

		// Token: 0x02001793 RID: 6035
		internal class ImportGroup
		{
			// Token: 0x04009AF3 RID: 39667
			public TriState Resolved = TriState.NA;

			// Token: 0x04009AF4 RID: 39668
			public int SrcId = -1;

			// Token: 0x04009AF5 RID: 39669
			public int DestId = -1;

			// Token: 0x04009AF6 RID: 39670
			public int[] Members;

			// Token: 0x04009AF7 RID: 39671
			public string Name;

			// Token: 0x04009AF8 RID: 39672
			public string Description;

			// Token: 0x04009AF9 RID: 39673
			public int Owner = -1;

			// Token: 0x04009AFA RID: 39674
			public bool OwnerIsUser;

			// Token: 0x04009AFB RID: 39675
			public bool SelfOwner;

			// Token: 0x04009AFC RID: 39676
			public string RequestToJoinLeaveEmailSetting;

			// Token: 0x04009AFD RID: 39677
			public int Flags;
		}

		// Token: 0x02001794 RID: 6036
		public class RelatedItemsItemInfo
		{
			// Token: 0x17004D2E RID: 19758
			// (get) Token: 0x0600FACD RID: 64205 RVA: 0x00629759 File Offset: 0x00627959
			// (set) Token: 0x0600FACE RID: 64206 RVA: 0x00629761 File Offset: 0x00627961
			public Guid WebId { get; set; }

			// Token: 0x17004D2F RID: 19759
			// (get) Token: 0x0600FACF RID: 64207 RVA: 0x0062976A File Offset: 0x0062796A
			// (set) Token: 0x0600FAD0 RID: 64208 RVA: 0x00629772 File Offset: 0x00627972
			public Guid ListId { get; set; }

			// Token: 0x17004D30 RID: 19760
			// (get) Token: 0x0600FAD1 RID: 64209 RVA: 0x0062977B File Offset: 0x0062797B
			// (set) Token: 0x0600FAD2 RID: 64210 RVA: 0x00629783 File Offset: 0x00627983
			public int ItemId { get; set; }
		}
	}
}
