using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class NoPreviewMessage : GenericMessage
{
	public NoPreviewMessage()
	{
	}

	internal NoPreviewMessage(FileMessageType type, string messageText)
		: base(type, messageText)
	{
	}
}
