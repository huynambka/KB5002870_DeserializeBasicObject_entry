using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPGridViewPager : Control, IPostBackEventHandler
{
	private static readonly string PreviousPageCommand = "previouspage";

	private static readonly string NextPageCommand = "nextpage";

	private SPGridView gridViewControl;

	public string GridViewId
	{
		get
		{
			return ViewState["GridViewId"] as string;
		}
		set
		{
			ViewState["GridViewId"] = value;
			gridViewControl = null;
		}
	}

	protected SPGridView GridViewControl
	{
		get
		{
			if (gridViewControl == null)
			{
				Control control = Menu.FindControlByWalking(this, GridViewId);
				if (control == null)
				{
					throw new ArgumentException(SPResource.GetString("ControlIdNotFound", GridViewId));
				}
				if (!(control is SPGridView sPGridView))
				{
					throw new ArgumentException(SPResource.GetString("ControlTypeIncorrect", GridViewId, "SPGridView"));
				}
				gridViewControl = sPGridView;
			}
			return gridViewControl;
		}
	}

	private bool PreviousPageLinkIsEnabled
	{
		get
		{
			if (GridViewControl != null && GridViewControl.PageIndex > 0)
			{
				return true;
			}
			return false;
		}
	}

	private bool NextPageLinkIsEnabled
	{
		get
		{
			if (GridViewControl != null && GridViewControl.PageIndex < GridViewControl.PageCount - 1)
			{
				return true;
			}
			return false;
		}
	}

	private static string PreviousImageUrl => "/" + SPUtility.ContextLayoutsFolder + "/" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/images/prev.gif";

	private static string NextImageUrl => "/" + SPUtility.ContextLayoutsFolder + "/" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/images/next.gif";

	public event EventHandler ClickPrevious;

	public event EventHandler ClickNext;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (GridViewControl != null && (PreviousPageLinkIsEnabled || NextPageLinkIsEnabled))
		{
			ULS.SendTraceTag(943224696u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPGridViewPager.Render() - GridViewControl.PageIndex={0}, .PageCount={1}, .LowestDataItemIndex={2}, .HighestDataItemIndex={3}", GridViewControl.PageIndex.ToString(CultureInfo.InvariantCulture), GridViewControl.PageCount.ToString(CultureInfo.InvariantCulture), GridViewControl.LowestDataItemIndex.ToString(CultureInfo.InvariantCulture), GridViewControl.HighestDataItemIndex.ToString(CultureInfo.InvariantCulture));
			output.Write("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr><td valign=\"center\">");
			RenderImage(output, PreviousPageLinkIsEnabled, PreviousPageCommand, PreviousImageUrl, "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif", SPResource.GetString("multipagesPreviousPage"));
			output.Write("</td><td valign=\"center\" class=\"ms-listheaderlabel\" nowrap=\"nowrap\">");
			output.Write("&#160;");
			output.Write((GridViewControl.LowestDataItemIndex + 1).ToString(Thread.CurrentThread.CurrentCulture.NumberFormat));
			output.Write("-");
			output.Write((GridViewControl.HighestDataItemIndex + 1).ToString(Thread.CurrentThread.CurrentCulture.NumberFormat));
			output.Write("&#160;</td><td valign=\"center\">");
			RenderImage(output, NextPageLinkIsEnabled, NextPageCommand, NextImageUrl, "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif", SPResource.GetString("multipagesNextPage"));
			output.Write("</td></tr></table>");
		}
	}

	private void RenderImage(HtmlTextWriter output, bool isEnabled, string postbackEventArgument, string enabledImageUrl, string disabledImageUrl, string toolTip)
	{
		string value = disabledImageUrl;
		if (isEnabled)
		{
			output.Write("<a href=\"#\" onclick=\"");
			output.Write(Page.ClientScript.GetPostBackEventReference(this, postbackEventArgument));
			output.Write("; return false;\">");
			value = enabledImageUrl;
		}
		output.Write("<img src=\"");
		output.Write(value);
		output.Write("\" border=\"0\" alt=\"");
		output.Write(SPEncode.HtmlEncode(toolTip));
		output.Write("\"/>");
		if (isEnabled)
		{
			output.Write("</a>");
		}
	}

	protected virtual void OnClickPrevious(EventArgs args)
	{
		if (GridViewControl != null)
		{
			GridViewControl.PageIndex--;
		}
		if (this.ClickPrevious != null)
		{
			this.ClickPrevious(this, args);
		}
	}

	protected virtual void OnClickNext(EventArgs args)
	{
		if (GridViewControl != null)
		{
			GridViewControl.PageIndex++;
		}
		if (this.ClickNext != null)
		{
			this.ClickNext(this, args);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == null)
		{
			throw new ArgumentNullException("eventArgument");
		}
		EventArgs args = new EventArgs();
		if (eventArgument.ToLower(CultureInfo.InvariantCulture) == PreviousPageCommand)
		{
			OnClickPrevious(args);
		}
		else if (eventArgument.ToLower(CultureInfo.InvariantCulture) == NextPageCommand)
		{
			OnClickNext(args);
		}
	}
}
