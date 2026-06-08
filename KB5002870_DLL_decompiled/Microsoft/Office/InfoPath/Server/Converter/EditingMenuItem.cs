namespace Microsoft.Office.InfoPath.Server.Converter;

internal class EditingMenuItem
{
	internal string xsfAction;

	internal string xmlToEdit;

	internal string caption;

	internal string showIf;

	internal EditingMenuItem(string xsfAction, string xmlToEdit, string caption, string showIf)
	{
		this.xsfAction = xsfAction;
		this.xmlToEdit = xmlToEdit;
		this.caption = caption;
		this.showIf = showIf;
	}
}
