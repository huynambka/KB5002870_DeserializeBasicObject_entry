using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class RelationshipO16AMOReaderStrategy : IRelationshipReaderStrategy
{
	public IEnumerable<Relationship> ReadFromServer(DataModelingSandbox sandbox)
	{
		HashSet<Relationship> relationshipSet = new HashSet<Relationship>();
		foreach (Relationship rel in RelationshipGraph.GetRelationshipsFromDimension(sandbox))
		{
			if (!relationshipSet.Contains(new Relationship(rel.ToColumn, rel.FromColumn)))
			{
				Relationship amoRelationship = RelationshipGraph.RetrieveRelationshipObject(rel);
				rel.ID = amoRelationship.ID;
				rel.Active = (int)amoRelationship.ActiveState == 1;
				rel.CrossFilterDirection = amoRelationship.CrossFilterDirection.Convert();
				rel.FromEndMultiplicity = amoRelationship.FromRelationshipEnd.Multiplicity.Convert();
				rel.ToEndMultiplicity = amoRelationship.ToRelationshipEnd.Multiplicity.Convert();
				rel.DefinitionType = amoRelationship.DefinitionType.Convert();
				relationshipSet.Add(rel);
				yield return rel;
			}
		}
	}
}
