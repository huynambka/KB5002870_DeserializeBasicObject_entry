namespace Microsoft.SharePoint.Publishing.Mobile;

internal abstract class MappingTargetBase
{
	public abstract bool IsContentNullOrEmpty { get; }

	public abstract bool HasChanged { get; }

	public abstract void CopyChangesTo(MappingTargetBase other);
}
