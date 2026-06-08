using System.Web.UI.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class CustomFieldImageButton : ImageButton
{
	public CustomFieldImageButton()
	{
		Width = Unit.Pixel(24);
		Height = Unit.Pixel(24);
		base.Style.Add("padding", "4px");
		base.Style.Add("margin", "1px");
		BorderWidth = 1;
		BorderStyle = BorderStyle.Outset;
		base.Attributes.Add("onmousedown", "this.style.borderStyle = 'inset'; this.style.backgroundColor='silver';");
		base.Attributes.Add("onmouseup", "this.style.borderStyle = 'outset'; this.style.backgroundColor='';");
		base.Attributes.Add("onmouseout", "this.style.borderStyle = 'outset'; this.style.backgroundColor='';");
	}
}
