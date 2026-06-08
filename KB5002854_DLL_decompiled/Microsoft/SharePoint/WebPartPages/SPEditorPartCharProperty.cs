namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartCharProperty : SPEditorPartProperty
{
	public SPEditorPartCharProperty(string name, string displayName, bool requiresDesignerPermission)
		: base(name, displayName, requiresDesignerPermission)
	{
	}

	internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
	{
		return new SPEditorPartCharPropertySyncChangesEventArgs();
	}
}
