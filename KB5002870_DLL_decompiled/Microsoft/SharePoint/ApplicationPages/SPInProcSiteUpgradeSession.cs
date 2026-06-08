using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal class SPInProcSiteUpgradeSession : IDisposable
{
	private static ConcurrentDictionary<Guid, SPSiteUpgradeType> s_currentUpgradeSites = new ConcurrentDictionary<Guid, SPSiteUpgradeType>();

	private bool m_disposed;

	private SPSite m_site;

	private SPSiteUpgradeType m_upgradeType;

	private CultureInfo m_culture;

	private CultureInfo m_uICulture;

	private void UpgradeThreadEntryPoint(object state)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		try
		{
			if (!UpgradeSessionAvailable(m_site) || s_currentUpgradeSites.ContainsKey(m_site.ID) || !s_currentUpgradeSites.TryAdd(m_site.ID, m_upgradeType))
			{
				return;
			}
			SPUtility.SetThreadCulture(m_culture, m_uICulture);
			try
			{
				SPSiteUpgradeManager.UpgradeSite(m_site.ContentDatabase, m_site.ID, m_upgradeType, false);
			}
			finally
			{
				s_currentUpgradeSites.TryRemove(m_site.ID, out var _);
			}
		}
		catch
		{
		}
		finally
		{
			SPUtility.SetThreadCulture(currentCulture, currentUICulture);
		}
	}

	internal static void TryUpgradeSiteInProc(SPSite site, SPSiteUpgradeType upgradeType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (UpgradeSessionAvailable(site) && !ContainsSite(site))
		{
			SPInProcSiteUpgradeSession sPInProcSiteUpgradeSession = new SPInProcSiteUpgradeSession(site, upgradeType);
			SPThreadPool.QueueUserWorkItemWithUserToken((WaitCallback)sPInProcSiteUpgradeSession.UpgradeThreadEntryPoint, (object)null, site.UserToken);
		}
	}

	private static bool UpgradeSessionAvailable(SPSite site)
	{
		return s_currentUpgradeSites.Count < site.WebApplication.SiteUpgradeThrottleSettings.AppPoolConcurrentUpgradeSessionLimit;
	}

	internal static bool ContainsSite(SPSite site)
	{
		return s_currentUpgradeSites.ContainsKey(site.ID);
	}

	private SPInProcSiteUpgradeSession(SPSite site, SPSiteUpgradeType upgradeType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		m_site = site;
		m_upgradeType = upgradeType;
		m_culture = Thread.CurrentThread.CurrentCulture;
		m_uICulture = Thread.CurrentThread.CurrentUICulture;
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			s_currentUpgradeSites.TryRemove(m_site.ID, out var _);
			m_disposed = true;
		}
	}
}
