using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipReaderDenali : IRelationshipReader, IReader<ICollection<Relationship>, Relationship>
{
	public IRelationshipReaderStrategy Strategy { get; set; }

	public IEnumerable<Relationship> ReadFromServer(ICollection<Relationship> relationships, DataModelingSandbox sandbox)
	{
		HashSet<Relationship> activeRelationships = new HashSet<Relationship>();
		foreach (Relationship item in RelationshipGraph.GetRelationshipsFromMeasureGroup(sandbox))
		{
			activeRelationships.Add(item);
		}
		foreach (Relationship rel in RelationshipGraph.GetRelationshipsFromDimension(sandbox))
		{
			Relationship amoRelationship = RelationshipGraph.RetrieveRelationshipObject(rel);
			rel.ID = amoRelationship.ID;
			if (activeRelationships.Contains(rel))
			{
				rel.Active = true;
			}
			yield return rel;
		}
	}
}
