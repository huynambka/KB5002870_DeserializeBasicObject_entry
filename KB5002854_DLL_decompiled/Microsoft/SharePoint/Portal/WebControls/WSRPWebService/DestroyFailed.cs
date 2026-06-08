using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class DestroyFailed
{
	private string portletHandleField;

	private string reasonField;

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

	public string reason
	{
		get
		{
			return reasonField;
		}
		set
		{
			reasonField = value;
		}
	}
}
