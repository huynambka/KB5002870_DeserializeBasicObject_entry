using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

public class SharedWithUs : UnsecuredLayoutsPageBase
{
	protected PlaceHolder webpartContainer;

	private SPPageReliabilityMonitor monitor;

	private string pageName = "GroupsSharedWithUs";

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
			GroupSharedWithUsWebPart groupSharedWithUsWebPart = TryCreateGroupSharedWithUsWebPart();
			if (groupSharedWithUsWebPart != null)
			{
				webpartContainer.Controls.Add((Control)(object)groupSharedWithUsWebPart);
			}
			((UnsecuredLayoutsPageBase)this).CreateChildControls();
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "CreateChildControls", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704130u));
			throw;
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		monitor = new SPPageReliabilityMonitor(pageName, TaggingUtilities.ReserveTag(7886979u), TaggingUtilities.ReserveTag(7886980u), TaggingUtilities.ReserveTag(7886981u), TaggingUtilities.ReserveTag(8704131u), (SPLogType)0);
		try
		{
			((UnsecuredLayoutsPageBase)this).OnPreInit(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnPreInit", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704132u));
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
			monitor.UnexpectedFailure(ex, "OnInit", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704133u));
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
			monitor.UnexpectedFailure(ex, "OnInitComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704134u));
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
			monitor.UnexpectedFailure(ex, "OnPreLoad", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704135u));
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
			monitor.UnexpectedFailure(ex, "OnLoad", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704136u));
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
			monitor.UnexpectedFailure(ex, "OnLoadComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704137u));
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
			monitor.UnexpectedFailure(ex, "OnPreRender", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704138u));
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
			monitor.UnexpectedFailure(ex, "OnPreRenderComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704139u));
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
			monitor.UnexpectedFailure(ex, "OnSaveStateComplete", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704140u));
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
			monitor.UnexpectedFailure(ex, "OnRender", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704141u));
			throw;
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
			monitor.UnexpectedFailure(ex, "OnUnload", ((Control)(object)this).Context, TaggingUtilities.ReserveTag(8704142u));
			throw;
		}
	}

	private GroupSharedWithUsWebPart TryCreateGroupSharedWithUsWebPart()
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected I4, but got Unknown
		GroupSharedWithUsWebPart result = null;
		if (SPContext.Current == null)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7886982u), "SharedWithUsPageRender: SPContext.Current is null");
		}
		else if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsSharedWithUs))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7886983u), "SharedWithUsPageRender: GroupsSharedWithUs flight is off");
			string groupDocumentsFullUrl = GroupsUtility.GetGroupDocumentsFullUrl();
			SPUtility.Redirect(groupDocumentsFullUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		else
		{
			Guid groupId = SPContext.Current.Site.GroupId;
			if (groupId == Guid.Empty)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(7886986u), "SharedWithUsPageRender: GroupId web property is the empty Guid");
			}
			else
			{
				SPList groupDocumentList = GroupsUtility.GetGroupDocumentList(SPContext.Current.Web);
				if (groupDocumentList == null)
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7886987u), "SharedWithUsPageRender: Group document list is null");
				}
				else
				{
					SPView defaultView = groupDocumentList.DefaultView;
					int listTemplateType = (int)groupDocumentList.BaseTemplate;
					if (int.TryParse(defaultView.BaseViewID, out var result2))
					{
						XsltListViewWebPart val = GroupsUtility.CreateXsltListViewWebPart(groupDocumentList);
						if (val == null)
						{
							monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7886988u), "SharedWithUsPageRender: XsltListViewWebPart is null");
						}
						else
						{
							result = new GroupSharedWithUsWebPart(groupId, val, listTemplateType, result2);
						}
					}
					else
					{
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7886989u), "SharedWithUsPageRender: Couldn't parse group doclib baseViewIDs");
					}
				}
			}
		}
		return result;
	}
}
