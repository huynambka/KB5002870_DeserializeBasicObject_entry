namespace Microsoft.SharePoint.Utilities;

internal class ThemingLocation
{
	public string Path;

	public string Url;

	public int LCID;

	public ThemingLocation(string path, string url, int lcid)
	{
		Path = path;
		Url = url;
		LCID = lcid;
	}
}
