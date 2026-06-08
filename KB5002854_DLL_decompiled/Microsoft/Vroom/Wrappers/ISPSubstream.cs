using System.IO;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPSubstream
{
	Stream AsStream();
}
