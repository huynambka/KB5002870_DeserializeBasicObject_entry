using System.Web.UI;

namespace Microsoft.SharePoint.WebControls;

internal sealed class LinkSectionGenericTemplate : ITemplate
{
	private Control parentControl;

	public LinkSectionGenericTemplate(Control parentControl)
	{
		this.parentControl = parentControl;
	}

	public void InstantiateIn(Control container)
	{
		if (container != null && container.Controls != null && parentControl != null)
		{
			container.Controls.Add(parentControl);
		}
	}
}
