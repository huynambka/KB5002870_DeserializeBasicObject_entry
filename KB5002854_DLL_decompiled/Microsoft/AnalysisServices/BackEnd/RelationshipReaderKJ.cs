using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipReaderKJ : IRelationshipReader, IReader<ICollection<Relationship>, Relationship>
{
	public IRelationshipReaderStrategy Strategy { get; set; }

	public IEnumerable<Relationship> ReadFromServer(ICollection<Relationship> relationships, DataModelingSandbox sandbox)
	{
		foreach (Relationship rel in RelationshipGraph.GetRelationshipsFromMeasureGroup(sandbox))
		{
			rel.Active = true;
			yield return rel;
		}
	}
}
