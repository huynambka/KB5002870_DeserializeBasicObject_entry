using System;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.FileServices;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.CoreServices;

[ClientCallableType(Name = "currentUserRequestContext", ServerTypeId = "2208AF7B-5310-4CAA-B579-310D4D90E3CB", EntityKeyPropertyNames = "Id")]
public class CurrentUserRequestContext : IDisposable
{
	private static readonly Guid SiteMovedMeMyKillSwitch = Guid.Parse("93245176-D635-4DF6-8322-7C4FC855CD60");

	private Drive m_drive;

	private SPSite m_site;

	private SPWeb m_web;

	[ClientCallable(Name = "id")]
	public string Id
	{
		get
		{
			if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
			{
				ULS.SendTraceTag(7647642u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SPContext or Web or CurrentUser is null");
				return null;
			}
			return FileServiceHelper.GetDirectoryId(SPContext.Current.Web.CurrentUser);
		}
	}

	[ClientCallable(Name = "drive")]
	internal Drive Drive
	{
		get
		{
			using (new AzureTelemetryMonitoredScope("CurrentUserRequestContext.Drive"))
			{
				if (m_drive == null)
				{
					m_drive = MeFileServiceExtension.Drive(this);
				}
				return m_drive;
			}
		}
	}

	internal SPSite MySite
	{
		get
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected O, but got Unknown
			using (new AzureTelemetryMonitoredScope("CurrentUserRequestContext.MySite"))
			{
				if (m_site == null)
				{
					CheckPermission();
					IProfileProxy profileProxy = ProfileProxyProvider.GetProfileProxy();
					string mySiteUrl = profileProxy.GetMySiteUrl();
					if (!FeatureHelper.Instance.IsKilled(SiteMovedMeMyKillSwitch, "10/2/2017", "SiteMovedMeMyKillSwitch"))
					{
						m_site = new SPSiteWrapper(mySiteUrl, redirectIfHostMismatch: true).WrappedSite;
					}
					else
					{
						Uri uri = new Uri(mySiteUrl);
						string host = HttpContext.Current.Request.Url.Host;
						if (!uri.Host.Equals(host, StringComparison.OrdinalIgnoreCase))
						{
							FileServiceHelper.ThrowSiteMovedException(uri);
						}
						m_site = new SPSite(mySiteUrl);
					}
				}
				return m_site;
			}
		}
	}

	internal SPWeb MySiteRootWeb
	{
		get
		{
			if (m_web == null)
			{
				m_web = MySite.RootWeb;
			}
			return m_web;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public CurrentUserRequestContext()
	{
		FileServiceHelper.ValidateOAuthOnlyCalls();
	}

	private static void CheckPermission()
	{
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		if (currentPrincipal == null || currentPrincipal.Identity == null || !currentPrincipal.Identity.IsAuthenticated)
		{
			ULS.SendTraceTag(7647643u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "User is not authenticated.");
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "UserNeedAuthenticated", new object[0]));
		}
	}

	public void Dispose()
	{
		if (m_web != null)
		{
			m_web.Dispose();
			m_web = null;
		}
		if (m_site != null)
		{
			m_site.Dispose();
			m_site = null;
		}
	}
}
