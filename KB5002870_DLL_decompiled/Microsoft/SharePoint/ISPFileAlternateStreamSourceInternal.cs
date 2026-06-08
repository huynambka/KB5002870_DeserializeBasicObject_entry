using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal interface ISPFileAlternateStreamSourceInternal : ISPFileAlternateStreamSource
{
	void GenerateAlternateStream(ISPFileAlternateStreamProvider provider, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter);

	void CommitProperties(Dictionary<object, object> props);
}
