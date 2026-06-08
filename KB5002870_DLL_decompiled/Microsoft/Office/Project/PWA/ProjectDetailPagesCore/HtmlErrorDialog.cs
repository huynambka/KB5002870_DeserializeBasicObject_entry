namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal abstract class HtmlErrorDialog
{
	private string htmlDialogContents;

	public bool HasErrorOccured => !string.IsNullOrEmpty(htmlDialogContents);

	public string HtmlDialogForCallback => "d" + HtmlDialogContents;

	protected string HtmlDialogContents
	{
		get
		{
			return htmlDialogContents;
		}
		set
		{
			htmlDialogContents = value;
		}
	}

	public static bool DoesDialogHaveError(HtmlErrorDialog dialog)
	{
		return dialog?.HasErrorOccured ?? false;
	}
}
