using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.AnalysisServices.Tabular;

internal class ObjectChangelist
{
	private static ObjectChangelist emptyChangelist = new ObjectChangelist();

	private List<MetadataObject> addedObjects;

	private List<MetadataObject> addedSubtreeRoots;

	private List<MetadataObject> removedObjects;

	private List<MetadataObject> removedSubtreeRoots;

	private List<PropertyChangeEntry> propChanges;

	private List<MetadataObject> refreshedObjects;

	private List<NamedMetadataObject> renamedObjects;

	private List<MetadataObject> partitionMergedObjects;

	private ReadOnlyCollection<MetadataObject> addedObjectsReadOnly;

	private ReadOnlyCollection<MetadataObject> addedSubtreeRootsReadOnly;

	private ReadOnlyCollection<MetadataObject> removedObjectsReadOnly;

	private ReadOnlyCollection<MetadataObject> removedSubtreeRootsReadOnly;

	private ReadOnlyCollection<PropertyChangeEntry> propChangesReadOnly;

	private ReadOnlyCollection<MetadataObject> refreshedObjectsReadOnly;

	private ReadOnlyCollection<NamedMetadataObject> renamedObjectsReadOnly;

	private ReadOnlyCollection<MetadataObject> partitionMergedObjectsReadOnly;

	public ReadOnlyCollection<MetadataObject> AddedObjects => addedObjectsReadOnly;

	public ReadOnlyCollection<MetadataObject> AddedSubtreeRoots => addedSubtreeRootsReadOnly;

	public ReadOnlyCollection<MetadataObject> RemovedObjects => removedObjectsReadOnly;

	public ReadOnlyCollection<MetadataObject> RemovedSubtreeRoots => removedSubtreeRootsReadOnly;

	public ReadOnlyCollection<PropertyChangeEntry> PropChanges => propChangesReadOnly;

	public ReadOnlyCollection<MetadataObject> RefreshObjects => refreshedObjectsReadOnly;

	public ReadOnlyCollection<NamedMetadataObject> RenamedObjects => renamedObjectsReadOnly;

	public ReadOnlyCollection<MetadataObject> PartitionMergedObjects => partitionMergedObjectsReadOnly;

	public bool IsEmpty
	{
		get
		{
			if (addedObjects.Count == 0 && removedObjects.Count == 0 && propChanges.Count == 0 && refreshedObjects.Count == 0 && renamedObjects.Count == 0)
			{
				return partitionMergedObjects.Count == 0;
			}
			return false;
		}
	}

	public static ObjectChangelist Empty => emptyChangelist;

	public ObjectChangelist()
	{
		addedObjects = new List<MetadataObject>();
		addedSubtreeRoots = new List<MetadataObject>();
		removedObjects = new List<MetadataObject>();
		removedSubtreeRoots = new List<MetadataObject>();
		propChanges = new List<PropertyChangeEntry>();
		refreshedObjects = new List<MetadataObject>();
		renamedObjects = new List<NamedMetadataObject>();
		partitionMergedObjects = new List<MetadataObject>();
		addedObjectsReadOnly = addedObjects.AsReadOnly();
		addedSubtreeRootsReadOnly = addedSubtreeRoots.AsReadOnly();
		removedObjectsReadOnly = removedObjects.AsReadOnly();
		removedSubtreeRootsReadOnly = removedSubtreeRoots.AsReadOnly();
		propChangesReadOnly = propChanges.AsReadOnly();
		refreshedObjectsReadOnly = refreshedObjects.AsReadOnly();
		renamedObjectsReadOnly = renamedObjects.AsReadOnly();
		partitionMergedObjectsReadOnly = partitionMergedObjects.AsReadOnly();
	}

	internal void RegisterAddedObject(MetadataObject obj)
	{
		addedObjects.Add(obj);
	}

	internal void RegisterAddedSubtree(MetadataObject subtreeRoot)
	{
		addedSubtreeRoots.Add(subtreeRoot);
	}

	internal void RegisterRemovedObject(MetadataObject obj)
	{
		removedObjects.Add(obj);
	}

	internal void RegisterRemovedSubtree(MetadataObject subtreeRoot)
	{
		removedSubtreeRoots.Add(subtreeRoot);
	}

	internal void RegisterPropertyChange(PropertyChangeEntry propertyChangeEntry)
	{
		propChanges.Add(propertyChangeEntry);
	}

	internal void RegisterObjectForRefresh(MetadataObject obj)
	{
		refreshedObjects.Add(obj);
	}

	internal void RegisterObjectForMergePartitions(MetadataObject obj)
	{
		partitionMergedObjects.Add(obj);
	}

	internal void RegisterObjectForRename(NamedMetadataObject obj)
	{
		renamedObjects.Add(obj);
	}

	internal ObjectImpact ConvertToImpact()
	{
		ObjectImpact objectImpact = new ObjectImpact();
		foreach (MetadataObject addedObject in AddedObjects)
		{
			objectImpact.RegisterAddedObject(addedObject);
		}
		foreach (MetadataObject addedSubtreeRoot in AddedSubtreeRoots)
		{
			objectImpact.RegisterAddedSubtree(addedSubtreeRoot);
		}
		foreach (MetadataObject removedObject in RemovedObjects)
		{
			objectImpact.RegisterRemovedObject(removedObject);
		}
		foreach (MetadataObject removedSubtreeRoot in RemovedSubtreeRoots)
		{
			objectImpact.RegisterRemovedSubtree(removedSubtreeRoot);
		}
		foreach (PropertyChangeEntry propChange in PropChanges)
		{
			if (propChange.IsUserProperty)
			{
				objectImpact.RegisterPropertyChange(propChange);
			}
		}
		return objectImpact;
	}
}
