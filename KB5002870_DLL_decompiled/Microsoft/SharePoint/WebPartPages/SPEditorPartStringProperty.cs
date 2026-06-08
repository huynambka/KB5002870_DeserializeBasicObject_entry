namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartStringProperty : SPEditorPartProperty
{
	public SPEditorPartStringProperty(string name, string displayName, bool requiresDesignerPermission)
		: base(name, displayName, requiresDesignerPermission)
	{
	}

	internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
	{
		return new SPEditorPartStringPropertySyncChangesEventArgs();
	}
}
