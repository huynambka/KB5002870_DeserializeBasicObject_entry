using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002408 RID: 9224
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WikiReportIterator : TemplateBasedControl
	{
		// Token: 0x17006CAB RID: 27819
		// (get) Token: 0x06016ABD RID: 92861 RVA: 0x008A8EBC File Offset: 0x008A70BC
		protected override string DefaultTemplateName
		{
			get
			{
				return "WikiReportIterator";
			}
		}

		// Token: 0x17006CAC RID: 27820
		// (get) Token: 0x06016ABE RID: 92862 RVA: 0x008A8EC3 File Offset: 0x008A70C3
		// (set) Token: 0x06016ABF RID: 92863 RVA: 0x008A8ECB File Offset: 0x008A70CB
		public string NumPages
		{
			get
			{
				return this.m_strNumPages;
			}
			set
			{
				this.m_strNumPages = value;
			}
		}

		// Token: 0x17006CAD RID: 27821
		// (get) Token: 0x06016AC0 RID: 92864 RVA: 0x008A8ED4 File Offset: 0x008A70D4
		// (set) Token: 0x06016AC1 RID: 92865 RVA: 0x008A8EDC File Offset: 0x008A70DC
		public string DataSource
		{
			get
			{
				return this.m_dataSource;
			}
			set
			{
				this.m_dataSource = value;
			}
		}

		// Token: 0x06016AC2 RID: 92866 RVA: 0x008A8EE8 File Offset: 0x008A70E8
		private int GetNumPages()
		{
			int? num = SPRequestParameterUtility.TryGetValue<int?>(this.Context.Request, "NumPages");
			if (num != null)
			{
				return num.Value;
			}
			string numPages = this.NumPages;
			if (!string.IsNullOrEmpty(numPages))
			{
				try
				{
					return int.Parse(numPages, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
				return 25;
			}
			return 25;
		}

		// Token: 0x06016AC3 RID: 92867 RVA: 0x008A8F60 File Offset: 0x008A7160
		private ArrayList GetPages(string dataSource, int numPages)
		{
			ArrayList arrayList = null;
			if (string.IsNullOrEmpty(dataSource))
			{
				arrayList = null;
			}
			else if (string.Compare(dataSource, "recentchanges", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				arrayList = this.GetRecentChanges(numPages);
			}
			else if (string.Compare(dataSource, "orphanedpages", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				arrayList = this.GetOrphanedPages(numPages);
			}
			return arrayList;
		}

		// Token: 0x06016AC4 RID: 92868 RVA: 0x008A8FAC File Offset: 0x008A71AC
		private ArrayList GetRecentChanges(int numPages)
		{
			SPQuery spquery = new SPQuery();
			if (SPKillSwitch.IsActivated(RecentChangesIterator.WikiPagesUseIndexForOrderByKillSwitch, "3/10/2017", "WEX_WikiPagesUseIndexForOrderByKillSwitch"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\n<View Scope=\"RecursiveAll\">\r\n    <RowLimit Paged=\"TRUE\">");
				stringBuilder.Append(numPages);
				stringBuilder.Append("\r\n    </RowLimit>\r\n    <ViewFields>\r\n        <FieldRef Name=\"FileRef\" />\r\n        <FieldRef Name=\"Modified\" />\r\n        <FieldRef Name=\"Editor\" />\r\n        <FieldRef Name=\"SortBehavior\" />\r\n    </ViewFields>\r\n    <Query>\r\n        <OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\">\r\n        </OrderBy>\r\n        <Where>\r\n            <Geq>\r\n                <FieldRef Name=\"Modified\" />\r\n                <Value Type=\"DateTime\">1900-01-01T00:00:00Z</Value>\r\n            </Geq>\r\n        </Where>\r\n    </Query>\r\n</View>");
				spquery.ViewXml = stringBuilder.ToString();
				spquery.DatesInUtc = true;
			}
			else
			{
				spquery = this.GetSPQueryForGetRecentChanges(numPages);
			}
			SPListItemCollection items = base.RenderContext.List.GetItems(spquery);
			ArrayList arrayList = new ArrayList();
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (splistItem.SortType == SPFileSystemObjectType.File)
				{
					arrayList.Add(splistItem);
				}
			}
			return arrayList;
		}

		// Token: 0x06016AC5 RID: 92869 RVA: 0x008A908C File Offset: 0x008A728C
		private SPQuery GetSPQueryForGetRecentChanges(int numPages)
		{
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = (uint)numPages;
			spquery.ViewAttributes = "Scope=\"Recursive\"";
			spquery.ViewFieldsOnly = true;
			spquery.ViewFields = "<FieldRef Name=\"FileRef\" /><FieldRef Name=\"Modified\" /><FieldRef Name=\"Editor\" /><FieldRef Name=\"SortBehavior\" />";
			spquery.Query = "<OrderBy><FieldRef Ascending = \"FALSE\"  Name=\"Modified\" /></OrderBy>";
			spquery.DatesInUtc = true;
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(22819539U), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Following SPQuery is being returned {0}", new object[] { spquery.Query.ToString() });
			return spquery;
		}

		// Token: 0x06016AC6 RID: 92870 RVA: 0x008A9108 File Offset: 0x008A7308
		private ArrayList GetOrphanedPages(int numPages)
		{
			ArrayList arrayList = new ArrayList();
			SPList list = base.RenderContext.List;
			SPListItemCollection items = list.GetItems(new SPQuery
			{
				ViewAttributes = "Scope=\"Recursive\"",
				DatesInUtc = true
			});
			int num = 0;
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				SPLinkCollection backwardLinks = splistItem.BackwardLinks;
				if (backwardLinks.Count == 0)
				{
					arrayList.Add(splistItem);
					num++;
					if (num >= numPages)
					{
						break;
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06016AC7 RID: 92871 RVA: 0x008A91BC File Offset: 0x008A73BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException(SPResource.GetString("MissingControlTemplate", new object[0]));
			}
			SPList list = base.RenderContext.List;
			if (list == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath);
			int length = decodedUrlOrDefault.Length;
			ArrayList pages = this.GetPages(this.DataSource, this.GetNumPages());
			foreach (object obj in pages)
			{
				if (obj is SPListItem)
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
							HyperLink hyperLink = (HyperLink)templateContainer.FindControl("ReportLink");
							if (hyperLink != null)
							{
								hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(text, true);
								hyperLink.Text = SPHttpUtility.HtmlEncode(text3);
							}
							SPField field = splistItem.Fields.GetField("Modified", false);
							if (field != null)
							{
								string fieldValueAsHtml = field.GetFieldValueAsHtml(splistItem["Modified"]);
								Label label = (Label)templateContainer.FindControl("ReportChangeTime");
								if (label != null)
								{
									label.Text = fieldValueAsHtml;
								}
							}
							SPFieldUser spfieldUser = splistItem.Fields.GetField("Editor", false) as SPFieldUser;
							if (spfieldUser != null)
							{
								spfieldUser.Presence = false;
								string fieldValueAsHtml2 = spfieldUser.GetFieldValueAsHtml(splistItem["Editor"]);
								Label label2 = (Label)templateContainer.FindControl("ReportChangeEditor");
								if (label2 != null)
								{
									label2.Text = fieldValueAsHtml2;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400E804 RID: 59396
		private const int DEFAULTPAGES = 25;

		// Token: 0x0400E805 RID: 59397
		private string m_strNumPages;

		// Token: 0x0400E806 RID: 59398
		private string m_dataSource;
	}
}
