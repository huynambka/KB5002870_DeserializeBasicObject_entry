using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WikiEditItemButton : EditItemButton
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.List == null || base.ListItem == null || base.ItemContext.FormContext.IsFolder)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	public override string RedirectUrl => string.Empty;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page is WikiEditPage)
		{
			return;
		}
		SPContext current = SPContext.Current;
		if (current.ContextPageInfo != null && !current.ContextPageInfo.GhostedPage && base.ListItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
		{
			string urlEncodedUrl = null;
			SPListItem listItem = base.ListItem;
			if (listItem.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems))
			{
				urlEncodedUrl = Utility.MakeLayoutsServerRelative("reghost.aspx");
				urlEncodedUrl = urlEncodedUrl + "?Url=" + SPHttpUtility.UrlKeyValueEncode(SPResourcePath.GetDecodedUrlOrDefault(listItem.File.ServerRelativePath));
				urlEncodedUrl = urlEncodedUrl + "&Source=" + SPHttpUtility.UrlPathEncode(listItem.File.ServerRelativeUrl, allowHashParameter: false);
				urlEncodedUrl = SPHttpUtility.UrlPathEncode(urlEncodedUrl, allowHashParameter: false);
			}
			string script = WikiEditPage.BuildRevertContentStreamStatusScript(urlEncodedUrl);
			SPPageContentManager.RegisterStartupScript(this, typeof(WikiEditItemButton), "customizedPageWarning", script);
		}
	}
}
