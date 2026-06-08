using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HighConfidenceResultsDataSource : SearchResultsBaseDatasource
{
	private const string HighConfidenceViewName = "HighConfidence";

	public HighConfidenceResultsDataSource(HighConfidenceWebPart parentWebPart)
		: base(parentWebPart)
	{
		base.View = new HighConfidenceResultsDataSourceView(this, "HighConfidence");
	}
}
