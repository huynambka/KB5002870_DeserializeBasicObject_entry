namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class SandboxItem
{
	private const int noMembershipId = 0;

	private bool isXmlGenerated;

	private SandboxOperationType operationType;

	private SharedItem originalSharedItem;

	private SharedItem sharedItem;

	private SharedItem copyFromItem;

	private TaxonomyItem mergeToItem;

	internal Sandbox Sandbox { get; private set; }

	internal bool IsXmlGenerated
	{
		get
		{
			return isXmlGenerated;
		}
		set
		{
			isXmlGenerated = value;
		}
	}

	internal SandboxOperationType OperationType
	{
		get
		{
			return operationType;
		}
		set
		{
			operationType = value;
		}
	}

	internal SharedItem OriginalSharedItem => originalSharedItem;

	internal SharedItem SharedItem => sharedItem;

	internal SharedItem CopyFromItem
	{
		get
		{
			return copyFromItem;
		}
		set
		{
			copyFromItem = value;
		}
	}

	internal TaxonomyItem MergeToItem
	{
		get
		{
			return mergeToItem;
		}
		set
		{
			mergeToItem = value;
		}
	}

	private SandboxItem()
	{
	}

	internal SandboxItem(Sandbox sandbox, SharedItem sharedItem, bool isNew)
	{
		if (!isNew)
		{
			originalSharedItem = sharedItem.GetClone();
		}
		else
		{
			originalSharedItem = null;
		}
		this.sharedItem = sharedItem.GetClone();
		operationType = SandboxOperationType.None;
		Sandbox = sandbox;
	}

	internal void BeginOperation(SandboxOperationType sandboxOperationType)
	{
		BeginOperation(sandboxOperationType, 0);
	}

	internal void BeginOperation(SandboxOperationType sandboxOperationType, int membershipId)
	{
		if ((operationType & SandboxOperationType.Delete) == SandboxOperationType.Delete)
		{
			bool flag = false;
			if (sharedItem is SharedTerm)
			{
				SharedTerm sharedTerm = sharedItem as SharedTerm;
				flag = !sharedTerm.Memberships.ContainsKey(membershipId);
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotModifyAfterDelete"));
			}
		}
		if (sharedItem != null && sharedItem.LoadedFromPersistedData)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotModifyPersistedData"));
		}
		operationType |= sandboxOperationType;
	}

	internal void RefreshOriginalSharedItem()
	{
		originalSharedItem = sharedItem.GetClone();
	}
}
