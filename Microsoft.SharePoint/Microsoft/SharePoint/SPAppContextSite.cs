using System;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001266 RID: 4710
	[ClientCallableType(ServerTypeId = "5530f782-6a0d-41ec-bfd9-2cb628fe1557", Name = "AppContextSite", ClientLibraryTargets = ClientLibraryTargets.JavaScript | ClientLibraryTargets.RESTful)]
	internal sealed class SPAppContextSite : IDisposable
	{
		// Token: 0x0600BA9C RID: 47772 RVA: 0x004BC57C File Offset: 0x004BA77C
		[ClientCallable]
		public SPAppContextSite(string siteUrl)
		{
			if (string.IsNullOrEmpty(siteUrl))
			{
				throw new ArgumentNullException("siteUrl");
			}
			if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
			{
				ULS.SendTraceTag(2413085U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is no context site");
				throw new InvalidOperationException();
			}
			if (SPAppRequestContext.Current == null)
			{
				ULS.SendTraceTag(2413086U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is no app request context");
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppContextUnavailable", new object[0]);
				throw new SPException(@string, new ClientServiceException(@string)
				{
					ErrorInformation = new ErrorInformation(),
					ErrorInformation = 
					{
						HttpStatusCode = new HttpStatusCode?(HttpStatusCode.Forbidden)
					}
				});
			}
			this.m_site = new SPSite(siteUrl);
			if (!SPAppContextSite.IsAccessAllowed(SPContext.Current.Site, this.m_site, siteUrl))
			{
				ULS.SendTraceTag(2413087U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The site for {0} cannot be accessed in the context", new object[] { siteUrl });
				this.m_site.Close();
				this.m_site = null;
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			this.m_web = this.m_site.OpenWeb();
			ULS.SendTraceTag(2413088U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "Checking SPBasePermissions.Open permission for web {0}", new object[] { siteUrl });
			this.m_web.CheckPermissions(SPBasePermissions.Open);
			if (this.m_site.ClientObjectModelRequiresUseRemoteAPIsPermission && this.m_site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission)
			{
				ULS.SendTraceTag(2413089U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Checking SPBasePermissions.UseRemoteAPIs permission for web {0}", new object[] { siteUrl });
				this.m_web.CheckPermissions(SPBasePermissions.UseRemoteAPIs);
				return;
			}
			ULS.SendTraceTag(2413090U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Do not check SPBasePermissions.UseRemoteAPIs permission for web {0}. Site.ClientObjectModelRequiresUseRemoteAPIsPermission={1}, IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission={2}", new object[]
			{
				siteUrl,
				this.m_site.ClientObjectModelRequiresUseRemoteAPIsPermission,
				this.m_site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission
			});
		}

		// Token: 0x170037BC RID: 14268
		// (get) Token: 0x0600BA9D RID: 47773 RVA: 0x004BC798 File Offset: 0x004BA998
		[ClientCallable]
		public SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x170037BD RID: 14269
		// (get) Token: 0x0600BA9E RID: 47774 RVA: 0x004BC7A0 File Offset: 0x004BA9A0
		[ClientCallable]
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600BA9F RID: 47775 RVA: 0x004BC7A8 File Offset: 0x004BA9A8
		internal static bool IsAccessAllowed(SPSite contextSite, SPSite site, string siteInfo)
		{
			if (SPAppRequestContext.Current == null)
			{
				return false;
			}
			if (!SPAppContextSite.InSameSubscription(contextSite, site))
			{
				ULS.SendTraceTag(2413120U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The site for {0} is not in same subscription as context site", new object[] { siteInfo });
				return false;
			}
			return true;
		}

		// Token: 0x0600BAA0 RID: 47776 RVA: 0x004BC7EC File Offset: 0x004BA9EC
		internal static bool InSameSubscription(SPSite contextSite, SPSite appSite)
		{
			bool flag = false;
			if (contextSite.SiteSubscription == null && appSite.SiteSubscription == null)
			{
				flag = contextSite.WebApplication.Id == appSite.WebApplication.Id;
				if (!flag)
				{
					ULS.SendTraceTag(2413121U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The sites do not have SiteSubscription and they are not in the same web application");
				}
				return flag;
			}
			if (contextSite.SiteSubscription != null && appSite.SiteSubscription != null)
			{
				flag = contextSite.SiteSubscription.Id == appSite.SiteSubscription.Id;
				if (!flag)
				{
					ULS.SendTraceTag(2413122U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The sites have different SiteSubscription");
				}
			}
			return flag;
		}

		// Token: 0x0600BAA1 RID: 47777 RVA: 0x004BC888 File Offset: 0x004BAA88
		public void Dispose()
		{
			if (this.m_web != null)
			{
				this.m_web.Close();
				this.m_web = null;
			}
			if (this.m_site != null)
			{
				this.m_site.Close();
				this.m_site = null;
			}
		}

		// Token: 0x04006DF7 RID: 28151
		private SPSite m_site;

		// Token: 0x04006DF8 RID: 28152
		private SPWeb m_web;
	}
}
