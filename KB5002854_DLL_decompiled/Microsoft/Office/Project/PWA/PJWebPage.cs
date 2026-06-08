using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class PJWebPage : PJBasePage
{
	private bool m_fPagePropertyLocked;

	public override string PageTitle
	{
		get
		{
			if (_master != null)
			{
				return _master.PageTitle;
			}
			return null;
		}
		set
		{
			if (!m_fPagePropertyLocked && _master != null && value != null)
			{
				_master.PageTitle = value;
			}
		}
	}

	public override string PageDescription
	{
		get
		{
			if (_master != null)
			{
				return _master.PageDescription;
			}
			return null;
		}
		set
		{
			if (!m_fPagePropertyLocked && _master != null && value != null)
			{
				_master.PageDescription = value;
			}
		}
	}

	public override void LockPageProperties()
	{
		m_fPagePropertyLocked = true;
	}

	protected PJWebPage()
		: this(null)
	{
	}

	protected PJWebPage(string url)
		: base(url)
	{
	}

	public virtual void PJWebPage_OnLoad(EventArgs e)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnLoad(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJWebPage - OnLoad");
		try
		{
			base.OnLoad(e);
			PJWebPage_OnLoad(e);
			PJUtility.RegisterWCAlertScript((Page)(object)this, base.PjContext);
			PJUtility.RegisterPWAClientGlobalVariables((Page)(object)this, base.PjContext);
			PJUtility.RegisterDelegateScripts((Page)(object)this, base.PjContext);
			PJUtility.RegisterReadOnlyStatusBarScripts((Page)(object)this, base.PjContext);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void OverrideError(PSErrorID errorid, string errmsg)
	{
		if (_master != null)
		{
			_master.OverrideError(errorid, errmsg);
		}
	}

	protected void SetPageErrorHeader(string errheader)
	{
		if (_master != null)
		{
			_master.SetErrorHeader(errheader);
		}
	}

	protected void AddPageError(PSErrorInfo err)
	{
		if (_master != null)
		{
			_master.AddPageError(err);
		}
	}

	protected void AddPageError(PSClientError err)
	{
		if (_master != null)
		{
			_master.AddPageError(err);
		}
	}

	protected void AddPageError(string errmsg)
	{
		if (_master != null)
		{
			_master.AddPageError(errmsg);
		}
	}

	protected void SetAllowDuplicateErrors(bool allowDuplicates)
	{
		if (_master != null)
		{
			_master.SetAllowDuplicateErrors(allowDuplicates);
		}
	}
}
