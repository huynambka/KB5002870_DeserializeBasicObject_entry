using System.IO;

namespace Microsoft.OData.Json;

internal sealed class DefaultJsonWriterFactory : IJsonWriterFactory
{
	public IJsonWriter CreateJsonWriter(TextWriter textWriter, bool isIeee754Compatible)
	{
		return new JsonWriter(textWriter, isIeee754Compatible);
	}
}
