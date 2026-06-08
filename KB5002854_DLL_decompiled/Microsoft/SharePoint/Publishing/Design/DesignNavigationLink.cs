namespace Microsoft.SharePoint.Publishing.Design;

internal class DesignNavigationLink
{
	internal string Name { get; set; }

	internal string Url { get; set; }

	internal string AltText { get; set; }

	internal DesignNavigationLink(string name, string url, string altText)
	{
		Name = name;
		Url = url;
		AltText = altText;
	}
}
