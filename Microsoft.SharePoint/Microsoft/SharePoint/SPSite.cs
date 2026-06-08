using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Xml;
using AbsBlobStore.Migration;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.SiteHealth;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.Win32;
using Microsoft.SharePoint.Workflow;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x020007F0 RID: 2032
	[SubsetCallableType]
	[ClientCallableType(Name = "Site", ServerTypeId = "{E1BB82E8-0D1E-4e52-B90C-684802AB4EF6}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/site", PatchUpdateMethodClientName = "RestUpdate")]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(IUpgradable))]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPWorkItemHost))]
	[Upgradable]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSite : IDisposable, ISPWorkItemHost, IUpgradable
	{
		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x060051D8 RID: 20952 RVA: 0x00279691 File Offset: 0x00277891
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetSiteCanonicalId(this);
			}
		}

		// Token: 0x060051D9 RID: 20953 RVA: 0x0027969C File Offset: 0x0027789C
		[SubsetCallableIncludeInternalMember]
		internal static void RegisterCallContextUserCodeToken(byte[] userCodeToken)
		{
			if (!SPProxyThreadEnabler.InProxyCall)
			{
				throw new InvalidOperationException();
			}
			SPThreadContext.Set("SPUSERCODETOKEN_KEY", userCodeToken);
			ULS.SendTraceTag(1684484965U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "RegisterCallContextUserCodeToken Key={0}, Length={1}", new object[]
			{
				SPCallContextId.Current,
				userCodeToken.Length
			});
		}

		// Token: 0x060051DA RID: 20954 RVA: 0x002796F4 File Offset: 0x002778F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		private void SPSiteConstructor(SPFarm farm, Guid applicationId, Guid contentDatabaseId, Guid siteId, Guid siteSubscriptionId, SPUrlZone zone, Uri requestUri, SPResourcePath serverRelativeUrl, bool hostHeaderIsSiteName, SPUserToken userToken, bool appWebRequest, string appHostHeaderRedirectDomain, string appSiteDomainPrefix, string subscriptionName, string appSiteDomainId, Uri primaryUri)
		{
			this.m_ApplicationId = applicationId;
			this.m_ConfigurationDatabase = farm.ConfigurationDatabase;
			this.m_ContentDatabaseId = contentDatabaseId;
			this.m_gSiteId = siteId;
			if (Guid.Empty != siteSubscriptionId)
			{
				this.m_Subscription = new SPSiteSubscription(null, siteSubscriptionId, farm, zone);
			}
			this.m_Zone = zone;
			this.m_HostHeaderIsSiteName = hostHeaderIsSiteName;
			this.m_AppHostHeaderRedirectDomain = appHostHeaderRedirectDomain;
			this.m_OriginalUri = requestUri;
			this.m_PrimaryUri = primaryUri;
			this.m_strServerRelativeUrl = serverRelativeUrl;
			this.m_bIsAppWebRequest = appWebRequest;
			this.m_appSiteDomainPrefix = appSiteDomainPrefix;
			this.m_subscriptionName = subscriptionName;
			this.m_appSiteDomainId = appSiteDomainId;
			if (SPSecurity.ImpersonatingSelf && userToken == null)
			{
				this.m_bAdministratorOperationMode = SPSecurity.ProcessIdIsGlobalAdmin;
			}
			if (userToken != null && userToken.IsSystemAccount)
			{
				ULS.SendTraceTag(8722395U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "SPSite as SystemAccount: {0}", new object[] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose) });
			}
			this.m_bImpersonatingSelfAtCreation = SPSecurity.ImpersonatingSelf;
			SPUserToken spuserToken = userToken;
			if (SPProxyThreadEnabler.InProxyCall)
			{
				if (this.m_bImpersonatingSelfAtCreation)
				{
					this.m_bSiteInProxyCreatedAsAnotherUser = true;
				}
				else
				{
					SPUserCodeToken userCodeToken = SPSecurity.GetUserCodeToken();
					if (userToken == null)
					{
						if (siteId != userCodeToken.SiteId)
						{
							SPSiteCache.InvalidateCacheEntry(requestUri, siteId);
							using (SPSite spsite = new SPSite(SPFarm.Local, requestUri, true, new SPUserToken(null)))
							{
								siteId = spsite.SiteId;
							}
							if (siteId != userCodeToken.SiteId)
							{
								throw new ArgumentOutOfRangeException(SPResource.GetString("CannotCreateDifferentSPSite", new object[0]));
							}
							this.m_gSiteId = siteId;
						}
						spuserToken = userCodeToken.UserToken;
					}
					else if (userCodeToken == null || siteId != userCodeToken.SiteId || (userToken.BinaryToken != null && !userToken.CompareUser(userCodeToken.UserToken)))
					{
						this.m_bSiteInProxyCreatedAsAnotherUser = true;
					}
				}
			}
			if (spuserToken != null)
			{
				byte[] array = SPUserToken.AttachAppPrincipalToken(spuserToken.BinaryToken, SPSecurity.CurrentAppPrincipalToken, SPSecurity.CurrentAppPrincipalTokenSuppressed);
				spuserToken = new SPUserToken(array);
				this.CopyUserToken(spuserToken);
			}
			else if (!this.m_bIsContextSite)
			{
				this.InitUserToken(null);
			}
			if (this.m_UserToken != null)
			{
				this.m_appPrincipalToken = SPUserToken.GetAppPrincipalToken(this.m_UserToken);
			}
			if (this.m_appPrincipalToken == null)
			{
				this.m_appPrincipalToken = SPSecurity.CurrentAppPrincipalToken;
			}
			if (!this.m_bAdministratorOperationMode)
			{
				SPRequestContext.RegisterSite(this);
			}
			this.m_strServerRelativeUrl = SPResourcePath.FromDecodedUrl(this.m_strServerRelativeUrl.DecodedUrl.Trim());
		}

		// Token: 0x060051DB RID: 20955 RVA: 0x00279960 File Offset: 0x00277B60
		internal static int GetRootWebTemplateIdFromUrl(Uri siteUri)
		{
			int num = -1;
			bool flag = false;
			Uri uri = siteUri;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			Uri uri2 = null;
			try
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					ULS.SendTraceTag(18100299U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetRootWebTemplateIdFromUrl: LookupSiteInfo failed for {0} since SPFarm.Local is null", new object[] { uri.ToString() });
				}
				else
				{
					SPUrlZone spurlZone;
					string text5;
					SPSite.LookupSiteInfo(local, false, false, ref uri, out flag2, out empty, out empty2, out empty3, out empty4, out spurlZone, out text5, out flag3, out flag4, out text, out text2, out text3, out text4, out uri2);
					flag = true;
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(18100300U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetRootWebTemplateIdFromUrl: LookupSiteInfo failed for {0}", new object[] { uri.ToString() });
			}
			if (flag)
			{
				if (empty2.Equals(Guid.Empty) || empty3.Equals(Guid.Empty))
				{
					ULS.SendTraceTag(18100301U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetRootWebTemplateIdFromUrl: Site {0} found but contentdb id {1} or site id {2} is empty!", new object[]
					{
						uri.ToString(),
						empty2,
						empty3
					});
				}
				else
				{
					SPContentDatabase spcontentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(empty2);
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteProps(new Guid?(empty3)))
					{
						using (SqlDataReader sqlDataReader = spcontentDatabase.SqlSession.ExecuteReader(spsqlCommand))
						{
							if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(15))
							{
								num = sqlDataReader.GetInt32(15);
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060051DC RID: 20956 RVA: 0x00279B38 File Offset: 0x00277D38
		internal static void LookupSiteInfo(SPFarm farm, bool contextSite, bool swapSchemeForPathBasedSites, ref Uri requestUri, out bool lookupRequiredContext, out Guid applicationId, out Guid contentDatabaseId, out Guid siteId, out Guid siteSubscriptionId, out SPUrlZone zone, out SPResourcePath serverRelativeUrl, out bool hostHeaderIsSiteName, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appSiteDomainPrefix, out string subscriptionName, out string appSiteDomainId, out Uri primaryUri)
		{
			string text = null;
			try
			{
				SPSite.LookupSiteInfo(farm, contextSite, swapSchemeForPathBasedSites, ref requestUri, out lookupRequiredContext, out applicationId, out contentDatabaseId, out siteId, out siteSubscriptionId, out zone, out text, out hostHeaderIsSiteName, out appWebRequest, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out primaryUri);
			}
			finally
			{
				serverRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(text, true);
			}
		}

		// Token: 0x060051DD RID: 20957 RVA: 0x00279B8C File Offset: 0x00277D8C
		internal static void LookupSiteInfo(SPFarm farm, bool contextSite, bool swapSchemeForPathBasedSites, ref Uri requestUri, out bool lookupRequiredContext, out Guid applicationId, out Guid contentDatabaseId, out Guid siteId, out Guid siteSubscriptionId, out SPUrlZone zone, out string serverRelativeUrl, out bool hostHeaderIsSiteName, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appSiteDomainPrefix, out string subscriptionName, out string appSiteDomainId, out Uri primaryUri)
		{
			string text = null;
			SPSite.LookupSiteInfo(farm, contextSite, swapSchemeForPathBasedSites, ref requestUri, out lookupRequiredContext, out applicationId, out contentDatabaseId, out siteId, out siteSubscriptionId, out zone, out serverRelativeUrl, out text, out hostHeaderIsSiteName, out appWebRequest, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out primaryUri);
		}

		// Token: 0x060051DE RID: 20958 RVA: 0x00279BC4 File Offset: 0x00277DC4
		internal static void LookupSiteInfo(SPFarm farm, bool contextSite, bool swapSchemeForPathBasedSites, ref Uri requestUri, out bool lookupRequiredContext, out Guid applicationId, out Guid contentDatabaseId, out Guid siteId, out Guid siteSubscriptionId, out SPUrlZone zone, out string serverRelativeUrl, out string siteRedirectUrl, out bool hostHeaderIsSiteName, out bool appWebRequest, out string appHostHeaderRedirectDomain, out string appSiteDomainPrefix, out string subscriptionName, out string appSiteDomainId, out Uri primaryUri)
		{
			if (contextSite)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.Items["HttpHandlerSPSiteSubscriptionId"] == null)
				{
					httpContext.Items["HttpHandlerSPSiteSubscriptionId"] = Guid.Empty;
				}
			}
			if (farm == null)
			{
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { requestUri.OriginalString }));
			}
			if (!requestUri.IsAbsoluteUri || (requestUri.Scheme != Uri.UriSchemeHttp && requestUri.Scheme != Uri.UriSchemeHttps))
			{
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { requestUri.OriginalString }));
			}
			appSiteDomainPrefix = null;
			subscriptionName = null;
			appSiteDomainId = null;
			appHostHeaderRedirectDomain = null;
			ULS.SendTraceTag(913586274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Looking up {0} site {1} in the farm {2}", new object[]
			{
				contextSite ? "context " : string.Empty,
				requestUri.OriginalString,
				farm.Name
			});
			SPAlternateUrl spalternateUrl;
			ISPSiteLookupInfo ispsiteLookupInfo;
			SPWebApplication spwebApplication = SPWebApplication.Lookup(farm, requestUri, swapSchemeForPathBasedSites, contextSite, out spalternateUrl, out ispsiteLookupInfo, out lookupRequiredContext);
			if (spwebApplication == null)
			{
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { requestUri.OriginalString }));
			}
			if (ispsiteLookupInfo != null)
			{
				ULS.SendTraceTag(913586275U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site lookup found the host header site {0}.", new object[] { requestUri.OriginalString });
				string text;
				string text2;
				SPHostHeaderSiteUri.GetSchemeHostHeaderZoneForSiteCreation(farm, spwebApplication, ispsiteLookupInfo, requestUri, out text, out text2, out zone);
				Uri uri = new Uri(SPSite.GetHostHeaderUrlFromLookupKey(text, text2), requestUri.PathAndQuery);
				SPAppSiteLookupInfoRequestContainer spappSiteLookupInfoRequestContainer = ispsiteLookupInfo as SPAppSiteLookupInfoRequestContainer;
				SPSiteMultiUrlLookupInfo multiUrlLookupInfoForHostHeaderSite = SPSiteCache.GetMultiUrlLookupInfoForHostHeaderSite(requestUri, farm);
				if (contextSite)
				{
					SPAlternateUrl.SetContextUri(uri);
				}
				if (spappSiteLookupInfoRequestContainer != null)
				{
					SPSiteLookupInfo containedSiteInfo = spappSiteLookupInfoRequestContainer.ContainedSiteInfo;
					Uri uri2;
					if (containedSiteInfo.HostHeaderIsSiteName)
					{
						uri2 = new Uri(text + Uri.SchemeDelimiter + multiUrlLookupInfoForHostHeaderSite.SiteUrl);
					}
					else if (SPWebService.ContentService != null && !SPWebService.ContentService.SupportMultipleAppDomains)
					{
						uri2 = new Uri(spwebApplication.GetResponseUri(SPUrlZone.Default, containedSiteInfo.Path), "");
					}
					else
					{
						uri2 = new Uri(spwebApplication.GetResponseUri(zone, containedSiteInfo.Path), "");
					}
					appHostHeaderRedirectDomain = uri2.Scheme + Uri.SchemeDelimiter + uri2.Authority;
				}
				applicationId = ispsiteLookupInfo.ApplicationId;
				contentDatabaseId = ispsiteLookupInfo.DatabaseId;
				siteId = ispsiteLookupInfo.SiteId;
				siteSubscriptionId = ispsiteLookupInfo.SiteSubscriptionId;
				if (SPWebService.ContentService != null && !SPWebService.ContentService.SupportMultipleAppDomains)
				{
					zone = ((multiUrlLookupInfoForHostHeaderSite != null) ? multiUrlLookupInfoForHostHeaderSite.Zone : SPUrlZone.Default);
				}
				requestUri = uri;
				serverRelativeUrl = SPSite.GetHostHeaderRelativeUrlFromLookupKey(ispsiteLookupInfo.Path);
				siteRedirectUrl = ispsiteLookupInfo.RedirectUrl;
				hostHeaderIsSiteName = ispsiteLookupInfo.HostHeaderIsSiteName;
				subscriptionName = ispsiteLookupInfo.SubscriptionName;
				appWebRequest = null != spappSiteLookupInfoRequestContainer;
				appSiteDomainId = ((multiUrlLookupInfoForHostHeaderSite != null) ? multiUrlLookupInfoForHostHeaderSite.AppSiteDomainId : ispsiteLookupInfo.AppSiteDomainId);
				appSiteDomainPrefix = Microsoft.SharePoint.Utilities.SPUtility.BuildAppSiteDomainPrefix(subscriptionName, appSiteDomainId);
				if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && !hostHeaderIsSiteName)
				{
					primaryUri = new Uri(spwebApplication.GetResponseUri(SPUrlZone.Default).Scheme + Uri.SchemeDelimiter + ispsiteLookupInfo.Path);
				}
				else
				{
					primaryUri = new Uri(SPHostHeaderSiteUri.GetSchemeString(ispsiteLookupInfo.HostHeaderSiteUriScheme) + Uri.SchemeDelimiter + ispsiteLookupInfo.Path);
				}
			}
			else
			{
				ULS.SendTraceTag(913586276U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Looking up the additional information about the typical site {0}.", new object[] { requestUri.OriginalString });
				if (lookupRequiredContext)
				{
					ULS.SendTraceTag(913586277U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The lookup of site {0} fell back on the http context.  Alternate access mapping will be skipped.", new object[] { requestUri.OriginalString });
					zone = SPUrlZone.Default;
				}
				else
				{
					ULS.SendTraceTag(913586278U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site lookup is replacing {0} with the alternate access url {1}.", new object[] { requestUri.OriginalString, spalternateUrl.IncomingUrl });
					requestUri = spwebApplication.Farm.AlternateUrlCollections.RebaseUriWithAlternateUriCore(requestUri, spalternateUrl, null);
					zone = spalternateUrl.UrlZone;
				}
				ULS.SendTraceTag(913586279U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Looking up typical site {0} in web application {1}.", new object[]
				{
					requestUri.OriginalString,
					spwebApplication.ToString()
				});
				string text3 = null;
				SPSiteLookupInfo spsiteLookupInfo;
				if (!SPSiteCache.Lookup(requestUri, spwebApplication, zone, out spsiteLookupInfo, out serverRelativeUrl, out text3))
				{
					throw new FileNotFoundException(SPResource.GetString("CannotFindSite", new object[]
					{
						(ispsiteLookupInfo != null) ? "host header" : string.Empty,
						requestUri.OriginalString,
						spwebApplication.ToString()
					}), text3);
				}
				ULS.SendTraceTag(913586280U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Found typical site {0} ({1}) in web application {2}.", new object[]
				{
					serverRelativeUrl,
					spsiteLookupInfo.SiteId.ToString(),
					spwebApplication.ToString()
				}) });
				applicationId = spwebApplication.Id;
				contentDatabaseId = spsiteLookupInfo.DatabaseId;
				siteId = spsiteLookupInfo.SiteId;
				siteSubscriptionId = spsiteLookupInfo.SiteSubscriptionId;
				siteRedirectUrl = spsiteLookupInfo.RedirectUrl;
				hostHeaderIsSiteName = false;
				appWebRequest = false;
				appSiteDomainPrefix = ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainPrefix;
				subscriptionName = ((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName;
				appSiteDomainId = ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId;
				primaryUri = spwebApplication.GetResponseUri(SPUrlZone.Default, spsiteLookupInfo.Path);
			}
			if (contextSite)
			{
				HttpContext httpContext2 = HttpContext.Current;
				if (httpContext2 != null)
				{
					httpContext2.Items["HttpHandlerSPSiteSubscriptionId"] = siteSubscriptionId;
				}
			}
		}

		// Token: 0x060051DF RID: 20959 RVA: 0x0027A210 File Offset: 0x00278410
		internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, bool swapSchemeForPathBasedSites, SPUserToken userToken, bool readOnlyIntent)
		{
			this.BoolPolicyDecorator = delegate(string value)
			{
				string text5 = string.Empty;
				bool flag3;
				if (bool.TryParse(value, out flag3))
				{
					if (flag3)
					{
						text5 = "Enabled";
					}
					else
					{
						text5 = "Disabled";
					}
				}
				else
				{
					ULS.SendTraceTag(20308691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BoolPolicyDecorator: Unexpected string value. Can only be true or false. String value: {0}.", new object[] { value });
				}
				return text5;
			};
			this.m_FeaturePackFeatureDefinitionsLock = new object();
			base..ctor();
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			this.m_bIsContextSite = contextSite;
			if (!SPKillSwitch.IsActivated(new Guid("3bd43c4c-1aad-4d9d-8d4c-802280c36487"), "2017/08/07", "ReadOnlyIntent"))
			{
				this.m_ReadOnlyIntent = readOnlyIntent;
				if (readOnlyIntent)
				{
					ULS.SendTraceTag(24155413U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site is in readOnlyIntent mode");
				}
			}
			requestUri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(requestUri);
			Guid guid;
			Guid guid2;
			Guid guid3;
			Guid guid4;
			SPUrlZone spurlZone;
			SPResourcePath spresourcePath;
			bool flag;
			bool flag2;
			Uri uri;
			SPSite.LookupSiteInfo(farm, contextSite, swapSchemeForPathBasedSites, ref requestUri, out this.m_LookupRequiredContext, out guid, out guid2, out guid3, out guid4, out spurlZone, out spresourcePath, out flag, out flag2, out text, out text2, out text3, out text4, out uri);
			this.SPSiteConstructor(farm, guid, guid2, guid3, guid4, spurlZone, requestUri, spresourcePath, flag, userToken, flag2, text, text2, text3, text4, uri);
		}

		// Token: 0x060051E0 RID: 20960 RVA: 0x0027A410 File Offset: 0x00278610
		private SPSite(Guid id, SPFarm farm, SPUrlZone zone, SPUserToken userToken, bool readOnlyIntent)
		{
			this.BoolPolicyDecorator = delegate(string value)
			{
				string text2 = string.Empty;
				bool flag;
				if (bool.TryParse(value, out flag))
				{
					if (flag)
					{
						text2 = "Enabled";
					}
					else
					{
						text2 = "Disabled";
					}
				}
				else
				{
					ULS.SendTraceTag(20308691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BoolPolicyDecorator: Unexpected string value. Can only be true or false. String value: {0}.", new object[] { value });
				}
				return text2;
			};
			this.m_FeaturePackFeatureDefinitionsLock = new object();
			base..ctor();
			if (farm == null)
			{
				throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", new object[] { id.ToString() }));
			}
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(id, farm);
			if (spsiteLookupInfo == null)
			{
				throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", new object[] { id.ToString() }));
			}
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrlUnsafe(spsiteLookupInfo.Path, true);
			string text = null;
			SPWebApplication spwebApplication = (SPWebApplication)farm.GetObject(spsiteLookupInfo.ApplicationId);
			if (spwebApplication == null)
			{
				SPSiteCache.ClearLookupIdCacheEntry(id);
				spsiteLookupInfo = SPSiteCache.LookupById(id, farm);
				if (spsiteLookupInfo == null)
				{
					throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", new object[] { id.ToString() }));
				}
				spwebApplication = (SPWebApplication)farm.GetObject(spsiteLookupInfo.ApplicationId);
				if (spwebApplication == null)
				{
					throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", new object[] { id.ToString() }));
				}
			}
			Uri uri;
			Uri uri2;
			if (spsiteLookupInfo.HostHeaderIsSiteName)
			{
				ULS.SendTraceTag(913586281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Site lookup by id found the host header site {0}.", new object[] { spresourcePath }) });
				spresourcePath = SPResourcePath.FromDecodedUrlUnsafe(SPSite.GetHostHeaderRelativeUrlFromLookupKey(spsiteLookupInfo.Path), false);
				uri = SPSite.GetHostHeaderUrlFromLookupKey(SPHostHeaderSiteUri.GetSchemeStringFromSiteInfo(spwebApplication, spsiteLookupInfo), spsiteLookupInfo.Path);
				uri2 = null;
				if (zone != SPUrlZone.Default)
				{
					SPSite.VerifyMultiUrlMode();
					uri2 = SPAlternateUrl.GetHostNamedSiteUrl(id, zone, farm);
				}
				if (uri2 == null)
				{
					uri2 = uri;
				}
			}
			else
			{
				ULS.SendTraceTag(913586282U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Site lookup by id found the typical site {0}.", new object[] { spresourcePath }) });
				uri2 = spwebApplication.GetResponseUri(zone, spsiteLookupInfo.Path);
				uri = spwebApplication.GetResponseUri(SPUrlZone.Default, spsiteLookupInfo.Path);
			}
			if (!SPKillSwitch.IsActivated(new Guid("3bd43c4c-1aad-4d9d-8d4c-802280c36487"), "2017/08/07", "ReadOnlyIntent"))
			{
				this.m_ReadOnlyIntent = readOnlyIntent;
				if (readOnlyIntent)
				{
					ULS.SendTraceTag(24155414U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site is in readOnlyIntent mode");
				}
			}
			this.SPSiteConstructor(farm, spsiteLookupInfo.ApplicationId, spsiteLookupInfo.DatabaseId, id, spsiteLookupInfo.SiteSubscriptionId, zone, uri2, spresourcePath, spsiteLookupInfo.HostHeaderIsSiteName, userToken, false, text, ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainPrefix, ((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName, ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId, uri);
		}

		// Token: 0x060051E1 RID: 20961 RVA: 0x0027A7A4 File Offset: 0x002789A4
		internal SPSite(SPFarm farm, Uri requestUri, bool contextSite)
			: this(farm, requestUri, contextSite, false, SPSecurity.GetDefaultUserToken(), false)
		{
		}

		// Token: 0x060051E2 RID: 20962 RVA: 0x0027A7B6 File Offset: 0x002789B6
		internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, bool swapSchemeForPathBasedSites)
			: this(farm, requestUri, contextSite, swapSchemeForPathBasedSites, SPSecurity.GetDefaultUserToken(), false)
		{
		}

		// Token: 0x060051E3 RID: 20963 RVA: 0x0027A7C9 File Offset: 0x002789C9
		internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, bool swapSchemeForPathBasedSites, bool readOnlyIntent)
			: this(farm, requestUri, contextSite, swapSchemeForPathBasedSites, SPSecurity.GetDefaultUserToken(), readOnlyIntent)
		{
		}

		// Token: 0x060051E4 RID: 20964 RVA: 0x0027A7DD File Offset: 0x002789DD
		internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, SPUserToken userToken)
			: this(farm, requestUri, contextSite, false, userToken, false)
		{
		}

		// Token: 0x060051E5 RID: 20965 RVA: 0x0027A7EC File Offset: 0x002789EC
		internal SPSite(SPFarm farm, Uri requestUri, bool contextSite, SPUserToken userToken, bool readOnlyIntent)
			: this(farm, requestUri, contextSite, false, userToken, readOnlyIntent)
		{
		}

		// Token: 0x060051E6 RID: 20966 RVA: 0x0027A850 File Offset: 0x00278A50
		internal SPSite(SPContentDatabase contentDatabase, Uri requestUri, bool isHostHeader)
		{
			this.BoolPolicyDecorator = delegate(string value)
			{
				string text4 = string.Empty;
				bool flag;
				if (bool.TryParse(value, out flag))
				{
					if (flag)
					{
						text4 = "Enabled";
					}
					else
					{
						text4 = "Disabled";
					}
				}
				else
				{
					ULS.SendTraceTag(20308691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BoolPolicyDecorator: Unexpected string value. Can only be true or false. String value: {0}.", new object[] { value });
				}
				return text4;
			};
			this.m_FeaturePackFeatureDefinitionsLock = new object();
			base..ctor();
			if (contentDatabase == null)
			{
				throw new ArgumentNullException("contentDatabase");
			}
			if (contentDatabase.IsAttachedToFarm)
			{
				throw new NotSupportedException();
			}
			this.m_ContentDatabase = contentDatabase;
			this.m_WebApplication = contentDatabase.WebApplication;
			SPResourcePath spresourcePath = SPResourcePath.EmptyPath;
			requestUri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(requestUri);
			if (!isHostHeader)
			{
				spresourcePath = SPResourcePath.FromDecodedUrlUnsafe(HttpUtility.UrlDecode(requestUri.AbsolutePath), false);
			}
			else
			{
				spresourcePath = SPResourcePath.FromDecodedUrlUnsafe(requestUri.Host + HttpUtility.UrlDecode(requestUri.AbsolutePath), false);
			}
			Guid guid = SPUnattachedDatabaseUtility.LookupIdContentDatabase(contentDatabase, spresourcePath.DecodedUrl);
			if (isHostHeader)
			{
				spresourcePath = SPResourcePath.FromDecodedUrlUnsafe(HttpUtility.UrlDecode(requestUri.AbsolutePath), false);
			}
			string text = null;
			string text2 = null;
			string text3 = null;
			contentDatabase.GetAppSiteDomainPrefix(guid, out text, out text2);
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				text3 = Microsoft.SharePoint.Utilities.SPUtility.BuildAppSiteDomainPrefix(text, text2);
			}
			ULS.SendTraceTag(4498048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "App site domain prefix from unattached content db retrieved as: Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", new object[]
			{
				guid,
				requestUri.ToString(),
				string.IsNullOrEmpty(text) ? "<none>" : text,
				string.IsNullOrEmpty(text2) ? "<none>" : text2
			});
			this.SPSiteConstructor(contentDatabase.Farm, this.m_WebApplication.Id, contentDatabase.Id, guid, Guid.Empty, SPUrlZone.Default, requestUri, spresourcePath, isHostHeader, SPSecurity.GetDefaultUserToken(), false, null, text3, text, text2, requestUri);
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x0027AAAB File Offset: 0x00278CAB
		public SPSite(string requestUrl)
			: this(SPFarm.Local, new Uri(requestUrl), false, SPSecurity.GetDefaultUserToken(), false)
		{
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x0027AAC5 File Offset: 0x00278CC5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		public SPSite(string requestUrl, SPUserToken userToken)
			: this(SPFarm.Local, new Uri(requestUrl), false, userToken, false)
		{
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x0027AADB File Offset: 0x00278CDB
		internal SPSite(SPResourcePath requestUrl)
			: this(SPFarm.Local, SPResourcePath.ToUri(requestUrl), false, SPSecurity.GetDefaultUserToken())
		{
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x0027AAF4 File Offset: 0x00278CF4
		internal SPSite(Guid id, SPFarm farm, SPUrlZone zone)
			: this(id, farm, zone, SPSecurity.GetDefaultUserToken(), false)
		{
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x0027AB05 File Offset: 0x00278D05
		public SPSite(Guid id)
			: this(id, SPFarm.Local, SPUrlZone.Default, SPSecurity.GetDefaultUserToken(), false)
		{
		}

		// Token: 0x060051EC RID: 20972 RVA: 0x0027AB1A File Offset: 0x00278D1A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSite(Guid id, SPUrlZone zone)
			: this(id, SPFarm.Local, zone, SPSecurity.GetDefaultUserToken(), false)
		{
		}

		// Token: 0x060051ED RID: 20973 RVA: 0x0027AB2F File Offset: 0x00278D2F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		public SPSite(Guid id, SPUserToken userToken)
			: this(id, SPUrlZone.Default, userToken)
		{
		}

		// Token: 0x060051EE RID: 20974 RVA: 0x0027AB3A File Offset: 0x00278D3A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		public SPSite(Guid id, SPUrlZone zone, SPUserToken userToken)
			: this(id, SPFarm.Local, zone, userToken, false)
		{
		}

		// Token: 0x060051EF RID: 20975 RVA: 0x0027AB4B File Offset: 0x00278D4B
		internal SPSite(Guid id, SPUrlZone zone, SPUserToken userToken, bool readOnlyIntent)
			: this(id, SPFarm.Local, zone, userToken, readOnlyIntent)
		{
		}

		// Token: 0x060051F0 RID: 20976 RVA: 0x0027AB60 File Offset: 0x00278D60
		private void InitSite()
		{
			if (!this.m_bInited)
			{
				bool flag = false;
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				long num = -1L;
				StorePath storePath = SPResourcePath.ToStorePath(this.m_strServerRelativeUrl);
				DateTime maxValue = DateTime.MaxValue;
				DateTime minValue = DateTime.MinValue;
				Guid empty3 = Guid.Empty;
				string text = null;
				string text2 = null;
				Guid empty4 = Guid.Empty;
				bool flag2 = false;
				string text3 = null;
				SPRequest request = this.Request;
				ULS.ShipAssertTag(6895834U, ULSCat.msoulscat_WSS_Topology, request != null, "request must not be null", new object[0]);
				int num2;
				int num3;
				int num4;
				int num5;
				int num6;
				Guid guid;
				try
				{
					request.OpenSite(this.DefaultPageUrl, false, out storePath, out this.m_gSiteId, out this.m_OwnerID, out this.m_nSecondaryContactID, out this.m_dtLastContentChange, out this.m_dtLastSecurityChange, out num2, out num3, out num4, out num5, out flag, out empty, out maxValue, out empty2, out num6, out minValue, out this.m_DiskQuota, out this.m_DiskUsed, out this.m_DiskWarning, out this.m_rootWebTemplateId, out this.m_subSettingsCacheFlags, out num, out empty3, out text, out guid, out text2, out empty4, out flag2, out text3);
				}
				finally
				{
					this.m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(storePath.strPath, true);
				}
				this.VerifySiteSubscriptionId(guid, false);
				this.m_siteFlags2 = (SPSite.SiteFlags2Field)num;
				this.InitGroupId(empty3);
				this.InitClassification(text);
				this.InitDepartmentId(empty4);
				this.InitComplianceAttribute(text2);
				this.InitSharingProperties(text3);
				this.InitSiteUpgradeProperties(num6, flag, empty, maxValue, empty2, num2, num3, num4, num5, minValue);
				this.IsSiteKeyEnabled = flag2;
				this.m_bInited = true;
				this.m_bQuotaPropertiesInited = true;
			}
		}

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x060051F1 RID: 20977 RVA: 0x0027ACE8 File Offset: 0x00278EE8
		// (set) Token: 0x060051F2 RID: 20978 RVA: 0x0027ACF0 File Offset: 0x00278EF0
		internal Uri OriginalUri
		{
			get
			{
				return this.m_OriginalUri;
			}
			set
			{
				this.m_OriginalUri = value;
			}
		}

		// Token: 0x060051F3 RID: 20979 RVA: 0x0027ACFC File Offset: 0x00278EFC
		internal void UpdateGridViewToDataView()
		{
			SqlCommand sqlCommand = null;
			SqlSession sqlSession = this.SqlSession;
			try
			{
				sqlCommand = new SqlCommand("proc_UpdateGridViewToDataViewForSite");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@SiteId", this.ID);
				sqlCommand.Parameters.AddWithValue("@DataViewId", new Guid("a6524906-3fd2-ee4e-23ee-252d3c6e0dc9"));
				sqlCommand.Parameters.AddWithValue("@ListViewId", new Guid("05d0fd94-372a-5ee7-b480-ccb8f9cd2c23"));
				sqlCommand.Parameters.AddWithValue("@ListViewId14", new Guid("baf5274e-a800-8dc3-96d0-0003d9405663"));
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1454981U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
				throw;
			}
			finally
			{
				sqlCommand.Dispose();
			}
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x0027ADFC File Offset: 0x00278FFC
		internal static SPSite TryGetSiteById(Guid siteId)
		{
			SPSite spsite = null;
			if (SPKillSwitch.IsActivated(SPSite.TryGetSPSiteAndLockStatusKillSwitch, "03/10/2017", "TryGetSPSiteAndLockStatusKillSwitch"))
			{
				try
				{
					spsite = new SPSite(siteId);
					SPSite.BitField flags = spsite.Flags;
					return spsite;
				}
				catch (FileNotFoundException)
				{
					if (spsite != null)
					{
						spsite.Dispose();
					}
					return null;
				}
				catch (DirectoryNotFoundException)
				{
					if (spsite != null)
					{
						spsite.Dispose();
					}
					return null;
				}
			}
			bool flag = false;
			spsite = SPSite.TryGetSiteById(siteId, out flag);
			if (flag)
			{
				if (spsite != null)
				{
					spsite.Dispose();
				}
				throw new SPException("SiteLocked", -2130575247);
			}
			return spsite;
		}

		// Token: 0x060051F5 RID: 20981 RVA: 0x0027AE98 File Offset: 0x00279098
		internal static SPSite TryGetSiteById(Guid siteId, out bool locked)
		{
			SPSite spsite = null;
			locked = false;
			SPSite spsite2;
			try
			{
				spsite = new SPSite(siteId);
				SPSite.BitField flags = spsite.Flags;
				spsite2 = spsite;
			}
			catch (FileNotFoundException)
			{
				if (spsite != null)
				{
					spsite.Dispose();
					spsite = null;
				}
				spsite2 = null;
			}
			catch (DirectoryNotFoundException)
			{
				if (spsite != null)
				{
					spsite.Dispose();
					spsite = null;
				}
				spsite2 = null;
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != -2130575247)
				{
					if (spsite != null)
					{
						spsite.Dispose();
						spsite = null;
					}
					throw;
				}
				ULS.SendTraceTag(36503964U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SiteId:[{0}] is locked.", new object[] { siteId });
				locked = true;
				spsite2 = spsite;
			}
			return spsite2;
		}

		// Token: 0x060051F6 RID: 20982 RVA: 0x0027AF50 File Offset: 0x00279150
		internal void CheckImpersonationState()
		{
			if (SPProxyThreadEnabler.InProxyCall)
			{
				if (this.m_bSiteInProxyCreatedAsAnotherUser && !SPSecurity.ImpersonatingSelf && !SPSecurity.RunAsUserInProgress)
				{
					string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected);
					ULS.SendTraceTag(6914848U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Mixed impersonation state exception. Stack: '{0}'.", new object[] { text });
					throw new SPException(SPSite.strMixedImpersonationState);
				}
			}
			else if (this.m_bCheckImpersonationState && !this.m_bImpersonating && this.m_bImpersonatingSelfAtCreation && !SPSecurity.ImpersonatingSelf)
			{
				ULS.SendTraceTag(946614639U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { SPSite.strMixedImpersonationState });
			}
		}

		// Token: 0x060051F7 RID: 20983 RVA: 0x0027B000 File Offset: 0x00279200
		private void CopyUserToken(SPUserToken userToken)
		{
			this.m_bImpersonating = true;
			if (userToken.BinaryToken != null)
			{
				this.m_UserToken = new byte[userToken.BinaryToken.Length];
				userToken.BinaryToken.CopyTo(this.m_UserToken, 0);
				if (this.WebApplication.UseClaimsAuthentication)
				{
					this.m_UserName = userToken.GetClaimsUserLoginName();
					return;
				}
			}
			else
			{
				this.m_bAsAnonymous = true;
			}
		}

		// Token: 0x060051F8 RID: 20984 RVA: 0x0027B062 File Offset: 0x00279262
		internal void UpdateTokenForSystemAccount(SPUser user)
		{
			if (!this.m_bUpdatedToSystemToken && user.ID == 1073741823)
			{
				this.CopyUserToken(user.UserToken);
				this.m_bUpdatedToSystemToken = true;
			}
		}

		// Token: 0x060051F9 RID: 20985 RVA: 0x0027B0A0 File Offset: 0x002792A0
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		internal void InitUserToken(SPRequest request)
		{
			if (this.m_UserToken != null)
			{
				return;
			}
			SPAppPrincipalToken currentAppPrincipalToken = SPSecurity.CurrentAppPrincipalToken;
			bool currentAppPrincipalTokenSuppressed = SPSecurity.CurrentAppPrincipalTokenSuppressed;
			if (SPSecurity.ApplicationPrincipal != null)
			{
				this.m_UserToken = SPUserToken.AttachAppPrincipalToken(SPSecurity.ApplicationPrincipal.DelegatedUserToken.BinaryToken, currentAppPrincipalToken, currentAppPrincipalTokenSuppressed);
				return;
			}
			IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
			bool isAuthenticated = currentUserIdentity.IsAuthenticated;
			SPGuestUserContext spguestUserContext = null;
			if (!isAuthenticated)
			{
				SPGuestUserContextProperty withoutCreating = SPThreadContext.GetWithoutCreating<SPGuestUserContextProperty>();
				if (withoutCreating != null && withoutCreating.GuestUserContext != null && withoutCreating.GuestUserContext.IsAuthenticated)
				{
					spguestUserContext = withoutCreating.GuestUserContext;
				}
				if (spguestUserContext == null)
				{
					this.m_bAsAnonymous = true;
					return;
				}
			}
			bool flag = currentUserIdentity is WindowsIdentity;
			bool flag2 = false;
			if (flag)
			{
				WindowsIdentity current = WindowsIdentity.GetCurrent(true);
				if (current == null)
				{
					flag2 = true;
				}
				else
				{
					current.Dispose();
				}
			}
			string text = null;
			bool flag3 = false;
			string text2 = null;
			if (currentAppPrincipalToken != null)
			{
				text = currentAppPrincipalToken.Name;
				flag3 = currentAppPrincipalToken.IsHostHeaderAppPrincipal;
				text2 = currentAppPrincipalToken.AppPrincipalPerms;
			}
			if (flag && flag2)
			{
				try
				{
					using (((WindowsIdentity)currentUserIdentity).Impersonate())
					{
						if (!this.WebApplication.UseClaimsAuthentication)
						{
							if (request == null)
							{
								using (SPRequestAny requestAny = SPFarm.RequestAny)
								{
									this.m_UserToken = requestAny.Request.GetTokenOfCurrentUser(flag, null, null, null, 0U, text, flag3, text2);
									goto IL_020F;
								}
							}
							this.m_UserToken = request.GetTokenOfCurrentUser(flag, null, null, null, 0U, text, flag3, text2);
						}
						else
						{
							IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(SPSecurityContext.SecurityTokenForLegacyLoginContext(this.m_OriginalUri));
							this.m_UserName = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(claimsIdentityFromSecurityToken);
							string text3 = null;
							string[] rolesForUser = SPClaimsAuthRoleProvider.GetRolesForUser(claimsIdentityFromSecurityToken);
							string rolesString = SPSecurity.GetRolesString("c", rolesForUser);
							uint num = (uint)rolesForUser.Length;
							if (SPSecurity.UseMembershipUserKey)
							{
								text3 = Microsoft.SharePoint.Utilities.SPUtility.GetFullUserKeyFromFullName(this.m_UserName);
							}
							flag = false;
							if (request == null)
							{
								using (SPRequestAny requestAny2 = SPFarm.RequestAny)
								{
									this.m_UserToken = requestAny2.Request.GetTokenOfCurrentUser(flag, this.m_UserName, text3, rolesString, num, text, flag3, text2);
									goto IL_020F;
								}
							}
							this.m_UserToken = request.GetTokenOfCurrentUser(flag, this.m_UserName, text3, rolesString, num, text, flag3, text2);
						}
						IL_020F:;
					}
					return;
				}
				catch
				{
					throw;
				}
			}
			IClaimsIdentity claimsIdentity;
			if ((claimsIdentity = currentUserIdentity as IClaimsIdentity) != null && !this.WebApplication.UseClaimsAuthentication)
			{
				if (claimsIdentity.Claims.Exists((Claim c) => SPClaimTypes.Equals(c.ClaimType, SPClaimTypes.PrimarySid)))
				{
					this.m_UserToken = new SPUserToken(claimsIdentity, this.m_OriginalUri).BinaryToken;
					this.m_UserToken = SPUserToken.AttachAppPrincipalToken(this.m_UserToken, currentAppPrincipalToken, currentAppPrincipalTokenSuppressed);
					return;
				}
			}
			if (spguestUserContext != null)
			{
				this.CopyUserToken(spguestUserContext.UserToken);
				return;
			}
			string text4 = null;
			uint num2 = 0U;
			string text5 = null;
			if (!flag)
			{
				this.m_UserName = Microsoft.SharePoint.Utilities.SPUtility.FormatAccountName(currentUserIdentity.Name).ToLowerInvariant();
				text5 = SPSecurity.GetRolesForUser(out num2);
				if (SPSecurity.UseMembershipUserKey)
				{
					text4 = Microsoft.SharePoint.Utilities.SPUtility.GetFullUserKeyFromIdentity(currentUserIdentity);
				}
			}
			if (request == null)
			{
				using (SPRequestAny requestAny3 = SPFarm.RequestAny)
				{
					this.m_UserToken = requestAny3.Request.GetTokenOfCurrentUser(flag, this.m_UserName, text4, text5, num2, text, flag3, text2);
					return;
				}
			}
			this.m_UserToken = request.GetTokenOfCurrentUser(flag, this.m_UserName, text4, text5, num2, text, flag3, text2);
		}

		// Token: 0x060051FA RID: 20986 RVA: 0x0027B468 File Offset: 0x00279668
		internal void PreinitializeServer(SPRequest request)
		{
			ULS.ShipAssertTag(6895835U, ULSCat.msoulscat_WSS_Topology, request != null, "request must not be null", new object[0]);
			ULS.SendTraceTag(6895836U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "pre-initializing server");
			SPContentDatabase contentDatabase = this.ContentDatabase;
			ULS.ShipAssertTag(6895837U, ULSCat.msoulscat_WSS_Topology, contentDatabase != null, "db must not be null", new object[0]);
			ULS.SendTraceTag(6895838U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "pre-initializing server; validating backwards compatibility");
			contentDatabase.ValidateBackwardsCompatibility();
			Version schemaVersion = contentDatabase.SchemaVersion;
			ULS.ShipAssertTag(6895839U, ULSCat.msoulscat_WSS_Topology, schemaVersion != null, "schemaVersion must not be null", new object[0]);
			int num = ((schemaVersion == null) ? 0 : schemaVersion.Major);
			int num2 = ((schemaVersion == null) ? 0 : schemaVersion.Minor);
			int num3 = ((schemaVersion == null) ? 0 : schemaVersion.Build);
			int num4 = ((schemaVersion == null) ? 0 : schemaVersion.Revision);
			Version storedProceduresSchemaVersion = contentDatabase.StoredProceduresSchemaVersion;
			ULS.ShipAssertTag(6895840U, ULSCat.msoulscat_WSS_Topology, storedProceduresSchemaVersion != null, "sprocsSchemaVersion must not be null", new object[0]);
			int num5 = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Major);
			int num6 = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Minor);
			int num7 = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Build);
			int num8 = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Revision);
			string text = string.Empty;
			ULS.SendTraceTag(6895841U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "pre-initializing server; finding app domain info");
			AppManagementService local = AppManagementService.Local;
			if (null != local && !string.IsNullOrEmpty(local.AppDomain))
			{
				text = local.AppDomain;
			}
			if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && this.WebApplication.AppDomains != null)
			{
				text = this.WebApplication.AppDomains.GetAppDomain(this.Zone);
			}
			string text2 = null;
			Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl3(this.m_OriginalUri, ref text2);
			ULS.SendTraceTag(6895842U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "pre-initializing server; calling request.PreInitServer");
			request.PreInitServer(this.DefaultPageUrl, SPResourcePath.ToStorePath(this.DefaultPageUrlPath), SPResourcePath.ToStorePath(this.m_strServerRelativeUrl), (int)this.m_Zone, this.m_ApplicationId, this.m_gSiteId, contentDatabase.Id, (this.SiteSubscription != null) ? this.SiteSubscription.Id.Id : Guid.Empty, contentDatabase.Server, contentDatabase.Name, contentDatabase.Username, contentDatabase.Password, this.HostHeaderIsSiteName, this.AppHostHeaderRedirectDomain, this.AppWebRequest, text, text2, this.AppSiteDomainPrefix, num, num2, num3, num4, num5, num6, num7, num8, this.m_ReadOnlyIntent);
		}

		// Token: 0x060051FB RID: 20987 RVA: 0x0027B740 File Offset: 0x00279940
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal Guid Copy(string newSiteUrl, bool hostHeaderAsSiteName, SPContentDatabase targetDb, bool preserveSiteId)
		{
			SPSiteCopyParameters spsiteCopyParameters = new SPSiteCopyParameters();
			spsiteCopyParameters.NewSiteUrl = newSiteUrl;
			spsiteCopyParameters.HostHeaderAsSiteName = hostHeaderAsSiteName;
			spsiteCopyParameters.TargetDb = targetDb;
			if (preserveSiteId)
			{
				spsiteCopyParameters.NewSiteId = new Guid?(this.ID);
				spsiteCopyParameters.PreserveValidationKey = true;
			}
			return this.Copy(spsiteCopyParameters);
		}

		// Token: 0x060051FC RID: 20988 RVA: 0x0027B78C File Offset: 0x0027998C
		internal Guid Copy(string newSiteUrl, bool hostHeaderAsSiteName, SPContentDatabase targetDb, SPDatabaseSnapshot snapShot)
		{
			return this.Copy(new SPSiteCopyParameters
			{
				NewSiteUrl = newSiteUrl,
				HostHeaderAsSiteName = hostHeaderAsSiteName,
				TargetDb = targetDb,
				Snapshot = snapShot
			});
		}

		// Token: 0x060051FD RID: 20989 RVA: 0x0027B7C4 File Offset: 0x002799C4
		internal Guid Copy(SPSiteCopyParameters param)
		{
			Guid value;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("SPSite Copy", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				if (this.RootWeb.CurrentUser == null)
				{
					if (!this.AdministratorOperationMode)
					{
						throw new UnauthorizedAccessException();
					}
				}
				else if (!this.RootWeb.CurrentUser.IsSiteAdmin)
				{
					throw new UnauthorizedAccessException();
				}
				string newSiteUrl = param.NewSiteUrl;
				Uri uri;
				string text;
				SPSiteCollection.ValidateSiteUrlEx(this.WebApplication, this.m_Zone, ref newSiteUrl, param.HostHeaderAsSiteName, out uri, out text);
				if (!param.CopyingFromSiteMaster)
				{
					bool flag = true;
					try
					{
						using (new SPSite(text))
						{
						}
					}
					catch (FileNotFoundException)
					{
						flag = false;
					}
					if (flag)
					{
						throw new InvalidOperationException("Site already exists.");
					}
				}
				if (param.TargetDb == null)
				{
					Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1622738U, ULSCat.msoulscat_WSS_Topology, "targetDb", typeof(ArgumentNullException));
				}
				SPDatabaseSnapshot spdatabaseSnapshot = param.Snapshot;
				bool flag2 = false;
				try
				{
					SPContentDatabase spcontentDatabase = this.ContentDatabase;
					if (spdatabaseSnapshot == null && !param.IgnoreSnapshot && this.ContentDatabase.Snapshots.IsSnapshotSupported)
					{
						spdatabaseSnapshot = this.ContentDatabase.Snapshots.CreateSnapshot();
						flag2 = true;
					}
					if (spdatabaseSnapshot != null)
					{
						spcontentDatabase = SPContentDatabase.CreateUnattachedContentDatabase(spdatabaseSnapshot.ConnectionString);
					}
					SPSiteCollectionCopier spsiteCollectionCopier = new SPSiteCollectionCopier(spcontentDatabase, param.TargetDb, this, param.CopyingFromSiteMaster);
					param.NewSiteId = new Guid?(spsiteCollectionCopier.Copy(uri, param, spdatabaseSnapshot == null));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5293899U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not copy SPSite {0}. {1}", new object[] { uri, ex });
					throw;
				}
				finally
				{
					if (spdatabaseSnapshot != null && flag2)
					{
						try
						{
							spdatabaseSnapshot.Delete();
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(5293900U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not delete SQL snapshot {0} due to SPSite copy exception. {1}", new object[] { spdatabaseSnapshot.Name, ex2 });
						}
					}
				}
				try
				{
					SPSiteCreationMonitor monitorRecursive = spmonitoredScope.GetMonitorRecursive<SPSiteCreationMonitor>();
					if (monitorRecursive != null)
					{
						SPExecutionTimeCounter monitor = spmonitoredScope.GetMonitor<SPExecutionTimeCounter>();
						SPSqlQueryCounter monitor2 = spmonitoredScope.GetMonitor<SPSqlQueryCounter>();
						monitorRecursive.SiteCopyTimeMs += ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1L));
						monitorRecursive.SiteCopySqlQueryCount += ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1L));
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(17184969U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception thrown while logging site copy usage: {0}", new object[] { ex3.ToString() });
				}
				if (!param.PreserveValidationKey)
				{
					try
					{
						using (SPSite spsite2 = new SPSite(param.NewSiteId.Value))
						{
							spsite2.UpdateValidationKey();
						}
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(24162576U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "UpdateValidationKey() failed on SPSite {0}. {1}", new object[]
						{
							param.NewSiteId.Value.ToString(),
							ex4
						});
					}
				}
				value = param.NewSiteId.Value;
			}
			return value;
		}

		// Token: 0x060051FE RID: 20990 RVA: 0x0027BBD0 File Offset: 0x00279DD0
		internal void Backup(string filename, bool overwrite, bool isADMode, bool isReadOnlyMode, bool hadWriteLock, bool bypassExtensionsVersionCheck = false)
		{
			this.Backup(filename, overwrite, isADMode, isReadOnlyMode, hadWriteLock, false, bypassExtensionsVersionCheck);
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x0027BBF0 File Offset: 0x00279DF0
		internal void Backup(string filename, bool overwrite, bool isADMode, bool isReadOnlyMode, bool hadWriteLock, bool keepABSId, bool bypassExtensionsVersionCheck = false)
		{
			using (new GrantSiteAdminInScope(this))
			{
				byte b = 0;
				if (isADMode)
				{
					b |= 1;
				}
				if (isReadOnlyMode)
				{
					b |= 4;
					if (hadWriteLock)
					{
						b |= 2;
					}
				}
				if (keepABSId)
				{
					b |= 8;
				}
				using (BinaryWriter binaryWriter = new BinaryWriter(global::System.IO.File.Open(filename, overwrite ? FileMode.Create : FileMode.CreateNew)))
				{
					binaryWriter.Write(this.ID.ToByteArray());
					binaryWriter.Write(this.RootWeb.ID.ToByteArray());
					binaryWriter.Write(this.ContentDatabase.SchemaVersion.ToString());
					binaryWriter.Write(this.ServerRelativeUrl);
					binaryWriter.Write(b);
					IEnumerable<SqlSchema> schemasIncludingExtensions = this.ContentDatabase.GetSchemasIncludingExtensions();
					SqlSchema sqlSchema = schemasIncludingExtensions.Single<SqlSchema>((SqlSchema schema) => schema is SPSqlSchema);
					SPSqlPartitionManager spsqlPartitionManager = new SPSqlPartitionManager(schemasIncludingExtensions, new SPLog("BACKUP"));
					spsqlPartitionManager.AddFilterPredicate(sqlSchema.Tables["DocStreams"], "0=1");
					spsqlPartitionManager.ReplaceSourceColumnValue(sqlSchema.Tables["AllSites"], sqlSchema.Tables["AllSites"].LookupPhysicalColumns("RbsCollectionId"), "0");
					spsqlPartitionManager.Serialize(this.ContentDatabase, this.PartitionKey, binaryWriter, bypassExtensionsVersionCheck);
					SPSiteStreamBackup.Backup(this.ContentDatabase, this.ID, keepABSId, binaryWriter);
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "FileName", filename },
					{
						"Overwrite",
						Convert.ToString(overwrite)
					},
					{
						"IsADMode",
						Convert.ToString(isADMode)
					},
					{
						"IsReadOnlyMode",
						Convert.ToString(isReadOnlyMode)
					},
					{
						"HadWriteLock",
						Convert.ToString(hadWriteLock)
					},
					{
						"KeepABSId",
						Convert.ToString(keepABSId)
					}
				};
				SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.BackupRestore.Backup", this.Url, dictionary);
			}
		}

		// Token: 0x06005200 RID: 20992 RVA: 0x0027BE28 File Offset: 0x0027A028
		internal void RestoreOLD(string filename, bool isADMode, out bool readOnlyMode, out bool hadWriteLock)
		{
			using (new SPMonitoredScope("SPSite RestoreOLD", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				readOnlyMode = (hadWriteLock = false);
				TransactionalSqlSession transactionalSqlSession = null;
				this.VerifyAttachState();
				bool administratorOperationMode = this.AdministratorOperationMode;
				this.AdministratorOperationMode = true;
				try
				{
					using (FileStream fileStream = global::System.IO.File.OpenRead(filename))
					{
						using (SeekableBinaryReader seekableBinaryReader = new SeekableBinaryReader(fileStream, Encoding.UTF8))
						{
							Guid guid = new Guid(seekableBinaryReader.ReadBytes(16));
							new Guid(seekableBinaryReader.ReadBytes(16));
							Version version = Version.Parse(seekableBinaryReader.ReadString());
							string text = seekableBinaryReader.ReadString();
							SPSite.BackupPropertyFlags backupPropertyFlags = (SPSite.BackupPropertyFlags)seekableBinaryReader.ReadByte();
							hadWriteLock = 0 != (byte)(backupPropertyFlags & SPSite.BackupPropertyFlags.WriteLock);
							readOnlyMode = 0 != (byte)(backupPropertyFlags & SPSite.BackupPropertyFlags.ReadOnlyMode);
							if (this.ContentDatabase.Farm.ServerDebugFlags.Contains(11))
							{
								if (version != this.ContentDatabase.SchemaVersion)
								{
									throw new SPException(string.Format(CultureInfo.InvariantCulture, "Schema version of backup {0} does not match current schema version {1}", new object[]
									{
										version,
										this.ContentDatabase.SchemaVersion
									}), -2130242200);
								}
							}
							else if (!this.ContentDatabase.IsValidSchemaForRestore(version))
							{
								throw new SPException(string.Format(CultureInfo.InvariantCulture, "Schema version of backup {0} does not match the current restore schema version range for database version {1}", new object[]
								{
									version,
									this.ContentDatabase.SchemaVersion
								}), -2130242200);
							}
							if (isADMode && (byte)(backupPropertyFlags & SPSite.BackupPropertyFlags.ADMode) == 0)
							{
								throw new SPException("Cannot restore backup without AD mode to current server with AD mode.", -2130239107);
							}
							IEnumerable<SqlSchema> schemasIncludingExtensions = this.ContentDatabase.GetSchemasIncludingExtensions();
							SPSqlPartitionManager spsqlPartitionManager = new SPSqlPartitionManager(schemasIncludingExtensions, new SPLog("BACKUP"));
							spsqlPartitionManager.SetupPartitionReplacementRule(this.ID, SqlPartitionType.SiteId);
							spsqlPartitionManager.ReplaceSourceColumnValue(this.ContentDatabase.Schema.UniqueSchemaName, "EventReceivers", "HostId", string.Format(CultureInfo.InvariantCulture, "CASE WHEN CAST({0} AS UNIQUEIDENTIFIER) = '{1}' THEN '{2}' ELSE CAST({3} AS UNIQUEIDENTIFIER) END", new object[] { "{0}", guid, this.ID, "{0}" }), true);
							transactionalSqlSession = this.ContentDatabase.CreateTransactionalSession();
							spsqlPartitionManager.Deserialize(transactionalSqlSession, this.ContentDatabase, seekableBinaryReader, false, false);
							SPSiteUserCustomAction.UpdateSiteCustomActionAfterSiteRestore(transactionalSqlSession, this.ID);
							transactionalSqlSession.Commit();
							SPSiteStreamBackup.Restore(this.ContentDatabase, this.ID, guid, seekableBinaryReader);
							this.LogChange(SPChangeCollection.SPChangeTypeSQL.Add, SPChangeCollection.SPChangeObjectType.Site);
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RenameSite(new Guid?(this.ID), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(text), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(this.ServerRelativeUrl), this.Url, new bool?(this.HostHeaderIsSiteName)))
							{
								this.SqlSession.ExecuteNonQuery(spsqlCommand);
								if (spsqlCommand.ReturnValue != 0)
								{
									throw new SPException(string.Format(CultureInfo.InvariantCulture, "Cannot rename old site {0} on restore", new object[] { text }), (int)SPWin32ErrorHelper.HresultFromWin32((uint)spsqlCommand.ReturnValue));
								}
							}
						}
					}
					new SPEmailMap().RefreshEmailEnabledListsForSite(this);
					this.EnsureUrlsAfterSiteCollectionRestore(true);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4023750U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not deserialize site from {0}. {1}", new object[] { filename, ex }));
					if (transactionalSqlSession != null)
					{
						transactionalSqlSession.Rollback();
					}
					try
					{
						this.Delete();
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(3700821U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not delete site after restore failed. {0}", new object[] { ex2 }));
					}
					throw;
				}
				finally
				{
					this.AdministratorOperationMode = administratorOperationMode;
					if (transactionalSqlSession != null)
					{
						transactionalSqlSession.Dispose();
					}
				}
				if (this.m_bitField == (SPSite.BitField)4294967295U)
				{
					this.m_bitField = (SPSite.BitField)this.Request.GetSiteFlags(this.DefaultPageUrl);
				}
				if ((this.m_bitField & SPSite.BitField.tenantAdministrationSite) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled) && this.SiteSubscription != null)
				{
					SPTenantAdmin.SetTenantAdministrationSiteId(this.SiteSubscription, this.SiteId);
				}
			}
		}

		// Token: 0x06005201 RID: 20993 RVA: 0x0027C2D0 File Offset: 0x0027A4D0
		internal static void RestoreAsDeleted(string filename, SPContentDatabase database, Guid newSiteId, string newServerRelativeUrl, string newFullUrl, bool newHostHeaderIsSiteName, bool isADMode, out bool readOnlyMode, out bool hadWriteLock, bool bypassExtensionsVersionCheck = false, bool useBulkCopy = false)
		{
			ULS.SendTraceTag(23369571U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Entering [SPSite.RestoreAsDeleted]. SiteId {0}, Url: {1}", new object[] { newSiteId, newFullUrl });
			if (SPKillSwitch.IsActivated(SPSite.SpSiteRestoreUseBulkCopyEnabledKillSwitch, "11/10/2017", "SpSiteRestoreUseBulkCopyEnabledKillSwitch"))
			{
				useBulkCopy = false;
			}
			readOnlyMode = (hadWriteLock = false);
			try
			{
				using (FileStream fileStream = global::System.IO.File.OpenRead(filename))
				{
					using (SeekableBinaryReader seekableBinaryReader = new SeekableBinaryReader(fileStream, Encoding.UTF8))
					{
						Guid guid = new Guid(seekableBinaryReader.ReadBytes(16));
						new Guid(seekableBinaryReader.ReadBytes(16));
						Version version = Version.Parse(seekableBinaryReader.ReadString());
						string text = seekableBinaryReader.ReadString();
						SPSite.BackupPropertyFlags backupPropertyFlags = (SPSite.BackupPropertyFlags)seekableBinaryReader.ReadByte();
						hadWriteLock = 0 != (byte)(backupPropertyFlags & SPSite.BackupPropertyFlags.WriteLock);
						readOnlyMode = 0 != (byte)(backupPropertyFlags & SPSite.BackupPropertyFlags.ReadOnlyMode);
						bool flag = 0 != (byte)(backupPropertyFlags & SPSite.BackupPropertyFlags.KeepABSId);
						if (flag && newSiteId != guid)
						{
							throw new SPException("When the backup file is taken, it use the UseABSDocStreamInfo flag, that only support restore with PreserveSiteID.", -2130242200);
						}
						if (useBulkCopy && !flag)
						{
							throw new SPException("When use BulkCopy mode, only support restore with UseABSDocStreamInfo & PreserveSiteID.");
						}
						if (database.Farm.ServerDebugFlags.Contains(11))
						{
							ULS.SendTraceTag(23369600U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Server Debug Flag [StrictSiteRestoreVersionCheck] is true in farm {0}.", new object[] { database.Farm.Id });
							if (version != database.SchemaVersion)
							{
								throw new SPException(string.Format(CultureInfo.InvariantCulture, "Schema version of backup {0} does not match current schema version {1}", new object[] { version, database.SchemaVersion }), -2130242200);
							}
						}
						else if (!database.IsValidSchemaForRestore(version))
						{
							throw new SPException(string.Format(CultureInfo.InvariantCulture, "Schema version of backup {0} does not match the current restore schema version range for database version {1}", new object[] { version, database.SchemaVersion }), -2130242200);
						}
						if (isADMode && (byte)(backupPropertyFlags & SPSite.BackupPropertyFlags.ADMode) == 0)
						{
							throw new SPException("Cannot restore backup without AD mode to current server with AD mode.", -2130239107);
						}
						IEnumerable<SqlSchema> schemasIncludingExtensions = database.GetSchemasIncludingExtensions();
						SPSqlPartitionManager spsqlPartitionManager = new SPSqlPartitionManager(schemasIncludingExtensions, new SPLog("BACKUP"));
						if (!useBulkCopy)
						{
							spsqlPartitionManager.SetupPartitionReplacementRule(newSiteId, SqlPartitionType.SiteId);
						}
						spsqlPartitionManager.ReplaceSourceColumnValue(database.Schema.UniqueSchemaName, "AllSites", "Deleted", "1", false);
						if (!useBulkCopy)
						{
							spsqlPartitionManager.ReplaceSourceColumnValue(database.Schema.UniqueSchemaName, "AllSites", "DateRowAdded", "GETUTCDATE()", false);
							spsqlPartitionManager.ReplaceSourceColumnValue(database.Schema.UniqueSchemaName, "EventReceivers", "HostId", string.Format(CultureInfo.InvariantCulture, "CASE WHEN CAST({0} AS UNIQUEIDENTIFIER) = '{1}' THEN '{2}' ELSE CAST({3} AS UNIQUEIDENTIFIER) END", new object[] { "{0}", guid, newSiteId, "{0}" }), true);
						}
						else
						{
							spsqlPartitionManager.ReplaceSourceColumnValue(database.Schema.UniqueSchemaName, "AllSites", "DateRowAdded", DateTime.UtcNow.ToString(), false);
						}
						spsqlPartitionManager.Deserialize(database.SqlSession, database, seekableBinaryReader, bypassExtensionsVersionCheck, useBulkCopy);
						SPSiteUserCustomAction.UpdateSiteCustomActionAfterSiteRestore(database.SqlSession, newSiteId);
						SPSiteStreamBackup.Restore(database, newSiteId, guid, seekableBinaryReader, database.SqlSession, useBulkCopy);
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RenameSite(new Guid?(newSiteId), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(text), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(newServerRelativeUrl), newFullUrl, new bool?(newHostHeaderIsSiteName)))
						{
							database.SqlSession.ExecuteNonQuery(spsqlCommand);
							if (spsqlCommand.ReturnValue != 0)
							{
								throw new SPException(string.Format(CultureInfo.InvariantCulture, "Cannot rename old site {0} to {1} on restore", new object[] { text, newServerRelativeUrl }), (int)SPWin32ErrorHelper.HresultFromWin32((uint)spsqlCommand.ReturnValue));
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5293901U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not deserialize site from {0}. {1}", new object[] { filename, ex }));
				throw;
			}
		}

		// Token: 0x06005202 RID: 20994 RVA: 0x0027C724 File Offset: 0x0027A924
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} Url={1}", new object[]
			{
				base.GetType().Name,
				this.Url
			});
		}

		// Token: 0x06005203 RID: 20995 RVA: 0x0027C760 File Offset: 0x0027A960
		public void Close()
		{
			SPEventManager.WaitForPostEvents();
			if (this.m_openedWebs != null)
			{
				SPWeakObjectHandleList<SPWeb> spweakObjectHandleList = new SPWeakObjectHandleList<SPWeb>(this.m_openedWebs);
				foreach (SPWeb spweb in spweakObjectHandleList)
				{
					spweb.Close();
				}
				spweakObjectHandleList.Dispose();
				this.m_openedWebs.Dispose();
			}
			this.ResetRootWebOnDispose();
			SPRequestContext.UnregisterSite(this);
			this.InvalidateSite();
		}

		// Token: 0x06005204 RID: 20996 RVA: 0x0027C7E4 File Offset: 0x0027A9E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x06005205 RID: 20997 RVA: 0x0027C7EC File Offset: 0x0027A9EC
		private void InvalidateSite()
		{
			if (this.m_Request != null)
			{
				this.m_Request.Dispose();
				this.m_Request = null;
			}
		}

		// Token: 0x06005206 RID: 20998 RVA: 0x0027C808 File Offset: 0x0027AA08
		[ClientCallableMethod]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Invalidate()
		{
			this.UpgradeManager.Invalidate(this);
			this.m_bInited = false;
			this.m_bLifeCyclePropertiesInited = false;
			this.m_bDWInited = false;
			this.m_strComplianceAttribute = null;
			this.m_SchemaVersion = null;
			this.m_UpgradeVersionsCache = null;
			this.m_CanUpgrade = null;
			this.m_NeedsUpgrade = null;
			this.m_bIsSiteKeyEnabled = null;
			this.ClearFeatures();
			this.Close();
		}

		// Token: 0x06005207 RID: 20999 RVA: 0x0027C87B File Offset: 0x0027AA7B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool InvalidateCacheEntry(Uri uri, Guid siteId)
		{
			return SPSiteCache.InvalidateCacheEntry(uri, siteId);
		}

		// Token: 0x06005208 RID: 21000 RVA: 0x0027C884 File Offset: 0x0027AA84
		internal static string GetHostHeaderLookupKey(Uri uri, SPFarm farm)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			StringBuilder stringBuilder = new StringBuilder(uri.Host);
			if (!uri.IsDefaultPort)
			{
				stringBuilder.AppendFormat(NumberFormatInfo.InvariantInfo, ":{0}", new object[] { uri.Port });
			}
			SPWebService value = farm.Services.GetValue<SPWebService>();
			if (value == null)
			{
				throw new InvalidOperationException("Default web service is null");
			}
			string text = value.HostHeaderPrefixes.FindSiteRoot(SPHttpUtility.UrlPathDecode(uri.AbsolutePath, false));
			if (!string.IsNullOrEmpty(text) && string.Compare(text, "/", StringComparison.OrdinalIgnoreCase) != 0)
			{
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005209 RID: 21001 RVA: 0x0027C950 File Offset: 0x0027AB50
		private static Uri GetHostHeaderUrlFromLookupKey(string scheme, string hostHeaderLookupKey)
		{
			return new Uri(scheme + "://" + hostHeaderLookupKey);
		}

		// Token: 0x0600520A RID: 21002 RVA: 0x0027C964 File Offset: 0x0027AB64
		private static string GetHostHeaderRelativeUrlFromLookupKey(string hostHeaderLookupKey)
		{
			Uri hostHeaderUrlFromLookupKey = SPSite.GetHostHeaderUrlFromLookupKey(Uri.UriSchemeHttp, hostHeaderLookupKey);
			return SPHttpUtility.UrlPathDecode(hostHeaderUrlFromLookupKey.AbsolutePath, false);
		}

		// Token: 0x0600520B RID: 21003 RVA: 0x0027C98C File Offset: 0x0027AB8C
		private bool MigrateUser(string oldLogin, byte[] oldSid, string newLogin, byte[] newSid, bool throwException, out bool retry)
		{
			this.VerifyAttachState();
			bool flag = false;
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			retry = false;
			SPDomainGroupCacheThrottle.LogIfMigrationThrottleQuotaExceeded();
			try
			{
				flag = this.Request.MigrateUserAccount(this.RootWeb.Url, oldLogin, ref oldSid, newLogin, ref newSid);
			}
			catch (SPException ex)
			{
				COMException ex2 = ex.InnerException as COMException;
				if (ex2 != null && ex2.ErrorCode == -2147023893)
				{
					retry = true;
				}
				if (throwException)
				{
					throw;
				}
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
			if (flag)
			{
				SPDomainGroupCacheThrottle.ChargeMigrationQuota();
			}
			return flag;
		}

		// Token: 0x0600520C RID: 21004 RVA: 0x0027CA30 File Offset: 0x0027AC30
		internal bool MigrateUser(string oldLogin, byte[] oldSid, string newLogin, byte[] newSid)
		{
			bool flag = false;
			bool flag2 = this.MigrateUser(oldLogin, oldSid, newLogin, newSid, false, out flag);
			if (!flag2 && flag)
			{
				ULS.SendTraceTag(2491344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrying the migration of '{0}' to '{1}'.", new object[] { oldLogin, newLogin });
				flag2 = this.MigrateUser(oldLogin, oldSid, newLogin, newSid, true, out flag);
			}
			return flag2;
		}

		// Token: 0x0600520D RID: 21005 RVA: 0x0027CA8C File Offset: 0x0027AC8C
		[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
		internal static bool Exists(string url)
		{
			Uri uri = new Uri(url);
			return SPSite.Exists(uri);
		}

		// Token: 0x0600520E RID: 21006 RVA: 0x0027CAA6 File Offset: 0x0027ACA6
		public static bool Exists(Uri uri)
		{
			return SPSite.Exists(uri, false);
		}

		// Token: 0x0600520F RID: 21007 RVA: 0x0027CAAF File Offset: 0x0027ACAF
		public static bool Exists(Uri uri, bool checkContentDb)
		{
			return SPSite.Exists(uri, checkContentDb, true);
		}

		// Token: 0x06005210 RID: 21008 RVA: 0x0027CABC File Offset: 0x0027ACBC
		internal static bool Exists(Uri uri, bool checkContentDb, bool exactMatch)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			SPSite spsite = null;
			try
			{
				spsite = new SPSite(uri.OriginalString);
				if (checkContentDb)
				{
					SPSite.BitField flags = spsite.Flags;
				}
			}
			catch (FileNotFoundException)
			{
				if (spsite != null)
				{
					spsite.Dispose();
					spsite = null;
				}
			}
			catch (DirectoryNotFoundException)
			{
				if (spsite != null)
				{
					spsite.Dispose();
					spsite = null;
				}
			}
			catch (SPException ex)
			{
				if (spsite != null)
				{
					spsite.Dispose();
					spsite = null;
				}
				if (ex.ErrorCode == -2130575247)
				{
					return true;
				}
				throw;
			}
			if (spsite == null)
			{
				return false;
			}
			string serverRelativeUrl = spsite.ServerRelativeUrl;
			spsite.Close();
			if (exactMatch)
			{
				string text = uri.LocalPath;
				if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase) && text.Length != 1)
				{
					text = text.Substring(0, text.Length - 1);
				}
				return Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, serverRelativeUrl);
			}
			return true;
		}

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06005211 RID: 21009 RVA: 0x0027CBAC File Offset: 0x0027ADAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPBasePermissions ApplicationRightsMask
		{
			get
			{
				return this.WebApplication.RightsMask;
			}
		}

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06005212 RID: 21010 RVA: 0x0027CBB9 File Offset: 0x0027ADB9
		internal byte[] ImpersonatedUserToken
		{
			get
			{
				return this.m_UserToken;
			}
		}

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x06005213 RID: 21011 RVA: 0x0027CBC1 File Offset: 0x0027ADC1
		internal string UserFullLoginName
		{
			get
			{
				return this.m_UserName;
			}
		}

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x06005214 RID: 21012 RVA: 0x0027CBC9 File Offset: 0x0027ADC9
		internal SPAppPrincipalToken AppPrincipalToken
		{
			get
			{
				return this.m_appPrincipalToken;
			}
		}

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x06005215 RID: 21013 RVA: 0x0027CBD1 File Offset: 0x0027ADD1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool HasAppPrincipalContext
		{
			get
			{
				return this.m_appPrincipalToken != null;
			}
		}

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x06005216 RID: 21014 RVA: 0x0027CBDF File Offset: 0x0027ADDF
		[ClientCallable(Name = "Id")]
		public Guid ID
		{
			get
			{
				return this.m_gSiteId;
			}
		}

		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x06005217 RID: 21015 RVA: 0x0027CBE8 File Offset: 0x0027ADE8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPUser SystemAccount
		{
			get
			{
				this.InitSite();
				SPUser spuser = this.RootWeb.SiteUsers.GetByIDNoThrow(1073741823);
				if (spuser == null)
				{
					this.Request.EnsureSystemAccount(this.DefaultPageUrl, this.RootWeb.Language);
					spuser = this.RootWeb.SiteUsers.GetByIDNoThrow(1073741823);
				}
				return spuser;
			}
		}

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x06005218 RID: 21016 RVA: 0x0027CC47 File Offset: 0x0027AE47
		// (set) Token: 0x06005219 RID: 21017 RVA: 0x0027CC50 File Offset: 0x0027AE50
		[ClientCallable]
		public SPUser Owner
		{
			get
			{
				return this.GetOwner(false);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.SetOwner(value, false);
			}
		}

		// Token: 0x0600521A RID: 21018 RVA: 0x0027CC5C File Offset: 0x0027AE5C
		internal void SetOwner(SPUser value, bool isAdminChangeOnly = false)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			SPUserUpdateFlags spuserUpdateFlags = (isAdminChangeOnly ? SPUserUpdateFlags.IgnoreRegionalSetting : SPUserUpdateFlags.None);
			this.InitSite();
			SPUser spuser = null;
			try
			{
				spuser = this.Owner;
			}
			catch (SPException)
			{
			}
			if (value == null || value.ParentWeb == null || value.ParentWeb.Site == null || value.ParentWeb.Site.ID != this.ID)
			{
				throw new ArgumentException(SPResource.GetString("UserNotInSite", new object[] { this.Url }));
			}
			if (spuser != null && spuser.ID == value.ID)
			{
				return;
			}
			value.IsSiteAdmin = true;
			value.Update(spuserUpdateFlags);
			this.m_OwnerID = value.ID;
			this.SaveProps();
			if (spuser != null && spuser.ID != this.m_nSecondaryContactID)
			{
				spuser.IsSiteAdmin = false;
				spuser.Update(spuserUpdateFlags);
			}
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x0027CD4C File Offset: 0x0027AF4C
		internal SPUser GetOwner(bool bNoAdminCheck)
		{
			this.InitSite();
			if (this.RootWeb.CurrentUser == null)
			{
				if (!this.AdministratorOperationMode)
				{
					throw new UnauthorizedAccessException();
				}
			}
			else
			{
				if (this.RootWeb.WebTemplateId == 21 || this.RootWeb.WebTemplateId == 64)
				{
					bNoAdminCheck = true;
					ULS.SendTraceTag(24150672U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Get Site.Owner for ODB/GroupWeb doesn't require additional permission.");
				}
				else
				{
					ULS.SendTraceTag(24150673U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Get Site.Owner for other site templates needs siteAudit check.");
				}
				if (!bNoAdminCheck && !this.RootWeb.CurrentUser.IsSiteAuditor && !this.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
				{
					throw new UnauthorizedAccessException();
				}
			}
			return this.RootWeb.SiteUsers.GetByID(this.m_OwnerID);
		}

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x0600521C RID: 21020 RVA: 0x0027CE10 File Offset: 0x0027B010
		public string OwnerLoginName
		{
			get
			{
				return this.Owner.LoginName;
			}
		}

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x0600521D RID: 21021 RVA: 0x0027CE20 File Offset: 0x0027B020
		// (set) Token: 0x0600521E RID: 21022 RVA: 0x0027CE99 File Offset: 0x0027B099
		[ClientCallable]
		public SPUser SecondaryContact
		{
			get
			{
				this.InitSite();
				if (this.RootWeb.CurrentUser == null)
				{
					if (!this.AdministratorOperationMode)
					{
						throw new UnauthorizedAccessException();
					}
				}
				else if (!this.RootWeb.CurrentUser.IsSiteAuditor && !this.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
				{
					throw new UnauthorizedAccessException();
				}
				if (this.m_nSecondaryContactID == 0)
				{
					return null;
				}
				return this.RootWeb.SiteUsers.GetByID(this.m_nSecondaryContactID);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.SetSecondaryContact(value, false);
			}
		}

		// Token: 0x0600521F RID: 21023 RVA: 0x0027CEA4 File Offset: 0x0027B0A4
		internal void SetSecondaryContact(SPUser value, bool isAdminChangeOnly = false)
		{
			SPUserUpdateFlags spuserUpdateFlags = (isAdminChangeOnly ? SPUserUpdateFlags.IgnoreRegionalSetting : SPUserUpdateFlags.None);
			this.InitSite();
			SPUser spuser = null;
			try
			{
				spuser = this.SecondaryContact;
			}
			catch (SPException)
			{
			}
			if (spuser != null && value != null && spuser.ID == value.ID)
			{
				return;
			}
			if (value == null)
			{
				this.m_nSecondaryContactID = 0;
			}
			else
			{
				if (value.ParentWeb == null || value.ParentWeb.Site == null || value.ParentWeb.Site.ID != this.ID)
				{
					throw new ArgumentException(SPResource.GetString("UserNotInSite", new object[] { this.Url }));
				}
				value.IsSiteAdmin = true;
				value.Update(spuserUpdateFlags);
				this.m_nSecondaryContactID = value.ID;
			}
			this.SaveProps();
			if (spuser != null && spuser.ID != this.m_OwnerID)
			{
				spuser.IsSiteAdmin = false;
				spuser.Update(spuserUpdateFlags);
			}
		}

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06005220 RID: 21024 RVA: 0x0027CF94 File Offset: 0x0027B194
		[Obsolete("Use SPWebApplication.RightsMask instead")]
		public SPRights GlobalPermMask
		{
			get
			{
				return (SPRights)this.WebApplication.RightsMask;
			}
		}

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06005221 RID: 21025 RVA: 0x0027CFA2 File Offset: 0x0027B1A2
		// (set) Token: 0x06005222 RID: 21026 RVA: 0x0027CFBC File Offset: 0x0027B1BC
		public string FileNotFoundUrl
		{
			get
			{
				return this.RootWeb.Properties["vti_filenotfoundpage"];
			}
			set
			{
				ULS.SendTraceTag(2123101U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Changing FileNotFoundUrl for Site:{0}, to value:{1}.", new object[] { this.ID, value });
				if (!string.IsNullOrEmpty(value))
				{
					value = value.TrimStart(new char[0]);
					if (!value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						throw new FormatException(SPResource.GetString(CultureInfo.CurrentCulture, "FileNotFound_InvalidFileNotFoundUrl", new object[0]));
					}
				}
				this.RootWeb.Properties["vti_filenotfoundpage"] = value;
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06005223 RID: 21027 RVA: 0x0027D07A File Offset: 0x0027B27A
		public bool IISAllowsAnonymous
		{
			get
			{
				return this.IisSettings.AllowAnonymous;
			}
		}

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06005224 RID: 21028 RVA: 0x0027D087 File Offset: 0x0027B287
		public string Protocol
		{
			get
			{
				return this.m_OriginalUri.Scheme + ":";
			}
		}

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06005225 RID: 21029 RVA: 0x0027D09E File Offset: 0x0027B29E
		public bool HostHeaderIsSiteName
		{
			get
			{
				return this.m_HostHeaderIsSiteName;
			}
		}

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x06005226 RID: 21030 RVA: 0x0027D0A6 File Offset: 0x0027B2A6
		internal string AppHostHeaderRedirectDomain
		{
			get
			{
				return this.m_AppHostHeaderRedirectDomain;
			}
		}

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x06005227 RID: 21031 RVA: 0x0027D0AE File Offset: 0x0027B2AE
		public string HostName
		{
			get
			{
				return this.m_OriginalUri.Host;
			}
		}

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x06005228 RID: 21032 RVA: 0x0027D0BB File Offset: 0x0027B2BB
		public int Port
		{
			get
			{
				return this.m_OriginalUri.Port;
			}
		}

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06005229 RID: 21033 RVA: 0x0027D0C8 File Offset: 0x0027B2C8
		[ClientCallable]
		public string ServerRelativeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.m_strServerRelativeUrl);
			}
		}

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x0600522A RID: 21034 RVA: 0x0027D0D5 File Offset: 0x0027B2D5
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public SPResourcePath ServerRelativePath
		{
			get
			{
				return this.m_strServerRelativeUrl;
			}
		}

		// Token: 0x170016E8 RID: 5864
		// (set) Token: 0x0600522B RID: 21035 RVA: 0x0027D0DD File Offset: 0x0027B2DD
		internal SPResourcePath ServerRelativeUrlInternal
		{
			set
			{
				this.m_strServerRelativeUrl = value;
			}
		}

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x0600522C RID: 21036 RVA: 0x0027D0E6 File Offset: 0x0027B2E6
		[Obsolete("This method is replaced by SPAlternateUrlCollection.GetRedirectUrl")]
		public Uri UpgradeRedirectUri
		{
			get
			{
				return this.m_OriginalUri;
			}
		}

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x0600522E RID: 21038 RVA: 0x0027D0F7 File Offset: 0x0027B2F7
		// (set) Token: 0x0600522D RID: 21037 RVA: 0x0027D0EE File Offset: 0x0027B2EE
		internal Guid SiteId
		{
			get
			{
				return this.m_gSiteId;
			}
			set
			{
				this.m_gSiteId = value;
			}
		}

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x0600522F RID: 21039 RVA: 0x0027D0FF File Offset: 0x0027B2FF
		internal string DefaultPageUrl
		{
			get
			{
				return this.m_OriginalUri.ToString();
			}
		}

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x06005230 RID: 21040 RVA: 0x0027D10C File Offset: 0x0027B30C
		private SPResourcePath DefaultPageUrlPath
		{
			get
			{
				string leftPart = this.m_OriginalUri.GetLeftPart(UriPartial.Path);
				string text = SPHttpUtility.UrlPathDecode(leftPart, true);
				return SPResourcePath.FromDecodedUrl(text);
			}
		}

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x06005231 RID: 21041 RVA: 0x0027D134 File Offset: 0x0027B334
		public SPUrlZone Zone
		{
			get
			{
				return this.m_Zone;
			}
		}

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06005232 RID: 21042 RVA: 0x0027D13C File Offset: 0x0027B33C
		[ClientCallable]
		public string Url
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(this.ServerUrl, 512);
				if (this.ServerRelativeUrl != "/")
				{
					stringBuilder.Append(this.ServerRelativeUrl);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x06005233 RID: 21043 RVA: 0x0027D17F File Offset: 0x0027B37F
		[ClientCallable(Name = "ResourcePath", IsBeta = true)]
		public SPResourcePath Path
		{
			get
			{
				return this.MakeFullUrl(this.ServerRelativePath);
			}
		}

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x06005234 RID: 21044 RVA: 0x0027D18D File Offset: 0x0027B38D
		[ClientCallable]
		public Uri PrimaryUri
		{
			get
			{
				return this.m_PrimaryUri;
			}
		}

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06005235 RID: 21045 RVA: 0x0027D195 File Offset: 0x0027B395
		public bool UserCodeEnabled
		{
			get
			{
				if (this.m_bIsUserCodeEnabled == null)
				{
					this.RootWeb.CheckPermissions(SPBasePermissions.ManageLists);
					this.InitIsUserCodeEnabled();
				}
				return this.m_bIsUserCodeEnabled.Value;
			}
		}

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06005236 RID: 21046 RVA: 0x0027D1C8 File Offset: 0x0027B3C8
		internal string ServerUrl
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(this.Protocol, 512);
				stringBuilder.Append("//");
				stringBuilder.Append(this.HostName);
				if ((Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Protocol, "http:") && this.Port != 80) || (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Protocol, "https:") && this.Port != 443))
				{
					stringBuilder.Append(":");
					stringBuilder.Append(this.Port);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06005237 RID: 21047 RVA: 0x0027D259 File Offset: 0x0027B459
		// (set) Token: 0x06005238 RID: 21048 RVA: 0x0027D261 File Offset: 0x0027B461
		internal bool AllowRenameIgnoreLockState
		{
			get
			{
				return this.m_AllowRenameIgnoreLockState;
			}
			set
			{
				this.EnsureFarmAdmin();
				this.m_AllowRenameIgnoreLockState = value;
			}
		}

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06005239 RID: 21049 RVA: 0x0027D270 File Offset: 0x0027B470
		public bool Impersonating
		{
			get
			{
				return this.m_bImpersonating;
			}
		}

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x0600523A RID: 21050 RVA: 0x0027D278 File Offset: 0x0027B478
		internal bool IgnoreTokenTimeout
		{
			get
			{
				return !this.m_bImpersonating || new SPUserToken(this.m_UserToken).IsSystemAccount;
			}
		}

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x0600523B RID: 21051 RVA: 0x0027D294 File Offset: 0x0027B494
		internal bool AsAnonymous
		{
			get
			{
				return this.m_bAsAnonymous;
			}
		}

		// Token: 0x0600523C RID: 21052 RVA: 0x0027D29C File Offset: 0x0027B49C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void BypassUseRemoteApis()
		{
			this.Request.BypassUseRemoteApis(true);
		}

		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x0600523D RID: 21053 RVA: 0x0027D2AA File Offset: 0x0027B4AA
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPAudit Audit
		{
			get
			{
				if (this.m_Audit == null)
				{
					this.m_Audit = new SPAudit(this.RootWeb, this.ServerRelativeUrl, SPAuditItemType.Site, this);
				}
				return this.m_Audit;
			}
		}

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x0600523E RID: 21054 RVA: 0x0027D2D3 File Offset: 0x0027B4D3
		internal bool ActualTrimAuditLogFlag
		{
			get
			{
				return (this.Flags & SPSite.BitField.trimAuditLog) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
		}

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x0600523F RID: 21055 RVA: 0x0027D2E4 File Offset: 0x0027B4E4
		// (set) Token: 0x06005240 RID: 21056 RVA: 0x0027D303 File Offset: 0x0027B503
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool TrimAuditLog
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition) || (this.Flags & SPSite.BitField.trimAuditLog) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
			set
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition) && !value)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.SaveFlags(value ? SPSite.BitField.trimAuditLog : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), SPSite.BitField.trimAuditLog, false);
			}
		}

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06005241 RID: 21057 RVA: 0x0027D336 File Offset: 0x0027B536
		// (set) Token: 0x06005242 RID: 21058 RVA: 0x0027D35B File Offset: 0x0027B55B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string AuditLogTrimmingCallout
		{
			get
			{
				if (!this.TrimAuditLog)
				{
					return string.Empty;
				}
				return this.RootWeb.Properties["_AuditLogTrimmingCallout"];
			}
			set
			{
				this.RootWeb.Properties["_AuditLogTrimmingCallout"] = value;
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06005243 RID: 21059 RVA: 0x0027D384 File Offset: 0x0027B584
		// (set) Token: 0x06005244 RID: 21060 RVA: 0x0027D40C File Offset: 0x0027B60C
		[ClientCallable]
		public int AuditLogTrimmingRetention
		{
			get
			{
				if (this.TrimAuditLog)
				{
					string text = string.Empty;
					if (this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
					{
						text = this.RootWeb.Properties["_AuditLogTrimmingRetention"];
					}
					bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition);
					int num;
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
					{
						if (flag && (num > SPConstants.MaxAuditLogRetentionInDays || num <= 0))
						{
							return SPConstants.MaxAuditLogRetentionInDays;
						}
						return num;
					}
					else if (flag)
					{
						return SPConstants.MaxAuditLogRetentionInDays;
					}
				}
				return 0;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition) && value > SPConstants.MaxAuditLogRetentionInDays)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.RootWeb.Properties["_AuditLogTrimmingRetention"] = value.ToString(CultureInfo.InvariantCulture);
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x06005245 RID: 21061 RVA: 0x0027D478 File Offset: 0x0027B678
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
		internal void RestUpdate()
		{
		}

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06005246 RID: 21062 RVA: 0x0027D47A File Offset: 0x0027B67A
		// (set) Token: 0x06005247 RID: 21063 RVA: 0x0027D4B8 File Offset: 0x0027B6B8
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public ScriptSafeExternalEmbedding AllowExternalEmbeddingWrapper
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPSite.SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
				{
					throw new SPExperimentalFeatureException();
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
				{
					throw new UnauthorizedAccessException();
				}
				return this.AllowExternalEmbedding;
			}
			set
			{
				if (SPKillSwitch.IsActivated(SPSite.SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
				{
					throw new SPExperimentalFeatureException();
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
				{
					throw new UnauthorizedAccessException();
				}
				if (!Enum.IsDefined(typeof(ScriptSafeExternalEmbedding), value))
				{
					throw new ArgumentException("value");
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					this.AllowExternalEmbedding = value;
				}
			}
		}

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x06005248 RID: 21064 RVA: 0x0027D54C File Offset: 0x0027B74C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPScriptSafeDomainsCollection ScriptSafeDomains
		{
			get
			{
				if (this.m_scriptSafeDomains == null)
				{
					this.m_scriptSafeDomains = new SPScriptSafeDomainsCollection(this, ScriptSafeRecordTypes.ExternalDomain);
				}
				return this.m_scriptSafeDomains;
			}
		}

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x06005249 RID: 21065 RVA: 0x0027D569 File Offset: 0x0027B769
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPScriptSafeDomainsCollection CustomScriptSafeDomains
		{
			get
			{
				if (this.m_customizedScriptSafeDomains == null)
				{
					this.m_customizedScriptSafeDomains = new SPScriptSafeDomainsCollection(this, ScriptSafeRecordTypes.CustomizedExternalDomain);
				}
				return this.m_customizedScriptSafeDomains;
			}
		}

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x0600524A RID: 21066 RVA: 0x0027D586 File Offset: 0x0027B786
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPScriptSafePagesCollection ScriptSafePages
		{
			get
			{
				if (this.m_scriptSafePages == null)
				{
					this.m_scriptSafePages = new SPScriptSafePagesCollection(this);
				}
				return this.m_scriptSafePages;
			}
		}

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x0600524B RID: 21067 RVA: 0x0027D5A2 File Offset: 0x0027B7A2
		// (set) Token: 0x0600524C RID: 21068 RVA: 0x0027D5C5 File Offset: 0x0027B7C5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public ScriptSafeExternalEmbedding AllowExternalEmbedding
		{
			get
			{
				if (!this.m_scriptSafeExternalEmbeddingLoaded)
				{
					this.m_scriptSafeExternalEmbedding = ScriptSafeLoader.GetExternalEmbedding(this);
					this.m_scriptSafeExternalEmbeddingLoaded = true;
				}
				return this.m_scriptSafeExternalEmbedding;
			}
			set
			{
				if (!this.RootWeb.CurrentUser.IsSiteAdmin || !this.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
				{
					throw new UnauthorizedAccessException();
				}
				ScriptSafeLoader.SetExternalEmbedding(this, value);
				this.m_scriptSafeExternalEmbedding = value;
			}
		}

		// Token: 0x0600524D RID: 21069 RVA: 0x0027D600 File Offset: 0x0027B800
		public bool IsScriptSafe(string uri)
		{
			return this.IsScriptSafeImpl(uri, false, this.getSPWebForScriptSafeCheck());
		}

		// Token: 0x0600524E RID: 21070 RVA: 0x0027D610 File Offset: 0x0027B810
		public bool IsScriptSafeUsingCustomizedDomain(string uri)
		{
			return this.IsScriptSafeImpl(uri, true, this.getSPWebForScriptSafeCheck());
		}

		// Token: 0x0600524F RID: 21071 RVA: 0x0027D620 File Offset: 0x0027B820
		private SPWeb getSPWebForScriptSafeCheck()
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				return this.RootWeb;
			}
			return SPContext.Current.Web;
		}

		// Token: 0x06005250 RID: 21072 RVA: 0x0027D648 File Offset: 0x0027B848
		private bool IsScriptSafeImpl(string uri, bool forceUseCustomizedExternalDomain, SPWeb checkACPWeb)
		{
			if (string.IsNullOrEmpty(uri))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidUrl", new object[0]), "uri");
			}
			Uri uri2;
			if (!Uri.TryCreate(uri, UriKind.RelativeOrAbsolute, out uri2))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidUrl", new object[0]), "uri");
			}
			Uri uri3 = new Uri(this.Url);
			if (!uri2.IsAbsoluteUri && !Uri.TryCreate(uri3, uri2, out uri2))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidUrl", new object[0]), "uri");
			}
			string host = uri2.Host;
			string host2 = uri3.Host;
			bool flag = host2.Equals(host) || this.HostName.Equals(host);
			if (!flag && !this.HostHeaderIsSiteName)
			{
				SPAlternateUrlCollection alternateUrls = this.WebApplication.AlternateUrls;
				for (int i = 0; i < alternateUrls.Count; i++)
				{
					if (alternateUrls[i].Uri.Host.Equals(host))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				return true;
			}
			if (flag)
			{
				uri = SPScriptSafePagesCollection.NormalizeAbsoluteUri(uri2, null);
				int num = 1;
				int num2 = 4;
				int num3 = 5;
				if (num > 1)
				{
					num2 = 0;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "[1-{0}][{1}-{2}]", new object[] { num, num2, num3 });
				foreach (object obj in this.ScriptSafePages)
				{
					string text2 = (string)obj;
					Regex regex = new Regex(string.Format(CultureInfo.InvariantCulture, "/_layouts/({0}/)?{1}$", new object[]
					{
						text,
						Regex.Escape(text2)
					}), RegexOptions.IgnoreCase);
					if (regex.IsMatch(uri))
					{
						return true;
					}
				}
				ULS.SendTraceTag(7995846U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Video portal embed experiment is active, checking uri {0} against allowedInternalPages", new object[] { uri });
				foreach (string text3 in this.allowedInternalPages)
				{
					Regex regex2 = new Regex(string.Format(CultureInfo.InvariantCulture, "/_layouts/({0}/)?{1}$", new object[]
					{
						text,
						Regex.Escape(text3)
					}), RegexOptions.IgnoreCase);
					if (regex2.IsMatch(uri))
					{
						return true;
					}
				}
				return false;
			}
			SPScriptSafeDomainsCollection spscriptSafeDomainsCollection;
			if (forceUseCustomizedExternalDomain)
			{
				switch (this.AllowExternalEmbedding)
				{
				case ScriptSafeExternalEmbedding.None:
					return false;
				case ScriptSafeExternalEmbedding.AllowedDomains:
					spscriptSafeDomainsCollection = this.CustomScriptSafeDomains;
					break;
				case ScriptSafeExternalEmbedding.All:
					return true;
				default:
					ULS.SendTraceTag(37786320U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AllowExternalEmbedding value out of range. AllowExternalEmbedding={0}", new object[] { this.AllowExternalEmbedding });
					spscriptSafeDomainsCollection = this.CustomScriptSafeDomains;
					break;
				}
			}
			else
			{
				if (checkACPWeb == null)
				{
					ULS.SendTraceTag(37786321U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Argument error: It should pass checkACPWeb object as argument when calling IsScriptSafeImpl");
					if (SPContext.Current.Web == null)
					{
						return false;
					}
					checkACPWeb = SPContext.Current.Web;
				}
				switch (this.AllowExternalEmbedding)
				{
				case ScriptSafeExternalEmbedding.None:
					return false;
				case ScriptSafeExternalEmbedding.AllowedDomains:
					spscriptSafeDomainsCollection = this.ScriptSafeDomains;
					break;
				case ScriptSafeExternalEmbedding.All:
					if (checkACPWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
					{
						return true;
					}
					spscriptSafeDomainsCollection = this.ScriptSafeDomains;
					break;
				default:
					ULS.SendTraceTag(37786322U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AllowExternalEmbedding value out of range. AllowExternalEmbedding={0}", new object[] { this.AllowExternalEmbedding });
					spscriptSafeDomainsCollection = this.ScriptSafeDomains;
					break;
				}
			}
			foreach (object obj2 in spscriptSafeDomainsCollection)
			{
				string text4 = (string)obj2;
				if (host.Equals(text4, StringComparison.OrdinalIgnoreCase) || host.EndsWith("." + text4, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005251 RID: 21073 RVA: 0x0027DA84 File Offset: 0x0027BC84
		public SPWebTemplateCollection GetWebTemplates(uint LCID)
		{
			return this.GetWebTemplates(LCID, 0);
		}

		// Token: 0x06005252 RID: 21074 RVA: 0x0027DA90 File Offset: 0x0027BC90
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPWebTemplateCollection GetWebTemplates(uint LCID, int overrideCompatLevel)
		{
			if (this.RootWeb.CurrentUser == null)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
			int num = this.CompatibilityLevel;
			if (overrideCompatLevel != 0)
			{
				num = overrideCompatLevel;
			}
			if (this.m_dictWebTemplates == null)
			{
				this.m_dictWebTemplates = new Hashtable();
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[] { num, LCID });
			SPWebTemplateCollection spwebTemplateCollection = (SPWebTemplateCollection)this.m_dictWebTemplates[text];
			if (spwebTemplateCollection != null && spwebTemplateCollection.IsDirty)
			{
				this.m_dictWebTemplates.Remove(text);
				spwebTemplateCollection = null;
			}
			if (spwebTemplateCollection == null)
			{
				SPWebTemplateCollection spwebTemplateCollection2 = new SPWebTemplateCollection(this, LCID, num);
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
				try
				{
					SQM.SetDpValue(SQMDP.DATAID_WEBTEMPLATEDEFINITIONS, Convert.ToUInt32(spwebTemplateCollection2.Count));
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				this.m_dictWebTemplates[text] = spwebTemplateCollection2;
			}
			return this.m_dictWebTemplates[text] as SPWebTemplateCollection;
		}

		// Token: 0x06005253 RID: 21075 RVA: 0x0027DB90 File Offset: 0x0027BD90
		internal void DirtyWebTemplateCollections()
		{
			if (this.m_dictWebTemplates != null)
			{
				ICollection values = this.m_dictWebTemplates.Values;
				foreach (object obj in values)
				{
					SPWebTemplateCollection spwebTemplateCollection = (SPWebTemplateCollection)obj;
					spwebTemplateCollection.Dirty();
				}
				this.m_dictWebTemplates = null;
			}
		}

		// Token: 0x06005254 RID: 21076 RVA: 0x0027DC00 File Offset: 0x0027BE00
		public SPWebTemplateCollection GetCustomWebTemplates(uint LCID)
		{
			SPWebTemplateCollection spwebTemplateCollection = null;
			SPList splist = null;
			try
			{
				splist = this.GetCatalog(SPListTemplateType.WebTemplateCatalog);
			}
			catch (COMException)
			{
			}
			catch (SPException)
			{
			}
			if (splist != null)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						spwebTemplateCollection = new SPWebTemplateCollection(splist.Items, splist.ItemCount, LCID);
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
			}
			if (spwebTemplateCollection == null)
			{
				spwebTemplateCollection = new SPWebTemplateCollection();
			}
			SQM.SetDpValue(SQMDP.DATAID_WEBTEMPLATECUSTOMDEFINITIONS, Convert.ToUInt32(spwebTemplateCollection.Count));
			return spwebTemplateCollection;
		}

		// Token: 0x06005255 RID: 21077 RVA: 0x0027DCA4 File Offset: 0x0027BEA4
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		public SPListTemplateCollection GetCustomListTemplates(SPWeb web)
		{
			SPListTemplateCollection splistTemplateCollection = null;
			SPList catalog = this.GetCatalog(SPListTemplateType.ListTemplateCatalog);
			if (catalog != null)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						string[] array = new string[] { "TemplateID", "Language", "MajorVersion", "TemplateTitle", "FileLeafRef", "TemplateDescription", "BaseType", "FeatureID", "TemplateType" };
						splistTemplateCollection = new SPListTemplateCollection(catalog.GetItems(array), web);
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
			}
			if (splistTemplateCollection == null)
			{
				splistTemplateCollection = new SPListTemplateCollection();
			}
			return splistTemplateCollection;
		}

		// Token: 0x06005256 RID: 21078 RVA: 0x0027DD6C File Offset: 0x0027BF6C
		[ClientCallableMethod(Name = "GetCatalog", CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPList GetCatalog_Client(int typeCatalog)
		{
			return this.GetCatalog((SPListTemplateType)typeCatalog);
		}

		// Token: 0x06005257 RID: 21079 RVA: 0x0027DD75 File Offset: 0x0027BF75
		public SPList GetCatalog(SPListTemplateType typeCatalog)
		{
			return this.GetCatalog(typeCatalog, false);
		}

		// Token: 0x06005258 RID: 21080 RVA: 0x0027DD80 File Offset: 0x0027BF80
		internal SPList GetCatalog(SPListTemplateType typeCatalog, bool bWithEnum)
		{
			SPList splist = null;
			bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			SPSecurity.CatchAccessDeniedException = false;
			try
			{
				if (bWithEnum)
				{
					splist = this.RootWeb.GetCatalog(typeCatalog);
				}
				else
				{
					SPListCollection splistCollection = new SPListCollection(this.RootWeb, typeCatalog);
					splist = splistCollection.GetUniqueListByTemplateType(typeCatalog);
				}
				if (splist != null && !SPUtilityInternal.IsUserAuthenticated)
				{
					splist.CheckPermissions(SPBasePermissions.ViewListItems);
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				if (!SPUtilityInternal.IsUserAuthenticated)
				{
					SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
					SPGlobal.HandleUnauthorizedAccessException(ex, false);
				}
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
			return splist;
		}

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x06005259 RID: 21081 RVA: 0x0027DE14 File Offset: 0x0027C014
		public SPWebCollection AllWebs
		{
			get
			{
				if (this.m_AllWebs == null)
				{
					this.m_AllWebs = new SPWebCollection(new SPSite.SPWebCollectionProvider(this), Guid.Empty);
				}
				return this.m_AllWebs;
			}
		}

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x0600525A RID: 21082 RVA: 0x0027DE3C File Offset: 0x0027C03C
		[ClientCallable]
		public SPFeatureCollection Features
		{
			get
			{
				if (this.m_Features == null)
				{
					SPFeatureCollection spfeatureCollection = new SPFeatureCollection(this);
					this.m_Features = spfeatureCollection;
				}
				return this.m_Features;
			}
		}

		// Token: 0x0600525B RID: 21083 RVA: 0x0027DE65 File Offset: 0x0027C065
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPFeatureCollection GetFeaturesIfLoaded()
		{
			return this.m_Features;
		}

		// Token: 0x0600525C RID: 21084 RVA: 0x0027DE6D File Offset: 0x0027C06D
		internal void ClearFeatures()
		{
			this.ClearFeatureSessionCache();
			this.m_Features = null;
		}

		// Token: 0x0600525D RID: 21085 RVA: 0x0027DE7C File Offset: 0x0027C07C
		internal void ClearFeatureSessionCache()
		{
			if (this.m_openedWebs != null)
			{
				foreach (SPWeb spweb in this.m_openedWebs)
				{
					if (spweb.PropertiesInited || spweb.PublicPropertiesInited)
					{
						spweb.ClearFeatureSessionCache(SPFeatureScope.Site);
					}
				}
			}
		}

		// Token: 0x17001703 RID: 5891
		// (get) Token: 0x0600525E RID: 21086 RVA: 0x0027DEE4 File Offset: 0x0027C0E4
		[ClientCallable]
		public SPUserCustomActionCollection UserCustomActions
		{
			get
			{
				if (this.m_UserCustomActions == null)
				{
					SPUserCustomActionCollection spuserCustomActionCollection = new SPUserCustomActionCollection(this);
					this.m_UserCustomActions = spuserCustomActionCollection;
				}
				else
				{
					this.m_UserCustomActions.UnDirty(true);
				}
				return this.m_UserCustomActions;
			}
		}

		// Token: 0x0600525F RID: 21087 RVA: 0x0027DF1B File Offset: 0x0027C11B
		internal SPUserCustomActionCollection GetUserCustomActionsIfExists()
		{
			if (this.m_UserCustomActions == null && !this.HasSiteScopedUserCustomActions)
			{
				return null;
			}
			return this.UserCustomActions;
		}

		// Token: 0x06005260 RID: 21088 RVA: 0x0027DF38 File Offset: 0x0027C138
		private SPFeatureScope GetFeatureScope(Guid featureId)
		{
			SPFeatureDefinition spfeatureDefinition = this.FeatureDefinitions[featureId];
			if (null == spfeatureDefinition)
			{
				int compatibilityLevel = this.CompatibilityLevel;
				spfeatureDefinition = this.WebApplication.Farm.FeatureDefinitions[featureId, compatibilityLevel];
				if (null == spfeatureDefinition)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("FeatureNotFound", new object[] { featureId.ToString() }));
				}
			}
			SPFeatureScope scope = spfeatureDefinition.Scope;
			if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope)
			{
				throw new SPException(SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported", new object[0]));
			}
			return scope;
		}

		// Token: 0x06005261 RID: 21089 RVA: 0x0027DFD4 File Offset: 0x0027C1D4
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId)
		{
			SPFeatureScope featureScope = this.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
			IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06005262 RID: 21090 RVA: 0x0027E000 File Offset: 0x0027C200
		internal SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel)
		{
			GetFeaturesState getFeaturesState = new GetFeaturesState(scope, solutionId, solutionWebId, solutionLevel);
			IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06005263 RID: 21091 RVA: 0x0027E028 File Offset: 0x0027C228
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, Version featureVersion)
		{
			SPFeatureScope featureScope = this.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
			IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06005264 RID: 21092 RVA: 0x0027E058 File Offset: 0x0027C258
		public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, bool needsUpgrade)
		{
			SPFeatureScope featureScope = this.GetFeatureScope(featureId);
			GetFeaturesState getFeaturesState = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06005265 RID: 21093 RVA: 0x0027E088 File Offset: 0x0027C288
		public SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, bool needsUpgrade)
		{
			if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope)
			{
				throw new SPException(SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported", new object[0]));
			}
			GetFeaturesState getFeaturesState = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPSiteFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x06005266 RID: 21094 RVA: 0x0027E0CC File Offset: 0x0027C2CC
		private void InitPortalServerSettings()
		{
			if (!this.m_bPortalSettingsInited)
			{
				string text;
				string text2;
				this.Request.GetPortalServerSettings(this.DefaultPageUrl, false, out text, out text2);
				this.InitPortalServerSettings(text, text2);
			}
		}

		// Token: 0x06005267 RID: 21095 RVA: 0x0027E100 File Offset: 0x0027C300
		internal void InitPortalServerSettings(string url, string name)
		{
			if (!SPKillSwitch.IsActivated(SPSite.ensureValidUrlKillSwitch, "3/23/2017", "Ensure valid Url for Porta.aspx") && !string.IsNullOrEmpty(url) && !SPCopy.EnsureValidUrl(url, true))
			{
				this.m_strPortalUrl = string.Empty;
			}
			else
			{
				this.m_strPortalUrl = url;
			}
			this.m_strPortalName = name;
			this.m_bPortalSettingsInited = true;
		}

		// Token: 0x06005268 RID: 21096 RVA: 0x0027E156 File Offset: 0x0027C356
		internal void UpdatePortalServerSettings(string url, string name)
		{
			this.Request.SetPortalServerSettings(this.DefaultPageUrl, url, name);
			this.m_bPortalSettingsInited = false;
		}

		// Token: 0x06005269 RID: 21097 RVA: 0x0027E174 File Offset: 0x0027C374
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void UpdateValidationKey()
		{
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			try
			{
				this.Request.UpdateSiteHashKey(this.Url);
				ULS.SendTraceTag(20817622U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "UpdateValidationKey() called on SiteId: {0}", new object[] { this.ID.ToString() });
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x17001704 RID: 5892
		// (get) Token: 0x0600526A RID: 21098 RVA: 0x0027E1F0 File Offset: 0x0027C3F0
		// (set) Token: 0x0600526B RID: 21099 RVA: 0x0027E200 File Offset: 0x0027C400
		public string PortalUrl
		{
			get
			{
				this.InitPortalServerSettings();
				return this.m_strPortalUrl;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				bool flag = true;
				try
				{
					this.InitPortalServerSettings();
				}
				catch (Exception)
				{
					flag = false;
				}
				if (!flag)
				{
					this.UpdatePortalServerSettings(value, null);
					return;
				}
				if (value == null)
				{
					this.UpdatePortalServerSettings(value, null);
					return;
				}
				this.UpdatePortalServerSettings(value, this.m_strPortalName);
			}
		}

		// Token: 0x17001705 RID: 5893
		// (get) Token: 0x0600526C RID: 21100 RVA: 0x0027E254 File Offset: 0x0027C454
		// (set) Token: 0x0600526D RID: 21101 RVA: 0x0027E262 File Offset: 0x0027C462
		public string PortalName
		{
			get
			{
				this.InitPortalServerSettings();
				return this.m_strPortalName;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.InitPortalServerSettings();
				this.UpdatePortalServerSettings(this.m_strPortalUrl, value);
			}
		}

		// Token: 0x17001706 RID: 5894
		// (get) Token: 0x0600526E RID: 21102 RVA: 0x0027E277 File Offset: 0x0027C477
		public DateTime LastContentModifiedDate
		{
			get
			{
				if (this.m_dtLastContentChange == DateTime.MinValue)
				{
					this.InitSite();
				}
				return this.m_dtLastContentChange;
			}
		}

		// Token: 0x0600526F RID: 21103 RVA: 0x0027E297 File Offset: 0x0027C497
		internal void SetLastContentModifiedDate(DateTime time)
		{
			this.m_dtLastContentChange = time;
		}

		// Token: 0x06005270 RID: 21104 RVA: 0x0027E2A0 File Offset: 0x0027C4A0
		internal void SetLastSecurityModifiedDate(DateTime time)
		{
			this.m_dtLastSecurityChange = time;
		}

		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x06005271 RID: 21105 RVA: 0x0027E2A9 File Offset: 0x0027C4A9
		public DateTime LastSecurityModifiedDate
		{
			get
			{
				if (this.m_dtLastSecurityChange == DateTime.MinValue)
				{
					this.InitSite();
				}
				return this.m_dtLastSecurityChange;
			}
		}

		// Token: 0x06005272 RID: 21106 RVA: 0x0027E2CC File Offset: 0x0027C4CC
		internal void InitSiteUpgradeProperties(int lifeCycleFlags, bool isEvalSite, Guid sourceSiteId, DateTime expirationDate, Guid evalSiteId, int schemaMajorVersion, int schemaMinorVersion, int schemaBuildVersion, int schemaRevisionVersion, DateTime reminderDate)
		{
			this.m_lifeCycleFlags = (SPSite.LifeCycleFlagField)lifeCycleFlags;
			this.m_iLifeCycleFlags = lifeCycleFlags;
			this.m_upgradeReminderDate = reminderDate;
			this.InitEvalSiteProperties(isEvalSite, sourceSiteId, expirationDate, evalSiteId);
			Version version = new Version(schemaMajorVersion, schemaMinorVersion, schemaBuildVersion, schemaRevisionVersion);
			this.m_SchemaVersion = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(version);
			this.m_bLifeCyclePropertiesInited = true;
			this.CacheSiteCompatibilityLevel();
		}

		// Token: 0x06005273 RID: 21107 RVA: 0x0027E324 File Offset: 0x0027C524
		internal void VerifySiteSubscriptionId(Guid subscriptionIdDB, bool skipInvalidatingCache = false)
		{
			if (subscriptionIdDB != Guid.Empty && this.SafeSubScriptionId == Guid.Empty)
			{
				ULS.SendTraceTag(20201736U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fixing up SafeSubScriptionId from {0} to {1} and flushing sitemap cache.", new object[] { this.SafeSubScriptionId, subscriptionIdDB });
				this.m_Subscription = new SPSiteSubscription(null, subscriptionIdDB, this.m_ConfigurationDatabase.Farm, this.m_Zone);
				if (!skipInvalidatingCache)
				{
					SPSite.InvalidateCacheEntry(new Uri(this.Url), this.ID);
				}
			}
		}

		// Token: 0x06005274 RID: 21108 RVA: 0x0027E3BD File Offset: 0x0027C5BD
		public static Guid LookupSubscriptionId(string requestUrl)
		{
			return SPSite.LookupSubscriptionId(requestUrl, true);
		}

		// Token: 0x06005275 RID: 21109 RVA: 0x0027E3C6 File Offset: 0x0027C5C6
		public static Guid LookupSubscriptionId(string requestUrl, bool tryRootSite)
		{
			return SPSite.LookupSubscriptionAndSiteIds(requestUrl, tryRootSite).Item1;
		}

		// Token: 0x06005276 RID: 21110 RVA: 0x0027E3D4 File Offset: 0x0027C5D4
		public static Tuple<Guid, Guid> LookupSubscriptionAndSiteIds(string requestUrl, bool tryRootSite)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(538981465U), ULSCat.msoulscat_WSS_SiteSubscription, "requestUrl", requestUrl);
			Uri uri = new Uri(requestUrl);
			Tuple<Guid, Guid> tuple;
			try
			{
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				bool flag;
				Guid guid;
				Guid guid2;
				SPUrlZone spurlZone;
				string text;
				bool flag2;
				bool flag3;
				string text2;
				string text3;
				string text4;
				string text5;
				Uri uri2;
				SPSite.LookupSiteInfo(SPFarm.Local, false, false, ref uri, out flag, out guid, out guid2, out empty2, out empty, out spurlZone, out text, out flag2, out flag3, out text2, out text3, out text4, out text5, out uri2);
				tuple = Tuple.Create<Guid, Guid>(empty, empty2);
			}
			catch (FileNotFoundException)
			{
				if (!tryRootSite)
				{
					ULS.SendTraceTag(538981466U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "LookupSubscriptionId LookupSiteInfo failed. Uri: '{0}'", new object[] { uri });
					throw;
				}
				UriBuilder uriBuilder = new UriBuilder(uri.Scheme, uri.Host);
				tuple = SPSite.LookupSubscriptionAndSiteIds(uriBuilder.ToString(), false);
			}
			return tuple;
		}

		// Token: 0x06005277 RID: 21111 RVA: 0x0027E4A4 File Offset: 0x0027C6A4
		internal void InitSchemaVersion(Version schemaVersion)
		{
			this.m_SchemaVersion = Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion(schemaVersion);
			this.CacheSiteCompatibilityLevel();
		}

		// Token: 0x06005278 RID: 21112 RVA: 0x0027E4B8 File Offset: 0x0027C6B8
		private void CacheSiteCompatibilityLevel()
		{
			int compatibilityLevel = this.CompatibilityLevel;
			object obj = this.Cache["compatibilityLevel"];
			if (obj == null || (int)obj != compatibilityLevel)
			{
				SPSiteCollectionPropertyCache cache = this.Cache;
				ULS.ShipAssertTag(6895843U, ULSCat.msoulscat_WSS_Topology, cache != null, "cache must not be null", new object[0]);
				cache["compatibilityLevel"] = compatibilityLevel;
			}
		}

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x06005279 RID: 21113 RVA: 0x0027E522 File Offset: 0x0027C722
		private SPCompatibilityRange ParentCompatibilityRange
		{
			get
			{
				if (this.SiteSubscription == null)
				{
					return this.WebApplication.CompatibilityRange;
				}
				return SPTenantAdmin.GetEffectiveCompatibilityRange(this.WebApplication, this.SiteSubscription);
			}
		}

		// Token: 0x0600527A RID: 21114 RVA: 0x0027E54C File Offset: 0x0027C74C
		private void CheckPermssionForUpdatingUpgradeFlags(bool upgradeCheck = true, bool allowTenantAdmin = false)
		{
			this.VerifyAttachState();
			if (upgradeCheck)
			{
				if (this.CompatibilityLevel >= 15)
				{
					throw new InvalidOperationException();
				}
				if (this.SiteSubscription != null && this.ParentCompatibilityRange.IsValid(15) && this.CurrentUserIsTenantAdmin())
				{
					return;
				}
			}
			if (allowTenantAdmin)
			{
				this.EnsureFarmOrTenantAdmin();
				return;
			}
			this.EnsureFarmAdmin();
		}

		// Token: 0x0600527B RID: 21115 RVA: 0x0027E5A4 File Offset: 0x0027C7A4
		private void SaveLifeCycleProperties(SPSite.LifeCycleFlagField lifeCycleFlags, SPSite.LifeCycleFlagField mask)
		{
			this.SaveLifeCycleProperties(lifeCycleFlags, mask, null);
		}

		// Token: 0x0600527C RID: 21116 RVA: 0x0027E5C2 File Offset: 0x0027C7C2
		private void SaveLifeCycleProperties(SPSite.LifeCycleFlagField lifeCycleFlags, SPSite.LifeCycleFlagField mask, DateTime? nextUpgradeReminderDate)
		{
			this.SaveLifeCyclePropertiesCore((int)lifeCycleFlags, mask, nextUpgradeReminderDate);
		}

		// Token: 0x0600527D RID: 21117 RVA: 0x0027E5D0 File Offset: 0x0027C7D0
		private void SaveLifeCyclePropertiesCore(int lifeCycle, SPSite.LifeCycleFlagField mask, DateTime? nextUpgradeReminderDate)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSiteLifeCycleProperties(new Guid?(this.ID), new int?(lifeCycle), new int?((int)mask), new bool?(nextUpgradeReminderDate != null), nextUpgradeReminderDate))
			{
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					throw new SPException("Cannot set site lifecycle flags", spsqlCommand.ReturnValue);
				}
			}
			if ((mask & SPSite.LifeCycleFlagField.MoveStateMask) != (SPSite.LifeCycleFlagField)0 && this.RootWebTemplateId == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
			{
				try
				{
					SPList splist = this.RootWeb.DefaultDocumentLibrary();
					splist.NotifyWnsSubscribers(WnsReasonCode.WnsUpdateSiteMoveState);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20517855U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception while sending notifications: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x0600527E RID: 21118 RVA: 0x0027E6A8 File Offset: 0x0027C8A8
		private void SaveLifeCyclePropertiesWithPermissionCheck(SPSite.LifeCycleFlagField lifeCycleFlags, SPSite.LifeCycleFlagField mask)
		{
			this.SaveLifeCyclePropertiesWithPermissionCheck(lifeCycleFlags, mask, true, false);
		}

		// Token: 0x0600527F RID: 21119 RVA: 0x0027E6B4 File Offset: 0x0027C8B4
		private void SaveLifeCyclePropertiesWithPermissionCheck(SPSite.LifeCycleFlagField lifeCycleFlags, SPSite.LifeCycleFlagField mask, bool upgradeCheck, bool allowTenantAdmin = false)
		{
			this.CheckPermssionForUpdatingUpgradeFlags(upgradeCheck, allowTenantAdmin);
			if (!this.m_bLifeCyclePropertiesInited)
			{
				this.InitSite();
			}
			this.SaveLifeCycleProperties(lifeCycleFlags, mask);
			this.m_bLifeCyclePropertiesInited = false;
			this.m_bInited = false;
		}

		// Token: 0x06005280 RID: 21120 RVA: 0x0027E6E3 File Offset: 0x0027C8E3
		private void SiteAdminPermissionCheck()
		{
			if (this.MaintenanceMode || this.DatabaseReadOnly || !this.UserIsSiteAdminInSystem || (this.ReadOnlyMode && !this.AdministratorOperationMode))
			{
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x06005281 RID: 21121 RVA: 0x0027E714 File Offset: 0x0027C914
		internal bool CurrentUserIsTenantAdmin()
		{
			return SPContext.Current != null && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration && SPContext.Current.SiteSubscription != null && SPContext.Current.SiteSubscription.Id == this.SiteSubscription.Id;
		}

		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x06005282 RID: 21122 RVA: 0x0027E76A File Offset: 0x0027C96A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public bool Upgrading
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.Upgrading) > (SPSite.LifeCycleFlagField)0;
			}
		}

		// Token: 0x06005283 RID: 21123 RVA: 0x0027E785 File Offset: 0x0027C985
		internal void ClearUpgradingFlag()
		{
			if (this.Upgrading)
			{
				this.SaveLifeCyclePropertiesWithPermissionCheck((SPSite.LifeCycleFlagField)0, SPSite.LifeCycleFlagField.Upgrading, false, true);
			}
		}

		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x06005284 RID: 21124 RVA: 0x0027E799 File Offset: 0x0027C999
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public DateTime UpgradeReminderDate
		{
			get
			{
				this.EnsureLifeCyclePropertiesInited();
				if (this.UpgradeScheduled)
				{
					return SPSite.s_DefaultUpgradeScheduledDate;
				}
				return this.m_upgradeReminderDate;
			}
		}

		// Token: 0x06005285 RID: 21125 RVA: 0x0027E7B8 File Offset: 0x0027C9B8
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void ExtendUpgradeReminderDate()
		{
			if (!this.RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			if (this.UpgradeScheduled || this.CompatibilityLevel >= 15)
			{
				throw new InvalidOperationException();
			}
			this.m_upgradeReminderDate = DateTime.Now.AddDays(this.WebApplication.UpgradeReminderDelay);
			this.SaveLifeCycleProperties((SPSite.LifeCycleFlagField)0, (SPSite.LifeCycleFlagField)0, new DateTime?(this.m_upgradeReminderDate));
		}

		// Token: 0x06005286 RID: 21126 RVA: 0x0027E828 File Offset: 0x0027CA28
		private void EnsureFarmAdmin()
		{
			if (!this.IsCurrentUserFarmAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x06005287 RID: 21127 RVA: 0x0027E848 File Offset: 0x0027CA48
		private void EnsureFarmOrTenantAdmin()
		{
			if (!this.IsCurrentUserFarmOrTenantAdmin())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x06005288 RID: 21128 RVA: 0x0027E868 File Offset: 0x0027CA68
		private bool IsCurrentUserFarmAdministrator()
		{
			return this.WebApplication.Farm.CurrentUserIsAdministrator();
		}

		// Token: 0x06005289 RID: 21129 RVA: 0x0027E87C File Offset: 0x0027CA7C
		private bool IsCurrentUserTenantAdmin()
		{
			return SPContext.Current != null && SPContext.Current.SiteSubscription != null && SPContext.Current.Site != null && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration && SPContext.Current.SiteSubscription.Id == this.SafeSubScriptionId && SPTenantAdmin.IsCurrentUserTenantAdministrator(this.SiteSubscription);
		}

		// Token: 0x0600528A RID: 21130 RVA: 0x0027E8E8 File Offset: 0x0027CAE8
		private bool IsCurrentUserFarmOrTenantAdmin()
		{
			return this.IsCurrentUserFarmAdministrator() || this.IsCurrentUserTenantAdmin();
		}

		// Token: 0x0600528B RID: 21131 RVA: 0x0027E8FA File Offset: 0x0027CAFA
		private void EnsureLifeCyclePropertiesInited()
		{
			if (!this.m_bLifeCyclePropertiesInited)
			{
				this.InitSite();
			}
		}

		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x0600528C RID: 21132 RVA: 0x0027E90A File Offset: 0x0027CB0A
		// (set) Token: 0x0600528D RID: 21133 RVA: 0x0027E921 File Offset: 0x0027CB21
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public bool UpgradeScheduled
		{
			get
			{
				this.EnsureLifeCyclePropertiesInited();
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.UpgradeScheduled) > (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				this.EnsureFarmAdmin();
				if (value)
				{
					throw new InvalidOperationException();
				}
				if (this.UpgradeScheduled)
				{
					this.SaveLifeCycleProperties((SPSite.LifeCycleFlagField)0, SPSite.LifeCycleFlagField.UpgradeScheduled, new DateTime?(SPSite.s_DefaultUpgradeScheduledDate));
					this.m_bLifeCyclePropertiesInited = false;
				}
			}
		}

		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x0600528E RID: 21134 RVA: 0x0027E957 File Offset: 0x0027CB57
		// (set) Token: 0x0600528F RID: 21135 RVA: 0x0027E974 File Offset: 0x0027CB74
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public DateTime UpgradeScheduledDate
		{
			get
			{
				this.EnsureLifeCyclePropertiesInited();
				if (this.UpgradeScheduled)
				{
					return this.m_upgradeReminderDate;
				}
				return SPSite.s_DefaultUpgradeScheduledDate;
			}
			set
			{
				this.EnsureFarmAdmin();
				DateTime date = value.ToUniversalTime().Date;
				this.SaveLifeCycleProperties(SPSite.LifeCycleFlagField.UpgradeScheduled, SPSite.LifeCycleFlagField.UpgradeScheduled, new DateTime?(date));
				this.m_bLifeCyclePropertiesInited = false;
			}
		}

		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x06005290 RID: 21136 RVA: 0x0027E9B4 File Offset: 0x0027CBB4
		// (set) Token: 0x06005291 RID: 21137 RVA: 0x0027E9E5 File Offset: 0x0027CBE5
		[ClientCallableProperty]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool AllowSelfServiceUpgrade
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				if (this.InheritAllowSelfServiceUpgradeSetting)
				{
					return this.ParentCompatibilityRange.IsValid(15);
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.AllowUpgrade) > (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				this.SaveLifeCyclePropertiesWithPermissionCheck(value ? SPSite.LifeCycleFlagField.AllowUpgrade : ((SPSite.LifeCycleFlagField)0), SPSite.LifeCycleFlagField.InheritAllowUpgradeSetting | SPSite.LifeCycleFlagField.AllowUpgrade);
			}
		}

		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x06005292 RID: 21138 RVA: 0x0027E9F5 File Offset: 0x0027CBF5
		// (set) Token: 0x06005293 RID: 21139 RVA: 0x0027EA10 File Offset: 0x0027CC10
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool InheritAllowSelfServiceUpgradeSetting
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.InheritAllowUpgradeSetting) > (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				this.SaveLifeCyclePropertiesWithPermissionCheck(value ? SPSite.LifeCycleFlagField.InheritAllowUpgradeSetting : ((SPSite.LifeCycleFlagField)0), SPSite.LifeCycleFlagField.InheritAllowUpgradeSetting);
			}
		}

		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x06005294 RID: 21140 RVA: 0x0027EA20 File Offset: 0x0027CC20
		// (set) Token: 0x06005295 RID: 21141 RVA: 0x0027EA50 File Offset: 0x0027CC50
		[ClientCallableProperty]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool AllowSelfServiceUpgradeEvaluation
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				if (this.InheritAllowSelfServiceUpgradeEvaluationSetting)
				{
					return this.WebApplication.AllowSelfServiceUpgradeEvaluation;
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.AllowEvalSite) > (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				this.SaveLifeCyclePropertiesWithPermissionCheck((value ? SPSite.LifeCycleFlagField.AllowEvalSite : ((SPSite.LifeCycleFlagField)0)) | SPSite.LifeCycleFlagField.NotInheritAllowEvalSite, SPSite.LifeCycleFlagField.NotInheritAllowEvalSite | SPSite.LifeCycleFlagField.AllowEvalSite);
			}
		}

		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x06005296 RID: 21142 RVA: 0x0027EA64 File Offset: 0x0027CC64
		// (set) Token: 0x06005297 RID: 21143 RVA: 0x0027EA7F File Offset: 0x0027CC7F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool InheritAllowSelfServiceUpgradeEvaluationSetting
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.NotInheritAllowEvalSite) == (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				this.SaveLifeCyclePropertiesWithPermissionCheck(value ? ((SPSite.LifeCycleFlagField)0) : SPSite.LifeCycleFlagField.NotInheritAllowEvalSite, SPSite.LifeCycleFlagField.NotInheritAllowEvalSite);
			}
		}

		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x06005298 RID: 21144 RVA: 0x0027EA8F File Offset: 0x0027CC8F
		// (set) Token: 0x06005299 RID: 21145 RVA: 0x0027EABD File Offset: 0x0027CCBD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool MaintenanceMode
		{
			get
			{
				if (!this.ContentDatabase.IsAttachedToFarm)
				{
					return true;
				}
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.MaintenanceMode) != (SPSite.LifeCycleFlagField)0;
			}
			internal set
			{
				this.SaveLifeCyclePropertiesWithPermissionCheck(value ? SPSite.LifeCycleFlagField.MaintenanceMode : ((SPSite.LifeCycleFlagField)0), SPSite.LifeCycleFlagField.MaintenanceMode, false, false);
				this.m_bitField = (SPSite.BitField)4294967295U;
				this.InvalidateSite();
			}
		}

		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x0600529A RID: 21146 RVA: 0x0027EAE0 File Offset: 0x0027CCE0
		// (set) Token: 0x0600529B RID: 21147 RVA: 0x0027EB0C File Offset: 0x0027CD0C
		internal SPMoveState MoveState
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				int num = (int)(this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.MoveStateMask);
				return (SPMoveState)(num >> 13);
			}
			set
			{
				SPSite.LifeCycleFlagField lifeCycleFlagField = (SPSite.LifeCycleFlagField)(value << 13);
				this.SaveLifeCyclePropertiesWithPermissionCheck(lifeCycleFlagField, SPSite.LifeCycleFlagField.MoveStateMask, false, false);
				this.m_bitField = (SPSite.BitField)4294967295U;
				this.InvalidateSite();
			}
		}

		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x0600529C RID: 21148 RVA: 0x0027EB3C File Offset: 0x0027CD3C
		// (set) Token: 0x0600529D RID: 21149 RVA: 0x0027EB74 File Offset: 0x0027CD74
		internal int? RestrictedToRegion
		{
			get
			{
				int num = (int)(this.Flags2 & SPSite.SiteFlags2Field.RestrictToRegionMask) >> 6;
				int? num2 = null;
				if (num > 0)
				{
					num2 = new int?(num - 1);
				}
				return num2;
			}
			set
			{
				if (value == null || value.Value < 0 || value.Value > 2)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.GroupId != Guid.Empty)
				{
					throw new NotSupportedException();
				}
				SPSite.SiteFlags2Field siteFlags2Field = (SPSite.SiteFlags2Field)(value.Value + 1 << 6);
				this.SaveFlags2(siteFlags2Field, SPSite.SiteFlags2Field.RestrictToRegionMask, false);
			}
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x0027EBD8 File Offset: 0x0027CDD8
		internal uint GetCRC()
		{
			uint num = 0U;
			StringBuilder stringBuilder = new StringBuilder();
			if (this.RestrictedToRegion != null)
			{
				stringBuilder.Append(this.RestrictedToRegion.Value.ToString());
			}
			stringBuilder.Append(this.ComplianceAttribute);
			if (!SPKillSwitch.IsActivated(SPSite.GetCRCForDepartmentIdKillSwitch, "07/18/2017", "GetCRCForDepartmentIdKillSwitch") && this.HubSiteId != Guid.Empty)
			{
				stringBuilder.Append(this.HubSiteId.ToString("B"));
			}
			if (stringBuilder.Length > 0)
			{
				num = (uint)stringBuilder.ToString().GetHashCode();
			}
			return num;
		}

		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x0600529F RID: 21151 RVA: 0x0027EC81 File Offset: 0x0027CE81
		// (set) Token: 0x060052A0 RID: 21152 RVA: 0x0027ECA0 File Offset: 0x0027CEA0
		public bool Archived
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.Archived) != (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				this.SiteAdminPermissionCheck();
				this.SaveLifeCycleProperties(value ? SPSite.LifeCycleFlagField.Archived : ((SPSite.LifeCycleFlagField)0), SPSite.LifeCycleFlagField.Archived);
				this.m_bLifeCyclePropertiesInited = false;
				this.m_bInited = false;
				this.m_bitField = (SPSite.BitField)4294967295U;
				this.InvalidateSite();
			}
		}

		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x060052A1 RID: 21153 RVA: 0x0027ECD3 File Offset: 0x0027CED3
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool UserIsSiteAdminInSystem
		{
			get
			{
				return this.Request.IsCurrentUserSiteAdminBeforeReadOnlyCheck(this.Url);
			}
		}

		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x060052A2 RID: 21154 RVA: 0x0027ECE6 File Offset: 0x0027CEE6
		internal bool DatabaseReadOnly
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return this.m_ReadOnlyIntent || (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.DatabaseReadOnly) != (SPSite.LifeCycleFlagField)0;
			}
		}

		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x060052A3 RID: 21155 RVA: 0x0027ED12 File Offset: 0x0027CF12
		// (set) Token: 0x060052A4 RID: 21156 RVA: 0x0027ED40 File Offset: 0x0027CF40
		internal bool ReadOnlyMode
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return this.m_ReadOnlyIntent || (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.SiteReadOnlyLock) != (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				bool flag = this.IsCurrentUserFarmAdministrator();
				bool flag2 = !flag && !this.IsCurrentUserTenantAdmin();
				this.SaveFlags(value ? SPSite.BitField.writeLock : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), SPSite.BitField.writeLock, flag2, !flag && this.IsCurrentUserTenantAdmin());
				this.SaveLifeCyclePropertiesWithPermissionCheck(value ? SPSite.LifeCycleFlagField.SiteReadOnlyLock : ((SPSite.LifeCycleFlagField)0), SPSite.LifeCycleFlagField.SiteReadOnlyLock, false, true);
				this.m_bitField = (SPSite.BitField)4294967295U;
				this.InvalidateSite();
			}
		}

		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x060052A5 RID: 21157 RVA: 0x0027EDA4 File Offset: 0x0027CFA4
		internal bool ReadOnlyIntent
		{
			get
			{
				return this.m_ReadOnlyIntent;
			}
		}

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x060052A6 RID: 21158 RVA: 0x0027EDAC File Offset: 0x0027CFAC
		// (set) Token: 0x060052A7 RID: 21159 RVA: 0x0027EDD8 File Offset: 0x0027CFD8
		public bool HideSystemStatusBar
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return this.m_ReadOnlyIntent || (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.HideSystemStatusBar) != (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				if (this.MaintenanceMode)
				{
					throw new UnauthorizedAccessException();
				}
				this.SaveLifeCyclePropertiesWithPermissionCheck(value ? SPSite.LifeCycleFlagField.HideSystemStatusBar : ((SPSite.LifeCycleFlagField)0), SPSite.LifeCycleFlagField.HideSystemStatusBar, false, false);
			}
		}

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x060052A8 RID: 21160 RVA: 0x0027EE00 File Offset: 0x0027D000
		// (set) Token: 0x060052A9 RID: 21161 RVA: 0x0027EE22 File Offset: 0x0027D022
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableProperty]
		public bool NeedsB2BUpgrade
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.NeedsB2BUpgrade) != (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				this.SiteAdminPermissionCheck();
				this.SaveLifeCycleProperties(value ? SPSite.LifeCycleFlagField.NeedsB2BUpgrade : ((SPSite.LifeCycleFlagField)0), SPSite.LifeCycleFlagField.NeedsB2BUpgrade);
				this.m_bLifeCyclePropertiesInited = false;
				this.m_bInited = false;
			}
		}

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x060052AA RID: 21162 RVA: 0x0027EE4E File Offset: 0x0027D04E
		// (set) Token: 0x060052AB RID: 21163 RVA: 0x0027EE70 File Offset: 0x0027D070
		internal bool QueuedForUpgrade
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return (this.m_lifeCycleFlags & SPSite.LifeCycleFlagField.QueuedForFeatureUpgrade) != (SPSite.LifeCycleFlagField)0;
			}
			set
			{
				this.SiteAdminPermissionCheck();
				this.SaveLifeCycleProperties(value ? SPSite.LifeCycleFlagField.QueuedForFeatureUpgrade : ((SPSite.LifeCycleFlagField)0), SPSite.LifeCycleFlagField.QueuedForFeatureUpgrade);
				if (value)
				{
					this.m_lifeCycleFlags |= SPSite.LifeCycleFlagField.QueuedForFeatureUpgrade;
					return;
				}
				this.m_lifeCycleFlags &= ~SPSite.LifeCycleFlagField.QueuedForFeatureUpgrade;
			}
		}

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x060052AC RID: 21164 RVA: 0x0027EEC4 File Offset: 0x0027D0C4
		internal int BuildVersion
		{
			get
			{
				if (SPSite.c_buildVersion == null)
				{
					try
					{
						SPSite.c_buildVersion = new int?(Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.Build);
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(4490326U, ULSCat.msoulscat_WSS_General, ex, "An exception was generated while Trying to get SharePiont dll Build version.", new object[0]);
						SPSite.c_buildVersion = new int?(0);
					}
				}
				return SPSite.c_buildVersion.Value;
			}
		}

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x060052AD RID: 21165 RVA: 0x0027EF38 File Offset: 0x0027D138
		// (set) Token: 0x060052AE RID: 21166 RVA: 0x0027EF58 File Offset: 0x0027D158
		internal int QueuedForUpgradeBuildVersion
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return (this.m_iLifeCycleFlags & -65536) >> 16;
			}
			set
			{
				this.SiteAdminPermissionCheck();
				this.SaveLifeCyclePropertiesCore(value << 16, SPSite.LifeCycleFlagField.QueyedForUpgradeBuildVersion, null);
			}
		}

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x060052AF RID: 21167 RVA: 0x0027EF84 File Offset: 0x0027D184
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPSiteUpgradeSessionInfo UpgradeSessionInfo
		{
			get
			{
				if (!this.m_upgradeInfoFetched)
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RetrieveSiteUpgradeSession(new Guid?(this.ID)))
					{
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
						{
							if (sqlDataReader.Read())
							{
								this.m_upgradeSession = new SPSiteUpgradeSessionInfo(sqlDataReader);
							}
						}
					}
					this.m_upgradeInfoFetched = true;
				}
				return this.m_upgradeSession;
			}
		}

		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x060052B0 RID: 21168 RVA: 0x0027F014 File Offset: 0x0027D214
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public SPSiteUpgradeInfo UpgradeInfo
		{
			get
			{
				if (!this.RootWeb.UserIsSiteAdmin)
				{
					return null;
				}
				if (this.UpgradeSessionInfo == null)
				{
					return null;
				}
				return this.UpgradeSessionInfo.UpgradeInfo;
			}
		}

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x060052B1 RID: 21169 RVA: 0x0027F03A File Offset: 0x0027D23A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Version SchemaVersion
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return this.m_SchemaVersion;
			}
		}

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x060052B2 RID: 21170 RVA: 0x0027F050 File Offset: 0x0027D250
		[ClientCallable]
		public int CompatibilityLevel
		{
			get
			{
				return SPSite.GetCompatibilityLevelFromVersion(this.SchemaVersion);
			}
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x0027F060 File Offset: 0x0027D260
		internal static int GetCompatibilityLevelFromVersion(Version ver)
		{
			int major = ver.Major;
			switch (major)
			{
			case 2:
			case 3:
			case 4:
				break;
			default:
				switch (major)
				{
				case 11:
				case 12:
				case 14:
					return 14;
				}
				return 15;
			}
			return 14;
		}

		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x060052B4 RID: 21172 RVA: 0x0027F0A8 File Offset: 0x0027D2A8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool IsEvalSite
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return this.m_IsEvalSite;
			}
		}

		// Token: 0x17001723 RID: 5923
		// (get) Token: 0x060052B5 RID: 21173 RVA: 0x0027F0BE File Offset: 0x0027D2BE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid EvalSiteId
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return this.m_evalSiteId;
			}
		}

		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x060052B6 RID: 21174 RVA: 0x0027F0D4 File Offset: 0x0027D2D4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid SourceSiteId
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return this.m_sourceSiteId;
			}
		}

		// Token: 0x060052B7 RID: 21175 RVA: 0x0027F0EC File Offset: 0x0027D2EC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool HasEvalSite()
		{
			if (!this.m_bLifeCyclePropertiesInited)
			{
				this.InitSite();
			}
			if (this.m_evalSiteId == Guid.Empty)
			{
				return false;
			}
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(this.m_evalSiteId, this.WebApplication.Farm);
			return spsiteLookupInfo != null;
		}

		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x060052B8 RID: 21176 RVA: 0x0027F139 File Offset: 0x0027D339
		// (set) Token: 0x060052B9 RID: 21177 RVA: 0x0027F150 File Offset: 0x0027D350
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public DateTime ExpirationDate
		{
			get
			{
				if (!this.m_bLifeCyclePropertiesInited)
				{
					this.InitSite();
				}
				return this.m_expirationDate;
			}
			set
			{
				if (!this.IsEvalSite)
				{
					throw new InvalidOperationException(SPResource.GetString("ExpirationDateException", new object[0]));
				}
				this.EnsureFarmAdmin();
				DateTime dateTime = value.ToUniversalTime();
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpgradeSite, this.RootWeb))
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MarkAsEvalSite(new Guid?(this.ID), new Guid?(this.SourceSiteId), new DateTime?(dateTime)))
					{
						this.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
					}
				}
				this.m_bLifeCyclePropertiesInited = false;
			}
		}

		// Token: 0x060052BA RID: 21178 RVA: 0x0027F20C File Offset: 0x0027D40C
		private void InitEvalSiteProperties(bool isEvalSite, Guid sourceSiteId, DateTime expirationDate, Guid evalSiteId)
		{
			this.m_IsEvalSite = isEvalSite;
			if (isEvalSite)
			{
				this.m_sourceSiteId = sourceSiteId;
				this.m_expirationDate = expirationDate;
				this.m_evalSiteId = Guid.Empty;
				return;
			}
			this.m_sourceSiteId = Guid.Empty;
			this.m_expirationDate = DateTime.MaxValue;
			this.m_evalSiteId = evalSiteId;
		}

		// Token: 0x060052BB RID: 21179 RVA: 0x0027F25C File Offset: 0x0027D45C
		internal void InitResourceUsage()
		{
			if (!this.m_bResourceUsageInited)
			{
				this.InitSite();
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
				{
					SqlSession sqlSession = this.SqlSession;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteResourceUsage(new Guid?(this.ID)))
					{
						using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader != null && sqlDataReader.Read())
							{
								this.m_dblCurrentResourceUsage = (double)sqlDataReader[0];
								this.m_dblAverageResourceUsage = (double)sqlDataReader[1];
								this.m_dblMaximumAllowedResourceUsage = (double)sqlDataReader[2];
								this.m_bResourceUsageInited = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x060052BC RID: 21180 RVA: 0x0027F344 File Offset: 0x0027D544
		internal void InitIsUserCodeEnabled()
		{
			if (this.m_bIsUserCodeEnabled == null)
			{
				SPUserCodeService local = SPUserCodeService.Local;
				if (local == null || !local.IsEnabled)
				{
					this.m_bIsUserCodeEnabled = new bool?(false);
					return;
				}
				if (this.MaximumAllowedResourceUsage < 1E-05)
				{
					this.m_bIsUserCodeEnabled = new bool?(false);
					return;
				}
				this.m_bIsUserCodeEnabled = new bool?(true);
			}
		}

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x060052BD RID: 21181 RVA: 0x0027F3AC File Offset: 0x0027D5AC
		public double CurrentResourceUsage
		{
			get
			{
				this.InitResourceUsage();
				return this.m_dblCurrentResourceUsage;
			}
		}

		// Token: 0x17001727 RID: 5927
		// (get) Token: 0x060052BE RID: 21182 RVA: 0x0027F3BA File Offset: 0x0027D5BA
		public double AverageResourceUsage
		{
			get
			{
				this.InitResourceUsage();
				return this.m_dblAverageResourceUsage;
			}
		}

		// Token: 0x17001728 RID: 5928
		// (get) Token: 0x060052BF RID: 21183 RVA: 0x0027F3C8 File Offset: 0x0027D5C8
		internal double MaximumAllowedResourceUsage
		{
			get
			{
				this.InitResourceUsage();
				return this.m_dblMaximumAllowedResourceUsage;
			}
		}

		// Token: 0x17001729 RID: 5929
		// (get) Token: 0x060052C0 RID: 21184 RVA: 0x0027F3D8 File Offset: 0x0027D5D8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSiteCollectionPropertyCache Cache
		{
			get
			{
				SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(this.ID, this.m_ConfigurationDatabase.Farm);
				if (spsiteLookupInfo != null)
				{
					return ((ISPSiteLookupInfo)spsiteLookupInfo).Cache;
				}
				return new SPSiteCollectionPropertyCache();
			}
		}

		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x060052C1 RID: 21185 RVA: 0x0027F40B File Offset: 0x0027D60B
		public bool BrowserDocumentsEnabled
		{
			get
			{
				return this.Features[SPSite.OpenInClientFeatureGuid] == null;
			}
		}

		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x060052C2 RID: 21186 RVA: 0x0027F422 File Offset: 0x0027D622
		// (set) Token: 0x060052C3 RID: 21187 RVA: 0x0027F429 File Offset: 0x0027D629
		public bool CatchAccessDeniedException
		{
			get
			{
				return SPSecurity.CatchAccessDeniedException;
			}
			set
			{
				SPSecurity.CatchAccessDeniedException = value;
			}
		}

		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x060052C4 RID: 21188 RVA: 0x0027F431 File Offset: 0x0027D631
		// (set) Token: 0x060052C5 RID: 21189 RVA: 0x0027F43E File Offset: 0x0027D63E
		public bool AllowUnsafeUpdates
		{
			get
			{
				return this.Request.GetIgnoreCanary();
			}
			set
			{
				this.SetAllowUnsafeUpdates(value);
			}
		}

		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x060052C6 RID: 21190 RVA: 0x0027F447 File Offset: 0x0027D647
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPUserToken UserToken
		{
			get
			{
				return new SPUserToken(this.ImpersonatedUserToken);
			}
		}

		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x060052C7 RID: 21191 RVA: 0x0027F454 File Offset: 0x0027D654
		// (set) Token: 0x060052C8 RID: 21192 RVA: 0x0027F45C File Offset: 0x0027D65C
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public virtual bool IsPaired { get; set; }

		// Token: 0x1700172F RID: 5935
		// (get) Token: 0x060052C9 RID: 21193 RVA: 0x0027F465 File Offset: 0x0027D665
		// (set) Token: 0x060052CA RID: 21194 RVA: 0x0027F474 File Offset: 0x0027D674
		private bool MemberScopeRuleApplied
		{
			get
			{
				return (this.Flags2 & SPSite.SiteFlags2Field.MemberScopeRuleApplied) > (SPSite.SiteFlags2Field)0L;
			}
			set
			{
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.MemberScopeRuleApplied : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.MemberScopeRuleApplied, false);
			}
		}

		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x060052CB RID: 21195 RVA: 0x0027F488 File Offset: 0x0027D688
		// (set) Token: 0x060052CC RID: 21196 RVA: 0x0027F519 File Offset: 0x0027D719
		[ClientCallableProperty]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSite.SandboxedCodeActivationCapabilities SandboxedCodeActivationCapability
		{
			get
			{
				if (SPUserSolutionCollection.IsSandboxedCodeActivationAndExecutionBlocked())
				{
					return SPSite.SandboxedCodeActivationCapabilities.Disabled;
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return SPSite.SandboxedCodeActivationCapabilities.Check;
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				if (!properties.ContainsKey("SandboxedCodeActivationCapability"))
				{
					return SPSite.SandboxedCodeActivationCapabilities.Check;
				}
				string text = properties["SandboxedCodeActivationCapability"];
				if (string.IsNullOrEmpty(text) || string.Compare(SPSite.SandboxedCodeActivationCapabilities.Check.ToString(CultureInfo.InvariantCulture), text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return SPSite.SandboxedCodeActivationCapabilities.Check;
				}
				if (string.Compare(SPSite.SandboxedCodeActivationCapabilities.Enabled.ToString(CultureInfo.InvariantCulture), text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return SPSite.SandboxedCodeActivationCapabilities.Enabled;
				}
				return SPSite.SandboxedCodeActivationCapabilities.Disabled;
			}
			set
			{
			}
		}

		// Token: 0x060052CD RID: 21197 RVA: 0x0027F51C File Offset: 0x0027D71C
		internal void SetSandboxedCodeActivationCapability(SPSite.SandboxedCodeActivationCapabilities ability)
		{
			if (this.RootWeb.CurrentUser == null || !this.RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			SPPropertyBag properties = this.RootWeb.Properties;
			if (SPSite.SandboxedCodeActivationCapabilities.Check == ability)
			{
				properties["SandboxedCodeActivationCapability"] = SPSite.SandboxedCodeActivationCapabilities.Check.ToString(CultureInfo.InvariantCulture);
				ULS.SendTraceTag(7455763U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting SandboxedCodeActivationCapability to Check for site {0} in site subscription {1}", new object[]
				{
					this.ID,
					(this.SiteSubscription == null) ? "<none>" : this.SiteSubscription.Id.ToString()
				});
			}
			else if (SPSite.SandboxedCodeActivationCapabilities.Enabled == ability)
			{
				properties["SandboxedCodeActivationCapability"] = SPSite.SandboxedCodeActivationCapabilities.Enabled.ToString(CultureInfo.InvariantCulture);
				ULS.SendTraceTag(7455764U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting SandboxedCodeActivationCapability to Enabled for site {0} in site subscription {1}", new object[]
				{
					this.ID,
					(this.SiteSubscription == null) ? "<none>" : this.SiteSubscription.Id.ToString()
				});
			}
			else
			{
				properties["SandboxedCodeActivationCapability"] = SPSite.SandboxedCodeActivationCapabilities.Disabled.ToString(CultureInfo.InvariantCulture);
				ULS.SendTraceTag(7455765U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting SandboxedCodeActivationCapability to Disabled for site {0} in site subscription {1}", new object[]
				{
					this.ID,
					(this.SiteSubscription == null) ? "<none>" : this.SiteSubscription.Id.ToString()
				});
			}
			this.RootWeb.Properties.Update();
		}

		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x060052CE RID: 21198 RVA: 0x0027F6B4 File Offset: 0x0027D8B4
		private SPMemberScopeRulesManager MemberScopeRulesManager
		{
			get
			{
				if (!this.m_bMemberScopeRulesManagerInited)
				{
					this.m_MemberScopeRulesManager = SPMemberScopeRulesManager.GetSPMemberScopeRulesManager(this.SiteSubscription.Id);
					this.m_bMemberScopeRulesManagerInited = true;
				}
				return this.m_MemberScopeRulesManager;
			}
		}

		// Token: 0x060052CF RID: 21199 RVA: 0x0027F6E8 File Offset: 0x0027D8E8
		private void SetMemberScopeRuleAppliedUnsafe(bool value)
		{
			bool allowUnsafeUpdates = this.AllowUnsafeUpdates;
			try
			{
				this.AllowUnsafeUpdates = true;
				this.MemberScopeRuleApplied = value;
			}
			finally
			{
				this.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x060052D0 RID: 21200 RVA: 0x0027F724 File Offset: 0x0027D924
		// (set) Token: 0x060052D1 RID: 21201 RVA: 0x0027F788 File Offset: 0x0027D988
		internal SPMemberScopeRule MemberScopeRule
		{
			get
			{
				if (!this.m_bMemberScopeRuleInited)
				{
					if (!this.MemberScopeRuleApplied || this.MemberScopeRulesManager == null)
					{
						this.m_MemberScopeRule = null;
					}
					else
					{
						this.m_MemberScopeRule = this.MemberScopeRulesManager.GetRule(this.ID);
						if (this.m_MemberScopeRule == null)
						{
							this.SetMemberScopeRuleAppliedUnsafe(false);
						}
					}
					this.m_bMemberScopeRuleInited = true;
				}
				return this.m_MemberScopeRule;
			}
			set
			{
				if (this.MemberScopeRulesManager == null)
				{
					throw new NotSupportedException();
				}
				bool flag = false;
				if (value == null && this.MemberScopeRule != null)
				{
					flag = this.MemberScopeRulesManager.TryDeleteRule(this.ID);
				}
				else if (value != null && this.MemberScopeRule == null)
				{
					flag = this.MemberScopeRulesManager.TryAddOrUpdateRule(this.ID, value);
				}
				else if (value != null && this.MemberScopeRule != null)
				{
					flag = this.MemberScopeRulesManager.TryUpdateRule(this.ID, value);
				}
				if (!flag)
				{
					throw new InvalidOperationException();
				}
				this.MemberScopeRuleApplied = value != null;
				this.m_MemberScopeRule = value;
			}
		}

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x060052D2 RID: 21202 RVA: 0x0027F820 File Offset: 0x0027DA20
		private Guid? SiteMasterIdPrivate
		{
			get
			{
				if (!this.m_bSiteMasterIdInited)
				{
					if (this.RootWeb != null)
					{
						string text = this.RootWeb.AllProperties["vti_sitemasterid"] as string;
						if (text != null)
						{
							this.m_siteMasterId = new Guid?(Guid.ParseExact(text, "D"));
						}
					}
					this.m_bSiteMasterIdInited = true;
				}
				return this.m_siteMasterId;
			}
		}

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x060052D3 RID: 21203 RVA: 0x0027F880 File Offset: 0x0027DA80
		public Guid? SiteMasterId
		{
			get
			{
				Guid? guid = this.SiteMasterIdPrivate;
				if (guid != null && this.ID == guid)
				{
					guid = null;
				}
				return guid;
			}
		}

		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x060052D4 RID: 21204 RVA: 0x0027F8CC File Offset: 0x0027DACC
		public bool IsSiteMaster
		{
			get
			{
				if (this.m_bSiteMaster == null)
				{
					if (SPFeatureActivationContext.Current.ActivationPhase == SPFeatureActivationPhase.CreatingSiteMaster && this.ID == SPFeatureActivationContext.Current.SiteMasterId)
					{
						this.m_bSiteMaster = new bool?(true);
					}
					else
					{
						this.m_bSiteMaster = new bool?(this.SiteMasterIdPrivate == this.ID);
					}
				}
				return this.m_bSiteMaster.Value;
			}
		}

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x060052D5 RID: 21205 RVA: 0x0027F955 File Offset: 0x0027DB55
		internal bool IsOverQuota
		{
			get
			{
				if (!this.m_bQuotaPropertiesInited)
				{
					this.InitSite();
				}
				return this.StorageQuota > 0L && this.StorageUsed > this.StorageQuota;
			}
		}

		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x060052D6 RID: 21206 RVA: 0x0027F97F File Offset: 0x0027DB7F
		internal bool IsOverDiskWarning
		{
			get
			{
				if (!this.m_bQuotaPropertiesInited)
				{
					this.InitSite();
				}
				return this.m_DiskWarning > 0L && this.StorageUsed > this.m_DiskWarning;
			}
		}

		// Token: 0x17001738 RID: 5944
		// (get) Token: 0x060052D7 RID: 21207 RVA: 0x0027F9A9 File Offset: 0x0027DBA9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPServiceInstance SearchServiceInstance
		{
			get
			{
				return this.ContentDatabase.SearchServiceInstance;
			}
		}

		// Token: 0x060052D8 RID: 21208 RVA: 0x0027F9B6 File Offset: 0x0027DBB6
		[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
		private void SetAllowUnsafeUpdates(bool allowUnsafeUpdates)
		{
			this.Request.SetIgnoreCanary(allowUnsafeUpdates);
		}

		// Token: 0x060052D9 RID: 21209 RVA: 0x0027F9C4 File Offset: 0x0027DBC4
		[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true)]
		public SPWeb OpenWeb([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strUrl)
		{
			return this.OpenWeb(strUrl, true);
		}

		// Token: 0x060052DA RID: 21210 RVA: 0x0027F9CE File Offset: 0x0027DBCE
		[ClientCallableMethod(Name = "OpenWebUsingPath")]
		public SPWeb OpenWeb([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath path)
		{
			return this.OpenWeb(path, true);
		}

		// Token: 0x060052DB RID: 21211 RVA: 0x0027F9D8 File Offset: 0x0027DBD8
		public SPWeb OpenWeb(string strUrl, bool requireExactUrl)
		{
			if (strUrl == null)
			{
				throw new ArgumentNullException();
			}
			if (!this.IsValidWebUrl(strUrl))
			{
				throw new ArgumentException(SPResource.GetString("InvalidUrl", new object[] { strUrl }));
			}
			string text = this.MakeFullUrl(strUrl);
			return new SPWeb(this, text, requireExactUrl);
		}

		// Token: 0x060052DC RID: 21212 RVA: 0x0027FA24 File Offset: 0x0027DC24
		public SPWeb OpenWeb(SPResourcePath path, bool requireExactUrl)
		{
			if (null == path)
			{
				throw new ArgumentNullException();
			}
			if (!this.IsValidWebUrl(path.DecodedUrl))
			{
				throw new ArgumentException(SPResource.GetString("InvalidUrl", new object[] { path.DecodedUrl }));
			}
			SPResourcePath spresourcePath = this.MakeFullUrl(path);
			return new SPWeb(this, spresourcePath, requireExactUrl);
		}

		// Token: 0x060052DD RID: 21213 RVA: 0x0027FA7F File Offset: 0x0027DC7F
		public SPWeb OpenWeb()
		{
			return new SPWeb(this, this.DefaultPageUrl, false);
		}

		// Token: 0x060052DE RID: 21214 RVA: 0x0027FA90 File Offset: 0x0027DC90
		internal SPWeb OpenWeb(Guid gWebId, int mondoHint)
		{
			SPWeb spweb = null;
			string text = this.Request.GetWebUrl(this.ID, gWebId, this.DefaultPageUrl);
			bool flag = false;
			try
			{
				spweb = this.OpenWeb(text, mondoHint);
				string title = spweb.Title;
			}
			catch (FileNotFoundException)
			{
				flag = true;
			}
			catch (DirectoryNotFoundException)
			{
				flag = true;
			}
			catch (ArgumentException)
			{
				flag = true;
			}
			if (flag && spweb != null)
			{
				spweb.Close();
				spweb = null;
			}
			if (spweb == null || spweb.ID != gWebId)
			{
				this.Request.InvalidateWebIdCache(this.ID, gWebId);
				text = this.Request.GetWebUrl(this.ID, gWebId, this.DefaultPageUrl);
				spweb = new SPWeb(this, this.MakeFullUrl(text), true);
				spweb.SetMondoProcHint(mondoHint);
				string title2 = spweb.Title;
			}
			return spweb;
		}

		// Token: 0x060052DF RID: 21215 RVA: 0x0027FB6C File Offset: 0x0027DD6C
		internal SPWeb OpenWeb(string strUrl, int mondoHint)
		{
			if (strUrl == null)
			{
				throw new ArgumentNullException("strUrl");
			}
			if (!this.IsValidWebUrl(strUrl))
			{
				throw new ArgumentException(SPResource.GetString("InvalidUrl", new object[] { strUrl }));
			}
			SPWeb spweb = new SPWeb(this, this.MakeFullUrl(strUrl), true, false);
			spweb.SetMondoProcHint(mondoHint);
			return spweb;
		}

		// Token: 0x060052E0 RID: 21216 RVA: 0x0027FBC8 File Offset: 0x0027DDC8
		public SPWeb OpenWeb(string strUrl, SPSiteOpenWebOptions options)
		{
			SPWeb spweb = this.OpenWeb(strUrl);
			if (options.HasFlag(SPSiteOpenWebOptions.InitNavigationCache))
			{
				spweb.SetMondoProcHint(1042);
			}
			return spweb;
		}

		// Token: 0x060052E1 RID: 21217 RVA: 0x0027FBFC File Offset: 0x0027DDFC
		[ClientCallableMethod(Name = "OpenWebById")]
		public SPWeb OpenWeb(Guid gWebId)
		{
			return this.OpenWeb(gWebId, 0);
		}

		// Token: 0x060052E2 RID: 21218 RVA: 0x0027FC06 File Offset: 0x0027DE06
		internal void AddToOpenedWebs(SPWeb web)
		{
			if (this.m_openedWebs == null)
			{
				this.m_openedWebs = new SPWeakObjectHandleList<SPWeb>();
			}
			this.m_openedWebs.Add(web);
		}

		// Token: 0x060052E3 RID: 21219 RVA: 0x0027FC27 File Offset: 0x0027DE27
		internal void RemoveFromOpenedWebs(SPWeb web)
		{
			if (this.m_openedWebs != null)
			{
				this.m_openedWebs.Remove(web);
			}
		}

		// Token: 0x060052E4 RID: 21220 RVA: 0x0027FC40 File Offset: 0x0027DE40
		internal void RemoveDuplicateOpenedWebs(SPWeb webToKeep)
		{
			if (this.m_openedWebs != null)
			{
				List<SPWeb> list = new List<SPWeb>();
				foreach (SPWeb spweb in this.m_openedWebs)
				{
					if (spweb.WebVersion == 0U && spweb != webToKeep)
					{
						list.Add(spweb);
					}
				}
				foreach (SPWeb spweb2 in list)
				{
					this.m_openedWebs.Remove(spweb2);
				}
			}
		}

		// Token: 0x060052E5 RID: 21221 RVA: 0x0027FCEC File Offset: 0x0027DEEC
		internal SPWeb FindAnyOpenWeb()
		{
			return this.FindWebInOpenedWebs(Guid.Empty);
		}

		// Token: 0x060052E6 RID: 21222 RVA: 0x0027FCFC File Offset: 0x0027DEFC
		internal SPWeb FindWebInOpenedWebs(Guid gWebId)
		{
			SPWeb spweb = null;
			SPWeb spweb2 = null;
			if (this.m_openedWebs != null)
			{
				foreach (SPWeb spweb3 in this.m_openedWebs)
				{
					if (spweb3.PublicPropertiesInited && (gWebId == Guid.Empty || spweb3.ID == gWebId))
					{
						if (spweb3.PropertiesInited)
						{
							spweb = spweb3;
							break;
						}
						spweb2 = spweb3;
					}
				}
			}
			if (spweb == null && spweb2 != null)
			{
				spweb = spweb2;
			}
			return spweb;
		}

		// Token: 0x060052E7 RID: 21223 RVA: 0x0027FD88 File Offset: 0x0027DF88
		private SPWeb CreateWeb(string strUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid webId, Guid rootFolderId, bool createSystemCatalogs, Guid appInstanceId, string appWebDomainId)
		{
			SPWeb spweb3;
			using (new SPMonitoredScope("Creating SPWeb " + ((strTitle == null) ? "(NULL)" : strTitle), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0)
			}))
			{
				SPGlobal.ValidateWebName(strUrl, true, true);
				if (!this.IsValidWebUrl(strUrl))
				{
					throw new ArgumentException(SPResource.GetString("InvalidUrl", new object[] { strUrl }));
				}
				if (strUrl.StartsWith("/", StringComparison.Ordinal))
				{
					string text = strUrl.Substring(1);
					if (this.WebApplication.Prefixes.Contains(text) || this.WebApplication.WebService.HostHeaderPrefixes.Contains(text))
					{
						throw new SPException(SPResource.GetString("ContainsReservedName", new object[] { text }));
					}
				}
				bool allowUnsafeUpdates = this.AllowUnsafeUpdates;
				string text2 = this.MakeFullUrl(strUrl);
				SPRequest sprequest = this.GetSPRequest();
				sprequest.SetIgnoreCanary(allowUnsafeUpdates);
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					sprequest.CreateWeb(text2, strTitle, strDescription, nLCID, bCreateUniqueSubweb, ref appInstanceId, appWebDomainId, bConvertIfThere, ref webId, ref rootFolderId, createSystemCatalogs);
				}
				SPWeb spweb = new SPWeb(this, text2, true, sprequest);
				this.RemoveDuplicateOpenedWebs(spweb);
				spweb.AllowUnsafeUpdates = allowUnsafeUpdates;
				Guid id = spweb.ID;
				try
				{
					if (!string.IsNullOrEmpty(strWebTemplate))
					{
						spweb.ApplyWebTemplate(strWebTemplate);
					}
				}
				catch (Exception ex)
				{
					SPWeb.HandleWebCreationException(text2, spweb, ex);
					throw;
				}
				finally
				{
					spweb.Close();
					spweb = null;
					SPRequestManager.Instance.Release(sprequest);
				}
				SPWeb spweb2 = this.OpenWeb(id);
				try
				{
					spweb2.AllowUnsafeUpdates = allowUnsafeUpdates;
					SPWeb parentWeb = spweb2.ParentWeb;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						SPWeb.CopyPropertiesFromParentWebToWeb(parentWeb, spweb2, bCreateUniqueSubweb);
					}
					parentWeb.Close();
					ULS.SendTraceTag(1975265U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site and root web created at {0}. Setting NeedsUpgrade=false for the rootweb", new object[] { text2 });
					if (spweb2.Site.CompatibilityLevel < 15)
					{
						SPManager.Instance.NeedsUpgradeFalsePreviousVersion(spweb2);
					}
					else
					{
						SPManager.Instance.NeedsUpgradeFalse(spweb2);
					}
				}
				catch (Exception ex2)
				{
					SPWeb.HandleWebCreationException(text2, spweb, ex2);
					throw;
				}
				spweb3 = spweb2;
			}
			return spweb3;
		}

		// Token: 0x060052E8 RID: 21224 RVA: 0x00280058 File Offset: 0x0027E258
		private SPWeb CreateWeb(string strWebUrl)
		{
			SPWeb rootWeb = this.RootWeb;
			return this.CreateWeb(strWebUrl, null, null, rootWeb.Language, rootWeb.WebTemplate, false, false, Guid.Empty, Guid.Empty, true, Guid.Empty, null);
		}

		// Token: 0x060052E9 RID: 21225 RVA: 0x00280094 File Offset: 0x0027E294
		internal SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, bool bCreateUniqueSubweb, Guid webId, Guid rootFolderId, bool createSystemCatalogs, Guid appInstanceId, string appWebDomainId)
		{
			return this.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, null, bCreateUniqueSubweb, false, webId, rootFolderId, createSystemCatalogs, appInstanceId, appWebDomainId);
		}

		// Token: 0x060052EA RID: 21226 RVA: 0x002800BA File Offset: 0x0027E2BA
		public void GetSelfServiceSiteCreationSettings(out bool bIsSscEnabled, out bool bRequireSecondaryContact, out string strInclusionExclusions)
		{
			bIsSscEnabled = this.WebApplication.SelfServiceSiteCreationEnabled;
			bRequireSecondaryContact = this.WebApplication.RequireContactForSelfServiceSiteCreation;
			strInclusionExclusions = this.WebApplication.Prefixes.ToXmlString();
		}

		// Token: 0x060052EB RID: 21227 RVA: 0x002800E8 File Offset: 0x0027E2E8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, string quotaTemplate, SPSiteSubscription siteSubscription)
		{
			return this.SelfServiceCreateSite(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = this.ParentCompatibilityRange.DefaultCompatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = contactLogin,
				SecondaryContactName = contactName,
				SecondaryContactEmail = contactEmail,
				QuotaTemplate = quotaTemplate,
				SiteSubscription = siteSubscription
			});
		}

		// Token: 0x060052EC RID: 21228 RVA: 0x00280178 File Offset: 0x0027E378
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, string quotaTemplate, SPSiteSubscription siteSubscription)
		{
			return this.SelfServiceCreateSite(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = contactLogin,
				SecondaryContactName = contactName,
				SecondaryContactEmail = contactEmail,
				QuotaTemplate = quotaTemplate,
				SiteSubscription = siteSubscription
			});
		}

		// Token: 0x060052ED RID: 21229 RVA: 0x00280200 File Offset: 0x0027E400
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSite SelfServiceCreateSite(SPSiteCollectionAddParameters param)
		{
			Guid guid = new Guid("46C11F86-63DC-40C1-BB92-12BF28E80244");
			string text = "08/04/2016";
			string text2 = "SPSite.PreventAllowUnsafeUpdatesExceptionKillSwitch";
			if (!this.WebApplication.SelfServiceSiteCreationEnabled)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SscIsNotEnabled", new object[0]));
			}
			if (!string.IsNullOrEmpty(param.WebTemplate))
			{
				SPWebTemplateCollection webTemplates = this.GetWebTemplates(param.LCID, param.CompatibilityLevel);
				SPWebTemplate spwebTemplate = webTemplates[param.WebTemplate];
				if (spwebTemplate.IsHideInSelfServiceCreation)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "SscIsNotEnabledForTemplate", new object[0]));
				}
			}
			param.SSCRootWebUrl = this.Url;
			param.UseHostHeaderAsSiteName = this.HostHeaderIsSiteName;
			param.OverrideCompatibilityRestriction = false;
			if (param.WebTemplate != "GROUP#0" && string.IsNullOrEmpty(param.DenyPermMaskGroupId))
			{
				param.DenyPermMaskGroupId = "SSSCNoACP";
			}
			bool flag = SPKillSwitch.IsActivated(guid, text, text2);
			SPSite spsite;
			if (!flag)
			{
				ULS.SendTraceTag(19747537U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: Ensuring that AllowUnsafeUpdates is set to TRUE in RootWeb and Site levels *before* this.WebApplication.Sites.Add(param). isEnabledDoNotPreventAllowUnsafeUpdatesExceptionKillSwitch is [{0}]", new object[] { flag.ToString() });
				bool allowUnsafeUpdates = this.AllowUnsafeUpdates;
				this.AllowUnsafeUpdates = true;
				SPWeb spweb = null;
				bool flag2 = false;
				try
				{
					spweb = this.RootWeb;
					if (spweb != null)
					{
						flag2 = this.RootWeb.AllowUnsafeUpdates;
						if (!flag2)
						{
							this.RootWeb.AllowUnsafeUpdates = true;
							ULS.SendTraceTag(19747538U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: RootWeb.AllowSafeUpdates is updated to TRUE!");
						}
						else
						{
							ULS.SendTraceTag(19747539U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: RootWeb.AllowSafeUpdates is ALREADY TRUE. Skip setting of AllowUnsafeUpdates.");
						}
					}
					else
					{
						ULS.SendTraceTag(19747540U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: RootWeb is NULL. Skip setting of AllowUnsafeUpdates to TRUE.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19747541U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "[SpSite.SelfServiceCreateSite]:: Failed to open or set the RootWeb.AllowUnsafeUpdates to TRUE.  Swallowing this exception to revert to old behavior.  Exception Details [{0}]", new object[] { ex.ToString() });
				}
				spsite = this.WebApplication.Sites.Add(param);
				ULS.SendTraceTag(19747542U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: Successfully added site [{0}] to this.WebApplication.Sites.", new object[] { param.SiteUrl });
				this.AllowUnsafeUpdates = allowUnsafeUpdates;
				if (spweb != null)
				{
					this.RootWeb.AllowUnsafeUpdates = flag2;
				}
				ULS.SendTraceTag(19747543U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: AllowUnsafeUpdates is set back to its original value for ALL levels (RootWeb and Site) *after* this.WebApplication.Sites.Add(param).");
			}
			else
			{
				ULS.SendTraceTag(19747544U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "[SpSite.SelfServiceCreateSite]:: Reverting to old behavior. isEnabledDoNotPreventAllowUnsafeUpdatesExceptionKillSwitch is [{0}]", new object[] { flag.ToString() });
				spsite = this.WebApplication.Sites.Add(param);
			}
			return spsite;
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x002804A0 File Offset: 0x0027E6A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, string quotaTemplate)
		{
			return this.SelfServiceCreateSite(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = this.WebApplication.CompatibilityRange.DefaultCompatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = contactLogin,
				SecondaryContactName = contactName,
				SecondaryContactEmail = contactEmail,
				QuotaTemplate = quotaTemplate
			});
		}

		// Token: 0x060052EF RID: 21231 RVA: 0x00280530 File Offset: 0x0027E730
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, string quotaTemplate)
		{
			return this.SelfServiceCreateSite(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = contactLogin,
				SecondaryContactName = contactName,
				SecondaryContactEmail = contactEmail,
				QuotaTemplate = quotaTemplate
			});
		}

		// Token: 0x060052F0 RID: 21232 RVA: 0x002805B0 File Offset: 0x0027E7B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSite SelfServiceCreateSite(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail)
		{
			return this.SelfServiceCreateSite(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = this.WebApplication.CompatibilityRange.DefaultCompatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = contactLogin,
				SecondaryContactName = contactName,
				SecondaryContactEmail = contactEmail
			});
		}

		// Token: 0x060052F1 RID: 21233 RVA: 0x00280638 File Offset: 0x0027E838
		public string MakeFullUrl(string strUrl)
		{
			if (strUrl == null)
			{
				throw new ArgumentNullException("strUrl");
			}
			strUrl = strUrl.Trim();
			StringBuilder stringBuilder = new StringBuilder(512);
			if (strUrl.StartsWith("/"))
			{
				stringBuilder.Append(this.Protocol);
				stringBuilder.Append("//");
				stringBuilder.Append(this.HostName);
				if ((Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Protocol, "http:") && this.Port != 80) || (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Protocol, "https:") && this.Port != 443))
				{
					stringBuilder.Append(":");
					stringBuilder.Append(this.Port);
				}
				stringBuilder.Append(strUrl);
			}
			else
			{
				stringBuilder.Append(this.Url);
				if (strUrl != "")
				{
					stringBuilder.Append("/");
					stringBuilder.Append(strUrl);
				}
			}
			if (stringBuilder[stringBuilder.Length - 1] == '/')
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060052F2 RID: 21234 RVA: 0x00280750 File Offset: 0x0027E950
		internal SPResourcePath MakeFullUrl(SPResourcePath path)
		{
			return SPResourcePath.FromDecodedUrl(this.MakeFullUrl(SPResourcePath.GetDecodedUrlOrDefault(path)));
		}

		// Token: 0x060052F3 RID: 21235 RVA: 0x00280763 File Offset: 0x0027E963
		internal bool IsValidWebUrl(string strWebUrl)
		{
			return !strWebUrl.StartsWith("/") || Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strWebUrl, this.ServerRelativeUrl);
		}

		// Token: 0x060052F4 RID: 21236 RVA: 0x00280780 File Offset: 0x0027E980
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Delete()
		{
			this.Delete(false);
		}

		// Token: 0x060052F5 RID: 21237 RVA: 0x00280789 File Offset: 0x0027E989
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Delete(bool bDeleteADAccounts)
		{
			this.Delete(bDeleteADAccounts, false);
		}

		// Token: 0x060052F6 RID: 21238 RVA: 0x00280793 File Offset: 0x0027E993
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Delete(bool deleteADAccounts, bool gradualDelete)
		{
			this.Delete(deleteADAccounts, gradualDelete, false);
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x002807A0 File Offset: 0x0027E9A0
		internal void Delete(bool deleteADAccounts, bool gradualDelete, bool deleteIsForMigration)
		{
			bool flag = true;
			this.Delete(deleteADAccounts, gradualDelete, deleteIsForMigration, flag);
		}

		// Token: 0x060052F8 RID: 21240 RVA: 0x002807BC File Offset: 0x0027E9BC
		internal void Delete(bool deleteADAccounts, bool gradualDelete, bool deleteIsForMigration, bool checkComplianceFlags)
		{
			SPSiteDeleteFlags spsiteDeleteFlags = SPSiteDeleteFlags.None;
			if (deleteADAccounts)
			{
				spsiteDeleteFlags |= SPSiteDeleteFlags.DeleteADAccounts;
			}
			if (!gradualDelete)
			{
				spsiteDeleteFlags |= SPSiteDeleteFlags.ImmediateDelete;
			}
			if (deleteIsForMigration)
			{
				spsiteDeleteFlags |= SPSiteDeleteFlags.DeleteIsForMigration;
			}
			if (checkComplianceFlags)
			{
				spsiteDeleteFlags |= SPSiteDeleteFlags.CheckComplianceFlags;
			}
			this.Delete(spsiteDeleteFlags);
		}

		// Token: 0x060052F9 RID: 21241 RVA: 0x002807F0 File Offset: 0x0027E9F0
		internal void Delete(SPSiteDeleteFlags flags)
		{
			using (new SPMonitoredScope("SPSite Delete", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				bool flag = SPSiteDeleteFlags.None != (SPSiteDeleteFlags.DeleteADAccounts & flags);
				bool flag2 = SPSiteDeleteFlags.None == (SPSiteDeleteFlags.ImmediateDelete & flags);
				bool flag3 = (SPSiteDeleteFlags.ExpireInRecycleBin & flags) == SPSiteDeleteFlags.None && this.ContentDatabase.IsSiteRestoreCapable;
				bool flag4 = SPSiteDeleteFlags.None != (SPSiteDeleteFlags.DeleteIsForMigration & flags);
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"DeleteADAccounts",
						Convert.ToString(flag)
					},
					{
						"GradualDelete",
						Convert.ToString(flag2)
					},
					{
						"RecycleBinEnabled",
						Convert.ToString(flag3)
					},
					{
						"DeleteIsForMigration",
						Convert.ToString(flag4)
					}
				};
				SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.Remove", this.Url, dictionary);
				bool flag5 = SPSiteDeleteFlags.None != (SPSiteDeleteFlags.CheckComplianceFlags & flags);
				if (!flag5)
				{
					ULS.SendTraceTag(18643025U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Trying to Deleting of the app site at {0} (ID = {1}) without check compliance settings .", new object[]
					{
						this.Url,
						this.ID.ToString()
					});
				}
				if (flag2)
				{
					ULS.SendTraceTag(1647718452U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Scheduling the site at {0} (ID = {1}) for deletion and {2} AD accounts.", new object[]
					{
						this.Url,
						this.ID.ToString(),
						flag ? "deleting" : "not deleting"
					});
				}
				else
				{
					ULS.SendTraceTag(946155825U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Deleting the site at {0} and {1} AD accounts.", new object[]
					{
						this.Url,
						flag ? "deleting" : "not deleting"
					});
				}
				if ((this.Flags & SPSite.BitField.tenantAdministrationSite) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled) && !flag4)
				{
					SPTenantAdmin.RemoveTenantAdministrationSiteId(this.SiteSubscription);
				}
				this.Request.DeleteSite(this.Url, flag, flag2, flag3, flag4, flag5);
				this.ContentDatabase.UpdateSiteCount(this.ContentDatabase.CurrentSiteCount - 1);
				SPSite.InvalidateCacheEntry(new Uri(this.Url), this.ID);
				if (!flag2)
				{
					SPApp.SuperuserUninstallEntireSite(this.ID, this.SqlSession, this.ContentDatabase.Id);
				}
			}
		}

		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x060052FA RID: 21242 RVA: 0x00280A3C File Offset: 0x0027EC3C
		internal SqlSession SqlSession
		{
			get
			{
				if (this.m_sqlSession == null)
				{
					this.m_sqlSession = this.ContentDatabase.CreateSqlSessionForPartitionKey(this.PartitionKey, this.ContentDatabase.ConnectToUpgradeSnapshot, this.m_ReadOnlyIntent);
				}
				return this.m_sqlSession;
			}
		}

		// Token: 0x060052FB RID: 21243 RVA: 0x00280A74 File Offset: 0x0027EC74
		internal PersistentSqlSession CreatePersistentSqlSession()
		{
			return this.ContentDatabase.CreatePersistentSessionForPartitionKey(this.PartitionKey, this.m_ReadOnlyIntent);
		}

		// Token: 0x060052FC RID: 21244 RVA: 0x00280A8D File Offset: 0x0027EC8D
		internal TransactionalSqlSession CreateTransactionalSession()
		{
			return this.ContentDatabase.CreateTransactionalSessionForPartitionKey(this.PartitionKey, this.m_ReadOnlyIntent);
		}

		// Token: 0x1700173A RID: 5946
		// (get) Token: 0x060052FD RID: 21245 RVA: 0x00280AA8 File Offset: 0x0027ECA8
		internal SqlPartitionKey PartitionKey
		{
			get
			{
				return new SqlPartitionKey(this.ID)
				{
					PartitionType = SqlPartitionType.SiteId
				};
			}
		}

		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x060052FE RID: 21246 RVA: 0x00280AC9 File Offset: 0x0027ECC9
		internal bool HasRequest
		{
			get
			{
				return this.m_Request != null;
			}
		}

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x060052FF RID: 21247 RVA: 0x00280AD7 File Offset: 0x0027ECD7
		internal SPRequest Request
		{
			get
			{
				this.CheckImpersonationState();
				if (this.m_Request == null)
				{
					this.m_Request = this.GetSPRequest();
				}
				return this.m_Request;
			}
		}

		// Token: 0x06005300 RID: 21248 RVA: 0x00280AF9 File Offset: 0x0027ECF9
		internal void SetRequest(SPRequest request)
		{
			if (this.m_Request != null)
			{
				this.m_Request.Dispose();
			}
			this.m_Request = request;
		}

		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x06005302 RID: 21250 RVA: 0x00280B70 File Offset: 0x0027ED70
		// (set) Token: 0x06005301 RID: 21249 RVA: 0x00280B18 File Offset: 0x0027ED18
		internal bool AdministratorOperationMode
		{
			get
			{
				return this.m_bAdministratorOperationMode;
			}
			set
			{
				if (this.m_bAsAnonymous)
				{
					return;
				}
				if (this.m_bAdministratorOperationMode == value)
				{
					return;
				}
				if (SPSecurity.AuthenticationMode != AuthenticationMode.Windows)
				{
					return;
				}
				if (!this.WebApplication.Farm.CurrentUserIsAdministrator(true))
				{
					return;
				}
				this.m_bAdministratorOperationMode = value;
				if (this.m_bAdministratorOperationMode)
				{
					SPRequestContext.UnregisterSite(this);
				}
				this.Invalidate();
			}
		}

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x06005303 RID: 21251 RVA: 0x00280B78 File Offset: 0x0027ED78
		[Obsolete]
		internal SPVirtualServer VirtualServer
		{
			get
			{
				return new SPVirtualServer(this.WebApplication, this.m_Zone);
			}
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x06005304 RID: 21252 RVA: 0x00280B8B File Offset: 0x0027ED8B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPWebApplication WebApplication
		{
			get
			{
				if (this.m_WebApplication == null)
				{
					this.m_WebApplication = (SPWebApplication)this.m_ConfigurationDatabase.GetObject(this.m_ApplicationId);
				}
				return this.m_WebApplication;
			}
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x06005305 RID: 21253 RVA: 0x00280BBD File Offset: 0x0027EDBD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPSiteSubscription SiteSubscription
		{
			get
			{
				return this.m_Subscription;
			}
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x06005306 RID: 21254 RVA: 0x00280BC5 File Offset: 0x0027EDC5
		internal Guid SafeSubScriptionId
		{
			get
			{
				if (this.SiteSubscription == null)
				{
					return Guid.Empty;
				}
				return this.SiteSubscription.Id.Id;
			}
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x06005307 RID: 21255 RVA: 0x00280BE8 File Offset: 0x0027EDE8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPContentDatabase ContentDatabase
		{
			get
			{
				if (this.m_ContentDatabase == null)
				{
					SPWebApplication webApplication = this.WebApplication;
					ULS.ShipAssertTag(6897664U, ULSCat.msoulscat_WSS_Topology, webApplication != null, "webApplication must not be null", new object[0]);
					ULS.SendTraceTag(6956547U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Getting content database {0} from webApp {1} version {2}.", new object[] { this.m_ContentDatabaseId, webApplication.Id, webApplication.Version });
					SPContentDatabaseCollection contentDatabases = webApplication.ContentDatabases;
					ULS.ShipAssertTag(6897665U, ULSCat.msoulscat_WSS_Topology, contentDatabases != null, "contentDatabases must not be null", new object[0]);
					this.m_ContentDatabase = contentDatabases[this.m_ContentDatabaseId];
				}
				return this.m_ContentDatabase;
			}
		}

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x06005308 RID: 21256 RVA: 0x00280CB6 File Offset: 0x0027EEB6
		// (set) Token: 0x06005309 RID: 21257 RVA: 0x00280CBE File Offset: 0x0027EEBE
		public Guid ContentDatabaseId
		{
			get
			{
				return this.m_ContentDatabaseId;
			}
			internal set
			{
				if (this.m_ContentDatabaseId != value)
				{
					this.m_ContentDatabase = null;
					this.m_ContentDatabaseId = value;
				}
			}
		}

		// Token: 0x0600530A RID: 21258 RVA: 0x00280CDC File Offset: 0x0027EEDC
		private void SaveProps()
		{
			this.Request.SetSiteProps(this.Url, this.m_OwnerID, this.m_nSecondaryContactID);
		}

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x0600530B RID: 21259 RVA: 0x00280CFB File Offset: 0x0027EEFB
		// (set) Token: 0x0600530C RID: 21260 RVA: 0x00280D14 File Offset: 0x0027EF14
		internal string ComplianceAttribute
		{
			get
			{
				if (this.m_strComplianceAttribute == null)
				{
					this.InitSite();
				}
				return this.m_strComplianceAttribute;
			}
			set
			{
				if ((this.RootWeb.CurrentUser == null || this.RootWeb.CurrentUser.ID != 1073741823) && !this.IsExpectedAppPrincipal("80ccca67-54bd-44ab-8625-4b79c4dc7775"))
				{
					throw new UnauthorizedAccessException();
				}
				if (!this.ContentDatabase.SupportsComplianceAttribute)
				{
					throw new NotSupportedException();
				}
				if (value != null && value.Length > 255)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.m_strComplianceAttribute != value)
				{
					string text = ((value == null) ? string.Empty : value);
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSiteComplianceAttribute(new Guid?(this.SiteId), text))
					{
						this.SqlSession.ExecuteNonQuery(spsqlCommand);
						if (spsqlCommand.ReturnValue != 0)
						{
							ULS.SendTraceTag(22550239U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected return value from proc_SetSiteComplianceAttribute {0}", new object[] { spsqlCommand.ReturnValue });
							throw new InvalidOperationException();
						}
					}
					this.m_strComplianceAttribute = text;
				}
			}
		}

		// Token: 0x0600530D RID: 21261 RVA: 0x00280E24 File Offset: 0x0027F024
		internal void InitComplianceAttribute(string strComplianceAttribute)
		{
			if (strComplianceAttribute == null)
			{
				this.m_strComplianceAttribute = string.Empty;
				return;
			}
			this.m_strComplianceAttribute = strComplianceAttribute;
		}

		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x0600530E RID: 21262 RVA: 0x00280E3C File Offset: 0x0027F03C
		// (set) Token: 0x0600530F RID: 21263 RVA: 0x00280E58 File Offset: 0x0027F058
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPQuota Quota
		{
			get
			{
				if (this.m_Quota == null)
				{
					this.m_Quota = new SPQuota(this);
				}
				return this.m_Quota;
			}
			set
			{
				if (!SPFarm.LocalOrThrow.CurrentUserIsAdministrator() && this.CurrentUserIsTenantAdmin())
				{
					this.ApplyQuotaForSSC(value);
					return;
				}
				this.m_Quota = new SPQuota(this);
				this.m_Quota.InitializeFromClone(value);
				this.m_Quota.Update();
			}
		}

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x06005310 RID: 21264 RVA: 0x00280EA4 File Offset: 0x0027F0A4
		// (set) Token: 0x06005311 RID: 21265 RVA: 0x00280F03 File Offset: 0x0027F103
		internal bool IsSiteKeyEnabled
		{
			get
			{
				if (SPKillSwitch.IsActivated(new Guid("b7313e1b-20f0-4a08-8683-6cbb21f1c0f5"), "6/18/2017", "SiteKey Enabled on Site") || !this.ContentDatabase.SupportsNewSiteKeyNotification)
				{
					return SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(this.ID);
				}
				if (this.m_bIsSiteKeyEnabled == null)
				{
					this.InitSite();
				}
				return this.m_bIsSiteKeyEnabled.Value;
			}
			set
			{
				this.m_bIsSiteKeyEnabled = new bool?(value);
			}
		}

		// Token: 0x06005312 RID: 21266 RVA: 0x00280F11 File Offset: 0x0027F111
		internal void SetQuota(long storageMaxLevel, long storageWarningLevel, long diskUsed, ulong subSettingsCacheFlags, int rootWebTemplateId)
		{
			this.m_DiskUsed = diskUsed;
			this.m_DiskQuota = storageMaxLevel;
			this.m_DiskWarning = storageWarningLevel;
			this.m_subSettingsCacheFlags = (long)subSettingsCacheFlags;
			this.m_rootWebTemplateId = rootWebTemplateId;
			this.m_bQuotaPropertiesInited = true;
		}

		// Token: 0x06005313 RID: 21267 RVA: 0x00280F40 File Offset: 0x0027F140
		internal void ApplyQuotaForSSC(SPQuota quota)
		{
			this.Request.SetSiteQuota(this.DefaultPageUrl, quota.QuotaID, quota.StorageMaximumLevel, quota.StorageWarningLevel, quota.InvitedUserMaximumLevel, quota.UserCodeMaximumLevel, quota.UserCodeWarningLevel, true);
			this.m_Quota = null;
		}

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x06005314 RID: 21268 RVA: 0x00280F8A File Offset: 0x0027F18A
		[ClientCallable]
		public SPWeb RootWeb
		{
			get
			{
				if (this.m_rootWeb == null)
				{
					this.m_rootWeb = this.OpenWeb(this.ServerRelativeUrl);
					this.m_rootWebCreated = true;
				}
				return this.m_rootWeb;
			}
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x00280FB4 File Offset: 0x0027F1B4
		[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
		public SPResourcePath GetWebPath(Guid siteId, Guid webId)
		{
			SPSite spsite;
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				spsite = new SPSite(siteId, SPContext.Current.Site.Zone);
			}
			else
			{
				spsite = new SPSite(siteId);
			}
			SPResourcePath path;
			using (spsite)
			{
				if (spsite.SafeSubScriptionId != this.SafeSubScriptionId)
				{
					ULS.SendTraceTag(20231831U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Attempted cross tenant access from Tenant {0} to Tenant {1}. Request SiteId {2}", new object[] { this.SafeSubScriptionId, spsite.SafeSubScriptionId, siteId });
					throw new FileNotFoundException();
				}
				using (SPWeb spweb = spsite.OpenWeb(webId))
				{
					if (!spweb.DoesUserHavePermissions(SPBasePermissions.Open))
					{
						ULS.SendTraceTag(20231832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Current user does not have permission to SiteId {0}, WebId {1}", new object[] { siteId, webId });
						throw new FileNotFoundException();
					}
					path = spweb.Path;
				}
			}
			return path;
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x002810E0 File Offset: 0x0027F2E0
		internal void ResetRootWebOnDispose()
		{
			this.m_rootWeb = null;
			this.m_rootWebCreated = false;
		}

		// Token: 0x06005317 RID: 21271 RVA: 0x002810F0 File Offset: 0x0027F2F0
		internal void ResetRootWeb()
		{
			if (this.m_rootWebCreated && this.m_rootWeb != null)
			{
				this.m_rootWeb.Dispose();
			}
		}

		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x06005318 RID: 21272 RVA: 0x00281110 File Offset: 0x0027F310
		// (set) Token: 0x06005319 RID: 21273 RVA: 0x0028118C File Offset: 0x0027F38C
		[ClientCallableProperty(SetProperty = false)]
		public string LockIssue
		{
			get
			{
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return null;
				}
				if (this.lockIssue == "[uninitialized]" && this.RootWeb != null)
				{
					this.lockIssue = this.RootWeb.Properties["vti_lockissue"];
				}
				if (this.lockIssue == "[uninitialized]")
				{
					this.lockIssue = "";
				}
				return this.lockIssue;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (this.RootWeb != null)
				{
					if (value == null || value.Length <= 1024)
					{
						this.lockIssue = value;
					}
					else
					{
						this.lockIssue = value.Substring(0, 1024);
					}
					this.m_bitField = (SPSite.BitField)4294967295U;
					SPSite.BitField flags = this.Flags;
					bool flag = this.IsReadLocked || this.WriteLocked;
					if (flag)
					{
						this.SaveFlags(~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled), SPSite.BitField.writeLock | SPSite.BitField.readLock);
					}
					else
					{
						this.LogChange(SPChangeCollection.SPChangeTypeSQL.Modify, SPChangeCollection.SPChangeObjectType.Site);
					}
					this.RootWeb.Properties["vti_lockissue"] = this.lockIssue;
					this.RootWeb.Properties.Update();
					if (flag)
					{
						this.SaveFlags(flags, SPSite.BitField.writeLock | SPSite.BitField.readLock);
					}
				}
			}
		}

		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x0600531A RID: 21274 RVA: 0x00281240 File Offset: 0x0027F440
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public SPSite.UsageInfo Usage
		{
			get
			{
				if (this.ui.Storage == 0L)
				{
					this.ui.DiscussionStorage = 0L;
					this.Request.GetSiteUsageSummary(this.DefaultPageUrl, out this.ui.Storage, out this.ui.Bandwidth, out this.ui.Visits, out this.ui.Hits);
				}
				return this.ui;
			}
		}

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x0600531B RID: 21275 RVA: 0x002812AC File Offset: 0x0027F4AC
		public long StorageQuota
		{
			get
			{
				if (!this.m_bQuotaPropertiesInited)
				{
					this.InitSite();
				}
				return this.m_DiskQuota;
			}
		}

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x0600531C RID: 21276 RVA: 0x002812C2 File Offset: 0x0027F4C2
		public long StorageUsed
		{
			get
			{
				if (!this.m_bQuotaPropertiesInited)
				{
					this.InitSite();
				}
				return this.m_DiskUsed;
			}
		}

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x0600531D RID: 21277 RVA: 0x002812D8 File Offset: 0x0027F4D8
		[ClientCallableProperty(Name = "Usage", ExcludeFromDefaultRetrieve = true)]
		internal SPUsageInfo_Client Usage_Client
		{
			get
			{
				return new SPUsageInfo_Client(this.Usage, this.Quota);
			}
		}

		// Token: 0x0600531E RID: 21278 RVA: 0x002812EC File Offset: 0x0027F4EC
		internal long GetSecondStageRecycleBinStorageUsed()
		{
			SPContentDatabase contentDatabase = this.ContentDatabase;
			long num = 0L;
			using (SqlCommand sqlCommand = new SqlCommand("SELECT SecondStageDiskUsed FROM TVF_Sites_Id(@SiteId)"))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = this.ID;
				using (SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						num = sqlDataReader.GetInt64(0);
					}
				}
			}
			return num;
		}

		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x0600531F RID: 21279 RVA: 0x0028138C File Offset: 0x0027F58C
		// (set) Token: 0x06005320 RID: 21280 RVA: 0x002813B4 File Offset: 0x0027F5B4
		internal SPSite.BitField Flags
		{
			get
			{
				if (this.m_bitField == (SPSite.BitField)4294967295U)
				{
					this.m_bitField = (SPSite.BitField)this.Request.GetSiteFlags(this.DefaultPageUrl);
				}
				return this.m_bitField;
			}
			set
			{
				this.m_bitField = value;
			}
		}

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x06005321 RID: 21281 RVA: 0x002813BD File Offset: 0x0027F5BD
		// (set) Token: 0x06005322 RID: 21282 RVA: 0x002813E6 File Offset: 0x0027F5E6
		internal SPSite.SiteFlags2Field Flags2
		{
			get
			{
				if (this.m_siteFlags2 == SPSite.SiteFlags2Field.Invalid)
				{
					this.m_siteFlags2 = (SPSite.SiteFlags2Field)this.Request.GetSiteFlags2(this.DefaultPageUrl);
				}
				return this.m_siteFlags2;
			}
			set
			{
				if (this.ContentDatabase.SupportsAllSitesFlags2)
				{
					this.m_siteFlags2 = value;
					return;
				}
				if (value != (SPSite.SiteFlags2Field)0L)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x06005323 RID: 21283 RVA: 0x00281408 File Offset: 0x0027F608
		internal bool HasSiteScopedUserCustomActions
		{
			get
			{
				return ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled) != (this.Flags & SPSite.BitField.hasSiteScopedUserCustomActions);
			}
		}

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x06005324 RID: 21284 RVA: 0x0028141C File Offset: 0x0027F61C
		internal bool IsRootWebInitialized
		{
			get
			{
				return this.m_rootWeb != null;
			}
		}

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06005325 RID: 21285 RVA: 0x00281429 File Offset: 0x0027F629
		// (set) Token: 0x06005326 RID: 21286 RVA: 0x0028142C File Offset: 0x0027F62C
		[ClientCallable]
		[Obsolete("UIVersion is configured by deferred site upgrade.")]
		[SubsetCallableIncludeObsoleteMember]
		public bool UIVersionConfigurationEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17001752 RID: 5970
		// (get) Token: 0x06005327 RID: 21287 RVA: 0x0028142E File Offset: 0x0027F62E
		// (set) Token: 0x06005328 RID: 21288 RVA: 0x0028143C File Offset: 0x0027F63C
		public bool ReadLocked
		{
			get
			{
				return (this.Flags & SPSite.BitField.readLock) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				bool flag = this.IsCurrentUserFarmAdministrator();
				bool flag2 = !flag && !this.IsCurrentUserTenantAdmin();
				this.SaveFlags(value ? SPSite.BitField.readLock : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), SPSite.BitField.readLock, flag2, !flag && this.IsCurrentUserTenantAdmin());
				this.m_bitField = (SPSite.BitField)4294967295U;
			}
		}

		// Token: 0x17001753 RID: 5971
		// (get) Token: 0x06005329 RID: 21289 RVA: 0x00281484 File Offset: 0x0027F684
		// (set) Token: 0x0600532A RID: 21290 RVA: 0x002814B0 File Offset: 0x0027F6B0
		public bool IsReadLocked
		{
			get
			{
				bool flag = true;
				try
				{
					flag = this.ReadLocked;
				}
				catch (SPException)
				{
				}
				return flag;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.ReadLocked = value;
			}
		}

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x0600532B RID: 21291 RVA: 0x002814B9 File Offset: 0x0027F6B9
		// (set) Token: 0x0600532C RID: 21292 RVA: 0x002814C8 File Offset: 0x0027F6C8
		public bool WriteLocked
		{
			get
			{
				return (this.Flags & SPSite.BitField.writeLock) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				bool flag = this.IsCurrentUserFarmAdministrator();
				bool flag2 = !flag && !this.IsCurrentUserTenantAdmin();
				this.SaveFlags(value ? SPSite.BitField.writeLock : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), SPSite.BitField.writeLock, flag2, !flag && this.IsCurrentUserTenantAdmin());
				this.m_bitField = (SPSite.BitField)4294967295U;
			}
		}

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x0600532D RID: 21293 RVA: 0x0028150E File Offset: 0x0027F70E
		// (set) Token: 0x0600532E RID: 21294 RVA: 0x0028152E File Offset: 0x0027F72E
		[ClientCallableProperty(SetProperty = false)]
		public bool ReadOnly
		{
			get
			{
				return !this.ContentDatabase.IsAttachedToFarm || (this.Flags & SPSite.BitField.readOnlyLock) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.ReadOnlyMode = value;
			}
		}

		// Token: 0x0600532F RID: 21295 RVA: 0x00281538 File Offset: 0x0027F738
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void SetLockState(SiteLockState lockState)
		{
			switch (lockState)
			{
			case SiteLockState.Unlock:
				this.ReadOnly = false;
				this.ReadLocked = false;
				this.WriteLocked = false;
				this.ClearUpgradingFlag();
				return;
			case SiteLockState.NoAdditions:
				this.IsReadLocked = false;
				this.ReadOnly = false;
				this.WriteLocked = true;
				return;
			case SiteLockState.ReadOnly:
				this.IsReadLocked = false;
				this.WriteLocked = true;
				this.ReadOnly = true;
				return;
			case SiteLockState.NoAccess:
				this.ReadOnly = false;
				this.IsReadLocked = true;
				this.WriteLocked = true;
				return;
			default:
				throw new ArgumentException(SPResource.GetString("SPSite_LockState_InvalidValue", new object[0]));
			}
		}

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x06005330 RID: 21296 RVA: 0x002815D2 File Offset: 0x0027F7D2
		internal bool ShareByLinkCanBeEnabled
		{
			get
			{
				return (this.Flags & SPSite.BitField.shareByLinkEnabled) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled) && SPCollaborationTypesHelper.GuestSharingEnabledOnFarm() && this.SiteSubscription != null;
			}
		}

		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x06005331 RID: 21297 RVA: 0x002815FA File Offset: 0x0027F7FA
		internal long SubscriptionSettingsCacheFlags
		{
			get
			{
				if (!this.m_bQuotaPropertiesInited)
				{
					this.InitSite();
				}
				return this.m_subSettingsCacheFlags;
			}
		}

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x06005332 RID: 21298 RVA: 0x00281610 File Offset: 0x0027F810
		internal SPWebTemplate.WebTemplate RootWebTemplateId
		{
			get
			{
				if (!this.m_bQuotaPropertiesInited)
				{
					this.InitSite();
				}
				return (SPWebTemplate.WebTemplate)this.m_rootWebTemplateId;
			}
		}

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x06005333 RID: 21299 RVA: 0x00281626 File Offset: 0x0027F826
		// (set) Token: 0x06005334 RID: 21300 RVA: 0x00281629 File Offset: 0x0027F829
		[ClientCallableProperty(SetProperty = false)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool ShareByLinkEnabled
		{
			get
			{
				return false;
			}
			set
			{
				this.SaveFlags(value ? SPSite.BitField.shareByLinkEnabled : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), SPSite.BitField.shareByLinkEnabled, false);
				this.m_bitField = (SPSite.BitField)4294967295U;
			}
		}

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x06005335 RID: 21301 RVA: 0x00281649 File Offset: 0x0027F849
		internal bool MsFormsCanBeEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x06005336 RID: 21302 RVA: 0x0028164C File Offset: 0x0027F84C
		// (set) Token: 0x06005337 RID: 21303 RVA: 0x002816B4 File Offset: 0x0027F8B4
		[ClientCallableProperty]
		public bool ShareByEmailEnabled
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPSite.SharingCapabilityPropertyGetterKillSwitch, "02/02/2016", "SPIRON_NoSCinGM"))
				{
					return SPCollaborationTypesHelper.IsShareByEmailEnabled(this.Flags, this.SiteSubscription, this.HostHeaderIsSiteName, this.ServerRelativeUrl, this.WebApplication);
				}
				bool flag = (this.Flags & ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission)) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
				if (flag)
				{
					flag = SPCollaborationTypesHelper.IsShareByEmailUIEnabledOnSiteSubscription(this.SiteSubscription, this);
				}
				return flag;
			}
			set
			{
				this.SaveFlags(value ? (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission)) : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission), false);
				this.m_bitField = (SPSite.BitField)4294967295U;
				if (!value)
				{
					this.RemoveShareByEmailUsers();
				}
			}
		}

		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x06005338 RID: 21304 RVA: 0x002816E0 File Offset: 0x0027F8E0
		// (set) Token: 0x06005339 RID: 21305 RVA: 0x00281720 File Offset: 0x0027F920
		internal bool InternalShareByEmailEnabled
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPSite.SharingCapabilityPropertyGetterKillSwitch, "02/02/2016", "SPIRON_NoSCinGM"))
				{
					return SPCollaborationTypesHelper.IsInternalShareByEmailEnabled(this.Flags);
				}
				return (this.Flags & ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission)) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
			set
			{
				this.SaveFlags(value ? (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission)) : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission), false);
				this.m_bitField = (SPSite.BitField)4294967295U;
			}
		}

		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x0600533A RID: 21306 RVA: 0x00281740 File Offset: 0x0027F940
		// (set) Token: 0x0600533B RID: 21307 RVA: 0x00281768 File Offset: 0x0027F968
		public bool AllowGuestUserSignIn
		{
			get
			{
				return SPCollaborationTypesHelper.IsAllowGuestUserSignIn(this.Flags2, this.SiteSubscription, this.HostHeaderIsSiteName, this.ServerRelativeUrl, this.WebApplication);
			}
			set
			{
				bool allowGuestUserSignIn = this.AllowGuestUserSignIn;
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.AllowGuestUserSignIn : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.AllowGuestUserSignIn, false);
				if (!SPKillSwitch.IsActivated(SPSite.SpSiteMoveAuditAuthZenPolicyUpdateKillSwitch, "9/29/2017", "AuthZen_MoveAuditAuthZenPolicyUpdateToSharePointAuditRecord"))
				{
					SharePointAuditRecord.AuditAuthZenPolicyUpdate(allowGuestUserSignIn, value, SPAuditPolicy.AllowGuestUserSignIn.ToString(), SharePointAuditOperation.SharingPolicyChanged, this);
					return;
				}
				this.AuditAuthZenPolicyUpdate(allowGuestUserSignIn, value, SPAuditPolicy.AllowGuestUserSignIn.ToString(), SharePointAuditOperation.SharingPolicyChanged);
			}
		}

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x0600533C RID: 21308 RVA: 0x002817D1 File Offset: 0x0027F9D1
		// (set) Token: 0x0600533D RID: 21309 RVA: 0x002817D4 File Offset: 0x0027F9D4
		internal bool RestrictedDomainEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x0600533E RID: 21310 RVA: 0x002817D6 File Offset: 0x0027F9D6
		// (set) Token: 0x0600533F RID: 21311 RVA: 0x002817EC File Offset: 0x0027F9EC
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public bool ShowPeoplePickerSuggestionsForGuestUsers
		{
			get
			{
				return (this.Flags2 & SPSite.SiteFlags2Field.ShowPeoplePickerSuggestionsForGuestUsers) > (SPSite.SiteFlags2Field)0L;
			}
			set
			{
				bool showPeoplePickerSuggestionsForGuestUsers = this.ShowPeoplePickerSuggestionsForGuestUsers;
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.ShowPeoplePickerSuggestionsForGuestUsers : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.ShowPeoplePickerSuggestionsForGuestUsers, false);
				if (!SPKillSwitch.IsActivated(SPSite.SpSiteMoveAuditAuthZenPolicyUpdateKillSwitch, "9/29/2017", "AuthZen_MoveAuditAuthZenPolicyUpdateToSharePointAuditRecord"))
				{
					SharePointAuditRecord.AuditAuthZenPolicyUpdate(showPeoplePickerSuggestionsForGuestUsers, value, SPAuditPolicy.ShowPeoplePickerSuggestionsForGuestUsers.ToString(), SharePointAuditOperation.SharingPolicyChanged, this);
					return;
				}
				this.AuditAuthZenPolicyUpdate(showPeoplePickerSuggestionsForGuestUsers, value, SPAuditPolicy.ShowPeoplePickerSuggestionsForGuestUsers.ToString(), SharePointAuditOperation.SharingPolicyChanged);
			}
		}

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x06005340 RID: 21312 RVA: 0x0028185D File Offset: 0x0027FA5D
		// (set) Token: 0x06005341 RID: 21313 RVA: 0x0028186C File Offset: 0x0027FA6C
		[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
		public bool ThicketSupportDisabled
		{
			get
			{
				return (this.Flags2 & SPSite.SiteFlags2Field.ThicketSupportDisabled) > (SPSite.SiteFlags2Field)0L;
			}
			internal set
			{
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.ThicketSupportDisabled : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.ThicketSupportDisabled, false);
			}
		}

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x06005342 RID: 21314 RVA: 0x00281880 File Offset: 0x0027FA80
		// (set) Token: 0x06005343 RID: 21315 RVA: 0x0028188F File Offset: 0x0027FA8F
		internal bool AsyncFeatureActivationPending
		{
			get
			{
				return (this.Flags2 & SPSite.SiteFlags2Field.AsyncFeatureActivationPending) > (SPSite.SiteFlags2Field)0L;
			}
			set
			{
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.AsyncFeatureActivationPending : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.AsyncFeatureActivationPending, false);
			}
		}

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x06005344 RID: 21316 RVA: 0x002818A3 File Offset: 0x0027FAA3
		// (set) Token: 0x06005345 RID: 21317 RVA: 0x002818B6 File Offset: 0x0027FAB6
		internal bool ContentTypesAndFieldActivationPending
		{
			get
			{
				return (this.Flags2 & SPSite.SiteFlags2Field.ContentTypesAndFieldActivationPending) > (SPSite.SiteFlags2Field)0L;
			}
			set
			{
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.ContentTypesAndFieldActivationPending : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.ContentTypesAndFieldActivationPending, false);
			}
		}

		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x06005346 RID: 21318 RVA: 0x002818D2 File Offset: 0x0027FAD2
		// (set) Token: 0x06005347 RID: 21319 RVA: 0x002818E5 File Offset: 0x0027FAE5
		internal bool HasHighWriteVolume
		{
			get
			{
				return (this.Flags2 & SPSite.SiteFlags2Field.HighWriteVolume) > (SPSite.SiteFlags2Field)0L;
			}
			set
			{
				if (SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated)
				{
					return;
				}
				if (!this.ContentDatabase.SupportsHighVolumeWriteSites)
				{
					throw new NotSupportedException();
				}
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.HighWriteVolume : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.HighWriteVolume, false);
			}
		}

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x06005348 RID: 21320 RVA: 0x0028191C File Offset: 0x0027FB1C
		// (set) Token: 0x06005349 RID: 21321 RVA: 0x0028192F File Offset: 0x0027FB2F
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public bool CommentsOnSitePagesDisabled
		{
			get
			{
				return (this.Flags2 & SPSite.SiteFlags2Field.CommentsOnSitePagesDisabled) > (SPSite.SiteFlags2Field)0L;
			}
			set
			{
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.CommentsOnSitePagesDisabled : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.CommentsOnSitePagesDisabled, false);
			}
		}

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x0600534A RID: 21322 RVA: 0x0028194B File Offset: 0x0027FB4B
		internal bool EffectiveCommentsOnSitePagesDisabled
		{
			get
			{
				return this.CommentsOnSitePagesDisabled || SPCollaborationTypesHelper.GetCommentsOnSitePagesDisabled(this.SiteSubscription, true);
			}
		}

		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x0600534B RID: 21323 RVA: 0x00281963 File Offset: 0x0027FB63
		internal SPCommentsDisabledScope CommentsOnSitePagesDisabledScope
		{
			get
			{
				if (SPCollaborationTypesHelper.GetCommentsOnSitePagesDisabled(this.SiteSubscription, true))
				{
					return SPCommentsDisabledScope.Tenant;
				}
				if (this.CommentsOnSitePagesDisabled)
				{
					return SPCommentsDisabledScope.Site;
				}
				return SPCommentsDisabledScope.None;
			}
		}

		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x0600534C RID: 21324 RVA: 0x00281980 File Offset: 0x0027FB80
		[ClientCallableProperty]
		public bool ExternalSharingTipsEnabled
		{
			get
			{
				Guid guid = Guid.Empty;
				if (this.SiteSubscription != null)
				{
					guid = this.SiteSubscription.Id.Id;
				}
				return DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPNotificationBar, SPContext.Current, guid) && this.ShareByEmailEnabled && SPCollaborationTypesHelper.GetExternalSharingTipsEnabledInTenant(this.SiteSubscription);
			}
		}

		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x0600534D RID: 21325 RVA: 0x002819D4 File Offset: 0x0027FBD4
		internal bool CanOnlyShareToSiteMembers
		{
			get
			{
				bool flag2;
				using (new SPMonitoredScope("SPSite CanOnlyShareToSiteMembers", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					bool flag = true;
					foreach (object obj in this.AllWebs)
					{
						SPWeb spweb = (SPWeb)obj;
						if (spweb.MembersCanShare || spweb.RequestAccessEnabled)
						{
							flag = false;
						}
						spweb.Dispose();
					}
					foreach (object obj2 in this.RootWeb.SiteGroups)
					{
						SPGroup spgroup = (SPGroup)obj2;
						if (spgroup.AllowMembersEditMembership)
						{
							flag = false;
						}
					}
					flag2 = flag;
				}
				return flag2;
			}
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x00281AD0 File Offset: 0x0027FCD0
		internal void MakeSiteCanOnlyShareToSiteMembers()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "SiteId", this.ID },
				{
					"WebTemplate",
					this.RootWeb.WebTemplateId
				}
			};
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("MakeSiteCanOnlyShareToSiteMembers", TaggingUtilities.ReserveTag(7722883U), TaggingUtilities.ReserveTag(7722884U), TaggingUtilities.ReserveTag(7722885U), SPLogType.Diagnostic, dictionary))
			{
				foreach (object obj in this.AllWebs)
				{
					SPWeb spweb = (SPWeb)obj;
					spweb.MembersCanShare = false;
					if (spweb.RequestAccessEnabled)
					{
						spweb.OldRequestAccessEmail = spweb.RequestAccessEmail;
						spweb.RequestAccessEmail = string.Empty;
						ULS.SendTraceTag(9057694U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Disabled request access for Web = [{0}] of Site = [{1}]. SiteSubscription = [{2}]", new object[]
						{
							spweb.ID,
							this.ID,
							this.SiteSubscription.Id.Id
						});
					}
					spweb.Update();
					spweb.Dispose();
				}
				foreach (object obj2 in this.RootWeb.SiteGroups)
				{
					SPGroup spgroup = (SPGroup)obj2;
					spgroup.AllowMembersEditMembership = false;
					spgroup.Update();
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x0600534F RID: 21327 RVA: 0x00281CC0 File Offset: 0x0027FEC0
		// (set) Token: 0x06005350 RID: 21328 RVA: 0x00281D48 File Offset: 0x0027FF48
		[ClientCallableProperty]
		public bool DisableCompanyWideSharingLinks
		{
			get
			{
				if (this.RootWeb == null)
				{
					return true;
				}
				string text = null;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					text = this.RootWeb.AllProperties["SiteDisableCompanyWideSharingLinks"] as string;
				}
				return !string.IsNullOrEmpty(text) && text.ToUpperInvariant() == true.ToString(CultureInfo.InvariantCulture).ToUpperInvariant();
			}
			set
			{
				if (this.RootWeb == null)
				{
					return;
				}
				this.RootWeb.AllProperties["SiteDisableCompanyWideSharingLinks"] = value.ToString(CultureInfo.InvariantCulture).ToUpperInvariant();
				this.RootWeb.Update();
			}
		}

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x06005351 RID: 21329 RVA: 0x00281D84 File Offset: 0x0027FF84
		// (set) Token: 0x06005352 RID: 21330 RVA: 0x00281DA1 File Offset: 0x0027FFA1
		[ClientCallableProperty]
		public bool DisableAppViews
		{
			get
			{
				return this.RootWeb == null || (this.Flags2 & SPSite.SiteFlags2Field.DisableAppViews) > (SPSite.SiteFlags2Field)0L;
			}
			set
			{
				if (this.RootWeb == null)
				{
					return;
				}
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.DisableAppViews : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.DisableAppViews, false);
			}
		}

		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x06005353 RID: 21331 RVA: 0x00281DC6 File Offset: 0x0027FFC6
		// (set) Token: 0x06005354 RID: 21332 RVA: 0x00281DE3 File Offset: 0x0027FFE3
		[ClientCallableProperty]
		public bool DisableFlows
		{
			get
			{
				return this.RootWeb == null || (this.Flags2 & SPSite.SiteFlags2Field.DisableFlows) > (SPSite.SiteFlags2Field)0L;
			}
			set
			{
				if (this.RootWeb == null)
				{
					return;
				}
				this.SaveFlags2(value ? SPSite.SiteFlags2Field.DisableFlows : ((SPSite.SiteFlags2Field)0L), SPSite.SiteFlags2Field.DisableFlows, false);
			}
		}

		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x06005355 RID: 21333 RVA: 0x00281E08 File Offset: 0x00280008
		public bool ResourceQuotaWarningNotificationSent
		{
			get
			{
				return (this.Flags & SPSite.BitField.resourceWarnSent) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
		}

		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x06005356 RID: 21334 RVA: 0x00281E19 File Offset: 0x00280019
		public bool ResourceQuotaExceededNotificationSent
		{
			get
			{
				return (this.Flags & SPSite.BitField.resourceMaxSent) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
		}

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x06005357 RID: 21335 RVA: 0x00281E2A File Offset: 0x0028002A
		public bool ResourceQuotaExceeded
		{
			get
			{
				return (this.Flags & SPSite.BitField.resourceMaxLock) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
		}

		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x06005358 RID: 21336 RVA: 0x00281E3C File Offset: 0x0028003C
		// (set) Token: 0x06005359 RID: 21337 RVA: 0x00281E89 File Offset: 0x00280089
		internal bool UserSolutionActivated
		{
			get
			{
				if (this.m_userSolutionActivated != null)
				{
					return this.m_userSolutionActivated.Value;
				}
				SPSite.BitField bitField = this.m_bitField;
				if (bitField == (SPSite.BitField)4294967295U)
				{
					bitField = (SPSite.BitField)this.Request.GetSiteFlagsInternal(this.DefaultPageUrl);
				}
				return (bitField & SPSite.BitField.userSolutionActivated) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
			set
			{
				this.m_userSolutionActivated = new bool?(value);
			}
		}

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x0600535A RID: 21338 RVA: 0x00281E97 File Offset: 0x00280097
		public bool WarningNotificationSent
		{
			get
			{
				return (this.Flags & SPSite.BitField.diskWarningSent) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
		}

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x0600535B RID: 21339 RVA: 0x00281EA8 File Offset: 0x002800A8
		// (set) Token: 0x0600535C RID: 21340 RVA: 0x00281EE4 File Offset: 0x002800E4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[Obsolete("Use the SPSiteSubscription user account directory path.")]
		public string UserAccountDirectoryPath
		{
			get
			{
				if (!this.WebApplication.Farm.CurrentUserIsAdministrator(true))
				{
					throw new UnauthorizedAccessException();
				}
				return this.Request.GetUserAccountDirectoryPath(this.Url, false);
			}
			set
			{
				bool administratorOperationMode = this.AdministratorOperationMode;
				this.AdministratorOperationMode = true;
				try
				{
					this.Request.SetUserAccountDirectoryPath(this.Url, value);
				}
				finally
				{
					this.AdministratorOperationMode = administratorOperationMode;
				}
				this.InvalidateSite();
			}
		}

		// Token: 0x17001772 RID: 6002
		// (get) Token: 0x0600535D RID: 21341 RVA: 0x00281F34 File Offset: 0x00280134
		// (set) Token: 0x0600535E RID: 21342 RVA: 0x00281F45 File Offset: 0x00280145
		public bool SyndicationEnabled
		{
			get
			{
				return (this.Flags & SPSite.BitField.syndicationDisabled) == ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
			set
			{
				this.SaveFlags(value ? (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)) : SPSite.BitField.syndicationDisabled, SPSite.BitField.syndicationDisabled, false);
			}
		}

		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x0600535F RID: 21343 RVA: 0x00281F5E File Offset: 0x0028015E
		public bool AllowRssFeeds
		{
			get
			{
				return this.WebApplication.SyndicationEnabled && this.SyndicationEnabled;
			}
		}

		// Token: 0x06005360 RID: 21344 RVA: 0x00281F78 File Offset: 0x00280178
		public void RefreshEmailEnabledObjects()
		{
			foreach (object obj in this.AllWebs)
			{
				SPWeb spweb = (SPWeb)obj;
				List<SPList> list = new List<SPList>();
				foreach (object obj2 in spweb.Lists)
				{
					SPList splist = (SPList)obj2;
					if (splist.EmailAlias != null)
					{
						list.Add(splist);
					}
				}
				foreach (SPList splist2 in list)
				{
					try
					{
						splist2.SilentlyIgnoreUnavailableEmailAliases = true;
						splist2.RefreshEmailAlias();
						splist2.Update();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1630827830U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Refreshing e-mail alias for list id {0} failed with the following error: {1}", new object[]
						{
							splist2.InternalName,
							ex.ToString()
						});
					}
				}
			}
			foreach (object obj3 in this.RootWeb.SiteGroups)
			{
				SPGroup spgroup = (SPGroup)obj3;
				if (spgroup.DistributionGroupAlias != null)
				{
					spgroup.UpdateDistributionGroupProperties();
					spgroup.ResynchronizeDistributionGroup();
				}
			}
		}

		// Token: 0x06005361 RID: 21345 RVA: 0x0028212C File Offset: 0x0028032C
		internal void SetFlags(SPSite.BitField bitFlags)
		{
			this.SaveFlags(bitFlags, bitFlags);
		}

		// Token: 0x06005362 RID: 21346 RVA: 0x00282136 File Offset: 0x00280336
		internal void SaveFlags(SPSite.BitField bitFlags, SPSite.BitField bitMask)
		{
			this.SaveFlags(bitFlags, bitMask, true, false);
		}

		// Token: 0x06005363 RID: 21347 RVA: 0x00282142 File Offset: 0x00280342
		internal void SaveFlags(SPSite.BitField bitFlags, SPSite.BitField bitMask, bool requireCentralAdmin)
		{
			this.SaveFlags(bitFlags, bitMask, requireCentralAdmin, false);
		}

		// Token: 0x06005364 RID: 21348 RVA: 0x00282150 File Offset: 0x00280350
		internal void SaveFlags(SPSite.BitField bitFlags, SPSite.BitField bitMask, bool requireCentralAdmin, bool isTenantAdmin)
		{
			this.VerifyAttachState();
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			try
			{
				this.AuditSaveFlags(bitFlags, bitMask);
				this.AddSiteFlagsChangeUsageLog(bitMask.ToString(), (long)((ulong)(this.m_bitField & bitMask)), (long)((ulong)(bitFlags & bitMask)));
				this.Request.SetSiteFlags(this.Url, (uint)bitFlags, (uint)bitMask, requireCentralAdmin, isTenantAdmin);
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x06005365 RID: 21349 RVA: 0x002821C8 File Offset: 0x002803C8
		internal void SaveFlags2(SPSite.SiteFlags2Field bitFlags2, SPSite.SiteFlags2Field bitMask, bool requireCentralAdmin)
		{
			bool allowUnsafeUpdates = this.AllowUnsafeUpdates;
			this.VerifyAttachState();
			if (!this.ContentDatabase.SupportsAllSitesFlags2)
			{
				throw new NotSupportedException();
			}
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			if (allowUnsafeUpdates)
			{
				this.AllowUnsafeUpdates = true;
			}
			try
			{
				this.AddSiteFlagsChangeUsageLog(bitMask.ToString(), (long)(this.m_siteFlags2 & bitMask), (long)(bitFlags2 & bitMask));
				this.Request.SetSiteFlags2(this.Url, (ulong)((uint)bitFlags2), (ulong)((uint)bitMask), requireCentralAdmin);
				this.m_siteFlags2 = SPSite.SiteFlags2Field.Invalid;
				SPDocumentChangeProcessingJob.OnSiteFlags2Changed(this.ContentDatabase, bitFlags2, bitMask);
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x06005366 RID: 21350 RVA: 0x00282270 File Offset: 0x00280470
		private void AddSiteFlagsChangeUsageLog(string propertyName, long currentValue, long targetValue)
		{
			Guid guid = Guid.Empty;
			if (this.SiteSubscription != null && this.SiteSubscription.Id != null)
			{
				guid = this.SiteSubscription.Id.Id;
			}
			try
			{
				int num = -1;
				if (SPContext.IsCurrentContextInitialized)
				{
					SPWeb web = SPContext.Current.Web;
					if (web != null)
					{
						num = web.CurrentUser.ID;
					}
				}
				SiteFlagsUsageLog siteFlagsUsageLog = new SiteFlagsUsageLog((long)num, this.ID, this.Url, propertyName, currentValue, targetValue, SPSecurity.ProcessName, (long)SPSecurity.ProcessId);
				SPSimpleUsageEventLog.WriteLog(siteFlagsUsageLog);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24240651U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSite.AddSiteFlagsChangeUsageLog: error adding usage log, site subscription id:{0}, property name:{1}, old value:{2}, new value:{3}, exception:{4}.", new object[]
				{
					guid,
					propertyName,
					currentValue,
					targetValue,
					ex.ToString()
				});
			}
		}

		// Token: 0x06005367 RID: 21351 RVA: 0x00282360 File Offset: 0x00280560
		private void AuditSaveFlags(SPSite.BitField bitFlags, SPSite.BitField bitMask)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (!SPAuditLog.ShouldSuppressAuditOperation(SharePointAuditOperation.SharingPolicyChanged))
			{
				this.AuditSingleFlag(SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.ShareWithGuests, ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission), bitFlags, bitMask);
				this.AuditSingleFlag(SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.ShareUsingAnonymousLinks, SPSite.BitField.shareByLinkEnabled, bitFlags, bitMask);
			}
		}

		// Token: 0x06005368 RID: 21352 RVA: 0x00282394 File Offset: 0x00280594
		private void AuditSingleFlag(SharePointAuditOperation operation, SPAuditPolicy policy, SPSite.BitField auditFlag, SPSite.BitField bitFlags, SPSite.BitField bitMask)
		{
			if (!bitMask.HasFlag(auditFlag) || policy == SPAuditPolicy.None)
			{
				return;
			}
			bool flag = this.Flags.HasFlag(auditFlag);
			bool flag2 = bitFlags.HasFlag(auditFlag);
			if (flag == flag2)
			{
				ULS.SendTraceTag(17647776U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Skip auditing since SPSite flag being updated to same value. Flag: '{0}'. Value: '{1}'.", new object[] { auditFlag, flag });
				return;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			spauditContext.ModifiedProperties.Add(policy, flag, flag2, null);
			SharePointAuditRecord.WriteSiteItem(operation, this, spauditContext, false);
		}

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x06005369 RID: 21353 RVA: 0x00282436 File Offset: 0x00280636
		// (set) Token: 0x0600536A RID: 21354 RVA: 0x00282464 File Offset: 0x00280664
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPBasePermissions DenyPermissionsMask
		{
			get
			{
				if (!this.m_bDenyMaskInited)
				{
					this.m_maskDenyPermissions = (SPBasePermissions)this.Request.GetSiteDenyPermMask(this.Url);
					this.m_bDenyMaskInited = true;
				}
				return this.m_maskDenyPermissions;
			}
			set
			{
				this.Request.SetSiteDenyPermMask(this.Url, (ulong)value, false);
				this.m_maskDenyPermissions = value;
				this.m_bDenyMaskInited = true;
			}
		}

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x0600536B RID: 21355 RVA: 0x00282488 File Offset: 0x00280688
		// (set) Token: 0x0600536C RID: 21356 RVA: 0x002825C4 File Offset: 0x002807C4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid AadPassThroughPolicyId
		{
			get
			{
				if (!this.ContentDatabase.SupportsAadPassThroughPolicyId)
				{
					ULS.SendTraceTag(7135555U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSite.Get_AadPassThroughPolicyId: Cannot get AadPassThroughPolicyId because the ContentDB is not upgraded for site '{0}'.", new object[] { this.ID });
					return Guid.Empty;
				}
				if (this.m_aadPassThroughPolicyId == null)
				{
					try
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAadPassThroughPolicyId(new Guid?(this.SiteId)))
						{
							using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(spsqlCommand))
							{
								if (!sqlDataReader.Read())
								{
									throw new InvalidOperationException("Error in proc_GetWebPropertiesForAppWebs, no rowset returned.");
								}
								this.m_aadPassThroughPolicyId = new Guid?(sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7135556U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.Get_AadPassThroughPolicyId: Error retrieving value for site '{0}'. {1}", new object[] { this.ID, ex });
						throw;
					}
				}
				return this.m_aadPassThroughPolicyId.Value;
			}
			set
			{
				if (this.ContentDatabase.SupportsAadPassThroughPolicyId)
				{
					this.Request.SetAadPassThroughPolicyId(this.Url, value, false);
					this.m_aadPassThroughPolicyId = new Guid?(value);
					return;
				}
				ULS.SendTraceTag(7135557U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSite.Set_AadPassThroughPolicyId: Cannot set AadPassThroughPolicyId because the ContentDB is not upgraded for site '{0}'" + this.ID);
				if (value != Guid.Empty)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x0600536D RID: 21357 RVA: 0x00282637 File Offset: 0x00280837
		// (set) Token: 0x0600536E RID: 21358 RVA: 0x0028263E File Offset: 0x0028083E
		internal string AllowList
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x0600536F RID: 21359 RVA: 0x00282640 File Offset: 0x00280840
		// (set) Token: 0x06005370 RID: 21360 RVA: 0x00282647 File Offset: 0x00280847
		internal string DenyList
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x06005371 RID: 21361 RVA: 0x0028264C File Offset: 0x0028084C
		// (set) Token: 0x06005372 RID: 21362 RVA: 0x002826AC File Offset: 0x002808AC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string DenyPermissionsMaskGroupId
		{
			get
			{
				string text = null;
				if (Microsoft.SharePoint.Utilities.SPUtility.DenyPermMaskGroupIdEnabled())
				{
					if (!this.m_maskDenyPermissionsGroupIdInited)
					{
						this.m_maskDenyPermissionsGroupId = this.Request.GetSiteDenyPermMaskGroupId(this.Url);
						this.m_maskDenyPermissionsGroupIdInited = true;
					}
					text = this.m_maskDenyPermissionsGroupId;
				}
				else
				{
					ULS.SendTraceTag(4741265U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "DenyPermMaskGroupId is not enabled, nothing can be read from the database.");
				}
				return text;
			}
			set
			{
				if (Microsoft.SharePoint.Utilities.SPUtility.DenyPermMaskGroupIdEnabled())
				{
					this.Request.SetSiteDenyPermMaskGroupId(this.Url, value, false);
					this.m_maskDenyPermissionsGroupId = value;
					this.m_maskDenyPermissionsGroupIdInited = true;
					return;
				}
				ULS.SendTraceTag(4741266U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "DenyPermMaskGroupId is not enabled, nothing goes to the database.");
			}
		}

		// Token: 0x06005373 RID: 21363 RVA: 0x002826FC File Offset: 0x002808FC
		internal void CacheDenyMask(SPBasePermissions deny, uint minutesSinceDenyMaskUpdate, string denyPermMaskGroupId, bool isTenantStore)
		{
			this.m_maskDenyPermissionsGroupId = denyPermMaskGroupId;
			this.m_maskDenyPermissionsGroupIdInited = true;
			bool flag = false;
			bool flag2 = false;
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.NoACP, new KeyValuePair<string, string>[0]);
				if (expFeature != null && expFeature.Enabled && this.ContentDatabase.Farm != null && !this.ContentDatabase.Farm.ServerDebugFlags.Contains(111))
				{
					flag2 = true;
				}
			}
			ULS.SendTraceTag(3973458U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "For site '{0}' the NoACP flight is currently {1} enabled.", new object[]
			{
				this.Url,
				flag2 ? string.Empty : "not "
			}));
			double totalMinutes = this.WebApplication.WebService.DenyPermissionsMaskRefreshInterval.TotalMinutes;
			bool flag3 = minutesSinceDenyMaskUpdate > totalMinutes;
			ULS.SendTraceTag(3973459U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Concat(new object[]
			{
				"For site '",
				this.Url,
				"' the last DenyPermissionsMask occurred ",
				minutesSinceDenyMaskUpdate,
				" minutes ago. The service's refresh interval is ",
				(totalMinutes + 1.0).ToString(CultureInfo.InvariantCulture),
				" minutes."
			}));
			bool flag4 = (this.m_bitField & SPSite.BitField.readOnlyLock) != ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			ULS.SendTraceTag(3973460U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Concat(new string[]
			{
				"Site '",
				this.Url,
				"' is ",
				flag4 ? string.Empty : "not",
				" in a read-only state."
			}));
			bool flag5 = this.SiteSubscription != null;
			if (flag5 && SPSiteMaster.ShouldIgnoreSiteMasterSubscriptionSettings())
			{
				flag = this.SiteSubscription.Id.Id == SPSiteMaster.SiteMasterSubscriptionId;
			}
			ULS.SendTraceTag(4494864U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Concat(new string[]
			{
				"Site '",
				this.Url,
				"' has ",
				flag5 ? "a" : "NO",
				" subscription."
			}));
			ULS.SendTraceTag(5601093U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Concat(new string[]
			{
				"Site '",
				this.Url,
				"' is ",
				isTenantStore ? string.Empty : "not",
				" a tenant store."
			}));
			if (flag)
			{
				ULS.SendTraceTag(19800920U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site '" + this.Url + "' is a site master.");
			}
			else
			{
				ULS.SendTraceTag(19800921U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Site '" + this.Url + "' is not a site master.");
			}
			if (flag2 && flag3 && !flag4 && flag5 && !isTenantStore && (!flag || !SPSiteMaster.ShouldIgnoreSiteMasterSubscriptionSettings()))
			{
				ULS.SendTraceTag(3973461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Decided to re-cache the DenyPermissionMask for site '" + this.Url + "'");
				string text = null;
				string text2 = null;
				SPSelfServiceCreateHelper.GetPortalUrlForTenant(this.SiteSubscription, out text);
				SPSelfServiceCreateHelper.GetParentSiteUrlFromTenant(this.SiteSubscription, out text2);
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = text2.TrimStart(new char[] { '/' });
				}
				string text3 = text + text2;
				ULS.SendTraceTag(3973462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The SSSC URL is '" + text3 + "'");
				string text4 = deny.ToString();
				bool flag6 = false;
				SPBasePermissions spbasePermissions;
				if (!SPKillSwitch.IsActivated(SPSiteSubscriptionCache.SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch, "05/04/2017", "SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch"))
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(this.SiteSubscription, true);
					spbasePermissions = SPCollaborationTypesHelper.GetACPAdjustedPermissionsForSite(settings, this.SiteSubscription, this, deny, out flag6, text3, this.DenyPermissionsMaskGroupId);
				}
				else
				{
					spbasePermissions = SPCollaborationTypesHelper.GetACPAdjustedPermissionsForSite(this.SiteSubscription, this, deny, out flag6, text3, this.DenyPermissionsMaskGroupId);
				}
				string text5 = spbasePermissions.ToString();
				if (text5 != text4)
				{
					ULS.SendTraceTag(3973463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, string.Concat(new string[] { "For site '", this.Url, "' the DenyPermissionsMask changed from '", text4, "' to '", text5, "'" }));
				}
				else
				{
					ULS.SendTraceTag(3973464U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, string.Concat(new string[] { "For site '", this.Url, "' the DenyPermissionsMask is unchanged: '", text4, "'" }));
				}
				if (flag6)
				{
					ULS.SendTraceTag(4494865U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The interpretation of the site subscription is valid for site '" + this.Url);
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						bool allowUnsafeUpdates = this.AllowUnsafeUpdates;
						try
						{
							this.AllowUnsafeUpdates = true;
							using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
							{
								this.Request.SetSiteDenyPermMask(this.Url, (ulong)spbasePermissions, true);
							}
							this.m_maskDenyPermissions = spbasePermissions;
							this.m_bDenyMaskInited = true;
							ULS.SendTraceTag(3973465U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Successfully re-cached the DenyPermissionMask for site '" + this.Url);
						}
						catch (Exception ex)
						{
							try
							{
								ULS.SendTraceTag(4060639U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Exception encountered while updating the DenyPermissionsMask" + ex.ToString());
							}
							catch
							{
							}
						}
						finally
						{
							this.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
						return;
					}
				}
				ULS.SendTraceTag(4494866U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The interpretation of the site subscription is NOT valid for site '" + this.Url);
				return;
			}
			this.m_maskDenyPermissions = deny;
			this.m_bDenyMaskInited = true;
		}

		// Token: 0x06005374 RID: 21364 RVA: 0x00282D58 File Offset: 0x00280F58
		internal bool ConfirmUsage(bool fDisableDeadSiteCheck)
		{
			this.Request.ConfirmUsage(this.Url, fDisableDeadSiteCheck);
			return true;
		}

		// Token: 0x06005375 RID: 21365 RVA: 0x00282D6D File Offset: 0x00280F6D
		public bool ConfirmUsage()
		{
			return this.ConfirmUsage(false);
		}

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x06005376 RID: 21366 RVA: 0x00282D76 File Offset: 0x00280F76
		public DateTime CertificationDate
		{
			get
			{
				if (!this.m_bDWInited)
				{
					this.Request.GetDeadWebInfo(this.Url, out this.m_dtDWCertification, out this.m_nDWNotificationCount);
					this.m_bDWInited = true;
				}
				return this.m_dtDWCertification;
			}
		}

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x06005377 RID: 21367 RVA: 0x00282DAA File Offset: 0x00280FAA
		public short DeadWebNotificationCount
		{
			get
			{
				if (!this.m_bDWInited)
				{
					this.Request.GetDeadWebInfo(this.Url, out this.m_dtDWCertification, out this.m_nDWNotificationCount);
					this.m_bDWInited = true;
				}
				return this.m_nDWNotificationCount;
			}
		}

		// Token: 0x06005378 RID: 21368 RVA: 0x00282DE0 File Offset: 0x00280FE0
		[Obsolete("SPSite.StorageManagementInformation is expensive; avoid using it.")]
		public DataTable StorageManagementInformation(SPSite.StorageManagementInformationType ltVar, SPSite.StorageManagementSortOrder sordVar, SPSite.StorageManagementSortedOn soVar, uint nMaxResults)
		{
			DataTable dataTable = null;
			switch (ltVar)
			{
			case SPSite.StorageManagementInformationType.List:
				this.GetSortedListInformation(SPSite.ListType.List, soVar, sordVar, nMaxResults, out dataTable);
				break;
			case SPSite.StorageManagementInformationType.DocumentLibrary:
				this.GetSortedListInformation(SPSite.ListType.DocumentLibrary, soVar, sordVar, nMaxResults, out dataTable);
				break;
			case SPSite.StorageManagementInformationType.Document:
				this.GetSortedDocInformation(soVar, sordVar, nMaxResults, out dataTable);
				break;
			default:
				throw new Exception();
			}
			return dataTable;
		}

		// Token: 0x06005379 RID: 21369 RVA: 0x00282E3C File Offset: 0x0028103C
		private void GetSortedListInformation(SPSite.ListType ltVar, SPSite.StorageManagementSortedOn soVar, SPSite.StorageManagementSortOrder sordVar, uint nMaxResults, out DataTable dataTable)
		{
			uint num = 0U;
			if (sordVar == SPSite.StorageManagementSortOrder.Increasing)
			{
				num |= 16U;
			}
			if (soVar == SPSite.StorageManagementSortedOn.Size)
			{
				num = num;
			}
			else
			{
				num |= 3U;
			}
			object obj;
			this.RootWeb.Request.GetSiteItemSizes(this.RootWeb.Url, (uint)ltVar, num, nMaxResults, out obj);
			object[,] array = (object[,])obj;
			SPSite.StorageManagementListColumns storageManagementListColumns = SPSite.StorageManagementListColumns.Size;
			if (array != null)
			{
				Microsoft.SharePoint.Utilities.SPUtility.LoadDataTable(storageManagementListColumns.GetType(), ref array, out dataTable);
				return;
			}
			dataTable = new DataTable();
		}

		// Token: 0x0600537A RID: 21370 RVA: 0x00282EAC File Offset: 0x002810AC
		private void GetSortedDocInformation(SPSite.StorageManagementSortedOn soVar, SPSite.StorageManagementSortOrder sordVar, uint nMaxResults, out DataTable dataTable)
		{
			uint num = 0U;
			if (sordVar == SPSite.StorageManagementSortOrder.Increasing)
			{
				num |= 16U;
			}
			if (soVar == SPSite.StorageManagementSortedOn.Size)
			{
				num = num;
			}
			else
			{
				num |= 1U;
			}
			object obj;
			this.RootWeb.Request.GetSiteItemSizes(this.RootWeb.Url, 0U, num, nMaxResults, out obj);
			object[,] array = (object[,])obj;
			SPSite.StorageManagementDocColumns storageManagementDocColumns = SPSite.StorageManagementDocColumns.TotalSize;
			if (array != null)
			{
				Microsoft.SharePoint.Utilities.SPUtility.LoadDataTable(storageManagementDocColumns.GetType(), ref array, out dataTable);
				return;
			}
			dataTable = new DataTable();
		}

		// Token: 0x0600537B RID: 21371 RVA: 0x00282F1C File Offset: 0x0028111C
		private void RemoveShareByEmailUsers()
		{
			List<int> list = new List<int>();
			int num = this.Owner.ID;
			foreach (object obj in this.RootWeb.SiteUsers)
			{
				SPUser spuser = (SPUser)obj;
				if (spuser.IsShareByEmailGuestUser)
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOneDriveForGuestUsers) && num == spuser.ID && this.RootWeb.SiteAdministrators.Count > 1)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("Site Url:", this.Url);
						dictionary.Add("Current Owner:", spuser.LoginName);
						using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveShareByEmailUsers Encountered Owner Change for Site. Current Owner is an external User", TaggingUtilities.ReserveTag(8778387U), TaggingUtilities.ReserveTag(8778388U), TaggingUtilities.ReserveTag(8778389U), SPLogType.Diagnostic, dictionary))
						{
							try
							{
								spuser.IsSiteAdmin = false;
								spuser.Update();
								using (SPSite spsite = new SPSite(this.Url))
								{
									num = spsite.Owner.ID;
								}
								spreliabilityMonitor.Success(dictionary);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(8778390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RemoveShareByEmailUsers: Error when changing owner for site [{0}]. Current Owner:[{1}]. Exception:{2}", new object[] { this.Url, spuser.LoginName, ex.Message });
								spreliabilityMonitor.UnexpectedFailure(ex, dictionary);
								throw ex;
							}
						}
					}
					list.Add(spuser.ID);
				}
			}
			if (list.Count > 0)
			{
				this.RootWeb.SiteUsers.RemoveCollection(list.ToArray());
			}
		}

		// Token: 0x0600537C RID: 21372 RVA: 0x0028313C File Offset: 0x0028133C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPStorageMetricsResult GetStorageMetrics(string rootPath, SPSite.StorageMetricsOrderByColumn sortColumn, bool bOrderAscending)
		{
			if (rootPath == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidPath", new object[] { rootPath }));
			}
			rootPath = rootPath.Trim();
			if (rootPath.StartsWith("/", StringComparison.Ordinal))
			{
				rootPath = rootPath.Substring(1);
			}
			string text = this.ServerRelativeUrl.Substring(1);
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
			{
				text,
				(!string.IsNullOrEmpty(rootPath) && !string.IsNullOrEmpty(text)) ? "/" : "",
				rootPath
			});
			DataTable dataTable = null;
			uint num = 0U;
			uint num2 = 0U;
			object obj;
			object obj2;
			this.RootWeb.Request.GetStorageMetrics(text2, (uint)sortColumn, bOrderAscending, out num, out obj, out num2, out obj2);
			Dictionary<string, string> dictionary = null;
			if (obj2 != null && num2 > 0U)
			{
				dictionary = new Dictionary<string, string>();
				DataTable dataTable2 = new DataTable();
				dataTable2.Locale = CultureInfo.InvariantCulture;
				dataTable2.Columns.Add("Url", typeof(string));
				dataTable2.Columns.Add("Title", typeof(string));
				object[,] array = (object[,])obj2;
				Microsoft.SharePoint.Utilities.SPUtility.LoadDataTable(ref array, ref dataTable2, (int)num2);
				for (int i = 0; i < (int)num2; i++)
				{
					string text3 = (string)dataTable2.Rows[i][0];
					int num3 = ((text3.Length > text.Length && text.Length > 0) ? (text.Length + 1) : text.Length);
					dictionary.Add(text3.Substring(num3), (string)dataTable2.Rows[i][1]);
				}
			}
			SPStorageMetricsResult spstorageMetricsResult = null;
			if (obj != null && num > 0U)
			{
				dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				string[] names = Enum.GetNames(typeof(SPStorageMetricsItem.StorageMetricsColumns));
				for (int j = 0; j < names.Length; j++)
				{
					dataTable.Columns.Add(names[j], SPStorageMetricsItem.StorageMetricsColumnTypes[j]);
				}
				object[,] array2 = (object[,])obj;
				Microsoft.SharePoint.Utilities.SPUtility.LoadDataTable(ref array2, ref dataTable, (int)num);
				spstorageMetricsResult = new SPStorageMetricsResult(rootPath, dataTable, dictionary);
			}
			return spstorageMetricsResult;
		}

		// Token: 0x1700177B RID: 6011
		// (get) Token: 0x0600537D RID: 21373 RVA: 0x00283372 File Offset: 0x00281572
		[ClientCallable]
		public SPRecycleBinItemCollection RecycleBin
		{
			get
			{
				return new SPRecycleBinItemCollection(this, SPRecycleBinType.SiteRecycleBin);
			}
		}

		// Token: 0x0600537E RID: 21374 RVA: 0x0028337B File Offset: 0x0028157B
		public void GetRecycleBinStatistics(out int itemCount, out long size)
		{
			this.Request.GetAdminRecycleBinStatistics(this.DefaultPageUrl, out itemCount, out size);
		}

		// Token: 0x0600537F RID: 21375 RVA: 0x00283390 File Offset: 0x00281590
		private bool IsRecycleBinEmpty()
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_IsRecycleBinEmpty(new Guid?(this.SiteId)))
			{
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue == 1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005380 RID: 21376 RVA: 0x002833EC File Offset: 0x002815EC
		[ClientCallableMethod(Name = "GetRecycleBinItems", OperationType = OperationType.Read)]
		internal SPRecycleBinItemCollection GetRecycleBinItems_Client(string pagingInfo, int rowLimit, bool isAscending, SPRecycleBinOrderBy orderBy, SPRecycleBinItemState itemState)
		{
			SPRecycleBinQuery sprecycleBinQuery = SPWeb.CreateRecycleBinQuery(pagingInfo, rowLimit, isAscending, orderBy, itemState);
			return this.GetRecycleBinItems(sprecycleBinQuery);
		}

		// Token: 0x06005381 RID: 21377 RVA: 0x0028340D File Offset: 0x0028160D
		public SPRecycleBinItemCollection GetRecycleBinItems(SPRecycleBinQuery query)
		{
			return SPRecycleBinUtility.GetRecycleBinItems(this, null, query);
		}

		// Token: 0x06005382 RID: 21378 RVA: 0x00283417 File Offset: 0x00281617
		private static bool EnablePagedGroupQueries(SPContentDatabase db)
		{
			return db.SupportsPagedGroupQueries;
		}

		// Token: 0x06005383 RID: 21379 RVA: 0x00283420 File Offset: 0x00281620
		internal static List<SPSite.ScopeInfo> GetWebAndListIdsForPrincipal(Guid siteID, int principalId, SqlSession session, ref bool hasRoleAssignmentAtRootWeb)
		{
			List<SPSite.ScopeInfo> list = new List<SPSite.ScopeInfo>();
			using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_SecGetWebAndListIdsForPrincipal(new Guid?(siteID), new int?(principalId), new long?(50L)))
			{
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						hasRoleAssignmentAtRootWeb = sqlDataReader.GetBoolean(0);
					}
					if (!hasRoleAssignmentAtRootWeb && sqlDataReader.NextResult())
					{
						while (sqlDataReader.Read())
						{
							SPSite.ScopeInfo scopeInfo = new SPSite.ScopeInfo();
							scopeInfo.WebId = sqlDataReader.GetGuid(0);
							if (DBNull.Value != sqlDataReader[1])
							{
								scopeInfo.ListId = new Guid?(sqlDataReader.GetGuid(1));
							}
							list.Add(scopeInfo);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06005384 RID: 21380 RVA: 0x002834F0 File Offset: 0x002816F0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void Search_GetXml(XmlTextWriter w, bool fEnumerate, SPChangeToken changeToken)
		{
			if (SPKillSwitch.IsActivated(SPSite.ThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content") || !this.IsSiteMaster)
			{
				w.WriteStartElement("Site");
				w.WriteStartElement("Metadata");
				w.WriteAttributeString("SiteSubscriptionId", ((this.SiteSubscription != null) ? this.SiteSubscription.Id : Guid.Empty).ToString());
				DateTime dateTime = ((DateTime.Compare(this.LastContentModifiedDate, this.LastSecurityModifiedDate) > 0) ? this.LastContentModifiedDate : this.LastSecurityModifiedDate);
				w.WriteAttributeString("URL", this.Url);
				w.WriteAttributeString("ID", this.ID.ToString("B"));
				w.WriteAttributeString("LastModified", dateTime.ToString("u"));
				w.WriteAttributeString("ContentDatabaseId", this.ContentDatabase.Id.ToString("B"));
				w.WriteAttributeString("WebApplicationId", this.WebApplication.Id.ToString("B"));
				SPWeb rootWeb = this.RootWeb;
				w.WriteAttributeString("PortalURL", rootWeb.PortalUrl);
				w.WriteAttributeString("UserProfileGUID", this.RootWeb.Properties["urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID"]);
				w.WriteAttributeString("RootWebId", this.RootWeb.ID.ToString("B"));
				w.WriteAttributeString("ChangeId", (changeToken != null) ? changeToken.ToString() : this.CurrentChangeToken.ToString());
				w.WriteAttributeString("SiteTemplate", rootWeb.WebTemplate);
				w.WriteAttributeString("SiteTemplateId", rootWeb.WebTemplateId.ToString(CultureInfo.InvariantCulture));
				if (rootWeb.AllProperties != null && rootWeb.AllProperties.ContainsKey("GroupId"))
				{
					string text = (string)rootWeb.AllProperties["GroupId"];
					w.WriteAttributeString("GroupId", text);
				}
				w.WriteAttributeString("ShareByEmailEnabled", this.ShareByEmailEnabled.ToString());
				w.WriteAttributeString("DomainList", this.GetDomainList());
				if (this.RestrictedToRegion != null)
				{
					w.WriteAttributeString("RestrictedToRegion", this.RestrictedToRegion.Value.ToString());
				}
				w.WriteAttributeString("ComplianceAttribute", this.ComplianceAttribute);
				if (this.HubSiteId != Guid.Empty)
				{
					w.WriteAttributeString("DepartmentId", this.HubSiteId.ToString("B"));
				}
				w.WriteAttributeString("IsHubSite", this.IsHubSite.ToString(CultureInfo.InvariantCulture));
				if (!string.IsNullOrEmpty(this.GeoLocation))
				{
					w.WriteAttributeString("GeoLocation", this.GeoLocation);
				}
				w.WriteAttributeString("NoIndex", (this.IsSiteMaster || this.RootWebTemplateId == (SPWebTemplate.WebTemplate)10043).ToString(CultureInfo.InvariantCulture));
				w.WriteAttributeString("CRC", this.GetCRC().ToString());
				w.WriteEndElement();
				if (SPSite.EnablePagedGroupQueries(rootWeb.Site.ContentDatabase))
				{
					SPSite.GetPagedSiteGroupsXml(w, rootWeb);
				}
				else
				{
					SPSite.GetSiteGroupsXml(w, rootWeb);
				}
				if (fEnumerate)
				{
					rootWeb.Search_GetXml(w, true);
				}
				w.WriteEndElement();
				return;
			}
			ULS.SendTraceTag(24949849U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The site with ID {0} is a site master, should not be crawled. Send empty xml.", new object[] { this.ID.ToString("B") });
			if (!SPKillSwitch.IsActivated(SPSite.SendDoNotCrawlForNoIndexableContent, "10/19/2017", "CPS - send do not crawl for non-indexable content"))
			{
				w.WriteStartElement("DoNotCrawl");
				w.WriteEndElement();
				return;
			}
			throw new SPException("The site is set with NoCrawl = true, should not be crawled.", -2130575225);
		}

		// Token: 0x06005385 RID: 21381 RVA: 0x002838E0 File Offset: 0x00281AE0
		private string GetDomainList()
		{
			if (!this.RestrictedDomainEnabled)
			{
				return "domain_allow:ALL";
			}
			if (!string.IsNullOrEmpty(this.AllowList))
			{
				return "domain_allow:" + this.AllowList;
			}
			if (!string.IsNullOrEmpty(this.DenyList))
			{
				return "domain_deny:" + this.DenyList;
			}
			return "domain_deny:ALL";
		}

		// Token: 0x06005386 RID: 21382 RVA: 0x0028393C File Offset: 0x00281B3C
		private static void GetSiteGroupsXml(XmlTextWriter writer, SPWeb spWeb)
		{
			writer.WriteStartElement("Groups");
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetAllGroupsAndMembershipInfo(new Guid?(spWeb.Site.ID)))
			{
				using (SqlDataReader sqlDataReader = spWeb.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					Dictionary<int, SPSite.GroupInfo> dictionary = new Dictionary<int, SPSite.GroupInfo>();
					while (sqlDataReader.Read())
					{
						int num = 0;
						SPSite.GroupInfo groupInfo = new SPSite.GroupInfo();
						groupInfo.ID = sqlDataReader.GetInt32(num++);
						groupInfo.Name = sqlDataReader.GetString(num++);
						groupInfo.Description = (sqlDataReader.IsDBNull(num) ? string.Empty : sqlDataReader.GetString(num));
						num++;
						groupInfo.OwnerId = sqlDataReader.GetInt32(num++);
						groupInfo.OwnerIsUser = sqlDataReader.GetBoolean(num++);
						dictionary[groupInfo.ID] = groupInfo;
					}
					sqlDataReader.NextResult();
					int num2 = -1;
					while (sqlDataReader.Read())
					{
						int num3 = 0;
						int @int = sqlDataReader.GetInt32(num3++);
						if (@int >= 0 && dictionary.ContainsKey(@int))
						{
							if (@int != num2)
							{
								if (num2 != -1)
								{
									writer.WriteEndElement();
									writer.WriteEndElement();
								}
								writer.WriteStartElement("Group");
								SPSite.GroupInfo groupInfo2 = dictionary[@int];
								SPGroup.WriteGroupXml(writer, groupInfo2.ID, groupInfo2.Name, groupInfo2.Description, groupInfo2.OwnerId, groupInfo2.OwnerIsUser);
								writer.WriteStartElement("Users");
								groupInfo2.Processed = true;
							}
							int int2 = sqlDataReader.GetInt32(num3++);
							byte[] array = (byte[])sqlDataReader[num3++];
							string @string = sqlDataReader.GetString(num3++);
							string string2 = sqlDataReader.GetString(num3++);
							string string3 = sqlDataReader.GetString(num3++);
							string string4 = sqlDataReader.GetString(num3++);
							bool boolean = sqlDataReader.GetBoolean(num3++);
							bool boolean2 = sqlDataReader.GetBoolean(num3++);
							int int3 = sqlDataReader.GetInt32(num3++);
							string stringSidFromRawSid = SPUser.GetStringSidFromRawSid(string2, array);
							SPUser.WriteUserXml(writer, int2, stringSidFromRawSid, array, @string, string2, string3, string4, boolean, boolean2, int3);
							num2 = @int;
						}
					}
					if (num2 != -1)
					{
						writer.WriteEndElement();
						writer.WriteEndElement();
					}
					foreach (SPSite.GroupInfo groupInfo3 in dictionary.Values)
					{
						if (!groupInfo3.Processed)
						{
							writer.WriteStartElement("Group");
							SPGroup.WriteGroupXml(writer, groupInfo3.ID, groupInfo3.Name, groupInfo3.Description, groupInfo3.OwnerId, groupInfo3.OwnerIsUser);
							writer.WriteStartElement("Users");
							writer.WriteEndElement();
							writer.WriteEndElement();
						}
					}
				}
			}
			writer.WriteEndElement();
		}

		// Token: 0x06005387 RID: 21383 RVA: 0x00283C78 File Offset: 0x00281E78
		private static bool GetPagedSiteGroupsXml(XmlTextWriter writer, SPWeb spWeb)
		{
			if (spWeb == null || !spWeb.UserIsSiteAuditor)
			{
				throw new UnauthorizedAccessException();
			}
			writer.WriteStartElement("Groups");
			Dictionary<int, SPSite.GroupProcessingState> dictionary = new Dictionary<int, SPSite.GroupProcessingState>();
			SPGroupQuery spgroupQuery = new SPGroupQuery(spWeb.Site);
			SPGroupInfoCollection spgroupInfoCollection = spgroupQuery.Execute();
			foreach (SPGroupInfo spgroupInfo in spgroupInfoCollection)
			{
				dictionary[spgroupInfo.Id] = new SPSite.GroupProcessingState(spgroupInfo);
			}
			int num = -1;
			SPGroupMembershipQuery spgroupMembershipQuery = new SPGroupMembershipQuery(spWeb.Site);
			SPGroupMembershipInfoCollection spgroupMembershipInfoCollection = spgroupMembershipQuery.Execute();
			foreach (SPGroupMembershipInfo spgroupMembershipInfo in spgroupMembershipInfoCollection)
			{
				if (spgroupMembershipInfo.GroupId >= 0 && dictionary.ContainsKey(spgroupMembershipInfo.GroupId))
				{
					if (spgroupMembershipInfo.GroupId != num)
					{
						if (num != -1)
						{
							writer.WriteEndElement();
							writer.WriteEndElement();
						}
						writer.WriteStartElement("Group");
						SPSite.GroupProcessingState groupProcessingState = dictionary[spgroupMembershipInfo.GroupId];
						SPGroupInfo groupInfo = groupProcessingState.GroupInfo;
						SPGroup.WriteGroupXml(writer, groupInfo.Id, groupInfo.Name, groupInfo.Description, groupInfo.OwnerId, groupInfo.OwnerIsUser);
						writer.WriteStartElement("Users");
						groupProcessingState.Processed = true;
					}
					SPUser.WriteUserXml(writer, spgroupMembershipInfo.Id, spgroupMembershipInfo.StrSid, spgroupMembershipInfo.Sid, spgroupMembershipInfo.Name, spgroupMembershipInfo.LoginName, spgroupMembershipInfo.Email, spgroupMembershipInfo.Notes, spgroupMembershipInfo.IsSiteAdmin, spgroupMembershipInfo.IsDomainGroup, spgroupMembershipInfo.Flags);
					num = spgroupMembershipInfo.GroupId;
				}
			}
			if (num != -1)
			{
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			foreach (SPSite.GroupProcessingState groupProcessingState2 in dictionary.Values)
			{
				if (!groupProcessingState2.Processed)
				{
					writer.WriteStartElement("Group");
					SPGroupInfo groupInfo2 = groupProcessingState2.GroupInfo;
					SPGroup.WriteGroupXml(writer, groupInfo2.Id, groupInfo2.Name, groupInfo2.Description, groupInfo2.OwnerId, groupInfo2.OwnerIsUser);
					writer.WriteStartElement("Users");
					writer.WriteEndElement();
					writer.WriteEndElement();
				}
			}
			writer.WriteEndElement();
			return true;
		}

		// Token: 0x06005388 RID: 21384 RVA: 0x00283F20 File Offset: 0x00282120
		public SPChangeCollection GetChanges()
		{
			return this.GetChanges(new SPChangeQuery(true, true));
		}

		// Token: 0x06005389 RID: 21385 RVA: 0x00283F30 File Offset: 0x00282130
		public SPChangeCollection GetChanges(SPChangeToken changeToken)
		{
			return new SPChangeCollection(this, new SPChangeQuery(true, true)
			{
				ChangeTokenStart = changeToken
			});
		}

		// Token: 0x0600538A RID: 21386 RVA: 0x00283F53 File Offset: 0x00282153
		public SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd)
		{
			return this.GetChanges(changeToken, changeTokenEnd, false, 1000L, false);
		}

		// Token: 0x0600538B RID: 21387 RVA: 0x00283F68 File Offset: 0x00282168
		internal SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, bool ignoreStartNotFoundError, long fetchLimit, bool includeInternalSecurityPolicyChanges)
		{
			return new SPChangeCollection(this, new SPChangeQuery(true, true)
			{
				ChangeTokenStart = changeToken,
				ChangeTokenEnd = changeTokenEnd,
				IgnoreStartTokenNotFoundError = ignoreStartNotFoundError,
				FetchLimit = fetchLimit,
				IncludeInternalSecurityPolicyChanges = includeInternalSecurityPolicyChanges
			});
		}

		// Token: 0x0600538C RID: 21388 RVA: 0x00283FA9 File Offset: 0x002821A9
		[ClientCallable]
		public SPChangeCollection GetChanges(SPChangeQuery query)
		{
			return new SPChangeCollection(this, query);
		}

		// Token: 0x1700177C RID: 6012
		// (get) Token: 0x0600538D RID: 21389 RVA: 0x00283FB2 File Offset: 0x002821B2
		[ClientCallable]
		public SPChangeToken CurrentChangeToken
		{
			get
			{
				return new SPChangeToken(this);
			}
		}

		// Token: 0x1700177D RID: 6013
		// (get) Token: 0x0600538E RID: 21390 RVA: 0x00283FBA File Offset: 0x002821BA
		[ClientCallable]
		internal string GeoLocation
		{
			get
			{
				return SPFarm.GeoLocation;
			}
		}

		// Token: 0x0600538F RID: 21391 RVA: 0x00283FC4 File Offset: 0x002821C4
		internal void LogChange(SPChangeCollection.SPChangeTypeSQL type, SPChangeCollection.SPChangeObjectType o)
		{
			this.LogChange(type, o, null, null, null, null, null, null);
		}

		// Token: 0x06005390 RID: 21392 RVA: 0x00283FF8 File Offset: 0x002821F8
		internal void LogChange(SPChangeCollection.SPChangeTypeSQL type, SPChangeCollection.SPChangeObjectType o, SPWeb web, SPList list, int? int0, Guid? guid0, Guid? docId, string strFullUrl)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_LogChange(new Guid?(this.ID), (web != null) ? new Guid?(web.ID) : null, (list != null) ? new Guid?(list.ID) : null, null, docId, guid0, int0, strFullUrl, new int?((int)type), new int?((int)o), null, null, null, null, null, SPSecurity.GetCurrentThreadUserLoginFallbackToEnvironment(), new bool?(false)))
			{
				if (!this.ContentDatabase.SupportsActivities && spsqlCommand.Parameters.Contains("@bLogActivity"))
				{
					spsqlCommand.Parameters.RemoveAt("@bLogActivity");
				}
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x1700177E RID: 6014
		// (get) Token: 0x06005391 RID: 21393 RVA: 0x002840F0 File Offset: 0x002822F0
		public SPWorkflowManager WorkflowManager
		{
			get
			{
				return SPGlobal.WorkflowManager;
			}
		}

		// Token: 0x06005392 RID: 21394 RVA: 0x002840F8 File Offset: 0x002822F8
		internal SPWorkItemCollection GetActiveWorkItems(Guid workItemType)
		{
			return new SPWorkItemCollection(this, workItemType);
		}

		// Token: 0x06005393 RID: 21395 RVA: 0x00284110 File Offset: 0x00282310
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		public Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid gItemGuid, Guid gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid gProcessingId)
		{
			return this.AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, gWebId, gParentId, nItemId, fSetWebId, gItemGuid, gBatchId, nUserId, rgbBinaryPayload, strTextPayload, gProcessingId, true);
		}

		// Token: 0x06005394 RID: 21396 RVA: 0x0028413C File Offset: 0x0028233C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid gItemGuid, Guid gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid gProcessingId, bool useExponentialRetryBackOff)
		{
			return this.AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, Guid.Empty, gWebId, gParentId, nItemId, fSetWebId, gItemGuid, gBatchId, nUserId, rgbBinaryPayload, strTextPayload, gProcessingId, useExponentialRetryBackOff);
		}

		// Token: 0x06005395 RID: 21397 RVA: 0x00284170 File Offset: 0x00282370
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, Guid gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid gItemGuid, Guid gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid gProcessingId, bool useExponentialRetryBackOff)
		{
			return this.AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, gWorkItemSubType, new Guid?(gWebId), gParentId, nItemId, fSetWebId, new Guid?(gItemGuid), new Guid?(gBatchId), nUserId, rgbBinaryPayload, strTextPayload, new Guid?(gProcessingId), useExponentialRetryBackOff, false);
		}

		// Token: 0x06005396 RID: 21398 RVA: 0x002841B4 File Offset: 0x002823B4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, Guid? gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid? gItemGuid, Guid? gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid? gProcessingId, bool useExponentialRetryBackOff, bool noAdminCheck)
		{
			return this.AddWorkItem(gWorkItemId, schdDateTime, gWorkItemType, gWorkItemSubType, gWebId, gParentId, nItemId, fSetWebId, gItemGuid, gBatchId, nUserId, rgbBinaryPayload, strTextPayload, gProcessingId, useExponentialRetryBackOff, noAdminCheck, SPAddWorkItemFlags.None);
		}

		// Token: 0x06005397 RID: 21399 RVA: 0x002841E8 File Offset: 0x002823E8
		internal Guid AddWorkItem(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, Guid? gWebId, Guid gParentId, int nItemId, bool fSetWebId, Guid? gItemGuid, Guid? gBatchId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, Guid? gProcessingId, bool useExponentialRetryBackOff, bool noAdminCheck, SPAddWorkItemFlags addWorkItemFlags)
		{
			try
			{
				PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
				permissionSet.Demand();
			}
			catch (SecurityException ex)
			{
				throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem", new object[0]), ex);
			}
			if (!noAdminCheck && !this.RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem", new object[0]));
			}
			if (gWorkItemType == SPWorkflowGUIDs.WorkItemHostType)
			{
				throw new NotSupportedException();
			}
			if (gWorkItemId == Guid.Empty)
			{
				gWorkItemId = Guid.NewGuid();
			}
			if (addWorkItemFlags != SPAddWorkItemFlags.None && SPKillSwitch.IsActivated(SPSite.s_guidAddWorkItemUnique, "12/11/2017", "SNAP_AddWorkItemUnique"))
			{
				ULS.SendTraceTag(33855501U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddWorkItem: addWorkItemFlags specified but has been disabled by killswitch.");
				addWorkItemFlags = SPAddWorkItemFlags.None;
			}
			Guid? guid = new Guid?(gWorkItemId);
			DateTime? dateTime = new DateTime?(schdDateTime);
			Guid? guid2 = new Guid?(gWorkItemType);
			Guid? guid3 = new Guid?(gWorkItemSubType);
			Guid? guid4 = new Guid?(this.ID);
			byte[] array = gParentId.ToByteArray();
			int? num = new int?(nUserId);
			byte[] array2 = ((gWebId != null) ? gWebId.Value.ToByteArray() : null);
			byte[] array3 = ((gItemGuid != null) ? gItemGuid.Value.ToByteArray() : null);
			byte[] array4 = ((gBatchId != null) ? gBatchId.Value.ToByteArray() : null);
			bool? flag = new bool?(useExponentialRetryBackOff);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddWorkItem(guid, dateTime, guid2, guid3, guid4, array, new int?(nItemId), array2, array3, array4, num, rgbBinaryPayload, strTextPayload, gProcessingId, null, flag, new int?((int)addWorkItemFlags)))
			{
				if (!this.ContentDatabase.SupportsAddWorkItemFlags && spsqlCommand.Parameters.Contains("@AddWorkItemFlags"))
				{
					spsqlCommand.Parameters.RemoveAt("@AddWorkItemFlags");
				}
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					throw new SPException("Unable to add WorkItem");
				}
			}
			return gWorkItemId;
		}

		// Token: 0x06005398 RID: 21400 RVA: 0x002843F0 File Offset: 0x002825F0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public void GetWorkItems(SPWorkItemCollection workItems, out uint pdwColCount, out uint pdwRowCount, out object pvarWorkItems)
		{
			if (workItems == null)
			{
				throw new ArgumentNullException("workItems");
			}
			pdwColCount = 0U;
			pdwRowCount = 0U;
			pvarWorkItems = null;
			try
			{
				this.GetWorkItemsNoCatch(workItems, out pdwColCount, out pdwRowCount, out pvarWorkItems);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959541617U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error getting work items for site {0}. {1}", new object[] { this.Url, ex.Message });
			}
		}

		// Token: 0x06005399 RID: 21401 RVA: 0x00284468 File Offset: 0x00282668
		internal void GetWorkItemsNoCatch(SPWorkItemCollection workItems, out uint pdwColCount, out uint pdwRowCount, out object pvarWorkItems)
		{
			pdwColCount = 0U;
			pdwRowCount = 0U;
			pvarWorkItems = null;
			SPRequest request = this.Request;
			Guid workItemType = workItems.WorkItemType;
			Guid defaultBatchId = workItems.DefaultBatchId;
			if (workItems.GetAllWorkItems)
			{
				Guid parentId = workItems.ParentId;
				request.GetWorkItemsAsSafeArray(this.Url, ref parentId, ref workItemType, ref defaultBatchId, out pdwColCount, out pdwRowCount, out pvarWorkItems);
				return;
			}
			request.GetRunnableWorkItemsAsSafeArray(workItems.ProcessingId, this.Url, ref workItemType, ref defaultBatchId, SPWebService.ContentService.WorkItemEventDeliveryBatchSize, SPWebService.ContentService.WorkItemEventDeliveryThrottle, out pdwColCount, out pdwRowCount, out pvarWorkItems);
		}

		// Token: 0x0600539A RID: 21402 RVA: 0x002844E8 File Offset: 0x002826E8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public void GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			if (userId < 0)
			{
				throw new ArgumentException(null, "userId");
			}
			this.ContentDatabase.GetWorkItemsForUser(workItems, this.ID, userId, out dwColCount, out dwRowCount, out varWorkItems);
		}

		// Token: 0x0600539B RID: 21403 RVA: 0x00284514 File Offset: 0x00282714
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			if (userId < 0)
			{
				throw new ArgumentException(null, "userId");
			}
			if (string.IsNullOrEmpty(textPayload))
			{
				throw new ArgumentNullException("textPayload");
			}
			this.ContentDatabase.GetWorkItemsWithPayload(workItems, this.ID, userId, subType, textPayload, out dwColCount, out dwRowCount, out varWorkItems);
		}

		// Token: 0x0600539C RID: 21404 RVA: 0x00284564 File Offset: 0x00282764
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			if (userId < 0)
			{
				throw new ArgumentException(null, "userId");
			}
			if (string.IsNullOrEmpty(textPayload))
			{
				throw new ArgumentNullException("textPayload");
			}
			this.ContentDatabase.GetWorkItemsWithPayload(workItems, this.ID, userId, subType, textPayload, getFutureWorkItems, out dwColCount, out dwRowCount, out varWorkItems);
		}

		// Token: 0x0600539D RID: 21405 RVA: 0x002845B4 File Offset: 0x002827B4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public SPWorkItemCollection EnsureRunnableWorkItemExists(Guid gWorkItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, Guid gWebId, Guid gParentId, int nUserId, byte[] rgbBinaryPayload, string strTextPayload, bool useExponentialRetryBackOff, out bool isNewWorkItem, string strUniquePayloadId = null, params Guid[] workItemTypes)
		{
			isNewWorkItem = false;
			Guid guid = Guid.NewGuid();
			string text = ((this.ContentDatabase != null && this.ContentDatabase.Name != null) ? this.ContentDatabase.Name : "<unknown-DB>");
			if (gWorkItemId == Guid.Empty)
			{
				gWorkItemId = Guid.NewGuid();
			}
			if (SPKillSwitch.IsActivated(SPSite.UseUniquePayloadIdKillSwitch, "3/8/2017", "UniquePayloadId"))
			{
				strUniquePayloadId = null;
			}
			else if (string.IsNullOrEmpty(strUniquePayloadId) || string.IsNullOrWhiteSpace(strUniquePayloadId))
			{
				strUniquePayloadId = null;
			}
			else if (strUniquePayloadId.Length >= 400)
			{
				throw new ArgumentException("strUniqueId is longer than " + 400);
			}
			if (workItemTypes == null)
			{
				throw new ArgumentNullException("workItemTypes");
			}
			if (workItemTypes.Length < 1 || workItemTypes.Length > 3)
			{
				throw new ArgumentOutOfRangeException("workItemTypes");
			}
			if (workItemTypes.Length != 3)
			{
				ULS.SendTraceTag(18669859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "EnsureRunnableWorkItemExists: workItemTypes length is unusual: {0} for payload {1}", new object[] { workItemTypes.Length, strTextPayload });
			}
			Guid guid2 = ((workItemTypes.Length > 0) ? workItemTypes[0] : Guid.Empty);
			Guid guid3 = ((workItemTypes.Length > 1) ? workItemTypes[1] : Guid.Empty);
			Guid guid4 = ((workItemTypes.Length > 2) ? workItemTypes[2] : Guid.Empty);
			ULS.SendTraceTag(18669888U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureRunnableWorkItemExists: Enter:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}'.", new object[]
			{
				gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, this.ID, strTextPayload,
				text
			});
			try
			{
				PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
				permissionSet.Demand();
			}
			catch (SecurityException ex)
			{
				ULS.SendTraceTag(18907148U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureRunnableWorkItemExists: No FullTrust Exception:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}': Exception '{11}'.", new object[]
				{
					gWorkItemType,
					guid,
					gWorkItemId,
					schdDateTime,
					gWorkItemSubType,
					gWebId,
					gParentId,
					nUserId,
					this.ID,
					strTextPayload,
					text,
					ex.ToString()
				});
				throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem", new object[0]), ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(41437395U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureRunnableWorkItemExists: No FullTrust Exception:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}': Exception '{11}'.", new object[]
				{
					gWorkItemType,
					guid,
					gWorkItemId,
					schdDateTime,
					gWorkItemSubType,
					gWebId,
					gParentId,
					nUserId,
					this.ID,
					strTextPayload,
					text,
					ex2.ToString()
				});
				throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem", new object[0]), ex2);
			}
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Medium;
			if (!this.RootWeb.CurrentUser.IsSiteAdmin)
			{
				ULS.SendTraceTag(18907149U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureRunnableWorkItemExists: Not SiteAdmin Exception:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}', RootWeb.Title '{11}', CurrentUser.LoginName '{12}'.", new object[]
				{
					gWorkItemType,
					guid,
					gWorkItemId,
					schdDateTime,
					gWorkItemSubType,
					gWebId,
					gParentId,
					nUserId,
					this.ID,
					strTextPayload,
					text,
					this.RootWeb.Title,
					this.RootWeb.CurrentUser.LoginName
				});
				throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem", new object[0]));
			}
			if (gWorkItemType == SPWorkflowGUIDs.WorkItemHostType)
			{
				throw new NotSupportedException();
			}
			ULS.SendTraceTag(41437396U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "EnsureRunnableWorkItemExists: Security Checks Passed:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}'.", new object[]
			{
				gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, this.ID, strTextPayload,
				text
			});
			SPWorkItemCollection spworkItemCollection2;
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddAndGetRunnableWorkItem(new Guid?(guid), new Guid?(gWorkItemId), new DateTime?(schdDateTime), new Guid?(gWorkItemType), new Guid?(gWorkItemSubType), new Guid?(this.ID), gParentId.ToByteArray(), new int?(nUserId), gWebId.ToByteArray(), rgbBinaryPayload, strTextPayload, new Guid?(guid2), new Guid?(guid3), new Guid?(guid4), new bool?(useExponentialRetryBackOff), strUniquePayloadId))
				{
					if (!this.ContentDatabase.SupportsProcessingIdParamForAddAndGetRunnableWorkItems)
					{
						SqlParameterCollection parameters = spsqlCommand.Parameters;
						if (parameters.Contains("@ProcessingId"))
						{
							parameters.RemoveAt("@ProcessingId");
						}
					}
					if (!this.ContentDatabase.SupportsScheduledWorkItemsUniquePayloadId)
					{
						SqlParameterCollection parameters2 = spsqlCommand.Parameters;
						if (parameters2.Contains("@UniquePayloadId"))
						{
							parameters2.RemoveAt("@UniquePayloadId");
						}
					}
					spsqlCommand.CommandTimeout = 300;
					SqlSession sqlSession = this.SqlSession;
					CommandBehavior commandBehavior = CommandBehavior.Default;
					int num = 0;
					int num2 = 16;
					int num3 = 0;
					object[,] array = null;
					if (sqlSession.MinimumCommandTimeout == 0 || sqlSession.MinimumCommandTimeout > spsqlCommand.CommandTimeout)
					{
						sqlSession = new SqlSession(sqlSession);
						sqlSession.MinimumCommandTimeout = spsqlCommand.CommandTimeout;
						commandBehavior = CommandBehavior.CloseConnection;
					}
					ULS.SendTraceTag(41437397U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "EnsureRunnableWorkItemExists: Before ExecuteReader:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}'.", new object[]
					{
						gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, this.ID, strTextPayload,
						text
					});
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, commandBehavior))
					{
						int num4 = 0;
						ArrayList arrayList = new ArrayList();
						num = 0;
						while (sqlDataReader.Read())
						{
							object[] array2 = new object[num2];
							num3 = sqlDataReader.GetValues(array2);
							arrayList.Add(array2);
							num++;
						}
						ULS.SendTraceTag(41437398U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "EnsureRunnableWorkItemExists: Before filling up workItemData:  Type '{0}', gProcessingId '{1}', gWorkItemId '{2}', schdDateTime '{3}', gWorkItemSubType '{4}', gWebId '{5}', gParentId '{6}', nUserId '{7}', SiteId '{8}', strTextPayload '{9}', dbName '{10}', rowCount '{11}'.", new object[]
						{
							gWorkItemType, guid, gWorkItemId, schdDateTime, gWorkItemSubType, gWebId, gParentId, nUserId, this.ID, strTextPayload,
							text, num
						});
						array = new object[num2, num];
						foreach (object obj in arrayList)
						{
							object[] array3 = (object[])obj;
							for (int i = 0; i < num2; i++)
							{
								array[i, num4] = array3[i];
							}
							num4++;
						}
					}
					if (num > 0)
					{
						try
						{
							SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(this, gWorkItemType, guid, nUserId, gWorkItemSubType, strTextPayload, array, num3, num);
							if (spworkItemCollection != null && spworkItemCollection.Count > 0 && spworkItemCollection[0] != null)
							{
								ULS.SendTraceTag(18669891U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Enqueued and Dequeued WorkItemId '{1}' successfully, with InternalState '{2}' for UserId '{3}' on Site '{4}' with textPayload '{5}', dbName '{6}'.", new object[]
								{
									spworkItemCollection[0].Type.ToString(),
									spworkItemCollection[0].Id.ToString(),
									spworkItemCollection[0].InternalState.ToString(),
									spworkItemCollection[0].UserId,
									spworkItemCollection[0].SiteId,
									spworkItemCollection[0].TextPayload,
									text
								});
								isNewWorkItem = spworkItemCollection[0].Id == gWorkItemId;
								return spworkItemCollection;
							}
							ULS.SendTraceTag(18669892U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Could not Enqueue and Dequeue work item for UserId '{1}' on Site '{2}' with textPayload '{3}' in dbName '{4}': SPWorkItemCollection failed to get created, rowCount '{5}': will failover to BOT after 20 minutes!", new object[]
							{
								gWorkItemType.ToString(),
								nUserId,
								this.ID,
								strTextPayload,
								text,
								num
							});
							return null;
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(18669893U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Could not Enqueue and Dequeue work item for UserId '{1}' on Site '{2}' with textPayload '{3}' in dbName '{4}': Exception '{5}'.", new object[]
							{
								gWorkItemType.ToString(),
								nUserId,
								this.ID,
								strTextPayload,
								text,
								ex3.ToString()
							});
							throw;
						}
					}
					ULS.SendTraceTag(18669894U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Could not Enqueue and Dequeue work item for UserId '{1}' on Site '{2}' with textPayload '{3}' in dbName '{4}': sproc returned no rows, so assuming work is already in progress.", new object[]
					{
						gWorkItemType.ToString(),
						nUserId,
						this.ID,
						strTextPayload,
						text
					});
					spworkItemCollection2 = null;
				}
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(18669895U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "EnsureRunnableWorkItemExists: WorkItem Type '{0}': Could not Enqueue and Dequeue work item for UserId '{1}' on Site '{2}' with textPayload '{3}' in dbName '{4}': Exception '{5}'.", new object[]
				{
					gWorkItemType.ToString(),
					nUserId,
					this.ID,
					strTextPayload,
					text,
					ex4.ToString()
				});
				throw;
			}
			return spworkItemCollection2;
		}

		// Token: 0x0600539E RID: 21406 RVA: 0x00285108 File Offset: 0x00283308
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void RecalculateStorageUsed()
		{
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			try
			{
				this.Request.RecalculateSiteDiskUsed(this.Url);
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x0600539F RID: 21407 RVA: 0x00285150 File Offset: 0x00283350
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void RecalculateStorageMetrics()
		{
			if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RecalculateStorageMetricsForSite(new Guid?(this.ID)))
			{
				spsqlCommand.CommandTimeout = 0;
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x060053A0 RID: 21408 RVA: 0x002851BC File Offset: 0x002833BC
		internal void RecalculateThicketEnabledState()
		{
			if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			if (!this.ContentDatabase.SupportsRecalculateThickets)
			{
				throw new NotSupportedException();
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RecalculateThicketEnabledState(new Guid?(this.ID)))
			{
				spsqlCommand.CommandTimeout = 0;
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
				switch (spsqlCommand.ReturnValue)
				{
				case 0:
					break;
				case 1:
					ULS.SendTraceTag(17647777U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RecalculateThicketEnabledState: At least one thicket found for SiteId: {0}", new object[] { this.ID });
					break;
				default:
					ULS.SendTraceTag(17647778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RecalculateThicketEnabledState: this should not be happening. SiteId: {0}, Return: {1}", new object[] { this.ID, spsqlCommand.ReturnValue });
					break;
				}
			}
		}

		// Token: 0x060053A1 RID: 21409 RVA: 0x002852BC File Offset: 0x002834BC
		private SPRequest GetSPRequest()
		{
			SPRequest sprequest = SPGlobal.CreateSPRequestAndSetIdentity(this, string.Format(CultureInfo.InvariantCulture, "SPSite: {0}", new object[] { this.DefaultPageUrl }), !this.m_bAdministratorOperationMode, this.DefaultPageUrl, this.m_bAdministratorOperationMode, this.m_UserToken, this.m_appPrincipalToken, this.m_UserName, this.IgnoreTokenTimeout, this.m_bAsAnonymous);
			this.PreinitializeServer(sprequest);
			return sprequest;
		}

		// Token: 0x060053A2 RID: 21410 RVA: 0x0028532B File Offset: 0x0028352B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public bool DoesUserHavePermissions(SPReusableAcl acl, SPBasePermissions permissionMask)
		{
			if (acl == null)
			{
				throw new ArgumentNullException("acl");
			}
			return (acl.GetEffectiveRightsForCurrentUser(this.RootWeb.Request, this.RootWeb.DefaultUrl) & permissionMask) == permissionMask;
		}

		// Token: 0x060053A3 RID: 21411 RVA: 0x0028535C File Offset: 0x0028355C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public bool DoesUserHavePermissions(SPReusableAcl acl, SPBasePermissions permissionMask, SPWeb web)
		{
			if (acl == null)
			{
				throw new ArgumentNullException("acl");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return (acl.GetEffectiveRightsForCurrentUser(web.Request, web.DefaultUrl) & permissionMask) == permissionMask;
		}

		// Token: 0x060053A4 RID: 21412 RVA: 0x00285391 File Offset: 0x00283591
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPBasePermissions GetEffectiveRightsForAcl(SPReusableAcl acl)
		{
			if (acl == null)
			{
				throw new ArgumentNullException("acl");
			}
			return acl.GetEffectiveRightsForCurrentUser(this.RootWeb.Request, this.RootWeb.DefaultUrl);
		}

		// Token: 0x060053A5 RID: 21413 RVA: 0x002853BD File Offset: 0x002835BD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPBasePermissions GetEffectiveRightsForAcl(SPReusableAcl acl, SPWeb web)
		{
			if (acl == null)
			{
				throw new ArgumentNullException("acl");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return acl.GetEffectiveRightsForCurrentUser(web.Request, web.DefaultUrl);
		}

		// Token: 0x060053A6 RID: 21414 RVA: 0x002853ED File Offset: 0x002835ED
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPReusableAcl GetReusableAclForScope(Guid scopeId)
		{
			return new SPReusableAcl(this.Request, this.DefaultPageUrl, scopeId, true);
		}

		// Token: 0x060053A7 RID: 21415 RVA: 0x00285402 File Offset: 0x00283602
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public IDictionary<Guid, SPReusableAcl> GetAllReusableAcls()
		{
			return SPReusableAcl.GetAllReusableAclsForSite(this, 10000);
		}

		// Token: 0x060053A8 RID: 21416 RVA: 0x0028540F File Offset: 0x0028360F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public IDictionary<Guid, SPReusableAcl> GetAllReusableAcls(int maximumNumberToFetch)
		{
			return SPReusableAcl.GetAllReusableAclsForSite(this, maximumNumberToFetch);
		}

		// Token: 0x060053A9 RID: 21417 RVA: 0x00285418 File Offset: 0x00283618
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public void CheckForPermissions(SPReusableAcl acl, SPBasePermissions permissionMask)
		{
			if (!this.DoesUserHavePermissions(acl, permissionMask))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
		}

		// Token: 0x060053AA RID: 21418 RVA: 0x00285440 File Offset: 0x00283640
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static Uri LookupUriInRemoteFarm(SPFarm farm, Guid id, SPUrlZone zone)
		{
			Uri originalUri;
			using (SPSite spsite = new SPSite(id, farm, zone))
			{
				originalUri = spsite.m_OriginalUri;
			}
			return originalUri;
		}

		// Token: 0x1700177F RID: 6015
		// (get) Token: 0x060053AB RID: 21419 RVA: 0x0028547C File Offset: 0x0028367C
		internal SPIisSettings IisSettings
		{
			get
			{
				return this.WebApplication.GetIisSettingsWithFallback(this.m_Zone);
			}
		}

		// Token: 0x17001780 RID: 6016
		// (get) Token: 0x060053AC RID: 21420 RVA: 0x0028548F File Offset: 0x0028368F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPFeatureDefinitionCollection FeatureDefinitions
		{
			get
			{
				if (null == this.m_SiteFeatureDefinitionProvider)
				{
					this.m_SiteFeatureDefinitionProvider = new SPSiteFeatureDefinitionProvider(this);
				}
				return this.m_SiteFeatureDefinitionProvider.FeatureDefinitions;
			}
		}

		// Token: 0x17001781 RID: 6017
		// (get) Token: 0x060053AD RID: 21421 RVA: 0x002854B6 File Offset: 0x002836B6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPUserSolutionCollection Solutions
		{
			get
			{
				if (this.m_SiteSolutions == null)
				{
					this.m_SiteSolutions = new SPUserSolutionCollection(this);
				}
				return this.m_SiteSolutions;
			}
		}

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x060053AE RID: 21422 RVA: 0x002854D2 File Offset: 0x002836D2
		internal SPAppRuntimeMetadataCollection AppRuntimeMetadataCollection
		{
			get
			{
				if (this.m_appRuntimeMetadataCollection == null)
				{
					this.m_appRuntimeMetadataCollection = new SPAppRuntimeMetadataCollection(this);
				}
				return this.m_appRuntimeMetadataCollection;
			}
		}

		// Token: 0x060053AF RID: 21423 RVA: 0x002854F0 File Offset: 0x002836F0
		private static void GetPropertiesForAppWebs(SPSite site1, string web1Url, string web2Url, out Guid webId1, out Guid webId2, out bool webIsAppWeb1, out bool webIsAppWeb2, out string applicationWebDomainId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWebPropertiesForValidateDomainCheck(new Guid?(site1.ID), web1Url, web2Url))
			{
				using (SqlDataReader sqlDataReader = site1.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					if (!sqlDataReader.Read())
					{
						throw new InvalidOperationException("Error in proc_GetWebPropertiesForAppWebs, no rowset returned.");
					}
					webId1 = (Guid)sqlDataReader[0];
					webId2 = (Guid)sqlDataReader[1];
					webIsAppWeb1 = sqlDataReader.GetBoolean(2);
					webIsAppWeb2 = sqlDataReader.GetBoolean(3);
					applicationWebDomainId = sqlDataReader[4].ToString();
				}
				if (spsqlCommand.ReturnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_GetWebPropertiesForAppWebs", spsqlCommand.ReturnValue }));
				}
			}
		}

		// Token: 0x060053B0 RID: 21424 RVA: 0x002855EC File Offset: 0x002837EC
		internal void ValidateContextDomainCompatibility()
		{
			if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, this.Url))
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060053B1 RID: 21425 RVA: 0x0028560C File Offset: 0x0028380C
		public static bool ValidateDomainCompatibility(string site1Url, string site2Url)
		{
			ULS.SendTraceTag(1635149422U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Validating domain compatibility for {0} and {1}", new object[] { site1Url, site2Url });
			if (string.IsNullOrEmpty(site1Url))
			{
				throw new ArgumentNullException("site1Url");
			}
			if (string.IsNullOrEmpty(site2Url))
			{
				throw new ArgumentNullException("site2Url");
			}
			bool flag;
			try
			{
				using (SPSite spsite = new SPSite(site1Url))
				{
					try
					{
						using (SPSite spsite2 = new SPSite(site2Url))
						{
							ULS.SendTraceTag(963983152U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0} and {1} are sites within the farm.", new object[] { site1Url, site2Url });
							flag = SPSite.ValidateDomainCompatibility(spsite, spsite2);
						}
					}
					catch (UriFormatException)
					{
						ULS.SendTraceTag(963983160U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Uri {0} is invalid.  Could not validate domain compatibility.", new object[] { site2Url });
						throw;
					}
					catch
					{
						ULS.SendTraceTag(1635149428U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not open {0} to check domain compatibility.", new object[] { site2Url });
						flag = false;
					}
				}
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(963983161U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Uri {0} is invalid.  Could not validate domain compatibility.", new object[] { site1Url });
				throw;
			}
			catch
			{
				ULS.SendTraceTag(1635149429U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not open {0} to check domain compatibility.", new object[] { site1Url });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060053B2 RID: 21426 RVA: 0x002857B0 File Offset: 0x002839B0
		public static bool ValidateDomainCompatibility(SPSite site1, SPSite site2)
		{
			if (site1 == null)
			{
				throw new ArgumentNullException("site1");
			}
			if (site2 == null)
			{
				throw new ArgumentNullException("site2");
			}
			ULS.SendTraceTag(846083192U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: Validating domain compatibility for {0} and {1}", new object[] { site1.Url, site2.Url });
			if (site1.ID == site2.ID)
			{
				ULS.SendTraceTag(963983201U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} is identical to {1}.  Domain compatibility verified.", new object[] { site1.Url, site2.Url });
				return SPSite.ValidateAppHostHeaderDomainCompatibility(site1, site2);
			}
			if (site1.SiteSubscription != null || site2.SiteSubscription != null)
			{
				if (site1.SiteSubscription == null || site2.SiteSubscription == null)
				{
					ULS.SendTraceTag(963983204U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} are not both members of a site subscription.  Their domains cannot be compatible.", new object[] { site1.Url, site2.Url });
					return false;
				}
				if (site1.SiteSubscription.Id != site2.SiteSubscription.Id)
				{
					ULS.SendTraceTag(963983203U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} are not members of the same site subscription.  Their domains cannot be compatible.", new object[] { site1.Url, site2.Url });
					return false;
				}
			}
			if (site1.HostHeaderIsSiteName && site2.HostHeaderIsSiteName)
			{
				ULS.SendTraceTag(963983205U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} are both host header sites.", new object[] { site1.Url, site2.Url });
				Uri uri = new Uri(site1.ServerUrl);
				Uri uri2 = new Uri(site2.ServerUrl);
				return SPSite.ValidateHostHeaderDomainCompatibility(uri, uri2, "SharePointFileLoader.ValidateDomainCompatibility: ");
			}
			if (site1.WebApplication.Id == site2.WebApplication.Id)
			{
				ULS.SendTraceTag(846083193U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} is in the same web application as {1}.", new object[] { site1.Url, site2.Url });
				if (!site1.HostHeaderIsSiteName && !site2.HostHeaderIsSiteName)
				{
					ULS.SendTraceTag(846083639U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} are typical sites in the same web application.  Domain compatibility verified.", new object[] { site1.Url, site2.Url });
					return true;
				}
			}
			else
			{
				ULS.SendTraceTag(963983206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SharePointFileLoader.ValidateDomainCompatibility: {0} and {1} do not match any of the top level compatibility criteria, so further validation will be skipped.  The sites are not both members of a site subscription.  The sites are not both host header sites.  The sites are not both typical sites in the same web application.  Their domains cannot be compatible.", new object[] { site1.Url, site2.Url });
			}
			return false;
		}

		// Token: 0x060053B3 RID: 21427 RVA: 0x00285A38 File Offset: 0x00283C38
		private static bool ValidateAppHostHeaderDomainCompatibility(SPSite site1, SPSite site2)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			bool flag = Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl4(site1.OriginalUri, ref text, ref text3);
			bool flag2 = Microsoft.SharePoint.Utilities.SPUtility.IsAppWebUrl4(site2.OriginalUri, ref text2, ref text4);
			bool flag3;
			if ((flag && !flag2) || (!flag && flag2))
			{
				flag3 = false;
			}
			else
			{
				Guid guid;
				Guid guid2;
				bool flag4;
				bool flag5;
				string text5;
				SPSite.GetPropertiesForAppWebs(site1, Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(SPHttpUtility.UrlPathDecode(site1.OriginalUri.AbsolutePath, false), true), Microsoft.SharePoint.Utilities.SPUtility.ServerUrlToStoreUrl(SPHttpUtility.UrlPathDecode(site2.OriginalUri.AbsolutePath, false), true), out guid, out guid2, out flag4, out flag5, out text5);
				if (flag && flag2)
				{
					flag3 = string.Equals(text3, text4, StringComparison.OrdinalIgnoreCase) && (flag4 && flag5 && guid == guid2 && string.Equals(text3, text5, StringComparison.OrdinalIgnoreCase));
				}
				else
				{
					flag3 = (!flag4 && !flag5) || guid == guid2;
				}
			}
			return flag3;
		}

		// Token: 0x060053B4 RID: 21428 RVA: 0x00285B24 File Offset: 0x00283D24
		private static bool ValidateHostHeaderDomainCompatibility(Uri site1Url, Uri site2Url, string logEntryHeader)
		{
			if (null == site1Url)
			{
				throw new ArgumentNullException("site1Url");
			}
			if (null == site2Url)
			{
				throw new ArgumentNullException("site2Url");
			}
			if (string.IsNullOrEmpty(logEntryHeader))
			{
				logEntryHeader = string.Empty;
			}
			Uri uri = SPAlternateUrl.Canonicalize(site1Url);
			Uri uri2 = SPAlternateUrl.Canonicalize(site2Url);
			if (string.Equals(uri.Host, uri2.Host, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(963983207U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}{1} and {2} both have the same hostname.", new object[]
				{
					logEntryHeader,
					site1Url.ToString(),
					site2Url.ToString()
				});
				if (uri.Port == uri2.Port)
				{
					ULS.SendTraceTag(963983208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}{1} and {2} both have the same port.  Domain compatibility verified.", new object[]
					{
						logEntryHeader,
						site1Url.ToString(),
						site2Url.ToString()
					});
					return true;
				}
				if ((80 == uri.Port || 443 == uri.Port) && (80 == uri2.Port || 443 == uri2.Port))
				{
					ULS.SendTraceTag(963983209U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}{1} and {2} both have compatible ports.  Domain compatibility verified.", new object[]
					{
						logEntryHeader,
						site1Url.ToString(),
						site2Url.ToString()
					});
					return true;
				}
			}
			else
			{
				ULS.SendTraceTag(963983210U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}{1} and {2} do not have the same hostname.  Their domains cannot be compatible.", new object[]
				{
					logEntryHeader,
					site1Url.ToString(),
					site2Url.ToString()
				});
			}
			return false;
		}

		// Token: 0x060053B5 RID: 21429 RVA: 0x00285CAC File Offset: 0x00283EAC
		private void AuditRestrictedDomainEnabledUpdate(bool oldRestrictedDomainEnabled, bool newRestrictedDomainEnabled)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (oldRestrictedDomainEnabled == newRestrictedDomainEnabled)
			{
				ULS.SendTraceTag(20308690U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditRestrictedDomainEnabledUpdate: Skip auditing due to no change on allow/deny restricted mode at site. OldValue: '{0}'. NewValue: '{1}'.", new object[] { oldRestrictedDomainEnabled, newRestrictedDomainEnabled });
				return;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			spauditContext.ModifiedProperties.Add(SPAuditPolicy.SharingDomainRestrictionMode, oldRestrictedDomainEnabled, newRestrictedDomainEnabled, this.BoolPolicyDecorator);
			spauditContext.SetCurrentUserAsOriginatingUser();
			SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingPolicyChanged, this, spauditContext, false);
		}

		// Token: 0x060053B6 RID: 21430 RVA: 0x00285D20 File Offset: 0x00283F20
		private void AuditAuthZenPolicyUpdate(bool oldValue, bool newValue, string auditPolicy, SharePointAuditOperation operation)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (oldValue == newValue)
			{
				ULS.SendTraceTag(23474710U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAuthZenPolicyUpdate: Skip auditing due to no change on {0} at site. OldValue: '{1}'. NewValue: '{2}'.", new object[] { auditPolicy, oldValue, newValue });
				return;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			spauditContext.ModifiedProperties.Add(auditPolicy, oldValue, newValue, this.BoolPolicyDecorator);
			spauditContext.SetCurrentUserAsOriginatingUser();
			SharePointAuditRecord.WriteSiteItem(operation, this, spauditContext, false);
		}

		// Token: 0x060053B7 RID: 21431 RVA: 0x00285D98 File Offset: 0x00283F98
		private void AuditAllowDenyDomainListUpdate(string oldAllowList, string newAllowList, string oldDenyList, string newDenyList)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			bool flag = string.Equals(oldAllowList, newAllowList, StringComparison.OrdinalIgnoreCase);
			bool flag2 = string.Equals(oldDenyList, newDenyList, StringComparison.OrdinalIgnoreCase);
			if (flag && flag2)
			{
				ULS.SendTraceTag(20308692U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAllowDenyDomainListUpdate: Skip auditing allow/deny list due to no change. OldValue for allow list: '{0}'. NewValue for allow list: '{1}'. OldValue for deny list: '{2}'. NewValue for deny list: '{3}'.", new object[] { oldAllowList, newAllowList, oldDenyList, newDenyList });
				return;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			if (!flag)
			{
				spauditContext.ModifiedProperties.Add(SPAuditPolicy.AllowDomainList, oldAllowList, newAllowList, null);
			}
			if (!flag2)
			{
				spauditContext.ModifiedProperties.Add(SPAuditPolicy.DenyDomainList, oldDenyList, newDenyList, null);
			}
			spauditContext.SetCurrentUserAsOriginatingUser();
			SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingPolicyChanged, this, spauditContext, false);
		}

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x060053B8 RID: 21432 RVA: 0x00285E32 File Offset: 0x00284032
		[ClientCallable]
		public SPEventReceiverDefinitionCollection EventReceivers
		{
			get
			{
				if (this.m_eventReceivers == null)
				{
					this.m_eventReceivers = new SPEventReceiverDefinitionCollection(this);
				}
				return this.m_eventReceivers;
			}
		}

		// Token: 0x060053B9 RID: 21433 RVA: 0x00285E50 File Offset: 0x00284050
		internal void SetHostHeaderSiteScheme(SPHostHeaderSiteUriScheme uriScheme, bool requireFarmAdmin)
		{
			if (!this.HostHeaderIsSiteName)
			{
				throw new NotSupportedException();
			}
			if (requireFarmAdmin && !this.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			SPHostHeaderSiteUri.ValidateUriScheme(uriScheme);
			ULS.SendTraceTag(294990U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting the scheme for host header site '{0}' to '{1}'.", new object[]
			{
				this.Url,
				SPHostHeaderSiteUri.GetSchemeString(uriScheme)
			});
			SPSite.BitField bitField = ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			if (SPHostHeaderSiteUriScheme.Https == uriScheme)
			{
				bitField = SPSite.BitField.httpsHostHeaderSiteUrlScheme;
			}
			this.SaveFlags(bitField, SPSite.BitField.httpsHostHeaderSiteUrlScheme, requireFarmAdmin);
			this.m_bitField = (SPSite.BitField)4294967295U;
		}

		// Token: 0x060053BA RID: 21434 RVA: 0x00285EDC File Offset: 0x002840DC
		public void Rename(Uri newUri)
		{
			this.Rename(newUri, false);
		}

		// Token: 0x060053BB RID: 21435 RVA: 0x00285EE6 File Offset: 0x002840E6
		public void Rename(Uri newUri, bool skipSiteMapUpdate)
		{
			this.Rename(newUri, skipSiteMapUpdate, false);
		}

		// Token: 0x060053BC RID: 21436 RVA: 0x00285EF4 File Offset: 0x002840F4
		internal void Rename(Uri newUri, bool skipSiteMapUpdate, bool skipFailures)
		{
			using (new SPMonitoredScope("SPSite Rename", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				ULS.SendTraceTag(25264977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Start SPSite.Rename, Current URL: {0} Target URL: {1}", new object[] { this.Url, newUri.AbsoluteUri });
				IList<SPSite.SiteRenameInfo> list = new List<SPSite.SiteRenameInfo>();
				List<SPSiteUrl> list2 = null;
				List<SPSiteUrl> list3 = null;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				try
				{
					if (this.ContentDatabase.IsAttachedToFarm)
					{
						flag3 = SPAlternateUrl.LookupCore(newUri, this.WebApplication.Farm) == null;
						flag = !this.HostHeaderIsSiteName && flag3;
						flag2 = this.HostHeaderIsSiteName && !flag3;
					}
				}
				catch
				{
				}
				if ((flag || flag2) && !this.ContentDatabase.SupportsHostHeaderConversion)
				{
					throw new NotSupportedException(SPResource.GetString("UnsupportedHostHeaderRename", new object[] { "16.0.16.0" }));
				}
				try
				{
					SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(this.ID, this.WebApplication.Farm);
					if (spsiteLookupInfo == null)
					{
						throw new ArgumentException(SPResource.GetString("SiteRenameSiteNotFound", new object[] { this.ID.ToString() }));
					}
					newUri = new Uri(newUri.ToString().TrimEnd(new char[] { '/' }), UriKind.Absolute);
					bool flag4 = !SPKillSwitch.IsActivated(SPSite.FastRenameHostHeaderKillSwitch, "10/21/2016", "FastRenameHostHeader") && this.ContentDatabase.SupportsUpdateSiteHostHeader && this.PrimaryUri.Scheme == newUri.Scheme && this.HostHeaderIsSiteName && flag3 && this.ServerRelativeUrl == "/" && newUri.AbsolutePath == "/" && this.SafeSubScriptionId != Guid.Empty;
					bool flag5 = false;
					if (flag4)
					{
						ULS.SendTraceTag(20755092U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site rename is only changing a site's host header, attempting to use bulk API; Current URL: {0} Target URL: {1}", new object[] { this.Url, newUri.AbsoluteUri });
						flag5 = this.TryRenameHostHeader(newUri, skipSiteMapUpdate, skipFailures);
					}
					if (!flag4 || !flag5)
					{
						IList<SPSite.SiteRenameInfo> sitesToRename = this.GetSitesToRename(newUri, spsiteLookupInfo);
						if (flag2 && sitesToRename.Count > 1)
						{
							throw new NotSupportedException(SPResource.GetString("HostHeaderRenameSupportsOnlyOne", new object[0]));
						}
						foreach (SPSite.SiteRenameInfo siteRenameInfo in sitesToRename)
						{
							using (SPSite spsite = new SPSite(siteRenameInfo.SiteId))
							{
								spsite.ValidateRename(siteRenameInfo.NewUri, siteRenameInfo.CurrentUri, flag3, this.AllowRenameIgnoreLockState);
							}
						}
						if ((flag3 || this.HostHeaderIsSiteName) && (!(this.ServerRelativeUrl == "/") || !(newUri.AbsolutePath == "/")))
						{
							Uri uri = SPAlternateUrl.Canonicalize(new Uri(this.Url));
							Uri uri2 = SPAlternateUrl.Canonicalize(newUri);
							if (!uri.Equals(uri2))
							{
								if (flag3)
								{
									ULS.SendTraceTag(25264978U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Converting site {0} to host header {1}", new object[] { this.Url, uri2.AbsoluteUri });
									ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri2, this.WebApplication.Farm);
									if (ispsiteLookupInfo == null && newUri.AbsolutePath != "/")
									{
										throw new ArgumentException(SPResource.GetString("HostHeaderSiteCreationRequiresExistingHostHeaderRootSite", new object[]
										{
											newUri.ToString(),
											uri2.ToString()
										}));
									}
									if (ispsiteLookupInfo != null)
									{
										List<SPSiteUrl> urlsForHostHeaderSite = this.WebApplication.ConfigurationDatabase.GetUrlsForHostHeaderSite(ispsiteLookupInfo.SiteId);
										list3 = new List<SPSiteUrl>();
										foreach (SPSiteUrl spsiteUrl in urlsForHostHeaderSite)
										{
											list3.Add(new SPSiteUrl
											{
												Url = new Uri(spsiteUrl.Url, newUri.AbsolutePath),
												Zone = spsiteUrl.Zone
											});
										}
									}
								}
								if (this.HostHeaderIsSiteName)
								{
									ULS.SendTraceTag(25264979U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Converting from host header {0} to {1}", new object[] { uri.AbsoluteUri, newUri.AbsoluteUri });
									list2 = this.GetUrls();
								}
							}
						}
						int num = 0;
						int num2 = 100;
						foreach (SPSite.SiteRenameInfo siteRenameInfo2 in sitesToRename)
						{
							using (SPSite spsite2 = new SPSite(siteRenameInfo2.SiteId))
							{
								SPSite.RemoveManagedPathUrls(spsite2, siteRenameInfo2.CurrentUri, list2);
								try
								{
									spsite2.RenameInternal(siteRenameInfo2.NewUri, flag, flag2, skipSiteMapUpdate);
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(24970137U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception caught while renaming site with SiteId {0} from {1} to {2}. Exception: {3}", new object[]
									{
										siteRenameInfo2.SiteId,
										siteRenameInfo2.CurrentUri.ToString(),
										siteRenameInfo2.NewUri.ToString(),
										ex
									});
									SPSite.AddManagedPathUrls(spsite2, siteRenameInfo2.CurrentUri, list2);
									if (!skipFailures)
									{
										ULS.SendTraceTag(36262477U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Triggering a rename roll back due to failure during renaming of site with SiteId {0} from {1} to {2}.", new object[]
										{
											siteRenameInfo2.SiteId,
											siteRenameInfo2.CurrentUri.ToString(),
											siteRenameInfo2.NewUri.ToString()
										});
										throw;
									}
									ULS.SendTraceTag(36262476U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "IGNORING failure during renaming of site with SiteId {0} from {1} to {2}. CONTINUING with rename of other sites.", new object[]
									{
										siteRenameInfo2.SiteId,
										siteRenameInfo2.CurrentUri.ToString(),
										siteRenameInfo2.NewUri.ToString()
									});
								}
								list.Add(siteRenameInfo2);
								SPSite.AddManagedPathUrls(spsite2, siteRenameInfo2.NewUri, list3);
							}
							num++;
							if (num % num2 == 0 || num == sitesToRename.Count)
							{
								ULS.SendTraceTag(25264980U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Renaming sites, total count: {0}, finished count: {1}, batch size {2}", new object[] { sitesToRename.Count, num, num2 });
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1975266U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception caught while renaming site: {0}", new object[] { ex2 });
					foreach (SPSite.SiteRenameInfo siteRenameInfo3 in list)
					{
						ULS.SendTraceTag(1975267U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Rolling back renamed site from {0} to {1}.", new object[]
						{
							siteRenameInfo3.NewUri.ToString(),
							siteRenameInfo3.CurrentUri.ToString()
						});
						using (SPSite spsite3 = new SPSite(siteRenameInfo3.SiteId))
						{
							try
							{
								SPSite.RemoveManagedPathUrls(spsite3, siteRenameInfo3.NewUri, list3);
								spsite3.RenameInternal(siteRenameInfo3.CurrentUri, flag2, flag, skipSiteMapUpdate);
								SPSite.AddManagedPathUrls(spsite3, siteRenameInfo3.CurrentUri, list2);
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(2175698U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Rollback failed for renaming site from {0} to {1}. Exception: {2}", new object[]
								{
									siteRenameInfo3.NewUri.ToString(),
									siteRenameInfo3.CurrentUri.ToString(),
									ex3
								});
							}
						}
					}
					throw;
				}
			}
		}

		// Token: 0x060053BD RID: 21437 RVA: 0x002867D8 File Offset: 0x002849D8
		private bool TryRenameHostHeader(Uri newUri, bool skipSiteMapUpdate, bool skipFailures = false)
		{
			Uri uri = new Uri(this.Url);
			this.ValidateRename(newUri, uri, true, this.AllowRenameIgnoreLockState);
			List<Guid> siteInfoDatabases = SPConfigurationDatabase.Local.GetSiteInfoDatabases(this.WebApplication, uri.Host, new Guid?(this.SafeSubScriptionId), null, null, Guid.Empty, Guid.Empty, true, null, null, null);
			ULS.SendTraceTag(25264981U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.RenameHostHeader: {0} DBs have sites with host header {1}", new object[] { siteInfoDatabases.Count, uri.Host });
			List<Guid> siteInfoDatabases2 = SPConfigurationDatabase.Local.GetSiteInfoDatabases(this.WebApplication, newUri.Host, new Guid?(this.SafeSubScriptionId), null, null, Guid.Empty, Guid.Empty, true, null, null, null);
			List<Guid> list = siteInfoDatabases.Intersect<Guid>(siteInfoDatabases2).ToList<Guid>();
			if (list.Count > 0)
			{
				if (!skipFailures)
				{
					ULS.SendTraceTag(20755093U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Cannot rename site host header because the following DB already contains sites with the target host header: {0}", new object[] { list[0] });
					return false;
				}
				ULS.SendTraceTag(36262478U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: The following DB already contains sites with the target host header: {0}. Continuing trying to rename site host header as skipFailures flag is set.", new object[] { list[0] });
			}
			if (!SPKillSwitch.IsActivated(SPSite.SkipHostHeaderRenameForSingleSiteKillSwitch, "05/09/2017", "SkipHostHeaderRenameForSingleSite") && siteInfoDatabases.Count == 1)
			{
				ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = SPFarm.Local.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
				if (ispsiteLookupProviderSiteSubscription != null)
				{
					long siteCountBySiteSubscriptionAndPathPrefix = ispsiteLookupProviderSiteSubscription.GetSiteCountBySiteSubscriptionAndPathPrefix(this.SafeSubScriptionId, uri.Host);
					ULS.SendTraceTag(25264982U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.RenameHostHeader: DB {0} have {1} sites with host header {2}", new object[]
					{
						siteInfoDatabases[0],
						siteCountBySiteSubscriptionAndPathPrefix,
						uri.Host
					});
					if (siteCountBySiteSubscriptionAndPathPrefix <= 50L)
					{
						ULS.SendTraceTag(23343298U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Using normal site rename process since host header site has very few sites under it: {0}", new object[] { uri.Host });
						return false;
					}
				}
			}
			List<Guid> list2 = new List<Guid>();
			try
			{
				int num = 0;
				foreach (Guid guid in siteInfoDatabases)
				{
					list2.Add(guid);
					SPContentDatabase spcontentDatabase = this.WebApplication.ContentDatabases[guid];
					spcontentDatabase.RenameHostHeaderSites(uri, newUri, this.SafeSubScriptionId, skipSiteMapUpdate, skipFailures);
					num++;
					ULS.SendTraceTag(25264983U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.RenameHostHeader: finished renaming host header sites in {0} out of {1} DBs", new object[] { num, siteInfoDatabases.Count });
				}
			}
			catch (Exception ex)
			{
				if (skipFailures)
				{
					ULS.SendTraceTag(36262481U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Exception caught while renaming site host header, SKIPPING rolling back changes: {0}", new object[] { ex });
					using (List<Guid>.Enumerator enumerator2 = list2.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Guid guid2 = enumerator2.Current;
							try
							{
								SPContentDatabase spcontentDatabase2 = this.WebApplication.ContentDatabases[guid2];
								ULS.SendTraceTag(36262482U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Skipping roll back of site renamed in DB [Id: {0}, Name: {1}]", new object[] { guid2, spcontentDatabase2.Name });
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(36262483U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Skipping roll back of site renamed in DB [Id: {0}]. Execption retreiving db object: {2}", new object[] { guid2, ex2 });
							}
						}
						goto IL_0489;
					}
					goto IL_03D8;
					IL_0489:
					goto IL_048B;
				}
				IL_03D8:
				ULS.SendTraceTag(20755094U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Exception caught while renaming site host header, rolling back change: {0}", new object[] { ex });
				foreach (Guid guid3 in list2)
				{
					try
					{
						SPContentDatabase spcontentDatabase3 = this.WebApplication.ContentDatabases[guid3];
						spcontentDatabase3.RenameHostHeaderSites(newUri, uri, this.SafeSubScriptionId, skipSiteMapUpdate, skipFailures);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(20755095U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSite.RenameHostHeader: Exception caught rolling back changes in DB {0} : {1}", new object[] { guid3, ex3 });
					}
				}
				throw;
			}
			IL_048B:
			ULS.SendTraceTag(20755096U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.RenameHostHeader: suceessfully updated host header URL: Old URL: {0} Current URL: {1}", new object[] { uri.AbsoluteUri, newUri.AbsoluteUri });
			return true;
		}

		// Token: 0x060053BE RID: 21438 RVA: 0x00286D3C File Offset: 0x00284F3C
		private static void RemoveManagedPathUrls(SPSite site, Uri currentUri, List<SPSiteUrl> urlsToRemove)
		{
			if (urlsToRemove != null)
			{
				int num = 0;
				int num2 = 100;
				foreach (SPSiteUrl spsiteUrl in urlsToRemove)
				{
					if (spsiteUrl.Url != currentUri)
					{
						site.RemoveUrlInternal(site.ID, spsiteUrl.Url, spsiteUrl.Zone, spsiteUrl.AppSiteDomainId);
					}
					num++;
					if (num % num2 == 0 || num == urlsToRemove.Count)
					{
						ULS.SendTraceTag(25264984U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Removing managed path urls, total count: {0}, finished count: {1}, batch size {2}", new object[] { urlsToRemove.Count, num, num2 });
					}
				}
			}
		}

		// Token: 0x060053BF RID: 21439 RVA: 0x00286E18 File Offset: 0x00285018
		private static void AddManagedPathUrls(SPSite site, Uri newUri, List<SPSiteUrl> urlsToAdd)
		{
			if (urlsToAdd != null)
			{
				int num = 0;
				int num2 = 100;
				foreach (SPSiteUrl spsiteUrl in urlsToAdd)
				{
					if (spsiteUrl.Url != newUri)
					{
						site.SetUrlInternal(spsiteUrl.Url, spsiteUrl.Zone, false);
					}
					num++;
					if (num % num2 == 0 || num == urlsToAdd.Count)
					{
						ULS.SendTraceTag(25264985U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding managed path urls, total count: {0}, finished count: {1}, batch size {2}", new object[] { urlsToAdd.Count, num, num2 });
					}
				}
			}
		}

		// Token: 0x060053C0 RID: 21440 RVA: 0x00286EE4 File Offset: 0x002850E4
		private IList<SPSite.SiteRenameInfo> GetSitesToRename(Uri newUri, ISPSiteLookupInfo siteInfo)
		{
			ULS.SendTraceTag(25264986U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Getting all sites for rename under URL: {0}", new object[] { this.Url });
			IList<SPSite.SiteRenameInfo> list = new List<SPSite.SiteRenameInfo>();
			Uri uri = new Uri(this.Url);
			list.Add(new SPSite.SiteRenameInfo
			{
				SiteId = this.ID,
				CurrentUri = uri,
				NewUri = newUri
			});
			if (this.HostHeaderIsSiteName && this.ServerRelativeUrl == "/")
			{
				Dictionary<Guid, SPSite.SiteUrlInfo> siteIdAndManagedPaths = this.GetSiteIdAndManagedPaths(siteInfo.Path, siteInfo.HostHeaderSiteUriScheme);
				if (newUri.AbsolutePath == "/")
				{
					using (Dictionary<Guid, SPSite.SiteUrlInfo>.Enumerator enumerator = siteIdAndManagedPaths.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<Guid, SPSite.SiteUrlInfo> keyValuePair = enumerator.Current;
							list.Add(new SPSite.SiteRenameInfo
							{
								SiteId = keyValuePair.Key,
								CurrentUri = new Uri(uri, keyValuePair.Value.PathAndQuery),
								NewUri = new Uri(newUri, keyValuePair.Value.PathAndQuery)
							});
						}
						return list;
					}
				}
				if (siteIdAndManagedPaths.Count > 0)
				{
					throw new NotSupportedException(SPResource.GetString("HostHeaderRenameSupportsOnlyOne", new object[0]));
				}
			}
			return list;
		}

		// Token: 0x060053C1 RID: 21441 RVA: 0x00287048 File Offset: 0x00285248
		private void RenameInternal(Uri newUri, bool convertToHostHeader, bool convertFromHostHeader, bool skipSiteMapUpdate)
		{
			if (newUri == null)
			{
				throw new ArgumentNullException("newUri");
			}
			if ((convertToHostHeader || convertFromHostHeader) && !this.ContentDatabase.SupportsHostHeaderConversion)
			{
				throw new NotSupportedException(SPResource.GetString("UnsupportedHostHeaderRename", new object[] { "16.0.16.0" }));
			}
			ULS.SendTraceTag(1953194614U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Renaming the site {0} to {1}.", new object[] { this.Url, newUri.OriginalString });
			Uri uri = new Uri(this.Url);
			if (uri.Equals(newUri))
			{
				ULS.SendTraceTag(1975296U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Current and new url are the same, returning.");
				return;
			}
			ULS.SendTraceTag(1953194615U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Performing standard site collection url validation.");
			string text = newUri.ToString();
			Uri uri2;
			string text2;
			SPSiteCollection.ValidateSiteUrlEx(this.WebApplication, this.Zone, ref text, (this.HostHeaderIsSiteName || convertToHostHeader) && !convertFromHostHeader, out uri2, out text2);
			ULS.SendTraceTag(1953194617U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Performing the configuration database portion of site rename.");
			if (this.ContentDatabase.SupportsUpdateAllSitesDateRowAdded)
			{
				ULS.SendTraceTag(25264987U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating all sites DateRowAdded column to prevent orphan detector.");
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateAllSitesDateRowAdded(new Guid?(this.ID)))
				{
					this.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			if (!convertToHostHeader && !convertFromHostHeader)
			{
				if (this.HostHeaderIsSiteName)
				{
					this.WebApplication.ConfigurationDatabase.RenameHostHeaderSite(this.ID, newUri);
				}
				else
				{
					this.WebApplication.ConfigurationDatabase.RenamePathBasedSite(this.ID, newUri);
				}
			}
			try
			{
				ULS.SendTraceTag(1953194618U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Performing the content database portion of site rename.");
				uri2 = new Uri(uri2, text);
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_RenameSiteTransactional(new Guid?(this.ID), uri.ToString(), uri2.ToString(), new bool?(convertToHostHeader), new bool?(convertFromHostHeader)))
				{
					if (!this.ContentDatabase.SupportsHostHeaderConversion)
					{
						spsqlCommand2.Parameters.RemoveAt("@ConvertToHostHeader");
						spsqlCommand2.Parameters.RemoveAt("@ConvertFromHostHeader");
					}
					this.SqlSession.ExecuteNonQuery(spsqlCommand2);
					if (spsqlCommand2.ReturnValue != 0)
					{
						throw new SPException(string.Format(CultureInfo.InvariantCulture, "Error while renaming site in Content DB. Return Value: {0}", new object[] { (int)SPWin32ErrorHelper.HresultFromWin32((uint)spsqlCommand2.ReturnValue) }));
					}
				}
			}
			catch
			{
				ULS.SendTraceTag(1953194849U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Rolling back the configuration database portion of a site rename.");
				try
				{
					if (!skipSiteMapUpdate && !convertToHostHeader && !convertFromHostHeader && this.ContentDatabase != null)
					{
						this.ContentDatabase.RestoreSiteMap(this.WebApplication, true, this.ID);
					}
				}
				catch
				{
					ULS.SendTraceTag(1953194850U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The configuration database portion of a site rename could not be rolled back. An orphan has been created.");
				}
				throw;
			}
			finally
			{
				SPSite.InvalidateCacheEntry(uri, this.ID);
				this.Invalidate();
			}
			if (!skipSiteMapUpdate && (convertToHostHeader || convertFromHostHeader))
			{
				this.ContentDatabase.RestoreSiteMap(this.WebApplication, true, this.ID);
			}
			ULS.SendTraceTag(1975297U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Rename completed.");
		}

		// Token: 0x060053C2 RID: 21442 RVA: 0x002873F4 File Offset: 0x002855F4
		private void ValidateRename(Uri newUri, Uri currentUri, bool isNewNameHostHeader, bool allowRenameIgnoreLockState)
		{
			ULS.SendTraceTag(1975298U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Validating renaming the site {0} to {1}. allowRenameIgnoreLockState = {2}", new object[]
			{
				currentUri.ToString(),
				newUri.ToString(),
				allowRenameIgnoreLockState.ToString()
			});
			this.VerifyAttachState();
			this.EnsureFarmAdmin();
			if (!this.HostHeaderIsSiteName && !isNewNameHostHeader && (newUri.Scheme != currentUri.Scheme || newUri.Host != currentUri.Host || newUri.Port != currentUri.Port))
			{
				throw new ArgumentException(SPResource.GetString("SiteRenameInvalidUrl", new object[] { newUri.OriginalString, currentUri.OriginalString }));
			}
			if (this.HostHeaderIsSiteName && this.WebApplication.WebService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
			{
				ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(currentUri, this.WebApplication.Farm);
				if (ispsiteLookupInfo.HostHeaderSiteUriScheme != SPHostHeaderSiteUri.SchemeFromUri(currentUri) || !(ispsiteLookupInfo.Path == SPSite.GetHostHeaderLookupKey(currentUri, this.WebApplication.Farm)))
				{
					throw new ArgumentException(SPResource.GetString("SiteRenamePrimaryUrlOnly", new object[] { currentUri.OriginalString }));
				}
				if (string.Equals(newUri.AbsolutePath, currentUri.AbsolutePath, StringComparison.OrdinalIgnoreCase))
				{
					foreach (SPSiteUrl spsiteUrl in this.GetUrls())
					{
						Uri url = spsiteUrl.Url;
						if (newUri.Scheme == url.Scheme && string.Equals(newUri.Authority, url.Authority, StringComparison.OrdinalIgnoreCase))
						{
							throw new ArgumentException(SPResource.GetString("CannotChangePrimaryUrlToSecondaryUrl", new object[0]));
						}
					}
				}
			}
			if (!string.Equals(newUri.AbsolutePath, currentUri.AbsolutePath, StringComparison.Ordinal))
			{
				SPPrefixCollection spprefixCollection = (this.HostHeaderIsSiteName ? this.WebApplication.WebService.HostHeaderPrefixes : this.WebApplication.Prefixes);
				if (this.HostHeaderIsSiteName && currentUri.AbsolutePath == "/")
				{
					string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(newUri.ToString());
					string text = spprefixCollection.FindSiteRoot(serverRelUrlFromFullUrl);
					if (text == null || !text.Equals(serverRelUrlFromFullUrl, StringComparison.OrdinalIgnoreCase))
					{
						throw new ArgumentException(SPResource.GetString("ManagedPathNotExist", new object[0]));
					}
				}
				else
				{
					if (spprefixCollection.Contains(currentUri.AbsolutePath.Substring(1)))
					{
						throw new ArgumentException(SPResource.GetString("SiteRenameInvalidUrl", new object[] { newUri.OriginalString, currentUri.OriginalString }));
					}
					if (!isNewNameHostHeader || !(newUri.AbsolutePath == "/"))
					{
						string[] segments = newUri.Segments;
						string[] segments2 = currentUri.Segments;
						if (segments.Length != segments2.Length)
						{
							throw new ArgumentException(SPResource.GetString("SiteRenameInvalidUrl", new object[] { newUri.OriginalString, currentUri.OriginalString }));
						}
						for (int i = 0; i < segments.Length - 1; i++)
						{
							if (!string.Equals(segments[i], segments2[i], StringComparison.Ordinal))
							{
								throw new ArgumentException(SPResource.GetString("SiteRenameInvalidUrl", new object[] { newUri.OriginalString, currentUri.OriginalString }));
							}
						}
					}
				}
				if (this.IsReadLocked || this.WriteLocked)
				{
					if (allowRenameIgnoreLockState)
					{
						ULS.SendTraceTag(21501405U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSite.ValidateRename: Overriding lock conditions as allowRenameIgnoreLockState is True - this.IsReadLocked: {0}, this.WriteLocked: {1}", new object[]
						{
							this.IsReadLocked.ToString(),
							this.WriteLocked.ToString()
						});
						return;
					}
					throw new ArgumentException(SPResource.GetString("SiteLockedOrOverquota", new object[0]));
				}
			}
		}

		// Token: 0x060053C3 RID: 21443 RVA: 0x0028785C File Offset: 0x00285A5C
		internal void SetWebDavUrl(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentException("uri");
			}
			SPSite.VerifyMultiUrlMode();
			if (!this.HostHeaderIsSiteName)
			{
				throw new ArgumentException(SPResource.GetString("SetUrlsNotApplicableOnNonHostHeaderSite", new object[] { this.Url }));
			}
			Uri rootWebDavUri = SPAlternateUrl.Canonicalize(uri);
			ULS.SendTraceTag(8413975U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetWebDavUrl - Check if root site has the webdav url set yet. rootWebDavUri: {0}", new object[] { rootWebDavUri.ToString() });
			if (!rootWebDavUri.Equals(uri) && SPSiteCache.LookupHostHeaderSite(rootWebDavUri, this.WebApplication.Farm) == null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					Uri uri2 = SPAlternateUrl.Canonicalize(new Uri(this.Url));
					ULS.SendTraceTag(8413976U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetWebDavUrl - Root site does not have the webdav url set. rootUrl: {0}", new object[] { uri2.ToString() });
					using (SPSite spsite = new SPSite(uri2.ToString()))
					{
						spsite.SetUrlInternal(rootWebDavUri, SPUrlZone.Custom, false);
					}
				});
			}
			ULS.SendTraceTag(8413977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetWebDavUrl - Set webdav url {0}", new object[] { uri.ToString() });
			this.SetUrlInternal(uri, SPUrlZone.Custom, false);
		}

		// Token: 0x060053C4 RID: 21444 RVA: 0x00287968 File Offset: 0x00285B68
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void SetUrl(Uri uri, SPUrlZone zone)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			SPSite.VerifyMultiUrlMode();
			Uri uri2 = new Uri(this.Url);
			if (!this.HostHeaderIsSiteName)
			{
				throw new ArgumentException(SPResource.GetString("SetUrlsNotApplicableOnNonHostHeaderSite", new object[] { uri2.OriginalString }));
			}
			bool flag = string.Equals(uri2.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase);
			bool flag2 = string.Equals(uri.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase);
			if (!flag)
			{
				throw new ArgumentException(SPResource.GetString("SetUrlNotApplicableOnManagedPathSite", new object[]
				{
					uri2.OriginalString,
					SPAlternateUrl.Canonicalize(uri2).OriginalString
				}));
			}
			if (!flag2)
			{
				throw new ArgumentException(SPResource.GetString("NoManagedPathUrlToRootSite", new object[] { uri.OriginalString, uri.PathAndQuery, uri2.OriginalString }));
			}
			this.SetUrlInternal(uri, zone, true);
		}

		// Token: 0x060053C5 RID: 21445 RVA: 0x00287A64 File Offset: 0x00285C64
		internal void SetManagedPathUrl(Uri uri, SPUrlZone zone)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			SPSite.VerifyMultiUrlMode();
			Uri uri2 = new Uri(this.Url);
			if (!this.HostHeaderIsSiteName || !string.Equals(uri2.PathAndQuery, uri.PathAndQuery, StringComparison.OrdinalIgnoreCase) || string.Equals(uri2.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase) || string.Equals(uri.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SPResource.GetString("CannotSetUrlForManagedPathSite", new object[]
				{
					uri.OriginalString,
					SPAlternateUrl.Canonicalize(uri2).OriginalString,
					uri2.OriginalString
				}));
			}
			this.SetUrlInternal(uri, zone, false);
		}

		// Token: 0x060053C6 RID: 21446 RVA: 0x00287B1C File Offset: 0x00285D1C
		private Dictionary<Guid, SPSite.SiteUrlInfo> GetSiteIdAndManagedPaths(string siteUrl, SPHostHeaderSiteUriScheme uriScheme)
		{
			ULS.SendTraceTag(25264988U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Querying configuration database for managed path site collections with root path {0}", new object[] { siteUrl });
			List<SPSiteLookupInfo> list = this.WebApplication.ConfigurationDatabase.LookupManagedPathSitesByRootHostHeader(siteUrl, uriScheme);
			int length = siteUrl.Length;
			Dictionary<Guid, SPSite.SiteUrlInfo> dictionary = new Dictionary<Guid, SPSite.SiteUrlInfo>();
			foreach (SPSiteLookupInfo spsiteLookupInfo in list)
			{
				if (spsiteLookupInfo.Path.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase))
				{
					string text = spsiteLookupInfo.Path.Substring(length);
					if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						dictionary[spsiteLookupInfo.SiteId] = new SPSite.SiteUrlInfo
						{
							PathAndQuery = text,
							AppSiteDomainId = ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId
						};
					}
				}
			}
			ULS.SendTraceTag(25264989U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully get {0} managed path site collections with root path {1}", new object[] { dictionary.Count, siteUrl });
			return dictionary;
		}

		// Token: 0x060053C7 RID: 21447 RVA: 0x00287C38 File Offset: 0x00285E38
		private void SetUrlInternal(Uri uri, SPUrlZone zone, bool isRootSite)
		{
			ULS.SendTraceTag(1716514U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Setting site url {0} to zone {1}.", new object[] { uri.OriginalString, zone });
			Uri uri2 = new Uri(this.Url);
			ULS.SendTraceTag(1716515U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Performing standard site collection url validation.");
			string text = uri.ToString();
			Uri uri3;
			string text2;
			SPSiteCollection.ValidateSiteUrlEx(this.WebApplication, zone, ref text, this.HostHeaderIsSiteName, out uri3, out text2);
			Uri hostNamedSiteUrl = SPAlternateUrl.GetHostNamedSiteUrl(this.ID, zone, this.WebApplication.Farm);
			if (hostNamedSiteUrl != null && hostNamedSiteUrl != uri)
			{
				throw new ArgumentException(SPResource.GetString("CannotHaveMoreThanOneUrlPerZone", new object[]
				{
					uri.AbsoluteUri,
					zone.ToString(),
					hostNamedSiteUrl.AbsoluteUri
				}));
			}
			ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri, this.WebApplication.Farm);
			if (ispsiteLookupInfo != null && ispsiteLookupInfo.SiteId != this.ID)
			{
				throw new ArgumentException("Url {0} already in use!", uri.OriginalString);
			}
			if (ispsiteLookupInfo == null)
			{
				this.AddUrl(this.ID, uri, zone);
			}
			else
			{
				if (this.IsPrimaryUri(uri))
				{
					throw new ArgumentException(SPResource.GetString("CannotChangePrimaryUrlZone", new object[0]));
				}
				SPUrlZone spurlZone = SPSiteCache.LookupZoneForHostHeaderSite(uri, this.WebApplication.Farm);
				this.UpdateZone(this.ID, uri, zone, spurlZone);
				SPSite.InvalidateCacheEntry(uri, this.ID);
			}
			if (isRootSite)
			{
				string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(uri2, this.WebApplication.Farm);
				Dictionary<Guid, SPSite.SiteUrlInfo> siteIdAndManagedPaths = this.GetSiteIdAndManagedPaths(hostHeaderLookupKey, SPHostHeaderSiteUri.SchemeFromUri(uri2));
				foreach (Guid guid in siteIdAndManagedPaths.Keys)
				{
					SPSite.SiteUrlInfo siteUrlInfo = siteIdAndManagedPaths[guid];
					Uri uri4 = new Uri(uri, siteUrlInfo.PathAndQuery);
					ISPSiteLookupInfo ispsiteLookupInfo2 = SPSiteCache.LookupHostHeaderSite(uri4, this.WebApplication.Farm);
					if (ispsiteLookupInfo2 != null && ispsiteLookupInfo2.SiteId != guid)
					{
						throw new ArgumentException("Url {0} already in use!", uri4.OriginalString);
					}
					if (ispsiteLookupInfo2 == null)
					{
						this.AddUrl(guid, uri4, zone);
					}
					else
					{
						SPUrlZone spurlZone2 = SPSiteCache.LookupZoneForHostHeaderSite(uri4, this.WebApplication.Farm);
						this.UpdateZone(guid, uri4, zone, spurlZone2);
						SPSite.InvalidateCacheEntry(uri4, guid);
					}
				}
			}
			ULS.SendTraceTag(25264990U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully set site url {0} to zone {1}.", new object[] { uri.OriginalString, zone });
		}

		// Token: 0x060053C8 RID: 21448 RVA: 0x00287EFC File Offset: 0x002860FC
		private bool IsPrimaryUri(Uri uri)
		{
			return uri.Scheme == this.PrimaryUri.Scheme && string.Equals(uri.Host, this.PrimaryUri.Host, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060053C9 RID: 21449 RVA: 0x00287F34 File Offset: 0x00286134
		private void InvalidateCacheEntries(Guid rootSiteID, Uri rootUri, Dictionary<Guid, SPSite.SiteUrlInfo> uriForManagedPathSites)
		{
			SPSite.InvalidateCacheEntry(rootUri, rootSiteID);
			foreach (Guid guid in uriForManagedPathSites.Keys)
			{
				SPSite.SiteUrlInfo siteUrlInfo = uriForManagedPathSites[guid];
				Uri uri = new Uri(rootUri, siteUrlInfo.PathAndQuery);
				SPSite.InvalidateCacheEntry(uri, guid);
			}
		}

		// Token: 0x060053CA RID: 21450 RVA: 0x00287FA8 File Offset: 0x002861A8
		private void AddUrl(Guid siteId, Uri uri, SPUrlZone zone)
		{
			string text = null;
			ULS.SendTraceTag(2375905U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding url " + uri.ToString() + " in configuration database.");
			this.WebApplication.ConfigurationDatabase.AddUrlToHostHeaderSite(siteId, uri, zone, null, out text);
			try
			{
				ULS.SendTraceTag(2375906U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding url " + uri.ToString() + " in the content database.");
				SPContentDatabase spcontentDatabase = null;
				if (this.WebApplication != null && this.WebApplication.Farm != null && !SPFarm.CheckFlag(ServerDebugFlags.DisableOfficeMain2561268Fix))
				{
					SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(siteId, this.WebApplication.Farm);
					if (spsiteLookupInfo != null && this.ContentDatabaseId != spsiteLookupInfo.DatabaseId)
					{
						spcontentDatabase = this.WebApplication.ContentDatabases[spsiteLookupInfo.DatabaseId];
					}
				}
				if (spcontentDatabase == null)
				{
					spcontentDatabase = this.ContentDatabase;
				}
				spcontentDatabase.AddUrlToHostHeaderSite(siteId, uri, zone, text, false);
			}
			catch
			{
				ULS.SendTraceTag(2375907U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Rolling back the configuration database portion of adding a URL.");
				try
				{
					this.WebApplication.ConfigurationDatabase.RemoveUrlFromHostHeaderSite(siteId, uri);
				}
				catch
				{
					ULS.SendTraceTag(2375936U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The configuration database portion of adding a URL could not be rolled back.  A orphan has been created.");
				}
				throw;
			}
		}

		// Token: 0x060053CB RID: 21451 RVA: 0x00288108 File Offset: 0x00286308
		private void UpdateZone(Guid siteId, Uri uri, SPUrlZone zone, SPUrlZone origZone)
		{
			ULS.SendTraceTag(2375937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting zone for url " + uri.ToString() + " in configuration database.");
			this.WebApplication.ConfigurationDatabase.SetZoneForHostHeaderSiteUrl(siteId, uri, zone);
			try
			{
				ULS.SendTraceTag(2375938U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting zone for url " + uri.ToString() + " in the content database.");
				this.ContentDatabase.SetZoneForHostHeaderSiteUrl(siteId, uri, zone);
			}
			catch
			{
				ULS.SendTraceTag(2375939U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Rolling back the configuration database portion of updating URL zone.");
				try
				{
					this.WebApplication.ConfigurationDatabase.SetZoneForHostHeaderSiteUrl(siteId, uri, origZone);
				}
				catch
				{
					ULS.SendTraceTag(2375940U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The configuration database portion of updating URL zone could not be rolled back.  A orphan has been created.");
				}
				throw;
			}
		}

		// Token: 0x060053CC RID: 21452 RVA: 0x002881E8 File Offset: 0x002863E8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void RemoveUrl(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (!this.HostHeaderIsSiteName)
			{
				throw new ArgumentException(SPResource.GetString("RemoveUrlsNotApplicableOnNonHostHeaderSite", new object[] { this.Url }));
			}
			SPSite.VerifyMultiUrlMode();
			ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri, this.WebApplication.Farm);
			if (ispsiteLookupInfo == null || ispsiteLookupInfo.SiteId != this.ID)
			{
				throw new ArgumentException("Uri {0} does not exist for this site collection.", uri.OriginalString);
			}
			if (!(ispsiteLookupInfo is SPSiteLookupInfo))
			{
				throw new ArgumentException("Uri {0} is for an application.", uri.OriginalString);
			}
			if (ispsiteLookupInfo.HostHeaderSiteUriScheme == SPHostHeaderSiteUri.SchemeFromUri(uri) && ispsiteLookupInfo.Path == SPSite.GetHostHeaderLookupKey(uri, this.WebApplication.Farm))
			{
				throw new ArgumentException("Cannot remove the primary url for this site collection. Perform a site rename instead.");
			}
			if (!this.HostHeaderIsSiteName || !string.Equals(uri.PathAndQuery, "/", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SPResource.GetString("InvalidSiteRenameUrl", new object[] { uri.OriginalString }));
			}
			ULS.SendTraceTag(1716550U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Removing site url {0}.", new object[] { uri.OriginalString });
			SPUrlZone spurlZone = SPSiteCache.LookupZoneForHostHeaderSite(uri, this.WebApplication.Farm);
			string appSiteDomainId = ispsiteLookupInfo.AppSiteDomainId;
			Dictionary<Guid, SPSite.SiteUrlInfo> siteIdAndManagedPaths = this.GetSiteIdAndManagedPaths(ispsiteLookupInfo.Path, ispsiteLookupInfo.HostHeaderSiteUriScheme);
			this.RemoveUrlInternal(this.ID, uri, spurlZone, appSiteDomainId);
			foreach (Guid guid in siteIdAndManagedPaths.Keys)
			{
				SPSite.SiteUrlInfo siteUrlInfo = siteIdAndManagedPaths[guid];
				Uri uri2 = new Uri(uri, siteUrlInfo.PathAndQuery);
				this.RemoveUrlInternal(guid, uri2, spurlZone, siteUrlInfo.AppSiteDomainId);
			}
			this.InvalidateCacheEntries(this.ID, uri, siteIdAndManagedPaths);
		}

		// Token: 0x060053CD RID: 21453 RVA: 0x002883E4 File Offset: 0x002865E4
		private void RemoveUrlInternal(Guid siteId, Uri uri, SPUrlZone origZone, string origAppSiteDomainId)
		{
			ULS.SendTraceTag(1716552U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Removing url {0} from configuration database.", new object[] { uri.OriginalString });
			this.WebApplication.ConfigurationDatabase.RemoveUrlFromHostHeaderSite(siteId, uri);
			try
			{
				ULS.SendTraceTag(1716554U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Removing url {0} from the content database.", new object[] { uri.OriginalString });
				this.ContentDatabase.RemoveUrlFromHostHeaderSite(siteId, uri);
			}
			catch
			{
				ULS.SendTraceTag(1716555U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Rolling back the configuration database portion of URL removing.");
				try
				{
					string text = null;
					this.WebApplication.ConfigurationDatabase.AddUrlToHostHeaderSite(siteId, uri, origZone, origAppSiteDomainId, out text);
				}
				catch
				{
					ULS.SendTraceTag(1716556U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The configuration database portion of URL removing could not be rolled back.  A orphan has been created.");
				}
				throw;
			}
		}

		// Token: 0x060053CE RID: 21454 RVA: 0x002884CC File Offset: 0x002866CC
		public List<SPSiteUrl> GetUrls()
		{
			SPSite.VerifyMultiUrlMode();
			if (!this.HostHeaderIsSiteName)
			{
				throw new ArgumentException(SPResource.GetString("GetUrlsNotApplicableOnNonHostHeaderSite", new object[] { this.Url }));
			}
			return this.WebApplication.ConfigurationDatabase.GetUrlsForHostHeaderSite(this.ID);
		}

		// Token: 0x060053CF RID: 21455 RVA: 0x00288520 File Offset: 0x00286720
		internal static void VerifyMultiUrlMode()
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2462018U, ULSCat.msoulscat_WSS_General, "DefaultContentServiceNotConfigured", new object[0]);
			}
			if (contentService.RequestRoutingMode != SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
			{
				throw new InvalidOperationException("Only available when routing mode is HostHeaderSiteBasedMultiUrl");
			}
		}

		// Token: 0x060053D0 RID: 21456 RVA: 0x0028856C File Offset: 0x0028676C
		internal void SetSiteSubscription(Guid siteSubscriptionId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", new object[] { siteSubscriptionId }), "siteSubscriptionId");
			}
			if (this.SiteSubscription != null)
			{
				throw new InvalidOperationException(SPResource.GetString("SubscriptionChangeNotAllowed", new object[0]));
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSubscription(new Guid?(this.ID), siteSubscriptionId.ToByteArray()))
			{
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					if (returnValue != 5)
					{
						throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_SetSubscription", spsqlCommand.ReturnValue }));
					}
					throw new InvalidOperationException(SPResource.GetString("SubscriptionChangeNotAllowed", new object[0]));
				}
				else
				{
					this.m_Subscription = new SPSiteSubscription(null, siteSubscriptionId, this.m_ConfigurationDatabase.Farm, this.m_Zone);
				}
			}
		}

		// Token: 0x060053D1 RID: 21457 RVA: 0x00288688 File Offset: 0x00286888
		internal bool SetSitePlatformVersion(Version schemaVersion)
		{
			bool flag;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSitePlatformVersion(new Guid?(this.ID), schemaVersion.ToString()))
			{
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue == 0)
				{
					this.InitSchemaVersion(schemaVersion);
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x060053D2 RID: 21458 RVA: 0x002886F0 File Offset: 0x002868F0
		internal bool AllowFeaturePackBasedFeatureActivation(SPFeatureDefinition featureDefinition)
		{
			if (this.SiteSubscription == null)
			{
				return true;
			}
			if (null == featureDefinition)
			{
				throw new ArgumentNullException("featureDefinition");
			}
			if (!this.m_FeaturePackFeatureDefinitionsInitialized)
			{
				lock (this.m_FeaturePackFeatureDefinitionsLock)
				{
					if (!this.m_FeaturePackFeatureDefinitionsInitialized)
					{
						SPServiceContext context = SPServiceContext.GetContext(this);
						SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
						this.m_FeaturePackFeatureDefinitions = settings.GetFeaturePackFeatureDefinitions();
						this.m_FeaturePackFeatureDefinitionsInitialized = true;
					}
				}
			}
			bool flag2 = false;
			if (this.m_FeaturePackFeatureDefinitions == null)
			{
				flag2 = true;
			}
			else if (SPFeatureScope.Site != featureDefinition.Scope && SPFeatureScope.Web != featureDefinition.Scope)
			{
				flag2 = true;
			}
			else if (this.m_FeaturePackFeatureDefinitions.Contains(featureDefinition))
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x060053D3 RID: 21459 RVA: 0x002887B0 File Offset: 0x002869B0
		// (set) Token: 0x060053D4 RID: 21460 RVA: 0x002887D4 File Offset: 0x002869D4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPAdministrationSiteType AdministrationSiteType
		{
			get
			{
				SPAdministrationSiteType spadministrationSiteType = SPAdministrationSiteType.None;
				if ((this.Flags & SPSite.BitField.tenantAdministrationSite) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled))
				{
					spadministrationSiteType = SPAdministrationSiteType.TenantAdministration;
				}
				return spadministrationSiteType;
			}
			set
			{
				if (!this.WebApplication.Farm.CurrentUserIsAdministrator(true))
				{
					throw new UnauthorizedAccessException();
				}
				ULS.SendTraceTag(1681273908U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting the administration site type to '{0}' for site url '{1}'", new object[]
				{
					value.ToString(),
					this.Url
				});
				SPSite.BitField bitField = ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
				if (SPAdministrationSiteType.TenantAdministration == value)
				{
					bitField = SPSite.BitField.tenantAdministrationSite;
					if (this.SiteSubscription != null)
					{
						SPTenantAdmin.SetTenantAdministrationSiteId(this.SiteSubscription, this.ID);
					}
				}
				else if ((this.Flags & SPSite.BitField.tenantAdministrationSite) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled) && this.SiteSubscription != null)
				{
					SPTenantAdmin.RemoveTenantAdministrationSiteId(this.SiteSubscription);
				}
				this.SaveFlags(bitField, SPSite.BitField.tenantAdministrationSite);
				this.m_bitField = (SPSite.BitField)4294967295U;
			}
		}

		// Token: 0x060053D5 RID: 21461 RVA: 0x0028888C File Offset: 0x00286A8C
		internal string MakeNonAppHostHeaderUrl(string serverRelativeUrl)
		{
			if (!this.AppWebRequest)
			{
				return this.MakeFullUrl(serverRelativeUrl);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.AppHostHeaderRedirectDomain);
			if (!string.IsNullOrEmpty(serverRelativeUrl) && serverRelativeUrl != "/")
			{
				if (!serverRelativeUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append("/");
				}
				stringBuilder.Append(serverRelativeUrl);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060053D6 RID: 21462 RVA: 0x002888F9 File Offset: 0x00286AF9
		internal SPResourcePath MakeNonAppHostHeaderUrl(SPResourcePath serverRelativePath)
		{
			return SPResourcePath.FromDecodedUrl(this.MakeNonAppHostHeaderUrl(SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath)));
		}

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x060053D7 RID: 21463 RVA: 0x0028890C File Offset: 0x00286B0C
		internal string AppSiteDomainPrefix
		{
			get
			{
				return this.m_appSiteDomainPrefix;
			}
		}

		// Token: 0x17001786 RID: 6022
		// (get) Token: 0x060053D8 RID: 21464 RVA: 0x00288914 File Offset: 0x00286B14
		internal string SiteSubscriptionName
		{
			get
			{
				return this.m_subscriptionName;
			}
		}

		// Token: 0x060053D9 RID: 21465 RVA: 0x0028891C File Offset: 0x00286B1C
		private static string BuildAppWebDomainPrefix(string appWebDomainId, string appSiteDomainPrefix)
		{
			if (appWebDomainId == null || appSiteDomainPrefix == null)
			{
				return null;
			}
			if (!appSiteDomainPrefix.StartsWith("xn--", StringComparison.OrdinalIgnoreCase))
			{
				return appSiteDomainPrefix + appWebDomainId;
			}
			string text = UrlConverter.ConvertHostToUnicode(appSiteDomainPrefix, false);
			if (text == null)
			{
				ULS.SendTraceTag(5620481U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "appSiteDomainPrefix {0} failed to convert to unicode", new object[] { appSiteDomainPrefix });
				throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
			}
			string text2 = text + appWebDomainId;
			string text3 = UrlConverter.ConvertHostToAscii(text2, false);
			if (text3 == null)
			{
				ULS.SendTraceTag(5620482U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "The app web domain prefix {0} failed to convert to ascii", new object[] { text2 });
				throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
			}
			return text3;
		}

		// Token: 0x060053DA RID: 21466 RVA: 0x002889DC File Offset: 0x00286BDC
		internal string BuildFullAppWebUrl(string appWebDomainId, string serverRelativeUrl)
		{
			string text = null;
			if (string.IsNullOrEmpty(appWebDomainId))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1713170U, ULSCat.msoulscat_WSS_General, "appWebDomainId", typeof(ArgumentNullException));
			}
			string text2 = this.AppSiteDomainPrefix;
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(2410497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The SPSite does not have an app site domain prefix: Id {0} Url {1}. SPWeb app web domain Id is {2}. Will attempt to reload the cache for this site to fetch the app site domain prefix", new object[] { this.ID, this.Url, appWebDomainId });
				this.ReloadAppSiteDomainPrefixFromLookupSiteInfo();
				text2 = this.AppSiteDomainPrefix;
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(1713171U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The SPSite does not have an app site domain prefix: Id {0} Url {1}. SPWeb app web domain Id is {2}.", new object[] { this.ID, this.Url, appWebDomainId });
					Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1713172U, ULSCat.msoulscat_WSS_General, "AppSiteDomainPrefix", typeof(ArgumentNullException));
				}
			}
			StringBuilder stringBuilder;
			if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && !this.HostHeaderIsSiteName)
			{
				Uri uri = this.WebApplication.AlternateUrls.GetResponseUrl(this.Zone).Uri;
				string text3 = uri.Scheme + ':';
				if ((Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text3, "http:") && uri.Port != 80) || (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text3, "https:") && uri.Port != 443))
				{
					text = this.Port.ToString(CultureInfo.CurrentCulture);
				}
				string appDomain = this.WebApplication.AppDomains.GetAppDomain(this.Zone, true);
				stringBuilder = new StringBuilder();
				stringBuilder.Append(text3);
				stringBuilder.Append("//");
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, null, null))
				{
					stringBuilder.Append(SPSite.BuildAppWebDomainPrefix(appWebDomainId, text2));
				}
				else
				{
					stringBuilder.Append(text2);
					stringBuilder.Append(appWebDomainId);
				}
				if (!string.IsNullOrEmpty(appDomain))
				{
					stringBuilder.Append(".");
					stringBuilder.Append(appDomain);
				}
			}
			else
			{
				if ((Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Protocol, "http:") && this.Port != 80) || (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Protocol, "https:") && this.Port != 443))
				{
					text = this.Port.ToString(CultureInfo.CurrentCulture);
				}
				stringBuilder = new StringBuilder();
				stringBuilder.Append(this.Protocol);
				stringBuilder.Append("//");
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, null, null))
				{
					stringBuilder.Append(SPSite.BuildAppWebDomainPrefix(appWebDomainId, text2));
				}
				else
				{
					stringBuilder.Append(text2);
					stringBuilder.Append(appWebDomainId);
				}
				AppManagementService local = AppManagementService.Local;
				if (null != local)
				{
					string appDomain2 = local.AppDomain;
					if (!string.IsNullOrEmpty(appDomain2))
					{
						stringBuilder.Append(".");
						stringBuilder.Append(appDomain2);
					}
				}
			}
			if (text != null)
			{
				stringBuilder.Append(":");
				stringBuilder.Append(text);
			}
			if (!string.IsNullOrEmpty(serverRelativeUrl) && serverRelativeUrl != "/")
			{
				if (!serverRelativeUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append("/");
				}
				stringBuilder.Append(serverRelativeUrl);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060053DB RID: 21467 RVA: 0x00288D2E File Offset: 0x00286F2E
		internal SPResourcePath BuildFullAppWebUrl(string appWebDomainId, SPResourcePath serverRelativePath)
		{
			return SPResourcePath.FromDecodedUrlUnsafe(this.BuildFullAppWebUrl(appWebDomainId, SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath)), false);
		}

		// Token: 0x060053DC RID: 21468 RVA: 0x00288D44 File Offset: 0x00286F44
		internal void ReloadAppSiteDomainPrefixFromLookupSiteInfo()
		{
			Uri uri = new Uri(this.Url);
			ULS.SendTraceTag(2462019U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Trying to invalidate SPSite cache entry for site: Site Id is {0} Url is {1}.", new object[] { this.ID, this.Url });
			SPSite.InvalidateCacheEntry(uri, this.ID);
			bool flag;
			Guid guid;
			Guid guid2;
			Guid guid3;
			Guid guid4;
			SPUrlZone spurlZone;
			string text;
			bool flag2;
			bool flag3;
			string text2;
			string text3;
			string text4;
			string text5;
			Uri uri2;
			SPSite.LookupSiteInfo(SPFarm.Local, true, false, ref uri, out flag, out guid, out guid2, out guid3, out guid4, out spurlZone, out text, out flag2, out flag3, out text2, out text3, out text4, out text5, out uri2);
			this.m_subscriptionName = text4;
			this.m_appSiteDomainId = text5;
			this.m_appSiteDomainPrefix = text3;
			ULS.SendTraceTag(2462020U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Refeshed SPSite cache entry for site: Site Id is {0} Url is {1} AppSiteDomainId is {2} Subscription name is {3} AppSiteDomainPrefix is {4}.", new object[] { this.ID, this.Url, this.m_appSiteDomainId, this.m_subscriptionName, this.m_appSiteDomainPrefix });
		}

		// Token: 0x060053DD RID: 21469 RVA: 0x00288E40 File Offset: 0x00287040
		internal void EnsureAppSiteDomainPrefix(bool overwrite)
		{
			string text = null;
			string text2 = null;
			List<SPSiteUrl> list = null;
			List<SPSiteUrl> list2 = null;
			ULS.SendTraceTag(2462021U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App site domain prefix for site is being set: Site Id is {0} Url is {1}.", new object[] { this.ID, this.Url });
			if (overwrite)
			{
				text = this.GetSubscriptionName();
				if (string.IsNullOrEmpty(text))
				{
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2462022U, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteSubscriptionMetadataForSiteNotFound", new object[] { this.Url });
				}
			}
			else if (string.IsNullOrEmpty(this.m_subscriptionName))
			{
				text = this.GetSubscriptionName();
			}
			else
			{
				text = this.m_subscriptionName;
			}
			ULS.SendTraceTag(2462023U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to write app site domain prefix to config db: Site Id is {0} Url is {1} Subscription name is {2}.", new object[] { this.ID, this.Url, text });
			this.ContentDatabase.ConfigurationDatabase.EnsureAppSiteDomainPrefix(this.ID, text, overwrite, null, out text2, out list);
			ULS.SendTraceTag(2462024U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App site domain prefix written to config db: Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", new object[] { this.ID, this.Url, text, text2 });
			if (list != null && list.Count != 0)
			{
				foreach (SPSiteUrl spsiteUrl in list)
				{
					Uri url = spsiteUrl.Url;
					if (!url.Equals(this.PrimaryUri))
					{
						if (list2 == null)
						{
							list2 = new List<SPSiteUrl>();
						}
						list2.Add(spsiteUrl);
					}
				}
			}
			this.SetAppSiteDomainPrefix(overwrite, text, text2, list2);
		}

		// Token: 0x060053DE RID: 21470 RVA: 0x00289000 File Offset: 0x00287200
		internal void EnsureUrlsAfterSiteCollectionRestore(bool bEnsureSiteUrls)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			ULS.SendTraceTag(2462025U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to retrieve the app site domain from the content db. Site Id is {0} Url is {1}.", new object[] { this.ID, this.Url });
			this.ContentDatabase.GetAppSiteDomainPrefix(this.ID, out text, out text2);
			ULS.SendTraceTag(2462026U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Retrieved app site domain prefix from content db: Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", new object[]
			{
				this.ID,
				this.Url,
				string.IsNullOrEmpty(text) ? "<none>" : text,
				string.IsNullOrEmpty(text2) ? "<none>" : text2
			});
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(2462027U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to set the app site domain prefix in the config db: Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", new object[] { this.ID, this.Url, text, text2 });
				List<SPSiteUrl> list = null;
				this.ContentDatabase.ConfigurationDatabase.EnsureAppSiteDomainPrefix(this.ID, text, false, text2, out text3, out list);
				if (!string.IsNullOrEmpty(text3))
				{
					this.ContentDatabase.SetAppSiteDomainPrefix(this.ID, text, text3, null);
				}
				this.ReloadAppSiteDomainPrefixFromLookupSiteInfo();
			}
			if (bEnsureSiteUrls)
			{
				this.EnsureSiteUrlsAfterSiteCollectionRestore();
			}
		}

		// Token: 0x060053DF RID: 21471 RVA: 0x00289168 File Offset: 0x00287368
		private void EnsureSiteUrlsAfterSiteCollectionRestore()
		{
			List<SPSiteUrl> list = null;
			List<SPSiteUrl> list2 = null;
			if (!this.HostHeaderIsSiteName)
			{
				return;
			}
			ULS.SendTraceTag(2462028U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to retrieve the app site domain from the content db. Site Id is {0} Url is {1}.", new object[] { this.ID, this.Url });
			this.ContentDatabase.GetSiteUrls(this.ID, out list);
			if (list == null || list.Count == 0)
			{
				return;
			}
			foreach (SPSiteUrl spsiteUrl in list)
			{
				string text = null;
				this.ContentDatabase.ConfigurationDatabase.AddUrlToHostHeaderSite(this.ID, spsiteUrl.Url, spsiteUrl.Zone, spsiteUrl.AppSiteDomainId, out text);
				if (!string.IsNullOrEmpty(text))
				{
					SPSiteUrl spsiteUrl2 = new SPSiteUrl();
					if (list2 == null)
					{
						list2 = new List<SPSiteUrl>();
					}
					spsiteUrl2.AppSiteDomainId = text;
					spsiteUrl2.Url = spsiteUrl.Url;
					spsiteUrl2.Zone = spsiteUrl.Zone;
					list2.Add(spsiteUrl2);
				}
			}
			if (list2 != null)
			{
				foreach (SPSiteUrl spsiteUrl3 in list2)
				{
					this.ContentDatabase.AddUrlToHostHeaderSite(this.ID, spsiteUrl3.Url, spsiteUrl3.Zone, spsiteUrl3.AppSiteDomainId, true);
				}
			}
		}

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x060053E0 RID: 21472 RVA: 0x002892E8 File Offset: 0x002874E8
		internal bool AppWebRequest
		{
			get
			{
				return this.m_bIsAppWebRequest;
			}
		}

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x060053E1 RID: 21473 RVA: 0x002892F0 File Offset: 0x002874F0
		[ClientCallableProperty(Name = "MaxItemsPerThrottledOperation", RESTfulPropertyType = typeof(int))]
		internal uint MaxItemsPerThrottledOperation_Client
		{
			get
			{
				return this.WebApplication.MaxItemsPerThrottledOperation;
			}
		}

		// Token: 0x060053E2 RID: 21474 RVA: 0x002892FD File Offset: 0x002874FD
		private void VerifyAttachState()
		{
			if (this.WebApplication == null || this.ContentDatabase == null || !this.ContentDatabase.IsAttachedToFarm)
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x060053E3 RID: 21475 RVA: 0x00289330 File Offset: 0x00287530
		// (set) Token: 0x060053E4 RID: 21476 RVA: 0x002893BC File Offset: 0x002875BC
		[ClientCallable]
		public bool AllowDesigner
		{
			get
			{
				if (this.WebApplication != null && !this.WebApplication.AllowDesigner)
				{
					return false;
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return false;
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				if (!properties.ContainsKey("AllowDesigner"))
				{
					return this.WebApplication == null || this.WebApplication.AllowDesigner;
				}
				return properties["AllowDesigner"] == "1";
			}
			set
			{
				if (this.RootWeb.CurrentUser != null && (!this.RootWeb.CurrentUser.IsSiteAdmin || !this.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages)))
				{
					throw new UnauthorizedAccessException();
				}
				if (!this.WebApplication.AllowDesigner)
				{
					throw new UnauthorizedAccessException();
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				properties["AllowDesigner"] = (value ? "1" : "0");
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x1700178A RID: 6026
		// (get) Token: 0x060053E5 RID: 21477 RVA: 0x0028944C File Offset: 0x0028764C
		// (set) Token: 0x060053E6 RID: 21478 RVA: 0x002894BC File Offset: 0x002876BC
		[ClientCallable]
		public bool AllowRevertFromTemplate
		{
			get
			{
				if (this.WebApplication != null && !this.WebApplication.AllowRevertFromTemplate)
				{
					return false;
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return false;
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				return properties.ContainsKey("AllowRevertFromTemplate") && properties["AllowRevertFromTemplate"] == "1";
			}
			set
			{
				if (this.RootWeb.CurrentUser != null && !this.RootWeb.CurrentUser.IsSiteAdmin)
				{
					throw new UnauthorizedAccessException();
				}
				if (!this.WebApplication.AllowRevertFromTemplate)
				{
					throw new UnauthorizedAccessException();
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				properties["AllowRevertFromTemplate"] = (value ? "1" : "0");
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x060053E7 RID: 21479 RVA: 0x00289538 File Offset: 0x00287738
		// (set) Token: 0x060053E8 RID: 21480 RVA: 0x002895A8 File Offset: 0x002877A8
		[ClientCallable]
		public bool AllowMasterPageEditing
		{
			get
			{
				if (this.WebApplication != null && !this.WebApplication.AllowMasterPageEditing)
				{
					return false;
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return false;
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				return properties.ContainsKey("AllowMasterPageEditing") && properties["AllowMasterPageEditing"] == "1";
			}
			set
			{
				if (this.RootWeb.CurrentUser != null && (!this.RootWeb.CurrentUser.IsSiteAdmin || !this.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages)))
				{
					throw new UnauthorizedAccessException();
				}
				if (!this.WebApplication.AllowMasterPageEditing)
				{
					throw new UnauthorizedAccessException();
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				properties["AllowMasterPageEditing"] = (value ? "1" : "0");
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x060053E9 RID: 21481 RVA: 0x00289638 File Offset: 0x00287838
		// (set) Token: 0x060053EA RID: 21482 RVA: 0x002896A8 File Offset: 0x002878A8
		[ClientCallable(Name = "ShowUrlStructure")]
		public bool ShowURLStructure
		{
			get
			{
				if (this.WebApplication != null && !this.WebApplication.ShowURLStructure)
				{
					return false;
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return false;
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				return properties.ContainsKey("ShowURLStructure") && properties["ShowURLStructure"] == "1";
			}
			set
			{
				if (this.RootWeb.CurrentUser != null && !this.RootWeb.CurrentUser.IsSiteAdmin)
				{
					throw new UnauthorizedAccessException();
				}
				if (!this.WebApplication.ShowURLStructure)
				{
					throw new UnauthorizedAccessException();
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				properties["ShowURLStructure"] = (value ? "1" : "0");
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x060053EB RID: 21483 RVA: 0x00289724 File Offset: 0x00287924
		[ClientCallable]
		public string RequiredDesignerVersion
		{
			get
			{
				string text = "15.0.0.0";
				if (this.WebApplication != null)
				{
					text = this.WebApplication.RequiredDesignerVersion;
				}
				return text;
			}
		}

		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x060053EC RID: 21484 RVA: 0x00289754 File Offset: 0x00287954
		// (set) Token: 0x060053ED RID: 21485 RVA: 0x002897F0 File Offset: 0x002879F0
		[ClientCallable]
		public bool AllowCreateDeclarativeWorkflow
		{
			get
			{
				if ((this.WebApplication != null && !this.WebApplication.AllowCreateDeclarativeWorkflow) || !SPWorkflowManager.IsEnabled(this))
				{
					return false;
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return false;
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				if (!properties.ContainsKey("AllowCreateDeclarativeWorkflow"))
				{
					return (this.WebApplication == null || this.WebApplication.AllowCreateDeclarativeWorkflow) && SPWorkflowManager.IsEnabled(this);
				}
				return properties["AllowCreateDeclarativeWorkflow"] == "1";
			}
			set
			{
				if (this.RootWeb.CurrentUser != null && (!this.RootWeb.CurrentUser.IsSiteAdmin || !this.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists)))
				{
					throw new UnauthorizedAccessException();
				}
				if (!this.WebApplication.AllowCreateDeclarativeWorkflow || !SPWorkflowManager.IsEnabled(this))
				{
					throw new UnauthorizedAccessException();
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				properties["AllowCreateDeclarativeWorkflow"] = (value ? "1" : "0");
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x060053EE RID: 21486 RVA: 0x00289888 File Offset: 0x00287A88
		// (set) Token: 0x060053EF RID: 21487 RVA: 0x00289924 File Offset: 0x00287B24
		[ClientCallable]
		public bool AllowSavePublishDeclarativeWorkflow
		{
			get
			{
				if ((this.WebApplication != null && !this.WebApplication.AllowSavePublishDeclarativeWorkflow) || !SPWorkflowManager.IsEnabled(this))
				{
					return false;
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return false;
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				if (!properties.ContainsKey("AllowSavePublishDeclarativeWorkflow"))
				{
					return (this.WebApplication == null || this.WebApplication.AllowSavePublishDeclarativeWorkflow) && SPWorkflowManager.IsEnabled(this);
				}
				return properties["AllowSavePublishDeclarativeWorkflow"] == "1";
			}
			set
			{
				if (this.RootWeb.CurrentUser != null && (!this.RootWeb.CurrentUser.IsSiteAdmin || !this.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists)))
				{
					throw new UnauthorizedAccessException();
				}
				if (!this.WebApplication.AllowSavePublishDeclarativeWorkflow || !SPWorkflowManager.IsEnabled(this))
				{
					throw new UnauthorizedAccessException();
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				properties["AllowSavePublishDeclarativeWorkflow"] = (value ? "1" : "0");
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x060053F0 RID: 21488 RVA: 0x002899BC File Offset: 0x00287BBC
		// (set) Token: 0x060053F1 RID: 21489 RVA: 0x00289A58 File Offset: 0x00287C58
		[ClientCallable]
		public bool AllowSaveDeclarativeWorkflowAsTemplate
		{
			get
			{
				if ((this.WebApplication != null && !this.WebApplication.AllowSaveDeclarativeWorkflowAsTemplate) || !SPWorkflowManager.IsEnabled(this))
				{
					return false;
				}
				if (!this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return false;
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				if (!properties.ContainsKey("AllowSaveDeclarativeWorkflowAsTemplate"))
				{
					return (this.WebApplication == null || this.WebApplication.AllowSaveDeclarativeWorkflowAsTemplate) && SPWorkflowManager.IsEnabled(this);
				}
				return properties["AllowSaveDeclarativeWorkflowAsTemplate"] == "1";
			}
			set
			{
				if (this.RootWeb.CurrentUser != null && (!this.RootWeb.CurrentUser.IsSiteAdmin || !this.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageLists)))
				{
					throw new UnauthorizedAccessException();
				}
				if (!this.WebApplication.AllowSaveDeclarativeWorkflowAsTemplate || !SPWorkflowManager.IsEnabled(this))
				{
					throw new UnauthorizedAccessException();
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				properties["AllowSaveDeclarativeWorkflowAsTemplate"] = (value ? "1" : "0");
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x060053F2 RID: 21490 RVA: 0x00289AF0 File Offset: 0x00287CF0
		// (set) Token: 0x060053F3 RID: 21491 RVA: 0x00289B44 File Offset: 0x00287D44
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string OutgoingEmailAddress
		{
			get
			{
				SPPropertyBag properties = this.RootWeb.Properties;
				if (properties.ContainsKey("vti_outgoingemailid"))
				{
					return properties["vti_outgoingemailid"];
				}
				if (this.WebApplication != null)
				{
					return this.WebApplication.OutboundMailSenderAddress;
				}
				return string.Empty;
			}
			set
			{
				if (this.RootWeb.CurrentUser != null && !this.RootWeb.CurrentUser.IsSiteAdmin)
				{
					throw new UnauthorizedAccessException();
				}
				SPPropertyBag properties = this.RootWeb.Properties;
				properties["vti_outgoingemailid"] = value;
				this.RootWeb.Properties.Update();
			}
		}

		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x060053F4 RID: 21492 RVA: 0x00289B9E File Offset: 0x00287D9E
		// (set) Token: 0x060053F5 RID: 21493 RVA: 0x00289BCC File Offset: 0x00287DCC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool UserDefinedWorkflowsEnabled
		{
			get
			{
				return !(this.WebApplication == null) && this.WebApplication.UserDefinedWorkflowsEnabled && (this.Flags & SPSite.BitField.userDefinedWorkflowsDisabled) == ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
			set
			{
				if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
				{
					throw new UnauthorizedAccessException();
				}
				this.SaveFlags((!value) ? SPSite.BitField.userDefinedWorkflowsDisabled : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), SPSite.BitField.userDefinedWorkflowsDisabled);
			}
		}

		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x060053F6 RID: 21494 RVA: 0x00289BFC File Offset: 0x00287DFC
		internal bool ClientObjectModelRequiresUseRemoteAPIsPermission
		{
			get
			{
				return (this.Flags & SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission) == ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
			}
		}

		// Token: 0x060053F7 RID: 21495 RVA: 0x00289C1A File Offset: 0x00287E1A
		[ClientCallable]
		public void UpdateClientObjectModelUseRemoteAPIsPermissionSetting(bool requireUseRemoteAPIs)
		{
			this.SaveFlags((!requireUseRemoteAPIs) ? SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission : (~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled)), SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission, false);
		}

		// Token: 0x060053F8 RID: 21496 RVA: 0x00289C34 File Offset: 0x00287E34
		internal Hashtable GetRootWebProperties()
		{
			Hashtable hashtable;
			try
			{
				hashtable = this.GetRootWebPropertiesInternal();
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(7627081U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FileNotFoundException while GetRootWebProperties for {0} (ID = {1}), invalidate the SPSiteCache and retry.", new object[] { this.Url, this.ID });
				SPSite.InvalidateCacheEntry(new Uri(this.Url), this.ID);
				hashtable = this.GetRootWebPropertiesInternal();
			}
			return hashtable;
		}

		// Token: 0x060053F9 RID: 21497 RVA: 0x00289CB4 File Offset: 0x00287EB4
		private Hashtable GetRootWebPropertiesInternal()
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ReturnRootWebMetainfo(new Guid?(this.ID)))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader != null && sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0))
						{
							return new MetaInfoHandler((byte[])sqlDataReader.GetSqlBinary(0)).ToDictionary();
						}
						string text = string.Format(CultureInfo.InvariantCulture, "Null MetaInfo in rootweb of site {0}.", new object[] { this.ID });
						ULS.SendTraceTag(7377427U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
						throw new InvalidOperationException(text);
					}
				}
				if (spsqlCommand.ReturnValue != 0)
				{
					if (spsqlCommand.ReturnValue == 3)
					{
						throw new FileNotFoundException(SPResource.GetString("CannotFindSiteByGuid", new object[] { this.ID.ToString() }));
					}
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_ReturnRootWebMetainfo", spsqlCommand.ReturnValue }));
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Empty result set while querying MetaInfo of the rootweb of site {0}.", new object[] { this.ID }));
		}

		// Token: 0x060053FA RID: 21498 RVA: 0x00289E4C File Offset: 0x0028804C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public IEnumerable<SPSite.WebVisualReport> GetVisualReport()
		{
			List<SPSite.WebVisualReport> list = new List<SPSite.WebVisualReport>(this.AllWebs.WebsInfo.Count);
			string serverRelativeUrl = this.RootWeb.ServerRelativeUrl;
			foreach (SPWebInfo spwebInfo in this.AllWebs.WebsInfo)
			{
				list.Add(new SPSite.WebVisualReport(serverRelativeUrl, spwebInfo.ServerRelativeUrl, spwebInfo.UIVersion, spwebInfo.UIVersionConfigurationEnabled, spwebInfo.MasterUrl, spwebInfo.CustomMasterUrl));
			}
			return list;
		}

		// Token: 0x060053FB RID: 21499 RVA: 0x00289EEC File Offset: 0x002880EC
		[Obsolete("Deferred site upgrade handles upgrading sites.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void VisualUpgradeWebs()
		{
		}

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x060053FC RID: 21500 RVA: 0x00289EEE File Offset: 0x002880EE
		internal SPManager UpgradeManager
		{
			get
			{
				return SPManager.Instance;
			}
		}

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x060053FD RID: 21501 RVA: 0x00289EF5 File Offset: 0x002880F5
		internal Dictionary<Guid, Version> UpgradeVersionsCache
		{
			get
			{
				if (this.m_UpgradeVersionsCache == null)
				{
					this.m_UpgradeVersionsCache = new Dictionary<Guid, Version>();
				}
				return this.m_UpgradeVersionsCache;
			}
		}

		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x060053FE RID: 21502 RVA: 0x00289F10 File Offset: 0x00288110
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public virtual bool CanUpgrade
		{
			get
			{
				if (this.m_CanUpgrade == null)
				{
					this.m_CanUpgrade = new bool?(this.UpgradeManager.CanUpgrade(this));
				}
				else
				{
					this.UpgradeManager.Log.VerboseTag(2453952U, string.Format(CultureInfo.InvariantCulture, "Using cached [{0}] CanUpgrade value: {1}.", new object[] { this, this.m_CanUpgrade }));
				}
				return this.m_CanUpgrade.Value;
			}
		}

		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x060053FF RID: 21503 RVA: 0x00289F8C File Offset: 0x0028818C
		// (set) Token: 0x06005400 RID: 21504 RVA: 0x0028A013 File Offset: 0x00288213
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual bool NeedsUpgrade
		{
			get
			{
				if (this.m_NeedsUpgrade == null)
				{
					this.m_NeedsUpgrade = new bool?(this.NeedsUpgradeByType(this.UpgradeManager.Session.V2VSiteUpgrade, false));
				}
				else
				{
					this.UpgradeManager.Log.VerboseTag(2453953U, string.Format(CultureInfo.InvariantCulture, "Using cached [{0}] NeedsUpgrade value: {1}.", new object[] { this, this.m_NeedsUpgrade }));
				}
				return this.m_NeedsUpgrade.Value;
			}
			set
			{
				if (!value)
				{
					this.NeedsUpgradeFalse();
					return;
				}
				this.m_NeedsUpgrade = new bool?(true);
			}
		}

		// Token: 0x06005401 RID: 21505 RVA: 0x0028A02B File Offset: 0x0028822B
		internal void NeedsUpgradeFalse()
		{
			this.m_NeedsUpgrade = new bool?(false);
			if (this.CompatibilityLevel >= 15)
			{
				this.UpgradeManager.NeedsUpgradeFalse(this);
				return;
			}
			this.UpgradeManager.NeedsUpgradeFalsePreviousVersion(this);
		}

		// Token: 0x06005402 RID: 21506 RVA: 0x0028A05C File Offset: 0x0028825C
		internal bool NeedsFeatureUpgradeByType(SPSiteUpgradeType upgradeType)
		{
			if (this.UpgradeManager.Log.ShouldLog(LogLevel.Verbose))
			{
				this.UpgradeManager.Log.VerboseTag(2453954U, string.Format(CultureInfo.InvariantCulture, "Checking NeedsFeatureUpgradeByType for site [{0}, {1}].", new object[]
				{
					this.ToString(),
					upgradeType.ToString()
				}));
			}
			if (this.Features.NeedsFeatureUpgradeByType(upgradeType, this.UpgradeManager, this.CompatibilityLevel))
			{
				if (this.UpgradeManager.Log.ShouldLog(LogLevel.Verbose))
				{
					this.UpgradeManager.Log.VerboseTag(2453955U, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}, {1}] returning true because of site features", new object[]
					{
						this.ToString(),
						upgradeType.ToString()
					}));
				}
				return true;
			}
			if (this.UpgradeManager.Log.ShouldLog(LogLevel.Verbose))
			{
				this.UpgradeManager.Log.VerboseTag(2453956U, string.Format(CultureInfo.InvariantCulture, "NeedsFeatureUpgradeByType [{0}, {1}] returning false.", new object[]
				{
					this.ToString(),
					upgradeType.ToString()
				}));
			}
			return false;
		}

		// Token: 0x06005403 RID: 21507 RVA: 0x0028A188 File Offset: 0x00288388
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public bool NeedsUpgradeByType(bool versionUpgrade, bool recursive)
		{
			bool flag = (versionUpgrade && this.CompatibilityLevel < 15) || (this.UpgradeManager.NeedsUpgrade(this, recursive) && (versionUpgrade || this.CompatibilityLevel >= 15 || this.UpgradeManager.NeedsSiteUpgradePreviousVersion(this)));
			if (this.m_NeedsUpgrade == null)
			{
				this.m_NeedsUpgrade = new bool?(flag);
			}
			return flag;
		}

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x06005404 RID: 21508 RVA: 0x0028A1F1 File Offset: 0x002883F1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public virtual SPUpgradeContext UpgradeContext
		{
			get
			{
				if (this.m_UpgradeContext == null)
				{
					this.m_UpgradeContext = new SPUpgradeContext();
				}
				return this.m_UpgradeContext;
			}
		}

		// Token: 0x06005405 RID: 21509 RVA: 0x0028A20C File Offset: 0x0028840C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual void Upgrade()
		{
			this.Upgrade(true);
		}

		// Token: 0x06005406 RID: 21510 RVA: 0x0028A218 File Offset: 0x00288418
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public virtual void Upgrade(bool recursively)
		{
			SPUpgradeSiteSession spupgradeSiteSession = this.UpgradeManager.Session as SPUpgradeSiteSession;
			if (spupgradeSiteSession != null)
			{
				int num = 15;
				bool flag = spupgradeSiteSession.V2VSiteUpgrade && this.CompatibilityLevel < num;
				string text = null;
				bool flag2 = false;
				if (flag)
				{
					flag2 = this.PreUpgradeHealthCheck();
				}
				if (flag2 || !flag)
				{
					this.UpgradeManager.Log.InfoTag(2453957U, string.Format(CultureInfo.InvariantCulture, "Start upgrading [{0}] with version {1}.", new object[]
					{
						this.ToString(),
						this.SchemaVersion.ToString()
					}));
					if (this.UpgradeSessionInfo.UserId > 0)
					{
						SPUser byIDNoThrow = this.RootWeb.SiteUsers.GetByIDNoThrow(this.UpgradeSessionInfo.UserId);
						if (byIDNoThrow != null)
						{
							text = byIDNoThrow.LoginName;
							this.UpgradeManager.Log.InfoTag(4568988U, string.Format(CultureInfo.InvariantCulture, "Upgrade Requested by [{0}].", new object[] { text }));
						}
					}
					if (flag)
					{
						if (this.SetSitePlatformVersion(new Version(num, 0, 0, 0)))
						{
							SPSite.InvalidateCacheEntry(new Uri(this.Url), this.ID);
							this.Invalidate();
						}
						else
						{
							this.UpgradeManager.Log.ErrorTag(2453958U, string.Format(CultureInfo.InvariantCulture, "Cannot change the PlatformVersion of SPSite Id={0} to the current version {1}.", new object[] { this.ID, num }));
						}
					}
					bool administratorOperationMode = this.AdministratorOperationMode;
					this.AdministratorOperationMode = true;
					try
					{
						this.UpgradeManager.Upgrade(this, recursively);
					}
					finally
					{
						this.AdministratorOperationMode = administratorOperationMode;
					}
					if (spupgradeSiteSession.ErrorCount > 0)
					{
						this.UpgradeManager.Log.ErrorTag(4568989U, string.Format(CultureInfo.InvariantCulture, "Upgrade retry count [{0}].", new object[] { this.UpgradeSessionInfo.RetryCount }));
						if (!string.IsNullOrEmpty(text))
						{
							this.UpgradeManager.Log.ErrorTag(4568990U, string.Format(CultureInfo.InvariantCulture, "Upgrade Requested by [{0}].", new object[] { text }));
						}
					}
					if (flag && this.SiteSubscription != null)
					{
						if (spupgradeSiteSession.ErrorCount > 0)
						{
							ULSEvent.eventSiteVersionUpgradedWithErrors.Send(this.Url, this.RootWeb.WebTemplateId, this.SiteSubscription.Id.ToString());
							ULS.SendTraceTag(4761303U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Version upgrade for site {0} finished with errors. Template:{1}. Subscription:{2}.", new object[]
							{
								this.Url,
								this.RootWeb.WebTemplateId,
								this.SiteSubscription.Id.ToString()
							});
						}
						else
						{
							ULSEvent.eventSiteVersionUpgradedWithSuccess.Send(this.Url, this.RootWeb.WebTemplateId, this.SiteSubscription.Id.ToString());
							ULS.SendTraceTag(4761304U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Version upgrade for site {0} finished with success. Template:{1}. Subscription:{2}.", new object[]
							{
								this.Url,
								this.RootWeb.WebTemplateId,
								this.SiteSubscription.Id.ToString()
							});
						}
					}
					this.UpgradeManager.Log.InfoTag(2453959U, string.Format(CultureInfo.InvariantCulture, "Finished upgrading [{0}].", new object[] { this.ToString() }));
					return;
				}
			}
			else
			{
				this.UpgradeManager.Log.InfoTag(2453960U, string.Format(CultureInfo.InvariantCulture, "Triggering an SPSite Upgrade in its own site scoped upgrade session [{0}].", new object[] { this.ToString() }));
				this.StartUpgradeBypassAllowUpgradeCheck(new SPSiteUpgradeParameters
				{
					UpgradeType = SPSiteUpgradeType.BuildUpgrade,
					QueueOnly = false,
					ConsoleOutput = false,
					ThrowIfUpgradeNotNeeded = false,
					SendEmail = false,
					CheckConcurrentSiteUpgradeSession = true,
					Priority = 127
				});
				this.UpgradeManager.Log.InfoTag(2453961U, string.Format(CultureInfo.InvariantCulture, "Finished upgrading [{0}].", new object[] { this.ToString() }));
			}
		}

		// Token: 0x06005407 RID: 21511 RVA: 0x0028A664 File Offset: 0x00288864
		internal void StartUpgradeBypassAllowUpgradeCheck(SPSiteUpgradeParameters param)
		{
			if (this.NeedsB2BUpgrade)
			{
				this.NeedsB2BUpgrade = false;
			}
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			try
			{
				if (!param.SkipPreChecks)
				{
					if (!this.UpgradeManager.CanUpgrade(this))
					{
						throw new SPException(SPResource.GetString("SiteCollectionCannotBeUpgraded", new object[] { this.Url }));
					}
					if (!this.NeedsUpgradeByType(param.UpgradeType == SPSiteUpgradeType.VersionUpgrade, true))
					{
						if (param.ThrowIfUpgradeNotNeeded)
						{
							throw new SPException(SPResource.GetString("SiteCollectionDoesNotNeedUpgrade", new object[] { this.Url }));
						}
						return;
					}
				}
				SPUpgradeOperationFlags spupgradeOperationFlags = SPUpgradeOperationFlags.Recursive;
				if (param.ConsoleOutput)
				{
					spupgradeOperationFlags |= SPUpgradeOperationFlags.ConsoleOutput;
				}
				if (param.UpgradeType == SPSiteUpgradeType.VersionUpgrade)
				{
					spupgradeOperationFlags |= SPUpgradeOperationFlags.V2VSiteUpgrade;
				}
				SPSiteUpgradeManager.QueueSiteCollectionForUpgrade(this, param.UpgradeType, param.SendEmail, param.Priority);
				if (!param.QueueOnly)
				{
					this.Invalidate();
					this.UpgradeManager.RunUpgradeSiteSession(this, spupgradeOperationFlags, param.SendEmail, param.CheckConcurrentSiteUpgradeSession);
				}
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x06005408 RID: 21512 RVA: 0x0028A77C File Offset: 0x0028897C
		internal int FixDocumentsSortBehavior(string progId, int sortBehavior, int rowsLimit)
		{
			ULS.SendTraceTag(17835976U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Update site {0} progId {1} sortBehavior to {2}", new object[] { this.ID, progId, sortBehavior });
			if (!this.ContentDatabase.SupportsFixSortBehavior)
			{
				throw new NotSupportedException();
			}
			int num = 0;
			SqlParameter sqlParameter;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSortBehavior(new Guid?(this.ID), progId, new int?(sortBehavior), new int?(rowsLimit), out sqlParameter))
			{
				spsqlCommand.CommandTimeout = 0;
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue == 0)
				{
					num = (int)sqlParameter.Value;
				}
				else
				{
					ULS.SendTraceTag(17835977U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Error when fix OneNote SortBehavior for [SPSite Url= {0}]. Return: {1}.", new object[] { this.Url, spsqlCommand.ReturnValue });
				}
			}
			return num;
		}

		// Token: 0x06005409 RID: 21513 RVA: 0x0028A884 File Offset: 0x00288A84
		internal void SendUpgradeSucceededMail()
		{
			try
			{
				if (this.IsEvalSite)
				{
					using (SPSite spsite = new SPSite(this.SourceSiteId))
					{
						MailMessage evalSiteUpgradedMailMessage = MailMessages.GetEvalSiteUpgradedMailMessage(spsite, this);
						using (SPSmtpClient spsmtpClient = new SPSmtpClient(this.WebApplication))
						{
							spsmtpClient.TrySend(evalSiteUpgradedMailMessage);
						}
						goto IL_0073;
					}
				}
				MailMessage siteUpgradedMailMessage = MailMessages.GetSiteUpgradedMailMessage(this);
				using (SPSmtpClient spsmtpClient2 = new SPSmtpClient(this.WebApplication))
				{
					spsmtpClient2.TrySend(siteUpgradedMailMessage);
				}
				IL_0073:;
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(1856777U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Upgrade site: Source site not found for upgrade eval site {0}. Not sending upgrade email notification.", new object[] { this.Url });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1856778U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Exception while sending upgrade succeeded mail for site {0}, Exception: {1}", new object[] { this.Url, ex });
			}
		}

		// Token: 0x0600540A RID: 21514 RVA: 0x0028A9A8 File Offset: 0x00288BA8
		internal void SendUpgradeFailedMail()
		{
			try
			{
				MailMessage siteUpgradeFailedMailMessage = MailMessages.GetSiteUpgradeFailedMailMessage(this);
				using (SPSmtpClient spsmtpClient = new SPSmtpClient(this.WebApplication))
				{
					spsmtpClient.TrySend(siteUpgradeFailedMailMessage);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1856779U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Exception while sending upgrade failed email {0}", new object[] { ex });
			}
		}

		// Token: 0x0600540B RID: 21515 RVA: 0x0028AA20 File Offset: 0x00288C20
		internal bool PreUpgradeHealthCheck()
		{
			SPUpgradeSiteSession spupgradeSiteSession = this.UpgradeManager.Session as SPUpgradeSiteSession;
			if (spupgradeSiteSession == null)
			{
				throw new SPException(SPResource.GetString("SiteCollectionMethodOutsideOfUpgrade", new object[0]));
			}
			SPSiteHealthSummary spsiteHealthSummary = this.RunHealthCheck(true);
			bool flag = true;
			flag = spsiteHealthSummary.FailedErrorCount == 0;
			this.UpgradeManager.Log.InfoTag(2453962U, string.Format(CultureInfo.InvariantCulture, "Running Site Health Checks for SPSite Id={0} Url={1}", new object[] { this.ID, this.Url }));
			foreach (SPSiteHealthResult spsiteHealthResult in spsiteHealthSummary.Results)
			{
				string[] array = spsiteHealthResult.MessageAsText.Split(new char[] { '\n' });
				switch (spsiteHealthResult.Status)
				{
				case SPSiteHealthStatusType.Passed:
					foreach (string text in array)
					{
						this.UpgradeManager.Log.InfoTag(2467078U, string.Format(CultureInfo.InvariantCulture, "Passed Health Rule {0}: {1}", new object[]
						{
							spsiteHealthResult.Rule.Name,
							text
						}));
					}
					break;
				case SPSiteHealthStatusType.FailedWarning:
					foreach (string text2 in array)
					{
						this.UpgradeManager.Log.WarningTag(2467079U, string.Format(CultureInfo.InvariantCulture, "Warning on Health Rule {0}: {1}", new object[]
						{
							spsiteHealthResult.Rule.Name,
							text2
						}));
					}
					break;
				case SPSiteHealthStatusType.FailedError:
					flag = false;
					foreach (string text3 in array)
					{
						this.UpgradeManager.Log.ErrorTag(2467080U, string.Format(CultureInfo.InvariantCulture, "Failed Health Rule {0}: {1}", new object[]
						{
							spsiteHealthResult.Rule.Name,
							text3
						}));
					}
					break;
				}
			}
			if (flag)
			{
				this.UpgradeManager.Log.InfoTag(2453966U, string.Format(CultureInfo.InvariantCulture, "Health Rules Passed with {0} successes, {1} warnings and {2} errors. Proceeding with upgrade of site ID={3}.", new object[] { spsiteHealthSummary.PassedCount, spsiteHealthSummary.FailedWarningCount, spsiteHealthSummary.FailedErrorCount, this.ID }));
			}
			else
			{
				this.UpgradeManager.Log.ErrorTag(2453967U, string.Format(CultureInfo.InvariantCulture, "Health Rules Failed with {0} successes, {1} warnings and {2} errors. Cannot upgrade site ID={3}. Resolve the errors manually and try again.", new object[] { spsiteHealthSummary.PassedCount, spsiteHealthSummary.FailedWarningCount, spsiteHealthSummary.FailedErrorCount, this.ID }));
			}
			return flag;
		}

		// Token: 0x0600540C RID: 21516 RVA: 0x0028AD50 File Offset: 0x00288F50
		internal SPSiteHealthSummary RunHealthCheck()
		{
			return this.RunHealthCheck(Guid.Empty);
		}

		// Token: 0x0600540D RID: 21517 RVA: 0x0028AD5D File Offset: 0x00288F5D
		internal SPSiteHealthSummary RunHealthCheck(Guid ruleId)
		{
			return this.RunHealthCheck(ruleId, false);
		}

		// Token: 0x0600540E RID: 21518 RVA: 0x0028AD67 File Offset: 0x00288F67
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPSiteHealthSummary RunHealthCheck(Guid ruleId, bool bRepair)
		{
			return this.RunHealthCheck(ruleId, bRepair, false);
		}

		// Token: 0x0600540F RID: 21519 RVA: 0x0028AD74 File Offset: 0x00288F74
		[ClientCallableMethod]
		internal SPSiteHealthSummary RunHealthCheck(Guid ruleId, bool bRepair, bool bRunAlways)
		{
			SPSiteHealthChecker spsiteHealthChecker = new SPSiteHealthChecker(this);
			return spsiteHealthChecker.Test(ruleId, bRepair, bRunAlways);
		}

		// Token: 0x06005410 RID: 21520 RVA: 0x0028AD91 File Offset: 0x00288F91
		internal SPSiteHealthSummary RunHealthCheck(bool bRepair)
		{
			return this.RunHealthCheck(Guid.Empty, bRepair);
		}

		// Token: 0x06005411 RID: 21521 RVA: 0x0028AD9F File Offset: 0x00288F9F
		internal SPSiteHealthSummary RunHealthCheck(bool bRepair, bool bRunAlways)
		{
			return this.RunHealthCheck(Guid.Empty, bRepair, bRunAlways);
		}

		// Token: 0x06005412 RID: 21522 RVA: 0x0028ADAE File Offset: 0x00288FAE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod]
		public void CreatePreviewSPSite(bool upgrade, bool sendemail)
		{
			if (upgrade && (!this.AllowSelfServiceUpgrade || !this.AllowSelfServiceUpgradeEvaluation))
			{
				throw new InvalidOperationException();
			}
			this.CreatePreviewSPSiteBypassAllowUpgradeCheck(upgrade, sendemail);
		}

		// Token: 0x06005413 RID: 21523 RVA: 0x0028ADD4 File Offset: 0x00288FD4
		internal void CreatePreviewSPSiteBypassAllowUpgradeCheck(bool upgrade, bool sendemail)
		{
			using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(this))
			{
				spsiteAdministration.CreatePreviewSPSite(upgrade, sendemail);
			}
		}

		// Token: 0x06005414 RID: 21524 RVA: 0x0028AE0C File Offset: 0x0028900C
		[ClientCallableMethod]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void RunUpgradeSiteSession(bool versionUpgrade, bool queueOnly, bool sendEmail)
		{
			if (this.CompatibilityLevel >= 15)
			{
				versionUpgrade = false;
			}
			this.CheckSiteUpgradePermission(versionUpgrade);
			this.StartUpgradeBypassAllowUpgradeCheck(new SPSiteUpgradeParameters
			{
				UpgradeType = (versionUpgrade ? SPSiteUpgradeType.VersionUpgrade : SPSiteUpgradeType.BuildUpgrade),
				QueueOnly = queueOnly,
				ConsoleOutput = false,
				ThrowIfUpgradeNotNeeded = true,
				SendEmail = sendEmail,
				CheckConcurrentSiteUpgradeSession = true,
				Priority = (versionUpgrade ? 10 : 127)
			});
		}

		// Token: 0x06005415 RID: 21525 RVA: 0x0028AE79 File Offset: 0x00289079
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void QueueForNightlyVersionUpgrade(bool sendEmail)
		{
			this.CheckSiteUpgradePermission(true);
			this.QueueForNightlyVersionUpgradeInternal(sendEmail);
		}

		// Token: 0x06005416 RID: 21526 RVA: 0x0028AE8C File Offset: 0x0028908C
		internal void QueueForNightlyVersionUpgradeInternal(bool sendEmail)
		{
			this.StartUpgradeBypassAllowUpgradeCheck(new SPSiteUpgradeParameters
			{
				UpgradeType = SPSiteUpgradeType.VersionUpgrade,
				QueueOnly = true,
				ConsoleOutput = false,
				ThrowIfUpgradeNotNeeded = true,
				SendEmail = sendEmail,
				CheckConcurrentSiteUpgradeSession = false,
				Priority = byte.MaxValue
			});
		}

		// Token: 0x06005417 RID: 21527 RVA: 0x0028AEDC File Offset: 0x002890DC
		private void CheckSiteUpgradePermission(bool versionUpgrade)
		{
			if (!this.WebApplication.Farm.CurrentUserIsAdministrator() && !this.OpenWeb().UserIsSiteAdmin)
			{
				throw new InvalidOperationException();
			}
			if (versionUpgrade && !this.AllowSelfServiceUpgrade)
			{
				throw new SPException(SPResource.GetString("SiteUpgradeNotAllowed", new object[] { this.Url }));
			}
		}

		// Token: 0x06005418 RID: 21528 RVA: 0x0028AF3C File Offset: 0x0028913C
		internal virtual void ValidateAsMigrationTarget(ServiceExtensionType serviceType)
		{
			ULS.SendTraceTag(5309530U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Validating site collection with ID {0} as migration target for service type '{1}'", new object[] { this.ID, serviceType });
			if (this.ReadOnly)
			{
				throw new InvalidOperationException(SPResource.GetString("SiteCollectionCannotBeUsedForMigration", new object[] { this.ID, "ReadOnly" }));
			}
			if (this.MaintenanceMode)
			{
				throw new InvalidOperationException(SPResource.GetString("SiteCollectionCannotBeUsedForMigration", new object[] { this.ID, "MaintenanceMode" }));
			}
			if (this.Upgrading)
			{
				throw new InvalidOperationException(SPResource.GetString("SiteCollectionCannotBeUsedForMigration", new object[] { this.ID, "Upgrading" }));
			}
			if (this.WebApplication.IsAdministrationWebApplication)
			{
				throw new InvalidOperationException(SPResource.GetString("CentralAdminSiteCollectionCannotBeUsedForMigration", new object[] { this.ID }));
			}
		}

		// Token: 0x06005419 RID: 21529 RVA: 0x0028B058 File Offset: 0x00289258
		private string GetSubscriptionName()
		{
			if (SPSiteSubscriptionSettingsManager.Local == null)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(885836U, ULSCat.msoulscat_WSS_AppDeployment, "SubscriptionSettingsNotConfigured", new object[0]);
			}
			SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier;
			if (this.m_Subscription == null)
			{
				spsiteSubscriptionIdentifier = SPSiteSubscriptionIdentifier.Default;
			}
			else
			{
				spsiteSubscriptionIdentifier = this.m_Subscription.Id;
			}
			ULS.SendTraceTag(2462029U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to retrieve subscription name. Site Id is {0} Url is {1} Subscription Id is {2}.", new object[]
			{
				this.ID,
				this.Url,
				spsiteSubscriptionIdentifier.ToString()
			});
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(spsiteSubscriptionIdentifier);
			if (string.IsNullOrEmpty(settings.Name))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(885837U, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteSubscriptionMetadataForSiteNotFound", new object[] { this.Url });
			}
			string name = settings.Name;
			ULS.SendTraceTag(2462030U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Subscription name retrieved. Site Id is {0} Url is {1} Subscription Id is {2} Subscription Name is {3}.", new object[]
			{
				this.ID,
				this.Url,
				spsiteSubscriptionIdentifier.ToString(),
				name
			});
			return name;
		}

		// Token: 0x0600541A RID: 21530 RVA: 0x0028B17C File Offset: 0x0028937C
		private void SetAppSiteDomainPrefix(bool overwrite, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls)
		{
			if (string.IsNullOrEmpty(subscriptionName))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2462031U, ULSCat.msoulscat_WSS_AppDeployment, "subscriptionName", typeof(ArgumentNullException));
			}
			if (string.IsNullOrEmpty(appSiteDomainId))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2462032U, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainId", typeof(ArgumentNullException));
			}
			ULS.SendTraceTag(2462033U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to write app site domain prefix to content db. Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", new object[] { this.ID, this.Url, subscriptionName, appSiteDomainId });
			this.ContentDatabase.SetAppSiteDomainPrefix(this.ID, subscriptionName, appSiteDomainId, siteUrls);
			ULS.SendTraceTag(2462034U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App site domain prefix was written to content db. Site Id is {0} Url is {1} Subscription name is {2} AppSiteDomainId is {3}.", new object[] { this.ID, this.Url, subscriptionName, appSiteDomainId });
			if (string.Compare(appSiteDomainId, this.m_appSiteDomainId, StringComparison.OrdinalIgnoreCase) != 0 || string.Compare(subscriptionName, this.m_subscriptionName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				this.ReloadAppSiteDomainPrefixFromLookupSiteInfo();
				if (string.IsNullOrEmpty(this.m_appSiteDomainPrefix) || string.IsNullOrEmpty(this.m_subscriptionName) || string.IsNullOrEmpty(this.m_appSiteDomainId))
				{
					ULS.SendTraceTag(2462035U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "App site domain prefix for site {0} (Id is {1}) could not be refreshed.", new object[] { this.ID, this.Url });
					Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2462036U, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainPrefix", typeof(ArgumentException));
				}
			}
		}

		// Token: 0x0600541B RID: 21531 RVA: 0x0028B305 File Offset: 0x00289505
		[ClientCallableMethod]
		public bool DeleteMigrationJob(Guid id)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600541C RID: 21532 RVA: 0x0028B30C File Offset: 0x0028950C
		internal SPMigrationJobStatusCollection GetMigrationStatus(Guid jobGuid, out Guid migrationType)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600541D RID: 21533 RVA: 0x0028B313 File Offset: 0x00289513
		private SPMigrationJobStatusCollection GetMigrationStatusCore(Guid jobGuid, Guid migrationType)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600541E RID: 21534 RVA: 0x0028B31C File Offset: 0x0028951C
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPMigrationJobStatusCollection GetMigrationStatus()
		{
			Guid guid;
			return this.GetMigrationStatus(Guid.Empty, out guid);
		}

		// Token: 0x0600541F RID: 21535 RVA: 0x0028B338 File Offset: 0x00289538
		[ClientCallableMethod]
		public SPSite.SPMigrationJobState GetMigrationJobStatus(Guid id)
		{
			Guid guid;
			SPMigrationJobStatusCollection migrationStatus = this.GetMigrationStatus(id, out guid);
			if (migrationStatus.Count <= 0)
			{
				return SPSite.SPMigrationJobState.None;
			}
			return migrationStatus[id].JobState;
		}

		// Token: 0x06005420 RID: 21536 RVA: 0x0028B368 File Offset: 0x00289568
		[ClientCallableMethod]
		public Guid CreateMigrationJob(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri)
		{
			ULS.SendTraceTag(7681806U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Creating standard migration job.");
			SPLocationParametersAzure splocationParametersAzure = new SPLocationParametersAzure(azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri);
			SPImportMigrationParameters spimportMigrationParameters = new SPImportMigrationParameters
			{
				WebId = gWebId
			};
			return this.CreateMigrationJobEx(splocationParametersAzure, spimportMigrationParameters, 0L);
		}

		// Token: 0x06005421 RID: 21537 RVA: 0x0028B3B0 File Offset: 0x002895B0
		[ClientCallableMethod]
		public Guid CreateMigrationJobEncrypted(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri, EncryptionOption options)
		{
			ULS.SendTraceTag(16835936U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Creating encrypted migration job.");
			SPLocationParametersAzure splocationParametersAzure = new SPLocationParametersAzure(azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri);
			SPImportMigrationParameters spimportMigrationParameters = new SPImportMigrationParameters
			{
				WebId = gWebId,
				Key = options.AES256CBCKey,
				EncryptionMethod = SPMigrationJobEncryptionMethod.AES256CBC
			};
			return this.CreateMigrationJobEx(splocationParametersAzure, spimportMigrationParameters, 0L);
		}

		// Token: 0x06005422 RID: 21538 RVA: 0x0028B40C File Offset: 0x0028960C
		[ClientCallableMethod]
		public Guid CreateMigrationIngestionJob(Guid gWebId, string azureContainerSourceUri, string azureContainerManifestUri, string azureQueueReportUri, IngestionTaskKey ingestionTaskKey)
		{
			ULS.SendTraceTag(16835937U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Creating IngestionTask migration job.");
			SPImportIngestionMigrationParameters spimportIngestionMigrationParameters = new SPImportIngestionMigrationParameters
			{
				IngestionTaskKey = ingestionTaskKey,
				WebId = gWebId
			};
			SPLocationParametersAzure splocationParametersAzure = new SPLocationParametersAzure(azureContainerSourceUri, azureContainerManifestUri, azureQueueReportUri);
			return this.CreateMigrationJobEx(splocationParametersAzure, spimportIngestionMigrationParameters, 0L);
		}

		// Token: 0x06005423 RID: 21539 RVA: 0x0028B45C File Offset: 0x0028965C
		private Guid CreateMigrationJobEx(SPLocationParameters spLocationParameters, SPMigrationParameters spMigrationParameters, long totalBytes = 0L)
		{
			Guid.NewGuid();
			Guid empty = Guid.Empty;
			SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSite_CreateMigrationJob", TaggingUtilities.ReserveTag(7164504U), TaggingUtilities.ReserveTag(7164505U), TaggingUtilities.ReserveTag(7164506U), string.Empty, (this.SiteSubscription != null) ? this.SiteSubscription.Id : Guid.Empty, null, null, SPLogType.Diagnostic, null);
			try
			{
				throw new InvalidOperationException();
			}
			finally
			{
				if (spreliabilityMonitor != null)
				{
					((IDisposable)spreliabilityMonitor).Dispose();
					goto IL_006C;
				}
				goto IL_006C;
				IL_006C:;
			}
		}

		// Token: 0x06005424 RID: 21540 RVA: 0x0028B4E8 File Offset: 0x002896E8
		internal static bool IsCurrentRequestFromSpoFarm()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005425 RID: 21541 RVA: 0x0028B4EF File Offset: 0x002896EF
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		public void MultiGeoCopyJob(Guid jobId, int userId, byte[] binaryPayload)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005426 RID: 21542 RVA: 0x0028B4F6 File Offset: 0x002896F6
		private SPCopyMigrationInfo CreateCopyJobInternal(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options, Guid correlationId, bool? runOnFE, long totalBytes = 0L)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005427 RID: 21543 RVA: 0x0028B4FD File Offset: 0x002896FD
		[ClientCallableMethod]
		[Obsolete("Use CreateCopyJobs instead")]
		public SPCopyMigrationInfo CreateCopyJob(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005428 RID: 21544 RVA: 0x0028B504 File Offset: 0x00289704
		[ClientCallableMethod]
		public List<SPCopyMigrationInfo> CreateCopyJobs(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005429 RID: 21545 RVA: 0x0028B50C File Offset: 0x0028970C
		private void GetCopyJobSplitThreasholds(out int maxBatchSize, out int minBatchSize, out long maxFECopySize, out int maxBOTJobs)
		{
			maxBatchSize = 5;
			minBatchSize = 1;
			maxFECopySize = 209715200L;
			maxBOTJobs = 50;
			int num;
			if (SPFarm.Local.Properties.ContainsKey("MaxParallelCopyJobs") && int.TryParse(SPFarm.Local.Properties["MaxParallelCopyJobs"].ToString(), out num) && num >= 1 && num <= 5)
			{
				maxBatchSize = num;
			}
			if (SPFarm.Local.Properties.ContainsKey("MinParallelCopyJobs") && int.TryParse(SPFarm.Local.Properties["MinParallelCopyJobs"].ToString(), out num) && num >= 1 && num <= maxBatchSize)
			{
				minBatchSize = num;
			}
			if (SPFarm.Local.Properties.ContainsKey("MaxFECopySizeMB") && int.TryParse(SPFarm.Local.Properties["MaxFECopySizeMB"].ToString(), out num) && num >= 1)
			{
				maxFECopySize = (long)(num * 1024 * 1024);
			}
			if (SPFarm.Local.Properties.ContainsKey("MaxBOTJobs") && int.TryParse(SPFarm.Local.Properties["MaxBOTJobs"].ToString(), out num) && num >= 1)
			{
				maxBOTJobs = num;
			}
		}

		// Token: 0x0600542A RID: 21546 RVA: 0x0028B640 File Offset: 0x00289840
		private void VerifyCopyReadiness(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options, SPWeb sourceWeb, out Dictionary<SPListItem, int> invalidSourceItems, out Dictionary<Uri, SPListItem> validExportObjects)
		{
			invalidSourceItems = new Dictionary<SPListItem, int>();
			validExportObjects = new Dictionary<Uri, SPListItem>();
			if (SPFarm.Local.IsCNHosted.GetValueOrDefault())
			{
				string text = string.Format("CreateCopyJobs is not enabled in this environment: [id={0}] [url={1}]", this.ID, this.Url);
				ULS.SendTraceTag(23393234U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
				throw new SPExperimentalFeatureException();
			}
			SPList splist;
			if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
			{
				splist = sourceWeb.GetList(SPResourcePath.FromUri(exportObjectUris[0]));
			}
			else
			{
				splist = sourceWeb.GetList(Uri.UnescapeDataString(exportObjectUris[0].AbsoluteUri));
			}
			if (splist.IrmEnabled)
			{
				string @string = SPResource.GetString("CopyMoveNotSupportedOnIRMLibrary", new object[0]);
				ULS.SendTraceTag(25483290U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, @string);
				throw new SPException(@string, -2147213295);
			}
			if (options.IsMoveMode)
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MoveMigration) || !this.ContentDatabase.SupportsExportListItemETagVersion)
				{
					string text2 = string.Format("CreateCopyJobs in move mode is not enabled on for target site: [id={0}] [url={1}]", this.ID, this.Url);
					ULS.SendTraceTag(24699468U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text2);
					throw new SPExperimentalFeatureException();
				}
				options.IgnoreVersionHistory = false;
			}
			bool flag = false;
			if (!SPSite.Exists(destinationUri.GetLeftPart(UriPartial.Authority)))
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MultiGeoCopyJob))
				{
					throw new SPException(string.Format("Multi-Geo scenario not enabled. [Source Url={0}] [Destination Url={1}]", exportObjectUris[0].ToString(), destinationUri.ToString()), -2147213281);
				}
				try
				{
					MultiGeoCopyRestApiClient multiGeoCopyRestApiClient = new MultiGeoCopyRestApiClient(destinationUri, exportObjectUris[0], null, null);
					multiGeoCopyRestApiClient.SendRESTResquestGetSite();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25515614U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, ex.Message);
					throw new SPException(SPResource.GetString("TargetSiteUrlError", new object[0]), -2147213280);
				}
				flag = true;
			}
			try
			{
				new SPRemoteWeb(exportObjectUris[0].ToString());
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25211228U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, ex2.ToString());
				throw new SPException(ex2.Message, -2147213284);
			}
			if (!flag)
			{
				try
				{
					new SPRemoteWeb(destinationUri.ToString());
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(25211229U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, ex3.ToString());
					throw new SPException(ex3.Message, -2147213283);
				}
			}
			SPWeb spweb = null;
			MultiGeoCopyRestApiClient multiGeoCopyRestApiClient2 = new MultiGeoCopyRestApiClient(destinationUri, exportObjectUris[0], this.UserToken, null);
			bool flag2 = false;
			Guid guid = Guid.NewGuid();
			Uri uri = new Uri(string.Format("{0}/VerifyPerm({1})", destinationUri.AbsoluteUri, guid));
			string text3 = string.Empty;
			try
			{
				if (options.IsMoveMode || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
				{
					if (!flag)
					{
						using (SPSite spsite = new SPSite(destinationUri.ToString(), this.UserToken))
						{
							spweb = spsite.OpenWeb();
							goto IL_039E;
						}
					}
					try
					{
						ULS.SendTraceTag(26019844U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get web relative URL for later use to get list schema.");
						XmlDocument xmlDocument = new XmlDocument();
						using (HttpWebResponse httpWebResponse = multiGeoCopyRestApiClient2.SendRESTResquestGetWebRelativeURL(destinationUri))
						{
							using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
							{
								string text4 = streamReader.ReadToEnd();
								xmlDocument.LoadXml(text4);
								XmlNode xmlNode = xmlDocument.GetElementsByTagName("d:Url")[0];
								text3 = xmlNode.InnerText;
								multiGeoCopyRestApiClient2.targetWebUrl = text3;
								ULS.SendTraceTag(26071189U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get web relative URL {0} from REST request.", new object[] { text3 });
							}
						}
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(26019845U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Cross-Geo Move: Failed to get target web due to error {0}", new object[] { ex4 });
						throw;
					}
				}
				IL_039E:
				string text5 = string.Empty;
				foreach (Uri uri2 in exportObjectUris)
				{
					string text6 = uri2.AbsoluteUri.TrimEnd(new char[] { '/' });
					if (string.IsNullOrEmpty(text5))
					{
						text5 = text6.Substring(0, text6.LastIndexOf('/'));
					}
					else if (!text5.Equals(text6.Substring(0, text6.LastIndexOf('/')), StringComparison.InvariantCultureIgnoreCase))
					{
						string string2 = SPResource.GetString("CopyMoveObjectsNotFromSameLevel", new object[0]);
						ULS.SendTraceTag(23373966U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string2);
						throw new SPException(string2, -2147213288);
					}
					bool flag3 = false;
					SPListItem splistItem = null;
					try
					{
						if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
						{
							splistItem = sourceWeb.GetListItem(SPResourcePath.FromUri(uri2));
						}
						else
						{
							splistItem = sourceWeb.GetListItem(text6);
						}
						if (splist == null)
						{
							splist = splistItem.ParentList;
						}
						if (splistItem.Folder != null && splistItem.Folder.CheckExists() && destinationUri.AbsoluteUri.StartsWith(uri2.AbsoluteUri, StringComparison.InvariantCultureIgnoreCase))
						{
							string string3 = SPResource.GetString("DestinationCannotBeSubfolderOfSource", new object[] { destinationUri.AbsoluteUri, uri2.AbsoluteUri });
							ULS.SendTraceTag(24928281U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string3);
							throw new SPException(string3, -2147213287);
						}
						if (options.IsMoveMode && splistItem.File != null && splistItem.File.LockId != null)
						{
							invalidSourceItems.Add(splistItem, -2147024684);
							flag3 = true;
						}
						else if ((SPKillSwitch.IsActivated(new Guid("386ba888-df4c-45d1-ba80-bf70cb70344b"), "03/15/2018", "HandleNamingConflitMigration") || options.NameConflictBehavior == SPMigrationNameConflictBehavior.Fail) && (options.IsMoveMode || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct)))
						{
							string text7 = string.Format("{0}/{1}", destinationUri.ToString().TrimEnd(new char[] { '/' }), global::System.IO.Path.GetFileName(uri2.AbsolutePath.TrimEnd(new char[] { '/' })));
							if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
							{
								text7 = string.Format("{0}/{1}", destinationUri.AbsoluteUri.TrimEnd(new char[] { '/' }), global::System.IO.Path.GetFileName(uri2.AbsolutePath.TrimEnd(new char[] { '/' })));
							}
							Uri uri3 = new Uri(text7);
							if (!flag)
							{
								SPListItem splistItem2;
								if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
								{
									splistItem2 = spweb.GetListItem(SPResourcePath.FromUri(uri3));
								}
								else
								{
									splistItem2 = spweb.GetListItem(text7);
								}
								if ((splistItem2.Folder != null && splistItem2.Folder.CheckExists()) || (splistItem2.File != null && splistItem2.File.CheckExists()))
								{
									invalidSourceItems.Add(splistItem, -2147024713);
									flag3 = true;
								}
							}
							else
							{
								ULS.SendTraceTag(25515615U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move: Sent information to target site to verify if root objects {0} exist", new object[] { uri3 });
								bool flag4 = false;
								bool flag5 = false;
								try
								{
									flag4 = multiGeoCopyRestApiClient2.SendRESTResquestGetFileExists(uri3);
								}
								catch (WebException ex5)
								{
									if (((HttpWebResponse)ex5.Response).StatusCode != HttpStatusCode.NotFound)
									{
										ULS.SendTraceTag(25515616U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, ex5.Message);
										throw;
									}
								}
								try
								{
									flag5 = multiGeoCopyRestApiClient2.SendRESTResquestGetFolderExists(uri3);
								}
								catch (Exception ex6)
								{
									ULS.SendTraceTag(25515617U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, ex6.Message);
									throw;
								}
								if (flag4 || flag5)
								{
									invalidSourceItems.Add(splistItem, -2147024713);
									flag3 = true;
								}
							}
						}
					}
					catch (FileNotFoundException)
					{
					}
					catch (Exception ex7)
					{
						ULS.SendTraceTag(25446619U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to check target item existence due to error {0}", new object[] { ex7 });
						throw;
					}
					finally
					{
						if (!flag3 && splistItem != null)
						{
							validExportObjects.Add(uri2, splistItem);
						}
					}
				}
				SPList splist2 = null;
				if (options.IsMoveMode && !options.AllowSmallerVersionLimitOnDestination && !SPKillSwitch.IsActivated(new Guid("1504b09d-d2cb-4408-93d4-74a87b0ad2e4"), "02/13/2018", "MoreLoggingForMove") && !flag)
				{
					try
					{
						if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
						{
							splist2 = spweb.GetList(SPResourcePath.FromUri(destinationUri));
						}
						else
						{
							splist2 = spweb.GetList(Uri.UnescapeDataString(destinationUri.AbsoluteUri));
						}
						bool flag6 = false;
						string string4 = SPResource.GetString("DestinationHasSmallerVersionLimit", new object[0]);
						if (splist2.MajorVersionLimit < splist.MajorVersionLimit)
						{
							flag6 = true;
							ULS.SendTraceTag(36231235U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, string4);
						}
						if (splist2.MajorWithMinorVersionsLimit < splist.MajorWithMinorVersionsLimit)
						{
							flag6 = true;
							ULS.SendTraceTag(36231236U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, string4);
						}
						if (splist2.ForceCheckout)
						{
							ULS.SendTraceTag(36231234U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Copy/move destination requires checkout");
						}
						if (splist2.EnableModeration)
						{
							ULS.SendTraceTag(36315780U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Copy/move destination requires content approval");
						}
						if (flag6)
						{
							throw new SPException(string4, -2147213278);
						}
					}
					catch (Exception ex8)
					{
						ULS.SendTraceTag(36275600U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to get target list to evaluate version limit mismatch due to error {0}", new object[] { ex8 });
						throw;
					}
				}
				if (options.IsMoveMode && !options.AllowSchemaMismatch && splist != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					if (!flag)
					{
						if (splist2 != null)
						{
							goto IL_0B22;
						}
						try
						{
							if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
							{
								splist2 = spweb.GetList(SPResourcePath.FromUri(destinationUri));
							}
							else
							{
								splist2 = spweb.GetList(Uri.UnescapeDataString(destinationUri.AbsoluteUri));
							}
							goto IL_0B22;
						}
						catch (Exception ex9)
						{
							ULS.SendTraceTag(25446620U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to get target list to evaluate schema mismatch due to error {0}", new object[] { ex9 });
							throw;
						}
					}
					try
					{
						ULS.SendTraceTag(25715715U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move : Get target list [{0}] schema.", new object[] { destinationUri });
						XmlDocument xmlDocument2 = new XmlDocument();
						using (HttpWebResponse httpWebResponse2 = multiGeoCopyRestApiClient2.SendRESTResquestGetListFields(new Uri(text3), destinationUri))
						{
							using (StreamReader streamReader2 = new StreamReader(httpWebResponse2.GetResponseStream()))
							{
								string text8 = streamReader2.ReadToEnd();
								xmlDocument2.LoadXml(text8);
								XmlNodeList elementsByTagName = xmlDocument2.GetElementsByTagName("m:properties");
								foreach (object obj in elementsByTagName)
								{
									XmlNode xmlNode2 = (XmlNode)obj;
									string text9 = ((xmlNode2["d:InternalName"] == null) ? "" : xmlNode2["d:InternalName"].InnerText);
									string text10 = ((xmlNode2["d:TypeAsString"] == null) ? "" : xmlNode2["d:TypeAsString"].InnerText);
									dictionary.Add(text9, text10);
								}
							}
						}
					}
					catch (WebException ex10)
					{
						ULS.SendTraceTag(25715716U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Cross-Geo: Failed to get target list schema using REST API due to error {0}", new object[] { ex10 });
						throw;
					}
					catch (Exception ex11)
					{
						ULS.SendTraceTag(25715717U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Cross-Geo: Failed to get target list's schema to evaluate if mismatch due to error {0}", new object[] { ex11 });
						throw;
					}
					IL_0B22:
					foreach (object obj2 in splist.Fields)
					{
						SPField spfield = (SPField)obj2;
						string internalName = spfield.InternalName;
						if (!spfield.FromBaseType && !spfield.Hidden && !spfield.Group.Equals("_Hidden") && spfield.Type != SPFieldType.Computed && spfield.Type != SPFieldType.Calculated && !string.IsNullOrEmpty(internalName) && (!internalName.Equals("IsMyDocuments") || spfield.Type != SPFieldType.Boolean) && !internalName.Equals("_STS_x0020_Hashtags"))
						{
							if (!flag)
							{
								SPField fieldByInternalName = splist2.Fields.GetFieldByInternalName(internalName, false);
								if (fieldByInternalName == null || spfield.Type != fieldByInternalName.Type)
								{
									string string5 = SPResource.GetString("MoveMismatchSchema", new object[]
									{
										internalName,
										spfield.Type.ToString(),
										sourceWeb.Site.RootWebTemplateId.ToString(),
										spweb.Site.RootWebTemplateId.ToString(),
										exportObjectUris.Length
									});
									ULS.SendTraceTag(25282269U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string5);
									throw new SPException(string5, -2147213282);
								}
							}
							else if (!dictionary.ContainsKey(internalName) || !string.Equals(dictionary[internalName], spfield.Type.ToString(), StringComparison.InvariantCultureIgnoreCase))
							{
								string string6 = SPResource.GetString("MoveMismatchSchema", new object[]
								{
									internalName,
									spfield.Type.ToString(),
									sourceWeb.Site.RootWebTemplateId.ToString(),
									string.Empty,
									exportObjectUris.Length
								});
								ULS.SendTraceTag(25715718U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string6);
								throw new SPException(string6, -2147213282);
							}
						}
					}
				}
				if (options.IsMoveMode || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
				{
					if (!flag)
					{
						SPFile spfile = null;
						try
						{
							try
							{
								if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
								{
									spfile = spweb.Files.Add(SPResourcePath.FromUri(uri), new MemoryStream(0), new SPFileCollectionAddParameters
									{
										Overwrite = true
									});
								}
								else
								{
									spfile = spweb.Files.Add(uri.AbsolutePath, new MemoryStream(0), new SPFileCollectionAddParameters
									{
										Overwrite = true
									});
								}
							}
							catch (UnauthorizedAccessException ex12)
							{
								string string7 = SPResource.GetString("DestinationPermissionCheckFailure", new object[] { ex12.Message });
								ULS.SendTraceTag(25211230U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string7);
								throw new SPException(string7, -2147213285);
							}
							catch (Exception ex13)
							{
								ULS.SendTraceTag(25211231U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Failed to create dummy file at destination due to error {0}", new object[] { ex13 });
							}
							goto IL_102C;
						}
						finally
						{
							if (spfile != null)
							{
								try
								{
									if (!SPKillSwitch.IsActivated(new Guid("3ae454d3-c7c2-4286-9423-5252822f2a2d"), "01/18/2017", "CheckInDummyFile") && spfile.CheckedOutByUser != null)
									{
										spfile.CheckIn("System check in");
									}
									using (SPSite spsite2 = new SPSite(destinationUri.ToString(), SPUserToken.SystemAccount))
									{
										using (SPWeb spweb2 = spsite2.OpenWeb())
										{
											SPFile spfile2;
											if (!SPKillSwitch.IsActivated(new Guid("63d73645-cea7-46b6-9fbd-13879e399209"), "04/20/2018", "UseResourcePathInCopyJob"))
											{
												spfile2 = spweb2.GetFile(spfile.Path);
											}
											else
											{
												spfile2 = spweb2.GetFile(spfile.Url);
											}
											if (!SPKillSwitch.IsActivated(new Guid("5641f632-c6f9-4527-a66e-85264b915977"), "01/18/2017", "DeleteByRetentionDummyFile"))
											{
												spfile2.DeleteByRetention();
											}
											else
											{
												spfile2.Delete();
											}
										}
									}
								}
								catch (Exception ex14)
								{
									ULS.SendTraceTag(25446621U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to cleanup dummy file '{0}' at destination. Error: {1}", new object[] { uri, ex14 });
								}
							}
						}
					}
					ULS.SendTraceTag(25515618U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Move: Sent information to target site to verify if user has permission to add file");
					try
					{
						multiGeoCopyRestApiClient2.SendRESTResquestAddFile(destinationUri, string.Format("VerifyPerm({0})", guid));
						flag2 = true;
					}
					catch (WebException ex15)
					{
						ULS.SendTraceTag(25515619U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Cross-Geo Failed to create dummy file at destination: {0}. Error: {1}", new object[] { destinationUri, ex15 });
						string string8 = SPResource.GetString("DestinationPermissionCheckFailure", new object[] { ex15.Message });
						HttpStatusCode statusCode = ((HttpWebResponse)ex15.Response).StatusCode;
						if (statusCode == HttpStatusCode.Unauthorized || statusCode == HttpStatusCode.Forbidden)
						{
							throw new SPException(string8, -2147213285);
						}
					}
				}
				IL_102C:;
			}
			finally
			{
				if (flag2 && flag)
				{
					try
					{
						multiGeoCopyRestApiClient2.SendRESTResquestDeleteFile(uri);
					}
					catch (Exception ex16)
					{
						ULS.SendTraceTag(26019846U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to cleanup dummy file '{0}' at destination. Error: {1}", new object[] { uri, ex16 });
					}
				}
				if (spweb != null)
				{
					spweb.Dispose();
				}
			}
		}

		// Token: 0x0600542B RID: 21547 RVA: 0x0028C988 File Offset: 0x0028AB88
		private SPCopyMigrationInfo CreateFakedCopyJobForReportingOnly(Dictionary<SPListItem, int> invalidSourceItems)
		{
			if (invalidSourceItems == null || invalidSourceItems.Count == 0)
			{
				throw new ArgumentNullException("invalidSourceItems");
			}
			Guid guid = Guid.NewGuid();
			SPProvisionedMigrationQueueInfo spprovisionedMigrationQueueInfo = this.ProvisionMigrationQueue();
			SPOContainerEncryptionInfo spocontainerEncryptionInfo = new SPOContainerEncryptionInfo();
			DeploymentRealtimeLogger deploymentRealtimeLogger = new DeploymentRealtimeLogger(guid, 0, spprovisionedMigrationQueueInfo.JobQueueUri.AbsoluteUri, AzureHelperObj.GetAbsMigrationResourceSas(AbsMigrationResourceType.DebugQueue).AbsoluteUri, spocontainerEncryptionInfo.GetKey(), SPMigrationJobEncryptionMethod.AES256CBC, SPMigrationType.Copy, SPDeploymentDirection.MoveCleanup);
			deploymentRealtimeLogger.LogJobStart(this.ID.ToString(), this.Url, this.RootWeb.ID.ToString(), this.ContentDatabaseId.ToString(), this.SiteSubscription.Id.ToString(), null, false);
			foreach (SPListItem splistItem in invalidSourceItems.Keys)
			{
				SPFileSystemObjectType fileSystemObjectType = splistItem.FileSystemObjectType;
				int num = invalidSourceItems[splistItem];
				string text = string.Empty;
				int num2 = num;
				if (num2 != -2147024713)
				{
					if (num2 != -2147024684)
					{
						throw new SPException("Unknown error code for blocking objects from copy/move", num);
					}
					text = SPResource.GetString("FileIsLockedError", new object[] { splistItem.Url });
				}
				else
				{
					text = SPResource.GetString("UrlAlreadyExists", new object[] { splistItem.LeafName });
				}
				deploymentRealtimeLogger.LogJobError(DeploymentLogSeverity.Error.ToString(), new Dictionary<RealTimerLoggerErrorField, string>
				{
					{
						RealTimerLoggerErrorField.ObjectType,
						fileSystemObjectType.ToString()
					},
					{
						RealTimerLoggerErrorField.Url,
						splistItem.Url
					},
					{
						RealTimerLoggerErrorField.Id,
						splistItem.UniqueId.ToString()
					},
					{
						RealTimerLoggerErrorField.SourceListItemIntId,
						splistItem.ID.ToString()
					},
					{
						RealTimerLoggerErrorField.ErrorCode,
						num.ToString()
					},
					{
						RealTimerLoggerErrorField.Message,
						text
					}
				});
				ULS.SendTraceTag(25252299U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "[0] Error: {1} [{2}] is invalid due to {3}. Skip copying it.", new object[]
				{
					num,
					fileSystemObjectType.ToString(),
					splistItem.Url,
					text
				});
			}
			deploymentRealtimeLogger.LogJobEnd(null);
			return new SPCopyMigrationInfo
			{
				JobId = guid,
				JobQueueUri = spprovisionedMigrationQueueInfo.JobQueueUri,
				EncryptionKey = spocontainerEncryptionInfo.GetKey()
			};
		}

		// Token: 0x0600542C RID: 21548 RVA: 0x0028CCFC File Offset: 0x0028AEFC
		private List<Task> SplitCopyJob(Uri destinationUri, SPCopyMigrationOptions options, int avgObjectsPerJob, Dictionary<Uri, long> objectsToSplit, List<Uri> objectsToFilterOut, bool runOnFE)
		{
			List<Task> list = new List<Task>();
			List<Uri> list2 = new List<Uri>();
			Guid currentCorrelationId = ULS.CorrelationGetVisibleID();
			long num = 0L;
			foreach (Uri uri in objectsToSplit.Keys)
			{
				if (objectsToFilterOut == null || !objectsToFilterOut.Contains(uri))
				{
					list2.Add(uri);
					num += objectsToSplit[uri];
					if (list2.Count >= avgObjectsPerJob)
					{
						Uri[] objects2 = list2.ToArray();
						long jobSizeInBytes2 = num;
						list.Add(Task.Factory.StartNew<SPCopyMigrationInfo>(() => this.CreateCopyJobInternal(objects2, destinationUri, options, currentCorrelationId, new bool?(runOnFE), jobSizeInBytes2)));
						list2.Clear();
						num = 0L;
					}
				}
			}
			if (list2.Count > 0)
			{
				Uri[] objects = list2.ToArray();
				long jobSizeInBytes = num;
				list.Add(Task.Factory.StartNew<SPCopyMigrationInfo>(() => this.CreateCopyJobInternal(objects, destinationUri, options, currentCorrelationId, new bool?(runOnFE), jobSizeInBytes)));
				list2.Clear();
			}
			return list;
		}

		// Token: 0x0600542D RID: 21549 RVA: 0x0028CE58 File Offset: 0x0028B058
		[ClientCallableMethod]
		public SPCopyJobProgress GetCopyJobProgress(SPCopyMigrationInfo copyJobInfo)
		{
			return this.GetCopyJobProgress(copyJobInfo, false);
		}

		// Token: 0x0600542E RID: 21550 RVA: 0x0028CE62 File Offset: 0x0028B062
		internal SPCopyJobProgress GetCopyJobProgress(SPCopyMigrationInfo copyJobInfo, bool keepMostRecentStatusPerJob)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600542F RID: 21551 RVA: 0x0028CE6C File Offset: 0x0028B06C
		private bool CanStartCopyJobLocally(Uri[] exportObjectUris)
		{
			int num = 10;
			if (SPFarm.Local.Properties.ContainsKey("LocalCopyMaxFileSizeInMB") && !int.TryParse(SPFarm.Local.Properties["LocalCopyMaxFileSizeInMB"].ToString(), out num))
			{
				num = 10;
			}
			bool flag;
			using (SPSite spsite = new SPSite(exportObjectUris[0].ToString()))
			{
				long num2 = 0L;
				foreach (Uri uri in exportObjectUris)
				{
					try
					{
						SPListItem listItem = spsite.RootWeb.GetListItem(uri.AbsoluteUri);
						if (listItem.Folder != null && listItem.Folder.ItemCount > 0)
						{
							ULS.SendTraceTag(21086368U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Copy Job: Do not start copy job locally as it contains a folder {0}", new object[] { uri.AbsoluteUri });
							return false;
						}
						long num3 = 0L;
						if (!long.TryParse(listItem["File_x0020_Size"].ToString(), out num3))
						{
							ULS.SendTraceTag(21304339U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Copy Job: Do not start copy job locally due to failure to get file size for source url {0}", new object[] { uri.AbsoluteUri });
							return false;
						}
						num2 += num3;
						if (num2 >= (long)(num * 1024 * 1024))
						{
							ULS.SendTraceTag(21304338U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Copy Job: Do not start copy job locally as the total job size greater than defined threshold. Job size: {0}; Threshold is {1}", new object[]
							{
								num2,
								num * 1024 * 1024
							});
							return false;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(21086369U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, "Copy Job: failed to get list item for export object uri {0}. Do not start copy job locally. Error is: {1}", new object[] { uri.AbsoluteUri, ex });
						return false;
					}
				}
				ULS.SendTraceTag(21086370U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Copy Job: ready to start copy job on local machine. Max file size threshold: {0}, current job size: {1}", new object[]
				{
					num * 1024 * 1024,
					num2
				});
				flag = true;
			}
			return flag;
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x0028D0B4 File Offset: 0x0028B2B4
		private bool IsSPOResource(Uri azureContainerSourceUri, Uri azureContainerManifestUri, byte[] key, Uri azureJobQueueUri)
		{
			switch (AbsHostServices.CheckSPOResourceMetadata(this.SiteSubscription.Id, azureContainerSourceUri, azureContainerManifestUri, key, azureJobQueueUri, DateTime.UtcNow))
			{
			case SPOResourceMetadataResult.None:
				ULS.SendTraceTag(17962057U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Error in checking SPOResource metadata. Assuming customer resource");
				return false;
			case SPOResourceMetadataResult.ValidCustomerResource:
				return false;
			case SPOResourceMetadataResult.InvalidSPOResource:
				throw new SPException(SPResource.GetString("InvalidSPOContainer", new object[0]));
			case SPOResourceMetadataResult.ValidSPOResource:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x06005431 RID: 21553 RVA: 0x0028D12E File Offset: 0x0028B32E
		private void VerifyAzureResources(SPLocationParametersAzure azureParameters, SPMigrationParameters spMigrationParameters, SPReliabilityMonitor monitor, Guid jobId)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005432 RID: 21554 RVA: 0x0028D135 File Offset: 0x0028B335
		[ClientCallableMethod]
		public SPProvisionedMigrationContainersInfo ProvisionMigrationContainers()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005433 RID: 21555 RVA: 0x0028D13C File Offset: 0x0028B33C
		[ClientCallableMethod]
		public SPProvisionedMigrationQueueInfo ProvisionMigrationQueue()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x06005434 RID: 21556 RVA: 0x0028D143 File Offset: 0x0028B343
		// (set) Token: 0x06005435 RID: 21557 RVA: 0x0028D159 File Offset: 0x0028B359
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public Guid GroupId
		{
			get
			{
				if (!this.m_groupIdInited)
				{
					this.InitSite();
				}
				return this.m_groupId;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (!this.ContentDatabase.SupportsSiteGroupIdAndClassification && value != Guid.Empty)
				{
					throw new NotSupportedException();
				}
				this.SaveGroupId(value);
				this.InitGroupId(value);
			}
		}

		// Token: 0x06005436 RID: 21558 RVA: 0x0028D189 File Offset: 0x0028B389
		internal void InitGroupId(Guid groupId)
		{
			this.m_groupId = groupId;
			this.m_groupIdInited = true;
		}

		// Token: 0x06005437 RID: 21559 RVA: 0x0028D19C File Offset: 0x0028B39C
		private void SaveGroupId(Guid groupId)
		{
			this.VerifyAttachState();
			if (!this.ContentDatabase.SupportsSiteGroupIdAndClassification)
			{
				throw new NotSupportedException();
			}
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			try
			{
				this.Request.SetSiteGroupId(this.Url, groupId, false);
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x1700179A RID: 6042
		// (get) Token: 0x06005438 RID: 21560 RVA: 0x0028D200 File Offset: 0x0028B400
		// (set) Token: 0x06005439 RID: 21561 RVA: 0x0028D244 File Offset: 0x0028B444
		public bool? IsPrivateGroup
		{
			get
			{
				bool? flag = null;
				bool flag2 = (this.Flags2 & SPSite.SiteFlags2Field.PrivateGroupSet) > (SPSite.SiteFlags2Field)0L;
				if (flag2)
				{
					flag = new bool?((this.Flags2 & SPSite.SiteFlags2Field.PrivateGroup) > (SPSite.SiteFlags2Field)0L);
				}
				return flag;
			}
			internal set
			{
				if (value != null)
				{
					SPSite.SiteFlags2Field siteFlags2Field = SPSite.SiteFlags2Field.PrivateGroupSet | (value.Value ? SPSite.SiteFlags2Field.PrivateGroup : ((SPSite.SiteFlags2Field)0L));
					this.SaveFlags2(siteFlags2Field, SPSite.SiteFlags2Field.PrivateGroupSet | SPSite.SiteFlags2Field.PrivateGroup, false);
				}
			}
		}

		// Token: 0x1700179B RID: 6043
		// (get) Token: 0x0600543A RID: 21562 RVA: 0x0028D283 File Offset: 0x0028B483
		// (set) Token: 0x0600543B RID: 21563 RVA: 0x0028D299 File Offset: 0x0028B499
		[ClientCallableProperty(IsBeta = true)]
		public string Classification
		{
			get
			{
				if (!this.m_siteClassificationInited)
				{
					this.InitSite();
				}
				return this.m_siteClassification;
			}
			set
			{
				if (!this.ContentDatabase.SupportsSiteGroupIdAndClassification && value != null)
				{
					throw new NotSupportedException();
				}
				this.SaveClassification(value);
				this.InitClassification(value);
			}
		}

		// Token: 0x0600543C RID: 21564 RVA: 0x0028D2BF File Offset: 0x0028B4BF
		internal void InitClassification(string classification)
		{
			this.m_siteClassification = classification;
			this.m_siteClassificationInited = true;
		}

		// Token: 0x0600543D RID: 21565 RVA: 0x0028D2D0 File Offset: 0x0028B4D0
		private void SaveClassification(string classification)
		{
			this.VerifyAttachState();
			if (!this.ContentDatabase.SupportsSiteGroupIdAndClassification)
			{
				throw new NotSupportedException();
			}
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			try
			{
				this.Request.SetSiteClassification(this.Url, classification, false);
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x0600543E RID: 21566 RVA: 0x0028D334 File Offset: 0x0028B534
		private SPSite.SPSharingProperties SharingProperties
		{
			get
			{
				if (this.m_sharingProperties == null)
				{
					this.InitSite();
				}
				return this.m_sharingProperties;
			}
		}

		// Token: 0x0600543F RID: 21567 RVA: 0x0028D34A File Offset: 0x0028B54A
		internal void InitSharingProperties(string strSharingProperties)
		{
			if (this.m_sharingProperties == null)
			{
				this.m_sharingProperties = new SPSite.SPSharingProperties();
			}
			this.m_sharingProperties.DeserializeFromString(strSharingProperties);
		}

		// Token: 0x06005440 RID: 21568 RVA: 0x0028D36C File Offset: 0x0028B56C
		private void SaveSharingProperties()
		{
			this.VerifyAttachState();
			if (!this.ContentDatabase.SupportsSiteSharingProperties)
			{
				throw new NotSupportedException();
			}
			bool administratorOperationMode = this.AdministratorOperationMode;
			this.AdministratorOperationMode = true;
			try
			{
				this.Request.SetSiteSharingProperties(this.Url, this.SharingProperties.SerializeToString(), false);
			}
			finally
			{
				this.AdministratorOperationMode = administratorOperationMode;
			}
		}

		// Token: 0x06005441 RID: 21569 RVA: 0x0028D3D8 File Offset: 0x0028B5D8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void UpdateSharingDefaults(SharingLinkKind linkType, Microsoft.SharePoint.Sharing.Role linkPermission)
		{
			if (!this.ContentDatabase.SupportsSiteSharingProperties)
			{
				throw new NotSupportedException();
			}
			bool flag = false;
			if (this.SharingProperties.DefaultLinkType != linkType)
			{
				flag = true;
				this.AuditDefaultLinkTypeUpdate(linkType);
				this.SharingProperties.DefaultLinkType = linkType;
			}
			if (this.SharingProperties.DefaultLinkPermission != linkPermission)
			{
				flag = true;
				this.AuditDefaultLinkPermissionUpdate(linkPermission);
				this.SharingProperties.DefaultLinkPermission = linkPermission;
			}
			if (flag)
			{
				this.SaveSharingProperties();
			}
		}

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x06005442 RID: 21570 RVA: 0x0028D449 File Offset: 0x0028B649
		// (set) Token: 0x06005443 RID: 21571 RVA: 0x0028D456 File Offset: 0x0028B656
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SharingLinkKind DefaultLinkType
		{
			get
			{
				return this.SharingProperties.DefaultLinkType;
			}
			set
			{
				if (!this.ContentDatabase.SupportsSiteSharingProperties)
				{
					throw new NotSupportedException();
				}
				if (this.SharingProperties.DefaultLinkType != value)
				{
					this.AuditDefaultLinkTypeUpdate(value);
					this.SharingProperties.DefaultLinkType = value;
					this.SaveSharingProperties();
				}
			}
		}

		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x06005444 RID: 21572 RVA: 0x0028D492 File Offset: 0x0028B692
		// (set) Token: 0x06005445 RID: 21573 RVA: 0x0028D49F File Offset: 0x0028B69F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal Microsoft.SharePoint.Sharing.Role DefaultLinkPermission
		{
			get
			{
				return this.SharingProperties.DefaultLinkPermission;
			}
			set
			{
				if (!this.ContentDatabase.SupportsSiteSharingProperties)
				{
					throw new NotSupportedException();
				}
				if (this.SharingProperties.DefaultLinkPermission != value)
				{
					this.AuditDefaultLinkPermissionUpdate(value);
					this.SharingProperties.DefaultLinkPermission = value;
					this.SaveSharingProperties();
				}
			}
		}

		// Token: 0x06005446 RID: 21574 RVA: 0x0028D4DC File Offset: 0x0028B6DC
		private void AuditDefaultLinkTypeUpdate(SharingLinkKind newLinkType)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			SharingLinkKind defaultLinkType = this.DefaultLinkType;
			if (defaultLinkType != newLinkType)
			{
				SPAuditContext spauditContext = new SPAuditContext();
				spauditContext.ModifiedProperties.Add(SPAuditPolicy.DefaultShareLinkType, (defaultLinkType == SharingLinkKind.Uninitialized) ? SPSite.RespectOrgSettingStr : defaultLinkType.ToString(), (newLinkType == SharingLinkKind.Uninitialized) ? SPSite.RespectOrgSettingStr : newLinkType.ToString(), null);
				spauditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingPolicyChanged, this, spauditContext, false);
			}
		}

		// Token: 0x06005447 RID: 21575 RVA: 0x0028D54C File Offset: 0x0028B74C
		private void AuditDefaultLinkPermissionUpdate(Microsoft.SharePoint.Sharing.Role newLinkPerm)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			Microsoft.SharePoint.Sharing.Role defaultLinkPermission = this.DefaultLinkPermission;
			if (defaultLinkPermission != newLinkPerm)
			{
				SPAuditContext spauditContext = new SPAuditContext();
				spauditContext.ModifiedProperties.Add(SPAuditPolicy.DefaultLinkPermission, (defaultLinkPermission == Microsoft.SharePoint.Sharing.Role.None) ? SPSite.RespectOrgSettingStr : defaultLinkPermission.ToString(), (newLinkPerm == Microsoft.SharePoint.Sharing.Role.None) ? SPSite.RespectOrgSettingStr : newLinkPerm.ToString(), null);
				spauditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingPolicyChanged, this, spauditContext, false);
			}
		}

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x06005448 RID: 21576 RVA: 0x0028D5BA File Offset: 0x0028B7BA
		// (set) Token: 0x06005449 RID: 21577 RVA: 0x0028D5E4 File Offset: 0x0028B7E4
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public Guid HubSiteId
		{
			get
			{
				if (this.ContentDatabase.SupportsSiteDepartmentId)
				{
					if (!this.m_departmentIdInited)
					{
						this.InitSite();
					}
					return this.m_departmentId;
				}
				return Guid.Empty;
			}
			internal set
			{
				if (SPKillSwitch.IsActivated(SPSite.FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch"))
				{
					this.SiteAdminPermissionCheck();
				}
				if (!this.ContentDatabase.SupportsSiteDepartmentId && value != Guid.Empty)
				{
					throw new NotSupportedException();
				}
				this.SaveDepartmentId(value);
				this.InitDepartmentId(value);
			}
		}

		// Token: 0x0600544A RID: 21578 RVA: 0x0028D6D8 File Offset: 0x0028B8D8
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal void JoinHubSite(Guid hubSiteId)
		{
			if (!this.DepartmentIdApiEnabled())
			{
				throw new SPExperimentalFeatureException();
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("JoinHubSite", TaggingUtilities.ReserveTag(24405059U), TaggingUtilities.ReserveTag(24405060U), TaggingUtilities.ReserveTag(24405061U), SPLogType.Engagement, null))
			{
				try
				{
					if (SPKillSwitch.IsActivated(SPSite.FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch") || !this.CurrentUserIsTenantAdmin())
					{
						this.SiteAdminPermissionCheck();
					}
				}
				catch (UnauthorizedAccessException)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405062U), "Access denied.", null);
					throw;
				}
				if (this.IsHubSite)
				{
					throw new InvalidOperationException(SPResource.GetString("AlreadyAHubsite", new object[0]));
				}
				SPHubSite hubSite = null;
				Guid guid = Guid.Empty;
				bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RunSiteDesignScriptOnHubSiteJoin);
				if (hubSiteId != Guid.Empty)
				{
					SPHubSiteCollection sphubSiteCollection = new SPHubSiteCollection(this);
					if (sphubSiteCollection == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405063U), "Could not find hub sites.", null);
						throw new ResourceNotFoundException();
					}
					try
					{
						hubSite = sphubSiteCollection.GetById(hubSiteId);
					}
					catch (UnauthorizedAccessException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36489425U), "Hub site access denied.", null);
						throw;
					}
					catch (ResourceNotFoundException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405064U), "Could not find hub site.", null);
						throw;
					}
					if (flag && hubSite != null)
					{
						guid = hubSite.SiteDesignId;
					}
					if (SPKillSwitch.IsActivated(SPSite.RestoreHubSiteRootWebPermissionCheck, "03/16/2018", "RestoreHubSiteRootWebPermissionCheck") && (SPKillSwitch.IsActivated(SPSite.FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch") || !this.CurrentUserIsTenantAdmin()))
					{
						using (SPSite spsite = new SPSite(hubSite.SiteId))
						{
							SPWeb rootWeb = spsite.RootWeb;
							if (!rootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405065U), "Access denied.", null);
								throw new UnauthorizedAccessException();
							}
						}
					}
				}
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite2 = new SPSite(this.ID))
					{
						spsite2.HubSiteId = hubSiteId;
						if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.HubSitesMultiGeo))
						{
							SPHubSiteData.RetrieveHubSiteData(spsite2.RootWeb, hubSite);
						}
						else
						{
							SPHubSiteData.RetrieveHubSiteData(spsite2.RootWeb, null);
						}
					}
				});
				if (flag && guid != Guid.Empty && !SPSiteScriptUtility.ScheduleSiteDesign(this.RootWeb, guid))
				{
					SPSiteScriptUtility.ApplySiteDesign(this.RootWeb.Url, guid, "JoinHubSite");
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x0600544B RID: 21579 RVA: 0x0028D9C4 File Offset: 0x0028BBC4
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		public bool IsHubSite
		{
			get
			{
				return this.DepartmentIdApiEnabled() && this.HubSiteId != Guid.Empty && this.Features[SPSite.HubSiteFeatureId] != null;
			}
		}

		// Token: 0x0600544C RID: 21580 RVA: 0x0028D9F8 File Offset: 0x0028BBF8
		[Obsolete("Use RegisterHubSite instead.")]
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPHubSite MakeHubSite()
		{
			return this.RegisterHubSite();
		}

		// Token: 0x0600544D RID: 21581 RVA: 0x0028DA00 File Offset: 0x0028BC00
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		[Obsolete("Use UnregisterHubSite instead.")]
		internal void RemoveHubSite()
		{
			this.UnregisterHubSite();
		}

		// Token: 0x0600544E RID: 21582 RVA: 0x0028DA70 File Offset: 0x0028BC70
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPHubSite RegisterHubSite()
		{
			if (!this.DepartmentIdApiEnabled())
			{
				throw new SPExperimentalFeatureException();
			}
			if (this.IsHubSite)
			{
				throw new InvalidOperationException(SPResource.GetString("AlreadyAHubsite", new object[0]));
			}
			if (this.HubSiteId != Guid.Empty)
			{
				throw new InvalidOperationException(SPResource.GetString("AssociatedWithAHubSite", new object[0]));
			}
			SPHubSite hubSite2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("MakeHubSite", TaggingUtilities.ReserveTag(24405066U), TaggingUtilities.ReserveTag(24405067U), TaggingUtilities.ReserveTag(24405068U), SPLogType.Engagement, null))
			{
				if (!SPHubSite.IsCurrentUserAdministrator())
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405069U), "Access denied.", null);
					throw new UnauthorizedAccessException();
				}
				Guid guid = ((this.SiteSubscription != null) ? this.SiteSubscription.Id.Id : Guid.Empty);
				SPHubSiteCollection sphubSiteCollection = new SPHubSiteCollection(guid);
				SPHubSite hubSite = null;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					string text = (SPKillSwitch.IsActivated(SPHubSite.DefaultNoHubLogoKillSwitch, "2/5/2018", "Hubs default to no logo") ? this.RootWeb.SiteLogoUrl : null);
					hubSite = sphubSiteCollection.Create(new SPHubSiteCreationInformation
					{
						Title = this.RootWeb.Title,
						SiteId = this.ID,
						SiteUrl = this.Url,
						LogoUrl = text
					});
					try
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(this.ID))
							{
								spsite.Features.Add(SPSite.HubSiteFeatureId, true);
								spsite.HubSiteId = hubSite.ID;
							}
						});
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405071U), ex, null);
						hubSite.Delete();
						hubSite = null;
						throw;
					}
				}
				spreliabilityMonitor.Success(null);
				hubSite2 = hubSite;
			}
			return hubSite2;
		}

		// Token: 0x0600544F RID: 21583 RVA: 0x0028DD04 File Offset: 0x0028BF04
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void UnregisterHubSite()
		{
			if (!this.DepartmentIdApiEnabled())
			{
				throw new SPExperimentalFeatureException();
			}
			if (!this.IsHubSite)
			{
				throw new InvalidOperationException(SPResource.GetString("NotAHubSite", new object[0]));
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveHubSite", TaggingUtilities.ReserveTag(24405072U), TaggingUtilities.ReserveTag(24405073U), TaggingUtilities.ReserveTag(24405074U), SPLogType.Engagement, null))
			{
				if (!SPHubSite.IsCurrentUserAdministrator())
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405075U), "Access denied.", null);
					throw new UnauthorizedAccessException();
				}
				if (SPKillSwitch.IsActivated(SPSite.FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch"))
				{
					try
					{
						this.SiteAdminPermissionCheck();
					}
					catch (UnauthorizedAccessException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405076U), "Access denied.", null);
						throw;
					}
				}
				Guid guid = ((this.SiteSubscription != null) ? this.SiteSubscription.Id.Id : Guid.Empty);
				SPHubSiteCollection sphubSiteCollection = new SPHubSiteCollection(guid);
				SPHubSite sphubSite = sphubSiteCollection[this.HubSiteId];
				if (sphubSite != null)
				{
					sphubSiteCollection.Delete(sphubSite);
				}
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(this.ID))
					{
						spsite.HubSiteId = Guid.Empty;
						if (spsite.Features[SPSite.HubSiteFeatureId] != null)
						{
							spsite.Features.Remove(SPSite.HubSiteFeatureId, true);
						}
					}
				});
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x06005450 RID: 21584 RVA: 0x0028DE50 File Offset: 0x0028C050
		internal void InitDepartmentId(Guid departmentId)
		{
			this.m_departmentId = departmentId;
			this.m_departmentIdInited = true;
		}

		// Token: 0x06005451 RID: 21585 RVA: 0x0028DE60 File Offset: 0x0028C060
		private void SaveDepartmentId(Guid departmentId)
		{
			this.VerifyAttachState();
			if (!this.ContentDatabase.SupportsSiteDepartmentId)
			{
				throw new NotSupportedException();
			}
			this.Request.SetSiteDepartmentId(this.Url, departmentId, false);
		}

		// Token: 0x06005452 RID: 21586 RVA: 0x0028DE90 File Offset: 0x0028C090
		internal bool DepartmentIdApiEnabled()
		{
			return !SPKillSwitch.IsActivated(new Guid("CFFCFBEA-4825-48A8-AC30-D68C2F041341"), "08/09/2017", "SupportsHubSiteId") && (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DepartmentNav) || (SPGlobal.IsSPO && VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.HubSites, this.SiteSubscription)));
		}

		// Token: 0x06005453 RID: 21587 RVA: 0x0028DEE1 File Offset: 0x0028C0E1
		[ClientCallableMethod(IsBeta = true)]
		public SPCustomerKeyStatusInfo OnboardTenantForBringYourOwnKey(SPCustomerKeyInfo keyInfo)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005454 RID: 21588 RVA: 0x0028DEE8 File Offset: 0x0028C0E8
		[ClientCallableMethod(IsBeta = true)]
		public SPCustomerKeyStatusInfo RollTenantBringYourOwnKey(SPCustomerKeyVaultKeyType keyType, SPCustomerKeyVaultInfo keyVaultInfo)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005455 RID: 21589 RVA: 0x0028DEEF File Offset: 0x0028C0EF
		[ClientCallableMethod(IsBeta = true)]
		public SPCustomerKeyStatusInfo GetBringYourOwnKeyTenantStatus()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005456 RID: 21590 RVA: 0x0028DEF6 File Offset: 0x0028C0F6
		[ClientCallableMethod(IsBeta = true)]
		public SPCustomerKeyStatusInfo GetBringYourOwnKeySiteStatus()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005457 RID: 21591 RVA: 0x0028DEFD File Offset: 0x0028C0FD
		[ClientCallableMethod(IsBeta = true)]
		public SPCustomerKeyStatusInfo RecoverTenantForBringYourOwnKey(SPCustomerKeyInfo keyInfo)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005458 RID: 21592 RVA: 0x0028DF04 File Offset: 0x0028C104
		private void CheckBringYourOwnKeyRequirements()
		{
			if (!AbsHostServices.IsSiteSubscriptionReadyForBringYourOwnKey(this.SafeSubScriptionId))
			{
				ULS.SendTraceTag(25003020U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Tenant [SiteSubscriptionId={0}] is not marked ready for BYOK", new object[] { this.SafeSubScriptionId });
				throw new SPException("Customer is not marked ready for Customer Controlled Key feature");
			}
			if (!SPTenantAdmin.IsCurrentUserTenantAdministrator(this.SiteSubscription))
			{
				ULS.SendTraceTag(21283789U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Current user is not a tenant admin. [Tenant={0}]", new object[] { this.SafeSubScriptionId });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDenied", new object[0]));
			}
		}

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x06005459 RID: 21593 RVA: 0x0028DFA9 File Offset: 0x0028C1A9
		// (set) Token: 0x0600545A RID: 21594 RVA: 0x0028DFE0 File Offset: 0x0028C1E0
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public string StatusBarText
		{
			get
			{
				if (this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return this.RootWeb.AllProperties["SiteStatusBarText"] as string;
				}
				return string.Empty;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPSite.UseACPForStatusBarProperties, "10/01/2017", "UseACPForStatusBarProperties"))
				{
					this.RootWeb.Update();
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						this.RootWeb.AllProperties["SiteStatusBarText"] = value;
						this.RootWeb.Update();
						return;
					}
				}
				this.RootWeb.AllProperties["SiteStatusBarText"] = value;
				this.RootWeb.Update();
			}
		}

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x0600545B RID: 21595 RVA: 0x0028E078 File Offset: 0x0028C278
		// (set) Token: 0x0600545C RID: 21596 RVA: 0x0028E0B0 File Offset: 0x0028C2B0
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public string StatusBarLink
		{
			get
			{
				if (this.RootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					return this.RootWeb.AllProperties["SiteStatusBarLink"] as string;
				}
				return string.Empty;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPSite.UseACPForStatusBarProperties, "10/01/2017", "UseACPForStatusBarProperties"))
				{
					this.RootWeb.Update();
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						this.RootWeb.AllProperties["SiteStatusBarLink"] = value;
						this.RootWeb.Update();
						return;
					}
				}
				this.RootWeb.AllProperties["SiteStatusBarLink"] = value;
				this.RootWeb.Update();
			}
		}

		// Token: 0x0600545D RID: 21597 RVA: 0x0028E148 File Offset: 0x0028C348
		internal static string GetRedirectUrl(Uri requestUri)
		{
			return null;
		}

		// Token: 0x0600545E RID: 21598 RVA: 0x0028E14C File Offset: 0x0028C34C
		private bool IsExpectedAppPrincipal(string expectedAppPrincipalId)
		{
			bool flag = false;
			try
			{
				SPAppPrincipal appPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
				if (appPrincipal == null)
				{
					ULS.SendTraceTag(22675782U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Null principal in app context.");
				}
				else
				{
					string appPrincipalFromAppId = SPWOPIHostUtility.GetAppPrincipalFromAppId(appPrincipal.NameIdentifier);
					if (string.IsNullOrEmpty(appPrincipalFromAppId) || (SPGlobal.IsSPO && string.Compare(appPrincipalFromAppId.ToUpperInvariant(), expectedAppPrincipalId, StringComparison.OrdinalIgnoreCase) != 0))
					{
						ULS.SendTraceTag(22675783U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "IsExpectedAppPrincipal: The app does not have permissions to call this API: {0}", new object[] { appPrincipalFromAppId });
					}
					else
					{
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22675784U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "IsExpectedAppPrincipal: Exception: {0}", new object[] { ex.Message });
			}
			return flag;
		}

		// Token: 0x0600545F RID: 21599 RVA: 0x0028E21C File Offset: 0x0028C41C
		internal bool IsSiteCpuBusy(int maxHealthScore)
		{
			SPWebApplication webApplication = this.WebApplication;
			SPPerformanceInspector spperformanceInspector = ((webApplication == null) ? null : SPPerformanceInspector.GetInspector(webApplication));
			int num = ((spperformanceInspector == null) ? 0 : spperformanceInspector.HealthScore);
			return num > maxHealthScore;
		}

		// Token: 0x06005460 RID: 21600 RVA: 0x0028E254 File Offset: 0x0028C454
		internal bool IsSiteContentDatabaseBusy(double maxDbPercent)
		{
			return this.ContentDatabase.Utilization > maxDbPercent;
		}

		// Token: 0x04003292 RID: 12946
		public const int MaxWebNameLength = 256;

		// Token: 0x04003293 RID: 12947
		public const int MaxFullUrlLength = 256;

		// Token: 0x04003294 RID: 12948
		private const int DEFAULT_MAXACLS = 10000;

		// Token: 0x04003295 RID: 12949
		private const int MinimumSitesForBulkRename = 50;

		// Token: 0x04003296 RID: 12950
		private const int c_webTemplateColumnId = 15;

		// Token: 0x04003297 RID: 12951
		internal const string DATAVIEWWEBPARTID = "a6524906-3fd2-ee4e-23ee-252d3c6e0dc9";

		// Token: 0x04003298 RID: 12952
		internal const string LISTVIEWWEBPARTID = "05d0fd94-372a-5ee7-b480-ccb8f9cd2c23";

		// Token: 0x04003299 RID: 12953
		internal const string LISTVIEWWEBPARTID14 = "baf5274e-a800-8dc3-96d0-0003d9405663";

		// Token: 0x0400329A RID: 12954
		internal const int SystemUserId = 1073741823;

		// Token: 0x0400329B RID: 12955
		internal const int SharePointAppUserId = 1073741822;

		// Token: 0x0400329C RID: 12956
		private const string s_AuditLogTrimmingCallout = "_AuditLogTrimmingCallout";

		// Token: 0x0400329D RID: 12957
		private const string s_AuditLogTrimmingRetention = "_AuditLogTrimmingRetention";

		// Token: 0x0400329E RID: 12958
		private const int MoveStateBitPosition = 13;

		// Token: 0x0400329F RID: 12959
		private const int RestrictedToRegionBitPosition = 6;

		// Token: 0x040032A0 RID: 12960
		private const string MAXPARALLELCOPYJOBS = "MaxParallelCopyJobs";

		// Token: 0x040032A1 RID: 12961
		private const string MINPARALLELCOPYJOBS = "MinParallelCopyJobs";

		// Token: 0x040032A2 RID: 12962
		private const string MAXFECOPYSIZEMB = "MaxFECopySizeMB";

		// Token: 0x040032A3 RID: 12963
		private const string MAXBOTJOBS = "MaxBOTJobs";

		// Token: 0x040032A4 RID: 12964
		private const int DEFAULT_FE_MAXCOPYJOBS = 5;

		// Token: 0x040032A5 RID: 12965
		private const int DEFAULT_FE_MINCOPYJOBS = 1;

		// Token: 0x040032A6 RID: 12966
		private const int DEFAULT_FE_COPYSIZE = 209715200;

		// Token: 0x040032A7 RID: 12967
		private const int DEFAULT_BOT_MAXCOPYJOBS = 50;

		// Token: 0x040032A8 RID: 12968
		private const string StatusBarTextKey = "SiteStatusBarText";

		// Token: 0x040032A9 RID: 12969
		private const string StatusBarLinkKey = "SiteStatusBarLink";

		// Token: 0x040032AA RID: 12970
		private bool validateCaches = SPSiteCache.Validate();

		// Token: 0x040032AB RID: 12971
		private static readonly Guid SharingCapabilityPropertyGetterKillSwitch = new Guid("3e1030ec-ddfb-4401-8d09-12ca40d86e64");

		// Token: 0x040032AC RID: 12972
		private static readonly Guid FastRenameHostHeaderKillSwitch = new Guid("589976b1-cc3b-4ef2-b11d-36efccfd02f8");

		// Token: 0x040032AD RID: 12973
		private static readonly Guid SkipHostHeaderRenameForSingleSiteKillSwitch = new Guid("d8d20d18-00a0-4fed-8df8-be257c58ec84");

		// Token: 0x040032AE RID: 12974
		private static readonly Guid GetCRCForDepartmentIdKillSwitch = new Guid("fcc8bddf-77cf-4cd5-b914-723445e3ffc7");

		// Token: 0x040032AF RID: 12975
		private static readonly Guid ThrowForNoIndexableContent = new Guid("a9f299fc-36a0-4e63-b279-d2c0a65ec85f");

		// Token: 0x040032B0 RID: 12976
		private static readonly Guid SpSiteMoveAuditAuthZenPolicyUpdateKillSwitch = new Guid("e96bc820-3449-4aab-9fcd-73bc499b9b98");

		// Token: 0x040032B1 RID: 12977
		private static readonly Guid SendDoNotCrawlForNoIndexableContent = new Guid("6a4a68f2-7c72-4bbc-90f9-49d601bdbc3a");

		// Token: 0x040032B2 RID: 12978
		private static readonly Guid SpSiteGetUrlByIdKillSwitch = new Guid("830f0661-d7ac-4ddf-88ab-390a726d7c97");

		// Token: 0x040032B3 RID: 12979
		private static readonly Guid CheckSystemUserKillSwitch = new Guid("085c2a2a-6640-4991-b0c2-a526be8403b6");

		// Token: 0x040032B4 RID: 12980
		private static readonly Guid SpSiteRestoreUseBulkCopyEnabledKillSwitch = new Guid("1C1DBD41-4D12-457C-AF0A-269701EB9BEE");

		// Token: 0x040032B5 RID: 12981
		private static readonly Guid SettingScriptSafeDomainKillSwitch = new Guid("5E72C8C9-6D56-4D84-AFA0-E0AB8DF37844");

		// Token: 0x040032B6 RID: 12982
		private static readonly Guid RestoreHubSiteRootWebPermissionCheck = new Guid("1870182A-6C29-4EAB-BAE8-1073A1474B5C");

		// Token: 0x040032B7 RID: 12983
		internal static readonly Guid FixHubPermissionsKillSwitch = new Guid("90C375B7-0A96-4D72-AC47-7869A3AB6891");

		// Token: 0x040032B8 RID: 12984
		private static readonly Guid TryGetSPSiteAndLockStatusKillSwitch = new Guid("582A0145-4EF2-470A-8475-42AF579884C6");

		// Token: 0x040032B9 RID: 12985
		private SPResourcePath m_strServerRelativeUrl;

		// Token: 0x040032BA RID: 12986
		private SPUrlZone m_Zone;

		// Token: 0x040032BB RID: 12987
		private Guid m_gSiteId;

		// Token: 0x040032BC RID: 12988
		private int m_OwnerID;

		// Token: 0x040032BD RID: 12989
		internal long m_DiskQuota = -1L;

		// Token: 0x040032BE RID: 12990
		internal long m_DiskUsed = -1L;

		// Token: 0x040032BF RID: 12991
		internal long m_DiskWarning = -1L;

		// Token: 0x040032C0 RID: 12992
		internal bool m_bQuotaPropertiesInited;

		// Token: 0x040032C1 RID: 12993
		private int m_nSecondaryContactID;

		// Token: 0x040032C2 RID: 12994
		internal bool m_LookupRequiredContext;

		// Token: 0x040032C3 RID: 12995
		internal SPWebApplication m_WebApplication;

		// Token: 0x040032C4 RID: 12996
		internal SPContentDatabase m_ContentDatabase;

		// Token: 0x040032C5 RID: 12997
		internal long m_subSettingsCacheFlags;

		// Token: 0x040032C6 RID: 12998
		internal int m_rootWebTemplateId = -1;

		// Token: 0x040032C7 RID: 12999
		private bool m_bPortalSettingsInited;

		// Token: 0x040032C8 RID: 13000
		private string m_strPortalUrl;

		// Token: 0x040032C9 RID: 13001
		private string m_strPortalName;

		// Token: 0x040032CA RID: 13002
		private DateTime m_dtLastContentChange = DateTime.MinValue;

		// Token: 0x040032CB RID: 13003
		private DateTime m_dtLastSecurityChange = DateTime.MinValue;

		// Token: 0x040032CC RID: 13004
		private bool m_HostHeaderIsSiteName;

		// Token: 0x040032CD RID: 13005
		private string m_AppHostHeaderRedirectDomain;

		// Token: 0x040032CE RID: 13006
		private bool m_ReadOnlyIntent;

		// Token: 0x040032CF RID: 13007
		private bool m_bResourceUsageInited;

		// Token: 0x040032D0 RID: 13008
		private double m_dblCurrentResourceUsage;

		// Token: 0x040032D1 RID: 13009
		private double m_dblAverageResourceUsage;

		// Token: 0x040032D2 RID: 13010
		private double m_dblMaximumAllowedResourceUsage;

		// Token: 0x040032D3 RID: 13011
		private bool m_bIsContextSite;

		// Token: 0x040032D4 RID: 13012
		private Uri m_OriginalUri;

		// Token: 0x040032D5 RID: 13013
		private Uri m_PrimaryUri;

		// Token: 0x040032D6 RID: 13014
		private SPFeatureCollection m_Features;

		// Token: 0x040032D7 RID: 13015
		private SPUserCustomActionCollection m_UserCustomActions;

		// Token: 0x040032D8 RID: 13016
		private SPSiteFeatureDefinitionProvider m_SiteFeatureDefinitionProvider;

		// Token: 0x040032D9 RID: 13017
		private SPUserSolutionCollection m_SiteSolutions;

		// Token: 0x040032DA RID: 13018
		private bool? m_userSolutionActivated = null;

		// Token: 0x040032DB RID: 13019
		private SPAppRuntimeMetadataCollection m_appRuntimeMetadataCollection;

		// Token: 0x040032DC RID: 13020
		private Version m_SchemaVersion;

		// Token: 0x040032DD RID: 13021
		private Dictionary<Guid, Version> m_UpgradeVersionsCache;

		// Token: 0x040032DE RID: 13022
		private SPSite.LifeCycleFlagField m_lifeCycleFlags = SPSite.LifeCycleFlagField.Invalid;

		// Token: 0x040032DF RID: 13023
		private int m_iLifeCycleFlags = -1;

		// Token: 0x040032E0 RID: 13024
		private bool m_bAsAnonymous;

		// Token: 0x040032E1 RID: 13025
		private bool m_bImpersonating;

		// Token: 0x040032E2 RID: 13026
		private bool m_bUpdatedToSystemToken;

		// Token: 0x040032E3 RID: 13027
		private bool m_bInited;

		// Token: 0x040032E4 RID: 13028
		private bool m_bDWInited;

		// Token: 0x040032E5 RID: 13029
		private DateTime m_dtDWCertification;

		// Token: 0x040032E6 RID: 13030
		private short m_nDWNotificationCount;

		// Token: 0x040032E7 RID: 13031
		private bool m_bLifeCyclePropertiesInited;

		// Token: 0x040032E8 RID: 13032
		private bool m_bDenyMaskInited;

		// Token: 0x040032E9 RID: 13033
		private SPBasePermissions m_maskDenyPermissions;

		// Token: 0x040032EA RID: 13034
		private bool m_maskDenyPermissionsGroupIdInited;

		// Token: 0x040032EB RID: 13035
		private string m_maskDenyPermissionsGroupId;

		// Token: 0x040032EC RID: 13036
		private Guid? m_aadPassThroughPolicyId;

		// Token: 0x040032ED RID: 13037
		private SPRequest m_Request;

		// Token: 0x040032EE RID: 13038
		private Guid m_ApplicationId;

		// Token: 0x040032EF RID: 13039
		private SqlSession m_sqlSession;

		// Token: 0x040032F0 RID: 13040
		private Guid m_ContentDatabaseId;

		// Token: 0x040032F1 RID: 13041
		private SPConfigurationDatabase m_ConfigurationDatabase;

		// Token: 0x040032F2 RID: 13042
		private SPSiteSubscription m_Subscription;

		// Token: 0x040032F3 RID: 13043
		private byte[] m_UserToken;

		// Token: 0x040032F4 RID: 13044
		private string m_UserName;

		// Token: 0x040032F5 RID: 13045
		private SPAppPrincipalToken m_appPrincipalToken;

		// Token: 0x040032F6 RID: 13046
		internal bool m_bAdministratorOperationMode;

		// Token: 0x040032F7 RID: 13047
		internal static SPVolatileCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>> s_LookupCache = new SPVolatileCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>>("Site Lookup Cache");

		// Token: 0x040032F8 RID: 13048
		private Hashtable m_dictWebTemplates;

		// Token: 0x040032F9 RID: 13049
		private SPWeakObjectHandleList<SPWeb> m_openedWebs;

		// Token: 0x040032FA RID: 13050
		private bool? m_bIsUserCodeEnabled;

		// Token: 0x040032FB RID: 13051
		private readonly IList<string> allowedInternalPages = new List<string> { "videoembedhost.aspx" }.AsReadOnly();

		// Token: 0x040032FC RID: 13052
		private SPScriptSafeDomainsCollection m_scriptSafeDomains;

		// Token: 0x040032FD RID: 13053
		private SPScriptSafeDomainsCollection m_customizedScriptSafeDomains;

		// Token: 0x040032FE RID: 13054
		private SPScriptSafePagesCollection m_scriptSafePages;

		// Token: 0x040032FF RID: 13055
		private ScriptSafeExternalEmbedding m_scriptSafeExternalEmbedding;

		// Token: 0x04003300 RID: 13056
		private bool m_scriptSafeExternalEmbeddingLoaded;

		// Token: 0x04003301 RID: 13057
		private string m_appSiteDomainPrefix;

		// Token: 0x04003302 RID: 13058
		private string m_subscriptionName;

		// Token: 0x04003303 RID: 13059
		private string m_appSiteDomainId;

		// Token: 0x04003304 RID: 13060
		private bool? m_CanUpgrade;

		// Token: 0x04003305 RID: 13061
		private bool? m_NeedsUpgrade;

		// Token: 0x04003306 RID: 13062
		private SPUpgradeContext m_UpgradeContext;

		// Token: 0x04003307 RID: 13063
		private bool m_bCheckImpersonationState = true;

		// Token: 0x04003308 RID: 13064
		private static string strMixedImpersonationState = "SPSite should not be used with mixed impersonation state. If you do want to cache an SPSite created within RunWithElevatedPrivileges, call SPSite.BypassImpersonationStateCheck";

		// Token: 0x04003309 RID: 13065
		private bool m_bImpersonatingSelfAtCreation;

		// Token: 0x0400330A RID: 13066
		private bool m_bSiteInProxyCreatedAsAnotherUser;

		// Token: 0x0400330B RID: 13067
		private bool m_AllowRenameIgnoreLockState;

		// Token: 0x0400330C RID: 13068
		private SPAudit m_Audit;

		// Token: 0x0400330D RID: 13069
		internal static readonly Guid useDefaultDomainNoscriptKillSwitch = new Guid("{26D0839B-9448-41F3-A759-EFDD8C07A4FE}");

		// Token: 0x0400330E RID: 13070
		private SPWebCollection m_AllWebs;

		// Token: 0x0400330F RID: 13071
		internal static readonly Guid ensureValidUrlKillSwitch = new Guid("{FA8FDFFA-AE19-4A16-B9A3-F026BD23508F}");

		// Token: 0x04003310 RID: 13072
		private static Guid s_gKillAllowNonEmptySiteSubIdFixup = new Guid("fd3cdc0d-eea3-4c5c-b26c-17ce93b6705d");

		// Token: 0x04003311 RID: 13073
		private static DateTime s_DefaultUpgradeScheduledDate = (DateTime)SqlDateTime.MinValue;

		// Token: 0x04003312 RID: 13074
		private static int? c_buildVersion;

		// Token: 0x04003313 RID: 13075
		private bool m_upgradeInfoFetched;

		// Token: 0x04003314 RID: 13076
		private SPSiteUpgradeSessionInfo m_upgradeSession;

		// Token: 0x04003315 RID: 13077
		private bool m_IsEvalSite;

		// Token: 0x04003316 RID: 13078
		private Guid m_sourceSiteId = Guid.Empty;

		// Token: 0x04003317 RID: 13079
		private Guid m_evalSiteId = Guid.Empty;

		// Token: 0x04003318 RID: 13080
		private DateTime m_expirationDate = DateTime.MaxValue;

		// Token: 0x04003319 RID: 13081
		private DateTime m_upgradeReminderDate = DateTime.MaxValue;

		// Token: 0x0400331A RID: 13082
		private static readonly Guid OpenInClientFeatureGuid = new Guid("8A4B8DE2-6FD8-41e9-923C-C7C3C00F8295");

		// Token: 0x0400331B RID: 13083
		private bool m_bMemberScopeRulesManagerInited;

		// Token: 0x0400331C RID: 13084
		private SPMemberScopeRulesManager m_MemberScopeRulesManager;

		// Token: 0x0400331D RID: 13085
		private bool m_bMemberScopeRuleInited;

		// Token: 0x0400331E RID: 13086
		private SPMemberScopeRule m_MemberScopeRule;

		// Token: 0x0400331F RID: 13087
		private bool m_bSiteMasterIdInited;

		// Token: 0x04003320 RID: 13088
		private Guid? m_siteMasterId;

		// Token: 0x04003321 RID: 13089
		private bool? m_bSiteMaster;

		// Token: 0x04003322 RID: 13090
		private SPSite.BitField m_bitField = (SPSite.BitField)4294967295U;

		// Token: 0x04003323 RID: 13091
		private SPSite.SiteFlags2Field m_siteFlags2 = SPSite.SiteFlags2Field.Invalid;

		// Token: 0x04003324 RID: 13092
		private SPQuota m_Quota;

		// Token: 0x04003325 RID: 13093
		private SPSite.UsageInfo ui;

		// Token: 0x04003326 RID: 13094
		private bool m_groupIdInited;

		// Token: 0x04003327 RID: 13095
		private Guid m_groupId;

		// Token: 0x04003328 RID: 13096
		private bool m_siteClassificationInited;

		// Token: 0x04003329 RID: 13097
		private string m_siteClassification;

		// Token: 0x0400332A RID: 13098
		private string m_strComplianceAttribute;

		// Token: 0x0400332B RID: 13099
		private Guid m_departmentId;

		// Token: 0x0400332C RID: 13100
		private bool m_departmentIdInited;

		// Token: 0x0400332D RID: 13101
		private bool? m_bIsSiteKeyEnabled;

		// Token: 0x0400332E RID: 13102
		private SPSite.SPSharingProperties m_sharingProperties;

		// Token: 0x0400332F RID: 13103
		private bool m_rootWebCreated;

		// Token: 0x04003330 RID: 13104
		internal SPWeb m_rootWeb;

		// Token: 0x04003331 RID: 13105
		private string lockIssue = "[uninitialized]";

		// Token: 0x04003332 RID: 13106
		private static readonly Guid s_guidAddWorkItemUnique = new Guid("2c47f5f6-7283-47e0-8c46-4c9c94737d9f");

		// Token: 0x04003333 RID: 13107
		private static readonly Guid UseUniquePayloadIdKillSwitch = new Guid("af944278-057b-40d8-91e9-17ea74d14d7c");

		// Token: 0x04003334 RID: 13108
		private Func<string, string> BoolPolicyDecorator;

		// Token: 0x04003335 RID: 13109
		private SPEventReceiverDefinitionCollection m_eventReceivers;

		// Token: 0x04003336 RID: 13110
		private HashSet<SPFeatureDefinition> m_FeaturePackFeatureDefinitions;

		// Token: 0x04003337 RID: 13111
		private bool m_FeaturePackFeatureDefinitionsInitialized;

		// Token: 0x04003338 RID: 13112
		private object m_FeaturePackFeatureDefinitionsLock;

		// Token: 0x04003339 RID: 13113
		private bool m_bIsAppWebRequest;

		// Token: 0x0400333A RID: 13114
		private static readonly string RespectOrgSettingStr = "RespectOrgSetting";

		// Token: 0x0400333B RID: 13115
		private static readonly Guid HubSiteFeatureId = new Guid("B6B7E8B4-0207-4104-A0A9-606C826E5645");

		// Token: 0x0400333C RID: 13116
		private static readonly Guid UseACPForStatusBarProperties = new Guid("177A101E-48AE-4B02-AC20-58C1436640CD");

		// Token: 0x020007F3 RID: 2035
		private class SPWebCollectionProvider : SPWebCollection.ISPWebCollectionProvider
		{
			// Token: 0x06005489 RID: 21641 RVA: 0x0028EBE8 File Offset: 0x0028CDE8
			internal SPWebCollectionProvider(SPSite site)
			{
				this.m_Site = site;
			}

			// Token: 0x170017AE RID: 6062
			// (get) Token: 0x0600548A RID: 21642 RVA: 0x0028EBF7 File Offset: 0x0028CDF7
			public Guid SiteId
			{
				get
				{
					return this.m_Site.ID;
				}
			}

			// Token: 0x170017AF RID: 6063
			// (get) Token: 0x0600548B RID: 21643 RVA: 0x0028EC04 File Offset: 0x0028CE04
			public uint DefaultLanguage
			{
				get
				{
					return this.m_Site.RootWeb.Language;
				}
			}

			// Token: 0x170017B0 RID: 6064
			// (get) Token: 0x0600548C RID: 21644 RVA: 0x0028EC16 File Offset: 0x0028CE16
			public string DefaultWebTemplate
			{
				get
				{
					return this.m_Site.RootWeb.WebTemplate;
				}
			}

			// Token: 0x0600548D RID: 21645 RVA: 0x0028EC28 File Offset: 0x0028CE28
			public void GetWebsData(out string[] strNames, out string[] strServiceRelUrls, out Guid[] guidWebIds, out int[] nLanguages, out string[] strTitles, out string[] strDescriptions, out string[] strCreationTimes, out string[] strModifiedTimes, out string[] strUserModifiedTimes, out bool[] bUserIsWebAdmins, out int[] nWebTemplates, out short[] nProvisionConfigs, out short[] nMeetingCounts, out int[] nUIVersions, out int[] nFlags, out string[] strMasterUrls, out string[] strCustomMasterUrls, out Guid[] guidAppInstanceIds)
			{
				object obj;
				object obj2;
				object obj3;
				object obj4;
				object obj5;
				object obj6;
				object obj7;
				object obj8;
				object obj9;
				object obj10;
				object obj11;
				object obj12;
				this.m_Site.Request.GetAllWebsOfSite(this.m_Site.Url, out obj, out obj2, out obj3, out obj4, out obj5, out obj6, out obj7, out obj8, out obj9, out obj10, out obj11, out obj12);
				string[] array = (string[])obj;
				string[] array2 = (string[])obj3;
				strNames = new string[array.Length];
				strServiceRelUrls = new string[array.Length];
				guidWebIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(obj2);
				nLanguages = (int[])obj4;
				strTitles = (string[])obj5;
				nUIVersions = Array.ConvertAll<short, int>((short[])obj6, new Converter<short, int>(Convert.ToInt32));
				nFlags = (int[])obj7;
				strMasterUrls = (string[])obj10;
				strCustomMasterUrls = (string[])obj11;
				strDescriptions = null;
				strCreationTimes = null;
				strModifiedTimes = null;
				strUserModifiedTimes = null;
				bUserIsWebAdmins = null;
				nWebTemplates = (int[])obj8;
				nProvisionConfigs = (short[])obj9;
				nMeetingCounts = null;
				for (int i = 0; i < array.Length; i++)
				{
					strServiceRelUrls[i] = Microsoft.SharePoint.Utilities.SPUtility.ConvertToServiceRelUrl(array[i], this.m_Site.ServerRelativeUrl);
					strNames[i] = Microsoft.SharePoint.Utilities.SPUtility.ConvertToServiceRelUrl(array[i], array2[i]);
				}
				guidAppInstanceIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(obj12);
			}

			// Token: 0x0600548E RID: 21646 RVA: 0x0028ED5C File Offset: 0x0028CF5C
			public string GetSubWebTemplateName(int templateID, uint language)
			{
				string text = null;
				if (!string.IsNullOrWhiteSpace(this.m_Site.Url))
				{
					text = this.m_Site.Request.WebTemplateNameFromWebTemplateID(this.m_Site.Url, templateID, language);
				}
				return text;
			}

			// Token: 0x170017B1 RID: 6065
			// (get) Token: 0x0600548F RID: 21647 RVA: 0x0028ED9C File Offset: 0x0028CF9C
			public string ParentServerRelativeUrl
			{
				get
				{
					return this.m_Site.ServerRelativeUrl;
				}
			}

			// Token: 0x06005490 RID: 21648 RVA: 0x0028EDA9 File Offset: 0x0028CFA9
			public SPWeb OpenWeb(string name)
			{
				return this.m_Site.OpenWeb(name);
			}

			// Token: 0x06005491 RID: 21649 RVA: 0x0028EDB8 File Offset: 0x0028CFB8
			public SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere)
			{
				return this.m_Site.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, bCreateUniqueSubweb, bConvertIfThere, Guid.Empty, Guid.Empty, true, Guid.Empty, null);
			}

			// Token: 0x06005492 RID: 21650 RVA: 0x0028EDEC File Offset: 0x0028CFEC
			public SPWeb CreateWeb(string strWebUrl)
			{
				return this.m_Site.CreateWeb(strWebUrl);
			}

			// Token: 0x06005493 RID: 21651 RVA: 0x0028EDFC File Offset: 0x0028CFFC
			public SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid appInstanceId)
			{
				return this.m_Site.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, bCreateUniqueSubweb, bConvertIfThere, Guid.Empty, Guid.Empty, true, appInstanceId, null);
			}

			// Token: 0x04003359 RID: 13145
			private SPSite m_Site;
		}

		// Token: 0x020007F4 RID: 2036
		private class SPSharingProperties
		{
			// Token: 0x06005494 RID: 21652 RVA: 0x0028EE2D File Offset: 0x0028D02D
			public SPSharingProperties()
			{
				this.DefaultLinkType = SharingLinkKind.Uninitialized;
				this.DefaultLinkPermission = Microsoft.SharePoint.Sharing.Role.None;
			}

			// Token: 0x170017B2 RID: 6066
			// (get) Token: 0x06005495 RID: 21653 RVA: 0x0028EE43 File Offset: 0x0028D043
			// (set) Token: 0x06005496 RID: 21654 RVA: 0x0028EE4B File Offset: 0x0028D04B
			public SharingLinkKind DefaultLinkType { get; set; }

			// Token: 0x170017B3 RID: 6067
			// (get) Token: 0x06005497 RID: 21655 RVA: 0x0028EE54 File Offset: 0x0028D054
			// (set) Token: 0x06005498 RID: 21656 RVA: 0x0028EE5C File Offset: 0x0028D05C
			public Microsoft.SharePoint.Sharing.Role DefaultLinkPermission { get; set; }

			// Token: 0x06005499 RID: 21657 RVA: 0x0028EE68 File Offset: 0x0028D068
			public void DeserializeFromString(string data)
			{
				if (string.IsNullOrEmpty(data))
				{
					return;
				}
				SPSite.SPSharingProperties spsharingProperties = null;
				try
				{
					spsharingProperties = JsonConvert.DeserializeObject<SPSite.SPSharingProperties>(data, SPSite.SPSharingProperties.JsonSettings);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36775814U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingProperties::DeserializeFromString(): Failed to deserialize sharing properties from JSON string, {0}. Exception: {1}", new object[] { data, ex });
				}
				if (spsharingProperties != null)
				{
					this.DefaultLinkType = spsharingProperties.DefaultLinkType;
					this.DefaultLinkPermission = spsharingProperties.DefaultLinkPermission;
				}
			}

			// Token: 0x0600549A RID: 21658 RVA: 0x0028EEE4 File Offset: 0x0028D0E4
			public string SerializeToString()
			{
				return JsonConvert.SerializeObject(this);
			}

			// Token: 0x0400335A RID: 13146
			private static JsonSerializerSettings JsonSettings = new JsonSerializerSettings
			{
				NullValueHandling = NullValueHandling.Ignore,
				MissingMemberHandling = MissingMemberHandling.Ignore
			};
		}

		// Token: 0x020007F5 RID: 2037
		internal enum BackupPropertyFlags : byte
		{
			// Token: 0x0400335E RID: 13150
			ADMode = 1,
			// Token: 0x0400335F RID: 13151
			WriteLock,
			// Token: 0x04003360 RID: 13152
			ReadOnlyMode = 4,
			// Token: 0x04003361 RID: 13153
			KeepABSId = 8
		}

		// Token: 0x020007F6 RID: 2038
		[ClientCallableType]
		public enum SandboxedCodeActivationCapabilities
		{
			// Token: 0x04003363 RID: 13155
			Check = 1,
			// Token: 0x04003364 RID: 13156
			Disabled,
			// Token: 0x04003365 RID: 13157
			Enabled
		}

		// Token: 0x020007F7 RID: 2039
		[Flags]
		internal enum BitField : uint
		{
			// Token: 0x04003367 RID: 13159
			writeLock = 1U,
			// Token: 0x04003368 RID: 13160
			readLock = 2U,
			// Token: 0x04003369 RID: 13161
			otherLock = 4U,
			// Token: 0x0400336A RID: 13162
			diskLock = 8U,
			// Token: 0x0400336B RID: 13163
			bandwidthLock = 16U,
			// Token: 0x0400336C RID: 13164
			nonpaymentLock = 32U,
			// Token: 0x0400336D RID: 13165
			violationLock = 64U,
			// Token: 0x0400336E RID: 13166
			diskLockMsgSent = 128U,
			// Token: 0x0400336F RID: 13167
			bandwidthLockMsgSent = 256U,
			// Token: 0x04003370 RID: 13168
			userLockMsgSent = 512U,
			// Token: 0x04003371 RID: 13169
			diskWarningSent = 1024U,
			// Token: 0x04003372 RID: 13170
			bandwidthWarningSent = 2048U,
			// Token: 0x04003373 RID: 13171
			recycleBinDisabled = 4096U,
			// Token: 0x04003374 RID: 13172
			syndicationDisabled = 8192U,
			// Token: 0x04003375 RID: 13173
			emailDisabled = 16384U,
			// Token: 0x04003376 RID: 13174
			mayHaveSiteAlerts = 32768U,
			// Token: 0x04003377 RID: 13175
			trimAuditLog = 65536U,
			// Token: 0x04003378 RID: 13176
			readOnlyLock = 131072U,
			// Token: 0x04003379 RID: 13177
			prescanned = 262144U,
			// Token: 0x0400337A RID: 13178
			userAccountRestriction = 524288U,
			// Token: 0x0400337B RID: 13179
			userSolutionActivated = 1048576U,
			// Token: 0x0400337C RID: 13180
			resourceWarnSent = 2097152U,
			// Token: 0x0400337D RID: 13181
			resourceMaxSent = 4194304U,
			// Token: 0x0400337E RID: 13182
			resourceMaxLock = 8388608U,
			// Token: 0x0400337F RID: 13183
			hasSiteScopedUserCustomActions = 16777216U,
			// Token: 0x04003380 RID: 13184
			uiVersionConfigurationEnabled = 33554432U,
			// Token: 0x04003381 RID: 13185
			shareByLinkEnabled = 67108864U,
			// Token: 0x04003382 RID: 13186
			tenantAdministrationSite = 134217728U,
			// Token: 0x04003383 RID: 13187
			userDefinedWorkflowsDisabled = 268435456U,
			// Token: 0x04003384 RID: 13188
			httpsHostHeaderSiteUrlScheme = 536870912U,
			// Token: 0x04003385 RID: 13189
			clientObjectModelBypassUseRemoteAPIsPermission = 1073741824U,
			// Token: 0x04003386 RID: 13190
			shareByEmailEnabled = 2147483648U,
			// Token: 0x04003387 RID: 13191
			Invalid = 4294967295U
		}

		// Token: 0x020007F8 RID: 2040
		[Flags]
		internal enum LifeCycleFlagField
		{
			// Token: 0x04003389 RID: 13193
			InheritAllowUpgradeSetting = 1,
			// Token: 0x0400338A RID: 13194
			AllowUpgrade = 2,
			// Token: 0x0400338B RID: 13195
			Upgrading = 4,
			// Token: 0x0400338C RID: 13196
			NotInheritAllowEvalSite = 8,
			// Token: 0x0400338D RID: 13197
			AllowEvalSite = 16,
			// Token: 0x0400338E RID: 13198
			MaintenanceMode = 32,
			// Token: 0x0400338F RID: 13199
			Archived = 64,
			// Token: 0x04003390 RID: 13200
			DatabaseReadOnly = 128,
			// Token: 0x04003391 RID: 13201
			HideSystemStatusBar = 256,
			// Token: 0x04003392 RID: 13202
			SiteReadOnlyLock = 512,
			// Token: 0x04003393 RID: 13203
			NeedsB2BUpgrade = 1024,
			// Token: 0x04003394 RID: 13204
			QueuedForFeatureUpgrade = 2048,
			// Token: 0x04003395 RID: 13205
			UpgradeScheduled = 4096,
			// Token: 0x04003396 RID: 13206
			MoveStateMask = 24576,
			// Token: 0x04003397 RID: 13207
			QueyedForUpgradeBuildVersion = -65536,
			// Token: 0x04003398 RID: 13208
			Invalid = -1
		}

		// Token: 0x020007F9 RID: 2041
		[Flags]
		internal enum SiteFlags2Field : long
		{
			// Token: 0x0400339A RID: 13210
			MemberScopeRuleApplied = 1L,
			// Token: 0x0400339B RID: 13211
			AllowGuestUserSignIn = 2L,
			// Token: 0x0400339C RID: 13212
			AsyncFeatureActivationPending = 4L,
			// Token: 0x0400339D RID: 13213
			ThicketSupportDisabled = 8L,
			// Token: 0x0400339E RID: 13214
			RestrictedDomainEnabled = 32L,
			// Token: 0x0400339F RID: 13215
			RestrictToRegionMask = 192L,
			// Token: 0x040033A0 RID: 13216
			PrivateGroupSet = 256L,
			// Token: 0x040033A1 RID: 13217
			PrivateGroup = 512L,
			// Token: 0x040033A2 RID: 13218
			DisableAppViews = 1024L,
			// Token: 0x040033A3 RID: 13219
			DisableFlows = 2048L,
			// Token: 0x040033A4 RID: 13220
			ContentTypesAndFieldActivationPending = 4096L,
			// Token: 0x040033A5 RID: 13221
			ShowPeoplePickerSuggestionsForGuestUsers = 8192L,
			// Token: 0x040033A6 RID: 13222
			BlockDownloadOfViewableFilesOnUnmanagedDevices = 16384L,
			// Token: 0x040033A7 RID: 13223
			BlockDownloadOfAllFilesOnUnmanagedDevices = 32768L,
			// Token: 0x040033A8 RID: 13224
			CommentsOnSitePagesDisabled = 65536L,
			// Token: 0x040033A9 RID: 13225
			HighWriteVolume = 131072L,
			// Token: 0x040033AA RID: 13226
			RequireMFA = 262144L,
			// Token: 0x040033AB RID: 13227
			ViewOnlyForBlockDownloadPolicy = 524288L,
			// Token: 0x040033AC RID: 13228
			BlockAccessFromUnmanagedDevices = 1048576L,
			// Token: 0x040033AD RID: 13229
			SocialBarOnSitePagesDisabled = 2097152L,
			// Token: 0x040033AE RID: 13230
			BlockClientSidePreviewersOnUnmanagedDevices = 4194304L,
			// Token: 0x040033AF RID: 13231
			Invalid = -1L
		}

		// Token: 0x020007FA RID: 2042
		public struct UsageInfo
		{
			// Token: 0x040033B0 RID: 13232
			public long Storage;

			// Token: 0x040033B1 RID: 13233
			public long Bandwidth;

			// Token: 0x040033B2 RID: 13234
			public long Visits;

			// Token: 0x040033B3 RID: 13235
			public long Hits;

			// Token: 0x040033B4 RID: 13236
			public long DiscussionStorage;
		}

		// Token: 0x020007FB RID: 2043
		public enum StorageManagementInformationType : uint
		{
			// Token: 0x040033B6 RID: 13238
			List = 1U,
			// Token: 0x040033B7 RID: 13239
			DocumentLibrary,
			// Token: 0x040033B8 RID: 13240
			Document
		}

		// Token: 0x020007FC RID: 2044
		public enum StorageManagementSortedOn : uint
		{
			// Token: 0x040033BA RID: 13242
			Size,
			// Token: 0x040033BB RID: 13243
			Date
		}

		// Token: 0x020007FD RID: 2045
		public enum StorageManagementSortOrder : uint
		{
			// Token: 0x040033BD RID: 13245
			Increasing = 16U,
			// Token: 0x040033BE RID: 13246
			Decreasing
		}

		// Token: 0x020007FE RID: 2046
		private enum StorageManagementListColumns
		{
			// Token: 0x040033C0 RID: 13248
			Size,
			// Token: 0x040033C1 RID: 13249
			ListGuid,
			// Token: 0x040033C2 RID: 13250
			WebGuid,
			// Token: 0x040033C3 RID: 13251
			ModifiedDate,
			// Token: 0x040033C4 RID: 13252
			TemplateId,
			// Token: 0x040033C5 RID: 13253
			Directory,
			// Token: 0x040033C6 RID: 13254
			LeafName,
			// Token: 0x040033C7 RID: 13255
			IconUrl,
			// Token: 0x040033C8 RID: 13256
			Title,
			// Token: 0x040033C9 RID: 13257
			ItemCount,
			// Token: 0x040033CA RID: 13258
			WebTemplate,
			// Token: 0x040033CB RID: 13259
			Language,
			// Token: 0x040033CC RID: 13260
			WebUrl
		}

		// Token: 0x020007FF RID: 2047
		private enum StorageManagementDocColumns
		{
			// Token: 0x040033CE RID: 13262
			TotalSize,
			// Token: 0x040033CF RID: 13263
			ModifiedDate,
			// Token: 0x040033D0 RID: 13264
			DocumentGuid,
			// Token: 0x040033D1 RID: 13265
			Directory,
			// Token: 0x040033D2 RID: 13266
			LeafName,
			// Token: 0x040033D3 RID: 13267
			Size,
			// Token: 0x040033D4 RID: 13268
			SetupPath,
			// Token: 0x040033D5 RID: 13269
			SizeOfWebParts,
			// Token: 0x040033D6 RID: 13270
			SizeOfVersions,
			// Token: 0x040033D7 RID: 13271
			RowId,
			// Token: 0x040033D8 RID: 13272
			WebGuid,
			// Token: 0x040033D9 RID: 13273
			ListGuid,
			// Token: 0x040033DA RID: 13274
			WebUrl,
			// Token: 0x040033DB RID: 13275
			WebLocale,
			// Token: 0x040033DC RID: 13276
			SizeOfType1WebParts
		}

		// Token: 0x02000800 RID: 2048
		private enum ListType
		{
			// Token: 0x040033DE RID: 13278
			List = 1,
			// Token: 0x040033DF RID: 13279
			DocumentLibrary
		}

		// Token: 0x02000801 RID: 2049
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal enum StorageMetricsOrderByColumn
		{
			// Token: 0x040033E1 RID: 13281
			Min,
			// Token: 0x040033E2 RID: 13282
			TotalSize = 0,
			// Token: 0x040033E3 RID: 13283
			LastModified,
			// Token: 0x040033E4 RID: 13284
			Max
		}

		// Token: 0x02000802 RID: 2050
		internal class ScopeInfo
		{
			// Token: 0x040033E5 RID: 13285
			public Guid WebId;

			// Token: 0x040033E6 RID: 13286
			public Guid? ListId;
		}

		// Token: 0x02000803 RID: 2051
		private class GroupInfo
		{
			// Token: 0x040033E7 RID: 13287
			public int ID;

			// Token: 0x040033E8 RID: 13288
			public string Name;

			// Token: 0x040033E9 RID: 13289
			public string Description;

			// Token: 0x040033EA RID: 13290
			public int OwnerId;

			// Token: 0x040033EB RID: 13291
			public bool OwnerIsUser;

			// Token: 0x040033EC RID: 13292
			public bool Processed;
		}

		// Token: 0x02000804 RID: 2052
		private class GroupProcessingState
		{
			// Token: 0x0600549E RID: 21662 RVA: 0x0028EF23 File Offset: 0x0028D123
			public GroupProcessingState(SPGroupInfo gi)
			{
				this.GroupInfo = gi;
			}

			// Token: 0x170017B4 RID: 6068
			// (get) Token: 0x0600549F RID: 21663 RVA: 0x0028EF32 File Offset: 0x0028D132
			// (set) Token: 0x060054A0 RID: 21664 RVA: 0x0028EF3A File Offset: 0x0028D13A
			public SPGroupInfo GroupInfo { get; set; }

			// Token: 0x170017B5 RID: 6069
			// (get) Token: 0x060054A1 RID: 21665 RVA: 0x0028EF43 File Offset: 0x0028D143
			// (set) Token: 0x060054A2 RID: 21666 RVA: 0x0028EF4B File Offset: 0x0028D14B
			public bool Processed { get; set; }
		}

		// Token: 0x02000805 RID: 2053
		private class SiteRenameInfo
		{
			// Token: 0x170017B6 RID: 6070
			// (get) Token: 0x060054A3 RID: 21667 RVA: 0x0028EF54 File Offset: 0x0028D154
			// (set) Token: 0x060054A4 RID: 21668 RVA: 0x0028EF5C File Offset: 0x0028D15C
			public Guid SiteId { get; set; }

			// Token: 0x170017B7 RID: 6071
			// (get) Token: 0x060054A5 RID: 21669 RVA: 0x0028EF65 File Offset: 0x0028D165
			// (set) Token: 0x060054A6 RID: 21670 RVA: 0x0028EF6D File Offset: 0x0028D16D
			public Uri CurrentUri { get; set; }

			// Token: 0x170017B8 RID: 6072
			// (get) Token: 0x060054A7 RID: 21671 RVA: 0x0028EF76 File Offset: 0x0028D176
			// (set) Token: 0x060054A8 RID: 21672 RVA: 0x0028EF7E File Offset: 0x0028D17E
			public Uri NewUri { get; set; }
		}

		// Token: 0x02000806 RID: 2054
		private class SiteUrlInfo
		{
			// Token: 0x170017B9 RID: 6073
			// (get) Token: 0x060054AA RID: 21674 RVA: 0x0028EF8F File Offset: 0x0028D18F
			// (set) Token: 0x060054AB RID: 21675 RVA: 0x0028EF97 File Offset: 0x0028D197
			public string PathAndQuery { get; set; }

			// Token: 0x170017BA RID: 6074
			// (get) Token: 0x060054AC RID: 21676 RVA: 0x0028EFA0 File Offset: 0x0028D1A0
			// (set) Token: 0x060054AD RID: 21677 RVA: 0x0028EFA8 File Offset: 0x0028D1A8
			public string AppSiteDomainId { get; set; }
		}

		// Token: 0x02000807 RID: 2055
		public class WebVisualReport
		{
			// Token: 0x060054AF RID: 21679 RVA: 0x0028EFB9 File Offset: 0x0028D1B9
			internal WebVisualReport(string sitePath, string webPath, int uiVersion, bool uiVersionConfigurationEnabled, string masterUrl, string customMasterUrl)
			{
				this.SitePath = sitePath;
				this.WebPath = webPath;
				this.UIVersion = uiVersion;
				this.UIVersionConfigurationEnabled = uiVersionConfigurationEnabled;
				this.MasterUrl = masterUrl;
				this.CustomMasterUrl = customMasterUrl;
			}

			// Token: 0x170017BB RID: 6075
			// (get) Token: 0x060054B0 RID: 21680 RVA: 0x0028EFEE File Offset: 0x0028D1EE
			// (set) Token: 0x060054B1 RID: 21681 RVA: 0x0028EFF6 File Offset: 0x0028D1F6
			public string SitePath { get; private set; }

			// Token: 0x170017BC RID: 6076
			// (get) Token: 0x060054B2 RID: 21682 RVA: 0x0028EFFF File Offset: 0x0028D1FF
			// (set) Token: 0x060054B3 RID: 21683 RVA: 0x0028F007 File Offset: 0x0028D207
			public string WebPath { get; private set; }

			// Token: 0x170017BD RID: 6077
			// (get) Token: 0x060054B4 RID: 21684 RVA: 0x0028F010 File Offset: 0x0028D210
			// (set) Token: 0x060054B5 RID: 21685 RVA: 0x0028F018 File Offset: 0x0028D218
			public int UIVersion { get; private set; }

			// Token: 0x170017BE RID: 6078
			// (get) Token: 0x060054B6 RID: 21686 RVA: 0x0028F021 File Offset: 0x0028D221
			// (set) Token: 0x060054B7 RID: 21687 RVA: 0x0028F029 File Offset: 0x0028D229
			public bool UIVersionConfigurationEnabled { get; private set; }

			// Token: 0x170017BF RID: 6079
			// (get) Token: 0x060054B8 RID: 21688 RVA: 0x0028F032 File Offset: 0x0028D232
			// (set) Token: 0x060054B9 RID: 21689 RVA: 0x0028F03A File Offset: 0x0028D23A
			public string MasterUrl { get; private set; }

			// Token: 0x170017C0 RID: 6080
			// (get) Token: 0x060054BA RID: 21690 RVA: 0x0028F043 File Offset: 0x0028D243
			// (set) Token: 0x060054BB RID: 21691 RVA: 0x0028F04B File Offset: 0x0028D24B
			public string CustomMasterUrl { get; private set; }
		}

		// Token: 0x02000808 RID: 2056
		[ClientCallableType(Name = "MigrationJobState")]
		[SubsetCallableType]
		public enum SPMigrationJobState
		{
			// Token: 0x040033FB RID: 13307
			None,
			// Token: 0x040033FC RID: 13308
			Queued = 2,
			// Token: 0x040033FD RID: 13309
			Processing = 4
		}
	}
}
