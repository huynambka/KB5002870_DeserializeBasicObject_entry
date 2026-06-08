using System;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.FileHandlerApi;

internal class DriveAppDataProvider : IDriveAppDataProvider, IDisposable
{
	private SPList m_cacheElevated;

	private SPList m_cache;

	private bool m_disposed;

	private SPWeb m_web;

	private SPSite m_site;

	private SPSite m_elevatedSite;

	private SPWeb m_elevatedWeb;

	public object ReadObject(string path, out string etag)
	{
		etag = null;
		object cacheStoreWithElevatedPrivileges = GetCacheStoreWithElevatedPrivileges();
		if (cacheStoreWithElevatedPrivileges is SPList)
		{
			SPList val = (SPList)((cacheStoreWithElevatedPrivileges is SPList) ? cacheStoreWithElevatedPrivileges : null);
			etag = val.RootFolder.ETag;
			return val.RootFolder.Properties[path];
		}
		return null;
	}

	public void WriteObject(object objToWrite, string path, string etag)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		object cacheStoreWithElevatedPrivileges = GetCacheStoreWithElevatedPrivileges();
		if (!(cacheStoreWithElevatedPrivileges is SPList))
		{
			return;
		}
		bool allowUnsafeUpdates = false;
		SPList val = null;
		try
		{
			val = (SPList)((cacheStoreWithElevatedPrivileges is SPList) ? cacheStoreWithElevatedPrivileges : null);
			allowUnsafeUpdates = val.ParentWeb.AllowUnsafeUpdates;
			val.ParentWeb.AllowUnsafeUpdates = true;
			val.RootFolder.Properties[path] = objToWrite;
			SPFolderUpdateInformation val2 = new SPFolderUpdateInformation();
			val2.MatchingETag = etag;
			SPFolderUpdateInformation val3 = val2;
			val.RootFolder.Update(val3);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22675541u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception writing to cache : {0}", new object[1] { ex.ToString() });
		}
		finally
		{
			if (val != null && val.ParentWeb != null)
			{
				val.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	public void DeleteObject(string path, string etag)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		object cacheStoreWithElevatedPrivileges = GetCacheStoreWithElevatedPrivileges();
		if (!(cacheStoreWithElevatedPrivileges is SPList))
		{
			return;
		}
		bool allowUnsafeUpdates = false;
		SPList val = null;
		try
		{
			val = (SPList)((cacheStoreWithElevatedPrivileges is SPList) ? cacheStoreWithElevatedPrivileges : null);
			allowUnsafeUpdates = val.ParentWeb.AllowUnsafeUpdates;
			val.ParentWeb.AllowUnsafeUpdates = true;
			val.RootFolder.Properties.Remove(path);
			SPFolderUpdateInformation val2 = new SPFolderUpdateInformation();
			val2.MatchingETag = etag;
			SPFolderUpdateInformation val3 = val2;
			val.RootFolder.Update(val3);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22675542u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception writing to cache : {0}", new object[1] { ex.ToString() });
		}
		finally
		{
			if (val != null && val.ParentWeb != null)
			{
				val.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	public object GetCacheStoreWithElevatedPrivileges(bool provisionIfMissing = false)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (m_cacheElevated == null)
		{
			string mySiteUrl = GetPersonalSiteUrl();
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Expected O, but got Unknown
				if (!string.IsNullOrEmpty(mySiteUrl))
				{
					m_elevatedSite = new SPSite(mySiteUrl);
					m_elevatedWeb = m_elevatedSite.RootWeb;
					m_cacheElevated = m_elevatedWeb.GetCatalog((SPListTemplateType)126);
					if (m_cacheElevated == null)
					{
						ULS.SendTraceTag(22639436u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cache not created for user.");
						if (provisionIfMissing)
						{
							m_cacheElevated = CreateCacheStore(m_elevatedSite, m_elevatedWeb);
						}
					}
				}
			});
		}
		if (m_cacheElevated == null)
		{
			throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Cache store not found");
		}
		return m_cacheElevated;
	}

	public object GetCacheStore(bool provisionIfMissing = false, string mySiteUrl = null)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (m_cache == null)
		{
			if (string.IsNullOrEmpty(mySiteUrl))
			{
				mySiteUrl = GetPersonalSiteUrl();
			}
			if (!string.IsNullOrEmpty(mySiteUrl))
			{
				m_site = new SPSite(mySiteUrl);
				m_web = m_site.RootWeb;
				m_cache = m_web.GetCatalog((SPListTemplateType)126);
				if (m_cache == null)
				{
					ULS.SendTraceTag(36491810u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cache not created for user.");
					if (provisionIfMissing)
					{
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_0006: Unknown result type (might be due to invalid IL or missing references)
								//IL_000c: Expected O, but got Unknown
								SPSite val2 = new SPSite(mySiteUrl);
								try
								{
									SPWeb rootWeb = val2.RootWeb;
									try
									{
										CreateCacheStore(val2, rootWeb);
									}
									finally
									{
										((IDisposable)rootWeb)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
					m_cache = m_web.GetCatalog((SPListTemplateType)126);
				}
			}
		}
		if (m_cache == null)
		{
			throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Cache store not found");
		}
		return m_cache;
	}

	private static SPList CreateCacheStore(SPSite site, SPWeb web)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		SPList val = null;
		ULS.SendTraceTag(22857758u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Initiating creation of the cache store.");
		bool allowUnsafeUpdates = false;
		bool allowUnsafeUpdates2 = false;
		try
		{
			allowUnsafeUpdates = web.AllowUnsafeUpdates;
			allowUnsafeUpdates2 = site.AllowUnsafeUpdates;
			web.AllowUnsafeUpdates = true;
			site.AllowUnsafeUpdates = true;
			site.Request.AddOnProvision(web.Url, 0, 8, false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22857759u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Exception creating the cache store : {0}", new object[1] { ex.ToString() });
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
			site.AllowUnsafeUpdates = allowUnsafeUpdates2;
			if (web != null)
			{
				web.Dispose();
			}
			if (site != null)
			{
				site.Dispose();
			}
		}
		site = new SPSite(site.Url);
		web = site.RootWeb;
		val = web.GetCatalog((SPListTemplateType)126);
		if (val == null)
		{
			ULS.SendTraceTag(22857760u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Failed to create the cache store.");
		}
		return val;
	}

	private static string GetPersonalSiteUrl()
	{
		IProfileProxy profileProxy = ProfileProxyProvider.GetProfileProxy();
		return profileProxy.GetMySiteUrl(forceProvision: false);
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_web != null)
			{
				m_web.Dispose();
			}
			if (m_site != null)
			{
				m_site.Dispose();
			}
			if (m_elevatedWeb != null)
			{
				m_elevatedWeb.Dispose();
			}
			if (m_elevatedSite != null)
			{
				m_elevatedSite.Dispose();
			}
			m_disposed = true;
		}
	}
}
