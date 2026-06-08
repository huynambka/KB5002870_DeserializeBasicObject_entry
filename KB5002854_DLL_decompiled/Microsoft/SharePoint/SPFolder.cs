using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Folder", ServerTypeId = "{dbe8175a-505d-4eff-bec4-6c809709808b}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "ServerRelativeUrl", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})", OnQueryingMethodName = "OnQuerying", OnRESTfulQueryingMethodName = "OnRESTfulQuerying")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPFileSyncObject))]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPShareableByLinkObject))]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPShareableObject))]
[SubsetCallableType]
public class SPFolder : ISPShareableByLinkObject, ISPShareableObject, ISPFileSyncObject
{
	internal const string StorageMetricsPropertyName = "StorageMetrics";

	private SPFolderCollection m_Folders;

	private string m_strUncanonicalWebRelativeUrl;

	private SPResourcePath m_strWebRelativeUrl;

	private readonly SPWeb m_Web;

	internal object[,] m_Files;

	internal int m_NumberOfFiles;

	internal object[,] m_SubFolders;

	internal int m_NumberOfSubFolders;

	internal bool m_bFilesAndFoldersInited;

	private Guid m_parentListId;

	private bool m_bFetchedListId;

	private Guid m_containingDocLibId;

	private bool m_bFetchedContainingDocLib;

	private SPDocumentLibrary m_doclib;

	private Hashtable m_FileRefDict;

	private string m_FieldList;

	private Guid m_uniqueId;

	internal int m_Index;

	private object m_PropertyArray;

	private Hashtable m_htProperties;

	private ISet<string> m_indexedPropertyKeys;

	private SPListItem m_Item;

	private string m_strRedirectUrl;

	private SPAudit m_Audit;

	private SPFileCollection m_fileCollection;

	private SPFolderCollection m_folderCollection;

	private SPList m_parentList;

	private SPBasePermissions m_basePerms;

	private SPAuditMaskType? m_auditMask = null;

	private SPStorageMetrics m_storageMetrics;

	private SPFolderPropertyValues m_allProps;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPBasePermissions EffectiveRawPermissions
	{
		get
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			if (m_basePerms == SPBasePermissions.EmptyMask)
			{
				PropertiesCore(throwException: true);
			}
			if (m_basePerms == SPBasePermissions.EmptyMask)
			{
				ParentWeb.Request.GetSecurityInfo(SPResourcePath.ToStorePath(ParentWeb.Path), SPResourcePath.ToStorePath(Path), out var _, out var pEffectivePermMask, out var _, out var _);
				m_basePerms = (SPBasePermissions)pEffectivePermMask;
			}
			return m_basePerms | SPSecurity.PermissionsAdded.Permissions;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAuditMaskType EffectiveAuditMask
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			if (!m_auditMask.HasValue)
			{
				uint pAuditFlags = 0u;
				GetDirNameLeafName(out var dirName, out var leafName);
				ParentWeb.Request.ReadAuditFlags(SPResourcePath.ToStorePath(ParentWeb.Path), ParentWeb.Site.ID, SPResourcePath.ToStorePath(dirName), SPResourcePath.ToStorePath(leafName), 1, bEffectiveAuditMask: true, out pAuditFlags);
				m_auditMask = (SPAuditMaskType)pAuditFlags;
			}
			return m_auditMask.Value;
		}
	}

	[ClientCallable]
	public string ProgID => (string)Properties["vti_progid"];

	[ClientCallable]
	internal bool IsWOPIEnabled => SPWOPIHost.IsWOPIEnabled(string.Empty, ProgID, SPWOPIAction.Default);

	internal SPFolderCollection Folders
	{
		get
		{
			EnsureParentFolderCollection();
			return m_Folders;
		}
	}

	[ClientCallable]
	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
	public SPFolder ParentFolder
	{
		get
		{
			if (m_Folders == null)
			{
				int num = Path.DecodedUrl.LastIndexOf('/');
				if (-1 == num)
				{
					return m_Web.RootFolder;
				}
				string path = Path.DecodedUrl.Substring(0, num);
				return m_Web.GetFolder(SPResourcePath.FromDecodedUrl(path));
			}
			return m_Folders.Folder;
		}
	}

	public SPWeb ParentWeb => m_Web;

	[PoundPercentUnsafe(Message = "Use Path instead", ID = "c107c912-d595-4308-8b62-c898a2a31345", AlternateNotImplemented = false)]
	public string Url
	{
		get
		{
			if (m_strUncanonicalWebRelativeUrl != null)
			{
				return m_strUncanonicalWebRelativeUrl;
			}
			return SPResourcePath.GetDecodedUrlOrDefault(Path);
		}
	}

	public SPResourcePath Path
	{
		get
		{
			EnsureWebRelativeUrl();
			return m_strWebRelativeUrl;
		}
	}

	[ClientCallable]
	public Guid UniqueId
	{
		get
		{
			if (m_htProperties != null)
			{
				string g = m_htProperties["vti_replid"].ToString().Substring(4);
				return new Guid(g);
			}
			EnsureUniqueId();
			return m_uniqueId;
		}
	}

	internal string ETag => (string)Properties["vti_etag"];

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
	string ISPFileSyncObject.ETag
	{
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
		get
		{
			return ETag;
		}
	}

	[ClientCallable]
	public int ItemCount
	{
		get
		{
			ThrowIfNullProperties();
			return (int)Properties["vti_folderitemcount"];
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, SetProperty = false)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPStorageMetrics StorageMetrics
	{
		get
		{
			if (m_storageMetrics == null)
			{
				ThrowIfNullProperties();
				m_storageMetrics = new SPStorageMetrics(Convert.ToInt64(Properties["vti_storagemetricstotalsize"], CultureInfo.InvariantCulture), (Properties["vti_storagemetricslastmodified"] == null) ? DateTime.MinValue : DateTime.SpecifyKind((DateTime)Properties["vti_storagemetricslastmodified"], DateTimeKind.Utc), Convert.ToInt64(Properties["vti_storagemetricstotalfilestreamsize"], CultureInfo.InvariantCulture), Convert.ToInt64(Properties["vti_storagemetricstotalfilecount"], CultureInfo.InvariantCulture));
			}
			return m_storageMetrics;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	public string Name => System.IO.Path.GetFileName(Url);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94", AlternateNotImplemented = false)]
	public string ServerRelativeUrl
	{
		get
		{
			if (SPResourcePath.GetDecodedUrlOrDefault(m_Web.ServerRelativePath) == "/")
			{
				return m_Web.ServerRelativeUrl + Url;
			}
			return m_Web.ServerRelativeUrl + "/" + Url;
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public SPResourcePath ServerRelativePath
	{
		get
		{
			if (SPResourcePath.GetDecodedUrlOrDefault(m_Web.ServerRelativePath) == "/")
			{
				return SPResourcePath.Concat(m_Web.ServerRelativePath, Path);
			}
			return SPResourcePath.Concat(m_Web.ServerRelativePath, SPResourcePath.DirectorySeparator, Path);
		}
	}

	internal string CanonicalId => SPObjectFactory.GetFolderCanonicalId(this);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	[PoundPercentUnsafe("Use WelcomePagePath/WelcomePageParameters instead", "75e6afcb-c3c8-46ca-b73a-22d40f900486")]
	public string WelcomePage
	{
		get
		{
			ThrowIfNullProperties();
			if (m_strRedirectUrl == null)
			{
				string text = (string)Properties["vti_welcomepage"];
				if (text == null)
				{
					text = string.Empty;
				}
				m_strRedirectUrl = text;
			}
			return m_strRedirectUrl;
		}
		set
		{
			string text = null;
			SPResourcePath welcomePagePath = null;
			string welcomePageParams = null;
			if (ParentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb) && !ParentWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					WelcomePage = value;
					Update();
					return;
				}
			}
			if (value != null && value != string.Empty)
			{
				bool flag = false;
				int num = int.MaxValue;
				int num2 = int.MaxValue;
				int num3 = value.IndexOf("..");
				if (num3 > 0)
				{
					int num4 = value.IndexOf('?');
					if (num4 >= 0)
					{
						num = num4;
					}
					if (num3 < num)
					{
						num4 = value.IndexOf('#');
						if (num4 >= 0)
						{
							num2 = num4;
						}
					}
				}
				if (num3 < 0 || num3 > num || num3 > num2)
				{
					bool isFullUrl = false;
					text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(value, includeQueryString: true, out isFullUrl);
					if (!isFullUrl && text[0] != '/')
					{
						flag = true;
					}
				}
				if (!flag)
				{
					throw new ArgumentException(SPResource.GetString("InvalidWelcomePage"));
				}
				ExtractWelcomePageParts(text, out welcomePagePath, out welcomePageParams);
			}
			else
			{
				text = string.Empty;
				welcomePagePath = SPResourcePath.EmptyPath;
				welcomePageParams = string.Empty;
			}
			SetWelcomePage(welcomePagePath, welcomePageParams);
			Properties["vti_welcomepage"] = text;
			m_strRedirectUrl = text;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPResourcePath WelcomePagePath
	{
		get
		{
			ThrowIfNullProperties();
			string path = (string)Properties["vti_welcomepagepath"];
			return SPResourcePath.FromDecodedUrl(path) ?? SPResourcePath.EmptyPath;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal string WelcomePageParameters
	{
		get
		{
			ThrowIfNullProperties();
			return (string)Properties["vti_welcomepagequery"];
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFileCollection Files
	{
		get
		{
			if (m_fileCollection == null)
			{
				m_fileCollection = new SPFileCollection(m_Web, this);
			}
			return m_fileCollection;
		}
	}

	[ClientCallable(Name = "Folders")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public SPFolderCollection SubFolders
	{
		get
		{
			if (m_folderCollection == null)
			{
				m_folderCollection = new SPFolderCollection(m_Web, this);
			}
			return m_folderCollection;
		}
	}

	[ClientCallableProperty(Name = "Activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPActivityEntitySet Activities
	{
		get
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetFolderActivities))
			{
				return null;
			}
			Dictionary<string, object> properties = new Dictionary<string, object>();
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPFolder.Activities", TaggingUtilities.ReserveTag(21780160u), TaggingUtilities.ReserveTag(21780161u), TaggingUtilities.ReserveTag(21780162u), SPLogType.Engagement, properties);
			SPActivityEntitySet sPActivityEntitySet = null;
			try
			{
				CheckPermissions(SPBasePermissions.ViewListItems);
				sPActivityEntitySet = new SPActivityEntitySet(this);
				sPReliabilityMonitor.Success(properties);
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21780163u), ex);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(21780164u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFolder.Activities: Exception while getting SPFolder Activities. Exception: [{0}]", ex2);
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				throw;
			}
			return sPActivityEntitySet;
		}
	}

	public Guid ContainingDocumentLibrary
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (!m_bFetchedContainingDocLib)
			{
				string containingList = m_Web.Request.GetContainingList(m_Web.Url, SPResourcePath.ToStorePath(Path), bFile: false, bIsDocLib: true);
				if (string.IsNullOrEmpty(containingList))
				{
					m_containingDocLibId = Guid.Empty;
				}
				else
				{
					m_containingDocLibId = new Guid(containingList);
				}
				m_bFetchedContainingDocLib = true;
			}
			return m_containingDocLibId;
		}
	}

	public bool RequiresCheckout => DocumentLibrary?.ForceCheckout ?? false;

	public SPDocumentLibrary DocumentLibrary
	{
		get
		{
			if (m_doclib == null)
			{
				Guid containingDocumentLibrary = ContainingDocumentLibrary;
				if (containingDocumentLibrary == Guid.Empty)
				{
					m_doclib = null;
				}
				else
				{
					m_doclib = ParentWeb.Lists.GetListById(containingDocumentLibrary, bThrowException: false) as SPDocumentLibrary;
				}
			}
			return m_doclib;
		}
	}

	[ClientCallable]
	public bool Exists
	{
		get
		{
			bool flag = false;
			try
			{
				Hashtable hashtable = PropertiesCore(throwException: false);
				return hashtable != null;
			}
			catch
			{
				return false;
			}
		}
	}

	[ClientCallable(Name = "ListItemAllFields")]
	public SPListItem Item
	{
		get
		{
			if (m_Item == null)
			{
				if (m_Folders == null)
				{
					m_Item = m_Web.GetItem(ServerRelativePath, false, false, false);
				}
				else
				{
					m_Item = m_Folders.Folder.GetItem(ServerRelativePath);
				}
			}
			return m_Item;
		}
	}

	public Hashtable Properties => PropertiesCore(throwException: false);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal ISet<string> IndexedPropertyKeys
	{
		get
		{
			if (m_indexedPropertyKeys == null)
			{
				m_indexedPropertyKeys = SPUtilityInternal.GetIndexedPropertyKeys(Properties);
			}
			return m_indexedPropertyKeys;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(Name = "Properties")]
	internal SPPropertyValues Properties_Client
	{
		get
		{
			ThrowIfNullProperties();
			if (m_allProps == null)
			{
				m_allProps = new SPFolderPropertyValues(this);
			}
			return m_allProps;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	public SPAudit Audit
	{
		get
		{
			if (m_Audit == null)
			{
				m_Audit = new SPAudit(m_Web, (m_Web.ServerRelativeUrl == "/") ? ("/" + Url) : (m_Web.ServerRelativeUrl + "/" + Url), SPAuditItemType.Folder, this);
			}
			return m_Audit;
		}
	}

	[ClientCallable]
	public DateTime TimeLastModified
	{
		get
		{
			ThrowIfNullProperties();
			return DateTime.SpecifyKind((DateTime)Properties["vti_timelastmodified"], DateTimeKind.Utc);
		}
	}

	internal DateTime? NextToLastTimeModified
	{
		get
		{
			ThrowIfNullProperties();
			DateTime? result = null;
			object obj = null;
			if ((obj = Properties["vti_nexttolasttimemodified"]) != null)
			{
				result = DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
			}
			return result;
		}
	}

	[ClientCallable]
	public DateTime TimeCreated
	{
		get
		{
			ThrowIfNullProperties();
			return DateTime.SpecifyKind((DateTime)Properties["vti_timecreated"], DateTimeKind.Utc);
		}
	}

	public Guid ParentListId
	{
		get
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			if (!m_bFetchedListId)
			{
				if (m_htProperties != null)
				{
					string text = (string)m_htProperties["vti_listid"];
					if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out m_parentListId))
					{
						m_bFetchedListId = true;
					}
				}
				if (!m_bFetchedListId)
				{
					string containingList = m_Web.Request.GetContainingList(m_Web.Url, SPResourcePath.ToStorePath(Path), bFile: false, bIsDocLib: false);
					if (string.IsNullOrEmpty(containingList))
					{
						m_parentListId = Guid.Empty;
					}
					else
					{
						m_parentListId = new Guid(containingList);
					}
				}
				m_bFetchedListId = true;
			}
			return m_parentListId;
		}
	}

	internal SPList ParentList
	{
		get
		{
			if (m_parentList != null)
			{
				return m_parentList;
			}
			m_parentList = m_Web.Lists[ParentListId];
			return m_parentList;
		}
	}

	internal SPList ParentListNoThrow
	{
		get
		{
			if (m_parentList != null)
			{
				return m_parentList;
			}
			m_parentList = m_Web.Lists.GetListById(ParentListId, bThrowException: false);
			return m_parentList;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94", "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	public IList<SPContentType> UniqueContentTypeOrder
	{
		get
		{
			if (ParentListId == Guid.Empty)
			{
				throw new InvalidOperationException();
			}
			ThrowIfNullProperties();
			string ids = (string)Properties["vti_contenttypeorder"];
			return GetContentTypes(ids);
		}
		set
		{
			if (ParentListId == Guid.Empty)
			{
				throw new InvalidOperationException();
			}
			if (value == null)
			{
				Properties["vti_contenttypeorder"] = null;
				return;
			}
			if (value.Count == 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			StringBuilder stringBuilder = new StringBuilder();
			List<SPContentType> list = new List<SPContentType>();
			foreach (SPContentType item in value)
			{
				SPContentType sPContentType = ParentList.ContentTypes[item.Id];
				if (sPContentType == null || !sPContentType.IsAllowedInContentTypeOrder)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (list.Contains(sPContentType))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				list.Add(sPContentType);
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(sPContentType.Id.ToString());
			}
			if (ServerRelativeUrl == ParentList.RootFolderUrl)
			{
				ParentList.ContentTypes.Reorder(list);
			}
			Properties["vti_contenttypeorder"] = stringBuilder.ToString();
			m_Web.ResetContentTypeOrderCache();
		}
	}

	[ClientCallableProperty(Name = "UniqueContentTypeOrder", ExcludeFromDefaultRetrieve = true)]
	internal IList<SPContentTypeId> UniqueContentTypeOrder_Client
	{
		get
		{
			IList<SPContentType> uniqueContentTypeOrder = UniqueContentTypeOrder;
			if (uniqueContentTypeOrder == null)
			{
				return null;
			}
			List<SPContentTypeId> list = new List<SPContentTypeId>();
			foreach (SPContentType item in uniqueContentTypeOrder)
			{
				list.Add(item.Id);
			}
			return list;
		}
		[ClientCallableExceptionConstraint(FixedId = "4", Condition = "Operation is not valid due to the current state of the object.", ErrorType = typeof(InvalidOperationException))]
		set
		{
			if (ParentListId == Guid.Empty)
			{
				throw new InvalidOperationException();
			}
			if (value == null)
			{
				Properties["vti_contenttypeorder"] = null;
				return;
			}
			if (value.Count == 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			List<SPContentType> list = null;
			if (value != null)
			{
				list = new List<SPContentType>();
				foreach (SPContentTypeId item in value)
				{
					list.Add(ParentList.ContentTypes[item]);
				}
			}
			UniqueContentTypeOrder = list;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public IList<SPContentType> ContentTypeOrder
	{
		get
		{
			if (ParentListId == Guid.Empty)
			{
				throw new InvalidOperationException(SPResource.GetString("NotInList"));
			}
			IList<SPContentType> list = null;
			if (m_htProperties != null)
			{
				list = UniqueContentTypeOrder;
			}
			if (list == null || list.Count == 0)
			{
				string pbstrContentTypeOrder = m_Web.GetContentTypeOrder(ServerRelativeUrl);
				if (pbstrContentTypeOrder != null)
				{
					if (pbstrContentTypeOrder.Length == 0)
					{
						return ParentList.DefaultContentTypeOrder;
					}
					list = GetContentTypes(pbstrContentTypeOrder);
				}
				else
				{
					try
					{
						m_Web.Request.GetFolderContentTypeOrder(m_Web.Url, ServerRelativeUrl.Substring(1), out pbstrContentTypeOrder);
					}
					catch (Exception)
					{
					}
					if (pbstrContentTypeOrder != null)
					{
						list = GetContentTypes(pbstrContentTypeOrder);
					}
				}
			}
			if (list == null || list.Count == 0)
			{
				list = ParentList.DefaultContentTypeOrder;
			}
			return list;
		}
	}

	[ClientCallableProperty(Name = "ContentTypeOrder", ExcludeFromDefaultRetrieve = true)]
	internal IList<SPContentTypeId> ContentTypeOrder_Client
	{
		get
		{
			IList<SPContentType> contentTypeOrder = ContentTypeOrder;
			if (contentTypeOrder == null)
			{
				return null;
			}
			List<SPContentTypeId> list = new List<SPContentTypeId>();
			foreach (SPContentType item in contentTypeOrder)
			{
				list.Add(item.Id);
			}
			return list;
		}
	}

	SPWeb ISPShareableObject.Web
	{
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		get
		{
			return ParentWeb;
		}
	}

	bool ISPShareableByLinkObject.IsContainer
	{
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		get
		{
			return true;
		}
	}

	SPSecurableObject ISPShareableObject.Securable
	{
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		get
		{
			return Item;
		}
	}

	internal SPFolder(SPFolderCollection folders, int index)
	{
		m_Folders = folders;
		m_Index = index;
		m_strUncanonicalWebRelativeUrl = null;
		m_strWebRelativeUrl = SPResourcePath.FromDecodedUrl((string)m_Folders.Folder.m_SubFolders[0, m_Index]);
		m_Web = folders.Web;
		m_uniqueId = Guid.Empty;
	}

	[PoundPercentUnsafe("Use SPFolder(SPWeb web, SPResourcePath strUrl, bool bServerRel, Guid uniqueId) instead", ID = "773fef39-02e3-4df6-8c9e-fbdeaeac6121")]
	internal SPFolder(SPWeb web, string strUrl)
		: this(web, strUrl, bServerRel: false, Guid.Empty)
	{
	}

	internal SPFolder(SPWeb web, Guid uniqueId)
		: this(web, (SPResourcePath)null, bServerRel: false, uniqueId)
	{
	}

	[PoundPercentUnsafe("Use SPFolder(SPWeb web, SPResourcePath strUrl, bool bServerRel, Guid uniqueId) instead", ID = "fe3189ea-c047-4da2-8837-fc9834826767")]
	internal SPFolder(SPWeb web, string strUrl, bool bServerRel)
		: this(web, strUrl, bServerRel, Guid.Empty)
	{
	}

	[PoundPercentUnsafe("Use SPFolder(SPWeb web, SPResourcePath strUrl, bool bServerRel, Guid uniqueId) instead", ID = "0519bad9-131f-4d6f-aa17-f4d5bbc6eeec")]
	internal SPFolder(SPWeb web, string strUrl, bool bServerRel, Guid uniqueId)
	{
		m_Index = -1;
		m_Web = web;
		string text = null;
		m_strWebRelativeUrl = SPResourcePath.FromDecodedUrl(Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(m_strUncanonicalWebRelativeUrl = ((!bServerRel || strUrl == null) ? strUrl : m_Web.GetWebRelativeUrlFromUrl(strUrl)), includeQueryString: false));
		m_uniqueId = uniqueId;
	}

	internal SPFolder(SPWeb web, SPResourcePath strUrl, bool bServerRel, Guid uniqueId)
	{
		m_Index = -1;
		m_Web = web;
		m_strUncanonicalWebRelativeUrl = null;
		if (bServerRel && strUrl != null)
		{
			m_strWebRelativeUrl = m_Web.GetWebRelativeUrlFromUrl(strUrl, includeQueryString: true, canonicalizeUrl: false);
		}
		else
		{
			m_strWebRelativeUrl = strUrl;
		}
		m_uniqueId = uniqueId;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void Search_GetXml(XmlTextWriter w, bool securityOnly, ref string lastItemIdOnPage, int requestLoad, bool removeInvalidXmlChars, bool writeLastItemIdOnPageToOutput)
	{
		w.WriteStartElement("Folder");
		w.WriteStartElement("Metadata");
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			w.WriteStartElement("Scope".ToLowerInvariant());
			w.WriteAttributeString("ID".ToLowerInvariant(), ParentList.RoleAssignments.Id.ToString("B"));
			ParentList.RoleAssignments.GetXml(w, SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask);
			w.WriteEndElement();
		}
		w.WriteEndElement();
		int result;
		bool flag = int.TryParse(lastItemIdOnPage, out result);
		StringBuilder stringBuilder = new StringBuilder();
		if (flag)
		{
			if (lastItemIdOnPage != null && lastItemIdOnPage.Length > 0)
			{
				stringBuilder.Append("<Where><Gt><FieldRef Name=\"ID\"/><Value Type=\"Counter\">");
				stringBuilder.Append(lastItemIdOnPage);
				stringBuilder.Append("</Value></Gt></Where>");
			}
			stringBuilder.Append("<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>");
		}
		else
		{
			stringBuilder.Append("<OrderBy Override=\"TRUE\"><FieldRef Name=\"FileLeafRef\" /></OrderBy>");
		}
		uint num = ComputeRowLimit(ParentList, 4000u, requestLoad);
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = string.Empty;
		if (securityOnly)
		{
			sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ScopeId\" />";
		}
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.ListItemCollectionPosition = new SPListItemCollectionPosition(lastItemIdOnPage);
		sPQuery.RowLimit = num;
		sPQuery.Folder = this;
		sPQuery.DatesInUtc = true;
		sPQuery.IncludeAllUserPermissions = true;
		sPQuery.QueryThrottleMode = SPQueryThrottleOption.Override;
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.SearchCrawl;
		if (SPMeeting.IsMeetingWorkspaceWeb(ParentList.ParentWeb))
		{
			sPQuery.MeetingInstanceId = -1;
		}
		sPQuery.ExpandUserField = true;
		SPListItemCollection items = ParentList.GetItems(sPQuery);
		XmlHelperFlags target = XmlHelperFlags.SkipFieldsWithInvalidName | XmlHelperFlags.ForceBrowserRender | XmlHelperFlags.IncludeDenyMask | XmlHelperFlags.TrimScopes;
		target = target.SetFlag(XmlHelperFlags.AllowRichText, set: true);
		target = target.SetFlag(XmlHelperFlags.RemoveInvalidXmlChars, removeInvalidXmlChars);
		using (SPChunkedStringBuffer sPChunkedStringBuffer = items.GetXmlInternal(null, target))
		{
			sPChunkedStringBuffer.WriteRaw(w);
		}
		if (items.Count < num)
		{
			lastItemIdOnPage = null;
		}
		else if (flag)
		{
			lastItemIdOnPage = items[items.Count - 1].ID.ToString(CultureInfo.InvariantCulture);
		}
		else if (items.ListItemCollectionPosition != null)
		{
			lastItemIdOnPage = items.ListItemCollectionPosition.PagingInfo;
		}
		else
		{
			lastItemIdOnPage = null;
		}
		if (writeLastItemIdOnPageToOutput)
		{
			w.WriteElementString("LastItemIdOnPage", string.IsNullOrEmpty(lastItemIdOnPage) ? "" : lastItemIdOnPage);
		}
		w.WriteEndElement();
	}

	internal uint ComputeRowLimit(SPList spList, uint initialRowLimit, int requestLoad)
	{
		uint num = initialRowLimit;
		double num2 = 0.0;
		try
		{
			foreach (SPField field in spList.Fields)
			{
				if ((field.Type == SPFieldType.Lookup && !field.IsLookupToDocsField) || field.Type == SPFieldType.WorkflowStatus)
				{
					num2 += 1.0;
				}
			}
			if (num2 != 0.0)
			{
				num /= (uint)Math.Ceiling(0.4 * num2);
			}
			num = Math.Min(spList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation, num);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch
		{
			num = initialRowLimit;
		}
		num = (uint)(requestLoad * (int)num) / 100u;
		if (num < 1)
		{
			num = 1u;
		}
		return num;
	}

	internal static string BuildETag(Guid docId, int docVersion)
	{
		return SPFile.BuildETag(docId, docVersion, (ETagFlags)0);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void SetWelcomePage(SPResourcePath welcomePagePath, string welcomePageParameters)
	{
		if (SPResourcePath.IsNullOrEmpty(welcomePagePath) && !string.IsNullOrEmpty(welcomePageParameters))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(20465670u, ULSCat.msoulscat_WSS_General, "welcomePageParameters", typeof(ArgumentException));
		}
		if (!string.IsNullOrEmpty(welcomePageParameters) && welcomePageParameters[0] != '?' && welcomePageParameters[0] != '#')
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(20465671u, ULSCat.msoulscat_WSS_General, "welcomePageParameters", typeof(ArgumentException));
		}
		if (welcomePagePath != null && welcomePagePath.DecodedUrl.Length > SPGlobal.MAX_FULL_URL_LENGTH)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(20465672u, ULSCat.msoulscat_WSS_General, "welcomePagePath", typeof(ArgumentOutOfRangeException));
		}
		if (welcomePageParameters != null && welcomePageParameters.Length > 2048)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(20465673u, ULSCat.msoulscat_WSS_General, "welcomePageParameters", typeof(ArgumentOutOfRangeException));
		}
		Properties["vti_welcomepagepath"] = ((welcomePagePath != null) ? welcomePagePath.DecodedUrl : string.Empty);
		Properties["vti_welcomepagequery"] = welcomePageParameters ?? string.Empty;
		Properties["vti_welcomepage"] = SPResourcePath.GetDecodedUrlOrDefault(welcomePagePath) + welcomePageParameters;
	}

	[ClientCallable]
	public SPChangeCollection GetListItemChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
	{
		query.RequireSecurityTrim = true;
		return GetChangesPrivate(query, "SPFolderGetListItemChanges");
	}

	[ClientCallable]
	public SPChangeCollection GetChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
	{
		return GetChangesPrivate(query, "SPFolderGetChanges");
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	private SPChangeCollection GetChangesPrivate(SPChangeQuery query, string scenarioName)
	{
		if (ParentList == null)
		{
			throw new NotSupportedException();
		}
		uint startTag;
		uint successTag;
		uint tag;
		uint unexpectedFailureTag;
		if (RESTfulOperationContext.Current != null)
		{
			startTag = TaggingUtilities.ReserveTag(21504408u);
			successTag = TaggingUtilities.ReserveTag(21504409u);
			tag = TaggingUtilities.ReserveTag(21504410u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(21504411u);
		}
		else
		{
			startTag = TaggingUtilities.ReserveTag(21504412u);
			successTag = TaggingUtilities.ReserveTag(21504413u);
			tag = TaggingUtilities.ReserveTag(21504414u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(21504415u);
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag);
		try
		{
			SPListItem item = Item;
			if ((item != null && item.DoesUserHavePermissions(SPBasePermissions.OpenItems)) || (item == null && ParentList.DoesUserHavePermissions(SPBasePermissions.OpenItems)))
			{
				string text = SPResourcePath.ToDecodedUrl(ParentWeb.GetServerRelativeUrlFromUrl(Path, includeQueryString: true, canonicalizeUrl: false));
				if (text.StartsWith("/", StringComparison.InvariantCulture))
				{
					text = text.Substring(1);
				}
				query.PathLike = text;
				SPChangeCollection result = new SPChangeCollection(ParentList, query);
				query.PathLike = string.Empty;
				sPReliabilityMonitor.Success();
				return result;
			}
			throw new UnauthorizedAccessException();
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(tag, ex);
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	private void GetDirNameLeafName(out SPResourcePath dirName, out SPResourcePath leafName)
	{
		SPResourcePath fullOrRelativeUri = SPUtility.ServerRelativeUrlForStore(ParentWeb.GetServerRelativeUrlFromUrl(Path, includeQueryString: true, canonicalizeUrl: false));
		Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(fullOrRelativeUri, out dirName, out leafName);
	}

	internal bool CheckExists()
	{
		bool flag = false;
		try
		{
			SPResourcePath path = Path;
			Guid uniqueId = UniqueId;
			return path != null && uniqueId != Guid.Empty;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal bool CheckPermissions(SPBasePermissions mask)
	{
		return (EffectiveRawPermissions & mask) == mask;
	}

	internal void InitializeItem(SPListItem item)
	{
		if (m_Item == null && item != null)
		{
			m_Item = item;
		}
	}

	internal Hashtable PropertiesCore(bool throwException)
	{
		if (m_htProperties == null)
		{
			SPBasePermissions permMask = SPBasePermissions.EmptyMask;
			if (m_Folders == null)
			{
				m_PropertyArray = m_Web.GetFileOrFolderProperties(Path, (ListDocsFlags)8200, throwException, out permMask);
			}
			else
			{
				m_PropertyArray = m_Folders.Folder.m_SubFolders[1, m_Index];
				if (m_PropertyArray == m_Folders.Folder.m_SubFolders)
				{
					m_PropertyArray = m_Web.GetFileOrFolderProperties(Path, (ListDocsFlags)8, throwException, out permMask);
					if (m_PropertyArray != null)
					{
						m_Folders.Folder.m_SubFolders[1, m_Index] = m_PropertyArray;
					}
				}
				else if (m_Folders.Folder.m_SubFolders[2, m_Index] != null)
				{
					permMask = (SPBasePermissions)m_Folders.Folder.m_SubFolders[2, m_Index];
				}
			}
			if (m_PropertyArray != null)
			{
				m_htProperties = SPUtility.HashtableFromArray(m_PropertyArray);
			}
			m_basePerms = permMask;
		}
		return m_htProperties;
	}

	public void AddProperty(object key, object value)
	{
		Properties.Add(key, value);
	}

	public void DeleteProperty(object key)
	{
		Properties.Remove(key);
	}

	public void SetProperty(object key, object value)
	{
		Properties[key] = value;
	}

	public object GetProperty(object key)
	{
		return Properties[key];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
	void ISPFileSyncObject.Update(string matchingETag, Guid originatorId, bool updateNoVersion, bool useIncomingCreatedTime, out string newETag)
	{
		UpdateInternal(useIncomingLastModifiedTime: true, useIncomingCreatedTime, matchingETag, originatorId, updateNoVersion, out newETag);
	}

	[ClientCallable]
	public void Update()
	{
		string newETag = null;
		UpdateInternal(useIncomingLastModifiedTime: false, useIncomingCreatedTime: false, null, Guid.Empty, updateNoVersion: false, out newETag);
	}

	internal void Update(SPFolderUpdateInformation parameters)
	{
		string newETag = null;
		UpdateInternal(parameters.UseIncomingLastModifiedTime, parameters.UseIncomingCreatedTime, parameters.MatchingETag, parameters.OriginatorId, parameters.UpdateNoVersion, out newETag);
	}

	private void UpdateInternal(bool useIncomingLastModifiedTime, bool useIncomingCreatedTime, string matchingETag, Guid originatorId, bool updateNoVersion, out string newETag)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		newETag = null;
		if (m_htProperties != null)
		{
			if (m_indexedPropertyKeys != null)
			{
				SPUtilityInternal.SetIndexedPropertyKeys(m_htProperties, m_indexedPropertyKeys);
			}
			SPUtility.UpdateArrayFromHashtable(ref m_PropertyArray, m_htProperties);
			try
			{
				byte piLevel = 0;
				m_Web.Request.UpdateFileOrFolderProperties(SPResourcePath.ToStorePath(m_Web.Path), SPResourcePath.ToStorePath(Path), null, m_PropertyArray, fMigrationSemantics: false, fSystemUpdate: false, useIncomingLastModifiedTime, useIncomingCreatedTime, fIncrementItemVersion: true, matchingETag, ref originatorId, updateNoVersion, out newETag, out piLevel);
			}
			finally
			{
				DirtyThisFolderObject();
			}
		}
	}

	internal void UpdateOnImport(bool isCopy)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (m_htProperties != null)
		{
			SPUtility.UpdateArrayFromHashtable(ref m_PropertyArray, m_htProperties);
			try
			{
				byte piLevel = 0;
				string pbNewETag = null;
				Guid pgOriginatorId = Guid.Empty;
				m_Web.Request.UpdateFileOrFolderProperties(SPResourcePath.ToStorePath(m_Web.Path), SPResourcePath.ToStorePath(Path), null, m_PropertyArray, !isCopy, fSystemUpdate: false, isCopy, fUseIncomingCreatedTime: false, fIncrementItemVersion: true, null, ref pgOriginatorId, fUpdateNoVersion: false, out pbNewETag, out piLevel);
			}
			finally
			{
				DirtyThisFolderObject();
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	private void EnsureParentFolderCollection()
	{
		if (m_Folders == null)
		{
			m_Folders = ParentFolder.Folders;
			m_Index = m_Folders[Url].m_Index;
		}
	}

	[PoundPercentUnsafe(ID = "35390446-3e78-4804-b4e9-89d264392573", Message = "Use EnsureSubFolder(SPResourcePath) instead")]
	internal SPFolder EnsureSubFolder(string path)
	{
		SPFolder folder = ParentWeb.GetFolder(System.IO.Path.Combine(Url, path));
		SPFolder sPFolder = folder;
		List<SPFolder> list = new List<SPFolder>();
		while (!sPFolder.Exists)
		{
			list.Add(sPFolder);
			sPFolder = sPFolder.ParentFolder;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			sPFolder = sPFolder.SubFolders.Add(list[num].Url);
		}
		return sPFolder;
	}

	internal SPFolder EnsureSubFolder(SPResourcePath folderPath)
	{
		SPFolder folder = ParentWeb.GetFolder(SPUrlUtility.CombineUrl(Path, folderPath));
		SPFolder sPFolder = folder;
		List<SPFolder> list = new List<SPFolder>();
		while (!sPFolder.Exists)
		{
			list.Add(sPFolder);
			sPFolder = sPFolder.ParentFolder;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			sPFolder = sPFolder.SubFolders.Add(list[num].Path, null);
		}
		return sPFolder;
	}

	internal void InitializeProperties(object metainfo, SPBasePermissions permMask)
	{
		m_PropertyArray = metainfo;
		m_htProperties = SPUtility.HashtableFromArray(m_PropertyArray);
		m_basePerms = permMask;
		m_uniqueId = new Guid(m_htProperties["vti_replid"].ToString().Substring(4));
	}

	internal void EnsureFileFolderData()
	{
		if (!m_bFilesAndFoldersInited)
		{
			uint dwNumberOfFiles = 0u;
			uint dwNumberOfFolders = 0u;
			m_Web.GetFileAndFolderProperties(Path, ref m_Files, ref m_SubFolders, ref dwNumberOfFiles, ref dwNumberOfFolders);
			m_NumberOfFiles = (int)dwNumberOfFiles;
			m_NumberOfSubFolders = (int)dwNumberOfFolders;
			m_bFilesAndFoldersInited = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	public override string ToString()
	{
		return Url;
	}

	[PoundPercentUnsafe(Message = "Use MoveTo(SPResourcePath newPath) instead", ID = "fb9ac80d-8b22-4821-82aa-daac74ac39bd")]
	public void MoveTo(string strNewUrl)
	{
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, includeQueryString: true);
		SPResourcePath newPath = SPResourcePath.FromDecodedUrl(path);
		MoveCopyInternal(newPath, bIsCopy: false, null, Guid.Empty, out var _);
	}

	[ClientCallable(Name = "MoveTo")]
	[PoundPercentUnsafe(Message = "Use MoveTo(SPResourcePath newPath) instead", ID = "9f2b7895-67b6-48bf-af38-2228d276894c")]
	internal void MoveTo_Client(string newUrl)
	{
		if (string.IsNullOrEmpty(newUrl))
		{
			throw SPUtility.GetStandardArgumentNullException("newUrl");
		}
		MoveTo(newUrl);
	}

	[ClientCallable(Name = "MoveToUsingPath", IsBeta = true)]
	public void MoveTo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath newPath)
	{
		if (newPath == null || string.IsNullOrEmpty(newPath.DecodedUrl))
		{
			throw SPUtility.GetStandardArgumentNullException("newPath");
		}
		MoveCopyInternal(newPath, bIsCopy: false, null, Guid.Empty, out var _);
	}

	[ClientCallable]
	[PoundPercentUnsafe(ID = "da151097-f801-4b38-b284-1d38edb149a7", Message = "AddSubFolder(SPResourcePath leafPath) instead")]
	internal void AddSubFolder(string leafName)
	{
		SPListItem sPListItem = ParentList.AddItem(Url, SPFileSystemObjectType.Folder, leafName);
		sPListItem["FileLeafRef"] = leafName;
		sPListItem["ContentType"] = SPUtility.GetLocalizedString("$Resources: core,Folder;", "core", ParentWeb.Language);
		sPListItem.Update();
	}

	[ClientCallable(Name = "AddSubFolderUsingPath", IsBeta = true)]
	internal void AddSubFolder([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath leafPath)
	{
		SPListItem sPListItem = ParentList.AddItem(Path, SPFileSystemObjectType.Folder, leafPath);
		sPListItem["FileLeafRef"] = leafPath;
		sPListItem["ContentType"] = SPUtility.GetLocalizedString("$Resources: core,Folder;", "core", ParentWeb.Language);
		sPListItem.Update();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
	void ISPFileSyncObject.MoveTo(SPResourcePath newUrl, string etagMatch, Guid originatorId, out string newETag, SPList list)
	{
		MoveCopyInternal(newUrl, bIsCopy: false, etagMatch, originatorId, out newETag);
	}

	[PoundPercentUnsafe("Use CopyTo(SPResourcePath) instead", "301ee094-77a4-4d33-8468-8482d7ccac28")]
	public void CopyTo(string strNewUrl)
	{
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, includeQueryString: true);
		SPResourcePath newPath = SPResourcePath.FromDecodedUrl(path);
		CopyTo(newPath);
	}

	public void CopyTo(SPResourcePath newPath)
	{
		if (newPath == null)
		{
			throw new ArgumentNullException("newPath");
		}
		MoveCopyInternal(newPath, bIsCopy: true, null, Guid.Empty, out var _);
	}

	private void MoveCopyInternal(SPResourcePath newPath, bool bIsCopy, string etagMatch, Guid originatorId, out string newETag)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath webRelativeUrlFromUrl = m_Web.GetWebRelativeUrlFromUrl(newPath, includeQueryString: true, canonicalizeUrl: false);
		try
		{
			m_Web.Request.MoveUrl(m_Web.Url, SPResourcePath.ToStorePath(Path), SPResourcePath.ToStorePath(webRelativeUrlFromUrl), (MoveUrlFlags)(bIsCopy ? 2 : 0), etagMatch, ref originatorId, out newETag, fAllowNoExecuteWebFileUpdate: false);
			if (!bIsCopy)
			{
				m_strWebRelativeUrl = webRelativeUrlFromUrl;
				m_strUncanonicalWebRelativeUrl = null;
				m_uniqueId = Guid.Empty;
			}
		}
		finally
		{
			if (!bIsCopy)
			{
				DirtyThisFolderObject();
			}
			else
			{
				DirtyFolderCollection();
			}
		}
	}

	private void DirtyFolderCollection()
	{
		if (m_Folders != null)
		{
			m_Folders.SetParentFolderAsDirty();
			m_Folders = null;
			m_Index = -1;
		}
		DirtyThisFolderObject();
	}

	internal void DirtyThisFolderObject()
	{
		if (m_Folders != null)
		{
			m_Folders.Folder.m_SubFolders[1, m_Index] = m_Folders.Folder.m_SubFolders;
		}
		m_bFetchedContainingDocLib = false;
		m_doclib = null;
		m_bFetchedListId = false;
		m_bFilesAndFoldersInited = false;
		m_PropertyArray = null;
		m_htProperties = null;
		m_indexedPropertyKeys = null;
		m_Item = null;
		m_strRedirectUrl = null;
		m_basePerms = SPBasePermissions.EmptyMask;
		m_auditMask = null;
	}

	private Guid DeleteCore(DeleteOp deleteOp, bool deleteOnlyIfEmpty, string etagMatch, Guid originatorId, bool ignoreCompliancePolicy = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DeleteFlags val = (DeleteFlags)(deleteOnlyIfEmpty ? 1 : 0);
			if (!SPKillSwitch.IsActivated(new Guid("7a6b6437-f46f-4763-8cc9-4a94aef1d9c1"), "01/17/2018", "IgnoreComplianceInFolderDelete"))
			{
				val = (DeleteFlags)(val | (ignoreCompliancePolicy ? 8 : 0));
			}
			m_Web.Request.DeleteUrl(m_Web.Url, SPResourcePath.ToStorePath(Path), val, etagMatch, (uint)deleteOp, ref originatorId, out var pgDeleteTransactionId);
			return pgDeleteTransactionId;
		}
		finally
		{
			DirtyFolderCollection();
		}
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		DeleteCore(DeleteOp.Delete, deleteOnlyIfEmpty: false, null, Guid.Empty);
	}

	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public Guid Recycle()
	{
		return DeleteCore(DeleteOp.Recycle, deleteOnlyIfEmpty: false, null, Guid.Empty);
	}

	internal Guid Recycle(bool deleteOnlyIfEmpty, string etagMatch)
	{
		return DeleteCore(DeleteOp.Recycle, deleteOnlyIfEmpty, etagMatch, Guid.Empty);
	}

	internal Guid RecyclebyRetention(bool deleteOnlyIfEmpty, string etagMatch)
	{
		if (!SPImportContext.Current.IsRunning && !m_Web.CurrentUser.UserToken.IsSystemAccount)
		{
			ULS.SendTraceTag(34969036u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Recycle with ignoreCompliancePolicy for folder {0} by non-admin user", Url);
			throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin"));
		}
		ULS.SendTraceTag(34969037u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Recycle with ignoreCompliancePolicy for folder {0} by admin user", Url);
		return DeleteCore(DeleteOp.Recycle, deleteOnlyIfEmpty, etagMatch, Guid.Empty, ignoreCompliancePolicy: true);
	}

	internal void TryRecycle(bool deleteOnlyIfEmpty, string etagMatch, Guid originatorId)
	{
		DeleteCore(DeleteOp.TryRecycle, deleteOnlyIfEmpty, etagMatch, originatorId);
	}

	public SPResourcePath GetUniqueFilename(SPResourcePath filename, SPResourcePath uniquifierPrefix, SPResourcePath uniquifierSuffix)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (uniquifierPrefix == null)
		{
			throw SPUtility.GetStandardArgumentNullException("uniquifierPrefix");
		}
		if (uniquifierSuffix == null)
		{
			throw SPUtility.GetStandardArgumentNullException("uniquifierSuffix");
		}
		if (uniquifierPrefix.DecodedUrl.Length > SPConstants.MaxFileNameUniquifierPrefixSuffixLength)
		{
			throw SPUtility.GetStandardArgumentException("uniquifierPrefix");
		}
		if (uniquifierSuffix.DecodedUrl.Length > SPConstants.MaxFileNameUniquifierPrefixSuffixLength)
		{
			throw SPUtility.GetStandardArgumentException("uniquifierSuffix");
		}
		SPResourcePath serverRelativePath = ServerRelativePath;
		serverRelativePath = SPResourcePath.FromDecodedUrl(serverRelativePath.DecodedUrl.TrimStart('/'));
		StorePath spLeafName = SPResourcePath.ToStorePath(filename);
		try
		{
			m_Web.Request.GetUniqueFilename(SPResourcePath.ToStorePath(serverRelativePath), SPResourcePath.ToStorePath(uniquifierPrefix), SPResourcePath.ToStorePath(uniquifierSuffix), ref spLeafName);
		}
		finally
		{
			filename = SPResourcePath.FromDecodedUrl(spLeafName.strPath);
		}
		return filename;
	}

	[PoundPercentUnsafe(Message = "Use GetUniqueFilename(SPResourcePath, SPResourcePath, SPResourcePath) instead", ID = "a87ae0f8-dfb2-4a68-b320-d94a97bd1f34")]
	internal string GetUniqueFilename(string filename, string uniquifierPrefix, string uniquifierSuffix)
	{
		return SPResourcePath.GetDecodedUrlOrDefault(GetUniqueFilename(SPResourcePath.FromDecodedUrlUnsafe(filename), SPResourcePath.FromDecodedUrlUnsafe(uniquifierPrefix), SPResourcePath.FromDecodedUrlUnsafe(uniquifierSuffix)));
	}

	private void InitializeCorrespondingItems(params string[] fields)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if (fields != null && fields.Length > 0)
		{
			foreach (string text2 in fields)
			{
				if (text2 != null)
				{
					text += text2;
				}
			}
		}
		if (m_FieldList != text)
		{
			if (m_FileRefDict != null)
			{
				ULS.SendTraceTag(942957170u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFolder.InitializeCorrespondingItems: hash table invalidated");
			}
			m_FieldList = text;
			m_FileRefDict = null;
		}
		if (m_FileRefDict != null)
		{
			return;
		}
		string viewFields = null;
		string containingList = m_Web.Request.GetContainingList(m_Web.Url, SPResourcePath.ToStorePath(Path), bFile: false, bIsDocLib: false);
		if (string.IsNullOrEmpty(containingList))
		{
			throw new SPException(SPResource.GetString("NotInList"));
		}
		SPList sPList = m_Web.Lists[new Guid(containingList)];
		if (fields != null && fields.Length > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text3 in fields)
			{
				if (text3 != null)
				{
					stringBuilder.Append("<FieldRef Name=\"" + text3 + "\"/>");
				}
			}
			foreach (SPField field in sPList.Fields)
			{
				bool flag = false;
				foreach (string text4 in fields)
				{
					if (text4 == field.InternalName)
					{
						flag = true;
						break;
					}
				}
				if (!flag && field.MustFetchByDefault)
				{
					stringBuilder.Append("<FieldRef Name=\"");
					stringBuilder.Append(field.InternalName);
					stringBuilder.Append("\"/>");
				}
			}
			viewFields = stringBuilder.ToString();
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Folder = this;
		sPQuery.ViewAttributes = "ModerationType=\"Moderator\"";
		sPQuery.ViewFields = viewFields;
		SPListItemCollection items = sPList.GetItems(sPQuery);
		m_FileRefDict = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		foreach (SPListItem item in items)
		{
			m_FileRefDict[item["FileRef"].ToString()] = item;
		}
	}

	private void EnsureWebRelativeUrl()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (m_strWebRelativeUrl != null)
		{
			return;
		}
		if (!SPFarm.CheckFlag((ServerDebugFlags)2026) && m_Web.Site.ContentDatabase.SupportsGetSecureUrlForDocId)
		{
			Guid pguidListId;
			int plItemId;
			StorePath pathByUniqueId = m_Web.Request.GetPathByUniqueId(SPResourcePath.ToStorePath(m_Web.Path), ref m_uniqueId, out pguidListId, out plItemId);
			if (pathByUniqueId.strPath != null)
			{
				m_strWebRelativeUrl = m_Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, SPResourcePath.FromDecodedUrl(pathByUniqueId.strPath)), includeQueryString: true, canonicalizeUrl: false);
			}
			return;
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, m_Web))
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetUrlDocId(m_Web.Site.ID, m_Web.ID, m_uniqueId))
			{
				using SqlDataReader sqlDataReader = m_Web.Site.SqlSession.ExecuteReader(sPSqlCommand);
				if (sqlDataReader.Read())
				{
					SPResourcePath sPResourcePath = SPResourcePath.FromDecodedUrl(sqlDataReader.GetString(0));
					string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(sPResourcePath);
					SPResourcePath sPResourcePath2 = SPResourcePath.FromDecodedUrl(sqlDataReader.GetString(1));
					if (decodedUrlOrDefault.Length == 0)
					{
						m_strWebRelativeUrl = m_Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, sPResourcePath2), includeQueryString: true, canonicalizeUrl: false);
					}
					else
					{
						m_strWebRelativeUrl = m_Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, sPResourcePath, SPResourcePath.DirectorySeparator, sPResourcePath2), includeQueryString: true, canonicalizeUrl: false);
					}
					m_strUncanonicalWebRelativeUrl = null;
				}
			}
			if (m_strWebRelativeUrl == null)
			{
				throw new FileNotFoundException();
			}
		}
	}

	private void EnsureUniqueId()
	{
		if (m_uniqueId != Guid.Empty)
		{
			return;
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, m_Web))
		{
			SPResourcePath fullOrRelativeUri = SPUtility.ServerRelativeUrlForStore(m_Web.GetServerRelativeUrlFromUrl(m_strWebRelativeUrl, includeQueryString: true, canonicalizeUrl: false));
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(fullOrRelativeUri, out var dirName, out var leafName);
			SqlParameter DocId;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocIdUrl(m_Web.Site.ID, SPResourcePath.GetDecodedUrlOrDefault(dirName), SPResourcePath.GetDecodedUrlOrDefault(leafName), out DocId))
			{
				m_Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
				if (sPSqlCommand.ReturnValue == 0 && !(DocId.Value is DBNull))
				{
					m_uniqueId = (Guid)DocId.Value;
				}
			}
			if (m_uniqueId == Guid.Empty)
			{
				throw new FileNotFoundException();
			}
		}
	}

	internal SPListItem GetItem(string strFileRef, params string[] fields)
	{
		InitializeCorrespondingItems(fields);
		return (SPListItem)m_FileRefDict[strFileRef];
	}

	internal SPListItem GetItem(SPResourcePath strFileRef, params string[] fields)
	{
		return GetItem(SPResourcePath.GetDecodedUrlOrDefault(strFileRef), fields);
	}

	private IList<SPContentType> GetContentTypes(string ids)
	{
		if (ids == null || ids.Length == 0)
		{
			return null;
		}
		SPContentTypeCollection contentTypes = ParentList.ContentTypes;
		IList<SPContentType> list = new List<SPContentType>();
		string[] array = ids.Split(',');
		foreach (string id in array)
		{
			SPContentType sPContentType = contentTypes[new SPContentTypeId(id)];
			if (sPContentType != null && sPContentType.IsAllowedInContentTypeOrder)
			{
				list.Add(sPContentType);
			}
		}
		return list;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	SharingLinkInfo ISPShareableByLinkObject.ShareByLink(SPShareSettings settings)
	{
		return SPShareByLinkImplementation.ShareByLink(this, settings);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	string ISPShareableByLinkObject.ShareByLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
	{
		return SPShareByLinkImplementation.ShareByLink(this, bReadWrite, type, expiration, out sharingLinkInfo);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	void ISPShareableByLinkObject.UnshareLink(SharingLinkKind kind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options)
	{
		SPShareByLinkImplementation.UnshareLink(this, kind, shareId, options);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	void ISPShareableByLinkObject.UnshareLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options)
	{
		SPShareByLinkImplementation.UnshareLink(this, bReadWrite, type, options);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	string ISPShareableByLinkObject.GetSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SharingLinkInfo sharingLinkInfo)
	{
		return SPShareByLinkImplementation.GetSharingLink(this, bReadWrite, type, roleAssignments, out sharingLinkInfo);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	SharingLinkInfo ISPShareableByLinkObject.GetSharingLink(SharingLinkKind kind, Guid? shareId, SPRoleAssignmentCollection roleAssignments)
	{
		return SPShareByLinkImplementation.GetSharingLink(this, kind, shareId, roleAssignments);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanManageSharingLink(bool bReadWrite)
	{
		return SPShareByLinkImplementation.CanManageSharingLink(this, bReadWrite, SPShareByLinkHelper.SharingType.Default);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanManageSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type)
	{
		return SPShareByLinkImplementation.CanManageSharingLink(this, bReadWrite, type);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanManageSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink)
	{
		ShareByLinkFailureReason failureReason;
		return SPShareByLinkImplementation.CanManageSharingLink(this, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out failureReason);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanGetSharingLink(bool bReadWrite)
	{
		return SPShareByLinkImplementation.CanGetSharingLink(this, bReadWrite, SPShareByLinkHelper.SharingType.Default);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanGetSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type)
	{
		return SPShareByLinkImplementation.CanGetSharingLink(this, bReadWrite, type);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanGetSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink)
	{
		ShareByLinkFailureReason failureReason;
		return SPShareByLinkImplementation.CanGetSharingLink(this, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out failureReason);
	}

	private void ThrowIfNullProperties()
	{
		if (Properties == null)
		{
			throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound"));
		}
	}

	[PoundPercentUnsafe(ID = "b91496fa-3c7b-4c6b-90b3-93ce91c45d13", AlternateNotImplemented = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string GetWOPILegacySupportUrl(SPWOPIFrameAction action)
	{
		return SPWOPIHost.GetWOPIRestrictedTargetUrl(this, action);
	}

	internal void OnRESTfulQuerying(RESTfulQuery query)
	{
		if (query != null && query.ShouldSelectProperty("StorageMetrics", excludeFromDefaultRetrieval: true))
		{
			m_Web.IncludeStorageMetrics = true;
		}
	}

	internal void OnQuerying(ClientQuery query, ClientQuery childItemQuery)
	{
		if (query != null && query.ContainsProperty("StorageMetrics"))
		{
			m_Web.IncludeStorageMetrics = true;
		}
	}

	private void ExtractWelcomePageParts(string url, out SPResourcePath welcomePagePath, out string welcomePageParams)
	{
		welcomePageParams = string.Empty;
		welcomePagePath = SPResourcePath.EmptyPath;
		if (url.Length <= 0)
		{
			return;
		}
		int num = url.Length;
		int num2 = url.IndexOf('?');
		if (num2 < 0)
		{
			num2 = url.IndexOf('#');
		}
		if (num2 >= 0)
		{
			num = num2;
		}
		if (num > SPGlobal.MAX_FULL_URL_LENGTH)
		{
			welcomePagePath = SPResourcePath.FromDecodedUrl(url.Substring(0, SPGlobal.MAX_FULL_URL_LENGTH));
		}
		else
		{
			if (num <= 0)
			{
				return;
			}
			welcomePagePath = SPResourcePath.FromDecodedUrl(url.Substring(0, num));
			if (num2 >= 0)
			{
				int num3 = url.Length - num2;
				if (num3 > 2048)
				{
					num3 = 2048;
				}
				welcomePageParams = url.Substring(num2, num3);
			}
		}
	}
}
