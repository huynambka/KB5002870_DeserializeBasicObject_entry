using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DirectorySoap;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
public class RequestInfo
{
	private string requestorEmailField;

	private string justificationField;

	private Guid requestIdField;

	public string RequestorEmail
	{
		get
		{
			return requestorEmailField;
		}
		set
		{
			requestorEmailField = value;
		}
	}

	public string Justification
	{
		get
		{
			return justificationField;
		}
		set
		{
			justificationField = value;
		}
	}

	public Guid RequestId
	{
		get
		{
			return requestIdField;
		}
		set
		{
			requestIdField = value;
		}
	}
}
