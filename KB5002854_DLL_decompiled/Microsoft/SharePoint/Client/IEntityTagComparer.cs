namespace Microsoft.SharePoint.Client;

internal interface IEntityTagComparer
{
	bool Matches(string currentETag);

	bool Matches(string currentETag, out string expectedETag);
}
