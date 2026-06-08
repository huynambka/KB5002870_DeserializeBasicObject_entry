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
public class SPMobileSubWebControls : SPMobileComponent
{
	private SPWebCollection m_webcollection;

	private string ItemStsIconUrl => "/" + SPUtility.ContextLayoutsFolder + "/images/mblsiteworkspace.gif";

	private SPWebCollection webcollection
	{
		get
		{
			if (m_webcollection == null && SPContext.Current.Web != null)
			{
				m_webcollection = SPContext.Current.Web.GetSubwebsForCurrentUser();
			}
			return m_webcollection;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		foreach (SPWeb item in webcollection)
		{
			if (item != null)
			{
				CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
				CultureInfo currentCulture = CultureInfo.CurrentCulture;
				string text = item.Title;
				if (!Thread.CurrentThread.CurrentUICulture.Equals(currentUICulture) || !Thread.CurrentThread.CurrentCulture.Equals(currentCulture))
				{
					Thread.CurrentThread.CurrentUICulture = currentUICulture;
					Thread.CurrentThread.CurrentCulture = currentCulture;
				}
				if (NeedEllipsisRendering)
				{
					text = GetEllipsisString(item.Title);
				}
				Link link = new Link();
				link.Text = text;
				link.NavigateUrl = SPMobileUtility.AppendMobileQueryString(SPHttpUtility.UrlPathEncode(item.Url, allowHashParameter: true, encodeUnicodeCharacters: true), redirectToMobilePage: true);
				link.BreakAfter = BreakAfter;
				Link child = link;
				SPMobileControlContainer sPMobileControlContainer = new SPMobileControlContainer();
				sPMobileControlContainer.Controls.Add(new Image
				{
					ImageUrl = ItemStsIconUrl,
					BreakAfter = false
				});
				sPMobileControlContainer.Controls.Add(new SPMobileNoBreakSpace());
				sPMobileControlContainer.Controls.Add(child);
				Controls.Add(sPMobileControlContainer);
			}
		}
	}
}
