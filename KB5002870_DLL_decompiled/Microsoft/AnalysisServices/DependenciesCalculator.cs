using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("786606A9-D908-42e9-95A5-8F4DDB6E8BA1")]
public sealed class DependenciesCalculator
{
	private class Node
	{
		public int Value;

		public Node Next;

		public Node(int value, Node next)
		{
			Value = value;
			Next = next;
		}
	}

	private bool atLeastOneDependencyFound;

	private Hashtable deleteDependents;

	private Hashtable invalidDependents;

	private Hashtable alterDependents;

	private bool recursive;

	public Hashtable GetDeleteDependents(Database database, object[] items, bool recursive)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (items.Length == 0 || database == null)
		{
			return new Hashtable();
		}
		deleteDependents = new Hashtable(items.Length);
		invalidDependents = new Hashtable(items.Length);
		alterDependents = new Hashtable(items.Length);
		this.recursive = recursive;
		int i = 0;
		for (int num = items.Length; i < num; i++)
		{
			object obj = items[i];
			if (obj != null && !deleteDependents.Contains(obj))
			{
				deleteDependents.Add(obj, null);
				invalidDependents.Add(obj, null);
				alterDependents.Add(obj, null);
			}
		}
		do
		{
			atLeastOneDependencyFound = false;
			RunCalculationOfDependentsOn(database.DataSources);
			RunCalculationOfDependentsOn(database.DataSourceViews);
			RunCalculationOfDependentsOn(database.DatabasePermissions);
			RunCalculationOfDependentsOn(database.Dimensions);
			RunCalculationOfDependentsOn(database.Cubes);
			RunCalculationOfDependentsOn(database.MiningStructures);
		}
		while (atLeastOneDependencyFound && recursive);
		Hashtable hashtable = new Hashtable();
		foreach (DictionaryEntry deleteDependent in deleteDependents)
		{
			if (deleteDependent.Value == null)
			{
				continue;
			}
			ArrayList arrayList = new ArrayList();
			foreach (DictionaryEntry item in (Hashtable)deleteDependent.Value)
			{
				arrayList.Add(new DependencyResult(item.Key, DependencyType.Delete, SR.DependenciesCalculator_ObjectWillBeDeleted(((ModelComponent)item.Key).FriendlyPath)));
			}
			if (arrayList.Count > 0)
			{
				hashtable.Add(deleteDependent.Key, arrayList);
			}
		}
		foreach (DictionaryEntry invalidDependent in invalidDependents)
		{
			if (invalidDependent.Value == null)
			{
				continue;
			}
			ArrayList arrayList2 = (ArrayList)hashtable[invalidDependent.Key];
			if (arrayList2 == null)
			{
				arrayList2 = new ArrayList();
			}
			foreach (DictionaryEntry item2 in (Hashtable)invalidDependent.Value)
			{
				if (!deleteDependents.Contains(item2.Key))
				{
					arrayList2.Add(new DependencyResult(item2.Key, DependencyType.Invalid, SR.DependenciesCalculator_ObjectWillRemainInvalid(((ModelComponent)item2.Key).FriendlyPath)));
				}
			}
			if (arrayList2.Count > 0)
			{
				hashtable[invalidDependent.Key] = arrayList2;
			}
		}
		foreach (DictionaryEntry alterDependent in alterDependents)
		{
			if (alterDependent.Value == null)
			{
				continue;
			}
			ArrayList arrayList3 = (ArrayList)hashtable[alterDependent.Key];
			if (arrayList3 == null)
			{
				arrayList3 = new ArrayList();
			}
			foreach (DictionaryEntry item3 in (Hashtable)alterDependent.Value)
			{
				if (!deleteDependents.Contains(item3.Key))
				{
					arrayList3.Add(new DependencyResult(item3.Key, DependencyType.Alter, SR.DependenciesCalculator_ObjectWillBeModified(((ModelComponent)item3.Key).FriendlyPath)));
				}
			}
			if (arrayList3.Count > 0)
			{
				hashtable[alterDependent.Key] = arrayList3;
			}
		}
		return hashtable;
	}

	public static IMajorObject[] OrderObjects(IMajorObject[] objects)
	{
		if (objects == null)
		{
			throw new ArgumentNullException("objects");
		}
		int num = objects.Length;
		if (num == 0)
		{
			return new IMajorObject[0];
		}
		Node[] array = new Node[num];
		int[] array2 = new int[num];
		array[0] = null;
		array2[0] = 0;
		for (int i = 1; i < num; i++)
		{
			array[i] = null;
			array2[i] = 0;
			if (objects[i] == null)
			{
				continue;
			}
			for (int j = 0; j < i; j++)
			{
				if (objects[j] != null)
				{
					if (objects[i].DependsOn(objects[j]))
					{
						array[i] = new Node(j, array[i]);
						array2[j]++;
					}
					if (objects[j].DependsOn(objects[i]))
					{
						array[j] = new Node(i, array[j]);
						array2[i]++;
					}
				}
			}
		}
		int num2 = num - 1;
		IMajorObject[] array3 = new IMajorObject[num];
		int num3 = -1;
		bool flag = false;
		while (!flag && num2 >= 0)
		{
			flag = true;
			if (num3 == -1)
			{
				for (int k = 0; k < num; k++)
				{
					if (array2[k] == 0)
					{
						num3 = k;
						break;
					}
				}
			}
			if (num3 != -1)
			{
				int num4 = num3;
				num3 = -1;
				flag = false;
				array2[num4] = -1;
				array3[num2] = objects[num4];
				num2--;
				for (Node node = array[num4]; node != null; node = node.Next)
				{
					array2[node.Value]--;
				}
			}
		}
		if (num2 != -1)
		{
			throw new InvalidOperationException(SR.OrderObjects_CircuitFound);
		}
		return array3;
	}

	private void TryAddingDependency(object item, object dependent, Hashtable dependents)
	{
		if (item == null || item == dependent)
		{
			return;
		}
		Hashtable hashtable = (Hashtable)deleteDependents[item];
		if ((hashtable != null && hashtable.Contains(dependent)) || !dependents.Contains(item))
		{
			return;
		}
		hashtable = (Hashtable)dependents[item];
		if (hashtable == null)
		{
			hashtable = (Hashtable)(dependents[item] = new Hashtable(1));
		}
		if (hashtable.Contains(dependent))
		{
			return;
		}
		hashtable.Add(dependent, null);
		if (dependents == deleteDependents)
		{
			hashtable = (Hashtable)invalidDependents[item];
			if (hashtable != null && hashtable.Contains(dependent))
			{
				hashtable.Remove(dependent);
			}
			hashtable = (Hashtable)alterDependents[item];
			if (hashtable != null && hashtable.Contains(dependent))
			{
				hashtable.Remove(dependent);
			}
			if (recursive)
			{
				if (!deleteDependents.Contains(dependent))
				{
					deleteDependents.Add(dependent, null);
				}
				if (!invalidDependents.Contains(dependent))
				{
					invalidDependents.Add(dependent, null);
				}
				if (!alterDependents.Contains(dependent))
				{
					alterDependents.Add(dependent, null);
				}
			}
		}
		atLeastOneDependencyFound = true;
	}

	private void CheckDataItemDependency(DataItem dataItem, Hashtable dependents, DimensionAttribute attribute, DataTableCollection tables, DimensionAttributeCollection sourceDimensionAttributes)
	{
		if (dataItem != null)
		{
			Binding source = dataItem.Source;
			if (source is ColumnBinding && tables != null)
			{
				TryAddingDependency(BindingResolver.GetDataTable(tables, source), attribute, dependents);
				TryAddingDependency(BindingResolver.GetDataColumn(tables, source), attribute, dependents);
			}
			else if (source is AttributeBinding && sourceDimensionAttributes != null)
			{
				TryAddingDependency(sourceDimensionAttributes.Find(((AttributeBinding)source).AttributeID), attribute, dependents);
			}
		}
	}

	private void CheckDataItemDependencyForMiningStructure(DataItem dataItem, Hashtable dependents, MiningStructureColumn msColumn, DataTableCollection tables, CubeAttributeCollection sourceCubeAttributes)
	{
		if (dataItem != null)
		{
			Binding source = dataItem.Source;
			if (source is ColumnBinding && tables != null)
			{
				TryAddingDependency(BindingResolver.GetDataTable(tables, source), msColumn, dependents);
				TryAddingDependency(BindingResolver.GetDataColumn(tables, source), msColumn, dependents);
			}
			else if (source is CubeAttributeBinding && sourceCubeAttributes != null)
			{
				TryAddingDependency(sourceCubeAttributes.Find(((CubeAttributeBinding)source).AttributeID), msColumn, dependents);
			}
		}
	}

	private void RunCalculationOfDependentsOn(DataSourceCollection col)
	{
		foreach (DataSource item in (ModelComponentCollection)col)
		{
			foreach (DataSourcePermission item2 in (ModelComponentCollection)item.DataSourcePermissions)
			{
				TryAddingDependency(item2.RoleOrNull, item2, deleteDependents);
			}
		}
	}

	private void RunCalculationOfDependentsOn(DataSourceViewCollection col)
	{
		foreach (DataSourceView item in (ModelComponentCollection)col)
		{
			TryAddingDependency(item.DataSourceOrNull, item, invalidDependents);
		}
	}

	private void RunCalculationOfDependentsOn(DatabasePermissionCollection col)
	{
		foreach (DatabasePermission item in (ModelComponentCollection)col)
		{
			TryAddingDependency(item.RoleOrNull, item, deleteDependents);
		}
	}

	private void RunCalculationOfDependentsOn(DimensionCollection col)
	{
		foreach (Dimension item in (ModelComponentCollection)col)
		{
			Binding binding = null;
			MiningModel miningModelOrNull = item.MiningModelOrNull;
			Dimension sourceDimension = item.SourceDimension;
			DimensionAttributeCollection dimensionAttributeCollection = sourceDimension?.Attributes;
			DataTableCollection tables = item.SourceSchema?.Tables;
			binding = item.Source;
			if (binding is DataSourceViewBinding)
			{
				TryAddingDependency(item.DataSourceView, item, invalidDependents);
			}
			else if (binding is DimensionBinding)
			{
				TryAddingDependency(sourceDimension, item, invalidDependents);
				TryAddingDependency(item.DataSource, item, invalidDependents);
			}
			if (miningModelOrNull != null)
			{
				TryAddingDependency(miningModelOrNull, item, invalidDependents);
				TryAddingDependency(miningModelOrNull.Parent, item, invalidDependents);
			}
			foreach (DimensionAttribute item2 in (ModelComponentCollection)item.Attributes)
			{
				foreach (AttributeRelationship item3 in (ModelComponentCollection)item2.AttributeRelationships)
				{
					TryAddingDependency(item3.AttributeOrNull, item2, alterDependents);
				}
				TryAddingDependency(item2.OrderByAttributeOrNull, item2, alterDependents);
				binding = item2.Source;
				if (binding != null)
				{
					TryAddingDependency(dimensionAttributeCollection.Find(((AttributeBinding)binding).AttributeID), item2, invalidDependents);
				}
				foreach (DataItem item4 in (IEnumerable)item2.KeyColumns)
				{
					CheckDataItemDependency(item4, invalidDependents, item2, tables, dimensionAttributeCollection);
				}
				CheckDataItemDependency(item2.NameColumn, invalidDependents, item2, tables, dimensionAttributeCollection);
				foreach (AttributeTranslation item5 in (ModelComponentCollection)item2.Translations)
				{
					CheckDataItemDependency(item5.CaptionColumn, invalidDependents, item2, tables, dimensionAttributeCollection);
				}
				CheckDataItemDependency(item2.SkippedLevelsColumn, invalidDependents, item2, tables, dimensionAttributeCollection);
				CheckDataItemDependency(item2.CustomRollupColumn, invalidDependents, item2, tables, dimensionAttributeCollection);
				CheckDataItemDependency(item2.CustomRollupPropertiesColumn, invalidDependents, item2, tables, dimensionAttributeCollection);
				CheckDataItemDependency(item2.UnaryOperatorColumn, invalidDependents, item2, tables, dimensionAttributeCollection);
			}
			foreach (Hierarchy item6 in (ModelComponentCollection)item.Hierarchies)
			{
				foreach (Level item7 in (ModelComponentCollection)item6.Levels)
				{
					TryAddingDependency(item7.SourceAttributeOrNull, item7, deleteDependents);
				}
			}
			RunCalculationOfDependentsOn(item.DimensionPermissions);
		}
	}

	private void RunCalculationOfDependentsOn(DimensionPermissionCollection col)
	{
		foreach (DimensionPermission item in (ModelComponentCollection)col)
		{
			TryAddingDependency(item.RoleOrNull, item, deleteDependents);
			foreach (AttributePermission item2 in (ModelComponentCollection)item.AttributePermissions)
			{
				TryAddingDependency(item2.AttributeOrNull, item2, deleteDependents);
			}
		}
	}

	private void RunCalculationOfDependentsOn(CubeCollection col)
	{
		foreach (Cube item in (ModelComponentCollection)col)
		{
			TryAddingDependency(item.DataSourceViewOrNull, item, invalidDependents);
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				TryAddingDependency(item2.DimensionOrNull, item2, deleteDependents);
				foreach (CubeAttribute item3 in (ModelComponentCollection)item2.Attributes)
				{
					TryAddingDependency(item3.AttributeOrNull, item3, deleteDependents);
				}
				foreach (CubeHierarchy item4 in (ModelComponentCollection)item2.Hierarchies)
				{
					TryAddingDependency(item4.HierarchyOrNull, item4, deleteDependents);
				}
			}
			RunCalculationOfDependentsOn(item.MeasureGroups);
			RunCalculationOfDependentsOn(item.Perspectives);
			RunCalculationOfDependentsOn(item.CubePermissions);
		}
	}

	private void RunCalculationOfDependentsOn(MeasureGroupCollection col)
	{
		foreach (MeasureGroup item in (ModelComponentCollection)col)
		{
			TryAddingDependency(BindingResolver.GetDataSource(item.ParentDatabaseOrNull, item.Source, followReferences: false), item, invalidDependents);
			TryAddingDependency(item.SourceCube, item, invalidDependents);
			TryAddingDependency(item.SourceMeasureGroup, item, invalidDependents);
			foreach (MeasureGroupDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				TryAddingDependency(item2.CubeDimensionOrNull, item2, deleteDependents);
				if (item2 is RegularMeasureGroupDimension)
				{
					RegularMeasureGroupDimension regularMeasureGroupDimension = (RegularMeasureGroupDimension)item2;
					foreach (MeasureGroupAttribute item3 in (ModelComponentCollection)regularMeasureGroupDimension.Attributes)
					{
						CubeAttribute cubeAttributeOrNull = item3.CubeAttributeOrNull;
						TryAddingDependency(cubeAttributeOrNull, item3, deleteDependents);
						if (item3.Type == MeasureGroupAttributeType.Granularity)
						{
							TryAddingDependency(item3, item2, invalidDependents);
						}
					}
					if (item2 is ReferenceMeasureGroupDimension)
					{
						ReferenceMeasureGroupDimension referenceMeasureGroupDimension = (ReferenceMeasureGroupDimension)item2;
						TryAddingDependency(referenceMeasureGroupDimension.IntermediateCubeDimensionOrNull, item2, deleteDependents);
						TryAddingDependency(referenceMeasureGroupDimension.IntermediateGranularityAttributeOrNull, item2, deleteDependents);
						TryAddingDependency(item.Dimensions.Find(referenceMeasureGroupDimension.IntermediateCubeDimensionID), item2, deleteDependents);
					}
				}
				else if (item2 is ManyToManyMeasureGroupDimension)
				{
					MeasureGroup measureGroupOrNull = ((ManyToManyMeasureGroupDimension)item2).MeasureGroupOrNull;
					if (measureGroupOrNull != null)
					{
						TryAddingDependency(measureGroupOrNull, item2, deleteDependents);
						TryAddingDependency(measureGroupOrNull.Dimensions.Find(item2.CubeDimensionID), item2, deleteDependents);
					}
				}
			}
			RunCalculationOfDependentsOn(item.AggregationDesigns);
			RunCalculationOfDependentsOn(item.Partitions);
		}
	}

	private void RunCalculationOfDependentsOn(PartitionCollection col)
	{
		Database database = ((MeasureGroup)(object)((ModelComponentCollection)col).Parent)?.ParentDatabaseOrNull;
		foreach (Partition item in (ModelComponentCollection)col)
		{
			TryAddingDependency(item.AggregationDesignOrNull, item, alterDependents);
			TryAddingDependency(item.SourceDataTable, item, invalidDependents);
			TryAddingDependency(BindingResolver.GetDataSource(database, item.Source, followReferences: false), item, invalidDependents);
			TryAddingDependency(BindingResolver.GetDataSourceView(database, item.Source, followReferences: false), item, invalidDependents);
			TryAddingDependency(item.RemoteDataSourceOrNull, item, invalidDependents);
		}
	}

	private void RunCalculationOfDependentsOn(AggregationDesignCollection col)
	{
		foreach (AggregationDesign item in (ModelComponentCollection)col)
		{
			foreach (AggregationDesignDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				TryAddingDependency(item2.MeasureGroupDimensionOrNull, item2, deleteDependents);
				foreach (AggregationDesignAttribute item3 in (ModelComponentCollection)item2.Attributes)
				{
					TryAddingDependency(item3.CubeAttributeOrNull, item3, deleteDependents);
				}
			}
			foreach (Aggregation item4 in (ModelComponentCollection)item.Aggregations)
			{
				foreach (AggregationDimension item5 in (ModelComponentCollection)item4.Dimensions)
				{
					TryAddingDependency(item5.MeasureGroupDimensionOrNull, item5, deleteDependents);
					foreach (AggregationAttribute item6 in (ModelComponentCollection)item5.Attributes)
					{
						TryAddingDependency(item6.CubeAttributeOrNull, item6, deleteDependents);
					}
				}
			}
		}
	}

	private void RunCalculationOfDependentsOn(PerspectiveCollection col)
	{
		foreach (Perspective item in (ModelComponentCollection)col)
		{
			foreach (PerspectiveDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				TryAddingDependency(item2.CubeDimensionOrNull, item2, deleteDependents);
				foreach (PerspectiveAttribute item3 in (ModelComponentCollection)item2.Attributes)
				{
					TryAddingDependency(item3.CubeAttributeOrNull, item3, deleteDependents);
				}
				foreach (PerspectiveHierarchy item4 in (ModelComponentCollection)item2.Hierarchies)
				{
					TryAddingDependency(item4.CubeHierarchyOrNull, item4, deleteDependents);
				}
			}
			foreach (PerspectiveMeasureGroup item5 in (ModelComponentCollection)item.MeasureGroups)
			{
				TryAddingDependency(item5.MeasureGroupOrNull, item5, deleteDependents);
				foreach (PerspectiveMeasure item6 in (ModelComponentCollection)item5.Measures)
				{
					TryAddingDependency(item6.MeasureOrNull, item6, deleteDependents);
				}
			}
			foreach (PerspectiveKpi item7 in (ModelComponentCollection)item.Kpis)
			{
				TryAddingDependency(item7.KpiOrNull, item7, deleteDependents);
			}
		}
	}

	private void RunCalculationOfDependentsOn(CubePermissionCollection col)
	{
		Cube cube = (Cube)(object)((ModelComponentCollection)col).Parent;
		if (cube == null)
		{
			return;
		}
		_ = cube.Perspectives;
		foreach (CubePermission item in (ModelComponentCollection)col)
		{
			TryAddingDependency(item.RoleOrNull, item, deleteDependents);
			foreach (CubeDimensionPermission item2 in (ModelComponentCollection)item.DimensionPermissions)
			{
				TryAddingDependency(item2.CubeDimensionOrNull, item2, deleteDependents);
				foreach (AttributePermission item3 in (ModelComponentCollection)item2.AttributePermissions)
				{
					TryAddingDependency(item3.CubeAttributeOrNull, item3, deleteDependents);
				}
			}
		}
	}

	private void RunCalculationOfDependentsOn(MiningStructureCollection col)
	{
		foreach (MiningStructure item in (ModelComponentCollection)col)
		{
			Binding source = item.Source;
			_ = item.Columns;
			Cube cube = BindingResolver.GetCube(item, source);
			CubeDimension cubeDimension = BindingResolver.GetCubeDimension(item, source);
			DataTableCollection dataTables = item.SourceSchema?.Tables;
			if (source is DataSourceViewBinding)
			{
				TryAddingDependency(item.DataSourceView, item, invalidDependents);
			}
			else if (source is CubeDimensionBinding)
			{
				TryAddingDependency(item.DataSource, item, invalidDependents);
				TryAddingDependency(cube, item, invalidDependents);
				TryAddingDependency(cubeDimension, item, invalidDependents);
			}
			RunCalculationOfDependentsOn(item.Columns, cubeDimension, dataTables);
			RunCalculationOfDependentsOn(item.MiningStructurePermissions);
		}
	}

	private void RunCalculationOfDependentsOn(MiningStructureColumnCollection col, CubeDimension sourceCubeDimension, DataTableCollection dataTables)
	{
		CubeAttributeCollection cubeAttributeCollection = sourceCubeDimension?.Attributes;
		foreach (MiningStructureColumn item in (ModelComponentCollection)col)
		{
			if (item is ScalarMiningStructureColumn)
			{
				ScalarMiningStructureColumn scalarMiningStructureColumn = (ScalarMiningStructureColumn)item;
				if (sourceCubeDimension != null)
				{
					Binding source = scalarMiningStructureColumn.Source;
					if (source is CubeAttributeBinding)
					{
						TryAddingDependency(sourceCubeDimension.Attributes.Find(((CubeAttributeBinding)source).AttributeID), item, invalidDependents);
					}
					else if (source is MeasureBinding)
					{
						Measure measure = BindingResolver.GetMeasure(sourceCubeDimension.ParentOrNull, (MeasureBinding)source);
						if (measure != null)
						{
							TryAddingDependency(measure, item, invalidDependents);
							TryAddingDependency(measure.Parent, item, invalidDependents);
						}
					}
				}
				StringCollection classifiedColumns = scalarMiningStructureColumn.ClassifiedColumns;
				int i = 0;
				for (int count = classifiedColumns.Count; i < count; i++)
				{
					TryAddingDependency(col.Find(classifiedColumns[i]), item, invalidDependents);
				}
				if (dataTables != null)
				{
					foreach (DataItem item2 in (IEnumerable)scalarMiningStructureColumn.KeyColumns)
					{
						CheckDataItemDependencyForMiningStructure(item2, invalidDependents, item, dataTables, cubeAttributeCollection);
					}
				}
				if (dataTables == null && cubeAttributeCollection == null)
				{
					continue;
				}
				foreach (AttributeTranslation item3 in (ModelComponentCollection)scalarMiningStructureColumn.Translations)
				{
					CheckDataItemDependencyForMiningStructure(item3.CaptionColumn, invalidDependents, item, dataTables, cubeAttributeCollection);
				}
			}
			else
			{
				_ = item is TableMiningStructureColumn;
			}
		}
	}

	private void RunCalculationOfDependentsOn(MiningStructurePermissionCollection col)
	{
		foreach (MiningStructurePermission item in (ModelComponentCollection)col)
		{
			TryAddingDependency(item.RoleOrNull, item, deleteDependents);
		}
	}
}
