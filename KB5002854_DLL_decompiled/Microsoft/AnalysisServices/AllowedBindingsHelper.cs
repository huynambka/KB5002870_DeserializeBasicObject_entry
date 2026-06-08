using System;

namespace Microsoft.AnalysisServices;

public sealed class AllowedBindingsHelper
{
	internal const string DimensionAttributeValueColumn = "ValueColumn";

	internal const string TableMiningStructureColumnForeignKeyColumns = "ForeignKeyColumns";

	public static readonly string DimensionSource = typeof(Dimension).GetProperty("Source").Name;

	public static readonly string DimensionAttributeSource = typeof(DimensionAttribute).GetProperty("Source").Name;

	public static readonly string DimensionAttributeKeyColumns = typeof(DimensionAttribute).GetProperty("KeyColumns").Name;

	public static readonly string DimensionAttributeNameColumn = typeof(DimensionAttribute).GetProperty("NameColumn").Name;

	public static readonly string DimensionAttributeSkippedLevelsColumn = typeof(DimensionAttribute).GetProperty("SkippedLevelsColumn").Name;

	public static readonly string DimensionAttributeCustomRollupColumn = typeof(DimensionAttribute).GetProperty("CustomRollupColumn").Name;

	public static readonly string DimensionAttributeCustomRollupPropertiesColumn = typeof(DimensionAttribute).GetProperty("CustomRollupPropertiesColumn").Name;

	public static readonly string DimensionAttributeUnaryOperatorColumn = typeof(DimensionAttribute).GetProperty("UnaryOperatorColumn").Name;

	public static readonly string AttributeTranslationCaptionColumn = typeof(AttributeTranslation).GetProperty("CaptionColumn").Name;

	public static readonly string CubeSource = typeof(Cube).GetProperty("Source").Name;

	public static readonly string DrillThroughActionColumns = typeof(DrillThroughAction).GetProperty("Columns").Name;

	public static readonly string MeasureGroupSource = typeof(MeasureGroup).GetProperty("Source").Name;

	public static readonly string MeasureGroupDimensionSource = typeof(MeasureGroupDimension).GetProperty("Source").Name;

	public static readonly string MeasureGroupAttributeKeyColumns = typeof(MeasureGroupAttribute).GetProperty("KeyColumns").Name;

	public static readonly string MeasureSource = typeof(Measure).GetProperty("Source").Name;

	public static readonly string PartitionSource = typeof(Partition).GetProperty("Source").Name;

	public static readonly string MiningStructureSource = typeof(MiningStructure).GetProperty("Source").Name;

	public static readonly string ScalarMiningStructureColumnSource = typeof(ScalarMiningStructureColumn).GetProperty("Source").Name;

	public static readonly string ScalarMiningStructureColumnKeyColumns = typeof(ScalarMiningStructureColumn).GetProperty("KeyColumns").Name;

	public static readonly string ScalarMiningStructureColumnNameColumn = typeof(ScalarMiningStructureColumn).GetProperty("NameColumn").Name;

	public static readonly string TableMiningStructureColumnSourceMeasureGroup = typeof(TableMiningStructureColumn).GetProperty("SourceMeasureGroup").Name;

	private static readonly Type[] EmptyResult = new Type[0];

	private AllowedBindingsHelper()
	{
	}

	public static Type[] GetAllowedBindingTypes(object obj, string property)
	{
		if (obj is Dimension)
		{
			if (property == DimensionSource)
			{
				return new Type[4]
				{
					typeof(DataSourceViewBinding),
					typeof(DimensionBinding),
					typeof(CubeDimensionBinding),
					typeof(TimeBinding)
				};
			}
		}
		else if (obj is DimensionAttribute)
		{
			Dimension parentOrNull = ((DimensionAttribute)obj).ParentOrNull;
			bool flag = parentOrNull == null || null == parentOrNull.Source;
			bool flag2 = flag || parentOrNull.IsLinked;
			bool flag3 = flag || parentOrNull.Source is TimeBinding;
			bool flag4 = flag || parentOrNull.Source is DataSourceViewBinding;
			if (property == DimensionAttributeSource)
			{
				if (flag2)
				{
					return new Type[2]
					{
						typeof(AttributeBinding),
						typeof(UserDefinedGroupBinding)
					};
				}
			}
			else if (property == DimensionAttributeKeyColumns)
			{
				if (flag4)
				{
					if (flag2)
					{
						if (flag3)
						{
							return new Type[5]
							{
								typeof(ColumnBinding),
								typeof(AttributeBinding),
								typeof(TimeAttributeBinding),
								typeof(RowNumberBinding),
								typeof(ExpressionBinding)
							};
						}
						return new Type[4]
						{
							typeof(ColumnBinding),
							typeof(AttributeBinding),
							typeof(RowNumberBinding),
							typeof(ExpressionBinding)
						};
					}
					if (flag3)
					{
						return new Type[4]
						{
							typeof(ColumnBinding),
							typeof(TimeAttributeBinding),
							typeof(RowNumberBinding),
							typeof(ExpressionBinding)
						};
					}
					return new Type[3]
					{
						typeof(ColumnBinding),
						typeof(RowNumberBinding),
						typeof(ExpressionBinding)
					};
				}
				if (flag2)
				{
					if (flag3)
					{
						return new Type[2]
						{
							typeof(AttributeBinding),
							typeof(TimeAttributeBinding)
						};
					}
					return new Type[1] { typeof(AttributeBinding) };
				}
				if (flag3)
				{
					return new Type[1] { typeof(TimeAttributeBinding) };
				}
			}
			else if (property == DimensionAttributeNameColumn || property == DimensionAttributeSkippedLevelsColumn || property == DimensionAttributeCustomRollupColumn || property == DimensionAttributeCustomRollupPropertiesColumn || property == DimensionAttributeUnaryOperatorColumn || property == "ValueColumn")
			{
				if (flag4)
				{
					if (flag2)
					{
						return new Type[2]
						{
							typeof(ColumnBinding),
							typeof(AttributeBinding)
						};
					}
					return new Type[1] { typeof(ColumnBinding) };
				}
				if (flag2)
				{
					return new Type[1] { typeof(AttributeBinding) };
				}
			}
		}
		else if (obj is AttributeTranslation)
		{
			if (property == AttributeTranslationCaptionColumn)
			{
				return new Type[2]
				{
					typeof(ColumnBinding),
					typeof(AttributeBinding)
				};
			}
		}
		else if (obj is Cube)
		{
			if (property == CubeSource)
			{
				return new Type[1] { typeof(DataSourceViewBinding) };
			}
		}
		else if (obj is DrillThroughAction)
		{
			if (property == DrillThroughActionColumns)
			{
				return new Type[2]
				{
					typeof(MeasureBinding),
					typeof(CubeAttributeBinding)
				};
			}
		}
		else if (obj is MeasureGroup)
		{
			if (property == MeasureGroupSource)
			{
				return new Type[1] { typeof(MeasureGroupBinding) };
			}
		}
		else if (obj is MeasureGroupDimension)
		{
			if (property == MeasureGroupDimensionSource)
			{
				return new Type[1] { typeof(MeasureGroupDimensionBinding) };
			}
		}
		else if (obj is MeasureGroupAttribute)
		{
			if (property == MeasureGroupAttributeKeyColumns)
			{
				return new Type[3]
				{
					typeof(ColumnBinding),
					typeof(AttributeBinding),
					typeof(InheritedBinding)
				};
			}
		}
		else if (obj is Measure)
		{
			MeasureGroup parent = ((Measure)obj).Parent;
			bool flag5 = null == parent;
			bool flag6 = flag5 || null == parent.Source;
			bool flag7 = flag5 || null != parent.Source;
			if (property == MeasureSource)
			{
				if (flag6)
				{
					if (flag7)
					{
						return new Type[3]
						{
							typeof(ColumnBinding),
							typeof(RowBinding),
							typeof(MeasureBinding)
						};
					}
					return new Type[2]
					{
						typeof(ColumnBinding),
						typeof(RowBinding)
					};
				}
				if (flag7)
				{
					return new Type[1] { typeof(MeasureBinding) };
				}
			}
		}
		else if (obj is Partition)
		{
			if (property == PartitionSource)
			{
				return new Type[3]
				{
					typeof(TableBinding),
					typeof(QueryBinding),
					typeof(DsvTableBinding)
				};
			}
		}
		else if (obj is MiningStructure)
		{
			if (property == MiningStructureSource)
			{
				return new Type[2]
				{
					typeof(DataSourceViewBinding),
					typeof(CubeDimensionBinding)
				};
			}
		}
		else if (obj is ScalarMiningStructureColumn)
		{
			MiningStructure parentMiningStructure = ((ScalarMiningStructureColumn)obj).ParentMiningStructure;
			bool flag8 = parentMiningStructure == null || null == parentMiningStructure.Source;
			bool flag9 = flag8 || parentMiningStructure.Source is DataSourceViewBinding;
			if (property == ScalarMiningStructureColumnSource)
			{
				if (flag8 || parentMiningStructure.Source is CubeDimensionBinding)
				{
					return new Type[3]
					{
						typeof(CubeAttributeBinding),
						typeof(MeasureBinding),
						typeof(CalculatedMeasureBinding)
					};
				}
			}
			else if ((property == ScalarMiningStructureColumnKeyColumns || property == ScalarMiningStructureColumnNameColumn) && flag9)
			{
				return new Type[1] { typeof(ColumnBinding) };
			}
		}
		else if (obj is TableMiningStructureColumn)
		{
			if (property == TableMiningStructureColumnSourceMeasureGroup)
			{
				return new Type[1] { typeof(MeasureGroupBinding) };
			}
			if (property == "ForeignKeyColumns")
			{
				return new Type[1] { typeof(ColumnBinding) };
			}
		}
		return EmptyResult;
	}

	public static Type[] GetAllowedBindingTypes(DataItem dataItem)
	{
		Type[] result = new Type[0];
		if (dataItem == null)
		{
			return result;
		}
		object parent = dataItem.Parent;
		if (parent == null)
		{
			return result;
		}
		if (parent is DimensionAttribute)
		{
			DimensionAttribute dimensionAttribute = (DimensionAttribute)parent;
			if (dataItem.OwningCollection == dimensionAttribute.KeyColumns)
			{
				return GetAllowedBindingTypes(parent, DimensionAttributeKeyColumns);
			}
			if (dimensionAttribute.NameColumn == dataItem)
			{
				return GetAllowedBindingTypes(parent, DimensionAttributeNameColumn);
			}
			if (dimensionAttribute.SkippedLevelsColumn == dataItem)
			{
				return GetAllowedBindingTypes(parent, DimensionAttributeSkippedLevelsColumn);
			}
			if (dimensionAttribute.CustomRollupColumn == dataItem)
			{
				return GetAllowedBindingTypes(parent, DimensionAttributeCustomRollupColumn);
			}
			if (dimensionAttribute.CustomRollupPropertiesColumn == dataItem)
			{
				return GetAllowedBindingTypes(parent, DimensionAttributeCustomRollupPropertiesColumn);
			}
			if (dimensionAttribute.UnaryOperatorColumn == dataItem)
			{
				return GetAllowedBindingTypes(parent, DimensionAttributeUnaryOperatorColumn);
			}
			if (dimensionAttribute.ValueColumn == dataItem)
			{
				return GetAllowedBindingTypes(parent, "ValueColumn");
			}
		}
		else if (parent is AttributeTranslation)
		{
			if (((AttributeTranslation)parent).CaptionColumn == dataItem)
			{
				return GetAllowedBindingTypes(parent, AttributeTranslationCaptionColumn);
			}
		}
		else if (parent is MeasureGroupAttribute)
		{
			if (dataItem.OwningCollection == ((MeasureGroupAttribute)parent).KeyColumns)
			{
				return GetAllowedBindingTypes(parent, MeasureGroupAttributeKeyColumns);
			}
		}
		else if (parent is Measure)
		{
			if (((Measure)parent).Source == dataItem)
			{
				return GetAllowedBindingTypes(parent, MeasureSource);
			}
		}
		else if (parent is ScalarMiningStructureColumn)
		{
			ScalarMiningStructureColumn scalarMiningStructureColumn = (ScalarMiningStructureColumn)parent;
			if (dataItem.OwningCollection == scalarMiningStructureColumn.KeyColumns)
			{
				return GetAllowedBindingTypes(parent, ScalarMiningStructureColumnKeyColumns);
			}
			if (scalarMiningStructureColumn.NameColumn == dataItem)
			{
				return GetAllowedBindingTypes(parent, ScalarMiningStructureColumnNameColumn);
			}
		}
		else if (parent is TableMiningStructureColumn && dataItem.OwningCollection == ((TableMiningStructureColumn)parent).ForeignKeyColumns)
		{
			return GetAllowedBindingTypes(parent, "ForeignKeyColumns");
		}
		return result;
	}
}
