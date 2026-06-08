using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Services;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.PortalCrawl;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Search.PortalCrawl.SoapServer;
using Microsoft.SharePoint.Portal.SiteData;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Search.PortalCrawl;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebService(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class PortalCrawl : WebService, IPortalCrawl
{
	private enum EnumPropValueType
	{
		Bucket,
		Item
	}

	private static class SPSSiteCrawlFactory
	{
		internal static ISPSSiteCrawl GetCrawl(string strFolder, string strCatalog, string strScope)
		{
			strFolder = ((strFolder == null) ? string.Empty : strFolder.Trim());
			if (strFolder.Equals("people", StringComparison.OrdinalIgnoreCase))
			{
				return new UserProfileCrawlManager(SPServiceContext.Current);
			}
			ULS.SendTraceTag(930116406u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "SPSSiteCrawlFactory.GetCrawl({0}, {1}, {2}): Invalid folder name '{3}' supplied.", strFolder, strCatalog, strScope, strFolder);
			throw new ArgumentOutOfRangeException("strFolder", strFolder, StringResourceManager.GetString((LocStringId)7049));
		}
	}

	private const int mySiteHostBucketSize = 100;

	private IContainer components;

	public PortalCrawl()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[WebMethod]
	public uint EnumerateMySiteHostBuckets(out _PortalItem[] vItems)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		ULS.SendTraceTag(2491353u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.EnumerateMySiteHostBuckets.");
		vItems = null;
		string text = "EnumerateMySiteHostBuckets()";
		try
		{
			SPWebApplication webApplication = GetWebApplication();
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(webApplication);
			proxy.DemandAdministrationAccess(UserProfileApplicationAdminRights.CrawlPeopleData);
			List<_PortalItem> items = new List<_PortalItem>();
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				SPSiteSubscriptionCollection siteSubscriptions = webApplication.SiteSubscriptions;
				if (siteSubscriptions == null || ((SPBaseCollection)siteSubscriptions).Count == 0)
				{
					_PortalItem item = new _PortalItem
					{
						ID = "-1"
					};
					items.Add(item);
				}
				else
				{
					int num = Convert.ToInt32(Math.Ceiling((double)((SPBaseCollection)siteSubscriptions).Count / 100.0));
					ULS.SendTraceTag(2491354u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateMySiteHostBuckets: Total # of SiteSubscriptions -- {0}; # of Buckets -- {1}", ((SPBaseCollection)siteSubscriptions).Count, num);
					for (int i = 0; i < num; i = checked(i + 1))
					{
						_PortalItem item2 = new _PortalItem
						{
							ID = i.ToString(CultureInfo.InvariantCulture.NumberFormat)
						};
						items.Add(item2);
					}
				}
			});
			vItems = items.ToArray();
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(2491355u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateMySiteHostBuckets(): {0}.", ex);
			SPUtility.SendAccessDeniedHeader((Exception)ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2491356u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateMySiteHostBuckets(): {0}.", ex2);
			throw SoapServerException.HandleException(ex2, text);
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose))
		{
			PortalLog.LogStringTag(2491357u, ULSCat.msoulscat_spscrawl_asmx_cs, text + " OK");
		}
		ULS.SendTraceTag(2491358u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.EnumerateMySiteHostBuckets.");
		return 0u;
	}

	[WebMethod]
	public uint EnumerateMySiteHosts(string bucketId, out _PortalItem[] vItems)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		ULS.SendTraceTag(1897984u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.EnumerateMySiteHosts for bucket '{0}'", bucketId);
		vItems = null;
		string text = "EnumerateMySiteHosts()";
		try
		{
			SPWebApplication webApplication = GetWebApplication();
			UserProfileApplicationProxy userProfileApplicationProxy = UserProfileApplicationProxy.GetProxy(webApplication);
			userProfileApplicationProxy.DemandAdministrationAccess(UserProfileApplicationAdminRights.CrawlPeopleData);
			List<_PortalItem> items = new List<_PortalItem>();
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				if (!int.TryParse(bucketId, out var result))
				{
					ULS.SendTraceTag(2491359u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Unexpected, "PortalCrawl.EnumerateMySiteHosts. Invalid bucket id: '{0}'.", bucketId);
					throw new ArgumentException("bucketId", bucketId);
				}
				if (result == -1)
				{
					SPSite val = SPContext.Current.Site;
					if (val == null)
					{
						throw new ArgumentNullException("site");
					}
					SPServiceContext serviceContext = SPServiceContext.GetContext(val);
					UserProfileManager userProfileManager = new UserProfileManager(serviceContext);
					if (userProfileManager != null && !string.IsNullOrEmpty(userProfileManager.MySiteHostUrl))
					{
						_PortalItem item = new _PortalItem
						{
							ID = userProfileManager.MySiteHostUrl.ToString()
						};
						items.Add(item);
						ULS.SendTraceTag(2478552u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateMySiteHosts. Untenantized SPS mysite host Url: '{0}'.", userProfileManager.MySiteHostUrl.ToString());
					}
				}
				else
				{
					DateTime dateTime = DateTime.MinValue;
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose))
					{
						dateTime = DateTime.UtcNow;
					}
					foreach (MySiteHostRecord item3 in userProfileApplicationProxy.EnumMySiteHostBucket(result, 100))
					{
						if (item3.PartitionId != SPServiceApplicationUtilities.DefaultPartitionId && !string.IsNullOrEmpty(item3.CanonicalMySitePortalUrl))
						{
							_PortalItem item2 = new _PortalItem
							{
								ID = item3.CanonicalMySitePortalUrl
							};
							items.Add(item2);
							ULS.SendTraceTag(1897985u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateMySiteHosts. SPMSiteHost Url: '{0}'.", item3.CanonicalMySitePortalUrl);
						}
					}
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose))
					{
						DateTime utcNow = DateTime.UtcNow;
						TimeSpan timeSpan = utcNow - dateTime;
						ULS.SendTraceTag(2491360u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateMySiteHosts. Tenant enumeration in Milliseconds : " + timeSpan.TotalMilliseconds);
					}
				}
			});
			vItems = items.ToArray();
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1148559u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateMySiteHosts(): {0}.", ex);
			SPUtility.SendAccessDeniedHeader((Exception)ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1148560u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateMySiteHosts(): {0}.", ex2);
			throw SoapServerException.HandleException(ex2, text);
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose))
		{
			PortalLog.LogStringTag(1148561u, ULSCat.msoulscat_spscrawl_asmx_cs, text + " OK");
		}
		ULS.SendTraceTag(1897986u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.EnumerateMySiteHosts.");
		return 0u;
	}

	[WebMethod]
	public uint EnumerateMySiteHostsEx(string bucketId, out _PortalSite[] vSites)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		ULS.SendTraceTag(6584091u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.EnumerateMySiteHostsEx for bucket '{0}'", bucketId);
		vSites = null;
		string text = "EnumerateMySiteHostsEx()";
		try
		{
			SPWebApplication webApplication = GetWebApplication();
			UserProfileApplicationProxy userProfileApplicationProxy = UserProfileApplicationProxy.GetProxy(webApplication);
			userProfileApplicationProxy.DemandAdministrationAccess(UserProfileApplicationAdminRights.CrawlPeopleData);
			List<_PortalSite> mySiteHosts = new List<_PortalSite>();
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				if (!int.TryParse(bucketId, out var result))
				{
					ULS.SendTraceTag(6584092u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Unexpected, "PortalCrawl.EnumerateMySiteHostsEx. Invalid bucket id: '{0}'.", bucketId);
					throw new ArgumentException("bucketId", bucketId);
				}
				if (result == -1)
				{
					SPSite val = SPContext.Current.Site;
					if (val == null)
					{
						throw new ArgumentNullException("site");
					}
					try
					{
						SPServiceContext serviceContext = SPServiceContext.GetContext(val);
						UserProfileManager userProfileManager = new UserProfileManager(serviceContext);
						if (userProfileManager != null && !string.IsNullOrEmpty(userProfileManager.MySiteHostUrl))
						{
							_PortalSite item = new _PortalSite
							{
								strPortalUrl = userProfileManager.MySiteHostUrl.ToString(),
								strPartitionId = SPServiceApplicationUtilities.DefaultPartitionId.ToString()
							};
							mySiteHosts.Add(item);
							ULS.SendTraceTag(6584094u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateMySiteHostsEx. Untenantized SPS mysite host Url: '{0}'.", userProfileManager.MySiteHostUrl.ToString());
						}
						return;
					}
					finally
					{
						val.Dispose();
					}
				}
				DateTime dateTime = DateTime.MinValue;
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose))
				{
					dateTime = DateTime.UtcNow;
				}
				foreach (MySiteHostRecord item3 in userProfileApplicationProxy.EnumMySiteHostBucket(result, 100))
				{
					if (item3.PartitionId != SPServiceApplicationUtilities.DefaultPartitionId && !string.IsNullOrEmpty(item3.CanonicalMySitePortalUrl))
					{
						_PortalSite item2 = new _PortalSite
						{
							strPortalUrl = item3.CanonicalMySitePortalUrl,
							strPartitionId = item3.PartitionId.ToString()
						};
						mySiteHosts.Add(item2);
						ULS.SendTraceTag(6584097u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateMySiteHostsEx. SPMSiteHost Url: '{0}'.", item3.CanonicalMySitePortalUrl);
					}
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose))
				{
					DateTime utcNow = DateTime.UtcNow;
					TimeSpan timeSpan = utcNow - dateTime;
					ULS.SendTraceTag(6584098u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateMySiteHostsEx. Tenant enumeration in Milliseconds : " + timeSpan.TotalMilliseconds);
				}
			});
			vSites = mySiteHosts.ToArray();
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(6584099u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateMySiteHostsEx(): {0}.", ex);
			SPUtility.SendAccessDeniedHeader((Exception)ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(6584128u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateMySiteHostsEx(): {0}.", ex2);
			throw SoapServerException.HandleException(ex2, text);
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose))
		{
			PortalLog.LogStringTag(6584129u, ULSCat.msoulscat_spscrawl_asmx_cs, text + " OK");
		}
		ULS.SendTraceTag(6584130u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.EnumerateMySiteHostsEx.");
		return 0u;
	}

	[WebMethod]
	public uint CheckMySiteHostExists(string partitionId, string mySiteHostUrl, out bool exists)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		string strLogSource = "CheckMySiteHostExists()";
		exists = false;
		SPMonitoredScope val = new SPMonitoredScope("PortalCrawl.CheckMySiteHostExists");
		try
		{
			ULS.SendTraceTag(6584131u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.CheckMySiteHostExists. PartitionId = '{0}', MySiteHostUrl = '{1}'", partitionId, mySiteHostUrl ?? string.Empty);
			try
			{
				if (!Guid.TryParse(partitionId, out var tenantPartitionId))
				{
					throw new ArgumentException("partitionId");
				}
				if (string.IsNullOrWhiteSpace(mySiteHostUrl))
				{
					throw new ArgumentException("mySiteHostUrl");
				}
				SPWebApplication webApplication = GetWebApplication();
				UserProfileApplicationProxy userProfileApplicationProxy = UserProfileApplicationProxy.GetProxy(webApplication);
				userProfileApplicationProxy.DemandAdministrationAccess(UserProfileApplicationAdminRights.CrawlPeopleData);
				string tenantMySiteHostUrl = null;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					if (tenantPartitionId == Guid.Empty || tenantPartitionId == SPServiceApplicationUtilities.DefaultPartitionId)
					{
						SPSite val2 = SPContext.Current.Site;
						if (val2 == null)
						{
							throw new ArgumentNullException("site");
						}
						try
						{
							ULS.ShipAssertTag(6584132u, ULSCat.msoulscat_SEARCH_Common, SPPartitionOptions.UnPartitioned == SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)userProfileApplicationProxy));
							SPServiceContext serviceContext = SPServiceContext.GetContext(val2);
							UserProfileManager userProfileManager = new UserProfileManager(serviceContext);
							if (userProfileManager == null)
							{
								ULS.SendTraceTag(6584133u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PortalCrawl.CheckMySiteHostExists. Null UserProfileManager for untenantized webapp. PartitionId: {0}", tenantPartitionId);
							}
							else if (string.IsNullOrEmpty(userProfileManager.MySiteHostUrl))
							{
								ULS.SendTraceTag(6584134u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PortalCrawl.CheckMySiteHostExists. Null UserProfileManager.MySiteHostUrl for untenantized webapp. PartitionId {0}", tenantPartitionId);
							}
							else
							{
								tenantMySiteHostUrl = userProfileManager.MySiteHostUrl.ToString();
								ULS.SendTraceTag(6584135u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.CheckMySiteHostExists. Untenantized MySiteHost url: '{0}'.", tenantMySiteHostUrl);
							}
							return;
						}
						finally
						{
							val2.Dispose();
						}
					}
					ULS.ShipAssertTag(6584136u, ULSCat.msoulscat_SEARCH_Common, SPPartitionOptions.UnPartitioned != SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)userProfileApplicationProxy));
					PartitionProperties partitionProperties = userProfileApplicationProxy.GetPartitionProperties(tenantPartitionId);
					if (partitionProperties != null)
					{
						tenantMySiteHostUrl = partitionProperties.CanonicalMySitePortalUrl;
						if (!string.IsNullOrEmpty(mySiteHostUrl))
						{
							ULS.SendTraceTag(6584139u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.CheckMySiteHostExists. PartitionId {0}, Found MySiteHost url: '{1}'.", partitionId, tenantMySiteHostUrl);
						}
						else
						{
							ULS.SendTraceTag(6584140u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PortalCrawl.CheckMySiteHostExists. PartitionId {0} Found empty MySiteHost url", partitionId);
						}
					}
					else
					{
						if (userProfileApplicationProxy.DoesTenantExistInUpaOrSiteMap(tenantPartitionId))
						{
							throw new PartitionNotFoundException(tenantPartitionId);
						}
						ULS.SendTraceTag(6584141u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PortalCrawl.CheckMySiteHostExists. No entry for PartitionId {0}.", partitionId);
					}
				});
				exists = !string.IsNullOrEmpty(tenantMySiteHostUrl) && string.Equals(tenantMySiteHostUrl.TrimEnd('/'), mySiteHostUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
				ULS.SendTraceTag(6584143u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.CheckMySiteHostExists. PartitionId = '{0}', MySiteHostUrl = '{1}'. Returning {2}", partitionId, mySiteHostUrl ?? string.Empty, exists.ToString());
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(6584144u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.CheckMySiteHostExists(): {0}.", ex);
				SPUtility.SendAccessDeniedHeader((Exception)ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6584145u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.CheckMySiteHostExists(): {0}.", ex2);
				throw SoapServerException.HandleException(ex2, strLogSource);
			}
			ULS.SendTraceTag(6584146u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.CheckMySiteHostExists.");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	[WebMethod]
	public uint GetSite(ref _PortalSite sSite)
	{
		string strLogSource = "GetSite()";
		ULS.SendTraceTag(1897987u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.GetSite.");
		try
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if ((contextWeb == null || contextWeb.Site == null) && !SPSite.Exists(HttpContext.Current.Request.Url, true))
			{
				ULS.SendTraceTag(6584147u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PortalCrawl.GetSite(): SPSite.Exists is false for url {0}.", HttpContext.Current.Request.Url);
				throw new ProfileCrawlNotExistException("");
			}
			sSite.strSiteId = contextWeb.Site.ID.ToString();
			sSite.iLocale = contextWeb.Locale.LCID;
			sSite.strSiteName = contextWeb.Title;
			UserProfileApplicationProxy userProfileApplicationProxy = GetUserProfileApplicationProxy();
			userProfileApplicationProxy.DemandAdministrationAccess(UserProfileApplicationAdminRights.CrawlPeopleData);
			sSite.strApplicationId = userProfileApplicationProxy.AppID.ToString();
			sSite.strPartitionId = UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current).ToString();
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1718957670u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.GetSite(): {0}.", ex);
			SPUtility.SendAccessDeniedHeader((Exception)ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930116402u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.GetSite(): {0}.", ex2);
			if (!(ex2 is ProfileCrawlNotExistException))
			{
				throw SoapServerException.HandleException(ex2, strLogSource);
			}
			ULS.SendTraceTag(6584148u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "PortalCrawl.GetSite(): The site {0} does not exist, sending a 404", HttpContext.Current.Request.Url);
			HttpResponse response = HttpContext.Current.Response;
			response.StatusCode = 404;
			response.Clear();
			response.Flush();
			response.End();
			response.Close();
		}
		ULS.SendTraceTag(1897988u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.GetSite.");
		return 0u;
	}

	[WebMethod]
	public uint EnumerateFolder(string strFolder, string strCatalog, string strScope, out _PortalItem[] vItems)
	{
		ULS.SendTraceTag(1897989u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.EnumerateFolder.");
		vItems = null;
		string text = "EnumerateFolder(" + strFolder + ")";
		try
		{
			List<_PortalItem> list = new List<_PortalItem>();
			ULS.SendTraceTag(1680898674u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateFolder({0}, {1}, {2}).", strFolder, strCatalog, strScope);
			ISPSSiteCrawl crawl = SPSSiteCrawlFactory.GetCrawl(strFolder.ToLowerInvariant(), strCatalog, strScope);
			ArrayList arrayList = crawl.SPSEnumerateBuckets();
			if (arrayList != null && arrayList.Count > 0)
			{
				for (int i = 0; i < arrayList.Count; i = checked(i + 1))
				{
					SPSBucket sPSBucket = (SPSBucket)arrayList[i];
					_PortalItem item = new _PortalItem
					{
						ID = sPSBucket.BucketID.ToString(),
						LastModified = sPSBucket.LastModified
					};
					ULS.SendTraceTag(1897990u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateFolder. ID: '{0}'.", item.ID.ToString());
					list.Add(item);
				}
			}
			vItems = list.ToArray();
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1718957671u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateFolder({0}, {1}, {2}): {3}.", strFolder, strCatalog, strScope, ex);
			SPUtility.SendAccessDeniedHeader((Exception)ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930116403u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateFolder({0}, {1}, {2}): {3}.", strFolder, strCatalog, strScope, ex2);
			throw SoapServerException.HandleException(ex2, text);
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose))
		{
			PortalLog.LogStringTag(929853490u, ULSCat.msoulscat_spscrawl_asmx_cs, text + " OK");
		}
		ULS.SendTraceTag(1897991u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.EnumerateFolder.");
		return 0u;
	}

	[WebMethod]
	public uint EnumerateBucket(string strFolder, string strBucketId, string strCatalog, string strScope, out _PortalItem[] vItems)
	{
		ULS.SendTraceTag(1897992u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.EnumerateBucket.");
		vItems = null;
		string text = "EnumerateBucket(" + strFolder + ", " + strBucketId + ")";
		try
		{
			ISPSSiteCrawl crawl = SPSSiteCrawlFactory.GetCrawl(strFolder.ToLowerInvariant(), strCatalog, strScope);
			ArrayList arrayList = crawl.SPSEnumerateItems(strBucketId);
			if (arrayList != null && arrayList.Count > 0)
			{
				vItems = new _PortalItem[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i = checked(i + 1))
				{
					SPSItem sPSItem = (SPSItem)arrayList[i];
					vItems[i].ID = sPSItem.ItemID;
					vItems[i].LastModified = sPSItem.LastModified;
					ULS.SendTraceTag(1897993u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "PortalCrawl.EnumerateBucket. ID: '{0}'.", vItems[i].ID.ToString());
				}
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1718957672u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateBucket({0}, {1}, {2}, {3}): {4}.", strFolder, strBucketId, strCatalog, strScope, ex);
			SPUtility.SendAccessDeniedHeader((Exception)ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930165601u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.EnumerateBucket({0}, {1}, {2}, {3}): {4}.", strFolder, strBucketId, strCatalog, strScope, ex2);
			if (!(ex2 is CrawlBucketNotExistException) && !(ex2 is ProfileCrawlNotExistException))
			{
				throw SoapServerException.HandleException(ex2, text);
			}
			HttpResponse response = HttpContext.Current.Response;
			response.StatusCode = 404;
			response.Clear();
			response.Flush();
			response.End();
			response.Close();
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose))
		{
			PortalLog.LogStringTag(929853492u, ULSCat.msoulscat_spscrawl_asmx_cs, text + " OK");
		}
		ULS.SendTraceTag(1897994u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.EnumerateBucket.");
		return 0u;
	}

	[WebMethod]
	public uint GetBucket(string strFolder, string strBucketId, out _PortalPropValue[] vPropValues)
	{
		ULS.SendTraceTag(1897995u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.GetBucket.");
		vPropValues = null;
		string text = "GetBucket(" + strFolder + ", " + strBucketId + ")";
		try
		{
			ISPSSiteCrawl crawl = SPSSiteCrawlFactory.GetCrawl(strFolder.ToLowerInvariant(), "", "");
			ArrayList propValueList = crawl.SPSGetBucket(strBucketId);
			vPropValues = ArrayListToPropValues(propValueList, EnumPropValueType.Bucket);
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1718957673u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.GetBucket({0}, {1}): {2}.", strFolder, strBucketId, ex);
			SPUtility.SendAccessDeniedHeader((Exception)ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930116404u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.GetBucket({0}, {1}): {2}.", strFolder, strBucketId, ex2);
			if (!(ex2 is CrawlBucketNotExistException) && !(ex2 is ProfileCrawlNotExistException))
			{
				throw SoapServerException.HandleException(ex2, text);
			}
			HttpResponse response = HttpContext.Current.Response;
			response.StatusCode = 404;
			response.Clear();
			response.Flush();
			response.End();
			response.Close();
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose))
		{
			PortalLog.LogStringTag(929853494u, ULSCat.msoulscat_spscrawl_asmx_cs, text + " OK");
		}
		ULS.SendTraceTag(1897996u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.GetBucket.");
		return 0u;
	}

	[WebMethod]
	public uint GetItem(string strFolder, string strItemId, out _PortalPropValue[] vPropValues)
	{
		ULS.SendTraceTag(1897997u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Entering PortalCrawl.GetItem.");
		vPropValues = null;
		string text = "GetItem(" + ((strFolder != null) ? strFolder : "NULL") + ", " + ((strItemId != null) ? strItemId : "NULL") + ")";
		ULS.SendTraceTag(947206451u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, text + " BEGIN");
		try
		{
			ISPSSiteCrawl crawl = SPSSiteCrawlFactory.GetCrawl(strFolder.ToLowerInvariant(), "", "");
			ArrayList propValueList = crawl.SPSGetItem(strItemId);
			vPropValues = ArrayListToPropValues(propValueList, EnumPropValueType.Item);
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1718957674u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.GetItem({0}, {1}): {2}.", strFolder, strItemId, ex);
			SPUtility.SendAccessDeniedHeader((Exception)ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930116405u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "PortalCrawl.GetItem({0}, {1}): {2}.", strFolder, strItemId, ex2);
			if (!(ex2 is CrawlItemNotExistException) && !(ex2 is ProfileCrawlNotExistException))
			{
				throw SoapServerException.HandleException(ex2, text);
			}
			HttpResponse response = HttpContext.Current.Response;
			response.StatusCode = 404;
			response.Clear();
			response.Flush();
			response.End();
			response.Close();
		}
		ULS.SendTraceTag(947206452u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, text + " END");
		ULS.SendTraceTag(1897998u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Verbose, "Leaving PortalCrawl.GetItem.");
		return 0u;
	}

	private static SPWebApplication GetWebApplication()
	{
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			return SPContext.Current.Site.WebApplication;
		}
		if (((SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications).Count == 1)
		{
			using IEnumerator<SPWebApplication> enumerator = ((SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications).GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		ULS.SendTraceTag(6333207u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "Unable to find web application for request: current context site is null and there are {0} web apps in the content service", ((SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications).Count);
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7050));
	}

	private static UserProfileApplicationProxy GetUserProfileApplicationProxy()
	{
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)proxy)
		{
			throw new UserProfileApplicationNotAvailableException();
		}
		return proxy;
	}

	private static _PortalPropValue[] ArrayListToPropValues(ArrayList PropValueList, EnumPropValueType type)
	{
		_PortalPropValue[] array = null;
		int num = 0;
		int num2 = 0;
		checked
		{
			if (PropValueList != null && PropValueList.Count > 0)
			{
				for (int i = 0; i < PropValueList.Count; i++)
				{
					SPSPropValue sPSPropValue = (SPSPropValue)PropValueList[i];
					num = ((sPSPropValue.GetPropertyType() == SPSPropertyType.TypeMultiValue) ? (num + sPSPropValue.GetPropertyMultiValue().Count) : (num + 1));
				}
			}
			if (num > 0)
			{
				array = new _PortalPropValue[num];
				for (int j = 0; j < PropValueList.Count; j++)
				{
					SPSPropValue sPSPropValue2 = (SPSPropValue)PropValueList[j];
					array[num2].URI = sPSPropValue2.GetPropertyURI();
					array[num2].UseLCID = sPSPropValue2.GetPropertyUseLCID();
					array[num2].LCID = sPSPropValue2.GetPropertyLCID();
					try
					{
						switch (sPSPropValue2.GetPropertyType())
						{
						case SPSPropertyType.TypeString:
							array[num2].Type = "string";
							array[num2].Count = 1;
							array[num2].Value = (string)sPSPropValue2.GetPropertySingleValue();
							num2++;
							break;
						case SPSPropertyType.TypeDateTime:
							array[num2].Type = "datetime";
							array[num2].Count = 1;
							array[num2].Value = ((DateTime)sPSPropValue2.GetPropertySingleValue()).ToString("u", CultureInfo.CurrentCulture);
							num2++;
							break;
						case SPSPropertyType.TypeInt32:
							array[num2].Type = "int32";
							array[num2].Count = 1;
							array[num2].Value = ((int)sPSPropValue2.GetPropertySingleValue()).ToString(CultureInfo.CurrentCulture);
							num2++;
							break;
						case SPSPropertyType.TypeInt64:
							array[num2].Type = "int64";
							array[num2].Count = 1;
							array[num2].Value = ((long)sPSPropValue2.GetPropertySingleValue()).ToString(CultureInfo.CurrentCulture);
							num2++;
							break;
						case SPSPropertyType.TypeFloat:
							array[num2].Type = "float";
							array[num2].Count = 1;
							array[num2].Value = ((float)sPSPropValue2.GetPropertySingleValue()).ToString(CultureInfo.CurrentCulture);
							num2++;
							break;
						case SPSPropertyType.TypeBoolean:
							array[num2].Type = "boolean";
							array[num2].Count = 1;
							array[num2].Value = (((bool)sPSPropValue2.GetPropertySingleValue()) ? "1" : "0");
							num2++;
							break;
						case SPSPropertyType.TypeMultiValue:
						{
							ArrayList propertyMultiValue = sPSPropValue2.GetPropertyMultiValue();
							int num3 = num2;
							array[num2].Type = "multistring";
							for (int k = 0; k < propertyMultiValue.Count; k++)
							{
								try
								{
									array[num2].Value = (string)propertyMultiValue[k];
									num2++;
								}
								catch (InvalidCastException)
								{
									_LogInvalidType(array[num3].URI, propertyMultiValue[k], "string");
								}
							}
							array[num3].Count = num2 - num3;
							break;
						}
						}
					}
					catch (InvalidCastException)
					{
						_LogInvalidType(array[num2].URI, sPSPropValue2.GetPropertySingleValue(), array[num2].Type);
					}
				}
				if (array.Length != num2)
				{
					Array.Resize(ref array, num2);
				}
			}
			return array;
		}
	}

	private static void _LogInvalidType(string uri, object value, string expectedType)
	{
		ULS.SendTraceTag(1731228519u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Medium, "Skipping a property because of an invalid value type.\n  Uri: {0}\n  Value: {1}\n  Type: {2}\n  Expected type: {3}", uri, value, value?.GetType().Name, expectedType);
	}
}
