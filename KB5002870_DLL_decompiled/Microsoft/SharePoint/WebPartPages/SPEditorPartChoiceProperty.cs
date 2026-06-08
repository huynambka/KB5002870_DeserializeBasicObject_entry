namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartChoiceProperty : SPEditorPartProperty
{
	internal SPEditorPartChoicePropertyItem[] m_Items;

	internal SPEditorPartChoicePropertyItem[] SPEditorPartChoicePropertyItems => m_Items;

	public SPEditorPartChoiceProperty(string name, string displayName, bool requiresDesignerPermission, SPEditorPartChoicePropertyItem[] items)
		: base(name, displayName, requiresDesignerPermission)
	{
		m_Items = items;
	}

	internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
	{
		return new SPEditorPartChoicePropertySyncChangesEventArgs();
	}
}
