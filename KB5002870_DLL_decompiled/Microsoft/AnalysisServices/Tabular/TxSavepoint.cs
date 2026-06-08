using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal class TxSavepoint
{
	private string name;

	private TxSavepoint prev;

	private TxManager txManager;

	private HashSet<ITxObjectBody> allBodies;

	private HashSet<Table> allMergePartitionsRequestedTables;

	private bool anyRenameRequestedThroughAPI;

	internal string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	internal TxSavepoint Prev
	{
		get
		{
			return prev;
		}
		set
		{
			prev = value;
		}
	}

	internal ICollection<ITxObjectBody> AllBodies => allBodies;

	internal ICollection<Table> AllMergePartitionsRequestedTables => allMergePartitionsRequestedTables;

	internal TxManager TxManager
	{
		get
		{
			return txManager;
		}
		set
		{
			txManager = value;
		}
	}

	internal bool AnyRenameRequestedThroughAPI
	{
		get
		{
			return anyRenameRequestedThroughAPI;
		}
		set
		{
			anyRenameRequestedThroughAPI = value;
		}
	}

	internal TxSavepoint()
	{
		allBodies = new HashSet<ITxObjectBody>();
		allMergePartitionsRequestedTables = new HashSet<Table>();
		anyRenameRequestedThroughAPI = false;
	}

	internal void RegisterBody(ITxObjectBody body)
	{
		if (body.Savepoint != null)
		{
			_ = body.Savepoint;
		}
		allBodies.Add(body);
		body.Savepoint = this;
	}

	internal void UnregisterBody(ITxObjectBody body)
	{
		allBodies.Remove(body);
		body.Savepoint = null;
	}

	internal ObjectChangelist GetDeltaFromPrevious()
	{
		CompareContext compareContext = new CompareContext();
		ObjectChangelist objectChangelist = new ObjectChangelist();
		foreach (ITxObjectBody item in AllBodies.ToList())
		{
			if (item is IMetadataObjectBody)
			{
				IMetadataObjectBody metadataObjectBody = (IMetadataObjectBody)item;
				MetadataObject metadataObject = (MetadataObject)metadataObjectBody.Owner;
				if (metadataObjectBody.IsRemoved)
				{
					if (metadataObjectBody.CreatedFrom == null || metadataObjectBody.CreatedFrom.Savepoint != null)
					{
						objectChangelist.RegisterRemovedObject(metadataObject);
						if (metadataObject.Parent == null)
						{
							objectChangelist.RegisterRemovedSubtree(metadataObject);
						}
					}
				}
				else if (IsObjectAddedInSavepoint(metadataObject))
				{
					objectChangelist.RegisterAddedObject(metadataObject);
					MetadataObject parent = metadataObject.Parent;
					if (parent == null || !IsObjectAddedInSavepoint(parent))
					{
						objectChangelist.RegisterAddedSubtree(metadataObject);
					}
				}
				else
				{
					ITxObjectBody createdFrom = metadataObjectBody.CreatedFrom;
					metadataObjectBody.CompareWith((IMetadataObjectBody)createdFrom, compareContext);
				}
			}
			else
			{
				_ = item is IMetadataObjectCollectionBody;
			}
		}
		foreach (ITxObjectBody item2 in AllBodies.ToList())
		{
			if (item2 is IMetadataObjectBody)
			{
				IMetadataObjectBody metadataObjectBody2 = (IMetadataObjectBody)item2;
				MetadataObject obj = (MetadataObject)metadataObjectBody2.Owner;
				if (metadataObjectBody2.RefreshRequested && !metadataObjectBody2.IsRemoved)
				{
					objectChangelist.RegisterObjectForRefresh(obj);
				}
				if (metadataObjectBody2.MergePartitionsRequested && !metadataObjectBody2.IsRemoved)
				{
					objectChangelist.RegisterObjectForMergePartitions(obj);
				}
			}
		}
		foreach (ITxObjectBody item3 in AllBodies.ToList())
		{
			if (item3 is INamedMetadataObjectBody)
			{
				INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)item3;
				NamedMetadataObject obj2 = (NamedMetadataObject)namedMetadataObjectBody.Owner;
				if (namedMetadataObjectBody.RenameRequestedThroughAPI && !namedMetadataObjectBody.IsRemoved)
				{
					objectChangelist.RegisterObjectForRename(obj2);
				}
			}
		}
		foreach (PropertyChangeEntry allPropChange in compareContext.AllPropChanges)
		{
			objectChangelist.RegisterPropertyChange(allPropChange);
		}
		return objectChangelist;
	}

	internal void MergeWithPreviousSavepoint()
	{
		TxSavepoint txSavepoint = Prev;
		foreach (ITxObjectBody item in txSavepoint.AllBodies.ToList())
		{
			ITxObjectBody txObjectBody = item.FindNextBody();
			if (txObjectBody == null)
			{
				txSavepoint.UnregisterBody(item);
				RegisterBody(item);
			}
			else
			{
				txObjectBody.CreatedFrom = item.CreatedFrom;
				txSavepoint.UnregisterBody(item);
			}
		}
		Prev = txSavepoint.Prev;
	}

	internal void DropPreviousSavepoints()
	{
		for (TxSavepoint txSavepoint = prev; txSavepoint != null; txSavepoint = txSavepoint.prev)
		{
			_ = txSavepoint.allBodies.Count;
		}
		prev = null;
	}

	internal void DropPreviousSavepoint()
	{
		_ = prev.allBodies.Count;
		prev = prev.prev;
	}

	private bool IsObjectAddedInSavepoint(ITxObject obj)
	{
		ITxObjectBody txObjectBody = obj.Body;
		while (txObjectBody != null && txObjectBody.Savepoint != this)
		{
			txObjectBody = txObjectBody.CreatedFrom;
		}
		if (txObjectBody == null)
		{
			return false;
		}
		if (txObjectBody.CreatedFrom != null)
		{
			return txObjectBody.CreatedFrom.Savepoint == null;
		}
		return true;
	}

	private bool IsObjectRenamedInSavepoint(ITxObject obj)
	{
		ITxObjectBody txObjectBody = obj.Body;
		while (txObjectBody != null && txObjectBody.Savepoint != this)
		{
			txObjectBody = txObjectBody.CreatedFrom;
		}
		if (txObjectBody == null)
		{
			return false;
		}
		INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)txObjectBody;
		return namedMetadataObjectBody.RenameRequestedThroughAPI;
	}

	internal void ClearPendingOperationFlags()
	{
		foreach (ITxObjectBody allBody in AllBodies)
		{
			if (allBody is IMetadataObjectBody)
			{
				((IMetadataObjectBody)allBody).RefreshRequested = false;
			}
			if (allBody is INamedMetadataObjectBody)
			{
				((INamedMetadataObjectBody)allBody).RenameRequestedThroughAPI = false;
			}
		}
		allMergePartitionsRequestedTables.Clear();
	}
}
