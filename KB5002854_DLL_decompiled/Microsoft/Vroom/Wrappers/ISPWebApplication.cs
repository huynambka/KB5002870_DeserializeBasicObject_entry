using System.Collections.ObjectModel;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPWebApplication
{
	uint MaxItemsPerThrottledOperation { get; }

	Collection<string> WebFileExtensions { get; }
}
