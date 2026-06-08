using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class BusinessDataParameter : Parameter
{
	private FilterOperator op;

	public FilterOperator Operator
	{
		get
		{
			return op;
		}
		set
		{
			op = value;
		}
	}

	public BusinessDataParameter()
	{
		base.ConvertEmptyStringToNull = false;
		op = FilterOperator.Equals;
	}
}
