using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TopFederatedResultsDatasource : SearchResultsBaseDatasource
{
	private const string TopAnswerViewName = "TopAnswer";

	private string _LocationPriorityList;

	public string LocationPriorityList
	{
		get
		{
			return _LocationPriorityList;
		}
		set
		{
			_LocationPriorityList = value;
		}
	}

	public TopFederatedResultsDatasource(TopFederatedResultsWebPart ParentWebpart)
		: base(ParentWebpart)
	{
		base.View = new TopFederatedResultsDatasourceView(this, "TopAnswer");
	}
}
