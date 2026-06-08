namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipMeta
{
	public string FromTableName { get; set; }

	public string FromColumnName { get; set; }

	public string ToTableName { get; set; }

	public string ToColumnName { get; set; }

	public bool Active { get; set; }

	public bool EnforceReferentialIntegrity { get; set; }

	public bool AllowReferentialIntegrity { get; set; }

	public CrossFilterDirection CrossFilterDirection { get; set; }

	public SecurityFilteringBehavior SecurityFilteringBehavior { get; set; }

	public RelationshipDefinitionType DefinitionType { get; set; }

	public RelationshipEndMultiplicity FromEndMultiplicity { get; set; }

	public RelationshipEndMultiplicity ToEndMultiplicity { get; set; }

	public static RelationshipMeta CreateFromRelationship(Relationship relationship)
	{
		RelationshipMeta relationshipMeta = new RelationshipMeta();
		relationshipMeta.FromTableName = relationship.FromColumn.Table.Name;
		relationshipMeta.FromColumnName = relationship.FromColumn.Name;
		relationshipMeta.ToTableName = relationship.ToColumn.Table.Name;
		relationshipMeta.ToColumnName = relationship.ToColumn.Name;
		relationshipMeta.Active = relationship.Active;
		relationshipMeta.EnforceReferentialIntegrity = relationship.EnforceReferentialIntegrity;
		relationshipMeta.AllowReferentialIntegrity = relationship.AllowReferentialIntegrity;
		relationshipMeta.DefinitionType = relationship.DefinitionType;
		relationshipMeta.CrossFilterDirection = relationship.CrossFilterDirection;
		relationshipMeta.FromEndMultiplicity = relationship.FromEndMultiplicity;
		relationshipMeta.ToEndMultiplicity = relationship.ToEndMultiplicity;
		relationshipMeta.SecurityFilteringBehavior = relationship.SecurityFilteringBehavior;
		return relationshipMeta;
	}

	public Relationship RestoreRelationship(DataModelingSandbox sandbox)
	{
		DataModelingTable dataModelingTable = sandbox.Tables[FromTableName];
		DataModelingTable dataModelingTable2 = sandbox.Tables[ToTableName];
		if (dataModelingTable == null || dataModelingTable2 == null)
		{
			return null;
		}
		DataModelingColumn dataModelingColumn = dataModelingTable.Columns[FromColumnName];
		DataModelingColumn dataModelingColumn2 = dataModelingTable2.Columns[ToColumnName];
		if (dataModelingColumn == null || dataModelingColumn2 == null)
		{
			return null;
		}
		Relationship relationship = new Relationship(dataModelingColumn, dataModelingColumn2);
		relationship.Active = Active;
		relationship.EnforceReferentialIntegrity = EnforceReferentialIntegrity;
		relationship.AllowReferentialIntegrity = AllowReferentialIntegrity;
		relationship.DefinitionType = DefinitionType;
		relationship.CrossFilterDirection = CrossFilterDirection;
		relationship.FromEndMultiplicity = FromEndMultiplicity;
		relationship.ToEndMultiplicity = ToEndMultiplicity;
		relationship.SecurityFilteringBehavior = SecurityFilteringBehavior;
		return relationship;
	}
}
