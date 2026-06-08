using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileWhereaboutSharedComponent : SPMobileComponent
{
	private SPListItem m_loginUserItem;

	private WhereaboutsWebPart m_topPageWhereaboutsWebPart;

	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "__Whereabout_SharedComponent";
		}
	}

	internal SPListItem LoginUserItem
	{
		get
		{
			if (m_loginUserItem == null && View != null)
			{
				string text = string.Empty;
				foreach (string viewField in View.ViewFields)
				{
					text = text + "<FieldRef Name=\"" + viewField + "\"/>";
				}
				string text3 = "Whereabout";
				text = text + "<FieldRef Name=\"" + text3 + "\"/>";
				m_loginUserItem = GroupBoardMobileUtility.GetLoginUserItem(List, text, Web);
			}
			return m_loginUserItem;
		}
	}

	internal WhereaboutsWebPart TopPageWhereaboutsWebPart
	{
		get
		{
			if (m_topPageWhereaboutsWebPart == null)
			{
				m_topPageWhereaboutsWebPart = GroupBoardUtility.TopPageWhereaboutsWebPart;
			}
			return m_topPageWhereaboutsWebPart;
		}
	}
}
