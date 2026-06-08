using System.Security.Permissions;
using System.Web.UI;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IXPathNavigator
{
	XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments);
}
