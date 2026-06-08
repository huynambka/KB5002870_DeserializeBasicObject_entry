using System;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:portalquickstartguide")]
public sealed class PortalQuickStartGuide : CacheableWebPart
{
	private string m_strLinkHtml = "";

	[DefaultValue("")]
	[Resources("PQSGWebpart_Property_LinkHtml_Text", "", "PQSGWebpart_Property_LinkHtml_Description")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string LinkHtml
	{
		get
		{
			return m_strLinkHtml;
		}
		set
		{
			m_strLinkHtml = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter HtwWriter)
	{
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7184), (TextWriter)HtwWriter);
	}
}
