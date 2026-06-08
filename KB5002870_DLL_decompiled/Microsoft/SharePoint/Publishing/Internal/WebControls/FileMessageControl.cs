using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class FileMessageControl : Control
{
	private const string MessageErrorClass = "ms-design-error";

	private const string MessageWarningClass = "ms-design-warning";

	private const string MessageInfoClass = "ms-design-info";

	private FileMessage message;

	internal FileMessageControl(FileMessage fileMessage)
	{
		message = fileMessage;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string imageName = "";
		if (message.MessageType == FileMessageType.Error)
		{
			imageName = "PreviewWarningErrorIcon.png";
		}
		else if (message.MessageType == FileMessageType.Warning)
		{
			imageName = "PreviewWarningErrorIcon.png";
		}
		else if (message.MessageType == FileMessageType.None)
		{
			imageName = "PreviewInfoIcon.png";
		}
		writer.AddAttribute("class", "ms-design-messageLine");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute("class", "ms-design-messagetitle");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute("src", DesignUtilities.GetImageUrl(imageName));
		writer.RenderBeginTag(HtmlTextWriterTag.Img);
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.AddAttribute("class", "ms-design-message");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write(GenerateMessage());
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	internal virtual string GenerateMessage()
	{
		return message.GenerateMessage();
	}
}
