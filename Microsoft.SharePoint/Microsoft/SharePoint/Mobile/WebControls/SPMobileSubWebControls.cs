using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C8 RID: 9672
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSubWebControls : SPMobileComponent
	{
		// Token: 0x06017960 RID: 96608 RVA: 0x008F9ABC File Offset: 0x008F7CBC
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			bool flag = false;
			foreach (object obj in this.webcollection)
			{
				SPWeb spweb = (SPWeb)obj;
				if (!spweb.IsAppWeb)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				SPMobileLabel spmobileLabel = new SPMobileLabel();
				spmobileLabel.Text = (string)HttpContext.GetGlobalResourceObject("wss", "allapps_sites", CultureInfo.CurrentUICulture);
				SPMobilePanel spmobilePanel = new SPMobilePanel();
				spmobilePanel.CssClass = "mb-lists-group-panel";
				spmobilePanel.Controls.Add(spmobileLabel);
				this.Controls.Add(spmobilePanel);
				foreach (object obj2 in this.webcollection)
				{
					SPWeb spweb2 = (SPWeb)obj2;
					if (spweb2 != null && !spweb2.IsAppWeb)
					{
						CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
						CultureInfo currentCulture = CultureInfo.CurrentCulture;
						string text = spweb2.Title;
						if (!Thread.CurrentThread.CurrentUICulture.Equals(currentUICulture) || !Thread.CurrentThread.CurrentCulture.Equals(currentCulture))
						{
							Thread.CurrentThread.CurrentUICulture = currentUICulture;
							Thread.CurrentThread.CurrentCulture = currentCulture;
						}
						if (this.NeedEllipsisRendering)
						{
							text = this.GetEllipsisString(spweb2.Title);
						}
						SPMobileStripLink spmobileStripLink = new SPMobileStripLink
						{
							Text = text,
							NavigateUrl = SPMobileUtility.AppendMobileQueryString(SPHttpUtility.UrlPathEncode(spweb2.Url, true, true), true),
							ImageUrl = this.ItemStsIconUrl
						};
						this.Controls.Add(new LiteralControl("<div class=\"mb-lists-list-panel\">"));
						this.Controls.Add(spmobileStripLink);
						this.Controls.Add(new LiteralControl("</div>"));
					}
				}
			}
		}

		// Token: 0x17007134 RID: 28980
		// (get) Token: 0x06017961 RID: 96609 RVA: 0x008F9CDC File Offset: 0x008F7EDC
		private string ItemStsIconUrl
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_siteworkspace.png";
			}
		}

		// Token: 0x17007135 RID: 28981
		// (get) Token: 0x06017962 RID: 96610 RVA: 0x008F9CF2 File Offset: 0x008F7EF2
		private SPWebCollection webcollection
		{
			get
			{
				if (this.m_webcollection == null && SPContext.Current.Web != null)
				{
					this.m_webcollection = SPContext.Current.Web.GetSubwebsForCurrentUser();
				}
				return this.m_webcollection;
			}
		}

		// Token: 0x0400F262 RID: 62050
		private SPWebCollection m_webcollection;
	}
}
