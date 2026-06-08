using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IRelationshipReaderStrategy
{
	IEnumerable<Relationship> ReadFromServer(DataModelingSandbox sandbox);
}
