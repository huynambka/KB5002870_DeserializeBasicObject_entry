namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartBoolProperty : SPEditorPartProperty
{
	public SPEditorPartBoolProperty(string name, string displayName, bool requiresDesignerPermission)
		: base(name, displayName, requiresDesignerPermission)
	{
	}

	internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
	{
		return new SPEditorPartBoolPropertySyncChangesEventArgs();
	}
}
