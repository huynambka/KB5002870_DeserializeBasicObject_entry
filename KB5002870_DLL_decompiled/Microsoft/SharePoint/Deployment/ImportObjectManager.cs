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

namespace Microsoft.SharePoint.Deployment;

internal class ImportObjectManager : ObjectManager
{
	public class WebStructureMapEntry
	{
		private bool m_useShared = true;

		private List<string> m_xmlList;

		private ImportObjectManager m_objectManager;

		public bool UseShared
		{
			get
			{
				return m_useShared;
			}
			set
			{
				m_useShared = value;
			}
		}

		public List<string> XmlList
		{
			get
			{
				return m_xmlList;
			}
			set
			{
				m_xmlList = value;
			}
		}

		public WebStructureMapEntry(bool useShared, XmlReader reader, ImportObjectManager objectManager)
		{
			UseShared = useShared;
			XmlList = new List<string>();
			m_objectManager = objectManager;
			SplitXmlIntoGroups(reader, 100);
		}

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
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
				{
					string name = reader.Name;
					bool isEmptyElement = reader.IsEmptyElement;
					if (name == "Structure")
					{
						continue;
					}
					if (name == "Element")
					{
						if (num4 >= nodesPerGroup && !flag)
						{
							for (int i = 1; i <= num3; i++)
							{
								stringBuilder.Append("</Element>");
							}
							stringBuilder.Append("</Structure></Data>");
							XmlList.Add(stringBuilder.ToString());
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
							stringBuilder.Append(" " + reader.Name + "=\"" + m_objectManager.ConvertToDestinationServerRelativeUrl(reader.Value) + "\"");
						}
						else
						{
							stringBuilder.Append(" " + reader.Name + "=\"" + SPHttpUtility.HtmlEncode(reader.Value) + "\"");
						}
					}
					stringBuilder.Append(isEmptyElement ? "/>" : ">");
					continue;
				}
				case XmlNodeType.EndElement:
					break;
				default:
					continue;
				}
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
						XmlList.Add(stringBuilder.ToString());
						stringBuilder = new StringBuilder();
						flag = true;
					}
				}
				else
				{
					stringBuilder.Append("</" + reader.Name + ">");
				}
			}
			reader.Read();
			reader.Read();
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("</Structure></Data>");
				XmlList.Add(stringBuilder.ToString());
			}
		}
	}

	[Flags]
	private enum procGetListItemAndReserveIdKillSwitchFlags
	{
		None = 0,
		KillDeleteItemsFromRecycleBin3UpdatedChange = 1
	}

	internal class FieldRIUpdate
	{
		private SPWeb m_parentWeb;

		private SPList m_list;

		private SPFieldLookup m_field;

		private Guid m_listId;

		private Guid m_fieldId;

		private SPRelationshipDeleteBehavior m_relationshipDeleteBehavior;

		internal SPList List => m_list;

		internal SPFieldLookup Field
		{
			get
			{
				if (m_field == null)
				{
					if (m_list == null)
					{
						m_list = m_parentWeb.Lists[m_listId];
					}
					m_field = (SPFieldLookup)m_list.Fields[m_fieldId];
				}
				return m_field;
			}
		}

		internal SPRelationshipDeleteBehavior RelationshipDeleteBehavior => m_relationshipDeleteBehavior;

		internal FieldRIUpdate(SPWeb parentWeb, SPList list, SPFieldLookup field, SPRelationshipDeleteBehavior relationshipDeleteBehavior)
		{
			FieldRIUpdateCore(parentWeb, list, list.ID, field, field.Id, relationshipDeleteBehavior);
		}

		internal FieldRIUpdate(SPWeb parentWeb, SPList list, Guid fieldId, SPRelationshipDeleteBehavior relationshipDeleteBehavior)
		{
			FieldRIUpdateCore(parentWeb, list, list.ID, null, fieldId, relationshipDeleteBehavior);
		}

		internal FieldRIUpdate(SPWeb parentWeb, Guid listId, Guid fieldId, SPRelationshipDeleteBehavior relationshipDeleteBehavior)
		{
			FieldRIUpdateCore(parentWeb, null, listId, null, fieldId, relationshipDeleteBehavior);
		}

		private void FieldRIUpdateCore(SPWeb parentWeb, SPList list, Guid listId, SPFieldLookup field, Guid fieldId, SPRelationshipDeleteBehavior relationshipDeleteBehavior)
		{
			m_parentWeb = parentWeb;
			m_list = list;
			m_listId = listId;
			m_field = field;
			m_fieldId = fieldId;
			m_relationshipDeleteBehavior = relationshipDeleteBehavior;
		}
	}

	private class RetryObjectDesc
	{
		private const int MaxRetry = 3;

		internal int LastError { get; set; }

		internal int RetryCount { get; set; }

		internal bool ShouldRetry()
		{
			if (LastError == 0)
			{
				return false;
			}
			return RetryCount < 3;
		}
	}

	internal class ImportUser
	{
		public TriState Resolved = TriState.NA;

		public int SrcId = -1;

		public int DestId = -1;

		public byte[] Sid;

		public string Login;

		public bool IsRole;

		public string DisplayName;

		public string Email;

		public string Notes;

		public string MobilePhone;

		public int Flags;

		public bool Deleted;
	}

	internal class ImportGroup
	{
		public TriState Resolved = TriState.NA;

		public int SrcId = -1;

		public int DestId = -1;

		public int[] Members;

		public string Name;

		public string Description;

		public int Owner = -1;

		public bool OwnerIsUser;

		public bool SelfOwner;

		public string RequestToJoinLeaveEmailSetting;

		public int Flags;
	}

	public class RelatedItemsItemInfo
	{
		public Guid WebId { get; set; }

		public Guid ListId { get; set; }

		public int ItemId { get; set; }
	}

	private static Guid ImportObjectPathKillSwtich = new Guid("9273e873-162a-46e2-bb6b-7e03331013ad");

	private SPImportSettings m_importSettings;

	private SPExportSettings m_exportSettings;

	private Dictionary<Guid, SPImportObject> m_rootObjectMap;

	private Dictionary<Guid, Guid> m_sourceIdMap;

	private Dictionary<Guid, Guid> m_sourceIdToParentMap;

	private Dictionary<Guid, string> m_sourceIdToDestUrlMap;

	private Dictionary<string, Guid> m_parentWebIdToUrlMap;

	private Dictionary<string, Guid> m_parentListIdToUrlMap;

	private Dictionary<object, Dictionary<string, DeploymentLookupField>> m_brokenLookupMap;

	private List<DeploymentLookupField> m_toBeDeletedMap;

	private bool m_FinalToBeDeletedPass;

	private Dictionary<Guid, List<object>> m_lookupListToBrokenLookupMap;

	private Dictionary<Guid, object> m_lookupListNotFoundMap;

	private Dictionary<Guid, DeploymentLookupItem> m_sourceIdToLookupItemMap;

	private Dictionary<Guid, List<object>> m_lookupItemToBrokenLookupMap;

	private Dictionary<Guid, object> m_lookupItemNotFoundMap;

	private Dictionary<Guid, Dictionary<Guid, DeploymentLinkInfo>> m_brokenLinkMap;

	private Dictionary<Guid, List<object>> m_targetFileToBrokenLinkMap;

	private ImportStreamingContext m_deploymentContext;

	private ObjectSerializer m_serializer;

	private SPList m_currentList;

	private Hashtable m_userGroupMap;

	private List<int> m_userGroupNotFoundMap;

	private List<int> m_groupNotResolvedMap;

	private List<SPField> m_pendingFieldUniqueUpdates;

	private List<FieldRIUpdate> m_pendingFieldRIUpdates;

	private Dictionary<string, int> m_roleMap;

	private Dictionary<Guid, WebStructureMapEntry> m_webStructureMap;

	private Dictionary<Guid, object> m_missingLists;

	private Dictionary<Guid, SerializationInfoHelper> m_fileInfoCache;

	private Dictionary<int, SPUser> m_siteUsersCache;

	private Dictionary<Guid, ArrayList> m_FileWebPartMap;

	private List<ListModifiedTimeLookupField> m_ListLastModifiedLookupList;

	private bool m_bFinalFixup;

	private bool m_bFinalGroupFixup;

	private Dictionary<Guid, string> m_listIdToRootFolderUrlMap;

	private int m_defaultDictionarySize = 100;

	private List<RelatedItemsItemInfo> m_itemsWithRelatedItems;

	private Dictionary<Guid, Dictionary<int, int>> m_listItemIdMap;

	private string m_exportObjectRootLevelUrl = string.Empty;

	private string m_exportObjectWebUrl;

	private RetryObjectDesc m_retryObjectDesc;

	public SPExportSettings ExportSettings
	{
		get
		{
			return m_exportSettings;
		}
		set
		{
			m_exportSettings = value;
		}
	}

	public SPImportSettings ImportSettings => m_importSettings;

	public ImportStreamingContext Context => m_deploymentContext;

	internal int DefaultDictionarySize
	{
		get
		{
			return m_defaultDictionarySize;
		}
		set
		{
			if (value >= 1)
			{
				m_defaultDictionarySize = value;
			}
		}
	}

	public Dictionary<Guid, SPImportObject> RootObjectMap
	{
		get
		{
			if (m_rootObjectMap == null)
			{
				m_rootObjectMap = new Dictionary<Guid, SPImportObject>();
			}
			return m_rootObjectMap;
		}
	}

	public Dictionary<object, Dictionary<string, DeploymentLookupField>> BrokenLookupMap
	{
		get
		{
			if (m_brokenLookupMap == null)
			{
				m_brokenLookupMap = new Dictionary<object, Dictionary<string, DeploymentLookupField>>();
			}
			return m_brokenLookupMap;
		}
	}

	public List<DeploymentLookupField> ToBeDeletedMap
	{
		get
		{
			if (m_toBeDeletedMap == null)
			{
				m_toBeDeletedMap = new List<DeploymentLookupField>();
			}
			return m_toBeDeletedMap;
		}
	}

	public Dictionary<Guid, List<object>> LookupListToBrokenLookupMap
	{
		get
		{
			if (m_lookupListToBrokenLookupMap == null)
			{
				m_lookupListToBrokenLookupMap = new Dictionary<Guid, List<object>>(DefaultDictionarySize);
			}
			return m_lookupListToBrokenLookupMap;
		}
	}

	public Dictionary<Guid, List<object>> LookupItemToBrokenLookupMap
	{
		get
		{
			if (m_lookupItemToBrokenLookupMap == null)
			{
				m_lookupItemToBrokenLookupMap = new Dictionary<Guid, List<object>>(DefaultDictionarySize / 2);
			}
			return m_lookupItemToBrokenLookupMap;
		}
	}

	public Dictionary<Guid, object> LookupListNotFoundMap
	{
		get
		{
			if (m_lookupListNotFoundMap == null)
			{
				m_lookupListNotFoundMap = new Dictionary<Guid, object>();
			}
			return m_lookupListNotFoundMap;
		}
	}

	public Dictionary<Guid, object> LookupItemNotFoundMap
	{
		get
		{
			if (m_lookupItemNotFoundMap == null)
			{
				m_lookupItemNotFoundMap = new Dictionary<Guid, object>();
			}
			return m_lookupItemNotFoundMap;
		}
	}

	public Dictionary<Guid, DeploymentLookupItem> SourceIdToLookupItemMap
	{
		get
		{
			if (m_sourceIdToLookupItemMap == null)
			{
				m_sourceIdToLookupItemMap = new Dictionary<Guid, DeploymentLookupItem>();
			}
			return m_sourceIdToLookupItemMap;
		}
	}

	public Dictionary<Guid, Dictionary<Guid, DeploymentLinkInfo>> BrokenLinkMap
	{
		get
		{
			if (m_brokenLinkMap == null)
			{
				m_brokenLinkMap = new Dictionary<Guid, Dictionary<Guid, DeploymentLinkInfo>>(DefaultDictionarySize / 2);
			}
			return m_brokenLinkMap;
		}
	}

	public Dictionary<Guid, List<object>> TargetFileToBrokenLinkMap
	{
		get
		{
			if (m_targetFileToBrokenLinkMap == null)
			{
				m_targetFileToBrokenLinkMap = new Dictionary<Guid, List<object>>();
			}
			return m_targetFileToBrokenLinkMap;
		}
	}

	public List<RelatedItemsItemInfo> ItemsWithRelatedItems
	{
		get
		{
			if (m_itemsWithRelatedItems == null)
			{
				m_itemsWithRelatedItems = new List<RelatedItemsItemInfo>();
			}
			return m_itemsWithRelatedItems;
		}
	}

	public Dictionary<Guid, Dictionary<int, int>> ListItemIdMap
	{
		get
		{
			if (m_listItemIdMap == null)
			{
				m_listItemIdMap = new Dictionary<Guid, Dictionary<int, int>>();
			}
			return m_listItemIdMap;
		}
	}

	public Dictionary<Guid, SerializationInfoHelper> FileInfoCache
	{
		get
		{
			if (m_fileInfoCache == null)
			{
				m_fileInfoCache = new Dictionary<Guid, SerializationInfoHelper>(DefaultDictionarySize);
			}
			return m_fileInfoCache;
		}
	}

	internal bool ResolvedAllGroups => m_groupNotResolvedMap.Count == 0;

	internal Dictionary<Guid, Guid> SourceIdMap
	{
		get
		{
			if (m_sourceIdMap == null)
			{
				m_sourceIdMap = new Dictionary<Guid, Guid>(DefaultDictionarySize);
			}
			return m_sourceIdMap;
		}
	}

	internal XmlFormatter XmlFormatter => m_serializer.Formatter as XmlFormatter;

	private Dictionary<Guid, Guid> SourceIdToParentMap
	{
		get
		{
			if (m_sourceIdToParentMap == null)
			{
				m_sourceIdToParentMap = new Dictionary<Guid, Guid>(DefaultDictionarySize);
			}
			return m_sourceIdToParentMap;
		}
	}

	internal Dictionary<Guid, string> SourceIdToDestUrlMap
	{
		get
		{
			if (m_sourceIdToDestUrlMap == null)
			{
				m_sourceIdToDestUrlMap = new Dictionary<Guid, string>(DefaultDictionarySize);
			}
			return m_sourceIdToDestUrlMap;
		}
	}

	private Dictionary<string, Guid> ParentWebIdToUrlMap
	{
		get
		{
			if (m_parentWebIdToUrlMap == null)
			{
				m_parentWebIdToUrlMap = new Dictionary<string, Guid>();
			}
			return m_parentWebIdToUrlMap;
		}
	}

	private Dictionary<string, Guid> ParentListIdToUrlMap
	{
		get
		{
			if (m_parentListIdToUrlMap == null)
			{
				m_parentListIdToUrlMap = new Dictionary<string, Guid>();
			}
			return m_parentListIdToUrlMap;
		}
	}

	private Dictionary<int, SPUser> SiteUsersCache
	{
		get
		{
			if (m_siteUsersCache == null)
			{
				m_siteUsersCache = new Dictionary<int, SPUser>();
			}
			return m_siteUsersCache;
		}
	}

	public Dictionary<Guid, ArrayList> FileWebPartMap
	{
		get
		{
			if (m_FileWebPartMap == null)
			{
				m_FileWebPartMap = new Dictionary<Guid, ArrayList>();
			}
			return m_FileWebPartMap;
		}
	}

	public Dictionary<Guid, WebStructureMapEntry> WebStructureMap
	{
		get
		{
			if (m_webStructureMap == null)
			{
				m_webStructureMap = new Dictionary<Guid, WebStructureMapEntry>();
			}
			return m_webStructureMap;
		}
	}

	public List<ListModifiedTimeLookupField> ModifiedTimeLookupList
	{
		get
		{
			if (m_ListLastModifiedLookupList == null)
			{
				m_ListLastModifiedLookupList = new List<ListModifiedTimeLookupField>();
			}
			return m_ListLastModifiedLookupList;
		}
	}

	internal bool IsFinalFixup
	{
		get
		{
			return m_bFinalFixup;
		}
		set
		{
			m_bFinalFixup = value;
		}
	}

	internal bool IsFinalGroupFixup
	{
		get
		{
			return m_bFinalGroupFixup;
		}
		set
		{
			m_bFinalGroupFixup = value;
		}
	}

	internal Dictionary<Guid, string> ListIdToRootFolderUrlMap
	{
		get
		{
			if (m_listIdToRootFolderUrlMap == null)
			{
				m_listIdToRootFolderUrlMap = new Dictionary<Guid, string>();
			}
			return m_listIdToRootFolderUrlMap;
		}
	}

	internal SPWeb ExportObjectWeb { get; set; }

	internal string ExportObjectRootLevelUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_exportObjectRootLevelUrl) && ExportSettings != null && ExportSettings.ExportObjects.Count > 0)
			{
				string siteUrl = ExportSettings.SiteUrl;
				int num = siteUrl.IndexOf("//");
				int length = siteUrl.IndexOf('/', num + 2);
				string text = siteUrl.Substring(0, length);
				string url = ExportSettings.ExportObjects[0].Url;
				if (!string.IsNullOrEmpty(url))
				{
					m_exportObjectRootLevelUrl = text + url.Substring(0, url.LastIndexOf('/'));
				}
			}
			return m_exportObjectRootLevelUrl;
		}
	}

	internal string exportObjectWebUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_exportObjectWebUrl) && ExportSettings != null && ExportSettings.ExportObjects.Count > 0 && ImportSettings.MigrationJobWorkItem != null)
			{
				try
				{
					SPMigrationWorkItemPayload sPMigrationWorkItemPayload;
					using (MemoryStream serializationStream = new MemoryStream(ImportSettings.MigrationJobWorkItem.BinaryPayload))
					{
						sPMigrationWorkItemPayload = new BinaryFormatter().Deserialize(serializationStream) as SPMigrationWorkItemPayload;
					}
					ULS.SendTraceTag(33568608u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get source web URL {0} from payload.", sPMigrationWorkItemPayload.siteUrl);
					ULS.SendTraceTag(33568609u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get source web URL for deleting source file.");
					MultiGeoCopyRestApiClient multiGeoCopyRestApiClient = new MultiGeoCopyRestApiClient(new Uri(ExportObjectRootLevelUrl), new Uri(ImportSettings.SiteUrl));
					string empty = string.Empty;
					XmlDocument xmlDocument = new XmlDocument();
					using HttpWebResponse httpWebResponse = multiGeoCopyRestApiClient.SendRESTResquestGetWebRelativeURL(new Uri(ExportObjectRootLevelUrl));
					using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
					string xml = streamReader.ReadToEnd();
					xmlDocument.LoadXml(xml);
					XmlNode xmlNode = xmlDocument.GetElementsByTagName("d:Url")[0];
					empty = xmlNode.InnerText;
					ULS.SendTraceTag(33568610u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get source web relative URL {0} from REST request.", empty);
					m_exportObjectWebUrl = empty;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(33568611u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Cross-Geo Move: Failed to get source web Url due to error {0}", ex);
					throw;
				}
			}
			return m_exportObjectWebUrl;
		}
	}

	internal SPUser CopyJobUser { get; set; }

	internal void EnableRetry()
	{
		if (m_retryObjectDesc != null)
		{
			throw new SPException("Retry object already enabled, cannont be nested");
		}
		m_retryObjectDesc = new RetryObjectDesc();
	}

	internal void DisableRetry()
	{
		if (m_retryObjectDesc == null)
		{
			throw new SPException("Retry was not enabled");
		}
		m_retryObjectDesc = null;
	}

	internal bool SetRetryState(int ErrorCode)
	{
		if (m_retryObjectDesc == null)
		{
			return false;
		}
		m_retryObjectDesc.LastError = ErrorCode;
		m_retryObjectDesc.RetryCount++;
		if (m_retryObjectDesc.ShouldRetry())
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.Important, "Retrying due to error " + ErrorCode + ", attempt " + m_retryObjectDesc.RetryCount);
			return true;
		}
		ImportSettings.Logger.Log(DeploymentLogSeverity.Important, "Retry for error " + ErrorCode + " exceeded maximum attempt");
		return false;
	}

	internal void ClearRetryState()
	{
		if (m_retryObjectDesc != null)
		{
			m_retryObjectDesc.LastError = 0;
		}
	}

	internal bool ShouldRetry()
	{
		if (m_retryObjectDesc == null)
		{
			return false;
		}
		return m_retryObjectDesc.ShouldRetry();
	}

	protected ImportObjectManager()
	{
	}

	public ImportObjectManager(SPDeployment deploymentDriver, SPSite site, SPImportSettings importSettings, SqlSession sqlSession, ImportDataFileManager dataFileManager, ViewFormsList viewForms)
		: base(deploymentDriver, site, sqlSession, importSettings)
	{
		m_importSettings = importSettings;
		m_deploymentContext = new ImportStreamingContext(this, dataFileManager, importSettings, viewForms);
		m_serializer = new ObjectSerializer(m_deploymentContext);
		m_userGroupMap = new Hashtable();
		m_userGroupNotFoundMap = new List<int>();
		m_groupNotResolvedMap = new List<int>();
		m_pendingFieldUniqueUpdates = new List<SPField>();
		m_pendingFieldRIUpdates = new List<FieldRIUpdate>();
		m_roleMap = new Dictionary<string, int>();
	}

	protected override void OnCurrentWebClosed()
	{
		base.OnCurrentWebClosed();
		m_currentList = null;
	}

	internal bool NonContentDatabaseSystemUrl(SPFile file, string targetUrl, out string newTargetFileUrl)
	{
		bool result = false;
		newTargetFileUrl = null;
		if (file == null)
		{
			return result;
		}
		if (targetUrl.StartsWith("/_layouts/images/", StringComparison.OrdinalIgnoreCase) || targetUrl.StartsWith("/_layouts/15/images/", StringComparison.OrdinalIgnoreCase) || targetUrl.StartsWith("/_controltemplates/", StringComparison.OrdinalIgnoreCase))
		{
			newTargetFileUrl = targetUrl;
			return true;
		}
		string[] pathsToRewrite = SPRequestModule.PathsToRewrite;
		foreach (string value in pathsToRewrite)
		{
			int num = targetUrl.IndexOf(value, StringComparison.OrdinalIgnoreCase);
			if (num > -1)
			{
				string sourceWebServerRelativeUrl = null;
				if (num > 0)
				{
					sourceWebServerRelativeUrl = targetUrl.Substring(0, num);
				}
				newTargetFileUrl = ConvertToDestinationServerRelativeUrl(targetUrl, file.Web, sourceWebServerRelativeUrl);
				result = true;
				break;
			}
		}
		return result;
	}

	public void DeserializeViewForms(bool useConstrainedXSDValidation)
	{
		m_deploymentContext.ViewForms.Deserialize(useConstrainedXSDValidation);
	}

	public DeploymentObject ProcessObject(XmlReader xmlReader)
	{
		((ImportStreamingContext)m_serializer.DeploymentContext).XmlReader = xmlReader;
		return m_serializer.Deserialize(null);
	}

	public void GetParentWebIdAndListId(SPResourcePath objectPath, Type objectType, ref Guid guidWeb, ref Guid guidList)
	{
		string text = SPResourcePath.ToDecodedUrl(objectPath);
		if (!ParentWebIdToUrlMap.ContainsKey(text) || !ParentListIdToUrlMap.ContainsKey(text))
		{
			ObjectHelper objectHelper = GetObjectHelper(objectType);
			objectHelper.GetParentWebIdAndListId(text, ref guidWeb, ref guidList);
			if (!ParentWebIdToUrlMap.ContainsKey(text))
			{
				ParentWebIdToUrlMap.Add(text, guidWeb);
			}
			if (!ParentListIdToUrlMap.ContainsKey(text))
			{
				ParentListIdToUrlMap.Add(text, guidList);
			}
		}
		else
		{
			guidWeb = ParentWebIdToUrlMap[text];
			guidList = ParentListIdToUrlMap[text];
		}
	}

	public SPWeb GetParentWeb(SPResourcePath objectUrl, Type objectType)
	{
		return GetParentWeb(SPResourcePath.GetDecodedUrlOrDefault(objectUrl), objectType);
	}

	public SPWeb GetParentWeb(string objectUrl, Type objectType)
	{
		Guid guid;
		if (!ParentWebIdToUrlMap.ContainsKey(objectUrl))
		{
			ObjectHelper objectHelper = GetObjectHelper(objectType);
			guid = objectHelper.GetParentWebId(objectUrl);
			ParentWebIdToUrlMap.Add(objectUrl, guid);
		}
		else
		{
			guid = ParentWebIdToUrlMap[objectUrl];
		}
		SPWeb result = null;
		if (guid != Guid.Empty)
		{
			result = GetWeb(guid);
		}
		else
		{
			ULS.SendTraceTag(24417092u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "No valid web id is returned based on child object url [{0}]", objectUrl);
		}
		return result;
	}

	public void EnsureParentWebId(DeploymentObject deployObject)
	{
		if (ImportSettings.RetainObjectIdentity && deployObject.ParentWebId == Guid.Empty)
		{
			ObjectHelper objectHelper = GetObjectHelper(deployObject.ObjectType);
			deployObject.ParentWebId = objectHelper.GetParentWebId(deployObject.Id);
		}
	}

	public void EnsureParentWebIdAndListId(DeploymentObject deployObject)
	{
		if (ImportSettings.RetainObjectIdentity && (deployObject.ParentWebId == Guid.Empty || deployObject.ParentId == Guid.Empty))
		{
			ObjectHelper objectHelper = GetObjectHelper(deployObject.ObjectType);
			if (deployObject.ParentWebId == Guid.Empty && deployObject.ParentId == Guid.Empty)
			{
				Guid guidWeb = Guid.Empty;
				Guid guidList = Guid.Empty;
				objectHelper.GetParentWebIdAndListId(deployObject.Id, ref guidWeb, ref guidList);
				deployObject.ParentId = guidList;
				deployObject.ParentWebId = guidWeb;
			}
			else
			{
				deployObject.ParentWebId = objectHelper.GetParentWebId(deployObject.Id);
			}
		}
	}

	public SPList GetList(SPWeb parentWeb, string listTitle)
	{
		SPList sPList = null;
		if (m_currentList != null && m_currentList.Title == listTitle && m_currentList.ParentWeb.ID == parentWeb.ID)
		{
			return m_currentList;
		}
		try
		{
			sPList = parentWeb.Lists[listTitle];
		}
		catch (ArgumentException)
		{
			sPList = null;
		}
		if (sPList != null && base.CurrentWeb != null && base.CurrentWeb.ID == parentWeb.ID)
		{
			m_currentList = sPList;
		}
		return sPList;
	}

	public SPList GetList(SPWeb parentWeb, Guid listId)
	{
		return GetList(parentWeb, listId, fetchMetaData: false);
	}

	public SPList GetListAndCacheIfMissing(SPWeb parentWeb, Guid listId)
	{
		SPList sPList = null;
		if (m_missingLists == null)
		{
			m_missingLists = new Dictionary<Guid, object>();
		}
		if (m_missingLists.ContainsKey(listId))
		{
			return null;
		}
		sPList = GetList(parentWeb, listId, fetchMetaData: false);
		if (sPList == null)
		{
			m_missingLists.Add(listId, null);
		}
		return sPList;
	}

	public SPList GetList(SPWeb parentWeb, Guid listId, bool fetchMetaData)
	{
		SPList sPList = null;
		if (m_currentList != null && m_currentList.ID == listId)
		{
			return m_currentList;
		}
		try
		{
			sPList = parentWeb.Lists.GetList(listId, fetchMetaData);
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
		if (sPList != null && base.CurrentWeb != null && base.CurrentWeb.ID == parentWeb.ID)
		{
			m_currentList = sPList;
		}
		return sPList;
	}

	[PoundPercentUnsafe(Message = "Use GetListFromFolderUrl(SPResourcePath, SPWeb) instead", ID = "6cc496b9-f204-4a3e-8bcd-ca7e962870d7")]
	public SPList GetListFromFolderUrl(string folderUrl, SPWeb parentWeb)
	{
		return GetListFromFolderUrl(SPResourcePath.FromLegacyUrl(folderUrl), parentWeb);
	}

	public SPList GetListFromFolderUrl(SPResourcePath folderPath, SPWeb parentWeb)
	{
		SPList result = null;
		if (parentWeb == null)
		{
			parentWeb = GetParentWeb(folderPath, typeof(SPFolder));
		}
		if (parentWeb != null)
		{
			SPFolder folder = parentWeb.GetFolder(folderPath);
			Guid parentListId = folder.ParentListId;
			if (parentListId != Guid.Empty)
			{
				result = GetList(parentWeb, parentListId);
			}
		}
		return result;
	}

	public void SetCurrentList(SPList list)
	{
		m_currentList = list;
	}

	public static bool IsUserInfoList(string serverRelativeUrl)
	{
		return serverRelativeUrl.EndsWith("/_catalogs/users");
	}

	public SPResourcePath CombineUrl(SPResourcePath parent, SPResourcePath child)
	{
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(parent);
		string decodedUrlOrDefault2 = SPResourcePath.GetDecodedUrlOrDefault(child);
		return SPResourcePath.FromDecodedUrl(CombineUrl(decodedUrlOrDefault, decodedUrlOrDefault2));
	}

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

	public SPResourcePath ConvertToDestinationServerRelativeUrl(SPResourcePath sourceUrl)
	{
		return SPResourcePath.FromDecodedUrl(ConvertToDestinationServerRelativeUrl(SPResourcePath.GetDecodedUrlOrDefault(sourceUrl), null, null));
	}

	public string ConvertToDestinationServerRelativeUrl(string sourceUrl)
	{
		return ConvertToDestinationServerRelativeUrl(sourceUrl, null, null);
	}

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
		string text = null;
		string text2 = null;
		if (web != null && sourceWebServerRelativeUrl != null && SPUtility.StsStartsWith(sourceUrl, sourceWebServerRelativeUrl))
		{
			text = SPUtility.ConvertToServiceRelUrl(sourceUrl, sourceWebServerRelativeUrl);
			text2 = web.ServerRelativeUrl;
		}
		else
		{
			string siteUrl = ExportSettings.SiteUrl;
			if (string.IsNullOrEmpty(siteUrl))
			{
				text = sourceUrl;
			}
			else
			{
				string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(siteUrl);
				string value = CombineUrl(serverRelUrlFromFullUrl, "/");
				string text3 = CombineUrl(sourceUrl, "/");
				if (!text3.StartsWith(value, StringComparison.OrdinalIgnoreCase))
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

	public string GetTargetUrl(Guid objectId)
	{
		return SPResourcePath.GetDecodedUrlOrDefault(GetTargetPath(objectId));
	}

	public SPResourcePath GetTargetPath(Guid objectId)
	{
		string path = null;
		if (SourceIdToDestUrlMap.ContainsKey(objectId))
		{
			path = SourceIdToDestUrlMap[objectId];
		}
		return SPResourcePath.FromDecodedUrl(path);
	}

	public Guid GetTargetId(Guid objectId)
	{
		Guid result = objectId;
		if (SourceIdMap.ContainsKey(objectId))
		{
			result = SourceIdMap[objectId];
		}
		return result;
	}

	public int GetTargetListItemId(Guid targetListId, int sourceItemId)
	{
		int result = sourceItemId;
		if (ListItemIdMap.TryGetValue(targetListId, out var value) && value.ContainsKey(sourceItemId))
		{
			result = value[sourceItemId];
		}
		return result;
	}

	public string GetTargetName(Guid objectId)
	{
		string result = null;
		if (RootObjectMap.ContainsKey(objectId) && RootObjectMap[objectId] != null)
		{
			result = RootObjectMap[objectId].TargetName;
		}
		return result;
	}

	public SPResourcePath GetTargetParentPath(Guid objectId, Guid parentId)
	{
		SPResourcePath sPResourcePath = null;
		return SPResourcePath.FromDecodedUrl(GetTargetParentUrl(objectId, parentId));
	}

	public string GetTargetParentUrl(Guid objectId, Guid parentId)
	{
		string text = null;
		if (RootObjectMap != null && RootObjectMap.ContainsKey(objectId) && RootObjectMap[objectId] != null)
		{
			text = RootObjectMap[objectId].TargetParentUrl;
		}
		else if (parentId != Guid.Empty && SourceIdToDestUrlMap.ContainsKey(parentId))
		{
			text = SourceIdToDestUrlMap[parentId];
		}
		if (text != null && !text.EndsWith("/"))
		{
			text += "/";
		}
		return text;
	}

	public void MapObjectId(Guid sourceId, Guid targetId)
	{
		if (SourceIdMap.ContainsKey(sourceId))
		{
			SourceIdMap[sourceId] = targetId;
		}
		else
		{
			SourceIdMap.Add(sourceId, targetId);
		}
	}

	public void MapParentId(Guid sourceId, Guid targetParentId)
	{
		if (SourceIdToParentMap.ContainsKey(sourceId))
		{
			SourceIdToParentMap[sourceId] = targetParentId;
		}
		else
		{
			SourceIdToParentMap.Add(sourceId, targetParentId);
		}
	}

	public void MapObjectUrl(Guid sourceId, SPResourcePath targetUrl)
	{
		if (SourceIdToDestUrlMap.ContainsKey(sourceId))
		{
			SourceIdToDestUrlMap[sourceId] = SPResourcePath.GetDecodedUrlOrDefault(targetUrl);
		}
		else
		{
			SourceIdToDestUrlMap.Add(sourceId, SPResourcePath.GetDecodedUrlOrDefault(targetUrl));
		}
	}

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
			ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, SPResource.GetString("SkippingImport"));
			return true;
		}
		return false;
	}

	public bool CheckLookupListExists(Guid listId, Guid webId, ref Guid targetListId, ref Guid targetWebId)
	{
		if (LookupListNotFoundMap.ContainsKey(listId))
		{
			return false;
		}
		if (SourceIdMap.ContainsKey(listId))
		{
			targetListId = SourceIdMap[listId];
			targetWebId = SourceIdToParentMap[listId];
			return true;
		}
		SPResourcePath sPResourcePath = null;
		if (base.LookupListMap.ContainsKey(listId))
		{
			DeploymentLookupList deploymentLookupList = base.LookupListMap[listId];
			sPResourcePath = ConvertToDestinationServerRelativeUrl(SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ImportObjectPathKillSwtich, "04/03/2016", "ImportObjectPathKillSwtich") ? SPResourcePath.FromDecodedUrl(deploymentLookupList.RootFolderUrl) : SPResourcePath.FromLegacyUrl(deploymentLookupList.RootFolderUrl));
		}
		if (ImportSettings.RetainObjectIdentity && !base.SystemObjectMap.ContainsKey(listId) && !base.SystemObjectMap.ContainsKey(webId))
		{
			SPWeb sPWeb = GetWeb(webId);
			if (sPWeb == null)
			{
				sPWeb = base.Site.RootWeb;
				targetWebId = (webId = sPWeb.ID);
			}
			if (sPWeb != null)
			{
				SPList list = GetList(sPWeb, listId);
				if (list != null)
				{
					targetListId = listId;
					MapObjectId(listId, listId);
					MapParentId(listId, webId);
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
			if (sPResourcePath == null)
			{
				return false;
			}
			GetParentWebIdAndListId(sPResourcePath, typeof(SPList), ref targetWebId, ref targetListId);
			if (targetListId != Guid.Empty && targetWebId != Guid.Empty)
			{
				return true;
			}
		}
		if (base.LookupListMap.ContainsKey(listId) && base.LookupListMap[listId].IncludedInPackage)
		{
			return false;
		}
		string text = SPResource.GetString("LookupListNotFound", SPResourcePath.ToDecodedUrl(sPResourcePath));
		SPImportObject deplObject = new SPImportObject(listId, SPDeploymentObjectType.List, SPResourcePath.ToDecodedUrl(sPResourcePath));
		ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, deplObject, text);
		if (ImportSettings.HaltOnWarning)
		{
			throw new SPException(text);
		}
		LookupListNotFoundMap.Add(listId, null);
		return false;
	}

	internal static bool IsLookupField(SPField field)
	{
		if (field.Type != SPFieldType.Lookup)
		{
			return field is SPFieldLookup;
		}
		return true;
	}

	internal bool UpdateFieldSchema(XmlNode packageXml, SPField existingField)
	{
		bool result = false;
		try
		{
			if (existingField.Fields.ReadOnly)
			{
				ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, string.Format(CultureInfo.InvariantCulture, "Cannot update field {0} because the field collection is read-only.", new object[1] { existingField.InternalName }));
				return result;
			}
			if (!FieldSchemaEquals(packageXml, existingField))
			{
				ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, string.Format(CultureInfo.InvariantCulture, "Updating field {0}.", new object[1] { existingField.InternalName }));
				if (existingField.Sealed && !SPBuiltInFieldId.Contains(existingField.Id) && !existingField.HasExternalDataSource)
				{
					existingField.Sealed = false;
				}
				FixFormula(ref packageXml, existingField);
				existingField.SchemaXml = packageXml.OuterXml;
				result = true;
			}
			if (existingField.CanToggleHidden)
			{
				XmlAttribute xmlAttribute = packageXml.Attributes["Hidden"];
				if (xmlAttribute != null)
				{
					bool flag = packageXml.Attributes["Hidden"].Value == "TRUE";
					if (flag != existingField.Hidden)
					{
						ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, string.Format(CultureInfo.InvariantCulture, "Updating field {0} with Hidden : {1}.", new object[2] { existingField.InternalName, flag }));
						existingField.Hidden = flag;
						existingField.Update();
						result = true;
					}
				}
			}
		}
		catch (Exception exception)
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
			if (ImportSettings.HaltOnWarning)
			{
				throw;
			}
		}
		return result;
	}

	internal static void FixFormula(ref XmlNode packageXml, SPField existingField)
	{
		string text = string.Empty;
		XmlNode xmlNode = null;
		foreach (XmlNode childNode in packageXml.ChildNodes)
		{
			if (childNode.Name == "Formula")
			{
				xmlNode = childNode;
				text = childNode.InnerText;
				break;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		List<Guid> list = new List<Guid>();
		List<string> fldTitles = new List<string>();
		List<string> list2 = new List<string>();
		string text2 = string.Empty;
		bool flag = false;
		if (!text.Contains("["))
		{
			text2 = SPField.ResolveFormulaFieldName(existingField.Fields.Web, text, null, null);
		}
		SPField.ParseFormula(existingField.Fields.Web, text2, list, fldTitles, list2);
		for (int i = 0; i < list.Count; i++)
		{
			if (existingField.Fields.Contains(list[i]))
			{
				SPField sPField = existingField.Fields[list[i]];
				text2 = text2.Replace("[" + list2[i] + "]", "[" + sPField.Title + "]");
				flag = true;
			}
		}
		if (flag && text2 != text)
		{
			xmlNode.InnerText = text2;
		}
	}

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
		foreach (XmlNode item in xmlNodeList)
		{
			if (!IsLookupField(item) || !item.HasChildNodes)
			{
				continue;
			}
			foreach (XmlNode childNode in item.ChildNodes)
			{
				if (childNode.NodeType == XmlNodeType.Element && childNode.HasChildNodes && string.Equals(childNode.Name, "Default", StringComparison.OrdinalIgnoreCase))
				{
					item.RemoveChild(childNode);
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			fieldsXml = documentElement.InnerXml;
		}
	}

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
		string difference = null;
		XmlComparer.ListOfSpecialCases listOfSpecialCases = new XmlComparer.ListOfSpecialCases(StringComparison.OrdinalIgnoreCase);
		listOfSpecialCases.Add("Field", "Id", 0);
		listOfSpecialCases.Add("Field", "Version", 0);
		listOfSpecialCases.Add("Field", "Hidden", 0);
		listOfSpecialCases.Add("Field", "Sealed", 0);
		Dictionary<string, object> specialHandlingDictionary = listOfSpecialCases.GetSpecialHandlingDictionary();
		if (!XmlComparer.CompareNodeAttributes(package, firstChild, StringComparison.OrdinalIgnoreCase, specialHandlingDictionary, properSubset: true, ref difference))
		{
			return false;
		}
		if (!XmlComparer.CompareChildren(package, firstChild, StringComparison.OrdinalIgnoreCase, null, ref difference))
		{
			return false;
		}
		return true;
	}

	internal static bool IsLookupField(XmlNode fieldNode)
	{
		string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "Type");
		if (string.IsNullOrEmpty(namedStringItem))
		{
			return false;
		}
		SPFieldType fieldType = SPField.GetFieldType(namedStringItem);
		return IsLookupField(fieldType, fieldNode);
	}

	internal static bool IsLookupField(SPFieldType fieldType, XmlNode fieldNode)
	{
		if (fieldType != SPFieldType.Lookup)
		{
			return !string.IsNullOrEmpty(SPGlobal.GetNamedStringItem(fieldNode, "List"));
		}
		return true;
	}

	public bool CheckLookupItemsExist(Guid lookupListId, bool isUserLookup, string userLogin, Guid targetLookupListId, ref string mvlVal)
	{
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(mvlVal);
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag = true;
		bool flag2 = true;
		foreach (SPFieldLookupValue item in sPFieldLookupValueCollection)
		{
			int targetItemId = 0;
			bool flag3 = CheckLookupItemExists(item.LookupId, lookupListId, isUserLookup, userLogin, targetLookupListId, ref targetItemId);
			if (flag2)
			{
				stringBuilder.AppendFormat("{0};#", targetItemId);
				stringBuilder2.AppendFormat("{0};#", item.LookupId);
				flag2 = false;
			}
			else
			{
				stringBuilder.AppendFormat(";#{0};#", targetItemId);
				stringBuilder2.AppendFormat(";#{0};#", item.LookupId);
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
		if (LookupListNotFoundMap.ContainsKey(lookupListId))
		{
			return false;
		}
		if (!base.LookupListMap.ContainsKey(lookupListId))
		{
			string text = $"Lookup list {lookupListId.ToString()} was not found in LookupListMap.xml";
			ULS.SendTraceTag(23700935u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text);
			throw new SPException(text);
		}
		DeploymentLookupList deploymentLookupList = base.LookupListMap[lookupListId];
		DeploymentLookupItem deploymentLookupItem = deploymentLookupList.Items[lookupItemId];
		if (LookupItemNotFoundMap.ContainsKey(deploymentLookupItem.DocId))
		{
			return false;
		}
		DeploymentLookupItem value = null;
		if (deploymentLookupItem.IncludedInPackage && SourceIdToLookupItemMap.TryGetValue(deploymentLookupItem.DocId, out value))
		{
			if (targetLookupListId == value.ListId)
			{
				targetItemId = value.ItemId;
				return true;
			}
		}
		else if (!deploymentLookupItem.IncludedInPackage)
		{
			if (SourceIdToLookupItemMap.TryGetValue(deploymentLookupItem.DocId, out value))
			{
				targetItemId = value.ItemId;
				return true;
			}
			bool flag;
			bool isDeleted;
			if (ImportSettings.RetainObjectIdentity && !base.SystemObjectMap.ContainsKey(deploymentLookupItem.DocId))
			{
				flag = FindListItemInDatabase(targetLookupListId, deploymentLookupItem.DocId, out isDeleted, out targetItemId);
			}
			else
			{
				string url = ConvertToDestinationServerRelativeUrl(deploymentLookupItem.Url);
				flag = FindListItemInDatabase(targetLookupListId, url, out isDeleted, out targetItemId);
			}
			if (flag)
			{
				DeploymentLookupItem deploymentLookupItem2 = new DeploymentLookupItem(targetItemId, targetLookupListId);
				deploymentLookupItem2.IncludedInPackage = false;
				SourceIdToLookupItemMap.Add(deploymentLookupItem.DocId, deploymentLookupItem2);
				return true;
			}
			LookupItemNotFoundMap.Add(deploymentLookupItem.DocId, null);
		}
		return false;
	}

	public void AddBrokenMvl(SPListItem listItem, string fieldName, Guid lookupListId, Guid uniqueId, bool isUserLookup, string userLogin, string strMvl)
	{
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(strMvl);
		Guid iD = listItem.ParentList.ParentWeb.ID;
		Guid iD2 = listItem.ParentList.ID;
		int iD3 = listItem.ID;
		if (!isUserLookup)
		{
			ListItemMvl listItemMvl = new ListItemMvl(iD, iD2, iD3, fieldName, lookupListId, 0, isUserLookup, strMvl);
			listItemMvl.InitDocIds(sPFieldLookupValueCollection, base.LookupListMap);
			AddBrokenLookup(uniqueId, fieldName, listItemMvl);
		}
		foreach (SPFieldLookupValue item in sPFieldLookupValueCollection)
		{
			ListItemLookup lookupInfo = new ListItemLookup(iD, iD2, iD3, fieldName, lookupListId, item.LookupId, isUserLookup, userLogin);
			AddBrokenLookup(uniqueId, fieldName, lookupInfo);
		}
	}

	public void AddBrokenLookup(object parentId, string fieldName, DeploymentLookupField lookupInfo)
	{
		if (BrokenLookupMap.ContainsKey(parentId))
		{
			if (!BrokenLookupMap[parentId].ContainsKey(fieldName))
			{
				BrokenLookupMap[parentId].Add(fieldName, lookupInfo);
			}
		}
		else
		{
			Dictionary<string, DeploymentLookupField> dictionary = new Dictionary<string, DeploymentLookupField>();
			dictionary.Add(fieldName, lookupInfo);
			BrokenLookupMap.Add(parentId, dictionary);
		}
		ListItemMvl listItemMvl = lookupInfo as ListItemMvl;
		ListItemLookup listItemLookup = lookupInfo as ListItemLookup;
		if (listItemMvl == null)
		{
			if (listItemLookup != null && !listItemLookup.IsUserLookup)
			{
				MapLookupItemToBrokenLookup((Guid)parentId, listItemLookup);
			}
			else
			{
				MapLookupListToBrokenLookup(parentId, lookupInfo);
			}
		}
	}

	public void AddToBeDeleted(DeploymentLookupField lookupInfo)
	{
		if (lookupInfo == null)
		{
			throw new ArgumentNullException("lookupInfo");
		}
		ToBeDeletedMap.Add(lookupInfo);
	}

	public void AddLastTimeModifiedLookup(ListModifiedTimeLookupField lookupField)
	{
		ModifiedTimeLookupList.Add(lookupField);
	}

	private void MapLookupListToBrokenLookup(object parentId, DeploymentLookupField lookupInfo)
	{
		if (LookupListToBrokenLookupMap.ContainsKey(lookupInfo.LookupListId))
		{
			LookupListToBrokenLookupMap[lookupInfo.LookupListId].Add(parentId);
			return;
		}
		List<object> list = new List<object>();
		list.Add(parentId);
		LookupListToBrokenLookupMap.Add(lookupInfo.LookupListId, list);
	}

	private void MapLookupItemToBrokenLookup(Guid parentId, ListItemLookup lookupInfo)
	{
		DeploymentLookupItem deploymentLookupItem = base.LookupListMap[lookupInfo.LookupListId].Items[lookupInfo.LookupItemId];
		lookupInfo.LookupDocId = deploymentLookupItem.DocId;
		if (LookupItemToBrokenLookupMap.ContainsKey(deploymentLookupItem.DocId))
		{
			LookupItemToBrokenLookupMap[deploymentLookupItem.DocId].Add(parentId);
			return;
		}
		List<object> list = new List<object>();
		list.Add(parentId);
		LookupItemToBrokenLookupMap.Add(deploymentLookupItem.DocId, list);
	}

	public void FixBrokenLookupsForList(Guid sourceLookupListId)
	{
		List<object> value = null;
		if (!LookupListToBrokenLookupMap.TryGetValue(sourceLookupListId, out value))
		{
			return;
		}
		foreach (object item in value)
		{
			if (BrokenLookupMap.ContainsKey(item))
			{
				FixBrokenLookupsForObject(sourceLookupListId, BrokenLookupMap[item]);
			}
		}
	}

	public void FixBrokenLookupsForListItem(Guid sourceLookupItemId)
	{
		List<object> value = null;
		if (!LookupItemToBrokenLookupMap.TryGetValue(sourceLookupItemId, out value))
		{
			return;
		}
		foreach (object item in value)
		{
			if (BrokenLookupMap.ContainsKey(item))
			{
				FixBrokenLookupsForObject(sourceLookupItemId, BrokenLookupMap[item]);
			}
		}
	}

	private void FixBrokenLookupsForObject(Guid sourceObjectId, Dictionary<string, DeploymentLookupField> brokenFieldMap)
	{
		SPImportContext.Current.FixingBrokenLookups = true;
		try
		{
			foreach (KeyValuePair<string, DeploymentLookupField> item in brokenFieldMap)
			{
				if (item.Value is ListItemLookup)
				{
					if ((item.Value is ListItemLookup listItemLookup && listItemLookup.LookupDocId == sourceObjectId) || item.Value.LookupListId == sourceObjectId)
					{
						FixBrokenLookup(item.Value);
					}
				}
				else if (item.Value is ListLookupField && item.Value is ListLookupField listLookupField && listLookupField.LookupListId == sourceObjectId)
				{
					FixBrokenLookup(item.Value);
				}
			}
		}
		finally
		{
			SPImportContext.Current.FixingBrokenLookups = false;
		}
	}

	private bool FixBrokenLookup(DeploymentLookupField brokenField)
	{
		if (brokenField != null && brokenField.IsFixed)
		{
			return brokenField.IsFixed;
		}
		try
		{
			if (brokenField is ListLookupField brokenField2)
			{
				brokenField.IsFixed = FixBrokenLookupInList(brokenField2);
			}
			else if (brokenField is ContentTypeLookupField brokenField3)
			{
				brokenField.IsFixed = FixBrokenLookupInContentType(brokenField3);
			}
			else if (brokenField is FieldTemplateLookup brokenField4)
			{
				brokenField.IsFixed = FixBrokenLookupInFieldTemplate(brokenField4);
			}
			else if (brokenField is ListItemMvl brokenField5)
			{
				brokenField.IsFixed = FixBrokenMvlInListItem(brokenField5);
			}
			else if (brokenField is ListItemLookup brokenField6)
			{
				brokenField.IsFixed = FixBrokenLookupInListItem(brokenField6);
			}
		}
		catch (Exception exception)
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
		}
		return brokenField.IsFixed;
	}

	private bool FixBrokenLookupInList(ListLookupField brokenField)
	{
		SPWeb web = GetWeb(brokenField.WebId);
		SPList list = GetList(web, brokenField.ListId);
		if (SourceIdMap.ContainsKey(brokenField.LookupListId))
		{
			XmlNode xmlNode = FixLookupFieldSchema(brokenField.LookupListId, brokenField.FieldSchema);
			if (xmlNode == null)
			{
				return false;
			}
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(brokenField.FieldName, bThrowException: false);
			if (fieldByInternalName == null)
			{
				list.Fields.AddFieldAsXmlInternal(xmlNode.OuterXml, addToDefaultView: false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint);
			}
			else
			{
				UpdateFieldSchema(xmlNode, fieldByInternalName);
			}
		}
		return true;
	}

	private bool FixLastModifiedInList(ListModifiedTimeLookupField lookupField)
	{
		SPWeb web = GetWeb(lookupField.WebId);
		SPList list = GetList(web, lookupField.ListId);
		try
		{
			if (lookupField.LastTimeModified.HasValue)
			{
				list.LastItemModifiedDate = lookupField.LastTimeModified.Value;
			}
			if (lookupField.LastTimeUserModified.HasValue)
			{
				list.LastItemUserModifiedDate = lookupField.LastTimeUserModified.Value;
			}
			list.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2102621u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Concat("Failed to update LastTimeModified for list ", lookupField.ListId, ex.StackTrace));
			return false;
		}
		return true;
	}

	private bool FixBrokenLookupInContentType(ContentTypeLookupField brokenField)
	{
		SPWeb web = GetWeb(brokenField.WebId);
		SPContentType sPContentType;
		if (brokenField.ListId == Guid.Empty)
		{
			sPContentType = web.AvailableContentTypes[brokenField.ContentTypeId];
		}
		else
		{
			SPList list = GetList(web, brokenField.ListId);
			sPContentType = list.ContentTypes[brokenField.ContentTypeId];
		}
		XmlNode xmlNode = FixLookupFieldSchema(brokenField.LookupListId, brokenField.FieldSchema);
		if (xmlNode == null)
		{
			return false;
		}
		SPFieldCollection sPFieldCollection = ((sPContentType.List == null) ? sPContentType.Web.Fields : sPContentType.List.Fields);
		SPField fieldByInternalName = sPFieldCollection.GetFieldByInternalName(brokenField.FieldName, bThrowException: false);
		if (fieldByInternalName == null)
		{
			if (sPContentType.List == null)
			{
				sPFieldCollection.AddFieldAsXmlInternal(xmlNode.OuterXml, addToDefaultView: false, SPAddFieldOptions.Default, isMigration: true, fResetCTCol: true);
			}
			else
			{
				sPFieldCollection.AddFieldAsXml(xmlNode.OuterXml);
			}
		}
		else
		{
			UpdateFieldSchema(xmlNode, fieldByInternalName);
		}
		SPFieldLink sPFieldLink = null;
		try
		{
			sPFieldLink = sPContentType.FieldLinks[fieldByInternalName.Id];
		}
		catch (ArgumentException)
		{
		}
		if (sPFieldLink == null)
		{
			sPFieldLink = new SPFieldLink(fieldByInternalName);
			sPContentType.FieldLinks.Add(sPFieldLink);
		}
		return true;
	}

	private bool FixBrokenLookupInFieldTemplate(FieldTemplateLookup brokenField)
	{
		SPWeb web = GetWeb(GetTargetId(brokenField.WebId));
		XmlNode xmlNode = FixLookupFieldSchema(brokenField.LookupListId, brokenField.FieldSchema);
		if (xmlNode == null)
		{
			return false;
		}
		SPField field = FieldTemplateSerializer.GetField(brokenField.FieldId, web);
		if (field == null && !ImportSettings.RetainObjectIdentity)
		{
			field = FieldTemplateSerializer.GetField(brokenField.FieldName, web);
		}
		try
		{
			if (field == null)
			{
				web.Fields.AddFieldAsXmlInternal(xmlNode.OuterXml, addToDefaultView: false, SPAddFieldOptions.Default, isMigration: true, fResetCTCol: true);
			}
			else
			{
				UpdateFieldSchema(xmlNode, field);
			}
		}
		catch (Exception exception)
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
		}
		return true;
	}

	private bool FixBrokenLookupInListItem(ListItemLookup brokenField)
	{
		_ = brokenField.IsUserLookup;
		SPWeb web = GetWeb(brokenField.WebId);
		SPList list = GetList(web, brokenField.ListId);
		SPListItem sPListItem = null;
		try
		{
			sPListItem = list.GetItemById(brokenField.ItemId);
		}
		catch (ArgumentException)
		{
			return false;
		}
		if (sPListItem == null || !SourceIdToLookupItemMap.ContainsKey(brokenField.LookupDocId))
		{
			return false;
		}
		DeploymentLookupItem deploymentLookupItem = SourceIdToLookupItemMap[brokenField.LookupDocId];
		SPFieldLookup sPFieldLookup = sPListItem.Fields.GetFieldByInternalName(brokenField.FieldName) as SPFieldLookup;
		Guid guid = Guid.Empty;
		try
		{
			guid = new Guid(sPFieldLookup.LookupList);
		}
		catch
		{
		}
		if (guid == deploymentLookupItem.ListId)
		{
			sPListItem[brokenField.FieldName] = deploymentLookupItem.ItemId;
			try
			{
				sPListItem.SystemUpdate();
			}
			catch
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool FixBrokenMvlInListItem(ListItemMvl brokenField)
	{
		_ = brokenField.IsUserLookup;
		SPWeb web = GetWeb(brokenField.WebId);
		SPList list = GetList(web, brokenField.ListId);
		SPListItem itemById = list.GetItemById(brokenField.ItemId);
		SPFieldLookup sPFieldLookup = itemById.Fields.GetFieldByInternalName(brokenField.FieldName) as SPFieldLookup;
		bool flag = true;
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
		foreach (Guid docId in brokenField.DocIds)
		{
			if (!SourceIdToLookupItemMap.ContainsKey(docId))
			{
				flag = false;
				if (!IsFinalFixup)
				{
					break;
				}
			}
			else
			{
				DeploymentLookupItem deploymentLookupItem = SourceIdToLookupItemMap[docId];
				sPFieldLookupValueCollection.Add(new SPFieldLookupValue(deploymentLookupItem.ItemId, string.Empty));
			}
		}
		if (flag || (IsFinalFixup && sPFieldLookupValueCollection.Count > 0))
		{
			itemById[sPFieldLookup.Id] = sPFieldLookupValueCollection;
			try
			{
				itemById.SystemUpdate();
			}
			catch
			{
				return false;
			}
		}
		if (!flag)
		{
			return IsFinalFixup;
		}
		return true;
	}

	public void FixBrokenListModifiedTime()
	{
		foreach (ListModifiedTimeLookupField modifiedTimeLookup in ModifiedTimeLookupList)
		{
			FixLastModifiedInList(modifiedTimeLookup);
		}
	}

	private XmlNode FixLookupFieldSchema(Guid lookupListId, XmlNode fieldNode)
	{
		if (!SourceIdMap.ContainsKey(lookupListId))
		{
			return null;
		}
		Guid targetListId = SourceIdMap[lookupListId];
		Guid targetWebId = SourceIdToParentMap[lookupListId];
		ReplaceListIdAndWebIdInFieldDefinition(fieldNode, targetListId, targetWebId);
		return fieldNode;
	}

	internal static void ReplaceListIdAndWebIdInFieldDefinition(XmlNode fieldNode, Guid targetListId, Guid targetWebId)
	{
		ReplaceListIdAndWebIdInFieldDefinition(fieldNode, SPGlobal.GetNamedStringItem(fieldNode, "List"), targetListId, targetWebId);
	}

	internal static void ReplaceListIdAndWebIdInFieldDefinition(XmlNode fieldNode, string originalListIdStr, Guid targetListId, Guid targetWebId)
	{
		SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "List", (originalListIdStr != null && originalListIdStr.Contains("{")) ? targetListId.ToString("B") : targetListId.ToString());
		SPGlobal.SetNamedStringItem(fieldNode.OwnerDocument, fieldNode, "WebId", targetWebId.ToString());
	}

	public void ImportWebStructure()
	{
		try
		{
			foreach (KeyValuePair<Guid, WebStructureMapEntry> item in WebStructureMap)
			{
				SPWeb web = GetWeb(item.Key);
				bool fClearNavigation = true;
				foreach (string xml in item.Value.XmlList)
				{
					web.Request.ImportNavigationXml(web.Url, xml, fClearNavigation);
					fClearNavigation = false;
				}
				if (!web.IsRootWeb)
				{
					web.Navigation.UseShared = item.Value.UseShared;
				}
			}
		}
		catch (SqlException exception)
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
			if (ImportSettings.HaltOnNonfatalError)
			{
				throw;
			}
		}
	}

	public void FixBrokenLookups()
	{
		SPImportContext.Current.FixingBrokenLookups = true;
		try
		{
			foreach (KeyValuePair<object, Dictionary<string, DeploymentLookupField>> item in BrokenLookupMap)
			{
				Dictionary<string, DeploymentLookupField> value = item.Value;
				foreach (KeyValuePair<string, DeploymentLookupField> item2 in value)
				{
					DeploymentLookupField value2 = item2.Value;
					if (!value2.IsFixed)
					{
						ListItemLookup listItemLookup = value2 as ListItemLookup;
						ListItemMvl listItemMvl = value2 as ListItemMvl;
						if (listItemLookup == null && LookupListNotFoundMap.ContainsKey(value2.LookupListId))
						{
							string message = SPResource.GetString("BrokenLookupListMissing", value2.LookupListId.ToString());
							ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, message);
						}
						else if (listItemLookup != null && listItemMvl == null && LookupItemNotFoundMap.ContainsKey(listItemLookup.LookupDocId))
						{
							string message2 = SPResource.GetString("BrokenLookupListItemMissing", listItemLookup.LookupItemId, value2.LookupListId.ToString());
							ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, message2);
						}
						else if (!FixBrokenLookup(value2))
						{
							string message3 = SPResource.GetString("BrokenLookupListGeneralError", value2.LookupListId.ToString());
							ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, message3);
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

	public void FixToBeDeletedLookups()
	{
		if (ToBeDeletedMap.Count == 0)
		{
			return;
		}
		ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "Deleting lookups."));
		try
		{
			ToBeDeletedMap.Reverse();
			FixToBeDeletedLookupsInternal(skipSiteObjects: true);
			FixToBeDeletedLookupsInternal(skipSiteObjects: false);
			m_FinalToBeDeletedPass = true;
			FixToBeDeletedLookupsInternal(skipSiteObjects: false);
		}
		catch (Exception exception)
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.Error, exception, throwNewException: false);
		}
	}

	private void FixToBeDeletedLookupsInternal(bool skipSiteObjects)
	{
		foreach (DeploymentLookupField item in ToBeDeletedMap)
		{
			if ((!skipSiteObjects || !(item.LookupListId == Guid.Empty) || !(item.WebId == base.Site.RootWeb.ID)) && !item.IsFixed)
			{
				if (item is ContentTypeLookupField brokenField)
				{
					item.IsFixed = FixDeletedContentType(brokenField);
				}
				else if (item is FieldTemplateLookup tobeDeletedField)
				{
					item.IsFixed = FixDeletedFieldTemplate(tobeDeletedField);
				}
			}
		}
	}

	private bool FixDeletedContentType(ContentTypeLookupField brokenField)
	{
		if (brokenField == null)
		{
			throw new ArgumentNullException("brokenField");
		}
		SPWeb web = GetWeb(brokenField.WebId);
		SPLoggerObject sPLoggerObject = null;
		SPContentTypeCollection contentTypes;
		if (brokenField.ListId == Guid.Empty)
		{
			contentTypes = web.ContentTypes;
			sPLoggerObject = new SPLoggerObject("ContentType", web.ServerRelativeUrl);
		}
		else
		{
			SPList list = GetList(web, brokenField.ListId);
			contentTypes = list.ContentTypes;
			sPLoggerObject = new SPLoggerObject("ContentTypeList", list.RootFolder.ServerRelativeUrl);
		}
		try
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, sPLoggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting content type {0}.", new object[1] { brokenField.FieldName }));
			contentTypes.Delete(brokenField.ContentTypeId);
			return true;
		}
		catch (ArgumentException)
		{
		}
		catch (Exception exception)
		{
			if (m_FinalToBeDeletedPass)
			{
				ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, sPLoggerObject, exception, throwNewException: false);
			}
		}
		return false;
	}

	private bool FixDeletedFieldTemplate(FieldTemplateLookup tobeDeletedField)
	{
		if (tobeDeletedField == null)
		{
			throw new ArgumentNullException("tobeDeletedField");
		}
		SPWeb web = GetWeb(tobeDeletedField.WebId);
		SPLoggerObject loggerObject = null;
		SPField field = FieldTemplateSerializer.GetField(tobeDeletedField.FieldId, web);
		try
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, loggerObject, string.Format(CultureInfo.InvariantCulture, "Deleting field {0}.", new object[1] { tobeDeletedField.FieldName }));
			field.AllowDeletion = true;
			field.Fields.Delete(field.InternalName);
			return true;
		}
		catch (Exception exception)
		{
			if (m_FinalToBeDeletedPass)
			{
				ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, exception, throwNewException: false);
			}
		}
		return false;
	}

	public bool FixLinkInFile(string fileUrl, Guid webId, bool useCachedWeb, string oldTargetUrl, string newTargetUrl)
	{
		string text = null;
		string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(ExportSettings.SiteUrl);
		int num = ExportSettings.SiteUrl.LastIndexOf(serverRelUrlFromFullUrl, StringComparison.OrdinalIgnoreCase);
		text = ((num < 0) ? (ExportSettings.SiteUrl + oldTargetUrl) : (ExportSettings.SiteUrl.Remove(num) + oldTargetUrl));
		SPWeb web = GetWeb(webId, ref useCachedWeb);
		try
		{
			web.Request.PatchUrl(web.Url, web.GetWebRelativeUrlFromUrl(fileUrl), text, newTargetUrl, 2);
			web.Request.PatchUrl(web.Url, web.GetWebRelativeUrlFromUrl(fileUrl), oldTargetUrl, newTargetUrl, 2);
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
		catch (ArgumentException exception)
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
			ImportSettings.Logger.Log(DeploymentLogSeverity.Debug, string.Format(CultureInfo.InvariantCulture, "FileUrl = [{0}], oldUrl = [{1}], newUrl = [{2}]", new object[3] { fileUrl, oldTargetUrl, newTargetUrl }));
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

	public void AddBrokenLink(Guid fileId, string fileUrl, Guid webId, Guid targetFileId, string targetFileUrl)
	{
		DeploymentLinkInfo value = new DeploymentLinkInfo(fileId, webId, fileUrl, targetFileId, targetFileUrl);
		if (BrokenLinkMap.ContainsKey(fileId))
		{
			if (!BrokenLinkMap[fileId].ContainsKey(targetFileId))
			{
				BrokenLinkMap[fileId].Add(targetFileId, value);
			}
		}
		else
		{
			Dictionary<Guid, DeploymentLinkInfo> dictionary = new Dictionary<Guid, DeploymentLinkInfo>();
			dictionary.Add(targetFileId, value);
			BrokenLinkMap.Add(fileId, dictionary);
		}
		if (TargetFileToBrokenLinkMap.ContainsKey(targetFileId))
		{
			if (!TargetFileToBrokenLinkMap[targetFileId].Contains(fileId))
			{
				TargetFileToBrokenLinkMap[targetFileId].Add(fileId);
			}
		}
		else
		{
			List<object> list = new List<object>();
			list.Add(fileId);
			TargetFileToBrokenLinkMap.Add(targetFileId, list);
		}
	}

	[PoundPercentUnsafe(Message = "Make sure the url input is clean", ID = "e246fb73-3911-4469-b41e-1b55d4cea4ab")]
	public void FixBrokenLinksForFile(Guid targetFileId, string targetFileUrl)
	{
		List<object> value = null;
		if (!TargetFileToBrokenLinkMap.TryGetValue(targetFileId, out value))
		{
			return;
		}
		foreach (Guid item in value)
		{
			if (!BrokenLinkMap.ContainsKey(item))
			{
				continue;
			}
			DeploymentLinkInfo value2 = null;
			if (!BrokenLinkMap[item].TryGetValue(targetFileId, out value2))
			{
				continue;
			}
			string value3 = null;
			if (!value2.IsFixed)
			{
				if (!SourceIdToDestUrlMap.TryGetValue(targetFileId, out value3))
				{
					value3 = ConvertToDestinationServerRelativeUrl(value2.TargetFileUrl);
				}
				value2.IsFixed = FixLinkInFile(value2.FileUrl, value2.WebId, useCachedWeb: false, value2.TargetFileUrl, value3);
			}
		}
	}

	public void FixBrokenLinks()
	{
		foreach (KeyValuePair<Guid, Dictionary<Guid, DeploymentLinkInfo>> item in BrokenLinkMap)
		{
			Dictionary<Guid, DeploymentLinkInfo> value = item.Value;
			foreach (KeyValuePair<Guid, DeploymentLinkInfo> item2 in value)
			{
				DeploymentLinkInfo value2 = item2.Value;
				if (value2.IsFixed)
				{
					continue;
				}
				string value3 = null;
				if (!SourceIdToDestUrlMap.TryGetValue(value2.TargetFileId, out value3))
				{
					value3 = ConvertToDestinationServerRelativeUrl(value2.TargetFileUrl);
				}
				if (value3 != null)
				{
					if (value2.FileId != Guid.Empty && SourceIdToDestUrlMap.ContainsKey(value2.FileId))
					{
						value2.IsFixed = FixLinkInFile(SourceIdToDestUrlMap[value2.FileId], value2.WebId, useCachedWeb: false, value2.TargetFileUrl, value3);
					}
					else
					{
						value2.IsFixed = FixLinkInFile(value2.FileUrl, value2.WebId, useCachedWeb: false, value2.TargetFileUrl, value3);
					}
				}
			}
		}
	}

	public bool FindListItemInDatabase(Guid listId, Guid docId, out bool isDeleted, out int listItemId)
	{
		listItemId = 0;
		SqlSession sqlSession = base.SqlSession;
		using (SqlCommand sqlCommand = GetCommandToSearchListItemById())
		{
			sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
			sqlCommand.Parameters["@ListId"].Value = listId;
			sqlCommand.Parameters["@DocId"].Value = docId;
			sqlSession.ExecuteNonQuery(sqlCommand);
			isDeleted = (bool)sqlCommand.Parameters["@IsDeleted"].Value;
			if (!(sqlCommand.Parameters["@ListItemId"].Value is DBNull))
			{
				listItemId = (int)sqlCommand.Parameters["@ListItemId"].Value;
			}
		}
		return listItemId > 0;
	}

	public bool FindListItemInDatabase(Guid listId, string url, out bool isDeleted, out int listItemId)
	{
		listItemId = 0;
		SqlSession sqlSession = base.SqlSession;
		using (SqlCommand sqlCommand = GetCommandToSearchListItemByUrl())
		{
			sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
			sqlCommand.Parameters["@ListId"].Value = listId;
			Utility.SplitUrl(url, out var dirName, out var leafName);
			sqlCommand.Parameters["@DirName"].Value = dirName;
			sqlCommand.Parameters["@LeafName"].Value = leafName;
			sqlSession.ExecuteNonQuery(sqlCommand);
			isDeleted = (bool)sqlCommand.Parameters["@IsDeleted"].Value;
			if (!(sqlCommand.Parameters["@ListItemId"].Value is DBNull))
			{
				listItemId = (int)sqlCommand.Parameters["@ListItemId"].Value;
			}
		}
		return listItemId > 0;
	}

	public bool FindListItemAndReserveId(Guid listId, Guid origDocId, Guid webId, int originalListItemId, bool isListItem, bool deleteRecycleBinItems, ref SPResourcePath listItemUrl, out Guid destDocId, out bool isDeleted, out int listItemId, out bool isIdTaken)
	{
		listItemId = 0;
		destDocId = Guid.Empty;
		SqlSession sqlSession = base.SqlSession;
		using SqlCommand sqlCommand = GetCommandToSearchListItemAndReserveId();
		sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
		sqlCommand.Parameters["@ListId"].Value = listId;
		if (ImportSettings.RetainObjectIdentity)
		{
			sqlCommand.Parameters["@DocId"].Value = origDocId;
		}
		else if (isListItem)
		{
			sqlCommand.Parameters["@DocId"].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters["@DocId"].Value = (SPResourcePath.IsNullOrEmpty(listItemUrl) ? ((object)origDocId) : DBNull.Value);
		}
		sqlCommand.Parameters["@WebId"].Value = webId;
		sqlCommand.Parameters["@OriginalListItemId"].Value = originalListItemId;
		if (!SPResourcePath.IsNullOrEmpty(listItemUrl))
		{
			listItemUrl = SPUtility.ConvertToServiceRelUrl(listItemUrl, SPResourcePath.DirectorySeparator);
			sqlCommand.Parameters["@ListItemUrl"].Value = listItemUrl.DecodedUrl;
		}
		else
		{
			sqlCommand.Parameters["@ListItemUrl"].Value = DBNull.Value;
		}
		if (deleteRecycleBinItems)
		{
			sqlCommand.Parameters["@DeleteRecycleBinItems"].Value = 1;
		}
		sqlCommand.Parameters["@IsListItem"].Value = (isListItem ? 1 : 0);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationRemoveItemFromRecycleBin3) && base.Site.ContentDatabase.SupportsGetListItemAndReserveIdV2WantFlags)
		{
			int num = 0;
			sqlCommand.Parameters["@WantFlags"].Value = num;
		}
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num2 = (int)sqlCommand.Parameters["@ReturnValue"].Value;
		isIdTaken = (bool)sqlCommand.Parameters["@IsIdTaken"].Value;
		isDeleted = (bool)sqlCommand.Parameters["@IsDeleted"].Value;
		if (!(sqlCommand.Parameters["@ListItemId"].Value is DBNull))
		{
			listItemId = (int)sqlCommand.Parameters["@ListItemId"].Value;
		}
		if (num2 > 0)
		{
			if (!(sqlCommand.Parameters["@ListItemUrl"].Value is DBNull))
			{
				listItemUrl = SPResourcePath.FromDecodedUrl((string)sqlCommand.Parameters["@ListItemUrl"].Value);
			}
			if (!(sqlCommand.Parameters["@DocId"].Value is DBNull))
			{
				destDocId = (Guid)sqlCommand.Parameters["@DocId"].Value;
			}
		}
		return num2 > 0;
	}

	public bool FindListItemAndReserveId(Guid listId, Guid origDocId, Guid webId, int originalListItemId, bool isListItem, bool deleteRecycleBinItems, ref string listItemUrl, out Guid destDocId, out bool isDeleted, out int listItemId, out bool isIdTaken)
	{
		SPResourcePath listItemUrl2 = SPResourcePath.FromDecodedUrl(listItemUrl);
		bool result = FindListItemAndReserveId(listId, origDocId, webId, originalListItemId, isListItem, deleteRecycleBinItems, ref listItemUrl2, out destDocId, out isDeleted, out listItemId, out isIdTaken);
		listItemUrl = SPResourcePath.GetDecodedUrlOrDefault(listItemUrl2);
		return result;
	}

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

	private bool EnsureUser(byte[] sid, string login, bool isRole, string display, string email, string notes, string mobilePhone, int flags, bool deleted, int idOld, out int idNew)
	{
		if (ImportSettings.UseSecurityMappingDirectly)
		{
			ULS.SendTraceTag(24995469u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Directly mapping security ids for user '{0}'", login);
			idNew = idOld;
			return true;
		}
		bool flag = true;
		idNew = -1;
		if (SPClaimProviderOperations.IsDynamicClaim(new Uri(base.Site.Url), login))
		{
			ULS.SendTraceTag(24995470u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "User '{0}' is a dynamic claim", login);
			flags = 256;
		}
		if (SecurityCheck.OnUserGroupImport(Context))
		{
			try
			{
				ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("UserImportExport", SPResource.GetString("Importing"), login));
				base.Site.Request.EnsureUserExists(base.Site.Url, login, email, display, notes, mobilePhone, flags, isRole, bSendEmail: false, bForceAdd: true, ref sid, deleted, out idNew);
			}
			catch (Exception ex)
			{
				SPImportObject sPImportObject = new SPImportObject();
				sPImportObject.SourceUrl = login;
				ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, sPImportObject, ex, throwNewException: false);
				if (ImportSettings.HaltOnWarning || DeploymentLogger.IsCatastrophicSystemError(ex))
				{
					throw;
				}
				flag = false;
			}
		}
		else
		{
			try
			{
				if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(SPUtility.GetProviderName(login)))
				{
					flag = SecurityObjectSerializer.ResolveUser(Context, base.Site.RootWeb, login, ref idNew);
					ULS.SendTraceTag(24995471u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Resolved user from login '{0}' to new id {1}", login, idNew);
				}
				else
				{
					flag = SecurityObjectSerializer.ResolveUser(Context, base.Site.RootWeb, sid, ref idNew);
					ULS.SendTraceTag(24995472u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Resolved user from sid '{0}' to new id {1}", sid, idNew);
				}
			}
			catch (Exception innerEx)
			{
				flag = false;
				SPException ex2 = new SPException(SPResource.GetString("UserCouldNotBeFound", login), innerEx);
				ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex2, throwNewException: false);
				if (ImportSettings.HaltOnWarning)
				{
					throw ex2;
				}
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(24995473u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure user login '{0}' with sid {1}", login, sid);
		}
		return flag;
	}

	private bool EnsureGroup(string name, string description, int owner, bool ownerIsUser, bool selfOwner, string requestToJoinLeaveEmailSetting, int flags, int[] members, int userid, out int idNew)
	{
		if (ImportSettings.UseSecurityMappingDirectly)
		{
			ULS.SendTraceTag(24995474u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Directly mapping security ids for group '{0}'", name);
			idNew = userid;
			return true;
		}
		bool flag = true;
		idNew = -1;
		if (SecurityCheck.OnUserGroupImport(Context))
		{
			try
			{
				int num = -1;
				bool bIsGroup = false;
				if (!selfOwner)
				{
					ULS.SendTraceTag(24995475u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "The group is not an owner of itself");
					num = ConvertToDestUserId(owner, bAllowFallback: false, logWarning: false, ref bIsGroup);
					ownerIsUser = !bIsGroup;
					if (num == -1)
					{
						ULS.SendTraceTag(24995476u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Failed to resolve group owner");
						if (!m_groupNotResolvedMap.Contains(userid))
						{
							m_groupNotResolvedMap.Add(userid);
						}
						if (SecurityObjectSerializer.ResolveGroup(Context, base.Site.RootWeb, name, logWarning: false, ref idNew))
						{
							ULS.SendTraceTag(24995477u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Group '{0}' already exists. Skipping owner update unless it can be resolved later", name);
							return true;
						}
						if (IsFinalGroupFixup)
						{
							SPImportObject sPImportObject = new SPImportObject();
							sPImportObject.SourceUrl = name;
							ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, sPImportObject, SPResource.GetString("GroupImportExport", SPResource.GetString("Importing"), name));
							return false;
						}
						ULS.SendTraceTag(24995478u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Not yet in final group fixups");
						bIsGroup = true;
						ownerIsUser = false;
						selfOwner = true;
					}
				}
				idNew = base.Site.Request.AddGroup(base.Site.Url, name, description, num, ownerIsUser, 0uL, -1, bUseExisting: true, selfOwner, bHidden: false);
				ULS.SendTraceTag(24995479u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Mapping group '{0}' to new id {1}", name, idNew);
				if (selfOwner)
				{
					ULS.SendTraceTag(24995480u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Updating owner id the group's new id {0}", idNew);
					num = idNew;
				}
				base.Site.Request.UpdateGroup(base.Site.Url, idNew, name, description, num, ownerIsUser, num, null, null, null, 0, 0, string.Empty, requestToJoinLeaveEmailSetting, flags);
				ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupImportExport", SPResource.GetString("Importing"), name));
				if (members != null)
				{
					ULS.SendTraceTag(24995481u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Importing '{0}' group members", members.Length);
					for (int i = 0; i < members.Length; i++)
					{
						int[] array = new int[1];
						bool logWarning = ExportSettings.ExportMethod != SPExportMethodType.ExportChanges;
						array[0] = ConvertToDestUserId(members[i], bAllowFallback: false, logWarning, ref bIsGroup);
						if (array[0] == 1073741823)
						{
							ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupMemberImportExport", SPResource.GetString("Importing"), base.Site.SystemAccount.Name));
						}
						else if (array[0] != -1 && !bIsGroup)
						{
							object pvarArrayAddIds = array;
							object pvarArrayAdd = null;
							Guid pguidScopeId = Guid.Empty;
							base.Site.Request.UpdateMembers(base.Site.Url, 0u, string.Empty, ref pguidScopeId, idNew, num, ref pvarArrayAdd, ref pvarArrayAddIds, ref pvarArrayAdd, ref pvarArrayAdd, bRemoveFromCurrentScopeOnly: false, bSendEmail: false);
							ImportUser importUser = m_userGroupMap[array[0]] as ImportUser;
							ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupMemberImportExport", SPResource.GetString("Importing"), (importUser == null || string.IsNullOrEmpty(importUser.Login)) ? array[0].ToString(CultureInfo.InvariantCulture) : importUser.Login));
						}
						else
						{
							ULS.SendTraceTag(24995482u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to resolve member with source id {0} because the user could not be found or the member is a group", members[i]);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(24995483u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "There are no group members to import");
				}
			}
			catch (Exception ex)
			{
				SPImportObject sPImportObject2 = new SPImportObject();
				sPImportObject2.SourceUrl = name;
				ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, sPImportObject2, ex, throwNewException: false);
				if (ImportSettings.HaltOnWarning || DeploymentLogger.IsCatastrophicSystemError(ex))
				{
					throw;
				}
				flag = false;
			}
		}
		else
		{
			flag = SecurityObjectSerializer.ResolveGroup(Context, base.Site.RootWeb, name, ref idNew);
			ULS.SendTraceTag(24995484u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Resolving group '{0}' to new id {1}", name, idNew);
		}
		if (!flag)
		{
			ULS.SendTraceTag(24995485u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure group '{0}'", name);
		}
		return flag;
	}

	internal bool AddUser(int id, byte[] sid, string login, bool isRole, bool isSiteAdmin, string display, string email, string notes, string mobilePhone, int flags, bool deleted, bool bResolve)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		CultureInfo culture = ((base.Site.RootWeb == null) ? CultureInfo.InvariantCulture : new CultureInfo((int)base.Site.RootWeb.Language));
		switch (id)
		{
		case 1073741823:
			ULS.SendTraceTag(23888281u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Replacing input with default System Account on site id {0}", base.Site.ID);
			display = SPResource.GetString(culture, "SystemAccount_DisplayName");
			login = "SHAREPOINT\\system";
			email = string.Empty;
			mobilePhone = string.Empty;
			isRole = false;
			isSiteAdmin = false;
			deleted = false;
			sid = new byte[12]
			{
				1, 1, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0
			};
			flags = 0;
			break;
		case 1073741822:
			ULS.SendTraceTag(23888282u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Replacing input with default App Service Account on site id {0}", base.Site.ID);
			display = SPResource.GetString("ApplicationUserAccount_DisplayName");
			new SPManagedCodeInterop().GetSharePointAppAccount(out login);
			email = string.Empty;
			mobilePhone = string.Empty;
			isRole = false;
			isSiteAdmin = false;
			deleted = false;
			sid = SPUtility.GetBinaryUserId(login);
			flags = 0;
			break;
		}
		int idNew = 0;
		if (m_userGroupMap.ContainsKey(id))
		{
			ULS.SendTraceTag(24995486u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Adding user with id {0}", id);
			if (bResolve)
			{
				ImportUser importUser = (ImportUser)m_userGroupMap[id];
				if (importUser.Resolved == TriState.NA)
				{
					if (EnsureUser(sid, login, isRole, display, email, notes, mobilePhone, flags, deleted, id, out idNew))
					{
						ULS.SendTraceTag(24995487u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Ensured login '{0}' with source id {1} and new id {2}", login, id, idNew);
						importUser.Resolved = TriState.True;
						importUser.DestId = idNew;
						importUser.Deleted = deleted;
						if (importUser.Deleted)
						{
							ULS.SendTraceTag(24995488u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "User '{0}' is deleted", login);
							importUser.DisplayName = display;
							importUser.Email = email;
							importUser.Login = login;
						}
						else
						{
							ULS.SendTraceTag(24995489u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Retreiving user '{0}' attributes from the SiteUsers", login);
							try
							{
								SPUser byID = base.Site.RootWeb.SiteUsers.GetByID(idNew);
								importUser.DisplayName = byID.Name;
								importUser.Email = byID.EmailWithFallback;
								importUser.Login = byID.LoginName;
								if (isSiteAdmin && ImportSettings.IncludeSecurity == SPIncludeSecurity.All && Context.IsCurrentUserSiteAdmin)
								{
									ULS.SendTraceTag(24995490u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Marking user '{0}' as site admin", login);
									byID.IsSiteAdmin = true;
									byID.Update();
								}
							}
							catch (SPException)
							{
								ULS.SendTraceTag(24995491u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to retreive user '{0}' attributes from the SiteUsers; falling back to passed in values", login);
								importUser.DisplayName = display;
								importUser.Email = email;
								importUser.Login = login;
							}
						}
					}
					else
					{
						ULS.SendTraceTag(24995520u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure user '{0}'", login);
						importUser.Resolved = TriState.False;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(24995521u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Skipping user resolution with id {0} and login '{1}'", id, login);
			}
		}
		else
		{
			ULS.SendTraceTag(24995522u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Updating user group map with user id {0} and login '{1}'", id, login);
			ImportUser importUser2 = new ImportUser();
			importUser2.SrcId = id;
			if (bResolve)
			{
				ULS.SendTraceTag(24995523u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Resolving user id {0} with login '{1}'", id, login);
				if (EnsureUser(sid, login, isRole, display, email, notes, mobilePhone, flags, deleted, id, out idNew))
				{
					ULS.SendTraceTag(24995524u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Ensured user '{0}' with new id {1}", login, idNew);
					importUser2.Resolved = TriState.True;
					importUser2.DestId = idNew;
					importUser2.Deleted = deleted;
					if (importUser2.Deleted)
					{
						ULS.SendTraceTag(24995525u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "User '{0}' is marked as deleted", login);
						importUser2.DisplayName = display;
						importUser2.Email = email;
						importUser2.Login = login;
					}
					else
					{
						ULS.SendTraceTag(24995526u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Retreiving user '{0}' attributes from the SiteUsers", login);
						try
						{
							SPUser byID2 = base.Site.RootWeb.SiteUsers.GetByID(idNew);
							importUser2.DisplayName = byID2.Name;
							importUser2.Email = byID2.EmailWithFallback;
							importUser2.Login = byID2.LoginName;
							if (isSiteAdmin && ImportSettings.IncludeSecurity == SPIncludeSecurity.All && Context.IsCurrentUserSiteAdmin)
							{
								ULS.SendTraceTag(24995527u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Marking user '{0}' as site admin", login);
								byID2.IsSiteAdmin = true;
								byID2.Update();
							}
						}
						catch (SPException)
						{
							ULS.SendTraceTag(24995528u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to retreive user '{0}' attributes from the SiteUsers; falling back to passed in values", login);
							importUser2.DisplayName = display;
							importUser2.Email = email;
							importUser2.Login = login;
						}
					}
				}
				else
				{
					ULS.SendTraceTag(24995529u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure user '{0}'", login);
					importUser2.Resolved = TriState.False;
				}
			}
			else
			{
				ULS.SendTraceTag(24995530u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Skipping site user resolution and using passed in values as user attributes");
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
			m_userGroupMap.Add(id, importUser2);
		}
		stopwatch.Stop();
		long num = (long)stopwatch.Elapsed.TotalMilliseconds;
		m_importSettings.Logger.Statistics.IncrementObjectStats(typeof(SPUser).Name, num);
		m_importSettings.Logger.RealTimeLogger.LogJobProgress(m_importSettings.Logger.Statistics);
		ULS.SendTraceTag(24995531u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Adding a user took {0} milliseconds", num);
		DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(m_importSettings);
		return true;
	}

	internal bool IsUserDeleted(string login)
	{
		foreach (DictionaryEntry item in m_userGroupMap)
		{
			if (item.Value is ImportUser importUser && string.Equals(importUser.Login, login, StringComparison.OrdinalIgnoreCase))
			{
				return importUser.Deleted;
			}
		}
		return false;
	}

	internal bool InvalidateGroup(string groupName)
	{
		foreach (DictionaryEntry item in m_userGroupMap)
		{
			if (item.Value is ImportGroup importGroup && string.Equals(importGroup.Name, groupName, StringComparison.OrdinalIgnoreCase))
			{
				importGroup.Resolved = TriState.NA;
				return true;
			}
		}
		return false;
	}

	internal bool AddGroup(int id, string name, string description, int owner, bool ownerIsUser, string requestToJoinLeaveEmailSetting, int flags, int[] members, bool bResolve)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		bool selfOwner = false;
		int idNew = 0;
		if (m_userGroupMap.ContainsKey(id))
		{
			ULS.SendTraceTag(24995532u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Adding group with id {0}", id);
			if (bResolve)
			{
				ImportGroup importGroup = (ImportGroup)m_userGroupMap[id];
				if (importGroup.Resolved == TriState.NA || (IsFinalGroupFixup && m_groupNotResolvedMap.Contains(id)))
				{
					if (EnsureGroup(name, description, owner, ownerIsUser, selfOwner, requestToJoinLeaveEmailSetting, flags, members, id, out idNew))
					{
						ULS.SendTraceTag(24995533u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Ensured group '{0}' with source id {1} and new id {2}", name, id, idNew);
						importGroup.Resolved = TriState.True;
						importGroup.DestId = idNew;
						try
						{
							SPGroup byID = base.Site.RootWeb.SiteGroups.GetByID(idNew);
							importGroup.Name = byID.Name;
							importGroup.Description = byID.Description;
						}
						catch (SPException)
						{
							ULS.SendTraceTag(24995534u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to get group '{0}' from site groups; falling back to passed in values", name);
							importGroup.Name = name;
							importGroup.Description = description;
						}
						if (IsFinalGroupFixup && m_groupNotResolvedMap.Contains(id))
						{
							ULS.SendTraceTag(24995535u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Group '{0}' has been resolved", name);
							m_groupNotResolvedMap.Remove(id);
						}
					}
					else
					{
						ULS.SendTraceTag(24995536u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure group '{0}'", name);
						importGroup.Resolved = TriState.False;
						importGroup.Name = name;
						importGroup.Description = description;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(24995537u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Skipping group {0} resolution with id {1}", name, id);
			}
		}
		else
		{
			ULS.SendTraceTag(24995538u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Updating user group map with group id {0} and name '{1}'", id, name);
			ImportGroup importGroup2 = new ImportGroup();
			importGroup2.SrcId = id;
			if (id == owner)
			{
				ULS.SendTraceTag(24995539u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Group is self owning");
				ownerIsUser = false;
				selfOwner = true;
			}
			if (bResolve)
			{
				if (EnsureGroup(name, description, owner, ownerIsUser, selfOwner, requestToJoinLeaveEmailSetting, flags, members, id, out idNew))
				{
					ULS.SendTraceTag(24995540u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Ensured group '{0}' with new id {1}", name, idNew);
					importGroup2.Resolved = TriState.True;
					importGroup2.DestId = idNew;
					ULS.SendTraceTag(24995541u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Retreiving group '{0}' attributes from the SiteGroups", name);
					try
					{
						SPGroup byID2 = base.Site.RootWeb.SiteGroups.GetByID(idNew);
						importGroup2.Name = byID2.Name;
						importGroup2.Description = byID2.Description;
					}
					catch (SPException)
					{
						ULS.SendTraceTag(24995542u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to retreive group '{0}' attributes from the SiteUsers; falling back to passed in values", name);
						importGroup2.Name = name;
						importGroup2.Description = description;
					}
				}
				else
				{
					ULS.SendTraceTag(24995543u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to ensure group '{0}'", name);
					importGroup2.Resolved = TriState.False;
					importGroup2.Name = name;
					importGroup2.Description = description;
				}
			}
			else
			{
				ULS.SendTraceTag(24995544u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Skipping site group resolution");
			}
			importGroup2.Members = members;
			importGroup2.Owner = owner;
			importGroup2.OwnerIsUser = ownerIsUser;
			importGroup2.SelfOwner = selfOwner;
			importGroup2.RequestToJoinLeaveEmailSetting = requestToJoinLeaveEmailSetting;
			importGroup2.Flags = flags;
			m_userGroupMap.Add(id, importGroup2);
		}
		stopwatch.Stop();
		long num = (long)stopwatch.Elapsed.TotalMilliseconds;
		m_importSettings.Logger.Statistics.IncrementObjectStats(typeof(SPGroup).Name, num);
		m_importSettings.Logger.RealTimeLogger.LogJobProgress(m_importSettings.Logger.Statistics);
		ULS.SendTraceTag(24995545u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Adding a group took {0} milliseconds", num);
		DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(m_importSettings);
		return true;
	}

	internal int ConvertToDestUserId(int userid)
	{
		bool bIsGroup = false;
		return ConvertToDestUserId(userid, bAllowFallback: true, logWarning: true, ref bIsGroup);
	}

	internal int ConvertToDestUserId(int userid, bool bAllowFallback, ref bool bIsGroup)
	{
		return ConvertToDestUserId(userid, bAllowFallback, logWarning: true, ref bIsGroup);
	}

	internal int ConvertToDestUserId(int userid, bool bAllowFallback, bool logWarning, ref bool bIsGroup)
	{
		object obj = m_userGroupMap[userid];
		SPImportUserInfoDateTimeOption userInfoDateTime = m_importSettings.UserInfoDateTime;
		if (bAllowFallback)
		{
			switch (userInfoDateTime)
			{
			case SPImportUserInfoDateTimeOption.None:
				ULS.SendTraceTag(24995546u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Falling back to the current user id {0}", Context.CurrentUserId);
				return Context.CurrentUserId;
			case SPImportUserInfoDateTimeOption.ReplaceUserWithSystemAccount:
				ULS.SendTraceTag(24995547u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Falling back to the system user id {0}", 1073741823);
				return 1073741823;
			}
		}
		if (userid == 1073741823)
		{
			ULS.SendTraceTag(24995548u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "This is the system account");
			return userid;
		}
		bIsGroup = false;
		if (obj != null && obj is ImportUser)
		{
			int idNew = 0;
			ImportUser importUser = (ImportUser)obj;
			if (importUser.Resolved == TriState.NA)
			{
				ULS.SendTraceTag(24995549u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Attempting to resolve user '{0}' and source id {1}", importUser.Login, importUser.SrcId);
				if (EnsureUser(importUser.Sid, importUser.Login, importUser.IsRole, importUser.DisplayName, importUser.Email, importUser.Notes, importUser.MobilePhone, importUser.Flags, importUser.Deleted, importUser.SrcId, out idNew))
				{
					importUser.Resolved = TriState.True;
					importUser.DestId = idNew;
					ULS.SendTraceTag(24995550u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Resolved user '{0}' to destination user id {1}", importUser.Login, importUser.DestId);
				}
				else
				{
					importUser.Resolved = TriState.False;
					ULS.SendTraceTag(24995551u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to resolve user '{0}' to destination user id", importUser.Login);
				}
			}
			if (importUser.Resolved == TriState.True)
			{
				ULS.SendTraceTag(24995552u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "User '{0}' has been resolved to destination user id {1}", importUser.Login, importUser.DestId);
				return importUser.DestId;
			}
		}
		else if (obj != null && obj is ImportGroup)
		{
			int idNew2 = 0;
			ImportGroup importGroup = (ImportGroup)obj;
			if (importGroup.Resolved == TriState.NA)
			{
				ULS.SendTraceTag(24995553u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Attempting to resolve group with name '{0}' and source id {1}", importGroup.Name, importGroup.SrcId);
				if (EnsureGroup(importGroup.Name, importGroup.Description, importGroup.Owner, importGroup.OwnerIsUser, importGroup.SelfOwner, importGroup.RequestToJoinLeaveEmailSetting, importGroup.Flags, importGroup.Members, userid, out idNew2))
				{
					importGroup.Resolved = TriState.True;
					importGroup.DestId = idNew2;
					ULS.SendTraceTag(24995554u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Resolved group '{0}' to destination group id {1}", importGroup.Name, importGroup.DestId);
				}
				else
				{
					importGroup.Resolved = TriState.False;
					ULS.SendTraceTag(24995555u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to resolve group '{0}' to destination user id", importGroup.Name);
				}
			}
			if (importGroup.Resolved == TriState.True)
			{
				ULS.SendTraceTag(24995584u, ULSCat.msoulscat_WSS_Migration, GetLogLevelForUserGroupLogs(), "Group '{0}' has been resolved to destination group id {1}", importGroup.Name, importGroup.DestId);
				bIsGroup = true;
				return importGroup.DestId;
			}
		}
		else
		{
			ULS.SendTraceTag(24995585u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to resolve id {0} to either a user or group", userid);
			if (!m_userGroupNotFoundMap.Contains(userid))
			{
				m_userGroupNotFoundMap.Add(userid);
				if (logWarning)
				{
					string text = SPResource.GetString("UserGroupFailedImportExport", userid);
					ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, text);
					if (ImportSettings.HaltOnWarning)
					{
						throw new SPException(text);
					}
				}
			}
		}
		ULS.SendTraceTag(24995586u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to convert to destination user ID");
		return -1;
	}

	internal string ResolveSingleUserId(string strUser)
	{
		StringBuilder stringBuilder = new StringBuilder("");
		int num = int.Parse(strUser, CultureInfo.InvariantCulture);
		bool bIsGroup = false;
		int num2 = ConvertToDestUserId(num, bAllowFallback: false, ref bIsGroup);
		if (num2 != -1)
		{
			string arg = " ";
			object obj = m_userGroupMap[num];
			if (obj != null && obj is ImportUser)
			{
				arg = (obj as ImportUser).DisplayName;
			}
			else if (obj != null && obj is ImportGroup)
			{
				arg = (obj as ImportGroup).Name;
			}
			stringBuilder.AppendFormat("{0};#{1}", num2, arg);
		}
		return stringBuilder.ToString();
	}

	internal string ResolveMultipleUserId(string strMvl)
	{
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(strMvl);
		StringBuilder stringBuilder = new StringBuilder("");
		bool flag = true;
		bool bIsGroup = false;
		foreach (SPFieldLookupValue item in sPFieldLookupValueCollection)
		{
			int lookupId = item.LookupId;
			int num = ConvertToDestUserId(lookupId, bAllowFallback: false, ref bIsGroup);
			if (num != -1)
			{
				string arg = " ";
				object obj = m_userGroupMap[lookupId];
				if (obj != null && obj is ImportUser)
				{
					arg = (obj as ImportUser).DisplayName;
				}
				else if (obj != null && obj is ImportGroup)
				{
					arg = (obj as ImportGroup).Name;
				}
				if (flag)
				{
					stringBuilder.AppendFormat("{0};#{1}", num, arg);
					flag = false;
				}
				else
				{
					stringBuilder.AppendFormat(";#{0};#{1}", num, arg);
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal bool ShouldImportAuthorEditorInfo()
	{
		return m_importSettings.UserInfoDateTime != SPImportUserInfoDateTimeOption.None;
	}

	public bool ShouldImportUser()
	{
		if (m_importSettings.IncludeSecurity != SPIncludeSecurity.All)
		{
			return m_importSettings.UserInfoDateTime == SPImportUserInfoDateTimeOption.ImportAll;
		}
		return true;
	}

	public bool ShouldImportGroup()
	{
		if (m_importSettings.IncludeSecurity != SPIncludeSecurity.All)
		{
			return m_importSettings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}
		return true;
	}

	public bool ShouldResolveUserObjectsNow()
	{
		return m_importSettings.IncludeSecurity == SPIncludeSecurity.All;
	}

	public bool ShouldResolveGroupObjectsNow()
	{
		if (m_importSettings.IncludeSecurity != SPIncludeSecurity.All)
		{
			return m_importSettings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		}
		return true;
	}

	public void AddRoleMap(SPWeb web, int ridSrc, int rid)
	{
		string key = web.ID.ToString() + ridSrc.ToString(CultureInfo.InvariantCulture);
		if (m_roleMap.ContainsKey(key))
		{
			m_roleMap.Remove(key);
		}
		m_roleMap.Add(key, rid);
	}

	public bool GetMappedRole(SPWeb web, int ridIn, out int ridOut)
	{
		string key = web.ID.ToString() + ridIn.ToString(CultureInfo.InvariantCulture);
		object obj = null;
		if (m_roleMap.ContainsKey(key))
		{
			obj = m_roleMap[key];
		}
		ridOut = -1;
		if (obj == null)
		{
			return false;
		}
		ridOut = (int)obj;
		return true;
	}

	public SPUser GetUser(SerializationInfoHelper infoHelper, SPWeb web, string attributeName)
	{
		SPUser result = null;
		if (ShouldImportAuthorEditorInfo() && infoHelper.Contains(attributeName))
		{
			string value = infoHelper.Info.GetString(attributeName);
			int userid = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			result = GetUser(web, userid);
		}
		return result;
	}

	internal SPUser GetUser(SPWeb web, int userid)
	{
		SPUser sPUser = null;
		if (ShouldImportAuthorEditorInfo())
		{
			int num = ConvertToDestUserId(userid);
			if (num != -1)
			{
				if (m_userGroupNotFoundMap.Contains(userid))
				{
					sPUser = null;
				}
				else if (SiteUsersCache.ContainsKey(num))
				{
					sPUser = SiteUsersCache[num];
				}
				else
				{
					try
					{
						sPUser = web.SiteUsers.GetByID(num);
						SiteUsersCache.Add(num, sPUser);
					}
					catch (SPException ex)
					{
						sPUser = null;
						ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, throwNewException: false);
						if (ImportSettings.HaltOnWarning || DeploymentLogger.IsCatastrophicSystemError(ex))
						{
							throw;
						}
						m_userGroupNotFoundMap.Add(userid);
					}
				}
			}
		}
		return sPUser;
	}

	internal ImportUser GetImportUser(SerializationInfoHelper infoHelper, SPWeb web, string attributeName)
	{
		ImportUser result = null;
		if (ShouldImportAuthorEditorInfo() && infoHelper.Contains(attributeName))
		{
			string value = infoHelper.Info.GetString(attributeName);
			int sourceUserId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			result = GetImportUser(sourceUserId);
		}
		return result;
	}

	internal ImportUser GetImportUser(int sourceUserId)
	{
		ImportUser result = null;
		switch (ConvertToDestUserId(sourceUserId))
		{
		case 1073741823:
		{
			ImportUser importUser = new ImportUser();
			importUser.Login = base.Site.SystemAccount.LoginName;
			importUser.DisplayName = base.Site.SystemAccount.Name;
			importUser.SrcId = 1073741823;
			importUser.DestId = 1073741823;
			result = importUser;
			break;
		}
		default:
		{
			if (m_userGroupMap.ContainsKey(sourceUserId))
			{
				result = (ImportUser)m_userGroupMap[sourceUserId];
				break;
			}
			SPException ex = new SPException(SPResource.GetString("CannotFindUser"));
			ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, throwNewException: false);
			if (!ImportSettings.HaltOnWarning)
			{
				break;
			}
			throw ex;
		}
		case -1:
			break;
		}
		return result;
	}

	public void AddToPendingUniqueFields(SPField field)
	{
		m_pendingFieldUniqueUpdates.Add(field);
	}

	public void AddToPendingRIFields(FieldRIUpdate fldUpdate)
	{
		m_pendingFieldRIUpdates.Add(fldUpdate);
	}

	public void ApplyPendingFieldUpdates()
	{
		foreach (SPField pendingFieldUniqueUpdate in m_pendingFieldUniqueUpdates)
		{
			string text = pendingFieldUniqueUpdate.Title;
			if (string.IsNullOrEmpty(text))
			{
				text = pendingFieldUniqueUpdate.InternalName;
			}
			ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("PendingUniqueFieldUpdate", text, pendingFieldUniqueUpdate.ParentList.Title));
			try
			{
				pendingFieldUniqueUpdate.EnforceUniqueValues = true;
				pendingFieldUniqueUpdate.Update();
			}
			catch (Exception exception)
			{
				SPImportObject sPImportObject = new SPImportObject();
				sPImportObject.SourceUrl = text;
				ImportSettings.Logger.Log(DeploymentLogSeverity.Error, sPImportObject, exception, throwNewException: false);
				if (ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
		foreach (FieldRIUpdate pendingFieldRIUpdate in m_pendingFieldRIUpdates)
		{
			SPFieldLookup sPFieldLookup = null;
			try
			{
				sPFieldLookup = pendingFieldRIUpdate.Field;
			}
			catch
			{
				ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("SkippingRIUpdateParentListNotFound"));
				continue;
			}
			string text2 = sPFieldLookup.Title;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = sPFieldLookup.InternalName;
			}
			string lookupList = sPFieldLookup.LookupList;
			Guid guid = Guid.Empty;
			bool flag = true;
			if (!SPUtility.TryParseGuid(lookupList, out guid))
			{
				flag = false;
			}
			else
			{
				try
				{
					_ = sPFieldLookup.ParentList.ParentWeb.Lists[guid];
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
				ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("SkippingRIUpdateLookupListNotFound", text2, sPFieldLookup.ParentList.Title));
				continue;
			}
			ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("PendingRIUpdate", text2, sPFieldLookup.ParentList.Title));
			try
			{
				sPFieldLookup.RelationshipDeleteBehavior = pendingFieldRIUpdate.RelationshipDeleteBehavior;
				sPFieldLookup.Update();
			}
			catch (Exception exception2)
			{
				SPImportObject sPImportObject2 = new SPImportObject();
				sPImportObject2.SourceUrl = text2;
				ImportSettings.Logger.Log(DeploymentLogSeverity.Error, sPImportObject2, exception2, throwNewException: false);
				if (ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
	}

	public void ResolveUsersAndGroups()
	{
		if (!ShouldImportGroup() || !SecurityCheck.OnUserGroupImport(m_serializer.DeploymentContext))
		{
			return;
		}
		int idNew = -1;
		foreach (DictionaryEntry item in m_userGroupMap)
		{
			if (item.Value is ImportUser)
			{
				ImportUser importUser = (ImportUser)item.Value;
				if (importUser.Resolved == TriState.NA)
				{
					if (EnsureUser(importUser.Sid, importUser.Login, importUser.IsRole, importUser.DisplayName, importUser.Email, importUser.Notes, importUser.MobilePhone, importUser.Flags, importUser.Deleted, importUser.SrcId, out idNew))
					{
						importUser.Resolved = TriState.True;
						importUser.DestId = idNew;
					}
					else
					{
						importUser.Resolved = TriState.False;
					}
				}
				continue;
			}
			ImportGroup importGroup = (ImportGroup)item.Value;
			if (importGroup.Resolved == TriState.NA)
			{
				if (EnsureGroup(importGroup.Name, importGroup.Description, importGroup.Owner, importGroup.OwnerIsUser, importGroup.SelfOwner, importGroup.RequestToJoinLeaveEmailSetting, importGroup.Flags, importGroup.Members, (int)item.Key, out idNew))
				{
					importGroup.Resolved = TriState.True;
					importGroup.DestId = idNew;
				}
				else
				{
					importGroup.Resolved = TriState.False;
				}
			}
		}
	}

	internal void FixBrokenRelatedItems()
	{
		foreach (RelatedItemsItemInfo itemsWithRelatedItem in ItemsWithRelatedItems)
		{
			SPWeb web = GetWeb(itemsWithRelatedItem.WebId);
			SPList list = GetList(web, itemsWithRelatedItem.ListId);
			SPListItem itemById = list.GetItemById(itemsWithRelatedItem.ItemId);
			if (!itemById.Fields.Contains(SPBuiltInFieldId.RelatedItems))
			{
				continue;
			}
			string text = itemById[SPBuiltInFieldId.RelatedItems] as string;
			List<SerializedRelatedItem> list2 = RelatedItemManager.DeserializeRelatedItems(text);
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			foreach (SerializedRelatedItem item in list2)
			{
				Guid guid = Guid.Empty;
				if (item.WebId != null && Guid.TryParse(item.WebId, out var result))
				{
					guid = GetTargetId(result);
				}
				Guid guid2 = Guid.Empty;
				Guid result2;
				if (item.ListId == null)
				{
					guid2 = list.ID;
				}
				else if (Guid.TryParse(item.ListId, out result2))
				{
					guid2 = GetTargetId(result2);
				}
				if (guid != Guid.Empty && item.WebId != guid.ToString() && item.ListId != guid2.ToString())
				{
					item.ListId = guid2.ToString();
					item.WebId = guid.ToString();
				}
				if (guid2 != Guid.Empty)
				{
					item.ItemId = GetTargetListItemId(guid2, item.ItemId);
				}
			}
			string text2 = RelatedItemManager.SerializeRelatedItems(list2);
			if (text2 != text)
			{
				bool isCopy = ImportSettings.MigrationType == SPMigrationType.Copy;
				itemById[SPBuiltInFieldId.RelatedItems] = text2;
				itemById.MigrationAddOrUpdate(bAddNew: false, bIsPublish: false, Guid.Empty, bNoVersion: true, suppressAfterEvents: true, isCopy);
			}
		}
	}

	private ULSTraceLevel GetLogLevelForUserGroupLogs()
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)36004))
		{
			return ULSTraceLevel.Medium;
		}
		return ULSTraceLevel.Verbose;
	}
}
