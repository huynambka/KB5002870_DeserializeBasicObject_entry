using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IRelationshipReader : IReader<ICollection<Relationship>, Relationship>
{
	IRelationshipReaderStrategy Strategy { get; set; }
}
