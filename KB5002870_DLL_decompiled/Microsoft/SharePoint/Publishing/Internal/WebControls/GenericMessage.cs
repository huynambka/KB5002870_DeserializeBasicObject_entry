using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GenericMessage : FileMessage
{
	public string message { get; set; }

	public GenericMessage()
	{
	}

	internal GenericMessage(FileMessageType type, string messageText)
		: base(type, null)
	{
		message = messageText;
	}

	internal override string GenerateMessage()
	{
		return message;
	}
}
