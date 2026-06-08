using System.IO;

namespace Microsoft.OData.Json;

public interface IJsonReaderFactory
{
	IJsonReader CreateJsonReader(TextReader textReader, bool isIeee754Compatible);
}
