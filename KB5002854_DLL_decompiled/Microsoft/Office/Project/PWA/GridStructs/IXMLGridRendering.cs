using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.GridStructs;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IXMLGridRendering
{
	bool PreRenderGrid { get; }

	void BuildResponse(XmlGrid sender, XmlGridRowCollection rows);

	void Render(HtmlTextWriter writer);
}
