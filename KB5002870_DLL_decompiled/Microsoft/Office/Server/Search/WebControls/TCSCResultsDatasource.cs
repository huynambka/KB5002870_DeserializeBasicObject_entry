using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TCSCResultsDatasource : CoreResultsDatasource
{
	private const string TCSCResultsViewName = "TCSCResults";

	public TCSCResultsDatasource(TCSCResultsWebPart ParentWebpart)
		: base(ParentWebpart)
	{
		base.View = new TCSCResultsDatasourceView(this, "TCSCResults");
	}
}
