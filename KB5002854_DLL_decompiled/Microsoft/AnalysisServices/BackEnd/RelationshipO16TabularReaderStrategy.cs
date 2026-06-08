using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class RelationshipO16TabularReaderStrategy : IRelationshipReaderStrategy
{
	public IEnumerable<Relationship> ReadFromServer(DataModelingSandbox sandbox)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Invalid comparison between Unknown and I4
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Invalid comparison between Unknown and I4
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Invalid comparison between Unknown and I4
		List<Relationship> list = new List<Relationship>();
		foreach (Relationship item in (MetadataObjectCollection<Relationship, Model>)(object)((DataModelingSandboxTabular)sandbox.Impl).Model.Relationships)
		{
			DataModelingTable dataModelingTable = sandbox.Tables[((NamedMetadataObject)item.FromTable).Name];
			DataModelingTable dataModelingTable2 = sandbox.Tables[((NamedMetadataObject)item.ToTable).Name];
			if (dataModelingTable == null || dataModelingTable2 == null)
			{
				throw new StorageException(StorageSR.NotIMBISandbox);
			}
			SingleColumnRelationship val = (SingleColumnRelationship)(object)((item is SingleColumnRelationship) ? item : null);
			if (val != null)
			{
				DataModelingColumn dataModelingColumn = dataModelingTable.Columns[((NamedMetadataObject)val.FromColumn).Name];
				DataModelingColumn dataModelingColumn2 = dataModelingTable2.Columns[((NamedMetadataObject)val.ToColumn).Name];
				if (dataModelingColumn == null || dataModelingColumn2 == null)
				{
					throw new StorageException(StorageSR.NotIMBISandbox);
				}
				Relationship relationship = new Relationship(dataModelingColumn, dataModelingColumn2);
				relationship.ID = ((NamedMetadataObject)item).Name;
				relationship.Name = ((NamedMetadataObject)item).Name;
				relationship.Active = item.IsActive;
				relationship.AllowReferentialIntegrity = true;
				relationship.EnforceReferentialIntegrity = item.RelyOnReferentialIntegrity;
				relationship.CrossFilterDirection = item.CrossFilteringBehavior.Convert();
				relationship.FromEndMultiplicity = (((int)val.FromCardinality == 2) ? RelationshipEndMultiplicity.Many : RelationshipEndMultiplicity.One);
				relationship.ToEndMultiplicity = (((int)val.ToCardinality == 2) ? RelationshipEndMultiplicity.Many : RelationshipEndMultiplicity.One);
				relationship.SecurityFilteringBehavior = (((int)item.SecurityFilteringBehavior == 1) ? SecurityFilteringBehavior.OneDirection : SecurityFilteringBehavior.BothDirections);
				list.Add(relationship);
			}
		}
		return list;
	}
}
