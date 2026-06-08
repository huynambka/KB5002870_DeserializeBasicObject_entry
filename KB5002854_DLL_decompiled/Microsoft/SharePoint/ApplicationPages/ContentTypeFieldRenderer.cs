using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationPages;

public class ContentTypeFieldRenderer : Control
{
	protected override void Render(HtmlTextWriter writer)
	{
		((ManageContentTypePage)(object)Page).RenderContentTypeFields(writer);
	}
}
