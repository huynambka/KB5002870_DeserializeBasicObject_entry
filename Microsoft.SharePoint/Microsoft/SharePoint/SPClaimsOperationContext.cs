using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint
{
	// Token: 0x020012E9 RID: 4841
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPClaimsOperationContext
	{
		// Token: 0x0600BF4F RID: 48975 RVA: 0x004D40A8 File Offset: 0x004D22A8
		private SPClaimsOperationContext()
		{
		}

		// Token: 0x0600BF50 RID: 48976 RVA: 0x004D40B0 File Offset: 0x004D22B0
		private SPClaimsOperationContext(SPSite site)
		{
			if (site == null)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446851U), TraceSeverity.Unexpected, "The site is null.", new object[0]);
				throw new ArgumentNullException("site");
			}
			this.m_WebApplicationId = site.WebApplication.Id;
			this.m_SiteId = site.ID;
			this.m_UrlZone = new SPUrlZone?(site.Zone);
			this.m_ContextUri = site.PrimaryUri;
			if (site.SiteSubscription != null)
			{
				this.m_Source = SPClaimsOperationSource.SiteWithSiteSubscription;
				this.m_SiteSubscriptionId = new Guid?(site.SiteSubscription.Id);
				return;
			}
			this.m_Source = SPClaimsOperationSource.SiteWithoutSiteSubscription;
			this.m_SiteSubscriptionId = null;
		}

		// Token: 0x0600BF51 RID: 48977 RVA: 0x004D4168 File Offset: 0x004D2368
		private SPClaimsOperationContext(SPWebApplication webApplication, SPUrlZone urlZone)
		{
			if (null == webApplication)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446852U), TraceSeverity.Unexpected, "The webApplication is null.", new object[0]);
				throw new ArgumentNullException("webApplication");
			}
			this.m_WebApplicationId = webApplication.Id;
			this.m_SiteId = Guid.Empty;
			this.m_UrlZone = new SPUrlZone?(urlZone);
			this.m_Source = SPClaimsOperationSource.WebApplication;
			this.m_SiteSubscriptionId = null;
		}

		// Token: 0x0600BF52 RID: 48978 RVA: 0x004D41E4 File Offset: 0x004D23E4
		private SPClaimsOperationContext(SPWebApplication webApplication, SPUrlZone urlZone, ISPSiteLookupInfo hostHeaderSiteInfo)
		{
			if (null == webApplication)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446853U), TraceSeverity.Unexpected, "The webApplication is null.", new object[0]);
				throw new ArgumentNullException("webApplication");
			}
			if (hostHeaderSiteInfo == null)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446854U), TraceSeverity.Unexpected, "The hostHeaderSiteInfo is null.", new object[0]);
				throw new ArgumentNullException("hostHeaderSiteInfo");
			}
			this.m_WebApplicationId = webApplication.Id;
			this.m_UrlZone = new SPUrlZone?(urlZone);
			this.m_SiteId = hostHeaderSiteInfo.SiteId;
			this.m_Source = SPClaimsOperationSource.SiteWithSiteSubscription;
			this.m_SiteSubscriptionId = new Guid?(hostHeaderSiteInfo.SiteSubscriptionId);
		}

		// Token: 0x0600BF53 RID: 48979 RVA: 0x004D4290 File Offset: 0x004D2490
		private SPClaimsOperationContext(Guid webApplicationId, SPUrlZone urlZone)
		{
			if (Guid.Empty == webApplicationId)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446855U), TraceSeverity.Unexpected, "The webApplicationId is null.", new object[0]);
				throw new ArgumentOutOfRangeException("webApplicationId");
			}
			this.m_WebApplicationId = webApplicationId;
			this.m_UrlZone = new SPUrlZone?(urlZone);
			this.m_SiteId = Guid.Empty;
			this.m_Source = SPClaimsOperationSource.WebApplication;
			this.m_SiteSubscriptionId = null;
		}

		// Token: 0x0600BF54 RID: 48980 RVA: 0x004D4308 File Offset: 0x004D2508
		private SPClaimsOperationContext(SPSiteSubscription siteSubscription)
		{
			this.m_WebApplicationId = Guid.Empty;
			this.m_UrlZone = null;
			this.m_SiteId = Guid.Empty;
			this.m_Source = SPClaimsOperationSource.SiteSubscription;
			this.m_SiteSubscriptionId = (this.m_SiteSubscriptionId = new Guid?(siteSubscription.Id));
		}

		// Token: 0x0600BF55 RID: 48981 RVA: 0x004D4363 File Offset: 0x004D2563
		private SPClaimsOperationContext(Guid siteSubscriptionId)
		{
			this.m_WebApplicationId = Guid.Empty;
			this.m_UrlZone = null;
			this.m_SiteId = Guid.Empty;
			this.m_Source = SPClaimsOperationSource.SiteSubscription;
			this.m_SiteSubscriptionId = new Guid?(siteSubscriptionId);
		}

		// Token: 0x1700397C RID: 14716
		// (get) Token: 0x0600BF56 RID: 48982 RVA: 0x004D43A0 File Offset: 0x004D25A0
		public static SPClaimsOperationContext Current
		{
			get
			{
				SPClaimsOperationContext spclaimsOperationContext = null;
				SPClaimsOperationContextScope spclaimsOperationContextScope = SPClaimsOperationContextScope.Current;
				if (spclaimsOperationContextScope != null)
				{
					spclaimsOperationContext = spclaimsOperationContextScope.Context;
				}
				return spclaimsOperationContext;
			}
		}

		// Token: 0x1700397D RID: 14717
		// (get) Token: 0x0600BF57 RID: 48983 RVA: 0x004D4440 File Offset: 0x004D2640
		public Uri Uri
		{
			get
			{
				Uri result = null;
				if (null != this.m_ContextUri)
				{
					result = this.m_ContextUri;
				}
				else if (Guid.Empty != this.m_SiteId)
				{
					SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446917U), TraceSeverity.Unexpected, "Somehow got into a sate where the site id is present but the context uri is not. SiteId: '{0}'.", new object[] { this.m_SiteId });
					try
					{
						SPClaimsOperationContext.RunWithElevatedPrivilegesInSandbox(delegate
						{
							using (SPSite spsite = new SPSite(this.m_SiteId, this.m_UrlZone.Value, SPUserToken.SystemAccount))
							{
								this.m_ContextUri = new Uri(spsite.Url);
								result = this.m_ContextUri;
							}
						});
					}
					catch (Exception ex)
					{
						SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446918U), TraceSeverity.Unexpected, "Trying to get SPSite failed with exception. SiteId: '{0}', Exception: '{1}'.", new object[] { this.m_SiteId, ex });
						this.m_ContextUri = null;
						result = null;
					}
				}
				return result;
			}
		}

		// Token: 0x1700397E RID: 14718
		// (get) Token: 0x0600BF58 RID: 48984 RVA: 0x004D4538 File Offset: 0x004D2738
		public SPClaimsOperationSource Source
		{
			get
			{
				return this.m_Source;
			}
		}

		// Token: 0x1700397F RID: 14719
		// (get) Token: 0x0600BF59 RID: 48985 RVA: 0x004D4540 File Offset: 0x004D2740
		public bool SourceIncludesSiteSubscriptionInformation
		{
			get
			{
				return SPClaimsOperationSource.SiteSubscription == this.Source || SPClaimsOperationSource.SiteWithSiteSubscription == this.Source;
			}
		}

		// Token: 0x17003980 RID: 14720
		// (get) Token: 0x0600BF5A RID: 48986 RVA: 0x004D456C File Offset: 0x004D276C
		public Guid? SiteSubscriptionId
		{
			get
			{
				return this.m_SiteSubscriptionId;
			}
		}

		// Token: 0x17003981 RID: 14721
		// (get) Token: 0x0600BF5B RID: 48987 RVA: 0x004D4574 File Offset: 0x004D2774
		[Obsolete("This API is not to be used any longer. Please use SiteSubscriptionId.", true)]
		public SPSiteSubscription SiteSubscription
		{
			get
			{
				SPSiteSubscription spsiteSubscription;
				if (null == SPFarm.Local)
				{
					SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446861U), TraceSeverity.Unexpected, "Calling SiteSubscription property but SPFarm.Local is null.", new object[0]);
					spsiteSubscription = null;
				}
				else if (SPFarm.Local.SiteSubscriptions == null)
				{
					SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446862U), TraceSeverity.Unexpected, "Calling SiteSubscription property but SPFarm.Local.SiteSubscription is null.", new object[0]);
					spsiteSubscription = null;
				}
				else if (!this.SourceIncludesSiteSubscriptionInformation)
				{
					SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446863U), TraceSeverity.Verbose, "Calling SiteSubscription property but Source doesn't include SiteSubscription data. Source: '{0}'.", new object[] { this.Source });
					spsiteSubscription = null;
				}
				else if (this.SiteSubscriptionId == null)
				{
					SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446864U), TraceSeverity.Unexpected, "The Source property implies we should have a SiteSubscription value but we don't. Source: '{0}'.", new object[] { this.Source });
					spsiteSubscription = null;
				}
				else
				{
					SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(20500961U), TraceSeverity.Unexpected, "Called SiteSubscription which is an obsolete method. Source: '{0}', SiteSubscriptionId: '{1}'.", new object[] { this.Source, this.SiteSubscriptionId });
					spsiteSubscription = SPSiteSubscription.Create(this.SiteSubscriptionId.Value);
				}
				return spsiteSubscription;
			}
		}

		// Token: 0x0600BF5C RID: 48988 RVA: 0x004D46B4 File Offset: 0x004D28B4
		internal static SPClaimsOperationContext Create(Guid webApplicationId, Guid siteId, SPUrlZone urlZone)
		{
			SPClaimsOperationContext spclaimsOperationContext;
			if (Guid.Empty == siteId)
			{
				spclaimsOperationContext = SPClaimsOperationContext.CreateFromWebApplicationId(webApplicationId, urlZone);
			}
			else
			{
				spclaimsOperationContext = SPClaimsOperationContext.CreateFromSiteId(siteId, urlZone);
			}
			return spclaimsOperationContext;
		}

		// Token: 0x0600BF5D RID: 48989 RVA: 0x004D46E4 File Offset: 0x004D28E4
		internal static SPClaimsOperationContext Create(Uri contextUri)
		{
			if (null == contextUri)
			{
				throw new ArgumentNullException("contextUri");
			}
			if (!contextUri.IsAbsoluteUri)
			{
				throw new ArgumentException(null, "contextUri");
			}
			return SPClaimsOperationContext.CreateFromUri(contextUri);
		}

		// Token: 0x0600BF5E RID: 48990 RVA: 0x004D4724 File Offset: 0x004D2924
		internal static SPClaimsOperationContext Create(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			return SPClaimsOperationContext.CreateFromSite(site);
		}

		// Token: 0x0600BF5F RID: 48991 RVA: 0x004D4748 File Offset: 0x004D2948
		private static void RunWithElevatedPrivilegesInSandbox(SPSecurity.CodeToRunElevated codeToRun)
		{
			bool inProxyCall = SPProxyThreadEnabler.InProxyCall;
			if (inProxyCall)
			{
				SPSecurity.RunWithElevatedPrivileges(codeToRun);
				return;
			}
			codeToRun();
		}

		// Token: 0x0600BF60 RID: 48992 RVA: 0x004D4770 File Offset: 0x004D2970
		private static bool TryToCreateFromSite(SPSite site, out SPClaimsOperationContext context)
		{
			bool flag = false;
			context = null;
			if (site == null)
			{
				flag = false;
				context = null;
			}
			else
			{
				try
				{
					context = new SPClaimsOperationContext(site);
					flag = true;
				}
				catch (Exception)
				{
					flag = false;
					context = null;
				}
			}
			return flag;
		}

		// Token: 0x0600BF61 RID: 48993 RVA: 0x004D4850 File Offset: 0x004D2A50
		private static bool TryToCreateFromSiteUri(Uri contextUri, out SPClaimsOperationContext context)
		{
			bool result = false;
			context = null;
			if (null == contextUri)
			{
				result = false;
				context = null;
			}
			if (!contextUri.IsAbsoluteUri)
			{
				result = false;
				context = null;
			}
			else
			{
				SPClaimsOperationContext item = null;
				try
				{
					SPClaimsOperationContext.RunWithElevatedPrivilegesInSandbox(delegate
					{
						using (SPSite spsite = new SPSite(contextUri.OriginalString, SPUserToken.SystemAccount))
						{
							if (!SPClaimsOperationContext.TryToCreateFromSite(spsite, out item))
							{
								result = false;
								item = null;
							}
							else
							{
								result = true;
								item.m_ContextUri = contextUri;
							}
						}
					});
					context = item;
				}
				catch (Exception)
				{
					result = false;
					context = null;
				}
			}
			return result;
		}

		// Token: 0x0600BF62 RID: 48994 RVA: 0x004D4900 File Offset: 0x004D2B00
		private static bool TryToCreateFromWebAppUri(Uri contextUri, out SPClaimsOperationContext context)
		{
			bool flag = false;
			context = null;
			if (null == contextUri)
			{
				flag = false;
				context = null;
			}
			if (!contextUri.IsAbsoluteUri)
			{
				flag = false;
				context = null;
			}
			else
			{
				try
				{
					SPAlternateUrl spalternateUrl = null;
					ISPSiteLookupInfo ispsiteLookupInfo = null;
					bool flag2 = false;
					SPWebApplication spwebApplication = SPWebApplication.Lookup(SPFarm.Local, contextUri, false, out spalternateUrl, out ispsiteLookupInfo, out flag2);
					if (null != spwebApplication && ispsiteLookupInfo != null)
					{
						context = new SPClaimsOperationContext(spwebApplication, SPSiteCache.LookupZoneForHostHeaderSite(contextUri, SPFarm.Local), ispsiteLookupInfo);
						context.m_ContextUri = contextUri;
						flag = true;
					}
					else if (null != spwebApplication && spalternateUrl != null)
					{
						context = new SPClaimsOperationContext(spwebApplication, spalternateUrl.UrlZone);
						context.m_ContextUri = contextUri;
						flag = true;
					}
				}
				catch (Exception)
				{
					flag = false;
					context = null;
				}
			}
			return flag;
		}

		// Token: 0x0600BF63 RID: 48995 RVA: 0x004D4A98 File Offset: 0x004D2C98
		internal static SPClaimsOperationContext CreateFromSiteId(Guid siteId, SPUrlZone urlZone)
		{
			if (Guid.Empty == siteId)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446867U), TraceSeverity.Unexpected, "The siteId is the empty guid.", new object[0]);
				return null;
			}
			SPClaimsOperationContext result = null;
			try
			{
				SPClaimsOperationContext.RunWithElevatedPrivilegesInSandbox(delegate
				{
					using (SPSite spsite = new SPSite(siteId, urlZone, SPUserToken.SystemAccount))
					{
						if (!SPClaimsOperationContext.TryToCreateFromSite(spsite, out result))
						{
							SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446868U), TraceSeverity.Unexpected, "Failed to create claims operation context from site id. SiteId: '{0}', SPUrlZone: '{1}'.", new object[] { siteId, urlZone });
						}
						else
						{
							SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446869U), TraceSeverity.Medium, "Created claims operation context from site id. SiteId: '{0}', SPUrlZone: '{1}', Source: '{2}'.", new object[] { siteId, urlZone, result.m_Source });
						}
					}
				});
			}
			catch (Exception ex)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446870U), TraceSeverity.Unexpected, "Exception loading the site from the site id. SiteId: '{0}', SPUrlZone: '{1}', Exception: '{2}'.", new object[] { siteId, urlZone, ex });
				result = null;
			}
			return result;
		}

		// Token: 0x0600BF64 RID: 48996 RVA: 0x004D4B68 File Offset: 0x004D2D68
		internal static SPClaimsOperationContext CreateFromWebApplicationId(Guid webApplicationId, SPUrlZone urlZone)
		{
			if (Guid.Empty == webApplicationId)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446872U), TraceSeverity.Unexpected, "The webApplicationId is the empty guid.", new object[0]);
				return null;
			}
			SPClaimsOperationContext spclaimsOperationContext = new SPClaimsOperationContext(webApplicationId, urlZone);
			SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446873U), TraceSeverity.Medium, "Created claims operation context from site id. WebApplicationId: '{0}', SPUrlZone: '{1}', Source: '{2}'.", new object[] { webApplicationId, urlZone, spclaimsOperationContext.m_Source });
			return spclaimsOperationContext;
		}

		// Token: 0x0600BF65 RID: 48997 RVA: 0x004D4BE8 File Offset: 0x004D2DE8
		public static SPClaimsOperationContext CreateFromSite(SPSite site)
		{
			if (site == null)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446875U), TraceSeverity.Unexpected, "The site is null.", new object[0]);
				return null;
			}
			SPClaimsOperationContext spclaimsOperationContext = null;
			if (!SPClaimsOperationContext.TryToCreateFromSite(site, out spclaimsOperationContext))
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446876U), TraceSeverity.Unexpected, "Failed to created claims operation context from site object. SPSite: '{0}'.", new object[] { site.ID });
			}
			else
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446877U), TraceSeverity.Medium, "Created claims operation context from site object. SPSite: '{0}', Source: '{1}'.", new object[] { site.ID, spclaimsOperationContext.m_Source });
			}
			return spclaimsOperationContext;
		}

		// Token: 0x0600BF66 RID: 48998 RVA: 0x004D4C8C File Offset: 0x004D2E8C
		internal static SPClaimsOperationContext CreateFromUri(Uri contextUri)
		{
			if (null == contextUri)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446879U), TraceSeverity.Unexpected, "The contextUri is null.", new object[0]);
				throw new ArgumentNullException("contextUri");
			}
			if (!contextUri.IsAbsoluteUri)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446880U), TraceSeverity.Unexpected, "The contextUri is not absolute.", new object[0]);
				throw new ArgumentException(null, "contextUri");
			}
			SPClaimsOperationContext spclaimsOperationContext = null;
			if (SPClaimsOperationContext.TryToCreateFromSiteUri(contextUri, out spclaimsOperationContext))
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446881U), TraceSeverity.Medium, "Created claims operation context from uri. ContextUri: '{0}', Source: '{1}'.", new object[]
				{
					ULSSanitizer.SanitizeAbsoluteUri(contextUri),
					spclaimsOperationContext.m_Source
				});
			}
			else if (SPClaimsOperationContext.TryToCreateFromWebAppUri(contextUri, out spclaimsOperationContext))
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446882U), TraceSeverity.Medium, "Created claims operation context from uri. ContextUri: '{0}', Source: '{1}'.", new object[]
				{
					ULSSanitizer.SanitizeAbsoluteUri(contextUri),
					spclaimsOperationContext.m_Source
				});
			}
			else
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446883U), TraceSeverity.Unexpected, "Uri is not a scope we recognize so retuning null. ContextUri: '{0}'.", new object[] { ULSSanitizer.SanitizeAbsoluteUri(contextUri) });
				spclaimsOperationContext = null;
			}
			return spclaimsOperationContext;
		}

		// Token: 0x0600BF67 RID: 48999 RVA: 0x004D4DA8 File Offset: 0x004D2FA8
		public static SPClaimsOperationContext CreateFromSiteSubscriptionId(Guid siteSubscriptionId)
		{
			if (Guid.Empty == siteSubscriptionId)
			{
				if (SPGlobal.IsSPO)
				{
					SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446913U), TraceSeverity.Unexpected, "The siteSubscriptionId is the empty guid.", new object[0]);
				}
				return null;
			}
			SPClaimsOperationContext spclaimsOperationContext = null;
			try
			{
				spclaimsOperationContext = new SPClaimsOperationContext(siteSubscriptionId);
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(17134559U), TraceSeverity.Medium, "Created claims operation context from SPSiteSubScriptionId. SiteSubscriptionId: '{0}', Source: '{1}'.", new object[] { siteSubscriptionId, spclaimsOperationContext.m_Source });
			}
			catch (Exception ex)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446916U), TraceSeverity.Unexpected, "Trying to get SPSiteSubScription failed with exception. SiteSubscriptionId: '{0}', Exception: '{1}'.", new object[] { siteSubscriptionId, ex });
				spclaimsOperationContext = null;
			}
			return spclaimsOperationContext;
		}

		// Token: 0x0600BF68 RID: 49000 RVA: 0x004D4E68 File Offset: 0x004D3068
		internal SPWebApplication GetWebApplication()
		{
			SPWebApplication spwebApplication = null;
			if (Guid.Empty != this.m_WebApplicationId)
			{
				spwebApplication = SPConfigurationDatabase.Local.GetObject(this.m_WebApplicationId) as SPWebApplication;
			}
			else
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446920U), TraceSeverity.Medium, "Trying to get web application when none was specified.", new object[0]);
			}
			return spwebApplication;
		}

		// Token: 0x0600BF69 RID: 49001 RVA: 0x004D4EC0 File Offset: 0x004D30C0
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Source: {0}, SiteSubscriptionId: {1}, WebApplicationId: {2}, SiteId: {3}, UrlZone: {4}, ContextUri: {5}.", new object[]
			{
				this.m_Source,
				(this.m_SiteSubscriptionId != null) ? this.m_SiteSubscriptionId.Value.ToString() : "null",
				this.m_WebApplicationId,
				this.m_SiteId,
				this.m_UrlZone,
				(null != this.m_ContextUri) ? this.m_ContextUri.ToString() : string.Empty
			});
		}

		// Token: 0x0600BF6A RID: 49002 RVA: 0x004D4F71 File Offset: 0x004D3171
		internal static void LogTraceTag(uint tag, TraceSeverity severity, string message, params object[] values)
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_ClaimsAuthentication, SPDiagnosticsService.TraceSeverityToULSTraceSeverity(severity), message, values);
		}

		// Token: 0x040070B7 RID: 28855
		private Guid m_WebApplicationId;

		// Token: 0x040070B8 RID: 28856
		private SPUrlZone? m_UrlZone;

		// Token: 0x040070B9 RID: 28857
		private Guid m_SiteId;

		// Token: 0x040070BA RID: 28858
		private Uri m_ContextUri;

		// Token: 0x040070BB RID: 28859
		private SPClaimsOperationSource m_Source;

		// Token: 0x040070BC RID: 28860
		private Guid? m_SiteSubscriptionId;
	}
}
