using System.Web.UI;

namespace Microsoft.SharePoint;

internal class StackEntry
{
	public TagParser tagParser;

	public Control control;

	public int repeatCount;

	public bool useAspNetToParseMarkup;

	public TagParser DefaultPropertyChildTag;

	public StackEntry(Control control, TagParser tagParser)
	{
		this.tagParser = tagParser;
		this.control = control;
	}
}
