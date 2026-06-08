using System;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPResourcePath
{
	string DecodedUrl { get; }

	Uri ToUri();
}
