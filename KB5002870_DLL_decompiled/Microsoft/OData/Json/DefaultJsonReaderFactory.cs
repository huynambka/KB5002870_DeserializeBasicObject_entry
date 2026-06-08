using System.IO;

namespace Microsoft.OData.Json;

internal sealed class DefaultJsonReaderFactory : IJsonReaderFactory
{
	public IJsonReader CreateJsonReader(TextReader textReader, bool isIeee754Compatible)
	{
		return new JsonReader(textReader, isIeee754Compatible);
	}
}
