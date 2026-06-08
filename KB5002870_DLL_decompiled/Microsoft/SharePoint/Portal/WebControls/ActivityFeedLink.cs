using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ActivityFeedLink : Control
{
	public bool Consolidated
	{
		get
		{
			object obj = ViewState["Consolidated"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["Consolidated"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		SPContext current = SPContext.Current;
		if (current == null || current.Web == null)
		{
			return;
		}
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(current.Web.ServerRelativeUrl);
		if (!current.Web.ServerRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			stringBuilder.Append("/");
		}
		stringBuilder.Append("_layouts/activityfeed.aspx?");
		if (Consolidated)
		{
			stringBuilder.Append("consolidated=true");
			flag = true;
		}
		else if (Page is IPersonalPage { Profile: not null } personalPage)
		{
			stringBuilder.Append("consolidated=false");
			stringBuilder.Append("&publisher=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode((string)personalPage.Profile["AccountName"].Value));
			flag = true;
		}
		if (flag)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Rel, "alternate", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Type, "application/atom+xml", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.UrlPathEncode(stringBuilder.ToString(), false), fEncode: true);
			if (Consolidated)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Title, StringResourceManager.GetString((LocStringId)1), fEncode: true);
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Title, StringResourceManager.GetString((LocStringId)2), fEncode: true);
			}
			output.RenderBeginTag(HtmlTextWriterTag.Link);
			output.RenderEndTag();
		}
	}
}
