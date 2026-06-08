namespace Microsoft.SharePoint;

internal interface ISPFileAlternateStreamProvider
{
	void GenerateStream(ISPFileAlternateStreamSource file, uint streamIndex, bool force, SPFileAlternateStreamReader alternateStreamReader, SPFileAlternateStreamWriter alternateStreamWriter);
}
