using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RecentChangesIterator : TemplateBasedControl
{
	private const int NUMRECENTCHANGES = 5;

	internal static readonly Guid WikiPagesUseIndexForOrderByKillSwitch = new Guid("f642d635-6f83-467e-8f91-85a62750b25a");

	protected override string DefaultTemplateName
	{
		get
		{
			if (Version < 15)
			{
				return "RecentChangesIteratorV4";
			}
			return "RecentChangesIterator";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (ControlTemplate == null)
		{
			throw new ArgumentException(SPResource.GetString("MissingControlTemplate"));
		}
		if (base.RenderContext.IsWebWelcomePage || WikiEditPage.IsWikiAsyncPostback(Page))
		{
			Visible = false;
			return;
		}
		SPList list = base.RenderContext.List;
		try
		{
			string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath);
			int length = decodedUrlOrDefault.Length;
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = 5u;
			sPQuery.ViewAttributes = "Scope=\"Recursive\"";
			sPQuery.ViewFieldsOnly = true;
			sPQuery.ViewFields = "<FieldRef Name=\"FileRef\" />";
			if (SPKillSwitch.IsActivated(WikiPagesUseIndexForOrderByKillSwitch, "3/10/2017", "WEX_WikiPagesUseIndexForOrderByKillSwitch"))
			{
				sPQuery.Query = "\r\n<OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\"></OrderBy>\r\n<Where>\r\n    <Geq>\r\n        <FieldRef Name=\"Modified\" />\r\n        <Value Type=\"DateTime\">1900-01-01T00:00:00Z</Value>\r\n     </Geq>\r\n</Where>";
			}
			else
			{
				sPQuery.Query = "<OrderBy><FieldRef Ascending = \"FALSE\"  Name=\"Modified\" /></OrderBy>";
			}
			SPListItemCollection items = list.GetItems(sPQuery);
			foreach (SPListItem item in items)
			{
				if (!(item["FileRef"] is string text) || text.Length < length + 1)
				{
					continue;
				}
				string url = text.Substring(length + 1);
				string text2 = SPUtility.StripUrlFileExtension(url);
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				TemplateContainer templateContainer = new TemplateContainer();
				Controls.Add(templateContainer);
				ControlTemplate.InstantiateIn(templateContainer);
				HyperLink hyperLink = (HyperLink)templateContainer.FindControl("RecentChange");
				if (hyperLink != null)
				{
					hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(text, allowHashParameter: true);
					hyperLink.Text = "<span class=\"additional-background\"><span class=\"menu-item-text\">" + SPHttpUtility.HtmlEncode(text2) + "</span></span>";
					if (DeltaPage.IsRenderingDelta(Page))
					{
						hyperLink.Attributes["onclick"] = "return STSNavigate(this.href);";
					}
				}
			}
		}
		catch (SPException)
		{
			TemplateContainer templateContainer2 = new TemplateContainer();
			Controls.Add(templateContainer2);
			ControlTemplate.InstantiateIn(templateContainer2);
			HyperLink hyperLink2 = (HyperLink)templateContainer2.FindControl("RecentChange");
			if (hyperLink2 != null)
			{
				hyperLink2.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("DefaultError"));
			}
		}
	}
}
