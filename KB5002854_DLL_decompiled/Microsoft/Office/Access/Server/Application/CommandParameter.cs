using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Application;

[XmlType(Namespace = "http://schemas.microsoft.com/office/Excel/Server/WebServices/ExcelServerInternalService/")]
public class CommandParameter
{
	public string WorkbookId;

	public int StateId;

	public string ProtocolClientId;

	public Guid RequestSiteId;

	public string RequestId;

	public int CompleteResponseTimeout;

	public WorkOnBehalf WorkOnBehalfRequest;

	public CollaborationParameter CollaborationParameter;

	public string UserFriendlyDisplayName;

	public string Zone;

	[Obsolete("You must not use this ctor, it's used only by ASP.NET for serialization of requests", false)]
	public CommandParameter()
	{
	}

	internal CommandParameter(string protocolClientId)
	{
		ProtocolClientId = protocolClientId;
		StateId = -1;
	}
}
