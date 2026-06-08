namespace Microsoft.SharePoint.ApplicationPages;

internal class SPAndroidAppIcon
{
	public string src { get; private set; }

	public string sizes { get; private set; }

	public string type { get; private set; }

	public SPAndroidAppIcon()
	{
		src = "images/spmobileandroidappicon.png";
		sizes = "144x144";
		type = "image/png";
	}
}
