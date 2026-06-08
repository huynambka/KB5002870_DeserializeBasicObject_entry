using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.ExceptionServices;
using System.Web;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.FileServices.CommandsApi;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.SitesApi;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.UserActions;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "item", RequiredRight = ResourceRight.None, ServerTypeId = "0CE7A424-4830-4133-B93F-786FC49CAE1A", ClientLibraryTargets = ClientLibraryTargets.RESTful, EntityKeyPropertyNames = "Id", ETagPropertyName = "ETagForUpdate", ObjectUrlPathPropertyName = "UrlPath", DeleteMethodClientName = "DeleteObject", PatchUpdateMethodClientName = "PatchObject", PutUpdateMethodClientName = "PutObject")]
internal sealed class FileSystemItem : BaseItem, IDisposable, IEntityTagComparer
{
	private enum CheckInAsType
	{
		Draft,
		Published
	}

	private const string SiteAppPrincipalsKey = "Microsoft.FileServices.FileSystemItem.SiteAppPrincipals";

	internal static readonly Guid ParentReferenceKillSwitch = new Guid("D2A6FC78-9C81-4EDA-8BAB-407159BD7D77");

	internal static readonly Guid UseSiteAppPrincipalsCache = new Guid("00952D9C-6F4B-4892-8633-FDBE011621FB");

	internal static readonly Guid InviteModeKillSwitch = new Guid("1AC09928-B469-4376-8BF4-1F311C959116");

	internal static readonly Guid UniquelyPermissionedReturnsLinksKillswitch = new Guid("ADF2ED91-B628-47B7-80CF-F19B552B782B");

	internal static readonly Guid CommandsKillswitch = new Guid("0E121964-BB20-4273-B4A4-9D74739F4F85");

	internal static readonly Guid SkipOnDemandHashCalculationForOneNoteFilesKillswitch = new Guid("F653B510-B20C-4A96-9D4D-C7EAD32DE29D");

	private readonly Drive m_drive;

	private readonly ItemEntitySet m_entitySet;

	private readonly string m_pathForUpsert;

	private bool m_disposed;

	private bool m_shouldTryPopulateParentRef = true;

	private Uri m_urlPath;

	private SPListItem m_item;

	private ItemReference m_parentReference;

	private long? m_size;

	private bool? m_isFolder;

	private string m_url;

	private string m_serverRedirectedUrl;

	private string m_internalId;

	private string m_id;

	private string m_cTag;

	private string m_eTag;

	private string m_fileName;

	private Image m_imageFacet;

	private VideoFacet m_videoFacet;

	private Photo m_photoFacet;

	private IdentitySet m_createdBy;

	private IdentitySet m_modifiedBy;

	private IdentitySet m_sharedBy;

	private DateTime? m_createdDateTime;

	private DateTime? m_sharedDateTime;

	private DateTime? m_lastModifiedDateTime;

	private bool m_isRoot;

	private bool m_DirectoryIDFetched;

	private FormatsFacet m_formatsFacet;

	private FolderFacet m_folderFacet;

	private Lazy<FileFacet> m_fileFacet = DefaultLazyHelper<FileFacet>.Instance;

	private PackageFacet m_packageFacet;

	private SpecialFolderFacet m_specialFolderFacet;

	private SearchResultFacet m_searchResultFacet;

	private DeletedItemFacet m_deletedItemFacet;

	private RemoteItemFacet m_remoteItemFacet;

	private PublicationFacet m_publicationFacet;

	private DlpInfoFacet m_dlpInfoFacet;

	private Lazy<string> m_contentDownloadUrl = DefaultLazyHelper<string>.Instance;

	private MalwareFacet m_malwareFacet;

	private ITemplateGenerator m_globalTemplateGenerator;

	private ITemplateGenerator m_itemTemplateGenerator;

	private IRequestQueryInfo m_requestQueryInfo;

	private string m_templatedItemUrlKey;

	private string m_progId;

	private string m_listItemId;

	private bool m_isItemShared;

	private AnalyticsItem m_analyticsItem;

	private Dictionary<string, ProofTokenDetails> m_accessTokenInfoKeyedByUrl = new Dictionary<string, ProofTokenDetails>();

	private static readonly Guid PhotoFacetOnDeltaKillSwitch = Guid.Parse("a346d820-8c99-4ff1-9eaf-8d8a809f7b2e");

	private static readonly Guid LetSkySyncWrapperHandleLatestKillSwitch = Guid.Parse("a6c4ba6b-ab97-4e5d-bed5-3c4f925b0a20");

	private static readonly Guid SupportDollarFormatKillSwitch = Guid.Parse("83AE9926-D349-4205-8204-F9A82A2922EF");

	private static readonly Guid DoNotReloadSPFileOnUpdateKillSwitch = Guid.Parse("45A10551-A7F9-417D-9BD2-0E835732BF01");

	private static readonly Guid SkipIRMChecksKillSwitch = Guid.Parse("BCBD0E98-AABD-44FE-BC34-696FB9E94F70");

	private static readonly Guid AllowProgIdUpdateFromVroomKillSwitch = Guid.Parse("f1637c1f-fe4e-4528-8a93-70f0b8ea84f8");

	private static readonly Guid GetTargetUrlExaminesSharePointIdsKillSwitch = Guid.Parse("aca2aedb-cb43-4379-9126-141d555fada8");

	private static readonly Guid AllowVersionSuppressionKillSwitch = Guid.Parse("cd436d3a-d44e-4d83-ab34-f5c582e93dd3");

	private static readonly Guid RemoveClientTimestampsKillSwitch = Guid.Parse("1362f3e5-af9d-448f-9091-86b6b8485a78");

	private static readonly Guid AddGlbAndHtmlFormatSupportKillSwitch = Guid.Parse("f8473448-ddfb-49f4-9a29-80203201c00d");

	internal Guid UniqueId { get; set; }

	internal string InternalWebUrl { get; set; }

	internal Guid SiteId { get; set; }

	internal Guid WebId { get; set; }

	internal Guid ListId { get; set; }

	internal string RemoteSiteUrl { get; private set; }

	internal string PdfConversionUrl { get; private set; }

	internal string OfficeFragmentGenerate { get; private set; }

	internal string OfficeBundleGenerate { get; private set; }

	[ClientCallableProperty(Name = "id", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public override string Id
	{
		get
		{
			if (m_id == null)
			{
				if (IsRoot && List != null)
				{
					m_id = FileServiceHelper.EncodeId(List.ParentWeb.Site.ID, List.ParentWeb.ID, FileServiceConstants.FileItemRootIdGuid);
				}
				else if (Item != null)
				{
					m_id = FileServiceHelper.EncodeId(Item.ParentList.ParentWeb.Site.ID, Item.ParentList.ParentWeb.ID, Item.UniqueId);
				}
			}
			return m_id;
		}
	}

	[ClientCallableProperty(Name = "cTag", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string CTag
	{
		get
		{
			if (m_cTag == null && Item != null)
			{
				m_cTag = BuildCTag(Item.UniqueId, Item.ContentVersion);
			}
			return m_cTag;
		}
	}

	public override string ETag
	{
		get
		{
			if (m_eTag == null)
			{
				if (IsRoot)
				{
					m_eTag = null;
				}
				else if (Item != null)
				{
					m_eTag = Item.ETag;
				}
			}
			return m_eTag;
		}
	}

	[ClientCallableProperty(Name = "malware", RequiredRight = ResourceRight.None, SetProperty = false)]
	public MalwareFacet Malware => m_malwareFacet;

	public override string Name
	{
		get
		{
			if (NameInternal == null)
			{
				return null;
			}
			if (SPUtility.NeedsClientFileRestore(NameInternal))
			{
				return SPUtility.GetOriginalClientFilename(NameInternal, false);
			}
			return NameInternal;
		}
		set
		{
		}
	}

	public override string WebUrl
	{
		get
		{
			string text = m_serverRedirectedUrl;
			if (string.IsNullOrEmpty(text) && Item != null)
			{
				text = Item.ServerRedirectedUrl;
			}
			if (FeatureHelper.Instance.IsKilled(FileServiceConstants.NonClientFileRestoreKillSwitch, "08/29/2016", "NonClientFileRestoreKillSwitch"))
			{
				if (string.IsNullOrEmpty(text))
				{
					text = Url;
				}
				if (text == null)
				{
					return null;
				}
				if (SPUtility.NeedsClientFileRestore(text))
				{
					text = SPUtility.GetOriginalClientFilename(text, false);
				}
				return SPHttpUtility.UrlPathEncode(text, false, true, true);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPHttpUtility.UrlPathEncode(Url, false, true, true);
			}
			return text;
		}
	}

	public string Url
	{
		get
		{
			if (m_url == null)
			{
				if (IsRoot)
				{
					m_url = SPUrlUtility.CombineUrl(List.ParentWeb.Url, List.RootFolder.Url);
				}
				else if (Item != null)
				{
					m_url = SPUrlUtility.CombineUrl(Item.Web.Url, Item.Url);
				}
			}
			return m_url;
		}
	}

	[ClientCallableProperty(Name = "webDavUrl", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public string WebDavUrl
	{
		get
		{
			string text = Url;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (FeatureHelper.Instance.IsKilled(FileServiceConstants.NonClientFileRestoreKillSwitch, "08/29/2016", "NonClientFileRestoreKillSwitch") && SPUtility.NeedsClientFileRestore(text))
			{
				text = SPUtility.GetOriginalClientFilename(text, false);
			}
			return SPHttpUtility.UrlPathEncode(text, false, true, true);
		}
	}

	[ClientCallableProperty(Name = "openWith", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public OpenWithSet OpenWith => new OpenWithSet(this);

	[ClientCallableProperty(Name = "lastModifiedDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public override DateTime? LastModifiedDateTime
	{
		get
		{
			if (!m_lastModifiedDateTime.HasValue)
			{
				m_lastModifiedDateTime = (IsRoot ? new DateTime?(UtcDateTimeToUtcDateTime(List.LastItemModifiedDate)) : GetSkySyncDateTime("Modified"));
			}
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.ConvertMinValueDateTimeToNullKillSwitch, "20180329", "ConvertMinValueDateTimeToNullKillSwitch"))
			{
				DateTime? result = m_lastModifiedDateTime;
				if (result.GetValueOrDefault() == DateTime.MinValue)
				{
					result = null;
				}
				return result;
			}
			return m_lastModifiedDateTime.GetValueOrDefault();
		}
	}

	[ClientCallableProperty(Name = "specialFolder", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public SpecialFolderFacet SpecialFolderFacet
	{
		get
		{
			return m_specialFolderFacet;
		}
		set
		{
			m_specialFolderFacet = value;
		}
	}

	[ClientCallableProperty(Name = "folder", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public FolderFacet FolderFacet
	{
		get
		{
			return m_folderFacet;
		}
		set
		{
			m_folderFacet = value;
		}
	}

	[ClientCallableProperty(Name = "formats", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public FormatsFacet FormatsFacet
	{
		get
		{
			return m_formatsFacet;
		}
		set
		{
			m_formatsFacet = value;
		}
	}

	[ClientCallableProperty(Name = "file", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public FileFacet FileFacet
	{
		get
		{
			return m_fileFacet.Value;
		}
		set
		{
			m_fileFacet = new Lazy<FileFacet>(() => value);
		}
	}

	[ClientCallableProperty(Name = "deleted", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DeletedItemFacet DeletedItemFacet
	{
		get
		{
			return m_deletedItemFacet;
		}
		set
		{
			m_deletedItemFacet = value;
		}
	}

	[ClientCallableProperty(Name = "remoteItem", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public RemoteItemFacet RemoteItemFacet
	{
		get
		{
			return m_remoteItemFacet;
		}
		internal set
		{
			m_remoteItemFacet = value;
		}
	}

	[ClientCallableProperty(Name = "shared", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public SharedFacet SharedFacet { get; internal set; }

	[ClientCallableProperty(Name = "searchResult", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public SearchResultFacet SearchResultFacet
	{
		get
		{
			return m_searchResultFacet;
		}
		set
		{
			m_searchResultFacet = value;
		}
	}

	[ClientCallableProperty(Name = "publication", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public PublicationFacet PublicationFacet
	{
		get
		{
			if (m_publicationFacet == null && Item != null)
			{
				m_publicationFacet = new PublicationFacet(new Microsoft.FileServices.StsomWrappers.SPListItemWrapper(Item));
			}
			return m_publicationFacet;
		}
		set
		{
			m_publicationFacet = value;
		}
	}

	[ClientCallableProperty(Name = "createdBy", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public override IdentitySet CreatedBy
	{
		get
		{
			if (m_createdBy == null)
			{
				m_createdBy = (IsRoot ? null : GetIdentity(IdentityType.CreatedBy));
			}
			return m_createdBy;
		}
	}

	[ClientCallableProperty(Name = "lastModifiedBy", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public override IdentitySet LastModifiedBy
	{
		get
		{
			if (m_modifiedBy == null)
			{
				m_modifiedBy = (IsRoot ? null : GetIdentity(IdentityType.LastModifiedyBy));
			}
			return m_modifiedBy;
		}
	}

	[ClientCallableProperty(Name = "size", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public long Size
	{
		get
		{
			if (!m_size.HasValue)
			{
				if (IsRoot)
				{
					if (m_drive != null)
					{
						m_size = m_drive.List.RootFolder.StorageMetrics.TotalFileStreamSize;
					}
				}
				else if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.SizeAndModifiedFieldsKillSwitch, "01/24/2018", "SizeAndModifiedFieldsKillSwitch"))
				{
					m_size = GetInt64("SMTotalFileStreamSize");
				}
				else if (IsFolder)
				{
					m_size = GetInt64("SMTotalFileStreamSize");
				}
				else
				{
					m_size = GetInt64("File_x0020_Size");
				}
			}
			return m_size.GetValueOrDefault();
		}
	}

	[ClientCallableProperty(Name = "createdDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public override DateTime? CreatedDateTime
	{
		get
		{
			if (!m_createdDateTime.HasValue)
			{
				m_createdDateTime = (IsRoot ? new DateTime?(UtcDateTimeToUtcDateTime(List.Created)) : GetSkySyncDateTime("Created"));
			}
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.ConvertMinValueDateTimeToNullKillSwitch, "20180329", "ConvertMinValueDateTimeToNullKillSwitch"))
			{
				DateTime? result = m_createdDateTime;
				if (result.GetValueOrDefault() == DateTime.MinValue)
				{
					result = null;
				}
				return result;
			}
			return m_createdDateTime.GetValueOrDefault();
		}
	}

	[ClientCallableProperty(Name = "fileSystemInfo", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public FileSystemInfoFacet FileSystemInfo => new FileSystemInfoFacet(CreatedDateTime, LastModifiedDateTime);

	[ClientCallableProperty(Name = "analytics", RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None)]
	public AnalyticsItem Analytics
	{
		get
		{
			if (m_analyticsItem == null)
			{
				string text = string.Empty;
				Dictionary<string, object> properties = new Dictionary<string, object>();
				AnalyticsHelper.InitializeProperties(ref properties, this);
				if (Drive.Web.WebTemplateId == 54 || Drive.Web.WebTemplateId == 21)
				{
					text = AnalyticsHelper.GetDriveOwnerEmailWithElevatedFallback(Drive);
					m_analyticsItem = new AnalyticsItem(Drive.Id, Drive.Site.ID.ToString(), Drive.Web.ID.ToString(), Drive.List.ID.ToString(), Id, text, SharepointIds.TenantId, Name, isSiteApi: false, Drive.Web.WebTemplateId, properties, CreatedDateTime.GetValueOrDefault(), Drive.Site.GroupId);
				}
				else
				{
					m_analyticsItem = new AnalyticsItem(Drive.Id, Drive.Site.ID.ToString(), Drive.Web.ID.ToString(), Drive.List.ID.ToString(), Id, text, SharepointIds.TenantId, Name, isSiteApi: true, Drive.Web.WebTemplateId, properties, CreatedDateTime.GetValueOrDefault(), Drive.Site.GroupId);
				}
				AnalyticsHelper.UpdateProperties(ref properties, "OwnerEmail", text);
			}
			return m_analyticsItem;
		}
		set
		{
			m_analyticsItem = value;
		}
	}

	[ClientCallableProperty(Name = "activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal ActivityEntitySet Activities
	{
		get
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Expected O, but got Unknown
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected O, but got Unknown
			if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileSystemItemActivities))
			{
				return null;
			}
			ActivityEntitySet activityEntitySet = null;
			if (IsRoot)
			{
				return Drive.Activities;
			}
			if (IsFolder && Item.Folder != null)
			{
				SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.FileSystemItemActivitiesMonitoringData.APIName, TaggingUtilities.ReserveTag(35206304u), TaggingUtilities.ReserveTag(35206305u), TaggingUtilities.ReserveTag(35206306u), (Enum)(object)(SPComponentId)51, (Enum)(object)(SPFeatureId)149, (Enum)(object)(SPOperationId)1228, (SPLogType)0, (Dictionary<string, object>)null);
				try
				{
					try
					{
						activityEntitySet = new ActivityEntitySet(Item.Folder);
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(35206307u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileSystemItem.Activities: Exception while getting FileSystemItem Folder Activities. Exception: [{0}]", new object[1] { ex });
						Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DriveActivitiesMonitoringData, ex, val);
						if (ex2 != null)
						{
							throw ex2;
						}
						throw;
					}
					return activityEntitySet;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			SPReliabilityMonitor val2 = new SPReliabilityMonitor(MonitoringDataProvider.FileSystemItemActivitiesMonitoringData.APIName, TaggingUtilities.ReserveTag(23356499u), TaggingUtilities.ReserveTag(23356500u), TaggingUtilities.ReserveTag(23356501u), (Enum)(object)(SPComponentId)51, (Enum)(object)(SPFeatureId)149, (Enum)(object)(SPOperationId)1227, (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				try
				{
					activityEntitySet = new ActivityEntitySet(Item);
					((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(23356502u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileSystemItem.Activities: Exception while getting FileSystemItem Activities. Exception: [{0}]", new object[1] { ex3 });
					Exception ex4 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DriveActivitiesMonitoringData, ex3, val2);
					if (ex4 != null)
					{
						throw ex4;
					}
					throw;
				}
				return activityEntitySet;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	[ClientCallableProperty(Name = "description", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public override string Description
	{
		get
		{
			try
			{
				return (m_item != null && ((SPItem)m_item)["Description"] != null) ? ((SPItem)m_item)["Description"].ToString() : null;
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
	}

	[ClientCallableProperty(Name = "package", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public PackageFacet PackageFacet => m_packageFacet;

	public override ItemReference ParentReference
	{
		get
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			if (!FeatureHelper.Instance.IsKilled(ParentReferenceKillSwitch, "12/12/2017", "ParentReferenceKillSwitch") && !m_shouldTryPopulateParentRef)
			{
				return null;
			}
			if (m_parentReference == null)
			{
				if (IsRoot || (Item == null && EntitySet == null))
				{
					m_parentReference = null;
					if (Drive != null)
					{
						m_parentReference = new ItemReference
						{
							DriveId = Drive.Id
						};
					}
					if (Drive != null && m_parentReference != null)
					{
						string driveType = FileServiceHelper.GetDriveType(Drive.Web.WebTemplateId);
						if (!string.IsNullOrEmpty(driveType))
						{
							m_parentReference.DriveType = driveType;
						}
					}
				}
				else if (EntitySet != null && EntitySet.ParentItem != null)
				{
					m_parentReference = EntitySet.ParentItem;
				}
				else
				{
					SPFolder spFolder;
					try
					{
						spFolder = (((int)Item.FileSystemObjectType != 0) ? SPFolderWillRoundTripSql.ParentFolder : SPFileWillRoundTripSql.ParentFolder);
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(7647814u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileSystemItem.ParentInfo throw trying to get file or folder: {0}.", new object[1] { ex });
						throw;
					}
					m_parentReference = GetFolderItemReference(m_drive, spFolder, List.ParentWeb.Site.ID, List.ParentWeb.ID);
				}
			}
			return m_parentReference;
		}
	}

	[ClientCallableProperty(Name = "dataLossPrevention", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DlpInfoFacet DlpInfoFacet
	{
		get
		{
			try
			{
				if (m_dlpInfoFacet == null)
				{
					if (Item == null)
					{
						return null;
					}
					if (int.TryParse(Item.GetValue("_ip_UnifiedCompliancePolicyUIAction", false) as string, out var result))
					{
						m_dlpInfoFacet = new DlpInfoFacet((FileServiceConstants.DLPOptions.DlpType)result);
					}
				}
				return m_dlpInfoFacet;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21631386u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DlpInfoFacet threw an exception : {0}", new object[1] { ex.ToString() });
				return null;
			}
		}
	}

	[ClientCallableProperty(Name = "image", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Image ImageFacet
	{
		get
		{
			if (m_imageFacet == null)
			{
				m_imageFacet = (IsFolder ? null : Image.GetFromListItem(Item));
			}
			return m_imageFacet;
		}
	}

	[ClientCallableProperty(Name = "photo", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public Photo PhotoFacet
	{
		get
		{
			if (m_photoFacet == null)
			{
				m_photoFacet = (IsFolder ? null : Photo.GetPhoto(Item));
			}
			return m_photoFacet;
		}
	}

	[ClientCallableProperty(Name = "sharepointIds", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public SharepointIdFacet SharepointIds { get; internal set; }

	[ClientCallableInstanceAnnotation("content", "downloadUrl", "Returned with an Item that contains content to provide a URL for directly accessing said content.", "oneDrive.item")]
	public string ContentDownloadUrl
	{
		get
		{
			return m_contentDownloadUrl.Value;
		}
		set
		{
			m_contentDownloadUrl = new Lazy<string>(() => value);
		}
	}

	[ClientCallableInstanceAnnotation("oneDrive", "templateValues", "Template values needed to generate an item", "oneDrive.item")]
	public IDictionary<string, string> ItemTemplates
	{
		get
		{
			if (m_itemTemplateGenerator != null)
			{
				return m_itemTemplateGenerator.GetTemplateValues();
			}
			return null;
		}
	}

	[ClientCallableInstanceAnnotation("onedrive", "linkFeatures", "Client features that must be implemented to interact with the link", "linkFeatures")]
	public SharingLinkFeature[] LinkFeatures { get; set; }

	[ClientCallableProperty(Name = "video", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public VideoFacet VideoFacet
	{
		get
		{
			if (m_videoFacet == null && Item != null)
			{
				m_videoFacet = (IsFolder ? null : VideoFacet.GetFromListItem(new Microsoft.FileServices.StsomWrappers.SPListItemWrapper(Item)));
			}
			return m_videoFacet;
		}
	}

	[ClientCallableProperty(Name = "children", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public ItemEntitySet Children
	{
		get
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected O, but got Unknown
			if (!IsFolder)
			{
				return null;
			}
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ChildrenMonitoringData.APIName, TaggingUtilities.ReserveTag(7878418u), TaggingUtilities.ReserveTag(7878419u), TaggingUtilities.ReserveTag(7878420u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				SPFolder spFolder = (IsRoot ? List.RootFolder : SPFolderWillRoundTripSql);
				ItemEntitySet itemEntitySet = new ItemEntitySet(m_drive, List, ServerRelativeUrl, InternalId, FileSystemItemIdType.Path, GetFolderItemReference(m_drive, spFolder, List.ParentWeb.Site.ID, List.ParentWeb.ID), SPFolderWillRoundTripSql);
				itemEntitySet.IsChildren = true;
				ItemEntitySet result = itemEntitySet;
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return result;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ChildrenMonitoringData, e, val);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[ClientCallable(Name = "listItem", RequiredRight = ResourceRight.None)]
	public ListItem SitesApiListItem => new ListItem(Drive.SitesApiList, new Microsoft.FileServices.StsomWrappers.SPListItemWrapper(Item));

	internal Drive Drive => m_drive;

	[ClientCallableProperty(Name = "root", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public RootFacet Root
	{
		get
		{
			if (!IsRoot)
			{
				return null;
			}
			return new RootFacet();
		}
	}

	[ClientCallableProperty(Name = "thumbnails", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public ThumbnailSetEntitySet Thumbnails
	{
		get
		{
			throw new NotSupportedFileServiceException(MonitoringDataProvider.ThumbnailsMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Thumbnails are not supported in this environment.");
		}
	}

	[ClientCallableProperty(Name = "versions", RequiredRight = ResourceRight.None)]
	public ItemVersionEntitySet Versions
	{
		get
		{
			using (ComponentTracer.Create(ComponentId.Fsv2GetItemVersions, "Versions", "d:\\dbs\\el\\zlt\\dev\\spdx\\fsv2\\core\\FileSystemItem.cs", 2509))
			{
				if (IsFolder)
				{
					return null;
				}
				ULS.SendTraceTag(18614478u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "Getting versions for file [{0}]", new object[1] { Item.File.ServerRelativeUrl });
				return new ItemVersionEntitySet(Drive, Item.File, Id, List.ParentWeb.Url);
			}
		}
	}

	[ClientCallableProperty(Name = "permissions", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public PermissionEntitySet Permissions
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected O, but got Unknown
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Expected O, but got Unknown
			//IL_0396: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Invalid comparison between Unknown and I4
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Invalid comparison between Unknown and I4
			//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Invalid comparison between Unknown and I4
			//IL_0422: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Invalid comparison between Unknown and I4
			//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0452: Invalid comparison between Unknown and I4
			//IL_042c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0432: Invalid comparison between Unknown and I4
			//IL_0469: Unknown result type (might be due to invalid IL or missing references)
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.PermissionsMonitoringData.APIName, TaggingUtilities.ReserveTag(16785412u), TaggingUtilities.ReserveTag(16785413u), TaggingUtilities.ReserveTag(16785414u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				List<Permission> list = new List<Permission>();
				string text = ((Item != null && ((SPSecurableObject)Item).DoesUserHavePermissions((SPBasePermissions)1)) ? "allsites.fullcontrol" : string.Empty);
				using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text))
				{
					SPSite val2 = new SPSite(Drive.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(Drive.Web.ID);
						try
						{
							if (!IsRoot)
							{
								SPListItem listItem = PermissionHelper.GetListItem(val3, this);
								if (listItem == null)
								{
									MonitoringData permissionsMonitoringData = MonitoringDataProvider.PermissionsMonitoringData;
									string message = "Permission is not supported in this item.";
									throw new NotSupportedFileServiceException(permissionsMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
								}
								SharingInformationRequest val4 = new SharingInformationRequest();
								val4.MaxPrincipalsToReturn = 999;
								SharingInformation sharingInformation = SPSecurableObjectExtensions.GetSharingInformation(listItem, val4);
								if (sharingInformation != null && sharingInformation.PermissionsInformation != null)
								{
									List<LinkInfo> links = sharingInformation.PermissionsInformation.Links;
									if (links != null)
									{
										foreach (LinkInfo item9 in links)
										{
											Permission permission = PermissionHelper.ProcessLinkInfo(item9.LinkDetails, item9.LinkMembers, this, item9.IsInherited);
											if (permission != null)
											{
												list.Add(permission);
											}
										}
									}
									List<PrincipalInfo> principals = sharingInformation.PermissionsInformation.Principals;
									if (principals != null)
									{
										ULS.SendTraceTag(23632069u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Permission.RetrieveV2:: Count of Principals : {0}", new object[1] { principals.Count() });
										foreach (PrincipalInfo item10 in principals)
										{
											Permission item = PermissionHelper.ProcessPrincipalInfo(item10, this, !sharingInformation.HasUniquePermissions);
											list.Add(item);
										}
									}
									List<PrincipalInfo> siteAdmins = sharingInformation.PermissionsInformation.SiteAdmins;
									if (siteAdmins != null)
									{
										ULS.SendTraceTag(23632070u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Permission.RetrieveV2:: Count of siteAdmins : {0}", new object[1] { siteAdmins.Count() });
										foreach (PrincipalInfo item11 in siteAdmins)
										{
											Permission item2 = PermissionHelper.ProcessPrincipalInfo(item11, this, !sharingInformation.HasUniquePermissions);
											list.Add(item2);
										}
									}
								}
								((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
								return new PermissionEntitySet(list, ETagForUpdate, Drive);
							}
							SPSecurableObject val5 = null;
							Guid result;
							if (List != null)
							{
								val5 = (SPSecurableObject)(object)val3.Lists[List.ID];
							}
							else if (SharepointIds != null && Guid.TryParse(SharepointIds.ListId, out result))
							{
								val5 = (SPSecurableObject)(object)val3.Lists[result];
							}
							if (val5 == null)
							{
								MonitoringData permissionsMonitoringData2 = MonitoringDataProvider.PermissionsMonitoringData;
								string message2 = "Permission is not supported in this item.";
								throw new NotSupportedFileServiceException(permissionsMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
							}
							SPObjectSharingInformation objectSharingInformation = SPObjectSharingInformation.GetObjectSharingInformation2(val5, false, false, false, true, true, true, false, true);
							if (objectSharingInformation.SharingLinks != null && objectSharingInformation.SharingLinks.Count() > 0)
							{
								ULS.SendTraceTag(17364953u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Permission.RetrieveV2:: Count of SharingLinks : {0}", new object[1] { objectSharingInformation.SharingLinks.Count() });
								foreach (SharingLinkInfo sharingLink in objectSharingInformation.SharingLinks)
								{
									if (!sharingLink.IsActive)
									{
										continue;
									}
									if ((int)sharingLink.LinkKind == 3 || (int)sharingLink.LinkKind == 5)
									{
										ULS.SendTraceTag(17364954u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Permission.RetrieveV2:: Link is an edit link");
										bool flag = (int)sharingLink.LinkKind == 5;
										Permission item3 = new Permission(RoleType.write, new SharingLinkFacet(SharingLinkType.edit, flag ? ScopeType.anonymous : ScopeType.organization, sharingLink.Url, sharingLink.LinkKind, () => Drive.SiteWrapper.SiteSubscriptionName), flag ? "OEJBNjA4Q0MtN0Q2MC00RjEzLUEyNzItOEIzQUI5M0ZCOEQ3" : "QTBFQTRGRDItNURFMS00MjkyLUE1QTgtMjhBQUU3RTAzN0Iy", this);
										list.Add(item3);
									}
									else if ((int)sharingLink.LinkKind == 2 || (int)sharingLink.LinkKind == 4)
									{
										ULS.SendTraceTag(17364955u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Permission.RetrieveV2:: Link is a view link");
										bool flag2 = (int)sharingLink.LinkKind == 4;
										Permission item4 = new Permission(RoleType.read, new SharingLinkFacet(SharingLinkType.view, flag2 ? ScopeType.anonymous : ScopeType.organization, sharingLink.Url, sharingLink.LinkKind, () => Drive.SiteWrapper.SiteSubscriptionName), flag2 ? "QTIwQjJBQ0YtMDI2Qi00QjM2LUE0QTMtRTYxMDJDM0JDNzYx" : "N0JCQTQ2MzItRTAxQi00RDlBLUFEMkEtNEZCMTZDRkFDODM3", this);
										list.Add(item4);
									}
								}
							}
							else
							{
								ULS.SendTraceTag(17883843u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Permission.RetrieveV2:: SharingLinks didnt return any data. Falling back to anonymous properties");
								if (!string.IsNullOrEmpty(objectSharingInformation.AnonymousEditLink))
								{
									Permission item5 = new Permission(RoleType.write, new SharingLinkFacet(SharingLinkType.edit, ScopeType.anonymous, objectSharingInformation.AnonymousEditLink, (SharingLinkKind)5, () => Drive.SiteWrapper.SiteSubscriptionName), "OEJBNjA4Q0MtN0Q2MC00RjEzLUEyNzItOEIzQUI5M0ZCOEQ3", this);
									list.Add(item5);
								}
								if (!string.IsNullOrEmpty(objectSharingInformation.AnonymousViewLink))
								{
									Permission item6 = new Permission(RoleType.read, new SharingLinkFacet(SharingLinkType.view, ScopeType.anonymous, objectSharingInformation.AnonymousViewLink, (SharingLinkKind)4, () => Drive.SiteWrapper.SiteSubscriptionName), "QTIwQjJBQ0YtMDI2Qi00QjM2LUE0QTMtRTYxMDJDM0JDNzYx", this);
									list.Add(item6);
								}
							}
							if (objectSharingInformation.SharedWithUsersCollection != null)
							{
								ULS.SendTraceTag(17364956u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Permission.RetrieveV2:: Count of SharedWithUsersCollection : {0}", new object[1] { ((IEnumerable<SPObjectSharingInformationUser>)objectSharingInformation.SharedWithUsersCollection).Count() });
								foreach (SPObjectSharingInformationUser item12 in (IEnumerable<SPObjectSharingInformationUser>)objectSharingInformation.SharedWithUsersCollection)
								{
									IdentitySet identitySet = new IdentitySet();
									identitySet.User = new Identity
									{
										Name = item12.Name,
										Id = FileServiceHelper.GetDirectoryId(item12),
										Email = item12.Email
									};
									IdentitySet grantedTo = identitySet;
									List<string> list2 = new List<string>();
									if (item12.HasViewPermission)
									{
										list2.Add(RoleType.read.ToString());
									}
									if (item12.HasEditPermission)
									{
										list2.Add(RoleType.write.ToString());
									}
									if (item12.IsSiteAdmin)
									{
										list2.Add(RoleType.owner.ToString());
									}
									if (!string.IsNullOrEmpty(item12.CustomRoleNames))
									{
										string[] customRoles = PermissionHelper.GetCustomRoles(item12.CustomRoleNames);
										foreach (string item7 in customRoles)
										{
											list2.Add(item7);
										}
									}
									if (list2.Count == 0)
									{
										ULS.SendTraceTag(22094086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Permission.RetrieveV2:: Couldn't retrieve permissions for user {0}.", new object[1] { item12.Name });
									}
									Permission item8 = new Permission(grantedTo, SPHttpUtility.Base64UrlEncode(item12.LoginName), list2.ToArray(), this);
									list.Add(item8);
								}
							}
							((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
							return new PermissionEntitySet(list, ETagForUpdate, Drive);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.PermissionsMonitoringData, e, val);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[ClientCallableProperty(Name = "subscriptions", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public SubscriptionEntitySet Subscriptions
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.GetSubscriptionsMonitoringData.APIName, TaggingUtilities.ReserveTag(17958171u), TaggingUtilities.ReserveTag(17958172u), TaggingUtilities.ReserveTag(17958173u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				if (!IsRoot)
				{
					ULS.SendTraceTag(17958174u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Subscriptions can only be managed on the root");
					string message = "Subscriptions can only be managed on the root.";
					throw new NotSupportedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
				}
				SubscriptionEntitySet result = new SubscriptionEntitySet(this);
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return result;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetSubscriptionsMonitoringData, e, val);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[ClientCallableProperty(Name = "commands", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public Commands Commands
	{
		get
		{
			if (!FeatureHelper.Instance.IsKilled(CommandsKillswitch, "4/9/2018", "CommandsKillswitch") || FeatureHelper.Instance.IsEnabled(ExpFeatureId.AuthZenPreAuthProofTokenUrl))
			{
				return new Commands(m_drive, this, fileSystemCommand: true);
			}
			return null;
		}
	}

	private string InternalId
	{
		get
		{
			return m_internalId;
		}
		set
		{
			m_internalId = value;
		}
	}

	private ItemEntitySet EntitySet => m_entitySet;

	private int ChildrenCount
	{
		get
		{
			if (IsRoot)
			{
				return List.RootFolder.ItemCount;
			}
			return GetInt("ItemChildCount") + GetInt("FolderChildCount");
		}
	}

	private SPFile SPFileWillRoundTripSql
	{
		get
		{
			if (Item != null)
			{
				return Item.File;
			}
			return null;
		}
	}

	private SPFolder SPFolderWillRoundTripSql
	{
		get
		{
			if (IsRoot)
			{
				return List.RootFolder;
			}
			if (Item != null)
			{
				return Item.Folder;
			}
			return null;
		}
	}

	internal string NameInternal
	{
		get
		{
			if (m_fileName == null)
			{
				if (IsRoot)
				{
					m_fileName = FileServiceConstants.FileItemRoot;
				}
				else if (Item != null)
				{
					m_fileName = Item.GetValue("FileLeafRef").ToString();
				}
			}
			return m_fileName;
		}
	}

	internal string AuthorDirectoryId { get; set; }

	internal string EditorDirectoryId { get; set; }

	internal string ETagForUpdate
	{
		get
		{
			if (IsRoot)
			{
				return null;
			}
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null && current.Query != null && current.Query.ShouldSelectProperty("content.downloadUrl", excludeFromDefaultRetrieval: false))
			{
				return null;
			}
			if (ETag != null)
			{
				return ETag.Replace("\"", "");
			}
			return null;
		}
	}

	[ClientCallableProperty(Name = "featureStatus", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	internal FeatureStatusFacet FeatureStatus
	{
		get
		{
			if (RESTfulOperationContext.Current == null || RESTfulOperationContext.Current.Query == null)
			{
				return null;
			}
			RESTfulQuery rESTfulQuery = RESTfulOperationContext.Current.Query.CreateQueryForProperty("featureStatus");
			if (rESTfulQuery.Select == null || rESTfulQuery.Select.Properties == null)
			{
				return null;
			}
			return new FeatureStatusFacet(rESTfulQuery.Select.Properties.Keys);
		}
	}

	internal SPListItem Item
	{
		get
		{
			return m_item;
		}
		set
		{
			m_item = value;
		}
	}

	internal SPList List { get; set; }

	internal bool IsRoot
	{
		get
		{
			return m_isRoot;
		}
		set
		{
			m_isRoot = value;
		}
	}

	internal bool IsTrackedItem { get; private set; }

	internal bool IsFolder
	{
		get
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			if (!m_isFolder.HasValue)
			{
				if (IsRoot)
				{
					m_isFolder = true;
				}
				else if (m_item != null)
				{
					m_isFolder = (int)m_item.FileSystemObjectType == 1;
				}
			}
			return m_isFolder == true;
		}
	}

	internal Uri UrlPath
	{
		get
		{
			if (m_urlPath == null)
			{
				if (m_drive == null)
				{
					return null;
				}
				m_urlPath = new Uri(m_drive.UrlPath.ToString() + "/items/" + Id, UriKind.Relative);
			}
			return m_urlPath;
		}
	}

	internal string ServerRelativeUrl
	{
		get
		{
			if (IsRoot)
			{
				return List.RootFolder.ServerRelativeUrl;
			}
			return Item.GetValue("FileRef").ToString();
		}
	}

	private FileSystemItem(ITemplateGenerator globalTemplateGenerator, IRequestQueryInfo requestQueryInfo)
	{
		m_globalTemplateGenerator = globalTemplateGenerator;
		m_requestQueryInfo = requestQueryInfo;
	}

	internal FileSystemItem()
	{
	}

	internal FileSystemItem(Drive drive, ItemEntitySet entitySet, string pathForUpsert)
	{
		m_drive = drive;
		m_entitySet = entitySet;
		m_pathForUpsert = pathForUpsert;
		AssertRequiredProperties();
	}

	internal FileSystemItem(Drive drive, SPList parentList, SyncRecordBase syncRecordBase, Guid rootFolderId)
	{
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Invalid comparison between Unknown and I4
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected O, but got Unknown
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected O, but got Unknown
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Invalid comparison between Unknown and I4
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		m_drive = drive;
		List = parentList;
		DateTime? createdDateTime = null;
		DateTime? lastModifiedDateTime = null;
		if (syncRecordBase.IsDeleted)
		{
			DeletedItemFacet = new DeletedItemFacet();
		}
		else
		{
			createdDateTime = (DateTime)syncRecordBase[(SyncRecordField)4];
			lastModifiedDateTime = (DateTime)syncRecordBase[(SyncRecordField)5];
		}
		IsRoot = FileServiceConstants.DeltaRootFolderName.Equals(SPResourcePath.GetDecodedUrlOrDefault(syncRecordBase.RelationshipName), StringComparison.OrdinalIgnoreCase);
		if (!IsRoot)
		{
			m_internalId = Guid.ParseExact(syncRecordBase.UniqueKey, "n").ToString();
			m_id = FileServiceHelper.EncodeId(List.ParentWeb.Site.ID, List.ParentWeb.ID, new Guid(InternalId));
			m_size = (string.IsNullOrWhiteSpace(syncRecordBase.TotalSize) ? 0 : long.Parse(syncRecordBase.TotalSize));
			m_fileName = SPResourcePath.GetDecodedUrlOrDefault(syncRecordBase.RelationshipName);
			m_eTag = syncRecordBase.ETag;
			m_createdDateTime = createdDateTime;
			m_lastModifiedDateTime = lastModifiedDateTime;
			string text = (string)syncRecordBase[(SyncRecordField)14];
			if (text != null)
			{
				text = (text.StartsWith("/") ? text.Substring(1) : text);
				string rootFolderUrl = SPUrlUtility.CombineUrl(List.ParentWeb.Url, List.RootFolder.Url);
				m_url = FileServiceHelper.GetUrlForSyncRecord(text, rootFolderUrl);
			}
			if (syncRecordBase.ParentKey != null)
			{
				if (!Guid.TryParse(syncRecordBase.ParentKey, out var result))
				{
					throw new ArgumentOutOfRangeException("ParentKey");
				}
				m_parentReference = GetFolderItemReference(m_drive, text, (result == rootFolderId) ? FileServiceConstants.FileItemRootIdGuid : result, List.ParentWeb.Site.ID, List.ParentWeb.ID, result);
			}
			else if (m_drive != null)
			{
				m_parentReference = new ItemReference
				{
					DriveId = m_drive.Id
				};
			}
			if (!string.IsNullOrEmpty(syncRecordBase.Author))
			{
				SPFieldUserValue val = new SPFieldUserValue(Drive.Web, syncRecordBase.Author);
				if (((SPFieldLookupValue)val).LookupId != 1073741822)
				{
					m_createdBy = new IdentitySet
					{
						User = new Identity
						{
							Name = ((SPFieldLookupValue)val).LookupValue,
							Email = val.Email
						}
					};
				}
			}
			if (!string.IsNullOrEmpty(syncRecordBase.AppAuthor))
			{
				if (m_createdBy == null)
				{
					m_createdBy = new IdentitySet();
				}
				SPFieldLookupValue val2 = new SPFieldLookupValue(syncRecordBase.AppAuthor);
				m_createdBy.Application = new Identity
				{
					Name = val2.LookupValue
				};
			}
			SyncRecordListItemWrapper syncRecordListItemWrapper = new SyncRecordListItemWrapper(syncRecordBase);
			m_imageFacet = Image.GetFromListItem((ISPListItemWrapper)syncRecordListItemWrapper);
			if (m_imageFacet == null && (Image.HasKnownExtension(m_fileName) || syncRecordBase.DatePictureTaken != DateTime.MinValue))
			{
				m_imageFacet = new Image();
			}
			if (!FeatureHelper.Instance.IsKilled(PhotoFacetOnDeltaKillSwitch, "20180529", "PhotoFacetOnDeltaKillSwitch"))
			{
				m_photoFacet = Photo.GetPhoto((ISPListItemWrapper)syncRecordListItemWrapper);
			}
			m_videoFacet = VideoFacet.GetFromListItem(syncRecordListItemWrapper);
			if (!string.IsNullOrEmpty(syncRecordBase.UnifiedCompliancePolicyUIAction) && int.TryParse(syncRecordBase.UnifiedCompliancePolicyUIAction, out var result2))
			{
				m_dlpInfoFacet = new DlpInfoFacet((FileServiceConstants.DLPOptions.DlpType)result2);
			}
			if (FileServiceHelper.IsShared(List.BaseTemplate, (int)syncRecordBase.SharingLevel == 1, !string.IsNullOrEmpty(syncRecordBase.SharedWithUsers)))
			{
				string text2 = null;
				List<string> effectiveRoles = null;
				if (((Enum)syncRecordBase.Permissions).HasFlag((Enum)(object)(Permissions)2))
				{
					text2 = "write";
				}
				else if (((Enum)syncRecordBase.Permissions).HasFlag((Enum)(object)(Permissions)16))
				{
					text2 = "read";
				}
				if (!string.IsNullOrEmpty(text2))
				{
					effectiveRoles = new List<string> { text2 };
				}
				SharedFacet = new SharedFacet
				{
					Scope = "users",
					EffectiveRoles = effectiveRoles
				};
			}
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.ExposeMalwareFacetKillSwitch, "20180208", "ExposeMalwareFacetKillSwitch"))
			{
				m_malwareFacet = MalwareFacet.CreateFrom(syncRecordBase);
			}
		}
		if ((int)syncRecordBase.ItemType == 2)
		{
			m_isFolder = true;
			SyncRecord val3 = (SyncRecord)(object)((syncRecordBase is SyncRecord) ? syncRecordBase : null);
			if (val3 != null)
			{
				if (val3.ProgId == "OneNote.Notebook")
				{
					m_packageFacet = new PackageFacet
					{
						Type = "oneNote"
					};
				}
				else
				{
					int childrenCount = 0;
					if (syncRecordBase.InternalFolderChildCount != -1 && syncRecordBase.InternalItemChildCount != -1)
					{
						childrenCount = syncRecordBase.InternalFolderChildCount + syncRecordBase.InternalItemChildCount;
					}
					else if (IsRoot)
					{
						childrenCount = List.RootFolder.ItemCount;
					}
					m_folderFacet = new FolderFacet(childrenCount);
				}
			}
		}
		else
		{
			m_isFolder = false;
			FileFacet = new FileFacet(syncRecordBase.Hash, FileServiceHelper.GetMimeTypeFromName(NameInternal));
		}
		AttachSpecialFolderFacet(m_internalId);
		AttachSharepointIdFacet(m_drive.Site.ID.ToString(), m_drive.Web.ID.ToString(), List.ID.ToString(), InternalId, (syncRecordBase.InternalID != -1) ? syncRecordBase.InternalID.ToString() : null);
		AssertRequiredProperties();
	}

	internal FileSystemItem(Drive callerDrive, string remoteFileName, string remoteItemListId, string remoteItemWebId, string remoteItemSiteId, string remoteItemInternalId, string remoteItemListItemId, long size, DateTime lastModifiedDateTime, DateTime createdDateTime, string progId, Identity createdBy = null, Identity modifiedBy = null, Identity sharedBy = null, DateTime? sharedDateTime = null, bool? isFolder = null, string url = null, string serverRedirectedUrl = null, string remoteSiteUrl = null, string pdfConversionUrl = null, string officeFragmentGenerate = null, string officeBundleGenerate = null, bool isItemShared = false, bool isTrackedItem = false, ITemplateGenerator globalTemplateGenerator = null, string webUrl = null, string parentId = null, string parentLink = null, IRequestQueryInfo requestQueryInfo = null, int? webTemplateId = null, string tenantName = null, string tenantId = null, int folderChildCount = 0)
		: this(globalTemplateGenerator, requestQueryInfo)
	{
		m_drive = callerDrive;
		m_fileName = remoteFileName;
		m_internalId = remoteItemInternalId;
		SiteId = ((!string.IsNullOrEmpty(remoteItemSiteId)) ? new Guid(remoteItemSiteId) : Guid.Empty);
		WebId = ((!string.IsNullOrEmpty(remoteItemWebId)) ? new Guid(remoteItemWebId) : Guid.Empty);
		ListId = ((!string.IsNullOrEmpty(remoteItemListId)) ? new Guid(remoteItemListId) : Guid.Empty);
		m_listItemId = remoteItemListItemId;
		m_id = FileServiceHelper.EncodeId(SiteId, WebId, new Guid(InternalId));
		m_size = size;
		m_url = url;
		m_serverRedirectedUrl = serverRedirectedUrl;
		m_isFolder = isFolder;
		m_lastModifiedDateTime = lastModifiedDateTime;
		m_createdDateTime = createdDateTime;
		m_sharedDateTime = sharedDateTime;
		m_progId = progId;
		m_isItemShared = isItemShared;
		if (createdBy != null && !string.IsNullOrEmpty(createdBy.Name))
		{
			m_createdBy = new IdentitySet
			{
				User = createdBy
			};
		}
		if (modifiedBy != null && !string.IsNullOrEmpty(modifiedBy.Name))
		{
			m_modifiedBy = new IdentitySet
			{
				User = modifiedBy
			};
		}
		if (sharedBy != null)
		{
			m_sharedBy = new IdentitySet
			{
				User = sharedBy
			};
		}
		if (isFolder.HasValue)
		{
			if (isFolder == true)
			{
				if (progId == "OneNote.Notebook")
				{
					m_packageFacet = new PackageFacet
					{
						Type = "oneNote"
					};
				}
				else
				{
					m_folderFacet = new FolderFacet
					{
						ChildrenCount = folderChildCount
					};
				}
			}
			else
			{
				m_fileFacet = new Lazy<FileFacet>(() => new FileFacet(null, FileServiceHelper.GetMimeTypeFromName(m_fileName)));
			}
		}
		m_shouldTryPopulateParentRef = false;
		AttachSpecialFolderFacet(m_internalId);
		AttachSharepointIdFacet(remoteItemSiteId, remoteItemWebId, remoteItemListId, InternalId, remoteItemListItemId, webUrl);
		IsTrackedItem = isTrackedItem;
		PdfConversionUrl = pdfConversionUrl;
		OfficeBundleGenerate = officeBundleGenerate;
		OfficeFragmentGenerate = officeFragmentGenerate;
		RemoteSiteUrl = remoteSiteUrl;
		m_remoteItemFacet = new RemoteItemFacet(m_drive, m_fileName, m_internalId, m_size.GetValueOrDefault(), m_url, m_serverRedirectedUrl, SiteId.ToString(), WebId.ToString(), ListId.ToString(), m_listItemId, tenantId, LastModifiedDateTime.GetValueOrDefault(), CreatedDateTime.GetValueOrDefault(), m_createdBy, m_modifiedBy, m_sharedBy, m_sharedDateTime, m_folderFacet, m_progId, webUrl, parentId, parentLink, m_isItemShared, webTemplateId, tenantName, remoteSiteUrl);
		InitializeTemplateValues();
		SetFormatsFacet();
	}

	internal FileSystemItem(string siteId, string webId, string listId, string parentId, string parentLink, string fileName, string internalId, string listItemId, long size, bool isFolder, string url, string serverRedirectedUrl, DateTime lastModifiedDateTime, DateTime createdDateTime, string progId, Identity createdBy, Identity modifiedBy, string webUrl, bool isItemShared, string webTemplateId)
	{
		Guid siteId2 = new Guid(siteId);
		Guid webId2 = new Guid(webId);
		Guid guid = new Guid(listId);
		Guid guid2 = new Guid(parentId);
		Guid docId = (parentLink.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) ? FileServiceConstants.FileItemRootIdGuid : guid2);
		Guid guid3 = new Guid(internalId);
		m_searchResultFacet = new SearchResultFacet();
		m_fileName = fileName;
		m_internalId = internalId;
		m_id = FileServiceHelper.EncodeId(siteId2, webId2, guid3);
		m_size = size;
		m_url = url;
		m_serverRedirectedUrl = serverRedirectedUrl;
		SiteId = siteId2;
		WebId = webId2;
		ListId = guid;
		UniqueId = guid3;
		InternalWebUrl = webUrl;
		m_isFolder = isFolder;
		m_lastModifiedDateTime = lastModifiedDateTime;
		m_createdDateTime = createdDateTime;
		string text = DriveIdHelper.Encode(siteId2, webId2, guid);
		m_parentReference = new ItemReference
		{
			DriveId = text,
			Id = FileServiceHelper.EncodeId(siteId2, webId2, docId),
			SharepointIds = new SharepointIdFacet(siteId2, webId2, guid, guid2, null, webUrl)
		};
		string driveType = FileServiceHelper.GetDriveType(webTemplateId);
		if (!string.IsNullOrEmpty(driveType))
		{
			m_parentReference.DriveType = driveType;
		}
		if (createdBy != null && !string.IsNullOrEmpty(createdBy.Name))
		{
			m_createdBy = new IdentitySet
			{
				User = createdBy
			};
		}
		if (modifiedBy != null && !string.IsNullOrEmpty(modifiedBy.Name))
		{
			m_modifiedBy = new IdentitySet
			{
				User = modifiedBy
			};
		}
		if (isFolder)
		{
			if (progId == "OneNote.Notebook")
			{
				m_packageFacet = new PackageFacet
				{
					Type = "oneNote"
				};
			}
			else
			{
				m_folderFacet = new FolderFacet();
			}
		}
		else
		{
			m_fileFacet = new Lazy<FileFacet>(() => new FileFacet(null, FileServiceHelper.GetMimeTypeFromName(m_fileName)));
		}
		AttachSpecialFolderFacet(m_internalId);
		SharepointIds = new SharepointIdFacet(siteId2, webId2, guid, guid3, listItemId, webUrl);
		if (isItemShared)
		{
			SharedFacet = new SharedFacet
			{
				Scope = "users"
			};
		}
		m_urlPath = new Uri(SPUrlUtility.CombineUrl(new string[4] { "drives", text, "items", Id }), UriKind.Relative);
	}

	internal FileSystemItem(string id, string siteId, string webId, string listId, string listItemUniqueId, string listItemId, string fileName, long size, bool isFolder, string url, string serverRedirectUrl, string siteUrl, DateTime lastModifiedDateTime, DateTime createdDateTime, string createdBy, string modifiedBy)
	{
		Guid siteId2 = new Guid(siteId);
		Guid webId2 = new Guid(webId);
		Guid listId2 = new Guid(listId);
		Guid guid = new Guid(listItemUniqueId);
		m_id = id;
		m_fileName = fileName;
		m_size = size;
		m_url = url;
		SiteId = siteId2;
		WebId = webId2;
		ListId = listId2;
		UniqueId = guid;
		m_isFolder = isFolder;
		m_lastModifiedDateTime = lastModifiedDateTime;
		m_createdDateTime = createdDateTime;
		m_serverRedirectedUrl = serverRedirectUrl;
		SharepointIds = new SharepointIdFacet(siteId2, webId2, listId2, guid, listItemId, siteUrl);
		if (!string.IsNullOrEmpty(createdBy))
		{
			m_createdBy = new IdentitySet
			{
				User = new Identity
				{
					Name = createdBy
				}
			};
		}
		if (!string.IsNullOrEmpty(modifiedBy))
		{
			m_modifiedBy = new IdentitySet
			{
				User = new Identity
				{
					Name = modifiedBy
				}
			};
		}
	}

	internal FileSystemItem(Drive drive, SPList list, SPListItem item, string internalId, bool isRoot, ItemEntitySet entitySet)
	{
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'list' was not provided");
		}
		if (!isRoot && item == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'item' was not provided");
		}
		if (string.IsNullOrWhiteSpace(internalId))
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'id' was not provided");
		}
		m_drive = drive;
		List = list;
		m_item = item;
		m_internalId = internalId;
		m_isRoot = isRoot;
		m_DirectoryIDFetched = false;
		m_entitySet = entitySet;
		if (isRoot)
		{
			m_folderFacet = new FolderFacet(ChildrenCount);
		}
		else if (IsFolder)
		{
			if (Item != null)
			{
				if (Item.ProgId == "OneNote.Notebook")
				{
					m_packageFacet = new PackageFacet
					{
						Type = "oneNote"
					};
				}
				else
				{
					m_folderFacet = new FolderFacet(ChildrenCount);
				}
			}
		}
		else
		{
			m_fileFacet = new Lazy<FileFacet>(delegate
			{
				byte[] xorHash = Item.XorHash;
				if (xorHash == null && HttpContext.Current.Request.ServerVariables["HydrateFileHash"] != "false" && (FeatureHelper.Instance.IsKilled(SkipOnDemandHashCalculationForOneNoteFilesKillswitch, "04/26/2018", "SkipOnDemandHashCalculationForOneNoteFilesKillswitch") || !string.Equals(Path.GetExtension(NameInternal), ".one", StringComparison.OrdinalIgnoreCase)))
				{
					ULS.SendTraceTag(36992160u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "XorHash is null. Hydrating forcibly.");
					long value2 = 0L;
					string text2 = null;
					Item.File.GenerateAndGetHash(ref xorHash, ref m_eTag, ref text2, ref value2, true);
					m_size = value2;
					if (text2 != null)
					{
						string[] array = text2.Split(',');
						if (array.Length == 3)
						{
							text2 = "\"c:" + array[0] + "," + array[2];
							if (!text2.StartsWith("\"", StringComparison.OrdinalIgnoreCase))
							{
								text2 = "\"" + text2;
							}
							if (!text2.EndsWith("\"", StringComparison.OrdinalIgnoreCase))
							{
								text2 += "\"";
							}
							m_cTag = text2;
						}
					}
				}
				return new FileFacet(xorHash, FileServiceHelper.GetMimeTypeFromName(NameInternal));
			});
			if (Item != null)
			{
				m_contentDownloadUrl = new Lazy<string>(() => Item.GetPreAuthorizedAccessUrl(1) + "&ApiVersion=2.0");
			}
		}
		object id;
		if (Item != null)
		{
			_ = Item.UniqueId;
			id = Item.UniqueId.ToString();
		}
		else
		{
			id = null;
		}
		AttachSpecialFolderFacet((string)id);
		if (Item != null)
		{
			AttachSharepointIdFacet(m_drive.Site.ID.ToString(), m_drive.Web.ID.ToString(), List.ID.ToString(), Item.UniqueId.ToString(), ((SPItem)Item).ID.ToString());
		}
		else
		{
			AttachSharepointIdFacet(m_drive.Site.ID.ToString(), m_drive.Web.ID.ToString(), List.ID.ToString(), null, null);
		}
		try
		{
			if (Item != null)
			{
				bool flag = false;
				bool flag2 = false;
				string value = Item.GetValue("SharedWithDetails", false) as string;
				flag2 = !string.IsNullOrEmpty(value);
				string text = Item.GetValue("PrincipalCount", false) as string;
				flag = !string.IsNullOrEmpty(text) && !text.Equals("0");
				if (FileServiceHelper.IsShared(List.BaseTemplate, flag, flag2))
				{
					List<string> effectiveRoles = PermissionHelper.CalculateEffectiveRole(this);
					SharedFacet = new SharedFacet
					{
						Scope = "users",
						EffectiveRoles = effectiveRoles
					};
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21631385u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SharedFacet threw an exception : {0}", new object[1] { ex.ToString() });
		}
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.ExposeMalwareFacetKillSwitch, "20180208", "ExposeMalwareFacetKillSwitch") && Item != null)
		{
			m_malwareFacet = MalwareFacet.CreateFrom((ISPListItemWrapper)new Microsoft.FileServices.StsomWrappers.SPListItemWrapper(Item));
		}
		AssertRequiredProperties();
	}

	internal void InitializeTemplateValues()
	{
		if (m_globalTemplateGenerator == null || m_itemTemplateGenerator != null)
		{
			return;
		}
		m_itemTemplateGenerator = TemplateGenerator.GetTemplateGenerator(RESTfulOperationContext.Current.RequestProcessor as IRestRequestProcessor);
		try
		{
			string text = null;
			string text2 = ((m_remoteItemFacet != null) ? RemoteSiteUrl : ((List != null && List.ParentWeb != null) ? List.ParentWeb.Url : null));
			if (m_remoteItemFacet != null)
			{
				text = m_remoteItemFacet.RemoteDriveId;
			}
			else if (m_drive != null)
			{
				text = m_drive.Id;
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				text2 = new Uri(text2).GetLeftPart(UriPartial.Authority);
				string text3 = m_globalTemplateGenerator.AddTemplateValue(TemplateKeys.driveId, text);
				string text4 = m_globalTemplateGenerator.AddTemplateValue(TemplateKeys.hostUrl, text2);
				string url = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}/{3}{4}", text2, m_globalTemplateGenerator.GetPinnedTemplateValue(PinnedTemplateKeys.apiBasePath), text, "items", Id);
				ProofTokenDetails token = GetToken(url, text2);
				if (token != null && !string.IsNullOrEmpty(token.TempAuthToken))
				{
					string text5 = m_globalTemplateGenerator.AddTemplateValue(TemplateKeys.accessToken, string.Format(CultureInfo.InvariantCulture, "&tempauth={0}", new object[1] { token.TempAuthToken }));
					m_templatedItemUrlKey = m_itemTemplateGenerator.AddTemplateValue(TemplateKeys.item, string.Format(CultureInfo.InvariantCulture, "{{{0}}}&inputFormat={1}&docId={{{2}}}{{{3}}}{{{4}}}/Items/{5}{{{6}}}", PinnedTemplateKeys.telemetry, Path.GetExtension(m_fileName), text4, PinnedTemplateKeys.apiBasePath, text3, Id, text5));
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22421720u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileSystemItem.InitializeTemplates. Exception trying to initialize templates: {0}.", new object[1] { ex });
		}
	}

	internal void SetFormatsFacet()
	{
		if (m_remoteItemFacet != null && m_requestQueryInfo != null)
		{
			m_remoteItemFacet.FormatsFacet = FormatsFacet.GetFormatsFacet(m_requestQueryInfo.IsExpandPropertyRequested("formats", SupportedFormatTypes.PDF.ToString()) ? PdfConversionUrl : null, m_requestQueryInfo.IsExpandPropertyRequested("formats", SupportedFormatTypes.OfficeBundleFragment.ToString()) ? OfficeFragmentGenerate : null, m_requestQueryInfo.IsExpandPropertyRequested("formats", SupportedFormatTypes.OfficeBundleGenerate.ToString()) ? OfficeBundleGenerate : null, m_templatedItemUrlKey);
		}
	}

	[ClientCallableMethod(Name = "visit", ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.None)]
	internal void Visit(string visitingTime = null)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ListItemVisitMonitoringData.APIName, TaggingUtilities.ReserveTag(36305056u), TaggingUtilities.ReserveTag(36305057u), TaggingUtilities.ReserveTag(36305058u), (Enum)(object)(SPComponentId)36, (Enum)(object)(SPFeatureId)97, (Enum)(object)(SPOperationId)1035, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			UserActionAPI.Visit(Item, visitingTime);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36305059u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileSystemItem.Visit: Exception while storing user visit time. Exception: [{0}]", new object[1] { ex });
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ListItemVisitMonitoringData, ex, val);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "delta", RequiredRight = ResourceRight.None)]
	public DeltaResultEntitySet Delta(string token)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.DeltaMonitoringData.APIName, TaggingUtilities.ReserveTag(9188377u), TaggingUtilities.ReserveTag(9188378u), TaggingUtilities.ReserveTag(9188379u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (!IsRoot)
			{
				ULS.SendTraceTag(9188380u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.DeltaV2 call is only supported on the root folder");
				MonitoringData deltaMonitoringData = MonitoringDataProvider.DeltaMonitoringData;
				string message = "view.delta can only be called on the root.";
				throw new NotSupportedFileServiceException(deltaMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
			}
			List<FileSystemItem> list = new List<FileSystemItem>();
			bool hasDeltaToken = false;
			FileServiceHelper.TryParseDeltaRequestParameters(out var deltaToken, out var top);
			int maxItemCount = (top.HasValue ? top.Value : 200);
			if (!string.IsNullOrEmpty(deltaToken))
			{
				hasDeltaToken = true;
				token = deltaToken;
			}
			if (!string.IsNullOrEmpty(token) && token.Equals("latest", StringComparison.OrdinalIgnoreCase) && FeatureHelper.Instance.IsKilled(LetSkySyncWrapperHandleLatestKillSwitch, "20180201", "LetSkySyncWrapperHandleLatestKillSwitch"))
			{
				string currentSyncToken = ChangesProvider.Instance.GetCurrentSyncToken(new Microsoft.FileServices.StsomWrappers.SPListWrapper(List));
				DeltaResultEntitySet result = new DeltaResultEntitySet(list, currentSyncToken, isDeltaLink: true, UrlHelper.GenerateDeltaUrl(List.ParentWeb.Url, Drive, currentSyncToken, hasDeltaToken));
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return result;
			}
			SkySyncResult skySyncResult = ChangesProvider.Instance.ExecuteSync(new Microsoft.FileServices.StsomWrappers.SPListWrapper(List), token, maxItemCount);
			switch (skySyncResult.Status)
			{
			case SkySyncStatus.Success:
			{
				Guid guid = List.RootFolderUniqueId;
				foreach (SyncRecordBase record in skySyncResult.Records)
				{
					if (guid == Guid.Empty)
					{
						if (!FileServiceConstants.DeltaRootFolderName.Equals(SPResourcePath.GetDecodedUrlOrDefault(record.RelationshipName), StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(22110672u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Item.DeltaV2:: Delta root was not RootFolder");
							throw new GeneralFileServiceException(MonitoringDataProvider.DeltaMonitoringData, exposeMessageToClient: true, isExpected: false, null, "An error occured while trying to retrieve the root folder id");
						}
						guid = Guid.Parse(record.UniqueKey);
					}
					list.Add(new FileSystemItem(m_drive, List, record, guid));
				}
				DeltaResultEntitySet result2 = new DeltaResultEntitySet(list, skySyncResult.Token, !skySyncResult.HasMoreResults, UrlHelper.GenerateDeltaUrl(List.ParentWeb.Url, Drive, skySyncResult.Token, hasDeltaToken));
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				return result2;
			}
			case SkySyncStatus.ResyncRequired:
				if (RESTfulOperationContext.Current != null)
				{
					RESTfulOperationContext.Current.Location = new Uri(UrlHelper.GenerateDeltaUrl(List.ParentWeb.Url, Drive, null, hasDeltaToken));
				}
				if (skySyncResult.ResyncAction == SkySyncResyncAction.DifferentialResync)
				{
					throw new ResyncApplyDifferencesFileServiceException(MonitoringDataProvider.DeltaMonitoringData);
				}
				if (skySyncResult.ResyncAction == SkySyncResyncAction.ReuploadResync)
				{
					throw new ResyncUploadDifferencesFileServiceException(MonitoringDataProvider.DeltaMonitoringData);
				}
				break;
			case SkySyncStatus.Failed:
				ExceptionDispatchInfo.Capture(skySyncResult.Exception).Throw();
				break;
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return new DeltaResultEntitySet();
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.DeltaMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "search", RequiredRight = ResourceRight.None)]
	public SearchResultEntitySet Search(string q)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.SearchMonitoringData.APIName, TaggingUtilities.ReserveTag(9027725u), TaggingUtilities.ReserveTag(9027726u), TaggingUtilities.ReserveTag(9027727u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			q = SearchHelper.CreatePrefixQueryText(q);
			bool hasElevationPermissions = ((!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseViewListItemsPermsKillSwitch, "05/21/2018", "UseViewListItemsPermsKillSwitch")) ? ((SPSecurableObject)Drive.List).DoesUserHavePermissions((SPBasePermissions)1) : ((SPSecurableObject)Drive.Web).DoesUserHavePermissions((SPBasePermissions)65536));
			string queryText = $"{q} path:\"{Url}\"";
			SearchResultEntitySet result = SearchHelper.ExecuteKeywordQuerySearchForDriveItems(queryText, null, hasElevationPermissions, Drive.WebWrapper);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.SearchMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "content", RequiredRight = ResourceRight.None)]
	public Stream Content()
	{
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		if (current != null)
		{
			if (IsFolder)
			{
				current.StatusCode = HttpStatusCode.NotFound;
			}
			else
			{
				string text = HttpContext.Current.Request.QueryString["format"];
				if (!FeatureHelper.Instance.IsKilled(SupportDollarFormatKillSwitch, "06/05/2018", "SupportDollarFormatKillSwitch") && string.IsNullOrEmpty(text))
				{
					text = HttpContext.Current.Request.QueryString["$format"];
				}
				string template = HttpContext.Current.Request.QueryString["template"];
				string text2;
				if (text != null)
				{
					text2 = GetContentDownloadUrlFormat(text, template);
					current.StatusCode = ((text2 != null) ? HttpStatusCode.Found : HttpStatusCode.NotAcceptable);
				}
				else
				{
					text2 = ContentDownloadUrl;
					current.StatusCode = ((text2 != null) ? HttpStatusCode.Found : HttpStatusCode.NotFound);
				}
				if (text2 != null)
				{
					current.Location = new Uri(text2);
				}
			}
		}
		return new EntityTagComparableNullStream(this);
	}

	[ClientCallableMethod(Name = "createSession", RequiredRight = ResourceRight.None)]
	public UploadSession CreateSession(string id, string path, FileSystemItemInformation item, bool deferCommit)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.CreateSessionMonitoringData.APIName, TaggingUtilities.ReserveTag(8439360u), TaggingUtilities.ReserveTag(8439361u), TaggingUtilities.ReserveTag(8439362u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			Dictionary<string, object> dictionary = null;
			try
			{
				bool overwrite = true;
				bool rename = false;
				string text = null;
				if (item != null)
				{
					text = item.Name;
					if (item.NameConflictBehavior != null)
					{
						dictionary = FileServiceHelper.AddMonitorProperty(dictionary, Tuple.Create("conflictBehavior", item.NameConflictBehavior));
						FileServiceHelper.ParseNameConflictBehavior(item.NameConflictBehavior, ref overwrite, ref rename);
					}
				}
				string serverRelativeUrl = ServerRelativeUrl;
				if (!string.IsNullOrEmpty(id))
				{
					string text2 = path;
					FileSystemItem fileSystemItem = FileServiceHelper.GetFileSystemItem(m_drive, List, List.RootFolder.ServerRelativeUrl, id, FileSystemItemIdType.CompositeId);
					if (fileSystemItem.ParentReference != null && fileSystemItem.ParentReference.Path != null)
					{
						text2 = SPUrlUtility.CombineUrl(new string[3]
						{
							fileSystemItem.ParentReference.Path,
							fileSystemItem.NameInternal,
							path
						});
						path = FileServiceHelper.ConvertAbsolutePathToSPPath(text2);
					}
				}
				else
				{
					path = FileServiceHelper.GetListRelativeUrl((!FeatureHelper.Instance.IsKilled(FileServiceConstants.AppDataKillSwitch, "02/27/2018", "AppDataKillSwitch")) ? Combine(ServerRelativeUrl, path) : (ServerRelativeUrl + path), List);
					serverRelativeUrl = List.RootFolder.ServerRelativeUrl;
				}
				FileServiceHelper.ValidatePath(path);
				SPFolder folder = List.ParentWeb.GetFolder(FileServiceHelper.ConvertPathToResourcePath(serverRelativeUrl));
				string leafName;
				SPFolder val2 = FileServiceHelper.EnsureParentFolder(folder, path, List, out leafName);
				if (text != null && !text.Equals(leafName, StringComparison.CurrentCultureIgnoreCase))
				{
					MonitoringData createSessionMonitoringData = MonitoringDataProvider.CreateSessionMonitoringData;
					string message = "Name from path does not match name from body";
					throw new BadArgumentFileServiceException(createSessionMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
				}
				string text3 = null;
				SPFile val3 = null;
				try
				{
					object obj = null;
					try
					{
						obj = Drive.Web.GetFileOrFolderObject(FileServiceHelper.ConvertPathToResourcePath(SPUrlUtility.CombineUrl(serverRelativeUrl, path)));
					}
					catch (FileNotFoundException)
					{
					}
					if (obj != null)
					{
						if (rename)
						{
							string text4 = RandomGenerator.Next();
							text3 = FileServiceConstants.CompactTempFilePrefix + text4 + "_" + leafName;
							val3 = val2.Files.AddStubUsingPath(FileServiceHelper.ConvertPathToResourcePath(text3));
						}
						else
						{
							if (!overwrite || !(obj is SPFile))
							{
								string message2 = "The specified item name already exists.";
								if (obj is SPFolder)
								{
									message2 = "Cannot create an upload session on a folder";
								}
								throw new NameAlreadyExistsFileServiceException(MonitoringDataProvider.CreateSessionMonitoringData, exposeMessageToClient: true, isExpected: true, null, message2);
							}
							val3 = (SPFile)(FeatureHelper.Instance.IsKilled(DoNotReloadSPFileOnUpdateKillSwitch, "20180411", "DoNotReloadSPFileOnUpdateKillSwitch") ? ((object)val2.Files.GetByPathOrAddStub(FileServiceHelper.ConvertPathToResourcePath(leafName))) : ((object)(SPFile)obj));
						}
					}
					else
					{
						string text5 = RandomGenerator.Next();
						text3 = FileServiceConstants.CompactTempFilePrefix + text5 + "_" + leafName;
						val3 = val2.Files.AddStubUsingPath(FileServiceHelper.ConvertPathToResourcePath(text3));
					}
				}
				catch (Exception ex2)
				{
					SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(24912545u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Error while ensuring stub file (Exists? {0}, Overwrite? {1}, Rename? {2}, Name: {3}, TempName: {4})\r\nHResult: {5}\r\n{6}", val3 != null && val3.Exists, overwrite, rename, leafName, text3, ex2.HResult, ex2);
					throw;
				}
				if (val3 == null)
				{
					throw new AssertionFileServiceException(MonitoringDataProvider.CreateSessionMonitoringData, exposeMessageToClient: false, isExpected: false, null, "File is null");
				}
				Guid guid = Guid.NewGuid();
				if (!FeatureHelper.Instance.IsKilled(SkipIRMChecksKillSwitch, "05/23/2018", "SkipIRMChecksKillSwitch"))
				{
					val3.SkipIrmChecks = true;
				}
				UploadStatus val4 = SPBITSSession.EnsureSession(val3, guid, false);
				string uriString = UrlHelper.GenerateUploadUrl(List.ParentWeb.Path.ToUri().AbsoluteUri, m_drive, val2.UniqueId, guid, val3.Name, overwrite, rename, deferCommit);
				uriString = ProofTokenUtility.AddHashedProofTokenToUri(Drive.Web, new Uri(uriString), DateTime.UtcNow.AddDays(1.0), false, false).OriginalString;
				if (item != null && item.FileSystemInfo != null)
				{
					if (item.FileSystemInfo.CreatedDateTime.HasValue && item.FileSystemInfo.CreatedDateTime != DateTime.MinValue)
					{
						val3.Properties["CreatedDateTime_Client"] = item.FileSystemInfo.CreatedDateTime;
					}
					if (item.FileSystemInfo.LastModifiedDateTime.HasValue && item.FileSystemInfo.LastModifiedDateTime != DateTime.MinValue)
					{
						val3.Properties["LastModifiedDateTime_Client"] = item.FileSystemInfo.LastModifiedDateTime;
					}
					val3.Update();
				}
				UploadSession result = new UploadSession(uriString, val4.ExpirationDateTime, new List<string> { "0-" });
				if (RESTfulOperationContext.Current != null)
				{
					RESTfulOperationContext.Current.StatusCode = HttpStatusCode.OK;
				}
				((SPReliabilityMonitorBase)val).Success(dictionary);
				return result;
			}
			catch (Exception e)
			{
				Exception ex3 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.CreateSessionMonitoringData, e, val, dictionary);
				if (ex3 != null)
				{
					throw ex3;
				}
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(Name = "getUploadStatus", OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public UploadSession GetUploadStatus(Guid guid, string path)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.GetUploadStatusMonitoringData.APIName, TaggingUtilities.ReserveTag(17069583u), TaggingUtilities.ReserveTag(17069584u), TaggingUtilities.ReserveTag(17069585u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPFile fileByServerRelativeUrl_Client = List.ParentWeb.GetFileByServerRelativeUrl_Client(SPUrlUtility.CombineUrl(ServerRelativeUrl, path));
			UploadStatus uploadStatus = fileByServerRelativeUrl_Client.GetUploadStatus(guid);
			UploadSession result = new UploadSession(uploadStatus.ExpirationDateTime, uploadStatus.NextExpectedRanges);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetUploadStatusMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(Name = "getByRelativePath", OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public FileSystemItem GetByRelativePath(string relativePath)
	{
		return EntitySet.GetByPath(SPUrlUtility.CombineUrl(FileServiceHelper.GetListRelativeUrl(ServerRelativeUrl, List), relativePath));
	}

	[ClientCallableMethod(Name = "uploadSession", RequiredRight = ResourceRight.None)]
	public object ContinueOrCancelUploadSession(Guid guid, string path, bool overwrite, bool rename, string requestType, string contentRange, Stream contentStream, bool deferCommit)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ContinueOrCancelUploadSessionMonitoringData.APIName, TaggingUtilities.ReserveTag(8439364u), TaggingUtilities.ReserveTag(8439365u), TaggingUtilities.ReserveTag(8439366u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			FileServiceHelper.AssertStreamLength(contentStream);
			try
			{
				SPFile fileByServerRelativePath_Client = List.ParentWeb.GetFileByServerRelativePath_Client(FileServiceHelper.ConvertPathToResourcePath(SPUrlUtility.CombineUrl(ServerRelativeUrl, path)));
				if ("DELETE".Equals(requestType, StringComparison.OrdinalIgnoreCase))
				{
					fileByServerRelativePath_Client.CancelUpload(guid);
					if (RESTfulOperationContext.Current != null)
					{
						RESTfulOperationContext.Current.StatusCode = HttpStatusCode.NoContent;
					}
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return null;
				}
				if ("PUT".Equals(requestType, StringComparison.OrdinalIgnoreCase))
				{
					ContentRange contentRange2 = ContentRange.TryParse(contentRange);
					if (contentRange2 == null)
					{
						ULS.SendTraceTag(8439367u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Item.UploadSessionV2 call has invalid Content-Range header. Header value : {0}", new object[1] { contentRange });
						MonitoringData continueOrCancelUploadSessionMonitoringData = MonitoringDataProvider.ContinueOrCancelUploadSessionMonitoringData;
						string message = "The Content-Range header is missing or malformed.";
						throw new BadArgumentFileServiceException(continueOrCancelUploadSessionMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
					}
					try
					{
						if (contentRange2.Length != contentStream.Length)
						{
							ULS.SendTraceTag(8439368u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Declared fragment length does not match the provided number of bytes. ProvidedLength : {0}, ContentStreamLength : {1}", new object[2] { contentRange2.Length, contentStream.Length });
							MonitoringData continueOrCancelUploadSessionMonitoringData2 = MonitoringDataProvider.ContinueOrCancelUploadSessionMonitoringData;
							string message2 = "The Content-Range header length does not match the provided number of bytes.";
							throw new BadArgumentFileServiceException(continueOrCancelUploadSessionMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
						}
					}
					catch (NotSupportedException)
					{
						string message3 = "Content-Length is required.";
						throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message3);
					}
					if (contentRange2.Length == 0)
					{
						ULS.SendTraceTag(8439369u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "No content provided");
						MonitoringData continueOrCancelUploadSessionMonitoringData3 = MonitoringDataProvider.ContinueOrCancelUploadSessionMonitoringData;
						string message4 = "No content was provided.";
						throw new BadArgumentFileServiceException(continueOrCancelUploadSessionMonitoringData3, exposeMessageToClient: true, isExpected: true, null, message4);
					}
					if (contentRange2.EndOffset == contentRange2.TotalLength - 1 && (FeatureHelper.Instance.IsKilled(FileServiceConstants.AllowDeferredCommitKillSwitch, "04/04/2018", "AllowDeferredCommitKillSwitch") || !deferCommit))
					{
						FileSystemItem result = CommitUploadSession(fileByServerRelativePath_Client, path, guid, contentRange2.StartOffset, contentStream, overwrite, rename);
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						return result;
					}
					fileByServerRelativePath_Client.ContinueUploadEx(guid, contentRange2.StartOffset, contentStream, (ulong)contentRange2.TotalLength);
					UploadStatus uploadStatus = fileByServerRelativePath_Client.GetUploadStatus(guid);
					UploadSession result2 = new UploadSession(uploadStatus.ExpirationDateTime, uploadStatus.NextExpectedRanges);
					if (RESTfulOperationContext.Current != null)
					{
						RESTfulOperationContext.Current.StatusCode = HttpStatusCode.Accepted;
					}
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return result2;
				}
				if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AllowDeferredCommitKillSwitch, "04/04/2018", "AllowDeferredCommitKillSwitch") && "POST".Equals(requestType, StringComparison.OrdinalIgnoreCase))
				{
					if (!deferCommit)
					{
						MonitoringData continueOrCancelUploadSessionMonitoringData4 = MonitoringDataProvider.ContinueOrCancelUploadSessionMonitoringData;
						string message5 = "DeferCommit was set to false for this upload session.";
						throw new BadArgumentFileServiceException(continueOrCancelUploadSessionMonitoringData4, exposeMessageToClient: true, isExpected: true, null, message5);
					}
					if (contentStream.Length != 0)
					{
						ULS.SendTraceTag(36771857u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Content provided for POST call.");
						MonitoringData continueOrCancelUploadSessionMonitoringData5 = MonitoringDataProvider.ContinueOrCancelUploadSessionMonitoringData;
						string message6 = "Content was provided for POST call.";
						throw new BadArgumentFileServiceException(continueOrCancelUploadSessionMonitoringData5, exposeMessageToClient: true, isExpected: true, null, message6);
					}
					UploadStatus uploadStatus2 = fileByServerRelativePath_Client.GetUploadStatus(guid);
					FileSystemItem result3 = CommitUploadSession(fileByServerRelativePath_Client, path, guid, (long)uploadStatus2.ExpectedFinalLength.Value, Stream.Null, overwrite, rename);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return result3;
				}
				throw new NotSupportedFileServiceException(MonitoringDataProvider.ContinueOrCancelUploadSessionMonitoringData, exposeMessageToClient: false, isExpected: true, null, "This api only supports Get/Delete/Put");
			}
			catch (Exception e)
			{
				Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ContinueOrCancelUploadSessionMonitoringData, e, val);
				if (ex2 != null)
				{
					throw ex2;
				}
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private FileSystemItem CommitUploadSession(SPFile file, string path, Guid guid, long fileOffset, Stream stream, bool overwrite, bool rename)
	{
		SPFile val = file.FinishUpload(guid, fileOffset, stream);
		HttpStatusCode value = HttpStatusCode.OK;
		if (val.Name != null)
		{
			if (val.Name.StartsWith(FileServiceConstants.TempFilePrefix))
			{
				path = path.Replace(FileServiceConstants.TempFilePrefix, "");
				val.MoveTo(SPUrlUtility.CombineUrl(ServerRelativeUrl, path), overwrite);
				value = HttpStatusCode.Created;
			}
			else if (val.Name.StartsWith(FileServiceConstants.CompactTempFilePrefix, StringComparison.OrdinalIgnoreCase))
			{
				path = path.Substring(path.IndexOf('_') + 1);
				if (rename)
				{
					SPFolder sPFolderWillRoundTripSql = SPFolderWillRoundTripSql;
					path = FileServiceHelper.GetNextAvailableName(path, sPFolderWillRoundTripSql);
				}
				val.MoveTo(FileServiceHelper.ConvertPathToResourcePath(SPUrlUtility.CombineUrl(ServerRelativeUrl, path)), (SPMoveOperations)(overwrite ? 1 : 0));
				value = HttpStatusCode.Created;
			}
		}
		DateTime value2 = ((val.Properties["CreatedDateTime_Client"] != null) ? DateTime.SpecifyKind((DateTime)val.Properties["CreatedDateTime_Client"], DateTimeKind.Utc) : DateTime.MinValue);
		DateTime value3 = ((val.Properties["LastModifiedDateTime_Client"] != null) ? DateTime.SpecifyKind((DateTime)val.Properties["LastModifiedDateTime_Client"], DateTimeKind.Utc) : DateTime.MinValue);
		UpdateClientDateTimeValues(value2, value3, null, val, null, suppressVersion: true);
		if (RESTfulOperationContext.Current != null)
		{
			RESTfulOperationContext.Current.StatusCode = value;
		}
		path = (path.StartsWith("/") ? path.Remove(0, 1) : path);
		return FileServiceHelper.GetFileSystemItem(m_drive, List, ServerRelativeUrl, path, FileSystemItemIdType.Path);
	}

	[ClientCallableMethod(Name = "getAnalyticsByInterval", OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public ActivityStatEntitySet GetAnalyticsByInterval(string startDateTime, string endDateTime, string interval)
	{
		if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.VroomFileAnalytics))
		{
			ULS.SendTraceTag(22620165u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "GetAnalyticsByInterval::VroomFileAnalytics Flight not enabled");
			return null;
		}
		Dictionary<string, object> properties = new Dictionary<string, object>();
		AnalyticsHelper.InitializeProperties(ref properties, this);
		string driveOwnerEmailWithElevatedFallback = AnalyticsHelper.GetDriveOwnerEmailWithElevatedFallback(Drive);
		AnalyticsHelper.UpdateProperties(ref properties, "OwnerEmail", driveOwnerEmailWithElevatedFallback);
		List<ActivityStat> analyticsByInterval = AnalyticsHelper.GetAnalyticsByInterval(startDateTime, endDateTime, interval, Drive.Site.ID.ToString(), Drive.Web.ID.ToString(), Drive.List.ID.ToString(), Id, driveOwnerEmailWithElevatedFallback, SharepointIds.TenantId, Name, isSiteApi: false, Drive.Web.WebTemplateId, properties, CreatedDateTime.GetValueOrDefault(), Drive.Site.GroupId);
		return new ActivityStatEntitySet(analyticsByInterval);
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_drive != null)
			{
				m_drive.Dispose();
			}
			m_disposed = true;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public FileSystemItem PatchObject(IDictionary<string, object> parameters)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemPatchObjectMonitoringData.APIName, TaggingUtilities.ReserveTag(7878431u), TaggingUtilities.ReserveTag(7878432u), TaggingUtilities.ReserveTag(7878433u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			Stream stream = null;
			Dictionary<string, object> dictionary = null;
			try
			{
				if (parameters.ContainsKey("listItem"))
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.ItemPatchObjectMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Cannot update a listItem via driveItem, patch the listItem directly");
				}
				FileSystemItemInformation parameters2 = new FileSystemItemInformation(parameters);
				if (IsTrackedItem)
				{
					TrackedItemProvider trackedItemProvider = new TrackedItemProvider(m_drive);
					return trackedItemProvider.UpdateItem(this, parameters2, InternalId);
				}
				if (parameters != null && !string.IsNullOrEmpty(parameters2.NameConflictBehavior))
				{
					dictionary = FileServiceHelper.AddMonitorProperty(dictionary, Tuple.Create("conflictBehavior", parameters2.NameConflictBehavior));
				}
				if (parameters2.SourceUrl != null)
				{
					if (!DataUri.IsDataUri(parameters2.SourceUrl))
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.ItemPatchObjectMonitoringData, exposeMessageToClient: true, isExpected: true, null, "@content.sourceUrl can only contain a data uri.");
					}
					stream = new MemoryStream(new DataUri(parameters2.SourceUrl).Data);
				}
				bool flag = false;
				bool flag2 = true;
				string text = "PATCH";
				if (RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
				{
					text = restRequestProcessor.HttpMethod;
					if (text == "PUT")
					{
						flag2 = false;
					}
				}
				bool overwrite = false;
				bool rename = false;
				if (FileServiceHelper.ParseNameConflictBehavior(parameters2.NameConflictBehavior, ref overwrite, ref rename))
				{
					flag2 = overwrite;
					flag = rename;
				}
				FileSystemItem fileSystemItem = this;
				bool flag3 = parameters2.SourceUrl != null;
				bool flag4 = parameters2.File != null;
				bool flag5 = parameters2.Folder != null;
				bool flag6 = parameters2.ParentInfo != null;
				bool flag7 = parameters2.Name != null && !parameters2.Name.Equals(Name, StringComparison.OrdinalIgnoreCase);
				bool flag8 = !flag6 && !flag7 && ((flag4 && flag3) || flag5);
				string text2 = m_pathForUpsert;
				if (text2 == null && flag8)
				{
					if (flag)
					{
						text2 = ParentReference.Path.Substring(ParentReference.Path.IndexOf(':') + 1) + "/" + Name;
					}
					else if (!flag2)
					{
						throw new NameAlreadyExistsFileServiceException(MonitoringDataProvider.ItemPatchObjectMonitoringData);
					}
				}
				if (text2 != null)
				{
					string fileName = Path.GetFileName(text2);
					if (parameters != null && parameters2.Name != null)
					{
						if (!string.Equals(parameters2.Name, fileName, StringComparison.OrdinalIgnoreCase))
						{
							throw new BadArgumentFileServiceException(MonitoringDataProvider.ItemPatchObjectMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The name from body should match the name specified in the url");
						}
					}
					else if (parameters != null && parameters2.Name == null)
					{
						parameters2.Name = fileName;
					}
					FileServiceHelper.ValidateCreationInformation(Drive, parameters2, out var itemTypeName, validateContext: false);
					if (itemTypeName == FileServiceConstants.ItemTypeFile && stream == null)
					{
						MonitoringData itemPatchObjectMonitoringData = MonitoringDataProvider.ItemPatchObjectMonitoringData;
						string message = "Cannot PATCH/PUT file metadata for creation without content.";
						throw new BadArgumentFileServiceException(itemPatchObjectMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
					}
					if (itemTypeName == FileServiceConstants.ItemTypeFolder && stream != null)
					{
						MonitoringData itemPatchObjectMonitoringData2 = MonitoringDataProvider.ItemPatchObjectMonitoringData;
						string message2 = "Canont PATCH/PUT folder metadata for creation with content.";
						throw new BadArgumentFileServiceException(itemPatchObjectMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
					}
					string leafName;
					SPFolder val2 = FileServiceHelper.EnsureParentFolder(Drive.List.RootFolder, text2, Drive.List, out leafName);
					if (FeatureHelper.Instance.IsKilled(FileServiceConstants.RenameKillSwitch, "03/21/2018", "RenameKillSwitch") && flag)
					{
						leafName = FileServiceHelper.GetNextAvailableName(leafName, val2);
					}
					fileSystemItem = FileServiceHelper.CreateFileOrFolder(Drive, val2, leafName, flag2, flag, itemTypeName, Drive.List, val2.Url, stream);
					if (RESTfulOperationContext.Current != null)
					{
						RESTfulOperationContext.Current.StatusCode = HttpStatusCode.Created;
					}
				}
				else if (flag3 || flag6 || flag7)
				{
					FileServiceHelper.ValidateItemUpdateInformation(Drive, ref parameters2);
					if (text == "PUT" && flag2)
					{
						MonitoringData itemPatchObjectMonitoringData3 = MonitoringDataProvider.ItemPatchObjectMonitoringData;
						string message3 = "replace is not allowed with PUT";
						throw new BadArgumentFileServiceException(itemPatchObjectMonitoringData3, exposeMessageToClient: true, isExpected: true, null, message3);
					}
					string driveId = null;
					string id = ParentReference.Id;
					string destFolderPath = null;
					SharepointIdFacet destFolderSharePointIds = null;
					if (parameters2.ParentInfo != null)
					{
						driveId = parameters2.ParentInfo.DriveId;
						id = parameters2.ParentInfo.Id;
						destFolderPath = parameters2.ParentInfo.Path;
						destFolderSharePointIds = parameters2.ParentInfo.SharepointIds;
					}
					string text3 = null;
					string targetParentFolderAbsoluteUrl = null;
					string targetParentFolderServerRelativeUrl = null;
					string targetServerRelativeUrl = null;
					Drive targetDrive = null;
					SPFolder targetParentFolder = null;
					try
					{
						text3 = GetTargetUrl(id, destFolderPath, destFolderSharePointIds, parameters2.Name, driveId, out targetServerRelativeUrl, out targetParentFolderServerRelativeUrl, out targetParentFolderAbsoluteUrl, out targetDrive, out targetParentFolder);
					}
					catch (SiteMovedFileServiceException innerException)
					{
						MonitoringData itemPatchObjectMonitoringData4 = MonitoringDataProvider.ItemPatchObjectMonitoringData;
						string message4 = "Cannot move cross-site; target drive has been moved to a different region.";
						throw new BadArgumentFileServiceException(itemPatchObjectMonitoringData4, exposeMessageToClient: true, isExpected: true, innerException, message4);
					}
					FileServiceHelper.EnqueueForDisposalOnRequestEnd(targetDrive, "PatchObject");
					if (!Url.Equals(text3))
					{
						if (flag)
						{
							string nextAvailableName = FileServiceHelper.GetNextAvailableName((parameters2.Name == null) ? NameInternal : parameters2.Name, targetParentFolder);
							text3 = SPUrlUtility.CombineUrl(targetParentFolderAbsoluteUrl, nextAvailableName);
							targetServerRelativeUrl = SPUrlUtility.CombineUrl(targetParentFolderServerRelativeUrl, nextAvailableName);
						}
						if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseMoveCopyHelperKillSwitch, "20180227", "UseMoveCopyHelperKillSwitch"))
						{
							ISPListItem sourceItemWrapper = null;
							DriveKey targetDriveKey = null;
							ISPResourcePath targetPathWrapper = null;
							MapFsv2StateToVroom(Item, targetDrive, text3, out sourceItemWrapper, out targetDriveKey, out targetPathWrapper);
							IMoveCopyHelper moveCopyHelper = Selma.Get<IMoveCopyHelper>();
							MoveCopyJobId moveCopyJobId = moveCopyHelper.Move(sourceItemWrapper, targetDriveKey, targetPathWrapper, overwrite);
							if (moveCopyJobId != null)
							{
								RedirectToOperationEndpoint(Drive, moveCopyJobId);
								return null;
							}
						}
						else
						{
							if (Drive.Site.ID != targetDrive.Site.ID || Drive.Web.ID != targetDrive.Web.ID)
							{
								throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Cross-site move is not yet supported");
							}
							if (IsFolder)
							{
								SPMoveCopyUtil.MoveFolder(FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(Url)), FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(text3)), (SPMoveCopyOptions)null);
							}
							else
							{
								SPMoveCopyUtil.MoveFile(FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(Url)), FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(text3)), overwrite, (SPMoveCopyOptions)null);
							}
						}
					}
					if (stream != null)
					{
						if (IsFolder)
						{
							MonitoringData itemPatchObjectMonitoringData5 = MonitoringDataProvider.ItemPatchObjectMonitoringData;
							string message5 = "Cannot PATCH/PUT folder metadata for update with content.";
							throw new BadArgumentFileServiceException(itemPatchObjectMonitoringData5, exposeMessageToClient: true, isExpected: true, null, message5);
						}
						if (Url.Equals(text3))
						{
							SPFileWillRoundTripSql.SaveBinary(stream);
						}
						else
						{
							FileSystemItem returnedFile = GetReturnedFile(targetDrive, targetServerRelativeUrl);
							returnedFile.SPFileWillRoundTripSql.SaveBinary(stream);
						}
					}
					fileSystemItem = ((!IsFolder) ? GetReturnedFile(targetDrive, targetServerRelativeUrl) : GetReturnedFolder(targetDrive, targetServerRelativeUrl));
				}
				if (!FeatureHelper.Instance.IsKilled(AllowProgIdUpdateFromVroomKillSwitch, "20180305", "AllowProgIdUpdateFromVroomKillSwitch"))
				{
					bool flag9 = parameters2.FileSystemInfo != null;
					bool flag10 = parameters2.Package != null && parameters2.Package.Type != null && SPAppRequestContext.Current != null && VroomSPConstants.FirstPartyApplications.OneNote.Contains(SPAppRequestContext.Current.ClientId);
					if (fileSystemItem != null && (flag9 || flag10))
					{
						if (flag9)
						{
							if (fileSystemItem.IsFolder)
							{
								UpdateClientDateTimeValues(parameters2.FileSystemInfo.CreatedDateTime, parameters2.FileSystemInfo.LastModifiedDateTime, null, null, fileSystemItem.SPFolderWillRoundTripSql);
							}
							else
							{
								UpdateClientDateTimeValues(parameters2.FileSystemInfo.CreatedDateTime, parameters2.FileSystemInfo.LastModifiedDateTime, null, fileSystemItem.SPFileWillRoundTripSql);
							}
						}
						if (flag10)
						{
							if (parameters2.Package.Type != "oneNote")
							{
								throw new BadArgumentFileServiceException(MonitoringDataProvider.ItemPatchObjectMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Can only set package type to 'oneNote'");
							}
							fileSystemItem.Item.ProgId = "OneNote.Notebook";
							((SPItem)fileSystemItem.Item).Update();
						}
						fileSystemItem = (fileSystemItem.IsFolder ? GetReturnedFolder(fileSystemItem.Drive, fileSystemItem.ServerRelativeUrl) : GetReturnedFile(fileSystemItem.Drive, fileSystemItem.ServerRelativeUrl));
					}
				}
				else if (parameters != null && parameters2.FileSystemInfo != null && fileSystemItem != null)
				{
					if (fileSystemItem.IsFolder)
					{
						UpdateClientDateTimeValues(parameters2.FileSystemInfo.CreatedDateTime, parameters2.FileSystemInfo.LastModifiedDateTime, null, null, fileSystemItem.SPFolderWillRoundTripSql);
					}
					else
					{
						UpdateClientDateTimeValues(parameters2.FileSystemInfo.CreatedDateTime, parameters2.FileSystemInfo.LastModifiedDateTime, null, fileSystemItem.SPFileWillRoundTripSql);
					}
					fileSystemItem = (fileSystemItem.IsFolder ? GetReturnedFolder(fileSystemItem.Drive, fileSystemItem.ServerRelativeUrl) : GetReturnedFile(fileSystemItem.Drive, fileSystemItem.ServerRelativeUrl));
				}
				((SPReliabilityMonitorBase)val).Success(dictionary);
				return fileSystemItem;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ItemPatchObjectMonitoringData, e, val, dictionary);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
					stream = null;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(Name = "uploadContent", RequiredRight = ResourceRight.None)]
	public FileSystemItem PutContent(Stream contentStream)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.PutContentMonitoringData.APIName, TaggingUtilities.ReserveTag(17311942u), TaggingUtilities.ReserveTag(17311943u), TaggingUtilities.ReserveTag(17311944u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			FileServiceHelper.AssertStreamLength(contentStream);
			Dictionary<string, object> dictionary = null;
			try
			{
				string value = null;
				string text = null;
				if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
				{
					restRequestProcessor.Headers.TryGetValue("If-Match", out value);
					text = restRequestProcessor.QueryStrings["@name.conflictBehavior"] ?? restRequestProcessor.QueryStrings["@microsoft.graph.conflictBehavior"];
					if (text != null)
					{
						dictionary = FileServiceHelper.AddMonitorProperty(dictionary, Tuple.Create("conflictBehavior", text));
					}
				}
				text = text ?? "replace";
				bool overwrite = true;
				bool rename = false;
				FileServiceHelper.ParseNameConflictBehavior(text, ref overwrite, ref rename);
				FileSystemItem fileSystemItem = null;
				if (m_pathForUpsert != null)
				{
					FileServiceHelper.ValidatePath(m_pathForUpsert);
					SPFolder folder = m_entitySet.List.ParentWeb.GetFolder(FileServiceHelper.ConvertPathToResourcePath(m_entitySet.FolderUrl));
					string leafName;
					SPFolder val2 = FileServiceHelper.EnsureParentFolder(folder, m_pathForUpsert, m_entitySet.List, out leafName);
					fileSystemItem = FileServiceHelper.CreateFileOrFolder(m_drive, val2, leafName, overwrite, rename, "file", m_entitySet.List, val2.Url, contentStream);
					if (RESTfulOperationContext.Current != null)
					{
						RESTfulOperationContext.Current.StatusCode = HttpStatusCode.Created;
					}
				}
				else
				{
					if (IsFolder)
					{
						MonitoringData putContentMonitoringData = MonitoringDataProvider.PutContentMonitoringData;
						string message = "Cannot upload content to an item representing a folder.";
						throw new NotSupportedFileServiceException(putContentMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
					}
					if (!overwrite && !rename)
					{
						throw new NameAlreadyExistsFileServiceException(MonitoringDataProvider.PutContentMonitoringData);
					}
					if (value != null && !((IEntityTagComparer)this).Matches(value))
					{
						throw new PreconditionFailedFileServiceException(MonitoringDataProvider.PutContentMonitoringData);
					}
					if (rename)
					{
						string name = (FeatureHelper.Instance.IsKilled(FileServiceConstants.RenameKillSwitch, "03/21/2018", "RenameKillSwitch") ? FileServiceHelper.GetNextAvailableName(SPFileWillRoundTripSql.Name, SPFileWillRoundTripSql.ParentFolder) : SPFileWillRoundTripSql.Name);
						fileSystemItem = FileServiceHelper.CreateFileOrFolder(m_drive, SPFileWillRoundTripSql.ParentFolder, name, overwrite, rename, "file", List, SPFileWillRoundTripSql.ParentFolder.Url, contentStream);
						if (RESTfulOperationContext.Current != null)
						{
							RESTfulOperationContext.Current.StatusCode = HttpStatusCode.Created;
						}
					}
					else
					{
						m_item.File.SaveBinary(contentStream);
						fileSystemItem = GetReturnedFile(SPUrlUtility.CombineUrl(m_drive.Web.ServerRelativeUrl, m_item.Url));
						if (RESTfulOperationContext.Current != null)
						{
							RESTfulOperationContext.Current.StatusCode = HttpStatusCode.OK;
						}
					}
				}
				((SPReliabilityMonitorBase)val).Success(dictionary);
				return fileSystemItem;
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.PutContentMonitoringData, e, val, dictionary);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public FileSystemItem PutObject(IDictionary<string, object> parameters)
	{
		return PatchObject(parameters);
	}

	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public void DeleteObject()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemDeleteMonitoringData.APIName, TaggingUtilities.ReserveTag(7878435u), TaggingUtilities.ReserveTag(7878464u), TaggingUtilities.ReserveTag(7878465u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (IsRoot)
			{
				ULS.SendTraceTag(7878466u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Deletion of root folder is not allowed");
				throw new NotAllowedFileServiceException(MonitoringDataProvider.ItemDeleteMonitoringData);
			}
			if (IsTrackedItem)
			{
				TrackedItemProvider trackedItemProvider = new TrackedItemProvider(m_drive);
				trackedItemProvider.DeleteItem(InternalId);
			}
			else if (IsFolder)
			{
				SPFolderWillRoundTripSql.Recycle();
			}
			else
			{
				SPFileWillRoundTripSql.Recycle();
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ItemDeleteMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(Name = "copy", RequiredRight = ResourceRight.None)]
	public void Copy(FileSystemItemInformation item, ItemReference parentReference, string name)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemCopyMonitoringData.APIName, TaggingUtilities.ReserveTag(7878468u), TaggingUtilities.ReserveTag(7878469u), TaggingUtilities.ReserveTag(7878470u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			Dictionary<string, object> dictionary = null;
			try
			{
				bool overwrite = false;
				bool rename = false;
				string destFolderId = null;
				string destFolderPath = null;
				SharepointIdFacet destFolderSharePointIds = null;
				string driveId = null;
				if (item != null)
				{
					if (!string.IsNullOrEmpty(name) || parentReference != null)
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.ItemCopyMonitoringData, exposeMessageToClient: true, isExpected: true, null, "If item is specified, name and parentReference cannot be specified outside of it.");
					}
					if (item.NameConflictBehavior != null)
					{
						dictionary = FileServiceHelper.AddMonitorProperty(dictionary, Tuple.Create("conflictBehavior", item.NameConflictBehavior));
						FileServiceHelper.ParseNameConflictBehavior(item.NameConflictBehavior, ref overwrite, ref rename);
					}
					if (item.Name != null)
					{
						name = item.Name;
					}
					if (item.ParentInfo != null)
					{
						parentReference = item.ParentInfo;
					}
				}
				if (!string.IsNullOrWhiteSpace(name))
				{
					name = FileServiceHelper.ServerFileRename(Drive, name);
				}
				if (parentReference != null)
				{
					destFolderId = parentReference.Id;
					destFolderPath = parentReference.Path;
					destFolderSharePointIds = parentReference.SharepointIds;
					driveId = parentReference.DriveId;
				}
				string text;
				string targetServerRelativeUrl;
				string targetParentFolderServerRelativeUrl;
				string targetParentFolderAbsoluteUrl;
				Drive targetDrive;
				SPFolder targetParentFolder;
				try
				{
					text = GetTargetUrl(destFolderId, destFolderPath, destFolderSharePointIds, name, driveId, out targetServerRelativeUrl, out targetParentFolderServerRelativeUrl, out targetParentFolderAbsoluteUrl, out targetDrive, out targetParentFolder);
				}
				catch (SiteMovedFileServiceException innerException)
				{
					MonitoringData itemCopyMonitoringData = MonitoringDataProvider.ItemCopyMonitoringData;
					string message = "Cannot copy item because target drive has been moved.";
					throw new BadArgumentFileServiceException(itemCopyMonitoringData, exposeMessageToClient: true, isExpected: true, innerException, message);
				}
				SPList list = targetDrive.List;
				FileServiceHelper.EnqueueForDisposalOnRequestEnd(targetDrive, "Copy");
				FileServiceHelper.ValidateItemCopyInformation(targetDrive, destFolderId, ref destFolderPath, name);
				if (rename)
				{
					name = FileServiceHelper.GetNextAvailableName(name, targetParentFolder);
					text = SPUrlUtility.CombineUrl(targetParentFolderAbsoluteUrl, name);
					targetServerRelativeUrl = SPUrlUtility.CombineUrl(targetParentFolderServerRelativeUrl, name);
				}
				FileSystemItem fileSystemItem = null;
				if (IsFolder)
				{
					if (overwrite)
					{
						MonitoringData itemCopyMonitoringData2 = MonitoringDataProvider.ItemCopyMonitoringData;
						string message2 = "overwrite is not supported for folders.";
						throw new BadArgumentFileServiceException(itemCopyMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
					}
					if (string.Compare(text, Url, ignoreCase: true, CultureInfo.CurrentCulture) == 0)
					{
						throw new NameAlreadyExistsFileServiceException(MonitoringDataProvider.ItemCopyMonitoringData);
					}
					if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseMoveCopyHelperKillSwitch, "20180227", "UseMoveCopyHelperKillSwitch"))
					{
						ISPListItem sourceItemWrapper = null;
						DriveKey targetDriveKey = null;
						ISPResourcePath targetPathWrapper = null;
						MapFsv2StateToVroom(Item, targetDrive, text, out sourceItemWrapper, out targetDriveKey, out targetPathWrapper);
						MoveCopyJobId moveCopyJobId = Selma.Get<IMoveCopyHelper>().Copy(sourceItemWrapper, targetDriveKey, targetPathWrapper, overwrite);
						if (moveCopyJobId != null)
						{
							RedirectToOperationEndpoint(Drive, moveCopyJobId);
							return;
						}
					}
					else
					{
						SPMoveCopyUtil.CopyFolder(FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(Url)), FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(text)), (SPMoveCopyOptions)null);
					}
					fileSystemItem = GetReturnedFolder(new Drive((ISPSiteWrapper)new Microsoft.FileServices.StsomWrappers.SPSiteWrapper(list.ParentWeb.Site), (ISPWebWrapper)new Microsoft.FileServices.StsomWrappers.SPWebWrapper(list.ParentWeb), (ISPListWrapper)new Microsoft.FileServices.StsomWrappers.SPListWrapper(list), isDefault: false), targetServerRelativeUrl);
				}
				else
				{
					if (string.Compare(text, Url, ignoreCase: true, CultureInfo.CurrentCulture) == 0)
					{
						throw new NameAlreadyExistsFileServiceException(MonitoringDataProvider.ItemCopyMonitoringData);
					}
					if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseMoveCopyHelperKillSwitch, "20180227", "UseMoveCopyHelperKillSwitch"))
					{
						ISPListItem sourceItemWrapper2 = null;
						DriveKey targetDriveKey2 = null;
						ISPResourcePath targetPathWrapper2 = null;
						MapFsv2StateToVroom(Item, targetDrive, text, out sourceItemWrapper2, out targetDriveKey2, out targetPathWrapper2);
						MoveCopyJobId moveCopyJobId2 = Selma.Get<IMoveCopyHelper>().Copy(sourceItemWrapper2, targetDriveKey2, targetPathWrapper2, overwrite);
						if (moveCopyJobId2 != null)
						{
							RedirectToOperationEndpoint(Drive, moveCopyJobId2);
							return;
						}
					}
					else
					{
						SPMoveCopyUtil.CopyFile(FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(Url)), FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(text)), overwrite, (SPMoveCopyOptions)null);
					}
					fileSystemItem = GetReturnedFile(new Drive((ISPSiteWrapper)new Microsoft.FileServices.StsomWrappers.SPSiteWrapper(list.ParentWeb.Site), (ISPWebWrapper)new Microsoft.FileServices.StsomWrappers.SPWebWrapper(list.ParentWeb), (ISPListWrapper)new Microsoft.FileServices.StsomWrappers.SPListWrapper(list), isDefault: false), targetServerRelativeUrl);
				}
				RESTfulOperationContext current = RESTfulOperationContext.Current;
				if (current != null)
				{
					Uri uri = UrlHelper.GenerateCopyUrl(fileSystemItem);
					uri = ProofTokenUtility.AddHashedProofTokenToUri(list.ParentWeb, uri, DateTime.UtcNow.AddDays(1.0), false, false);
					current.Location = uri;
					current.StatusCode = HttpStatusCode.Accepted;
				}
				((SPReliabilityMonitorBase)val).Success(dictionary);
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ItemCopyMonitoringData, e, val, dictionary);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(Name = "invite", RequiredRight = ResourceRight.None)]
	public PermissionEntitySet Invite(bool requireSignIn, string message, string[] roles, Recipients[] recipients, bool sendInvitation)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.InviteMonitoringData.APIName, TaggingUtilities.ReserveTag(16785417u), TaggingUtilities.ReserveTag(16785418u), TaggingUtilities.ReserveTag(16785419u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (!FeatureHelper.Instance.IsKilled(InviteModeKillSwitch, "4/4/2018", "InviteModeKillSwitch"))
			{
				IEnumerable<string> preferHeaderValues = FileServiceHelper.GetPreferHeaderValues();
				if (preferHeaderValues != null && preferHeaderValues.Contains("getdefaultlink", StringComparer.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(36790934u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "invite: prefer getDefaultLink specified");
					SPListItem item = Item;
					SharingInformationRequest val2 = new SharingInformationRequest();
					val2.MaxPrincipalsToReturn = 0;
					SharingInformation sharingInformation = SPSecurableObjectExtensions.GetSharingInformation(item, val2);
					SharingLinkSpecification defaultSharingLinkSpecification = PermissionHelper.GetDefaultSharingLinkSpecification(sharingInformation);
					Permission permission = null;
					if (defaultSharingLinkSpecification.LinkScope == ScopeType.anonymous || defaultSharingLinkSpecification.LinkScope == ScopeType.organization)
					{
						permission = CreateLinkInternal(val, MonitoringDataProvider.InviteMonitoringData, defaultSharingLinkSpecification.LinkScope.ToString(), defaultSharingLinkSpecification.LinkType.ToString(), null, null, defaultSharingLinkSpecification.LinkExpiry ?? DateTime.MinValue);
					}
					else if (defaultSharingLinkSpecification.LinkScope == ScopeType.users)
					{
						if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.PeopleSharingLinks2) || !FeatureHelper.Instance.IsEnabled(ExpFeatureId.SharingSupportsEmailAuthGuest))
						{
							return InviteInternal(val, MonitoringDataProvider.InviteMonitoringData, requireSignIn: true, null, new string[1] { (defaultSharingLinkSpecification.LinkType == SharingLinkType.edit) ? (FileServiceConstants.SPPrefix + "Edit") : (FileServiceConstants.SPPrefix + "view") }, recipients, sendInvitation: false);
						}
						Role role = (Role)1;
						if (defaultSharingLinkSpecification.LinkType == SharingLinkType.review)
						{
							role = (Role)6;
						}
						else if (defaultSharingLinkSpecification.LinkType == SharingLinkType.edit)
						{
							role = (Role)2;
						}
						SPListItem item2 = Item;
						ShareLinkRequest val3 = new ShareLinkRequest();
						val3.CreateLink = true;
						ShareLinkSettings val4 = new ShareLinkSettings();
						val4.AllowAnonymousAccess = false;
						val4.LinkKind = (SharingLinkKind)6;
						val4.Expiration = (defaultSharingLinkSpecification.LinkExpiry.HasValue ? defaultSharingLinkSpecification.LinkExpiry.Value.ToString("yyyy-MM-ddTHH:mm:ssK") : null);
						val4.RestrictShareMembership = true;
						val4.Role = role;
						val3.Settings = val4;
						val3.PeoplePickerInput = PermissionHelper.CreatePeoplePickerInput(Drive.Web, recipients);
						ShareLinkResponse val5 = SPSecurableObjectExtensions.ShareLink(item2, val3);
						permission = PermissionHelper.ProcessLinkInfo(val5.SharingLinkInfo, null, this, isInherited: false);
					}
					else
					{
						if (defaultSharingLinkSpecification.LinkScope != ScopeType.existingAccess)
						{
							ULS.SendTraceTag(36790935u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Unhandled default link scope {0}, defaulting to existingAccess", new object[1] { defaultSharingLinkSpecification.LinkScope });
						}
						permission = new Permission(RoleType.write, new SharingLinkFacet(SharingLinkType.edit, ScopeType.existingAccess, sharingInformation.DirectUrl, (SharingLinkKind)1, () => Drive.SiteWrapper.SiteSubscriptionName), default(Guid).ToString(), this);
					}
					List<Permission> list = new List<Permission>();
					list.Add(permission);
					List<Permission> permissions = list;
					return new PermissionEntitySet(permissions, ETagForUpdate, Drive);
				}
			}
			return InviteInternal(val, MonitoringDataProvider.InviteMonitoringData, requireSignIn, message, roles, recipients, sendInvitation);
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.InviteMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public PermissionEntitySet InviteInternal(SPReliabilityMonitor monitor, MonitoringData monitoringData, bool requireSignIn, string message, string[] roles, Recipients[] recipients, bool sendInvitation)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected I4, but got Unknown
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Invalid comparison between Unknown and I4
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Invalid comparison between Unknown and I4
		if (!requireSignIn && !sendInvitation)
		{
			throw new InvalidRequestFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, "RequireSignIn and SendInvitation cannot both be false");
		}
		if (Item != null && (int)Item.FileSystemObjectType == 1 && !requireSignIn)
		{
			throw new InvalidRequestFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, "RequireSignIn cannot be false for folders");
		}
		PermissionHelper permissionHelper = PermissionHelper.Parse(roles);
		string maxRole = permissionHelper.MaxRole;
		ULS.SendTraceTag(17364958u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: MaxRole : {0}", new object[1] { maxRole });
		string text = PermissionHelper.CreatePeoplePickerInput(List.ParentWeb, recipients);
		ULS.SendTraceTag(16843275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Calling SPWeb.UnsafeShareObject with Url = {0}", new object[1] { Url });
		if (Item != null && ((SPSecurableObject)Item).DoesUserHavePermissions((SPBasePermissions)4))
		{
			string text2 = "allsites.fullcontrol";
			bool flag = !FeatureHelper.Instance.IsKilled(FileServiceConstants.FlexibleLinksKillSwitch, "02/28/2018", "FlexibleLinksKillSwitch");
			SharingResult val3;
			using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text2))
			{
				SPSite val = new SPSite(Drive.Site.ID);
				try
				{
					SPWeb val2 = val.OpenWeb(Drive.Web.ID);
					try
					{
						if (IsRoot)
						{
							val3 = SPWeb.UnsafeShareObject(Url, text, maxRole, 0, true, sendInvitation, !requireSignIn, (string)null, message, flag, false);
						}
						else
						{
							SPListItem listItem = PermissionHelper.GetListItem(val2, this);
							if (listItem == null)
							{
								string message2 = "Invite is not supported in this item.";
								throw new NotSupportedFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message2);
							}
							val3 = SPSecurableObjectExtensions.ShareObject(listItem, text, maxRole, 0, true, sendInvitation, !requireSignIn, (string)null, message, flag);
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if (val3 != null)
			{
				ULS.SendTraceTag(17364959u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result was returned with StatusCode : {0}", new object[1] { val3.StatusCode });
			}
			else
			{
				ULS.SendTraceTag(17364960u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result was returned as null");
			}
			SharingOperationStatusCode statusCode = val3.StatusCode;
			switch (statusCode - -5)
			{
			case 5:
			{
				ULS.SendTraceTag(17364961u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result has returned with CompletedSuccessfully status code.");
				List<Permission> list = new List<Permission>();
				if (val3.UniquelyPermissionedUsers != null)
				{
					ULS.SendTraceTag(17364962u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result has some uniquely permissioned users. Count of uniquely permissioned users : {0}", new object[1] { val3.UniquelyPermissionedUsers.Count });
					foreach (UserSharingResult uniquelyPermissionedUser in val3.UniquelyPermissionedUsers)
					{
						IdentitySet identitySet = new IdentitySet();
						identitySet.User = new Identity
						{
							Name = uniquelyPermissionedUser.DisplayName,
							Id = FileServiceHelper.GetDirectoryId(uniquelyPermissionedUser),
							Email = uniquelyPermissionedUser.Email
						};
						IdentitySet grantedTo = identitySet;
						if (!FeatureHelper.Instance.IsKilled(UniquelyPermissionedReturnsLinksKillswitch, "4/6/2018", "UniquelyPermissionedReturnsLinksKillswitch"))
						{
							SharingLinkType type = SharingLinkType.view;
							if ((int)uniquelyPermissionedUser.CurrentRole == 2)
							{
								type = SharingLinkType.edit;
							}
							else if ((int)uniquelyPermissionedUser.CurrentRole == 6)
							{
								type = SharingLinkType.review;
							}
							Permission item = new Permission(grantedTo, SPHttpUtility.Base64UrlEncode(uniquelyPermissionedUser.User), roles, this, new SharingLinkFacet(type, ScopeType.existingAccess, val3.Url, null));
							list.Add(item);
						}
						else
						{
							Permission item2 = new Permission(grantedTo, SPHttpUtility.Base64UrlEncode(uniquelyPermissionedUser.User), roles, this);
							list.Add(item2);
						}
					}
				}
				if (val3.InvitedUsers != null)
				{
					ULS.SendTraceTag(17364963u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result has some invited users. Count of invited users : {0}", new object[1] { val3.InvitedUsers.Count });
					Dictionary<string, Permission> dictionary = new Dictionary<string, Permission>();
					foreach (SPInvitationCreationResult invitedUser in val3.InvitedUsers)
					{
						if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.HonorFlexibleLinksKillSwitch, "03/14/2018", "HonorFlexibleLinksKillSwitch"))
						{
							if (!invitedUser.Succeeded)
							{
								continue;
							}
							IdentitySet identitySet2 = new IdentitySet();
							identitySet2.User = new Identity
							{
								Email = invitedUser.Email
							};
							IdentitySet identitySet3 = identitySet2;
							SharingLinkFacet sharingLinkFacet = null;
							string text3 = null;
							if (invitedUser.InvitationLink != null)
							{
								text3 = invitedUser.InvitationLink.ToString();
								if (text3.IndexOf("acceptinvite.aspx", StringComparison.OrdinalIgnoreCase) < 0)
								{
									text3 = PermissionHelper.RemoveQueryStringByKey(text3, "email");
								}
								sharingLinkFacet = new SharingLinkFacet(permissionHelper.LinkType, text3, () => Drive.SiteWrapper.SiteSubscriptionName);
								if (dictionary.ContainsKey(text3))
								{
									dictionary[text3].GrantedToIdentities.Add(identitySet3);
									continue;
								}
								List<IdentitySet> list2 = new List<IdentitySet>();
								list2.Add(identitySet3);
								Permission value = new Permission(list2, null, roles, this, sharingLinkFacet);
								dictionary[text3] = value;
							}
							else
							{
								Permission item3 = new Permission(identitySet3, SPHttpUtility.Base64UrlEncode(invitedUser.Email), roles, this);
								list.Add(item3);
							}
						}
						else
						{
							IdentitySet identitySet4 = new IdentitySet();
							identitySet4.User = new Identity
							{
								Name = invitedUser.Email
							};
							IdentitySet grantedTo2 = identitySet4;
							Permission item4 = new Permission(grantedTo2, SPHttpUtility.Base64UrlEncode(invitedUser.Email), roles, this);
							list.Add(item4);
						}
					}
					if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.HonorFlexibleLinksKillSwitch, "03/14/2018", "HonorFlexibleLinksKillSwitch"))
					{
						foreach (string key in dictionary.Keys)
						{
							list.Add(dictionary[key]);
						}
					}
				}
				((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
				return new PermissionEntitySet(list, ETagForUpdate, Drive);
			}
			case 6:
			{
				ULS.SendTraceTag(18612740u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result was returned with AccessRequestsQueued status");
				RESTfulOperationContext current = RESTfulOperationContext.Current;
				if (current != null)
				{
					current.StatusCode = HttpStatusCode.Accepted;
				}
				((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
				return new PermissionEntitySet();
			}
			case 3:
				ULS.SendTraceTag(17364992u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result was returned with AccessDenied status. Exception : {0}", new object[1] { val3.ErrorMessage });
				throw new UnauthorizedAccessException(val3.ErrorMessage);
			case 0:
			case 2:
			case 4:
				ULS.SendTraceTag(18612741u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result was returned with {0} status. Exception : {1}", new object[2] { val3.StatusCode, val3.ErrorMessage });
				throw new InvalidRequestFileServiceException(monitoringData, exposeMessageToClient: false, isExpected: true, null, val3.ErrorMessage);
			default:
				ULS.SendTraceTag(17364993u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item.InviteV2:: Result was returned with UnknownError status. Error message : {0}", new object[1] { val3.ErrorMessage });
				if (!string.IsNullOrEmpty(val3.ErrorMessage))
				{
					if (val3.ErrorMessage.Equals(SPResource.GetString(Drive.Web.LanguageCulture, "ShareByLink_Disabled", new object[0])))
					{
						throw new SPException(SPResource.GetString(Drive.Web.LanguageCulture, "ShareByLink_Disabled", new object[0]), -2130575132);
					}
					if (val3.ErrorMessage.Equals(SPResource.GetString(Drive.Web.LanguageCulture, "ShareByLink_EnsureLinkFailed", new object[0])))
					{
						throw new SPException(SPResource.GetString(Drive.Web.LanguageCulture, "ShareByLink_EnsureLinkFailed", new object[0]), -2130575131);
					}
				}
				throw new GeneralFileServiceException(monitoringData, exposeMessageToClient: false, isExpected: false, null, val3.ErrorMessage);
			}
		}
		throw new NotAllowedFileServiceException(monitoringData, exposeMessageToClient: false, isExpected: true, null, "Calling identity doesnt have edit list items permissions");
	}

	[ClientCallableMethod(Name = "embed", RequiredRight = ResourceRight.None)]
	public EmbedInfo Embed(string viewer = "auto", bool chromeless = true, bool allowEdit = false, bool edit = false, string page = null, double zoom = 1.0)
	{
		if (allowEdit)
		{
			edit = true;
		}
		return Preview(viewer, chromeless, edit, page, zoom);
	}

	[ClientCallableMethod(Name = "preview", RequiredRight = ResourceRight.None)]
	public EmbedInfo Preview(string viewer = null, bool chromeless = true, bool allowEdit = false, string page = null, double zoom = 1.0)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.EmbedMonitoringData.APIName, TaggingUtilities.ReserveTag(25289889u), TaggingUtilities.ReserveTag(25289890u), TaggingUtilities.ReserveTag(25289891u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			try
			{
				if (viewer == null)
				{
					viewer = "auto";
				}
				if (viewer.Equals("auto", StringComparison.OrdinalIgnoreCase))
				{
					viewer = "onedrive";
				}
				if (viewer.Equals("office", StringComparison.OrdinalIgnoreCase))
				{
					SPWOPIAction action = (allowEdit ? ((!chromeless) ? ((SPWOPIAction)1) : ((SPWOPIAction)14)) : ((!chromeless) ? ((SPWOPIAction)0) : ((SPWOPIAction)5)));
					EmbedInfo embedInfo = new EmbedInfo();
					embedInfo.GetUrl = OpenWithSet.GetWopiEmbedUrl(this, action);
					return embedInfo;
				}
				if (viewer.Equals("onedrive", StringComparison.OrdinalIgnoreCase))
				{
					if (allowEdit)
					{
						throw new NotSupportedException("Edit is not supported with the OneDrive viewer.");
					}
					if (!chromeless)
					{
						throw new NotSupportedException("Only chromeless view is supported with the OneDrive viewer.");
					}
					if (zoom <= 0.0)
					{
						throw new ArgumentOutOfRangeException("zoom", "Zoom must be a positive value");
					}
					string getUrl = OpenWithSet.Get1UpEmbedUrl(this, page, zoom);
					EmbedInfo embedInfo2 = new EmbedInfo();
					embedInfo2.GetUrl = getUrl;
					return embedInfo2;
				}
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.EmbedMonitoringData, e, val);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(Name = "createLink", RequiredRight = ResourceRight.None)]
	public Permission CreateLink(string type, string scope, Recipients[] recipients, string message, DateTime expirationDateTime)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.CreateLinkMonitoringData.APIName, TaggingUtilities.ReserveTag(8196367u), TaggingUtilities.ReserveTag(8196368u), TaggingUtilities.ReserveTag(8196369u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			return CreateLinkInternal(val, MonitoringDataProvider.CreateLinkMonitoringData, scope, type, recipients, message, expirationDateTime);
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.CreateLinkMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal Permission CreateLinkInternal(SPReliabilityMonitor monitor, MonitoringData monitoringData, string scope, string type, Recipients[] recipients, string message, DateTime expirationDateTime)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Invalid comparison between Unknown and I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected O, but got Unknown
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Expected O, but got Unknown
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected O, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected O, but got Unknown
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Expected O, but got Unknown
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Expected O, but got Unknown
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		if (IsRoot)
		{
			MonitoringData createLinkMonitoringData = MonitoringDataProvider.CreateLinkMonitoringData;
			string message2 = "Create link is not supported on the root folder.";
			throw new NotSupportedFileServiceException(createLinkMonitoringData, exposeMessageToClient: true, isExpected: true, null, message2);
		}
		string text = null;
		bool flag = true;
		bool flag2 = true;
		SPSecurableObject item = (SPSecurableObject)(object)Item;
		bool flag3;
		if (type.Equals("edit", StringComparison.OrdinalIgnoreCase))
		{
			flag3 = true;
		}
		else
		{
			if (!type.Equals("view", StringComparison.OrdinalIgnoreCase))
			{
				MonitoringData createLinkMonitoringData2 = MonitoringDataProvider.CreateLinkMonitoringData;
				string message3 = "Link type must be either 'edit' or 'view'.";
				throw new BadArgumentFileServiceException(createLinkMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message3);
			}
			flag3 = false;
		}
		if (string.IsNullOrEmpty(scope))
		{
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.RespectTALinkSettings))
			{
				ULS.SendTraceTag(19792273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "CreateLink:: Flight RespectTALinkSettings in On. Getting allowed sharingLinkKind from TenantAdmin.");
				SharingLinkKind defaultLinkKind = SPSharingSettingsManager.GetDefaultLinkKind(Drive.Web, item);
				if ((int)defaultLinkKind == 4 || (int)defaultLinkKind == 5)
				{
					ULS.SendTraceTag(19792274u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "CreateLink:: Default linktype set is anonymous links");
					flag2 = false;
					flag = false;
				}
				else if ((int)defaultLinkKind == 3 || (int)defaultLinkKind == 2)
				{
					ULS.SendTraceTag(19792275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "CreateLink:: Default linktype set is Org links.");
					flag2 = true;
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(19792276u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "CreateLink:: SharingLinkKind is either Uninit, Direct or Flexible. Default to old experience");
				}
			}
			if (flag)
			{
				if (FileServiceHelper.IsSharingEnabled(ScopeType.anonymous, Drive.Site.ID, Drive.Web.ID))
				{
					ULS.SendTraceTag(17368963u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "CreateLink:: Scope wasn't provided, defaulting to anonymous.");
					flag2 = false;
				}
				else
				{
					if (!FileServiceHelper.IsSharingEnabled(ScopeType.organization, Drive.Site.ID, Drive.Web.ID))
					{
						ULS.SendTraceTag(18679878u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "CreateLink:: Neither anonymous nor organization links are enabled. Throwing exception.");
						throw new NotAllowedFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, "Anonymous and organization links are both disabled by the admin.");
					}
					ULS.SendTraceTag(18679877u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "CreateLink:: Scope wasn't provided, defaulting to organization.");
					flag2 = true;
				}
			}
		}
		else if (scope.Equals(ScopeType.organization.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			flag2 = true;
		}
		else
		{
			if (!scope.Equals(ScopeType.anonymous.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				string message4 = "Scope must be either 'organization' or 'anonymous'.";
				throw new BadArgumentFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message4);
			}
			flag2 = false;
		}
		if (flag2 && expirationDateTime != DateTime.MinValue)
		{
			string message5 = "ExpirationDateTime is not supported for organization links.";
			throw new BadArgumentFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message5);
		}
		string peoplePickerInput = null;
		if (FeatureHelper.Instance.IsKilled(FileServiceConstants.HonorFlexibleLinksKillSwitch, "03/14/2018", "HonorFlexibleLinksKillSwitch") && recipients != null)
		{
			peoplePickerInput = PermissionHelper.CreatePeoplePickerInput(List.ParentWeb, recipients);
		}
		ShareLinkResponse val = null;
		AccessInformation val2 = AccessInformation.ParseFromSecurableObject(item, List.ParentWeb, (AccessInformationOptions)0);
		text = SPSharingByLinkHelper.GetSharingLink(item, flag3, val2.ElevatedRoleAssignments, (SharingType)(flag2 ? 2 : 0));
		try
		{
			string text2 = ((Item != null && ((SPSecurableObject)Item).DoesUserHavePermissions((SPBasePermissions)4)) ? "allsites.fullcontrol" : string.Empty);
			using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text2))
			{
				SPSite val3 = new SPSite(Drive.Site.ID);
				try
				{
					SPWeb val4 = val3.OpenWeb(Drive.Web.ID);
					try
					{
						SPListItem listItem = PermissionHelper.GetListItem(val4, this);
						if (listItem == null)
						{
							string message6 = "Create link is not supported on the root folder.";
							throw new NotSupportedFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, message6);
						}
						SharingType val5 = (SharingType)(flag2 ? 2 : 0);
						ShareLinkRequest val6 = null;
						if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.HonorFlexibleLinksKillSwitch, "03/14/2018", "HonorFlexibleLinksKillSwitch"))
						{
							ShareLinkRequest val7 = new ShareLinkRequest();
							val7.CreateLink = true;
							ShareLinkSettings val8 = new ShareLinkSettings();
							val8.Expiration = ((expirationDateTime != DateTime.MinValue) ? expirationDateTime.ToString("yyyy-MM-ddTHH:mm:ssK") : null);
							val8.LinkKind = SPShareByLinkHelper.DetermineLinkKind(val5, flag3);
							val7.Settings = val8;
							val6 = val7;
						}
						else
						{
							ShareLinkRequest val9 = new ShareLinkRequest();
							val9.CreateLink = true;
							val9.PeoplePickerInput = peoplePickerInput;
							object emailData;
							if (recipients == null)
							{
								emailData = null;
							}
							else
							{
								EmailData val10 = new EmailData();
								val10.Body = message;
								emailData = val10;
							}
							val9.EmailData = (EmailData)emailData;
							ShareLinkSettings val11 = new ShareLinkSettings();
							val11.Expiration = ((expirationDateTime != DateTime.MinValue) ? expirationDateTime.ToString("yyyy-MM-ddTHH:mm:ssK") : null);
							val11.LinkKind = SPShareByLinkHelper.DetermineLinkKind(val5, flag3);
							val9.Settings = val11;
							val6 = val9;
						}
						val = SPSecurableObjectExtensions.ShareLink(listItem, val6);
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(17883844u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "An invalid operation exception was thrown trying to create a link. This usually happens if the sharing setting has been disabled.");
			throw new NotAllowedFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: true, null, "The feature has been disabled. Please contact your admin to get it enabled.");
		}
		if (HttpContext.Current.Response.Headers.AllKeys.Contains("SharePoint-CreateSharingLink-Error"))
		{
			throw new GeneralFileServiceException(monitoringData, exposeMessageToClient: true, isExpected: false, null, HttpContext.Current.Response.Headers["SharePoint-CreateSharingLink-Error"]);
		}
		if (RESTfulOperationContext.Current != null)
		{
			if (string.IsNullOrEmpty(text))
			{
				RESTfulOperationContext.Current.StatusCode = HttpStatusCode.Created;
			}
			else
			{
				RESTfulOperationContext.Current.StatusCode = HttpStatusCode.OK;
			}
		}
		Permission result = null;
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.HonorFlexibleLinksKillSwitch, "03/14/2018", "HonorFlexibleLinksKillSwitch") && val != null)
		{
			SharingLinkInfo sharingLinkInfo = val.SharingLinkInfo;
			if (sharingLinkInfo != null)
			{
				result = PermissionHelper.ProcessLinkInfo(sharingLinkInfo, null, this, isInherited: false);
			}
		}
		else
		{
			result = (flag3 ? new Permission(RoleType.write, new SharingLinkFacet(SharingLinkType.edit, (!flag2) ? ScopeType.anonymous : ScopeType.organization, val.SharingLinkInfo.Url, () => Drive.SiteWrapper.SiteSubscriptionName), flag2 ? "QTBFQTRGRDItNURFMS00MjkyLUE1QTgtMjhBQUU3RTAzN0Iy" : "OEJBNjA4Q0MtN0Q2MC00RjEzLUEyNzItOEIzQUI5M0ZCOEQ3", this, null, val.SharingLinkInfo.ExpirationDateTime) : new Permission(RoleType.read, new SharingLinkFacet(SharingLinkType.view, (!flag2) ? ScopeType.anonymous : ScopeType.organization, val.SharingLinkInfo.Url, () => Drive.SiteWrapper.SiteSubscriptionName), flag2 ? "N0JCQTQ2MzItRTAxQi00RDlBLUFEMkEtNEZCMTZDRkFDODM3" : "QTIwQjJBQ0YtMDI2Qi00QjM2LUE0QTMtRTYxMDJDM0JDNzYx", this, null, val.SharingLinkInfo.ExpirationDateTime));
		}
		((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
		return result;
	}

	[ClientCallableMethod(Name = "checkout", RequiredRight = ResourceRight.None)]
	public void Checkout()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		SPFile file = Item.File;
		if ((int)file.Level != 255)
		{
			if ((int)file.CheckOutType != 2)
			{
				SPUser lockedByUser = file.LockedByUser;
				throw new BadArgumentFileServiceException(MonitoringDataProvider.CheckoutItemMonitoringData, exposeMessageToClient: true, isExpected: true, null, $"File was already checkedout by {lockedByUser.Email} on {file.LockedDate}");
			}
			file.CheckOut();
		}
	}

	[ClientCallableMethod(Name = "checkin", RequiredRight = ResourceRight.None)]
	public void Checkin(string checkInAs, string comment = "")
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		SPFile file = Item.File;
		if ((int)file.Level != 255)
		{
			throw new BadArgumentFileServiceException(MonitoringDataProvider.CheckinItemMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The file is not checked out.");
		}
		if (string.IsNullOrEmpty(checkInAs))
		{
			checkInAs = (List.EnableMinorVersions ? CheckInAsType.Draft.ToString() : CheckInAsType.Published.ToString());
		}
		if (!Enum.TryParse<CheckInAsType>(checkInAs, ignoreCase: true, out var result))
		{
			throw new InvalidDataException("The provided checkInAs value is not valid.");
		}
		if (!List.EnableMinorVersions && result == CheckInAsType.Draft)
		{
			throw new InvalidOperationException("You cannot checkin as Draft because minor versions are disabled.");
		}
		file.CheckIn(comment, (SPCheckinType)result);
	}

	private string GetTargetUrl(string destFolderId, string destFolderPath, SharepointIdFacet destFolderSharePointIds, string newName, string driveId, out string targetServerRelativeUrl, out string targetParentFolderServerRelativeUrl, out string targetParentFolderAbsoluteUrl, out Drive targetDrive, out SPFolder targetParentFolder)
	{
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		if (FeatureHelper.Instance.IsKilled(GetTargetUrlExaminesSharePointIdsKillSwitch, "20171212", "GetTargetUrlExaminesSharePointIdsKillSwitch"))
		{
			return GetTargetUrlKillSwitched(destFolderId, destFolderPath, newName, driveId, out targetServerRelativeUrl, out targetParentFolderServerRelativeUrl, out targetParentFolderAbsoluteUrl, out targetDrive, out targetParentFolder);
		}
		if (destFolderSharePointIds != null && (destFolderId != null || destFolderPath != null || driveId != null))
		{
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "If sharepointIds is provided in the parent reference no other values can be provided.");
		}
		targetDrive = Drive;
		targetParentFolder = null;
		Guid guid = targetDrive.SiteWrapper.ID;
		Guid guid2 = targetDrive.WebWrapper.ID;
		Guid guid3 = targetDrive.ListWrapper.Id;
		Guid guid4 = Guid.Empty;
		string text = (string.IsNullOrWhiteSpace(newName) ? NameInternal : newName);
		if (destFolderSharePointIds != null)
		{
			bool flag = false;
			if (destFolderSharePointIds.SiteId != null)
			{
				guid = Guid.Parse(destFolderSharePointIds.SiteId);
				flag = true;
			}
			if (destFolderSharePointIds.WebId != null)
			{
				guid2 = Guid.Parse(destFolderSharePointIds.WebId);
				flag = true;
			}
			else if (flag)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "If SiteId is provided, WebId must be provided.");
			}
			if (destFolderSharePointIds.ListId != null)
			{
				guid3 = Guid.Parse(destFolderSharePointIds.ListId);
				flag = true;
			}
			else if (flag)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "If SiteId and/or WebId are provided, ListId must be provided.");
			}
			if (destFolderSharePointIds.ListItemUniqueId != null)
			{
				guid4 = Guid.Parse(destFolderSharePointIds.ListItemUniqueId);
			}
			else if (flag)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "If SiteId and/or WebId and/or ListId are provided, ListItemUniqueId must be provided.");
			}
		}
		else
		{
			if (destFolderPath != null)
			{
				string driveId2 = null;
				destFolderPath = FileServiceHelper.ConvertAbsolutePathToSPPath(destFolderPath, out driveId2);
				if (!string.IsNullOrEmpty(driveId2))
				{
					driveId = driveId2;
				}
			}
			if (!string.IsNullOrEmpty(driveId))
			{
				CompositeDriveId compositeDriveId = DriveIdHelper.Decode(driveId);
				guid = compositeDriveId.SiteId;
				guid2 = compositeDriveId.WebId;
				guid3 = compositeDriveId.ListId;
			}
			if (destFolderId != null)
			{
				guid4 = (string.Equals(destFolderId, FileServiceConstants.FileItemRoot, StringComparison.OrdinalIgnoreCase) ? new Guid(FileServiceConstants.FileItemRootId) : FileServiceHelper.DecodeId(destFolderId, guid, guid2));
			}
		}
		if (targetDrive.SiteWrapper.ID != guid || targetDrive.WebWrapper.ID != guid2 || targetDrive.ListWrapper.Id != guid3)
		{
			DisposalEscrow disposalEscrow = new DisposalEscrow();
			try
			{
				SPSite val = targetDrive.Site;
				SPWeb val2 = targetDrive.Web;
				if (val.ID != guid)
				{
					val = new Microsoft.FileServices.StsomWrappers.SPSiteWrapper(guid).WrappedSite;
					val2 = null;
					disposalEscrow.Add((IDisposable)val);
				}
				if (val2 == null || val2.ID != guid2)
				{
					val2 = val.OpenWeb(guid2);
					disposalEscrow.Add((IDisposable)val2);
				}
				targetDrive = new Drive(val, val2, (SPDocumentLibrary)val2.Lists[guid3], isDefault: false);
			}
			catch
			{
				disposalEscrow.Dispose();
				throw;
			}
		}
		bool flag2 = guid4 != Guid.Empty;
		bool flag3 = IsParameterProvided(destFolderPath);
		if (!flag3 && !flag2)
		{
			targetParentFolder = (IsFolder ? Item.Folder.ParentFolder : Item.File.ParentFolder);
		}
		else
		{
			if (flag2)
			{
				if (targetDrive.List.RootFolderUniqueId == guid4 || string.Equals(guid4.ToString(), FileServiceConstants.FileItemRootId, StringComparison.OrdinalIgnoreCase))
				{
					targetParentFolder = targetDrive.List.RootFolder;
				}
				else
				{
					targetParentFolder = targetDrive.List.ParentWeb.GetFolder(guid4);
				}
			}
			if (flag3)
			{
				SPFolder val3 = null;
				val3 = (destFolderPath.EndsWith("root:", StringComparison.OrdinalIgnoreCase) ? targetDrive.List.RootFolder : ((!FileServiceHelper.AllowPercentAndPound) ? targetDrive.List.ParentWeb.GetFolder(GetSiteRelativeUrlFromDocLibRelativeUrl(destFolderPath, targetDrive.List)) : targetDrive.List.ParentWeb.GetFolder(FileServiceHelper.ConvertPathToResourcePath(GetSiteRelativeUrlFromDocLibRelativeUrl(destFolderPath, targetDrive.List)))));
				if (targetParentFolder != null && targetParentFolder.UniqueId != val3.UniqueId)
				{
					throw new BadArgumentFileServiceException(null, exposeMessageToClient: false, isExpected: true, null, "Destination id and path dont point to the same location");
				}
				targetParentFolder = val3;
			}
		}
		if (targetParentFolder == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Unable to determine the target for the operation.");
		}
		targetParentFolderServerRelativeUrl = targetParentFolder.ServerRelativeUrl;
		targetServerRelativeUrl = SPUrlUtility.CombineUrl(targetParentFolderServerRelativeUrl, text);
		targetParentFolderAbsoluteUrl = targetDrive.List.ParentWeb.Site.MakeFullUrl(targetParentFolder.ServerRelativeUrl);
		return SPUrlUtility.CombineUrl(targetParentFolderAbsoluteUrl, text);
	}

	private string GetTargetUrlKillSwitched(string destFolderId, string destFolderPath, string newName, string driveId, out string targetServerRelativeUrl, out string targetParentFolderServerRelativeUrl, out string targetParentFolderAbsoluteUrl, out Drive targetDrive, out SPFolder targetParentFolder)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		string driveId2 = null;
		string text = (string.IsNullOrWhiteSpace(newName) ? NameInternal : newName);
		targetDrive = Drive;
		targetParentFolder = null;
		if (destFolderPath != null)
		{
			destFolderPath = FileServiceHelper.ConvertAbsolutePathToSPPath(destFolderPath, out driveId2);
			if (!string.IsNullOrEmpty(driveId2))
			{
				driveId = driveId2;
			}
		}
		if (!string.IsNullOrEmpty(driveId))
		{
			CompositeDriveId compositeDriveId = DriveIdHelper.Decode(driveId);
			SPSite wrappedSite = new Microsoft.FileServices.StsomWrappers.SPSiteWrapper(compositeDriveId.SiteId).WrappedSite;
			try
			{
				SPWeb val = wrappedSite.OpenWeb(compositeDriveId.WebId);
				try
				{
					targetDrive = new Drive(wrappedSite, val, (SPDocumentLibrary)val.Lists[compositeDriveId.ListId], isDefault: false);
				}
				catch
				{
					val.Dispose();
					throw;
				}
			}
			catch
			{
				wrappedSite.Dispose();
				throw;
			}
		}
		bool flag = IsParameterProvided(destFolderId);
		bool flag2 = IsParameterProvided(destFolderPath);
		if (!flag2 && !flag)
		{
			targetParentFolder = (IsFolder ? Item.Folder.ParentFolder : Item.File.ParentFolder);
		}
		if (flag)
		{
			Guid guid = (string.Equals(destFolderId, FileServiceConstants.FileItemRoot, StringComparison.OrdinalIgnoreCase) ? new Guid(FileServiceConstants.FileItemRootId) : FileServiceHelper.DecodeId(destFolderId, targetDrive.List.ParentWeb.Site.ID, targetDrive.List.ParentWeb.ID));
			targetParentFolder = (string.Equals(guid.ToString(), FileServiceConstants.FileItemRootId, StringComparison.OrdinalIgnoreCase) ? targetDrive.List.RootFolder : targetDrive.List.ParentWeb.GetFolder(guid));
		}
		if (flag2)
		{
			SPFolder val2 = null;
			val2 = (destFolderPath.EndsWith("root:", StringComparison.OrdinalIgnoreCase) ? targetDrive.List.RootFolder : ((!FileServiceHelper.AllowPercentAndPound) ? targetDrive.List.ParentWeb.GetFolder(GetSiteRelativeUrlFromDocLibRelativeUrl(destFolderPath, targetDrive.List)) : targetDrive.List.ParentWeb.GetFolder(FileServiceHelper.ConvertPathToResourcePath(GetSiteRelativeUrlFromDocLibRelativeUrl(destFolderPath, targetDrive.List)))));
			if (targetParentFolder != null && targetParentFolder.UniqueId != val2.UniqueId)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: false, isExpected: true, null, "Destination id and path dont point to the same location");
			}
			targetParentFolder = val2;
		}
		if (targetParentFolder == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Unable to determine the target for the copy operation.");
		}
		targetParentFolderServerRelativeUrl = targetParentFolder.ServerRelativeUrl;
		targetServerRelativeUrl = SPUrlUtility.CombineUrl(targetParentFolderServerRelativeUrl, text);
		targetParentFolderAbsoluteUrl = targetDrive.List.ParentWeb.Site.MakeFullUrl(targetParentFolder.ServerRelativeUrl);
		return SPUrlUtility.CombineUrl(targetParentFolderAbsoluteUrl, text);
	}

	private string GetSiteRelativeUrlFromDocLibRelativeUrl(string docLibRelativeUrl, SPList list)
	{
		return SPUrlUtility.CombineUrl(list.RootFolder.Url, docLibRelativeUrl);
	}

	private void AttachSharepointIdFacet(string siteId, string webId, string listId, string listItemUniqueId, string listItemId, string siteUrl = null)
	{
		if (IsRoot)
		{
			if (List != null)
			{
				SharepointIds = new SharepointIdFacet(m_drive.Site.ID.ToString(), m_drive.Web.ID.ToString(), List.ID.ToString(), List.RootFolder.UniqueId.ToString(), null, List.ParentWeb.Url);
			}
		}
		else if (!string.IsNullOrEmpty(siteUrl))
		{
			SharepointIds = new SharepointIdFacet(siteId, webId, listId, listItemUniqueId, listItemId, siteUrl);
		}
		else
		{
			SharepointIds = new SharepointIdFacet(siteId, webId, listId, listItemUniqueId, listItemId, (List != null) ? List.ParentWeb.Url : null);
		}
		string tenantId = string.Empty;
		try
		{
			SPTenantStore val = SPTenantStore.TryLoadFromSiteSubscriptionId(SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId), true);
			if (val != null)
			{
				tenantId = val.CompanyId.ToString();
				val.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24479809u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileSystemItem: SiteSubscriptionId is not available. " + ex.ToString());
		}
		SharepointIds.TenantId = tenantId;
	}

	private void AttachSpecialFolderFacet(string id)
	{
		if (id != null && m_drive != null && m_drive.SpecialFoldersMap.ContainsKey(id))
		{
			SpecialFolderFacet = new SpecialFolderFacet(m_drive.SpecialFoldersMap[id]);
		}
	}

	private void AssertRequiredProperties()
	{
		if (m_drive == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Property 'm_drive' must always be provided.");
		}
	}

	internal static string BuildCTag(Guid uniqueId, int contentVersion)
	{
		string text = SPFolder.BuildETag(uniqueId, contentVersion);
		return "\"c:" + text.Substring(1);
	}

	private static void UpdateClientDateTimeValues(DateTime? createdDateTime, DateTime? lastModifiedDateTime, SPListItem item = null, SPFile file = null, SPFolder folder = null, bool suppressVersion = false)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		DateTime valueOrDefault = createdDateTime.GetValueOrDefault();
		DateTime valueOrDefault2 = lastModifiedDateTime.GetValueOrDefault();
		if (valueOrDefault == DateTime.MinValue && valueOrDefault2 == DateTime.MinValue)
		{
			return;
		}
		if (file != null)
		{
			SPFileUpdateInformation val = new SPFileUpdateInformation();
			val.UpdateNoVersion = !FeatureHelper.Instance.IsKilled(AllowVersionSuppressionKillSwitch, "20180131", "AllowVersionSuppressionKillSwitch") && suppressVersion;
			SPFileUpdateInformation val2 = val;
			if (valueOrDefault != DateTime.MinValue)
			{
				val2.UseIncomingCreatedTime = true;
				file.Properties["vti_timecreated"] = valueOrDefault;
			}
			if (valueOrDefault2 != DateTime.MinValue)
			{
				val2.UseIncomingLastModifiedTime = true;
				file.Properties["vti_timelastmodified"] = valueOrDefault2;
			}
			if (!FeatureHelper.Instance.IsKilled(RemoveClientTimestampsKillSwitch, "20180131", "RemoveClientTimestampsKillSwitch"))
			{
				file.Properties.Remove("CreatedDateTime_Client");
				file.Properties.Remove("LastModifiedDateTime_Client");
			}
			file.Update(val2);
		}
		if (folder != null)
		{
			SPFolderUpdateInformation val3 = new SPFolderUpdateInformation();
			val3.UpdateNoVersion = !FeatureHelper.Instance.IsKilled(AllowVersionSuppressionKillSwitch, "20180131", "AllowVersionSuppressionKillSwitch") && suppressVersion;
			SPFolderUpdateInformation val4 = val3;
			if (valueOrDefault != DateTime.MinValue)
			{
				val4.UseIncomingCreatedTime = true;
				folder.Properties["vti_timecreated"] = valueOrDefault;
				val4.UseIncomingLastModifiedTime = true;
				folder.Properties["vti_timelastmodified"] = folder.TimeLastModified;
			}
			if (valueOrDefault2 != DateTime.MinValue)
			{
				val4.UseIncomingLastModifiedTime = true;
				folder.Properties["vti_timelastmodified"] = valueOrDefault2;
			}
			folder.Update(val4);
		}
	}

	private static void MapFsv2StateToVroom(SPListItem sourceItem, Drive targetDrive, string targetAbsoluteUrl, out ISPListItem sourceItemWrapper, out DriveKey targetDriveKey, out ISPResourcePath targetPathWrapper)
	{
		sourceItemWrapper = Selma.Get<ISPListItem>((object)new
		{
			underlying = sourceItem
		});
		targetDriveKey = new DriveKey(targetDrive.SiteWrapper.ID, targetDrive.WebWrapper.ID, targetDrive.ListWrapper.Id);
		targetPathWrapper = Selma.Get<ISPResourcePath>((object)new
		{
			underlying = FileServiceHelper.ConvertPathToResourcePath(Uri.UnescapeDataString(targetAbsoluteUrl))
		});
	}

	private static void RedirectToOperationEndpoint(Drive sourceDrive, MoveCopyJobId jobId)
	{
		if (sourceDrive == null)
		{
			throw new ArgumentNullException("drive");
		}
		if (jobId == null)
		{
			throw new ArgumentNullException("jobId");
		}
		Uri uri = UrlHelper.GenerateOperationsUrl(sourceDrive, jobId.JobId, jobId.GenerateContext());
		uri = ProofTokenUtility.AddHashedProofTokenToUri(sourceDrive.List.ParentWeb, uri, DateTime.UtcNow.AddDays(1.0), false, false);
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		current.Location = uri;
		current.StatusCode = HttpStatusCode.Accepted;
	}

	private bool IsParameterProvided(string parameter)
	{
		return !string.IsNullOrWhiteSpace(parameter);
	}

	private FileSystemItem GetReturnedFile(string targetServerRelativeUrl)
	{
		return GetReturnedFile(m_drive, targetServerRelativeUrl);
	}

	private FileSystemItem GetReturnedFile(Drive drive, string targetServerRelativeUrl)
	{
		string leafName = FileServiceHelper.GetLeafName(targetServerRelativeUrl);
		SPListItem item = FileServiceHelper.QueryListItem(drive.List, FileServiceHelper.GetParentFolderUrl(targetServerRelativeUrl), leafName, FileSystemItemIdType.Path);
		return new FileSystemItem(drive, drive.List, item, leafName, isRoot: false, null);
	}

	internal FileSystemItem GetReturnedFolder(string targetServerRelativeUrl)
	{
		return GetReturnedFolder(m_drive, targetServerRelativeUrl);
	}

	internal FileSystemItem GetReturnedFolder(Drive drive, string targetServerRelativeUrl)
	{
		string leafName = FileServiceHelper.GetLeafName(targetServerRelativeUrl);
		SPListItem item = FileServiceHelper.QueryListItem(drive.List, FileServiceHelper.GetParentFolderUrl(targetServerRelativeUrl), leafName, FileSystemItemIdType.Path);
		return new FileSystemItem(drive, drive.List, item, leafName, isRoot: false, null);
	}

	private IdentitySet GetIdentity(IdentityType identityType)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		if (Item == null)
		{
			return null;
		}
		IdentitySet identitySet = new IdentitySet();
		string fieldValue = GetFieldValue((identityType == IdentityType.CreatedBy) ? "Author" : "Editor");
		if (string.IsNullOrWhiteSpace(fieldValue))
		{
			identitySet.User = null;
		}
		else
		{
			AssignUserDirectoryIds();
			SPFieldUserValue val = new SPFieldUserValue(m_item.ParentList.Lists.Web, fieldValue);
			if (((SPFieldLookupValue)val).LookupId != 1073741822)
			{
				identitySet.User = new Identity();
				if (SPEnvironment.IsSpo)
				{
					identitySet.User.Id = ((identityType == IdentityType.CreatedBy) ? AuthorDirectoryId : EditorDirectoryId);
				}
				else
				{
					identitySet.User.Id = val.LoginName;
				}
				identitySet.User.Email = val.Email;
				identitySet.User.Name = ((SPFieldLookupValue)val).LookupValue;
			}
		}
		string fieldValue2 = GetFieldValue((identityType == IdentityType.CreatedBy) ? "AppAuthor" : "AppEditor");
		if (fieldValue2 == null)
		{
			identitySet.Application = null;
		}
		else
		{
			SPFieldLookupValue val2 = new SPFieldLookupValue(fieldValue2);
			identitySet.Application = new Identity();
			identitySet.Application.Id = GetApplicationIdentifier(val2.LookupId);
			identitySet.Application.Name = val2.LookupValue;
		}
		return identitySet;
	}

	private IEnumerable<SPSiteAppPrincipalInfo> GetSiteAppPrincipals()
	{
		HttpContext current = HttpContext.Current;
		IDictionary<Guid, SPSiteAppPrincipalInfo[]> dictionary = current.Items["Microsoft.FileServices.FileSystemItem.SiteAppPrincipals"] as IDictionary<Guid, SPSiteAppPrincipalInfo[]>;
		if (dictionary == null)
		{
			dictionary = new Dictionary<Guid, SPSiteAppPrincipalInfo[]>();
			current.Items["Microsoft.FileServices.FileSystemItem.SiteAppPrincipals"] = dictionary;
		}
		if (!dictionary.TryGetValue(SiteId, out var value))
		{
			value = List.ParentWeb.GetSiteAppPrincipals().ToArray();
			dictionary[SiteId] = value;
		}
		return value;
	}

	private string GetApplicationIdentifier(int id)
	{
		string text = null;
		if (!FeatureHelper.Instance.IsKilled(UseSiteAppPrincipalsCache, "8/31/2017", "UseSiteAppPrincipalsCache"))
		{
			text = (from principal in GetSiteAppPrincipals()
				where principal.Id == id
				select principal.EncodedIdentityClaim).FirstOrDefault();
		}
		else
		{
			foreach (SPSiteAppPrincipalInfo siteAppPrincipal in List.ParentWeb.GetSiteAppPrincipals())
			{
				if (siteAppPrincipal.Id == id)
				{
					text = siteAppPrincipal.EncodedIdentityClaim;
					break;
				}
			}
		}
		if (text == null)
		{
			return null;
		}
		return SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(text);
	}

	private void AssignUserDirectoryIds()
	{
		if (!m_DirectoryIDFetched)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			FileServiceHelper.InitalizeLoginNameToIdMap(dictionary, Item, "Author_x005f_Name");
			FileServiceHelper.InitalizeLoginNameToIdMap(dictionary, Item, "Editor_x005f_Name");
			FileServiceHelper.LoadLoginNameDirectoryIDMap(dictionary);
			AssignUserDirectoryIdsFromMap(dictionary);
		}
	}

	private string GetFieldValue(string fieldName)
	{
		return Item.GetValue(fieldName, false)?.ToString();
	}

	private DateTime? GetDateTime(string fieldName)
	{
		if (Item == null)
		{
			return null;
		}
		object value = Item.GetValue(fieldName, false);
		return ConvertTo(value, DateTime.UtcNow);
	}

	private DateTime? GetSkySyncDateTime(string fieldName)
	{
		if (Item == null)
		{
			return null;
		}
		return SyncUtils.GetUTCDateTimeFromListItem(Item, fieldName, true);
	}

	private static DateTime UtcDateTimeToUtcDateTime(DateTime value)
	{
		return DateTime.SpecifyKind(value, DateTimeKind.Utc);
	}

	private string GetContentDownloadUrlFormat(string format, string template)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		string extension = Path.GetExtension(m_item.Url);
		SPWeb web = m_item.Web;
		_ = m_item.Web.Site;
		MediaTAUrlGenerator val = new MediaTAUrlGenerator(web, m_item, m_item.UniqueId, extension, m_item.Level);
		if (!FeatureHelper.Instance.IsKilled(AddGlbAndHtmlFormatSupportKillSwitch, "20180416", "AddGlbAndHtmlFormatSupportKillSwitch"))
		{
			if (format != null)
			{
				switch (format.ToLowerInvariant())
				{
				case "dash":
				case "hls":
					if (string.IsNullOrEmpty(template) || string.Compare(template, "timeline", StringComparison.OrdinalIgnoreCase) == 0)
					{
						template = "index";
					}
					else
					{
						if (string.Compare(template, "segmentnumber", StringComparison.OrdinalIgnoreCase) != 0)
						{
							throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Invalid template.");
						}
						template = "index-segmentnumber";
					}
					return val.GenerateVideoManifestUrl(false, format, template);
				case "glb":
					return val.GenerateMediaTAUrl("transform", "glb", false);
				case "html":
					return val.GenerateMediaTAUrl("transform", "html", false);
				case "pdf":
					return val.GeneratePdfConversionUrl(false);
				}
			}
		}
		else
		{
			if (string.Compare(format, "pdf", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return val.GeneratePdfConversionUrl(false);
			}
			if (string.Compare(format, "hls", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(format, "dash", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (string.IsNullOrEmpty(template) || string.Compare(template, "timeline", StringComparison.OrdinalIgnoreCase) == 0)
				{
					template = "index";
				}
				else
				{
					if (string.Compare(template, "segmentnumber", StringComparison.OrdinalIgnoreCase) != 0)
					{
						throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Invalid template.");
					}
					template = "index-segmentnumber";
				}
				return val.GenerateVideoManifestUrl(false, format, template);
			}
		}
		return null;
	}

	internal static ItemReference GetFolderItemReference(Drive drive, SPFolder spFolder, Guid siteId, Guid webId)
	{
		if (spFolder == null)
		{
			ULS.SendTraceTag(7647815u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileSystemItem constructor throw ArguementNullExcpetion");
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'spFolder' was not provided.");
		}
		ItemReference itemReference = new ItemReference();
		itemReference.DriveId = drive.Id;
		itemReference.Path = FileServiceHelper.ConvertSPUrlToAbsolutePath(drive, spFolder.Url);
		itemReference.SharepointIds = new SharepointIdFacet(siteId, webId, drive.List.ID, spFolder.UniqueId, null, spFolder.ParentWeb.Url);
		ItemReference itemReference2 = itemReference;
		if (itemReference2.Path.EndsWith("root:", StringComparison.OrdinalIgnoreCase))
		{
			itemReference2.Id = FileServiceHelper.EncodeId(siteId, webId, FileServiceConstants.FileItemRootIdGuid);
		}
		else
		{
			itemReference2.Id = FileServiceHelper.EncodeId(siteId, webId, spFolder.UniqueId);
		}
		if (drive != null && itemReference2 != null)
		{
			string driveType = FileServiceHelper.GetDriveType(drive.Web.WebTemplateId);
			if (!string.IsNullOrEmpty(driveType))
			{
				itemReference2.DriveType = driveType;
			}
		}
		return itemReference2;
	}

	internal static ItemReference GetFolderItemReference(Drive drive, string itemUrl, Guid parentFolderId, Guid siteId, Guid webId, Guid originalParentFolderId)
	{
		ItemReference itemReference = new ItemReference();
		itemReference.DriveId = drive.Id;
		itemReference.Path = ((itemUrl != null) ? FileServiceHelper.ConvertSPUrlToAbsolutePath(drive, FileServiceHelper.GetParentFolderUrl(itemUrl)) : null);
		ItemReference itemReference2 = itemReference;
		if (parentFolderId != Guid.Empty)
		{
			itemReference2.Id = FileServiceHelper.EncodeId(siteId, webId, parentFolderId);
			itemReference2.SharepointIds = new SharepointIdFacet(siteId, webId, drive.List.ID, originalParentFolderId, null, drive.Web.Url);
		}
		if (drive != null && itemReference2 != null)
		{
			string driveType = FileServiceHelper.GetDriveType(drive.Web.WebTemplateId);
			if (!string.IsNullOrEmpty(driveType))
			{
				itemReference2.DriveType = driveType;
			}
		}
		return itemReference2;
	}

	internal void AssignUserDirectoryIdsFromMap(Dictionary<string, string> loginNameToDirectoryIdMap)
	{
		if (!m_DirectoryIDFetched)
		{
			if (loginNameToDirectoryIdMap == null)
			{
				ULS.SendTraceTag(7647816u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileSystemItem:AssignUserDirectoryIdsFromMap has null input.");
				throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Parameter 'loginNameToDirectoryIdMap' was not provided.");
			}
			string loginName = FileServiceHelper.GetLoginName(Item, "Author_x005f_Name");
			if (!string.IsNullOrEmpty(loginName) && loginNameToDirectoryIdMap.ContainsKey(loginName))
			{
				AuthorDirectoryId = loginNameToDirectoryIdMap[loginName];
			}
			loginName = FileServiceHelper.GetLoginName(Item, "Editor_x005f_Name");
			if (!string.IsNullOrEmpty(loginName) && loginNameToDirectoryIdMap.ContainsKey(loginName))
			{
				EditorDirectoryId = loginNameToDirectoryIdMap[loginName];
			}
			m_DirectoryIDFetched = true;
		}
	}

	internal static DateTime ConvertTo(object obj, DateTime defaultValue)
	{
		try
		{
			if (obj == null)
			{
				return defaultValue;
			}
			if (obj is DateTime value)
			{
				return UtcDateTimeToUtcDateTime(value);
			}
			string text = obj.ToString();
			if (string.IsNullOrEmpty(text))
			{
				return defaultValue;
			}
			DateTime value2 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text);
			return UtcDateTimeToUtcDateTime(value2);
		}
		catch
		{
			return defaultValue;
		}
	}

	internal int GetInt(string fieldName)
	{
		object value = Item.GetValue(fieldName, false);
		if (value == null)
		{
			ULS.SendTraceTag(21559368u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item {0} does not have a value for {1}, or the field is not defined in the list.", new object[2] { Id, fieldName });
			return 0;
		}
		if (value is int)
		{
			return (int)value;
		}
		string text = value.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		return int.Parse(text, CultureInfo.InvariantCulture);
	}

	internal long GetInt64(string fieldName)
	{
		object value = Item.GetValue(fieldName, false);
		if (value == null)
		{
			ULS.SendTraceTag(21559369u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Item {0} does not have a value for {1}, or the field is not defined in the list.", new object[2] { Id, fieldName });
			return 0L;
		}
		if (value is long)
		{
			return (long)value;
		}
		string text = value.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return 0L;
		}
		return long.Parse(text, CultureInfo.InvariantCulture);
	}

	bool IEntityTagComparer.Matches(string currentETag)
	{
		string expectedETag;
		return ((IEntityTagComparer)this).Matches(currentETag, out expectedETag);
	}

	bool IEntityTagComparer.Matches(string currentETag, out string expectedETag)
	{
		if (currentETag.StartsWith("\"c:", StringComparison.Ordinal))
		{
			expectedETag = CTag;
		}
		else
		{
			expectedETag = ETag;
		}
		return currentETag == expectedETag;
	}

	private ProofTokenDetails GetToken(string url, string rootUrl)
	{
		ProofTokenDetails value = null;
		try
		{
			m_accessTokenInfoKeyedByUrl.TryGetValue(url, out value);
			if (value == null)
			{
				string text = null;
				if (!url.StartsWith(rootUrl))
				{
					throw new GeneralFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "url and rootUrl are incompatible");
				}
				text = ProofTokenUtility.GetHashedProofToken(Drive.Web, new Uri(url), DateTime.UtcNow.AddHours(24.0), false, false, false);
				if (!string.IsNullOrEmpty(text))
				{
					ProofTokenDetails proofTokenDetails = new ProofTokenDetails();
					proofTokenDetails.TempAuthToken = text;
					value = proofTokenDetails;
					m_accessTokenInfoKeyedByUrl.Add(url, value);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22421721u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileSystemItem.GetToken. Exception trying to get access token: {0}. RootUrl:{1}. URL:{2}", new object[3] { ex, rootUrl, url });
		}
		return value;
	}

	private static string Combine(string uri1, string uri2)
	{
		if (uri1 == null)
		{
			return uri2;
		}
		if (uri2 == null)
		{
			return uri1;
		}
		return $"{uri1.TrimEnd('/')}/{uri2.TrimStart('/')}";
	}
}
