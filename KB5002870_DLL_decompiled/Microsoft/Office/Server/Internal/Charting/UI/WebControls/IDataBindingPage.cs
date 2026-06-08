using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal interface IDataBindingPage
{
	ChartWebPart ChartWebPart { get; }

	ChartDataBinding ChartDataBinding { get; }

	string ChartWebPartUrl { get; }

	string ProcessKey { get; }

	string CustomSessionKey { get; }
}
