using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileParentWebControls : SPMobileComponent
{
	private string ItemMobileSiteContentIcon => "/" + SPUtility.ContextLayoutsFolder + "/images/mblsitecontent.gif";

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPWeb sPWeb = null;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				SPWeb parentWeb = SPContext.Current.Web.ParentWeb;
				if (parentWeb != null && parentWeb.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					sPWeb = parentWeb;
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		if (sPWeb != null)
		{
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			string text = sPWeb.Title;
			if (!Thread.CurrentThread.CurrentUICulture.Equals(currentUICulture) || !Thread.CurrentThread.CurrentCulture.Equals(currentCulture))
			{
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
			if (NeedEllipsisRendering)
			{
				text = GetEllipsisString(sPWeb.Title);
			}
			Link link = new Link();
			link.Text = text;
			link.NavigateUrl = SPMobileUtility.AppendMobileQueryString(SPHttpUtility.UrlPathEncode(sPWeb.Url, allowHashParameter: true, encodeUnicodeCharacters: true), redirectToMobilePage: true);
			link.BreakAfter = BreakAfter;
			Link child = link;
			SPMobileControlContainer sPMobileControlContainer = new SPMobileControlContainer();
			sPMobileControlContainer.Controls.Add(new Image
			{
				ImageUrl = ItemMobileSiteContentIcon,
				BreakAfter = false
			});
			sPMobileControlContainer.Controls.Add(new SPMobileNoBreakSpace());
			sPMobileControlContainer.Controls.Add(child);
			Controls.Add(sPMobileControlContainer);
			SPMobileUtility.AddDefaultSeparator(Controls);
		}
	}
}
