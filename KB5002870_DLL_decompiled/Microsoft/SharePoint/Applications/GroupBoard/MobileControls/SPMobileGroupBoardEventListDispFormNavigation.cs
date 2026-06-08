using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardEventListDispFormNavigation : SPMobileDispFormNavigation
{
	protected override string TextLengthLimitKey
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_VIEW)
			{
				return "mobile_fieldtextlimitforview";
			}
			return base.TextLengthLimitKey;
		}
	}

	protected override bool IsEllipsisRenderingText => true;

	public override string Text
	{
		get
		{
			string text = base.Text;
			if (string.IsNullOrEmpty(text))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text2 = "Title";
				if (!SPMobileUtility.IsValidField(Item, text2))
				{
					text2 = "LinkTitle";
					if (!SPMobileUtility.IsValidField(Item, text2))
					{
						text2 = string.Empty;
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text = Convert.ToString(Item[text2], invariantCulture);
					if (NeedEllipsisRendering)
					{
						text = GetEllipsisString(text);
					}
				}
				else
				{
					text = SPResource.GetString("MobileListItemNoTitle");
				}
				string fieldName = "Location";
				string text3 = (SPMobileUtility.IsValidField(Item, fieldName) ? Convert.ToString(Item[fieldName], invariantCulture) : string.Empty);
				if (!string.IsNullOrEmpty(text3))
				{
					if (NeedEllipsisRendering)
					{
						text3 = GetEllipsisString(text3);
					}
					string format = SPResource.GetString("MobileSRPersonalViewLinkFormat");
					text = string.Format(invariantCulture, format, new object[2] { text, text3 });
				}
			}
			return text;
		}
		set
		{
			base.Text = value;
		}
	}

	protected override string PageFileName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "dispsr.aspx";
		}
	}

	protected override bool DisplayNavigation => true;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string text = SPMobileUtility.GetUrlWithListId(PageFileName, List);
		if (!string.IsNullOrEmpty(text))
		{
			if (View != null)
			{
				text = SPMobileUtility.AppendViewQueryString(text, View.ID);
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string itemId = Convert.ToString(Item["Id"], invariantCulture);
			text = SPMobileUtility.AppendItemQueryString(text, itemId);
			text = GroupBoardMobileUtility.AppendDate(text, GroupBoardMobileUtility.GetCurrentDate());
			if (!SPUtility.IsAnonymousAccess)
			{
				int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
				text = GroupBoardMobileUtility.AppendUserId(text, Convert.ToString(currentUserId, invariantCulture));
			}
		}
		else
		{
			text = base.GenerateUrl();
		}
		return text;
	}
}
