using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200232F RID: 9007
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class RecentChangesIterator : TemplateBasedControl
	{
		// Token: 0x17006968 RID: 26984
		// (get) Token: 0x0601619B RID: 90523 RVA: 0x00874960 File Offset: 0x00872B60
		protected override string DefaultTemplateName
		{
			get
			{
				if (this.Version < 15)
				{
					return "RecentChangesIteratorV4";
				}
				return "RecentChangesIterator";
			}
		}

		// Token: 0x0601619C RID: 90524 RVA: 0x00874978 File Offset: 0x00872B78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException(SPResource.GetString("MissingControlTemplate", new object[0]));
			}
			if (base.RenderContext.IsWebWelcomePage || WikiEditPage.IsWikiAsyncPostback(this.Page))
			{
				this.Visible = false;
				return;
			}
			SPList list = base.RenderContext.List;
			try
			{
				string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath);
				int length = decodedUrlOrDefault.Length;
				SPQuery spquery = new SPQuery();
				spquery.RowLimit = 5U;
				spquery.ViewAttributes = "Scope=\"Recursive\"";
				spquery.ViewFieldsOnly = true;
				spquery.ViewFields = "<FieldRef Name=\"FileRef\" />";
				if (SPKillSwitch.IsActivated(RecentChangesIterator.WikiPagesUseIndexForOrderByKillSwitch, "3/10/2017", "WEX_WikiPagesUseIndexForOrderByKillSwitch"))
				{
					spquery.Query = "\r\n<OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\"></OrderBy>\r\n<Where>\r\n    <Geq>\r\n        <FieldRef Name=\"Modified\" />\r\n        <Value Type=\"DateTime\">1900-01-01T00:00:00Z</Value>\r\n     </Geq>\r\n</Where>";
				}
				else
				{
					spquery.Query = "<OrderBy><FieldRef Ascending = \"FALSE\"  Name=\"Modified\" /></OrderBy>";
				}
				SPListItemCollection items = list.GetItems(spquery);
				foreach (object obj in items)
				{
					SPListItem splistItem = (SPListItem)obj;
					string text = splistItem["FileRef"] as string;
					if (text != null && text.Length >= length + 1)
					{
						string text2 = text.Substring(length + 1);
						string text3 = SPUtility.StripUrlFileExtension(text2);
						if (!string.IsNullOrEmpty(text3))
						{
							TemplateContainer templateContainer = new TemplateContainer();
							this.Controls.Add(templateContainer);
							this.ControlTemplate.InstantiateIn(templateContainer);
							HyperLink hyperLink = (HyperLink)templateContainer.FindControl("RecentChange");
							if (hyperLink != null)
							{
								hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(text, true);
								hyperLink.Text = "<span class=\"additional-background\"><span class=\"menu-item-text\">" + SPHttpUtility.HtmlEncode(text3) + "</span></span>";
								if (DeltaPage.IsRenderingDelta(this.Page))
								{
									hyperLink.Attributes["onclick"] = "return STSNavigate(this.href);";
								}
							}
						}
					}
				}
			}
			catch (SPException)
			{
				TemplateContainer templateContainer2 = new TemplateContainer();
				this.Controls.Add(templateContainer2);
				this.ControlTemplate.InstantiateIn(templateContainer2);
				HyperLink hyperLink2 = (HyperLink)templateContainer2.FindControl("RecentChange");
				if (hyperLink2 != null)
				{
					hyperLink2.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("DefaultError", new object[0]));
				}
			}
		}

		// Token: 0x0400E2CC RID: 58060
		private const int NUMRECENTCHANGES = 5;

		// Token: 0x0400E2CD RID: 58061
		internal static readonly Guid WikiPagesUseIndexForOrderByKillSwitch = new Guid("f642d635-6f83-467e-8f91-85a62750b25a");
	}
}
