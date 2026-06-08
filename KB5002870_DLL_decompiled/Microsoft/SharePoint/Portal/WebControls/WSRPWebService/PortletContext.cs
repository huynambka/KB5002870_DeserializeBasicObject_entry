using System;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class PortletContext
{
	private string portletHandleField;

	private byte[] portletStateField;

	private XmlElement[] extensionsField;

	public string portletHandle
	{
		get
		{
			return portletHandleField;
		}
		set
		{
			portletHandleField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] portletState
	{
		get
		{
			return portletStateField;
		}
		set
		{
			portletStateField = value;
		}
	}

	[XmlElement("extensions")]
	public XmlElement[] extensions
	{
		get
		{
			return extensionsField;
		}
		set
		{
			extensionsField = value;
		}
	}
}
