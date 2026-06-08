using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("A13D6C1A-A8EE-4f2a-A3BA-D86DEAD0041C")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:profiledocumentswebpart")]
public class ProfileDocuments : DocumentsMicroBase
{
	public ProfileDocuments()
	{
		((WebPart)this).UseDefaultStyles = false;
		((DataResultBase)this).MaxMatchingItemsNumber = 10;
		((DataResultBase)this).ResultListID = "SPS_PDOCSMIC";
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)1936);
	}
}
