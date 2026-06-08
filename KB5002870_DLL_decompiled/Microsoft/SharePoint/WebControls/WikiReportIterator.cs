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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WikiReportIterator : TemplateBasedControl
{
	private const int DEFAULTPAGES = 25;

	private string m_strNumPages;

	private string m_dataSource;

	protected override string DefaultTemplateName => "WikiReportIterator";

	public string NumPages
	{
		get
		{
			return m_strNumPages;
		}
		set
		{
			m_strNumPages = value;
		}
	}

	public string DataSource
	{
		get
		{
			return m_dataSource;
		}
		set
		{
			m_dataSource = value;
		}
	}

	private int GetNumPages()
	{
		int? num = SPRequestParameterUtility.TryGetValue<int?>(Context.Request, "NumPages");
		if (num.HasValue)
		{
			return num.Value;
		}
		string numPages = NumPages;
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
		}
		return 25;
	}

	private ArrayList GetPages(string dataSource, int numPages)
	{
		ArrayList result = null;
		if (string.IsNullOrEmpty(dataSource))
		{
			result = null;
		}
		else if (string.Compare(dataSource, "recentchanges", StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			result = GetRecentChanges(numPages);
		}
		else if (string.Compare(dataSource, "orphanedpages", StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			result = GetOrphanedPages(numPages);
		}
		return result;
	}

	private ArrayList GetRecentChanges(int numPages)
	{
		SPQuery sPQuery = new SPQuery();
		if (SPKillSwitch.IsActivated(RecentChangesIterator.WikiPagesUseIndexForOrderByKillSwitch, "3/10/2017", "WEX_WikiPagesUseIndexForOrderByKillSwitch"))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n<View Scope=\"RecursiveAll\">\r\n    <RowLimit Paged=\"TRUE\">");
			stringBuilder.Append(numPages);
			stringBuilder.Append("\r\n    </RowLimit>\r\n    <ViewFields>\r\n        <FieldRef Name=\"FileRef\" />\r\n        <FieldRef Name=\"Modified\" />\r\n        <FieldRef Name=\"Editor\" />\r\n        <FieldRef Name=\"SortBehavior\" />\r\n    </ViewFields>\r\n    <Query>\r\n        <OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\">\r\n        </OrderBy>\r\n        <Where>\r\n            <Geq>\r\n                <FieldRef Name=\"Modified\" />\r\n                <Value Type=\"DateTime\">1900-01-01T00:00:00Z</Value>\r\n            </Geq>\r\n        </Where>\r\n    </Query>\r\n</View>");
			sPQuery.ViewXml = stringBuilder.ToString();
			sPQuery.DatesInUtc = true;
		}
		else
		{
			sPQuery = GetSPQueryForGetRecentChanges(numPages);
		}
		SPListItemCollection items = base.RenderContext.List.GetItems(sPQuery);
		ArrayList arrayList = new ArrayList();
		foreach (SPListItem item in items)
		{
			if (item.SortType == SPFileSystemObjectType.File)
			{
				arrayList.Add(item);
			}
		}
		return arrayList;
	}

	private SPQuery GetSPQueryForGetRecentChanges(int numPages)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.RowLimit = (uint)numPages;
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		sPQuery.ViewFieldsOnly = true;
		sPQuery.ViewFields = "<FieldRef Name=\"FileRef\" /><FieldRef Name=\"Modified\" /><FieldRef Name=\"Editor\" /><FieldRef Name=\"SortBehavior\" />";
		sPQuery.Query = "<OrderBy><FieldRef Ascending = \"FALSE\"  Name=\"Modified\" /></OrderBy>";
		sPQuery.DatesInUtc = true;
		ULS.SendTraceTag(TaggingUtilities.ReserveTag(22819539u), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Following SPQuery is being returned {0}", sPQuery.Query.ToString());
		return sPQuery;
	}

	private ArrayList GetOrphanedPages(int numPages)
	{
		ArrayList arrayList = new ArrayList();
		SPList list = base.RenderContext.List;
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		sPQuery.DatesInUtc = true;
		SPListItemCollection items = list.GetItems(sPQuery);
		int num = 0;
		foreach (SPListItem item in items)
		{
			SPLinkCollection backwardLinks = item.BackwardLinks;
			if (backwardLinks.Count == 0)
			{
				arrayList.Add(item);
				num++;
				if (num >= numPages)
				{
					break;
				}
			}
		}
		return arrayList;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (ControlTemplate == null)
		{
			throw new ArgumentException(SPResource.GetString("MissingControlTemplate"));
		}
		SPList list = base.RenderContext.List;
		if (list == null)
		{
			throw new SPException(SPResource.GetString("ListGone"));
		}
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath);
		int length = decodedUrlOrDefault.Length;
		ArrayList pages = GetPages(DataSource, GetNumPages());
		foreach (object item in pages)
		{
			if (!(item is SPListItem))
			{
				continue;
			}
			SPListItem sPListItem = (SPListItem)item;
			if (!(sPListItem["FileRef"] is string text) || text.Length < length + 1)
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
			HyperLink hyperLink = (HyperLink)templateContainer.FindControl("ReportLink");
			if (hyperLink != null)
			{
				hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncodeEx(text, allowHashParameter: true);
				hyperLink.Text = SPHttpUtility.HtmlEncode(text2);
			}
			SPField field = sPListItem.Fields.GetField("Modified", bThrowException: false);
			if (field != null)
			{
				string fieldValueAsHtml = field.GetFieldValueAsHtml(sPListItem["Modified"]);
				Label label = (Label)templateContainer.FindControl("ReportChangeTime");
				if (label != null)
				{
					label.Text = fieldValueAsHtml;
				}
			}
			if (sPListItem.Fields.GetField("Editor", bThrowException: false) is SPFieldUser sPFieldUser)
			{
				sPFieldUser.Presence = false;
				string fieldValueAsHtml2 = sPFieldUser.GetFieldValueAsHtml(sPListItem["Editor"]);
				Label label2 = (Label)templateContainer.FindControl("ReportChangeEditor");
				if (label2 != null)
				{
					label2.Text = fieldValueAsHtml2;
				}
			}
		}
	}
}
