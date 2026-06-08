using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.AnalysisServices.Tabular;

public class ObjectImpact
{
	private static ObjectImpact emptyImpact = new ObjectImpact();

	private List<MetadataObject> addedObjects;

	private List<MetadataObject> addedSubtreeRoots;

	private List<MetadataObject> removedObjects;

	private List<RemovedSubtreeEntry> removedSubtreeRoots;

	private List<PropertyChangeEntry> propChanges;

	private ReadOnlyCollection<MetadataObject> addedObjectsReadOnly;

	private ReadOnlyCollection<MetadataObject> addedSubtreeRootsReadOnly;

	private ReadOnlyCollection<MetadataObject> removedObjectsReadOnly;

	private ReadOnlyCollection<RemovedSubtreeEntry> removedSubtreeRootsReadOnly;

	private ReadOnlyCollection<PropertyChangeEntry> propChangesReadOnly;

	public ReadOnlyCollection<MetadataObject> AddedObjects => addedObjectsReadOnly;

	public ReadOnlyCollection<MetadataObject> AddedSubtreeRoots => addedSubtreeRootsReadOnly;

	public ReadOnlyCollection<MetadataObject> RemovedObjects => removedObjectsReadOnly;

	public ReadOnlyCollection<RemovedSubtreeEntry> RemovedSubtreeRoots => removedSubtreeRootsReadOnly;

	public ReadOnlyCollection<PropertyChangeEntry> PropertyChanges => propChangesReadOnly;

	public bool IsEmpty
	{
		get
		{
			if (AddedObjects.Count == 0 && RemovedObjects.Count == 0)
			{
				return PropertyChanges.Count == 0;
			}
			return false;
		}
	}

	internal static ObjectImpact Empty => emptyImpact;

	internal ObjectImpact()
	{
		addedObjects = new List<MetadataObject>();
		addedSubtreeRoots = new List<MetadataObject>();
		removedObjects = new List<MetadataObject>();
		removedSubtreeRoots = new List<RemovedSubtreeEntry>();
		propChanges = new List<PropertyChangeEntry>();
		addedObjectsReadOnly = addedObjects.AsReadOnly();
		addedSubtreeRootsReadOnly = addedSubtreeRoots.AsReadOnly();
		removedObjectsReadOnly = removedObjects.AsReadOnly();
		removedSubtreeRootsReadOnly = removedSubtreeRoots.AsReadOnly();
		propChangesReadOnly = propChanges.AsReadOnly();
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
		removedSubtreeRoots.Add(new RemovedSubtreeEntry
		{
			RemovedObject = subtreeRoot,
			LastParent = subtreeRoot.LastParent
		});
	}

	internal void RegisterPropertyChange(PropertyChangeEntry propertyChangeEntry)
	{
		propChanges.Add(propertyChangeEntry);
	}
}
