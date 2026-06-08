using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:owacalendarwebpart")]
public class OWACalendarPart : OWAPartBase
{
	public override string ExchangeFolderName => "calendar";

	public OWACalendarPart()
	{
		base.RenderDesignTimeAsNormal = true;
	}
}
