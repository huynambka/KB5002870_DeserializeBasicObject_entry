using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingPerspective : IDataModelingPerspective, IDataModelingObject, IEnumerable<IDataModelingObjectReference>, IEnumerable, ITranslatableObject
{
	private string name;

	private string description = string.Empty;

	private HashSet<IDataModelingObjectReference> visibleObjects;

	private DataModelingTranslationCollection translations;

	private DataModelingSandbox sandbox;

	private IDataModelingObjectCollection<DataModelingPerspective> parentCollection;

	private static readonly ImpactTransform<DataModelingPerspective>[] impactItemTransformRules;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			if (string.CompareOrdinal(name, value) != 0)
			{
				string oldValue = name;
				name = value;
				OnPropertyChanged(() => Name, oldValue);
			}
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			string oldValue = description;
			description = value ?? string.Empty;
			OnPropertyChanged(() => Description, oldValue);
		}
	}

	public DataModelingTranslationCollection Translations
	{
		get
		{
			if (translations == null)
			{
				translations = new DataModelingTranslationCollection(sandbox, this, null);
			}
			return translations;
		}
	}

	public IList<int> ExistingLocales => Translations.ExistingLocales;

	public string ObjectType => StorageSR.PerspectiveObjectType;

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	public event EventHandler<NotifyCollectionChangedEventArgs> ItemAdded;

	public event EventHandler<NotifyCollectionChangedEventArgs> ItemRemoved;

	public DataModelingPerspective(DataModelingSandbox sandbox, IDataModelingObjectCollection<DataModelingPerspective> collection)
	{
		visibleObjects = new HashSet<IDataModelingObjectReference>();
		this.sandbox = sandbox;
		translations = new DataModelingTranslationCollection(sandbox, this, null);
		parentCollection = collection;
	}

	public DataModelingPerspective(DataModelingPerspective perspective)
	{
		name = perspective.Name;
		description = perspective.Description;
		visibleObjects = new HashSet<IDataModelingObjectReference>(perspective.visibleObjects);
		parentCollection = perspective.parentCollection;
		translations = new DataModelingTranslationCollection(perspective.translations);
	}

	public void Add(IDataModelingObjectReference reference)
	{
		if (reference == null)
		{
			throw new ArgumentNullException("reference");
		}
		if (!IsAllowedReferenceType(reference))
		{
			throw new ArgumentException("Reference is not of a type supported by perspectives.", "reference");
		}
		if (visibleObjects.Add(reference))
		{
			OnItemAdded(reference);
		}
	}

	public void Add(DataModelingMeasure measure)
	{
		if (measure == null)
		{
			throw new ArgumentNullException("measure");
		}
		Add(new MeasureRef(measure));
	}

	public void Add(DataModelingColumn column)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		Add(new ColumnRef(column));
	}

	public void Add(DataModelingHierarchy hierarchy)
	{
		if (hierarchy == null)
		{
			throw new ArgumentNullException("hierarchy");
		}
		Add(new HierarchyRef(hierarchy));
	}

	public void Remove(IDataModelingObjectReference reference)
	{
		if (reference == null)
		{
			throw new ArgumentNullException("reference");
		}
		if (visibleObjects.Remove(reference))
		{
			OnItemRemoved(reference);
		}
	}

	public void Remove(DataModelingMeasure measure)
	{
		if (measure == null)
		{
			throw new ArgumentNullException("measure");
		}
		Remove(new MeasureRef(measure));
	}

	public void Remove(DataModelingColumn column)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		Remove(new ColumnRef(column));
	}

	public void Remove(DataModelingHierarchy hierarchy)
	{
		if (hierarchy == null)
		{
			throw new ArgumentNullException("hierarchy");
		}
		Remove(new HierarchyRef(hierarchy));
	}

	public void Remove(DataModelingTable table)
	{
		if (table == null)
		{
			throw new ArgumentNullException("table");
		}
		foreach (IDataModelingObjectReference item in GetReferencesByTable(table.Name))
		{
			Remove(item);
		}
	}

	public bool Contains(IDataModelingObjectReference reference)
	{
		if (reference == null)
		{
			throw new ArgumentNullException("reference");
		}
		return visibleObjects.Contains(reference);
	}

	public bool Contains(DataModelingMeasure measure)
	{
		if (measure == null)
		{
			throw new ArgumentNullException("measure");
		}
		return Contains(new MeasureRef(measure));
	}

	public bool Contains(DataModelingColumn column)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		return Contains(new ColumnRef(column));
	}

	public bool Contains(DataModelingHierarchy hierarchy)
	{
		if (hierarchy == null)
		{
			throw new ArgumentNullException("hierarchy");
		}
		return Contains(new HierarchyRef(hierarchy));
	}

	public bool Contains(DataModelingTable table)
	{
		if (table == null)
		{
			throw new ArgumentNullException("table");
		}
		if (!table.Columns.Any((DataModelingColumn col) => Contains(col)))
		{
			return table.Measures.Any((DataModelingMeasure measure) => Contains(measure));
		}
		return true;
	}

	public void Clear()
	{
		if (visibleObjects.Count <= 0)
		{
			return;
		}
		HashSet<IDataModelingObjectReference> hashSet = new HashSet<IDataModelingObjectReference>();
		foreach (IDataModelingObjectReference visibleObject in visibleObjects)
		{
			hashSet.Add(visibleObject);
		}
		visibleObjects.Clear();
		foreach (IDataModelingObjectReference item in hashSet)
		{
			OnItemRemoved(item);
		}
	}

	public List<DataModelingTable> GetPerspectiveTables()
	{
		List<DataModelingTable> list = new List<DataModelingTable>();
		using IEnumerator<IDataModelingObjectReference> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			IDataModelingObjectReference current = enumerator.Current;
			string tableName = GetParentTableName(current);
			if (!string.IsNullOrEmpty(tableName) && !list.Any((DataModelingTable e) => e.Name == tableName))
			{
				list.Add(sandbox.Tables[tableName]);
			}
		}
		return list;
	}

	public List<IDataModelingObjectReference> GetReferencesByTable(string tableName)
	{
		List<IDataModelingObjectReference> list = new List<IDataModelingObjectReference>();
		using IEnumerator<IDataModelingObjectReference> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			IDataModelingObjectReference current = enumerator.Current;
			if (GetParentTableName(current) == tableName)
			{
				list.Add(current);
			}
		}
		return list;
	}

	private ObjectPathImpactItem GetCreatedImpactIfRelationshipRelevant(ObjectPath createRelationshipImpactPath)
	{
		string[] array = new string[4];
		createRelationshipImpactPath.Match(new string[9] { "Relationships", "FromTable", null, "FromColumn", null, "ToTable", null, "ToColumn", null }, ref array);
		ColumnRef reference = new ColumnRef(array[0], array[1]);
		ColumnRef reference2 = new ColumnRef(array[2], array[3]);
		if (Contains(reference) && Contains(reference2))
		{
			return QualifyCreatedImpactWithPerspective(createRelationshipImpactPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetCreatedImpactIfKpiRelevant(ObjectPath createKpiImpactPath)
	{
		string[] array = new string[2];
		createKpiImpactPath.Match(new string[5] { "Tables", null, "Measures", null, "KPI" }, ref array);
		MeasureRef reference = new MeasureRef(array[0], array[1]);
		if (Contains(reference))
		{
			return QualifyCreatedImpactWithPerspective(createKpiImpactPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetDeletedImpactIfRelationshipRelevant(ObjectPath deleteRelationshipImpactPreviousPath)
	{
		string[] array = new string[4];
		deleteRelationshipImpactPreviousPath.Match(new string[9] { "Relationships", "FromTable", null, "FromColumn", null, "ToTable", null, "ToColumn", null }, ref array);
		ColumnRef reference = new ColumnRef(array[0], array[1]);
		ColumnRef reference2 = new ColumnRef(array[2], array[3]);
		if (Contains(reference) && Contains(reference2))
		{
			return QualifyDeletedImpactWithPerspective(deleteRelationshipImpactPreviousPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetDeletedImpactIfKpiRelevant(ObjectPath deleteKpiImpactPath)
	{
		string[] array = new string[2];
		deleteKpiImpactPath.Match(new string[5] { "Tables", null, "Measures", null, "KPI" }, ref array);
		MeasureRef reference = new MeasureRef(array[0], array[1]);
		if (Contains(reference))
		{
			return QualifyDeletedImpactWithPerspective(deleteKpiImpactPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetDeletedAllowedTypeObjImpactIfRelevant(ObjectPath deleteAllowedTypeObjImpactPreviousPath)
	{
		IDataModelingObjectReference mentionedAllowedTypeObjectReference = GetMentionedAllowedTypeObjectReference(deleteAllowedTypeObjImpactPreviousPath);
		if (mentionedAllowedTypeObjectReference == null)
		{
			return null;
		}
		if (Contains(mentionedAllowedTypeObjectReference))
		{
			return QualifyDeletedImpactWithPerspective(deleteAllowedTypeObjImpactPreviousPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetDeletedImpactIfTableRelevant(ObjectPath deleteTableImpactPreviousPath)
	{
		string[] array = new string[1];
		deleteTableImpactPreviousPath.Match(new string[2] { "Tables", null }, ref array);
		if (IsTableConsideredInPerspective(array[0]))
		{
			return QualifyDeletedImpactWithPerspective(deleteTableImpactPreviousPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetMovedAllowedTypeObjImpactIfRelevant(ObjectPath moveAllowedTypeObjImpactPreviousPath, ObjectPath moveAllowedTypeObjImpactPath)
	{
		IDataModelingObjectReference mentionedAllowedTypeObjectReference = GetMentionedAllowedTypeObjectReference(moveAllowedTypeObjImpactPreviousPath);
		if (mentionedAllowedTypeObjectReference == null)
		{
			return null;
		}
		if (Contains(mentionedAllowedTypeObjectReference))
		{
			return QualifyMovedImpactWithPerspective(moveAllowedTypeObjImpactPreviousPath, moveAllowedTypeObjImpactPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetMovedImpactIfTableRelevant(ObjectPath moveTableImpactPreviousPath, ObjectPath moveTableImpactPath)
	{
		string[] array = new string[1];
		moveTableImpactPreviousPath.Match(new string[2] { "Tables", null }, ref array);
		if (IsTableConsideredInPerspective(array[0]))
		{
			return QualifyMovedImpactWithPerspective(moveTableImpactPreviousPath, moveTableImpactPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetUpdatedImpactIfRelationshipRelevant(ObjectPath updateRelationshipImpactPreviousPath)
	{
		string[] array = new string[4];
		updateRelationshipImpactPreviousPath.MatchStart(new string[9] { "Relationships", "FromTable", null, "FromColumn", null, "ToTable", null, "ToColumn", null }, ref array);
		ColumnRef reference = new ColumnRef(array[0], array[1]);
		ColumnRef reference2 = new ColumnRef(array[2], array[3]);
		if (Contains(reference) && Contains(reference2))
		{
			return QualifyUpdatedImpactWithPerspective(updateRelationshipImpactPreviousPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetUpdatedAllowedTypeObjImpactIfRelevant(ObjectPath updateAllowedTypeObjImpactPreviousPath)
	{
		IDataModelingObjectReference mentionedAllowedTypeObjectReference = GetMentionedAllowedTypeObjectReference(updateAllowedTypeObjImpactPreviousPath);
		if (mentionedAllowedTypeObjectReference == null)
		{
			return null;
		}
		if (Contains(mentionedAllowedTypeObjectReference))
		{
			return QualifyUpdatedImpactWithPerspective(updateAllowedTypeObjImpactPreviousPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetUpdatedImpactIfTableRelevant(ObjectPath updateTableImpactPreviousPath)
	{
		string[] array = new string[1];
		updateTableImpactPreviousPath.MatchStart(new string[2] { "Tables", null }, ref array);
		if (IsTableConsideredInPerspective(array[0]))
		{
			return QualifyUpdatedImpactWithPerspective(updateTableImpactPreviousPath);
		}
		return null;
	}

	private ObjectPathImpactItem GetUpdatedImpactWithNoObjectMentioned(ObjectPath updateImpact)
	{
		return QualifyUpdatedImpactWithPerspective(updateImpact);
	}

	private bool IsTableConsideredInPerspective(string tableName)
	{
		using (IEnumerator<IDataModelingObjectReference> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IDataModelingObjectReference current = enumerator.Current;
				string parentTableName = GetParentTableName(current);
				if (!string.IsNullOrEmpty(parentTableName) && string.CompareOrdinal(tableName, parentTableName) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private ObjectPathImpactItem QualifyCreatedImpactWithPerspective(ObjectPath originalImpactPath)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ObjectPath val = new ObjectPath(new string[2] { "Perspectives", name });
		return new ObjectPathImpactItem((ImpactType)0, ObjectPath.Concatenate((ObjectPath[])(object)new ObjectPath[2] { val, originalImpactPath }), (ObjectPath)null);
	}

	private ObjectPathImpactItem QualifyDeletedImpactWithPerspective(ObjectPath originalImpactPreviousPath)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ObjectPath val = new ObjectPath(new string[2] { "Perspectives", name });
		return new ObjectPathImpactItem((ImpactType)2, (ObjectPath)null, ObjectPath.Concatenate((ObjectPath[])(object)new ObjectPath[2] { val, originalImpactPreviousPath }));
	}

	private ObjectPathImpactItem QualifyUpdatedImpactWithPerspective(ObjectPath originalImpactPreviousPath)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ObjectPath val = new ObjectPath(new string[2] { "Perspectives", name });
		return new ObjectPathImpactItem((ImpactType)3, (ObjectPath)null, ObjectPath.Concatenate((ObjectPath[])(object)new ObjectPath[2] { val, originalImpactPreviousPath }));
	}

	private ObjectPathImpactItem QualifyMovedImpactWithPerspective(ObjectPath originalImpactPreviousPath, ObjectPath originalImpactPath)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		ObjectPath val = new ObjectPath(new string[2] { "Perspectives", name });
		return new ObjectPathImpactItem((ImpactType)1, ObjectPath.Concatenate((ObjectPath[])(object)new ObjectPath[2] { val, originalImpactPath }), ObjectPath.Concatenate((ObjectPath[])(object)new ObjectPath[2] { val, originalImpactPreviousPath }));
	}

	protected virtual void OnPropertyChanged(Expression<Func<object>> property, object oldValue)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(NotifyHelper.Name<object>(property), oldValue));
		}
	}

	protected virtual void OnItemAdded(IDataModelingObjectReference objRef)
	{
		if (this.ItemAdded != null)
		{
			List<ObjectPath> list = new List<ObjectPath>();
			list.Add(objRef.ObjectPath);
			this.ItemAdded(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, list));
		}
	}

	protected virtual void OnItemRemoved(IDataModelingObjectReference objRef)
	{
		if (this.ItemRemoved != null)
		{
			List<ObjectPath> list = new List<ObjectPath>();
			list.Add(objRef.ObjectPath);
			this.ItemRemoved(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, list));
		}
	}

	protected virtual void OnUnknownUpdate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(string.Empty, (object)null));
		}
	}

	private bool IsAllowedReferenceType(IDataModelingObjectReference reference)
	{
		if (reference is MeasureRef || reference is ColumnRef || reference is HierarchyRef)
		{
			return true;
		}
		return false;
	}

	internal IDataModelingObjectReference GetMentionedAllowedTypeObjectReference(ObjectPath impactPath)
	{
		string[] array = new string[2];
		IDataModelingObjectReference result = null;
		if (impactPath.MatchStart(new string[5] { "Tables", null, "Measures", null, "KPI" }, ref array))
		{
			result = new MeasureRef(array[0], array[1]);
		}
		else if (impactPath.MatchStart(new string[4] { "Tables", null, "Measures", null }, ref array))
		{
			result = new MeasureRef(array[0], array[1]);
		}
		else if (impactPath.MatchStart(new string[4] { "Tables", null, "Columns", null }, ref array))
		{
			result = new ColumnRef(array[0], array[1]);
		}
		else if (impactPath.MatchStart(new string[4] { "Tables", null, "Hierarchies", null }, ref array))
		{
			result = new HierarchyRef(array[0], array[1]);
		}
		return result;
	}

	internal static string GetParentTableName(IDataModelingObjectReference objRef)
	{
		MeasureRef measureRef = objRef as MeasureRef;
		if (measureRef != null)
		{
			return measureRef.TableName;
		}
		ColumnRef columnRef = objRef as ColumnRef;
		if (columnRef != null)
		{
			return columnRef.TableName;
		}
		HierarchyRef hierarchyRef = objRef as HierarchyRef;
		if (hierarchyRef != null)
		{
			return hierarchyRef.TableName;
		}
		return null;
	}

	internal ObjectPathImpactItem GetAdditionalRelevantImpact(ObjectPathImpactItem impactItem)
	{
		ImpactTransform<DataModelingPerspective>[] array = impactItemTransformRules;
		foreach (ImpactTransform<DataModelingPerspective> val in array)
		{
			Func<DataModelingPerspective, ObjectPathImpactItem> func = null;
			if (val.TryApply(impactItem, ref func))
			{
				return func(this);
			}
		}
		return null;
	}

	public IEnumerator<IDataModelingObjectReference> GetEnumerator()
	{
		return visibleObjects.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return visibleObjects.GetEnumerator();
	}

	public IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		return Translations.GetAllTranslations();
	}

	public void ReadTranslationsFromModel(ITranslationCollector collector)
	{
		collector.ParseDataModelingPerspective(this);
	}

	public void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription)
	{
		Translations.WriteAllTranslations(translationFeed);
		Description = defaultDescription;
	}

	public void WriteTranslationsToModel(ITranslationHolder holder)
	{
		holder.WriteDataModelingPerspective(this);
	}

	public void UpdateNowOrLater()
	{
		if (parentCollection != null)
		{
			parentCollection.UpdateNowOrLater();
		}
	}

	static DataModelingPerspective()
	{
		ImpactTransform<DataModelingPerspective>[] array = new ImpactTransform<DataModelingPerspective>[19]
		{
			ImpactTransform<DataModelingPerspective>.TransformCreated(new string[9] { "Relationships", "FromTable", null, "FromColumn", null, "ToTable", null, "ToColumn", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetCreatedImpactIfRelationshipRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformCreated(new string[5] { "Tables", null, "Measures", null, "KPI" }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetCreatedImpactIfKpiRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformDeleted(new string[9] { "Relationships", "FromTable", null, "FromColumn", null, "ToTable", null, "ToColumn", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetDeletedImpactIfRelationshipRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformDeleted(new string[5] { "Tables", null, "Measures", null, "KPI" }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetDeletedImpactIfKpiRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformDeleted(new string[4] { "Tables", null, "Columns", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetDeletedAllowedTypeObjImpactIfRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformDeleted(new string[4] { "Tables", null, "Measures", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetDeletedAllowedTypeObjImpactIfRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformDeleted(new string[4] { "Tables", null, "Hierarchies", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetDeletedAllowedTypeObjImpactIfRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformDeleted(new string[2] { "Tables", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetDeletedImpactIfTableRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformUpdatedStartWith(new string[9] { "Relationships", "FromTable", null, "FromColumn", null, "ToTable", null, "ToColumn", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetUpdatedImpactIfRelationshipRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformUpdatedStartWith(new string[4] { "Tables", null, "Columns", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetUpdatedAllowedTypeObjImpactIfRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformUpdatedStartWith(new string[4] { "Tables", null, "Measures", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetUpdatedAllowedTypeObjImpactIfRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformUpdatedStartWith(new string[4] { "Tables", null, "Hierarchies", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetUpdatedAllowedTypeObjImpactIfRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformUpdatedStartWith(new string[2] { "Tables", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetUpdatedImpactIfTableRelevant(matchedPath))),
			ImpactTransform<DataModelingPerspective>.TransformUpdatedStartWith(new string[1] { "CalculatedData" }, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => (ObjectPathImpactItem)null)),
			null,
			null,
			null,
			null,
			null
		};
		string[] array2 = new string[1];
		array[14] = ImpactTransform<DataModelingPerspective>.TransformUpdatedStartWith(array2, (Func<DataModelingPerspective, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath matchedPath) => p.GetUpdatedImpactWithNoObjectMentioned(matchedPath)));
		array[15] = ImpactTransform<DataModelingPerspective>.TransformMoved(new string[4] { "Tables", null, "Columns", null }, new string[4] { "Tables", null, "Columns", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath oldMatches, ObjectPath newMatches) => p.GetMovedAllowedTypeObjImpactIfRelevant(oldMatches, newMatches)));
		array[16] = ImpactTransform<DataModelingPerspective>.TransformMoved(new string[4] { "Tables", null, "Measures", null }, new string[4] { "Tables", null, "Measures", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath oldMatches, ObjectPath newMatches) => p.GetMovedAllowedTypeObjImpactIfRelevant(oldMatches, newMatches)));
		array[17] = ImpactTransform<DataModelingPerspective>.TransformMoved(new string[4] { "Tables", null, "Hierarchies", null }, new string[4] { "Tables", null, "Hierarchies", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath oldMatches, ObjectPath newMatches) => p.GetMovedAllowedTypeObjImpactIfRelevant(oldMatches, newMatches)));
		array[18] = ImpactTransform<DataModelingPerspective>.TransformMoved(new string[2] { "Tables", null }, new string[2] { "Tables", null }, (Func<DataModelingPerspective, ObjectPath, ObjectPath, ObjectPathImpactItem>)((DataModelingPerspective p, ObjectPath oldMatches, ObjectPath newMatches) => p.GetMovedImpactIfTableRelevant(oldMatches, newMatches)));
		impactItemTransformRules = array;
	}
}
