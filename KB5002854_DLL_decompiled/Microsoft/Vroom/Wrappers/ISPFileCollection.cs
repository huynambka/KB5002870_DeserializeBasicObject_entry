using System.IO;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPFileCollection
{
	ISPFile this[string path] { get; }

	ISPFile Add(SPResourcePath filePath, Stream contentStream, SPFileCollectionAddParameters parameters);
}
