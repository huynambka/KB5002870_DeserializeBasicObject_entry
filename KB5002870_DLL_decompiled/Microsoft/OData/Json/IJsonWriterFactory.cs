using System;
using System.IO;

namespace Microsoft.OData.Json;

[CLSCompliant(false)]
public interface IJsonWriterFactory
{
	IJsonWriter CreateJsonWriter(TextWriter textWriter, bool isIeee754Compatible);
}
