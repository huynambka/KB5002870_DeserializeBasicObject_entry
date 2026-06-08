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
public class RegistrationContext
{
	private string registrationHandleField;

	private byte[] registrationStateField;

	private XmlElement[] extensionsField;

	public string registrationHandle
	{
		get
		{
			return registrationHandleField;
		}
		set
		{
			registrationHandleField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] registrationState
	{
		get
		{
			return registrationStateField;
		}
		set
		{
			registrationStateField = value;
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
