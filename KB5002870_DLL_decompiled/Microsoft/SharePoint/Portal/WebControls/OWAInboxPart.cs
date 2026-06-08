using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:owainboxwebpart")]
public class OWAInboxPart : OWAPartBase
{
	public override string ViewName
	{
		get
		{
			if (string.IsNullOrEmpty(m_strViewName))
			{
				return "Two Line";
			}
			return m_strViewName;
		}
		set
		{
			base.ViewName = value;
		}
	}

	public override string ExchangeFolderName => "inbox";
}
