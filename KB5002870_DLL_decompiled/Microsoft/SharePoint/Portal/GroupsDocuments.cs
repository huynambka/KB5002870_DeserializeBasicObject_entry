using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

public class GroupsDocuments : UnsecuredLayoutsPageBase
{
	protected PlaceHolder webpartContainer;

	private XsltListViewWebPart xsltListViewWebPart;

	private SPPageReliabilityMonitor monitor;

	private static string pageName = "GroupsDocuments";

	private void CreateXsltListViewWebPart()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		SPList groupDocumentList = GroupsUtility.GetGroupDocumentList(SPContext.Current.Web);
		if (groupDocumentList == null)
		{
			ULS.SendTraceTag(7439261u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupContentControl - Group document list is null.");
			SPReliabilityMonitorBase.WriteFailureTag(7439262u, "GroupContentControl - Group document list is null", null, default(Guid), (SPLogType)0);
			throw new SPException(SPUtility.GetLocalizedString("$Resources:spscore,UnifiedGroups_ErrorNotGroup;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
		}
		xsltListViewWebPart = GroupsUtility.CreateXsltListViewWebPart(groupDocumentList);
		webpartContainer.Controls.Add((Control)(object)xsltListViewWebPart);
		string text = "window.OverrideBreadcrumbRoot = true;";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(XsltListViewWebPart), "OverrideBreadcrumbRoot", text);
	}

	public override void Dispose()
	{
		((Control)this).Dispose();
		if (monitor != null)
		{
			monitor.Dispose();
		}
	}

	protected override void CreateChildControls()
	{
		try
		{
			CreateXsltListViewWebPart();
			((UnsecuredLayoutsPageBase)this).CreateChildControls();
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "CreateChildControls", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8192977u));
			throw;
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		monitor = new SPPageReliabilityMonitor(pageName, TaggingUtilities.ReserveTag(7439263u), TaggingUtilities.ReserveTag(7439264u), TaggingUtilities.ReserveTag(8241431u), TaggingUtilities.ReserveTag(8241432u), (SPLogType)0);
		try
		{
			((UnsecuredLayoutsPageBase)this).OnPreInit(e);
		}
		catch (UnauthorizedAccessException ex)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(21067169u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			monitor.UnexpectedFailure(ex2, "OnPreInit", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8192981u));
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
			monitor.UnexpectedFailure(ex, "OnInit", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8192983u));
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
			monitor.UnexpectedFailure(ex, "OnInitComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8246363u));
			throw;
		}
	}

	protected override void OnPreLoad(EventArgs e)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((Page)this).OnPreLoad(e);
			if (!GroupsUtility.IsGroupSite(SPContext.Current))
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8762324u), "GroupsDocumentsPage - Not a group site");
				throw new SPException(SPUtility.GetLocalizedString("$Resources:spscore,UnifiedGroups_ErrorNotGroup;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
			}
			GroupsUtility.RedirectToGroupsV2("odbnu");
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnPreLoad", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8192979u));
			throw;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).OnLoad(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnLoad", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(7976290u));
			throw;
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		try
		{
			((Page)this).OnLoadComplete(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnLoadComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8246364u));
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
			monitor.UnexpectedFailure(ex, "OnPreRender", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8192985u));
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
			monitor.UnexpectedFailure(ex, "OnPreRenderComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8246365u));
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
			monitor.UnexpectedFailure(ex, "OnSaveStateComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8246366u));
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
			monitor.UnexpectedFailure(ex, "OnRender", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(7976320u));
			throw;
		}
		if (SPContext.Current != null)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsSharedWithUs))
			{
				SPReliabilityMonitorBase.WriteUsageTag(7910410u, "GroupsSharedWithUs flight is on.");
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(7910411u, "GroupsSharedWithUs flight is off.");
			}
		}
		monitor.Success();
	}

	protected override void OnUnload(EventArgs e)
	{
		try
		{
			monitor.HandleRedirectionFailureIfNecessary(((Control)(object)this).Context);
			((Control)this).OnUnload(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnUnload", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8246367u));
			throw;
		}
	}
}
