namespace Cobalt.BranchStorage;

public abstract class BranchStore
{
	public abstract Branch GetBranch(ExtendedGuid branchId);
}
