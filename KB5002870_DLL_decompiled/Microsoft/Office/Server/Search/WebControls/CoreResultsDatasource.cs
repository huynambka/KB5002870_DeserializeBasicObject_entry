using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CoreResultsDatasource : SearchResultsBaseDatasource
{
	private const string CoreResultsViewName = "CoreResults";

	private string _Location;

	public string Location
	{
		get
		{
			return _Location;
		}
		set
		{
			_Location = value;
		}
	}

	public CoreResultsDatasource(CoreResultsWebPart ParentWebpart)
		: base(ParentWebpart)
	{
		base.View = new CoreResultsDatasourceView(this, "CoreResults");
	}
}
