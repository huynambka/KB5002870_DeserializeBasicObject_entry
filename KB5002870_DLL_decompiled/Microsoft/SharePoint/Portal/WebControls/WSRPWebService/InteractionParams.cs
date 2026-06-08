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
public class InteractionParams
{
	private StateChange portletStateChangeField;

	private string interactionStateField;

	private NamedString[] formParametersField;

	private UploadContext[] uploadContextsField;

	private XmlElement[] extensionsField;

	public StateChange portletStateChange
	{
		get
		{
			return portletStateChangeField;
		}
		set
		{
			portletStateChangeField = value;
		}
	}

	public string interactionState
	{
		get
		{
			return interactionStateField;
		}
		set
		{
			interactionStateField = value;
		}
	}

	[XmlElement("formParameters")]
	public NamedString[] formParameters
	{
		get
		{
			return formParametersField;
		}
		set
		{
			formParametersField = value;
		}
	}

	[XmlElement("uploadContexts")]
	public UploadContext[] uploadContexts
	{
		get
		{
			return uploadContextsField;
		}
		set
		{
			uploadContextsField = value;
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
