using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200223F RID: 8767
	[ToolboxData("<{0}:RssLink runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class RssLink : SPControl
	{
		// Token: 0x06015806 RID: 88070 RVA: 0x00842704 File Offset: 0x00840904
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("RssLink Control Render"))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				if (contextWeb.AllowRssFeeds)
				{
					SPContext spcontext = SPContext.Current;
					Guid guid = spcontext.ListId;
					SPList splist = null;
					if (contextWeb.WebTemplateId == 9 && guid == Guid.Empty)
					{
						SPDemotedFieldKey spdemotedFieldKey = new SPDemotedFieldKey("PostList");
						if (spcontext.ItemFromPage.ContainsKey(spdemotedFieldKey))
						{
							string text = spcontext.ItemFromPage[spdemotedFieldKey] as string;
							splist = contextWeb.Lists.ItemByInternalName(text, false);
						}
						if (splist == null)
						{
							foreach (object obj in contextWeb.Lists)
							{
								SPList splist2 = (SPList)obj;
								if (splist2.BaseTemplate == SPListTemplateType.Posts)
								{
									splist = splist2;
									break;
								}
							}
						}
						if (splist != null)
						{
							guid = splist.ID;
						}
					}
					string text2;
					if (guid != Guid.Empty)
					{
						SPList splist3 = ((splist != null) ? splist : spcontext.List);
						if (!splist3.AllowRssFeeds)
						{
							return;
						}
						text2 = splist3.Title;
					}
					else
					{
						text2 = contextWeb.Title;
					}
					output.Write("<link rel=\"alternate\" type=\"application/rss+xml\" title=\"");
					output.Write(SPHttpUtility.HtmlEncode(text2));
					output.Write("\" href=\"");
					if (guid != Guid.Empty)
					{
						output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("listfeed.aspx"), true, true)));
						output.Write("?List=");
						output.Write(SPHttpUtility.UrlKeyValueEncode(guid.ToString()));
					}
					else
					{
						output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("sitefeed.aspx"), true, true)));
					}
					output.WriteLine("\" />");
				}
			}
		}
	}
}
