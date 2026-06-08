namespace Microsoft.AnalysisServices.Tabular;

internal static class ObjectFactory
{
	public static MetadataObject CreateDefaultObjectOfType(ObjectType type)
	{
		return type switch
		{
			ObjectType.Model => new Model(), 
			ObjectType.DataSource => new ProviderDataSource(), 
			ObjectType.Table => new Table(), 
			ObjectType.Column => new DataColumn(), 
			ObjectType.AttributeHierarchy => new AttributeHierarchy(), 
			ObjectType.Partition => new Partition(), 
			ObjectType.Relationship => new SingleColumnRelationship(), 
			ObjectType.Measure => new Measure(), 
			ObjectType.Hierarchy => new Hierarchy(), 
			ObjectType.Level => new Level(), 
			ObjectType.Annotation => new Annotation(), 
			ObjectType.KPI => new KPI(), 
			ObjectType.Culture => new Culture(), 
			ObjectType.ObjectTranslation => new ObjectTranslation(), 
			ObjectType.LinguisticMetadata => new LinguisticMetadata(), 
			ObjectType.Perspective => new Perspective(), 
			ObjectType.PerspectiveTable => new PerspectiveTable(), 
			ObjectType.PerspectiveColumn => new PerspectiveColumn(), 
			ObjectType.PerspectiveHierarchy => new PerspectiveHierarchy(), 
			ObjectType.PerspectiveMeasure => new PerspectiveMeasure(), 
			ObjectType.Role => new ModelRole(), 
			ObjectType.RoleMembership => new WindowsModelRoleMember(), 
			ObjectType.TablePermission => new TablePermission(), 
			_ => throw Utils.CreateOopsException(), 
		};
	}

	public static MetadataObject CreateObjectFromRowset(ObjectType type, IPropertyReader reader, StringComparerInfo comparerInfo)
	{
		return type switch
		{
			ObjectType.Model => new Model(comparerInfo), 
			ObjectType.DataSource => CreateDataSourceFromRowset(reader), 
			ObjectType.Table => new Table(comparerInfo), 
			ObjectType.Column => CreateColumnFromRowset(reader), 
			ObjectType.AttributeHierarchy => new AttributeHierarchy(comparerInfo), 
			ObjectType.Partition => new Partition(comparerInfo), 
			ObjectType.Relationship => CreateRelationshipFromRowset(reader), 
			ObjectType.Measure => new Measure(comparerInfo), 
			ObjectType.Hierarchy => new Hierarchy(comparerInfo), 
			ObjectType.Level => new Level(comparerInfo), 
			ObjectType.Annotation => new Annotation(comparerInfo), 
			ObjectType.KPI => new KPI(comparerInfo), 
			ObjectType.Culture => new Culture(comparerInfo), 
			ObjectType.ObjectTranslation => new ObjectTranslation(comparerInfo), 
			ObjectType.LinguisticMetadata => new LinguisticMetadata(comparerInfo), 
			ObjectType.Perspective => new Perspective(comparerInfo), 
			ObjectType.PerspectiveTable => new PerspectiveTable(comparerInfo), 
			ObjectType.PerspectiveColumn => new PerspectiveColumn(comparerInfo), 
			ObjectType.PerspectiveHierarchy => new PerspectiveHierarchy(comparerInfo), 
			ObjectType.PerspectiveMeasure => new PerspectiveMeasure(comparerInfo), 
			ObjectType.Role => new ModelRole(comparerInfo), 
			ObjectType.RoleMembership => CreateModelRoleMemberFromRowset(reader), 
			ObjectType.TablePermission => new TablePermission(comparerInfo), 
			_ => throw Utils.CreateOopsException(), 
		};
	}

	private static Column CreateColumnFromRowset(IPropertyReader reader)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (!reader.TryReadProperty<ColumnType>("Type", out var propValue))
		{
			throw new ResponseFormatException(TomSR.Exception_CanNotReadFindTypePropObject("Column"));
		}
		return propValue switch
		{
			ColumnType.Data => new DataColumn(), 
			ColumnType.Calculated => new CalculatedColumn(), 
			ColumnType.RowNumber => new RowNumberColumn(), 
			ColumnType.CalculatedTableColumn => new CalculatedTableColumn(), 
			_ => throw new ResponseFormatException(TomSR.Exception_UnrecognizedValueOfType("ColumnType", propValue.ToString())), 
		};
	}

	private static DataSource CreateDataSourceFromRowset(IPropertyReader reader)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!reader.TryReadProperty<DataSourceType>("Type", out var propValue))
		{
			throw new ResponseFormatException(TomSR.Exception_CanNotReadFindTypePropObject("DataSource"));
		}
		DataSourceType dataSourceType = propValue;
		if (dataSourceType == DataSourceType.Provider)
		{
			return new ProviderDataSource();
		}
		throw new ResponseFormatException(TomSR.Exception_UnrecognizedValueOfType("DataSourceType", propValue.ToString()));
	}

	private static Relationship CreateRelationshipFromRowset(IPropertyReader reader)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!reader.TryReadProperty<RelationshipType>("Type", out var propValue))
		{
			throw new ResponseFormatException(TomSR.Exception_CanNotReadFindTypePropObject("Relationship"));
		}
		RelationshipType relationshipType = propValue;
		if (relationshipType == RelationshipType.SingleColumn)
		{
			return new SingleColumnRelationship();
		}
		throw new ResponseFormatException(TomSR.Exception_UnrecognizedValueOfType("RelationshipType", propValue.ToString()));
	}

	private static ModelRoleMember CreateModelRoleMemberFromRowset(IPropertyReader reader)
	{
		if (!reader.TryReadProperty<string>("IdentityProvider", out var propValue))
		{
			return new WindowsModelRoleMember();
		}
		if (string.IsNullOrEmpty(propValue))
		{
			return new WindowsModelRoleMember();
		}
		return new ExternalModelRoleMember();
	}

	public static PartitionSource CreatePartitionSourceFromType(PartitionSourceType type)
	{
		return type switch
		{
			PartitionSourceType.Calculated => new CalculatedPartitionSource(), 
			PartitionSourceType.Query => new QueryPartitionSource(), 
			PartitionSourceType.None => null, 
			_ => throw Utils.CreateOopsException($"Unrecognized PartitionSourceType '{type}'"), 
		};
	}
}
