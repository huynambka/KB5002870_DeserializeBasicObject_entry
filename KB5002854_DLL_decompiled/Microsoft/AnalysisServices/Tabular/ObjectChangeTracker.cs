using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.Tabular;

internal static class ObjectChangeTracker
{
	internal static CopyContext BodyCloneContext = new CopyContext(CopyFlags.IncludeObjectIds | CopyFlags.CloningBody | CopyFlags.DontTrackObjectChanges);

	public static void RegisterPropertyChanging(MetadataObject obj, string propName, Type type, object oldValue, object newValue)
	{
		if (obj != null)
		{
			if (obj.IsRemoved)
			{
				throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
			}
			if (propName == "Name")
			{
				HandleNameChanging((NamedMetadataObject)obj, (string)newValue);
			}
			else if (propName == "Id")
			{
				HandleIdChanging(obj, (ObjectId)newValue);
			}
			EnsureNoRenameInSavepoint(obj.Model);
			EnsureNoMergePartitionsInSavepoint(obj.Model);
			EnsureInModifiedSavepoint(obj.Model);
			EnsureObjectIsInCurrentSavepoint(obj);
		}
	}

	public static void RegisterPropertyChanged(MetadataObject obj, string propName, Type type, object oldValue, object newValue)
	{
		if (obj != null)
		{
			if (propName == "Name")
			{
				HandleNameChanged((NamedMetadataObject)obj, (string)oldValue);
			}
			else if (propName == "Id")
			{
				HandleIdChanged(obj, (ObjectId)oldValue);
			}
		}
	}

	public static void RegisterUpcomingPropertyChange(MetadataObject obj)
	{
		EnsureInModifiedSavepoint(obj.Model);
		EnsureObjectIsInCurrentSavepoint(obj);
	}

	public static void RegisterObjectAdding(MetadataObject obj, MetadataObject parentObject)
	{
		if (obj.IsRemoved)
		{
			throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
		}
		if (parentObject.IsRemoved)
		{
			throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
		}
		if (parentObject.TxManager != null && IsCultureInfoChanged(obj, parentObject.Model.Culture, parentObject.Model.Collation))
		{
			EnsureCultureInfoCanBeUpdated(obj, parentObject.Model.Culture, parentObject.Model.Collation);
		}
		EnsureNoRenameInSavepoint(parentObject.Model);
		EnsureNoMergePartitionsInSavepoint(obj.Model);
		EnsureInModifiedSavepoint(parentObject.Model);
		EnsureObjectIsInCurrentSavepoint(parentObject);
		if (parentObject.TxManager == null)
		{
			return;
		}
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			CloneBody(selfAndAllDescendant);
			if (IsCultureInfoChanged(obj, parentObject.Model.Culture, parentObject.Model.Collation))
			{
				UpdateMetadataCulture(selfAndAllDescendant, parentObject.Model.Culture, parentObject.Model.Collation);
			}
		}
	}

	public static void RegisterObjectAdded(MetadataObject obj, MetadataObject parentObject)
	{
		if (parentObject.TxManager != null)
		{
			RegisterAddedSubtreeWithSavepoint(parentObject.TxManager.CurrentSavepoint, obj);
		}
		if (parentObject.Model != null)
		{
			parentObject.Model.NotifySubtreeAdded(obj);
		}
	}

	public static void RegisterObjectAdding(MetadataObject obj, IMetadataObjectCollection parentCollection)
	{
		if (obj.IsRemoved)
		{
			throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
		}
		if (parentCollection.Owner.IsRemoved)
		{
			throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
		}
		if (parentCollection.Owner.TxManager != null && IsCultureInfoChanged(obj, parentCollection.Owner.Model.Culture, parentCollection.Owner.Model.Collation))
		{
			EnsureCultureInfoCanBeUpdated(obj, parentCollection.Owner.Model.Culture, parentCollection.Owner.Model.Collation);
		}
		EnsureNoRenameInSavepoint(parentCollection.Owner.Model);
		EnsureNoMergePartitionsInSavepoint(parentCollection.Owner.Model);
		EnsureInModifiedSavepoint(parentCollection.Owner.Model);
		EnsureObjectIsInCurrentSavepoint(parentCollection);
		if (parentCollection.Owner.TxManager == null)
		{
			return;
		}
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			CloneBody(selfAndAllDescendant);
			if (IsCultureInfoChanged(obj, parentCollection.Owner.Model.Culture, parentCollection.Owner.Model.Collation))
			{
				UpdateMetadataCulture(selfAndAllDescendant, parentCollection.Owner.Model.Culture, parentCollection.Owner.Model.Collation);
			}
		}
	}

	private static void EnsureCultureInfoCanBeUpdated(MetadataObject obj, string culture, string collation)
	{
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			if (!CanUpdateMetadataCulture(selfAndAllDescendant, culture, collation))
			{
				throw new ArgumentException(TomSR.Exception_CannotUpdateCultureInfoOfChildCollection);
			}
		}
	}

	private static bool IsCultureInfoChanged(MetadataObject derivedObj, string culture, string collation)
	{
		INamedMetadataObjectCollection namedMetadataObjectCollection = derivedObj.GetChildrenCollections().OfType<INamedMetadataObjectCollection>().FirstOrDefault();
		if (namedMetadataObjectCollection != null && namedMetadataObjectCollection.IsCultureInfoChanged(culture, collation))
		{
			return true;
		}
		return false;
	}

	private static bool CanUpdateMetadataCulture(MetadataObject derivedObj, string culture, string collation)
	{
		foreach (IMetadataObjectCollection childrenCollection in derivedObj.GetChildrenCollections())
		{
			if (childrenCollection is INamedMetadataObjectCollection && !((INamedMetadataObjectCollection)childrenCollection).CanUpdateCultureInfo(culture, collation))
			{
				return false;
			}
		}
		return true;
	}

	private static void UpdateMetadataCulture(MetadataObject derivedObj, string culture, string collation)
	{
		foreach (IMetadataObjectCollection childrenCollection in derivedObj.GetChildrenCollections())
		{
			if (childrenCollection is INamedMetadataObjectCollection)
			{
				CloneBody(childrenCollection);
				((INamedMetadataObjectCollection)childrenCollection).UpdateCultureInfo(culture, collation);
			}
		}
	}

	public static void RegisterObjectAdded(MetadataObject obj, IMetadataObjectCollection parentCollection)
	{
		if (parentCollection.Owner.TxManager != null)
		{
			RegisterAddedSubtreeWithSavepoint(parentCollection.Owner.TxManager.CurrentSavepoint, obj);
		}
		if (parentCollection.Owner.Model != null)
		{
			parentCollection.Owner.Model.NotifySubtreeAdded(obj);
		}
	}

	public static void RegisterObjectRenaming(NamedMetadataObject obj)
	{
		if (obj.RenameRequestedThroughAPI)
		{
			throw new InvalidOperationException(TomSR.Exception_RenameAlreadyRequested);
		}
		if (obj.IsRemoved)
		{
			throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
		}
		EnsureNoRenameInSavepoint(obj.Model);
		EnsureNoMergePartitionsInSavepoint(obj.Model);
		EnsureInModifiedSavepoint(obj.Model);
		EnsureObjectIsInCurrentSavepoint(obj);
	}

	public static void RegisterObjectRenamed(NamedMetadataObject obj)
	{
		if (obj._Body.Savepoint != null)
		{
			obj._Body.Savepoint.TxManager.CurrentSavepoint.AnyRenameRequestedThroughAPI = true;
		}
	}

	public static void RegisterPartitionsMerging(Partition target, IEnumerable<Partition> sources)
	{
		if (target._Body.Savepoint != null && target._Body.Savepoint.TxManager.CurrentSavepoint.AllMergePartitionsRequestedTables.Contains(target.Table))
		{
			throw new InvalidOperationException(TomSR.Exception_MergePartitionsForTableAlreadyRequested);
		}
		foreach (Partition source in sources)
		{
			if (source.Table != target.Table)
			{
				throw new InvalidOperationException(TomSR.Exception_PartitionsFromDifferentTablesCannotBeMerged);
			}
		}
		if (target.Model == null || target.Model.Server == null)
		{
			throw new InvalidOperationException(TomSR.Exception_DisconnectedPartitionCannotBeMerged);
		}
		if (target.IsRemoved)
		{
			throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
		}
		EnsureNoRenameInSavepoint(target.Model);
		EnsureInModifiedSavepoint(target.Model);
		EnsureObjectIsInCurrentSavepoint(target);
		target.MarkForMergePartitions(sources);
	}

	public static void RegisterPartitionsMerged(Partition target)
	{
		if (target._Body.Savepoint != null)
		{
			target._Body.Savepoint.TxManager.CurrentSavepoint.AllMergePartitionsRequestedTables.Add(target.Table);
		}
	}

	public static void RegisterObjectForRefresh(MetadataObject obj, RefreshType type, ICollection<OverrideCollection> overrides = null)
	{
		if (obj.Model == null || obj.Model.Server == null)
		{
			throw new InvalidOperationException(TomSR.Exception_DisconnectedObjectCannotBeRefreshed);
		}
		if (overrides != null)
		{
			if (!Utils.CanRefreshWithOverrides(type))
			{
				throw new ArgumentException(TomSR.Exception_OverridesIncompatibleWithRefreshType);
			}
			List<OverrideCollection> list = new List<OverrideCollection>();
			foreach (OverrideCollection @override in overrides)
			{
				if (@override.Scope == null)
				{
					OverrideCollection overrideCollection = @override.Clone();
					overrideCollection.Scope = obj;
					list.Add(overrideCollection);
				}
				else
				{
					list.Add(@override);
				}
			}
			overrides = list;
		}
		EnsureNoRenameInSavepoint(obj.Model);
		EnsureNoMergePartitionsInSavepoint(obj.Model);
		EnsureInModifiedSavepoint(obj.Model);
		EnsureObjectIsInCurrentSavepoint(obj);
		obj.MarkForRefresh(type, overrides);
	}

	public static void RegisterObjectRemoving(MetadataObject obj, IMetadataObjectCollection parentCollection)
	{
		if (parentCollection.Owner.IsRemoved)
		{
			throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
		}
		EnsureNoRenameInSavepoint(parentCollection.Owner.Model);
		EnsureNoMergePartitionsInSavepoint(parentCollection.Owner.Model);
		EnsureInModifiedSavepoint(parentCollection.Owner.Model);
		EnsureObjectIsInCurrentSavepoint(parentCollection);
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			EnsureObjectIsInCurrentSavepoint(selfAndAllDescendant);
		}
	}

	public static void RegisterObjectRemoved(MetadataObject obj, IMetadataObjectCollection parentCollection)
	{
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			selfAndAllDescendant.MarkAsRemoved();
		}
		if (parentCollection.Owner.Model != null)
		{
			parentCollection.Owner.Model.NotifySubtreeRemoved(obj);
		}
	}

	public static void RegisterObjectRemoving(MetadataObject obj, MetadataObject parentObject)
	{
		if (parentObject.IsRemoved)
		{
			throw new InvalidOperationException(TomSR.Exception_ObjectRemovedCannotBeModifiedAttachedToModel);
		}
		EnsureNoRenameInSavepoint(parentObject.Model);
		EnsureNoMergePartitionsInSavepoint(parentObject.Model);
		EnsureInModifiedSavepoint(parentObject.Model);
		EnsureObjectIsInCurrentSavepoint(parentObject);
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			EnsureObjectIsInCurrentSavepoint(selfAndAllDescendant);
		}
	}

	public static void RegisterObjectRemoved(MetadataObject obj, MetadataObject parentObject)
	{
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			selfAndAllDescendant.MarkAsRemoved();
		}
		if (parentObject.Model != null)
		{
			parentObject.Model.NotifySubtreeRemoved(obj);
		}
	}

	public static void RegisterCollectionChanging(IMetadataObjectCollection collection)
	{
		EnsureInModifiedSavepoint(collection.Owner.Model);
		EnsureObjectIsInCurrentSavepoint(collection);
	}

	internal static void RegisterAddedSubtreeWithSavepoint(TxSavepoint savepoint, MetadataObject subtreeRoot)
	{
		foreach (MetadataObject selfAndAllDescendant in subtreeRoot.GetSelfAndAllDescendants())
		{
			savepoint.RegisterBody(selfAndAllDescendant._Body);
			foreach (IMetadataObjectCollection childrenCollection in selfAndAllDescendant.GetChildrenCollections())
			{
				savepoint.RegisterBody(childrenCollection.Body);
			}
		}
	}

	private static void HandleIdChanging(MetadataObject obj, ObjectId newId)
	{
		if (!(obj.Id == newId))
		{
			obj.ParentCollection?.NotifyIdChanging(obj, newId);
			if (obj.Model != null)
			{
				((INotifyObjectIdChange)obj.Model).NotifyIdChanging(obj, newId);
			}
		}
	}

	private static void HandleIdChanged(MetadataObject obj, ObjectId oldId)
	{
		if (!(obj.Id == oldId))
		{
			obj.ParentCollection?.NotifyIdChanged(obj, oldId);
			if (obj.Model != null)
			{
				((INotifyObjectIdChange)obj.Model).NotifyIdChanged(obj, oldId);
			}
		}
	}

	private static void HandleNameChanging(NamedMetadataObject obj, string newName)
	{
		if (!(obj.Name == newName))
		{
			IMetadataObjectCollection parentCollection = obj.ParentCollection;
			if (parentCollection != null)
			{
				((INamedMetadataObjectCollection)parentCollection).NotifyNameChanging(obj, newName);
			}
		}
	}

	private static void HandleNameChanged(NamedMetadataObject obj, string oldName)
	{
		if (obj.Name == oldName)
		{
			return;
		}
		IMetadataObjectCollection parentCollection = obj.ParentCollection;
		if (parentCollection != null)
		{
			INamedMetadataObjectCollection namedMetadataObjectCollection = parentCollection as INamedMetadataObjectCollection;
			Utils.Verify(namedMetadataObjectCollection != null);
			namedMetadataObjectCollection.NotifyNameChanged(obj, oldName);
		}
		foreach (MetadataObject nameLinkedObject in obj.GetNameLinkedObjects(oldName))
		{
			NamedMetadataObject namedMetadataObject = nameLinkedObject as NamedMetadataObject;
			Utils.Verify(namedMetadataObject != null);
			INamedMetadataObjectCollection namedMetadataObjectCollection2 = nameLinkedObject.ParentCollection as INamedMetadataObjectCollection;
			Utils.Verify(namedMetadataObjectCollection2 != null);
			namedMetadataObjectCollection2.NotifyNameChanged(namedMetadataObject, oldName);
		}
	}

	private static void EnsureNoRenameInSavepoint(Model model)
	{
		if (model != null && model.TxManager != null)
		{
			TxManager txManager = model.TxManager;
			TxSavepoint currentSavepoint = txManager.CurrentSavepoint;
			if (currentSavepoint.AnyRenameRequestedThroughAPI)
			{
				throw new InvalidOperationException(TomSR.Exception_ModelCannotBeMotified_RenameRequested);
			}
		}
	}

	private static void EnsureNoMergePartitionsInSavepoint(Model model)
	{
		if (model != null && model.TxManager != null)
		{
			TxManager txManager = model.TxManager;
			TxSavepoint currentSavepoint = txManager.CurrentSavepoint;
			if (currentSavepoint.AllMergePartitionsRequestedTables.Count > 0)
			{
				throw new InvalidOperationException(TomSR.Exception_ModelCannotBeMotified_MergePartitionsRequested);
			}
		}
	}

	private static void EnsureInModifiedSavepoint(Model model)
	{
		if (model == null || model.TxManager == null)
		{
			return;
		}
		TxManager txManager = model.TxManager;
		TxSavepoint currentSavepoint = txManager.CurrentSavepoint;
		Transaction val = null;
		if (model.Server != null)
		{
			val = model.Server.CurrentTransaction;
		}
		if (val != null)
		{
			if (val.ModifiedDatabase == null)
			{
				val.ModifiedDatabase = model.Database;
				currentSavepoint.Name = "BeginTransaction";
				txManager.AddSavepoint("Synced");
				txManager.AddSavepoint("Modified");
				return;
			}
			if (val.ModifiedDatabase != model.Database)
			{
				throw new InvalidOperationException(TomSR.Exception_ModelCannotBeModifiedAnotherModelInActiveTransaction);
			}
			if (currentSavepoint.Name == "Synced")
			{
				txManager.AddSavepoint("Modified");
			}
		}
		else if (currentSavepoint == null || currentSavepoint.Name == "Synced")
		{
			txManager.AddSavepoint("Modified");
		}
	}

	private static void EnsureObjectIsInCurrentSavepoint(ITxObject obj)
	{
		if (obj.Body.Savepoint != null && obj.Body.Savepoint != obj.Body.Savepoint.TxManager.CurrentSavepoint)
		{
			ITxObjectBody txObjectBody = obj.CreateBody();
			txObjectBody.CopyFrom(obj.Body, BodyCloneContext);
			txObjectBody.CreatedFrom = obj.Body;
			obj.Body.Savepoint.TxManager.CurrentSavepoint.RegisterBody(txObjectBody);
			obj.Body = txObjectBody;
		}
	}

	private static void CloneBody(ITxObject obj)
	{
		ITxObjectBody txObjectBody = obj.CreateBody();
		txObjectBody.CopyFrom(obj.Body, BodyCloneContext);
		txObjectBody.CreatedFrom = obj.Body;
		obj.Body = txObjectBody;
	}
}
