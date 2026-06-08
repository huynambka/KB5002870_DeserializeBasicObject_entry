namespace Microsoft.SharePoint.Client.Rest;

internal interface IColorScan
{
	void SetSource(string source, int offset);

	int GetNext(ref int state, out int start, out int end);
}
