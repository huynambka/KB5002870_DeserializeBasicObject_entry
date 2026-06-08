using System.IO;

namespace Microsoft.Office.Server.Search.Connector;

public interface IStreamableField
{
	string Extension { get; }

	string ContentType { get; }

	Stream Open();
}
