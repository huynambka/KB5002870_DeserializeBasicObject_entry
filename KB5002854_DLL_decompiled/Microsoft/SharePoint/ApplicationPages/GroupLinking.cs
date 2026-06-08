using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class GroupLinking : LayoutsPageBase
{
	protected string pageName = "GroupLinking";

	private SPPageReliabilityMonitor monitor;

	public sealed override void Dispose()
	{
		((Control)this).Dispose();
		if (monitor != null)
		{
			((SPReliabilityMonitorBase)monitor).Dispose();
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		monitor = new SPPageReliabilityMonitor(pageName, TaggingUtilities.ReserveTag(9217503u), TaggingUtilities.ReserveTag(9217504u), TaggingUtilities.ReserveTag(9217505u), TaggingUtilities.ReserveTag(9217506u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPWeb web = SPContext.Current.Web;
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsAndSitesLinking) || web == null || web.Site == null || (!web.Site.UserIsSiteAdminInSystem && (web.AssociatedOwnerGroup == null || !web.AssociatedOwnerGroup.ContainsCurrentUser)))
			{
				((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(9217507u), "OnPreInit - redirecting to settings page", (Dictionary<string, object>)null);
				SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
			}
			((LayoutsPageBase)this).OnPreInit(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnPreInit", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217536u));
			throw;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).OnInit(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnInit", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217537u));
			throw;
		}
	}

	protected override void OnInitComplete(EventArgs e)
	{
		try
		{
			((Page)this).OnInitComplete(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnInitComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217538u));
			throw;
		}
	}

	protected override void OnPreLoad(EventArgs e)
	{
		try
		{
			((Page)this).OnPreLoad(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnPreLoad", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217539u));
			throw;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			((LayoutsPageBase)this).OnLoad(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnLoad", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217540u));
			throw;
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		try
		{
			((LayoutsPageBase)this).OnLoadComplete(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnLoadComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217541u));
			throw;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnPreRender", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217542u));
			throw;
		}
	}

	protected override void OnPreRenderComplete(EventArgs e)
	{
		try
		{
			((Page)this).OnPreRenderComplete(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnPreRenderComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217543u));
			throw;
		}
	}

	protected override void OnSaveStateComplete(EventArgs e)
	{
		try
		{
			((Page)this).OnSaveStateComplete(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnSaveStateComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217544u));
			throw;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).Render(writer);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnRender", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217545u));
			throw;
		}
		((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
	}

	protected override void OnUnload(EventArgs e)
	{
		try
		{
			((Control)this).OnUnload(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnUnload", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(9217546u));
			throw;
		}
	}
}
