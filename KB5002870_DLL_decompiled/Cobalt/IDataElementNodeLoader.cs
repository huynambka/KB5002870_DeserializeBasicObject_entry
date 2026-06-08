using System.Collections.Generic;

namespace Cobalt;

public interface IDataElementNodeLoader
{
	IList<DataElementBlobData> GetBlobData(DataElementGraphNodeId nodeId);
}
