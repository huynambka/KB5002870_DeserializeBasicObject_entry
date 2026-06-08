using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class MessageToolPart : ToolPart
{
	private string _messageToDisplay = string.Empty;

	public MessageToolPart(string toolPartTitle, string messageToDisplay)
	{
		Title = toolPartTitle;
		_messageToDisplay = messageToDisplay;
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		output.AddStyleAttribute("padding-top", "8px");
		output.AddStyleAttribute("padding-bottom", "8px");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.Write(SPHttpUtility.HtmlEncode(_messageToDisplay));
		output.RenderEndTag();
	}

	public sealed override void ApplyChanges()
	{
	}
}
