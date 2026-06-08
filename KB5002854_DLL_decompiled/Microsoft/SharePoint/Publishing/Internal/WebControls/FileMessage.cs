using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlInclude(typeof(JavaScriptActionMessage))]
[XmlInclude(typeof(MissingContentPlaceHolder))]
[XmlInclude(typeof(ParseMessage))]
public class FileMessage
{
	public string TokenId { get; set; }

	public FileMessageType MessageType { get; set; }

	internal virtual Control RenderingControl => new FileMessageControl(this);

	public FileMessage()
	{
	}

	internal FileMessage(FileMessageType type, string messageTokenId)
	{
		TokenId = messageTokenId;
		MessageType = type;
	}

	internal virtual string GenerateMessage()
	{
		return Resources.GetString(TokenId);
	}
}
