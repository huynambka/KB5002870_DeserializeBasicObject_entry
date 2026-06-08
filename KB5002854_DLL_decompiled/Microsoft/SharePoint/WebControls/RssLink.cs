using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:RssLink runat=\"server\" />")]
public sealed class RssLink : SPControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("RssLink Control Render"))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (!contextWeb.AllowRssFeeds)
			{
				return;
			}
			SPContext current = SPContext.Current;
			Guid guid = current.ListId;
			SPList sPList = null;
			if (contextWeb.WebTemplateId == 9 && guid == Guid.Empty)
			{
				SPDemotedFieldKey key = new SPDemotedFieldKey("PostList");
				if (current.ItemFromPage.ContainsKey(key))
				{
					string strInternalName = current.ItemFromPage[key] as string;
					sPList = contextWeb.Lists.ItemByInternalName(strInternalName, bThrowException: false);
				}
				if (sPList == null)
				{
					foreach (SPList list in contextWeb.Lists)
					{
						if (list.BaseTemplate == SPListTemplateType.Posts)
						{
							sPList = list;
							break;
						}
					}
				}
				if (sPList != null)
				{
					guid = sPList.ID;
				}
			}
			string title;
			if (guid != Guid.Empty)
			{
				SPList sPList3 = ((sPList != null) ? sPList : current.List);
				if (!sPList3.AllowRssFeeds)
				{
					return;
				}
				title = sPList3.Title;
			}
			else
			{
				title = contextWeb.Title;
			}
			output.Write("<link rel=\"alternate\" type=\"application/rss+xml\" title=\"");
			output.Write(SPHttpUtility.HtmlEncode(title));
			output.Write("\" href=\"");
			if (guid != Guid.Empty)
			{
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("listfeed.aspx"), allowHashParameter: true, encodeUnicodeCharacters: true)));
				output.Write("?List=");
				output.Write(SPHttpUtility.UrlKeyValueEncode(guid.ToString()));
			}
			else
			{
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("sitefeed.aspx"), allowHashParameter: true, encodeUnicodeCharacters: true)));
			}
			output.WriteLine("\" />");
		}
	}
}
