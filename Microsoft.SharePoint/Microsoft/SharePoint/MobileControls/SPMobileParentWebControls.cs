using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A4 RID: 9892
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileParentWebControls : SPMobileComponent
	{
		// Token: 0x06017E3D RID: 97853 RVA: 0x0090AB90 File Offset: 0x00908D90
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPWeb spweb = null;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPWeb parentWeb = SPContext.Current.Web.ParentWeb;
					if (parentWeb != null && parentWeb.DoesUserHavePermissions(SPBasePermissions.Open))
					{
						spweb = parentWeb;
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			if (spweb != null)
			{
				CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
				CultureInfo currentCulture = CultureInfo.CurrentCulture;
				string text = spweb.Title;
				if (!Thread.CurrentThread.CurrentUICulture.Equals(currentUICulture) || !Thread.CurrentThread.CurrentCulture.Equals(currentCulture))
				{
					Thread.CurrentThread.CurrentUICulture = currentUICulture;
					Thread.CurrentThread.CurrentCulture = currentCulture;
				}
				if (this.NeedEllipsisRendering)
				{
					text = this.GetEllipsisString(spweb.Title);
				}
				Link link = new Link
				{
					Text = text,
					NavigateUrl = SPMobileUtility.AppendMobileQueryString(SPHttpUtility.UrlPathEncode(spweb.Url, true, true), true),
					BreakAfter = this.BreakAfter
				};
				SPMobileControlContainer spmobileControlContainer = new SPMobileControlContainer();
				spmobileControlContainer.Controls.Add(new Image
				{
					ImageUrl = this.ItemMobileSiteContentIcon,
					BreakAfter = false
				});
				spmobileControlContainer.Controls.Add(new SPMobileNoBreakSpace());
				spmobileControlContainer.Controls.Add(link);
				this.Controls.Add(spmobileControlContainer);
				SPMobileUtility.AddDefaultSeparator(this.Controls);
			}
		}

		// Token: 0x17007372 RID: 29554
		// (get) Token: 0x06017E3E RID: 97854 RVA: 0x0090AD08 File Offset: 0x00908F08
		private string ItemMobileSiteContentIcon
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/mblsitecontent.gif";
			}
		}
	}
}
