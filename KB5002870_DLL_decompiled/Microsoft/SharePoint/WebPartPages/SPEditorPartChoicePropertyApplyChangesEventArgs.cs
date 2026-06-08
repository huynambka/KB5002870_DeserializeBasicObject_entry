namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartChoicePropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
{
	private int m_selectedIndex;

	public override object Value => m_selectedIndex;

	public int SelectedIndex => m_selectedIndex;

	internal SPEditorPartChoicePropertyApplyChangesEventArgs(int selectedIndex)
	{
		m_selectedIndex = selectedIndex;
	}
}
