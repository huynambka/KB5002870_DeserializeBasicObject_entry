namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class TermStoreSandboxItem
{
	private SandboxOperationType operationType;

	private SharedTermStore originalSharedTermStore;

	private SharedTermStore sharedTermStore;

	internal SandboxOperationType OperationType => operationType;

	internal SharedTermStore OriginalSharedTermStore => originalSharedTermStore;

	internal SharedTermStore SharedTermStore => sharedTermStore;

	private TermStoreSandboxItem()
	{
	}

	internal TermStoreSandboxItem(SharedTermStore sharedTermStore)
	{
		originalSharedTermStore = sharedTermStore.GetClone();
		this.sharedTermStore = sharedTermStore.GetClone();
		operationType = SandboxOperationType.None;
	}

	internal void BeginOperation(SandboxOperationType sandboxOperationType)
	{
		operationType |= sandboxOperationType;
	}
}
