using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularRelationshipImpactTranslator : TabularObjectImpactTranslator
{
	private static readonly Dictionary<string, string> RelationshipPropertyMap = new Dictionary<string, string>
	{
		{ "CrossFilteringBehavior", "Description" },
		{ "FromColumn", "FromColumn" },
		{ "FromTable", "FromTable" },
		{ "IsActive", "RelationshipActiveState" },
		{ "ToColumn", "ToColumn" },
		{ "ToTable", "ToTable" }
	};

	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		SingleColumnRelationship val = (SingleColumnRelationship)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[9]
		{
			"Relationships",
			"FromTable",
			((NamedMetadataObject)((Relationship)val).FromTable).Name,
			"FromColumn",
			((NamedMetadataObject)val.FromColumn).Name,
			"ToTable",
			((NamedMetadataObject)((Relationship)val).ToTable).Name,
			"ToColumn",
			((NamedMetadataObject)val.ToColumn).Name
		}));
	}

	public override ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		SingleColumnRelationship val = (SingleColumnRelationship)removedSubtreeEntry.RemovedObject;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[9]
		{
			"Relationships",
			"FromTable",
			((NamedMetadataObject)((Relationship)val).FromTable).Name,
			"FromColumn",
			((NamedMetadataObject)val.FromColumn).Name,
			"ToTable",
			((NamedMetadataObject)((Relationship)val).ToTable).Name,
			"ToColumn",
			((NamedMetadataObject)val.ToColumn).Name
		}));
	}

	public override ObjectPathImpactItem GetModifiedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		ObjectPathImpactItem result = null;
		if (RelationshipPropertyMap.ContainsKey(propertyChangeEntry.PropertyName))
		{
			SingleColumnRelationship val = (SingleColumnRelationship)propertyChangeEntry.Object;
			result = ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[9]
			{
				"Relationships",
				"FromTable",
				((NamedMetadataObject)((Relationship)val).FromTable).Name,
				"FromColumn",
				((NamedMetadataObject)val.FromColumn).Name,
				"ToTable",
				((NamedMetadataObject)((Relationship)val).ToTable).Name,
				"ToColumn",
				((NamedMetadataObject)val.ToColumn).Name
			}));
		}
		return result;
	}
}
