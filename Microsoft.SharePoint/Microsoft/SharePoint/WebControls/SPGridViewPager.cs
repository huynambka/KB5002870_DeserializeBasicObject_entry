using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002383 RID: 9091
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPGridViewPager : Control, IPostBackEventHandler
	{
		// Token: 0x14000057 RID: 87
		// (add) Token: 0x060163E2 RID: 91106 RVA: 0x0088589C File Offset: 0x00883A9C
		// (remove) Token: 0x060163E3 RID: 91107 RVA: 0x008858D4 File Offset: 0x00883AD4
		public event EventHandler ClickPrevious;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x060163E4 RID: 91108 RVA: 0x0088590C File Offset: 0x00883B0C
		// (remove) Token: 0x060163E5 RID: 91109 RVA: 0x00885944 File Offset: 0x00883B44
		public event EventHandler ClickNext;

		// Token: 0x17006A33 RID: 27187
		// (get) Token: 0x060163E6 RID: 91110 RVA: 0x00885979 File Offset: 0x00883B79
		// (set) Token: 0x060163E7 RID: 91111 RVA: 0x00885990 File Offset: 0x00883B90
		public string GridViewId
		{
			get
			{
				return this.ViewState["GridViewId"] as string;
			}
			set
			{
				this.ViewState["GridViewId"] = value;
				this.gridViewControl = null;
			}
		}

		// Token: 0x17006A34 RID: 27188
		// (get) Token: 0x060163E8 RID: 91112 RVA: 0x008859AC File Offset: 0x00883BAC
		protected SPGridView GridViewControl
		{
			get
			{
				if (this.gridViewControl == null)
				{
					Control control = Menu.FindControlByWalking(this, this.GridViewId);
					if (control == null)
					{
						throw new ArgumentException(SPResource.GetString("ControlIdNotFound", new object[] { this.GridViewId }));
					}
					SPGridView spgridView = control as SPGridView;
					if (spgridView == null)
					{
						throw new ArgumentException(SPResource.GetString("ControlTypeIncorrect", new object[] { this.GridViewId, "SPGridView" }));
					}
					this.gridViewControl = spgridView;
				}
				return this.gridViewControl;
			}
		}

		// Token: 0x060163E9 RID: 91113 RVA: 0x00885A34 File Offset: 0x00883C34
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.GridViewControl != null && (this.PreviousPageLinkIsEnabled || this.NextPageLinkIsEnabled))
			{
				ULS.SendTraceTag(943224696U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPGridViewPager.Render() - GridViewControl.PageIndex={0}, .PageCount={1}, .LowestDataItemIndex={2}, .HighestDataItemIndex={3}", new object[]
				{
					this.GridViewControl.PageIndex.ToString(CultureInfo.InvariantCulture),
					this.GridViewControl.PageCount.ToString(CultureInfo.InvariantCulture),
					this.GridViewControl.LowestDataItemIndex.ToString(CultureInfo.InvariantCulture),
					this.GridViewControl.HighestDataItemIndex.ToString(CultureInfo.InvariantCulture)
				});
				output.Write("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr><td valign=\"center\">");
				this.RenderImage(output, this.PreviousPageLinkIsEnabled, SPGridViewPager.PreviousPageCommand, SPGridViewPager.PreviousImageUrl, "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif", SPResource.GetString("multipagesPreviousPage", new object[0]));
				output.Write("</td><td valign=\"center\" class=\"ms-listheaderlabel\" nowrap=\"nowrap\">");
				output.Write("&#160;");
				output.Write((this.GridViewControl.LowestDataItemIndex + 1).ToString(Thread.CurrentThread.CurrentCulture.NumberFormat));
				output.Write("-");
				output.Write((this.GridViewControl.HighestDataItemIndex + 1).ToString(Thread.CurrentThread.CurrentCulture.NumberFormat));
				output.Write("&#160;</td><td valign=\"center\">");
				this.RenderImage(output, this.NextPageLinkIsEnabled, SPGridViewPager.NextPageCommand, SPGridViewPager.NextImageUrl, "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif", SPResource.GetString("multipagesNextPage", new object[0]));
				output.Write("</td></tr></table>");
			}
		}

		// Token: 0x17006A35 RID: 27189
		// (get) Token: 0x060163EA RID: 91114 RVA: 0x00885BF8 File Offset: 0x00883DF8
		private bool PreviousPageLinkIsEnabled
		{
			get
			{
				return this.GridViewControl != null && this.GridViewControl.PageIndex > 0;
			}
		}

		// Token: 0x17006A36 RID: 27190
		// (get) Token: 0x060163EB RID: 91115 RVA: 0x00885C13 File Offset: 0x00883E13
		private bool NextPageLinkIsEnabled
		{
			get
			{
				return this.GridViewControl != null && this.GridViewControl.PageIndex < this.GridViewControl.PageCount - 1;
			}
		}

		// Token: 0x17006A37 RID: 27191
		// (get) Token: 0x060163EC RID: 91116 RVA: 0x00885C3C File Offset: 0x00883E3C
		private static string PreviousImageUrl
		{
			get
			{
				return string.Concat(new string[]
				{
					"/",
					SPUtility.ContextLayoutsFolder,
					"/",
					CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
					"/images/prev.gif"
				});
			}
		}

		// Token: 0x17006A38 RID: 27192
		// (get) Token: 0x060163ED RID: 91117 RVA: 0x00885C90 File Offset: 0x00883E90
		private static string NextImageUrl
		{
			get
			{
				return string.Concat(new string[]
				{
					"/",
					SPUtility.ContextLayoutsFolder,
					"/",
					CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
					"/images/next.gif"
				});
			}
		}

		// Token: 0x060163EE RID: 91118 RVA: 0x00885CE4 File Offset: 0x00883EE4
		private void RenderImage(HtmlTextWriter output, bool isEnabled, string postbackEventArgument, string enabledImageUrl, string disabledImageUrl, string toolTip)
		{
			string text = disabledImageUrl;
			if (isEnabled)
			{
				output.Write("<a href=\"#\" onclick=\"");
				output.Write(this.Page.ClientScript.GetPostBackEventReference(this, postbackEventArgument));
				output.Write("; return false;\">");
				text = enabledImageUrl;
			}
			output.Write("<img src=\"");
			output.Write(text);
			output.Write("\" border=\"0\" alt=\"");
			output.Write(SPEncode.HtmlEncode(toolTip));
			output.Write("\"/>");
			if (isEnabled)
			{
				output.Write("</a>");
			}
		}

		// Token: 0x060163EF RID: 91119 RVA: 0x00885D6B File Offset: 0x00883F6B
		protected virtual void OnClickPrevious(EventArgs args)
		{
			if (this.GridViewControl != null)
			{
				this.GridViewControl.PageIndex--;
			}
			if (this.ClickPrevious != null)
			{
				this.ClickPrevious(this, args);
			}
		}

		// Token: 0x060163F0 RID: 91120 RVA: 0x00885D9D File Offset: 0x00883F9D
		protected virtual void OnClickNext(EventArgs args)
		{
			if (this.GridViewControl != null)
			{
				this.GridViewControl.PageIndex++;
			}
			if (this.ClickNext != null)
			{
				this.ClickNext(this, args);
			}
		}

		// Token: 0x060163F1 RID: 91121 RVA: 0x00885DD0 File Offset: 0x00883FD0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == null)
			{
				throw new ArgumentNullException("eventArgument");
			}
			EventArgs e = new EventArgs();
			if (eventArgument.ToLower(CultureInfo.InvariantCulture) == SPGridViewPager.PreviousPageCommand)
			{
				this.OnClickPrevious(e);
				return;
			}
			if (eventArgument.ToLower(CultureInfo.InvariantCulture) == SPGridViewPager.NextPageCommand)
			{
				this.OnClickNext(e);
			}
		}

		// Token: 0x0400E3B2 RID: 58290
		private static readonly string PreviousPageCommand = "previouspage";

		// Token: 0x0400E3B3 RID: 58291
		private static readonly string NextPageCommand = "nextpage";

		// Token: 0x0400E3B6 RID: 58294
		private SPGridView gridViewControl;
	}
}
