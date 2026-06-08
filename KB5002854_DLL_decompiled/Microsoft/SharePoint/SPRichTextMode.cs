using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPRichTextMode
{
	Compatible,
	FullHtml,
	HtmlAsXml,
	ThemeHtml
}
