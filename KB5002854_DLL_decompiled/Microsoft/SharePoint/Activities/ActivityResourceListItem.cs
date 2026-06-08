using System;

namespace Microsoft.SharePoint.Activities;

internal class ActivityResourceListItem : ActivityResource
{
	private SPListItem m_item;

	internal SPListItem Item => m_item;

	public override Guid UniqueId => m_item.UniqueId;

	public override Guid ListId => m_item.ParentList.ID;

	public override Guid WebId => m_item.Web.ID;

	public override Guid SiteId => m_item.Web.Site.ID;

	public override Guid OrgId => Guid.Empty;

	public override bool HaveItemId => true;

	public override int ItemId => m_item.ID;

	public override bool IsFolder => m_item.FileSystemObjectType == SPFileSystemObjectType.Folder;

	public override string ContentTypeId => m_item.ContentTypeId.StringValue;

	public override string Title => m_item.Title;

	public override SPResourcePath Path => m_item.Path;

	public override SPResourcePath WebPath => m_item.Web.Path;

	public override string SiteCollectionUrl => m_item.Web.Site.Url;

	public override SPResourcePath ServerRelativePath => m_item.Web.GetServerRelativeUrlFromUrl(Path);

	public override Uri LinkingUri => m_item.LinkingUri;

	public override long? BSN
	{
		get
		{
			if (m_item.File != null)
			{
				return m_item.File.NextBSN;
			}
			return null;
		}
	}

	internal ActivityResourceListItem(SPListItem item)
	{
		m_item = item;
	}

	public override string GetDirectUrl(bool encode)
	{
		return SPObjectSharingInformation.GetDirectUrl(m_item, encode);
	}
}
