using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPTenantSiteCollectionIterator
{
	public delegate void SiteProcessor(SPSite site);

	public delegate bool SiteProcessorErrorCallout(SPSite site, Exception e);

	private bool m_cancel;

	private bool m_cancelled;

	public bool Cancel
	{
		get
		{
			return m_cancel;
		}
		set
		{
			m_cancel = value;
		}
	}

	public bool Cancelled => m_cancelled;

	public bool ShouldCancel()
	{
		if (!Cancelled)
		{
			m_cancelled = Cancel;
		}
		return Cancelled;
	}

	protected virtual void OnProcessedSite(SPSite site, string strSiteName)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (string.IsNullOrEmpty(strSiteName))
		{
			strSiteName = "(root site collection)";
		}
		if (!Cancelled)
		{
			ULS.SendTraceTag(6094947u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPTenantSiteCollectionIterator - Processed site: {0}", strSiteName);
		}
		else
		{
			ULS.SendTraceTag(6094976u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "SPTenantSiteCollectionIterator - Paused processing site: {0}", strSiteName);
		}
	}

	public void ProcessSites(SPSiteInfoCollection sites, SiteProcessor siteProcessor, SiteProcessorErrorCallout errorCallout)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		if (sites == null)
		{
			throw new ArgumentNullException("sites");
		}
		if (siteProcessor == null)
		{
			throw new ArgumentNullException("siteProcessor");
		}
		foreach (SPSiteInfo site in sites)
		{
			SPSite val = new SPSite(site.SiteId, SPUserToken.SystemAccount);
			try
			{
				SPMonitoredScope val2 = new SPMonitoredScope("Process Site : " + val.ID);
				try
				{
					siteProcessor(val);
					OnProcessedSite(val, val.ID.ToString());
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception e)
			{
				if (errorCallout == null || errorCallout(val, e))
				{
					throw;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (ShouldCancel())
			{
				break;
			}
		}
	}
}
