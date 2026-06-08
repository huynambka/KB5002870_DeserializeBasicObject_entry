using System;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.SitesApi;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "share", RequiredRight = ResourceRight.None, ServerTypeId = "9E0497BF-B9F8-4604-AFAF-D7744566EB74", EntityKeyPropertyNames = "Id", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Share : BaseItem, IDisposable
{
	private static readonly Guid SharesCacheDriveItemKillSwitch = new Guid("04632CC7-AC48-46E2-9980-D021F8629D2A");

	private readonly ISPListWrapper m_listWrapper;

	private readonly ISPListItemWrapper m_listItemWrapper;

	private readonly ISPSiteWrapper m_siteWrapper;

	private readonly ISPWebWrapper m_webWrapper;

	private FileSystemItem m_driveItem;

	private bool m_disposed;

	[ClientCallableProperty(Name = "driveItem", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public FileSystemItem DriveItem => Root;

	[ClientCallableProperty(Name = "list", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public List List
	{
		get
		{
			if (m_listWrapper == null)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Share url does not point to a list");
			}
			return new List(Site, m_listWrapper);
		}
	}

	[ClientCallableProperty(Name = "listItem", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public ListItem ListItem
	{
		get
		{
			if (m_listItemWrapper == null)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Share url does not point to a list item");
			}
			return new ListItem(List, m_listItemWrapper);
		}
	}

	public IdentitySet Owner
	{
		get
		{
			IdentitySet identitySet = new IdentitySet();
			identitySet.User = new Identity
			{
				Id = "",
				Name = ""
			};
			return identitySet;
		}
	}

	[ClientCallableProperty(Name = "root", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public FileSystemItem Root
	{
		get
		{
			if (m_listItemWrapper == null)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Share url does not point to a drive item");
			}
			if (FeatureHelper.Instance.IsKilled(SharesCacheDriveItemKillSwitch, "3/30/2018", "SharesCacheDriveItemKillSwitch") || m_driveItem == null)
			{
				Drive drive = new Drive(m_siteWrapper, m_webWrapper, m_listWrapper, isDefault: false);
				try
				{
					SPList wrappedList = ((SPListWrapper)m_listWrapper).WrappedList;
					SPListItem wrappedListItem = ((SPListItemWrapper)m_listItemWrapper).WrappedListItem;
					FileSystemItem fileSystemItem = FileServiceHelper.FileSystemItemFromListItem(drive, wrappedList, wrappedListItem, FileServiceHelper.GetStandardId(wrappedListItem, FileSystemItemIdType.CompositeId, null), isRoot: false, null);
					fileSystemItem.LinkFeatures = LinkFeatures;
					m_driveItem = fileSystemItem;
				}
				catch (Exception)
				{
					drive?.Dispose();
					throw;
				}
			}
			return m_driveItem;
		}
	}

	[ClientCallableProperty(Name = "site", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public Site Site => new Site(useLegacyBetaBehavior: false, m_siteWrapper, m_webWrapper);

	[ClientCallableProperty(Name = "permission", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public Permission Permission
	{
		get
		{
			if (LinkData == null)
			{
				return null;
			}
			return PermissionHelper.ProcessLinkData(LinkUrl, LinkData, DriveItem, isInherited: false);
		}
	}

	[ClientCallableProperty(Name = "sharepointIds", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public SharepointIdFacet SharePointIds
	{
		get
		{
			Guid? shareId = null;
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2ReturnSPOShareId) && LinkData != null && LinkData.ShareId != default(Guid))
			{
				shareId = LinkData.ShareId;
			}
			SharepointIdFacet sharepointIdFacet = new SharepointIdFacet(m_siteWrapper.ID, m_webWrapper.ID, m_listWrapper.Id, m_listItemWrapper.UniqueId, m_listItemWrapper.Id.ToString(), m_webWrapper.Url);
			sharepointIdFacet.ShareId = shareId;
			return sharepointIdFacet;
		}
	}

	[ClientCallableInstanceAnnotation("onedrive", "linkFeatures", "Client features that must be implemented to interact with the link", "linkFeatures")]
	public SharingLinkFeature[] LinkFeatures { get; set; }

	internal string LinkUrl { get; private set; }

	internal SharingLinkData LinkData { get; private set; }

	internal Uri UrlPath { get; private set; }

	internal Share(string linkUrl, SharingLinkData linkData, ISPSiteWrapper site, ISPWebWrapper web, ISPListWrapper list, ISPListItemWrapper listItem, SharingLinkFeature[] linkFeaturesAnnotation = null)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_listWrapper = list;
		m_listItemWrapper = listItem;
		m_siteWrapper = site;
		m_webWrapper = web;
		Id = null;
		if (m_listItemWrapper != null)
		{
			Name = m_listItemWrapper.Name;
		}
		else if (m_listWrapper != null)
		{
			Name = m_listWrapper.Title;
		}
		else
		{
			Name = m_webWrapper.Name;
		}
		LinkUrl = linkUrl;
		LinkData = linkData;
		LinkFeatures = linkFeaturesAnnotation;
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_webWrapper != null)
			{
				m_webWrapper.Dispose();
			}
			if (m_siteWrapper != null)
			{
				m_siteWrapper.Dispose();
			}
			m_disposed = true;
		}
	}
}
