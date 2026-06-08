using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePostsDispFormNavigation : SPMobileDispFormNavigation
{
	private int? m_postId;

	public override SPList List
	{
		get
		{
			if (PostId != -1)
			{
				return MoblogUtility.GetPostsList(MobileContext);
			}
			return base.List;
		}
	}

	protected override string PageFileName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "disppost.aspx";
		}
	}

	public override string Text
	{
		get
		{
			if (PostId == -1)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string fieldName = "Title";
				if (SPMobileUtility.IsValidField(Item, fieldName))
				{
					return Convert.ToString(Item[fieldName], invariantCulture);
				}
				return SPResource.GetString("NoTitle");
			}
			return base.Text;
		}
		set
		{
			base.Text = value;
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (PostId == -1)
			{
				return base.DisplayNavigation;
			}
			SPListItem itemByIdSelectedFields = List.GetItemByIdSelectedFields(PostId, "PermMask");
			return AllowView(itemByIdSelectedFields);
		}
	}

	private int PostId
	{
		get
		{
			if (!m_postId.HasValue)
			{
				m_postId = MoblogUtility.GetPostId();
			}
			return m_postId.Value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string urlWithListId = SPMobileUtility.GetUrlWithListId(PageFileName, List);
		if (!string.IsNullOrEmpty(urlWithListId))
		{
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(Context, "PID");
			if (!string.IsNullOrEmpty(urlKeyValue))
			{
				return SPMobileUtility.AppendItemQueryString(urlWithListId, urlKeyValue);
			}
			if (ListItem != null)
			{
				return SPMobileUtility.AppendListItemId(urlWithListId, ListItem, SharePointContext);
			}
		}
		return base.GenerateUrl();
	}
}
