using System;

namespace Microsoft.OData;

public interface IODataPayloadUriConverter
{
	Uri ConvertPayloadUri(Uri baseUri, Uri payloadUri);
}
