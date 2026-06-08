using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPHierarchyData : IHierarchyData
{
	void AddAttributes(XmlDocument parentDoc, ref XmlElement node);
}
