using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QuerySuggestionsDatasource : SearchResultsBaseDatasource
{
	private const string SummaryViewName = "QuerySuggestions";

	public QuerySuggestionsDatasource(QuerySuggestionsWebPart ParentWebpart)
		: base(ParentWebpart)
	{
		base.View = new QuerySuggestionsDatasourceView(this, "QuerySuggestions");
	}
}
