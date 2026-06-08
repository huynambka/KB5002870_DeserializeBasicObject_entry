using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000643 RID: 1603
	internal class SPAppSiteLookupInfoRequestContainer : ISPSiteLookupInfo
	{
		// Token: 0x06003F75 RID: 16245 RVA: 0x00200B24 File Offset: 0x001FED24
		public static SPAppSiteLookupInfoRequestContainer Create(SPFarm farm, SPSiteLookupInfo siteLookupInfo, SPSiteMultiUrlLookupInfo multiUrlLookupInfo, string subscriptionName, Uri requestUri)
		{
			if (siteLookupInfo == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1872328U, ULSCat.msoulscat_WSS_General, "siteLookupInfo", typeof(ArgumentNullException));
			}
			if (multiUrlLookupInfo == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2201315U, ULSCat.msoulscat_WSS_General, "multiUrlLookupInfo", typeof(ArgumentNullException));
			}
			if (null == requestUri)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1872329U, ULSCat.msoulscat_WSS_General, "requestUri", typeof(ArgumentNullException));
			}
			ISPSiteLookupInfo ispsiteLookupInfo = siteLookupInfo;
			if (string.IsNullOrEmpty(ispsiteLookupInfo.AppSiteDomainPrefix))
			{
				ULS.SendTraceTag(1872330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AppSiteDomainPrefix for SPSiteLookupInfo is null. Request Uri: {0} Site collection path: {1}.", new object[] { requestUri.OriginalString, ispsiteLookupInfo.Path });
				return null;
			}
			if (!SPUtility.StsCompareStrings(ispsiteLookupInfo.SubscriptionName, subscriptionName))
			{
				ULS.SendTraceTag(1872331U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SubscriptionName for SPSiteLookupInfo and subscriptionName from request do not match. Request Uri: {0} Site collection SubscriptionName: {1} SubscriptionName from request {2} site collection path {3}.", new object[] { requestUri.OriginalString, ispsiteLookupInfo.SubscriptionName, subscriptionName, ispsiteLookupInfo.Path });
				return null;
			}
			string text = null;
			if (ispsiteLookupInfo.HostHeaderIsSiteName)
			{
				int num = multiUrlLookupInfo.SiteUrl.IndexOf(":", StringComparison.OrdinalIgnoreCase);
				if (-1 != num)
				{
					text = requestUri.Host + multiUrlLookupInfo.SiteUrl.Substring(num);
				}
				else
				{
					int num2 = multiUrlLookupInfo.SiteUrl.IndexOf("/", StringComparison.OrdinalIgnoreCase);
					if (-1 != num2)
					{
						text = requestUri.Host + multiUrlLookupInfo.SiteUrl.Substring(num2);
					}
					else
					{
						text = requestUri.Host;
					}
				}
			}
			else if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains)
			{
				SPUrlZone spurlZone = SPSiteCache.LookupZoneForAppIsolatedDomainForPathBasedSites(requestUri);
				SPWebApplication spwebApplication = (SPWebApplication)farm.GetObject(ispsiteLookupInfo.ApplicationId);
				Uri responseUri = spwebApplication.GetResponseUri(spurlZone);
				if (!responseUri.IsDefaultPort)
				{
					text = requestUri.Host + ":" + responseUri.Port.ToString(CultureInfo.InvariantCulture) + ispsiteLookupInfo.Path;
				}
				else
				{
					text = requestUri.Host + ispsiteLookupInfo.Path;
				}
			}
			else if (!requestUri.IsDefaultPort)
			{
				text = requestUri.Host + ":" + requestUri.Port.ToString(CultureInfo.InvariantCulture) + ispsiteLookupInfo.Path;
			}
			else
			{
				text = requestUri.Host + ispsiteLookupInfo.Path;
			}
			Uri uri = new Uri(requestUri.Scheme + Uri.SchemeDelimiter + text);
			if (((SPWebService.ContentService != null && !SPWebService.ContentService.SupportMultipleAppDomains) || ispsiteLookupInfo.HostHeaderIsSiteName) && uri.Port != requestUri.Port)
			{
				ULS.SendTraceTag(1872332U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Request for app port does not match the site collection path port. Request Uri: {0} App Path from Site Path Uri: {1} Site collection path: {2}.", new object[] { requestUri.OriginalString, uri.OriginalString, ispsiteLookupInfo.Path });
				return null;
			}
			if (!ispsiteLookupInfo.HostHeaderIsSiteName)
			{
				if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains)
				{
					SPWebApplication spwebApplication2 = (SPWebApplication)farm.GetObject(ispsiteLookupInfo.ApplicationId);
					if (spwebApplication2.AppDomains.Count != 0)
					{
						string host = requestUri.Host;
						int num3 = host.IndexOf('.');
						if (-1 == num3 || num3 + 1 >= host.Length)
						{
							ULS.SendTraceTag(2885698U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Badly formed app request. Request Uri: {0}.", new object[] { requestUri.OriginalString });
							return null;
						}
						string text2 = host.Substring(num3 + 1);
						bool flag = false;
						foreach (SPAppDomain spappDomain in spwebApplication2.AppDomains)
						{
							if (SPUtility.StsCompareStrings(text2, spappDomain.AppDomain))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							ULS.SendTraceTag(2885699U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Request for app does not use a valid app domain for this web application. Request Uri: {0}, Web Application: {1}", new object[]
							{
								requestUri.OriginalString,
								spwebApplication2.GetResponseUri(SPUrlZone.Default).ToString()
							});
							return null;
						}
					}
				}
				else
				{
					SPWebApplication spwebApplication3 = (SPWebApplication)farm.GetObject(ispsiteLookupInfo.ApplicationId);
					Uri responseUri2 = spwebApplication3.GetResponseUri(SPUrlZone.Default);
					if (requestUri.Scheme != responseUri2.Scheme)
					{
						ULS.SendTraceTag(2201344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Request for app scheme does not match the webapp's scheme for this zone. Request Uri: {0}  Zone Response Uri: {1} Site collection path: {2}.", new object[] { requestUri.OriginalString, responseUri2.OriginalString, ispsiteLookupInfo.Path });
						return null;
					}
				}
			}
			if (!SPUtility.StsStartsWith(requestUri.AbsolutePath, uri.AbsolutePath))
			{
				ULS.SendTraceTag(1910997U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request for app port does not match the site collection path port. Trying to fallback to the requested site collection based on the path. Request Uri: {0} App Path from Site Path Uri: {1} Site collection path: {2}.", new object[] { requestUri.OriginalString, uri.OriginalString, ispsiteLookupInfo.Path });
				SPSiteLookupInfo spsiteLookupInfo;
				if (!SPAppSiteLookupInfoRequestContainer.FallbackToRequestUriSiteCollection(farm, requestUri, ispsiteLookupInfo, out spsiteLookupInfo))
				{
					return null;
				}
				siteLookupInfo = spsiteLookupInfo;
			}
			return new SPAppSiteLookupInfoRequestContainer(siteLookupInfo, text);
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x0020104C File Offset: 0x001FF24C
		private static bool FallbackToRequestUriSiteCollection(SPFarm farm, Uri requestUri, ISPSiteLookupInfo lookupInfo, out SPSiteLookupInfo fallbackSiteLookupInfo)
		{
			bool flag = false;
			fallbackSiteLookupInfo = new SPSiteLookupInfo();
			string text = SPHttpUtility.UrlPathDecode(requestUri.AbsolutePath, false);
			SPWebApplication spwebApplication = (SPWebApplication)farm.GetObject(lookupInfo.ApplicationId);
			string text2 = spwebApplication.Prefixes.FindSiteRoot(text);
			if (text2 == null || text2 != "/")
			{
				ULS.SendTraceTag(1910998U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fallback aborted. Site lookup fallback is only allowed to the root site collection. Request Uri: {0} Site collection path: {1}.", new object[] { requestUri.OriginalString, lookupInfo.Path });
				return false;
			}
			if (lookupInfo.HostHeaderIsSiteName)
			{
				int num = lookupInfo.Path.IndexOf("/", StringComparison.OrdinalIgnoreCase);
				if (-1 != num)
				{
					Uri uri = new Uri(requestUri.Scheme + Uri.SchemeDelimiter + lookupInfo.Path.Substring(0, num) + requestUri.AbsolutePath);
					ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri, farm);
					if (ispsiteLookupInfo != null)
					{
						fallbackSiteLookupInfo = ispsiteLookupInfo as SPSiteLookupInfo;
						if (fallbackSiteLookupInfo != null)
						{
							if (fallbackSiteLookupInfo.SiteSubscriptionId == lookupInfo.SiteSubscriptionId)
							{
								ULS.SendTraceTag(1910999U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Fallback succeeded. Request Uri: {0} Fallback site collection path: {1}.", new object[] { requestUri.OriginalString, fallbackSiteLookupInfo.Path });
								flag = true;
							}
							else
							{
								ULS.SendTraceTag(1911000U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site lookup fallback pointed to a site that belonged to a different tenant. Request Uri: {0} Fallback site collection path: {1} Fallback SiteSubscriptionId {2}.", new object[] { requestUri.OriginalString, fallbackSiteLookupInfo.Path, fallbackSiteLookupInfo.SiteSubscriptionId });
							}
						}
						else
						{
							ULS.SendTraceTag(1911001U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site lookup fallback returned a result that is not SPSiteLookupInfo. Type of object returned: {0} Request Uri: {1} Site collection path: {2} Fallback Lookup URI {3}", new object[]
							{
								ispsiteLookupInfo.GetType().ToString(),
								requestUri.OriginalString,
								lookupInfo.Path,
								uri
							});
						}
					}
					else
					{
						ULS.SendTraceTag(1911002U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site lookup fallback failed because the corresponding root hostheader site could not be found. This could be because the caller is using HTTPContext.Current.Url instead of SPAlternateUrl.ContextUri. Request Uri: {0} Site collection path: {1} Fallback Lookup URi {2}. Stack trace - {3}", new object[]
						{
							requestUri.OriginalString,
							lookupInfo.Path,
							uri,
							Environment.StackTrace
						});
					}
				}
				else
				{
					ULS.SendTraceTag(1911003U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fallback aborted. Original lookupInfo was already pointing to the root site. Request Uri: {0} Site collection path: {1}.", new object[] { requestUri.OriginalString, lookupInfo.Path });
				}
			}
			else
			{
				SPSiteLookupInfo spsiteLookupInfo = new SPSiteLookupInfo();
				if (SPSiteCache.LookupInCacheAndDatabase(spwebApplication, text2, ref spsiteLookupInfo))
				{
					fallbackSiteLookupInfo = spsiteLookupInfo;
					if (fallbackSiteLookupInfo != null)
					{
						if (fallbackSiteLookupInfo.SiteSubscriptionId == lookupInfo.SiteSubscriptionId)
						{
							ULS.SendTraceTag(1911004U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Fallback succeeded. Request Uri: {0} Fallback site collection path: {1}.", new object[] { requestUri.OriginalString, fallbackSiteLookupInfo.Path });
							flag = true;
						}
						else
						{
							ULS.SendTraceTag(1912965U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site lookup fallback pointed to a site that belonged to a different tenant. Request Uri: {0} Fallback site collection path: {1} Fallback SiteSubscriptionId {2}.", new object[] { requestUri.OriginalString, fallbackSiteLookupInfo.Path, fallbackSiteLookupInfo.SiteSubscriptionId });
						}
					}
				}
				else
				{
					ULS.SendTraceTag(1912966U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fallback failed. The corresponding root site is probably missing. Request Uri: {0} Site collection path: {1}.", new object[] { requestUri.OriginalString, lookupInfo.Path });
				}
			}
			return flag;
		}

		// Token: 0x06003F77 RID: 16247 RVA: 0x0020139B File Offset: 0x001FF59B
		private SPAppSiteLookupInfoRequestContainer(SPSiteLookupInfo siteLookupInfo, string appPath)
		{
			this.m_siteLookupInfo = siteLookupInfo;
			this.m_appPath = appPath;
		}

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06003F78 RID: 16248 RVA: 0x002013B1 File Offset: 0x001FF5B1
		// (set) Token: 0x06003F79 RID: 16249 RVA: 0x002013B9 File Offset: 0x001FF5B9
		public string Path
		{
			get
			{
				return this.m_appPath;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06003F7A RID: 16250 RVA: 0x002013C0 File Offset: 0x001FF5C0
		// (set) Token: 0x06003F7B RID: 16251 RVA: 0x002013CD File Offset: 0x001FF5CD
		public Guid SiteId
		{
			get
			{
				return this.m_siteLookupInfo.SiteId;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06003F7C RID: 16252 RVA: 0x002013D4 File Offset: 0x001FF5D4
		// (set) Token: 0x06003F7D RID: 16253 RVA: 0x002013E1 File Offset: 0x001FF5E1
		public Guid DatabaseId
		{
			get
			{
				return this.m_siteLookupInfo.DatabaseId;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x06003F7E RID: 16254 RVA: 0x002013E8 File Offset: 0x001FF5E8
		// (set) Token: 0x06003F7F RID: 16255 RVA: 0x002013F5 File Offset: 0x001FF5F5
		public Guid ApplicationId
		{
			get
			{
				return this.m_siteLookupInfo.ApplicationId;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06003F80 RID: 16256 RVA: 0x002013FC File Offset: 0x001FF5FC
		// (set) Token: 0x06003F81 RID: 16257 RVA: 0x00201409 File Offset: 0x001FF609
		public Guid SiteSubscriptionId
		{
			get
			{
				return this.m_siteLookupInfo.SiteSubscriptionId;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06003F82 RID: 16258 RVA: 0x00201410 File Offset: 0x001FF610
		// (set) Token: 0x06003F83 RID: 16259 RVA: 0x0020141D File Offset: 0x001FF61D
		public bool HostHeaderIsSiteName
		{
			get
			{
				return this.m_siteLookupInfo.HostHeaderIsSiteName;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06003F84 RID: 16260 RVA: 0x00201424 File Offset: 0x001FF624
		// (set) Token: 0x06003F85 RID: 16261 RVA: 0x0020142B File Offset: 0x001FF62B
		public List<SPSiteUrl> SiteUrls
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06003F86 RID: 16262 RVA: 0x00201432 File Offset: 0x001FF632
		// (set) Token: 0x06003F87 RID: 16263 RVA: 0x00201435 File Offset: 0x001FF635
		public string RedirectUrl
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06003F88 RID: 16264 RVA: 0x00201437 File Offset: 0x001FF637
		// (set) Token: 0x06003F89 RID: 16265 RVA: 0x00201444 File Offset: 0x001FF644
		SPHostHeaderSiteUriScheme ISPSiteLookupInfo.HostHeaderSiteUriScheme
		{
			get
			{
				return ((ISPSiteLookupInfo)this.m_siteLookupInfo).HostHeaderSiteUriScheme;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06003F8A RID: 16266 RVA: 0x0020144B File Offset: 0x001FF64B
		SPSiteCollectionPropertyCache ISPSiteLookupInfo.Cache
		{
			get
			{
				return ((ISPSiteLookupInfo)this.m_siteLookupInfo).Cache;
			}
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06003F8B RID: 16267 RVA: 0x00201458 File Offset: 0x001FF658
		internal SPSiteLookupInfo ContainedSiteInfo
		{
			get
			{
				return this.m_siteLookupInfo;
			}
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06003F8C RID: 16268 RVA: 0x00201460 File Offset: 0x001FF660
		// (set) Token: 0x06003F8D RID: 16269 RVA: 0x0020146D File Offset: 0x001FF66D
		string ISPSiteLookupInfo.SubscriptionName
		{
			get
			{
				return ((ISPSiteLookupInfo)this.m_siteLookupInfo).SubscriptionName;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06003F8E RID: 16270 RVA: 0x00201474 File Offset: 0x001FF674
		// (set) Token: 0x06003F8F RID: 16271 RVA: 0x00201481 File Offset: 0x001FF681
		string ISPSiteLookupInfo.AppSiteDomainId
		{
			get
			{
				return ((ISPSiteLookupInfo)this.m_siteLookupInfo).AppSiteDomainId;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06003F90 RID: 16272 RVA: 0x00201488 File Offset: 0x001FF688
		// (set) Token: 0x06003F91 RID: 16273 RVA: 0x00201495 File Offset: 0x001FF695
		string ISPSiteLookupInfo.AppSiteDomainPrefix
		{
			get
			{
				return ((ISPSiteLookupInfo)this.m_siteLookupInfo).AppSiteDomainPrefix;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x04002787 RID: 10119
		private SPSiteLookupInfo m_siteLookupInfo;

		// Token: 0x04002788 RID: 10120
		private string m_appPath;
	}
}
