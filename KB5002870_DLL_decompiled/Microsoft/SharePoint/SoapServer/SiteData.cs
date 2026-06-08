using System;
using System.IO;
using System.Web;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class SiteData : GenericService, ISiteData
{
	private ISiteData m_SiteDataImpl;

	public SiteData()
	{
		m_SiteDataImpl = base.Factory.CreateSiteData();
	}

	[WebMethod]
	public uint GetSiteAndWeb(string strUrl, out string strSite, out string strWeb)
	{
		try
		{
			return m_SiteDataImpl.GetSiteAndWeb(strUrl, out strSite, out strWeb);
		}
		catch (Exception ex)
		{
			if (ex is FileNotFoundException)
			{
				SPBaseImpl.Send404(HttpContext.Current);
			}
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint GetSite(out _sSiteMetadata sSiteMetadata, out _sWebWithTime[] vWebs, out SoapString strUsers, out SoapString strGroups, out SoapString[] vGroups)
	{
		try
		{
			return m_SiteDataImpl.GetSite(out sSiteMetadata, out vWebs, out strUsers, out strGroups, out vGroups);
		}
		catch (Exception ex)
		{
			if (ex is FileNotFoundException)
			{
				SPBaseImpl.Send404(HttpContext.Current);
			}
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint GetWeb(out _sWebMetadata sWebMetadata, out _sWebWithTime[] vWebs, out _sListWithTime[] vLists, out _sFPUrl[] vFPUrls, out SoapString strRoles, out SoapString[] vRolesUsers, out SoapString[] vRolesGroups)
	{
		try
		{
			return m_SiteDataImpl.GetWeb(out sWebMetadata, out vWebs, out vLists, out vFPUrls, out strRoles, out vRolesUsers, out vRolesGroups);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint GetList(string strListName, out _sListMetadata sListMetadata, out _sProperty[] vProperties)
	{
		try
		{
			return m_SiteDataImpl.GetList(strListName, out sListMetadata, out vProperties);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapString GetListItems(string strListName, string strQuery, string strViewFields, uint uRowLimit)
	{
		try
		{
			return m_SiteDataImpl.GetListItems(strListName, strQuery, strViewFields, uRowLimit);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint EnumerateFolder(string strFolderUrl, out _sFPUrl[] vUrls)
	{
		try
		{
			return m_SiteDataImpl.EnumerateFolder(strFolderUrl, out vUrls);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint GetAttachments(string strListName, string strItemId, out string[] vAttachments)
	{
		try
		{
			return m_SiteDataImpl.GetAttachments(strListName, strItemId, out vAttachments);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public bool GetURLSegments(string strURL, out string strWebID, out string strBucketID, out string strListID, out string strItemID)
	{
		try
		{
			return m_SiteDataImpl.GetURLSegments(strURL, out strWebID, out strBucketID, out strListID, out strItemID);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint GetListCollection(out _sList[] vLists)
	{
		try
		{
			return m_SiteDataImpl.GetListCollection(out vLists);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapString GetContent(ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, ref string lastItemIdOnPage)
	{
		try
		{
			return m_SiteDataImpl.GetContent(objectType, objectId, folderUrl, itemId, retrieveChildItems, securityOnly, ref lastItemIdOnPage);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint GetSiteUrl(string Url, out string siteUrl, out string siteId)
	{
		try
		{
			return m_SiteDataImpl.GetSiteUrl(Url, out siteUrl, out siteId);
		}
		catch (Exception ex)
		{
			if (ex is FileNotFoundException)
			{
				SPBaseImpl.Send404(HttpContext.Current);
			}
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapString GetChanges(ObjectType objectType, string contentDatabaseId, ref string LastChangeId, ref string CurrentChangeId, int Timeout, out bool moreChanges)
	{
		try
		{
			return m_SiteDataImpl.GetChanges(objectType, contentDatabaseId, ref LastChangeId, ref CurrentChangeId, Timeout, out moreChanges);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapString GetChangesEx(int version, string xmlInput)
	{
		try
		{
			return m_SiteDataImpl.GetChangesEx(version, xmlInput);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapString GetContentEx(int version, string xmlInput)
	{
		try
		{
			return m_SiteDataImpl.GetContentEx(version, xmlInput);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
