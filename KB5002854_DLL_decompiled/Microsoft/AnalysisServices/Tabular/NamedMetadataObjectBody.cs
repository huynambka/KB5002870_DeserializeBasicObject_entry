namespace Microsoft.AnalysisServices.Tabular;

internal abstract class NamedMetadataObjectBody<TOwner> : MetadataObjectBody<TOwner>, INamedMetadataObjectBody, IMetadataObjectBody, ITxObjectBody where TOwner : MetadataObject
{
	private bool renameRequestedThroughAPI;

	private string nameType;

	public bool RenameRequestedThroughAPI
	{
		get
		{
			return renameRequestedThroughAPI;
		}
		set
		{
			renameRequestedThroughAPI = value;
		}
	}

	public string NameType
	{
		get
		{
			return nameType;
		}
		set
		{
			nameType = value;
		}
	}

	public NamedMetadataObjectBody(TOwner owner)
		: base(owner)
	{
	}

	public void CopyFrom(NamedMetadataObjectBody<TOwner> other, CopyContext context)
	{
		isRemoved = other.isRemoved;
		id = other.id;
		nameType = other.nameType;
		lastParent = other.lastParent;
		refreshRequested = other.refreshRequested;
		renameRequestedThroughAPI = other.renameRequestedThroughAPI;
		mergePartitionSources = other.mergePartitionSources;
	}

	private void CompareWith(NamedMetadataObjectBody<TOwner> other, CompareContext context)
	{
		if (!PropertyHelper.AreValuesIdentical(id, other.id))
		{
			context.RegisterPropertyChange(base.Owner, "Id", typeof(ObjectId), PropertyFlags.DdlAndUser, other.id, id);
		}
	}

	public override void CompareWith(IMetadataObjectBody other, CompareContext context)
	{
		CompareWith((NamedMetadataObjectBody<TOwner>)other, context);
	}
}
