namespace Microsoft.SharePoint.WebPartPages;

internal abstract class SPEditorPartPropertyApplyChangesEventArgs
{
	public abstract object Value { get; }

	internal SPEditorPartPropertyApplyChangesEventArgs()
	{
	}
}
