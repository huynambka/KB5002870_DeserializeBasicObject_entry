using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

public class GroupPage : Page
{
	private static string pageName = "GroupPage";

	private SPPageReliabilityMonitor monitor;

	protected override void OnPreInit(EventArgs e)
	{
		monitor = new SPPageReliabilityMonitor(pageName, TaggingUtilities.ReserveTag(20325393u), TaggingUtilities.ReserveTag(20325394u), TaggingUtilities.ReserveTag(20325395u), TaggingUtilities.ReserveTag(20325396u), (SPLogType)0);
		try
		{
			base.OnPreInit(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnPreInit", Context, TaggingUtilities.ReserveTag(20325397u));
			throw;
		}
	}

	protected override void OnPreLoad(EventArgs e)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			base.OnPreLoad(e);
			if (!GroupsUtility.IsGroupSite(SPContext.Current))
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20325398u), "Not a group site");
				throw new SPException(SPUtility.GetLocalizedString("$Resources:spscore,UnifiedGroups_ErrorNotGroup;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
			}
			GroupsUtility.RedirectToGroupsV2("splnu");
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnPreLoad", Context, TaggingUtilities.ReserveTag(20325399u));
			throw;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		try
		{
			base.Render(writer);
			monitor.Success();
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnRender", Context, TaggingUtilities.ReserveTag(20325400u));
			throw;
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		try
		{
			monitor.HandleRedirectionFailureIfNecessary(Context);
			base.OnUnload(e);
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex, "OnUnload", Context, TaggingUtilities.ReserveTag(20325401u));
			throw;
		}
	}
}
