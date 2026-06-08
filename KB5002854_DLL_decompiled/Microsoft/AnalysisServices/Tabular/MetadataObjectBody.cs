using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.Tabular;

internal abstract class MetadataObjectBody<TOwner> : IMetadataObjectBody, ITxObjectBody where TOwner : MetadataObject
{
	protected TOwner owner;

	protected MetadataObjectBody<TOwner> createdFrom;

	protected TxSavepoint savepoint;

	protected bool isRemoved;

	protected bool refreshRequested;

	protected RefreshTypeMask requestedRefreshTypeMask;

	protected IEnumerable<Partition> mergePartitionSources;

	protected ICollection<OverrideCollection> overrides;

	protected ObjectId id;

	protected MetadataObject lastParent;

	private int compatLevelRequirement = -2;

	private string compatLevelRequestingPath = string.Empty;

	public TOwner Owner => owner;

	public MetadataObjectBody<TOwner> CreatedFrom
	{
		get
		{
			return createdFrom;
		}
		internal set
		{
			createdFrom = value;
		}
	}

	public TxSavepoint Savepoint
	{
		get
		{
			return savepoint;
		}
		internal set
		{
			savepoint = value;
		}
	}

	public bool IsRemoved
	{
		get
		{
			return isRemoved;
		}
		set
		{
			isRemoved = value;
		}
	}

	public MetadataObject LastParent
	{
		get
		{
			return lastParent;
		}
		set
		{
			lastParent = value;
		}
	}

	public bool RefreshRequested
	{
		get
		{
			return refreshRequested;
		}
		set
		{
			refreshRequested = value;
		}
	}

	public RefreshTypeMask RequestedRefreshMask
	{
		get
		{
			return requestedRefreshTypeMask;
		}
		set
		{
			requestedRefreshTypeMask = value;
		}
	}

	public bool MergePartitionsRequested
	{
		get
		{
			if (mergePartitionSources != null)
			{
				return mergePartitionSources.Any();
			}
			return false;
		}
	}

	public IEnumerable<Partition> MergePartitionSources
	{
		get
		{
			return mergePartitionSources;
		}
		set
		{
			mergePartitionSources = value;
		}
	}

	public ICollection<OverrideCollection> Overrides
	{
		get
		{
			return overrides;
		}
		set
		{
			overrides = value;
		}
	}

	public ObjectId Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	int IMetadataObjectBody.CompatLevelRequirement => compatLevelRequirement;

	string IMetadataObjectBody.CompatLevelRequestingPath => compatLevelRequestingPath;

	ITxObject ITxObjectBody.Owner => Owner;

	ITxObjectBody ITxObjectBody.CreatedFrom
	{
		get
		{
			return CreatedFrom;
		}
		set
		{
			CreatedFrom = (MetadataObjectBody<TOwner>)value;
		}
	}

	TxSavepoint ITxObjectBody.Savepoint
	{
		get
		{
			return Savepoint;
		}
		set
		{
			Savepoint = value;
		}
	}

	public MetadataObjectBody(TOwner owner)
	{
		this.owner = owner;
	}

	public virtual void CopyFrom(MetadataObjectBody<TOwner> other, CopyContext context)
	{
		isRemoved = other.isRemoved;
		id = other.id;
		lastParent = other.lastParent;
	}

	private void CompareWith(MetadataObjectBody<TOwner> other, CompareContext context)
	{
		if (!PropertyHelper.AreValuesIdentical(id, other.id))
		{
			context.RegisterPropertyChange(Owner, "Id", typeof(ObjectId), PropertyFlags.DdlAndUser, other.id, id);
		}
	}

	public virtual void CompareWith(IMetadataObjectBody other, CompareContext context)
	{
		CompareWith((MetadataObjectBody<TOwner>)other, context);
	}

	void IMetadataObjectBody.UpdateCompatLevelRequirement(int compatLevel, string requestingPath)
	{
		compatLevelRequirement = compatLevel;
		compatLevelRequestingPath = requestingPath;
	}

	void ITxObjectBody.CopyFrom(ITxObjectBody other, CopyContext context)
	{
		CopyFrom((MetadataObjectBody<TOwner>)other, context);
	}
}
