using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Client;

internal interface IRESTfulService
{
	Stream ProcessQuery(ClientServiceHost serviceHost, Stream inputStream, IList<IDisposable> pendingDisposableContainer);

	void SerializeToOData(object value, Uri baseUri, ODataSerializationOptions options, TextWriter writer);
}
