using System;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class RelationshipO16TabularWriterStrategy : RelationshipO16BaseWriterStrategy
{
	internal static SingleColumnRelationship ConvertRelationship(Relationship dmRelationship, Column fromColumn, Column toColumn)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		string text = dmRelationship.ID;
		if (string.IsNullOrEmpty(text))
		{
			text = Guid.NewGuid().ToString();
		}
		Util.Verify(dmRelationship.ToEndMultiplicity == RelationshipEndMultiplicity.One);
		SingleColumnRelationship val = new SingleColumnRelationship();
		((NamedMetadataObject)val).Name = (string.IsNullOrEmpty(dmRelationship.Name) ? text : dmRelationship.Name);
		val.FromColumn = fromColumn;
		val.FromCardinality = (RelationshipEndCardinality)((dmRelationship.FromEndMultiplicity != RelationshipEndMultiplicity.Many) ? 1 : 2);
		val.ToColumn = toColumn;
		val.ToCardinality = (RelationshipEndCardinality)1;
		((Relationship)val).IsActive = dmRelationship.Active;
		((Relationship)val).RelyOnReferentialIntegrity = dmRelationship.EnforceReferentialIntegrity;
		((Relationship)val).CrossFilteringBehavior = dmRelationship.CrossFilterDirection.ConvertToTOM();
		((Relationship)val).SecurityFilteringBehavior = (SecurityFilteringBehavior)((dmRelationship.SecurityFilteringBehavior == SecurityFilteringBehavior.OneDirection) ? 1 : 2);
		return val;
	}

	internal static SingleColumnRelationship ConvertRelationship(Relationship amoRelationship, Model model)
	{
		DataModelingColumn fromColumn = amoRelationship.FromColumn;
		DataModelingColumn toColumn = amoRelationship.ToColumn;
		DataModelingTable table = fromColumn.Table;
		DataModelingTable table2 = toColumn.Table;
		Column fromColumn2 = ((NamedMetadataObjectCollection<Column, Table>)(object)((NamedMetadataObjectCollection<Table, Model>)(object)model.Tables)[table.Name].Columns)[fromColumn.Name];
		Column toColumn2 = ((NamedMetadataObjectCollection<Column, Table>)(object)((NamedMetadataObjectCollection<Table, Model>)(object)model.Tables)[table2.Name].Columns)[toColumn.Name];
		return ConvertRelationship(amoRelationship, fromColumn2, toColumn2);
	}

	protected override void CreateRelationshipInMetadata(Relationship relationship)
	{
		DataModelingColumnTabular dataModelingColumnTabular = (DataModelingColumnTabular)relationship.FromColumn;
		DataModelingColumnTabular dataModelingColumnTabular2 = (DataModelingColumnTabular)relationship.ToColumn;
		Relationship val = (Relationship)(object)ConvertRelationship(relationship, dataModelingColumnTabular.TabularColumn, dataModelingColumnTabular2.TabularColumn);
		relationship.ID = ((NamedMetadataObject)val).Name;
		relationship.Name = ((NamedMetadataObject)val).Name;
		((MetadataObjectCollection<Relationship, Model>)(object)((MetadataObject)dataModelingColumnTabular.Table.Table).Model.Relationships).Add(val);
	}

	protected override void DeleteRelationshipFromMetadata(Relationship relationship)
	{
		DataModelingSandboxTabular dataModelingSandboxTabular = (DataModelingSandboxTabular)relationship.FromColumn.Table.Sandbox.Impl;
		((NamedMetadataObjectCollection<Relationship, Model>)(object)dataModelingSandboxTabular.Model.Relationships).Remove(relationship.ID);
	}

	public override bool IsReferentialIntegrityAllowed(bool realTimeMode)
	{
		return realTimeMode;
	}
}
