namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartChoicePropertyItem
{
	private string m_displayName;

	private string m_value;

	public string Value => m_value;

	public string DisplayName => m_displayName;

	public SPEditorPartChoicePropertyItem(string displayName, string value)
	{
		m_displayName = displayName;
		m_value = value;
	}
}
