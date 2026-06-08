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
public class MarkupType
{
	private string mimeTypeField;

	private string[] modesField;

	private string[] windowStatesField;

	private string[] localesField;

	private XmlElement[] extensionsField;

	public string mimeType
	{
		get
		{
			return mimeTypeField;
		}
		set
		{
			mimeTypeField = value;
		}
	}

	[XmlElement("modes")]
	public string[] modes
	{
		get
		{
			return modesField;
		}
		set
		{
			modesField = value;
		}
	}

	[XmlElement("windowStates")]
	public string[] windowStates
	{
		get
		{
			return windowStatesField;
		}
		set
		{
			windowStatesField = value;
		}
	}

	[XmlElement("locales")]
	public string[] locales
	{
		get
		{
			return localesField;
		}
		set
		{
			localesField = value;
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
