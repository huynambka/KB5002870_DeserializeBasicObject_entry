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
public class BlockingInteractionResponse
{
	private UpdateResponse updateResponseField;

	private string redirectURLField;

	private XmlElement[] extensionsField;

	public UpdateResponse updateResponse
	{
		get
		{
			return updateResponseField;
		}
		set
		{
			updateResponseField = value;
		}
	}

	public string redirectURL
	{
		get
		{
			return redirectURLField;
		}
		set
		{
			redirectURLField = value;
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
