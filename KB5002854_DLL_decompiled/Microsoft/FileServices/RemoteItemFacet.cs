using System;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "remoteItem", RequiredRight = ResourceRight.None, ServerTypeId = "FD10FC02-F858-4153-A6C8-CA8B2281D5EB", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class RemoteItemFacet
{
	private string m_id;

	private long m_size;

	private string m_url;

	private string m_webUrl;

	private string m_serverRedirectedUrl;

	private string m_siteId;

	private string m_webId;

	private string m_listId;

	private string m_parentId;

	private string m_parentLink;

	private DateTime m_lastModifiedDateTime;

	private DateTime m_createdDateTime;

	private string m_fileName;

	private IdentitySet m_createdBy;

	private IdentitySet m_modifiedBy;

	private FolderFacet m_folderFacet;

	private FileFacet m_fileFacet;

	private SpecialFolderFacet m_specialFolderFacet;

	private PackageFacet m_packageFacet;

	private Drive m_drive;

	private string m_remoteDriveId;

	private int? m_webTemplateId;

	internal static readonly Guid SWMRemoteSiteUrlKillSwitch = Guid.Parse("5105BD8A-BD38-4114-8606-31CC2C74CE4E");

	internal static readonly Guid VroomXGeoKillSwitch_RemoteItemFacet = Guid.Parse("BC07B9AC-CCC8-492C-AFBC-1A83E1095892");

	internal static readonly Guid VroomTenantId_RemoteItemFacet = Guid.Parse("5A7BA7D6-2FEF-4B26-8759-C24F41CBDD79");

	public string RemoteDriveId
	{
		get
		{
			if (string.IsNullOrEmpty(m_remoteDriveId))
			{
				GetListIdWarningCanBeExpensive();
				if (!string.IsNullOrEmpty(m_listId))
				{
					m_remoteDriveId = DriveIdHelper.Encode(new Guid(m_siteId), new Guid(m_webId), new Guid(m_listId));
				}
			}
			return m_remoteDriveId;
		}
	}

	[ClientCallableProperty(Name = "formats", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public FormatsFacet FormatsFacet { get; internal set; }

	[ClientCallableProperty(Name = "sharepointIds", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public SharepointIdFacet SharepointIds { get; internal set; }

	[ClientCallableProperty(Name = "createdBy", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public IdentitySet CreatedBy => m_createdBy;

	[ClientCallableProperty(Name = "lastModifiedBy", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public IdentitySet LastModifiedBy => m_modifiedBy;

	[ClientCallableProperty(Name = "name", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string Name
	{
		get
		{
			if (m_fileName == null)
			{
				return null;
			}
			if (SPUtility.NeedsClientFileRestore(m_fileName))
			{
				return SPUtility.GetOriginalClientFilename(m_fileName, false);
			}
			return m_fileName;
		}
	}

	[ClientCallableProperty(Name = "shared", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public SharedFacet SharedFacet { get; internal set; }

	[ClientCallableProperty(Name = "id", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string Id => m_id;

	[ClientCallableProperty(Name = "size", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public long Size => m_size;

	[ClientCallableProperty(Name = "fileSystemInfo", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public FileSystemInfoFacet FileSystemInfo => new FileSystemInfoFacet(CreatedDateTime, LastModifiedDateTime);

	[ClientCallableProperty(Name = "parentReference", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public ItemReference ParentReference
	{
		get
		{
			try
			{
				GetListIdWarningCanBeExpensive();
				Guid siteId = new Guid(m_siteId);
				Guid webId = new Guid(m_webId);
				Guid listId = new Guid(m_listId);
				ItemReference folderItemReference = GetFolderItemReference(siteId, webId, listId);
				if (folderItemReference != null && m_webTemplateId.HasValue)
				{
					string driveType = FileServiceHelper.GetDriveType(m_webTemplateId.Value);
					if (!string.IsNullOrEmpty(driveType))
					{
						folderItemReference.DriveType = driveType;
					}
				}
				if (!string.IsNullOrEmpty(m_parentId) && folderItemReference != null)
				{
					Guid guid = new Guid(m_parentId);
					Guid docId = ((!string.IsNullOrEmpty(m_parentLink) && m_parentLink.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase)) ? FileServiceConstants.FileItemRootIdGuid : guid);
					folderItemReference.Id = FileServiceHelper.EncodeId(siteId, webId, docId);
					folderItemReference.SharepointIds = new SharepointIdFacet(siteId, webId, listId, guid, null, m_webUrl);
					return folderItemReference;
				}
				return folderItemReference;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19703198u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "RemoteItemFacet.ParentReference::Exception thrown in ParentReference property. Swallowing the exception: {0}", new object[1] { ex.ToString() });
				return null;
			}
		}
	}

	[ClientCallableProperty(Name = "webUrl", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string WebUrl
	{
		get
		{
			if (FeatureHelper.Instance.IsKilled(FileServiceConstants.NonClientFileRestoreKillSwitch, "08/29/2016", "NonClientFileRestoreKillSwitch"))
			{
				if (!string.IsNullOrEmpty(m_serverRedirectedUrl))
				{
					string text = m_serverRedirectedUrl;
					if (SPUtility.NeedsClientFileRestore(text))
					{
						text = SPUtility.GetOriginalClientFilename(text, false);
					}
					return SPHttpUtility.UrlPathEncode(text, false, true, true);
				}
				return WebDavUrl;
			}
			if (!string.IsNullOrEmpty(m_serverRedirectedUrl))
			{
				return m_serverRedirectedUrl;
			}
			return WebDavUrl;
		}
	}

	[ClientCallableProperty(Name = "webDavUrl", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public string WebDavUrl
	{
		get
		{
			string text = m_url;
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

	[ClientCallableProperty(Name = "createdDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DateTime CreatedDateTime => m_createdDateTime;

	[ClientCallableProperty(Name = "lastModifiedDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DateTime LastModifiedDateTime => m_lastModifiedDateTime;

	[ClientCallableProperty(Name = "folder", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public FolderFacet FolderFacet => m_folderFacet;

	[ClientCallableProperty(Name = "package", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public PackageFacet PackageFacet => m_packageFacet;

	[ClientCallableProperty(Name = "file", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public FileFacet FileFacet => m_fileFacet;

	[ClientCallableProperty(Name = "specialFolder", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public SpecialFolderFacet SpecialFolderFacet => m_specialFolderFacet;

	internal RemoteItemFacet()
	{
	}

	internal RemoteItemFacet(Drive drive, string fileName, string uniqueId, long size, string url, string serverRedirectedUrl, string siteId, string webId, string listId, string listItemId, string tenantId, DateTime lastModifiedDateTime, DateTime createdDateTime, IdentitySet createdBy, IdentitySet modifiedBy, IdentitySet sharedBy, DateTime? sharedDateTime, FolderFacet folderFacet, string progId, string webUrl = null, string parentId = null, string parentLink = null, bool isItemShared = false, int? webTemplateId = null, string tenantName = null, string remoteSiteUrl = null)
		: this()
	{
		m_drive = drive;
		m_fileName = fileName;
		m_webUrl = webUrl;
		m_parentId = parentId;
		m_parentLink = parentLink;
		m_webTemplateId = webTemplateId;
		Guid result = Guid.Empty;
		if (!string.IsNullOrEmpty(uniqueId) && !Guid.TryParse(uniqueId, out result))
		{
			throw new ArgumentException("Invalid unique id passed in");
		}
		if (isItemShared)
		{
			SharedFacet = new SharedFacet
			{
				Scope = "users",
				SharedBy = ((sharedBy != null) ? sharedBy : null)
			};
			if (sharedDateTime.HasValue)
			{
				SharedFacet.SharedDateTime = sharedDateTime.Value;
			}
		}
		if (result != Guid.Empty)
		{
			m_id = FileServiceHelper.EncodeId(new Guid(siteId), new Guid(webId), result);
		}
		m_size = size;
		m_url = url;
		m_serverRedirectedUrl = serverRedirectedUrl;
		m_siteId = siteId;
		m_webId = webId;
		m_listId = listId;
		m_lastModifiedDateTime = lastModifiedDateTime;
		m_createdDateTime = createdDateTime;
		m_createdBy = createdBy;
		m_modifiedBy = modifiedBy;
		if (progId == "OneNote.Notebook")
		{
			m_packageFacet = new PackageFacet
			{
				Type = "oneNote"
			};
		}
		else if (folderFacet != null)
		{
			m_folderFacet = folderFacet;
		}
		else
		{
			m_fileFacet = new FileFacet(null, FileServiceHelper.GetMimeTypeFromName(m_fileName));
		}
		if (!string.IsNullOrEmpty(uniqueId) && m_drive != null && m_drive.SpecialFoldersMap.ContainsKey(uniqueId))
		{
			m_specialFolderFacet = new SpecialFolderFacet(m_drive.SpecialFoldersMap[uniqueId]);
		}
		string text = null;
		if (!FeatureHelper.Instance.IsKilled(SWMRemoteSiteUrlKillSwitch, "09/28/2017", "SWMRemoteSiteUrlKillSwitch") && !string.IsNullOrEmpty(remoteSiteUrl))
		{
			text = remoteSiteUrl;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = webUrl;
		}
		SharepointIds = new SharepointIdFacet(siteId, webId, listId, (!string.IsNullOrEmpty(uniqueId) && result != Guid.Empty) ? uniqueId : null, listItemId, text)
		{
			TenantDisplayName = tenantName
		};
		if (!FeatureHelper.Instance.IsKilled(VroomTenantId_RemoteItemFacet, "11/20/2017", "VroomTenantId_RemoteItemFacet") && !string.IsNullOrEmpty(tenantId))
		{
			if (Guid.TryParse(tenantId, out var result2))
			{
				SharepointIds.TenantId = result2.ToString();
				return;
			}
			ULS.SendTraceTag(25715852u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Could not parse tenant id:{0}", new object[1] { tenantId });
		}
	}

	private string GetListIdWarningCanBeExpensive()
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		if (string.IsNullOrEmpty(m_listId))
		{
			ULS.SendTraceTag(22426261u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ListId was not populated so making an expensive call to get ListId. SiteId:{0}. WebId:{1}", new object[2] { m_siteId, m_webId });
			Guid guid = new Guid(m_siteId);
			Guid guid2 = new Guid(m_webId);
			try
			{
				if (!FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_RemoteItemFacet, "10/20/2017", "VroomXGeoKillSwitch_RemoteItemFacet"))
				{
					SPSite wrappedSite = new SPSiteWrapper(guid).WrappedSite;
					try
					{
						SPWeb val = wrappedSite.OpenWeb(guid2);
						try
						{
							SPListItem listItem = val.GetListItem(m_url);
							m_listId = listItem.ParentList.ID.ToString();
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)wrappedSite)?.Dispose();
					}
				}
				else
				{
					SPSite val2 = new SPSite(guid);
					try
					{
						SPWeb val3 = val2.OpenWeb(guid2);
						try
						{
							SPListItem listItem2 = val3.GetListItem(m_url);
							m_listId = listItem2.ParentList.ID.ToString();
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
			catch (Exception ex)
			{
				ULS.SendTraceTag(22381696u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "RemoteItemFacet.SetListId::Exception thrown when trying to fetch the list id. Swallowing the exception: {0}", new object[1] { ex.ToString() });
			}
		}
		return m_listId;
	}

	internal static ItemReference GetFolderItemReference(Guid siteId, Guid webId, Guid listId)
	{
		ItemReference itemReference = new ItemReference();
		itemReference.DriveId = DriveIdHelper.Encode(siteId, webId, listId);
		return itemReference;
	}
}
