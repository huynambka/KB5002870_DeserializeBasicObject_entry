using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPSiteWrapper : ISPSiteWrapper, IDisposable
{
	private readonly SPSite m_site;

	private static readonly Guid RedirectIfSiteHostMismatchKillswitch = Guid.Parse("BDCD159B-DC8F-4664-92EA-C8FFAC32EC46");

	private static readonly Guid RedirectIfSiteMovedKillswitch = Guid.Parse("36F65769-71D3-40EB-BE54-E902A9C6734C");

	private static readonly Guid XGeoFanoutLookupKillswitch = Guid.Parse("2934861B-DB10-4DC7-862D-20D591C668FD");

	private static readonly Guid HostnameValidationKillswitch = Guid.Parse("3DCAFC99-60F4-4F20-A28D-5C84815FFB73");

	private static readonly Guid HostMismatchGeoAwarenessKillswitch = Guid.Parse("B247FB38-C82E-4496-8B17-04345132F7E8");

	public IEnumerable<ISPWebWrapper> AllWebs => ((IEnumerable<SPWeb>)m_site.AllWebs).Select((SPWeb x) => new SPWebWrapper(x)).ToArray();

	public Guid GroupId => m_site.GroupId;

	public string HostName => m_site.HostName;

	public Guid ID => m_site.ID;

	public ISPWebWrapper RootWeb => new SPWebWrapper(m_site.RootWeb);

	public string Url => m_site.Url;

	public string RedirectUrl => null;

	public string SiteSubscriptionName => m_site.SiteSubscriptionName;

	internal SPSite WrappedSite => m_site;

	public SPSiteWrapper(string siteUrl, bool redirectIfHostMismatch = false, bool validateHostnameForRedirect = false, FileServiceHelper.TenantGeoHostnameInfo hostnameValidationInfo = null)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		if (!FeatureHelper.Instance.IsKilled(RedirectIfSiteHostMismatchKillswitch, "10/2/2017", "RedirectIfSiteHostMismatchKillswitch") && redirectIfHostMismatch)
		{
			Uri uri = new Uri(siteUrl);
			bool flag = false;
			if (!FeatureHelper.Instance.IsKilled(HostMismatchGeoAwarenessKillswitch, "1/29/2018", "HostMismatchGeoAwarenessKillswitch"))
			{
				string host = HttpContext.Current.Request.Url.Host;
				flag = !uri.Host.Equals(host, StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				string host2 = HttpContext.Current.Request.Url.Host;
				flag = !uri.Host.Equals(host2, StringComparison.OrdinalIgnoreCase);
			}
			if (flag)
			{
				ULS.SendTraceTag(25208518u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SPSiteWrapper: siteUrl being opened is on different host than current request");
				FileServiceHelper.ThrowSiteMovedException(uri);
			}
		}
		m_site = new SPSite(siteUrl);
		if (!FeatureHelper.Instance.IsKilled(RedirectIfSiteMovedKillswitch, "10/20/2017", "RedirectIfSiteMovedKillswitch"))
		{
			FileServiceHelper.RedirectIfSiteMoved(this);
		}
	}

	public SPSiteWrapper(Guid siteId)
	{
		//IL_0012: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		SPSite site = null;
		try
		{
			site = new SPSite(siteId);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode != -2130575358)
			{
				throw;
			}
			ULS.SendTraceTag(25208519u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SPSiteWrapper: Site moved was detected when opening by GUID");
			if (FeatureHelper.Instance.IsKilled(RedirectIfSiteMovedKillswitch, "10/20/2017", "RedirectIfSiteMovedKillswitch"))
			{
				throw;
			}
			try
			{
				Uri redirectedSiteUri = new Uri(((Exception)(object)ex2).Message);
				FileServiceHelper.ThrowSiteMovedException(redirectedSiteUri);
			}
			catch (UriFormatException innerException)
			{
				ULS.SendTraceTag(25208520u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SPSiteWrapper: site redirect Url is not a valid URI");
				throw new GeneralFileServiceException(null, exposeMessageToClient: false, isExpected: false, innerException);
			}
		}
		m_site = site;
	}

	public SPSiteWrapper(SPSite site)
	{
		m_site = site;
	}

	public void Dispose()
	{
		m_site.Dispose();
	}

	public ISPWebWrapper GetWeb()
	{
		return new SPWebWrapper(m_site.OpenWeb());
	}

	public ISPWebWrapper GetWeb(Guid id)
	{
		return new SPWebWrapper(m_site.OpenWeb(id));
	}
}
