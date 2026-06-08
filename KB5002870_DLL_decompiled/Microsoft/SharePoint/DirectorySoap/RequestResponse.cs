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
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
public class RequestResponse
{
	private int jobIDField;

	private string commentField;

	private RequestStatus jobStatusField;

	private string aliasField;

	public int JobID
	{
		get
		{
			return jobIDField;
		}
		set
		{
			jobIDField = value;
		}
	}

	public string Comment
	{
		get
		{
			return commentField;
		}
		set
		{
			commentField = value;
		}
	}

	public RequestStatus JobStatus
	{
		get
		{
			return jobStatusField;
		}
		set
		{
			jobStatusField = value;
		}
	}

	public string Alias
	{
		get
		{
			return aliasField;
		}
		set
		{
			aliasField = value;
		}
	}
}
