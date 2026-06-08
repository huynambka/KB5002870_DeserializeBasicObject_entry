namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartDateTimeProperty : SPEditorPartProperty
{
	public SPEditorPartDateTimeProperty(string name, string displayName, bool requiresDesignerPermission)
		: base(name, displayName, requiresDesignerPermission)
	{
	}

	internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
	{
		return new SPEditorPartDateTimePropertySyncChangesEventArgs();
	}
}
