using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipReaderSQL15_O16 : IRelationshipReader, IReader<ICollection<Relationship>, Relationship>
{
	public IRelationshipReaderStrategy Strategy { get; set; }

	public IEnumerable<Relationship> ReadFromServer(ICollection<Relationship> relationships, DataModelingSandbox sandbox)
	{
		return Strategy.ReadFromServer(sandbox);
	}
}
