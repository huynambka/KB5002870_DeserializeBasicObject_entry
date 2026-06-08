using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EditPageHyperLink : HyperLink
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I8
		base.OnPreRender(e);
		if (0 != (ConsoleNode.CurrentState(Page) & AuthoringStates.InEditModeTrue) || (long)(ConsoleNode.CurrentPermissions().ListItemPermissions & 4) != 4)
		{
			Visible = false;
			return;
		}
		HttpContext current = HttpContext.Current;
		HttpRequest request = current.Request;
		if (request != null)
		{
			NameValueCollection queryString = request.QueryString;
			NameValueCollection nameValueCollection = AppendControlAndDisplayQueryParameters(queryString);
			StringBuilder stringBuilder = new StringBuilder(SPContext.Current.ListItemServerRelativeUrl);
			stringBuilder.Append("?");
			string[] allKeys = nameValueCollection.AllKeys;
			foreach (string text in allKeys)
			{
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(nameValueCollection[text]));
				stringBuilder.Append("&");
			}
			stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
			base.NavigateUrl = SPHttpUtility.UrlPathEncode(stringBuilder.ToString(), true);
		}
	}

	private static NameValueCollection AppendControlAndDisplayQueryParameters(NameValueCollection queryParams)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		bool flag = false;
		bool flag2 = false;
		if (queryParams != null)
		{
			string[] allKeys = queryParams.AllKeys;
			foreach (string text in allKeys)
			{
				if (text != null)
				{
					string value = queryParams[text];
					if (text.Equals("ControlMode", StringComparison.OrdinalIgnoreCase))
					{
						value = "Edit";
						flag = true;
					}
					else if (text.Equals("DisplayMode", StringComparison.OrdinalIgnoreCase))
					{
						value = "Design";
						flag2 = true;
					}
					nameValueCollection[text] = value;
				}
			}
			if (!flag)
			{
				nameValueCollection["ControlMode"] = "Edit";
			}
			if (!flag2)
			{
				nameValueCollection["DisplayMode"] = "Design";
			}
		}
		return nameValueCollection;
	}
}
