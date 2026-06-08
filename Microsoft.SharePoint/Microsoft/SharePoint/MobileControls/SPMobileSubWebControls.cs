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
	// Token: 0x020026A5 RID: 9893
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileSubWebControls : SPMobileComponent
	{
		// Token: 0x06017E40 RID: 97856 RVA: 0x0090AD28 File Offset: 0x00908F28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			foreach (object obj in this.webcollection)
			{
				SPWeb spweb = (SPWeb)obj;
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
						ImageUrl = this.ItemStsIconUrl,
						BreakAfter = false
					});
					spmobileControlContainer.Controls.Add(new SPMobileNoBreakSpace());
					spmobileControlContainer.Controls.Add(link);
					this.Controls.Add(spmobileControlContainer);
				}
			}
		}

		// Token: 0x17007373 RID: 29555
		// (get) Token: 0x06017E41 RID: 97857 RVA: 0x0090AEA0 File Offset: 0x009090A0
		private string ItemStsIconUrl
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/mblsiteworkspace.gif";
			}
		}

		// Token: 0x17007374 RID: 29556
		// (get) Token: 0x06017E42 RID: 97858 RVA: 0x0090AEB6 File Offset: 0x009090B6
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

		// Token: 0x0400F347 RID: 62279
		private SPWebCollection m_webcollection;
	}
}
