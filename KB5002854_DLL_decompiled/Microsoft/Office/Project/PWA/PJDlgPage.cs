using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class PJDlgPage : PJBasePage
{
	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	protected PJDlgPage()
		: this(null)
	{
	}

	protected PJDlgPage(string url)
		: base(url)
	{
	}

	public virtual void PJDlgPage_OnLoad(EventArgs e)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnLoad(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJDlgPage - OnLoad");
		try
		{
			base.OnLoad(e);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
			PJUtility.RegisterWCAlertScript((Page)(object)this, base.PjContext);
			PJUtility.RegisterPWAClientGlobalVariables((Page)(object)this, base.PjContext);
			PJDlgPage_OnLoad(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnError(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJDlgPage - OnError");
		try
		{
			PJUtility.HandlePageError();
			base.OnError(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public bool InitRibbon(RibbonTab initialTab, RibbonTab[] visibleTabs)
	{
		RibbonInitializer ribbonInitializer = new RibbonInitializer(((Control)(object)this).Page);
		ribbonInitializer.InitialTab = initialTab;
		ribbonInitializer.VisibleTabs = visibleTabs;
		ribbonInitializer.HideBrowseTab = true;
		return ribbonInitializer.Initialize(base.PjContext);
	}
}
