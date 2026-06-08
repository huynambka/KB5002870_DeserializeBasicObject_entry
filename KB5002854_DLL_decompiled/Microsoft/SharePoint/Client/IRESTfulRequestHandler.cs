using System.IO;

namespace Microsoft.SharePoint.Client;

public interface IRESTfulRequestHandler
{
	Stream ProcessRequest(string path, Stream input);
}
