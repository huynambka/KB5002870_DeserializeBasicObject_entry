using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class WorkItemTimerJobState : IDisposable
{
	private readonly bool m_fetchWeb;

	private readonly bool m_fetchUser;

	public SPSite Site { get; set; }

	public SPWeb Web { get; set; }

	public SPUser User { get; set; }

	public WorkItemTimerJobState()
		: this(fetchWeb: false)
	{
	}

	public WorkItemTimerJobState(bool fetchWeb)
		: this(fetchWeb, fetchUser: false)
	{
	}

	public WorkItemTimerJobState(bool fetchWeb, bool fetchUser)
	{
		m_fetchWeb = fetchWeb;
		m_fetchUser = fetchUser;
	}

	~WorkItemTimerJobState()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			CloseSite();
		}
	}

	private void CloseWeb()
	{
		User = null;
		if (Web != null)
		{
			OnWebChanging();
			Web.Close();
			Web = null;
		}
	}

	private void CloseSite()
	{
		CloseWeb();
		if (Site != null)
		{
			OnSiteChanging();
			Site.Close();
			Site = null;
		}
	}

	internal void OnNextWorkItem(SPWorkItem wi)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (Site == null || Site.ID != wi.SiteId)
		{
			CloseSite();
			Site = new SPSite(wi.SiteId);
			OnSiteChanged(wi);
		}
		if (m_fetchWeb && (Web == null || Web.ID != wi.WebId))
		{
			CloseWeb();
			Web = Site.OpenWeb(wi.WebId);
			OnWebChanged(wi);
		}
		if (m_fetchUser && (User == null || ((SPMember)User).ID != wi.UserId))
		{
			User = Web.SiteUsers.GetByID(wi.UserId);
		}
	}

	protected virtual void OnSiteChanging()
	{
	}

	protected virtual void OnSiteChanged(SPWorkItem wi)
	{
	}

	protected virtual void OnWebChanging()
	{
	}

	protected virtual void OnWebChanged(SPWorkItem wi)
	{
	}
}
