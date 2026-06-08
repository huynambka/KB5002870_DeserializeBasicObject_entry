using System;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

internal class SPActivityResourceNative : ActivityResource
{
	private Guid? m_uniqueId;

	private Guid? m_listId;

	private Guid? m_webId;

	private Guid? m_siteId;

	private Guid? m_orgId;

	private SPResourcePath m_webPath;

	private SPResourcePath m_path;

	private SPResourcePath m_serverRelativePath;

	private string m_siteCollectionUrl;

	public override Guid UniqueId
	{
		get
		{
			if (!m_uniqueId.HasValue)
			{
				return Guid.Empty;
			}
			return m_uniqueId.Value;
		}
	}

	public override Guid ListId
	{
		get
		{
			if (!m_listId.HasValue)
			{
				return Guid.Empty;
			}
			return m_listId.Value;
		}
	}

	public override Guid WebId
	{
		get
		{
			if (!m_webId.HasValue)
			{
				return Guid.Empty;
			}
			return m_webId.Value;
		}
	}

	public override Guid SiteId
	{
		get
		{
			if (!m_siteId.HasValue)
			{
				return Guid.Empty;
			}
			return m_siteId.Value;
		}
	}

	public override Guid OrgId
	{
		get
		{
			if (!m_orgId.HasValue)
			{
				return Guid.Empty;
			}
			return m_orgId.Value;
		}
	}

	public override bool HaveItemId => false;

	public override int ItemId => 0;

	public override bool IsFolder => false;

	public override string ContentTypeId => null;

	public override string Title => null;

	public override SPResourcePath Path => m_path;

	public override SPResourcePath WebPath => m_webPath;

	public override string SiteCollectionUrl => m_siteCollectionUrl;

	public override SPResourcePath ServerRelativePath => m_serverRelativePath;

	public override Uri LinkingUri => null;

	public override long? BSN => null;

	public SPActivityResourceNative(SharePointFileOperationAuditRecord auditData)
	{
		m_siteId = auditData.Site.Value;
		m_webId = auditData.WebId;
		m_webId = auditData.WebId;
		m_listId = auditData.ListId;
		m_uniqueId = auditData.ListItemUniqueId;
		m_orgId = auditData.OrganizationId;
		m_siteCollectionUrl = auditData.SiteUrl;
		m_webPath = SPResourcePath.FromDecodedUrl(auditData.SiteUrl);
		m_path = SPResourcePath.FromDecodedUrl(auditData.ObjectId);
	}

	public SPActivityResourceNative(SharePointFileOperationAuditRecord auditData, SPResourcePath serverRelativePath, SPResourcePath webPath, SPResourcePath hostPath)
	{
		m_siteId = auditData.Site.Value;
		m_webId = auditData.WebId;
		m_webId = auditData.WebId;
		m_listId = auditData.ListId;
		m_uniqueId = auditData.ListItemUniqueId;
		m_orgId = auditData.OrganizationId;
		m_webPath = webPath;
		m_serverRelativePath = serverRelativePath;
		Uri uri = new Uri(webPath.DecodedUrl);
		SPResourcePath sPResourcePath = SPUrlUtility.CombineUrl(hostPath, m_serverRelativePath);
		Uri uri2 = uri.MakeRelativeUri(sPResourcePath.ToUri());
		m_path = SPResourcePath.FromUri(uri2);
	}

	public override string GetDirectUrl(bool encode)
	{
		if (encode)
		{
			return SPHttpUtility.UrlPathEncode(m_webPath.ToString(), allowHashParameter: false);
		}
		return m_webPath.ToString();
	}
}
