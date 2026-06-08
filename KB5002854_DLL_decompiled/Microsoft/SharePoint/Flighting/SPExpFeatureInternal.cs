namespace Microsoft.SharePoint.Flighting;

internal sealed class SPExpFeatureInternal
{
	public string Name { get; private set; }

	public string Configuration { get; private set; }

	internal SPExpFeatureInternal(string name, string configuration)
	{
		Name = name;
		Configuration = configuration;
	}
}
