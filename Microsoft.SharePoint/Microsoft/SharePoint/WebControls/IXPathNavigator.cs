using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D01 RID: 11521
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IXPathNavigator
	{
		// Token: 0x0601BDF2 RID: 114162
		XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments);
	}
}
