using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public interface IDirectoryConnector
{
	void LookupBatch(IDictionary<string, string> batch);
}
