using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WikiReport : TemplateBasedControl
{
	private string m_strNumPages;

	private string m_dataSource;

	protected override string DefaultTemplateName => "WikiReport";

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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		WikiReportIterator wikiReportIterator = (WikiReportIterator)TemplateContainer.FindControl("WikiReportIterator");
		if (wikiReportIterator != null)
		{
			wikiReportIterator.NumPages = NumPages;
			wikiReportIterator.DataSource = DataSource;
		}
	}
}
